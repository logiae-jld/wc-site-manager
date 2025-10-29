Imports System.IO
Imports System.Net
Imports System.Text
Imports System.Threading.Thread

Public Class FormSubDomain
    Public m_server As LMSOFTHostingServer = Nothing

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles linklabelMoreInfo.LinkClicked
        'Get language code
        Dim twolettercode As String = "en"
        Select Case CurrentThread.CurrentUICulture().TwoLetterISOLanguageName
            Case "fr"
                twolettercode = "fr"
                'Case "es"
                '    twolettercode = "es"
                'Case "nl"
                '    twolettercode = "nl"
                'Case "de"
                '    twolettercode = "de"
            Case Else
                twolettercode = "en"
        End Select

        Dim url As String = "http://www.lmsoft.com/lmsoftsites/" + twolettercode
        Process.Start(url)
    End Sub

    Public Sub New()
        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
#If DEBUG Then
        txtFirstName.Text = "Alexandre"
        txtLastName.Text = "Brousseau"
        txtSubDomain.Text = "abrousseau"
        txtEmail.Text = "abrousseau@lmsoft.com"
#End If
    End Sub

    Private Sub butRequestCode_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butRequestCode.Click
        'Get language code
        Dim twolettercode As String = "en"
        Select Case CurrentThread.CurrentUICulture().TwoLetterISOLanguageName
            Case "fr"
                twolettercode = "fr"
            Case "es"
                twolettercode = "es"
            Case "nl"
                twolettercode = "nl"
            Case "de"
                twolettercode = "de"
            Case Else
                twolettercode = "en"
        End Select

        Dim postData As String = "info[firstname]=" + txtFirstName.Text
        postData += "&info[lastname]=" + txtLastName.Text
        postData += "&info[email]=" + txtEmail.Text
        postData += "&info[language]=" + twolettercode
        postData += "&info[subdomain]=" + txtSubDomain.Text
        postData += "&info[batch]=" + "241"

        'MsgBox("http://bridge.lmsoft.com/requesthostingtrial/" + twolettercode + vbCrLf + vbCrLf + postData)

        Dim request As WebRequest = WebRequest.Create("http://bridge.lmsoft.com/lmsoft/bridge/wcdemo/requesthostingtrial/" + twolettercode)
        request.Method = "POST"

        Dim byteArray() As Byte = Encoding.UTF8.GetBytes(postData)
        request.ContentType = "application/x-www-form-urlencoded"
        request.ContentLength = byteArray.Length
        Dim dataStream As Stream = request.GetRequestStream()
        dataStream.Write(byteArray, 0, byteArray.Length)
        dataStream.Close()
        Dim response As WebResponse = request.GetResponse()
        'Console.WriteLine(CType(response, HttpWebResponse).StatusDescription)
        dataStream = response.GetResponseStream()
        Dim reader As StreamReader = New StreamReader(dataStream)
        Dim responseFromServer As String = reader.ReadToEnd()
        'Console.WriteLine(responseFromServer)
        'MsgBox(responseFromServer)

        Dim rx As New RegularExpressions.Regex("\\[uU]([0-9A-Fa-f]{4})")
        responseFromServer = rx.Replace(responseFromServer, Function(match) CChar(ChrW(Int32.Parse(match.Value.Substring(2), Globalization.NumberStyles.HexNumber))).ToString())

        Dim sa As New StringArray(responseFromServer)
        Dim pos As Integer = sa.LocateTag("success")
        If pos = -1 Then
            MsgBox(ResMan.GetString("RES_DOMAIN_ERROR_UNSPECIFIED"), MsgBoxStyle.Exclamation)
        Else
            If sa(pos).ToString.Contains("true") Then
                MsgBox(ResMan.GetString("RES_DOMAIN_SUCCESS"), MsgBoxStyle.Information)
            Else
                pos = sa.LocateTag("message")

                Dim msgerr As String = sa(pos)
                msgerr = msgerr.Replace("""message"": ", "")
                msgerr = msgerr.Trim(New Char() {""""})

                MsgBox(ResMan.GetString("RES_DOMAIN_ERROR") + vbCrLf + vbCrLf + msgerr, MsgBoxStyle.Exclamation)
            End If
        End If

        reader.Close()
        dataStream.Close()
        response.Close()
    End Sub

    Private Sub ButOK_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButOK.Click
        If txtCode.Text = "" Then
            MsgBox(ResMan.GetString("RES_MUSTENTERCODE"), MsgBoxStyle.Exclamation, ResMan.GetString("RES_ERROR"))
            Me.DialogResult = DialogResult.None
            Return
        End If

        Dim hosting As New LMSOFTHosting("", "")
        hosting.FetchDemoHosting(txtCode.Text)

        If hosting.m_servers.Count = 1 Then
            m_server = hosting.m_servers(0)
            Me.DialogResult = DialogResult.OK
        Else
            MsgBox(hosting.m_lastError, MsgBoxStyle.Exclamation, ResMan.GetString("RES_ERROR"))
            Me.DialogResult = DialogResult.None
        End If
    End Sub
End Class