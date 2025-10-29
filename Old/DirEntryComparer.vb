Public Class DirEntryComparer
    Implements IComparer

    Public Enum DirEntrySortOrder
        S_NAME
        S_SIZE
        S_TYPE
        S_DATE
    End Enum

    Private m_sortOrder As DirEntrySortOrder = DirEntrySortOrder.S_NAME
    Private m_reverse As Long = 1

    Public Property SortOrder() As DirEntrySortOrder
        Get
            Return m_sortOrder
        End Get
        Set(ByVal Value As DirEntrySortOrder)
            m_sortOrder = Value
        End Set
    End Property

    Public Property Reverse() As Boolean
        Get
            Select Case m_reverse
                Case 1
                    Return False
                Case -1
                    Return True
            End Select
        End Get
        Set(ByVal Value As Boolean)
            If Value Then
                m_reverse = -1
            Else
                m_reverse = 1
            End If
        End Set
    End Property

    Public Function Compare(ByVal x As Object, ByVal y As Object) As Integer Implements System.Collections.IComparer.Compare
        Dim li1 As ListViewItem = x
        Dim li2 As ListViewItem = y
        Dim de1 As DirEntry = li1.Tag
        Dim de2 As DirEntry = li2.Tag
        Dim ret As Long

        'Retourne immédiatement si un est un fichier et l'autre un folder quelconque
        ret = CompareFileVsFolder(de1, de2)
        If ret <> 0 Then Return ret

        'Appele la bonne fonction
        Select Case m_sortOrder
            Case DirEntrySortOrder.S_NAME
                Return CompareByFilename(de1, de2)
            Case DirEntrySortOrder.S_DATE
                Return CompareByDate(de1, de2)
            Case DirEntrySortOrder.S_SIZE
                Return CompareBySize(de1, de2)
            Case DirEntrySortOrder.S_TYPE
                Return CompareByType(de1, de2, li1, li2)
        End Select
    End Function

    Private Function CompareFileVsFolder(ByVal de1 As DirEntry, ByVal de2 As DirEntry) As Integer
        If de1.dType = de2.dType And de1.dType <> Globals.DirEntryType.DET_DRIVE Then Return 0

        If de1.dType = Globals.DirEntryType.DET_FILE Then Return m_reverse
        If de2.dType = Globals.DirEntryType.DET_FILE Then Return -m_reverse

        If de1.dType = Globals.DirEntryType.DET_MY_COMPUTER Then Return -m_reverse
        If de2.dType = Globals.DirEntryType.DET_MY_COMPUTER Then Return m_reverse

        If de1.dType = Globals.DirEntryType.DET_MY_DOCUMENTS Then Return -m_reverse
        If de2.dType = Globals.DirEntryType.DET_MY_DOCUMENTS Then Return m_reverse

        If de1.dType = Globals.DirEntryType.DET_DRIVE And de2.dType = Globals.DirEntryType.DET_DRIVE Then
            If de1.fullpath.ToUpper() = de2.fullpath.ToUpper() Then Return 0
            If de1.fullpath.ToUpper() > de2.fullpath.ToUpper() Then Return m_reverse
            If de1.fullpath.ToUpper() < de2.fullpath.ToUpper() Then Return -m_reverse
        End If

        Return 0
    End Function

    Private Function CompareByFilename(ByVal de1 As DirEntry, ByVal de2 As DirEntry) As Integer
        If UCase(de1.filename) = UCase(de2.filename) Then Return 0
        If UCase(de1.filename) < UCase(de2.filename) Then Return -m_reverse
        If UCase(de1.filename) > UCase(de2.filename) Then Return m_reverse
        Debug.Assert(False)
    End Function

    Private Function CompareBySize(ByVal de1 As DirEntry, ByVal de2 As DirEntry) As Integer
        If de1.dType = Globals.DirEntryType.DET_DIRECTORY And de2.dType = Globals.DirEntryType.DET_DIRECTORY Then Return CompareByFilename(de1, de2)
        If de1.lSize = de2.lSize Then Return 0
        If de1.lSize < de2.lSize Then Return -m_reverse
        If de1.lSize > de2.lSize Then Return m_reverse
        Debug.Assert(False)
    End Function

    Private Function CompareByType(ByVal de1 As DirEntry, ByVal de2 As DirEntry, ByVal li1 As ListViewItem, ByVal li2 As ListViewItem) As Integer
        If de1.dType = Globals.DirEntryType.DET_DIRECTORY And de2.dType = Globals.DirEntryType.DET_DIRECTORY Then Return CompareByFilename(de1, de2)
        If li1.SubItems.Count < 2 Or li2.SubItems.Count < 2 Then Return 0
        If li1.SubItems(2).Text = li2.SubItems(2).Text Then Return 0
        If li1.SubItems(2).Text > li2.SubItems(2).Text Then Return m_reverse
        If li1.SubItems(2).Text < li2.SubItems(2).Text Then Return -m_reverse
        Return 0
    End Function

    Private Function CompareByDate(ByVal de1 As DirEntry, ByVal de2 As DirEntry) As Integer
        If de1.dType = Globals.DirEntryType.DET_DIRECTORY And de2.dType = Globals.DirEntryType.DET_DIRECTORY Then Return CompareByFilename(de1, de2)
        If de1.sDate = de2.sDate Then Return 0
        If de1.sDate < de2.sDate Then Return -m_reverse
        If de1.sDate > de2.sDate Then Return m_reverse
        Debug.Assert(False)
    End Function
End Class