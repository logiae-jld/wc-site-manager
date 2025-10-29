Public Class RecentWCProjects

    Public Function GetNbHistoryFiles() As Integer
        Dim count As Integer = 0

        Dim key As Microsoft.Win32.RegistryKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("Software\LMSOFT\Web Creator Pro 6\HistoriqueFichiers", True)
        If Not key Is Nothing Then
            For i As Integer = 1 To 20
                Dim value As String = key.GetValue("Fichier" + CStr(i), "")
                If value = "" Then Return count
                count += 1
            Next
        End If

        'Dim key2 As Microsoft.Win32.RegistryKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("Software\LMSOFT\Web Creator Pro 5\HistoriqueFichiers", True)
        'For i As Integer = 1 To 20
        '    Dim value As String = key.GetValue("Fichier" + CStr(i), "")
        '    If value = "" Then Return count
        '    count += 1
        'Next

        Return count
    End Function

    Public Function GetHistoryFile(index As Integer) As String
        Dim key As Microsoft.Win32.RegistryKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("Software\LMSOFT\Web Creator Pro 6\HistoriqueFichiers", True)
        If key Is Nothing Then Return ""

        Dim value As String = key.GetValue("Fichier" + CStr(index + 1), "")
        Return value
    End Function

    Public Function GetNbHistoryFilesMC() As Integer
        Dim count As Integer = 0

        Dim key As Microsoft.Win32.RegistryKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("Software\LMSOFT\Mobile Creator 1\HistoriqueFichiers", True)
        If Not key Is Nothing Then
            For i As Integer = 1 To 20
                Dim value As String = key.GetValue("Fichier" + CStr(i), "")
                If value = "" Then Return count
                count += 1
            Next
        End If

        'Dim key2 As Microsoft.Win32.RegistryKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("Software\LMSOFT\Web Creator Pro 5\HistoriqueFichiers", True)
        'For i As Integer = 1 To 20
        '    Dim value As String = key.GetValue("Fichier" + CStr(i), "")
        '    If value = "" Then Return count
        '    count += 1
        'Next

        Return count
    End Function

    Public Function GetHistoryFileMC(index As Integer) As String
        Dim key As Microsoft.Win32.RegistryKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("Software\LMSOFT\Mobile Creator 1\HistoriqueFichiers", True)
        If key Is Nothing Then Return ""

        Dim value As String = key.GetValue("Fichier" + CStr(index + 1), "")
        Return value
    End Function
End Class
