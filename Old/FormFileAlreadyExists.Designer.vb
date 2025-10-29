<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormFileAlreadyExists
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormFileAlreadyExists))
        Me.renameRadio = New System.Windows.Forms.RadioButton()
        Me.skipRadio = New System.Windows.Forms.RadioButton()
        Me.overwriteRadio = New System.Windows.Forms.RadioButton()
        Me.actionCheckbox = New System.Windows.Forms.CheckBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.sourceNameLabel = New System.Windows.Forms.Label()
        Me.targetNameLabel = New System.Windows.Forms.Label()
        Me.okButton = New System.Windows.Forms.Button()
        Me.cancelBtn = New System.Windows.Forms.Button()
        Me.sourceSizeLabel = New System.Windows.Forms.Label()
        Me.targetSizeLabel = New System.Windows.Forms.Label()
        Me.overwriteNewerRadio = New System.Windows.Forms.RadioButton()
        Me.SuspendLayout()
        '
        'renameRadio
        '
        resources.ApplyResources(Me.renameRadio, "renameRadio")
        Me.renameRadio.Name = "renameRadio"
        Me.renameRadio.UseVisualStyleBackColor = True
        '
        'skipRadio
        '
        resources.ApplyResources(Me.skipRadio, "skipRadio")
        Me.skipRadio.Name = "skipRadio"
        Me.skipRadio.UseVisualStyleBackColor = True
        '
        'overwriteRadio
        '
        resources.ApplyResources(Me.overwriteRadio, "overwriteRadio")
        Me.overwriteRadio.Name = "overwriteRadio"
        Me.overwriteRadio.UseVisualStyleBackColor = True
        '
        'actionCheckbox
        '
        resources.ApplyResources(Me.actionCheckbox, "actionCheckbox")
        Me.actionCheckbox.Name = "actionCheckbox"
        Me.actionCheckbox.UseVisualStyleBackColor = True
        '
        'Label1
        '
        resources.ApplyResources(Me.Label1, "Label1")
        Me.Label1.Name = "Label1"
        '
        'Label2
        '
        resources.ApplyResources(Me.Label2, "Label2")
        Me.Label2.Name = "Label2"
        '
        'sourceNameLabel
        '
        Me.sourceNameLabel.AutoEllipsis = True
        resources.ApplyResources(Me.sourceNameLabel, "sourceNameLabel")
        Me.sourceNameLabel.Name = "sourceNameLabel"
        '
        'targetNameLabel
        '
        Me.targetNameLabel.AutoEllipsis = True
        resources.ApplyResources(Me.targetNameLabel, "targetNameLabel")
        Me.targetNameLabel.Name = "targetNameLabel"
        '
        'okButton
        '
        resources.ApplyResources(Me.okButton, "okButton")
        Me.okButton.Name = "okButton"
        Me.okButton.UseVisualStyleBackColor = True
        '
        'cancelBtn
        '
        resources.ApplyResources(Me.cancelBtn, "cancelBtn")
        Me.cancelBtn.Name = "cancelBtn"
        Me.cancelBtn.UseVisualStyleBackColor = True
        '
        'sourceSizeLabel
        '
        resources.ApplyResources(Me.sourceSizeLabel, "sourceSizeLabel")
        Me.sourceSizeLabel.Name = "sourceSizeLabel"
        '
        'targetSizeLabel
        '
        resources.ApplyResources(Me.targetSizeLabel, "targetSizeLabel")
        Me.targetSizeLabel.Name = "targetSizeLabel"
        '
        'overwriteNewerRadio
        '
        resources.ApplyResources(Me.overwriteNewerRadio, "overwriteNewerRadio")
        Me.overwriteNewerRadio.Checked = True
        Me.overwriteNewerRadio.Name = "overwriteNewerRadio"
        Me.overwriteNewerRadio.TabStop = True
        Me.overwriteNewerRadio.UseVisualStyleBackColor = True
        '
        'FormFileAlreadyExists
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.overwriteNewerRadio)
        Me.Controls.Add(Me.targetSizeLabel)
        Me.Controls.Add(Me.sourceSizeLabel)
        Me.Controls.Add(Me.cancelBtn)
        Me.Controls.Add(Me.okButton)
        Me.Controls.Add(Me.targetNameLabel)
        Me.Controls.Add(Me.sourceNameLabel)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.actionCheckbox)
        Me.Controls.Add(Me.overwriteRadio)
        Me.Controls.Add(Me.skipRadio)
        Me.Controls.Add(Me.renameRadio)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FormFileAlreadyExists"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents renameRadio As System.Windows.Forms.RadioButton
    Friend WithEvents skipRadio As System.Windows.Forms.RadioButton
    Friend WithEvents overwriteRadio As System.Windows.Forms.RadioButton
    Friend WithEvents actionCheckbox As System.Windows.Forms.CheckBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents sourceNameLabel As System.Windows.Forms.Label
    Friend WithEvents targetNameLabel As System.Windows.Forms.Label
    Friend WithEvents okButton As System.Windows.Forms.Button
    Friend WithEvents cancelBtn As System.Windows.Forms.Button
    Friend WithEvents sourceSizeLabel As System.Windows.Forms.Label
    Friend WithEvents targetSizeLabel As System.Windows.Forms.Label
    Friend WithEvents overwriteNewerRadio As System.Windows.Forms.RadioButton
End Class
