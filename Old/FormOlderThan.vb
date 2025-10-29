Public Class FormOlderThan
    Inherits System.Windows.Forms.Form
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
    Friend WithEvents dtDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtTime As System.Windows.Forms.DateTimePicker
    Friend WithEvents ButHelp As System.Windows.Forms.Button
    Friend WithEvents butCancel As System.Windows.Forms.Button
    Friend WithEvents butOK As System.Windows.Forms.Button
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormOlderThan))
        Me.dtDate = New System.Windows.Forms.DateTimePicker()
        Me.dtTime = New System.Windows.Forms.DateTimePicker()
        Me.ButHelp = New System.Windows.Forms.Button()
        Me.butCancel = New System.Windows.Forms.Button()
        Me.butOK = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'dtDate
        '
        Me.dtDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        resources.ApplyResources(Me.dtDate, "dtDate")
        Me.dtDate.Name = "dtDate"
        Me.dtDate.Value = New Date(2001, 1, 11, 15, 56, 0, 0)
        '
        'dtTime
        '
        Me.dtTime.Format = System.Windows.Forms.DateTimePickerFormat.Time
        resources.ApplyResources(Me.dtTime, "dtTime")
        Me.dtTime.Name = "dtTime"
        Me.dtTime.ShowUpDown = True
        Me.dtTime.Value = New Date(2003, 6, 22, 13, 30, 12, 0)
        '
        'ButHelp
        '
        resources.ApplyResources(Me.ButHelp, "ButHelp")
        Me.ButHelp.Name = "ButHelp"
        '
        'butCancel
        '
        Me.butCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        resources.ApplyResources(Me.butCancel, "butCancel")
        Me.butCancel.Name = "butCancel"
        '
        'butOK
        '
        Me.butOK.DialogResult = System.Windows.Forms.DialogResult.Cancel
        resources.ApplyResources(Me.butOK, "butOK")
        Me.butOK.Name = "butOK"
        '
        'FormOlderThan
        '
        resources.ApplyResources(Me, "$this")
        Me.Controls.Add(Me.ButHelp)
        Me.Controls.Add(Me.butCancel)
        Me.Controls.Add(Me.butOK)
        Me.Controls.Add(Me.dtDate)
        Me.Controls.Add(Me.dtTime)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FormOlderThan"
        Me.ShowInTaskbar = False
        Me.ResumeLayout(False)

    End Sub

#End Region

    Public blnOkPressed As Boolean = False

    Private Sub FormOlderThan_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        dtDate.Value = Now()
        dtTime.Value = Now()
    End Sub

    Private Sub butOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butOK.Click
        blnOkPressed = True
        Me.Hide()
    End Sub

    Private Sub butCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butCancel.Click
        blnOkPressed = False
        Me.Hide()
    End Sub

    Private Sub HelpDlg()
        m_frmmain.OpenHelp(5)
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
