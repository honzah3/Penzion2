<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PrintKontrolaPokoju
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PrintKontrolaPokoju))
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.ButtonTisk = New System.Windows.Forms.Button()
        Me.ButtonPrintDialog = New System.Windows.Forms.Button()
        Me.ButtonPageSetupDialog = New System.Windows.Forms.Button()
        Me.ButtonPrintPreviewDialog = New System.Windows.Forms.Button()
        Me.PageSetupDialog1 = New System.Windows.Forms.PageSetupDialog()
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.PrintDialog1 = New System.Windows.Forms.PrintDialog()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.SuspendLayout()
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(210, 242)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(115, 60)
        Me.ButtonKonec.TabIndex = 0
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'ButtonTisk
        '
        Me.ButtonTisk.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonTisk.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonTisk.Location = New System.Drawing.Point(210, 43)
        Me.ButtonTisk.Name = "ButtonTisk"
        Me.ButtonTisk.Size = New System.Drawing.Size(115, 60)
        Me.ButtonTisk.TabIndex = 1
        Me.ButtonTisk.Text = "Tisk (F11)"
        Me.ButtonTisk.UseVisualStyleBackColor = False
        '
        'ButtonPrintDialog
        '
        Me.ButtonPrintDialog.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonPrintDialog.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPrintDialog.Location = New System.Drawing.Point(61, 146)
        Me.ButtonPrintDialog.Name = "ButtonPrintDialog"
        Me.ButtonPrintDialog.Size = New System.Drawing.Size(115, 60)
        Me.ButtonPrintDialog.TabIndex = 2
        Me.ButtonPrintDialog.Text = "Výběr tiskárny (F7)"
        Me.ButtonPrintDialog.UseVisualStyleBackColor = False
        '
        'ButtonPageSetupDialog
        '
        Me.ButtonPageSetupDialog.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonPageSetupDialog.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPageSetupDialog.Location = New System.Drawing.Point(210, 146)
        Me.ButtonPageSetupDialog.Name = "ButtonPageSetupDialog"
        Me.ButtonPageSetupDialog.Size = New System.Drawing.Size(115, 60)
        Me.ButtonPageSetupDialog.TabIndex = 3
        Me.ButtonPageSetupDialog.Text = "Nastavení stránky (F8)"
        Me.ButtonPageSetupDialog.UseVisualStyleBackColor = False
        '
        'ButtonPrintPreviewDialog
        '
        Me.ButtonPrintPreviewDialog.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonPrintPreviewDialog.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPrintPreviewDialog.Location = New System.Drawing.Point(356, 146)
        Me.ButtonPrintPreviewDialog.Name = "ButtonPrintPreviewDialog"
        Me.ButtonPrintPreviewDialog.Size = New System.Drawing.Size(115, 60)
        Me.ButtonPrintPreviewDialog.TabIndex = 4
        Me.ButtonPrintPreviewDialog.Text = "Náhled dokumentu (F9)"
        Me.ButtonPrintPreviewDialog.UseVisualStyleBackColor = False
        '
        'PageSetupDialog1
        '
        Me.PageSetupDialog1.Document = Me.PrintDocument1
        Me.PageSetupDialog1.EnableMetric = True
        Me.PageSetupDialog1.ShowNetwork = False
        '
        'PrintDocument1
        '
        Me.PrintDocument1.DocumentName = "Kontrola obsazení pokojů"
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
        'PrintKontrolaPokoju
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(510, 337)
        Me.Controls.Add(Me.ButtonPrintPreviewDialog)
        Me.Controls.Add(Me.ButtonPageSetupDialog)
        Me.Controls.Add(Me.ButtonPrintDialog)
        Me.Controls.Add(Me.ButtonTisk)
        Me.Controls.Add(Me.ButtonKonec)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Name = "PrintKontrolaPokoju"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Tisk kontroly obsazení pokojů"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ButtonKonec As System.Windows.Forms.Button
    Friend WithEvents ButtonTisk As System.Windows.Forms.Button
    Friend WithEvents ButtonPrintDialog As System.Windows.Forms.Button
    Friend WithEvents ButtonPageSetupDialog As System.Windows.Forms.Button
    Friend WithEvents ButtonPrintPreviewDialog As System.Windows.Forms.Button
    Friend WithEvents PageSetupDialog1 As System.Windows.Forms.PageSetupDialog
    Friend WithEvents PrintDialog1 As System.Windows.Forms.PrintDialog
    Friend WithEvents PrintDocument1 As System.Drawing.Printing.PrintDocument
    Friend WithEvents PrintPreviewDialog1 As System.Windows.Forms.PrintPreviewDialog
End Class
