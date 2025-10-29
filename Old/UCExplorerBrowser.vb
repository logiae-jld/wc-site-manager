Imports System.Runtime.InteropServices
Imports System.Resources
Imports Microsoft.Win32

Public Class UCExplorerBrowser
    Private m_resMan As New ResourceManager("FTPSiteManager3.strings", Me.GetType().Assembly)


    <DllImport("shell32.dll", CharSet:=CharSet.Auto)> Friend Shared Function SHGetFileInfo(ByVal pszPath As String, ByVal dwFileAttributes As Integer, ByRef psfi As SHFILEINFO, ByVal cbFileInfo As Integer, ByVal uFlags As Integer) As IntPtr
    End Function

    <DllImport("shell32.dll", CharSet:=CharSet.Auto)> Friend Shared Function SHGetFileInfo(ByVal pidl As Integer, ByVal dwFileAttributes As Integer, ByRef psfi As SHFILEINFO, ByVal cbFileInfo As Integer, ByVal uFlags As Integer) As IntPtr
    End Function

    Private Declare Function ScreenToClient Lib "user32.dll" (ByVal hwnd As Integer, ByRef lpPoint As POINTAPI) As Integer
    Private Declare Function SHGetSpecialFolderLocation Lib "shell32" (ByVal hwndOwner As Integer, ByVal nFolder As Integer, ByRef pidl As Integer) As Integer
    Private Declare Sub CoTaskMemFree Lib "ole32" (ByVal pv As Integer)

    Private Structure POINTAPI
        Dim X As Integer
        Dim Y As Integer
    End Structure

    <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Auto)>
    Friend Structure SHFILEINFO
        Public hIcon As IntPtr
        Public iIcon As Integer
        Public dwAttributes As UInteger
        <MarshalAs(UnmanagedType.ByValTStr, SizeConst:=260)>
        Public szDisplayName As String
        <MarshalAs(UnmanagedType.ByValTStr, SizeConst:=80)>
        Public szTypeName As String
    End Structure

    <DllImport("User32.dll", CharSet:=CharSet.Auto)> Public Shared Function DestroyIcon(ByVal hIcon As IntPtr) As Integer
    End Function

    Public Class SubClass
        Inherits System.Windows.Forms.NativeWindow

        Public Event CallBackProc(ByRef m As Message)

        Public Sub New(ByVal handle As IntPtr)
            MyBase.AssignHandle(handle)
        End Sub

        Protected Overrides Sub WndProc(ByRef m As Message)
            RaiseEvent CallBackProc(m)
        End Sub

        Public Sub CallDefWndProc(ByRef m As Message)
            MyBase.WndProc(m)
        End Sub
    End Class

    Private WithEvents TreeSC As SubClass

    Private Const WM_LBUTTONDOWN As Long = &H201
    Private Const WM_LBUTTONUP As Long = &H202
    Private Const WM_LBUTTONDBLCLK As Long = &H203
    Private Const WM_ERASEBKGND As Long = &H14
    Private Const WM_KEYUP As Integer = &H101

    Dim imgSmallIcons As New ImageList()
    Dim permanentDisplayNames(2) As String 'Desktop / My Documents / My Computer

    Private Const SHGFI_ICON As Integer = &H100
    Private Const SHGFI_SMALLICON As Integer = &H1
    Private Const SHGFI_DISPLAYNAME As Integer = &H200
    Private Const SHGFI_PIDL As Integer = &H8

    Private nIndex As Integer = 0

    Private Enum IMAGE_INDEXES
        IMG_DESKTOP = 0
        IMG_MY_DOCUMENTS = 1
        IMG_MY_COMPUTER = 2
    End Enum

    Public Enum LM_ENTRY_LEVEL
        DESKTOP = 0
        COMPUTER = 1
        DRIVES = 2
        FOLDER = 3
    End Enum

    Public Event SelectionChanged(ByVal newFolder As String)
    Public Event ProjectFound(ByVal fullPath As String)
    Public Sub RaiseProjectFoundEvent(ByVal fullpath As String)
        RaiseEvent ProjectFound(fullpath)
    End Sub

    Public Const VD_DESKTOP As String = "<DESKTOP>"
    Public Const VD_MY_COMPUTER As String = "<MY.COMPUTER>"
    Public Const VD_MY_NETWORK_PLACES As String = "<MY.NETWORK.PLACES>"

    Public Sub New()
        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        'SMALL ICONS
        Dim displayName As String

        imgSmallIcons.ColorDepth = ColorDepth.Depth32Bit
        imgSmallIcons.ImageSize = New Size(16, 16)
        imgSmallIcons.TransparentColor = Color.FromArgb(255, 255, 255)

        'DESKTOP
        'm_iconExtractor.GetIconFromCLSID(0, False, hBitmap, displayName)
        'GetBitmap(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), displayName)
        'imgSmallIcons.Images.Add(Image.FromHbitmap(New IntPtr(hBitmap)))
        displayName = m_resMan.GetString("RES_ERROR")
        'Try
        GetBitmapFromCLSID(0, displayName)
        'Catch
        '    MsgBox("ERROR DESKTOP")
        'End Try
        permanentDisplayNames(IMAGE_INDEXES.IMG_DESKTOP) = displayName

        'MY DOCUMENTS
        'm_iconExtractor.GetIconFromCLSID(5, False, hBitmap, displayName)
        'GetBitmap(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), displayName)
        'imgSmallIcons.Images.Add(Image.FromHbitmap(New IntPtr(hBitmap)))
        displayName = m_resMan.GetString("RES_ERROR")
        'Try
        GetBitmapFromCLSID(5, displayName)
        'Catch
        '    MsgBox("ERROR DOCUMENTS")
        'End Try
        permanentDisplayNames(IMAGE_INDEXES.IMG_MY_DOCUMENTS) = displayName

        'MY COMPUTER
        'm_iconExtractor.GetIconFromCLSID(17, False, hBitmap, displayName)
        'imgSmallIcons.Images.Add(Image.FromHbitmap(New IntPtr(hBitmap)))
        'GetBitmap(Environment.GetFolderPath(Environment.SpecialFolder.MyComputer), displayName)
        displayName = m_resMan.GetString("RES_ERROR")
        'Try
        GetBitmapFromCLSID(17, displayName)
        'Catch
        '    MsgBox("ERROR COMPUTER")
        'End Try
        permanentDisplayNames(IMAGE_INDEXES.IMG_MY_COMPUTER) = displayName

        'Add any initialization after the InitializeComponent() call
        TreeSC = New SubClass(TreeView1.Handle)
        RefreshTree()
    End Sub

    Public Class LMTreeNode
        Inherits TreeNode

        Public m_canExpand As Boolean
        Public m_text As String
        Public m_imgIndex As Integer
        Public m_level As LM_ENTRY_LEVEL
        Public m_fullPath As String

        Public Sub New(ByVal text As String, ByVal imgIndex As Integer, ByVal level As LM_ENTRY_LEVEL, ByVal fullpath As String)
            m_text = text
            m_imgIndex = imgIndex
            m_level = level
            m_fullPath = FixDirBackSlash(fullpath)
            m_canExpand = False

            'MsgBox("Text: " + text + vbCrLf + _
            '       "Index: " + imgIndex.ToString() + vbCrLf + _
            '       "level: " + level.ToString() + vbCrLf + _
            '       "fullpath: " + fullpath)


            'MsgBox("Mes Documents: '" + Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "'")

            'Si c'est un drive on vérifie s'il est ready (pour les floppy, USB, CD/DVD, etc.
            Dim isReady As Boolean = True
            If m_fullPath.Length <= 3 Then
                Dim d As New IO.DriveInfo(m_fullPath.Chars(0))
                If Not d.IsReady Then isReady = False
            End If

            If Not m_fullPath.StartsWith("<") AndAlso isReady Then
                'Dim canRead As Security.Permissions.FileIOPermission = New Security.Permissions.FileIOPermission(Security.Permissions.FileIOPermissionAccess.PathDiscovery, m_fullPath)
                'Dim denied As Security.Permissions.FileIOPermission = New Security.Permissions.FileIOPermission(Security.Permissions.FileIOPermissionAccess.NoAccess, m_fullPath)
                'If Security.SecurityManager.IsGranted(canRead) AndAlso Security.SecurityManager.IsGranted(denied) Then
                Try
                    Dim len As Integer = IO.Directory.GetDirectories(m_fullPath).Length
                    If len > 0 Then m_canExpand = True
                Catch
                    m_canExpand = False
                End Try
                'Else
                '    Me.Text = text
                'End If
            End If

            Me.Text = text
        End Sub

        Public Enum HIT_TYPE
            TRIANGLE
            ICON
            TEXT
        End Enum

        Public Function NodeBounds(ByVal type As HIT_TYPE) As Rectangle
            Dim triangle As Rectangle = New Rectangle(Me.Level * 19, Me.Bounds.Y, 10, Me.Bounds.Height)
            If type = HIT_TYPE.TRIANGLE Then Return triangle

            Dim icon As Rectangle = New Rectangle(triangle.Right + 2, Me.Bounds.Y, 16, Me.Bounds.Height)
            If type = HIT_TYPE.ICON Then Return icon

            Dim g As Graphics = Me.TreeView.CreateGraphics()
            Dim txtlen As Integer = CInt(g.MeasureString(Me.m_text, Me.TreeView.Font).Width)
            Dim label As New Rectangle(icon.Right + 5, Me.Bounds.Top, txtlen, Me.Bounds.Height)
            g.Dispose()
            Return label
        End Function 'NodeBounds

        Public Sub RefreshNode(ByRef uc As UCExplorerBrowser)
            If Me.m_fullPath.StartsWith("<") Then
                uc.Cursor = Cursors.Default
                Return
            End If

            'If Me.Nodes.Count > 0 Then Exit Sub 'already filled
            Me.Nodes.Clear() 'On refresh tout le temps

            uc.Cursor = Cursors.WaitCursor

            'Folder deleted since refresh?
            If Not IO.Directory.Exists(Me.m_fullPath) Then
                Debug.Assert(IO.Directory.Exists(Me.m_fullPath))
                uc.Cursor = Cursors.Default
                Exit Sub
            End If

            'Find sub folders
            Dim di As New IO.DirectoryInfo(Me.m_fullPath)
            For Each sd As IO.DirectoryInfo In di.GetDirectories
                Dim displayName As String = ""
                Dim imageIndex As Integer = uc.GetBitmap(sd.FullName, displayName)
                Me.Nodes.Add(New LMTreeNode(displayName, imageIndex, LM_ENTRY_LEVEL.FOLDER, sd.FullName))
            Next

            uc.Cursor = Cursors.Default
        End Sub
    End Class

    Public Function GetProjects() As String()
        If TreeView1.SelectedNode Is Nothing Then Return Nothing
        Dim node As LMTreeNode = TreeView1.SelectedNode

        Dim projects As New ArrayList()

        'Dossier acutel
        Try
            Dim files() As String
            files = IO.Directory.GetFiles(node.m_fullPath, "*.lwc", IO.SearchOption.TopDirectoryOnly)
            For Each file As String In files
                projects.Add(file)
            Next
            files = IO.Directory.GetFiles(node.m_fullPath, "*.lmc", IO.SearchOption.TopDirectoryOnly)
            For Each file As String In files
                projects.Add(file)
            Next
        Catch 'Access violation possible ici si on accède un dossier protégé...
        End Try

        'Sous dossiers immédiats
        Try
            'Dim folders() As String
            For Each folder As String In IO.Directory.GetDirectories(node.m_fullPath)
                Try
                    Dim files() As String
                    files = IO.Directory.GetFiles(folder, "*.lwc", IO.SearchOption.TopDirectoryOnly)
                    For Each file As String In files
                        projects.Add(file)
                    Next
                    files = IO.Directory.GetFiles(folder, "*.lmc", IO.SearchOption.TopDirectoryOnly)
                    For Each file As String In files
                        projects.Add(file)
                    Next
                Catch 'Access violation possible ici si on accède un dossier protégé...
                End Try
            Next
        Catch 'Access violation possible ici si on accède un dossier protégé...
        End Try

        'Package ca dans un string array
        Dim ret() As String
        ReDim ret(projects.Count - 1)

        For i As Integer = 0 To projects.Count - 1
            ret(i) = CType(projects(i), String)
        Next

        Return ret
    End Function

    'S'assure qu'un répertoire est bien terminé par un \
    Shared Function FixDirBackSlash(ByVal directory As String) As String
        If Mid(directory, 1, 1) = "<" Then Return directory
        Try
            'Ajoute le backslash si manquant
            If Mid(directory, Len(directory), 1) <> "\" Then
                directory += "\"
            End If

            'S'assure que le drive est en majuscule!
            directory = UCase(Mid(directory, 1, 1)) + Mid(directory, 2)
        Catch
        End Try
        Return directory
    End Function

    <DllImport("kernel32.dll", SetLastError:=True)> _
    Public Shared Sub SetLastError(ByVal errorCode As Integer)
    End Sub
    Private Declare Function GetLastError Lib "kernel32" () As Integer

    Private Function GetBitmapFromCLSID(ByVal clsid As Integer, ByRef displayName As String) As Integer
        'Dim tc As Integer = Environment.TickCount()

        Dim si As SHFILEINFO = New SHFILEINFO()

        Dim pidl As Integer
        SetLastError(0)
        SHGetSpecialFolderLocation(Me.Handle.ToInt32, clsid, pidl)
        'Dim err As Integer = GetLastError()
        'If err Then
        '    MsgBox("ERROR LOC: " + err.ToString())
        'End If

        'MsgBox("2")

        SetLastError(0)
        SHGetFileInfo(pidl, 0, si, Marshal.SizeOf(si), SHGFI_ICON Or SHGFI_SMALLICON Or SHGFI_DISPLAYNAME Or SHGFI_PIDL)
        'err = GetLastError()
        'If err Then
        '    MsgBox("ERROR FI: " + err.ToString())
        'End If

        'MsgBox("ICON: " + si.hIcon.ToString())

        'MsgBox("3")

        displayName = si.szDisplayName

        Dim ico As Icon = Nothing

        Try
            ico = System.Drawing.Icon.FromHandle(si.hIcon)
            imgSmallIcons.Images.Add(ico)
        Catch
            Dim fi As New System.IO.FileInfo(Application.ExecutablePath)
            ico = New System.Drawing.Icon(fi.DirectoryName + "\x.ico")
            displayName = "???"
            imgSmallIcons.Images.Add(ico)
        End Try

        'MsgBox("4")

        DestroyIcon(si.hIcon)
        CoTaskMemFree(pidl)

        'displayName += " " + CStr(Environment.TickCount() - tc) + " ms"

        Return imgSmallIcons.Images.Count - 1
    End Function


    Public Function GetBitmap(ByVal item As String, ByRef displayName As String) As Integer
        'Dim tc As Integer = Environment.TickCount()
