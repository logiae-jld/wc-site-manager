Public Class FormDeleteProgress
    Inherits System.Windows.Forms.Form

#Region " Windows Form Designer generated code "

    Dim m_frmMain As FormMain

    Public Sub New(ByRef frmMain As FormMain)
        MyBase.New()

        m_frmMain = frmMain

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
    Friend WithEvents butAbort As System.Windows.Forms.Button
    Friend WithEvents lblFile As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormDeleteProgress))
        Me.butAbort = New System.Windows.Forms.Button()
        Me.lblFile = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'butAbort
        '
        resources.ApplyResources(Me.butAbort, "butAbort")
        Me.butAbort.Name = "butAbort"
        '
        'lblFile
        '
        resources.ApplyResources(Me.lblFile, "lblFile")
        Me.lblFile.Name = "lblFile"
        '
        'FormDeleteProgress
        '
        resources.ApplyResources(Me, "$this")
        Me.Controls.Add(Me.lblFile)
        Me.Controls.Add(Me.butAbort)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FormDeleteProgress"
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private _col As Collection
    Private _olderThan As String
    Public Sub SetParameters(col As Collection, olderThan As String)
        _col = col
        _olderThan = olderThan
    End Sub

    Public Property DeleteComplete() As Boolean
        Get
            DeleteComplete = Me.Visible
        End Get
        Set(ByVal Value As Boolean)
            If Value Then
                Me.Hide()
            End If
        End Set
    End Property

    Private Sub butAbort_Click(sender As Object, e As EventArgs) Handles butAbort.Click
        m_frmMain.AbortFtpOperation(True)
    End Sub

    Private Async Sub FormDeleteProgress_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Await Threading.Tasks.Task.Run(Sub() m_frmMain.multiXceed.DeleteFiles(_col, _olderThan))
        Me.Hide()
    End Sub

    Private Sub FormDeleteProgress_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If e.CloseReason = CloseReason.UserClosing Then
            e.Cancel = True
            If Me.Visible Then
                butAbort_Click(Nothing, Nothing)
            End If
        End If
    End Sub
End Class
