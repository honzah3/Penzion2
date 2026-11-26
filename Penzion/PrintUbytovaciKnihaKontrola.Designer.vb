<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PrintUbytovaciKnihaKontrola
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PrintUbytovaciKnihaKontrola))
        Me.PageSetupDialog1 = New System.Windows.Forms.PageSetupDialog()
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.PrintDialog1 = New System.Windows.Forms.PrintDialog()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.ButtonNastaveniStranky = New System.Windows.Forms.Button()
        Me.ButtonTisk = New System.Windows.Forms.Button()
        Me.ButtonNahledDokumentu = New System.Windows.Forms.Button()
        Me.ButtonVyberTiskarny = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'PageSetupDialog1
        '
        Me.PageSetupDialog1.Document = Me.PrintDocument1
        Me.PageSetupDialog1.EnableMetric = True
        '
        'PrintDocument1
        '
        Me.PrintDocument1.DocumentName = "Kontrola ubytovací knihy"
        '
        'PrintDialog1
        '
        Me.PrintDialog1.AllowCurrentPage = True
        Me.PrintDialog1.AllowSelection = True
        Me.PrintDialog1.AllowSomePages = True
        Me.PrintDialog1.Document = Me.PrintDocument1
        Me.PrintDialog1.UseEXDialog = True
        '
        'PrintPreviewDialog1
        '
        Me.PrintPreviewDialog1.AutoScrollMargin = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.AutoScrollMinSize = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.ClientSize = New System.Drawing.Size(400, 300)
        Me.PrintPreviewDialog1.Document = Me.PrintDocument1
        Me.PrintPreviewDialog1.Enabled = True
        Me.PrintPreviewDialog1.Icon = CType(resources.GetObject("PrintPreviewDialog1.Icon"), System.Drawing.Icon)
        Me.PrintPreviewDialog1.Name = "PrintPreviewDialog1"
        Me.PrintPreviewDialog1.Visible = False
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(195, 236)
        Me.ButtonKonec.Margin = New System.Windows.Forms.Padding(2)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(115, 60)
        Me.ButtonKonec.TabIndex = 0
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'ButtonNastaveniStranky
        '
        Me.ButtonNastaveniStranky.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonNastaveniStranky.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonNastaveniStranky.Location = New System.Drawing.Point(195, 142)
        Me.ButtonNastaveniStranky.Margin = New System.Windows.Forms.Padding(2)
        Me.ButtonNastaveniStranky.Name = "ButtonNastaveniStranky"
        Me.ButtonNastaveniStranky.Size = New System.Drawing.Size(115, 60)
        Me.ButtonNastaveniStranky.TabIndex = 1
        Me.ButtonNastaveniStranky.Text = "Nastavení stránky (F8)"
        Me.ButtonNastaveniStranky.UseVisualStyleBackColor = False
        '
        'ButtonTisk
        '
        Me.ButtonTisk.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonTisk.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonTisk.Location = New System.Drawing.Point(195, 53)
        Me.ButtonTisk.Margin = New System.Windows.Forms.Padding(2)
        Me.ButtonTisk.Name = "ButtonTisk"
        Me.ButtonTisk.Size = New System.Drawing.Size(115, 60)
        Me.ButtonTisk.TabIndex = 2
        Me.ButtonTisk.Text = "Tisk (F11)"
        Me.ButtonTisk.UseVisualStyleBackColor = False
        '
        'ButtonNahledDokumentu
        '
        Me.ButtonNahledDokumentu.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonNahledDokumentu.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonNahledDokumentu.Location = New System.Drawing.Point(361, 142)
        Me.ButtonNahledDokumentu.Margin = New System.Windows.Forms.Padding(2)
        Me.ButtonNahledDokumentu.Name = "ButtonNahledDokumentu"
        Me.ButtonNahledDokumentu.Size = New System.Drawing.Size(115, 60)
        Me.ButtonNahledDokumentu.TabIndex = 3
        Me.ButtonNahledDokumentu.Text = "Náhled dokumentu (F9)"
        Me.ButtonNahledDokumentu.UseVisualStyleBackColor = False
        '
        'ButtonVyberTiskarny
        '
        Me.ButtonVyberTiskarny.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonVyberTiskarny.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonVyberTiskarny.Location = New System.Drawing.Point(29, 142)
        Me.ButtonVyberTiskarny.Margin = New System.Windows.Forms.Padding(2)
        Me.ButtonVyberTiskarny.Name = "ButtonVyberTiskarny"
        Me.ButtonVyberTiskarny.Size = New System.Drawing.Size(115, 60)
        Me.ButtonVyberTiskarny.TabIndex = 4
        Me.ButtonVyberTiskarny.Text = "Výběr tiskárny (F7)"
        Me.ButtonVyberTiskarny.UseVisualStyleBackColor = False
        '
        'PrintUbytovaciKnihaKontrola
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(514, 341)
        Me.Controls.Add(Me.ButtonVyberTiskarny)
        Me.Controls.Add(Me.ButtonNahledDokumentu)
        Me.Controls.Add(Me.ButtonTisk)
        Me.Controls.Add(Me.ButtonNastaveniStranky)
        Me.Controls.Add(Me.ButtonKonec)
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "PrintUbytovaciKnihaKontrola"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Kontrolní sestava pro Ubytovací knihu"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PageSetupDialog1 As PageSetupDialog
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents ButtonKonec As Button
    Friend WithEvents ButtonNastaveniStranky As Button
    Friend WithEvents ButtonTisk As Button
    Friend WithEvents ButtonNahledDokumentu As Button
    Friend WithEvents ButtonVyberTiskarny As Button
End Class
