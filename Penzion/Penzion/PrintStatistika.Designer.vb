<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PrintStatistika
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PrintStatistika))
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
        Me.ButtonTisk.Location = New System.Drawing.Point(196, 35)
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
        Me.ButtonVyberTiskarny.Location = New System.Drawing.Point(61, 124)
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
        Me.ButtonNastaveniStranky.Location = New System.Drawing.Point(196, 124)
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
        Me.ButtonNahledDokumentu.Location = New System.Drawing.Point(331, 124)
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
        Me.ButtonKonec.Location = New System.Drawing.Point(196, 237)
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
        Me.PrintDocument1.DocumentName = "Statistický výkaz"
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
        'PrintStatistika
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
        Me.Name = "PrintStatistika"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Tisk statistického výkazu CR 2-04"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ButtonTisk As System.Windows.Forms.Button
    Friend WithEvents ButtonVyberTiskarny As System.Windows.Forms.Button
    Friend WithEvents ButtonNastaveniStranky As System.Windows.Forms.Button
    Friend WithEvents ButtonNahledDokumentu As System.Windows.Forms.Button
    Friend WithEvents ButtonKonec As System.Windows.Forms.Button
    Friend WithEvents PrintDialog1 As System.Windows.Forms.PrintDialog
    Friend WithEvents PrintDocument1 As System.Drawing.Printing.PrintDocument
    Friend WithEvents PrintPreviewDialog1 As System.Windows.Forms.PrintPreviewDialog
    Friend WithEvents PageSetupDialog1 As System.Windows.Forms.PageSetupDialog
End Class
