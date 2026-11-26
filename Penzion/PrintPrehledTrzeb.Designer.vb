<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PrintPrehledTrzeb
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PrintPrehledTrzeb))
        Me.ButtonPrint = New System.Windows.Forms.Button()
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
        'ButtonPrint
        '
        Me.ButtonPrint.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonPrint.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPrint.Location = New System.Drawing.Point(204, 42)
        Me.ButtonPrint.Name = "ButtonPrint"
        Me.ButtonPrint.Size = New System.Drawing.Size(115, 60)
        Me.ButtonPrint.TabIndex = 0
        Me.ButtonPrint.Text = "&Tisk (F11)"
        Me.ButtonPrint.UseVisualStyleBackColor = False
        '
        'ButtonPrintDialog
        '
        Me.ButtonPrintDialog.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonPrintDialog.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPrintDialog.Location = New System.Drawing.Point(53, 129)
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
        Me.ButtonPageSetupDialog.Location = New System.Drawing.Point(204, 129)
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
        Me.ButtonPrintPreviewDialog.Location = New System.Drawing.Point(352, 129)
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
        Me.ButtonKonec.Location = New System.Drawing.Point(204, 237)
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
        Me.PrintDocument1.DocumentName = "Přehled tržeb"
        Me.PrintDocument1.OriginAtMargins = True
        '
        'PrintDialog1
        '
        Me.PrintDialog1.AllowCurrentPage = True
        Me.PrintDialog1.AllowSelection = True
        Me.PrintDialog1.AllowSomePages = True
        Me.PrintDialog1.Document = Me.PrintDocument1
        '
        'PrintPreviewDialog1
        '
        Me.PrintPreviewDialog1.AutoScrollMargin = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.AutoScrollMinSize = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.PrintPreviewDialog1.ClientSize = New System.Drawing.Size(400, 300)
        Me.PrintPreviewDialog1.Document = Me.PrintDocument1
        Me.PrintPreviewDialog1.Enabled = True
        Me.PrintPreviewDialog1.Icon = CType(resources.GetObject("PrintPreviewDialog1.Icon"), System.Drawing.Icon)
        Me.PrintPreviewDialog1.Name = "PrintPreviewDialog1"
        Me.PrintPreviewDialog1.Visible = False
        '
        'PrintPrehledTrzeb
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(510, 337)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(Me.ButtonPrintPreviewDialog)
        Me.Controls.Add(Me.ButtonPageSetupDialog)
        Me.Controls.Add(Me.ButtonPrintDialog)
        Me.Controls.Add(Me.ButtonPrint)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Name = "PrintPrehledTrzeb"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Přehled tržeb"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ButtonPrint As System.Windows.Forms.Button
    Friend WithEvents ButtonPrintDialog As System.Windows.Forms.Button
    Friend WithEvents ButtonPageSetupDialog As System.Windows.Forms.Button
    Friend WithEvents ButtonPrintPreviewDialog As System.Windows.Forms.Button
    Friend WithEvents ButtonKonec As System.Windows.Forms.Button
    Friend WithEvents PageSetupDialog1 As System.Windows.Forms.PageSetupDialog
    Friend WithEvents PrintDialog1 As System.Windows.Forms.PrintDialog
    Friend WithEvents PrintDocument1 As System.Drawing.Printing.PrintDocument
    Friend WithEvents PrintPreviewDialog1 As System.Windows.Forms.PrintPreviewDialog
End Class
