Public Class FormFileAlreadyExists
    Dim m_frmMain As FormMain
    Public canceled As Boolean = False
    Public action As Boolean = False
    Public overwriteNewer As Boolean = False
    Public overwrite As Boolean = False
    Public rename As Boolean = False
    Public skip As Boolean = False

    Public Sub New(ByRef frmMain As FormMain)
        MyBase.New()
        InitializeComponent()
        m_frmMain = frmMain
    End Sub

    Private Sub okButton_Click(sender As Object, e As EventArgs) Handles okButton.Click
        If actionCheckbox.Checked Then
            action = True
        End If
        overwriteNewer = False
        overwrite = False
        rename = False
        skip = False
        If overwriteNewerRadio.Checked Then
            overwriteNewer = True
        ElseIf overwriteRadio.Checked Then
            overwrite = True
        ElseIf renameRadio.Checked Then
            rename = True
        Else
            skip = True
        End If
        Me.Hide()
    End Sub

    Private Sub cancelButton_Click(sender As Object, e As EventArgs) Handles cancelBtn.Click
        canceled = True
        action = False
        Me.Hide()
    End Sub
End Class