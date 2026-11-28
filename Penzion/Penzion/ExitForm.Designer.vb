<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ExitForm
    Inherits System.Windows.Forms.Form

    'Formulář přepisuje metodu Dispose, aby vyčistil seznam součástí.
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

    'Vyžadováno Návrhářem Windows Form
    Private components As System.ComponentModel.IContainer

    'POZNÁMKA: Následující procedura je vyžadována Návrhářem Windows Form
    'Může být upraveno pomocí Návrháře Windows Form.  
    'Neupravovat pomocí editoru kódu
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.ButtonZaloha = New System.Windows.Forms.Button()
        Me.LabelCalendar = New System.Windows.Forms.Label()
        Me.ButtonNe = New System.Windows.Forms.Button()
        Me.ButtonAno = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'ButtonZaloha
        '
        Me.ButtonZaloha.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.ButtonZaloha.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonZaloha.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonZaloha.Location = New System.Drawing.Point(375, 119)
        Me.ButtonZaloha.Name = "ButtonZaloha"
        Me.ButtonZaloha.Size = New System.Drawing.Size(130, 70)
        Me.ButtonZaloha.TabIndex = 9
        Me.ButtonZaloha.Text = "Zálohování a " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "konec (F3)"
        Me.ButtonZaloha.UseVisualStyleBackColor = False
        '
        'LabelCalendar
        '
        Me.LabelCalendar.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LabelCalendar.AutoSize = True
        Me.LabelCalendar.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelCalendar.Location = New System.Drawing.Point(182, 79)
        Me.LabelCalendar.Name = "LabelCalendar"
        Me.LabelCalendar.Size = New System.Drawing.Size(186, 16)
        Me.LabelCalendar.TabIndex = 8
        Me.LabelCalendar.Text = "(s exportem dat do kalendáře)"
        '
        'ButtonNe
        '
        Me.ButtonNe.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.ButtonNe.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonNe.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonNe.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonNe.Location = New System.Drawing.Point(205, 119)
        Me.ButtonNe.Name = "ButtonNe"
        Me.ButtonNe.Size = New System.Drawing.Size(130, 70)
        Me.ButtonNe.TabIndex = 7
        Me.ButtonNe.Text = "Ne"
        Me.ButtonNe.UseVisualStyleBackColor = False
        '
        'ButtonAno
        '
        Me.ButtonAno.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.ButtonAno.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonAno.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonAno.Location = New System.Drawing.Point(35, 119)
        Me.ButtonAno.Name = "ButtonAno"
        Me.ButtonAno.Size = New System.Drawing.Size(130, 70)
        Me.ButtonAno.TabIndex = 6
        Me.ButtonAno.Text = "Ano"
        Me.ButtonAno.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Maroon
        Me.Label1.Location = New System.Drawing.Point(102, 40)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(354, 20)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Opravdu chceš ukončit práci s programem?"
        '
        'ExitForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(544, 230)
        Me.ControlBox = False
        Me.Controls.Add(Me.ButtonZaloha)
        Me.Controls.Add(Me.LabelCalendar)
        Me.Controls.Add(Me.ButtonNe)
        Me.Controls.Add(Me.ButtonAno)
        Me.Controls.Add(Me.Label1)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "ExitForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Ukončení programu"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ButtonZaloha As Button
    Friend WithEvents LabelCalendar As Label
    Friend WithEvents ButtonNe As Button
    Friend WithEvents ButtonAno As Button
    Friend WithEvents Label1 As Label
End Class
