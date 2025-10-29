Imports System.IO
Imports System.Text
Imports System.Threading.Thread
Imports System.Net

Public Class LMSOFTHosting
    Public m_lastError As String = ""
    Public m_servers As ArrayList = New ArrayList

    Private m_serial As String
    Private m_key As String

    Public Sub New(serial As String, key As String)
        m_serial = serial
        m_key = key
    End Sub

    Public Sub LoadAllServers()
        m_servers = New ArrayList

        FetchWebSolutions()
    End Sub

    Public Sub FetchWebSolutions()
        Dim frmw As New FormWait()
        frmw.Show()
        Application.DoEvents()

        Try
            m_lastError = ""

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

            'Build Query URL
            Dim url As String
            url = "http://bridge.lmsoft.com/lmsoft/bridge/wc/getAccountWebsites/" + twolettercode + "/" + m_serial + "/" + m_key

            'Request information from server
            Dim myRequest As WebRequest = WebRequest.Create(url)
            myRequest.Timeout = 10000
            Try
                Dim r As WebResponse = myRequest.GetResponse()
                Dim sr As New StreamReader(r.GetResponseStream())
                Dim webResp As String = sr.ReadToEnd()
                r.Close()
                sr.Close()

                Dim rx As New RegularExpressions.Regex("\\[uU]([0-9A-Fa-f]{4})")
                webResp = rx.Replace(webResp, Function(match) CChar(ChrW(Int32.Parse(match.Value.Substring(2), Globalization.NumberStyles.HexNumber))).ToString())

                Dim sa As New StringArray(webResp)
                Dim pos As Integer = sa.LocateTag("success")
                Dim successString As String = sa(pos)

                If successString.Contains("true") Then
                    Dim newservers As ArrayList = ParseJSON(sa, ConnectionType.WEBSOLUTION)
                    For Each server As LMSOFTHostingServer In newservers
                        Dim found As Boolean = False
                        For Each existingserver As LMSOFTHostingServer In m_servers
                            If server.domain = existingserver.domain And existingserver.type = ConnectionType.WEBSOLUTION Then
                                found = True
                                existingserver.host = server.host
                                existingserver.port = server.port
                                existingserver.username = server.username
                                existingserver.password = server.password
                                existingserver.defaultFolder = server.defaultFolder
                                existingserver.creationDate = server.creationDate
                            End If
                        Next
                        If Not found Then
                            m_servers.Add(server)
                        End If
                    Next
                Else
                    Dim msgerr As String = sa(pos + 1)
                    msgerr = msgerr.Replace("""message"": ", "")
                    msgerr = msgerr.Trim(New Char() {""""})
                    m_lastError = msgerr
                End If
            Catch ex As WebException
            End Try
        Finally
            frmw.Hide()
        End Try
    End Sub

    Public Sub FetchDemoHosting(ByVal code As String)
        'http://bridge.lmsoft.com/lmsoft/bridge/wcdemo/activatehostingtrial/fr/abrousseau-c42ed23d
        'http://bridge.lmsoft.com/lmsoft/bridge/wcdemo/activatehostingtrial/fr/test1-47e68fab


        '{
        '    "username": "abrousseau@lmsoftsites.com",
        '    "password": "75ebfc42",
        '    "remotefolder": "\/",
        '    "server": "ftp.lmsoftsites.com",
        '    "subdomain": "abrousseau",
        '    "createDate": "25-04-2013 20:41:28",
        '    "lmsoft.request": {
        '        "success": true
        '    }
        '}

        Dim frmw As New FormWait()
        frmw.Show()
        System.Windows.Forms.Application.DoEvents()

        Try
            m_lastError = ""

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

            'Build Query URL
            Dim url As String
            'url = "http://bridge.lmsoft.com/lmsoft/bridge/wcdemo/gettokendetails/" + twolettercode + "/" + code.ToLower
            url = "http://bridge.lmsoft.com/lmsoft/bridge/wcdemo/activatehostingtrial/" + twolettercode + "/" + code.ToLower

            'Request information from server
            Dim myRequest As WebRequest = WebRequest.Create(url)
            myRequest.Timeout = 10000
            Try
                Dim r As System.Net.WebResponse = myRequest.GetResponse()
                Dim sr As New StreamReader(r.GetResponseStream())
                Dim webResp As String = sr.ReadToEnd()
                r.Close()
                sr.Close()

                Dim rx As New RegularExpressions.Regex("\\[uU]([0-9A-Fa-f]{4})")
                webResp = rx.Replace(webResp, Function(match) CChar(ChrW(Int32.Parse(match.Value.Substring(2), Globalization.NumberStyles.HexNumber))).ToString())

                Dim sa As New StringArray(webResp)
                Dim pos As Integer = sa.LocateTag("success")
                Dim successString As String = sa(pos)

                If successString.Contains("true") Then
                    Dim newservers As ArrayList = ParseJSON(sa, ConnectionType.TRIAL)
                    For Each server As LMSOFTHostingServer In newservers
                        Dim found As Boolean = False
                        For Each existingserver As LMSOFTHostingServer In m_servers
                            If server.domain = existingserver.domain And existingserver.type = ConnectionType.WEBSOLUTION Then
                                found = True
                                existingserver.host = server.host
                                existingserver.port = server.port
                                existingserver.username = server.username
                                existingserver.password = server.password
                                existingserver.defaultFolder = server.defaultFolder
                                existingserver.creationDate = server.creationDate
                            End If
                        Next
                        If Not found Then
                            m_servers.Add(server)
                        End If
                    Next
                Else
                    Dim msgerr As String = sa(pos + 1)
                    msgerr = msgerr.Replace("""message"": ", "")
                    msgerr = msgerr.Trim(New Char() {""""})
                    m_lastError = msgerr
                End If
            Catch ex As WebException
                m_lastError = ex.Message
            End Try
        Finally
            frmw.Hide()
        End Try
    End Sub

    Private Function ParseJSON(ByRef sa As StringArray, ByVal contype As ConnectionType) As ArrayList
        Dim servers As New ArrayList()
        Dim rendu As Integer = 0

        For rendu = 0 To sa.Count - 1
            Dim line As String = sa(rendu)
            If line.EndsWith(": {") And Not line.Contains("lmsoft.request") Then
                Dim domain As String = line.Trim(New Char() {"""", " ", ":", "{"})
                Dim username As String = ""
                Dim password As String = ""
                Dim host As String = ""
                Dim folder As String = ""
                Dim creation As Date

                Dim rendu2 As Integer
                For rendu2 = rendu + 1 To sa.Count - 1
                    line = sa(rendu2)
                    If line.Contains("}") Then
                        rendu = rendu2
                        If username <> "" Then
                            Dim conn As New LMSOFTHostingServer()
                            conn.displayName = domain.ToUpper
                            conn.domain = domain
                            conn.host = host
                            conn.username = username
                            conn.password = password
                            conn.remoteDir = folder
                            conn.type = contype
                            conn.creationDate = creation
                            servers.Add(conn)
                        End If
                        Exit For
                    ElseIf line.Contains("username"": ") Then
                        username = sa.ParseValue(line)
                    ElseIf line.Contains("password"": ") Then
                        password = sa.ParseValue(line)
                    ElseIf line.Contains("host"": ") Or line.Contains("server"": ") Then
                        host = sa.ParseValue(line)
                    ElseIf line.Contains("folder"": ") Or line.Contains("remotefolder"": ") Then
                        folder = sa.ParseValue(line)
                        folder = folder.Replace("\/", "/")
                    ElseIf line.Contains("created_date"": ") Or line.Contains("createdDate"": ") Then
                        Dim buff As String = sa.ParseValue(line)
                        Dim pos As Integer = buff.IndexOf(" ")
                        If pos <> -1 Then buff = buff.Substring(0, pos)
                        Dim parts() As String = buff.Split("-")
                        creation = New Date(parts(2), parts(1), parts(0))
                    ElseIf line.Contains("subdomain"": ") Then
                        domain = sa.ParseValue(line)
                        domain += ".lmsoftsites.com"
                    End If
                Next
            End If
        Next

        Return servers
    End Function
End Class