Public Class FormImportedConnections
    Public Sub New(connections As ArrayList)
        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        For Each conn As LMSOFTHostingServer In connections
            Dim lvi As ListViewItem = ListView1.Items.Add(conn.domain)
            lvi.SubItems.Add(conn.remoteDir)
            lvi.Tag = conn
        Next
    End Sub

    Private Sub ButOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButOK.Click
        Me.DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub ButQuit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButQuit.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub ListView1_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles ListView1.DoubleClick
        If ListView1.SelectedItems.Count = 1 Then
            ButOK_Click(Nothing, Nothing)
        End If
    End Sub

    Private Sub ListView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListView1.SelectedIndexChanged
        If ListView1.SelectedItems.Count = 1 Then
            ButOK.Enabled = True
        Else
            ButOK.Enabled = False
        End If
    End Sub
End Class