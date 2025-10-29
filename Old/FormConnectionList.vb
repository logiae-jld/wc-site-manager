Public Class FormConnectionList
    Inherits System.Windows.Forms.Form

    Private loaded As Boolean
    Public Connection As FtpConnection

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call

    End Sub

    'Form overrides dispose to clean up the component list.
    Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If Not (components Is Nothing) Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    Friend WithEvents butAdd As System.Windows.Forms.Button
    Friend WithEvents butDelete As System.Windows.Forms.Button
    Friend WithEvents butEdit As System.Windows.Forms.Button
    Friend WithEvents butConnect As System.Windows.Forms.Button
    Friend WithEvents butClose As System.Windows.Forms.Button
    Friend WithEvents lvwConnections As System.Windows.Forms.ListView
    Friend WithEvents ColumnHeader1 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader2 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader3 As System.Windows.Forms.ColumnHeader
    Friend WithEvents butSettings As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.lvwConnections = New System.Windows.Forms.ListView()
        Me.ColumnHeader1 = New System.Windows.Forms.ColumnHeader()
        Me.ColumnHeader2 = New System.Windows.Forms.ColumnHeader()
        Me.ColumnHeader3 = New System.Windows.Forms.ColumnHeader()
        Me.butAdd = New System.Windows.Forms.Button()
        Me.butDelete = New System.Windows.Forms.Button()
        Me.butEdit = New System.Windows.Forms.Button()
        Me.butConnect = New System.Windows.Forms.Button()
        Me.butClose = New System.Windows.Forms.Button()
        Me.butSettings = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'lvwConnections
        '
        Me.lvwConnections.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader1, Me.ColumnHeader2, Me.ColumnHeader3})
        Me.lvwConnections.FullRowSelect = True
        Me.lvwConnections.Location = New System.Drawing.Point(16, 24)
        Me.lvwConnections.Name = "lvwConnections"
        Me.lvwConnections.Size = New System.Drawing.Size(456, 168)
        Me.lvwConnections.TabIndex = 0
        Me.lvwConnections.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Text = "Entry name"
        Me.ColumnHeader1.Width = 100
        '
        'ColumnHeader2
        '
        Me.ColumnHeader2.Text = "Host"
        Me.ColumnHeader2.Width = 250
        '
        'ColumnHeader3
        '
        Me.ColumnHeader3.Text = "Username"
        Me.ColumnHeader3.Width = 100
        '
        'butAdd
        '
        Me.butAdd.Location = New System.Drawing.Point(480, 104)
        Me.butAdd.Name = "butAdd"
        Me.butAdd.Size = New System.Drawing.Size(88, 24)
        Me.butAdd.TabIndex = 2
        Me.butAdd.Text = "&Add"
        '
        'butDelete
        '
        Me.butDelete.Location = New System.Drawing.Point(480, 168)
        Me.butDelete.Name = "butDelete"
        Me.butDelete.Size = New System.Drawing.Size(88, 24)
        Me.butDelete.TabIndex = 4
        Me.butDelete.Text = "&Delete"
        '
        'butEdit
        '
        Me.butEdit.Location = New System.Drawing.Point(480, 136)
        Me.butEdit.Name = "butEdit"
        Me.butEdit.Size = New System.Drawing.Size(88, 24)
        Me.butEdit.TabIndex = 3
        Me.butEdit.Text = "&Edit"
        '
        'butConnect
        '
        Me.butConnect.Location = New System.Drawing.Point(480, 24)
        Me.butConnect.Name = "butConnect"
        Me.butConnect.Size = New System.Drawing.Size(88, 24)
        Me.butConnect.TabIndex = 1
        Me.butConnect.Text = "&Connect"
        '
        'butClose
        '
        Me.butClose.Location = New System.Drawing.Point(504, 240)
        Me.butClose.Name = "butClose"
        Me.butClose.Size = New System.Drawing.Size(88, 24)
        Me.butClose.TabIndex = 2
        Me.butClose.Text = "Cl&ose"
        '
        'butSettings
        '
        Me.butSettings.Location = New System.Drawing.Point(408, 240)
        Me.butSettings.Name = "butSettings"
        Me.butSettings.Size = New System.Drawing.Size(88, 24)
        Me.butSettings.TabIndex = 1
        Me.butSettings.Text = "&Settings"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.AddRange(New System.Windows.Forms.Control() {Me.butDelete, Me.butEdit, Me.butConnect, Me.butAdd, Me.lvwConnections})
        Me.GroupBox1.Location = New System.Drawing.Point(8, 8)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(584, 208)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Site Connections"
        '
        'FormConnectionList
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(602, 271)
        Me.Controls.AddRange(New System.Windows.Forms.Control() {Me.GroupBox1, Me.butSettings, Me.butClose})
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "FormConnectionList"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Connections"
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private Sub butClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butClose.Click
        Connection = Nothing
        Me.Hide()
    End Sub

    Private Sub butAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butAdd.Click
        Dim con As New FtpConnection()

        Dim frm As New FormConnection()
        frm.SetConnection(con)
        frm.ShowDialog()

        If frm.blnOkPressed Then
            g_connections.Add(con, con.entryName)

            Dim lvi As ListViewItem

            lvi = lvwConnections.Items.Add(con.entryName)
            lvi.SubItems.Add(con.hostName)
            lvi.SubItems.Add(con.username)
            lvi.Tag = con

            SaveConnections()
        End If

        frm.Dispose()
    End Sub

    Private Sub butEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butEdit.Click
        If IsNothing(lvwConnections.FocusedItem) Then
            MsgBox(ResMan.GetString("NOCONNECTIONSELECT"), MsgBoxStyle.Exclamation, "")
            Exit Sub
        End If

        Dim con As FtpConnection
        con = lvwConnections.FocusedItem.Tag

        Dim frm As New FormConnection()
        frm.SetConnection(con)
        frm.ShowDialog()

        If frm.blnOkPressed Then
            Dim lvi As ListViewItem

            lvwConnections.FocusedItem.Text = con.entryName
            lvwConnections.FocusedItem.SubItems(1).Text = con.hostName
            lvwConnections.FocusedItem.SubItems(2).Text = con.username

            SaveConnections()
        End If

        frm.Dispose()
    End Sub

    Private Sub butDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butDelete.Click
        If IsNothing(lvwConnections.FocusedItem) Then
            MsgBox(ResMan.GetString("NOCONNECTIONSELECT"), MsgBoxStyle.Exclamation, "")
            Exit Sub
        End If

        Dim resp As Integer
        resp = MsgBox(ResMan.GetString("ConfirmDelCon"), MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "")

        If resp = vbYes Then
            Dim con As FtpConnection
            con = lvwConnections.FocusedItem.Tag

            lvwConnections.Items.Remove(lvwConnections.FocusedItem)

            g_connections.Remove(con.entryName)

            SaveConnections()
        End If
    End Sub

    Private Sub butConnect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butConnect.Click
        If IsNothing(lvwConnections.FocusedItem) Then
            MsgBox(ResMan.GetString("NOCONNECTIONSELECT"), MsgBoxStyle.Exclamation, "")
            Exit Sub
        End If
        Connection = lvwConnections.FocusedItem.Tag
        Me.Hide()
    End Sub

    Private Sub FormConnectionList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If loaded Then Exit Sub

        Dim i As Integer
        Dim lvi As ListViewItem
        Dim con As FtpConnection

        For i = 1 To g_connections.Count
            con = g_connections(i)
            lvi = lvwConnections.Items.Add(con.entryName)
            lvi.SubItems.Add(con.hostName)
            lvi.SubItems.Add(con.username)
            lvi.Tag = con
        Next

        On Error Resume Next
        lvwConnections.Items(0).Selected = True
        lvwConnections.Items(0).Focused = True

        loaded = True
    End Sub

    Private Sub butSettings_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butSettings.Click
        Dim frm As New FormConfig()
        frm.ShowDialog()

        If frm.blnOkPressed Then
            g_ftpConfig.Save()
        End If

        frm.Dispose()
    End Sub
End Class