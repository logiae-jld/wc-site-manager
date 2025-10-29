Public Class LMRemoteFile
    Public Property IsEmpty As Boolean
    Public Property Name As String
    Public Property Type As LMFtpItemType
    Public Property Size As Long
    Public Property DateTime As Object
End Class

Public Enum LMFtpItemType
    Unknown
    File
    Folder
    Link
End Enum