Public Class StringArray
    Inherits System.Collections.ArrayList

    Public Sub New(ByVal buff As String)
        Dim parts() As String = buff.Split(vbLf)

        For Each part As String In parts
            Me.Add(part.Trim())
        Next
    End Sub

    Public Function LocateTag(ByVal tag As String) As Integer
        Return LocateTag(tag, 0)
    End Function

    Public Function LocateTag(ByVal tag As String, ByVal start As Integer) As Integer
        Dim i As Integer
        For i = start To Me.Count - 1
            If Me(i).ToString().ToUpper().Contains(tag.ToUpper()) Then
                Return i
            End If
        Next
        Return -1
    End Function

    Public Function ParseValue(ByVal tag As String) As String
        Dim pos As Integer = tag.IndexOf(":")
        If pos = -1 Then Return ""

        Dim ret As String = tag.Substring(pos + 1)
        ret = ret.Trim(New Char() {" ", """", ","})
        Return ret
    End Function
End Class

