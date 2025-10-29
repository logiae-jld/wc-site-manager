Public Class FormTransferLog
    Inherits System.Windows.Forms.Form
    Private m_frmmain As FormMain

#Region " Windows Form Designer generated code "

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
    Friend WithEvents lvwLog As System.Windows.Forms.ListView
    Public WithEvents ColumnHeader1 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader2 As System.Windows.Forms.ColumnHeader
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents ButHelp As System.Windows.Forms.Button
    Friend WithEvents butClose As System.Windows.Forms.Button
    Friend WithEvents butRetryAll As System.Windows.Forms.Button
    Friend WithEvents butRetrySelected As System.Windows.Forms.Button
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormTransferLog))
        Me.lvwLog = New System.Windows.Forms.ListView()
        Me.ColumnHeader1 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader2 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.ButHelp = New System.Windows.Forms.Button()
        Me.butClose = New System.Windows.Forms.Button()
        Me.butRetryAll = New System.Windows.Forms.Button()
        Me.butRetrySelected = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Panel1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'lvwLog
        '
        resources.ApplyResources(Me.lvwLog, "lvwLog")
        Me.lvwLog.CausesValidation = False
        Me.lvwLog.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader1, Me.ColumnHeader2})
        Me.lvwLog.FullRowSelect = True
        Me.lvwLog.HideSelection = False
        Me.lvwLog.Name = "lvwLog"
        Me.lvwLog.UseCompatibleStateImageBehavior = False
        Me.lvwLog.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader1
        '
        resources.ApplyResources(Me.ColumnHeader1, "ColumnHeader1")
        '
        'ColumnHeader2
        '
        resources.ApplyResources(Me.ColumnHeader2, "ColumnHeader2")
        '
        'Panel1
        '
        resources.ApplyResources(Me.Panel1, "Panel1")
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Name = "Panel1"
        '
        'Label1
        '
        resources.ApplyResources(Me.Label1, "Label1")
        Me.Label1.Name = "Label1"
        '
        'Panel3
        '
        resources.ApplyResources(Me.Panel3, "Panel3")
        Me.Panel3.Controls.Add(Me.ButHelp)
        Me.Panel3.Controls.Add(Me.butClose)
        Me.Panel3.Controls.Add(Me.butRetryAll)
        Me.Panel3.Controls.Add(Me.butRetrySelected)
        Me.Panel3.Name = "Panel3"
        '
        'ButHelp
        '
        resources.ApplyResources(Me.ButHelp, "ButHelp")
        Me.ButHelp.Name = "ButHelp"
        '
        'butClose
        '
        resources.ApplyResources(Me.butClose, "butClose")
        Me.butClose.Name = "butClose"
        '
        'butRetryAll
        '
        resources.ApplyResources(Me.butRetryAll, "butRetryAll")
        Me.butRetryAll.Name = "butRetryAll"
        '
        'butRetrySelected
        '
        resources.ApplyResources(Me.butRetrySelected, "butRetrySelected")
        Me.butRetrySelected.Name = "butRetrySelected"
        '
        'Panel2
        '
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Controls.Add(Me.Panel3)
        Me.Panel2.Name = "Panel2"
        '
        'FormTransferLog
        '
        resources.ApplyResources(Me, "$this")
        Me.Controls.Add(Me.lvwLog)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "FormTransferLog"
        Me.Panel1.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private m_colFailed As New Collection()
    Private m_retriesCollection As New Collection()

    Friend Sub PushDirEntry(ByRef de As Globals.DirEntry, ByVal errorMsg As String)
        m_colFailed.Add(de)

        If de.dType <> Globals.DirEntryType.DET_DIRECTORY Then
            Dim lvi As ListViewItem
            lvi = lvwLog.Items.Add(de.filename)
            lvi.SubItems.Add(Replace(errorMsg, vbCrLf, ""))
            lvi.Tag = de
        End If
    End Sub

    Public Sub clear()
        m_colFailed.Clear()
        m_retriesCollection.Clear()
        lvwLog.Items.Clear()
    End Sub

    Public ReadOnly Property ShowRequired() As Boolean
        Get
            'On présente la fenêtre seulement si y'a des fichiers. On peut pas vraiment
            'savoir si les répertoires sont des vraies erreurs ou des fauses erreurs
            'ex: le répertoire existe déjà!
            Dim i As Integer
            For i = 1 To m_colFailed.Count
                Dim de As DirEntry
                de = m_colFailed(i)
                If de.dType = Globals.DirEntryType.DET_FILE Then Return True
            Next
            Return False
        End Get
    End Property

    Public ReadOnly Property RetriesCollection() As Collection
        Get
            Return m_retriesCollection
        End Get
    End Property

    Private Sub butRetryAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butRetryAll.Click
        For Each de As DirEntry In m_colFailed
            m_retriesCollection.Add(de)
        Next
        Me.Hide()
    End Sub

    Private Sub butRetrySelected_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butRetrySelected.Click
        Dim i As Integer
        Dim de As DirEntry

        'On retry tous les répertoires, au cas ou
        For i = 1 To m_colFailed.Count
            de = m_colFailed(i)
            If de.dType = Globals.DirEntryType.DET_DIRECTORY Then
                m_retriesCollection.Add(de)
            End If
        Next

        'On ajoute les sélections de l'usager
        For i = 0 To lvwLog.Items.Count - 1
            If lvwLog.Items(i).Selected Then
                de = lvwLog.Items(i).Tag
                m_retriesCollection.Add(de)
            End If
        Next
        Me.Hide()
    End Sub

    Private Sub butClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butClose.Click
        Me.Hide()
    End Sub

    Private Sub lvwLog_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lvwLog.SelectedIndexChanged
        butRetrySelected.Enabled = CBool(lvwLog.SelectedIndices.Count >= 1)
    End Sub

    Private Sub HelpDlg()
        m_frmmain.OpenHelp(8)
    End Sub

    Private Sub ButHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButHelp.Click
        HelpDlg()
    End Sub

    Private Sub FormTransfertLog_HelpRequested(ByVal sender As Object, ByVal hlpevent As System.Windows.Forms.HelpEventArgs) Handles MyBase.HelpRequested
        HelpDlg()
    End Sub
End Class