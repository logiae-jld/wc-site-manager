Public Class FtpConfig
    Public defTransferMode As Xceed.Ftp.RepresentationType
    Public colTextExt As Collection

    Public useFirewall As Boolean
    Public firewallAddress As String
    Public firewallPort As Short
    Public firewallUsername As String
    Public firewallPassword As String

    Public confirmDisconnect As Short
    Public warningFileSize As Long

    Public nbTransferString As String

    Public openOnLocalDblClick As Long '0=Open/Execute, 1=Upload

    Public Sub Load()
        defTransferMode = CInt(GetSetting("LMSOFT FTP Site Manager 3", "Config", "defTransferMode", CStr(Xceed.Ftp.RepresentationType.Binary))) 'XceedFtpLib.EXFRepresentationType.frtBinary)))

        Dim strExt As String
        colTextExt = New Collection()
        strExt = GetSetting("LMSOFT FTP Site Manager 3", "Config", "textModeExtensions", "html;htm;txt;css;js;asp;vbs;php;bat;cgi;conf;ini;htaccess;c;cpp;h;hpp;java;lua;md5;mak;nfo;patch;pl;py;sql;svg;xml")

        Dim extensions() As String
        extensions = strExt.Split(";")

        Dim i As Integer
        For i = 0 To UBound(extensions)
            colTextExt.Add(extensions(i))
        Next

        useFirewall = Convert.ToBoolean(GetSetting("LMSOFT FTP Site Manager 3", "Firewall", "useFirewall", Boolean.FalseString))
        firewallAddress = GetSetting("LMSOFT FTP Site Manager 3", "Firewall", "firewallAddress", "")
        firewallPort = CInt(GetSetting("LMSOFT FTP Site Manager 3", "Firewall", "firewallPort", CStr(1)))
        firewallUsername = GetSetting("LMSOFT FTP Site Manager 3", "Firewall", "firewallUsername", "")
        'TODO DECRYPT PASSWORD???
        firewallPassword = GetSetting("LMSOFT FTP Site Manager 3", "Firewall", "firewallPassword", "")
        If firewallPassword <> "" Then
            firewallPassword = g_crypto.Decrypt(firewallPassword, "LMSoft.LMFtp.FtpConfig")
        End If

        confirmDisconnect = CInt(GetSetting("LMSOFT FTP Site Manager 3", "Config", "ConfirmDisconnect", CStr(0)))
        warningFileSize = CInt(GetSetting("LMSOFT FTP Site Manager 3", "Config", "WarningFileSize", CStr(100000)))

        openOnLocalDblClick = CInt(GetSetting("LMSOFT FTP Site Manager 3", "Config", "OpenOnLocalDblClick", CStr(0)))

        nbTransferString = CInt(GetSetting("LMSOFT FTP Site Manager 3", "Config", "nbTransferString", CStr(10)))
    End Sub

    Public Sub Save()
        SaveSetting("LMSOFT FTP Site Manager 3", "Config", "defTransferMode", CStr(defTransferMode))

        Dim strExt As String = ""
        Dim i As Integer
        For i = 1 To colTextExt.Count
            If strExt <> "" Then strExt += ";"
            strExt = strExt + colTextExt(i)
        Next
        SaveSetting("LMSOFT FTP Site Manager 3", "Config", "textModeExtensions", strExt)

        SaveSetting("LMSOFT FTP Site Manager 3", "Firewall", "useFirewall", useFirewall.ToString())
        SaveSetting("LMSOFT FTP Site Manager 3", "Firewall", "firewallAddress", firewallAddress)
        SaveSetting("LMSOFT FTP Site Manager 3", "Firewall", "firewallPort", CStr(firewallPort))
        SaveSetting("LMSOFT FTP Site Manager 3", "Firewall", "firewallUsername", firewallUsername)
        'TODO ENCRYPT PASSWORD???

        Dim pass As String
        If firewallPassword <> "" Then
            pass = g_crypto.Encrypt(firewallPassword, "LMSoft.LMFtp.FtpConfig")
        Else
            pass = ""
        End If
        SaveSetting("LMSOFT FTP Site Manager 3", "Firewall", "firewallPassword", pass)

        SaveSetting("LMSOFT FTP Site Manager 3", "Config", "ConfirmDisconnect", CStr(confirmDisconnect))
        SaveSetting("LMSOFT FTP Site Manager 3", "Config", "WarningFileSize", CStr(warningFileSize))
        SaveSetting("LMSOFT FTP Site Manager 3", "Config", "OpenOnLocalDblClick", CStr(openOnLocalDblClick))

        SaveSetting("LMSOFT FTP Site Manager 3", "Config", "nbTransferString", CStr(nbTransferString))
    End Sub
End Class
