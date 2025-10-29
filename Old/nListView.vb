Imports System.Collections.Generic

'By: Nathan72389
'Listview with progresbar

Public Class nListView
#Region "Dec.."
    Inherits Windows.Forms.ListView
    Private Pbar As New Dictionary(Of PbarData, ProgressBar)

    Private Structure PbarData
        Dim Tag As String
        Dim Column As Integer
    End Structure
#End Region
#Region "Overrides"
    Protected Overrides Sub OnColumnWidthChanged(ByVal e As System.Windows.Forms.ColumnWidthChangedEventArgs)
        PbarSize_changed()
    End Sub

    Protected Overrides Sub OnColumnWidthChanging(ByVal e As System.Windows.Forms.ColumnWidthChangingEventArgs)
        PbarSize_changed()
    End Sub

    Protected Overrides Sub OnColumnReordered(ByVal e As System.Windows.Forms.ColumnReorderedEventArgs)
        PbarSize_changed()
    End Sub

    Protected Overrides Sub WndProc(ByRef m As Message)
        MyBase.WndProc(m)
        If m.Msg = &H115 Then
            Dim top As ListViewItem = Me.TopItem
            For Each p As PbarData In Pbar.Keys
                Dim y As Integer = (CType(p.Tag.Remove(0, 11), Integer) - top.Index) * top.Bounds.Height + 7
                'Block the bar from displaying over the header
                If y < 24 Then
                    Pbar(p).Visible = False
                Else
                    Pbar(p).Visible = True
                    Pbar(p).Top = y
                End If
            Next
        End If
    End Sub
#End Region
#Region "Subs"
    Public Sub New()
        Me.DoubleBuffered = True
    End Sub

    Public Sub AddProgressBar(ByVal ProgressBarName As String, ByVal Row As Integer, ByVal Column As Integer)
        For Each P As PbarData In Pbar.Keys
            If P.Tag = ProgressBarName Then Throw New DuplicateNameException
        Next
        Dim pb As New ProgressBar
        pb.Top = Me.Items(Row).Bounds.Top
        pb.Left = Me.Items(Row).SubItems(Column).Bounds.Left
        pb.Width = Me.Columns(Column).Width
        pb.Height = Me.Items(Row).SubItems(Column).Bounds.Height
        Dim Pdata As New PbarData
        Pdata.Tag = ProgressBarName
        Pdata.Column = Column
        Me.Controls.Add(pb)
        Pbar.Add(Pdata, pb)
    End Sub
    Public Sub removeAllBars()
        Me.Controls.Clear()
        Pbar.Clear()
    End Sub
    Function getPB(name As String) As ProgressBar
        For Each P As PbarData In Pbar.Keys
            If name = P.Tag Then
                Return Pbar(P)
            End If
        Next
        Return Nothing
    End Function
    Public Sub RemoveProgressBar(ByVal ProgressBarName As String)
        For Each ctrl As Control In Me.Controls
            If ctrl.Tag = ProgressBarName Then
                Me.Controls.Remove(ctrl)
                For Each F As PbarData In Pbar.Keys
                    If F.Tag = ProgressBarName Then Pbar.Remove(F)
                Next
            End If
        Next
    End Sub


    Public Delegate Sub SetProgressBarValueDelegate(ByVal ProgressBarObject As System.Windows.Forms.ProgressBar, ByVal Value As Integer)
    Public Sub SetProgressBarValue(ByVal ProgressBarObject As System.Windows.Forms.ProgressBar, ByVal Value As Integer)
        If ProgressBarObject.InvokeRequired Then
            Dim dlg As New SetProgressBarValueDelegate(AddressOf SetProgressBarValue)
            ProgressBarObject.Invoke(dlg, New Object() {ProgressBarObject, Value})
        Else
            ProgressBarObject.Value = Value
        End If
    End Sub

    Public Sub UpdateProgressBar(ByVal ProgressBarName As String, ByVal Value As Integer)
        For Each P As PbarData In Pbar.Keys
            If ProgressBarName = P.Tag Then
                'Pbar(P).Value = Value
                SetProgressBarValue(Pbar(P), Value)
            End If
        Next
    End Sub

    Private Sub PbarSize_changed()
        For Each P As PbarData In Pbar.Keys
            Dim X As Integer
            For i As Integer = 0 To Me.Columns.Count - 1
                If Not i = P.Column Then
                    X += Me.Columns(i).Width
                Else
                    Pbar(P).Left = X
                    Pbar(P).Width = Me.Columns(i).Width
                    Exit For
                End If
            Next
            X = 0
        Next
    End Sub
#End Region
End Class