Imports System.Collections.Generic
Imports System.Threading.Tasks

Public Interface IMultiXceedFtp
    Property Aborted As Boolean
    ReadOnly Property GetMainConnection As Integer
    ReadOnly Property IsBusy As Boolean
    ReadOnly Property IsConnected As Boolean
    ReadOnly Property ServerAddress As String
    Sub Abort()
    Sub DeleteFiles(col As Collection, olderThan As String)
    Sub Disconnect()
    Sub DownloadFiles(col As Collection, renames As Dictionary(Of String, String), localDir As String)
    Sub Dropped()
    Sub ListFolderContents(folderMask As String)
    Sub ReceiveFile(remoteFileName As String, localFileName As String, entry As DirEntry)
    Sub SetConnection(c As LMSOFTHostingServer)
    Sub UploadFiles(col As Collection, renames As Dictionary(Of String, String))
    Function ChangeToParentFolder() As Boolean
    Function Connect() As KeyValuePair(Of Integer, String)
    Function CreateFolder(newFolder As String) As Boolean
    Function ExecuteFile(entry As DirEntry) As Task(Of Boolean)
    Function GetCurrentFolder() As String
    Function GetFolderContents(folderMask As String) As List(Of LMRemoteFile)
    Function RenameFile(fileName As String, newFileName As String) As Boolean
    Function RenameFolder(fileName As String, newFileName As String) As Boolean
    Function SetConnectionAmount(count As Integer) As Task
    Function SetCurrentFolder(folder As String) As Boolean
End Interface
Public Class LMFileTransferStatusEventArgs
    Inherits EventArgs

    Public Property BytesTransferred As Long
    Public Property BytesPerSecond As Long
    Public Property BytesTotal As Long
    Public Property BytesPercent As Long
    Public Property RemoteFileName As String
End Class
Public Class LMReplyReceivedEventArgs
    Inherits EventArgs

    Public Property ReplyCode As Integer
    Public Property ReplyText As String
End Class

Public Class HttpProxyInfo
    Public Property HostName As String
    Public Property Port As Integer
    Public Property UserName As String
    Public Property Password As String
End Class
