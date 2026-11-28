<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class PrintPodrobnyPrehledObjednavek
    Inherits System.Windows.Forms.Form

    'Formulář přepisuje metodu Dispose, aby vyčistil seznam součástí.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PrintPodrobnyPrehledObjednavek))
        Me.ButtonTisk = New System.Windows.Forms.Button()
        Me.ButtonVyberTiskarny = New System.Windows.Forms.Button()
        Me.ButtonNastaveniStranky = New System.Windows.Forms.Button()
        Me.ButtonNahledDokumentu = New System.Windows.Forms.Button()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.PrintDialog1 = New System.Windows.Forms.PrintDialog()
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.PageSetupDialog1 = New System.Windows.Forms.PageSetupDialog()
        Me.SuspendLayout()
        '
        'ButtonTisk
        '
        Me.ButtonTisk.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonTisk.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonTisk.Location = New System.Drawing.Point(203, 46)
        Me.ButtonTisk.Name = "ButtonTisk"
        Me.ButtonTisk.Size = New System.Drawing.Size(115, 60)
        Me.ButtonTisk.TabIndex = 0
        Me.ButtonTisk.Text = "Tisk (F11)"
        Me.ButtonTisk.UseVisualStyleBackColor = False
        '
        'ButtonVyberTiskarny
        '
        Me.ButtonVyberTiskarny.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonVyberTiskarny.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonVyberTiskarny.Location = New System.Drawing.Point(68, 135)
        Me.ButtonVyberTiskarny.Name = "ButtonVyberTiskarny"
        Me.ButtonVyberTiskarny.Size = New System.Drawing.Size(115, 60)
        Me.ButtonVyberTiskarny.TabIndex = 1
        Me.ButtonVyberTiskarny.Text = "Výběr tiskárny (F7)"
        Me.ButtonVyberTiskarny.UseVisualStyleBackColor = False
        '
        'ButtonNastaveniStranky
        '
        Me.ButtonNastaveniStranky.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonNastaveniStranky.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonNastaveniStranky.Location = New System.Drawing.Point(203, 135)
        Me.ButtonNastaveniStranky.Name = "ButtonNastaveniStranky"
        Me.ButtonNastaveniStranky.Size = New System.Drawing.Size(115, 60)
        Me.ButtonNastaveniStranky.TabIndex = 2
        Me.ButtonNastaveniStranky.Text = "Nastavení stránky (F8)"
        Me.ButtonNastaveniStranky.UseVisualStyleBackColor = False
        '
        'ButtonNahledDokumentu
        '
        Me.ButtonNahledDokumentu.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonNahledDokumentu.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonNahledDokumentu.Location = New System.Drawing.Point(338, 135)
        Me.ButtonNahledDokumentu.Name = "ButtonNahledDokumentu"
        Me.ButtonNahledDokumentu.Size = New System.Drawing.Size(115, 60)
        Me.ButtonNahledDokumentu.TabIndex = 3
        Me.ButtonNahledDokumentu.Text = "Náhled dokumentu (F9)"
        Me.ButtonNahledDokumentu.UseVisualStyleBackColor = False
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(203, 242)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(115, 60)
        Me.ButtonKonec.TabIndex = 4
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'PrintDialog1
        '
        Me.PrintDialog1.AllowCurrentPage = True
        Me.PrintDialog1.AllowSelection = True
        Me.PrintDialog1.AllowSomePages = True
        Me.PrintDialog1.Document = Me.PrintDocument1
        Me.PrintDialog1.UseEXDialog = True
        '
        'PrintDocument1
        '
        Me.PrintDocument1.DocumentName = "Ubytovací kniha"
        Me.PrintDocument1.OriginAtMargins = True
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
        'PageSetupDialog1
        '
        Me.PageSetupDialog1.Document = Me.PrintDocument1
        Me.PageSetupDialog1.EnableMetric = True
        Me.PageSetupDialog1.ShowNetwork = False
        '
        'PrintPodrobnyPrehledObjednavek
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(510, 337)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(Me.ButtonNahledDokumentu)
        Me.Controls.Add(Me.ButtonNastaveniStranky)
        Me.Controls.Add(Me.ButtonVyberTiskarny)
        Me.Controls.Add(Me.ButtonTisk)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Name = "PrintPodrobnyPrehledObjednavek"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Přehled objednávek"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents ButtonTisk As Button
    Friend WithEvents ButtonVyberTiskarny As Button
    Friend WithEvents ButtonNastaveniStranky As Button
    Friend WithEvents ButtonNahledDokumentu As Button
    Friend WithEvents ButtonKonec As Button
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents PageSetupDialog1 As PageSetupDialog
End Class
