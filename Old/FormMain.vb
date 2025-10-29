Imports System.ComponentModel
Imports System.Globalization
Imports System.Runtime.InteropServices
Imports System.Collections.Generic
Imports System.Drawing.Drawing2D
Imports System.Threading
Imports System.Resources
Imports System.IO
Imports System.Drawing.Imaging
Imports Microsoft.Win32
Imports System.Threading.Tasks
Imports System.Text
Imports Xceed.Ftp
Imports LMFTPUtilWRP
Imports Elegant.Ui

Namespace Global.FTPSiteManager3
    Public Class FormMain
        Inherits Form
        Private m_iconExtractor As CLMSystem = New CLMSystem
        Private m_help As CLMSystem = m_iconExtractor

        'Form overrides dispose to clean up the component list.
        <DebuggerNonUserCode()>
        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            Try
                If disposing AndAlso components IsNot Nothing Then
                    components.Dispose()
                End If
            Finally
                MyBase.Dispose(disposing)
            End Try
        End Sub

        'Required by the Windows Form Designer
        Private components As IContainer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        <DebuggerStepThrough()>
        Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormMain))
            Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
            Me.ListView1 = New System.Windows.Forms.ListView()
            Me.ImageListBrowse = New System.Windows.Forms.ImageList(Me.components)
            Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
            Me.Panel8 = New System.Windows.Forms.Panel()
            Me.listLocal = New System.Windows.Forms.ListView()
            Me.ColumnLocalFile = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.ColumnLocalSize = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.ColumnLocalType = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.ColumnLocalDate = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.Panel1 = New System.Windows.Forms.Panel()
            Me.Panel6 = New System.Windows.Forms.Panel()
            Me.Panel4 = New System.Windows.Forms.Panel()
            Me.localViewStyle = New System.Windows.Forms.ComboBox()
            Me.butUpDirXP1 = New System.Windows.Forms.Button()
            Me.StatusBar1 = New Elegant.Ui.StatusBar()
            Me.StatusBarNotificationsArea1 = New Elegant.Ui.StatusBarNotificationsArea()
            Me.StatusBarPane2 = New Elegant.Ui.StatusBarPane()
            Me.LabelLocal = New Elegant.Ui.Label()
            Me.StatusBarControlsArea1 = New Elegant.Ui.StatusBarControlsArea()
            Me.StatusBarPane1 = New Elegant.Ui.StatusBarPane()
            Me.LabelNumberLocal = New Elegant.Ui.Label()
            Me.SplitContainer3 = New System.Windows.Forms.SplitContainer()
            Me.panelBtnsActionsXP = New System.Windows.Forms.Panel()
            Me.imgToolbars = New System.Windows.Forms.ImageList(Me.components)
            Me.Panel9 = New System.Windows.Forms.Panel()
            Me.listServer = New System.Windows.Forms.ListView()
            Me.ColumnServerFile = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.ColumnServerSize = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.ColumnServerType = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.ColumnServerDate = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.StatusBar2 = New Elegant.Ui.StatusBar()
            Me.StatusBarNotificationsArea2 = New Elegant.Ui.StatusBarNotificationsArea()
            Me.StatusBarPane4 = New Elegant.Ui.StatusBarPane()
            Me.LabelServer = New Elegant.Ui.Label()
            Me.StatusBarControlsArea2 = New Elegant.Ui.StatusBarControlsArea()
            Me.StatusBarPane3 = New Elegant.Ui.StatusBarPane()
            Me.LabelNumberServer = New Elegant.Ui.Label()
            Me.Panel3 = New System.Windows.Forms.Panel()
            Me.Panel7 = New System.Windows.Forms.Panel()
            Me.cboRemoteDir = New System.Windows.Forms.ComboBox()
            Me.Panel5 = New System.Windows.Forms.Panel()
            Me.serverViewStyle = New System.Windows.Forms.ComboBox()
            Me.butUpDirRemoteXP1 = New System.Windows.Forms.Button()
            Me.RibbonTabConnection = New Elegant.Ui.RibbonTabPage()
            Me.RibbonGroup1 = New Elegant.Ui.RibbonGroup()
            Me.boutonConnect = New Elegant.Ui.Button()
            Me.Separator3 = New Elegant.Ui.Separator()
            Me.boutonDisconnect = New Elegant.Ui.Button()
            Me.Separator1 = New Elegant.Ui.Separator()
            Me.boutonRemove = New Elegant.Ui.Button()
            Me.Separator2 = New Elegant.Ui.Separator()
            Me.boutonProperties = New Elegant.Ui.Button()
            Me.RibbonGroup12 = New Elegant.Ui.RibbonGroup()
            Me.boutonAdd = New Elegant.Ui.Button()
            Me.formFrameSkinner = New Elegant.Ui.FormFrameSkinner()
            Me.ApplicationMenu1 = New Elegant.Ui.ApplicationMenu(Me.components)
            Me.ToggleButton1 = New Elegant.Ui.ToggleButton()
            Me.RibbonFile = New Elegant.Ui.Ribbon()
            Me.BackstageView1 = New Elegant.Ui.BackstageView()
            Me.BackstageViewPage1 = New Elegant.Ui.BackstageViewPage()
            Me.ribTabControlOpen = New Elegant.Ui.TabControl()
            Me.TabPage1 = New Elegant.Ui.TabPage()
            Me.ListViewRecent = New System.Windows.Forms.ListView()
            Me.ImageListRecent = New System.Windows.Forms.ImageList(Me.components)
            Me.TabPage2 = New Elegant.Ui.TabPage()
            Me.Panel12 = New Elegant.Ui.Panel()
            Me.ribButOpenOK = New Elegant.Ui.Button()
            Me.RibbonTabTools = New Elegant.Ui.RibbonTabPage()
            Me.RibbonGroup13 = New Elegant.Ui.RibbonGroup()
            Me.butToggleSynchBrowsing = New Elegant.Ui.ToggleButton()
            Me.butToggleDirCompare = New Elegant.Ui.ToggleButton()
            Me.RibbonGroup8 = New Elegant.Ui.RibbonGroup()
            Me.Panel2 = New System.Windows.Forms.Panel()
            Me.searchText = New Elegant.Ui.TextBox()
            Me.Label2 = New Elegant.Ui.Label()
            Me.RibbonTabPage1 = New Elegant.Ui.RibbonTabPage()
            Me.RibbonGroup2 = New Elegant.Ui.RibbonGroup()
            Me.contextualBoutonUploadLocal = New Elegant.Ui.Button()
            Me.contextualBoutonRenameLocal = New Elegant.Ui.Button()
            Me.contextualBoutonDeleteLocal = New Elegant.Ui.Button()
            Me.contextualBoutonExecuteLocal = New Elegant.Ui.Button()
            Me.RibbonGroup4 = New Elegant.Ui.RibbonGroup()
            Me.contextualBoutonRefreshLocal = New Elegant.Ui.Button()
            Me.contextualBoutonCreateNewFolderLocal = New Elegant.Ui.Button()
            Me.RibbonGroup11 = New Elegant.Ui.RibbonGroup()
            Me.boutonUploadSite = New Elegant.Ui.Button()
            Me.UpdateLocalFilesButton = New Elegant.Ui.Button()
            Me.RibbonTabPage2 = New Elegant.Ui.RibbonTabPage()
            Me.RibbonGroup3 = New Elegant.Ui.RibbonGroup()
            Me.contextualBoutonDownloadServer = New Elegant.Ui.Button()
            Me.contextualBoutonRenameServer = New Elegant.Ui.Button()
            Me.contextualBoutonDeleteServer = New Elegant.Ui.Button()
            Me.contextualBoutonExecuteServer = New Elegant.Ui.Button()
            Me.RibbonGroup7 = New Elegant.Ui.RibbonGroup()
            Me.contextualBoutonRefreshServer = New Elegant.Ui.Button()
            Me.contextualBoutonCreateNewFolderServer = New Elegant.Ui.Button()
            Me.RibbonGroup6 = New Elegant.Ui.RibbonGroup()
            Me.AdvandcedDelete = New Elegant.Ui.Button()
            Me.UpdateServerFilesButton = New Elegant.Ui.Button()
            Me.RibbonTabPageOptions = New Elegant.Ui.RibbonTabPage()
            Me.RibbonGroup14 = New Elegant.Ui.RibbonGroup()
            Me.butOptions = New Elegant.Ui.Button()
            Me.butHelp = New Elegant.Ui.Button()
            Me.butAbout = New Elegant.Ui.Button()
            Me.ContextMenuExtenderProvider1 = New Elegant.Ui.ContextMenuExtenderProvider(Me.components)
            Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
            Me.mnuLocalFiles = New System.Windows.Forms.ContextMenuStrip(Me.components)
            Me.mnuServerFiles = New System.Windows.Forms.ContextMenuStrip(Me.components)
            Me.RibbonGroup10 = New Elegant.Ui.RibbonGroup()
            Me.RibbonGroup5 = New Elegant.Ui.RibbonGroup()
            Me.RibbonTabPageLocal = New Elegant.Ui.RibbonTabPage()
            Me.RibbonTabPageLocalServer = New Elegant.Ui.RibbonTabPage()
            Me.RibbonGroup9 = New Elegant.Ui.RibbonGroup()
            Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
            Me.Panel10 = New System.Windows.Forms.Panel()
            Me.BackstageViewSeparator3 = New Elegant.Ui.BackstageViewSeparator()
            Me.BackstageViewSeparator4 = New Elegant.Ui.BackstageViewSeparator()
            Me.ScreenTip1 = New Elegant.Ui.ScreenTip(Me.components)
            Me.TimerRemoteDrop = New System.Windows.Forms.Timer(Me.components)
            Me.UcExplorerBrowser1 = New FTPSiteManager3.UCExplorerBrowser()
            Me.LmSystemCombo1 = New FTPSiteManager3.LMSystemCombo()
            Me.butDownloadXP = New FTPSiteManager3.LMButtonXP()
            Me.butUploadXP = New FTPSiteManager3.LMButtonXP()
            CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SplitContainer2.Panel1.SuspendLayout()
            Me.SplitContainer2.Panel2.SuspendLayout()
            Me.SplitContainer2.SuspendLayout()
            CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SplitContainer1.Panel1.SuspendLayout()
            Me.SplitContainer1.Panel2.SuspendLayout()
            Me.SplitContainer1.SuspendLayout()
            Me.Panel8.SuspendLayout()
            Me.Panel1.SuspendLayout()
            Me.Panel6.SuspendLayout()
            Me.Panel4.SuspendLayout()
            Me.StatusBar1.SuspendLayout()
            Me.StatusBarNotificationsArea1.SuspendLayout()
            Me.StatusBarPane2.SuspendLayout()
            Me.StatusBarControlsArea1.SuspendLayout()
            Me.StatusBarPane1.SuspendLayout()
            CType(Me.SplitContainer3, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SplitContainer3.Panel1.SuspendLayout()
            Me.SplitContainer3.Panel2.SuspendLayout()
            Me.SplitContainer3.SuspendLayout()
            Me.panelBtnsActionsXP.SuspendLayout()
            Me.Panel9.SuspendLayout()
            Me.StatusBar2.SuspendLayout()
            Me.StatusBarNotificationsArea2.SuspendLayout()
            Me.StatusBarPane4.SuspendLayout()
            Me.StatusBarControlsArea2.SuspendLayout()
            Me.StatusBarPane3.SuspendLayout()
            Me.Panel3.SuspendLayout()
            Me.Panel7.SuspendLayout()
            Me.Panel5.SuspendLayout()
            CType(Me.RibbonTabConnection, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.RibbonTabConnection.SuspendLayout()
            CType(Me.RibbonGroup1, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.RibbonGroup1.SuspendLayout()
            CType(Me.RibbonGroup12, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.RibbonGroup12.SuspendLayout()
            CType(Me.ApplicationMenu1, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.RibbonFile, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.BackstageView1, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.BackstageViewPage1.SuspendLayout()
            CType(Me.ribTabControlOpen, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.TabPage1.SuspendLayout()
            Me.TabPage2.SuspendLayout()
            Me.Panel12.SuspendLayout()
            CType(Me.RibbonTabTools, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.RibbonTabTools.SuspendLayout()
            CType(Me.RibbonGroup13, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.RibbonGroup13.SuspendLayout()
            CType(Me.RibbonGroup8, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.RibbonGroup8.SuspendLayout()
            Me.Panel2.SuspendLayout()
            CType(Me.RibbonTabPage1, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.RibbonTabPage1.SuspendLayout()
            CType(Me.RibbonGroup2, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.RibbonGroup2.SuspendLayout()
            CType(Me.RibbonGroup4, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.RibbonGroup4.SuspendLayout()
            CType(Me.RibbonGroup11, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.RibbonGroup11.SuspendLayout()
            CType(Me.RibbonTabPage2, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.RibbonTabPage2.SuspendLayout()
            CType(Me.RibbonGroup3, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.RibbonGroup3.SuspendLayout()
            CType(Me.RibbonGroup7, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.RibbonGroup7.SuspendLayout()
            CType(Me.RibbonGroup6, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.RibbonGroup6.SuspendLayout()
            CType(Me.RibbonTabPageOptions, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.RibbonTabPageOptions.SuspendLayout()
            CType(Me.RibbonGroup14, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.RibbonGroup14.SuspendLayout()
            CType(Me.RibbonGroup10, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.RibbonGroup5, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.RibbonTabPageLocal, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.RibbonTabPageLocal.SuspendLayout()
            CType(Me.RibbonTabPageLocalServer, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.RibbonGroup9, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.Panel10.SuspendLayout()
            CType(Me.butDownloadXP, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.butUploadXP, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'SplitContainer2
            '
            Me.SplitContainer2.BackColor = System.Drawing.Color.AliceBlue
            resources.ApplyResources(Me.SplitContainer2, "SplitContainer2")
            Me.SplitContainer2.Name = "SplitContainer2"
            '
            'SplitContainer2.Panel1
            '
            Me.SplitContainer2.Panel1.Controls.Add(Me.UcExplorerBrowser1)
            '
            'SplitContainer2.Panel2
            '
            Me.SplitContainer2.Panel2.Controls.Add(Me.ListView1)
            '
            'ListView1
            '
            resources.ApplyResources(Me.ListView1, "ListView1")
            Me.ListView1.HideSelection = False
            Me.ListView1.LargeImageList = Me.ImageListBrowse
            Me.ListView1.MultiSelect = False
            Me.ListView1.Name = "ListView1"
            Me.ListView1.UseCompatibleStateImageBehavior = False
            '
            'ImageListBrowse
            '
            Me.ImageListBrowse.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit
            resources.ApplyResources(Me.ImageListBrowse, "ImageListBrowse")
            Me.ImageListBrowse.TransparentColor = System.Drawing.Color.Transparent
            '
            'SplitContainer1
            '
            resources.ApplyResources(Me.SplitContainer1, "SplitContainer1")
            Me.SplitContainer1.Name = "SplitContainer1"
            '
            'SplitContainer1.Panel1
            '
            Me.SplitContainer1.Panel1.Controls.Add(Me.Panel8)
            '
            'SplitContainer1.Panel2
            '
            Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer3)
            '
            'Panel8
            '
            Me.Panel8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.Panel8.Controls.Add(Me.listLocal)
            Me.Panel8.Controls.Add(Me.Panel1)
            Me.Panel8.Controls.Add(Me.StatusBar1)
            resources.ApplyResources(Me.Panel8, "Panel8")
            Me.Panel8.ForeColor = System.Drawing.SystemColors.ActiveCaption
            Me.Panel8.Name = "Panel8"
            '
            'listLocal
            '
            Me.listLocal.AllowColumnReorder = True
            Me.listLocal.AllowDrop = True
            Me.listLocal.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.listLocal.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnLocalFile, Me.ColumnLocalSize, Me.ColumnLocalType, Me.ColumnLocalDate})
            resources.ApplyResources(Me.listLocal, "listLocal")
            Me.listLocal.FullRowSelect = True
            Me.listLocal.LabelEdit = True
            Me.listLocal.Name = "listLocal"
            Me.listLocal.UseCompatibleStateImageBehavior = False
            Me.listLocal.View = System.Windows.Forms.View.Details
            '
            'ColumnLocalFile
            '
            resources.ApplyResources(Me.ColumnLocalFile, "ColumnLocalFile")
            '
            'ColumnLocalSize
            '
            resources.ApplyResources(Me.ColumnLocalSize, "ColumnLocalSize")
            '
            'ColumnLocalType
            '
            resources.ApplyResources(Me.ColumnLocalType, "ColumnLocalType")
            '
            'ColumnLocalDate
            '
            resources.ApplyResources(Me.ColumnLocalDate, "ColumnLocalDate")
            '
            'Panel1
            '
            Me.Panel1.Controls.Add(Me.Panel6)
            Me.Panel1.Controls.Add(Me.Panel4)
            resources.ApplyResources(Me.Panel1, "Panel1")
            Me.Panel1.Name = "Panel1"
            '
            'Panel6
            '
            Me.Panel6.Controls.Add(Me.LmSystemCombo1)
            resources.ApplyResources(Me.Panel6, "Panel6")
            Me.Panel6.Name = "Panel6"
            '
            'Panel4
            '
            Me.Panel4.Controls.Add(Me.localViewStyle)
            Me.Panel4.Controls.Add(Me.butUpDirXP1)
            resources.ApplyResources(Me.Panel4, "Panel4")
            Me.Panel4.Name = "Panel4"
            '
            'localViewStyle
            '
            Me.localViewStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.localViewStyle.FormattingEnabled = True
            Me.localViewStyle.Items.AddRange(New Object() {resources.GetString("localViewStyle.Items"), resources.GetString("localViewStyle.Items1"), resources.GetString("localViewStyle.Items2"), resources.GetString("localViewStyle.Items3")})
            resources.ApplyResources(Me.localViewStyle, "localViewStyle")
            Me.localViewStyle.Name = "localViewStyle"
            Me.ScreenTip1.GetScreenTip(Me.localViewStyle).Caption = resources.GetString("resource.Caption")
            Me.ScreenTip1.GetScreenTip(Me.localViewStyle).Text = resources.GetString("resource.Text")
            '
            'butUpDirXP1
            '
            resources.ApplyResources(Me.butUpDirXP1, "butUpDirXP1")
            Me.butUpDirXP1.Image = Global.FTPSiteManager3.register.arrowleft_16x16
            Me.butUpDirXP1.Name = "butUpDirXP1"
            Me.ScreenTip1.GetScreenTip(Me.butUpDirXP1).Caption = resources.GetString("resource.Caption1")
            Me.ScreenTip1.GetScreenTip(Me.butUpDirXP1).Text = resources.GetString("resource.Text1")
            Me.butUpDirXP1.UseVisualStyleBackColor = True
            '
            'StatusBar1
            '
            Me.StatusBar1.Controls.Add(Me.StatusBarNotificationsArea1)
            Me.StatusBar1.Controls.Add(Me.StatusBarControlsArea1)
            Me.StatusBar1.ControlsArea = Me.StatusBarControlsArea1
            resources.ApplyResources(Me.StatusBar1, "StatusBar1")
            Me.StatusBar1.IntegrateWithForm = False
            Me.StatusBar1.Name = "StatusBar1"
            Me.StatusBar1.NotificationsArea = Me.StatusBarNotificationsArea1
            '
            'StatusBarNotificationsArea1
            '
            Me.StatusBarNotificationsArea1.Controls.Add(Me.StatusBarPane2)
            resources.ApplyResources(Me.StatusBarNotificationsArea1, "StatusBarNotificationsArea1")
            Me.StatusBarNotificationsArea1.Name = "StatusBarNotificationsArea1"
            '
            'StatusBarPane2
            '
            Me.StatusBarPane2.Controls.Add(Me.LabelLocal)
            resources.ApplyResources(Me.StatusBarPane2, "StatusBarPane2")
            Me.StatusBarPane2.Name = "StatusBarPane2"
            '
            'LabelLocal
            '
            resources.ApplyResources(Me.LabelLocal, "LabelLocal")
            Me.LabelLocal.Name = "LabelLocal"
            '
            'StatusBarControlsArea1
            '
            Me.StatusBarControlsArea1.Controls.Add(Me.StatusBarPane1)
            resources.ApplyResources(Me.StatusBarControlsArea1, "StatusBarControlsArea1")
            Me.StatusBarControlsArea1.Name = "StatusBarControlsArea1"
            '
            'StatusBarPane1
            '
            Me.StatusBarPane1.Controls.Add(Me.LabelNumberLocal)
            resources.ApplyResources(Me.StatusBarPane1, "StatusBarPane1")
            Me.StatusBarPane1.Name = "StatusBarPane1"
            '
            'LabelNumberLocal
            '
            resources.ApplyResources(Me.LabelNumberLocal, "LabelNumberLocal")
            Me.LabelNumberLocal.Name = "LabelNumberLocal"
            '
            'SplitContainer3
            '
            resources.ApplyResources(Me.SplitContainer3, "SplitContainer3")
            Me.SplitContainer3.FixedPanel = System.Windows.Forms.FixedPanel.Panel1
            Me.SplitContainer3.Name = "SplitContainer3"
            '
            'SplitContainer3.Panel1
            '
            Me.SplitContainer3.Panel1.Controls.Add(Me.panelBtnsActionsXP)
            '
            'SplitContainer3.Panel2
            '
            Me.SplitContainer3.Panel2.Controls.Add(Me.Panel9)
            '
            'panelBtnsActionsXP
            '
            Me.panelBtnsActionsXP.Controls.Add(Me.butDownloadXP)
            Me.panelBtnsActionsXP.Controls.Add(Me.butUploadXP)
            resources.ApplyResources(Me.panelBtnsActionsXP, "panelBtnsActionsXP")
            Me.panelBtnsActionsXP.Name = "panelBtnsActionsXP"
            '
            'imgToolbars
            '
            Me.imgToolbars.ImageStream = CType(resources.GetObject("imgToolbars.ImageStream"), System.Windows.Forms.ImageListStreamer)
            Me.imgToolbars.TransparentColor = System.Drawing.Color.Fuchsia
            Me.imgToolbars.Images.SetKeyName(0, "")
            Me.imgToolbars.Images.SetKeyName(1, "")
            '
            'Panel9
            '
            Me.Panel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.Panel9.Controls.Add(Me.listServer)
            Me.Panel9.Controls.Add(Me.StatusBar2)
            Me.Panel9.Controls.Add(Me.Panel3)
            resources.ApplyResources(Me.Panel9, "Panel9")
            Me.Panel9.ForeColor = System.Drawing.Color.Transparent
            Me.Panel9.Name = "Panel9"
            '
            'listServer
            '
            Me.listServer.AllowColumnReorder = True
            Me.listServer.AllowDrop = True
            Me.listServer.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.listServer.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnServerFile, Me.ColumnServerSize, Me.ColumnServerType, Me.ColumnServerDate})
            resources.ApplyResources(Me.listServer, "listServer")
            Me.listServer.ForeColor = System.Drawing.SystemColors.WindowText
            Me.listServer.FullRowSelect = True
            Me.listServer.LabelEdit = True
            Me.listServer.Name = "listServer"
            Me.listServer.UseCompatibleStateImageBehavior = False
            Me.listServer.View = System.Windows.Forms.View.Details
            '
            'ColumnServerFile
            '
            resources.ApplyResources(Me.ColumnServerFile, "ColumnServerFile")
            '
            'ColumnServerSize
            '
            resources.ApplyResources(Me.ColumnServerSize, "ColumnServerSize")
            '
            'ColumnServerType
            '
            resources.ApplyResources(Me.ColumnServerType, "ColumnServerType")
            '
            'ColumnServerDate
            '
            resources.ApplyResources(Me.ColumnServerDate, "ColumnServerDate")
            '
            'StatusBar2
            '
            Me.StatusBar2.Controls.Add(Me.StatusBarNotificationsArea2)
            Me.StatusBar2.Controls.Add(Me.StatusBarControlsArea2)
            Me.StatusBar2.ControlsArea = Me.StatusBarControlsArea2
            resources.ApplyResources(Me.StatusBar2, "StatusBar2")
            Me.StatusBar2.IntegrateWithForm = False
            Me.StatusBar2.Name = "StatusBar2"
            Me.StatusBar2.NotificationsArea = Me.StatusBarNotificationsArea2
            '
            'StatusBarNotificationsArea2
            '
            Me.StatusBarNotificationsArea2.Controls.Add(Me.StatusBarPane4)
            resources.ApplyResources(Me.StatusBarNotificationsArea2, "StatusBarNotificationsArea2")
            Me.StatusBarNotificationsArea2.Name = "StatusBarNotificationsArea2"
            '
            'StatusBarPane4
            '
            Me.StatusBarPane4.Controls.Add(Me.LabelServer)
            resources.ApplyResources(Me.StatusBarPane4, "StatusBarPane4")
            Me.StatusBarPane4.Name = "StatusBarPane4"
            '
            'LabelServer
            '
            resources.ApplyResources(Me.LabelServer, "LabelServer")
            Me.LabelServer.Name = "LabelServer"
            '
            'StatusBarControlsArea2
            '
            Me.StatusBarControlsArea2.Controls.Add(Me.StatusBarPane3)
            resources.ApplyResources(Me.StatusBarControlsArea2, "StatusBarControlsArea2")
            Me.StatusBarControlsArea2.Name = "StatusBarControlsArea2"
            '
            'StatusBarPane3
            '
            Me.StatusBarPane3.Controls.Add(Me.LabelNumberServer)
            resources.ApplyResources(Me.StatusBarPane3, "StatusBarPane3")
            Me.StatusBarPane3.Name = "StatusBarPane3"
            '
            'LabelNumberServer
            '
            resources.ApplyResources(Me.LabelNumberServer, "LabelNumberServer")
            Me.LabelNumberServer.Name = "LabelNumberServer"
            '
            'Panel3
            '
            Me.Panel3.Controls.Add(Me.Panel7)
            Me.Panel3.Controls.Add(Me.Panel5)
            resources.ApplyResources(Me.Panel3, "Panel3")
            Me.Panel3.Name = "Panel3"
            '
            'Panel7
            '
            Me.Panel7.Controls.Add(Me.cboRemoteDir)
            resources.ApplyResources(Me.Panel7, "Panel7")
            Me.Panel7.Name = "Panel7"
            '
            'cboRemoteDir
            '
            resources.ApplyResources(Me.cboRemoteDir, "cboRemoteDir")
            Me.cboRemoteDir.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboRemoteDir.FormattingEnabled = True
            Me.cboRemoteDir.Items.AddRange(New Object() {resources.GetString("cboRemoteDir.Items")})
            Me.cboRemoteDir.Name = "cboRemoteDir"
            '
            'Panel5
            '
            Me.Panel5.Controls.Add(Me.serverViewStyle)
            Me.Panel5.Controls.Add(Me.butUpDirRemoteXP1)
            resources.ApplyResources(Me.Panel5, "Panel5")
            Me.Panel5.Name = "Panel5"
            '
            'serverViewStyle
            '
            Me.serverViewStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.serverViewStyle.FormattingEnabled = True
            Me.serverViewStyle.Items.AddRange(New Object() {resources.GetString("serverViewStyle.Items"), resources.GetString("serverViewStyle.Items1"), resources.GetString("serverViewStyle.Items2"), resources.GetString("serverViewStyle.Items3")})
            resources.ApplyResources(Me.serverViewStyle, "serverViewStyle")
            Me.serverViewStyle.Name = "serverViewStyle"
            Me.ScreenTip1.GetScreenTip(Me.serverViewStyle).Caption = resources.GetString("resource.Caption2")
            Me.ScreenTip1.GetScreenTip(Me.serverViewStyle).Text = resources.GetString("resource.Text2")
            '
            'butUpDirRemoteXP1
            '
            resources.ApplyResources(Me.butUpDirRemoteXP1, "butUpDirRemoteXP1")
            Me.butUpDirRemoteXP1.Image = Global.FTPSiteManager3.register.arrowleft_16x16
            Me.butUpDirRemoteXP1.Name = "butUpDirRemoteXP1"
            Me.ScreenTip1.GetScreenTip(Me.butUpDirRemoteXP1).Caption = resources.GetString("resource.Caption3")
            Me.ScreenTip1.GetScreenTip(Me.butUpDirRemoteXP1).Text = resources.GetString("resource.Text3")
            Me.butUpDirRemoteXP1.UseVisualStyleBackColor = True
            '
            'RibbonTabConnection
            '
            Me.RibbonTabConnection.Controls.Add(Me.RibbonGroup1)
            Me.RibbonTabConnection.Controls.Add(Me.RibbonGroup12)
            resources.ApplyResources(Me.RibbonTabConnection, "RibbonTabConnection")
            Me.RibbonTabConnection.KeyTip = "C"
            Me.RibbonTabConnection.Name = "RibbonTabConnection"
            '
            'RibbonGroup1
            '
            Me.RibbonGroup1.Controls.Add(Me.boutonConnect)
            Me.RibbonGroup1.Controls.Add(Me.Separator3)
            Me.RibbonGroup1.Controls.Add(Me.boutonDisconnect)
            Me.RibbonGroup1.Controls.Add(Me.Separator1)
            Me.RibbonGroup1.Controls.Add(Me.boutonRemove)
            Me.RibbonGroup1.Controls.Add(Me.Separator2)
            Me.RibbonGroup1.Controls.Add(Me.boutonProperties)
            resources.ApplyResources(Me.RibbonGroup1, "RibbonGroup1")
            Me.RibbonGroup1.Name = "RibbonGroup1"
            '
            'boutonConnect
            '
            resources.ApplyResources(Me.boutonConnect, "boutonConnect")
            Me.boutonConnect.CommandName = "Connect"
            Me.boutonConnect.Id = "c1b95b70-5cdf-405a-9f5b-900b8ff916a7"
            Me.boutonConnect.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.connect_32x32), New Elegant.Ui.ControlImage("Default", Global.FTPSiteManager3.register.connect_32x32)})
            Me.boutonConnect.Name = "boutonConnect"
            Me.boutonConnect.ScreenTip.Caption = resources.GetString("boutonConnect.ScreenTip.Caption")
            Me.boutonConnect.ScreenTip.Text = resources.GetString("boutonConnect.ScreenTip.Text")
            Me.boutonConnect.SmallImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.connect_16x16), New Elegant.Ui.ControlImage("Default", Global.FTPSiteManager3.register.connect_16x16)})
            Me.boutonConnect.TextAlign = System.Drawing.ContentAlignment.BottomCenter
            Me.ToolTip1.SetToolTip(Me.boutonConnect, resources.GetString("boutonConnect.ToolTip"))
            '
            'Separator3
            '
            Me.Separator3.Id = "03ed191c-664f-440a-a322-76d76a8e1bc3"
            resources.ApplyResources(Me.Separator3, "Separator3")
            Me.Separator3.Name = "Separator3"
            '
            'boutonDisconnect
            '
            Me.boutonDisconnect.CommandName = "Disconnect"
            Me.boutonDisconnect.Id = "e24e8c23-2c28-450b-ad46-54ae42a01557"
            Me.boutonDisconnect.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.disconnect_32x32), New Elegant.Ui.ControlImage("Default", Global.FTPSiteManager3.register.disconnect_32x32)})
            resources.ApplyResources(Me.boutonDisconnect, "boutonDisconnect")
            Me.boutonDisconnect.Name = "boutonDisconnect"
            Me.boutonDisconnect.ScreenTip.Caption = resources.GetString("boutonDisconnect.ScreenTip.Caption")
            Me.boutonDisconnect.ScreenTip.Text = resources.GetString("boutonDisconnect.ScreenTip.Text")
            Me.boutonDisconnect.SmallImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.disconnect_16x16), New Elegant.Ui.ControlImage("Default", Global.FTPSiteManager3.register.disconnect_16x16)})
            '
            'Separator1
            '
            Me.Separator1.Id = "009466ef-4c36-49cf-9b91-8bc65cf36ea0"
            resources.ApplyResources(Me.Separator1, "Separator1")
            Me.Separator1.Name = "Separator1"
            '
            'boutonRemove
            '
            Me.boutonRemove.Id = "596dcda1-7d97-4c3a-b114-4f505ed32ce9"
            Me.boutonRemove.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Default", Global.FTPSiteManager3.register.deleteconnexion_32x32), New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.deleteconnexion_32x32)})
            resources.ApplyResources(Me.boutonRemove, "boutonRemove")
            Me.boutonRemove.Name = "boutonRemove"
            Me.boutonRemove.ScreenTip.Caption = resources.GetString("boutonRemove.ScreenTip.Caption")
            Me.boutonRemove.ScreenTip.Text = resources.GetString("boutonRemove.ScreenTip.Text")
            '
            'Separator2
            '
            Me.Separator2.Id = "519627f4-0181-45ec-9149-4543336e8e0d"
            resources.ApplyResources(Me.Separator2, "Separator2")
            Me.Separator2.Name = "Separator2"
            '
            'boutonProperties
            '
            Me.boutonProperties.Id = "7e060cf7-df4b-4f38-9b4e-adf846151641"
            Me.boutonProperties.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Default", Global.FTPSiteManager3.register.propertiesconnexion_32x32), New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.propertiesconnexion_32x32)})
            resources.ApplyResources(Me.boutonProperties, "boutonProperties")
            Me.boutonProperties.Name = "boutonProperties"
            Me.boutonProperties.ScreenTip.Caption = resources.GetString("boutonProperties.ScreenTip.Caption")
            Me.boutonProperties.ScreenTip.Text = resources.GetString("boutonProperties.ScreenTip.Text")
            '
            'RibbonGroup12
            '
            Me.RibbonGroup12.Controls.Add(Me.boutonAdd)
            resources.ApplyResources(Me.RibbonGroup12, "RibbonGroup12")
            Me.RibbonGroup12.Name = "RibbonGroup12"
            '
            'boutonAdd
            '
            resources.ApplyResources(Me.boutonAdd, "boutonAdd")
            Me.boutonAdd.Id = "166e6f14-b8d0-4424-8043-24ab14304e1a"
            Me.boutonAdd.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Default", CType(resources.GetObject("boutonAdd.LargeImages.Images"), System.Drawing.Image)), New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.addconnexion_32x32)})
            Me.boutonAdd.Name = "boutonAdd"
            Me.boutonAdd.ScreenTip.Caption = resources.GetString("boutonAdd.ScreenTip.Caption")
            Me.boutonAdd.ScreenTip.Text = resources.GetString("boutonAdd.ScreenTip.Text")
            '
            'formFrameSkinner
            '
            Me.formFrameSkinner.Form = Me
            '
            'ApplicationMenu1
            '
            Me.ApplicationMenu1.ContentMinimumHeight = 0
            Me.ApplicationMenu1.KeepPopupsWithOffsetPlacementWithinPlacementArea = False
            Me.ApplicationMenu1.PlacementMode = Elegant.Ui.PopupPlacementMode.Bottom
            Me.ApplicationMenu1.Size = New System.Drawing.Size(100, 100)
            '
            'ToggleButton1
            '
            Me.ToggleButton1.Id = "9df325c9-5128-43bc-87b5-e719da0d378f"
            resources.ApplyResources(Me.ToggleButton1, "ToggleButton1")
            Me.ToggleButton1.Name = "ToggleButton1"
            '
            'RibbonFile
            '
            Me.RibbonFile.AllowRibbonContextMenu = False
            Me.RibbonFile.ApplicationButtonKeyTip = "F"
            Me.RibbonFile.ApplicationButtonStyle = Elegant.Ui.RibbonApplicationButtonStyle.Office2010Brown
            resources.ApplyResources(Me.RibbonFile, "RibbonFile")
            Me.RibbonFile.BackstageView = Me.BackstageView1
            Me.RibbonFile.CommandName = "Download"
            Me.RibbonFile.CurrentTabPage = Me.RibbonTabConnection
            Me.RibbonFile.FrequentlyAddedToQuickAccessToolbarControls.AddRange(New Elegant.Ui.Control() {Me.boutonDisconnect, Me.boutonConnect})
            Me.RibbonFile.Id = "06658fb4-de30-4993-877c-ff62ead4ee61"
            Me.RibbonFile.Name = "RibbonFile"
            Me.RibbonFile.QuickAccessToolbarCustomizationDialogEnabled = False
            Me.RibbonFile.QuickAccessToolbarCustomizationEnabled = False
            Me.RibbonFile.QuickAccessToolbarDropDownVisible = False
            Me.RibbonFile.TabPages.AddRange(New Elegant.Ui.RibbonTabPage() {Me.RibbonTabConnection, Me.RibbonTabTools, Me.RibbonTabPage1, Me.RibbonTabPage2, Me.RibbonTabPageOptions})
            '
            'BackstageView1
            '
            Me.BackstageView1.CurrentPage = Me.BackstageViewPage1
            Me.BackstageView1.Id = "026a1b05-3e07-4c62-b41c-91fcb21bc8a9"
            Me.BackstageView1.Items.AddRange(New System.Windows.Forms.Control() {Me.BackstageViewPage1})
            resources.ApplyResources(Me.BackstageView1, "BackstageView1")
            Me.BackstageView1.Name = "BackstageView1"
            Me.BackstageView1.NavigationBarMaximumWidth = 150
            Me.BackstageView1.NavigationBarMinimumWidth = 150
            Me.BackstageView1.Style = Elegant.Ui.BackstageViewStyle.Office2010Brown
            '
            'BackstageViewPage1
            '
            Me.BackstageViewPage1.Controls.Add(Me.ribTabControlOpen)
            Me.BackstageViewPage1.Controls.Add(Me.Panel12)
            resources.ApplyResources(Me.BackstageViewPage1, "BackstageViewPage1")
            Me.BackstageViewPage1.Name = "BackstageViewPage1"
            '
            'ribTabControlOpen
            '
            Me.ribTabControlOpen.BackColor = System.Drawing.Color.Transparent
            resources.ApplyResources(Me.ribTabControlOpen, "ribTabControlOpen")
            Me.ribTabControlOpen.ItemSize = New System.Drawing.Size(250, 40)
            Me.ribTabControlOpen.Name = "ribTabControlOpen"
            Me.ribTabControlOpen.SelectedTabPage = Me.TabPage1
            Me.ribTabControlOpen.TabImageDisplayMode = Elegant.Ui.TabImageDisplayMode.None
            Me.ribTabControlOpen.TabMeasureMode = Elegant.Ui.TabMeasureMode.Fixed
            Me.ribTabControlOpen.TabPages.AddRange(New Elegant.Ui.TabPage() {Me.TabPage1, Me.TabPage2})
            '
            'TabPage1
            '
            Me.TabPage1.ActiveControl = Nothing
            Me.TabPage1.Controls.Add(Me.ListViewRecent)
            Me.TabPage1.KeyTip = Nothing
            Me.TabPage1.Name = "TabPage1"
            resources.ApplyResources(Me.TabPage1, "TabPage1")
            '
            'ListViewRecent
            '
            resources.ApplyResources(Me.ListViewRecent, "ListViewRecent")
            Me.ListViewRecent.HideSelection = False
            Me.ListViewRecent.LargeImageList = Me.ImageListRecent
            Me.ListViewRecent.MultiSelect = False
            Me.ListViewRecent.Name = "ListViewRecent"
            Me.ListViewRecent.UseCompatibleStateImageBehavior = False
            '
            'ImageListRecent
            '
            Me.ImageListRecent.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit
            resources.ApplyResources(Me.ImageListRecent, "ImageListRecent")
            Me.ImageListRecent.TransparentColor = System.Drawing.Color.Transparent
            '
            'TabPage2
            '
            Me.TabPage2.ActiveControl = Nothing
            Me.TabPage2.Controls.Add(Me.SplitContainer2)
            Me.TabPage2.KeyTip = Nothing
            Me.TabPage2.Name = "TabPage2"
            resources.ApplyResources(Me.TabPage2, "TabPage2")
            '
            'Panel12
            '
            Me.Panel12.BackColor = System.Drawing.Color.AliceBlue
            Me.Panel12.Controls.Add(Me.ribButOpenOK)
            resources.ApplyResources(Me.Panel12, "Panel12")
            Me.Panel12.Name = "Panel12"
            '
            'ribButOpenOK
            '
            Me.ribButOpenOK.Id = "d781e4f8-eb2c-4073-ab51-38147a26cd09"
            resources.ApplyResources(Me.ribButOpenOK, "ribButOpenOK")
            Me.ribButOpenOK.Name = "ribButOpenOK"
            '
            'RibbonTabTools
            '
            Me.RibbonTabTools.Controls.Add(Me.RibbonGroup13)
            Me.RibbonTabTools.Controls.Add(Me.RibbonGroup8)
            resources.ApplyResources(Me.RibbonTabTools, "RibbonTabTools")
            Me.RibbonTabTools.KeyTip = "T"
            Me.RibbonTabTools.Name = "RibbonTabTools"
            '
            'RibbonGroup13
            '
            Me.RibbonGroup13.Controls.Add(Me.butToggleSynchBrowsing)
            Me.RibbonGroup13.Controls.Add(Me.butToggleDirCompare)
            resources.ApplyResources(Me.RibbonGroup13, "RibbonGroup13")
            Me.RibbonGroup13.Name = "RibbonGroup13"
            '
            'butToggleSynchBrowsing
            '
            Me.butToggleSynchBrowsing.Id = "655c3876-e671-4d0c-be5b-b49dabebf4f9"
            Me.butToggleSynchBrowsing.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.about_32x321)})
            resources.ApplyResources(Me.butToggleSynchBrowsing, "butToggleSynchBrowsing")
            Me.butToggleSynchBrowsing.Name = "butToggleSynchBrowsing"
            '
            'butToggleDirCompare
            '
            Me.butToggleDirCompare.Id = "71870f07-c0ad-4b29-a93f-1d4348ee1d94"
            Me.butToggleDirCompare.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.about_32x322)})
            resources.ApplyResources(Me.butToggleDirCompare, "butToggleDirCompare")
            Me.butToggleDirCompare.Name = "butToggleDirCompare"
            '
            'RibbonGroup8
            '
            Me.RibbonGroup8.Controls.Add(Me.Panel2)
            resources.ApplyResources(Me.RibbonGroup8, "RibbonGroup8")
            Me.RibbonGroup8.Name = "RibbonGroup8"
            '
            'Panel2
            '
            Me.Panel2.BackColor = System.Drawing.Color.Transparent
            Me.Panel2.Controls.Add(Me.searchText)
            Me.Panel2.Controls.Add(Me.Label2)
            resources.ApplyResources(Me.Panel2, "Panel2")
            Me.Panel2.Name = "Panel2"
            '
            'searchText
            '
            Me.searchText.CommandName = ""
            Me.searchText.Id = "ce36b5cd-7852-4fd3-a22b-20d3122b908b"
            resources.ApplyResources(Me.searchText, "searchText")
            Me.searchText.Name = "searchText"
            Me.searchText.ScreenTip.Caption = resources.GetString("searchText.ScreenTip.Caption")
            Me.searchText.ScreenTip.Text = resources.GetString("searchText.ScreenTip.Text")
            Me.searchText.TextEditorWidth = 139
            '
            'Label2
            '
            resources.ApplyResources(Me.Label2, "Label2")
            Me.Label2.Name = "Label2"
            '
            'RibbonTabPage1
            '
            Me.RibbonTabPage1.Controls.Add(Me.RibbonGroup2)
            Me.RibbonTabPage1.Controls.Add(Me.RibbonGroup4)
            Me.RibbonTabPage1.Controls.Add(Me.RibbonGroup11)
            resources.ApplyResources(Me.RibbonTabPage1, "RibbonTabPage1")
            Me.RibbonTabPage1.KeyTip = Nothing
            Me.RibbonTabPage1.Name = "RibbonTabPage1"
            '
            'RibbonGroup2
            '
            Me.RibbonGroup2.Controls.Add(Me.contextualBoutonUploadLocal)
            Me.RibbonGroup2.Controls.Add(Me.contextualBoutonRenameLocal)
            Me.RibbonGroup2.Controls.Add(Me.contextualBoutonDeleteLocal)
            Me.RibbonGroup2.Controls.Add(Me.contextualBoutonExecuteLocal)
            resources.ApplyResources(Me.RibbonGroup2, "RibbonGroup2")
            Me.RibbonGroup2.Name = "RibbonGroup2"
            '
            'contextualBoutonUploadLocal
            '
            resources.ApplyResources(Me.contextualBoutonUploadLocal, "contextualBoutonUploadLocal")
            Me.contextualBoutonUploadLocal.CommandName = "Upload"
            Me.contextualBoutonUploadLocal.Id = "70f0c392-47d4-4145-baeb-2330650e4f72"
            Me.contextualBoutonUploadLocal.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.fileupload_32x32)})
            Me.contextualBoutonUploadLocal.Name = "contextualBoutonUploadLocal"
            Me.contextualBoutonUploadLocal.ScreenTip.Caption = resources.GetString("contextualBoutonUploadLocal.ScreenTip.Caption")
            Me.contextualBoutonUploadLocal.ScreenTip.Text = resources.GetString("contextualBoutonUploadLocal.ScreenTip.Text")
            Me.contextualBoutonUploadLocal.SmallImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.fileupload_16x16), New Elegant.Ui.ControlImage("Default", Global.FTPSiteManager3.register.fileupload_16x16)})
            '
            'contextualBoutonRenameLocal
            '
            Me.contextualBoutonRenameLocal.Id = "61f83fbe-ecfd-41cf-b9e2-61ed9813772b"
            Me.contextualBoutonRenameLocal.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", CType(resources.GetObject("contextualBoutonRenameLocal.LargeImages.Images"), System.Drawing.Image))})
            resources.ApplyResources(Me.contextualBoutonRenameLocal, "contextualBoutonRenameLocal")
            Me.contextualBoutonRenameLocal.Name = "contextualBoutonRenameLocal"
            Me.contextualBoutonRenameLocal.ScreenTip.Caption = resources.GetString("contextualBoutonRenameLocal.ScreenTip.Caption")
            Me.contextualBoutonRenameLocal.ScreenTip.Text = resources.GetString("contextualBoutonRenameLocal.ScreenTip.Text")
            Me.contextualBoutonRenameLocal.SmallImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.filerename_16x16), New Elegant.Ui.ControlImage("Default", Global.FTPSiteManager3.register.filerename_16x16)})
            '
            'contextualBoutonDeleteLocal
            '
            resources.ApplyResources(Me.contextualBoutonDeleteLocal, "contextualBoutonDeleteLocal")
            Me.contextualBoutonDeleteLocal.Id = "83d89ca9-87d9-415d-a09a-fbe937bf1424"
            Me.contextualBoutonDeleteLocal.InformativenessFixedLevel = "Elegant.Ui.RibbonGroupButtonInformativenessLevel:LargeImageWithText"
            Me.contextualBoutonDeleteLocal.InformativenessMinimumLevel = "Elegant.Ui.RibbonGroupButtonInformativenessLevel:LargeImageWithText"
            Me.contextualBoutonDeleteLocal.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", CType(resources.GetObject("contextualBoutonDeleteLocal.LargeImages.Images"), System.Drawing.Image))})
            Me.contextualBoutonDeleteLocal.Name = "contextualBoutonDeleteLocal"
            Me.contextualBoutonDeleteLocal.ScreenTip.Caption = resources.GetString("contextualBoutonDeleteLocal.ScreenTip.Caption")
            Me.contextualBoutonDeleteLocal.ScreenTip.Text = resources.GetString("contextualBoutonDeleteLocal.ScreenTip.Text")
            Me.contextualBoutonDeleteLocal.SmallImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.filedelete_16x16), New Elegant.Ui.ControlImage("Default", Global.FTPSiteManager3.register.filedelete_16x16)})
            '
            'contextualBoutonExecuteLocal
            '
            Me.contextualBoutonExecuteLocal.Id = "a7c0a685-b1c1-45de-a9a5-83f5b20d63b2"
            Me.contextualBoutonExecuteLocal.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.fileexecute_32x32)})
            resources.ApplyResources(Me.contextualBoutonExecuteLocal, "contextualBoutonExecuteLocal")
            Me.contextualBoutonExecuteLocal.Name = "contextualBoutonExecuteLocal"
            Me.contextualBoutonExecuteLocal.ScreenTip.Caption = resources.GetString("contextualBoutonExecuteLocal.ScreenTip.Caption")
            Me.contextualBoutonExecuteLocal.ScreenTip.Text = resources.GetString("contextualBoutonExecuteLocal.ScreenTip.Text")
            Me.contextualBoutonExecuteLocal.SmallImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Default", Global.FTPSiteManager3.register.fileexecute_16x16), New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.fileexecute_16x16)})
            '
            'RibbonGroup4
            '
            Me.RibbonGroup4.Controls.Add(Me.contextualBoutonRefreshLocal)
            Me.RibbonGroup4.Controls.Add(Me.contextualBoutonCreateNewFolderLocal)
            resources.ApplyResources(Me.RibbonGroup4, "RibbonGroup4")
            Me.RibbonGroup4.Name = "RibbonGroup4"
            '
            'contextualBoutonRefreshLocal
            '
            resources.ApplyResources(Me.contextualBoutonRefreshLocal, "contextualBoutonRefreshLocal")
            Me.contextualBoutonRefreshLocal.Id = "8d927781-e0ae-4bc4-b690-ef7a5f6cbc96"
            Me.contextualBoutonRefreshLocal.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.file_refresh_32x32)})
            Me.contextualBoutonRefreshLocal.Name = "contextualBoutonRefreshLocal"
            Me.contextualBoutonRefreshLocal.ScreenTip.Caption = resources.GetString("contextualBoutonRefreshLocal.ScreenTip.Caption")
            Me.contextualBoutonRefreshLocal.ScreenTip.Text = resources.GetString("contextualBoutonRefreshLocal.ScreenTip.Text")
            Me.contextualBoutonRefreshLocal.SmallImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.refresh_16x16), New Elegant.Ui.ControlImage("Default", Global.FTPSiteManager3.register.refresh_16x16)})
            '
            'contextualBoutonCreateNewFolderLocal
            '
            resources.ApplyResources(Me.contextualBoutonCreateNewFolderLocal, "contextualBoutonCreateNewFolderLocal")
            Me.contextualBoutonCreateNewFolderLocal.Id = "ac96f51b-523b-4a9e-b5a5-c3020dae34e7"
            Me.contextualBoutonCreateNewFolderLocal.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", CType(resources.GetObject("contextualBoutonCreateNewFolderLocal.LargeImages.Images"), System.Drawing.Image))})
            Me.contextualBoutonCreateNewFolderLocal.Name = "contextualBoutonCreateNewFolderLocal"
            Me.contextualBoutonCreateNewFolderLocal.ScreenTip.Caption = resources.GetString("contextualBoutonCreateNewFolderLocal.ScreenTip.Caption")
            Me.contextualBoutonCreateNewFolderLocal.ScreenTip.Text = resources.GetString("contextualBoutonCreateNewFolderLocal.ScreenTip.Text")
            Me.contextualBoutonCreateNewFolderLocal.SmallImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.filefolder_16x16), New Elegant.Ui.ControlImage("Default", Global.FTPSiteManager3.register.filefolder_16x16)})
            '
            'RibbonGroup11
            '
            Me.RibbonGroup11.Controls.Add(Me.boutonUploadSite)
            Me.RibbonGroup11.Controls.Add(Me.UpdateLocalFilesButton)
            resources.ApplyResources(Me.RibbonGroup11, "RibbonGroup11")
            Me.RibbonGroup11.Name = "RibbonGroup11"
            '
            'boutonUploadSite
            '
            Me.boutonUploadSite.Id = "91eb98fd-ace3-4db0-88a5-809b02f84dc2"
            Me.boutonUploadSite.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Default", Global.FTPSiteManager3.register.uploadsite_32x32), New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.uploadsite_32x32)})
            resources.ApplyResources(Me.boutonUploadSite, "boutonUploadSite")
            Me.boutonUploadSite.Name = "boutonUploadSite"
            Me.boutonUploadSite.ScreenTip.Caption = resources.GetString("boutonUploadSite.ScreenTip.Caption")
            Me.boutonUploadSite.ScreenTip.Text = resources.GetString("boutonUploadSite.ScreenTip.Text")
            '
            'UpdateLocalFilesButton
            '
            Me.UpdateLocalFilesButton.Id = "969c9a99-b34b-4d02-965c-b00a292f2fbd"
            Me.UpdateLocalFilesButton.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.updatelocalerfile_32x32), New Elegant.Ui.ControlImage("Default", Global.FTPSiteManager3.register.updatelocalerfile_32x32)})
            resources.ApplyResources(Me.UpdateLocalFilesButton, "UpdateLocalFilesButton")
            Me.UpdateLocalFilesButton.Name = "UpdateLocalFilesButton"
            Me.UpdateLocalFilesButton.ScreenTip.Caption = resources.GetString("UpdateLocalFilesButton.ScreenTip.Caption")
            Me.UpdateLocalFilesButton.ScreenTip.Text = resources.GetString("UpdateLocalFilesButton.ScreenTip.Text")
            Me.UpdateLocalFilesButton.SmallImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.updatelocalerfile_16x16), New Elegant.Ui.ControlImage("Default", Global.FTPSiteManager3.register.updatelocalerfile_16x16)})
            '
            'RibbonTabPage2
            '
            Me.RibbonTabPage2.Controls.Add(Me.RibbonGroup3)
            Me.RibbonTabPage2.Controls.Add(Me.RibbonGroup7)
            Me.RibbonTabPage2.Controls.Add(Me.RibbonGroup6)
            resources.ApplyResources(Me.RibbonTabPage2, "RibbonTabPage2")
            Me.RibbonTabPage2.KeyTip = Nothing
            Me.RibbonTabPage2.Name = "RibbonTabPage2"
            '
            'RibbonGroup3
            '
            Me.RibbonGroup3.Controls.Add(Me.contextualBoutonDownloadServer)
            Me.RibbonGroup3.Controls.Add(Me.contextualBoutonRenameServer)
            Me.RibbonGroup3.Controls.Add(Me.contextualBoutonDeleteServer)
            Me.RibbonGroup3.Controls.Add(Me.contextualBoutonExecuteServer)
            resources.ApplyResources(Me.RibbonGroup3, "RibbonGroup3")
            Me.RibbonGroup3.Name = "RibbonGroup3"
            '
            'contextualBoutonDownloadServer
            '
            resources.ApplyResources(Me.contextualBoutonDownloadServer, "contextualBoutonDownloadServer")
            Me.contextualBoutonDownloadServer.CommandName = "Download"
            Me.contextualBoutonDownloadServer.Id = "fc24201e-c98b-4abe-bc09-f41bafabcc4d"
            Me.contextualBoutonDownloadServer.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.serverdownload_32x32)})
            Me.contextualBoutonDownloadServer.Name = "contextualBoutonDownloadServer"
            Me.contextualBoutonDownloadServer.ScreenTip.Caption = resources.GetString("contextualBoutonDownloadServer.ScreenTip.Caption")
            Me.contextualBoutonDownloadServer.ScreenTip.Text = resources.GetString("contextualBoutonDownloadServer.ScreenTip.Text")
            Me.contextualBoutonDownloadServer.SmallImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.serverdownload_16x16), New Elegant.Ui.ControlImage("Default", Global.FTPSiteManager3.register.serverdownload_16x16)})
            '
            'contextualBoutonRenameServer
            '
            Me.contextualBoutonRenameServer.Id = "9ef97a44-1c6b-4f1e-8fbf-5eedf6217ec6"
            Me.contextualBoutonRenameServer.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.serverrename_32x32)})
            resources.ApplyResources(Me.contextualBoutonRenameServer, "contextualBoutonRenameServer")
            Me.contextualBoutonRenameServer.Name = "contextualBoutonRenameServer"
            Me.contextualBoutonRenameServer.ScreenTip.Caption = resources.GetString("contextualBoutonRenameServer.ScreenTip.Caption")
            Me.contextualBoutonRenameServer.ScreenTip.Text = resources.GetString("contextualBoutonRenameServer.ScreenTip.Text")
            Me.contextualBoutonRenameServer.SmallImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Default", Global.FTPSiteManager3.register.serverrename_16x16), New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.serverrename_16x16)})
            '
            'contextualBoutonDeleteServer
            '
            resources.ApplyResources(Me.contextualBoutonDeleteServer, "contextualBoutonDeleteServer")
            Me.contextualBoutonDeleteServer.Id = "f61d9f2e-02f8-40eb-a545-f97c466add44"
            Me.contextualBoutonDeleteServer.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.serverdelete_32x32)})
            Me.contextualBoutonDeleteServer.Name = "contextualBoutonDeleteServer"
            Me.contextualBoutonDeleteServer.ScreenTip.Caption = resources.GetString("contextualBoutonDeleteServer.ScreenTip.Caption")
            Me.contextualBoutonDeleteServer.ScreenTip.Text = resources.GetString("contextualBoutonDeleteServer.ScreenTip.Text")
            Me.contextualBoutonDeleteServer.SmallImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.serverdelete_16x16), New Elegant.Ui.ControlImage("Default", Global.FTPSiteManager3.register.serverdelete_16x16)})
            '
            'contextualBoutonExecuteServer
            '
            Me.contextualBoutonExecuteServer.Id = "b46016ed-32c6-40cc-bdc6-72abf34cc002"
            Me.contextualBoutonExecuteServer.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.serverexecute_32x32)})
            resources.ApplyResources(Me.contextualBoutonExecuteServer, "contextualBoutonExecuteServer")
            Me.contextualBoutonExecuteServer.Name = "contextualBoutonExecuteServer"
            Me.contextualBoutonExecuteServer.ScreenTip.Caption = resources.GetString("contextualBoutonExecuteServer.ScreenTip.Caption")
            Me.contextualBoutonExecuteServer.ScreenTip.Text = resources.GetString("contextualBoutonExecuteServer.ScreenTip.Text")
            Me.contextualBoutonExecuteServer.SmallImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.serverexecute_16x16), New Elegant.Ui.ControlImage("Default", Global.FTPSiteManager3.register.serverexecute_16x16)})
            '
            'RibbonGroup7
            '
            Me.RibbonGroup7.Controls.Add(Me.contextualBoutonRefreshServer)
            Me.RibbonGroup7.Controls.Add(Me.contextualBoutonCreateNewFolderServer)
            resources.ApplyResources(Me.RibbonGroup7, "RibbonGroup7")
            Me.RibbonGroup7.Name = "RibbonGroup7"
            '
            'contextualBoutonRefreshServer
            '
            resources.ApplyResources(Me.contextualBoutonRefreshServer, "contextualBoutonRefreshServer")
            Me.contextualBoutonRefreshServer.Id = "2dca102f-8f9c-4f11-9545-983444cfae89"
            Me.contextualBoutonRefreshServer.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.server_refresh_32x32)})
            Me.contextualBoutonRefreshServer.Name = "contextualBoutonRefreshServer"
            Me.contextualBoutonRefreshServer.ScreenTip.Caption = resources.GetString("contextualBoutonRefreshServer.ScreenTip.Caption")
            Me.contextualBoutonRefreshServer.ScreenTip.Text = resources.GetString("contextualBoutonRefreshServer.ScreenTip.Text")
            Me.contextualBoutonRefreshServer.SmallImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Default", Global.FTPSiteManager3.register.refresh_16x161), New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.refresh_16x161)})
            '
            'contextualBoutonCreateNewFolderServer
            '
            resources.ApplyResources(Me.contextualBoutonCreateNewFolderServer, "contextualBoutonCreateNewFolderServer")
            Me.contextualBoutonCreateNewFolderServer.Id = "7bdb7095-7a11-4974-a6bf-87a7c8f7ed97"
            Me.contextualBoutonCreateNewFolderServer.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.serverfolder_32x32)})
            Me.contextualBoutonCreateNewFolderServer.Name = "contextualBoutonCreateNewFolderServer"
            Me.contextualBoutonCreateNewFolderServer.ScreenTip.Caption = resources.GetString("contextualBoutonCreateNewFolderServer.ScreenTip.Caption")
            Me.contextualBoutonCreateNewFolderServer.ScreenTip.Text = resources.GetString("contextualBoutonCreateNewFolderServer.ScreenTip.Text")
            Me.contextualBoutonCreateNewFolderServer.SmallImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Default", Global.FTPSiteManager3.register.serverfolder_16x16), New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.serverfolder_16x16)})
            '
            'RibbonGroup6
            '
            Me.RibbonGroup6.Controls.Add(Me.AdvandcedDelete)
            Me.RibbonGroup6.Controls.Add(Me.UpdateServerFilesButton)
            resources.ApplyResources(Me.RibbonGroup6, "RibbonGroup6")
            Me.RibbonGroup6.Name = "RibbonGroup6"
            '
            'AdvandcedDelete
            '
            Me.AdvandcedDelete.Id = "cf163ace-916c-4b8a-a7bb-4af8ad765888"
            Me.AdvandcedDelete.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.deleteconnexion_32x321)})
            resources.ApplyResources(Me.AdvandcedDelete, "AdvandcedDelete")
            Me.AdvandcedDelete.Name = "AdvandcedDelete"
            Me.AdvandcedDelete.ScreenTip.Caption = resources.GetString("AdvandcedDelete.ScreenTip.Caption")
            Me.AdvandcedDelete.ScreenTip.Text = resources.GetString("AdvandcedDelete.ScreenTip.Text")
            '
            'UpdateServerFilesButton
            '
            Me.UpdateServerFilesButton.Id = "5fcf6da1-1da6-4a03-9176-4ef6b08b3f83"
            Me.UpdateServerFilesButton.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.updateserverfile_32x32), New Elegant.Ui.ControlImage("Default", Global.FTPSiteManager3.register.updateserverfile_32x32)})
            resources.ApplyResources(Me.UpdateServerFilesButton, "UpdateServerFilesButton")
            Me.UpdateServerFilesButton.Name = "UpdateServerFilesButton"
            Me.UpdateServerFilesButton.ScreenTip.Caption = resources.GetString("UpdateServerFilesButton.ScreenTip.Caption")
            Me.UpdateServerFilesButton.ScreenTip.Text = resources.GetString("UpdateServerFilesButton.ScreenTip.Text")
            '
            'RibbonTabPageOptions
            '
            Me.RibbonTabPageOptions.Controls.Add(Me.RibbonGroup14)
            resources.ApplyResources(Me.RibbonTabPageOptions, "RibbonTabPageOptions")
            Me.RibbonTabPageOptions.KeyTip = Nothing
            Me.RibbonTabPageOptions.Name = "RibbonTabPageOptions"
            '
            'RibbonGroup14
            '
            Me.RibbonGroup14.Controls.Add(Me.butOptions)
            Me.RibbonGroup14.Controls.Add(Me.butHelp)
            Me.RibbonGroup14.Controls.Add(Me.butAbout)
            resources.ApplyResources(Me.RibbonGroup14, "RibbonGroup14")
            Me.RibbonGroup14.Name = "RibbonGroup14"
            '
            'butOptions
            '
            Me.butOptions.Id = "2e1ca5d3-3bc2-45e8-9c63-0c8db71823c7"
            Me.butOptions.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.options_32x32)})
            resources.ApplyResources(Me.butOptions, "butOptions")
            Me.butOptions.Name = "butOptions"
            Me.butOptions.ScreenTip.Caption = resources.GetString("butOptions.ScreenTip.Caption")
            Me.butOptions.ScreenTip.Text = resources.GetString("butOptions.ScreenTip.Text")
            '
            'butHelp
            '
            Me.butHelp.Id = "945e47b0-153c-45c5-9bc8-e5d756f81180"
            Me.butHelp.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.help_32x32)})
            resources.ApplyResources(Me.butHelp, "butHelp")
            Me.butHelp.Name = "butHelp"
            Me.butHelp.ScreenTip.Caption = resources.GetString("butHelp.ScreenTip.Caption")
            Me.butHelp.ScreenTip.Text = resources.GetString("butHelp.ScreenTip.Text")
            '
            'butAbout
            '
            Me.butAbout.Id = "4f2759f0-7ff4-4908-9d18-043809f864fb"
            Me.butAbout.LargeImages.Images.AddRange(New Elegant.Ui.ControlImage() {New Elegant.Ui.ControlImage("Normal", Global.FTPSiteManager3.register.about_32x32)})
            resources.ApplyResources(Me.butAbout, "butAbout")
            Me.butAbout.Name = "butAbout"
            Me.butAbout.ScreenTip.Caption = resources.GetString("butAbout.ScreenTip.Caption")
            Me.butAbout.ScreenTip.Text = resources.GetString("butAbout.ScreenTip.Text")
            '
            'Timer1
            '
            Me.Timer1.Enabled = True
            '
            'mnuLocalFiles
            '
            Me.mnuLocalFiles.Name = "mnuLocalFiles"
            resources.ApplyResources(Me.mnuLocalFiles, "mnuLocalFiles")
            '
            'mnuServerFiles
            '
            Me.mnuServerFiles.Name = "mnuServerFiles"
            resources.ApplyResources(Me.mnuServerFiles, "mnuServerFiles")
            '
            'RibbonGroup10
            '
            resources.ApplyResources(Me.RibbonGroup10, "RibbonGroup10")
            Me.RibbonGroup10.Name = "RibbonGroup10"
            '
            'RibbonGroup5
            '
            resources.ApplyResources(Me.RibbonGroup5, "RibbonGroup5")
            Me.RibbonGroup5.Name = "RibbonGroup5"
            '
            'RibbonTabPageLocal
            '
            Me.RibbonTabPageLocal.Controls.Add(Me.RibbonGroup5)
            Me.RibbonTabPageLocal.Controls.Add(Me.RibbonGroup10)
            resources.ApplyResources(Me.RibbonTabPageLocal, "RibbonTabPageLocal")
            Me.RibbonTabPageLocal.KeyTip = "1"
            Me.RibbonTabPageLocal.Name = "RibbonTabPageLocal"
            '
            'RibbonTabPageLocalServer
            '
            resources.ApplyResources(Me.RibbonTabPageLocalServer, "RibbonTabPageLocalServer")
            Me.RibbonTabPageLocalServer.KeyTip = "2"
            Me.RibbonTabPageLocalServer.Name = "RibbonTabPageLocalServer"
            '
            'RibbonGroup9
            '
            resources.ApplyResources(Me.RibbonGroup9, "RibbonGroup9")
            Me.RibbonGroup9.Name = "RibbonGroup9"
            '
            'Panel10
            '
            Me.Panel10.Controls.Add(Me.SplitContainer1)
            resources.ApplyResources(Me.Panel10, "Panel10")
            Me.Panel10.Name = "Panel10"
            '
            'BackstageViewSeparator3
            '
            Me.BackstageViewSeparator3.Id = "dd231e6f-48e0-4072-bfe1-5352ecf9ac55"
            resources.ApplyResources(Me.BackstageViewSeparator3, "BackstageViewSeparator3")
            Me.BackstageViewSeparator3.Name = "BackstageViewSeparator3"
            '
            'BackstageViewSeparator4
            '
            Me.BackstageViewSeparator4.Id = "d0839c22-12aa-469e-8862-69be8f4548a5"
            resources.ApplyResources(Me.BackstageViewSeparator4, "BackstageViewSeparator4")
            Me.BackstageViewSeparator4.Name = "BackstageViewSeparator4"
            '
            'TimerRemoteDrop
            '
            '
            'UcExplorerBrowser1
            '
            Me.UcExplorerBrowser1.Cursor = System.Windows.Forms.Cursors.Default
            resources.ApplyResources(Me.UcExplorerBrowser1, "UcExplorerBrowser1")
            Me.UcExplorerBrowser1.Name = "UcExplorerBrowser1"
            '
            'LmSystemCombo1
            '
            Me.LmSystemCombo1.CurrentDir = "<DESKTOP>"
            resources.ApplyResources(Me.LmSystemCombo1, "LmSystemCombo1")
            Me.LmSystemCombo1.Name = "LmSystemCombo1"
            '
            'butDownloadXP
            '
            Me.butDownloadXP.ImageIndex = 1
            Me.butDownloadXP.ImageList = Me.imgToolbars
            resources.ApplyResources(Me.butDownloadXP, "butDownloadXP")
            Me.butDownloadXP.islarge = False
            Me.butDownloadXP.Name = "butDownloadXP"
            Me.butDownloadXP.TabStop = False
            '
            'butUploadXP
            '
            Me.butUploadXP.ImageIndex = 0
            Me.butUploadXP.ImageList = Me.imgToolbars
            resources.ApplyResources(Me.butUploadXP, "butUploadXP")
            Me.butUploadXP.islarge = False
            Me.butUploadXP.Name = "butUploadXP"
            Me.butUploadXP.TabStop = False
            '
            'FormMain
            '
            resources.ApplyResources(Me, "$this")
            Me.Controls.Add(Me.BackstageView1)
            Me.Controls.Add(Me.Panel10)
            Me.Controls.Add(Me.RibbonGroup9)
            Me.Controls.Add(Me.RibbonFile)
            Me.KeyPreview = True
            Me.Name = "FormMain"
            Me.SplitContainer2.Panel1.ResumeLayout(False)
            Me.SplitContainer2.Panel2.ResumeLayout(False)
            CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).EndInit()
            Me.SplitContainer2.ResumeLayout(False)
            Me.SplitContainer1.Panel1.ResumeLayout(False)
            Me.SplitContainer1.Panel2.ResumeLayout(False)
            CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.SplitContainer1.ResumeLayout(False)
            Me.Panel8.ResumeLayout(False)
            Me.Panel8.PerformLayout()
            Me.Panel1.ResumeLayout(False)
            Me.Panel6.ResumeLayout(False)
            Me.Panel4.ResumeLayout(False)
            Me.StatusBar1.ResumeLayout(False)
            Me.StatusBar1.PerformLayout()
            Me.StatusBarNotificationsArea1.ResumeLayout(False)
            Me.StatusBarNotificationsArea1.PerformLayout()
            Me.StatusBarPane2.ResumeLayout(False)
            Me.StatusBarPane2.PerformLayout()
            Me.StatusBarControlsArea1.ResumeLayout(False)
            Me.StatusBarControlsArea1.PerformLayout()
            Me.StatusBarPane1.ResumeLayout(False)
            Me.StatusBarPane1.PerformLayout()
            Me.SplitContainer3.Panel1.ResumeLayout(False)
            Me.SplitContainer3.Panel2.ResumeLayout(False)
            CType(Me.SplitContainer3, System.ComponentModel.ISupportInitialize).EndInit()
            Me.SplitContainer3.ResumeLayout(False)
            Me.panelBtnsActionsXP.ResumeLayout(False)
            Me.Panel9.ResumeLayout(False)
            Me.Panel9.PerformLayout()
            Me.StatusBar2.ResumeLayout(False)
            Me.StatusBar2.PerformLayout()
            Me.StatusBarNotificationsArea2.ResumeLayout(False)
            Me.StatusBarNotificationsArea2.PerformLayout()
            Me.StatusBarPane4.ResumeLayout(False)
            Me.StatusBarPane4.PerformLayout()
            Me.StatusBarControlsArea2.ResumeLayout(False)
            Me.StatusBarControlsArea2.PerformLayout()
            Me.StatusBarPane3.ResumeLayout(False)
            Me.StatusBarPane3.PerformLayout()
            Me.Panel3.ResumeLayout(False)
            Me.Panel7.ResumeLayout(False)
            Me.Panel5.ResumeLayout(False)
            CType(Me.RibbonTabConnection, System.ComponentModel.ISupportInitialize).EndInit()
            Me.RibbonTabConnection.ResumeLayout(False)
            Me.RibbonTabConnection.PerformLayout()
            CType(Me.RibbonGroup1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.RibbonGroup1.ResumeLayout(False)
            Me.RibbonGroup1.PerformLayout()
            CType(Me.RibbonGroup12, System.ComponentModel.ISupportInitialize).EndInit()
            Me.RibbonGroup12.ResumeLayout(False)
            Me.RibbonGroup12.PerformLayout()
            CType(Me.ApplicationMenu1, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.RibbonFile, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.BackstageView1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.BackstageViewPage1.ResumeLayout(False)
            CType(Me.ribTabControlOpen, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabPage1.ResumeLayout(False)
            Me.TabPage2.ResumeLayout(False)
            Me.Panel12.ResumeLayout(False)
            CType(Me.RibbonTabTools, System.ComponentModel.ISupportInitialize).EndInit()
            Me.RibbonTabTools.ResumeLayout(False)
            Me.RibbonTabTools.PerformLayout()
            CType(Me.RibbonGroup13, System.ComponentModel.ISupportInitialize).EndInit()
            Me.RibbonGroup13.ResumeLayout(False)
            Me.RibbonGroup13.PerformLayout()
            CType(Me.RibbonGroup8, System.ComponentModel.ISupportInitialize).EndInit()
            Me.RibbonGroup8.ResumeLayout(False)
            Me.Panel2.ResumeLayout(False)
            Me.Panel2.PerformLayout()
            CType(Me.RibbonTabPage1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.RibbonTabPage1.ResumeLayout(False)
            Me.RibbonTabPage1.PerformLayout()
            CType(Me.RibbonGroup2, System.ComponentModel.ISupportInitialize).EndInit()
            Me.RibbonGroup2.ResumeLayout(False)
            Me.RibbonGroup2.PerformLayout()
            CType(Me.RibbonGroup4, System.ComponentModel.ISupportInitialize).EndInit()
            Me.RibbonGroup4.ResumeLayout(False)
            Me.RibbonGroup4.PerformLayout()
            CType(Me.RibbonGroup11, System.ComponentModel.ISupportInitialize).EndInit()
            Me.RibbonGroup11.ResumeLayout(False)
            Me.RibbonGroup11.PerformLayout()
            CType(Me.RibbonTabPage2, System.ComponentModel.ISupportInitialize).EndInit()
            Me.RibbonTabPage2.ResumeLayout(False)
            Me.RibbonTabPage2.PerformLayout()
            CType(Me.RibbonGroup3, System.ComponentModel.ISupportInitialize).EndInit()
            Me.RibbonGroup3.ResumeLayout(False)
            Me.RibbonGroup3.PerformLayout()
            CType(Me.RibbonGroup7, System.ComponentModel.ISupportInitialize).EndInit()
            Me.RibbonGroup7.ResumeLayout(False)
            Me.RibbonGroup7.PerformLayout()
            CType(Me.RibbonGroup6, System.ComponentModel.ISupportInitialize).EndInit()
            Me.RibbonGroup6.ResumeLayout(False)
            Me.RibbonGroup6.PerformLayout()
            CType(Me.RibbonTabPageOptions, System.ComponentModel.ISupportInitialize).EndInit()
            Me.RibbonTabPageOptions.ResumeLayout(False)
            Me.RibbonTabPageOptions.PerformLayout()
            CType(Me.RibbonGroup14, System.ComponentModel.ISupportInitialize).EndInit()
            Me.RibbonGroup14.ResumeLayout(False)
            Me.RibbonGroup14.PerformLayout()
            CType(Me.RibbonGroup10, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.RibbonGroup5, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.RibbonTabPageLocal, System.ComponentModel.ISupportInitialize).EndInit()
            Me.RibbonTabPageLocal.ResumeLayout(False)
            Me.RibbonTabPageLocal.PerformLayout()
            CType(Me.RibbonTabPageLocalServer, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.RibbonGroup9, System.ComponentModel.ISupportInitialize).EndInit()
            Me.Panel10.ResumeLayout(False)
            CType(Me.butDownloadXP, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.butUploadXP, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents RibbonTabConnection As RibbonTabPage
        Friend WithEvents RibbonGroup1 As RibbonGroup
        Friend WithEvents formFrameSkinner As FormFrameSkinner
        Friend WithEvents RibbonFile As Ribbon
        Friend WithEvents ApplicationMenu1 As ApplicationMenu
        Friend WithEvents ToggleButton1 As ToggleButton
        Friend WithEvents boutonConnect As Button
        Friend WithEvents Separator1 As Separator
        Friend WithEvents boutonAdd As Button
        Friend WithEvents boutonRemove As Button
        Friend WithEvents Separator2 As Separator
        Friend WithEvents boutonProperties As Button
        Friend WithEvents ContextMenuExtenderProvider1 As ContextMenuExtenderProvider
        Friend WithEvents boutonUploadSite As Button
        Friend WithEvents RibbonTabTools As RibbonTabPage
        Friend WithEvents boutonDisconnect As Button
        Friend WithEvents BackstageView1 As BackstageView
        Friend WithEvents BackstageViewPage1 As BackstageViewPage
        Friend WithEvents Timer1 As System.Windows.Forms.Timer
        Friend WithEvents mnuLocalFiles As ContextMenuStrip
        Friend WithEvents mnuServerFiles As ContextMenuStrip

        'Friend WithEvents XceedFtpMulti As XceedFtpLib.XceedFtp
        Friend WithEvents multiXceed As IMultiXceedFtp

        Private relativeLocalPath As String

        Dim direc As String
        Dim permanentDisplayNames(2) As String 'Desktop / My Documents / My Computer
        Private localSorter As New DirEntryComparer

        Private colFilestoTransfer As New Collection

        Dim colExtensions As New Collection
        Dim imgIconsSmall As New ImageList
        Dim imgIconsLarge As New ImageList

        Private m_util As CLMSystem = m_iconExtractor

        Private TimerRemoteDropColde As Collection

        Private local_mdown As Boolean = False
        Private remote_mdown As Boolean = False

        Private compareBool As Boolean = False

        Private remoteSorter As New DirEntryComparer
        'Sert seulement dans l'événement ReplacingFile de XCeed
        Private m_currentlySkipping As Boolean = False

        Private Enum EXISTING_FILE_ACTIONS
            ASK
            REPLACE_ALL
            SKIL_ALL
        End Enum

        Public m_cultureInfo As CultureInfo = Nothing

        'Listing temporaire des fichiers locaux ou remote. On les met dans cette
        'collection pour rendre abstrait un répertoire ou une branche
        Private colRemoteFiles As Collection

        'Utilisé par l'activeX FTP lors de l'événement ListingFolderItem. On est
        'obligé d'utiliser une variable globale...
        Private relativeRemotePath As String

        Private m_currentCon As LMSOFTHostingServer
        Private m_abortBatch As Boolean = False
        Private m_atRootRemote As Boolean = True
        Private m_transferStart As Long
        Private m_lastUpdate As Long
        Private m_frmProgress As FormProgress
        Private m_frmFileAlreadyExists As FormFileAlreadyExists
        Private m_frmTextPopup As FormTextPopup
        Public m_frmDeleteProgress As FormDeleteProgress
        Public m_frmLog As FormTransferLog
        Private m_totalTransfered As Long = 0
        Private m_totalSize As Long = 0
        Private m_checkForStartPage As Boolean = False
        Dim m_lang As String = "fr-CA"
        Private m_currentFileSize As Long = 0       'Grosseur du fichier en train d'être downloadé
        Private m_panLocalRatio As Integer
        Private m_failSafeTransferActive As Boolean = False
        Private m_nbTotalFiles As UInteger = 0
        Private m_nbTransfered As UInteger = 0

        Private nbrTransfer As String = "1"

        'Contient le répertoire courant pour chaque drive. Au load ils sont tous
        'initialisés au root. Lorsqu'on change de drive, on store l'ancient et on
        'restore le nouveau... Un peu plus pratique que d'utiliser les répertoires
        'courants du OS...
        Private DriveDirectory(25) As String
        Private search As Boolean

        Private Enum IMAGE_INDEXES
            IMG_DESKTOP = 0
            IMG_MY_DOCUMENTS = 1
            IMG_MY_COMPUTER = 2
            IMG_FOLDER = 3
            IMG_CONNECTION = 4
        End Enum

        Private Enum LMFTP_SELECTION_TYPE
            NONE
            SINGLE_FILE
            SINGLE_DIR
            MULTIPLE_FILE
            MULTIPLE_DIR
            MULTIPLE_FILE_AND_DIR
        End Enum

        Public Property TransferInProgress() As Boolean
            Get
                If m_transferStart > 0 Then Return True
                Return False
            End Get
            Set(ByVal Value As Boolean)
                If Value Then
                    m_frmProgress.Hide()
                    m_transferStart = GetTickCount()
                    m_lastUpdate = m_transferStart

                    m_frmProgress.lblFilename.Text = ResMan.GetString("NA")
                    m_frmProgress.lblAllBytes.Text = ResMan.GetString("NA")
                    m_frmProgress.lblAllFiles.Text = ResMan.GetString("NA")
                    m_frmProgress.lblAllTime.Text = ResMan.GetString("NA")
                    m_frmProgress.lblCurrentBytes.Text = ResMan.GetString("NA")
                    m_frmProgress.lblCurrentTime.Text = ResMan.GetString("NA")

                    m_frmProgress.pbCurrent.Value = 0
                    m_frmProgress.pbAll.Value = 0
                    m_totalTransfered = 0

                    m_frmProgress.TransferComplete = False

                    m_frmProgress.ShowDialog()
                Else
                    m_transferStart = 0
                    m_frmProgress.TransferComplete = True
                End If
            End Set
        End Property

        Private Property DeleteInProgress() As Boolean
            Get
                Return m_frmDeleteProgress.Visible
            End Get
            Set(ByVal Value As Boolean)
                If Value Then
                    m_frmDeleteProgress.lblFile.Text = ResMan.GetString("NA")
                    m_frmDeleteProgress.DeleteComplete = False
                    m_frmDeleteProgress.ShowDialog()
                Else
                    m_frmDeleteProgress.DeleteComplete = True
                End If
            End Set
        End Property

        Private Property FtpOperationInProgress() As Boolean
            Get
                Return multiXceed IsNot Nothing AndAlso multiXceed.IsBusy
            End Get
            Set(ByVal value As Boolean)
                If value Then
                    g_ftpOperationInProgress += 1

                    If g_ftpOperationInProgress = 1 Then
                        CheckControlContext()
                    End If
                Else
                    If g_ftpOperationInProgress = 0 Then _
                        Throw New Exception("Abort requested but no operation is in progress")
                    g_ftpOperationInProgress -= 1
                    If g_ftpOperationInProgress = 0 Then

                        CheckControlContext()
                    End If
                End If
            End Set
        End Property

        Public Sub New()
            MyBase.New()
            RibbonLicenser.LicenseKey = "FC44-6865-C506-7538-54A7-9957-1D15-07C3"

            'Load ini file
            Try
                Dim fic As Int32
                fic = FreeFile()

                FileOpen(fic, Application.StartupPath + "\FTPSiteManager3.INI", OpenMode.Input, OpenAccess.Read,
                         OpenShare.Shared)
                Dim line As String = ""

                Input(fic, line) '  [Language]
                Input(fic, line) '  Lang=xx-XX

                m_lang = Mid(line, 6)
            Catch
                'Do nothing...?
            End Try

            m_cultureInfo = New CultureInfo(m_lang)
            Thread.CurrentThread.CurrentCulture = m_cultureInfo
            Thread.CurrentThread.CurrentUICulture = m_cultureInfo

            m_frmTextPopup = New FormTextPopup(Me)
            m_frmProgress = New FormProgress(Me)
            m_frmDeleteProgress = New FormDeleteProgress(Me)
            m_frmFileAlreadyExists = New FormFileAlreadyExists(Me)
            m_frmFileAlreadyExists.StartPosition = FormStartPosition.CenterParent
            m_frmLog = New FormTransferLog(Me)

            ResMan = New ResourceManager("FTPSiteManager3.strings", Me.GetType().Assembly)

            'This call is required by the Windows Form Designer. 
            InitializeComponent()

            g_ftpConfig = New FtpConfig
            g_ftpConfig.Load()

            Form1_Load()

            RibbonFile.CurrentTabPage = RibbonTabConnection

            UpdateListViewRecent()

            Me.LmSystemCombo1.CurrentDir = My.Computer.FileSystem.SpecialDirectories.MyDocuments
        End Sub

        Private Sub Form1_Load()
            AddHandler ApplicationCommands.Disconnect.Executed, AddressOf contextualBoutonDisconnectServer_Click
            AddHandler ApplicationCommands.Upload.Executed, AddressOf contextualBoutonUploadLocal_Click
            AddHandler ApplicationCommands.Download.Executed, AddressOf downloadServer_click

            AddHandler butUploadXP.Click, AddressOf contextualBoutonUploadLocal_Click
            AddHandler butDownloadXP.Click, AddressOf downloadServer_click

            LoadConnections()

            'Initialise la liste des drives possibles
            Dim i As Integer
            For i = 0 To 25
                DriveDirectory(i) = Chr(i + 65) + ":\"
            Next

            SwitchToRootRemote()
            RefreshRemoteFiles()
            RefreshLocalFiles()

            CheckControlContext()

            localViewStyle.SelectedIndex = 2
            serverViewStyle.SelectedIndex = 2

            RefreshLocalFiles()
            RefreshRemoteFiles()

            CheckControlContext()
        End Sub

        'Met à jour le listview des fichiers locaux
        Private Sub RefreshLocalFiles()

            searchText.Text = ""

            Dim i As Integer
            Dim lvi As ListViewItem
            Dim de As DirEntry

            'Initialise les bitmaps par defaut
            If imgIconsSmall.Images.Count = 0 Then InitBitmaps()

            'Handle special directories
            If Mid(LmSystemCombo1.CurrentDir, 1, 1) = "<" Then
                Select Case LmSystemCombo1.CurrentDir
                    Case LMSystemCombo.VD_DESKTOP
                        GoTo GET_LOCAL_FILES
                    Case LMSystemCombo.VD_MY_COMPUTER
                        listLocal.Items.Clear()

                        Dim drives As String()
                        drives = Directory.GetLogicalDrives()
                        Dim sdrive As String

                        i = 0
                        For Each sdrive In drives
                            Dim indexImage As Integer
                            Dim displayName As String = ""

                            de = New DirEntry
                            de.dType = DirEntryType.DET_DRIVE
                            de.filename = displayName
                            de.fullpath = sdrive
                            de.lSize = 0
                            de.sDate = ""

                            indexImage = GetLocalBitmap(de, displayName, False)

                            lvi = listLocal.Items.Add(displayName)
                            lvi.ImageIndex = indexImage

                            lvi.Tag = de

                            lvi.SubItems.Add("")

                            i += 1
                        Next

                    Case LMSystemCombo.VD_MY_NETWORK_PLACES
                        'TODO : Handle my network??? N'est pas actif dans LMSystemCombo...
                End Select
                CheckControlContext()
                Exit Sub
            End If

GET_LOCAL_FILES:
            Dim files As New Collection
            GetLocalFiles(files, GetLocalDirectory(), False)

            listLocal.Items.Clear()

            If GetLocalDirectory() = LMSystemCombo.VD_DESKTOP Then
                'My Documents
                lvi = listLocal.Items.Add(permanentDisplayNames(IMAGE_INDEXES.IMG_MY_DOCUMENTS))
                lvi.ImageIndex = IMAGE_INDEXES.IMG_MY_DOCUMENTS

                de = New DirEntry
                de.dType = DirEntryType.DET_MY_DOCUMENTS
                de.filename = permanentDisplayNames(IMAGE_INDEXES.IMG_MY_DOCUMENTS)
                de.fullpath = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\"
                de.lSize = 0
                Dim fs As DirectoryInfo
                fs = New DirectoryInfo(de.fullpath)
                de.sDate = Format(fs.CreationTime, DATE_FORMAT)
                fs = Nothing
                lvi.Tag = de

                lvi.SubItems.Add("")
                lvi.SubItems.Add(ResMan.GetString("SystemFolder"))

                'My Computer
                lvi = listLocal.Items.Add(permanentDisplayNames(IMAGE_INDEXES.IMG_MY_COMPUTER))
                lvi.ImageIndex = IMAGE_INDEXES.IMG_MY_COMPUTER

                de = New DirEntry
                de.dType = DirEntryType.DET_MY_COMPUTER
                de.filename = permanentDisplayNames(IMAGE_INDEXES.IMG_MY_COMPUTER)
                de.fullpath = ""
                de.lSize = 0
                de.sDate = ""
                lvi.Tag = de

                lvi.SubItems.Add("")
                lvi.SubItems.Add(ResMan.GetString("SystemFolder"))
            End If

            For i = 1 To files.Count
                de = files(i)

                'Trouve le displayName et l'icone
                Dim displayName As String = ""
                Dim indexImage As Integer
                indexImage = GetLocalBitmap(de, displayName, False)

                'Ajoute l'item dans le listview
                lvi = New ListViewItem(de.filename, indexImage)

                'Size
                If de.dType = DirEntryType.DET_DIRECTORY Then
                    lvi.SubItems.Add("")
                ElseIf de.dType = DirEntryType.DET_FILE Then
                    lvi.SubItems.Add(FormatBigNum((de.lSize / 1024) + 0.5) + " " + ResMan.GetString("KB"))
                End If

                'File type
                If de.dType = DirEntryType.DET_FILE Then
                    lvi.SubItems.Add(GetFileType(de.filename))
                Else
                    lvi.SubItems.Add(ResMan.GetString("FileFolder"))
                End If

                'Date
                lvi.SubItems.Add(de.sDate)

                'Tag
                lvi.Tag = de

                'Ajoute l'item
                listLocal.Items.Add(lvi)
            Next

            listLocal.ListViewItemSorter = localSorter
            listLocal.ListViewItemSorter = Nothing

            Try
                Dim dir As New DirectoryInfo(LmSystemCombo1.CurrentDir)
                If dir.Exists AndAlso dir.Parent IsNot Nothing AndAlso dir.Parent.Exists Then
                    lvi = listLocal.Items.Insert(0, "..")
                    lvi.ImageIndex = IMAGE_INDEXES.IMG_FOLDER
                End If
            Catch
            End Try

            CheckControlContext()
        End Sub

        Public Function AbortFtpOperation(ByVal confirm As Boolean) As Boolean
            If confirm Then
                Dim resp As Integer
                resp = MsgBox(ResMan.GetString("AbortConfirm"), MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "")
                If resp <> vbYes Then
                    Return False
                End If
            End If

            m_abortBatch = True

            Task.Run(Sub() multiXceed.Abort())

            Return True
        End Function

        Private Sub GetLocalFiles(ByRef colFiles As Collection, ByVal path As String, ByVal append As Boolean)
            If Not append Then
                colFiles = New Collection
            End If

            Dim fs As DirectoryInfo
            Dim de As DirEntry
            Dim filename As String

            If path = LMSystemCombo.VD_DESKTOP Then
                GetLocalFiles(colFiles, Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) + "\",
                              False)

                Try
                    Dim key As RegistryKey
                    Dim allUsersPath As String

                    key =
                        Registry.LocalMachine.OpenSubKey(
                            "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Shell Folders", False)
                    allUsersPath = key.GetValue("Common Desktop") + "\"

                    GetLocalFiles(colFiles, allUsersPath, True)
                Catch
                    'TODO : Message pas trouvé all users desktop dir
                End Try

                Exit Sub
            End If

            filename = Dir(path + "*.*", FileAttribute.Directory Or FileAttribute.Hidden)

            While filename <> ""
                de = New DirEntry

                If relativeLocalPath <> "" Then
                    de.filename = relativeLocalPath + "\" + filename
                Else
                    de.filename = filename
                End If
                de.fullpath = path + filename

                If GetAttr(path + filename) And FileAttribute.Directory Then
                    fs = New DirectoryInfo(path + filename)

                    de.dType = DirEntryType.DET_DIRECTORY
                    de.lSize = 0
                    de.sDate = Format(fs.CreationTime, DATE_FORMAT)

                    de.fullpath += "\"
                Else
                    de.dType = DirEntryType.DET_FILE
                    de.lSize = FileLen(path + filename)
                    de.sDate = Format(FileDateTime(path + filename), DATE_FORMAT)
                End If

                colFiles.Add(de)
                filename = Dir()
            End While
        End Sub

        'Retourne le répertoire complet courant local
        Public Function GetLocalDirectory() As String
            GetLocalDirectory = LmSystemCombo1.CurrentDir
        End Function

        Function GetColFilesToTransfer() As Collection
            Return colFilestoTransfer
        End Function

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
            Dim keyBase As RegistryKey
            keyBase = Registry.ClassesRoot.OpenSubKey(extension, False)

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
                buf = buf.Replace("ZZZ", UCase(extension.Substring(1)))
                Return buf
            End If

            'Open the key
            Dim keyEx As RegistryKey
            keyEx = Registry.ClassesRoot.OpenSubKey(keyName, False)

            'If we can't open it, no other option but to crash and burn...
            If keyEx Is Nothing Then Return Nothing

            'Extract the file type (text shown in Explorer...)
            Return keyEx.GetValue(vbNullString)
        End Function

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
            If de.dType = DirEntryType.DET_DESKTOP Then
                If Not remote Then displayName = de.filename
                Return IMAGE_INDEXES.IMG_DESKTOP
            ElseIf de.dType = DirEntryType.DET_MY_DOCUMENTS Then
                If Not remote Then displayName = de.filename
                Return IMAGE_INDEXES.IMG_MY_DOCUMENTS
            ElseIf de.dType = DirEntryType.DET_MY_COMPUTER Then
                If Not remote Then displayName = de.filename
                Return IMAGE_INDEXES.IMG_MY_COMPUTER
            ElseIf de.dType = DirEntryType.DET_DIRECTORY Then
                If Not remote Then displayName = de.filename
                Return IMAGE_INDEXES.IMG_FOLDER
            End If

            'Trouve de l'info sur le fichier
            Dim fextension As String = Path.GetExtension(fname)

            'Déternine la clé pour colExtensions
            Dim key As String
            Select Case fextension.ToUpper()
                Case ""
                    key = "<NONE>"
                Case ".EXE"
                    key = fname
                Case ".LNK"
                    key = fname
                Case Else
                    key = fextension.ToUpper()
            End Select
            If de.dType = DirEntryType.DET_DRIVE Then key = fname

            'Check si on l'a déjà dans la liste
            Dim index As Integer = -1
            If colExtensions.Contains(key) Then
                index = colExtensions(key)
            End If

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

        Private Sub AttemptRemoteDirChange(ByVal newDir As String)
            m_abortBatch = False
            Cursor = Cursors.WaitCursor
            Try
                'Disable le tout
                FtpOperationInProgress = True

                'Tente de changer de dir
                Try
                    If newDir = "<CDUP>" Then
                        multiXceed.ChangeToParentFolder()
                    Else
                        multiXceed.SetCurrentFolder(newDir)
                    End If
                Catch
                    MsgBox(ResMan.GetString("ChrDirFailed"), MsgBoxStyle.Exclamation, "")
                    Exit Sub
                End Try

                UpdateRemoteBar(newDir)
            Catch ex As Exception When m_abortBatch = True
                'Do nothing
            Catch ex As Exception
                MsgBox(ResMan.GetString("ExceptionMsg") + vbCrLf + ex.Message, MsgBoxStyle.Critical, "")
            Finally
                FtpOperationInProgress = False
                Cursor = DefaultCursor
            End Try
        End Sub

        Private Sub ResolveDe(ByRef de As DirEntry)
            If de.fullpath = "" Then Return

            Dim finfo As New FileInfo(de.fullpath)
            If finfo.Extension = ".lnk" Then
                Dim target As String = ""
                m_util.LnkResolve(Handle, de.fullpath, target)
                If target = "" Then Return

                de = New DirEntry
                de.filename = Path.GetFileName(target)
                de.fullpath = target
                Dim dinfo As New DirectoryInfo(target)
                If dinfo.Exists Then
                    Dim fs As New DirectoryInfo(target)
                    de.dType = DirEntryType.DET_DIRECTORY
                    de.lSize = 0
                    de.sDate = Format(fs.CreationTime, DATE_FORMAT)
                    de.fullpath += "\"
                Else
                    de.dType = DirEntryType.DET_FILE
                    de.lSize = FileLen(target)
                    de.sDate = Format(FileDateTime(target), DATE_FORMAT)
                End If
            End If
        End Sub

        Private Sub GiveLocalFocus()
            Try
                listLocal.Items(0).Selected = True
            Catch
            End Try
            listLocal.Focus()
        End Sub

        Private Sub ExecuteServer()
            Dim lvi As ListViewItem
            lvi = listServer.FocusedItem
            If lvi Is Nothing Then Exit Sub

            Dim de As DirEntry
            de = lvi.Tag

            If de.fullpath Is Nothing Then
                de.fullpath = de.filename
            End If

            If de.dType = DirEntryType.DET_DIRECTORY Then
                listServer_ItemActivate(Nothing, Nothing)
                Exit Sub
            End If

            ExecuteShellAction(de, "", False)
        End Sub

        Private Sub LmSystemCombo1_SelectionChanged() Handles LmSystemCombo1.SelectionChanged
            'On skip le premier car le sort ne fonctionne pas pour une raison inconnue.
            'Un RefreshLocalFiles est forcé dans form_Load pour compenser...
            Static firstTime As Boolean = True
            If firstTime Then
                firstTime = False
                Exit Sub
            End If

            RefreshLocalFiles()
            CheckControlContext()
        End Sub

        ReadOnly _lastFolder As New Stack()
        Dim _backed As Boolean = False

        Private Sub LmSystemCombo1_SelectionChanging(ByVal newSelection As String, ByRef cancel As Boolean) _
            Handles LmSystemCombo1.SelectionChanging
            If Not _backed Then
                _lastFolder.Push(LmSystemCombo1.CurrentDir)
            Else
                _backed = False
            End If

            Dim drive As String
            drive = Mid(newSelection, 1, 1)
            If drive = "<" Then Exit Sub

            'Test to make sure the drive is available!
            If drive <> "\" Then
                Try
                    Dir(DriveDirectory(Asc(drive.ToUpper) - 65))
                Catch
                    MsgBox(
                        drive + ":\ " + ResMan.GetString("DriveNotReady") + vbCrLf + vbCrLf +
                        ResMan.GetString("RemovableMedia") + vbCrLf + ResMan.GetString("NetworkDrive"),
                        MsgBoxStyle.Exclamation, "")
                    cancel = True
                    Exit Sub
                End Try
            End If

            'Test to make sure the directory is available
            Try
                If Not Directory.Exists(newSelection) Then
                    Throw New Exception
                End If
            Catch
                MsgBox(ResMan.GetString("ChrDirFailed"), MsgBoxStyle.Exclamation, "")
                cancel = True
                Exit Sub
            End Try
        End Sub

        'add connection
        Private Sub boutonAdd_Click(sender As Object, e As EventArgs) Handles boutonAdd.Click
            AddConnection()
        End Sub

        Private Sub AddConnection(Optional connect As Boolean = False)
            Dim con As New LMSOFTHostingServer
            con.type = ConnectionType.CUSTOM
            Dim frm As New FormConnection(con)
            frm.ShowDialog()

            If frm.DialogResult = DialogResult.OK Then
                g_connections.Add(con, con.displayName)

                If m_atRootRemote Then
                    Dim lvi As ListViewItem
                    lvi = listServer.Items.Add(con.displayName)
                    lvi.ImageIndex = IMAGE_INDEXES.IMG_CONNECTION
                    lvi.Selected = True
                End If

                SaveConnections()
                CheckControlContext()

                If connect Then
                    EstablishConnection(con)
                    frm.Dispose()
                    Exit Sub
                End If
            End If

            frm.Dispose()
        End Sub

        Public Sub OpenHelp(ByVal topic As Integer)
            Dim helpfile As String = Path.GetDirectoryName(Application.ExecutablePath()) + "\" +
                                     ResMan.GetString("HELPFILE")
            m_help.WinHelpA(Handle, helpfile, topic)
        End Sub

        'edit connection
        Private Sub boutonProperties_Click(sender As Object, e As EventArgs) Handles boutonProperties.Click
            EditConnectionProperties()
        End Sub

        'Find conenction from displayname
        Private Function getConnectionFromDisplayName(ByVal displayName As String) As LMSOFTHostingServer
            Dim con As LMSOFTHostingServer = Nothing

            Dim j As Integer
            For j = 1 To g_connections.Count
                If g_connections(j).displayName = displayName Then
                    con = g_connections(j)
                    Exit For
                End If
            Next

            Return con
        End Function

        Private Sub EditConnectionProperties()
            Dim con As LMSOFTHostingServer
            Dim lvi As ListViewItem

            If listServer.SelectedItems Is Nothing Then Exit Sub

            lvi = listServer.SelectedItems(0)

            con = getConnectionFromDisplayName(lvi.Text)

            If IsNothing(con) Then
                Exit Sub
            End If

            Dim frm As New FormConnection(con)
            frm.ShowDialog()

            If frm.DialogResult = DialogResult.OK Then
                lvi.Text = con.displayName
                SaveConnections()
            End If
            frm.Dispose()
        End Sub

        Private Sub SearchLocal()
            Dim i As Integer
            listServer.HideSelection = False
            listLocal.Focus()
            For i = 0 To listLocal.Items.Count - 1
                listLocal.Items(i).Selected = False
                If listLocal.Items(i).SubItems(0).Text.Contains(searchText.Text) Then
                    listLocal.Items(i).Selected = True
                End If
            Next

            For Each a As ListViewItem In listLocal.Items
                If a.Selected = False Then
                    a.Remove()
                End If
            Next
        End Sub

        Private Sub SearchServer()
            Dim i As Integer
            listLocal.HideSelection = False
            listServer.Focus()
            For i = 0 To listServer.Items.Count - 1
                listServer.Items(i).Selected = False
                If listServer.Items(i).SubItems(0).Text.Contains(searchText.Text) Then
                    listServer.Items(i).Selected = True
                End If
            Next

            For Each a As ListViewItem In listServer.Items
                If a.Selected = False Then
                    a.Remove()
                End If
            Next
        End Sub

        Private Sub Options()
            Dim frm As New FormConfig(Me)
            frm.ShowDialog()

            If frm.blnOkPressed Then
                If frm.txtMaxTransfer.Text.Equals("") Then
                    g_ftpConfig.nbTransferString = 1
                Else
                    g_ftpConfig.nbTransferString = frm.txtMaxTransfer.Text
                End If

                Task.Run(action:=Async Sub() Await multiXceed.SetConnectionAmount(g_ftpConfig.nbTransferString))

                g_ftpConfig.Save()
            End If

            frm.Dispose()
        End Sub

        Private Sub fileOptions_Click(sender As Object, e As EventArgs) Handles butOptions.Click
            Options()
        End Sub

        'upload site
        Private Async Sub boutonUploadSite_Click(sender As Object, e As EventArgs) Handles boutonUploadSite.Click
            Await UploadSite()
        End Sub

        Private Async Function UploadSite() As Task
            'Instancie la form
            WriteInitLogMessage("    Instancing FormUploadSite", False)
            Dim frm As New FormUploadSite(Me)

            'Set le sourcedir
            WriteInitLogMessage("    Checking sourcedir", False)
            If currentProject IsNot Nothing Then
                frm.SetSourceDir(currentProject & "Web")
            End If

            '2007-07-09 20:31:13 --- paramDate="07/07/09"
            '2007-07-09 20:31:13 --- paramTime="20:31:11.4212"

            'Si on a une date et heure on la set
            WriteInitLogMessage("    Checking date/time", False)
            frm.LoadPreviousDateTime()

            WriteInitLogMessage("    Showing dialog --- END of DEBUG messages", False)
            Try
AGAIN:
                'On affiche la boite
                frm.ShowDialog()
                If Not frm.blnOkPressed Then Exit Function

                Dim remote As String = FixRemoteDir(frm.txtDestDir.Text)
                If multiXceed.SetCurrentFolder(remote) Then
                    UpdateRemoteBar(remote)
                Else
                    Exit Function
                End If

                Dim siteUploadDate As String = ""
                If frm.radByDateTime.Checked Then
                    siteUploadDate = Format(frm.dtDate.Value, "yyyy-MM-dd") + " " +
                                       Format(frm.dtTime.Value, "HH:mm:ss")
                    m_checkForStartPage = False
                Else
                    m_checkForStartPage = True
                End If

                'Upload le tout
                Dim filenames() As String
                Dim paths() As String
                paths = Directory.GetDirectories(frm.txtSourceDir.Text)
                filenames = Directory.GetFiles(frm.txtSourceDir.Text)
                Dim flength As Integer = filenames.Length
                ReDim Preserve filenames(filenames.Length + paths.Length - 1)
                paths.CopyTo(filenames, flength)

                Dim colde As Collection
                colde = CreateDirEntryCollectionFromFilenames(filenames)

                Dim action As Integer = 1
                If frm.radNewerFiles.Checked Then
                    action = 2
                End If
                Await RemoteUploadFiles(colde, siteUploadDate, action)
                'If RemoteUploadFiles(colde) = True Then
                '    MsgBox(ResMan.GetString("uploadSiteDone"), MsgBoxStyle.Information, "")
                'End If
            Finally
                frm.Dispose()
            End Try
        End Function

        Public Function CreateDirEntryCollectionFromFilenames(ByRef filenames() As String) As Collection
            CreateDirEntryCollectionFromFilenames = New Collection

            Dim i As Integer
            For i = 0 To filenames.Length - 1
                Dim de As DirEntry
                de = New DirEntry

                If Directory.Exists(filenames(i)) Then
                    de.dType = DirEntryType.DET_DIRECTORY
                    de.fullpath = filenames(i) + "\"
                    de.lSize = 0
                    Dim fs As New DirectoryInfo(filenames(i))
                    de.sDate = Format(fs.CreationTime, DATE_FORMAT)
                Else
                    de.dType = DirEntryType.DET_FILE
                    de.fullpath = filenames(i)
                    de.lSize = FileLen(filenames(i))
                    de.sDate = Format(FileDateTime(filenames(i)), DATE_FORMAT)
                End If

                de.filename = Path.GetFileName(filenames(i))
                CreateDirEntryCollectionFromFilenames.Add(de)
            Next
        End Function

        Private Function CheckOverwrites(transfer As Collection, ByRef renames As Dictionary(Of String, String)) As Boolean
            colFilestoTransfer.Clear()
            Dim de As DirEntry
            Dim de2 As DirEntry
            Dim conflict As Boolean
            For i As Integer = transfer.Count To 1 Step -1
                de = transfer(i)
                If de.dType = DirEntryType.DET_FILE Then
                    conflict = True
                    While conflict
                        conflict = False
                        Dim tempName As String = de.filename
                        If renames.ContainsKey(de.filename) Then
                            tempName = renames(de.filename)
                        End If
                        For Each lvi As ListViewItem In listServer.Items
                            If lvi.Text = tempName Then
                                de2 = lvi.Tag
                                If Not m_frmFileAlreadyExists.action Then
                                    m_frmFileAlreadyExists.sourceNameLabel.Text = de.fullpath
                                    m_frmFileAlreadyExists.targetNameLabel.Text = lvi.Text

                                    m_frmFileAlreadyExists.sourceSizeLabel.Text = de.lSize & " Bytes"
                                    m_frmFileAlreadyExists.targetSizeLabel.Text = de2.lSize & " Bytes"

                                    m_frmFileAlreadyExists.ShowDialog()
                                End If
                                If m_frmFileAlreadyExists.canceled Then
                                    Return False
                                ElseIf m_frmFileAlreadyExists.overwriteNewer Then
                                    If de2.sDate > de.sDate Then
                                        transfer.Remove(i)
                                    End If
                                ElseIf m_frmFileAlreadyExists.rename Then
                                    m_frmTextPopup.newFileName.Text = Path.GetFileNameWithoutExtension(tempName)
                                    m_frmTextPopup.textName.Text = Path.GetFileNameWithoutExtension(tempName)
                                    m_frmTextPopup.ShowDialog()
                                    If m_frmTextPopup.canceled Then
                                        transfer.Remove(i)
                                    Else
                                        Dim ext As String = Path.GetExtension(de.filename)
                                        renames(de.filename) = m_frmTextPopup.getnameText() + ext
                                        conflict = True
                                    End If
                                ElseIf m_frmFileAlreadyExists.skip Then
                                    transfer.Remove(i)
                                End If
                                Cursor = Cursors.WaitCursor
                                Exit For
                            End If
                        Next
                    End While
                ElseIf de.dType = DirEntryType.DET_DIRECTORY Then
                    conflict = False
                    For Each lvi As ListViewItem In listServer.Items
                        If lvi.Text = de.filename Then
                            de2 = lvi.Tag
                            If de2.dType = DirEntryType.DET_DIRECTORY Then
                                conflict = True
                            End If
                            Exit For
                        End If
                    Next
                    If Not conflict Then
                        colFilestoTransfer.Add(de)
                    End If
                    Dim index As Integer = de.fullpath.Length - 2
                    While de.fullpath(index) <> "\"
                        index -= 1
                    End While
                    Dim root As String = de.fullpath.Remove(index + 1)
                    If Not CheckOverwrites(root, de.filename, renames, conflict) Then
                        Return False
                    End If
                End If
            Next
            For Each entry As DirEntry In transfer
                If entry.dType = DirEntryType.DET_FILE Then
                    colFilestoTransfer.Add(entry)
                End If
            Next
            Return True
        End Function

        Private Function CheckOverwrites(root As String, path As String, ByRef renames As Dictionary(Of String, String), remote As Boolean) As Boolean
            Dim files As List(Of LMRemoteFile) = Nothing
            If remote Then
                files = multiXceed.GetFolderContents(path)
            End If
            Dim transfer As Boolean
            Dim conflict As Boolean
            Dim dirInfo As New DirectoryInfo(root & path)
            For Each fi As FileInfo In dirInfo.EnumerateFiles()
                transfer = True
                Dim de As DirEntry
                de.dType = DirEntryType.DET_FILE
                de.filename = path & "\" & fi.Name
                de.fullpath = fi.FullName
                de.lSize = fi.Length
                de.sDate = Format(fi.LastWriteTime, DATE_FORMAT)
                If files IsNot Nothing Then
                    conflict = True
                    While conflict
                        conflict = False
                        Dim tempName As String = fi.Name
                        If renames.ContainsKey(de.filename) Then
                            tempName = renames(de.filename).Substring(renames(de.filename).LastIndexOf("\", StringComparison.Ordinal) + 1)
                        End If
                        For Each file As LMRemoteFile In files
                            If file.Name = tempName Then
                                If Not m_frmFileAlreadyExists.action Then
                                    m_frmFileAlreadyExists.sourceNameLabel.Text = de.fullpath
                                    m_frmFileAlreadyExists.targetNameLabel.Text = path & "\" & file.Name

                                    m_frmFileAlreadyExists.sourceSizeLabel.Text = de.lSize & " Bytes"
                                    m_frmFileAlreadyExists.targetSizeLabel.Text = file.Size & " Bytes"

                                    m_frmFileAlreadyExists.ShowDialog()
                                End If
                                If m_frmFileAlreadyExists.canceled Then
                                    Return False
                                ElseIf m_frmFileAlreadyExists.overwriteNewer Then
                                    If file.DateTime.CompareTo(fi.LastWriteTime) > 0 Then
                                        transfer = False
                                    End If
                                ElseIf m_frmFileAlreadyExists.rename Then
                                    m_frmTextPopup.newFileName.Text = IO.Path.GetFileNameWithoutExtension(tempName)
                                    m_frmTextPopup.textName.Text = IO.Path.GetFileNameWithoutExtension(tempName)
                                    m_frmTextPopup.ShowDialog()
                                    If m_frmTextPopup.canceled Then
                                        transfer = False
                                    Else
                                        Dim ext As String = fi.Extension
                                        renames(de.filename) = path & "\" & m_frmTextPopup.getnameText() + ext
                                        conflict = True
                                    End If
                                ElseIf m_frmFileAlreadyExists.skip Then
                                    transfer = False
                                End If
                                Cursor = Cursors.WaitCursor
                                Exit For
                            End If
                        Next
                    End While
                End If
                If transfer Then
                    colFilestoTransfer.Add(de)
                End If
            Next
            For Each di As DirectoryInfo In dirInfo.EnumerateDirectories()
                conflict = False
                If files IsNot Nothing Then
                    For Each file As LMRemoteFile In files
                        If di.Name = file.Name Then
                            If file.Type = FtpItemType.Folder Then
                                conflict = True
                            End If
                            Exit For
                        End If
                    Next
                End If
                If Not conflict Then
                    Dim de As DirEntry
                    de.dType = DirEntryType.DET_DIRECTORY
                    de.filename = path & "\" & di.Name
                    de.fullpath = di.FullName
                    de.lSize = 0
                    de.sDate = Format(di.CreationTime, DATE_FORMAT)
                    colFilestoTransfer.Add(de)
                End If
                If Not CheckOverwrites(root, path & "\" & di.Name, renames, conflict) Then
                    Return False
                End If
            Next
            Return True
        End Function

        Private Async Function RemoteUploadFiles(colde As Collection, Optional siteUploadDate As String = "", Optional action As Integer = 0) As Task
            'On s'assure d'être connecté
            If Not CurrentlyConnected() Then
                Exit Function
            End If
            Cursor = Cursors.WaitCursor

            'On clear les informations sur le dernier transfert de fichiers
            ClearTransferData()

            m_abortBatch = False

            Dim i As Integer

            Try
                m_failSafeTransferActive = True

                If action <> 0 Then
                    m_frmFileAlreadyExists.action = True
                    m_frmFileAlreadyExists.overwriteNewer = False
                    m_frmFileAlreadyExists.overwrite = False
                    m_frmFileAlreadyExists.rename = False
                    m_frmFileAlreadyExists.skip = False
                    If action = 1 Then
                        m_frmFileAlreadyExists.overwrite = True
                    Else
                        m_frmFileAlreadyExists.overwriteNewer = True
                    End If
                End If
                'Crée une liste de tous les fichiers/répertoires sélectionnés, récursivement
                If Not CheckOverwrites(colde, renames) Then
                    Cursor = DefaultCursor
                    Exit Function
                End If

                'Enlève les fichiers dont la date est inférieure à la date d'upload site
                If siteUploadDate <> "" Then
                    Dim nbFiles As Integer
                    nbFiles = 0

                    For i = colFilestoTransfer.Count To 1 Step -1
                        Dim de As DirEntry
                        de = colFilestoTransfer(i)

                        If de.sDate < siteUploadDate Then
                            colFilestoTransfer.Remove(i)
                        ElseIf de.dType = DirEntryType.DET_FILE Then
                            nbFiles += 1
                        End If
                    Next

                    If nbFiles = 0 Then
                        'Si rien n'est sélectionné on affiche un msg et on sort
                        MsgBox(ResMan.GetString("SiteUploadNoFiles"), MsgBoxStyle.Exclamation, "")
                        Cursor = DefaultCursor
                        Exit Function
                    Else
                        'Inform user of matching files count
                        Dim resp As Integer
                        resp = MsgBox(CStr(nbFiles) + " " + ResMan.GetString("SiteUploadNbFiles"),
                                      MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "")
                        If resp <> vbYes Then
                            Cursor = DefaultCursor
                            Exit Function
                        End If
                    End If
                End If
RETRY_BATCH:
                Dim totalSize As Long = 0
                Dim maxSize As Long = 0

                'Calcule le nombre de bytes total (approx a cause des type texte)
                'Determine le fichier le plus grand
                For i = 1 To colFilestoTransfer.Count
                    Dim de As DirEntry
                    de = colFilestoTransfer(i)

                    totalSize += de.lSize
                    If de.lSize > maxSize Then
                        maxSize = de.lSize
                    End If
                Next

                'Fait le check pour la start page
                If m_checkForStartPage And m_currentCon.startPage <> "" Then
                    Dim found As Boolean
                    found = False

                    'Trouve la start page
                    For i = 1 To colFilestoTransfer.Count
                        Dim de As DirEntry
                        de = colFilestoTransfer(i)

                        If UCase(m_currentCon.startPage) = UCase(de.filename) Then
                            found = True
                        End If
                    Next

                    'Si pas trouvée, on affiche un msg permettant d'annuler
                    If Not found Then
                        Dim resp As Integer
                        resp =
                            MsgBox(
                                ResMan.GetString("StartPageNotFound1") + vbCrLf + ResMan.GetString("StartPageNotFound2") +
                                vbCrLf + ResMan.GetString("StartPageNotFound3"),
                                MsgBoxStyle.Exclamation Or MsgBoxStyle.YesNo, "")
                        If resp <> vbYes Then
                            m_abortBatch = True
                            m_frmProgress.Visible = False
                            Throw New Exception
                        End If
                    End If
                End If

                For i = 1 To colFilestoTransfer.Count
                    Dim de As DirEntry
                    de = colFilestoTransfer(i)
                    If de.dType = DirEntryType.DET_FILE Then m_nbTotalFiles += 1
                Next

                'Initialise les progress bars
                m_frmProgress.pbAll.Minimum = 0
                m_frmProgress.pbAll.Maximum = 100
                m_frmProgress.pbAll.Value = 0
                m_totalSize = totalSize

                'Averti l'usager si un des fichiers dépasse la limite (voir config)
                If g_ftpConfig.warningFileSize <> 0 And maxSize > g_ftpConfig.warningFileSize * 1024 Then
                    Dim resp As Integer
                    resp = MsgBox(ResMan.GetString("BigFiles"), MsgBoxStyle.Exclamation Or MsgBoxStyle.YesNo, "")
                    If resp = vbNo Then
                        Cursor = DefaultCursor
                        Exit Function
                    End If
                End If

                If colFilestoTransfer.Count = 0 Then
                    MsgBox(ResMan.GetString("NoFiles"))
                    Cursor = DefaultCursor
                    Exit Function
                End If

                m_frmProgress.action = FormProgress.Actions.Upload
                FtpOperationInProgress = True
                SetLabelText(m_frmProgress.lblAllFiles, "0 / " & m_nbTotalFiles & " (0%)")
                Cursor = DefaultCursor
                TransferInProgress = True

                If m_frmLog.ShowRequired Then
                    m_frmLog.ShowDialog()
                    If m_frmLog.RetriesCollection.Count > 0 Then
                        Dim retry As New Collection()
                        For Each de As DirEntry In m_frmLog.RetriesCollection
                            retry.Add(de)
                        Next
                        Await RemoteUploadFiles(retry)
                    End If
                End If
            Catch ex As Exception
                Cursor = DefaultCursor
                MsgBox(ResMan.GetString("ExceptionMsg") + vbCrLf + ex.Message, MsgBoxStyle.Critical, "")
                'RemoteUploadFiles = False
            End Try
        End Function

        Public Async Function StartUpload() As Task
            'On part l'upload en background
            Await Task.Factory.StartNew(Sub() multiXceed.UploadFiles(colFilestoTransfer, renames), CancellationToken.None,
                                      TaskCreationOptions.None, TaskScheduler.Default)

            multiXceed.Dropped()
            multiXceed.Aborted = False
            m_failSafeTransferActive = False
            m_abortBatch = False
            TransferInProgress = False
            FtpOperationInProgress = False
            m_checkForStartPage = False

            RefreshRemoteFiles()
        End Function

        'Rempli colFiles avec la branche spécifiée
        Private Sub GetLocalBranch(ByRef colFiles As Collection, ByVal directory As String)
            GetLocalFiles(colFiles, directory, False)

            Dim de As DirEntry
            Dim i As Integer

            i = 1

            While i <= colFiles.Count
                de = colFiles(i)
                If de.dType = DirEntryType.DET_DIRECTORY Then
                    relativeLocalPath = de.filename
                    GetLocalFiles(colFiles, de.fullpath, True)
                End If

                i += 1
            End While

            relativeLocalPath = ""
        End Sub

        Private Delegate Sub MsgDisconnectedDelegate()

        Private Sub MsgBoxDisconnected()
            Dim win As Form = Me
            If m_frmProgress.Visible = True Then win = m_frmProgress
            MessageBox.Show(win, ResMan.GetString("ConnectionLost"), "", MessageBoxButtons.OK,
                            MessageBoxIcon.Exclamation)
        End Sub

        Private Sub DeleteRemoteFiles(ByVal olderThan As String)
            m_abortBatch = False

            Dim col As New Collection()
            For Each item As ListViewItem In listServer.SelectedItems
                col.Add(item)
            Next

            Try
                FtpOperationInProgress = True
                m_frmDeleteProgress.SetParameters(col, olderThan)
                DeleteInProgress = True
                multiXceed.Aborted = False
RETRY004:
                Try
                    RefreshRemoteFiles()
                Catch
                    Dim res As Integer
                    res = MsgBox(ResMan.GetString("RemoteListingFailed"),
                                 MsgBoxStyle.Critical Or MsgBoxStyle.RetryCancel, "")
                    Select Case res
                        Case vbCancel
                            m_currentCon = Nothing
                            multiXceed.Disconnect()

                            SwitchToRootRemote()
                            RefreshRemoteFiles()
                            Exit Sub
                        Case vbRetry
                            GoTo RETRY004
                    End Select
                End Try
            Catch ex As Exception When m_abortBatch = True
                'Do nothing
            Catch ex As Exception
                MsgBox(ResMan.GetString("ExceptionMsg") + vbCrLf + ex.Message, MsgBoxStyle.Critical, "")
            Finally
                DeleteInProgress = False
                FtpOperationInProgress = False
            End Try
        End Sub

        Public Sub SetRemoteFiles(files As List(Of LMRemoteFile))
            For Each file As LMRemoteFile In files
                If Not (file.IsEmpty Or file.Name = "." Or file.Name = ".." Or file.Type = FtpItemType.Unknown) Then
                    Dim entry As DirEntry
                    entry.filename = relativeRemotePath + file.Name
                    entry.fullpath = Nothing
                    If file.Type = FtpItemType.File Then
                        entry.dType = DirEntryType.DET_FILE
                        entry.lSize = file.Size
                    ElseIf file.Type = FtpItemType.Folder Then
                        entry.dType = DirEntryType.DET_DIRECTORY
                        entry.lSize = 0
                    Else
                        entry.dType = DirEntryType.DET_SYMBOLIC_LINK
                        entry.lSize = 0
                    End If
                    entry.sDate = Format(file.DateTime, DATE_FORMAT)
                    colRemoteFiles.Add(entry)
                End If
            Next
        End Sub

        'Sets the is linked to wc boolean correctly
        Private Sub updateIsLinkedToWCBooleans(ByRef connections As Collection)
            Dim i As Integer

            For i = 1 To connections.Count
                If isThisProjectNameAWCProject(connections(i).displayName) Then
                    connections(i).isLinkedToWcProject = True
                End If
            Next
        End Sub

        'Returns boolean if this displayName is a WC project
        Private Function isThisProjectNameAWCProject(ByVal displayName As String) As Boolean
            Dim i As Integer

            Dim recent As New RecentWCProjects()
            For i = 0 To recent.GetNbHistoryFiles
                Try
                    Dim projectFolder As String = recent.GetHistoryFile(i).Remove(recent.GetHistoryFile(i).LastIndexOf("\", StringComparison.Ordinal) + 1)
                    Dim connection As String = projectFolder & "lmftp.ini"
                    Dim buff As String = Space(250)
                    GetPrivateProfileString("Connection", "DisplayName", "", buff, 250, connection)
                    Dim connectionName As String = buff.Remove(buff.IndexOf(vbNullChar, StringComparison.Ordinal))

                    If connectionName = displayName Then
                        Return True
                    End If
                Catch ex As Exception

                End Try
            Next

            For i = 0 To recent.GetNbHistoryFilesMC
                Try
                    Dim projectFolder As String = recent.GetHistoryFileMC(i).Remove(recent.GetHistoryFileMC(i).LastIndexOf("\", StringComparison.Ordinal) + 1)
                    Dim connection As String = projectFolder & "lmftp.ini"
                    Dim buff As String = Space(250)
                    GetPrivateProfileString("Connection", "DisplayName", "", buff, 250, connection)
                    Dim connectionName As String = buff.Remove(buff.IndexOf(vbNullChar, StringComparison.Ordinal))

                    If connectionName = displayName Then
                        Return True
                    End If
                Catch ex As Exception

                End Try
            Next


            Return False
        End Function

        'Met à jour le listview des fichiers remote
        Private Sub RefreshRemoteFiles()

            searchText.Text = ""

            m_abortBatch = False

            Dim i As Integer
            Dim lvi As ListViewItem
            Dim con As LMSOFTHostingServer

            'Initialise les icones remote...
            If imgIconsSmall.Images.Count = 0 Then InitBitmaps()

            If Not CurrentlyConnected() Then
                m_atRootRemote = True
            End If
            'Si on est au "root" on affiche les connexions
            If m_atRootRemote Then
                _lastServerFolder.Clear()
                listServer.Items.Clear()

                'Setting the correct wc project booleans
                updateIsLinkedToWCBooleans(g_connections)

                For i = 1 To g_connections.Count
                    con = g_connections(i)
                    If Not con.isLinkedToWcProject Then
                        lvi = listServer.Items.Add(con.displayName)
                        lvi.ImageIndex = IMAGE_INDEXES.IMG_CONNECTION
                    End If
                Next
                Exit Sub
            End If

            Cursor = Cursors.WaitCursor
            Try
                GetRemoteFiles(GetRemoteDirectory(), False)
            Catch ex As Exception When m_abortBatch = True
                Cursor = DefaultCursor
                Return
            Catch ex As Exception
                'Relance l'exception à l'appelant
                Cursor = DefaultCursor
                Throw ex
            End Try

            If Not CurrentlyConnected() Then
                Cursor = DefaultCursor
                Exit Sub
            End If

            listServer.Items.Clear()

            Dim de As DirEntry

            Dim dir As String = multiXceed.GetCurrentFolder()
            If multiXceed.GetCurrentFolder() <> "/" Then
                lvi = listServer.Items.Add("..")
                lvi.ImageIndex = IMAGE_INDEXES.IMG_FOLDER
            End If

            For i = 1 To colRemoteFiles.Count
                de = colRemoteFiles(i)

                lvi = listServer.Items.Add(de.filename)

                If de.dType = DirEntryType.DET_DIRECTORY Or de.dType = DirEntryType.DET_SYMBOLIC_LINK Then
                    lvi.SubItems.Add("")
                Else
                    lvi.SubItems.Add(FormatBigNum((de.lSize / 1024) + 0.5) + " " + ResMan.GetString("KB"))
                End If

                lvi.ImageIndex = GetLocalBitmap(de, vbNull, True)

                If de.dType = DirEntryType.DET_FILE Then
                    lvi.SubItems.Add(GetFileType(de.filename))
                Else
                    lvi.SubItems.Add(ResMan.GetString("FileFolder"))
                End If

                lvi.SubItems.Add(de.sDate)

                lvi.Tag = de
            Next

            CheckControlContext()
            Cursor = DefaultCursor
        End Sub

        Private Sub SwitchToRootRemote()
            m_atRootRemote = True
            cboRemoteDir.Items.Clear()
            cboRemoteDir.Items.Add(ResMan.GetString("ConnectionList"))
            cboRemoteDir.SelectedIndex = 0

            CheckControlContext()
            GiveRemoteFocus()
        End Sub

        'NOTE : On utilise le label comme variable autant pour le directory local que remote.
        '       On pourrait éventuellement changer ca pour une variable globale mais il faudra
        '       faire attention de faire un seach pour les deux labels et de les remplacer
        '       par cette nouvelle variable, ou mieux encore un getter... Ne pas oublier de
        '       changer les getters!!!
        Private Function GetRemoteDirectory() As String
            GetRemoteDirectory = cboRemoteDir.Text
        End Function

        'Rempli colRemoteFiles avec les fichiers remote
        Private Sub GetRemoteFiles(ByVal path As String, ByVal append As Boolean)
            If Not append Then
                colRemoteFiles = New Collection
                relativeRemotePath = ""
            End If

            Try
                FtpOperationInProgress = True

                multiXceed.ListFolderContents(path)

            Catch ex As Exception
                'On fait remonter l'exception
                Throw ex
            Finally
                FtpOperationInProgress = False
            End Try
        End Sub
        'Rempli colRemoteFiles avec la branche courante remote
        Public Function GetRemoteBranch(ByVal folder As String) As Collection
AGAIN:
            Try
                GetRemoteFiles(folder, False)
            Catch ex As Exception
                Dim res As Integer
                If InvokeRequired Then
                    Invoke(Sub() res = MsgBox(ResMan.GetString("branchError") + " " + folder,
                             MsgBoxStyle.Exclamation Or MsgBoxStyle.AbortRetryIgnore, ""))
                Else
                    res = MsgBox(ResMan.GetString("branchError") + " " + folder,
                             MsgBoxStyle.Exclamation Or MsgBoxStyle.AbortRetryIgnore, "")
                End If
                Select Case res
                    Case vbAbort
                        'Notify parent of failure
                        Throw ex
                    Case vbRetry
                        GoTo AGAIN
                    Case vbIgnore
                        Return Nothing
                End Select
            End Try
            Dim de As DirEntry
            Dim i As Integer
            i = 1
            While i <= colRemoteFiles.Count
                de = colRemoteFiles(i)
                If de.dType = DirEntryType.DET_DIRECTORY Then
                    relativeRemotePath = de.filename + "/"
                    Try
                        GetRemoteFiles(folder + "/" + de.filename, True)
                    Catch ex As Exception
                        'Relance au parent
                        Throw ex
                    End Try
                End If
                i += 1
            End While
            Return colRemoteFiles
        End Function
        'Retourne vrai si la connexion a bien été établie
        Public Function EstablishConnection(ByRef con As LMSOFTHostingServer, Optional showMsgs As Boolean = True) As Boolean
            Cursor = Cursors.WaitCursor
            m_abortBatch = False
            EstablishConnection = False 'Code de retour par défaut

            Try
                If showMsgs Then FtpOperationInProgress = True

                'Force les refresh sinon ils ne se font pas immediatement, ce qui fait dure!
                If showMsgs Then cboRemoteDir.Refresh()
                If showMsgs Then listLocal.Refresh()
                If showMsgs Then listServer.Refresh()

                'General
                If con.authType = AuthenticationType.SFTP Then
                    multiXceed = New MultiXceedSFtp(Me)
                Else
                    multiXceed = New MultiXceedFtp(Me)
                End If
                multiXceed.SetConnection(con)

                'Connect the first connection in a blocking call
                Dim result As KeyValuePair(Of Integer, String) = multiXceed.Connect()
                If result.Key <> 0 Then
                    If result.Key = 1 Then
                        'Connection failed
                        MsgBox(
                            ResMan.GetString("ConnectionFailed") + vbCrLf + vbCrLf + ResMan.GetString("ServerMsg") +
                            vbCrLf + result.Value, MsgBoxStyle.Exclamation, "")
                    Else
                        'Login failed
                        MsgBox(
                            ResMan.GetString("ConnectionFailed") + vbCrLf + vbCrLf + ResMan.GetString("ServerMsg") +
                            vbCrLf + result.Value, MsgBoxStyle.Exclamation, "")
                    End If
                    Cursor = DefaultCursor
                    Return False
                End If

                'Connect all other connections asynchronously
                Task.Run(action:=Async Sub() Await multiXceed.SetConnectionAmount(g_ftpConfig.nbTransferString))

                m_currentCon = con
                m_atRootRemote = False
                EstablishConnection = True 'Rendu ici on est connecté peu importce ce qui suit...

                If showMsgs Then listServer.Items.Clear()

                'Tente de changer le répertoire remote
                If con.remoteDir <> "/" AndAlso multiXceed.SetCurrentFolder(con.remoteDir) Then
                    UpdateRemoteBar(con.remoteDir)
                Else
                    UpdateRemoteBar("/")
                End If

                'On donne le focus à la fenêtre du serveur
                listServer.Focus()
                RibbonFile.CurrentTabPage = RibbonTabPage2

                'Tente de changer le répertoire local
                If con.localDir <> "" Then
                    Dim dinfo As New DirectoryInfo(con.localDir)
                    If dinfo.Exists() Then
                        'Change le répertoire
                        If showMsgs Then LmSystemCombo1.CurrentDir = con.localDir
                    Else
                        'TODO : Afficher un message ?!?!
                    End If
                End If

                If currentProject IsNot Nothing Then
                    WritePrivateProfileString("Connection", "DisplayName", con.displayName, currentProject & "lmftp.ini")
                    WritePrivateProfileString("Connection", "RemoteFolder", con.remoteDir, currentProject & "lmftp.ini")
                End If
            Catch ex As Exception When m_abortBatch = True
                'Do nothing
            Catch ex As Exception
                If showMsgs Then MsgBox(ResMan.GetString("ExceptionMsg") + vbCrLf + ex.Message, MsgBoxStyle.Critical, "")
            Finally
                Cursor = DefaultCursor
                If showMsgs Then FtpOperationInProgress = False
                If showMsgs Then CheckControlContext()
            End Try
            Return True
        End Function

        Private Sub GiveRemoteFocus()
            Try
                listServer.Items(0).Selected = True
            Catch
            End Try
            listServer.Focus()
        End Sub

        Private Sub Disconnect(ByVal confirm As Boolean, Optional ByVal force As Boolean = False)
            If Not force Then
                If TransferInProgress Then
                    MsgBox(ResMan.GetString("FtpOperationInProgress"), MsgBoxStyle.Exclamation, "")
                    Exit Sub
                End If
            End If

            If confirm And Not force Then
                Dim resp As Integer
                resp = MsgBox(ResMan.GetString("DisconnectNow"), MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "")
                If resp <> vbYes Then Exit Sub
            End If

            Try
                m_currentCon = Nothing

                multiXceed.Disconnect()
            Catch ex As Exception
                If Not force Then _
                    MsgBox(
                        ResMan.GetString("DisconnectFailed") + vbCrLf + vbCrLf + ResMan.GetString("ServerMsg") + vbCrLf +
                        ex.Message, MsgBoxStyle.Critical, "")
            End Try

            SwitchToRootRemote()
            RefreshRemoteFiles()
            CheckControlContext()
            currentProject = ""
        End Sub

        Private Function CurrentlyConnected() As Boolean
            Return multiXceed IsNot Nothing AndAlso multiXceed.IsConnected
        End Function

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
            m_iconExtractor.GetIconFromFilename(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), False,
                                                hBitmap, whatever)
            imgIconsSmall.Images.Add(Image.FromHbitmap(New IntPtr(hBitmap)))
            m_iconExtractor.DeleteBitmap(hBitmap)

            m_iconExtractor.GetIconFromFilename(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), True,
                                                hBitmap, whatever)
            imgIconsLarge.Images.Add(Image.FromHbitmap(New IntPtr(hBitmap)))
            m_iconExtractor.DeleteBitmap(hBitmap)

            'CONNEXION
            m_iconExtractor.GetIconFromCLSID(18, False, hBitmap, whatever)
            imgIconsSmall.Images.Add(Image.FromHbitmap(New IntPtr(hBitmap)))
            m_iconExtractor.DeleteBitmap(hBitmap)

            m_iconExtractor.GetIconFromCLSID(18, True, hBitmap, whatever)
            imgIconsLarge.Images.Add(Image.FromHbitmap(New IntPtr(hBitmap)))
            m_iconExtractor.DeleteBitmap(hBitmap)

            listLocal.SmallImageList = imgIconsSmall
            listLocal.LargeImageList = imgIconsLarge
            listServer.SmallImageList = imgIconsSmall
            listServer.LargeImageList = imgIconsLarge

            'listBackviewServer.SmallImageList = imgIconsSmall
            'listBackviewServer.LargeImageList = imgIconsLarge
        End Sub

        Private Sub boutonConnect_Click(sender As Object, e As EventArgs) Handles boutonConnect.Click
            If Not CurrentlyConnected() Then
                EstablishConnection(getConnectionFromDisplayName(listServer.SelectedItems(0).Text))
            End If
        End Sub

        Private Sub boutonRemove_Click(sender As Object, e As EventArgs) Handles boutonRemove.Click
            RemoveSelectedConnection()
        End Sub


        Private Sub RemoveSelectedConnection()
            Dim resp As Integer
            resp = MsgBox(ResMan.GetString("ConfirmDelCon"), MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "")

            If resp = vbYes Then
                Dim inx As Integer
                Dim lvi As ListViewItem
                For Each lvi In listServer.SelectedItems
                    inx = lvi.Index
                    Dim j As Integer
                    For j = 1 To g_connections.Count
                        If g_connections(j).displayName = lvi.Text Then
                            g_connections.Remove(j)
                            Exit For
                        End If
                    Next

                    listServer.Items.RemoveAt(inx)
                Next

                SaveConnections()
                CheckControlContext()
            End If
        End Sub

        Private Sub localViewStyle_SelectedIndexChanged(sender As Object, e As EventArgs) _
            Handles localViewStyle.SelectedIndexChanged
            If (localViewStyle.SelectedIndex = 0) Then
                listLocal.View = View.LargeIcon
            ElseIf (localViewStyle.SelectedIndex = 1) Then
                listLocal.View = View.SmallIcon
            ElseIf (localViewStyle.SelectedIndex = 2) Then
                listLocal.View = View.Details
            Else
                listLocal.View = View.List
            End If
        End Sub

        Private Sub serverViewStyle_SelectedIndexChanged(sender As Object, e As EventArgs) _
            Handles serverViewStyle.SelectedIndexChanged
            If (serverViewStyle.SelectedIndex = 0) Then
                listServer.View = View.LargeIcon
            ElseIf (serverViewStyle.SelectedIndex = 1) Then
                listServer.View = View.SmallIcon
            ElseIf (serverViewStyle.SelectedIndex = 2) Then
                listServer.View = View.Details
            Else
                listServer.View = View.List
            End If
        End Sub

        Private Sub listLocal_EnabledChanged(ByVal sender As Object, ByVal e As EventArgs) _
            Handles listLocal.EnabledChanged
            If listLocal.Enabled Then
                listLocal.BackColor = SystemColors.Window
            Else
                listLocal.BackColor = SystemColors.Control
            End If
        End Sub

        Private Sub listServer_EnabledChanged(ByVal sender As Object, ByVal e As EventArgs) _
            Handles listServer.EnabledChanged
            If listServer.Enabled Then
                listServer.BackColor = SystemColors.Window
            Else
                listServer.BackColor = SystemColors.Control
            End If
        End Sub

        Private Sub listLocal_BeforeLabelEdit(ByVal sender As Object, ByVal e As LabelEditEventArgs) _
            Handles listLocal.BeforeLabelEdit
            Dim de As DirEntry
            de = listLocal.Items(e.Item).Tag
            If de.dType <> DirEntryType.DET_DIRECTORY And de.dType <> DirEntryType.DET_FILE Then
                e.CancelEdit = True
                Exit Sub
            End If
        End Sub

        Private Sub listLocal_AfterLabelEdit(ByVal sender As Object, ByVal e As LabelEditEventArgs) _
            Handles listLocal.AfterLabelEdit
            Dim lvi As ListViewItem
            lvi = listLocal.Items(e.Item)
            listLocal.SelectedItems.Clear()
            listLocal.Items(e.Item).Selected = True

            Dim de As DirEntry
            de = lvi.Tag

            'Creation d'un nouveau répertoire
            If lvi.Text = "" Then
                If e.Label = "" Then
                    e.CancelEdit = True
                    listLocal.Items.RemoveAt(lvi.Index)
                    Return
                End If

                Dim dirName As String
                If LmSystemCombo1.CurrentDir = LMSystemCombo.VD_DESKTOP Then
                    dirName = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) + "\"
                Else
                    dirName = LmSystemCombo1.CurrentDir
                End If

                dirName += e.Label

                Try
                    MkDir(dirName)
                    de.filename = e.Label
                    de.fullpath = dirName + "\"
                    lvi.Tag = de
                    lvi.Selected = True
                    listLocal.Focus()
                Catch ex As Exception
                    MsgBox(ResMan.GetString("MkDirFailed"), MsgBoxStyle.Exclamation, "")
                    e.CancelEdit = True
                    listLocal.Items.RemoveAt(lvi.Index)
                    Exit Sub
                End Try

                Exit Sub
            End If

            'Renomme fichier, vide ou égal on annule
            If e.Label = "" Or lvi.Text = e.Label Then
                e.CancelEdit = True
                Return
            End If

            Dim finfo1 As FileInfo = Nothing
            Dim finfo2 As FileInfo = Nothing
            Dim doRefresh As Boolean = False

            'Renome le fichier / répertoire
            Try
                Dim newFilename As String
                newFilename = Mid(de.fullpath, 1, Len(de.fullpath) - Len(de.filename) - 1)
                If Mid(newFilename, Len(newFilename), 1) <> "\" Then newFilename += "\"
                newFilename += e.Label

                finfo1 = New FileInfo(de.fullpath)
                finfo2 = New FileInfo(newFilename)

                If InStr(e.Label, "\") <> 0 Or InStr(e.Label, "/") <> 0 Then doRefresh = True

                Rename(de.fullpath, newFilename)
                de.filename = e.Label

                If Mid(de.fullpath, Len(de.fullpath), 1) = "\" Then
                    de.fullpath = newFilename + "\"
                Else
                    de.fullpath = newFilename
                End If

                lvi.Tag = de
            Catch
                MsgBox(ResMan.GetString("RenameFailed"), MsgBoxStyle.Exclamation, "")
                e.CancelEdit = True
            End Try

            If finfo1 IsNot Nothing AndAlso finfo2 IsNot Nothing Then
                If finfo1.Extension <> finfo2.Extension Then
                    doRefresh = True
                End If
            End If

            If doRefresh Then RefreshLocalFiles()
        End Sub

        Private Sub renameLocal()
            If LocalSelection() <> LMFTP_SELECTION_TYPE.SINGLE_DIR And
                LocalSelection() <> LMFTP_SELECTION_TYPE.SINGLE_FILE Then Exit Sub

            Dim lvi As ListViewItem
            lvi = listLocal.SelectedItems(0)
            lvi.BeginEdit()
        End Sub

        Private Sub contextualBoutonRenameLocal_Click(sender As Object, e As EventArgs) Handles contextualBoutonRenameLocal.Click
            renameLocal()
        End Sub

        Private Async Function upload() As Task
            Dim de As DirEntry
            'On s'assure d'etre connecté
            If Not CurrentlyConnected() Then
                Exit Function
            End If
            'On doit avoir sélectionné quelque chose (sauf si upload site, qui fait un select all implicite)...
            If LocalSelection() = LMFTP_SELECTION_TYPE.NONE Then
                MsgBox(ResMan.GetString("OneOrMoreItemRequired"), MsgBoxStyle.Exclamation, "")
                m_checkForStartPage = False
                Exit Function
            End If

            Dim i As Integer
            Dim col As Collection
            col = CopySelectedIndexCollection(listLocal.SelectedIndices)

            Dim colde As New Collection
            For i = 1 To col.Count
                de = listLocal.Items(col(i)).Tag
                colde.Add(de)
            Next

            Await RemoteUploadFiles(colde)
        End Function

        Private Sub Compare()
            If compareBool Then
                Dim de, de2 As DirEntry
                For Each item As ListViewItem In listServer.Items
                    If item.Text <> ".." Then
                        item.BackColor = Color.LightGoldenrodYellow
                    End If
                Next
                For Each item As ListViewItem In listLocal.Items
                    If item.Text <> ".." Then
                        de = item.Tag
                        If de.dType = DirEntryType.DET_DIRECTORY OrElse de.dType = DirEntryType.DET_FILE Then
                            item.BackColor = Color.LightGoldenrodYellow
                            For Each item2 As ListViewItem In listServer.Items
                                If item.Text = item2.Text Then
                                    de2 = item2.Tag
                                    If de.sDate = de2.sDate Then
                                        item.BackColor = Color.LightGreen
                                        item2.BackColor = Color.LightGreen
                                    ElseIf de.sDate > de2.sDate Then
                                        item.BackColor = Color.LightGreen
                                        item2.BackColor = Color.LightPink
                                    Else
                                        item.BackColor = Color.LightPink
                                        item2.BackColor = Color.LightGreen
                                    End If
                                    Exit For
                                End If
                            Next
                        End If
                    End If
                Next
            End If
        End Sub

        Private Async Sub contextualBoutonUploadLocal_Click(sender As Object, e As EventArgs)
            Await upload()
        End Sub

        Private Function LocalSelection() As LMFTP_SELECTION_TYPE
            If listLocal.SelectedIndices.Count = 0 Then Return LMFTP_SELECTION_TYPE.NONE

            Dim nbFiles As Integer
            Dim nbDirs As Integer

            Dim i As Integer
            For i = 0 To listLocal.SelectedIndices.Count - 1
                Dim de As DirEntry
                de = listLocal.Items(listLocal.SelectedIndices(i)).Tag
                If de.dType = DirEntryType.DET_FILE Then
                    nbFiles += 1
                ElseIf de.dType = DirEntryType.DET_DIRECTORY Then
                    nbDirs += 1
                End If
            Next

            If nbFiles = 1 And nbDirs = 0 Then Return LMFTP_SELECTION_TYPE.SINGLE_FILE
            If nbFiles = 0 And nbDirs = 1 Then Return LMFTP_SELECTION_TYPE.SINGLE_DIR
            If nbFiles > 1 And nbDirs = 0 Then Return LMFTP_SELECTION_TYPE.MULTIPLE_FILE
            If nbFiles = 0 And nbDirs > 1 Then Return LMFTP_SELECTION_TYPE.MULTIPLE_DIR
            If nbFiles >= 1 And nbDirs >= 1 Then Return LMFTP_SELECTION_TYPE.MULTIPLE_FILE_AND_DIR

            Return LMFTP_SELECTION_TYPE.NONE 'Devrait pas arriver?
        End Function

        Private Function RemoteSelection() As LMFTP_SELECTION_TYPE
            If listServer.SelectedIndices.Count = 0 Then Return LMFTP_SELECTION_TYPE.NONE

            Dim nbFiles As Integer
            Dim nbDirs As Integer

            Dim i As Integer
            Dim lvi As ListViewItem
            For i = 0 To listServer.SelectedIndices.Count - 1
                lvi = listServer.Items(listServer.SelectedIndices(i))
                Dim de As DirEntry
                de = lvi.Tag
                If de.dType = DirEntryType.DET_FILE Then
                    nbFiles += 1
                ElseIf de.dType = DirEntryType.DET_DIRECTORY Then
                    nbDirs += 1
                End If
            Next

            If nbFiles = 1 And nbDirs = 0 Then Return LMFTP_SELECTION_TYPE.SINGLE_FILE
            If nbFiles = 0 And nbDirs = 1 Then Return LMFTP_SELECTION_TYPE.SINGLE_DIR
            If nbFiles > 1 And nbDirs = 0 Then Return LMFTP_SELECTION_TYPE.MULTIPLE_FILE
            If nbFiles = 0 And nbDirs > 1 Then Return LMFTP_SELECTION_TYPE.MULTIPLE_DIR
            If nbFiles >= 1 And nbDirs >= 1 Then Return LMFTP_SELECTION_TYPE.MULTIPLE_FILE_AND_DIR

            Return LMFTP_SELECTION_TYPE.NONE 'Devrait pas arriver?
        End Function

        Private Sub DeleteLocal(Optional ByVal showMsgs As Boolean = True)
            If LocalSelection() = LMFTP_SELECTION_TYPE.NONE Then
                MsgBox(ResMan.GetString("OneOrMoreItemRequired"), MsgBoxStyle.Exclamation, "")
                Exit Sub
            End If

            Dim strConfirm As String
            Dim resp As Integer
            If showMsgs Then
                If LocalSelection() = LMFTP_SELECTION_TYPE.SINGLE_FILE Then
                    strConfirm = ResMan.GetString("ConfirmDeleteSingleFile") + " " + listLocal.SelectedItems(0).Text +
                                 " ?"
                Else
                    strConfirm = ResMan.GetString("ConfirmDeleteMultipleFiles")
                End If
                resp = MsgBox(strConfirm, MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "")

                If resp <> vbYes Then Exit Sub
            End If

            Dim i As Integer
            Dim j As Integer

            Dim col As Collection
            col = CopySelectedIndexCollection(listLocal.SelectedIndices)

            Dim finfo As FileInfo

            For i = 1 To col.Count
                Dim de As DirEntry
                de = listLocal.Items(col(i)).Tag

                Select Case de.dType
                    Case DirEntryType.DET_FILE
                        finfo = New FileInfo(de.fullpath)
                        finfo.Delete()
                    Case DirEntryType.DET_DIRECTORY
                        Dim files As New Collection
                        'TODO : Vérifier la ligne suivante!!!
                        relativeLocalPath = de.filename
                        GetLocalBranch(files, de.fullpath)
                        For j = files.Count To 1 Step -1
                            Dim de2 As DirEntry
                            de2 = files(j)
                            If de2.dType = DirEntryType.DET_DIRECTORY Then
                                Try
                                    RmDir(de2.fullpath)
                                Catch
                                    MsgBox(ResMan.GetString("deldirhiddenfile"), MsgBoxStyle.Exclamation, "")
                                End Try
                            Else
                                finfo = New FileInfo(de2.fullpath)
                                finfo.Delete()
                            End If
                        Next
                        Try
                            RmDir(de.fullpath)
                        Catch
                            MsgBox(ResMan.GetString("deldirhiddenfile"), MsgBoxStyle.Exclamation, "")
                        End Try
                    Case DirEntryType.DET_DESKTOP
                        'do nothing
                    Case DirEntryType.DET_DRIVE
                        'do nothing
                    Case DirEntryType.DET_MY_COMPUTER
                        'do nothing
                    Case DirEntryType.DET_MY_DOCUMENTS
                        'do nothing
                End Select
            Next

            RefreshLocalFiles()
            GiveLocalFocus()
        End Sub

        Private Sub contextualBoutonDeleteLocal_Click(sender As Object, e As EventArgs) _
            Handles contextualBoutonDeleteLocal.Click
            DeleteLocal()
        End Sub

        Private Sub ExecuteLocal()
            Dim lvi As ListViewItem
            lvi = listLocal.FocusedItem
            If lvi Is Nothing Then Exit Sub

            Dim de As DirEntry
            de = lvi.Tag
            ResolveDe(de)

            ExecuteShellAction(de, "", True)
        End Sub

        Private Sub contextualBoutonExecuteLocal_Click(sender As Object, e As EventArgs) _
            Handles contextualBoutonExecuteLocal.Click
            ExecuteLocal()
        End Sub

        Dim execServer As Boolean = False
        Private Sub ExecuteShellAction(ByVal de As DirEntry, ByVal action As String, ByVal local As Boolean)
            m_abortBatch = False
            Dim filename As String

            If Not local Then
                'Download file to temp folder
                ClearTransferData()
                Dim tempPath As String
                tempPath = Environment.GetFolderPath(Environment.SpecialFolder.InternetCache)
                filename = tempPath + "\" + de.filename
                de.fullpath = filename

                colFilestoTransfer.Clear()
                colFilestoTransfer.Add(de)

                executeDE = de
                m_frmProgress.action = FormProgress.Actions.Execute
                m_frmProgress.chkCloseWhenDone.Visible = False
                FtpOperationInProgress = True
                TransferInProgress = True
            Else
                filename = de.fullpath
            End If

            If action = "<EDIT>" Then
                Process.Start("notepad.exe", """" + filename + """")
            Else
                m_util.ShellExecuteA(action, filename)
            End If
        End Sub

        Private executeDE As DirEntry
        Public Async Function StartExecute() As Task
            m_frmProgress.pbAll.Minimum = 0
            m_frmProgress.pbAll.Maximum = 100
            m_frmProgress.pbAll.Value = 0
            m_totalTransfered = 0
            m_totalSize = executeDE.lSize

            m_frmProgress.lblAllFiles.Text = "0 / 1"
            m_frmProgress.lblFilename.Text = Replace(executeDE.filename, "\", "/")
            m_currentFileSize = executeDE.lSize

            m_frmProgress.pbCurrent.Value = 0

            multiXceed.Aborted = False
            execServer = True
            Dim transfered As Boolean = Await multiXceed.ExecuteFile(executeDE)
            execServer = False
            m_frmProgress.pbCurrent.Value = m_frmProgress.pbCurrent.Maximum
            m_totalTransfered = executeDE.lSize

            m_frmProgress.lblAllFiles.Text = "1 / 1"

            TransferInProgress = False
            FtpOperationInProgress = False
            m_frmProgress.chkCloseWhenDone.Visible = True

            If Not transfered AndAlso Not multiXceed.Aborted Then
                MsgBox(ResMan.GetString("DownloadFailed") + " " + executeDE.filename, MsgBoxStyle.Exclamation, "")
            End If
            If multiXceed.Aborted OrElse Not transfered Then
                multiXceed.Aborted = False
                Exit Function
            End If
        End Function

        Private Sub newFolderLocal()
            'Trouve le répertoire courant
            Dim currentDir As String
            If LmSystemCombo1.CurrentDir = LMSystemCombo.VD_DESKTOP Then
                currentDir = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) + "\"
            Else
                currentDir = LmSystemCombo1.CurrentDir
            End If

            'Trouve un nom de folder innexistant
            Dim newFolder As String
            Dim no As Integer
            Dim dinfo As DirectoryInfo
            no = 1
            Do
                If no = 1 Then
                    newFolder = ResMan.GetString("NewFolder")
                Else
                    newFolder = ResMan.GetString("NewFolder") + " (" + CStr(no) + ")"
                End If

                no = no + 1

                dinfo = New DirectoryInfo(currentDir + newFolder)
            Loop While dinfo.Exists

            'Crée le répertoire
            Try
                MkDir(currentDir + newFolder)
            Catch
                MsgBox(ResMan.GetString("MkDirFailed"), MsgBoxStyle.Exclamation, "")
                Return
            End Try

            'Ajoute dans le listview
            Dim lvi As ListViewItem
            lvi = listLocal.Items.Add(newFolder)
            lvi.ImageIndex = IMAGE_INDEXES.IMG_FOLDER
            lvi.SubItems.Add("")
            lvi.SubItems.Add(ResMan.GetString("FileFolder"))
            lvi.SubItems.Add(Format(Now, DATE_FORMAT))

            'Crée le DirEntry
            Dim de As DirEntry
            de = New DirEntry
            de.dType = DirEntryType.DET_DIRECTORY
            de.filename = newFolder
            de.fullpath = currentDir + newFolder + "\" '???? TODO VERIFIER \ ????
            de.lSize = 0
            de.sDate = lvi.SubItems(3).Text
            lvi.Tag = de

            'Démarre le mode édition pour renommer le répertoire
            lvi.BeginEdit()

            CheckControlContext()
        End Sub

        Private Sub contextualBoutonCreateNewFolderLocal_Click(sender As Object, e As EventArgs) _
            Handles contextualBoutonCreateNewFolderLocal.Click
            newFolderLocal()
        End Sub

        <DllImport("user32.dll")>
        Private Shared Function GetAsyncKeyState(vkey As Keys) As Short
        End Function

        Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
            Dim hotkey As Boolean
            hotkey = GetAsyncKeyState(Keys.F) And GetAsyncKeyState(Keys.ControlKey)
            If hotkey = True Then

                RibbonTabTools.Enabled() = True
                RibbonTabTools.Visible() = True

                searchText.Focus()
                searchText.Text = ""
                searchText.SelectAll()
            End If
        End Sub

        Private Sub listServer_BeforeLabelEdit(sender As Object, e As LabelEditEventArgs) _
            Handles listServer.BeforeLabelEdit
            If m_atRootRemote Then e.CancelEdit = True
        End Sub

        Private Sub listServer_AfterLabelEdit(sender As Object, e As LabelEditEventArgs) _
            Handles listServer.AfterLabelEdit
            Dim lvi As ListViewItem
            lvi = listServer.Items(e.Item)
            listServer.SelectedItems.Clear()
            listServer.Items(e.Item).Selected = True

            If e.Label = "" Or lvi.Text = e.Label Then
                e.CancelEdit = True
                Exit Sub
            End If

            'Make sure the filename doesn't already exist...
            Dim exists As Boolean
            exists = False
            Dim i As Integer
            Dim lvi2 As ListViewItem
            For i = 0 To listServer.Items.Count - 1
                lvi2 = listServer.Items(i)

                If lvi2.Text = e.Label And lvi2.Focused = False Then
                    MsgBox(ResMan.GetString("fileExists"), MsgBoxStyle.Exclamation, "")
                    e.CancelEdit = True
                    Return
                End If
            Next

            Try
                Dim doRefresh As Boolean = False

                FtpOperationInProgress = True
                If InStr(e.Label, "\") <> 0 Or InStr(e.Label, "/") <> 0 Then doRefresh = True

                Dim de As DirEntry
                de = lvi.Tag

                If de.dType = DirEntryType.DET_FILE Then
                    If Not multiXceed.RenameFile(listServer.FocusedItem.Text, e.Label) Then
                        e.CancelEdit = True
                        Exit Sub
                    End If
                Else
                    If Not multiXceed.RenameFolder(listServer.FocusedItem.Text, e.Label) Then
                        e.CancelEdit = True
                        Exit Sub
                    End If
                End If

                Dim oldExt As String
                Dim newExt As String

                If de.dType <> DirEntryType.DET_FILE Then
                    oldExt = ""
                    newExt = ""
                Else
                    Dim pos1 As Integer
                    Dim pos2 As Integer
                    pos1 = InStrRev(listServer.FocusedItem.Text, ".")
                    pos2 = InStrRev(e.Label, ".")

                    If (pos1 = 0 Or pos2 = 0) And (pos1 <> 0 Or pos2 <> 0) Then
                        'Peu importe tant qu'ils sont différents
                        oldExt = "z"
                        newExt = "zzz"
                    ElseIf pos1 > 0 And pos2 > 0 Then
                        'On ils sont peut être différents
                        oldExt = Mid(listServer.FocusedItem.Text, pos1)
                        newExt = Mid(e.Label, pos2)
                    Else
                        'les deux n'ont pas d'extension ???
                        oldExt = ""
                        newExt = ""
                    End If
                End If

                de.filename = e.Label
                de.fullpath = e.Label
                lvi.Tag = de

                If newExt <> oldExt Then
                    doRefresh = True
                End If

                If doRefresh Then
                    Timer1.Enabled = True
                End If
            Catch ex As Exception
                MsgBox(ResMan.GetString("RenameFailed"), MsgBoxStyle.Exclamation, "")
                e.CancelEdit = True
            Finally
                FtpOperationInProgress = False
            End Try

            lvi.Selected = True
            listServer.Focus()
        End Sub

        Private Sub contextualBoutonRefreshServer_Click(sender As Object, e As EventArgs) Handles contextualBoutonRefreshServer.Click
            Try
                RefreshRemoteFiles()
            Catch
                MsgBox(ResMan.GetString("RemoteListingFailed"), MsgBoxStyle.Critical, "")
                'TODO : Disconnect?!?!
                Disconnect(False)
            End Try
        End Sub

        Private Sub RenameServer()
            If RemoteSelection() <> LMFTP_SELECTION_TYPE.SINGLE_DIR And
                RemoteSelection() <> LMFTP_SELECTION_TYPE.SINGLE_FILE Then Exit Sub

            Dim lvi As ListViewItem
            lvi = listServer.SelectedItems(0)
            lvi.BeginEdit()
        End Sub

        Private Sub contextualBoutonRenameServer_Click(sender As Object, e As EventArgs) _
            Handles contextualBoutonRenameServer.Click
            RenameServer()
        End Sub

        Private Sub DeleteServer()
            'S'assure que quelque chose est sélectionné
            If RemoteSelection() = LMFTP_SELECTION_TYPE.NONE Then
                MsgBox(ResMan.GetString("OneOrMoreItemRequired"), MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            'Demande une confirmation à l'usager
            Dim strConfirm As String
            If RemoteSelection() = LMFTP_SELECTION_TYPE.SINGLE_FILE Then
                strConfirm = ResMan.GetString("ConfirmDeleteSingleFile") + " " + listServer.SelectedItems(0).Text + " ?"
            Else
                strConfirm = ResMan.GetString("ConfirmDeleteMultipleFiles")
            End If

            Dim resp As Integer
            resp = MsgBox(strConfirm, MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "")
            If resp <> vbYes Then Exit Sub

            DeleteRemoteFiles(vbNullString)
            'GiveRemoteFocus()
        End Sub

        Private Sub contextualBoutonDeleteServer_Click(sender As Object, e As EventArgs) Handles contextualBoutonDeleteServer.Click
            DeleteServer()
        End Sub

        Private Sub newFolderServer()
            Cursor = Cursors.WaitCursor
            If imgIconsSmall.Images.Count = 0 Then InitBitmaps()

            'Trouve un nom de folder innexistant
            Dim newFolder As String
            Dim no As Integer
            Dim de As DirEntry
            no = 1
            Dim exists As Boolean
            Dim i As Integer
            Do
                If no = 1 Then
                    newFolder = ResMan.GetString("NewFolder")
                Else
                    newFolder = ResMan.GetString("NewFolder") + " (" + CStr(no) + ")"
                End If

                no = no + 1

                exists = False
                For i = 0 To listServer.Items.Count - 1
                    de = listServer.Items(i).Tag
                    If de.filename = newFolder Then
                        exists = True
                        Exit For
                    End If
                Next
            Loop While exists

            'Tente de créer le répertoire (avec espace)
            If Not multiXceed.CreateFolder(newFolder) Then
                Cursor = DefaultCursor
                Exit Sub
            End If
            Cursor = DefaultCursor

            'Ajoute l'item au listview
            Dim lvi As ListViewItem
            lvi = listServer.Items.Add(newFolder)
            lvi.ImageIndex = IMAGE_INDEXES.IMG_FOLDER
            lvi.SubItems.Add("")
            lvi.SubItems.Add(ResMan.GetString("FileFolder"))
            lvi.SubItems.Add(Format(Now, DATE_FORMAT))

            'Cree le DirEntry
            de = New DirEntry
            de.dType = DirEntryType.DET_DIRECTORY
            de.filename = newFolder
            de.fullpath = newFolder
            de.lSize = 0
            de.sDate = lvi.SubItems(3).Text
            lvi.Tag = de

            'Demarre l'edition
            lvi.BeginEdit()
        End Sub

        Private Sub contextualBoutonCreateNewFolderServer_Click(sender As Object, e As EventArgs) Handles contextualBoutonCreateNewFolderServer.Click
            newFolderServer()
        End Sub

        Private Function GetServerSelection() As Collection
            GetServerSelection = New Collection()
            Dim col As Collection = CopySelectedIndexCollection(listServer.SelectedIndices)
            For i As Integer = 1 To col.Count
                Dim filename As String = listServer.Items(col(i)).Text
                If filename <> "" Then
                    Dim de As DirEntry = listServer.Items(col(i)).Tag
                    de.filename = filename
                    de.fullpath = filename
                    GetServerSelection.Add(de)
                End If
            Next
        End Function

        Private Function CheckOverwritesDownload(transfer As Collection, ByRef renames As Dictionary(Of String, String)) As Boolean
            colFilestoTransfer.Clear()
            Dim de As DirEntry
            Dim de2 As DirEntry
            Dim conflict As Boolean
            For i As Integer = transfer.Count To 1 Step -1
                de = transfer(i)
                If de.dType = DirEntryType.DET_FILE Then
                    conflict = True
                    While conflict
                        conflict = False
                        Dim tempName As String = de.filename
                        If renames.ContainsKey(de.filename) Then
                            tempName = renames(de.filename)
                        End If
                        For Each lvi As ListViewItem In listLocal.Items
                            If lvi.Text = tempName Then
                                de2 = lvi.Tag
                                If Not m_frmFileAlreadyExists.action Then
                                    m_frmFileAlreadyExists.sourceNameLabel.Text = de.fullpath
                                    m_frmFileAlreadyExists.targetNameLabel.Text = lvi.Text

                                    m_frmFileAlreadyExists.sourceSizeLabel.Text = de.lSize & " Bytes"
                                    m_frmFileAlreadyExists.targetSizeLabel.Text = de2.lSize & " Bytes"

                                    m_frmFileAlreadyExists.ShowDialog()
                                End If
                                If m_frmFileAlreadyExists.canceled Then
                                    Return False
                                ElseIf m_frmFileAlreadyExists.overwriteNewer Then
                                    If de2.sDate > de.sDate Then
                                        transfer.Remove(i)
                                    End If
                                ElseIf m_frmFileAlreadyExists.rename Then
                                    m_frmTextPopup.newFileName.Text = Path.GetFileNameWithoutExtension(tempName)
                                    m_frmTextPopup.textName.Text = Path.GetFileNameWithoutExtension(tempName)
                                    m_frmTextPopup.ShowDialog()
                                    If m_frmTextPopup.canceled Then
                                        transfer.Remove(i)
                                    Else
                                        Dim ext As String = Path.GetExtension(de.filename)
                                        renames(de.filename) = m_frmTextPopup.getnameText() + ext
                                        conflict = True
                                    End If
                                ElseIf m_frmFileAlreadyExists.skip Then
                                    transfer.Remove(i)
                                End If
                                Cursor = Cursors.WaitCursor
                                Exit For
                            End If
                        Next
                    End While
                ElseIf de.dType = DirEntryType.DET_DIRECTORY Then
                    conflict = False
                    For Each lvi As ListViewItem In listLocal.Items
                        If lvi.Text = de.filename Then
                            de2 = lvi.Tag
                            If de2.dType = DirEntryType.DET_DIRECTORY Then
                                conflict = True
                            End If
                            Exit For
                        End If
                    Next
                    If Not conflict Then
                        colFilestoTransfer.Add(de)
                    End If
                    Dim root As String = GetLocalDirectory()
                    If root = LMSystemCombo.VD_DESKTOP Then
                        root = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) + "\"
                    End If
                    If Not CheckOverwritesDownload(root, de.filename, renames, conflict) Then
                        Return False
                    End If
                End If
            Next
            For Each entry As DirEntry In transfer
                If entry.dType = DirEntryType.DET_FILE Then
                    colFilestoTransfer.Add(entry)
                End If
            Next
            Return True
        End Function

        Private Function CheckOverwritesDownload(root As String, path As String, ByRef renames As Dictionary(Of String, String), local As Boolean) As Boolean
            Dim files As List(Of LMRemoteFile) = multiXceed.GetFolderContents(path)
            While files Is Nothing
                Dim res As Integer
                If InvokeRequired Then
                    Invoke(Sub() res = MsgBox(ResMan.GetString("branchError") + " " + path, MsgBoxStyle.Exclamation Or MsgBoxStyle.AbortRetryIgnore, ""))
                Else
                    res = MsgBox(ResMan.GetString("branchError") + " " + path, MsgBoxStyle.Exclamation Or MsgBoxStyle.AbortRetryIgnore, "")
                End If
                Select Case res
                    Case vbAbort
                        Return False
                    Case vbIgnore
                        Return True
                End Select
                files = multiXceed.GetFolderContents(path)
            End While
            Dim dirInfo As DirectoryInfo = Nothing
            If local Then
                dirInfo = New DirectoryInfo(root & path)
            End If
            Dim transfer As Boolean
            Dim conflict As Boolean
            For Each file As LMRemoteFile In files
                If file.Name <> "." AndAlso file.Name <> ".." Then
                    Dim de As DirEntry
                    If file.Type = FtpItemType.Folder Then
                        de.dType = DirEntryType.DET_DIRECTORY
                    Else
                        de.dType = DirEntryType.DET_FILE
                    End If
                    de.filename = path & "\" & file.Name
                    de.fullpath = Nothing
                    If de.dType = DirEntryType.DET_FILE Then
                        de.lSize = file.Size
                    Else
                        de.lSize = 0
                    End If
                    de.sDate = Format(file.DateTime, DATE_FORMAT)
                    If de.dType = DirEntryType.DET_FILE Then
                        transfer = True
                        If dirInfo IsNot Nothing Then
                            conflict = True
                            While conflict
                                conflict = False
                                Dim tempName As String = file.Name
                                If renames.ContainsKey(de.filename) Then
                                    tempName = renames(de.filename).Substring(renames(de.filename).LastIndexOf("\", StringComparison.Ordinal) + 1)
                                End If
                                For Each fi As FileInfo In dirInfo.EnumerateFiles()
                                    If fi.Name = tempName Then
                                        If Not m_frmFileAlreadyExists.action Then
                                            m_frmFileAlreadyExists.sourceNameLabel.Text = de.filename
                                            m_frmFileAlreadyExists.targetNameLabel.Text = root & path & "\" & fi.Name

                                            m_frmFileAlreadyExists.sourceSizeLabel.Text = de.lSize & " Bytes"
                                            m_frmFileAlreadyExists.targetSizeLabel.Text = fi.Length & " Bytes"

                                            m_frmFileAlreadyExists.ShowDialog()
                                        End If
                                        If m_frmFileAlreadyExists.canceled Then
                                            Return False
                                        ElseIf m_frmFileAlreadyExists.overwriteNewer Then
                                            If fi.LastWriteTime.CompareTo(file.DateTime) > 0 Then
                                                transfer = False
                                            End If
                                        ElseIf m_frmFileAlreadyExists.rename Then
                                            m_frmTextPopup.newFileName.Text = IO.Path.GetFileNameWithoutExtension(tempName)
                                            m_frmTextPopup.textName.Text = IO.Path.GetFileNameWithoutExtension(tempName)
                                            m_frmTextPopup.ShowDialog()
                                            If m_frmTextPopup.canceled Then
                                                transfer = False
                                            Else
                                                Dim ext As String = fi.Extension
                                                renames(de.filename) = path & "\" & m_frmTextPopup.getnameText() + ext
                                                conflict = True
                                            End If
                                        ElseIf m_frmFileAlreadyExists.skip Then
                                            transfer = False
                                        End If
                                        Cursor = Cursors.WaitCursor
                                        Exit For
                                    End If
                                Next
                            End While
                        End If
                        If transfer Then
                            colFilestoTransfer.Add(de)
                        End If
                    Else
                        conflict = False
                        If dirInfo IsNot Nothing Then
                            For Each di As DirectoryInfo In dirInfo.EnumerateDirectories()
                                If di.Name = file.Name Then
                                    conflict = True
                                    Exit For
                                End If
                            Next
                        End If
                        If Not conflict Then
                            colFilestoTransfer.Add(de)
                        End If
                        If Not CheckOverwritesDownload(root, path & "\" & file.Name, renames, conflict) Then
                            Return False
                        End If
                    End If
                End If
            Next
            Return True
        End Function

        Private renames As New Dictionary(Of String, String)
        Private Async Function DownloadServer(colde As Collection) As Task
            Cursor = Cursors.WaitCursor

            'On clear les informations sur les progrès de transfert des fichiers
            ClearTransferData()

            m_abortBatch = False

            'Try
            m_failSafeTransferActive = True

            'Crée une liste de tous les fichiers/répertoires sélectionnés, récursivement
            If Not CheckOverwritesDownload(colde, renames) Then
                Cursor = DefaultCursor
                Exit Function
            End If

            If colFilestoTransfer.Count = 0 Then
                MsgBox(ResMan.GetString("NoFiles"))
                Cursor = DefaultCursor
                Exit Function
            End If

            For i As Integer = 1 To colFilestoTransfer.Count
                Dim de As DirEntry = colFilestoTransfer(i)
                If de.dType = DirEntryType.DET_FILE Then m_nbTotalFiles += 1
                m_totalSize += de.lSize
            Next

            m_frmProgress.pbAll.Minimum = 0
            m_frmProgress.pbAll.Maximum = 100
            m_frmProgress.pbAll.Value = 0

            m_frmProgress.action = FormProgress.Actions.Download
            FtpOperationInProgress = True
            SetLabelText(m_frmProgress.lblAllFiles, "0 / " & m_nbTotalFiles & " (0%)")
            Cursor = DefaultCursor
            TransferInProgress = True

            If m_frmLog.ShowRequired Then
                m_frmLog.ShowDialog()
                If m_frmLog.RetriesCollection.Count > 0 Then
                    Dim retry As New Collection()
                    For Each de As DirEntry In m_frmLog.RetriesCollection
                        retry.Add(de)
                    Next
                    Await DownloadServer(retry)
                End If
            End If
        End Function

        Public Async Function StartDownload() As Task
            Dim localDir As String = GetLocalDirectory()
            If localDir = LMSystemCombo.VD_DESKTOP Then
                localDir = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) + "\"
            End If

            'On part le download en background
            Await Task.Factory.StartNew(Sub() multiXceed.DownloadFiles(colFilestoTransfer, renames, localDir),
                                      CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default)

            multiXceed.Dropped()
            multiXceed.Aborted = False
            m_failSafeTransferActive = False
            m_abortBatch = False
            TransferInProgress = False
            FtpOperationInProgress = False
            m_checkForStartPage = False

            RefreshLocalFiles()
        End Function

        Private Sub contextualBoutonDisconnectServer_Click(sender As Object, e As EventArgs)
            If CurrentlyConnected() Then
                Disconnect(g_ftpConfig.confirmDisconnect)
                currentProject = ""
            End If
        End Sub

        Private Sub listLocal_MouseUp(sender As Object, e As MouseEventArgs) Handles listLocal.MouseUp

            'Checking the Mouse right Button
            If e.Button = MouseButtons.Right Then
                ContextHandler(listLocal, e)
                mnuLocalFiles.Show(listLocal, New Point(e.X, e.Y))
                CheckControlContext()
            Else
                CheckControlContext()
            End If
        End Sub

        Protected Sub ContextHandler(sender As Object, e As EventArgs)
            ' Clear all previously added MenuItems.
            mnuLocalFiles.Items.Clear()

            'Define the MenuItem object to display
            Dim newFolder As New ToolStripMenuItem(ResMan.GetString("NewFolder"), register.filefolder_16x16, AddressOf newFolder_click)
            Dim open As New ToolStripMenuItem(ResMan.GetString("OpenFile"), register.fileexecute_16x16, AddressOf open_click)
            Dim refresh As New ToolStripMenuItem(ResMan.GetString("Refresh"), register.refresh_16x16, AddressOf refresh_click)
            Dim delete As New ToolStripMenuItem(ResMan.GetString("Delete"), register.filedelete_16x16, AddressOf delete_click)

            Dim upload As New ToolStripMenuItem(ResMan.GetString("Upload"), register.fileupload_16x16, AddressOf upload_click)
            Dim rename As New ToolStripMenuItem(ResMan.GetString("Rename"), register.filerename_16x16, AddressOf rename_click)
            Dim selectAll As New ToolStripMenuItem(ResMan.GetString("SelectAll"), Nothing, AddressOf selectAll_click)

            If listLocal.SelectedItems.Count = 0 Then
                mnuLocalFiles.Items.Add(selectAll)
                mnuLocalFiles.Items.Add(refresh)
                mnuLocalFiles.Items.Add(newFolder)
            Else
                If listLocal.SelectedItems.Count = 1 Then
                    mnuLocalFiles.Items.Add(upload)
                    mnuLocalFiles.Items.Add(open)
                    mnuLocalFiles.Items.Add(selectAll)
                    mnuLocalFiles.Items.Add(delete)
                    mnuLocalFiles.Items.Add(rename)
                    mnuLocalFiles.Items.Add(refresh)
                    mnuLocalFiles.Items.Add(newFolder)
                Else
                    mnuLocalFiles.Items.Add(upload)
                    mnuLocalFiles.Items.Add(open)
                    mnuLocalFiles.Items.Add(selectAll)
                    mnuLocalFiles.Items.Add(delete)
                    mnuLocalFiles.Items.Add(rename)
                    mnuLocalFiles.Items.Add(refresh)
                    mnuLocalFiles.Items.Add(newFolder)

                    mnuLocalFiles.Items(1).Enabled = False
                    mnuLocalFiles.Items(4).Enabled = False
                End If

                If CurrentlyConnected() Then
                    mnuLocalFiles.Items(0).Enabled = True
                Else
                    mnuLocalFiles.Items(0).Enabled = False
                End If
            End If
        End Sub

        Private Sub refresh_click(sender As Object, e As EventArgs)
            RefreshLocalFiles()
        End Sub

        Private Sub open_click(sender As Object, e As EventArgs)
            ExecuteLocal()
        End Sub

        Private Sub newFolder_click(sender As Object, e As EventArgs)
            newFolderLocal()
        End Sub

        Private Sub delete_click(sender As Object, e As EventArgs)
            DeleteLocal()
        End Sub

        Private Async Sub upload_click(sender As Object, e As EventArgs)
            Await upload()
        End Sub

        Private Sub rename_click(sender As Object, e As EventArgs)
            renameLocal()
        End Sub

        Private Sub selectAll_click(sender As Object, e As EventArgs)
            Dim i As Integer
            For i = 0 To listLocal.Items.Count - 1
                listLocal.Items(i).Selected = True
            Next
            CheckControlContext()
        End Sub

        Private Sub listServer_MouseUp(sender As Object, e As MouseEventArgs) Handles listServer.MouseUp
            If e.Button = MouseButtons.Right Then
                ContextHandler2(listServer, e)
                mnuServerFiles.Show(listServer, New Point(e.X, e.Y))
                CheckControlContext()
            Else
                CheckControlContext()
            End If
        End Sub

        Protected Sub ContextHandler2(sender As Object, e As EventArgs)
            ' Clear all previously added MenuItems.
            mnuServerFiles.Items.Clear()

            'Define the MenuItem object to display
            Dim newFolder As New ToolStripMenuItem(ResMan.GetString("NewFolder"), register.serverfolder_16x16, AddressOf newFolderServer_click)
            Dim open As New ToolStripMenuItem(ResMan.GetString("OpenFile"), register.serverexecute_16x16, AddressOf openServer_click)
            Dim refresh As New ToolStripMenuItem(ResMan.GetString("Refresh"), register.refresh_16x16, AddressOf refreshServer_click)
            Dim delete As New ToolStripMenuItem(ResMan.GetString("Delete"), register.serverdelete_16x16, AddressOf deleteServer_click)
            Dim deleteOlder As New ToolStripMenuItem(ResMan.GetString("DeleteOlder"), register.serverdelete_16x16,
                                          AddressOf deleteOlderServer_click)

            Dim download As New ToolStripMenuItem(ResMan.GetString("Download"), register.serverdownload_16x16, AddressOf downloadServer_click)
            Dim rename As New ToolStripMenuItem(ResMan.GetString("Rename"), register.serverrename_16x16, AddressOf renameServer_click)
            Dim selectAll As New ToolStripMenuItem(ResMan.GetString("SelectAll"), Nothing, AddressOf selectAllServer_click)

            Dim connect As New ToolStripMenuItem(ResMan.GetString("tConnect"), register.connect_16x16, AddressOf boutonConnect_Click)
            Dim add As New ToolStripMenuItem(ResMan.GetString("Add"), register.addconnexion_32x32, AddressOf toolStripAdd_click)
            Dim remove As New ToolStripMenuItem(ResMan.GetString("Remove"), register.deleteconnexion_32x32, AddressOf toolStripRemove_click)
            Dim properties As New ToolStripMenuItem(ResMan.GetString("Properties"), register.propertiesconnexion_32x32, AddressOf properties_click)

            If CurrentlyConnected() Then
                If listServer.SelectedItems.Count = 0 Then
                    mnuServerFiles.Items.Add(selectAll)
                    mnuServerFiles.Items.Add(refresh)
                    mnuServerFiles.Items.Add(newFolder)
                Else
                    If listServer.SelectedItems.Count = 1 Then
                        mnuServerFiles.Items.Add(download)
                        mnuServerFiles.Items.Add(open)
                        mnuServerFiles.Items.Add(selectAll)
                        mnuServerFiles.Items.Add(delete)
                        mnuServerFiles.Items.Add(deleteOlder)
                        mnuServerFiles.Items.Add(rename)
                        mnuServerFiles.Items.Add(refresh)
                        mnuServerFiles.Items.Add(newFolder)
                    Else
                        mnuServerFiles.Items.Add(download)
                        mnuServerFiles.Items.Add(open)
                        mnuServerFiles.Items.Add(selectAll)
                        mnuServerFiles.Items.Add(delete)
                        mnuServerFiles.Items.Add(deleteOlder)
                        mnuServerFiles.Items.Add(rename)
                        mnuServerFiles.Items.Add(refresh)
                        mnuServerFiles.Items.Add(newFolder)

                        mnuServerFiles.Items(1).Enabled = False
                        mnuServerFiles.Items(5).Enabled = False
                    End If
                End If
            Else
                If listServer.SelectedItems.Count = 1 Then

                    mnuServerFiles.Items.Add(connect)
                    mnuServerFiles.Items.Add(add)
                    mnuServerFiles.Items.Add(remove)
                    mnuServerFiles.Items.Add(properties)

                ElseIf listServer.SelectedItems.Count = 0 Then

                    mnuServerFiles.Items.Add(connect)
                    mnuServerFiles.Items.Add(add)
                    mnuServerFiles.Items.Add(remove)
                    mnuServerFiles.Items.Add(properties)

                    mnuServerFiles.Items(0).Enabled = False
                    mnuServerFiles.Items(1).Enabled = True
                    mnuServerFiles.Items(2).Enabled = False
                    mnuServerFiles.Items(3).Enabled = False

                End If
            End If
        End Sub

        Private Sub toolStripAdd_click(sender As Object, e As EventArgs)
            AddConnection()
        End Sub

        Private Sub toolStripRemove_click(sender As Object, e As EventArgs)
            RemoveSelectedConnection()
        End Sub

        Private Sub properties_click(sender As Object, e As EventArgs)
            EditConnectionProperties()
        End Sub

        Private Sub refreshServer_click(sender As Object, e As EventArgs)
            RefreshRemoteFiles()
        End Sub

        Private Async Sub downloadServer_click(sender As Object, e As EventArgs)
            Await DownloadServer(GetServerSelection())
        End Sub

        Private Sub newFolderServer_click(sender As Object, e As EventArgs)
            newFolderServer()
        End Sub

        Private Sub deleteOlderServer_click(sender As Object, e As EventArgs)
            advancedDelete()
        End Sub

        Private Sub deleteServer_click(sender As Object, e As EventArgs)
            DeleteServer()
        End Sub

        Private Sub openServer_click(sender As Object, e As EventArgs)
            ExecuteServer()
        End Sub

        Private Sub renameServer_click(sender As Object, e As EventArgs)
            RenameServer()
        End Sub

        Private Sub selectAllServer_click(sender As Object, e As EventArgs)
            Dim i As Integer
            For i = 0 To listServer.Items.Count - 1
                listServer.Items(i).Selected = True
            Next
            CheckControlContext()
        End Sub

        Private Sub CheckControlContext()
            If m_currentCon IsNot Nothing AndAlso Not CurrentlyConnected() Then
                If InvokeRequired = True Then
                    'Pas necessaire mais on le laisse au cas ou...
                    Invoke(New MsgDisconnectedDelegate(AddressOf MsgBoxDisconnected))
                Else
                    MsgBoxDisconnected()
                End If

                m_currentCon = Nothing
                LabelServer.Text = ResMan.GetString("NotConnected")
                SwitchToRootRemote()
                RefreshRemoteFiles()
            End If

            If CurrentlyConnected() Then
                Compare()
            End If

            If (listLocal.SelectedItems.Count = 0) Then
                LabelNumberLocal.Text = "0 " + " / " + listLocal.Items.Count.ToString() + " " + ResMan.GetString("Items")
            Else
                LabelNumberLocal.Text = listLocal.SelectedItems.Count.ToString() + " / " +
                                        listLocal.Items.Count.ToString() + " " + ResMan.GetString("Items")
            End If
            If (listServer.SelectedItems.Count = 0) Then
                LabelNumberServer.Text = "0" + " / " + listServer.Items.Count.ToString() + " " + ResMan.GetString("Items")
            Else
                LabelNumberServer.Text = listServer.SelectedItems.Count.ToString() + " / " +
                                         listServer.Items.Count.ToString() + " " + ResMan.GetString("Items")
            End If

            If CurrentlyConnected() Then
                LabelLocal.Text = ResMan.GetString("Ready")
                LabelServer.Text = ResMan.GetString("Connected") + " " + multiXceed.ServerAddress
                boutonUploadSite.Enabled = True
                butToggleSynchBrowsing.Enabled = True
                butToggleDirCompare.Enabled = True
                If TransferInProgress = True Then
                    UpdateServerFilesButton.Enabled = False
                    UpdateLocalFilesButton.Enabled = False
                Else
                    UpdateServerFilesButton.Enabled = True
                    UpdateLocalFilesButton.Enabled = True
                End If

                butUpDirRemoteXP1.Enabled = True
                serverViewStyle.Enabled = True
                serverViewStyle.SelectedIndex = 2

            Else
                listServer.View = View.LargeIcon
                serverViewStyle.SelectedIndex = 0

                LabelLocal.Text = ResMan.GetString("Ready")
                LabelServer.Text = ResMan.GetString("NotConnected")
                cboRemoteDir.SelectedIndex = 0
                boutonUploadSite.Enabled = False
                butToggleSynchBrowsing.Pressed = False
                butToggleSynchBrowsing.Enabled = False
                butToggleDirCompare.Enabled = False
                butToggleDirCompare.Pressed = False

                UpdateServerFilesButton.Enabled = False
                UpdateLocalFilesButton.Enabled = False

                butUpDirRemoteXP1.Enabled = False
                serverViewStyle.Enabled = False
            End If

            If search = False Then
                If CurrentlyConnected() Then
                    boutonDisconnect.Enabled = True

                    If listLocal.SelectedItems.Count = 0 Then

                        contextualBoutonDeleteLocal.Enabled = False
                        contextualBoutonRenameLocal.Enabled = False
                        contextualBoutonExecuteLocal.Enabled = False
                        contextualBoutonUploadLocal.Enabled = False
                        butUploadXP.Enabled = False
                    Else
                        If listLocal.SelectedItems.Count = 1 Then
                            contextualBoutonRenameLocal.Enabled = True
                            contextualBoutonDeleteLocal.Enabled = True
                            contextualBoutonExecuteLocal.Enabled = True

                            If TransferInProgress = True Then
                                contextualBoutonUploadLocal.Enabled = False
                                butUploadXP.Enabled = False
                            Else
                                contextualBoutonUploadLocal.Enabled = True
                                butUploadXP.Enabled = True
                            End If

                        Else
                            contextualBoutonRenameLocal.Enabled = False
                            contextualBoutonDeleteLocal.Enabled = True
                            contextualBoutonExecuteLocal.Enabled = False

                            If TransferInProgress = True Then
                                contextualBoutonUploadLocal.Enabled = False
                                butUploadXP.Enabled = False
                            Else
                                contextualBoutonUploadLocal.Enabled = True
                                butUploadXP.Enabled = True
                            End If
                        End If

                    End If

                    If listServer.SelectedItems.Count = 0 Then
                        If CurrentlyConnected() Then

                            contextualBoutonDeleteServer.Enabled = False
                            AdvandcedDelete.Enabled = False
                            contextualBoutonRenameServer.Enabled = False
                            contextualBoutonDownloadServer.Enabled = False
                            butDownloadXP.Enabled = False
                            contextualBoutonCreateNewFolderServer.Enabled = True
                            contextualBoutonExecuteServer.Enabled = False

                            boutonProperties.Enabled = False
                            boutonRemove.Enabled = False
                            boutonAdd.Enabled = False

                            boutonConnect.Enabled = False
                            boutonDisconnect.Enabled = True

                            ApplicationCommands.Connect.Enabled = False
                            ApplicationCommands.Disconnect.Enabled = True

                        Else
                            contextualBoutonDeleteServer.Enabled = False
                            AdvandcedDelete.Enabled = False
                            contextualBoutonRenameServer.Enabled = False
                            contextualBoutonDownloadServer.Enabled = False
                            butDownloadXP.Enabled = False
                            contextualBoutonCreateNewFolderServer.Enabled = False
                            contextualBoutonExecuteServer.Enabled = False

                            boutonProperties.Enabled = False
                            boutonRemove.Enabled = False
                            boutonAdd.Enabled = True

                            boutonConnect.Enabled = False
                            boutonDisconnect.Enabled = False

                            ApplicationCommands.Connect.Enabled = False
                            ApplicationCommands.Disconnect.Enabled = False

                        End If
                    Else

                        If listServer.SelectedItems.Count = 1 Then

                            If CurrentlyConnected() Then

                                contextualBoutonCreateNewFolderServer.Enabled = True

                                contextualBoutonExecuteServer.Enabled = True
                                contextualBoutonRenameServer.Enabled = True
                                contextualBoutonDeleteServer.Enabled = True
                                AdvandcedDelete.Enabled = True

                                If TransferInProgress = True Then
                                    contextualBoutonDownloadServer.Enabled = False
                                    butDownloadXP.Enabled = False
                                Else
                                    contextualBoutonDownloadServer.Enabled = True
                                    butDownloadXP.Enabled = True
                                End If

                                boutonProperties.Enabled = False
                                boutonRemove.Enabled = False
                                boutonAdd.Enabled = False

                                boutonConnect.Enabled = False
                                boutonDisconnect.Enabled = True

                                ApplicationCommands.Connect.Enabled = False
                                ApplicationCommands.Disconnect.Enabled = True
                            Else
                                contextualBoutonExecuteServer.Enabled = False
                                contextualBoutonDeleteServer.Enabled = False
                                AdvandcedDelete.Enabled = False
                                contextualBoutonRenameServer.Enabled = False
                                contextualBoutonDownloadServer.Enabled = False
                                butDownloadXP.Enabled = False
                                contextualBoutonCreateNewFolderServer.Enabled = False

                                boutonProperties.Enabled = False
                                boutonRemove.Enabled = False
                                boutonAdd.Enabled = True

                                boutonConnect.Enabled = False
                                boutonDisconnect.Enabled = False

                                ApplicationCommands.Connect.Enabled = False
                                ApplicationCommands.Disconnect.Enabled = False
                            End If

                        Else
                            If CurrentlyConnected() Then

                                contextualBoutonCreateNewFolderServer.Enabled = True
                                contextualBoutonExecuteServer.Enabled = False

                                contextualBoutonRenameServer.Enabled = False
                                contextualBoutonDeleteServer.Enabled = True
                                AdvandcedDelete.Enabled = True

                                If TransferInProgress = True Then
                                    contextualBoutonDownloadServer.Enabled = False
                                    butDownloadXP.Enabled = False
                                Else
                                    contextualBoutonDownloadServer.Enabled = True
                                    butDownloadXP.Enabled = True
                                End If

                                boutonProperties.Enabled = False
                                boutonRemove.Enabled = False
                                boutonAdd.Enabled = False

                                boutonConnect.Enabled = False
                                boutonDisconnect.Enabled = True

                                ApplicationCommands.Connect.Enabled = False
                                ApplicationCommands.Disconnect.Enabled = True
                            Else
                                contextualBoutonExecuteServer.Enabled = False
                                contextualBoutonDeleteServer.Enabled = False
                                AdvandcedDelete.Enabled = False
                                contextualBoutonRenameServer.Enabled = False
                                contextualBoutonDownloadServer.Enabled = False
                                butDownloadXP.Enabled = False
                                contextualBoutonCreateNewFolderServer.Enabled = False

                                boutonProperties.Enabled = False
                                boutonRemove.Enabled = False
                                boutonAdd.Enabled = True

                                boutonConnect.Enabled = False
                                boutonDisconnect.Enabled = False

                                ApplicationCommands.Connect.Enabled = False
                                ApplicationCommands.Disconnect.Enabled = False
                            End If
                        End If
                    End If
                Else
                    ApplicationCommands.Disconnect.Enabled = False

                    boutonDisconnect.Enabled = False
                    contextualBoutonUploadLocal.Enabled = False
                    butUploadXP.Enabled = False
                    contextualBoutonDeleteServer.Enabled = False
                    AdvandcedDelete.Enabled = False
                    contextualBoutonRenameServer.Enabled = False
                    contextualBoutonDownloadServer.Enabled = False
                    butDownloadXP.Enabled = False
                    contextualBoutonExecuteServer.Enabled = False
                    contextualBoutonCreateNewFolderServer.Enabled = False

                    If listServer.SelectedItems.Count = 0 Then
                        boutonProperties.Enabled = False
                        boutonRemove.Enabled = False
                        boutonAdd.Enabled = True
                        boutonConnect.Enabled = False

                        ApplicationCommands.Connect.Enabled = False
                    Else
                        If listServer.SelectedItems.Count = 1 Then


                            boutonProperties.Enabled = True
                            boutonRemove.Enabled = True
                            boutonAdd.Enabled = True
                            boutonConnect.Enabled = True

                            ApplicationCommands.Connect.Enabled = True
                        Else
                            boutonProperties.Enabled = False
                            boutonRemove.Enabled = True
                            boutonAdd.Enabled = True
                            boutonConnect.Enabled = False

                            ApplicationCommands.Connect.Enabled = False
                        End If
                    End If

                    If listLocal.SelectedItems.Count = 0 Then
                        contextualBoutonDeleteLocal.Enabled = False
                        contextualBoutonRenameLocal.Enabled = False
                        contextualBoutonExecuteLocal.Enabled = False
                    Else
                        If listLocal.SelectedItems.Count = 1 Then
                            contextualBoutonRenameLocal.Enabled = True
                            contextualBoutonDeleteLocal.Enabled = True
                            contextualBoutonExecuteLocal.Enabled = True
                        Else
                            contextualBoutonRenameLocal.Enabled = False
                            contextualBoutonDeleteLocal.Enabled = True
                            contextualBoutonExecuteLocal.Enabled = True
                        End If
                    End If
                End If
            End If
        End Sub

        Private Async Function UpdateLocalFiles() As Task
            Dim count1 As Integer = listServer.Items.Count
            Dim count2 As Integer = listLocal.Items.Count

            Dim item1 As ListViewItem
            Dim item2 As ListViewItem

            Dim a As Integer = 0
            Dim b As Integer = 0
            For i As Integer = 0 To count1
                For j As Integer = 0 To count2
                    If (count1 <> 0) Then
                        If (count2 = 0) Then
                            Dim q As Integer
                            For q = 0 To listServer.Items.Count - 1
                                listServer.Items(q).Selected = True
                            Next
                            i = count1 + 1
                            j = count2 + 1
                        Else
                            item1 = listServer.Items(a)
                            item2 = listLocal.Items(b)
                            If (item1.SubItems(0).Text = item2.SubItems(0).Text) Then

                                If item1.BackColor = Color.Yellow Then
                                    item1.Selected = True
                                    If (a = count1 - 1) Then
                                        i = count1 + 1
                                        j = count2 + 1
                                    Else
                                        a = a + 1
                                    End If
                                    If (b = count2 - 1) Then
                                    Else
                                        'b = b + 1
                                    End If
                                Else
                                    If (a = count1 - 1) Then
                                    Else
                                        a = a + 1
                                    End If
                                    If (b = count2 - 1) Then
                                    Else
                                        b = b + 1
                                    End If
                                End If
                            Else
                                item1.Selected = True
                                If (a = count1 - 1) Then
                                    i = count1 + 1
                                    j = count2 + 1
                                Else
                                    a = a + 1
                                End If
                                If (b = count2 - 1) Then
                                Else
                                    'b = b + 1
                                End If
                            End If
                        End If
                    End If
                Next
            Next

            If listServer.SelectedItems.Count <> 0 Then
                Await DownloadServer(GetServerSelection())
            End If
        End Function

        Private Async Sub UpdateServerFilesButton_Click(sender As Object, e As EventArgs) _
            Handles UpdateServerFilesButton.Click

            listServer.ListViewItemSorter = Nothing
            CheckControlContext()

            listServer.View = View.Details
            listLocal.View = View.Details
            localViewStyle.SelectedIndex = 2
            serverViewStyle.SelectedIndex = 2

            Dim newSortOrder As DirEntryComparer.DirEntrySortOrder
            newSortOrder = DirEntryComparer.DirEntrySortOrder.S_NAME
            remoteSorter.SortOrder = newSortOrder

            listServer.ListViewItemSorter = remoteSorter
            listServer.ListViewItemSorter = Nothing

            listLocal.ListViewItemSorter = Nothing
            CheckControlContext()

            newSortOrder = DirEntryComparer.DirEntrySortOrder.S_NAME
            localSorter.SortOrder = newSortOrder

            listLocal.ListViewItemSorter = localSorter
            listLocal.ListViewItemSorter = Nothing

            Dim item1 As ListViewItem
            Dim item2 As ListViewItem

            For Each item1 In listLocal.Items
                item1.Selected = False
            Next
            For Each item2 In listServer.Items
                item2.Selected = False
            Next

            Await UpdateServerFiles()
        End Sub

        Private Async Sub UpdateLocalFilesButton_Click(sender As Object, e As EventArgs) Handles UpdateLocalFilesButton.Click

            listServer.ListViewItemSorter = Nothing
            CheckControlContext()

            listServer.View = View.Details
            listLocal.View = View.Details
            localViewStyle.SelectedIndex = 2
            serverViewStyle.SelectedIndex = 2

            Dim newSortOrder As DirEntryComparer.DirEntrySortOrder
            newSortOrder = DirEntryComparer.DirEntrySortOrder.S_NAME
            remoteSorter.SortOrder = newSortOrder

            listServer.ListViewItemSorter = remoteSorter
            listServer.ListViewItemSorter = Nothing

            listLocal.ListViewItemSorter = Nothing
            CheckControlContext()

            newSortOrder = DirEntryComparer.DirEntrySortOrder.S_NAME
            localSorter.SortOrder = newSortOrder

            listLocal.ListViewItemSorter = localSorter
            listLocal.ListViewItemSorter = Nothing

            Dim item1 As ListViewItem
            Dim item2 As ListViewItem

            For Each item1 In listLocal.Items
                item1.Selected = False
            Next
            For Each item2 In listServer.Items
                item2.Selected = False
            Next

            Await UpdateLocalFiles()
        End Sub

        Private Async Function UpdateServerFiles() As Task

            Dim count1 As Integer = listLocal.Items.Count
            Dim count2 As Integer = listServer.Items.Count

            Dim item1 As ListViewItem
            Dim item2 As ListViewItem

            Dim a As Integer = 0
            Dim b As Integer = 0
            For i As Integer = 0 To count1
                For j As Integer = 0 To count2
                    If (count1 <> 0) Then
                        If (count2 = 0) Then
                            Dim q As Integer
                            For q = 0 To listLocal.Items.Count - 1
                                listLocal.Items(q).Selected = True
                            Next
                            i = count1 + 1
                            j = count2 + 1
                        Else
                            item1 = listLocal.Items(a)
                            item2 = listServer.Items(b)
                            If (item1.SubItems(0).Text = item2.SubItems(0).Text) Then

                                If item1.BackColor = Color.Yellow Then
                                    item1.Selected = True
                                    If (a = count1 - 1) Then
                                        i = count1 + 1
                                        j = count2 + 1
                                    Else
                                        a = a + 1
                                    End If
                                    If (b = count2 - 1) Then
                                    Else
                                        'b = b + 1
                                    End If
                                Else

                                    If (a = count1 - 1) Then
                                    Else
                                        a = a + 1
                                    End If
                                    If (b = count2 - 1) Then
                                    Else
                                        b = b + 1
                                    End If
                                End If
                            Else
                                item1.Selected = True
                                If (a = count1 - 1) Then
                                    i = count1 + 1
                                    j = count2 + 1
                                Else
                                    a = a + 1
                                End If
                                If (b = count2 - 1) Then
                                Else
                                    'b = b + 1
                                End If
                            End If
                            End
                        End If
                    End If
                Next
            Next

            If listLocal.SelectedItems.Count <> 0 Then
                Await upload()
            End If
        End Function

        'Private Sub syncBox_CheckedChanged(sender As Object, e As EventArgs) Handles syncBox.CheckedChanged
        '    If syncBox.Checked Then
        '        compareBox.Checked = True
        '        If (LmSystemCombo1.CurrentDir <> LMSystemCombo.VD_DESKTOP) Then
        '        End If
        '        If cboRemoteDir.Text <> "/" Then
        '            AttemptRemoteDirChange("/")
        '        End If
        '    End If
        'End Sub

        Friend WithEvents RibbonGroup10 As RibbonGroup
        Friend WithEvents RibbonGroup5 As RibbonGroup
        Friend WithEvents RibbonTabPageLocal As RibbonTabPage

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

        Friend WithEvents RibbonGroup9 As RibbonGroup
        Friend WithEvents RibbonTabPageLocalServer As RibbonTabPage
        Friend WithEvents listLocal As ListView
        Friend WithEvents ColumnLocalFile As ColumnHeader
        Friend WithEvents ColumnLocalSize As ColumnHeader
        Friend WithEvents ColumnLocalType As ColumnHeader
        Friend WithEvents ColumnLocalDate As ColumnHeader
        Friend WithEvents UpdateServerFilesButton As Button
        Friend WithEvents UpdateLocalFilesButton As Button
        Friend WithEvents Label2 As Label
        Friend WithEvents searchText As TextBox

        Private Sub searchText_TextChanged_1(sender As Object, e As EventArgs) Handles searchText.TextChanged
            If searchText.Text = "" Then
                If CurrentlyConnected() Then
                    RefreshRemoteFiles()
                    RefreshLocalFiles()

                    search = False
                Else
                    RefreshLocalFiles()

                    search = False
                End If
            Else
                If CurrentlyConnected() Then
                    SearchLocal()
                    SearchServer()
                    SaveConnections()

                    search = True

                    searchText.Focus()
                    searchText.SelectionStart = searchText.Text.Length
                Else
                    SearchLocal()
                    SaveConnections()

                    search = True

                    searchText.Focus()
                    searchText.SelectionStart = searchText.Text.Length
                End If
            End If
        End Sub

        Friend WithEvents ToolTip1 As ToolTip
        Friend WithEvents ScreenTip1 As ScreenTip

        'Private Sub compareBox_CheckedChanged(sender As Object, e As EventArgs) Handles compareBox.CheckedChanged
        '    If compareBox.Checked Then
        '        compareBool = True
        '        'to better compare files, upload them using ASCII mode
        '        If g_ftpConfig.defTransferMode = Xceed.Ftp.RepresentationType.Binary Then
        '            'message box
        '            Dim resp As Integer
        '            resp = MsgBox("For better results, do you want to change the upload type de ASCII?", MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "")
        '            If resp = vbYes Then
        '                'if yes
        '                g_ftpConfig.defTransferMode = Xceed.Ftp.RepresentationType.Ascii
        '            End If
        '        End If
        '    Else
        '        compareBool = False
        '    End If

        '    RefreshLocalFiles()
        '    RefreshRemoteFiles()
        'End Sub

        Friend WithEvents RibbonGroup12 As RibbonGroup

        Friend WithEvents contextualBoutonUploadLocal As Button
        Friend WithEvents contextualBoutonExecuteLocal As Button
        Friend WithEvents contextualBoutonCreateNewFolderLocal As Button
        Friend WithEvents contextualBoutonRefreshLocal As Button
        Friend WithEvents contextualBoutonRenameLocal As Button
        Friend WithEvents contextualBoutonDeleteLocal As Button
        Friend WithEvents contextualBoutonRefreshServer As Button
        Friend WithEvents contextualBoutonCreateNewFolderServer As Button
        Friend WithEvents contextualBoutonRenameServer As Button
        Friend WithEvents contextualBoutonDownloadServer As Button
        Friend WithEvents contextualBoutonDeleteServer As Button
        Friend WithEvents contextualBoutonExecuteServer As Button

        Private Sub listLocal_DragEnter(sender As Object, e As DragEventArgs) Handles listLocal.DragEnter
            If _
                (e.Data.GetDataPresent(DataFormats.Text) And e.Data.GetData(DataFormats.Text, True) = "LMSOFT.DOWNLOAD") And
                LmSystemCombo1.CurrentDir <> LMSystemCombo.VD_MY_COMPUTER Then
                e.Effect = DragDropEffects.Copy
            Else
                e.Effect = DragDropEffects.None
            End If
        End Sub

        Private Async Sub listLocal_DragDrop(sender As Object, e As DragEventArgs) Handles listLocal.DragDrop
            contextualBoutonDownloadServer.Enabled = False
            butDownloadXP.Enabled = False
            contextualBoutonUploadLocal.Enabled = False
            butUploadXP.Enabled = False
            Await DownloadServer(GetServerSelection())
        End Sub

        Private Sub listServer_DragEnter(sender As Object, e As DragEventArgs) Handles listServer.DragEnter
            If Not CurrentlyConnected() Then
                e.Effect = DragDropEffects.None
                Exit Sub
            End If

            If _
                e.Data.GetDataPresent(DataFormats.FileDrop) Or
                (e.Data.GetDataPresent(DataFormats.Text) And e.Data.GetData(DataFormats.Text, True) = "LMSOFT.UPLOAD") _
                Then
                e.Effect = DragDropEffects.Copy
            Else
                e.Effect = DragDropEffects.None
            End If
        End Sub

        Private Sub listServer_DragDrop(sender As Object, e As DragEventArgs) Handles listServer.DragDrop
            If e.Data.GetDataPresent(DataFormats.FileDrop) Then
                Dim colde As Collection
                colde = CreateDirEntryCollectionFromFilenames(e.Data.GetData(DataFormats.FileDrop))
                TimerRemoteDropColde = colde
                TimerRemoteDrop.Enabled = True
            Else
                Dim de As DirEntry
                Dim i As Integer
                Dim col As Collection
                col = CopySelectedIndexCollection(listLocal.SelectedIndices)

                Dim colde2 As New Collection
                For i = 1 To col.Count
                    de = listLocal.Items(col(i)).Tag
                    colde2.Add(de)
SKIP_FILE:
                Next

                TimerRemoteDropColde = colde2
                TimerRemoteDrop.Enabled = True
            End If
        End Sub

        Private Sub listLocal_ItemDrag(ByVal sender As Object, ByVal e As ItemDragEventArgs) Handles listLocal.ItemDrag
            If LocalSelection() = LMFTP_SELECTION_TYPE.NONE Or CurrentlyConnected() = False Then Exit Sub
            listLocal.DoDragDrop("LMSOFT.UPLOAD", DragDropEffects.Copy)
        End Sub

        Private Sub listServer_ItemDrag(ByVal sender As Object, ByVal e As ItemDragEventArgs) _
            Handles listServer.ItemDrag
            If RemoteSelection() = LMFTP_SELECTION_TYPE.NONE Or CurrentlyConnected() = False Then Exit Sub
            listServer.DoDragDrop("LMSOFT.DOWNLOAD", DragDropEffects.Copy)
        End Sub

        Friend WithEvents TimerRemoteDrop As System.Windows.Forms.Timer

        Private Async Sub TimerRemoteDrop_Tick(ByVal sender As Object, ByVal e As EventArgs) Handles TimerRemoteDrop.Tick
            TimerRemoteDrop.Enabled = False
            Await RemoteUploadFiles(TimerRemoteDropColde)
        End Sub

        Private Sub distributeSeconds(ByRef hours As Long, ByRef minutes As Short, ByRef seconds As Long)
            hours = seconds \ 3600
            seconds -= hours * 3600
            minutes = seconds \ 60
            seconds -= minutes * 60

            'Clamp les valeurs pour être certain qu'on fait pas de connerie à l'affichage
            If hours < 0 Then hours = 0
            If minutes < 0 Then minutes = 0
            If seconds < 0 Then seconds = 0

            If hours > 59 Then hours = 59
            If minutes > 59 Then minutes = 59
            If seconds > 59 Then seconds = 59
        End Sub

        Public Delegate Sub SetLabelTextDelegate(ByVal LabelObject As System.Windows.Forms.Label, ByVal Value As String)

        Public Sub SetLabelText(ByVal LabelObject As System.Windows.Forms.Label, ByVal Value As String)
            If LabelObject.InvokeRequired Then
                Dim dlg As New SetLabelTextDelegate(AddressOf SetLabelText)
                LabelObject.Invoke(dlg, New Object() {LabelObject, Value})
            Else
                LabelObject.Text = Value
            End If
        End Sub

        Public Delegate Sub SetProgressBarValueDelegate _
            (progressBarObject As System.Windows.Forms.ProgressBar, value As Integer)

        Public Sub SetProgressBarValue(progressBarObject As System.Windows.Forms.ProgressBar, value As Integer)
            If progressBarObject.InvokeRequired Then
                Dim dlg As New SetProgressBarValueDelegate(AddressOf SetProgressBarValue)
                progressBarObject.Invoke(dlg, New Object() {progressBarObject, value})
            Else
                progressBarObject.Value = value
            End If
        End Sub

        Public Delegate Sub RefreshProgressBarValueDelegate(progressBarObject As System.Windows.Forms.ProgressBar)

        Public Sub RefreshProgressBarValue(progressBarObject As System.Windows.Forms.ProgressBar)
            If progressBarObject.InvokeRequired Then
                Dim dlg As New RefreshProgressBarValueDelegate(AddressOf RefreshProgressBarValue)
                progressBarObject.Invoke(dlg, New Object() {progressBarObject})
            Else
                progressBarObject.Refresh()
            End If
        End Sub

        Private statuses As New Dictionary(Of String, Long)

        Private Function getStatusDifference(fileName As String, newValue As Long) As Long
            If statuses.ContainsKey(fileName) Then
                getStatusDifference = newValue - statuses(fileName)
            Else
                getStatusDifference = newValue
            End If
            statuses(fileName) = newValue
        End Function

        ReadOnly _nbTransferedLock As New Mutex()
        Public Sub FileTransfered()
            If Not execServer Then
                _nbTransferedLock.WaitOne()
                m_nbTransfered += 1
                _nbTransferedLock.ReleaseMutex()
                m_frmProgress.lblAllFiles.Invoke(Sub() m_frmProgress.lblAllFiles.Text = m_nbTransfered & " / " & m_nbTotalFiles & " (" & CType(m_nbTransfered / m_nbTotalFiles * 100, Integer) & "%)")
            End If
        End Sub

        Private ReadOnly _speeds As New Dictionary(Of Integer, Long)

        Private Function GetTransferSpeed() As Long
            GetTransferSpeed = 0
            For Each value As Long In _speeds.Values
                GetTransferSpeed += value
            Next
        End Function

        Private ReadOnly _avgSpeed As New Collection()

        Private Function GetAverageSpeed(current As Long) As Long
            GetAverageSpeed = 0
            _avgSpeed.Add(current)
            For Each speed As Long In _avgSpeed
                GetAverageSpeed += speed
            Next
            GetAverageSpeed /= _avgSpeed.Count
        End Function

        Private Sub ClearTransferData()
            m_frmFileAlreadyExists.action = False
            m_frmFileAlreadyExists.rename = False
            m_frmFileAlreadyExists.canceled = False
            m_frmFileAlreadyExists.skip = False
            m_frmFileAlreadyExists.overwrite = False

            renames.Clear()
            statuses.Clear()
            _speeds.Clear()
            _avgSpeed.Clear()
            m_lastUpdate = 0
            m_frmLog.clear()
            m_nbTransfered = 0
            m_nbTotalFiles = 0
            m_totalTransfered = 0
            m_totalSize = 0
        End Sub

        ReadOnly _totalTransferedLock As New Mutex()
        Public Sub FileTransfer(key As Integer, e As LMFileTransferStatusEventArgs)
            'Update the amount of data transfered since there is no way to get the total without using SendMultipleFiles
            _totalTransferedLock.WaitOne()
            m_totalTransfered += getStatusDifference(e.RemoteFileName, e.BytesTransferred)
            _totalTransferedLock.ReleaseMutex()
            BeginInvoke(Sub() FileTransferStatus(key, e))
        End Sub

        Private Sub FileTransferStatus(key As Integer, e As LMFileTransferStatusEventArgs)
            Dim total As Long = 0
            Dim percent As Short = 0
            Dim fileName As String = Replace(e.RemoteFileName, "/", "\")
            _speeds(key) = e.BytesPerSecond

            'Quand on download, le serveur peut ne pas fournir la taille totale du fichier
            If e.BytesTotal = 0 And e.BytesTransferred > 0 Then
                For Each entry As DirEntry In colFilestoTransfer
                    If entry.filename = fileName Then
                        total = entry.lSize
                        Exit For
                    End If
                Next
                If total > 0 Then
                    percent = e.BytesTransferred / total * 100
                End If
            Else
                total = e.BytesTotal
                percent = e.BytesPercent
            End If
            If percent > 100 Then
                percent = 100
            ElseIf percent < 0 Then
                'Can be -1 if there's an error
                percent = 0
            End If

            'Les fichiers de 0KB n'ont qu'un seul update a 0%
            If total = 0 Then
                m_frmProgress.updateProgressBar(100, fileName)
            Else
                m_frmProgress.updateProgressBar(percent, fileName)
            End If

            Dim progress As Integer = 100
            If m_totalSize > 0 Then
                progress = m_totalTransfered / m_totalSize * 100
                If progress > 100 Then
                    progress = 100
                End If
            End If

            'Byte progress of all files
            'SetLabelText(m_frmProgress.lblAllBytes, m_totalTransfered \ 1024 & " / " & m_totalSize \ 1024 & " " & ResMan.GetString("KB") & " (" & progress & "%)")
            m_frmProgress.lblAllBytes.Text = m_totalTransfered \ 1024 & " / " & m_totalSize \ 1024 & " " & ResMan.GetString("KB") & " (" & progress & "%)"

            'Progress bar for all files
            SetProgressBarValue(m_frmProgress.pbAll, progress)

            'First busy FTP connection is the current file
            If key = multiXceed.GetMainConnection() Then
                'Name of current file
                SetLabelText(m_frmProgress.lblFilename, fileName)

                'Byte progress of current file
                SetLabelText(m_frmProgress.lblCurrentBytes, e.BytesTransferred \ 1024 & " / " & total \ 1024 & " " & ResMan.GetString("KB") & " (" & percent & "%)")

                'Progress bar for current file
                SetProgressBarValue(m_frmProgress.pbCurrent, percent)

                'Refresh time limited to 1s
                If GetTickCount() - m_lastUpdate > 1000 Then
                    'Transfer speed of all connections
                    Dim speed As Long = GetTransferSpeed()

                    'Time remaining for current file
                    If e.BytesPerSecond > 0 Then
                        Dim seconds As Long = (total - e.BytesTransferred) / e.BytesPerSecond
                        Dim hours As Long
                        Dim minutes As Short
                        distributeSeconds(hours, minutes, seconds)
                        SetLabelText(m_frmProgress.lblCurrentTime,
                                     hours & " " & ResMan.GetString("Hours") & " " & minutes & " " &
                                     ResMan.GetString("Minutes") & " " & seconds & " " & ResMan.GetString("Seconds"))
                    End If

                    'Time remaining for all files
                    If speed > 0 Then
                        Dim seconds As Long = (m_totalSize - m_totalTransfered) / speed
                        Dim hours As Long
                        Dim minutes As Short
                        distributeSeconds(hours, minutes, seconds)
                        SetLabelText(m_frmProgress.lblAllTime,
                                     hours & " " & ResMan.GetString("Hours") & " " & minutes & " " &
                                     ResMan.GetString("Minutes") & " " & seconds & " " & ResMan.GetString("Seconds"))
                    End If

                    'Transfer speed
                    SetLabelText(m_frmProgress.lblCurrentSpeed,
                                 CType(speed / 1024, Integer) & " " & ResMan.GetString("KBS"))
                    SetLabelText(m_frmProgress.lblAvgSpeed,
                                 CType(GetAverageSpeed(speed) / 1024, Integer) & " " & ResMan.GetString("KBS"))

                    m_lastUpdate = GetTickCount()
                End If
            End If
        End Sub

        'Public Sub XceedFtp1_FileTransferStatus(totalBytesTransferred As Integer, totalBytesPerSecond As Integer, filename As String)

        '    CurrentThread.CurrentCulture = m_cultureInfo
        '    CurrentThread.CurrentUICulture = m_cultureInfo

        '    If totalBytesTransferred > m_currentFileSize Then
        '        m_currentFileSize = totalBytesTransferred
        '    End If

        '    Dim str As String = ""

        '    str = FormatBigNum(totalBytesTransferred) + " / " + FormatBigNum(m_currentFileSize) + "  (" + FormatBigNum(CInt(totalBytesTransferred / m_currentFileSize * 100)) + "%)"
        '    SetLabelText(m_frmProgress.lblCurrentBytes, str)

        '    str = FormatBigNum(m_totalTransfered + totalBytesTransferred) + " / " + FormatBigNum(m_totalSize) + "  (" + FormatBigNum(CInt((m_totalTransfered + totalBytesTransferred) / m_totalSize * 100)) + "%)"
        '    SetLabelText(m_frmProgress.lblAllBytes, str)

        '    If GetTickCount() - m_lastUpdate > 2000 Or (m_totalTransfered = 0 And m_frmProgress.pbCurrent.Value = 0) Then
        '        'Estimate bytes per second
        '        Dim bps As Long
        '        bps = (m_totalTransfered + (m_currentFileSize * m_frmProgress.pbCurrent.Value / 100)) / ((GetTickCount() - m_transferStart) / 1000)
        '        If bps = 0 Then bps = 1

        '        str = CStr(CInt(totalBytesPerSecond / 1024)) + " " + ResMan.GetString("KBS")
        '        SetLabelText(m_frmProgress.lblCurrentSpeed, str)

        '        str = CStr(CInt(bps / 1024)) + " " + ResMan.GetString("KBS")
        '        SetLabelText(m_frmProgress.lblAvgSpeed, str)

        '        'Calc time left (total)
        '        Dim total As Long
        '        Dim transfered As Long
        '        Dim remaining As Long
        '        total = m_totalSize
        '        transfered = m_totalTransfered + totalBytesTransferred
        '        remaining = total - transfered

        '        Dim secTot As Long
        '        Dim minTot As Long
        '        Dim hourTot As Long

        '        DistributeSeconds(remaining / bps, hourTot, minTot, secTot)
        '        If hourTot = -1 Then
        '            str = ResMan.GetString("NA")
        '            SetLabelText(m_frmProgress.lblAllTime, str)
        '        Else
        '            str = CStr(hourTot) + " " + ResMan.GetString("Hours") + "  " + CStr(minTot) + " " + ResMan.GetString("Minutes") + "  " + CStr(secTot) + " " + ResMan.GetString("Seconds")
        '            SetLabelText(m_frmProgress.lblAllTime, str)
        '        End If

        '        'Calc time left (current)
        '        total = m_currentFileSize
        '        transfered = totalBytesTransferred
        '        remaining = total - transfered

        '        Dim secCur As Long
        '        Dim minCur As Long
        '        Dim hourCur As Long

        '        DistributeSeconds(remaining / bps, hourCur, minCur, secCur)
        '        If hourCur = -1 Then
        '            str = ResMan.GetString("NA")
        '            SetLabelText(m_frmProgress.lblCurrentTime, str)
        '        Else
        '            str = CStr(hourCur) + " " + ResMan.GetString("Hours") + "  " + CStr(minCur) + " " + ResMan.GetString("Minutes") + "  " + CStr(secCur) + " " + ResMan.GetString("Seconds")
        '            SetLabelText(m_frmProgress.lblCurrentTime, str)
        '        End If
        '        m_lastUpdate = GetTickCount()
        '    End If

        '    m_frmProgress.pbCurrent.Maximum = 100
        '    m_frmProgress.pbAll.Maximum = 100
        '    Dim i As Integer = 0

        '    i = totalBytesTransferred / m_currentFileSize * 100
        '    If i > 100 Then
        '        i = 100
        '    End If
        '    SetProgressBarValue(m_frmProgress.pbCurrent, i)


        '    m_frmProgress.updateProgressBar(i, filename)


        '    i = (m_totalTransfered + totalBytesTransferred) / m_totalSize * 100
        '    If i > 100 Then
        '        i = 100
        '    End If
        '    SetProgressBarValue(m_frmProgress.pbAll, i)

        '    RefreshProgressBarValue(m_frmProgress.pbCurrent)
        '    RefreshProgressBarValue(m_frmProgress.pbAll)

        'End Sub

        Public Function ExtractFoldername(filepath As String) As String

            If filepath.Trim().EndsWith("\") Then
                filepath = filepath.Remove(filepath.Length - 1, 1)
            End If

            Dim position As Integer = filepath.LastIndexOf("\"c)

            filepath = filepath.Substring(position + 1)
            Return filepath
        End Function

        Friend WithEvents AdvandcedDelete As Button

        Private Sub advancedDelete()
            'S'assure que quelque chose est sélectionné
            If RemoteSelection() = LMFTP_SELECTION_TYPE.NONE Then
                MsgBox(ResMan.GetString("OneOrMoreItemRequired"), MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            Dim frm As New FormOlderThan(Me)
            frm.ShowDialog()

            If frm.blnOkPressed Then
                'Demande une confirmation à l'usager
                Dim strConfirm As String
                If RemoteSelection() = LMFTP_SELECTION_TYPE.SINGLE_FILE Then
                    strConfirm = ResMan.GetString("ConfirmDeleteSingleFile") + " " + listServer.SelectedItems(0).Text +
                                 " ?"
                Else
                    strConfirm = ResMan.GetString("ConfirmDeleteMultipleFiles")
                End If

                Dim resp As Integer
                resp = MsgBox(strConfirm, MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "")
                If resp <> vbYes Then Exit Sub

                DeleteRemoteFiles(Format(frm.dtDate.Value, "yyyy-MM-dd") + " " + Format(frm.dtTime.Value, "HH:mm:ss"))
            End If

            frm.Dispose()
        End Sub

        Private Sub AdvandcedDelete_Click(sender As Object, e As EventArgs) Handles AdvandcedDelete.Click
            advancedDelete()
        End Sub

        Private Sub FormMain_LocationChanged(sender As Object, e As EventArgs) Handles MyBase.LocationChanged
            If Me.WindowState = FormWindowState.Minimized And TransferInProgress() Then
                m_frmProgress.Visible = False
            ElseIf TransferInProgress() Then
                m_frmProgress.Visible = True
            End If
        End Sub

        Private Sub FormMain_Closing(ByVal sender As Object, ByVal e As CancelEventArgs) Handles MyBase.Closing
            If FtpOperationInProgress Then

                'Annule la commande active
                Try
                    If multiXceed.IsBusy Then
                        m_abortBatch = True
                        multiXceed.Abort()
                    End If
                Catch
                End Try

                'Disconnecte!
                Try
                    If multiXceed.IsConnected Then multiXceed.Disconnect()
                Catch
                End Try
            End If

            If Me.WindowState <> FormWindowState.Maximized Then
                SaveSetting("LMSOFT FTP Site Manager", "Disposition", "FormMain_Left", Me.Left)
                SaveSetting("LMSOFT FTP Site Manager", "Disposition", "FormMain_Top", Me.Top)
                SaveSetting("LMSOFT FTP Site Manager", "Disposition", "FormMain_Width", Me.Width)
                SaveSetting("LMSOFT FTP Site Manager", "Disposition", "FormMain_Height", Me.Height)
            End If
            SaveSetting("LMSOFT FTP Site Manager", "Disposition", "FormMain_WindowState", Me.WindowState)

            SaveSetting("LMSOFT FTP Site Manager", "Disposition", "LocalView", Me.listLocal.View)
            SaveSetting("LMSOFT FTP Site Manager", "Disposition", "ColumnLocalFile", ColumnLocalFile.Width)
            SaveSetting("LMSOFT FTP Site Manager", "Disposition", "ColumnLocalSize", ColumnLocalSize.Width)
            SaveSetting("LMSOFT FTP Site Manager", "Disposition", "ColumnLocalType", ColumnLocalType.Width)
            SaveSetting("LMSOFT FTP Site Manager", "Disposition", "ColumnLocalDate", ColumnLocalDate.Width)

            SaveSetting("LMSOFT FTP Site Manager", "Disposition", "RemoteView", Me.listServer.View)
            SaveSetting("LMSOFT FTP Site Manager", "Disposition", "ColumnRemoteFile", ColumnServerFile.Width)
            SaveSetting("LMSOFT FTP Site Manager", "Disposition", "ColumnRemoteSize", ColumnServerSize.Width)
            SaveSetting("LMSOFT FTP Site Manager", "Disposition", "ColumnRemoteType", ColumnServerType.Width)
            SaveSetting("LMSOFT FTP Site Manager", "Disposition", "ColumnRemoteDate", ColumnServerDate.Width)

            'End 'Shutdown forcé si jamais FTP reviens pas...
        End Sub

        Private Function IsAppBatch() As Boolean
            Dim BatchInfoPlaceHolder As String
            BatchInfoPlaceHolder = ResMan.GetString("RES_REGKEY", New CultureInfo("en-US"))
            Dim i As Integer
            For i = 10 To 250 - 1
                If Mid(BatchInfoPlaceHolder, i + 1, 1) <> "2" Then Return True
            Next

            MsgBox(ResMan.GetString("RES_NOBATCHINFO"), MsgBoxStyle.OkOnly, ResMan.GetString("RES_WARNING"))
            Return False
        End Function

        Private Sub FormMain_Activated(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Activated
            Static firstTime As Boolean = True
            If firstTime Then
                GiveLocalFocus()
                firstTime = False

                SkinManager.LoadEmbeddedTheme(EmbeddedTheme.Office2010Silver, Product.Ribbon)
                SkinManager.LoadEmbeddedTheme(EmbeddedTheme.Office2010Silver, Product.NavigationBar)
                SkinManager.LoadEmbeddedTheme(EmbeddedTheme.Office2010Silver, Product.Common)
            End If
        End Sub

        Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
        Friend WithEvents Panel8 As System.Windows.Forms.Panel
        Friend WithEvents StatusBar1 As StatusBar
        Friend WithEvents StatusBarNotificationsArea1 As StatusBarNotificationsArea
        Friend WithEvents StatusBarPane2 As StatusBarPane
        Friend WithEvents LabelLocal As Label
        Friend WithEvents StatusBarControlsArea1 As StatusBarControlsArea
        Friend WithEvents StatusBarPane1 As StatusBarPane
        Friend WithEvents LabelNumberLocal As Label
        Friend WithEvents Panel9 As System.Windows.Forms.Panel
        Friend WithEvents Panel1 As System.Windows.Forms.Panel
        Friend WithEvents Panel6 As System.Windows.Forms.Panel
        Friend WithEvents LmSystemCombo1 As LMSystemCombo
        Friend WithEvents Panel4 As System.Windows.Forms.Panel
        Friend WithEvents localViewStyle As System.Windows.Forms.ComboBox
        Friend WithEvents butUpDirXP1 As System.Windows.Forms.Button
        Friend WithEvents listServer As ListView
        Friend WithEvents ColumnServerFile As ColumnHeader
        Friend WithEvents ColumnServerSize As ColumnHeader
        Friend WithEvents ColumnServerType As ColumnHeader
        Friend WithEvents ColumnServerDate As ColumnHeader
        Friend WithEvents StatusBar2 As StatusBar
        Friend WithEvents StatusBarNotificationsArea2 As StatusBarNotificationsArea
        Friend WithEvents StatusBarPane4 As StatusBarPane
        Friend WithEvents LabelServer As Label
        Friend WithEvents StatusBarControlsArea2 As StatusBarControlsArea
        Friend WithEvents StatusBarPane3 As StatusBarPane
        Friend WithEvents LabelNumberServer As Label
        Friend WithEvents Panel3 As System.Windows.Forms.Panel
        Friend WithEvents Panel7 As System.Windows.Forms.Panel
        Friend WithEvents cboRemoteDir As System.Windows.Forms.ComboBox
        Friend WithEvents Panel5 As System.Windows.Forms.Panel
        Friend WithEvents serverViewStyle As System.Windows.Forms.ComboBox
        Friend WithEvents butUpDirRemoteXP1 As System.Windows.Forms.Button
        Friend WithEvents Panel10 As System.Windows.Forms.Panel
        Friend WithEvents Separator3 As Separator
        Friend WithEvents RibbonTabPage1 As RibbonTabPage
        Friend WithEvents RibbonTabPage2 As RibbonTabPage
        Friend WithEvents RibbonTabPageOptions As RibbonTabPage
        Friend WithEvents RibbonGroup2 As RibbonGroup
        Friend WithEvents RibbonGroup3 As RibbonGroup
        Friend WithEvents RibbonGroup4 As RibbonGroup
        Friend WithEvents RibbonGroup7 As RibbonGroup
        Friend WithEvents RibbonGroup6 As RibbonGroup
        Friend WithEvents RibbonGroup11 As RibbonGroup
        Friend WithEvents BackstageViewSeparator3 As BackstageViewSeparator
        Friend WithEvents BackstageViewSeparator4 As BackstageViewSeparator

        Private Sub Help_Click(sender As Object, e As EventArgs) Handles butHelp.Click
            System.Diagnostics.Process.Start(ResMan.GetString("HelpLink"))
        End Sub

        Private Sub BackstageViewButton2_Click(sender As Object, e As EventArgs) Handles butAbout.Click
            Dim frm As New FormAbout()
            frm.m_Version = Application.ProductVersion
            frm.m_ServicePack = "0"
            frm.ShowDialog(Me)
        End Sub

        Friend WithEvents ribTabControlOpen As TabControl
        Friend WithEvents Panel12 As Panel
        Friend WithEvents ribButOpenOK As Button
        Friend WithEvents TabPage2 As TabPage
        Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
        Friend WithEvents ListView1 As ListView
        Friend WithEvents TabPage1 As TabPage
        Friend WithEvents ListViewRecent As ListView
        Friend WithEvents UcExplorerBrowser1 As UCExplorerBrowser


        Private Sub UpdateListViewRecent()
            Dim li As ListViewItem

            Dim fi As New FileInfo(Application.ExecutablePath)
            Dim apppath As String = fi.Directory.FullName + "\"

            ListViewRecent.Items.Clear()
            ImageListRecent.Images.Clear()
            'ImageListRecent.ImageSize = New Size(255, 255)

            Dim recent As New RecentWCProjects()

            ListViewRecent.BeginUpdate()
            Dim deletedRecent As Boolean = False

            'Projets WC6
            For i As Integer = 0 To recent.GetNbHistoryFiles
                Dim filename As String = recent.GetHistoryFile(i)
                If filename Is Nothing Or filename = "" Then Continue For

                'If Not IO.File.Exists(filename) Then 'On doit les enlever sinon ça peut sticker longtemps...
                '    recent.RemoveHistoryFile(filename)
                '    deletedRecent = True
                '    Continue While
                'End If

                Dim cbmp As Bitmap
                Try
                    Dim thumbnail As String = GetThumbnailFilename(filename)
                    If thumbnail <> "" Then
                        cbmp = New Bitmap(thumbnail)
                    Else
                        cbmp = New Bitmap(apppath + "notfound.bmp")
                    End If
                Catch ex As Exception
                    Continue For
                End Try

                'ImageListRecent.Images.Add(cbmp.m_bmp)

                System.GC.WaitForPendingFinalizers()
                Dim bmp As New Bitmap(255, 255, PixelFormat.Format32bppArgb)
                Dim rect As Rectangle
                GetBmpBestFitRect(cbmp, 235, 235, rect)
                Dim gc As Graphics = Graphics.FromImage(bmp)
                Dim gp As New GraphicsPath()
                AddRoundRect(gp, 0, 0, 254, 254, 15)
                gc.FillPath(New SolidBrush(Color.FromArgb(239, 246, 253)), gp)
                gc.DrawPath(New Pen(Color.FromArgb(139, 160, 188)), gp)
                Try
                    gc.DrawImage(cbmp, CInt(rect.X + 10), CInt(rect.Y + 10), rect.Width, rect.Height)
                Catch
                    Debug.Assert(0) _
                    'Nico a eu un trouble ici... je vois pas comment mais ça devrait empêcher le crash si ça arrive à nouveau
                End Try
                ImageListRecent.Images.Add(bmp)

                Dim fio As New FileInfo(filename)
                li = ListViewRecent.Items.Add(fio.Name.Substring(0, fio.Name.Length - fio.Extension.Length()))
                li.ToolTipText = fio.FullName
                li.Tag = filename
                li.ImageIndex = ImageListRecent.Images.Count - 1 'i

                i += 1
            Next

            'Projets MC
            For i As Integer = 0 To recent.GetNbHistoryFilesMC
                Dim filename As String = recent.GetHistoryFileMC(i)
                If filename Is Nothing Or filename = "" Then Continue For

                'If Not IO.File.Exists(filename) Then 'On doit les enlever sinon ça peut sticker longtemps...
                '    recent.RemoveHistoryFile(filename)
                '    deletedRecent = True
                '    Continue While
                'End If

                Dim cbmp As Bitmap
                Try
                    Dim thumbnail As String = GetThumbnailFilename(filename)
                    If thumbnail <> "" Then
                        cbmp = New Bitmap(thumbnail)
                    Else
                        cbmp = New Bitmap(apppath + "notfound.bmp")
                    End If
                Catch ex As Exception
                    Continue For
                End Try

                'ImageListRecent.Images.Add(cbmp.m_bmp)

                System.GC.WaitForPendingFinalizers()
                Dim bmp As New Bitmap(255, 255, PixelFormat.Format32bppArgb)
                Dim rect As Rectangle
                GetBmpBestFitRect(cbmp, 235, 235, rect)
                Dim gc As Graphics = Graphics.FromImage(bmp)
                Dim gp As New GraphicsPath()
                AddRoundRect(gp, 0, 0, 254, 254, 15)
                gc.FillPath(New SolidBrush(Color.FromArgb(239, 246, 253)), gp)
                gc.DrawPath(New Pen(Color.FromArgb(139, 160, 188)), gp)
                Try
                    gc.DrawImage(cbmp, CInt(rect.X + 10), CInt(rect.Y + 10), rect.Width, rect.Height)
                Catch
                    Debug.Assert(0) _
                    'Nico a eu un trouble ici... je vois pas comment mais ça devrait empêcher le crash si ça arrive à nouveau
                End Try
                ImageListRecent.Images.Add(bmp)

                Dim fio As New FileInfo(filename)
                li = ListViewRecent.Items.Add(fio.Name.Substring(0, fio.Name.Length - fio.Extension.Length()))
                li.ToolTipText = fio.FullName
                li.Tag = filename
                li.ImageIndex = ImageListRecent.Images.Count - 1 'i

                i += 1
            Next
            ListViewRecent.EndUpdate()

            If deletedRecent Then
                'recent.Save()
            End If

            If ListViewRecent.Items.Count > 0 Then
                ListViewRecent.Items(0).Selected = True
            End If
        End Sub

        Friend WithEvents ImageListRecent As ImageList

        Public Sub GetBmpBestFitRect(bmp As Bitmap, ByVal nDestWidth As Integer, ByVal nDestHeight As Integer,
                                     ByRef rect As Rectangle)
            Dim nBmpWidth, nBmpHeight As Integer

            rect.X = 0
            rect.Y = 0
            rect.Width = nDestWidth
            rect.Height = nDestHeight

            nBmpWidth = bmp.Width
            nBmpHeight = bmp.Height

            If nBmpWidth = 0 Or nBmpHeight = 0 Or nDestWidth = 0 Or nDestHeight = 0 Then
                Return
            End If

            If nDestWidth / CDbl(nBmpWidth) = nDestHeight / CDbl(nBmpHeight) Then
                Return
            End If

            If nDestWidth / CDbl(nBmpWidth) > nDestHeight / CDbl(nBmpHeight) Then
                rect.Width = Int((nDestHeight * nBmpWidth) / CDbl(nBmpHeight) + 0.5)
                rect.X = Int((nDestWidth - rect.Width) / 2)
            Else
                rect.Height = Int((nDestWidth * nBmpHeight) / CDbl(nBmpWidth) + 0.5)
                rect.Y = Int((nDestHeight - rect.Height) / 2)
            End If
        End Sub

        Public Function GetThumbnailFilename(ByVal prj As String) As String
            'If chkShowThumbnail.Checked = False Then Return ""

            Dim fi As New FileInfo(prj)
            Dim pathprj As String = fi.DirectoryName

            Dim pagename As String = GetPageName(prj)
            If pagename = "" Then Return ""

            pagename = pagename.Replace(".\", pathprj + "\") 'util.FileToAbsolutePath(pathprj + "\", pagename)

            fi = New FileInfo(pagename)
            Dim thumbFile As String
            pagename = Mid(fi.Name, 1, Len(fi.Name) - Len(fi.Extension))

            thumbFile = fi.DirectoryName + "\~tn_" + pagename + ".png"
            If File.Exists(thumbFile) Then Return thumbFile

            thumbFile = fi.DirectoryName + "\~tn_" + pagename + ".gif"
            If File.Exists(thumbFile) Then Return thumbFile

            Return ""
        End Function

        Public Sub AddRoundRect(ByVal gp As GraphicsPath, ByVal X As Double, ByVal Y As Double, ByVal width As Double,
                                ByVal height As Double, ByVal radius As Double)
            gp.AddLine(CInt(Int(X + radius)), CInt(Int(Y)), CInt(Int(X + width - (radius * 2))), CInt(Int(Y)))
            If radius > 0 Then _
                gp.AddArc(CInt(Int(X + width - (radius * 2))), CInt(Int(Y)), CInt(Int(radius * 2)), CInt(Int(radius * 2)), 270,
                          90)
            gp.AddLine(CInt(Int(X + width)), CInt(Int(Y + radius)), CInt(Int(X + width)),
                       CInt(Int(Y + height - (radius * 2))))
            If radius > 0 Then _
                gp.AddArc(CInt(Int(X + width - (radius * 2))), CInt(Int(Y + height - (radius * 2))), CInt(Int(radius * 2)),
                          CInt(Int(radius * 2)), 0, 90)
            gp.AddLine(CInt(Int(X + width - (radius * 2))), CInt(Int(Y + height)), CInt(Int(X + radius)),
                       CInt(Int(Y + height)))
            If radius > 0 Then _
                gp.AddArc(CInt(Int(X)), CInt(Int(Y + height - (radius * 2))), CInt(Int(radius * 2)), CInt(Int(radius * 2)), 90,
                          90)
            gp.AddLine(CInt(Int(X)), CInt(Int(Y + height - (radius * 2))), CInt(Int(X)), CInt(Int(Y + radius)))
            If radius > 0 Then gp.AddArc(CInt(Int(X)), CInt(Int(Y)), CInt(Int(radius * 2)), CInt(Int(radius * 2)), 180, 90)
            gp.CloseFigure()
        End Sub

        Private Function GetPageName(ByVal projectname As String) As String
            Dim ficIn As StreamReader = New StreamReader(projectname, Encoding.UTF8)

            If projectname.EndsWith(".xsc") Then
                Try
                    While Not ficIn.EndOfStream
                        Dim str As String = ficIn.ReadLine.Trim
                        Dim idx As Integer = InStr(str, "FirstNode=")
                        If idx > 0 Then
                            Dim pagename As String = Mid(str, idx + 10)
                            ficIn.Close()
                            Return pagename
                        End If
                    End While
                    ficIn.Close()
                Catch ex As Exception
                    Return ""
                End Try
            Else
                Try
                    While Not ficIn.EndOfStream
                        If ficIn.ReadLine.Trim = "GENERAL {" Then
                            Dim pagename As String = ficIn.ReadLine.Trim()
                            ficIn.Close()
                            Return pagename
                        End If
                    End While
                    ficIn.Close()
                Catch ex As Exception
                    Return ""
                End Try
            End If
            Return ""
        End Function

        Friend WithEvents RibbonGroup13 As RibbonGroup
        Friend WithEvents butToggleSynchBrowsing As ToggleButton
        Friend WithEvents butToggleDirCompare As ToggleButton

        Private Sub butToggleSynchBrowsing_PressedChanged(sender As Object, e As EventArgs) _
            Handles butToggleSynchBrowsing.PressedChanged
            If butToggleSynchBrowsing.Pressed Then
                butToggleDirCompare.Pressed = True
                If (LmSystemCombo1.CurrentDir <> LMSystemCombo.VD_DESKTOP) Then
                End If
                If cboRemoteDir.Text <> "/" Then
                    AttemptRemoteDirChange("/")
                End If
            End If
        End Sub

        Private Sub butToggleDirCompare_PressedChanged(sender As Object, e As EventArgs) _
            Handles butToggleDirCompare.PressedChanged
            If butToggleDirCompare.Pressed Then
                compareBool = True
                'to better compare files, upload them using ASCII mode
                If g_ftpConfig.defTransferMode = RepresentationType.Binary Then
                    'message box
                    Dim resp As Integer
                    resp = MsgBox("For better results, do you want to change the upload type de ASCII?",
                                  MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "")
                    If resp = vbYes Then
                        'if yes
                        g_ftpConfig.defTransferMode = RepresentationType.Ascii
                    End If
                End If
            Else
                compareBool = False
            End If

            RefreshLocalFiles()
            RefreshRemoteFiles()
        End Sub

        Friend WithEvents RibbonGroup8 As RibbonGroup
        Friend WithEvents Panel2 As System.Windows.Forms.Panel

        <DllImport("user32")>
        Public Shared Function SetForegroundWindow(hwnd As IntPtr) As Integer
        End Function

        Private Sub FormMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            ' La fenêtre ne part pas au premier plan pour une raison inconnue
            SetForegroundWindow(Handle)
            ' On ferme le splash screen quand la fenêtre principale est loadée
            Invoke(Sub() My.Application.SplashScreen.Close())
        End Sub

        ' Il faut mettre la fenêtre en plein écran seulement après qu'elle soit affichée pour éviter un problème d'affichage du ribbon
        Private Sub FormMain_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
            Me.WindowState = FormWindowState.Maximized
        End Sub

        ' Handler du double click d'un fichier ou dossier local
        Private Async Sub listLocal_ItemActivate(sender As Object, e As EventArgs) Handles listLocal.ItemActivate
            If listLocal.FocusedItem.Text = ".." Then
                Try
                    Dim dir As New DirectoryInfo(LmSystemCombo1.CurrentDir)
                    If dir.Exists AndAlso dir.Parent.Exists Then
                        LmSystemCombo1.CurrentDir = dir.Parent.FullName
                    End If
                Catch
                End Try
                Exit Sub
            End If
            Dim item As DirEntry = DirectCast(listLocal.FocusedItem.Tag, DirEntry)
            If item.dType = DirEntryType.DET_FILE Then
                ' Si c'est un fichier, on effectue l'action définie
                If g_ftpConfig.openOnLocalDblClick = 0 Then
                    Await upload()
                Else
                    ExecuteLocal()
                End If
            ElseIf item.dType = DirEntryType.DET_MY_COMPUTER Then
                LmSystemCombo1.CurrentDir = LMSystemCombo.VD_MY_COMPUTER
            Else
                ' Si c'est un dossier ou un drive, on s'y rend
                LmSystemCombo1.CurrentDir = item.fullpath
            End If
        End Sub

        ' Handler du bouton retour arrière de la navigation locale
        Private Sub butUpDirXP1_Click(sender As Object, e As EventArgs) Handles butUpDirXP1.Click
            ' S'il y a un dossier dans le stack des dossiers précédents, on se rend a ce dossier
            If _lastFolder.Count > 0 Then
                _backed = True
                LmSystemCombo1.CurrentDir = _lastFolder.Pop()
            End If
        End Sub

        ' Handler du bouton refresh local
        Private Sub contextualBoutonRefreshLocal_Click_1(sender As Object, e As EventArgs) _
            Handles contextualBoutonRefreshLocal.Click
            RefreshLocalFiles()
        End Sub

        ' Lorsque la ListView des fichiers locaux perd le focus, on doit déselectionner ses items pour éviter la confusion
        Private Sub listLocal_Leave(sender As Object, e As EventArgs) Handles listLocal.Leave
            listLocal.SelectedItems.Clear()
        End Sub

        ' Lorsque la ListView des fichiers du serveur perd le focus, on doit déselectionner ses items pour éviter la confusion
        Private Sub listServer_Leave(sender As Object, e As EventArgs) Handles listServer.Leave
            listServer.SelectedItems.Clear()
        End Sub

        Private Sub listServer_GotFocus(sender As Object, e As EventArgs) Handles listServer.GotFocus, listServer.MouseDown
            If RibbonFile.CurrentTabPage IsNot RibbonTabPage2 Then
                If CurrentlyConnected() Then
                    RibbonFile.CurrentTabPage = RibbonTabPage2
                End If
            End If
        End Sub

        Private Sub listLocal_GotFocus(sender As Object, e As EventArgs) Handles listLocal.GotFocus, listLocal.MouseDown
            If RibbonFile.CurrentTabPage IsNot RibbonTabPage1 Then
                If CurrentlyConnected() Then
                    RibbonFile.CurrentTabPage = RibbonTabPage1
                End If
            End If
        End Sub

        ' Handler du double click d'un fichier ou dossier du serveur
        Private Async Sub listServer_ItemActivate(sender As Object, e As EventArgs) Handles listServer.ItemActivate
            If CurrentlyConnected() Then
                If listServer.FocusedItem Is Nothing Then
                    Exit Sub
                End If
                If listServer.FocusedItem.Text = ".." Then
                    Cursor = Cursors.WaitCursor
                    If multiXceed.ChangeToParentFolder() Then
                        _lastServerFolder.Push(cboRemoteDir.Text)
                        UpdateRemoteBar(multiXceed.GetCurrentFolder())
                    End If
                    Cursor = DefaultCursor
                    Exit Sub
                End If
                Dim item As DirEntry = DirectCast(listServer.FocusedItem.Tag, DirEntry)
                If item.dType <> DirEntryType.DET_FILE Then
                    ' Si c'est un dossier, on s'y rend
                    Cursor = Cursors.WaitCursor
                    If multiXceed.SetCurrentFolder(item.filename) Then
                        _lastServerFolder.Push(cboRemoteDir.Text)
                        UpdateRemoteBar(multiXceed.GetCurrentFolder())
                    End If
                    Cursor = DefaultCursor
                Else
                    If g_ftpConfig.openOnLocalDblClick = 0 Then
                        Await DownloadServer(GetServerSelection())
                    Else
                        ExecuteServer()
                    End If
                End If
            Else
                EstablishConnection(getConnectionFromDisplayName(listServer.SelectedItems(0).Text))
            End If
        End Sub

        ReadOnly _lastServerFolder As New Stack()

        Private Sub UpdateRemoteBar(remotePath As String)
            cboRemoteDir.Items.Clear()
            Dim start As String = "/"
            Dim position As Integer = 0
            While position <> -1
                If start <> "/" Then
                    start += "/"
                End If
                start += remotePath.Substring(0, position)
                remotePath = remotePath.Remove(0, position + 1)
                position = remotePath.IndexOf("/", System.StringComparison.Ordinal)
                cboRemoteDir.Items.Add(start)
            End While
            If start <> "/" Then
                cboRemoteDir.Items.Add(start & "/" & remotePath)
                cboRemoteDir.Text = start & "/" & remotePath
            ElseIf remotePath.Length > 0 Then
                cboRemoteDir.Items.Add(start & remotePath)
                cboRemoteDir.Text = start & remotePath
            Else
                cboRemoteDir.Text = start
            End If
            RefreshRemoteFiles()
        End Sub

        ' Handler du ComboBox de dossier du serveur
        Private Sub cboRemoteDir_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboRemoteDir.SelectionChangeCommitted
            _lastServerFolder.Push(multiXceed.GetCurrentFolder())
            Cursor = Cursors.WaitCursor
            If multiXceed.SetCurrentFolder(cboRemoteDir.Text) Then
                UpdateRemoteBar(cboRemoteDir.Text)
            Else
                cboRemoteDir.Text = _lastServerFolder.Pop()
            End If
            Cursor = DefaultCursor
        End Sub

        Public Function DeleteFailure(fileName As String) As Integer
            If multiXceed.Aborted Then
                Return 0
            End If
            DeleteFailure = MsgBox(ResMan.GetString("remoteDeleteFailure") + " " + fileName,
                                   MsgBoxStyle.Exclamation Or MsgBoxStyle.AbortRetryIgnore)
        End Function

        Public Sub Disconnected()
            CheckControlContext()
        End Sub

        Public Sub Exception(ex As Exception)
            If InvokeRequired Then
                Invoke(Sub() Exception(ex))
            Else
                If ex.InnerException IsNot Nothing Then
                    ex = ex.InnerException
                End If
                MsgBox(ResMan.GetString("ExceptionMsg") + vbCrLf + ex.Message, MsgBoxStyle.Critical, "")
            End If
        End Sub

        Private Sub butUpDirRemoteXP1_Click(sender As Object, e As EventArgs) Handles butUpDirRemoteXP1.Click
            ' S'il y a un dossier dans le stack des dossiers précédents, on se rend a ce dossier
            If _lastServerFolder.Count > 0 Then
                Cursor = Cursors.WaitCursor
                If multiXceed.SetCurrentFolder(_lastServerFolder.Pop()) Then
                    UpdateRemoteBar(multiXceed.GetCurrentFolder())
                End If
                Cursor = DefaultCursor
            End If
        End Sub

        'Handler for global keyboard shortcuts
        Private Sub GlobalKeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
            If e.KeyCode = Keys.F1 Then
                Help_Click(Nothing, Nothing)
            ElseIf e.KeyCode = Keys.F5 Then
                refresh_click(Nothing, Nothing)
                refreshServer_click(Nothing, Nothing)
            End If
        End Sub

        'Handler for keyboard shortcuts on local list
        Private Sub listLocal_KeyDown(sender As Object, e As KeyEventArgs) Handles listLocal.KeyDown
            If e.KeyCode = Keys.A AndAlso e.Control Then
                listLocal.MultiSelect = True
                For Each item As ListViewItem In listLocal.Items
                    item.Selected = True
                Next
                CheckControlContext()
                'ElseIf e.KeyCode = Keys.F5 Then
                '    refresh_click(Nothing, Nothing)
            ElseIf e.KeyCode = Keys.Delete Then
                delete_click(Nothing, Nothing)
            ElseIf e.KeyCode = Keys.F2 Then
                rename_click(Nothing, Nothing)
            End If
        End Sub

        'Handler for keyboard shortcuts on server list
        Private Sub listServer_KeyDown(sender As Object, e As KeyEventArgs) Handles listServer.KeyDown
            If e.KeyCode = Keys.A AndAlso e.Control Then
                listServer.MultiSelect = True
                For Each item As ListViewItem In listServer.Items
                    item.Selected = True
                Next
                CheckControlContext()
                'ElseIf e.KeyCode = Keys.F5 Then
                '    refreshServer_click(Nothing, Nothing)
            ElseIf e.KeyCode = Keys.Delete Then
                deleteServer_click(Nothing, Nothing)
            ElseIf e.KeyCode = Keys.F2 Then
                renameServer_click(Nothing, Nothing)
            End If
        End Sub

        Private Declare Unicode Function GetPrivateProfileString Lib "kernel32" _
        Alias "GetPrivateProfileStringW" (ByVal lpApplicationName As String,
        ByVal lpKeyName As String, ByVal lpDefault As String,
        ByVal lpReturnedString As String, ByVal nSize As Int32,
        ByVal lpFileName As String) As Int32

        Private Declare Unicode Function WritePrivateProfileString Lib "kernel32" _
        Alias "WritePrivateProfileStringW" (ByVal lpApplicationName As String,
        ByVal lpKeyName As String, ByVal lpString As String,
        ByVal lpFileName As String) As Int32

        Dim currentProject As String = Nothing
        Private Sub ListViewRecent_ItemActivate(sender As Object, e As EventArgs) Handles ListViewRecent.ItemActivate
            OpenProject()
        End Sub

        Private Sub ListView1_ItemActivate(sender As Object, e As EventArgs) Handles ListView1.ItemActivate
            OpenProject()
        End Sub

        Private Sub OpenProject()
            Dim ProjectFound As Boolean = False
            If CurrentlyConnected() Then
                Disconnect(False, True)
            End If
            Dim project As ListViewItem
            If ribTabControlOpen.SelectedTabPage.Name = ribTabControlOpen.TabPages(0).Name Then
                project = ListViewRecent.SelectedItems(0)
            Else
                project = ListView1.SelectedItems(0)
            End If
            Dim projectFolder As String = project.Tag.ToString.Remove(project.Tag.ToString.LastIndexOf("\", StringComparison.Ordinal) + 1)
            currentProject = projectFolder
            Dim connection As String = projectFolder & "lmftp.ini"
            Dim buff As String = Space(250)
            GetPrivateProfileString("Connection", "DisplayName", "", buff, 250, connection)
            Dim connectionName As String = buff.Remove(buff.IndexOf(vbNullChar, StringComparison.Ordinal))
            If connectionName <> "" Then
                For i As Integer = 1 To g_connections.Count
                    Dim conn As LMSOFTHostingServer = g_connections(i)
                    If conn.displayName = connectionName Then
                        If conn.localDir = "" Then
                            conn.localDir = projectFolder & "Web"
                        End If
                        buff = Space(250)
                        GetPrivateProfileString("Connection", "RemoteFolder", "", buff, 250, connection)
                        conn.remoteDir = FixRemoteDir(buff.Remove(buff.IndexOf(vbNullChar, StringComparison.Ordinal)))
                        If Not EstablishConnection(conn) Then
                            RibbonFile.CurrentTabPage = RibbonTabConnection
                        End If
                        BackstageView1.Hide()
                        ProjectFound = True
                    End If
                Next
            End If
            If Not ProjectFound Then
                MsgBox(ResMan.GetString("noProjectFTP"), MsgBoxStyle.Exclamation)
                Exit Sub
            End If
            RibbonFile.CurrentTabPage = RibbonTabConnection
            BackstageView1.Hide()
            If g_connections.Count = 0 Then
                AddConnection(True)
            End If
        End Sub

        Private Sub ListViewRecent_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListViewRecent.SelectedIndexChanged
            If ribTabControlOpen.SelectedTabPage.Name = ribTabControlOpen.TabPages(0).Name And ListViewRecent.SelectedItems.Count = 1 Then
                ribButOpenOK.Enabled = True
            Else
                ribButOpenOK.Enabled = False
            End If
        End Sub

        Private Sub ListView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListView1.SelectedIndexChanged
            If ribTabControlOpen.SelectedTabPage.Name <> ribTabControlOpen.TabPages(0).Name And ListView1.SelectedItems.Count = 1 Then
                ribButOpenOK.Enabled = True
            Else
                ribButOpenOK.Enabled = False
            End If
        End Sub

        Private Sub ribButOpenOK_Click(sender As Object, e As EventArgs) Handles ribButOpenOK.Click
            OpenProject()
        End Sub

        Friend WithEvents ImageListBrowse As System.Windows.Forms.ImageList
        Private Sub UcExplorerBrowser1_SelectionChanged(ByVal newFolder As String) Handles UcExplorerBrowser1.SelectionChanged
            ListView1.Items.Clear()
            ImageListBrowse.Images.Clear()
            ribButOpenOK.Enabled = False
            If newFolder Is Nothing Then Exit Sub

            Me.Cursor = Cursors.WaitCursor

            Dim fi As New IO.FileInfo(Application.ExecutablePath)
            Dim apppath As String = fi.Directory.FullName + "\"

            Dim projects() As String
            projects = UcExplorerBrowser1.GetProjects()

            ListView1.BeginUpdate()
            For Each project As String In projects
                Dim cbmp As Bitmap
                Try
                    Dim thumbnail As String = GetThumbnailFilename(project)
                    If thumbnail <> "" Then
                        cbmp = New Bitmap(thumbnail)
                    Else
                        cbmp = New Bitmap(apppath + "notfound.bmp")
                    End If
                Catch ex As Exception
                    Continue For
                End Try

                System.GC.WaitForPendingFinalizers()
                Dim bmp As New Bitmap(255, 255, PixelFormat.Format32bppArgb)
                Dim rect As Rectangle
                GetBmpBestFitRect(cbmp, 235, 235, rect)
                Dim gc As Graphics = Graphics.FromImage(bmp)
                Dim gp As New GraphicsPath()
                AddRoundRect(gp, 0, 0, 254, 254, 15)
                gc.FillPath(New SolidBrush(Color.FromArgb(239, 246, 253)), gp)
                gc.DrawPath(New Pen(Color.FromArgb(139, 160, 188)), gp)
                Try
                    gc.DrawImage(cbmp, CInt(rect.X + 10), CInt(rect.Y + 10), rect.Width, rect.Height)
                Catch
                    Debug.Assert(0) _
                    'Nico a eu un trouble ici... je vois pas comment mais ça devrait empêcher le crash si ça arrive à nouveau
                End Try
                ImageListBrowse.Images.Add(bmp)

                Dim fio As New FileInfo(project)
                Dim li As ListViewItem = ListView1.Items.Add(fio.Name.Substring(0, fio.Name.Length - fio.Extension.Length()))
                li.ToolTipText = fio.FullName
                li.Tag = project
                li.ImageIndex = ImageListBrowse.Images.Count - 1
            Next
            ListView1.EndUpdate()
            Me.Cursor = Cursors.Default
        End Sub

        Private Sub ribTabControlOpen_SelectedTabPageChanged(sender As Object, e As TabPageChangedEventArgs) Handles ribTabControlOpen.SelectedTabPageChanged
            If ribTabControlOpen.SelectedTabPage Is TabPage1 Then
                If ListViewRecent.SelectedItems.Count = 1 Then
                    ribButOpenOK.Enabled = True
                Else
                    ribButOpenOK.Enabled = False
                End If
            Else
                If ListView1.SelectedItems.Count = 1 Then
                    ribButOpenOK.Enabled = True
                Else
                    ribButOpenOK.Enabled = False
                End If
            End If
        End Sub

        Private Sub contextualBoutonExecuteServer_Click(sender As Object, e As EventArgs) Handles contextualBoutonExecuteServer.Click
            openServer_click(sender, e)
        End Sub
        Friend WithEvents RibbonGroup14 As Elegant.Ui.RibbonGroup
        Friend WithEvents butOptions As Elegant.Ui.Button
        Friend WithEvents butHelp As Elegant.Ui.Button
        Friend WithEvents butAbout As Elegant.Ui.Button

        Private Sub RibbonTabPage1_Click(sender As Object, e As EventArgs) Handles RibbonTabPage1.MouseDown
            If listLocal.Focused = False Then
                listLocal.Focus()
            End If
        End Sub

        Private Sub RibbonFile_CurrentTabPageChanged(sender As Object, e As EventArgs) Handles RibbonFile.CurrentTabPageChanged
            If RibbonFile.CurrentTabPage Is RibbonTabPage1 Then
                listLocal.Focus()
            ElseIf RibbonFile.CurrentTabPage Is RibbonTabPage2 Then
                listServer.Focus()
            End If
        End Sub
        Friend WithEvents SplitContainer3 As System.Windows.Forms.SplitContainer

        Private Sub SplitContainer3_SplitterMoved(sender As Object, e As SplitterEventArgs) Handles SplitContainer3.SplitterMoved
            If e.SplitX > SplitContainer3.Panel2MinSize Then
                SplitContainer1.SplitterDistance += e.SplitX - SplitContainer3.Panel1MinSize
                SplitContainer3.SplitterDistance = SplitContainer3.Panel1MinSize
            End If
        End Sub
        Friend WithEvents imgToolbars As System.Windows.Forms.ImageList
        Friend WithEvents panelBtnsActionsXP As System.Windows.Forms.Panel
        Friend WithEvents butDownloadXP As FTPSiteManager3.LMButtonXP
        Friend WithEvents butUploadXP As FTPSiteManager3.LMButtonXP

        Private Sub SplitContainer3_Panel1_SizeChanged(sender As Object, e As EventArgs) Handles SplitContainer3.Panel1.SizeChanged
            panelBtnsActionsXP.Top = (SplitContainer1.Panel1.Height - panelBtnsActionsXP.Height) / 2
        End Sub

        Private Sub listServer_ColumnClick(sender As Object, e As ColumnClickEventArgs) Handles listServer.ColumnClick
            Dim newSortOrder As DirEntryComparer.DirEntrySortOrder

            Select Case e.Column
                Case 0
                    newSortOrder = DirEntryComparer.DirEntrySortOrder.S_NAME
                Case 1
                    newSortOrder = DirEntryComparer.DirEntrySortOrder.S_SIZE
                Case 2
                    newSortOrder = DirEntryComparer.DirEntrySortOrder.S_TYPE
                Case 3
                    newSortOrder = DirEntryComparer.DirEntrySortOrder.S_DATE
            End Select

            If newSortOrder <> remoteSorter.SortOrder Then
                remoteSorter.SortOrder = newSortOrder
            Else
                remoteSorter.Reverse = Not remoteSorter.Reverse
            End If

            listServer.ListViewItemSorter = remoteSorter
            listServer.ListViewItemSorter = Nothing

        End Sub

        Private Sub listLocal_ColumnClick(sender As Object, e As ColumnClickEventArgs) Handles listLocal.ColumnClick
            Dim newSortOrder As DirEntryComparer.DirEntrySortOrder

            Select Case e.Column
                Case 0
                    newSortOrder = DirEntryComparer.DirEntrySortOrder.S_NAME
                Case 1
                    newSortOrder = DirEntryComparer.DirEntrySortOrder.S_SIZE
                Case 2
                    newSortOrder = DirEntryComparer.DirEntrySortOrder.S_TYPE
                Case 3
                    newSortOrder = DirEntryComparer.DirEntrySortOrder.S_DATE
            End Select

            If newSortOrder <> remoteSorter.SortOrder Then
                remoteSorter.SortOrder = newSortOrder
            Else
                remoteSorter.Reverse = Not remoteSorter.Reverse
            End If

            listLocal.ListViewItemSorter = remoteSorter
            listLocal.ListViewItemSorter = Nothing

        End Sub
    End Class
End Namespace