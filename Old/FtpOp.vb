'Public Class FtpWatcher
'    Public Event Ready()

'    Public Sub KickReadyEvent()
'        If g_ftpOperationInProgress = 0 Then
'            RaiseEvent Ready()
'        End If
'    End Sub
'End Class

'Public Class FtpOp
'    Public Sub New()
'        g_ftpOperationInProgress += 1
'    End Sub

'    Protected Overrides Sub Finalize()
'        MyBase.Finalize()

'        g_ftpOperationInProgress -= 1
'        g_ftpWatcher.KickReadyEvent()
'    End Sub
'End Class
