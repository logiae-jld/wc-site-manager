Imports System.IO
Imports System.Threading.Thread
Imports System.Runtime.InteropServices

Imports LMFTPUtilWRP

Public Class FormProgress
    Inherits System.Windows.Forms.Form

#Region " Windows Form Designer generated code "

    Dim m_frmMain As FormMain

    Public Sub New(ByRef frmMain As FormMain)
        MyBase.New()

        m_frmMain = frmMain

        'This call is required by the Windows Form Designer.
        InitializeComponent()
        'listFileTransfer = New nListView
        'Add any initialization after the InitializeComponent() call
        Dim closeWhenDone As Integer
        closeWhenDone = CInt(GetSetting("LMSOFT FTP Site Manager", "Config", "CloseWhenDone", "0"))
        chkCloseWhenDone.Checked = closeWhenDone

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
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents pbCurrent As System.Windows.Forms.ProgressBar
    Friend WithEvents pbAll As System.Windows.Forms.ProgressBar
    Friend WithEvents lblCurrentBytes As System.Windows.Forms.Label
    Friend WithEvents lblCurrentTime As System.Windows.Forms.Label
    Friend WithEvents lblAllTime As System.Windows.Forms.Label
    Friend WithEvents lblAllBytes As System.Windows.Forms.Label
    Friend WithEvents lblAllFiles As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents lblCurrentSpeed As System.Windows.Forms.Label
    Friend WithEvents lblAvgSpeed As System.Windows.Forms.Label
    Friend WithEvents chkCloseWhenDone As System.Windows.Forms.CheckBox
    Friend WithEvents butAbort As System.Windows.Forms.Button
    Friend WithEvents ButClose As System.Windows.Forms.Button
    Friend WithEvents listFileTransfer As nListView
    Friend WithEvents columnName As System.Windows.Forms.ColumnHeader
    Friend WithEvents columnSource As System.Windows.Forms.ColumnHeader
    Friend WithEvents columnDestination As System.Windows.Forms.ColumnHeader
    Friend WithEvents columnSize As System.Windows.Forms.ColumnHeader
    Friend WithEvents columnStatus As System.Windows.Forms.ColumnHeader
    Friend WithEvents lblFilename As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormProgress))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblFilename = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lblCurrentTime = New System.Windows.Forms.Label()
        Me.lblCurrentBytes = New System.Windows.Forms.Label()
        Me.pbCurrent = New System.Windows.Forms.ProgressBar()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lblAllFiles = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.lblAllTime = New System.Windows.Forms.Label()
        Me.lblAllBytes = New System.Windows.Forms.Label()
        Me.pbAll = New System.Windows.Forms.ProgressBar()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.butAbort = New System.Windows.Forms.Button()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.lblAvgSpeed = New System.Windows.Forms.Label()
        Me.lblCurrentSpeed = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.chkCloseWhenDone = New System.Windows.Forms.CheckBox()
        Me.ButClose = New System.Windows.Forms.Button()
        Me.listFileTransfer = New FTPSiteManager3.nListView()
        Me.columnName = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.columnSource = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.columnDestination = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.columnSize = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.columnStatus = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        resources.ApplyResources(Me.GroupBox1, "GroupBox1")
        Me.GroupBox1.Controls.Add(Me.lblFilename)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.lblCurrentTime)
        Me.GroupBox1.Controls.Add(Me.lblCurrentBytes)
        Me.GroupBox1.Controls.Add(Me.pbCurrent)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.TabStop = False
        '
        'lblFilename
        '
        resources.ApplyResources(Me.lblFilename, "lblFilename")
        Me.lblFilename.Name = "lblFilename"
        '
        'Label5
        '
        resources.ApplyResources(Me.Label5, "Label5")
        Me.Label5.Name = "Label5"
        '
        'lblCurrentTime
        '
        resources.ApplyResources(Me.lblCurrentTime, "lblCurrentTime")
        Me.lblCurrentTime.Name = "lblCurrentTime"
        '
        'lblCurrentBytes
        '
        resources.ApplyResources(Me.lblCurrentBytes, "lblCurrentBytes")
        Me.lblCurrentBytes.Name = "lblCurrentBytes"
        '
        'pbCurrent
        '
        resources.ApplyResources(Me.pbCurrent, "pbCurrent")
        Me.pbCurrent.Name = "pbCurrent"
        Me.pbCurrent.Value = 25
        '
        'Label2
        '
        resources.ApplyResources(Me.Label2, "Label2")
        Me.Label2.Name = "Label2"
        '
        'Label1
        '
        resources.ApplyResources(Me.Label1, "Label1")
        Me.Label1.Name = "Label1"
        '
        'GroupBox2
        '
        resources.ApplyResources(Me.GroupBox2, "GroupBox2")
        Me.GroupBox2.Controls.Add(Me.lblAllFiles)
        Me.GroupBox2.Controls.Add(Me.Label9)
        Me.GroupBox2.Controls.Add(Me.lblAllTime)
        Me.GroupBox2.Controls.Add(Me.lblAllBytes)
        Me.GroupBox2.Controls.Add(Me.pbAll)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.TabStop = False
        '
        'lblAllFiles
        '
        resources.ApplyResources(Me.lblAllFiles, "lblAllFiles")
        Me.lblAllFiles.Name = "lblAllFiles"
        '
        'Label9
        '
        resources.ApplyResources(Me.Label9, "Label9")
        Me.Label9.Name = "Label9"
        '
        'lblAllTime
        '
        resources.ApplyResources(Me.lblAllTime, "lblAllTime")
        Me.lblAllTime.Name = "lblAllTime"
        '
        'lblAllBytes
        '
        resources.ApplyResources(Me.lblAllBytes, "lblAllBytes")
        Me.lblAllBytes.Name = "lblAllBytes"
        '
        'pbAll
        '
        resources.ApplyResources(Me.pbAll, "pbAll")
        Me.pbAll.Name = "pbAll"
        Me.pbAll.Value = 75
        '
        'Label3
        '
        resources.ApplyResources(Me.Label3, "Label3")
        Me.Label3.Name = "Label3"
        '
        'Label4
        '
        resources.ApplyResources(Me.Label4, "Label4")
        Me.Label4.Name = "Label4"
        '
        'butAbort
        '
        resources.ApplyResources(Me.butAbort, "butAbort")
        Me.butAbort.Name = "butAbort"
        '
        'GroupBox3
        '
        resources.ApplyResources(Me.GroupBox3, "GroupBox3")
        Me.GroupBox3.Controls.Add(Me.lblAvgSpeed)
        Me.GroupBox3.Controls.Add(Me.lblCurrentSpeed)
        Me.GroupBox3.Controls.Add(Me.Label7)
        Me.GroupBox3.Controls.Add(Me.Label6)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.TabStop = False
        '
        'lblAvgSpeed
        '
        resources.ApplyResources(Me.lblAvgSpeed, "lblAvgSpeed")
        Me.lblAvgSpeed.Name = "lblAvgSpeed"
        '
        'lblCurrentSpeed
        '
        resources.ApplyResources(Me.lblCurrentSpeed, "lblCurrentSpeed")
        Me.lblCurrentSpeed.Name = "lblCurrentSpeed"
        '
        'Label7
        '
        resources.ApplyResources(Me.Label7, "Label7")
        Me.Label7.Name = "Label7"
        '
        'Label6
        '
        resources.ApplyResources(Me.Label6, "Label6")
        Me.Label6.Name = "Label6"
        '
        'chkCloseWhenDone
        '
        resources.ApplyResources(Me.chkCloseWhenDone, "chkCloseWhenDone")
        Me.chkCloseWhenDone.Name = "chkCloseWhenDone"
        '
        'ButClose
        '
        resources.ApplyResources(Me.ButClose, "ButClose")
        Me.ButClose.Name = "ButClose"
        Me.ButClose.TabStop = False
        '
        'listFileTransfer
        '
        resources.ApplyResources(Me.listFileTransfer, "listFileTransfer")
        Me.listFileTransfer.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.columnName, Me.columnSource, Me.columnDestination, Me.columnSize, Me.columnStatus})
        Me.listFileTransfer.Name = "listFileTransfer"
        Me.listFileTransfer.UseCompatibleStateImageBehavior = False
        Me.listFileTransfer.View = System.Windows.Forms.View.Details
        '
        'columnName
        '
        resources.ApplyResources(Me.columnName, "columnName")
        '
        'columnSource
        '
        resources.ApplyResources(Me.columnSource, "columnSource")
        '
        'columnDestination
        '
        resources.ApplyResources(Me.columnDestination, "columnDestination")
        '
        'columnSize
        '
        resources.ApplyResources(Me.columnSize, "columnSize")
        '
        'columnStatus
        '
        resources.ApplyResources(Me.columnStatus, "columnStatus")
        '
        'FormProgress
        '
        resources.ApplyResources(Me, "$this")
        Me.Controls.Add(Me.listFileTransfer)
        Me.Controls.Add(Me.chkCloseWhenDone)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.butAbort)
        Me.Controls.Add(Me.ButClose)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.Name = "FormProgress"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private m_complete As Boolean = False
    Public Enum Actions
        Download
        Upload
        Execute
    End Enum
    Public action As Actions

    Public Property TransferComplete() As Boolean
        Get
            TransferComplete = m_complete
        End Get
        Set(ByVal Value As Boolean)
            m_complete = Value
            If Value Then
                'On laisse la fenêtre ouverte, mais on modifie le look un peu et on update les
                'champs lorsque approprié
                'blFilename.ForeColor.FromArgb(0, 100, 0)
                'lblFilename.DefaultFont
                lblFilename.ForeColor = Color.FromArgb(0, 100, 0)
                lblFilename.Font = New Font(Control.DefaultFont, FontStyle.Bold)
                lblFilename.Text = ResMan.GetString("TransferComplete")

                butAbort.Visible = False
                ButClose.Visible = True

                lblCurrentSpeed.Text = "0 " + ResMan.GetString("KBS")
                lblAllTime.Text = "0 " + ResMan.GetString("Hours") + "  " + "0 " + ResMan.GetString("Minutes") + "  0 " + ResMan.GetString("Seconds")
                lblCurrentTime.Text = "0 " + ResMan.GetString("Hours") + "  " + "0 " + ResMan.GetString("Minutes") + "  0 " + ResMan.GetString("Seconds")

                pbAll.Value = pbAll.Maximum
                pbCurrent.Value = pbCurrent.Maximum

                m_complete = True

                If chkCloseWhenDone.Checked Then
                    'L'usager a demandé à fermer la fenêtre automatiquement
                    Dim progrebar(listFileTransfer.Items.Count - 1) As ProgressBar
                    Dim i As Integer = 1
                    For Each bar As ProgressBar In progrebar
                        listFileTransfer.RemoveProgressBar("Progressbar" & i)
                        i += 1
                    Next
                    Me.Hide()
                    Exit Property
                End If
            Else
                'lblFilename.ForeColor.FromArgb(0, 0, 0)
                'lblFilename.DefaultFont
                lblFilename.ForeColor = Color.FromArgb(0, 0, 0)
                lblFilename.Font = Control.DefaultFont
                butAbort.Visible = True
                ButClose.Visible = False
            End If
        End Set
    End Property

    Private Sub butAbort_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butAbort.Click
        If m_complete Then
            'Le transfert est complété alors on ferme tout simplement
            Me.Hide()
            listFileTransfer.removeAllBars()
        Else
            'Si l'usager abort, on ferme la fenêtre
            If m_frmMain.AbortFtpOperation(True) Then
                Me.Hide()
                listFileTransfer.removeAllBars()
            End If
        End If
    End Sub

    Private Sub FormProgress_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If e.CloseReason = CloseReason.UserClosing Then
            e.Cancel = True
            If Me.Visible Then
                butAbort_Click(Nothing, Nothing)
            End If
        End If
    End Sub

    Private Sub ButClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButClose.Click
        Me.Hide()
        listFileTransfer.removeAllBars()
    End Sub

    Private Sub chkCloseWhenDone_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkCloseWhenDone.CheckedChanged
        If chkCloseWhenDone.Checked Then
            SaveSetting("LMSOFT FTP Site Manager", "Config", "CloseWhenDone", 1)
        Else
            SaveSetting("LMSOFT FTP Site Manager", "Config", "CloseWhenDone", 0)
        End If
    End Sub

    Private Sub lblFilename_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblFilename.TextChanged
        GroupBox1.Refresh()
    End Sub

    Private Sub GroupBox1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles GroupBox1.Paint
        'lblFilename.Visible = False
        Dim fmt As New StringFormat(StringFormatFlags.NoWrap)
        fmt.Trimming = StringTrimming.EllipsisPath
        e.Graphics.DrawString(ExtractFilename(lblFilename.Text), lblFilename.Font, New System.Drawing.SolidBrush(lblFilename.ForeColor), New RectangleF(lblFilename.Left, lblFilename.Top, lblFilename.Width, lblFilename.Height), fmt)
    End Sub

    Public Function ExtractFilename(filepath As String) As String
        ' If path ends with a "\", it's a path only so return String.Empty. 
        If filepath.Trim().EndsWith("\") Then Return String.Empty

        ' Determine where last backslash is. 
        Dim position As Integer = filepath.LastIndexOf("\"c)
        ' If there is no backslash, assume that this is a filename. 
        If position = -1 Then
            ' Determine whether file exists in the current directory. 
            If File.Exists(Environment.CurrentDirectory + Path.DirectorySeparatorChar + filepath) Then
                Return filepath
            Else
                Return String.Empty
            End If
        Else
            ' Determine whether file exists using filepath. 
            If File.Exists(filepath) Then
                ' Return filename without file path. 
                Return filepath.Substring(position + 1)
            Else
                Return String.Empty
            End If
        End If
    End Function

    Public Delegate Sub RefreshProgressBarValueDelegate(ByVal ProgressBarObject As System.Windows.Forms.ProgressBar)
    Public Sub RefreshProgressBarValue(ByVal ProgressBarObject As System.Windows.Forms.ProgressBar)
        If ProgressBarObject.InvokeRequired Then
            Dim dlg As New RefreshProgressBarValueDelegate(AddressOf RefreshProgressBarValue)
            ProgressBarObject.Invoke(dlg, New Object() {ProgressBarObject})
        Else
            ProgressBarObject.Refresh()
        End If
    End Sub


    Public Delegate Sub getlistfileTransferItemsDelegate()
    Function getlistFileTransferItems() As nListView.ListViewItemCollection
        If listFileTransfer.InvokeRequired Then
            Dim dlg As New getlistfileTransferItemsDelegate(AddressOf getlistFileTransferItems)
            Return listFileTransfer.Invoke(dlg)
        Else
            Return listFileTransfer.Items
        End If
    End Function
    Public Sub updateProgressBar(i As Short, filename As String)
        For q As Integer = 1 To col2.Count - 1
            Dim de As DirEntry
            de = col2(q - 1)
            If de.filename = filename Then
                listFileTransfer.UpdateProgressBar("Progressbar" & q, i)
                'RefreshProgressBarValue(listFileTransfer.getPB("Progressbar" & q))
            End If
        Next
    End Sub
    Public Sub resetProgressBar(i As Integer)
        For q As Integer = 1 To col2.Count - 1
            Dim de As DirEntry
            de = col2(q - 1)
            listFileTransfer.UpdateProgressBar("Progressbar" & q, i)
            RefreshProgressBarValue(listFileTransfer.getPB("Progressbar" & q))
        Next
    End Sub

    Private Sub Form1_Shown(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Me.Visible Then
            RefreshList()

            For i As Integer = 1 To listFileTransfer.Items.Count
                listFileTransfer.AddProgressBar("Progressbar" & i, i - 1, 4)
            Next

            n = listFileTransfer.Items.Count
            ReDim col2(n)
            Dim j As Integer = 0
            For Each lvi As ListViewItem In listFileTransfer.Items
                col2(j) = lvi.Tag
                j += 1
            Next
        End If
    End Sub
    Dim n As Integer
    Dim col2() As DirEntry
    Private relativeLocalPath As String
    Private pathProject As String = ""
    Private Function GetFileType(ByVal filename As String) As String
        '********************************************
        '   First step : Extract file extension
        '********************************************

        'Split the filename using .
        Dim parts() As String
        parts = filename.Split(".")

        'If no parts are produced, then there's no extension --- exit
        If UBound(parts) = 0 Then
            Return ResMan.GetString("File")
        End If

        'Add a . and put in lowercase
        Dim extension As String
        extension = "." + LCase(parts(UBound(parts)))


        '********************************************
        '   Second step : Find the entry for this
        '                 extension
        '********************************************

        'Open the base key for this extension
        Dim keyBase As Microsoft.Win32.RegistryKey
        keyBase = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey(extension, False)

        'If key could not be open, exit
        If keyBase Is Nothing Then
            Dim buf As String
            buf = ResMan.GetString("UnknownExtension")
            buf = buf.Replace("ZZZ", UCase(Mid(extension, 2)))
            Return buf
        End If


        '********************************************
        '   Fift step : Find the real key associated
        '               with this file extension
        '********************************************

        'Get the "real" key name
        Dim keyName As String
        keyName = keyBase.GetValue(vbNullString)
        If keyName = vbNullString Then
            Dim buf As String
            buf = ResMan.GetString("UnknownExtension")
            buf = buf.Replace("ZZZ", UCase(extension))
            Return Mid(buf, 2) 'enleve le .
        End If

        'Open the key
        Dim keyEx As Microsoft.Win32.RegistryKey
        keyEx = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey(keyName, False)

        'If we can't open it, no other option but to crash and burn...
        If keyEx Is Nothing Then Return Nothing

        'Extract the file type (text shown in Explorer...)
        Return keyEx.GetValue(vbNullString)
    End Function
    Private m_iconExtractor As CLMSystem = New CLMSystem
    Private Enum IMAGE_INDEXES
        IMG_DESKTOP = 0
        IMG_MY_DOCUMENTS = 1
        IMG_MY_COMPUTER = 2
        IMG_FOLDER = 3
        IMG_CONNECTION = 4
    End Enum
    Dim colExtensions As New Collection
    Dim imgIconsSmall As New ImageList
    Dim imgIconsLarge As New ImageList
    Private Function GetLocalBitmap(ByVal de As DirEntry, ByRef displayName As String, ByVal remote As Boolean) As Integer
        'TODO:  On va devoir flusher les EXE/Shortcuts des fois sinon ils vont s'accumuler
        '       Pas urgent par contre...

        Dim fname As String
        If remote Then
            fname = de.filename
        Else
            fname = de.fullpath
        End If

        'Traite les cas spéciaux
        If de.dType = Globals.DirEntryType.DET_DESKTOP Then
            If Not remote Then displayName = de.filename
            Return IMAGE_INDEXES.IMG_DESKTOP
        ElseIf de.dType = Globals.DirEntryType.DET_MY_DOCUMENTS Then
            If Not remote Then displayName = de.filename
            Return IMAGE_INDEXES.IMG_MY_DOCUMENTS
        ElseIf de.dType = Globals.DirEntryType.DET_MY_COMPUTER Then
            If Not remote Then displayName = de.filename
            Return IMAGE_INDEXES.IMG_MY_COMPUTER
        ElseIf de.dType = Globals.DirEntryType.DET_DIRECTORY Then
            If Not remote Then displayName = de.filename
            Return IMAGE_INDEXES.IMG_FOLDER
        End If

        'Trouve de l'info sur le fichier
        Dim finfo As New System.IO.FileInfo(fname)

        'Déternine la clé pour colExtensions
        Dim key As String
        Select Case finfo.Extension.ToUpper()
            Case ""
                key = "<NONE>"
            Case ".EXE"
                key = fname
            Case ".LNK"
                key = fname
            Case Else
                key = finfo.Extension.ToUpper()
        End Select
        If de.dType = Globals.DirEntryType.DET_DRIVE Then key = fname

        'Check si on l'a déjà dans la liste
        Dim index As Integer = -1
        Try
            index = colExtensions(key)
        Catch
        End Try

        'Si on l'a trouvé, on sort
        If index <> -1 Then
            '(En remote on utilise pas displayName...)
            If Not remote Then
                'Sort le nom seulement
                m_iconExtractor.GetDisplayNameFromFilename(fname, displayName)
            End If

            Return index
        End If

        'Small icon
        Dim hBitmap As Int32
        If remote Then
            m_iconExtractor.GetIconFromName(fname, False, hBitmap)
        Else
            m_iconExtractor.GetIconFromFilename(fname, False, hBitmap, displayName)
        End If
        imgIconsSmall.Images.Add(Image.FromHbitmap(New IntPtr(hBitmap)))
        m_iconExtractor.DeleteBitmap(hBitmap)

        'Large icon
        If remote Then
            m_iconExtractor.GetIconFromName(fname, True, hBitmap)
        Else
            m_iconExtractor.GetIconFromFilename(fname, True, hBitmap, displayName)
        End If
        imgIconsLarge.Images.Add(Image.FromHbitmap(New IntPtr(hBitmap)))
        m_iconExtractor.DeleteBitmap(hBitmap)

        'Ajoute à la collection d'extensions
        colExtensions.Add(imgIconsSmall.Images.Count - 1, key)

        'Retourne le nouveau index
        Return imgIconsSmall.Images.Count - 1
    End Function
    Dim permanentDisplayNames(2) As String 'Desktop / My Documents / My Computer
    Public Sub RefreshList()
        listFileTransfer.Items.Clear()
        listFileTransfer.removeAllBars()

        If imgIconsSmall.Images.Count = 0 Then InitBitmaps()
        Dim i As Integer
        Dim lvi As ListViewItem
        Dim de As DirEntry

        Dim files As New Collection
        files = m_frmMain.getcolFilestoTransfer
        For i = 1 To files.Count
            de = files(i)
            If de.dType <> DirEntryType.DET_DIRECTORY Then
                'Trouve le displayName et l'icone
                Dim displayName As String = ""
                Dim indexImage As Integer
                If action = Actions.Upload Then
                    indexImage = GetLocalBitmap(de, displayName, False)
                Else
                    indexImage = GetLocalBitmap(de, displayName, True)
                End If
                'Ajoute l'item dans le listview
                lvi = New ListViewItem(de.filename.Substring(de.filename.LastIndexOf("\") + 1), indexImage)

                'if download inverse
                If action <> Actions.Upload Then
                    'Source
                    Dim currentFolder As String = m_frmMain.multiXceed.GetCurrentFolder()
                    If currentFolder <> "/" Then
                        currentFolder &= "/"
                    End If
                    lvi.SubItems.Add(currentFolder & de.filename.Replace("\", "/"))

                    'Destination
                    lvi.SubItems.Add(m_frmMain.GetLocalDirectory() & de.filename)
                Else
                    'Source
                    lvi.SubItems.Add(de.fullpath)

                    'Destination
                    Dim currentFolder As String = m_frmMain.multiXceed.GetCurrentFolder()
                    If currentFolder <> "/" Then
                        currentFolder &= "/"
                    End If
                    lvi.SubItems.Add(currentFolder & de.filename.Replace("\", "/"))
                End If

                'Size
                If de.dType = DirEntryType.DET_DIRECTORY Then
                    lvi.SubItems.Add("")
                ElseIf de.dType = DirEntryType.DET_FILE Then
                    lvi.SubItems.Add(FormatBigNum((de.lSize / 1024) + 0.5) + " " + ResMan.GetString("KB"))
                End If

                'Status
                lvi.SubItems.Add("")

                'Tag
                lvi.Tag = de

                listFileTransfer.Items.Add(lvi)
            End If
        Next

        listFileTransfer.ListViewItemSorter = Nothing
    End Sub
    Public Sub InitBitmaps()
        Dim whatever As String = ""
        If imgIconsSmall.Images.Count > 0 Then Exit Sub

        'LOAD PERMANENT SMALL AND LARGE ICONS
        imgIconsSmall.ColorDepth = ColorDepth.Depth32Bit
        imgIconsSmall.ImageSize = New Size(16, 16)
        imgIconsSmall.TransparentColor = Color.FromArgb(255, 255, 255)

        imgIconsLarge.ColorDepth = ColorDepth.Depth32Bit
        imgIconsLarge.ImageSize = New Size(32, 32)
        imgIconsLarge.TransparentColor = Color.FromArgb(255, 255, 255)

        Dim hBitmap As Int32

        'DESKTOP
        m_iconExtractor.GetIconFromCLSID(0, False, hBitmap, permanentDisplayNames(IMAGE_INDEXES.IMG_DESKTOP))
        imgIconsSmall.Images.Add(Image.FromHbitmap(New IntPtr(hBitmap)))
        m_iconExtractor.DeleteBitmap(hBitmap)

        m_iconExtractor.GetIconFromCLSID(0, True, hBitmap, permanentDisplayNames(IMAGE_INDEXES.IMG_DESKTOP))
        imgIconsLarge.Images.Add(Image.FromHbitmap(New IntPtr(hBitmap)))
        m_iconExtractor.DeleteBitmap(hBitmap)

        'MY DOCUMENTS
        m_iconExtractor.GetIconFromCLSID(5, False, hBitmap, permanentDisplayNames(IMAGE_INDEXES.IMG_MY_DOCUMENTS))
        imgIconsSmall.Images.Add(Image.FromHbitmap(New IntPtr(hBitmap)))
        m_iconExtractor.DeleteBitmap(hBitmap)

        m_iconExtractor.GetIconFromCLSID(5, True, hBitmap, permanentDisplayNames(IMAGE_INDEXES.IMG_MY_DOCUMENTS))
        imgIconsLarge.Images.Add(Image.FromHbitmap(New IntPtr(hBitmap)))
        m_iconExtractor.DeleteBitmap(hBitmap)


        'MY COMPUTER
        m_iconExtractor.GetIconFromCLSID(17, False, hBitmap, permanentDisplayNames(IMAGE_INDEXES.IMG_MY_COMPUTER))
        imgIconsSmall.Images.Add(Image.FromHbitmap(New IntPtr(hBitmap)))
        m_iconExtractor.DeleteBitmap(hBitmap)

        m_iconExtractor.GetIconFromCLSID(17, True, hBitmap, permanentDisplayNames(IMAGE_INDEXES.IMG_MY_COMPUTER))
        imgIconsLarge.Images.Add(Image.FromHbitmap(New IntPtr(hBitmap)))
        m_iconExtractor.DeleteBitmap(hBitmap)

        'FOLDER
        m_iconExtractor.GetIconFromFilename(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), False, hBitmap, whatever)
        imgIconsSmall.Images.Add(Image.FromHbitmap(New IntPtr(hBitmap)))
        m_iconExtractor.DeleteBitmap(hBitmap)

        m_iconExtractor.GetIconFromFilename(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), True, hBitmap, whatever)
        imgIconsLarge.Images.Add(Image.FromHbitmap(New IntPtr(hBitmap)))
        m_iconExtractor.DeleteBitmap(hBitmap)

        'CONNEXION
        m_iconExtractor.GetIconFromCLSID(18, False, hBitmap, whatever)
        imgIconsSmall.Images.Add(Image.FromHbitmap(New IntPtr(hBitmap)))
        m_iconExtractor.DeleteBitmap(hBitmap)

        m_iconExtractor.GetIconFromCLSID(18, True, hBitmap, whatever)
        imgIconsLarge.Images.Add(Image.FromHbitmap(New IntPtr(hBitmap)))
        m_iconExtractor.DeleteBitmap(hBitmap)

        listFileTransfer.SmallImageList = imgIconsSmall
        listFileTransfer.LargeImageList = imgIconsLarge

    End Sub

    Private Async Sub FormProgress_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        If action = Actions.Download Then
            Await m_frmMain.StartDownload()
        ElseIf action = Actions.Upload Then
            Await m_frmMain.StartUpload()
        Else
            Await m_frmMain.StartExecute()
        End If
    End Sub
End Class