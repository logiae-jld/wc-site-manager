Public Class LMButtonXP
    Inherits System.Windows.Forms.PictureBox

    Public m_ImageList As System.Windows.Forms.ImageList = Nothing
    Private m_ImageIndex As Integer = -1
    Private bmpdisable As Bitmap
    Private inside As Boolean = False
    Private m_islarge As Boolean = False

    Public Property islarge() As Boolean
        Get
            Return m_islarge
        End Get
        Set(ByVal Value As Boolean)
            m_islarge = Value
            Refresh()
        End Set
    End Property

    Public Property ImageIndex() As Integer
        Get
            Return m_ImageIndex
        End Get
        Set(ByVal Value As Integer)
            m_ImageIndex = Value
            Refresh()
        End Set
    End Property

    Public Property ImageList() As System.Windows.Forms.ImageList
        Get
            Return m_ImageList
        End Get
        Set(ByVal Value As System.Windows.Forms.ImageList)
            m_ImageList = Value
            Refresh()
        End Set
    End Property

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call

    End Sub

    'UserControl overrides dispose to clean up the component list.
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
    Friend WithEvents PictureBoxBackGround24 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBoxBackGround31 As System.Windows.Forms.PictureBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(LMButtonXP))
        Me.PictureBoxBackGround24 = New System.Windows.Forms.PictureBox()
        Me.PictureBoxBackGround31 = New System.Windows.Forms.PictureBox()
        Me.SuspendLayout()
        '
        'PictureBoxBackGround24
        '
        Me.PictureBoxBackGround24.Image = CType(resources.GetObject("PictureBoxBackGround24.Image"), System.Drawing.Bitmap)
        Me.PictureBoxBackGround24.Location = New System.Drawing.Point(54, 43)
        Me.PictureBoxBackGround24.Name = "PictureBoxBackGround24"
        Me.PictureBoxBackGround24.Size = New System.Drawing.Size(104, 48)
        Me.PictureBoxBackGround24.TabIndex = 1
        Me.PictureBoxBackGround24.TabStop = False
        '
        'PictureBoxBackGround31
        '
        Me.PictureBoxBackGround31.Image = CType(resources.GetObject("PictureBoxBackGround31.Image"), System.Drawing.Bitmap)
        Me.PictureBoxBackGround31.Location = New System.Drawing.Point(68, 83)
        Me.PictureBoxBackGround31.Name = "PictureBoxBackGround31"
        Me.PictureBoxBackGround31.Size = New System.Drawing.Size(104, 48)
        Me.PictureBoxBackGround31.TabIndex = 1
        Me.PictureBoxBackGround31.TabStop = False
        '
        'LMButtonXP
        '
        Me.Controls.AddRange(New System.Windows.Forms.Control() {Me.PictureBoxBackGround24})
        Me.Size = New System.Drawing.Size(24, 30)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private Sub CreateBitmapDisable(ByRef img As Image)
        bmpdisable = New Bitmap(img)
        Dim i, j As Integer
        For i = 0 To bmpdisable.Width - 1
            For j = 0 To bmpdisable.Height - 1
                Dim pixel As Color
                pixel = bmpdisable.GetPixel(i, j)
                If pixel.A <> 0 Then
                    Dim coli As Integer = CInt((pixel.R * 54.0 / 255.0) + (pixel.G * 66.0 / 255.0) + (pixel.B * 9.0 / 255.0) + 97.0)
                    pixel = Color.FromArgb(coli, coli, coli)
                    bmpdisable.SetPixel(i, j, pixel)
                End If
            Next
        Next
    End Sub

    Private Sub PictureBox_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MyBase.Paint
        Dim imgbackground As Image
        If m_islarge Then
            imgbackground = PictureBoxBackGround31.Image
        Else
            imgbackground = PictureBoxBackGround24.Image
        End If

        If (m_ImageList Is Nothing) Or (m_ImageIndex = -1) Then
            e.Graphics.DrawImage(imgbackground, 0, 0)
            Return
        End If

        Dim img As Image
        img = m_ImageList.Images(m_ImageIndex)

        Dim xpos, ypos As Integer
        xpos = (Width - img.Width) / 2
        ypos = (Height - img.Height) / 2

        If Enabled = False Then
            If bmpdisable Is Nothing Then CreateBitmapDisable(img)
            e.Graphics.DrawImage(bmpdisable, xpos, ypos)
        Else
            If inside Then
                Dim imageAttr As New System.Drawing.Imaging.ImageAttributes()
                Dim myColorMatrix As New System.Drawing.Imaging.ColorMatrix()
                Dim c As Color
                c = Color.Yellow
                Dim valr As Single = 1.0F ' + c.R / 255.0
                Dim valg As Single = 1.0F ' + c.G / 255.0
                Dim valb As Single = 1.0F ' + c.B / 255.0
                myColorMatrix.Matrix00 = valr ' Red
                'myColorMatrix.Matrix01 = valr ' Red
                'myColorMatrix.Matrix02 = valr ' Red
                'myColorMatrix.Matrix03 = valr ' Red
                'myColorMatrix.Matrix04 = valr ' Red
                'myColorMatrix.Matrix10 = valg ' Green
                myColorMatrix.Matrix11 = valg ' Green
                'myColorMatrix.Matrix12 = valg ' Green
                'myColorMatrix.Matrix13 = valg ' Green
                'myColorMatrix.Matrix14 = valg ' Green
                'myColorMatrix.Matrix20 = valb ' Blue
                'myColorMatrix.Matrix21 = valb ' Blue
                myColorMatrix.Matrix22 = valb ' Blue
                'myColorMatrix.Matrix23 = valb ' Blue
                'myColorMatrix.Matrix24 = valb ' Blue
                myColorMatrix.Matrix33 = 0.9F ' alpha
                'myColorMatrix.Matrix44 = 1.0F ' w
                imageAttr.SetColorMatrix(myColorMatrix)
                Dim wimg As Integer = imgbackground.Width
                Dim himg As Integer = imgbackground.Height
                e.Graphics.DrawImage(imgbackground, New Rectangle(0, 0, wimg, himg), 0, 0, wimg, himg, GraphicsUnit.Pixel, imageAttr)

                'e.Graphics.DrawImage(PictureBoxBackGround.Image, 0, 0)
                e.Graphics.DrawImage(img, xpos, ypos)
            Else
                e.Graphics.DrawImage(img, xpos, ypos)
            End If
        End If

    End Sub

    Private Sub PictureBox_MouseEnter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.MouseEnter
        inside = True
        Refresh()
    End Sub

    Private Sub PictureBox_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.MouseLeave
        inside = False
        Refresh()
    End Sub
End Class
