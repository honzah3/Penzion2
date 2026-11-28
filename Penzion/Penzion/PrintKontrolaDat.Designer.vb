<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PrintKontrolaDat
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PrintKontrolaDat))
        Me.ButtonTisk = New System.Windows.Forms.Button()
        Me.ButtonPrintDialog = New System.Windows.Forms.Button()
        Me.ButtonPageSetupDialog = New System.Windows.Forms.Button()
        Me.ButtonPrintPreviewDialog = New System.Windows.Forms.Button()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.PageSetupDialog1 = New System.Windows.Forms.PageSetupDialog()
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.PrintDialog1 = New System.Windows.Forms.PrintDialog()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.SuspendLayout()
        '
        'ButtonTisk
        '
        Me.ButtonTisk.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonTisk.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonTisk.Location = New System.Drawing.Point(202, 32)
        Me.ButtonTisk.Name = "ButtonTisk"
        Me.ButtonTisk.Size = New System.Drawing.Size(115, 60)
        Me.ButtonTisk.TabIndex = 0
        Me.ButtonTisk.Text = "Tisk (F11)"
        Me.ButtonTisk.UseVisualStyleBackColor = False
        '
        'ButtonPrintDialog
        '
        Me.ButtonPrintDialog.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonPrintDialog.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPrintDialog.Location = New System.Drawing.Point(67, 135)
        Me.ButtonPrintDialog.Name = "ButtonPrintDialog"
        Me.ButtonPrintDialog.Size = New System.Drawing.Size(115, 60)
        Me.ButtonPrintDialog.TabIndex = 1
        Me.ButtonPrintDialog.Text = "Výběr tiskárny (F7)"
        Me.ButtonPrintDialog.UseVisualStyleBackColor = False
        '
        'ButtonPageSetupDialog
        '
        Me.ButtonPageSetupDialog.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonPageSetupDialog.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPageSetupDialog.Location = New System.Drawing.Point(202, 135)
        Me.ButtonPageSetupDialog.Name = "ButtonPageSetupDialog"
        Me.ButtonPageSetupDialog.Size = New System.Drawing.Size(115, 60)
        Me.ButtonPageSetupDialog.TabIndex = 2
        Me.ButtonPageSetupDialog.Text = "Nastavení stránky (F8)"
        Me.ButtonPageSetupDialog.UseVisualStyleBackColor = False
        '
        'ButtonPrintPreviewDialog
        '
        Me.ButtonPrintPreviewDialog.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonPrintPreviewDialog.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPrintPreviewDialog.Location = New System.Drawing.Point(337, 135)
        Me.ButtonPrintPreviewDialog.Name = "ButtonPrintPreviewDialog"
        Me.ButtonPrintPreviewDialog.Size = New System.Drawing.Size(115, 60)
        Me.ButtonPrintPreviewDialog.TabIndex = 3
        Me.ButtonPrintPreviewDialog.Text = "Náhled dokumentu (F9)"
        Me.ButtonPrintPreviewDialog.UseVisualStyleBackColor = False
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(202, 250)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(115, 60)
        Me.ButtonKonec.TabIndex = 4
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'PageSetupDialog1
        '
        Me.PageSetupDialog1.Document = Me.PrintDocument1
        Me.PageSetupDialog1.EnableMetric = True
        Me.PageSetupDialog1.ShowNetwork = False
        '
        'PrintDocument1
        '
        Me.PrintDocument1.DocumentName = "Výsledek konrtoly dat"
        Me.PrintDocument1.OriginAtMargins = True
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
        'PrintKontrolaDat
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(510, 337)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(Me.ButtonPrintPreviewDialog)
        Me.Controls.Add(Me.ButtonPageSetupDialog)
        Me.Controls.Add(Me.ButtonPrintDialog)
        Me.Controls.Add(Me.ButtonTisk)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Name = "PrintKontrolaDat"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Tisk výsledků kontroly dat"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents ButtonTisk As Button
    Friend WithEvents ButtonPrintDialog As Button
    Friend WithEvents ButtonPageSetupDialog As Button
    Friend WithEvents ButtonPrintPreviewDialog As Button
    Friend WithEvents ButtonKonec As Button
    Friend WithEvents PageSetupDialog1 As PageSetupDialog
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
End Class
