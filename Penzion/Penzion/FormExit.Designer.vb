<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormExit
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormExit))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ButtonAno = New System.Windows.Forms.Button()
        Me.ButtonNe = New System.Windows.Forms.Button()
        Me.LabelCalendar = New System.Windows.Forms.Label()
        Me.ButtonZaloha = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Maroon
        Me.Label1.Location = New System.Drawing.Point(152, 51)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(516, 29)
        Me.Label1.TabIndex = 0
        Me.Label1.Tag = "NoScale"
        Me.Label1.Text = "Opravdu chceš ukončit práci s programem?"
        '
        'ButtonAno
        '
        Me.ButtonAno.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonAno.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonAno.Location = New System.Drawing.Point(54, 186)
        Me.ButtonAno.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonAno.Name = "ButtonAno"
        Me.ButtonAno.Size = New System.Drawing.Size(200, 100)
        Me.ButtonAno.TabIndex = 1
        Me.ButtonAno.Text = "Ano"
        Me.ButtonAno.UseVisualStyleBackColor = False
        '
        'ButtonNe
        '
        Me.ButtonNe.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonNe.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonNe.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonNe.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonNe.Location = New System.Drawing.Point(309, 186)
        Me.ButtonNe.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonNe.Name = "ButtonNe"
        Me.ButtonNe.Size = New System.Drawing.Size(200, 100)
        Me.ButtonNe.TabIndex = 2
        Me.ButtonNe.Text = "Ne"
        Me.ButtonNe.UseVisualStyleBackColor = False
        '
        'LabelCalendar
        '
        Me.LabelCalendar.AutoSize = True
        Me.LabelCalendar.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelCalendar.Location = New System.Drawing.Point(272, 110)
        Me.LabelCalendar.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LabelCalendar.Name = "LabelCalendar"
        Me.LabelCalendar.Size = New System.Drawing.Size(301, 26)
        Me.LabelCalendar.TabIndex = 3
        Me.LabelCalendar.Tag = "NoScale"
        Me.LabelCalendar.Text = "(s exportem dat do kalendáře)"
        '
        'ButtonZaloha
        '
        Me.ButtonZaloha.AutoSize = True
        Me.ButtonZaloha.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonZaloha.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonZaloha.Location = New System.Drawing.Point(564, 186)
        Me.ButtonZaloha.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonZaloha.Name = "ButtonZaloha"
        Me.ButtonZaloha.Size = New System.Drawing.Size(200, 100)
        Me.ButtonZaloha.TabIndex = 4
        Me.ButtonZaloha.Text = "Zálohování a " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "konec (F3)"
        Me.ButtonZaloha.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(29, 335)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(57, 20)
        Me.Label2.TabIndex = 5
        Me.Label2.Tag = "NoScale"
        Me.Label2.Text = "Label2"
        '
        'FormExit
        '
        Me.AcceptButton = Me.ButtonAno
        Me.AutoScaleDimensions = New System.Drawing.SizeF(144.0!, 144.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.AutoSize = True
        Me.CancelButton = Me.ButtonNe
        Me.ClientSize = New System.Drawing.Size(814, 386)
        Me.ControlBox = False
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.ButtonZaloha)
        Me.Controls.Add(Me.LabelCalendar)
        Me.Controls.Add(Me.ButtonNe)
        Me.Controls.Add(Me.ButtonAno)
        Me.Controls.Add(Me.Label1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FormExit"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Ukončení programu"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents ButtonAno As System.Windows.Forms.Button
    Friend WithEvents ButtonNe As System.Windows.Forms.Button
    Friend WithEvents LabelCalendar As System.Windows.Forms.Label
    Friend WithEvents ButtonZaloha As Button
    Friend WithEvents Label2 As Label
End Class
