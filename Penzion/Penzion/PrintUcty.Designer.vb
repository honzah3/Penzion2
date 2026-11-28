<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PrintUcty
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PrintUcty))
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.ButtonPrintDialog1 = New System.Windows.Forms.Button()
        Me.ButtonPageSetupDialog1 = New System.Windows.Forms.Button()
        Me.ButtonPrintPreviewDialog1 = New System.Windows.Forms.Button()
        Me.ButtonTisk = New System.Windows.Forms.Button()
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.PageSetupDialog1 = New System.Windows.Forms.PageSetupDialog()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.PrintDialog1 = New System.Windows.Forms.PrintDialog()
        Me.PrintDocument2 = New System.Drawing.Printing.PrintDocument()
        Me.ButtonTiskPodrobne = New System.Windows.Forms.Button()
        Me.PageSetupDialog2 = New System.Windows.Forms.PageSetupDialog()
        Me.PrintDialog2 = New System.Windows.Forms.PrintDialog()
        Me.PrintPreviewDialog2 = New System.Windows.Forms.PrintPreviewDialog()
        Me.ButtonPrintDialog2 = New System.Windows.Forms.Button()
        Me.ButtonPageSetupDialog2 = New System.Windows.Forms.Button()
        Me.ButtonPrintPreviewDialog2 = New System.Windows.Forms.Button()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.SuspendLayout()
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(228, 335)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(115, 60)
        Me.ButtonKonec.TabIndex = 0
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'ButtonPrintDialog1
        '
        Me.ButtonPrintDialog1.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonPrintDialog1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPrintDialog1.Location = New System.Drawing.Point(121, 101)
        Me.ButtonPrintDialog1.Name = "ButtonPrintDialog1"
        Me.ButtonPrintDialog1.Size = New System.Drawing.Size(115, 60)
        Me.ButtonPrintDialog1.TabIndex = 1
        Me.ButtonPrintDialog1.Text = "Výběr tiskárny (F4)"
        Me.ButtonPrintDialog1.UseVisualStyleBackColor = False
        '
        'ButtonPageSetupDialog1
        '
        Me.ButtonPageSetupDialog1.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonPageSetupDialog1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPageSetupDialog1.Location = New System.Drawing.Point(121, 166)
        Me.ButtonPageSetupDialog1.Name = "ButtonPageSetupDialog1"
        Me.ButtonPageSetupDialog1.Size = New System.Drawing.Size(115, 60)
        Me.ButtonPageSetupDialog1.TabIndex = 2
        Me.ButtonPageSetupDialog1.Text = "Nastavení stránky (F5)"
        Me.ButtonPageSetupDialog1.UseVisualStyleBackColor = False
        '
        'ButtonPrintPreviewDialog1
        '
        Me.ButtonPrintPreviewDialog1.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonPrintPreviewDialog1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPrintPreviewDialog1.Location = New System.Drawing.Point(121, 233)
        Me.ButtonPrintPreviewDialog1.Name = "ButtonPrintPreviewDialog1"
        Me.ButtonPrintPreviewDialog1.Size = New System.Drawing.Size(115, 60)
        Me.ButtonPrintPreviewDialog1.TabIndex = 3
        Me.ButtonPrintPreviewDialog1.Text = "Náhled dokumentu (F6)"
        Me.ButtonPrintPreviewDialog1.UseVisualStyleBackColor = False
        '
        'ButtonTisk
        '
        Me.ButtonTisk.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonTisk.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonTisk.Location = New System.Drawing.Point(121, 25)
        Me.ButtonTisk.Name = "ButtonTisk"
        Me.ButtonTisk.Size = New System.Drawing.Size(115, 60)
        Me.ButtonTisk.TabIndex = 4
        Me.ButtonTisk.Text = "Tisk účtu(F10)"
        Me.ButtonTisk.UseVisualStyleBackColor = False
        '
        'PrintDocument1
        '
        Me.PrintDocument1.DocumentName = "Tisk účtu"
        Me.PrintDocument1.OriginAtMargins = True
        '
        'PageSetupDialog1
        '
        Me.PageSetupDialog1.Document = Me.PrintDocument1
        Me.PageSetupDialog1.EnableMetric = True
        Me.PageSetupDialog1.ShowNetwork = False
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
        'PrintDialog1
        '
        Me.PrintDialog1.AllowCurrentPage = True
        Me.PrintDialog1.AllowSelection = True
        Me.PrintDialog1.AllowSomePages = True
        Me.PrintDialog1.Document = Me.PrintDocument1
        '
        'PrintDocument2
        '
        Me.PrintDocument2.DocumentName = "Podrobný rozpis účtu"
        Me.PrintDocument2.OriginAtMargins = True
        '
        'ButtonTiskPodrobne
        '
        Me.ButtonTiskPodrobne.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonTiskPodrobne.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonTiskPodrobne.Location = New System.Drawing.Point(351, 25)
        Me.ButtonTiskPodrobne.Name = "ButtonTiskPodrobne"
        Me.ButtonTiskPodrobne.Size = New System.Drawing.Size(115, 60)
        Me.ButtonTiskPodrobne.TabIndex = 5
        Me.ButtonTiskPodrobne.Text = "Tisk účtu podrobně (F11)"
        Me.ButtonTiskPodrobne.UseVisualStyleBackColor = False
        '
        'PageSetupDialog2
        '
        Me.PageSetupDialog2.Document = Me.PrintDocument2
        Me.PageSetupDialog2.EnableMetric = True
        Me.PageSetupDialog2.ShowNetwork = False
        '
        'PrintDialog2
        '
        Me.PrintDialog2.AllowCurrentPage = True
        Me.PrintDialog2.AllowSelection = True
        Me.PrintDialog2.AllowSomePages = True
        Me.PrintDialog2.Document = Me.PrintDocument2
        '
        'PrintPreviewDialog2
        '
        Me.PrintPreviewDialog2.AutoScrollMargin = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog2.AutoScrollMinSize = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.PrintPreviewDialog2.ClientSize = New System.Drawing.Size(400, 300)
        Me.PrintPreviewDialog2.Document = Me.PrintDocument2
        Me.PrintPreviewDialog2.Enabled = True
        Me.PrintPreviewDialog2.Icon = CType(resources.GetObject("PrintPreviewDialog2.Icon"), System.Drawing.Icon)
        Me.PrintPreviewDialog2.Name = "PrintPreviewDialog2"
        Me.PrintPreviewDialog2.Visible = False
        '
        'ButtonPrintDialog2
        '
        Me.ButtonPrintDialog2.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonPrintDialog2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPrintDialog2.Location = New System.Drawing.Point(351, 101)
        Me.ButtonPrintDialog2.Name = "ButtonPrintDialog2"
        Me.ButtonPrintDialog2.Size = New System.Drawing.Size(115, 60)
        Me.ButtonPrintDialog2.TabIndex = 6
        Me.ButtonPrintDialog2.Text = "Výběr tiskárny (F7)"
        Me.ButtonPrintDialog2.UseVisualStyleBackColor = False
        '
        'ButtonPageSetupDialog2
        '
        Me.ButtonPageSetupDialog2.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonPageSetupDialog2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPageSetupDialog2.Location = New System.Drawing.Point(351, 166)
        Me.ButtonPageSetupDialog2.Name = "ButtonPageSetupDialog2"
        Me.ButtonPageSetupDialog2.Size = New System.Drawing.Size(115, 60)
        Me.ButtonPageSetupDialog2.TabIndex = 7
        Me.ButtonPageSetupDialog2.Text = "Nastavení stránky (F8)"
        Me.ButtonPageSetupDialog2.UseVisualStyleBackColor = False
        '
        'ButtonPrintPreviewDialog2
        '
        Me.ButtonPrintPreviewDialog2.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonPrintPreviewDialog2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPrintPreviewDialog2.Location = New System.Drawing.Point(351, 233)
        Me.ButtonPrintPreviewDialog2.Name = "ButtonPrintPreviewDialog2"
        Me.ButtonPrintPreviewDialog2.Size = New System.Drawing.Size(115, 60)
        Me.ButtonPrintPreviewDialog2.TabIndex = 8
        Me.ButtonPrintPreviewDialog2.Text = "Náhled dokumentu (F9)"
        Me.ButtonPrintPreviewDialog2.UseVisualStyleBackColor = False
        '
        'PrintUcty
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(583, 416)
        Me.Controls.Add(Me.ButtonPrintPreviewDialog2)
        Me.Controls.Add(Me.ButtonPageSetupDialog2)
        Me.Controls.Add(Me.ButtonPrintDialog2)
        Me.Controls.Add(Me.ButtonTiskPodrobne)
        Me.Controls.Add(Me.ButtonTisk)
        Me.Controls.Add(Me.ButtonPrintPreviewDialog1)
        Me.Controls.Add(Me.ButtonPageSetupDialog1)
        Me.Controls.Add(Me.ButtonPrintDialog1)
        Me.Controls.Add(Me.ButtonKonec)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Name = "PrintUcty"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Tisk"
        Me.ToolTip1.SetToolTip(Me, "Alt+Q  - otevření pomocného formuláře pro tisk účtu")
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ButtonKonec As System.Windows.Forms.Button
    Friend WithEvents ButtonPrintDialog1 As System.Windows.Forms.Button
    Friend WithEvents ButtonPageSetupDialog1 As System.Windows.Forms.Button
    Friend WithEvents ButtonPrintPreviewDialog1 As System.Windows.Forms.Button
    Friend WithEvents ButtonTisk As System.Windows.Forms.Button
    Friend WithEvents PageSetupDialog1 As System.Windows.Forms.PageSetupDialog
    Friend WithEvents PrintPreviewDialog1 As System.Windows.Forms.PrintPreviewDialog
    Friend WithEvents PrintDialog1 As System.Windows.Forms.PrintDialog
    Friend WithEvents PrintDocument2 As System.Drawing.Printing.PrintDocument
    Friend WithEvents ButtonTiskPodrobne As System.Windows.Forms.Button
    Friend WithEvents PageSetupDialog2 As System.Windows.Forms.PageSetupDialog
    Friend WithEvents PrintDialog2 As System.Windows.Forms.PrintDialog
    Friend WithEvents PrintPreviewDialog2 As System.Windows.Forms.PrintPreviewDialog
    Friend WithEvents ButtonPrintDialog2 As System.Windows.Forms.Button
    Friend WithEvents ButtonPageSetupDialog2 As System.Windows.Forms.Button
    Friend WithEvents ButtonPrintPreviewDialog2 As System.Windows.Forms.Button
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents ToolTip1 As ToolTip
End Class
