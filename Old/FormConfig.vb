Friend Class FormConfig
    Inherits Windows.Forms.Form

    Public blnOkPressed As Boolean

    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents txtMaxTransfer As System.Windows.Forms.TextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents chkUseProxy As System.Windows.Forms.CheckBox
    Private m_frmmain As FormMain

#Region " Windows Form Designer generated code "

    Private Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call
    End Sub

    Public Sub New(ByVal frmmain As FormMain)
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call
        m_frmmain = frmmain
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
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents butOK As System.Windows.Forms.Button
    Friend WithEvents butCancel As System.Windows.Forms.Button
    Friend WithEvents butRemove As System.Windows.Forms.Button
    Friend WithEvents butAdd As System.Windows.Forms.Button
    Friend WithEvents lbTextExtensions As System.Windows.Forms.ListBox
    Friend WithEvents radText As System.Windows.Forms.RadioButton
    Friend WithEvents radBinary As System.Windows.Forms.RadioButton
    Friend WithEvents panFirewall As System.Windows.Forms.Panel
    Friend WithEvents txtPassword As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtUsername As System.Windows.Forms.TextBox
    Friend WithEvents txtFirewallPort As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtFirewallAddress As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents chkConfirmDisconnect As System.Windows.Forms.CheckBox
    Friend WithEvents txtMaxFileSize As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents radOpenExecute As System.Windows.Forms.RadioButton
    Friend WithEvents radUpload As System.Windows.Forms.RadioButton
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormConfig))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.chkUseProxy = New System.Windows.Forms.CheckBox()
        Me.panFirewall = New System.Windows.Forms.Panel()
        Me.txtFirewallPort = New System.Windows.Forms.TextBox()
        Me.txtFirewallAddress = New System.Windows.Forms.TextBox()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lbTextExtensions = New System.Windows.Forms.ListBox()
        Me.butRemove = New System.Windows.Forms.Button()
        Me.butAdd = New System.Windows.Forms.Button()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.radText = New System.Windows.Forms.RadioButton()
        Me.radBinary = New System.Windows.Forms.RadioButton()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.butOK = New System.Windows.Forms.Button()
        Me.butCancel = New System.Windows.Forms.Button()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtMaxTransfer = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.radUpload = New System.Windows.Forms.RadioButton()
        Me.radOpenExecute = New System.Windows.Forms.RadioButton()
        Me.txtMaxFileSize = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.chkConfirmDisconnect = New System.Windows.Forms.CheckBox()
        Me.GroupBox1.SuspendLayout()
        Me.panFirewall.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.chkUseProxy)
        Me.GroupBox1.Controls.Add(Me.panFirewall)
        resources.ApplyResources(Me.GroupBox1, "GroupBox1")
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.TabStop = False
        '
        'chkUseProxy
        '
        resources.ApplyResources(Me.chkUseProxy, "chkUseProxy")
        Me.chkUseProxy.Name = "chkUseProxy"
        Me.chkUseProxy.UseVisualStyleBackColor = True
        '
        'panFirewall
        '
        Me.panFirewall.Controls.Add(Me.txtFirewallPort)
        Me.panFirewall.Controls.Add(Me.txtFirewallAddress)
        Me.panFirewall.Controls.Add(Me.txtPassword)
        Me.panFirewall.Controls.Add(Me.txtUsername)
        Me.panFirewall.Controls.Add(Me.Label5)
        Me.panFirewall.Controls.Add(Me.Label4)
        Me.panFirewall.Controls.Add(Me.Label3)
        Me.panFirewall.Controls.Add(Me.Label2)
        resources.ApplyResources(Me.panFirewall, "panFirewall")
        Me.panFirewall.Name = "panFirewall"
        '
        'txtFirewallPort
        '
        resources.ApplyResources(Me.txtFirewallPort, "txtFirewallPort")
        Me.txtFirewallPort.Name = "txtFirewallPort"
        '
        'txtFirewallAddress
        '
        resources.ApplyResources(Me.txtFirewallAddress, "txtFirewallAddress")
        Me.txtFirewallAddress.Name = "txtFirewallAddress"
        '
        'txtPassword
        '
        resources.ApplyResources(Me.txtPassword, "txtPassword")
        Me.txtPassword.Name = "txtPassword"
        '
        'txtUsername
        '
        resources.ApplyResources(Me.txtUsername, "txtUsername")
        Me.txtUsername.Name = "txtUsername"
        '
        'Label5
        '
        resources.ApplyResources(Me.Label5, "Label5")
        Me.Label5.Name = "Label5"
        '
        'Label4
        '
        resources.ApplyResources(Me.Label4, "Label4")
        Me.Label4.Name = "Label4"
        '
        'Label3
        '
        resources.ApplyResources(Me.Label3, "Label3")
        Me.Label3.Name = "Label3"
        '
        'Label2
        '
        resources.ApplyResources(Me.Label2, "Label2")
        Me.Label2.Name = "Label2"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lbTextExtensions)
        Me.GroupBox2.Controls.Add(Me.butRemove)
        Me.GroupBox2.Controls.Add(Me.butAdd)
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Controls.Add(Me.radText)
        Me.GroupBox2.Controls.Add(Me.radBinary)
        Me.GroupBox2.Controls.Add(Me.Label6)
        resources.ApplyResources(Me.GroupBox2, "GroupBox2")
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.TabStop = False
        '
        'lbTextExtensions
        '
        resources.ApplyResources(Me.lbTextExtensions, "lbTextExtensions")
        Me.lbTextExtensions.Name = "lbTextExtensions"
        '
        'butRemove
        '
        resources.ApplyResources(Me.butRemove, "butRemove")
        Me.butRemove.Name = "butRemove"
        '
        'butAdd
        '
        resources.ApplyResources(Me.butAdd, "butAdd")
        Me.butAdd.Name = "butAdd"
        '
        'Label7
        '
        resources.ApplyResources(Me.Label7, "Label7")
        Me.Label7.Name = "Label7"
        '
        'radText
        '
        resources.ApplyResources(Me.radText, "radText")
        Me.radText.Name = "radText"
        '
        'radBinary
        '
        Me.radBinary.Checked = True
        resources.ApplyResources(Me.radBinary, "radBinary")
        Me.radBinary.Name = "radBinary"
        Me.radBinary.TabStop = True
        '
        'Label6
        '
        resources.ApplyResources(Me.Label6, "Label6")
        Me.Label6.Name = "Label6"
        '
        'butOK
        '
        resources.ApplyResources(Me.butOK, "butOK")
        Me.butOK.Name = "butOK"
        '
        'butCancel
        '
        resources.ApplyResources(Me.butCancel, "butCancel")
        Me.butCancel.Name = "butCancel"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.Label12)
        Me.GroupBox3.Controls.Add(Me.txtMaxTransfer)
        Me.GroupBox3.Controls.Add(Me.Label11)
        Me.GroupBox3.Controls.Add(Me.radUpload)
        Me.GroupBox3.Controls.Add(Me.radOpenExecute)
        Me.GroupBox3.Controls.Add(Me.txtMaxFileSize)
        Me.GroupBox3.Controls.Add(Me.Label10)
        Me.GroupBox3.Controls.Add(Me.Label9)
        Me.GroupBox3.Controls.Add(Me.Label8)
        Me.GroupBox3.Controls.Add(Me.chkConfirmDisconnect)
        resources.ApplyResources(Me.GroupBox3, "GroupBox3")
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.TabStop = False
        '
        'Label12
        '
        resources.ApplyResources(Me.Label12, "Label12")
        Me.Label12.Name = "Label12"
        '
        'txtMaxTransfer
        '
        resources.ApplyResources(Me.txtMaxTransfer, "txtMaxTransfer")
        Me.txtMaxTransfer.Name = "txtMaxTransfer"
        '
        'Label11
        '
        resources.ApplyResources(Me.Label11, "Label11")
        Me.Label11.Name = "Label11"
        '
        'radUpload
        '
        resources.ApplyResources(Me.radUpload, "radUpload")
        Me.radUpload.Name = "radUpload"
        '
        'radOpenExecute
        '
        resources.ApplyResources(Me.radOpenExecute, "radOpenExecute")
        Me.radOpenExecute.Name = "radOpenExecute"
        '
        'txtMaxFileSize
        '
        Me.txtMaxFileSize.AcceptsReturn = True
        resources.ApplyResources(Me.txtMaxFileSize, "txtMaxFileSize")
        Me.txtMaxFileSize.Name = "txtMaxFileSize"
        '
        'Label10
        '
        resources.ApplyResources(Me.Label10, "Label10")
        Me.Label10.Name = "Label10"
        '
        'Label9
        '
        resources.ApplyResources(Me.Label9, "Label9")
        Me.Label9.Name = "Label9"
        '
        'Label8
        '
        resources.ApplyResources(Me.Label8, "Label8")
        Me.Label8.Name = "Label8"
        '
        'chkConfirmDisconnect
        '
        resources.ApplyResources(Me.chkConfirmDisconnect, "chkConfirmDisconnect")
        Me.chkConfirmDisconnect.Name = "chkConfirmDisconnect"
        '
        'FormConfig
        '
        resources.ApplyResources(Me, "$this")
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.butCancel)
        Me.Controls.Add(Me.butOK)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FormConfig"
        Me.ShowInTaskbar = False
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.panFirewall.ResumeLayout(False)
        Me.panFirewall.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private Sub butOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butOK.Click
        If chkUseProxy.Checked Then
            'Valider addresse firewall
            If txtFirewallAddress.Text = "" Then
                MsgBox(ResMan.GetString("FirewallEmptyError"), MsgBoxStyle.Exclamation, "")
                Exit Sub
            End If

            'Valider port
            If Not ValidatePort(txtFirewallPort.Text) Then
                MsgBox(ResMan.GetString("FirewallPortError"), MsgBoxStyle.Exclamation, "")
                Exit Sub
            End If

            'Le username et password peuvent être vides... donc on ne les valident pas!
        End If


        If radBinary.Checked Then
            g_ftpConfig.defTransferMode = Xceed.Ftp.RepresentationType.Binary 'XceedFtpLib.EXFRepresentationType.frtBinary
        Else
            g_ftpConfig.defTransferMode = Xceed.Ftp.RepresentationType.Ascii 'XceedFtpLib.EXFRepresentationType.frtASCII
        End If

        g_ftpConfig.colTextExt = New Collection()
        Dim i As Integer
        For i = 0 To lbTextExtensions.Items.Count - 1
            g_ftpConfig.colTextExt.Add(lbTextExtensions.Items(i))
        Next

        g_ftpConfig.useFirewall = chkUseProxy.Checked
        g_ftpConfig.firewallAddress = txtFirewallAddress.Text
        g_ftpConfig.firewallPort = CInt(txtFirewallPort.Text)
        g_ftpConfig.firewallUsername = txtUsername.Text
        g_ftpConfig.firewallPassword = txtPassword.Text

        g_ftpConfig.warningFileSize = CStr(txtMaxFileSize.Text)

        If chkConfirmDisconnect.Checked Then
            g_ftpConfig.confirmDisconnect = 1
        Else
            g_ftpConfig.confirmDisconnect = 0
        End If

        If radOpenExecute.Checked Then
            g_ftpConfig.openOnLocalDblClick = 1
        Else
            g_ftpConfig.openOnLocalDblClick = 0
        End If


        'If txtMaxTransfer.Text.Equals("") Then
        '    g_ftpConfig.nbTransferString = 1
        'Else
        '    g_ftpConfig.nbTransferString = txtMaxTransfer.Text
        'End If

        blnOkPressed = True
        Me.Hide()
    End Sub

    Private Sub butCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butCancel.Click
        blnOkPressed = False
        Me.Hide()
    End Sub

    Private Sub FormConfig_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If g_ftpConfig.defTransferMode = Xceed.Ftp.RepresentationType.Binary Then 'XceedFtpLib.EXFRepresentationType.frtBinary Then
            radBinary.Checked = True
        Else
            radText.Checked = True
        End If

        Dim i As Integer
        For i = 1 To g_ftpConfig.colTextExt.Count
            lbTextExtensions.Items.Add(g_ftpConfig.colTextExt(i))
        Next

        chkUseProxy.Checked = g_ftpConfig.useFirewall
        panFirewall.Enabled = g_ftpConfig.useFirewall
        txtFirewallAddress.Text = g_ftpConfig.firewallAddress
        txtFirewallPort.Text = CStr(g_ftpConfig.firewallPort)
        txtUsername.Text = g_ftpConfig.firewallUsername
        txtPassword.Text = g_ftpConfig.firewallPassword

        txtMaxFileSize.Text = CStr(g_ftpConfig.warningFileSize)
        chkConfirmDisconnect.Checked = g_ftpConfig.confirmDisconnect

        If g_ftpConfig.openOnLocalDblClick Then
            radOpenExecute.Checked = True
        Else
            radUpload.Checked = True
        End If

        If g_ftpConfig.nbTransferString Is Nothing Then
            txtMaxTransfer.Text = 1
        Else
            txtMaxTransfer.Text = g_ftpConfig.nbTransferString
        End If


    End Sub

    Private Sub butAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butAdd.Click
        Dim ext As String
        ext = InputBox(ResMan.GetString("AddingNewTextExtension"), ResMan.GetString("AddingNewTextExtensionTitle"))
        If ext <> "" Then
            lbTextExtensions.Items.Add(ext)
        End If
    End Sub

    Private Sub butRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butRemove.Click
        If lbTextExtensions.SelectedIndex = -1 Then
            MsgBox(ResMan.GetString("NoItemSelection"), MsgBoxStyle.Exclamation, "")
            Exit Sub
        End If

        lbTextExtensions.Items.RemoveAt(lbTextExtensions.SelectedIndex)
    End Sub

    Private Sub HelpDlg()
        m_frmmain.OpenHelp(3)
    End Sub

    Private Sub ButHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        HelpDlg()
    End Sub

    Private Sub FormRegister_HelpRequested(ByVal sender As Object, ByVal hlpevent As System.Windows.Forms.HelpEventArgs) Handles MyBase.HelpRequested
        HelpDlg()
    End Sub

    Protected Overrides Function ProcessDialogKey(ByVal keyData As System.Windows.Forms.Keys) As Boolean
        If keyData = Keys.Escape Then
            butCancel_Click(Nothing, Nothing)
            Return True
        ElseIf keyData = Keys.Return Then
            butOK_Click(Nothing, Nothing)
            Return True
        Else
            Return MyBase.ProcessDialogKey(keyData)
        End If
    End Function

    Private Sub TextBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtMaxTransfer.KeyPress

        '97 - 122 = Ascii codes for simple letters
        '65 - 90  = Ascii codes for capital letters
        '48 - 57  = Ascii codes for numbers

        If Asc(e.KeyChar) <> 8 Then
            If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
                e.Handled = True
            End If
        End If

    End Sub

    Private Sub TextBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtMaxTransfer.KeyUp
        Select Case e.KeyCode
            Case Keys.Enter
            Case Keys.Delete
                Exit Sub
        End Select
        Dim intValue As Integer
        If Not Integer.TryParse(txtMaxTransfer.Text, intValue) OrElse intValue < 1 OrElse intValue > 10 Then
            If Not txtMaxTransfer.Text.Equals("") Then
                MessageBox.Show("Please Enter a Number from 1 to 10")
                txtMaxTransfer.Text = 1
            End If
        End If
    End Sub

    Private Sub chkUseProxy_CheckedChanged(sender As Object, e As EventArgs) Handles chkUseProxy.CheckedChanged
        panFirewall.Enabled = chkUseProxy.Checked
    End Sub
End Class