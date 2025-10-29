Imports System.IO
Imports LMFTPUtilWRP

Public Class LMSystemCombo
    Inherits System.Windows.Forms.UserControl

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'SMALL ICONS
        Dim hBitmap As Int32
        Dim displayName As String = ""

        imgSmallIcons.ColorDepth = ColorDepth.Depth32Bit
        imgSmallIcons.ImageSize = New Size(16, 16)
        imgSmallIcons.TransparentColor = Color.FromArgb(255, 255, 255)

        'DESKTOP
        m_iconExtractor.GetIconFromCLSID(0, False, hBitmap, displayName)
        imgSmallIcons.Images.Add(Image.FromHbitmap(New IntPtr(hBitmap)))
        permanentDisplayNames(IMAGE_INDEXES.IMG_DESKTOP) = displayName

        'MY DOCUMENTS
        m_iconExtractor.GetIconFromCLSID(5, False, hBitmap, displayName)
        imgSmallIcons.Images.Add(Image.FromHbitmap(New IntPtr(hBitmap)))
        permanentDisplayNames(IMAGE_INDEXES.IMG_MY_DOCUMENTS) = displayName

        'MY COMPUTER
        m_iconExtractor.GetIconFromCLSID(17, False, hBitmap, displayName)
        imgSmallIcons.Images.Add(Image.FromHbitmap(New IntPtr(hBitmap)))
        permanentDisplayNames(IMAGE_INDEXES.IMG_MY_COMPUTER) = displayName

        'Add any initialization after the InitializeComponent() call
        RefreshComboItems()
    End Sub

    'LMSystemCombo overrides dispose to clean up the component list.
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
    Public WithEvents ComboBox1 As System.Windows.Forms.ComboBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.SuspendLayout()
        '
        'ComboBox1
        '
        Me.ComboBox1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox1.ItemHeight = 16
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(216, 22)
        Me.ComboBox1.TabIndex = 1
        '
        'LMSystemCombo
        '
        Me.Controls.AddRange(New System.Windows.Forms.Control() {Me.ComboBox1})
        Me.Name = "LMSystemCombo"
        Me.Size = New System.Drawing.Size(240, 24)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Dim imgSmallIcons As New ImageList()
    Dim permanentDisplayNames(2) As String 'Desktop / My Documents / My Computer
    
    Private m_iconExtractor As CLMSystem = New CLMSystem()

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

    Public Event SelectionChanging(ByVal newSelection As String, ByRef cancel As Boolean)
    Public Event SelectionChanged()

    Public Const VD_DESKTOP As String = "<DESKTOP>"
    Public Const VD_MY_COMPUTER As String = "<MY.COMPUTER>"
    Public Const VD_MY_NETWORK_PLACES As String = "<MY.NETWORK.PLACES>"

    Public Class LMSystemComboItem
        Public Sub New(ByVal text As String, ByVal imgIndex As Integer, ByVal level As LM_ENTRY_LEVEL, ByVal fullpath As String)
            m_text = text
            m_imgIndex = imgIndex
            m_level = level
            m_fullPath = FixDirBackSlash(fullpath)
        End Sub

        Public m_text As String
        Public m_imgIndex As Integer
        Public m_level As LM_ENTRY_LEVEL
        Public m_fullPath As String
    End Class

    Dim m_currentDir As String
    Dim m_inCurrentDirFunction As Boolean = False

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

    Public Property CurrentDir() As String
        Get
            Return m_currentDir
        End Get
        Set(ByVal Value As String)
            If Value Is Nothing Then Value = VD_DESKTOP
            m_inCurrentDirFunction = True

            'Ajuste le répertoire au format interne
            Value = FixDirBackSlash(Value)

            Dim cancel As Boolean
            RaiseEvent SelectionChanging(Value, cancel)

            If cancel Then
                RefreshComboItems() 'Si changé par combo, on remet l'index tel qu'il doit être
                m_inCurrentDirFunction = False
                Exit Property
            End If

            m_currentDir = Value
            RefreshComboItems()

            RaiseEvent SelectionChanged()
            m_inCurrentDirFunction = False

            'Valider le nouveau choix
            'Si valide SelectionChanging()
            '   Changer
            '   SelectionChanged()
            'Sinon
            '   Remettre ancienne valeur, pas SelectionChanged()

            'Dim item As LMSystemComboItem
            'item = ComboBox1.Items(ComboBox1.SelectedIndex)

            'Dim cancel As Boolean
            'RaiseEvent SelectionChanging(item.m_fullPath, cancel)

            'If cancel Then
            '    CurrentDir = m_currentDir
            '    Exit Sub
            'End If

            'If m_inCurrentDirFunction Then
            '    m_currentDir = item.m_fullPath
            'Else
            '    CurrentDir = item.m_fullPath
            'End If

            'RaiseEvent SelectionChanged()

            'Try
            '    m_currentDir = FixDirBackSlash(UCase(Mid(Value, 1, 1)) + Mid(Value, 2))
            'Catch
            '    m_currentDir = ""
            'End Try
            'RefreshComboItems()

            'm_inCurrentDirFunction = False
        End Set
    End Property

    Public Sub ChangeToParentDir()
        Dim item As LMSystemComboItem
        item = ComboBox1.SelectedItem

        Select Case item.m_level
            Case LM_ENTRY_LEVEL.DESKTOP
                'On est déjà au desktop (ne devrait pas arriver)
                Debug.Assert(False)
                Exit Sub
            Case LM_ENTRY_LEVEL.COMPUTER
                CurrentDir = VD_DESKTOP
                Exit Sub
            Case LM_ENTRY_LEVEL.DRIVES
                CurrentDir = VD_MY_COMPUTER
                Exit Sub
            Case LM_ENTRY_LEVEL.FOLDER
                CurrentDir = VD_DESKTOP
                Exit Sub
        End Select

        Dim dirName As String

        'Take all except \
        dirName = Mid(CurrentDir, 1, Len(CurrentDir) - 1)

        'Rewind to next \
        dirName = Mid(dirName, 1, InStrRev(dirName, "\"))

        CurrentDir = dirName
    End Sub

    Private Function GetBitmap(ByVal itemName As String, ByRef displayName As String) As Integer
        Dim hBitmap As Int32

        m_iconExtractor.GetIconFromFilename(itemName, False, hBitmap, displayName)
        imgSmallIcons.Images.Add(Image.FromHbitmap(New IntPtr(hBitmap)))

        Return imgSmallIcons.Images.Count - 1
    End Function

    Public Sub RefreshComboItems()
        Dim i As Integer

        'Flush les images "dynamiques"

        While imgSmallIcons.Images.Count > 3
            imgSmallIcons.Images.RemoveAt(imgSmallIcons.Images.Count - 1)
        End While

        ComboBox1.Items.Clear()

        ComboBox1.Items.Add(New LMSystemComboItem(permanentDisplayNames(IMAGE_INDEXES.IMG_DESKTOP), IMAGE_INDEXES.IMG_DESKTOP, LM_ENTRY_LEVEL.DESKTOP, VD_DESKTOP))
        ComboBox1.Items.Add(New LMSystemComboItem(permanentDisplayNames(IMAGE_INDEXES.IMG_MY_DOCUMENTS), IMAGE_INDEXES.IMG_MY_DOCUMENTS, LM_ENTRY_LEVEL.COMPUTER, Environment.GetFolderPath(Environment.SpecialFolder.Personal)))
        ComboBox1.Items.Add(New LMSystemComboItem(permanentDisplayNames(IMAGE_INDEXES.IMG_MY_COMPUTER), IMAGE_INDEXES.IMG_MY_COMPUTER, LM_ENTRY_LEVEL.COMPUTER, VD_MY_COMPUTER))
        'ComboBox1.Items.Add(New LMSystemComboItem("My Network Places", imgFolderIcons.Images(IMAGE_INDEXES.IMG_FOLDER), LM_ENTRY_LEVEL.COMPUTER, VD_MY_NETWORK_PLACES))

        'Add desktop directories (current user)
        Dim filename As String
        Dim path As String
        Dim displayName As String = ""
        Dim imageIndex As String

        path = FixDirBackSlash(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory))
        filename = Dir(path + "*.*", FileAttribute.Directory)
        While filename <> ""
            Try
                If GetAttr(path + filename) And FileAttribute.Directory Then
                    imageIndex = GetBitmap(path + filename, displayName)
                    ComboBox1.Items.Add(New LMSystemComboItem(displayName, imageIndex, LM_ENTRY_LEVEL.COMPUTER, path + filename))
                    If m_currentDir IsNot Nothing Then
                        If m_currentDir.StartsWith(path + filename) Then
                            Dim rest As String = m_currentDir.Substring((path + filename).Length)
                            Dim dirs() As String = rest.Split("\")
                            Dim currentPath As String = path + filename + "\"
                            For j As Integer = 1 To UBound(dirs) - 1
                                currentPath = FixDirBackSlash(currentPath + dirs(j))
                                imageIndex = GetBitmap(currentPath, displayName)
                                ComboBox1.Items.Add(New LMSystemComboItem(displayName, imageIndex, LM_ENTRY_LEVEL.COMPUTER + j, currentPath))
                            Next
                        End If
                    End If
                End If
            Catch
            End Try
            filename = Dir()
        End While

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
                    ComboBox1.Items.Add(New LMSystemComboItem(displayName, imageIndex, LM_ENTRY_LEVEL.COMPUTER, path + filename))
                    If m_currentDir IsNot Nothing Then
                        If m_currentDir.StartsWith(path + filename) Then
                            Dim rest As String = m_currentDir.Substring((path + filename).Length)
                            Dim dirs() As String = rest.Split("\")
                            Dim currentPath As String = path + filename + "\"
                            For j As Integer = 1 To UBound(dirs) - 1
                                currentPath = FixDirBackSlash(currentPath + dirs(j))
                                imageIndex = GetBitmap(currentPath, displayName)
                                ComboBox1.Items.Add(New LMSystemComboItem(displayName, imageIndex, LM_ENTRY_LEVEL.COMPUTER + j, currentPath))
                            Next
                        End If
                    End If
                End If
            Catch
            End Try
            filename = Dir()
        End While

        'Check if inserted items match selection
        For i = 0 To ComboBox1.Items.Count - 1
            Dim item As LMSystemComboItem
            item = ComboBox1.Items(i)
            If item.m_fullPath = m_currentDir Then
                ComboBox1.SelectedIndex = i
                Exit For
            End If
        Next

        Dim k As Integer = 1
        If ComboBox1.SelectedIndex = -1 And m_currentDir IsNot Nothing Then
            If m_currentDir.StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.Personal)) Then
                Dim rest As String = m_currentDir.Substring(Environment.GetFolderPath(Environment.SpecialFolder.Personal).Length)
                Dim dirs() As String = rest.Split("\")
                Dim currentPath As String = Environment.GetFolderPath(Environment.SpecialFolder.Personal) & "\"
                For k = 1 To UBound(dirs) - 1
                    currentPath = FixDirBackSlash(currentPath + dirs(k))
                    imageIndex = GetBitmap(currentPath, displayName)
                    ComboBox1.Items.Insert(1 + k, New LMSystemComboItem(displayName, imageIndex, LM_ENTRY_LEVEL.COMPUTER + k, currentPath))
                Next
            End If
        End If

        'Add drives
        Dim index As Integer
        index = k - 1
        Dim drives() As String
        Dim drive As String
        drives = Directory.GetLogicalDrives()

        For Each drive In drives
            imageIndex = GetBitmap(drive, displayName)
            ComboBox1.Items.Insert(3 + index, New LMSystemComboItem(displayName, imageIndex, LM_ENTRY_LEVEL.DRIVES, drive))
            index += 1

            If ComboBox1.SelectedIndex = -1 And m_currentDir <> "" Then
                'Determiner si le current drive est celui du current dir
                If UCase(Mid(m_currentDir, 1, 3)) = drive And UCase(m_currentDir) <> drive Then
                    'Split le path
                    Dim dirs() As String
                    dirs = m_currentDir.Split("\")
                    Dim currentPath As String
                    currentPath = FixDirBackSlash(dirs(0))
                    Dim j As Integer
                    For j = 1 To UBound(dirs)
                        If dirs(j) = "" Then Exit For
                        currentPath = FixDirBackSlash(currentPath + dirs(j))

                        imageIndex = GetBitmap(currentPath, displayName)
                        ComboBox1.Items.Insert(3 + index, New LMSystemComboItem(displayName, imageIndex, LM_ENTRY_LEVEL.DRIVES + j, currentPath))
                        index += 1
                    Next
                End If
            End If
        Next

        For i = 0 To ComboBox1.Items.Count - 1
            Dim item As LMSystemComboItem
            item = ComboBox1.Items(i)
            If m_currentDir = item.m_fullPath Then
                ComboBox1.SelectedIndex = i
                Exit For
            End If
        Next

        If ComboBox1.SelectedIndex = -1 Then ComboBox1.SelectedIndex = 0
    End Sub

    Private Sub LMSystemCombo_Resize(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Resize
        Me.Height = ComboBox1.Height
        ComboBox1.Left = 0
        ComboBox1.Top = 0
        ComboBox1.Width = Me.Width
    End Sub

    Private Sub ComboBox1_DrawItem(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DrawItemEventArgs) Handles ComboBox1.DrawItem
        'Draw the l'item vide, on ne fait rien et c'est OK.
        If e.Index = -1 Then Exit Sub

        'Obtient l'info sur cet item
        Dim item As LMSystemComboItem
        item = ComboBox1.Items(e.Index)

        Dim selected As Boolean
        Dim inDropDown As Boolean
        selected = e.State And DrawItemState.Selected
        inDropDown = e.State And DrawItemState.ComboBoxEdit
        inDropDown = Not inDropDown

        'Détermine le texte à afficher
        Dim text As String
        If Not inDropDown And item.m_level >= LM_ENTRY_LEVEL.FOLDER Then
            text = item.m_fullPath
        Else
            text = item.m_text
        End If

        'Calcule l'offset (identation du tree)
        Dim offset As Integer
        If Not inDropDown Then
            'Item affichié DANS le combo et non dans le dropdown
            offset = 0
        Else
            'Items dans le dropdown
            offset = item.m_level * 10
        End If

        'Mesure le texte à afficher
        Dim sz As SizeF
        'sz = e.Graphics.MeasureString(ComboBox1.Items(e.Index), ComboBox1.Font)
        sz = e.Graphics.MeasureString(text, ComboBox1.Font)

        'Efface le background
        Dim rect As Rectangle
        rect = New Rectangle(e.Bounds.X, e.Bounds.Y, e.Bounds.Width, e.Bounds.Height)
        If ComboBox1.Enabled Then
            e.Graphics.FillRectangle(SystemBrushes.Window, rect)
        Else
            e.Graphics.FillRectangle(SystemBrushes.Control, rect)
        End If

        'Choisi la brush pour le texte (différent si highlighté...)
        Dim txtBrush As Brush
        If selected Then
            txtBrush = SystemBrushes.HighlightText
        Else
            txtBrush = SystemBrushes.ControlText
        End If

        'Affiche le rectangle d'highlight si cet item est sélectionné
        If selected Then
            rect = New Rectangle(offset + e.Bounds.Left + imgSmallIcons.ImageSize.Width + 5, e.Bounds.Top + 1, sz.Width, sz.Height)
            e.Graphics.FillRectangle(SystemBrushes.Highlight, rect)
        End If

        'Affiche l'image
        e.Graphics.DrawImage(imgSmallIcons.Images(item.m_imgIndex), offset + e.Bounds.Left + 2, e.Bounds.Top)

        'Affiche le texte
        e.Graphics.DrawString(text, ComboBox1.Font, txtBrush, offset + e.Bounds.Left + imgSmallIcons.ImageSize.Width + 5, e.Bounds.Top + 1)

        'TODO : DrawFocusRect a l'entour de l'item???
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged
        If m_inCurrentDirFunction Then Exit Sub

        Dim item As LMSystemComboItem = ComboBox1.Items(ComboBox1.SelectedIndex)
        CurrentDir = item.m_fullPath

        'Dim item As LMSystemComboItem
        'item = ComboBox1.Items(ComboBox1.SelectedIndex)

        'Dim cancel As Boolean
        'RaiseEvent SelectionChanging(item.m_fullPath, cancel)

        'If cancel Then
        '    CurrentDir = m_currentDir
        '    Exit Sub
        'End If

        'If m_inCurrentDirFunction Then
        '    m_currentDir = item.m_fullPath
        'Else
        '    CurrentDir = item.m_fullPath
        'End If

        'RaiseEvent SelectionChanged()
    End Sub

    Public Shadows Property Enabled() As Boolean
        Get
            Return ComboBox1.Enabled
        End Get
        Set(ByVal Value As Boolean)
            ComboBox1.Enabled = Value
            ComboBox1.Refresh()
        End Set
    End Property
End Class