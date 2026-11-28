<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ZalohaObnova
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ZalohaObnova))
        Me.ButtonZaloha = New System.Windows.Forms.Button()
        Me.ButtonObnova = New System.Windows.Forms.Button()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.TextBoxDatumPoslednihoZalohovani = New System.Windows.Forms.TextBox()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.BackgroundWorker2 = New System.ComponentModel.BackgroundWorker()
        Me.BackgroundWorker3 = New System.ComponentModel.BackgroundWorker()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.BackgroundWorker4 = New System.ComponentModel.BackgroundWorker()
        Me.BackgroundWorker5 = New System.ComponentModel.BackgroundWorker()
        Me.BackgroundWorker6 = New System.ComponentModel.BackgroundWorker()
        Me.BackgroundWorker7 = New System.ComponentModel.BackgroundWorker()
        Me.BackgroundWorker8 = New System.ComponentModel.BackgroundWorker()
        Me.BackgroundWorker9 = New System.ComponentModel.BackgroundWorker()
        Me.BackgroundWorker10 = New System.ComponentModel.BackgroundWorker()
        Me.SuspendLayout()
        '
        'ButtonZaloha
        '
        Me.ButtonZaloha.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonZaloha.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonZaloha.Location = New System.Drawing.Point(77, 94)
        Me.ButtonZaloha.Name = "ButtonZaloha"
        Me.ButtonZaloha.Size = New System.Drawing.Size(120, 60)
        Me.ButtonZaloha.TabIndex = 0
        Me.ButtonZaloha.Text = "&Zálohování dat"
        Me.ButtonZaloha.UseVisualStyleBackColor = False
        '
        'ButtonObnova
        '
        Me.ButtonObnova.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonObnova.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonObnova.Location = New System.Drawing.Point(269, 94)
        Me.ButtonObnova.Name = "ButtonObnova"
        Me.ButtonObnova.Size = New System.Drawing.Size(120, 60)
        Me.ButtonObnova.TabIndex = 1
        Me.ButtonObnova.Text = "&Obnova dat"
        Me.ButtonObnova.UseVisualStyleBackColor = False
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(173, 200)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(120, 60)
        Me.ButtonKonec.TabIndex = 2
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'TextBoxDatumPoslednihoZalohovani
        '
        Me.TextBoxDatumPoslednihoZalohovani.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxDatumPoslednihoZalohovani.Location = New System.Drawing.Point(258, 32)
        Me.TextBoxDatumPoslednihoZalohovani.Name = "TextBoxDatumPoslednihoZalohovani"
        Me.TextBoxDatumPoslednihoZalohovani.ReadOnly = True
        Me.TextBoxDatumPoslednihoZalohovani.Size = New System.Drawing.Size(160, 23)
        Me.TextBoxDatumPoslednihoZalohovani.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label1.Location = New System.Drawing.Point(54, 35)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(198, 17)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Datum posledního zálohování:"
        '
        'ZalohaObnova
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(463, 303)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TextBoxDatumPoslednihoZalohovani)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(Me.ButtonObnova)
        Me.Controls.Add(Me.ButtonZaloha)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "ZalohaObnova"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Zálohování a obnova dat"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ButtonZaloha As System.Windows.Forms.Button
    Friend WithEvents ButtonObnova As System.Windows.Forms.Button
    Friend WithEvents ButtonKonec As System.Windows.Forms.Button
    Friend WithEvents TextBoxDatumPoslednihoZalohovani As System.Windows.Forms.TextBox
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents BackgroundWorker2 As System.ComponentModel.BackgroundWorker
    Friend WithEvents BackgroundWorker3 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents BackgroundWorker4 As System.ComponentModel.BackgroundWorker
    Friend WithEvents BackgroundWorker5 As System.ComponentModel.BackgroundWorker
    Friend WithEvents BackgroundWorker6 As System.ComponentModel.BackgroundWorker
    Friend WithEvents BackgroundWorker7 As System.ComponentModel.BackgroundWorker
    Friend WithEvents BackgroundWorker8 As System.ComponentModel.BackgroundWorker
    Friend WithEvents BackgroundWorker9 As System.ComponentModel.BackgroundWorker
    Friend WithEvents BackgroundWorker10 As System.ComponentModel.BackgroundWorker
End Class
