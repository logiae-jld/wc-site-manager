Public Class FormUploadSite
    Inherits System.Windows.Forms.Form

    Public blnOkPressed As Boolean = False
    Public m_frmmain As FormMain
    Friend WithEvents radNewerFiles As System.Windows.Forms.RadioButton

#Region " Windows Form Designer generated code "

    Public Sub New(ByVal frmmain As FormMain)
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call
        m_frmmain = frmmain
        txtSourceDir.Text = GetSetting("LMSOFT FTP Site Manager", "SiteUpload", "SrcDir")
        txtDestDir.Text = GetSetting("LMSOFT FTP Site Manager", "SiteUpload", "DestDir")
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
    Friend WithEvents butCancel As System.Windows.Forms.Button
    Friend WithEvents butOK As System.Windows.Forms.Button
    Friend WithEvents dtDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtTime As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents radAllFiles As System.Windows.Forms.RadioButton
    Friend WithEvents radByDateTime As System.Windows.Forms.RadioButton
    Friend WithEvents txtSourceDir As System.Windows.Forms.TextBox
    Friend WithEvents butBrowse As System.Windows.Forms.Button
    Friend WithEvents ButHelp As System.Windows.Forms.Button
    Friend WithEvents txtDestDir As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormUploadSite))
        Me.dtDate = New System.Windows.Forms.DateTimePicker()
        Me.butCancel = New System.Windows.Forms.Button()
        Me.butOK = New System.Windows.Forms.Button()
        Me.dtTime = New System.Windows.Forms.DateTimePicker()
        Me.radAllFiles = New System.Windows.Forms.RadioButton()
        Me.radByDateTime = New System.Windows.Forms.RadioButton()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtSourceDir = New System.Windows.Forms.TextBox()
        Me.butBrowse = New System.Windows.Forms.Button()
        Me.ButHelp = New System.Windows.Forms.Button()
        Me.txtDestDir = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.radNewerFiles = New System.Windows.Forms.RadioButton()
        Me.SuspendLayout()
        '
        'dtDate
        '
        resources.ApplyResources(Me.dtDate, "dtDate")
        Me.dtDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtDate.Name = "dtDate"
        Me.dtDate.Value = New Date(2001, 1, 11, 15, 56, 0, 0)
        '
        'butCancel
        '
        resources.ApplyResources(Me.butCancel, "butCancel")
        Me.butCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.butCancel.Name = "butCancel"
        '
        'butOK
        '
        resources.ApplyResources(Me.butOK, "butOK")
        Me.butOK.Name = "butOK"
        '
        'dtTime
        '
        resources.ApplyResources(Me.dtTime, "dtTime")
        Me.dtTime.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtTime.Name = "dtTime"
        Me.dtTime.ShowUpDown = True
        Me.dtTime.Value = New Date(2003, 6, 22, 13, 30, 12, 0)
        '
        'radAllFiles
        '
        resources.ApplyResources(Me.radAllFiles, "radAllFiles")
        Me.radAllFiles.Name = "radAllFiles"
        '
        'radByDateTime
        '
        resources.ApplyResources(Me.radByDateTime, "radByDateTime")
        Me.radByDateTime.Name = "radByDateTime"
        '
        'Label3
        '
        resources.ApplyResources(Me.Label3, "Label3")
        Me.Label3.Name = "Label3"
        '
        'txtSourceDir
        '
        resources.ApplyResources(Me.txtSourceDir, "txtSourceDir")
        Me.txtSourceDir.Name = "txtSourceDir"
        '
        'butBrowse
        '
        resources.ApplyResources(Me.butBrowse, "butBrowse")
        Me.butBrowse.Name = "butBrowse"
        '
        'ButHelp
        '
        resources.ApplyResources(Me.ButHelp, "ButHelp")
        Me.ButHelp.Name = "ButHelp"
        '
        'txtDestDir
        '
        resources.ApplyResources(Me.txtDestDir, "txtDestDir")
        Me.txtDestDir.Name = "txtDestDir"
        '
        'Label4
        '
        resources.ApplyResources(Me.Label4, "Label4")
        Me.Label4.Name = "Label4"
        '
        'radNewerFiles
        '
        resources.ApplyResources(Me.radNewerFiles, "radNewerFiles")
        Me.radNewerFiles.Checked = True
        Me.radNewerFiles.Name = "radNewerFiles"
        Me.radNewerFiles.TabStop = True
        Me.radNewerFiles.UseVisualStyleBackColor = True
        '
        'FormUploadSite
        '
        Me.AcceptButton = Me.butOK
        resources.ApplyResources(Me, "$this")
        Me.CancelButton = Me.butCancel
        Me.Controls.Add(Me.radNewerFiles)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtDestDir)
        Me.Controls.Add(Me.ButHelp)
        Me.Controls.Add(Me.butBrowse)
        Me.Controls.Add(Me.txtSourceDir)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.radByDateTime)
        Me.Controls.Add(Me.radAllFiles)
        Me.Controls.Add(Me.butCancel)
        Me.Controls.Add(Me.butOK)
        Me.Controls.Add(Me.dtDate)
        Me.Controls.Add(Me.dtTime)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FormUploadSite"
        Me.ShowInTaskbar = False
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Private Sub butOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butOK.Click
        If txtSourceDir.Text = "" Then
            MsgBox(ResMan.GetString("NoSourceDir"), MsgBoxStyle.Exclamation, "")
            Exit Sub
        End If

        'Validate source directory
        Dim dinfo As New System.IO.DirectoryInfo(txtSourceDir.Text)
        If Not dinfo.Exists Then
            MsgBox(ResMan.GetString("InvalidSourceDir"), MsgBoxStyle.Exclamation, "")
            Return
        End If

        SaveSetting("LMSOFT FTP Site Manager", "SiteUpload", "LastDate", Format(dtDate.Value, "yyyy-MM-dd 00:00:00"))
        SaveSetting("LMSOFT FTP Site Manager", "SiteUpload", "LastTime", Format(dtTime.Value, "2000-01-01 hh:mm:ss"))
        SaveSetting("LMSOFT FTP Site Manager", "SiteUpload", "SrcDir", txtSourceDir.Text)
        SaveSetting("LMSOFT FTP Site Manager", "SiteUpload", "DestDir", txtDestDir.Text)

        blnOkPressed = True
        Me.Hide()
    End Sub

    Private Sub butCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butCancel.Click
        blnOkPressed = False
        Me.Hide()
    End Sub

    Public Sub LoadPreviousDateTime()
        dtDate.Value = GetSetting("LMSOFT FTP Site Manager", "SiteUpload", "LastDate", Now())
        dtTime.Value = GetSetting("LMSOFT FTP Site Manager", "SiteUpload", "LastTime", Now())

        Dim dir As String
        dir = GetSetting("LMSOFT FTP Site Manager", "SiteUpload", "SrcDir", "")
        If dir <> "" Then txtSourceDir.Text = dir

        dir = GetSetting("LMSOFT FTP Site Manager", "SiteUpload", "DestDir", "")
        If dir <> "" Then txtDestDir.Text = dir
    End Sub

    Public Sub SetSourceDir(dir As String)
        txtSourceDir.Text = dir
    End Sub

    Private Sub butBrowse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butBrowse.Click
        Dim dialog As FolderDialog = New FolderDialog()
        Dim result As DialogResult = dialog.DisplayDialog("Select directory")

        txtSourceDir.Text = dialog.Path
    End Sub

    Private Sub radByDateTime_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radByDateTime.CheckedChanged
        dtDate.Enabled = radByDateTime.Checked
        dtTime.Enabled = radByDateTime.Checked
    End Sub

    Private Sub HelpDlg()
        m_frmmain.OpenHelp(4)
    End Sub

    Private Sub ButHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButHelp.Click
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
End Class