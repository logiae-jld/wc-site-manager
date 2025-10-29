Imports System.Collections.Generic
Imports System.Threading
Imports System.Threading.Tasks
Imports System.IO
Imports Xceed.Ftp

'Encapsulates multiple parallel FTP connections with the same server
Public Class MultiXceedFtp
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
    Private ReadOnly _xceedDic(9) As AsyncFtpClient
    Private ReadOnly _keyDic As New Dictionary(Of AsyncFtpClient, Integer)
    'Indicates which connections have timed out
    Private ReadOnly connected(9) As Boolean
    'Semaphores to control access to the connections
    Private semaphores(9) As Semaphore
    Private _connected As Boolean = False
    'Current connection settings
    Private _connection As LMSOFTHostingServer
    Private _abort As Boolean = False
    Private _dropped As Boolean = False
    Private _currentFolder As String = "/"
    Private ReadOnly _connectionMutex As New Semaphore(1, 1)
    Private ReadOnly _timeoutMutex As New Semaphore(1, 1)

    Public Sub New(ByRef frmMain As FormMain)
        MyBase.New()
        Licenser.LicenseKey = "FTN71-RUXHK-61XTN-JJLA"
        _frmMain = frmMain

        'Log file path
        Dim path As String = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)
        path &= "\LMSOFT\"
        If Not Directory.Exists(path) Then
            Directory.CreateDirectory(path)
        End If
        path &= "FTPSiteManager3\"
        If Not Directory.Exists(path) Then
            Directory.CreateDirectory(path)
        End If

        For i As Integer = 0 To 9
            _xceedDic(i) = New AsyncFtpClient
            _keyDic.Add(_xceedDic(i), i)
            semaphores(i) = New Semaphore(0, 1)
            connected(i) = False

            'FTP log files
            Try
                _xceedDic(i).TraceWriter = New StreamWriter(path & "FtpLog" & (i + 1) & ".log")
            Catch
            End Try
            'Maximum time before an operation times out when there's no response from the server
            _xceedDic(i).Timeout = TIMEOUT
            'Sending NOOP commands causes the transfer to hang on certain FTP servers
            _xceedDic(i).KeepAliveInterval = 0
            'Event handlers
            AddHandler _xceedDic(i).FileTransferStatus, AddressOf FileTransferStatus
            AddHandler _xceedDic(i).Disconnected, AddressOf Disconnected
            AddHandler _xceedDic(i).ReplyReceived, AddressOf ReplyReceived
        Next
    End Sub

    Private Sub ReplyReceived(sender As Object, e As ReplyReceivedEventArgs)
        Debug.WriteLine(e.Reply)
        Dim client As AsyncFtpClient = sender
        Dim key As Integer = _keyDic(client)
        'If the connection gets disconnected because it's idle
        If e.Reply.ReplyCode = 421 Then
            Task.Run(Sub() TimedOut(key))
        End If
    End Sub

    Private Async Sub TimedOut(key As Integer)
        _timeoutMutex.WaitOne()
        If _connected AndAlso semaphores(key).WaitOne(0) Then
            connected(key) = False
            Try
                _xceedDic(key).Disconnect()
            Catch
            End Try
            'If it's the navigation connection, don't try to reconnect because it might freeze the UI
            If key = 0 Then
                CheckConnection()
            Else
                Await Connect(key)
            End If
        End If
        _timeoutMutex.Release()
    End Sub

    'Handler for progress updates during transfers
    Private Sub FileTransferStatus(sender As Object, e As FileTransferStatusEventArgs)
        Dim args As LMFileTransferStatusEventArgs = New LMFileTransferStatusEventArgs
        args.BytesPerSecond = e.BytesPerSecond
        args.BytesTransferred = e.BytesTransferred
        args.BytesPercent = e.BytesPercent
        args.BytesTotal = e.BytesTotal
        args.RemoteFileName = e.RemoteFilename

        Dim client As AsyncFtpClient = sender
        _frmMain.FileTransfer(_keyDic(client), args)
    End Sub

    'Handler for when a connection is terminated
    Private Sub Disconnected(sender As Object, e As EventArgs)
        Dim client As AsyncFtpClient = sender
        Dim key As Integer = _keyDic(client)
        If connected(key) Then
            semaphores(key).WaitOne(0)
            connected(key) = False
            If _connected Then
                CheckConnection()
            End If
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
                    If Await Connect(key) Then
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
                    Disconnect(key)
                    key = 9
                End If
                key -= 1
            End While
            _connectionMutex.Release()
        End If
    End Function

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
                _xceedDic(0).ChangeCurrentFolder(folder)
                If folder.Chars(0) = "/" Then
                    _currentFolder = folder
                Else
                    If _currentFolder <> "/" Then
                        _currentFolder += "/"
                    End If
                    _currentFolder += folder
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
                _xceedDic(0).ChangeToParentFolder()
                _currentFolder = _currentFolder.Remove(_currentFolder.LastIndexOf("/", StringComparison.Ordinal))
                If _currentFolder = "" Then
                    _currentFolder = "/"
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
            Return _xceedDic.Any(Function(x) x.Busy)
        End Get
    End Property

    'Used to identify the current file during FileTransferStatus events
    Public ReadOnly Property GetMainConnection() As Integer Implements IMultiXceedFtp.GetMainConnection
        Get
            For i As Integer = 0 To 9
                If connected(i) AndAlso _xceedDic(i).Busy Then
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
            If _xceedDic(0).ServerAddress Is Nothing Then
                Return Nothing
            End If
            Return _xceedDic(0).ServerAddress.Address.ToString()
        End Get
    End Property

    Private Sub ChangeToCurrentFolder()
        For i As Integer = 1 To 9
            If connected(i) Then
                semaphores(i).WaitOne()
                Try
                    _xceedDic(i).ChangeCurrentFolder(_currentFolder)
                Catch ex As Exception
                    Abort()
                    _frmMain.Exception(ex)
                    Exit Sub
                Finally
                    Release(i)
                End Try
            End If
        Next
    End Sub

    Private Async Function TransferFile(localFileName As String, remoteFileName As String, entry As DirEntry, key As Integer, upload As Boolean, tries As Integer) As Task(Of Boolean)
        If _abort Then
            Release(key)
            Return False
        End If
        Dim ex As FtpException = Nothing
        Try
            If upload Then
                _xceedDic(key).SendFile(localFileName, remoteFileName, False)
            Else
                _xceedDic(key).ReceiveFile(remoteFileName, localFileName)
            End If
            _frmMain.FileTransfered()
            Release(key)
            Return True
        Catch exc As FtpAbortException
            Try
                If upload Then
                    '_xceedDic(key).DeleteFile(remoteFileName)
                Else
                    'Dim info As New FileInfo(localFileName)
                    'info.Delete()
                End If
            Catch
            End Try
        Catch exc As FtpException
            ex = exc
        Catch exc As Exception
            'Il faudrait peut-être vérifier si le fichier a fini de transférer
            _frmMain.m_frmLog.PushDirEntry(entry, exc.Message)
        End Try
        Dim released As Boolean = False
        If ex IsNot Nothing Then
            If TypeOf ex.InnerException Is FtpTimeoutException Then
                connected(key) = False
                Try
                    _xceedDic(key).Abort()
                Catch
                End Try
                Try
                    _xceedDic(key).Disconnect()
                Catch
                End Try
                If Await Connect(key) Then
                    released = True
                End If
                If _connected Then
                    If tries < MAX_RETRIES Then
                        key = GetAvailableXceed()
                        _xceedDic(key).RepresentationType = GetRepresentationType(localFileName)
                        Return Await TransferFile(localFileName, remoteFileName, entry, key, upload, tries + 1)
                    End If
                End If
            End If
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
        _xceedDic(key).RepresentationType = GetRepresentationType(localFileName)
        Task.Factory.StartNew(Async Function() Await TransferFile(localFileName, remoteFileName, entry, key, True, 0),
                              CancellationToken.None, TaskCreationOptions.AttachedToParent, TaskScheduler.Default)
    End Sub

    Public Sub ReceiveFile(remoteFileName As String, localFileName As String, entry As DirEntry) Implements IMultiXceedFtp.ReceiveFile
        Dim key As Integer = GetAvailableXceed()
        _xceedDic(key).RepresentationType = GetRepresentationType(remoteFileName)
        Task.Factory.StartNew(Async Function() Await TransferFile(localFileName, remoteFileName, entry, key, False, 0),
                              CancellationToken.None, TaskCreationOptions.AttachedToParent, TaskScheduler.Default)
    End Sub

    Public Async Function ExecuteFile(entry As DirEntry) As Task(Of Boolean) Implements IMultiXceedFtp.ExecuteFile
        Dim key As Integer = GetAvailableXceed()
        _xceedDic(key).RepresentationType = GetRepresentationType(entry.filename)
        Return Await Task.Run(Async Function() Await TransferFile(entry.fullpath, entry.filename, entry, key, False, 0))
    End Function

    Public Function RenameFile(fileName As String, newFileName As String) As Boolean Implements IMultiXceedFtp.RenameFile
        semaphores(0).WaitOne()
        Try
            _xceedDic(0).RenameFile(fileName, newFileName)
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
            _xceedDic(0).RenameFile(fileName, newFileName)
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
        Return (From item In _xceedDic(0).GetFolderContents(folderMask).OfType(Of FtpItemInfo)
                Select New LMRemoteFile With {
                   .DateTime = item.DateTime,
                   .IsEmpty = item.IsEmpty,
                   .Name = item.Name,
                   .Size = item.Size,
                   .Type = ToType(item.Type)
                   }).ToList()
    End Function

    'Aborts all current operations
    Public Sub Abort() Implements IMultiXceedFtp.Abort
        _abort = True
        For Each x As AsyncFtpClient In _xceedDic
            If x.Busy Then
                Try
                    x.Abort()
                Catch ex As Exception
                    printException(ex)
                End Try
            End If
        Next
    End Sub

    Public Function CreateFolder(newFolder As String) As Boolean Implements IMultiXceedFtp.CreateFolder
        Dim key As Integer = 0
        If _frmMain.TransferInProgress Then
            key = GetAvailableXceed()
        Else
            semaphores(0).WaitOne()
        End If
        Try
            _xceedDic(key).CreateFolder(newFolder)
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
                    _xceedDic(0).DeleteFolder(fileName)
                Else
                    _xceedDic(0).DeleteFile(fileName)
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
    Private Async Function Connect(key As Integer) As Task(Of Boolean)
        If Not _connected Then
            Return False
        End If
        For i As Integer = 1 To MAX_RECONNECTS
            Try
                Select Case _connection.authType
                    Case AuthenticationType.NONE
                        _xceedDic(key).Connect(_connection.host, _connection.port)
                    Case AuthenticationType.TLS_EXPLICIT
                        _xceedDic(key).Connect(_connection.host, _connection.port)
                        _xceedDic(key).Authenticate(AuthenticationMethod.TlsAuto, VerificationFlags.None, Nothing)
                    Case AuthenticationType.TLS_IMPLICIT
                        _xceedDic(key).Connect(_connection.host, _connection.port, AuthenticationMethod.TlsAuto, VerificationFlags.None, Nothing)
                    Case AuthenticationType.SSL_EXPLICIT
                        _xceedDic(key).Connect(_connection.host, _connection.port)
                        _xceedDic(key).Authenticate(AuthenticationMethod.SslAuto, VerificationFlags.None, Nothing)
                    Case AuthenticationType.SSL_IMPLICIT
                        _xceedDic(key).Connect(_connection.host, _connection.port, AuthenticationMethod.SslAuto, VerificationFlags.None, Nothing)
                End Select
                Exit For
            Catch ex As Exception
                If i = MAX_RECONNECTS Then
                    CheckConnection()
                    Return False
                End If
            End Try
            Await Task.Delay(RECONNECT_DELAY)
        Next
        Try
            If _connection.username <> "" Then
                _xceedDic(key).Login(_connection.username, _connection.password)
            Else
                _xceedDic(key).Login()
            End If
        Catch ex As Exception
            _xceedDic(key).Disconnect()
            CheckConnection()
            Return False
        End Try
        If _currentFolder <> "/" Then
            Try
                _xceedDic(key).ChangeCurrentFolder(_currentFolder)
            Catch ex As Exception
                _xceedDic(key).Disconnect()
                CheckConnection()
                Return False
            End Try
        End If
        connected(key) = True
        Release(key)
        Return True
    End Function

    'Establish the first connection to the server
    Public Function Connect() As KeyValuePair(Of Integer, String) Implements IMultiXceedFtp.Connect
        Try
            Select Case _connection.authType
                Case AuthenticationType.NONE
                    _xceedDic(0).Connect(_connection.host, _connection.port)
                Case AuthenticationType.TLS_EXPLICIT
                    _xceedDic(0).Connect(_connection.host, _connection.port)
                    _xceedDic(0).Authenticate(AuthenticationMethod.TlsAuto, VerificationFlags.None, Nothing)
                Case AuthenticationType.TLS_IMPLICIT
                    _xceedDic(0).Connect(_connection.host, _connection.port, AuthenticationMethod.TlsAuto, VerificationFlags.None, Nothing)
                Case AuthenticationType.SSL_EXPLICIT
                    _xceedDic(0).Connect(_connection.host, _connection.port)
                    _xceedDic(0).Authenticate(AuthenticationMethod.SslAuto, VerificationFlags.None, Nothing)
                Case AuthenticationType.SSL_IMPLICIT
                    _xceedDic(0).Connect(_connection.host, _connection.port, AuthenticationMethod.SslAuto, VerificationFlags.None, Nothing)
            End Select
        Catch ex As Exception
            Return New KeyValuePair(Of Integer, String)(1, ex.Message)
        End Try
        Try
            If _connection.username <> "" Then
                _xceedDic(0).Login(_connection.username, _connection.password)
            Else
                _xceedDic(0).Login()
            End If
        Catch ex As Exception
            _xceedDic(0).Disconnect()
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
        Return New KeyValuePair(Of Integer, String)(0, "")
    End Function

    Private Sub Disconnect(key As Integer)
        semaphores(key).WaitOne()
        connected(key) = False
        Try
            _xceedDic(key).Disconnect()
        Catch
            Dim i As Integer
            i = 5
        End Try
    End Sub

    'Abort current operations and disconnect all connections to the server
    Public Sub Disconnect() Implements IMultiXceedFtp.Disconnect
        _connected = False
        Abort()
        For i As Integer = 0 To 9
            If connected(i) Then
                Disconnect(i)
            End If
            If _xceedDic(i).Connected Then
                Try
                    _xceedDic(i).Disconnect()
                Catch
                End Try
            End If
        Next

    End Sub

    Public Sub SetConnection(c As LMSOFTHostingServer) Implements IMultiXceedFtp.SetConnection
        _connection = c
        Dim proxy As HttpProxyClient = Nothing
        If g_ftpConfig.useFirewall AndAlso c.useFirewall Then
            proxy = New HttpProxyClient(g_ftpConfig.firewallAddress, g_ftpConfig.firewallPort, g_ftpConfig.firewallUsername, g_ftpConfig.firewallPassword)
        End If
        For Each x As AsyncFtpClient In _xceedDic
            x.PassiveTransfer = c.passiveMode
            If Not x.Connected Then
                x.Proxy = proxy
            End If
        Next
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
                    folder = _frmMain.GetRemoteBranch(entry.filename)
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
    Private Function ToType(type As FtpItemType) As LMFtpItemType
        Select Case type
            Case FtpItemType.File
                Return LMFtpItemType.File
            Case FtpItemType.Folder
                Return LMFtpItemType.Folder
            Case FtpItemType.Link
                Return LMFtpItemType.Link
            Case Else
                Return LMFtpItemType.Unknown
        End Select
    End Function

End Class