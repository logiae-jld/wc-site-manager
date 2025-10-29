Imports System.Globalization
Imports System.Threading.Thread
Imports System.IO
Imports System.Resources

Imports Xceed.Ftp
Imports Xceed.SSH.Client
Imports Xceed.SSH.Core
Imports Xceed.FileSystem

Public Class LMFtpClient
    Private WithEvents m_ftpClient As FtpClient
    Private WithEvents m_sshClient As SSHClient
    Private WithEvents m_sftpSession As SFtpSession
    Private WithEvents m_events As New FileSystemEvents()

    Private m_resman As ResourceManager
    Private m_cultureInfo As CultureInfo
    Private m_operationInProgress As Boolean = False
    Private m_currentPath As String

    Public Class FileTransferStatusEventArgs
        Inherits EventArgs

        Public Property BytesTransferred As Long
        Public Property BytesPerSecond As Long
    End Class

    Public Sub New()
        m_resman = New ResourceManager("LMFTP.strings", Me.GetType().Assembly)
        m_cultureInfo = CurrentThread.CurrentCulture

        Try
            Xceed.Ftp.Licenser.LicenseKey = "FTN71-RUXHK-61XTN-JJLA"
            Xceed.SSH.Client.Licenser.LicenseKey = "SFT71-B7X9K-0EZKJ-LEHA"
        Catch ex As Exception
            MsgBox(m_resman.GetString("RES_XCEED_LICENSE_ERROR"), MsgBoxStyle.Exclamation, m_resman.GetString("RES_WARNING"))
        End Try

        m_ftpClient = New FtpClient
        m_ftpClient.Timeout = 300

        m_sshClient = New SSHClient
        m_sshClient.TimeoutSeconds = 300
    End Sub

    Public Delegate Sub FileTransferStatusEventHandler(sender As Object, e As FileTransferStatusEventArgs)
    Public Event FileTransferStatusEvent As FileTransferStatusEventHandler

    Public ReadOnly Property FtpOperationInProgress() As Boolean
        Get
            If (m_sftpSession Is Nothing) Then
                Return m_ftpClient.State <> FtpClientState.SendingCustomCommand And m_ftpClient.State <> FtpClientState.Connected And m_ftpClient.State <> FtpClientState.NotConnected
            End If

            Return m_operationInProgress
        End Get
    End Property

    Public ReadOnly Property CurrentlyConnected() As Boolean
        Get
            Try
                If (m_sftpSession Is Nothing) Then
                    Return m_ftpClient.State <> FtpClientState.NotConnected
                End If

                Return m_sshClient.State <> SSHConnectionManager.States.NotConnected
            Catch
                Return False
            End Try
        End Get
    End Property

    Public Function Connect(server As LMSOFTHostingServer) As Boolean
        If m_ftpClient.State = FtpClientState.Connected Then
            Try
                CloseFtp()
            Catch exFtp As FtpException
                If exFtp.InnerException Is Nothing Then
                    MsgBox(m_resman.GetString("DisconnectFailed") + vbCrLf + vbCrLf + m_resman.GetString("ServerMsg") + vbCrLf + exFtp.Message, MsgBoxStyle.Exclamation, "")
                ElseIf TypeOf exFtp.InnerException Is FtpReplyException Then
                    MsgBox(m_resman.GetString("DisconnectFailed") + vbCrLf + vbCrLf + m_resman.GetString("ServerMsg") + vbCrLf + exFtp.InnerException.Message, MsgBoxStyle.Exclamation, "")
                Else
                    MsgBox(m_resman.GetString("DisconnectFailed") + vbCrLf + vbCrLf + m_resman.GetString("ServerMsg") + vbCrLf + exFtp.Message + vbCrLf + exFtp.InnerException.Message, MsgBoxStyle.Exclamation, "")
                End If
            Catch ex As Exception
                MsgBox(m_resman.GetString("DisconnectFailed") + vbCrLf + vbCrLf + m_resman.GetString("ServerMsg") + vbCrLf + ex.Message, MsgBoxStyle.Exclamation, "")

                Return False
            End Try
        End If

        If m_ftpClient.State <> FtpClientState.NotConnected Then
            MsgBox(m_resman.GetString("AbortBeforeDisconnect"), MsgBoxStyle.Exclamation, "")

            Return False
        End If

        If m_sshClient.State = SSHConnectionManager.States.Connected Then
            Try
                CloseSFtp()
            Catch exFtp As FtpException
                If exFtp.InnerException Is Nothing Then
                    MsgBox(m_resman.GetString("DisconnectFailed") + vbCrLf + vbCrLf + m_resman.GetString("ServerMsg") + vbCrLf + exFtp.Message, MsgBoxStyle.Exclamation, "")
                ElseIf TypeOf exFtp.InnerException Is FtpReplyException Then
                    MsgBox(m_resman.GetString("DisconnectFailed") + vbCrLf + vbCrLf + m_resman.GetString("ServerMsg") + vbCrLf + exFtp.InnerException.Message, MsgBoxStyle.Exclamation, "")
                Else
                    MsgBox(m_resman.GetString("DisconnectFailed") + vbCrLf + vbCrLf + m_resman.GetString("ServerMsg") + vbCrLf + exFtp.Message + vbCrLf + exFtp.InnerException.Message, MsgBoxStyle.Exclamation, "")
                End If
            Catch ex As Exception
                MsgBox(m_resman.GetString("DisconnectFailed") + vbCrLf + vbCrLf + m_resman.GetString("ServerMsg") + vbCrLf + TranslateXceedMsg(ex.Message, 0), MsgBoxStyle.Exclamation, "")

                Return False
            End Try
        End If

        If m_sshClient.State <> SSHConnectionManager.States.NotConnected Then
            MsgBox(m_resman.GetString("AbortBeforeDisconnect"), MsgBoxStyle.Exclamation, "")

            Return False
        End If

        m_ftpClient.RepresentationType = RepresentationType.Binary
        m_ftpClient.PassiveTransfer = True
        m_ftpClient.KeepAliveInterval = 15

        Dim address As String = server.host.ToLower '6009 alex
        address = Replace(address, "ftp://", "")
        address = Replace(address, "http://", "")
        address = Replace(address, "https://", "")

        Try
            Select Case server.authType
                Case AuthenticationType.NONE
                    m_ftpClient.Connect(address, server.port)
                    m_ftpClient.Login(server.username, server.password)
                Case AuthenticationType.TLS_EXPLICIT
                    m_ftpClient.Connect(address, server.port)
                    m_ftpClient.Authenticate(AuthenticationMethod.TlsAuto, VerificationFlags.None, Nothing)
                    m_ftpClient.Login(server.username, server.password)
                Case AuthenticationType.TLS_IMPLICIT
                    m_ftpClient.Connect(address, server.port, AuthenticationMethod.TlsAuto, VerificationFlags.None, Nothing)
                    m_ftpClient.Login(server.username, server.password)
                Case AuthenticationType.SSL_EXPLICIT
                    m_ftpClient.Connect(address, server.port)
                    m_ftpClient.Authenticate(AuthenticationMethod.SslAuto, VerificationFlags.None, Nothing)
                    m_ftpClient.Login(server.username, server.password)
                Case AuthenticationType.SSL_IMPLICIT
                    m_ftpClient.Connect(address, server.port, AuthenticationMethod.SslAuto, VerificationFlags.None, Nothing)
                    m_ftpClient.Login(server.username, server.password)
                Case AuthenticationType.SFTP
                    m_sshClient.Connect(address, server.port)
                    m_sshClient.Authenticate(server.username, server.password)
                    m_sftpSession = New SFtpSession(m_sshClient)
                    m_sftpSession.Timeout = 300
            End Select
        Catch exFtp As FtpException
            If exFtp.InnerException Is Nothing Then
                MsgBox(m_resman.GetString("ConnectionFailed") + vbCrLf + vbCrLf + m_resman.GetString("ServerMsg") + vbCrLf + exFtp.Message, MsgBoxStyle.Exclamation, "")
            ElseIf TypeOf exFtp.InnerException Is FtpReplyException Then
                MsgBox(m_resman.GetString("ConnectionFailed") + vbCrLf + vbCrLf + m_resman.GetString("ServerMsg") + vbCrLf + exFtp.InnerException.Message, MsgBoxStyle.Exclamation, "")
            Else
                MsgBox(m_resman.GetString("ConnectionFailed") + vbCrLf + vbCrLf + m_resman.GetString("ServerMsg") + vbCrLf + exFtp.Message + vbCrLf + exFtp.InnerException.Message, MsgBoxStyle.Exclamation, "")
            End If

            If (m_ftpClient.State = FtpClientState.Connected) Then
                CloseFtp()
            End If

            If (m_sshClient.State = SSHConnectionManager.States.Connected) Then
                CloseSFtp()
            End If

            Return False
        Catch ex As Exception
            MsgBox(m_resman.GetString("ConnectionFailed") + vbCrLf + vbCrLf + m_resman.GetString("ServerMsg") + vbCrLf + TranslateXceedMsg(ex.Message, 0), MsgBoxStyle.Exclamation, "")

            If (m_ftpClient.State = FtpClientState.Connected) Then
                CloseFtp()
            End If

            If (m_sshClient.State = SSHConnectionManager.States.Connected) Then
                CloseSFtp()
            End If

            Return False
        End Try

        m_currentPath = "."
        Return True
    End Function

    Public Sub Disconnect()
        If m_ftpClient.State = FtpClientState.Connected Then
            CloseFtp()
        End If

        If m_sshClient.State = SSHConnectionManager.States.Connected Then
            CloseSFtp()
        End If
    End Sub

    Public Sub ChangeCurrentFolder(folder As String)
        m_currentPath = Path.Combine(m_currentPath, folder)

        If (m_sftpSession Is Nothing) Then
            m_ftpClient.ChangeCurrentFolder(folder)
        End If
    End Sub

    Public Sub CreateFolder(folder As String)
        If (m_sftpSession Is Nothing) Then
            m_ftpClient.CreateFolder(folder)
        Else
            Dim remoteFolder As SFtpFolder = New SFtpFolder(m_sftpSession, Path.Combine(m_currentPath, folder))

            ' If the remote folder doesn't exist yet
            If (Not remoteFolder.Exists) Then
                ' Create it
                remoteFolder.Create()
            End If
        End If
    End Sub

    Public Sub SendFile(localFileName As String, remoteFilename As String)
        If (m_sftpSession Is Nothing) Then
            m_ftpClient.SendFile(localFileName, remoteFilename, False)
        Else
            Dim localFile As DiskFile = New DiskFile(localFileName)
            Dim remoteFolder As AbstractFolder = New SFtpFolder(m_sftpSession, m_currentPath)
            Dim remoteFile As AbstractFile = remoteFolder.GetFile(remoteFilename)

            localFile.CopyTo(m_events, Nothing, remoteFile, True)
        End If
    End Sub

    Public Sub DeleteFile(filename As String)
        If (m_sftpSession Is Nothing) Then
            m_ftpClient.DeleteFile(filename)
        Else
            Dim remoteFolder As AbstractFolder = New SFtpFolder(m_sftpSession, m_currentPath)
            Dim remoteFile As AbstractFile = remoteFolder.GetFile(filename)

            remoteFile.Delete()
        End If
    End Sub

    Public Sub Abort()
        m_ftpClient.Abort()
    End Sub

    Private Function TranslateXceedMsg(ByVal englishMsg As String, ByVal errNum As Int32) As String
        Dim localizedMsg As String
        localizedMsg = m_resman.GetString("XCeedMsg_" + CStr(errNum))
        If Not localizedMsg Is Nothing Then
            Return localizedMsg
        End If

        Return englishMsg
    End Function

    Private Sub CloseFtp()
        m_ftpClient.Abort()
        m_ftpClient.Disconnect()
    End Sub

    Private Sub CloseSFtp()
        If (Not m_sftpSession Is Nothing) Then
            m_sftpSession.Disconnect()
            m_sftpSession.Dispose()
            m_sftpSession = Nothing

        End If
        m_sshClient.Disconnect()
    End Sub

    Private Sub m_ftpClient_FileTransferStatus(ByVal sender As Object, ByVal e As Xceed.Ftp.FileTransferStatusEventArgs) Handles m_ftpClient.FileTransferStatus
        Dim args As FileTransferStatusEventArgs = New FileTransferStatusEventArgs
        args.BytesPerSecond = e.BytesPerSecond
        args.BytesTransferred = e.BytesTransferred

        RaiseEvent FileTransferStatusEvent(Me, args)
    End Sub

    Private Sub m_events_ByteProgression(sender As Object, e As ByteProgressionEventArgs) Handles m_events.ByteProgression
        Dim args As FileTransferStatusEventArgs = New FileTransferStatusEventArgs
        args.BytesTransferred = e.CurrentFileBytes.Processed

        RaiseEvent FileTransferStatusEvent(Me, args)
    End Sub
End Class
