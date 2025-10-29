Imports System.Collections.Generic
Imports System.Threading
Imports System.Threading.Tasks
Imports System.IO
Imports Xceed.SSH.Client
Imports System.Net
Imports Xceed.FileSystem

'Encapsulates multiple parallel FTP connections with the same server
Public Class MultiXceedSFtp
    Implements IMultiXceedFtp
    'Maximum number of retries when a transfer fails
    Private Const MAX_RETRIES As Integer = 1
    'Maximum number of reconnection attempts when a timeout occurs
    Private Const MAX_RECONNECTS As Integer = 3
    'Delay in milliseconds between reconnection attempts
    Private Const RECONNECT_DELAY As Integer = 1500
    'Time in seconds before a command times out
    Private Const TIMEOUT As Integer = 15

    'Reference to the main form
    ReadOnly _frmMain As FormMain
    'Container of the multiple connections
    Private ReadOnly _xceedDic(9) As SFtpSession
    Private ReadOnly _xceedEvents(9) As FileSystemEvents
    Private ReadOnly _keyDic As New Dictionary(Of SFtpSession, Integer)
    'Indicates which connections have timed out
    Private ReadOnly connected(9) As Boolean
    'Semaphores to control access to the connections
    Private semaphores(9) As Semaphore
    Private _connected As Boolean = False
    'Current connection settings
    Private _connection As LMSOFTHostingServer
    Private _abort As Boolean = False
    Private _dropped As Boolean = False
    Private _currentFolder As String = "."
    Private _sshServerEndpoint As IPEndPoint
    Private _logPath As String

    Private WithEvents _sshClient As SSHClient
    Private ReadOnly _connectionMutex As New Semaphore(1, 1)
    Private ReadOnly _timeoutMutex As New Semaphore(1, 1)

    Public Sub New(ByRef frmMain As FormMain)
        MyBase.New()
        Xceed.SSH.Client.Licenser.LicenseKey = "SFT71-B7X9K-0EZKJ-LEHA"
        _frmMain = frmMain
        _sshClient = New SSHClient

        'Log file path
        _logPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)
        _logPath &= "\LMSOFT\"
        If Not Directory.Exists(_logPath) Then
            Directory.CreateDirectory(_logPath)
        End If
        _logPath &= "FTPSiteManager3\"
        If Not Directory.Exists(_logPath) Then
            Directory.CreateDirectory(_logPath)
        End If

        For i As Integer = 0 To 9
            _xceedEvents(i) = New FileSystemEvents()
            semaphores(i) = New Semaphore(0, 1)
            connected(i) = False

            'Event handlers
            AddHandler _xceedEvents(i).ByteProgression, AddressOf events_ByteProgression
        Next

        'AddHandler _sshClient.FileTransferStatus, AddressOf FileTransferStatus
        AddHandler _sshClient.Disconnected, AddressOf Disconnected
        'AddHandler _sshClient.ReplyReceived, AddressOf ReplyReceived
    End Sub

    Private Sub NewSession(key As Integer)
        If _xceedDic(key) IsNot Nothing Then
            RemoveSession(key)
        End If

        _xceedDic(key) = New SFtpSession(_sshClient)
        _keyDic.Add(_xceedDic(key), key)
        'FTP log files
        Try
            _xceedDic(key).TraceWriter = New StreamWriter(_logPath & "FtpLog" & (key + 1) & ".log")
        Catch
        End Try

        'Maximum time before an operation times out when there's no response from the server
        _xceedDic(key).Timeout = TIMEOUT
        'Sending NOOP commands causes the transfer to hang on certain FTP servers
    End Sub

    'Handler for when a connection is terminated
    Private Sub Disconnected(sender As Object, e As EventArgs)
        For i As Integer = 0 To 9
            If connected(i) Then
                RemoveSession(i)
            End If
        Next

        If _connected Then
            CheckConnection()
        End If
    End Sub

    Public Property Aborted() As Boolean Implements IMultiXceedFtp.Aborted
        Get
            Return _abort
        End Get
        Set(value As Boolean)
            _abort = value
        End Set
    End Property

    Private Sub Release(key As Integer)
        If connected(key) Then
            semaphores(key).Release()
        End If
    End Sub

    Public Async Function SetConnectionAmount(count As Integer) As Task Implements IMultiXceedFtp.SetConnectionAmount
        If _connected Then
            _connectionMutex.WaitOne()
            Dim key As Integer = 0
            While count > GetConnectionCount()
                If (Not _connected) OrElse _abort Then
                    _connectionMutex.Release()
                    Exit Function
                End If
                If Not connected(key) Then
                    If Await AddSession(key) Then
                        key = 0
                    Else
                        _connectionMutex.Release()
                        Exit Function
                    End If
                End If
                key += 1
            End While
            key = 9
            While count < GetConnectionCount()
                If (Not _connected) OrElse _abort Then
                    _connectionMutex.Release()
                    Exit Function
                End If
                If connected(key) Then
                    RemoveSession(key)
                    key = 9
                End If
                key -= 1
            End While
            _connectionMutex.Release()
        End If
    End Function

    Private Sub RemoveSession(key As Integer)
        If _keyDic.ContainsKey(_xceedDic(key)) Then
            _keyDic.Remove(_xceedDic(key))
        End If
        semaphores(key).Dispose()
        semaphores(key) = New Semaphore(0, 1)
        _xceedDic(key) = Nothing
        connected(key) = False
    End Sub

    Private Function GetConnectionCount() As Integer
        GetConnectionCount = 0
        For i As Integer = 0 To 9
            If connected(i) Then
                GetConnectionCount += 1
            End If
        Next
    End Function

    'Indicates the current working folder on the server
    Public Function GetCurrentFolder() As String Implements IMultiXceedFtp.GetCurrentFolder
        Return _currentFolder
    End Function

    Public Function SetCurrentFolder(folder As String) As Boolean Implements IMultiXceedFtp.SetCurrentFolder
        If _connected Then
            semaphores(0).WaitOne()
            Try
                If folder.Chars(0) = "/" Then
                    _currentFolder = "." + folder
                Else
                    _currentFolder += "/" + folder
                End If
                Return True
            Catch ex As Exception
                MsgBox(ResMan.GetString("ChrDirFailed"), MsgBoxStyle.Exclamation, "")
            Finally
                Release(0)
            End Try
        End If
        Return False
    End Function

    Public Function ChangeToParentFolder() As Boolean Implements IMultiXceedFtp.ChangeToParentFolder
        If _connected Then
            If _currentFolder = "/" Then
                Return False
            End If
            semaphores(0).WaitOne()
            Try
                _currentFolder = _currentFolder.Remove(_currentFolder.LastIndexOf("/", StringComparison.Ordinal))
                If _currentFolder = "" Then
                    _currentFolder = "."
                End If
                Return True
            Catch ex As Exception
                MsgBox(ResMan.GetString("ChrDirFailed"), MsgBoxStyle.Exclamation, "")
            Finally
                Release(0)
            End Try
        End If
        Return False
    End Function

    'Indicates whether a connection is currently doing FTP operations
    Public ReadOnly Property IsBusy() As Boolean Implements IMultiXceedFtp.IsBusy
        Get
            Return False ' _xceedDic.Any(Function(x) x.Busy)
        End Get
    End Property

    'Used to identify the current file during FileTransferStatus events
    Public ReadOnly Property GetMainConnection() As Integer Implements IMultiXceedFtp.GetMainConnection
        Get
            For i As Integer = 0 To 9
                If connected(i) Then 'AndAlso _xceedDic(i).Busy Then
                    Return i
                End If
            Next
            Return 0
        End Get
    End Property

    Public ReadOnly Property IsConnected() As Boolean Implements IMultiXceedFtp.IsConnected
        Get
            Return _connected
        End Get
    End Property

    Public ReadOnly Property ServerAddress() As String Implements IMultiXceedFtp.ServerAddress
        Get
            Return _sshServerEndpoint.Address.ToString()
        End Get
    End Property

    Private Sub ChangeToCurrentFolder()
        ' Not for SFtp
    End Sub

    Private Async Function TransferFile(localFileName As String, remoteFileName As String, entry As DirEntry, key As Integer, upload As Boolean, tries As Integer) As Task(Of Boolean)
        If _abort Then
            Release(key)
            Return False
        End If
        If Not connected(key) Then
            Await AddSession(key)
        End If
        Dim ex As Exception = Nothing
        Try
            If upload Then
                Dim localFile As DiskFile = New DiskFile(localFileName)
                Dim remoteFolder As AbstractFolder = New SFtpFolder(_xceedDic(key), _currentFolder)
                Dim remoteFile As AbstractFile = remoteFolder.GetFile(remoteFileName)

                localFile.CopyTo(_xceedEvents(key), Nothing, remoteFile, True)
            Else
                Dim localFile As DiskFile = New DiskFile(localFileName)
                Dim remoteFolder As AbstractFolder = New SFtpFolder(_xceedDic(key), _currentFolder)
                Dim remoteFile As AbstractFile = remoteFolder.GetFile(remoteFileName)

                remoteFile.CopyTo(_xceedEvents(key), Nothing, localFile, True)

            End If
            _frmMain.FileTransfered()
            Release(key)
            Return True
            'Catch exc As FtpAbortException
            '    Try
            '        If upload Then
            '            '_xceedDic(key).DeleteFile(remoteFileName)
            '        Else
            '            'Dim info As New FileInfo(localFileName)
            '            'info.Delete()
            '        End If
            '    Catch
            '    End Try
            'Catch exc As FtpException
            '    ex = exc
        Catch exc As Exception
            'Il faudrait peut-être vérifier si le fichier a fini de transférer
            _frmMain.m_frmLog.PushDirEntry(entry, exc.Message)
        End Try
        Dim released As Boolean = False
        If ex IsNot Nothing Then
            'If TypeOf ex.InnerException Is FtpTimeoutException Then
            '    connected(key) = False
            '    Try
            '        _xceedDic(key).Abort()
            '    Catch
            '    End Try
            '    Try
            '        _xceedDic(key).Disconnect()
            '    Catch
            '    End Try
            '    If Await Connect(key) Then
            '        released = True
            '    End If
            '    If _connected Then
            '        If tries < MAX_RETRIES Then
            '            key = GetAvailableXceed()
            '            _xceedDic(key).RepresentationType = GetRepresentationType(localFileName)
            '            Return Await TransferFile(localFileName, remoteFileName, entry, key, upload, tries + 1)
            '        End If
            '    End If
            'End If
            If ex.InnerException IsNot Nothing Then
                If TypeOf ex.InnerException.InnerException Is IOException Then
                    'Most likely the user's Internet connection is down
                    Abort()
                End If
                _frmMain.m_frmLog.PushDirEntry(entry, ex.InnerException.Message)
            Else
                _frmMain.m_frmLog.PushDirEntry(entry, ex.Message)
            End If
        End If
        If Not released Then
            Release(key)
        End If
        Return False
    End Function

    Private Sub SendFile(localFileName As String, remoteFileName As String, entry As DirEntry)
        Dim key As Integer = GetAvailableXceed()
        Task.Factory.StartNew(Async Function() Await TransferFile(localFileName, remoteFileName, entry, key, True, 0),
                              CancellationToken.None, TaskCreationOptions.AttachedToParent, TaskScheduler.Default)
    End Sub

    Public Sub ReceiveFile(remoteFileName As String, localFileName As String, entry As DirEntry) Implements IMultiXceedFtp.ReceiveFile
        Dim key As Integer = GetAvailableXceed()
        Task.Factory.StartNew(Async Function() Await TransferFile(localFileName, remoteFileName, entry, key, False, 0),
                              CancellationToken.None, TaskCreationOptions.AttachedToParent, TaskScheduler.Default)
    End Sub

    Public Async Function ExecuteFile(entry As DirEntry) As Task(Of Boolean) Implements IMultiXceedFtp.ExecuteFile
        Dim key As Integer = GetAvailableXceed()
        Return Await Task.Run(Async Function() Await TransferFile(entry.fullpath, entry.filename, entry, key, False, 0))
    End Function

    Public Function RenameFile(fileName As String, newFileName As String) As Boolean Implements IMultiXceedFtp.RenameFile
        semaphores(0).WaitOne()
        Try
            Dim remoteFolder As AbstractFolder = New SFtpFolder(_xceedDic(0), _currentFolder)
            Dim remoteFile As AbstractFile = remoteFolder.GetFile(fileName)

            remoteFile.SetName(_xceedEvents(0), Nothing, newFileName)
        Catch ex As Exception
            If Not _dropped Then
                _frmMain.Exception(ex)
            End If
            Return False
        Finally
            Release(0)
        End Try
        Return True
    End Function

    Public Function RenameFolder(fileName As String, newFileName As String) As Boolean Implements IMultiXceedFtp.RenameFolder
        semaphores(0).WaitOne()
        Try
            Dim parentFolder As AbstractFolder = New SFtpFolder(_xceedDic(0), _currentFolder)
            Dim remoteFolder As AbstractFolder = parentFolder.GetFolder(fileName)

            remoteFolder.SetName(_xceedEvents(0), Nothing, newFileName)
        Catch ex As Exception
            If Not _dropped Then
                _frmMain.Exception(ex)
            End If
            Return False
        Finally
            Release(0)
        End Try
        Return True
    End Function

    Public Sub ListFolderContents(folderMask As String) Implements IMultiXceedFtp.ListFolderContents
        semaphores(0).WaitOne()
        Try
            _frmMain.SetRemoteFiles(GetFolderContentsInner(folderMask))
        Catch ex As Exception
            If Not _dropped Then
                _frmMain.Exception(ex)
            End If
        Finally
            Release(0)
        End Try
    End Sub

    Public Function GetFolderContents(folderMask As String) As List(Of LMRemoteFile) Implements IMultiXceedFtp.GetFolderContents
        semaphores(0).WaitOne()
        Try
            Return GetFolderContentsInner(folderMask)
        Catch
            Return Nothing
        Finally
            Release(0)
        End Try
    End Function

    Private Function GetFolderContentsInner(folderMask As String) As List(Of LMRemoteFile)
        If (folderMask.StartsWith("/")) Then
            folderMask = folderMask.Substring(1)
        End If
        Dim remoteFolder As New SFtpFolder(_xceedDic(0), folderMask)
        Dim items As New List(Of LMRemoteFile)

        items.AddRange(From item In remoteFolder.GetFolders(False)
                       Order By item.Name
                       Select New LMRemoteFile With {
                       .DateTime = item.LastWriteDateTime,
                       .IsEmpty = False,
                       .Name = item.Name,
                       .Size = 0,
                       .Type = LMFtpItemType.Folder
                       })

        items.AddRange(From item In remoteFolder.GetFiles(False)
                       Order By item.Name
                       Select New LMRemoteFile With {
                       .DateTime = item.LastWriteDateTime,
                       .IsEmpty = item.Size = 0,
                       .Name = item.Name,
                       .Size = item.Size,
                       .Type = LMFtpItemType.File
                       })

        Return items
    End Function

    'Aborts all current operations
    Public Sub Abort() Implements IMultiXceedFtp.Abort
        _abort = True
        'For Each x As SFtpSession In _xceedDic
        '    If x.Busy Then
        '        Try
        '            x.Abort()
        '        Catch ex As Exception
        '            printException(ex)
        '        End Try
        '    End If
        'Next
    End Sub

    Public Function CreateFolder(newFolder As String) As Boolean Implements IMultiXceedFtp.CreateFolder
        Dim key As Integer = 0
        If _frmMain.TransferInProgress Then
            key = GetAvailableXceed()
        Else
            semaphores(0).WaitOne()
        End If
        Try
            Dim remoteFolder As SFtpFolder = New SFtpFolder(_xceedDic(key), Path.Combine(_currentFolder, newFolder))

            ' If the remote folder doesn't exist yet
            If (Not remoteFolder.Exists) Then
                ' Create it
                remoteFolder.Create()
            End If

        Catch ex As Exception
            If _frmMain.TransferInProgress Then
                Abort()
            End If
            If Not _dropped Then
                _frmMain.Exception(ex)
            End If
            Return False
        Finally
            Release(key)
        End Try
        Return True
    End Function

    Private Sub Delete(fileName As String, folder As Boolean)
        _frmMain.SetLabelText(_frmMain.m_frmDeleteProgress.lblFile, ResMan.GetString("Deleting") + " " + fileName + "...")
        semaphores(0).WaitOne()
        Dim done As Boolean = False
        While Not done
            Try
                If folder Then
                    Dim parentFolder As AbstractFolder = New SFtpFolder(_xceedDic(0), _currentFolder)
                    Dim remoteFolder As AbstractFolder = parentFolder.GetFolder(fileName)

                    remoteFolder.Delete()
                Else
                    Dim parentFolder As AbstractFolder = New SFtpFolder(_xceedDic(0), _currentFolder)
                    Dim remoteFile As AbstractFile = parentFolder.GetFile(fileName)

                    remoteFile.Delete()
                End If
                done = True
            Catch ex As Exception
                If _abort Then
                    done = True
                Else
                    Dim ans As Integer = _frmMain.Invoke(Function() _frmMain.DeleteFailure(fileName))
                    If ans <> vbRetry Then
                        If ans = vbAbort Then
                            _abort = True
                        End If
                        done = True
                    End If
                End If
            End Try
        End While
        Release(0)
    End Sub

    'Makes sure there is at least one active connection
    Private Sub CheckConnection()
        Dim active As Boolean = False
        For i As Integer = 0 To 9
            If connected(i) Then
                active = True
                Exit For
            End If
        Next
        If active Then
            If Not _frmMain.TransferInProgress Then
                Dropped()
            End If
        Else
            Dropped()
        End If
    End Sub

    Public Sub Dropped() Implements IMultiXceedFtp.Dropped
        If _connected Then
            If Not connected(0) Then
                _dropped = True
                Disconnect()
                If _frmMain.InvokeRequired Then
                    _frmMain.Invoke(Sub() _frmMain.Disconnected())
                Else
                    _frmMain.Disconnected()
                End If
            End If
        End If
    End Sub

    'Connects a connection to the server
    Private Async Function AddSession(key As Integer) As Task(Of Boolean)
        If Not _connected Then
            Return False
        End If
        For i As Integer = 1 To MAX_RECONNECTS
            Try
                NewSession(key)
                Exit For
            Catch ex As Exception
                If i = MAX_RECONNECTS Then
                    CheckConnection()
                    Return False
                End If
            End Try
            Await Task.Delay(RECONNECT_DELAY)
        Next
        connected(key) = True
        Release(key)
        Return True
    End Function

    'Establish the first connection to the server
    Public Function Connect() As KeyValuePair(Of Integer, String) Implements IMultiXceedFtp.Connect
        Try
            _sshClient.Connect(_connection.host, _connection.port)
        Catch ex As Exception
            Return New KeyValuePair(Of Integer, String)(1, ex.Message)
        End Try
        Try
            _sshClient.Authenticate(_connection.username, _connection.password)
            NewSession(0)
        Catch ex As Exception
            Disconnect()
            If ex.InnerException IsNot Nothing Then
                ex = ex.InnerException
            End If
            Return New KeyValuePair(Of Integer, String)(2, ex.Message)
        End Try
        connected(0) = True
        Release(0)
        _abort = False
        _currentFolder = "/"
        _connected = True
        _dropped = False
        _sshServerEndpoint = New IPEndPoint(Dns.GetHostAddresses(_connection.host).First(), _connection.port)
        Return New KeyValuePair(Of Integer, String)(0, "")
    End Function

    'Abort current operations and disconnect all connections to the server
    Public Sub Disconnect() Implements IMultiXceedFtp.Disconnect
        _connected = False
        Abort()

        For i As Integer = 0 To 9
            RemoveSession(i)
        Next

        If _sshClient.State <> Xceed.SSH.Core.SSHConnectionManager.States.NotConnected Then
            _sshClient.Disconnect()
        End If
    End Sub

    Public Sub SetConnection(c As LMSOFTHostingServer) Implements IMultiXceedFtp.SetConnection
        _connection = c
        Dim proxy As HttpProxyClient = Nothing
        If g_ftpConfig.useFirewall AndAlso c.useFirewall Then
            proxy = New HttpProxyClient(g_ftpConfig.firewallAddress, g_ftpConfig.firewallPort, g_ftpConfig.firewallUsername, g_ftpConfig.firewallPassword)
        End If
        _sshClient.ProxyClient = proxy
    End Sub

    'Returns the key of a free connection
    Private Function GetAvailableXceed() As Integer
        While _connected
            Dim key As Integer = WaitHandle.WaitAny(semaphores, 5000)
            If key <> WaitHandle.WaitTimeout Then
                Return key
            End If
        End While
        Return 0
    End Function

    Public Sub DeleteFiles(col As Collection, olderThan As String) Implements IMultiXceedFtp.DeleteFiles
        Thread.CurrentThread.CurrentCulture = _frmMain.m_cultureInfo
        Thread.CurrentThread.CurrentUICulture = _frmMain.m_cultureInfo
        _abort = False
        For i As Integer = 1 To col.Count
            If _abort Then
                Exit Sub
            End If
            Dim entry As DirEntry = col(i).Tag
            If entry.dType = DirEntryType.DET_FILE Then
                If olderThan = Nothing Or entry.sDate < olderThan Then
                    Delete(entry.filename, False)
                End If
            ElseIf entry.dType = DirEntryType.DET_DIRECTORY Then
                _frmMain.SetLabelText(_frmMain.m_frmDeleteProgress.lblFile, ResMan.GetString("FtpRemoteListing"))
                'Get the contents of the folder and all subfolders
                Dim folder As Collection
                Try
                    Dim fullPath As String = Path.Combine(_currentFolder, entry.filename)
                    folder = _frmMain.GetRemoteBranch(fullPath)
                Catch ex As Exception
                    'Abort, retry in case of failure is already done in GetRemoteBranch()
                    Exit Sub
                End Try
                For j As Integer = folder.Count To 1 Step -1
                    If _abort Then
                        Exit Sub
                    End If
                    Dim item As DirEntry = folder(j)
                    If item.dType = DirEntryType.DET_FILE Then
                        If olderThan = Nothing Or item.sDate < olderThan Then
                            Delete(entry.filename + "/" + item.filename, False)
                        End If
                    ElseIf item.dType = DirEntryType.DET_DIRECTORY Then
                        'Delete the folder only if all contained files are guaranteed to be deleted
                        'Should also check if some deletions have failed (ignored)
                        'Could potentially add check to see if folder is empty
                        If olderThan = Nothing Then
                            Delete(entry.filename + "/" + item.filename, True)
                        End If
                    End If
                Next
                'Delete the folder only if all contained files are guaranteed to be deleted
                If olderThan = Nothing Then
                    Delete(entry.filename, True)
                End If
            End If
        Next
    End Sub

    'Handles the upload of multiple files using multiple connections
    Public Sub UploadFiles(col As Collection, renames As Dictionary(Of String, String)) Implements IMultiXceedFtp.UploadFiles
        _abort = False
        ChangeToCurrentFolder()
        For i As Integer = 1 To col.Count
            If _abort Then
                Exit Sub
            End If
            Dim entry As DirEntry = col(i)
            If entry.dType = DirEntryType.DET_FILE Then
                Dim fileName As String = entry.filename
                If renames.ContainsKey(fileName) Then
                    fileName = renames(fileName)
                End If
                SendFile(entry.fullpath, fileName, entry)
            ElseIf entry.dType = DirEntryType.DET_DIRECTORY Then
                CreateFolder(entry.filename)
            End If
        Next
    End Sub

    'Handles the download of multiple files using multiple connections
    Public Sub DownloadFiles(col As Collection, renames As Dictionary(Of String, String), localDir As String) Implements IMultiXceedFtp.DownloadFiles
        _abort = False
        ChangeToCurrentFolder()
        For i As Integer = 1 To col.Count
            If _abort Then
                Exit Sub
            End If
            Dim entry As DirEntry = col(i)
            If entry.dType = DirEntryType.DET_FILE Then
                Dim fileName As String = entry.filename
                If renames.ContainsKey(fileName) Then
                    fileName = renames(fileName)
                End If
                ReceiveFile(entry.filename, localDir + fileName, entry)
            ElseIf entry.dType = DirEntryType.DET_DIRECTORY Then
                Try
                    My.Computer.FileSystem.CreateDirectory(localDir + entry.filename)
                Catch ex As UnauthorizedAccessException
                    'We can't write in the destination folder
                    Abort()
                    _frmMain.Exception(ex)
                End Try
            End If
        Next
    End Sub

    Private Sub printException(ex As Exception)
        ' Output some information about it
        Debug.WriteLine("-->{0}: {1}" & vbLf & "{2}", ex.GetType().Name, ex.Message, ex.StackTrace)

        ' Fetch the inner exception
        ex = ex.InnerException

        ' While there is an exception
        Do While ex IsNot Nothing
            ' Output some information about it
            Debug.WriteLine("-->Inner exception: {0}: {1}" & vbLf & "{2}", ex.GetType().Name, ex.Message, ex.StackTrace)

            ' Fetch the inner exception
            ex = ex.InnerException
        Loop
    End Sub

    'Handler for progress updates during transfers
    Private Sub events_ByteProgression(sender As Object, e As ByteProgressionEventArgs)
        Dim args As LMFileTransferStatusEventArgs = New LMFileTransferStatusEventArgs
        args.BytesTransferred = e.CurrentFileBytes.Processed
        args.BytesPercent = e.CurrentFileBytes.Percent
        args.BytesTotal = e.CurrentFileBytes.Total
        args.RemoteFileName = e.CurrentItem.Name

        Dim client As SFtpSession = Nothing
        Dim remote As Object

        If TypeOf sender Is DiskFile Then
            remote = e.TargetItem
        Else
            remote = sender
        End If

        If TypeOf remote Is SFtpFolder Then
            client = DirectCast(remote, SFtpFolder).Session
        ElseIf TypeOf remote Is SFtpFile Then
            client = DirectCast(remote, SFtpFile).Session
        End If

        _frmMain.FileTransfer(If(client Is Nothing, 0, _keyDic(client)), args)
    End Sub
End Class