Public Class FormTextPopup

    Dim m_frmMain As FormMain
    Public canceled As Boolean = False
    Private nameText As String = ""
    Function getnameText() As String
        Return nameText
    End Function
    Public Sub New(ByRef frmMain As FormMain)
        MyBase.New()
        InitializeComponent()
        m_frmMain = frmMain
    End Sub
    Protected Overrides Function ProcessDialogKey(ByVal keyData As System.Windows.Forms.Keys) As Boolean
        If keyData = Keys.Escape Then
            buttonCancel_Click(Nothing, Nothing)
            Return True
        ElseIf keyData = Keys.Return Then
            buttonOk_Click(Nothing, Nothing)
            Return True
        Else
            Return MyBase.ProcessDialogKey(keyData)
        End If
    End Function
    Private Sub buttonOk_Click(sender As Object, e As EventArgs) Handles buttonOk.Click
        If Not textName.Text = "" Then
            nameText = textName.Text
            Me.Hide()
        End If
    End Sub

    Private Sub buttonCancel_Click(sender As Object, e As EventArgs) Handles buttonCancel.Click
        Me.Hide()
        canceled = True
    End Sub
End Class