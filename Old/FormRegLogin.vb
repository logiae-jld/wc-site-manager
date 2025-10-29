Imports System.Net
Imports System.IO
Imports System.Text
Imports System.Resources
Imports LMFTPUtilWRP

Public Class FormRegLogin
    Inherits System.Windows.Forms.Form

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call
    End Sub

    'Form overrides dispose to clean up the component list.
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
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents TextSERIALNO1 As System.Windows.Forms.TextBox
    Friend WithEvents TextEmail As System.Windows.Forms.TextBox
    Friend WithEvents TextSERIALNO3 As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents TextSERIALNO2 As System.Windows.Forms.TextBox
    Friend WithEvents ButOK As System.Windows.Forms.Button
    Friend WithEvents ButCancel As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormRegLogin))
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TextSERIALNO1 = New System.Windows.Forms.TextBox()
        Me.TextEmail = New System.Windows.Forms.TextBox()
        Me.TextSERIALNO3 = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.TextSERIALNO2 = New System.Windows.Forms.TextBox()
        Me.ButOK = New System.Windows.Forms.Button()
        Me.ButCancel = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label6
        '
        resources.ApplyResources(Me.Label6, "Label6")
        Me.Label6.Name = "Label6"
        '
        'Label3
        '
        resources.ApplyResources(Me.Label3, "Label3")
        Me.Label3.Name = "Label3"
        '
        'TextSERIALNO1
        '
        resources.ApplyResources(Me.TextSERIALNO1, "TextSERIALNO1")
        Me.TextSERIALNO1.BackColor = System.Drawing.SystemColors.Window
        Me.TextSERIALNO1.Name = "TextSERIALNO1"
        '
        'TextEmail
        '
        resources.ApplyResources(Me.TextEmail, "TextEmail")
        Me.TextEmail.BackColor = System.Drawing.SystemColors.Window
        Me.TextEmail.Name = "TextEmail"
        '
        'TextSERIALNO3
        '
        resources.ApplyResources(Me.TextSERIALNO3, "TextSERIALNO3")
        Me.TextSERIALNO3.BackColor = System.Drawing.SystemColors.Window
        Me.TextSERIALNO3.Name = "TextSERIALNO3"
        '
        'Label5
        '
        resources.ApplyResources(Me.Label5, "Label5")
        Me.Label5.Name = "Label5"
        '
        'Label9
        '
        resources.ApplyResources(Me.Label9, "Label9")
        Me.Label9.Name = "Label9"
        '
        'TextSERIALNO2
        '
        resources.ApplyResources(Me.TextSERIALNO2, "TextSERIALNO2")
        Me.TextSERIALNO2.BackColor = System.Drawing.SystemColors.Window
        Me.TextSERIALNO2.Name = "TextSERIALNO2"
        '
        'ButOK
        '
        resources.ApplyResources(Me.ButOK, "ButOK")
        Me.ButOK.Name = "ButOK"
        '
        'ButCancel
        '
        resources.ApplyResources(Me.ButCancel, "ButCancel")
        Me.ButCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButCancel.Name = "ButCancel"
        '
        'Label1
        '
        resources.ApplyResources(Me.Label1, "Label1")
        Me.Label1.Name = "Label1"
        '
        'FormRegLogin
        '
        resources.ApplyResources(Me, "$this")
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ButOK)
        Me.Controls.Add(Me.ButCancel)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.TextSERIALNO1)
        Me.Controls.Add(Me.TextEmail)
        Me.Controls.Add(Me.TextSERIALNO3)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.TextSERIALNO2)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FormRegLogin"
        Me.ShowInTaskbar = False
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Public myRequest As WebRequest = Nothing
    Public webResp As String = ""
    Public commDone As Boolean = False

    Private Declare Function GetTickCount Lib "Kernel32" () As Integer

    Private m_ResMan As New ResourceManager("FTPSiteManager3.strings", Me.GetType().Assembly)

    Private Sub ButOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButOK.Click
        'If TextEmail.Text = "" Then
        '    'TODO : Message
        '    MsgBox("Email vide")
        '    Exit Sub
        'End If
        'If TextSERIALNO1.Text.Length <> 4 Or TextSERIALNO2.Text.Length <> 4 Or TextSERIALNO3.Text.Length <> 2 Then
        '    'TODO : Message
        '    MsgBox("Serial incomplet")
        '    Exit Sub
        'End If

        Dim serial As String = TextSERIALNO1.Text + "-" + TextSERIALNO2.Text + "-" + TextSERIALNO3.Text

        Dim WebPage As String = "http://www.lmsoft.com/secure/lmzgetclientutf8.asp?"
        WebPage = WebPage + "Serial=" + serial + "&"
        WebPage = WebPage + "email=" + TextEmail.Text

        webResp = ""
        commDone = False

        If Not (myRequest Is Nothing) Then myRequest.Abort()
        myRequest = WebRequest.Create(WebPage)
        myRequest.BeginGetResponse(New AsyncCallback(AddressOf Me.CallBack), myRequest)

        Me.Cursor = Cursors.WaitCursor

        Dim start As Integer = GetTickCount()
        While Not commDone
            Application.DoEvents()
            If GetTickCount() - start > 15 * 1000 Then Exit While '15 sec timeout
        End While

        Me.Cursor = Cursors.Default

        If webResp = "" Then
            MsgBox(m_ResMan.GetString("RES_AR_ERROR"), MsgBoxStyle.Information, m_ResMan.GetString("RES_ACTIVATION"))
        ElseIf webResp.EndsWith("<BR>NULL") Then
            MsgBox(m_ResMan.GetString("RES_SERIAL_EMAIL_NOTFOUND"), MsgBoxStyle.Information, m_ResMan.GetString("RES_ACTIVATION"))
        Else
            Me.DialogResult = DialogResult.OK
        End If
    End Sub

    Private Sub ButCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButCancel.Click
        Me.DialogResult = DialogResult.Cancel
    End Sub

    Private Sub CallBack(ByVal ar As IAsyncResult)
        If ar.IsCompleted = False Then Return

        Dim req As HttpWebRequest = ar.AsyncState
        Dim resp As HttpWebResponse
        Try
            resp = req.EndGetResponse(ar)
        Catch
            Exit Sub
        End Try

        Dim BytesRead As Integer = 0
        Dim Buffer(512) As Char

        Dim Reader As StreamReader = New StreamReader(resp.GetResponseStream(), System.Text.Encoding.UTF8)
        BytesRead = Reader.Read(Buffer, 0, 512)

        If Not (myRequest Is Nothing) Then myRequest.Abort()
        myRequest = Nothing

        Dim i As Integer
        For i = 0 To BytesRead - 1
            webResp = webResp + CStr(Buffer(i))
        Next

        commDone = True
    End Sub

    Private Sub NextTab(ByRef objfrom As TextBox, ByRef objto As TextBox)
        If objfrom.Text.Length >= objfrom.MaxLength Then
            objto.Focus()
            objto.SelectAll()
        End If
    End Sub

    Private Sub TextSERIALNO1_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextSERIALNO1.TextChanged
        NextTab(TextSERIALNO1, TextSERIALNO2)
    End Sub

    Private Sub TextSERIALNO2_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextSERIALNO2.TextChanged
        NextTab(TextSERIALNO2, TextSERIALNO3)
    End Sub

    Protected Overrides Function ProcessDialogKey(ByVal keyData As System.Windows.Forms.Keys) As Boolean
        If keyData = Keys.Escape Then
            DialogResult = DialogResult.Cancel
            Return True
        ElseIf keyData = Keys.Return Then
            ButOK_Click(Nothing, Nothing)
            Return True
        Else
            Return MyBase.ProcessDialogKey(keyData)
        End If
    End Function
End Class