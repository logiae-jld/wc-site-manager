Imports System.IO
Imports System.Resources
Imports LMFTPUtilWRP
Imports Microsoft.Win32

Public Module Globals
    Public Declare Function GetTickCount Lib "Kernel32" () As Integer

    Public Const DATE_FORMAT As String = "yyyy-MM-dd HH:mm:ss"

    Public g_ftpConfig As FtpConfig
    Public g_connections As New Collection()
    Public g_crypto As New Crypto(Crypto.Providers.DES)
    Public g_ftpOperationInProgress As Long = 0

    Public ResMan As ResourceManager

    Public Enum DirEntryType
        DET_FILE = 0
        DET_DIRECTORY = 1
        DET_DESKTOP = 3
        DET_MY_COMPUTER = 4
        DET_MY_DOCUMENTS = 5
        DET_DRIVE = 6
        DET_SYMBOLIC_LINK = 7
    End Enum

    'Utilisé pour peupler colRemoteFiles et colLocalFiles
    Public Structure DirEntry
        Public filename As String
        Public fullpath As String
        Public sDate As String
        Public lSize As Long
        Public dType As DirEntryType
    End Structure

    Public Sub Main(ByVal params() As String)
        Dim frm As New FormMain
        Application.Run(frm)

        g_ftpConfig.nbTransferString = "1"
    End Sub

    Private Sub ConvertLegacyConnections()
        Dim nbConnections As Integer = CInt(GetSetting("LMSOFT FTP Site Manager", "Connections", "count", "-1"))
        If nbConnections = -1 Then
            Exit Sub
        End If
        If nbConnections <> 0 Then
            Dim key As RegistryKey = Registry.CurrentUser.CreateSubKey("Software\LMSOFT\LMFTP")
            Dim count As Integer = key.GetValue("count", 0)
            For i As Integer = 1 To nbConnections
                Dim sKey As RegistryKey = key.CreateSubKey("Connection" & (i + count))
                sKey.SetValue("creationDate", "0001-01-01")
                sKey.SetValue("defaultFolder", "public_html")
                Dim name As String = GetSetting("LMSOFT FTP Site Manager", "Connections\Connection" & i, "EntryName")
                Dim temp As String = name
                'Ensure name uniqueness
                For j As Integer = 2 To Integer.MaxValue
                    Dim conflict As Boolean = False
                    For k As Integer = 1 To count
                        Dim subKey As RegistryKey = key.OpenSubKey("Connection" & k)
                        If temp = subKey.GetValue("displayName") Then
                            conflict = True
                            temp = name & " (" & j & ")"
                            Exit For
                        End If
                    Next
                    If Not conflict Then
                        Exit For
                    End If
                Next
                sKey.SetValue("displayName", temp)
                sKey.SetValue("domain", "")
                sKey.SetValue("folder", GetSetting("LMSOFT FTP Site Manager", "Connections\Connection" & i, "RemoteDir"))
                sKey.SetValue("host", GetSetting("LMSOFT FTP Site Manager", "Connections\Connection" & i, "HostName"))
                sKey.SetValue("password", g_crypto.Encrypt(g_crypto.Decrypt(GetSetting("LMSOFT FTP Site Manager", "Connections\Connection" & i, "Password"), "LMSoft.LMFtp.Globals"), "Password"))
                sKey.SetValue("port", CInt(GetSetting("LMSOFT FTP Site Manager", "Connections\Connection" & i, "Port")))
                sKey.SetValue("type", 3) 'Custom
                sKey.SetValue("username", GetSetting("LMSOFT FTP Site Manager", "Connections\Connection" & i, "Username"))
                sKey.SetValue("localDir", GetSetting("LMSOFT FTP Site Manager", "Connections\Connection" & i, "LocalDir"))
                sKey.SetValue("passiveMode", CInt(GetSetting("LMSOFT FTP Site Manager", "Connections\Connection" & i, "PassiveMode")))
                sKey.SetValue("startPage", GetSetting("LMSOFT FTP Site Manager", "Connections\Connection" & i, "StartPage"))
                sKey.SetValue("useFirewall", CInt(GetSetting("LMSOFT FTP Site Manager", "Connections\Connection" & i, "UseFirewall")))
            Next
            key.SetValue("count", nbConnections + count)
        End If
        'DeleteSetting("LMSOFT FTP Site Manager", "Connections")
    End Sub

    Public Sub LoadConnections()
        Dim key As RegistryKey = Registry.CurrentUser.CreateSubKey("Software\LMSOFT\LMFTP")

        Dim scannedFTP1Connections As Boolean = key.GetValue("scannedFTP1Connections", False)
        If Not scannedFTP1Connections Then
            ConvertLegacyConnections()
            key.SetValue("scannedFTP1Connections", True)
        End If

        Dim count As Integer = key.GetValue("count", 0)
        For i As Integer = 1 To count
            Dim con As New LMSOFTHostingServer()
            Dim sKey As RegistryKey = key.OpenSubKey("Connection" & i)
            con.displayName = sKey.GetValue("displayName", "Connection" & i)
            con.host = sKey.GetValue("host", "")
            con.port = sKey.GetValue("port", 21)
            con.username = sKey.GetValue("username", "")
            con.password = g_crypto.Decrypt(sKey.GetValue("password", ""), "Password")
            con.remoteDir = FixRemoteDir(sKey.GetValue("folder", "/"))
            con.localDir = sKey.GetValue("localDir", "")
            con.useFirewall = sKey.GetValue("useFirewall", 1)
            con.passiveMode = sKey.GetValue("passiveMode", 1)
            con.startPage = sKey.GetValue("startPage", "")
            Dim creation As String = sKey.GetValue("creationDate", "0001-01-01")
            Dim parts() As String = creation.Split("-")
            If parts.Length = 3 AndAlso parts(0) <> "0001" Then
                con.creationDate = New Date(parts(0), parts(1), parts(2))
            End If
            con.defaultFolder = sKey.GetValue("defaultFolder", "public_html")
            con.domain = sKey.GetValue("domain", "")
            con.type = GetValue(sKey, "type", ConnectionType.CUSTOM)
            con.authType = GetValue(sKey, "authType", If(con.port = 22, AuthenticationType.SFTP, AuthenticationType.NONE))

            Dim j As Integer
            Dim conSort As LMSOFTHostingServer
            For j = 1 To g_connections.Count
                conSort = g_connections.Item(j)
                If UCase(conSort.displayName) > UCase(con.displayName) Then Exit For
            Next
            If j = g_connections.Count OrElse g_connections.Count = 0 Then
                g_connections.Add(con, con.displayName)
            Else
                g_connections.Add(con, con.displayName + j.ToString(), j)
            End If
        Next
    End Sub

    Public Function FixRemoteDir(dir As String) As String
        dir = dir.Replace("\", "/").TrimEnd("/")
        If dir.Length = 0 OrElse dir(0) <> "/" Then
            dir = "/" & dir
        End If
        Return dir
    End Function

    Public Sub SaveConnections()
        Dim lmftpkey As RegistryKey = Registry.CurrentUser.CreateSubKey("Software\LMSOFT\LMFTP")
        Dim scannedFTP1Connections As Boolean = lmftpkey.GetValue("scannedFTP1Connections", False)
        lmftpkey.SetValue("scannedFTP1Connections", True)


        Dim key As RegistryKey = Registry.CurrentUser.CreateSubKey("Software\LMSOFT")
        key.DeleteSubKeyTree("LMFTP", False)
        Dim connections As RegistryKey = key.CreateSubKey("LMFTP")
        connections.SetValue("count", g_connections.Count)
        Dim conn As LMSOFTHostingServer
        For i As Integer = 1 To g_connections.Count
            conn = g_connections(i)
            Dim sKey As RegistryKey = connections.CreateSubKey("Connection" & i)
            sKey.SetValue("creationDate", conn.creationDate.ToString("yyyy-MM-dd"))
            sKey.SetValue("defaultFolder", conn.defaultFolder)
            sKey.SetValue("displayName", conn.displayName)
            sKey.SetValue("domain", conn.domain)
            sKey.SetValue("folder", conn.remoteDir)
            sKey.SetValue("host", conn.host)
            sKey.SetValue("localDir", conn.localDir)
            sKey.SetValue("passiveMode", conn.passiveMode)
            sKey.SetValue("password", g_crypto.Encrypt(conn.password, "Password"))
            sKey.SetValue("port", conn.port)
            sKey.SetValue("startPage", conn.startPage)
            sKey.SetValue("type", conn.type)
            sKey.SetValue("authType", conn.authType)
            sKey.SetValue("useFirewall", conn.useFirewall)
            sKey.SetValue("username", conn.username)
        Next


        lmftpkey = Registry.CurrentUser.CreateSubKey("Software\LMSOFT\LMFTP")
        lmftpkey.SetValue("scannedFTP1Connections", scannedFTP1Connections)
    End Sub

    Public Function FormatBigNum(ByVal num As Long) As String
        Dim sz As String
        sz = Format(num, "Standard")
        sz = Mid(sz, 1, Len(sz) - 3)
        Return sz
    End Function

    Public Function ValidatePort(port As String) As Boolean
        Dim p As Integer
        Try
            p = CInt(port)
        Catch
            Return False
        End Try
        If p < 1 Or p > 65535 Then
            Return False
        End If
        Return True
    End Function

    Public Function GetRepresentationType(ByVal filename As String) As Xceed.Ftp.RepresentationType 'XceedFtpLib.EXFRepresentationType
        Try
            Dim i As Integer
            For i = 1 To g_ftpConfig.colTextExt.Count
                Dim ext As String
                ext = "." + g_ftpConfig.colTextExt(i)
                If Mid(filename, Len(filename) - Len(ext) + 1) = ext Then
                    Return Xceed.Ftp.RepresentationType.Ascii 'XceedFtpLib.EXFRepresentationType.frtASCII
                End If
            Next
        Catch
        End Try

        Return g_ftpConfig.defTransferMode
    End Function

    Public Function CopySelectedIndexCollection(ByVal col As ListView.SelectedIndexCollection) As Collection
        CopySelectedIndexCollection = New Collection

        Dim i As Integer
        For i = 0 To col.Count - 1
            CopySelectedIndexCollection.Add(col(i))
        Next
    End Function

    Public Sub WriteInitLogMessage(ByVal msg As String, ByVal reset As Boolean)
        ''Determine le nom du fichier
        'Dim filename As String = Application.ExecutablePath
        'Dim pos As Int32 = filename.LastIndexOf("\")
        'filename = filename.Substring(0, pos + 1)
        'filename += "FTPINIT.LOG"

        ''Termine le mode d'ouverture (append ou overwrite)
        'Dim mode As Microsoft.VisualBasic.OpenMode = OpenMode.Append
        'If reset Then mode = OpenMode.Output

        ''Ecrit la ligne dans le fichier
        'Dim fic As Integer
        'fic = FreeFile()
        'FileOpen(fic, filename, mode, OpenAccess.Write, OpenShare.LockWrite)
        'Print(fic, Format(Now, "yyyy-MM-dd HH:mm:ss") + " --- " + msg + vbCrLf)
        'FileClose(fic)
    End Sub

    Private Function GetValue(Of TEnum As Structure)(sKey As RegistryKey, name As String, defaultValue As TEnum) As TEnum
        If Not GetType(TEnum).IsEnum Then
            Throw New ArgumentException("TEnum must be an Enum type.")
        End If

        Try
            If sKey.GetValueKind(name) = RegistryValueKind.String Then
                Dim text As String = sKey.GetValue(name, "")

                If (String.IsNullOrEmpty(text)) Then
                    Return defaultValue
                End If

                Dim parsedEnum As TEnum = defaultValue
                If [Enum].TryParse(text, parsedEnum) Then
                    Return parsedEnum
                Else
                    Return defaultValue
                End If
            Else
                Return sKey.GetValue(name, defaultValue)
            End If
        Catch ex As IOException
            'Key don't exist
            Return defaultValue
        End Try
    End Function
End Module