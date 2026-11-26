<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MailVyber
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MailVyber))
        Me.ButtonMail1 = New System.Windows.Forms.Button()
        Me.ButtonMail2 = New System.Windows.Forms.Button()
        Me.ButtonMail3 = New System.Windows.Forms.Button()
        Me.ButtonMail4 = New System.Windows.Forms.Button()
        Me.ButtonMail5 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'ButtonMail1
        '
        Me.ButtonMail1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonMail1.Location = New System.Drawing.Point(136, 48)
        Me.ButtonMail1.Name = "ButtonMail1"
        Me.ButtonMail1.Size = New System.Drawing.Size(340, 69)
        Me.ButtonMail1.TabIndex = 0
        Me.ButtonMail1.Text = "Mail 1 - Potvrzení volné ubytovací kapacity"
        Me.ButtonMail1.UseVisualStyleBackColor = True
        '
        'ButtonMail2
        '
        Me.ButtonMail2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonMail2.Location = New System.Drawing.Point(136, 140)
        Me.ButtonMail2.Name = "ButtonMail2"
        Me.ButtonMail2.Size = New System.Drawing.Size(340, 69)
        Me.ButtonMail2.TabIndex = 1
        Me.ButtonMail2.Text = "Mail 2 - Potvrzení rezervace"
        Me.ButtonMail2.UseVisualStyleBackColor = True
        '
        'ButtonMail3
        '
        Me.ButtonMail3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonMail3.Location = New System.Drawing.Point(136, 234)
        Me.ButtonMail3.Name = "ButtonMail3"
        Me.ButtonMail3.Size = New System.Drawing.Size(340, 69)
        Me.ButtonMail3.TabIndex = 2
        Me.ButtonMail3.Text = "Mail 3 - Odmítnutí požadavku"
        Me.ButtonMail3.UseVisualStyleBackColor = True
        '
        'ButtonMail4
        '
        Me.ButtonMail4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonMail4.Location = New System.Drawing.Point(136, 329)
        Me.ButtonMail4.Name = "ButtonMail4"
        Me.ButtonMail4.Size = New System.Drawing.Size(340, 69)
        Me.ButtonMail4.TabIndex = 3
        Me.ButtonMail4.Text = "Mail 4 - Upomínka"
        Me.ButtonMail4.UseVisualStyleBackColor = True
        '
        'ButtonMail5
        '
        Me.ButtonMail5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonMail5.Location = New System.Drawing.Point(136, 429)
        Me.ButtonMail5.Name = "ButtonMail5"
        Me.ButtonMail5.Size = New System.Drawing.Size(340, 69)
        Me.ButtonMail5.TabIndex = 4
        Me.ButtonMail5.Text = "Mail 5 - Storno"
        Me.ButtonMail5.UseVisualStyleBackColor = True
        '
        'MailVyber
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(604, 557)
        Me.Controls.Add(Me.ButtonMail5)
        Me.Controls.Add(Me.ButtonMail4)
        Me.Controls.Add(Me.ButtonMail3)
        Me.Controls.Add(Me.ButtonMail2)
        Me.Controls.Add(Me.ButtonMail1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "MailVyber"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Výběr mailu"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents ButtonMail1 As Button
    Friend WithEvents ButtonMail2 As Button
    Friend WithEvents ButtonMail3 As Button
    Friend WithEvents ButtonMail4 As Button
    Friend WithEvents ButtonMail5 As Button
End Class
