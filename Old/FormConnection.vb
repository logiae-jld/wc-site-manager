Imports LMFTPUtilWRP

Structure License
    Dim serial As String
    Dim key As String
End Structure

Public Class FormConnection
    Public m_server As LMSOFTHostingServer = Nothing
    Private m_activated As Boolean = False

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs)
        Process.Start(ResMan.GetString("LMSOFTHOSTINGURL"))
    End Sub

    Public Sub New(serv As LMSOFTHostingServer)
        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        m_server = serv
        Me.Height = 415 'plus ou moins arbritraire, c<est au moment du design la taille maximale alors on utilise ça pour à peu près centrer

#If DEBUG Then
        txtCode.Text = "abrousseau-c42ed23d"
#End If
    End Sub

    Private Sub FillControls()
        If m_server Is Nothing Then Exit Sub

        txtDisplayName.Text = m_server.displayName
        txtHost.Text = m_server.host
        txtPassword.Text = m_server.password
        txtLocalDir.Text = m_server.localDir
        txtRemoteDir.Text = m_server.remoteDir

        txtUsername.Text = m_server.username
        txtPort.Text = m_server.port.ToString
        lblDomainWS.Text = m_server.domain
        lblDomainDemo.Text = m_server.domain

        chkDisableFirewall.Checked = Not CBool(m_server.useFirewall)
        chkPassiveMode.Checked = CBool(m_server.passiveMode)
        cboStartPage.Text = m_server.startPage

        Select Case m_server.type
            Case ConnectionType.WEBSOLUTION
                ComboBox1.SelectedIndex = 0
            Case ConnectionType.LMSOFTHOSTING
                ComboBox1.SelectedIndex = 1
            Case ConnectionType.TRIAL
                ComboBox1.SelectedIndex = 2
            Case ConnectionType.CUSTOM
                ComboBox1.SelectedIndex = 3
        End Select

        Select Case m_server.authType
            Case AuthenticationType.NONE
                cbAuthType.SelectedIndex = 0
            Case AuthenticationType.TLS_EXPLICIT
                cbAuthType.SelectedIndex = 1
            Case AuthenticationType.TLS_IMPLICIT
                cbAuthType.SelectedIndex = 2
            Case AuthenticationType.SSL_EXPLICIT
                cbAuthType.SelectedIndex = 3
            Case AuthenticationType.SSL_IMPLICIT
                cbAuthType.SelectedIndex = 4
            Case AuthenticationType.SFTP
                cbAuthType.SelectedIndex = 5
        End Select

        If m_server.creationDate.Year = 1 Then
            lblExpirationWS.Text = ResMan.GetString("NA")
            lblExpirationDemo.Text = ResMan.GetString("NA")
            If m_server.domain = "" Then
                lblDomainWS.Text = ResMan.GetString("NA")
                lblDomainDemo.Text = ResMan.GetString("NA")
            End If
        Else
            Dim d As New Date(m_server.creationDate.Year, m_server.creationDate.Month, m_server.creationDate.Day)
            If m_server.type = ConnectionType.TRIAL Then
                d = d.Add(New TimeSpan(90, 0, 0, 0))
            Else
                d = d.Add(New TimeSpan(365, 0, 0, 0))
            End If

            lblExpirationWS.Text = d.ToLongDateString() '"April 4th 2013"
            lblExpirationDemo.Text = d.ToLongDateString() '"April 4th 2013"
        End If
    End Sub

    Private Sub ButOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButOK.Click
        If txtDisplayName.Text = "" Then
            MsgBox(ResMan.GetString("EmptyEntryName"))
            Return
        End If

        'Valider qu'elle n'existe pas deja
        For Each server As LMSOFTHostingServer In g_connections
            If server Is m_server Then Continue For
            If server.displayName.ToUpper = txtDisplayName.Text.ToUpper Then
                MsgBox(ResMan.GetString("ConnectionNameExists"))
                Return
            End If
        Next

        If ComboBox1.SelectedIndex = ConnectionType.WEBSOLUTION And m_server.creationDate.Year = 1 Then
            MsgBox(ResMan.GetString("RES_MUSTBUYWEBSOL"))
            Return
        End If

        If ComboBox1.SelectedIndex = ConnectionType.TRIAL Then
            If txtCode.Text = "" Then
                MsgBox("You must enter the code you got my email for this demo hosting plan", MsgBoxStyle.Exclamation, ResMan.GetString("RES_ERROR"))
                Return
            End If

            Dim h As New LMSOFTHosting("", "")
            h.FetchDemoHosting(txtCode.Text)
            If h.m_servers.Count <> 1 Then
                MsgBox(h.m_lastError, MsgBoxStyle.Exclamation, ResMan.GetString("RES_ERROR"))
                Return
            End If
        End If

        'If ComboBox1.SelectedIndex = ConnectionType.LMSOFTHOSTING Then
        '    Dim buff As String = txtDomain.Text.ToLower
        '    Dim pos As Integer = buff.IndexOf("http://")
        '    If pos <> -1 Then
        '        txtHost.Text = buff.Replace("http://", "ftp://")
        '    Else
        '        txtHost.Text = "ftp://" + buff
        '    End If
        'End If

        If txtHost.Text = "" Or txtHost.Text = "ftp://" Then
            MsgBox(ResMan.GetString("EmptyHostName"))
            Return
        End If

        'Valider port
        If Not ValidatePort(txtPort.Text) Then
            MsgBox(ResMan.GetString("InvalidPort"))
            Exit Sub
        End If

        m_server.displayName = txtDisplayName.Text
        m_server.host = txtHost.Text
        m_server.password = txtPassword.Text
        m_server.localDir = txtLocalDir.Text
        m_server.remoteDir = FixRemoteDir(txtRemoteDir.Text)
        m_server.username = txtUsername.Text
        m_server.type = ComboBox1.SelectedIndex
        m_server.useFirewall = Convert.ToInt16(Not chkDisableFirewall.Checked)
        m_server.passiveMode = Convert.ToInt16(chkPassiveMode.Checked)
        m_server.startPage = cboStartPage.Text

        If ComboBox1.SelectedIndex = ConnectionType.WEBSOLUTION Then
            m_server.type = ConnectionType.WEBSOLUTION
        ElseIf ComboBox1.SelectedIndex = ConnectionType.LMSOFTHOSTING Then
            m_server.type = ConnectionType.LMSOFTHOSTING
        ElseIf ComboBox1.SelectedIndex = ConnectionType.TRIAL Then
            m_server.type = ConnectionType.TRIAL
        Else
            m_server.type = ConnectionType.CUSTOM
        End If

        If (m_server.type = ConnectionType.CUSTOM) Then
            Select Case cbAuthType.SelectedIndex
                Case 0
                    m_server.authType = AuthenticationType.NONE
                Case 1
                    m_server.authType = AuthenticationType.TLS_EXPLICIT
                Case 2
                    m_server.authType = AuthenticationType.TLS_IMPLICIT
                Case 3
                    m_server.authType = AuthenticationType.SSL_EXPLICIT
                Case 4
                    m_server.authType = AuthenticationType.SSL_IMPLICIT
                Case 5
                    m_server.authType = AuthenticationType.SFTP
                Case Else
                    m_server.authType = AuthenticationType.NONE
            End Select
        Else
            m_server.authType = AuthenticationType.SFTP
        End If

        If (ComboBox1.SelectedIndex = ConnectionType.CUSTOM) Then
            Dim port As Integer = 21
            Integer.TryParse(txtPort.Text, port)
            If port <> 0 Then
                m_server.port = port
            Else
                m_server.port = 21
            End If
        Else
            m_server.port = 22
        End If

        Me.DialogResult = DialogResult.OK
    End Sub

    Private Sub ResizeForContents()
        Dim h As Integer = PanelHeader.Height

        If PanelHosting.Visible Then h += PanelHosting.Height
        If PanelWebSolution.Visible Then h += PanelWebSolution.Height
        If panDemo.Visible Then h += panDemo.Height + panCode.Height

        h += PanelFTPConfig.Height

        h += panDisplayName.Height
        If PanelHost.Visible Then h += PanelHost.Height
        If PanelUserPass.Visible Then h += PanelUserPass.Height

        h += PanelFolder.Height
        h += PanelBottom.Height
        h += PanelLocal.Height
        h += PanelPassive.Height
        h += PanelFirewall.Height
        h += PanelStart.Height

        Me.ClientSize = New System.Drawing.Size(Me.ClientSize.Width, h)
    End Sub

    Private Sub FormConnection_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
        If m_activated Then Exit Sub
        FillControls()
        ResizeForContents()
        m_activated = True
    End Sub

    Private Sub butDefault_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butDefault.Click
        If ComboBox1.SelectedIndex = ConnectionType.WEBSOLUTION Then
            'TODO: Refetch???
        End If
        txtRemoteDir.Text = m_server.defaultFolder
    End Sub

    Private Function GetLicenseInfo() As License
        Dim lic As License
        lic.serial = ""
        lic.key = ""
        Dim frm As New FormRegLogin()
        frm.ShowDialog(Me)
        If frm.DialogResult = DialogResult.OK Then
            lic.serial = frm.TextSERIALNO1.Text & "-" & frm.TextSERIALNO2.Text & "-" & frm.TextSERIALNO3.Text
            Dim data() As String = frm.webResp.Replace("<BR>", "~").Split("~")
            For i As Integer = 0 To UBound(data)
                Dim value() As String = data(i).Split("=")
                If value.Length = 2 AndAlso value(0) = "ActivationKey" Then
                    lic.key = value(1)
                    Exit For
                End If
            Next
        End If
        frm.Dispose()
        Return lic
    End Function

    Private Sub Button2_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim lic As License = GetLicenseInfo()
        If lic.key = "" Then
            Exit Sub
        End If
        Dim hosting As New LMSOFTHosting(lic.serial, lic.key)
        hosting.FetchWebSolutions()

        If hosting.m_servers.Count > 0 Then
            If hosting.m_servers.Count = 1 Then
                m_server.DeepCopy(hosting.m_servers(0))
                FillControls()
            Else
                Dim frm As FormImportedConnections = New FormImportedConnections(hosting.m_servers)
                frm.ShowDialog()
                If frm.DialogResult = Windows.Forms.DialogResult.OK Then
                    m_server.DeepCopy(frm.ListView1.SelectedItems(0).Tag)
                    FillControls()
                End If
            End If
        Else
            MsgBox(ResMan.GetString("RES_REFRESHWEBSOL"))
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butBuyNow.Click
        Process.Start(ResMan.GetString("WEBSOLUTIONURL"))
    End Sub

    Private Sub LinkLabel3_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel3.LinkClicked
        Process.Start(ResMan.GetString("WEBSOLUTIONURL"))
    End Sub

    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        Process.Start(ResMan.GetString("LMSOFTHOSTINGURL"))
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Process.Start(ResMan.GetString("LMSOFTHOSTINGURL"))
    End Sub

    Private Sub butCheck_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butCheck.Click
        Dim h As New LMSOFTHosting("", "")
        h.FetchDemoHosting(txtCode.Text)
        If h.m_servers.Count <> 1 Then
            MsgBox(h.m_lastError, MsgBoxStyle.Exclamation, ResMan.GetString("RES_ERROR"))
            Return
        End If

        m_server.DeepCopy(h.m_servers(0))
        FillControls()
    End Sub

    Private Sub butBuyWebSol_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles butRequestCode.Click
        Dim frm As New FormSubDomain()
        Dim ret As DialogResult = frm.ShowDialog()
        If ret = Windows.Forms.DialogResult.OK Then
            m_server.DeepCopy(frm.m_server)
            FillControls()
        End If
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged
        PanelWebSolution.Visible = (ComboBox1.SelectedIndex = ConnectionType.WEBSOLUTION)
        PanelHosting.Visible = (ComboBox1.SelectedIndex = ConnectionType.LMSOFTHOSTING)
        panDemo.Visible = (ComboBox1.SelectedIndex = ConnectionType.TRIAL)
        panCode.Visible = (ComboBox1.SelectedIndex = ConnectionType.TRIAL)

        PanelFTPConfig.Visible = True
        PanelHost.Visible = (ComboBox1.SelectedIndex = ConnectionType.CUSTOM)
        PanelUserPass.Visible = (ComboBox1.SelectedIndex = ConnectionType.LMSOFTHOSTING Or ComboBox1.SelectedIndex = ConnectionType.CUSTOM)
        PanelFolder.Visible = True

        ResizeForContents()
    End Sub

    Private Sub butBrowse_Click(sender As Object, e As EventArgs) Handles butBrowse.Click
        Dim path As String = ""
        Dim LMSystem As CLMSystem = New CLMSystem()
        LMSystem.Browse(Me.Handle, path)
        If path <> "" Then
            txtLocalDir.Text = path
        End If
    End Sub

    Private Sub cbAuthType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbAuthType.SelectedIndexChanged
        Select Case cbAuthType.SelectedIndex
            Case 0
                txtPort.Text = "21"
            Case 1
                txtPort.Text = "21"
            Case 2
                txtPort.Text = "990"
            Case 3
                txtPort.Text = "21"
            Case 4
                txtPort.Text = "990"
            Case 5
                txtPort.Text = "22"
        End Select
    End Sub
End Class