#If DEBUG Then
        If item = "X:\" Or item = "Z:\" Then
            displayName = item
            Return imgSmallIcons.Images.Count - 1
        End If
#End If

        Dim si As SHFILEINFO = New SHFILEINFO()
        Try
            SHGetFileInfo(item, 0, si, Marshal.SizeOf(si), SHGFI_ICON Or SHGFI_SMALLICON Or SHGFI_DISPLAYNAME)
        Catch
            'RPC exception... Je sais pas pourquoi ça throw ca des fois pas rapport.. mais le résultat est bon quand même
        End Try
        displayName = si.szDisplayName
        imgSmallIcons.Images.Add(System.Drawing.Icon.FromHandle(si.hIcon))
        DestroyIcon(si.hIcon)

        'displayName += " " + CStr(Environment.TickCount() - tc) + " ms"

        Return imgSmallIcons.Images.Count - 1
    End Function

    Public Sub RefreshTree()
        'Flush les images "dynamiques"

        While imgSmallIcons.Images.Count > 3
            imgSmallIcons.Images.RemoveAt(imgSmallIcons.Images.Count - 1)
        End While

        TreeView1.Nodes.Clear()

        Dim desktop As TreeNode = New LMTreeNode(permanentDisplayNames(IMAGE_INDEXES.IMG_DESKTOP), IMAGE_INDEXES.IMG_DESKTOP, LM_ENTRY_LEVEL.DESKTOP, VD_DESKTOP)
        TreeView1.Nodes.Add(desktop)

        Dim mydoc As String = ""
        Try
            mydoc = Environment.GetFolderPath(Environment.SpecialFolder.Personal)
        Catch
        End Try
        If mydoc = "" Then
            Dim key As RegistryKey = Registry.CurrentUser.OpenSubKey("Software\Microsoft\Windows\CurrentVersion\Explorer\Shell Folders", False)
            If Not key Is Nothing Then
                mydoc = key.GetValue("Personal")
            End If
        End If
        If mydoc <> "" Then TreeView1.Nodes.Add(New LMTreeNode(permanentDisplayNames(IMAGE_INDEXES.IMG_MY_DOCUMENTS), IMAGE_INDEXES.IMG_MY_DOCUMENTS, LM_ENTRY_LEVEL.COMPUTER, mydoc))


        Dim mycomp As TreeNode = New LMTreeNode(permanentDisplayNames(IMAGE_INDEXES.IMG_MY_COMPUTER), IMAGE_INDEXES.IMG_MY_COMPUTER, LM_ENTRY_LEVEL.COMPUTER, VD_MY_COMPUTER)
        TreeView1.Nodes.Add(mycomp)
        'ComboBox1.Items.Add(New LMSystemComboItem("My Network Places", imgFolderIcons.Images(IMAGE_INDEXES.IMG_FOLDER), LM_ENTRY_LEVEL.COMPUTER, VD_MY_NETWORK_PLACES))

        'Add desktop directories (current user)
        Dim filename As String
        Dim path As String = ""
        Dim displayName As String = ""
        Dim imageIndex As String

        Try
            path = FixDirBackSlash(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory))
        Catch
        End Try

        If path <> "" Then
            filename = Dir(path + "*.*", FileAttribute.Directory)
            While filename <> ""
                Try
                    If GetAttr(path + filename) And FileAttribute.Directory Then
                        imageIndex = GetBitmap(path + filename, displayName)
                        desktop.Nodes.Add(New LMTreeNode(displayName, imageIndex, LM_ENTRY_LEVEL.COMPUTER, path + filename))
                    End If
                Catch
                End Try
                filename = Dir()
            End While
        End If

        'Add desktop directories (All Users)
        'path = FixDirBackSlash(Replace(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), Environment.UserName, "All Users"))
        'path = Environment.GetEnvironmentVariable("ALLUSERSPROFILE") + "\Desktop\"
        Try
            Dim key As Microsoft.Win32.RegistryKey
            key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey("SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Shell Folders", False)
            path = key.GetValue("Common Desktop") + "\"
        Catch
            MsgBox("TODO")
            'TODO : Message pas trouvé all users desktop dir
        End Try

        filename = Dir(path + "*.*", FileAttribute.Directory)
        While filename <> ""
            Try
                If GetAttr(path + filename) And FileAttribute.Directory Then
                    imageIndex = GetBitmap(path + filename, displayName)
                    desktop.Nodes.Add(New LMTreeNode(displayName, imageIndex, LM_ENTRY_LEVEL.COMPUTER, path + filename))
                End If
            Catch
            End Try
            filename = Dir()
        End While

        'Check if inserted items match selection
        'For i = 0 To TreeView1.Nodes.Count - 1
        '    Dim item As LMTreeNode
        '    item = TreeView1.Nodes(i)
        '    If item.m_fullPath = m_currentDir Then
        '        TreeView1.SelectedNode = TreeView1.Nodes(i)
        '        Exit For
        '    End If
        'Next

        'Add drives
        Dim index As Integer
        index = 0
        Dim drives() As String
        Dim drive As String
        drives = IO.Directory.GetLogicalDrives()

        For Each drive In drives
            imageIndex = GetBitmap(drive, displayName)
            'TreeView1.Nodes.Insert(3 + index, New LMTreeNode(displayName, imageIndex, LM_ENTRY_LEVEL.DRIVES, drive))
            mycomp.Nodes.Add(New LMTreeNode(displayName, imageIndex, LM_ENTRY_LEVEL.DRIVES, drive))
            index += 1

            'If TreeView1.SelectedNode Is Nothing And m_currentDir <> "" Then
            '    'Determiner si le current drive est celui du current dir
            '    If UCase(Mid(m_currentDir, 1, 3)) = drive And UCase(m_currentDir) <> drive Then
            '        'Split le path
            '        Dim dirs() As String
            '        dirs = m_currentDir.Split("\")
            '        Dim currentPath As String
            '        currentPath = FixDirBackSlash(dirs(0))
            '        Dim j As Integer
            '        For j = 1 To UBound(dirs)
            '            If dirs(j) = "" Then Exit For
            '            currentPath = FixDirBackSlash(currentPath + dirs(j))

            '            imageIndex = GetBitmap(currentPath, displayName)
            '            TreeView1.Nodes.Insert(3 + index, New LMTreeNode(displayName, imageIndex, LM_ENTRY_LEVEL.FOLDER + j, currentPath))
            '            index += 1
            '        Next
            '    End If
            'End If
        Next

        mycomp.Expand()
        desktop.Expand()

        'For i = 0 To TreeView1.Nodes.Count - 1
        '    Dim item As LMTreeNode
        '    item = TreeView1.Nodes(i)
        '    If m_currentDir = item.m_fullPath Then
        '        TreeView1.SelectedNode = TreeView1.Nodes(i)
        '        Exit For
        '    End If
        'Next

        If TreeView1.SelectedNode Is Nothing Then TreeView1.SelectedNode = TreeView1.Nodes(0)
    End Sub

    Private Sub TreeView1_AfterSelect(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TreeView1.AfterSelect
        Dim item As LMTreeNode = TreeView1.SelectedNode()
        If item Is Nothing Then
            RaiseEvent SelectionChanged(Nothing)
            Return
        End If

        RaiseEvent SelectionChanged(item.m_fullPath)
    End Sub

    Public Shadows Property Enabled() As Boolean
        Get
            Return TreeView1.Enabled
        End Get
        Set(ByVal Value As Boolean)
            TreeView1.Enabled = Value
            TreeView1.Refresh()
        End Set
    End Property

    Private Sub TreeView1_DrawNode(ByVal sender As Object, ByVal e As System.Windows.Forms.DrawTreeNodeEventArgs) Handles TreeView1.DrawNode
        'ALEX 2011: Cas vraiment fucké... La node est affichée mais n'a pas encore de bounds..
        'C'est suivi d'un autre call au draw avec les bons params alors on skip!!!
        If e.Bounds.Top = 0 And e.Bounds.Left = 0 And e.Bounds.Width = 0 And e.Bounds.Height = 0 Then
            Exit Sub
        End If

        'Obtient l'info sur cet item
        Dim item As LMTreeNode = e.Node
        Dim selected As Boolean = e.State And DrawItemState.Selected

        'Efface le background
        If TreeView1.Enabled Then
            e.Graphics.FillRectangle(SystemBrushes.Window, e.Bounds)
        Else
            e.Graphics.FillRectangle(SystemBrushes.Control, e.Bounds)
        End If

        'Choisi la brush pour le texte (différent si highlighté...)
        Dim txtBrush As Brush
        If selected Then
            txtBrush = SystemBrushes.HighlightText
        Else
            txtBrush = SystemBrushes.ControlText
        End If

        Dim img As Bitmap = ImageList1.Images(0)
        If e.Node.IsExpanded Then
            img = ImageList1.Images(1)
        End If

        Dim r As Rectangle = item.NodeBounds(LMTreeNode.HIT_TYPE.TRIANGLE)
        If item.Nodes.Count > 0 Then item.m_canExpand = True
        If item.m_canExpand Then e.Graphics.DrawImage(img, r.Left + CInt((r.Width - img.Width) / 2), e.Bounds.Top + CInt((r.Height - img.Height) / 2))

        'Affiche le rectangle d'highlight si cet item est sélectionné
        If selected Then
            'rect = New Rectangle(10 + (e.Node.Level * 19) + e.Bounds.Left + imgSmallIcons.ImageSize.Width + 5, e.Bounds.Top + 1, sz.Width, sz.Height)
            e.Graphics.FillRectangle(SystemBrushes.Highlight, item.NodeBounds(LMTreeNode.HIT_TYPE.TEXT))
        End If

        'Affiche l'image
        e.Graphics.DrawImage(imgSmallIcons.Images(item.m_imgIndex), item.NodeBounds(LMTreeNode.HIT_TYPE.ICON).Location)

        'Affiche le texte
        r = item.NodeBounds(LMTreeNode.HIT_TYPE.TEXT)
        e.Graphics.DrawString(item.m_text, TreeView1.Font, txtBrush, r.Left, r.Top + 2)
    End Sub

    Private Sub TreeSC_CallBackProc(ByRef m As System.Windows.Forms.Message) Handles TreeSC.CallBackProc

        
        If m.Msg = WM_LBUTTONDOWN Then
            Dim p As New POINTAPI
            p.X = MousePosition.X
            p.Y = MousePosition.Y
            ScreenToClient(TreeView1.Handle, p)
            Dim e As Point = New Point(p.X, p.Y)

            Dim clickedNode As LMTreeNode = TreeView1.GetNodeAt(e.X, e.Y)
            If clickedNode IsNot Nothing Then
                If clickedNode.NodeBounds(LMTreeNode.HIT_TYPE.TRIANGLE).Contains(e.X, e.Y) Then
                    If clickedNode.IsExpanded Then
                        clickedNode.Collapse(True)
                    Else
                        'TODO: Fill with child folders
                        TreeView1.BeginUpdate()
                        clickedNode.RefreshNode(Me)
                        clickedNode.Expand()
                        TreeView1.EndUpdate()
                    End If
                Else
                    TreeView1.SelectedNode = clickedNode
                End If
            End If

            'on bouffe le message pour pas que le default action soit traité
            Exit Sub
        End If

        If m.Msg = WM_LBUTTONDBLCLK Then
            Dim p As New POINTAPI
            p.X = MousePosition.X
            p.Y = MousePosition.Y
            ScreenToClient(TreeView1.Handle, p)
            Dim e As Point = New Point(p.X, p.Y)

            Dim clickedNode As LMTreeNode = TreeView1.GetNodeAt(e.X, e.Y)
            If clickedNode IsNot Nothing Then
                If clickedNode.IsExpanded Then
                    clickedNode.Collapse(True)
                Else
                    'TODO: Fill with child folders
                    TreeView1.BeginUpdate()
                    clickedNode.RefreshNode(Me)
                    clickedNode.Expand()
                    TreeView1.EndUpdate()
                End If
            End If

            'on bouffe le message pour pas que le default action soit traité
            Exit Sub
        End If

        If m.Msg = WM_ERASEBKGND Then
            Exit Sub
        End If

        If m.Msg = WM_LBUTTONUP Then Exit Sub

        If m.Msg = WM_KEYUP Then
            If m.WParam = Keys.F5 Then
                RefreshCurrentNode()
            End If
        End If

        TreeSC.CallDefWndProc(m)
    End Sub

    Private Sub PopulateAndSelectPath(ByVal path As String)
        Try
            If path = "<DESKTOP>" Or path = "<MY.COMPUTER>" Then
                For Each node As LMTreeNode In TreeView1.Nodes
                    If ComparePaths(node.m_fullPath, path) Then
                        TreeView1.SelectedNode = node
                        Return
                    End If
                Next
                Debug.Assert(0)
            End If

            Debug.Assert(IO.Directory.Exists(path))

            Dim parts() As String
            parts = path.Split("\")

            Dim lastNode As LMTreeNode = Nothing
            Dim curpath As String = ""

            For Each part As String In parts
                If part = "" Then Continue For

                If part.Contains(":") Then
                    Debug.Assert(lastNode Is Nothing)

                    For Each node As LMTreeNode In TreeView1.Nodes
                        If node.m_fullPath = "<MY.COMPUTER>" Then

                            If node.IsExpanded = False Then
                                node.RefreshNode(Me)
                                node.Expand()
                            End If

                            For Each subnode As LMTreeNode In node.Nodes
                                If subnode.m_fullPath.ToUpper.StartsWith(part.ToUpper) Then
                                    subnode.RefreshNode(Me)
                                    lastNode = subnode
                                    curpath = subnode.m_fullPath
                                    Exit For
                                End If
                            Next

                            Exit For
                        End If
                    Next
                End If

                Debug.Assert(lastNode IsNot Nothing)
                For Each node As LMTreeNode In lastNode.Nodes
                    If ComparePaths(node.m_fullPath, curpath + part) Then
                        node.RefreshNode(Me)
                        node.Expand()
                        lastNode = node
                        curpath = node.m_fullPath
                    End If
                Next
            Next

            If lastNode IsNot Nothing Then
                TreeView1.SelectedNode = lastNode
            End If
        Catch
            'TODO: Faire de quoi, au moins logger?!
        End Try
    End Sub

    Private Function ComparePaths(ByVal path1 As String, ByVal path2 As String) As Boolean
        path1 = path1.ToUpper
        path2 = path2.ToUpper

        If path1.EndsWith("\") And Not path2.EndsWith("\") Then path2 += "\"
        If path2.EndsWith("\") And Not path1.EndsWith("\") Then path1 += "\"

        return path1 = path2
    End Function

    Public Sub SetPath(ByVal newPath As String)
        'Dim curpath As IO.DirectoryInfo = GetPath()
        'If curpath IsNot Nothing AndAlso curpath.FullName.ToUpper() = newPath.TrimEnd("\").ToUpper() Then Return 'déja là

        'Paths prédéfinis
        If newPath = "<DESKTOP>" Or newPath = "<MY.COMPUTER>" Then
            PopulateAndSelectPath(newPath)
            Return
        End If

        'On essaie le path demandé
        If IO.Directory.Exists(newPath) Then
            PopulateAndSelectPath(newPath)
            Return
        End If

        'On sélectionne le dossier Web Creator
        Dim mydoc As String = ""
        Try
            mydoc = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        Catch
        End Try
        If mydoc <> "" AndAlso IO.Directory.Exists(mydoc) Then
            Dim wcdir As String = mydoc + "Web Creator"
            If Not IO.Directory.Exists(wcdir) Then
                IO.Directory.CreateDirectory(wcdir)
                PopulateAndSelectPath(wcdir)
                Return
            End If
        End If

        'On fait ce qu'on peut???
        If IO.Directory.Exists("C:\") Then
            PopulateAndSelectPath("C:\")
            Return
        End If

        'WTF?
        Debug.Assert(0)
    End Sub

    Public Sub RefreshCurrentNode()
        If TreeView1.SelectedNode Is Nothing Then
            RaiseEvent SelectionChanged(Nothing)
            Return
        End If
        Dim node As LMTreeNode = TreeView1.SelectedNode
        Me.Cursor = Cursors.WaitCursor
        TreeView1.BeginUpdate()
        node.RefreshNode(Me)
        TreeView1.EndUpdate()
        Me.Cursor = Cursors.Default
        RaiseEvent SelectionChanged(node.m_fullPath)
    End Sub

    'Public Function GetPath() As IO.DirectoryInfo
    '    If TreeView1.SelectedNode Is Nothing Then Return Nothing
    '    Dim node As LMTreeNode = TreeView1.SelectedNode
    '    Return New IO.DirectoryInfo(node.m_fullPath)
    'End Function
End Class