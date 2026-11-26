<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class KontrolniSestavy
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(KontrolniSestavy))
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.ButtonRekapitulaceObjednavek = New System.Windows.Forms.Button()
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar()
        Me.LabelPorovnani = New System.Windows.Forms.Label()
        Me.ButtonZdrojeObjednavek = New System.Windows.Forms.Button()
        Me.LabelRok = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(264, 271)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(182, 92)
        Me.ButtonKonec.TabIndex = 0
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'ButtonRekapitulaceObjednavek
        '
        Me.ButtonRekapitulaceObjednavek.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonRekapitulaceObjednavek.Location = New System.Drawing.Point(105, 55)
        Me.ButtonRekapitulaceObjednavek.Name = "ButtonRekapitulaceObjednavek"
        Me.ButtonRekapitulaceObjednavek.Size = New System.Drawing.Size(200, 100)
        Me.ButtonRekapitulaceObjednavek.TabIndex = 1
        Me.ButtonRekapitulaceObjednavek.Text = "&Celkový přehled objednávek (Alt+C)"
        Me.ButtonRekapitulaceObjednavek.UseVisualStyleBackColor = True
        '
        'ProgressBar1
        '
        Me.ProgressBar1.Location = New System.Drawing.Point(105, 211)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(486, 23)
        Me.ProgressBar1.TabIndex = 3
        Me.ProgressBar1.Visible = False
        '
        'LabelPorovnani
        '
        Me.LabelPorovnani.AutoSize = True
        Me.LabelPorovnani.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelPorovnani.Location = New System.Drawing.Point(81, 174)
        Me.LabelPorovnani.Name = "LabelPorovnani"
        Me.LabelPorovnani.Size = New System.Drawing.Size(255, 25)
        Me.LabelPorovnani.TabIndex = 4
        Me.LabelPorovnani.Text = "Porovnání tabulek UK a Zak"
        Me.LabelPorovnani.Visible = False
        '
        'ButtonZdrojeObjednavek
        '
        Me.ButtonZdrojeObjednavek.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonZdrojeObjednavek.Location = New System.Drawing.Point(402, 55)
        Me.ButtonZdrojeObjednavek.Name = "ButtonZdrojeObjednavek"
        Me.ButtonZdrojeObjednavek.Size = New System.Drawing.Size(200, 100)
        Me.ButtonZdrojeObjednavek.TabIndex = 5
        Me.ButtonZdrojeObjednavek.Text = "&Statistika zdrojů objednávek (Alt+S)"
        Me.ButtonZdrojeObjednavek.UseVisualStyleBackColor = True
        '
        'LabelRok
        '
        Me.LabelRok.AutoSize = True
        Me.LabelRok.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelRok.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.LabelRok.Location = New System.Drawing.Point(544, 174)
        Me.LabelRok.Name = "LabelRok"
        Me.LabelRok.Size = New System.Drawing.Size(71, 25)
        Me.LabelRok.TabIndex = 6
        Me.LabelRok.Text = "Label1"
        Me.LabelRok.Visible = False
        '
        'KontrolniSestavy
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(710, 394)
        Me.Controls.Add(Me.LabelRok)
        Me.Controls.Add(Me.ButtonZdrojeObjednavek)
        Me.Controls.Add(Me.LabelPorovnani)
        Me.Controls.Add(Me.ProgressBar1)
        Me.Controls.Add(Me.ButtonRekapitulaceObjednavek)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "KontrolniSestavy"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Kontrolní sestavy"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ButtonKonec As Button
    Friend WithEvents ButtonRekapitulaceObjednavek As Button
    Friend WithEvents ProgressBar1 As Windows.Forms.ProgressBar
    Friend WithEvents LabelPorovnani As Label
    Friend WithEvents ButtonZdrojeObjednavek As Button
    Friend WithEvents LabelRok As Label
End Class
