Imports System.Windows.Forms
Imports System.Windows.Forms.Design

Public Class FolderDialog

    Inherits FolderNameEditor 'reference to system.design.dll needed

    Dim fDialog As FolderNameEditor.FolderBrowser = New System.Windows.Forms.Design.FolderNameEditor.FolderBrowser()

    Public Function FolderDialog() As DialogResult
        Return DisplayDialog("select the dir")
    End Function

    Public Function DisplayDialog(ByVal strDescription As String) As DialogResult
        fDialog.Description = strDescription
        Return fDialog.ShowDialog
    End Function

    Public ReadOnly Property Path() As String
        Get
            Return fDialog.DirectoryPath
        End Get
    End Property

End Class