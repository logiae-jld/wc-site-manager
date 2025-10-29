Public Class FormUnhandledException
    Public Sub New(ByVal ex As System.Exception)

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        TextBoxStack.Text = ex.ToString()
    End Sub

    Private Sub PanelHand_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles PanelHand.Paint
        e.Graphics.DrawIcon(SystemIcons.Hand(), 0, 0)
    End Sub
End Class