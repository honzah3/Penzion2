<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PrintRekapitulaceObjednavek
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PrintRekapitulaceObjednavek))
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DateTimePickerOd = New System.Windows.Forms.DateTimePicker()
        Me.DateTimePickerDo = New System.Windows.Forms.DateTimePicker()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.ButtonDnes = New System.Windows.Forms.Button()
        Me.PrintDialog1 = New System.Windows.Forms.PrintDialog()
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.PageSetupDialog1 = New System.Windows.Forms.PageSetupDialog()
        Me.ButtonNahledDokumentu = New System.Windows.Forms.Button()
        Me.ButtonNastaveniStranky = New System.Windows.Forms.Button()
        Me.ButtonVyberTiskarny = New System.Windows.Forms.Button()
        Me.ButtonTisk = New System.Windows.Forms.Button()
        Me.CheckedListBoxVyber = New System.Windows.Forms.CheckedListBox()
        Me.SuspendLayout()
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(255, 313)
        Me.ButtonKonec.Margin = New System.Windows.Forms.Padding(2)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(115, 60)
        Me.ButtonKonec.TabIndex = 0
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label1.Location = New System.Drawing.Point(37, 43)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(62, 16)
        Me.Label1.TabIndex = 1
        Me.Label1.Tag = "NoScale"
        Me.Label1.Text = "Interval:"
        '
        'DateTimePickerOd
        '
        Me.DateTimePickerOd.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DateTimePickerOd.Location = New System.Drawing.Point(149, 38)
        Me.DateTimePickerOd.Margin = New System.Windows.Forms.Padding(2)
        Me.DateTimePickerOd.Name = "DateTimePickerOd"
        Me.DateTimePickerOd.Size = New System.Drawing.Size(135, 22)
        Me.DateTimePickerOd.TabIndex = 2
        '
        'DateTimePickerDo
        '
        Me.DateTimePickerDo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DateTimePickerDo.Location = New System.Drawing.Point(324, 38)
        Me.DateTimePickerDo.Margin = New System.Windows.Forms.Padding(2)
        Me.DateTimePickerDo.Name = "DateTimePickerDo"
        Me.DateTimePickerDo.Size = New System.Drawing.Size(135, 22)
        Me.DateTimePickerDo.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label2.Location = New System.Drawing.Point(122, 40)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(23, 16)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "od"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label3.Location = New System.Drawing.Point(297, 40)
        Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(23, 16)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "do"
        '
        'ButtonDnes
        '
        Me.ButtonDnes.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonDnes.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonDnes.Location = New System.Drawing.Point(501, 38)
        Me.ButtonDnes.Margin = New System.Windows.Forms.Padding(2)
        Me.ButtonDnes.Name = "ButtonDnes"
        Me.ButtonDnes.Size = New System.Drawing.Size(73, 32)
        Me.ButtonDnes.TabIndex = 6
        Me.ButtonDnes.Text = "Dnes"
        Me.ButtonDnes.UseVisualStyleBackColor = False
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
        Me.PrintDocument1.DocumentName = "Rekapitulace objednávek"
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
        '
        'ButtonNahledDokumentu
        '
        Me.ButtonNahledDokumentu.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonNahledDokumentu.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonNahledDokumentu.Location = New System.Drawing.Point(433, 230)
        Me.ButtonNahledDokumentu.Margin = New System.Windows.Forms.Padding(2)
        Me.ButtonNahledDokumentu.Name = "ButtonNahledDokumentu"
        Me.ButtonNahledDokumentu.Size = New System.Drawing.Size(115, 60)
        Me.ButtonNahledDokumentu.TabIndex = 7
        Me.ButtonNahledDokumentu.Text = "Náhled dokumentu (F9)"
        Me.ButtonNahledDokumentu.UseVisualStyleBackColor = False
        '
        'ButtonNastaveniStranky
        '
        Me.ButtonNastaveniStranky.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonNastaveniStranky.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonNastaveniStranky.Location = New System.Drawing.Point(255, 230)
        Me.ButtonNastaveniStranky.Margin = New System.Windows.Forms.Padding(2)
        Me.ButtonNastaveniStranky.Name = "ButtonNastaveniStranky"
        Me.ButtonNastaveniStranky.Size = New System.Drawing.Size(115, 60)
        Me.ButtonNastaveniStranky.TabIndex = 8
        Me.ButtonNastaveniStranky.Text = "Nastavení stránky (F8)"
        Me.ButtonNastaveniStranky.UseVisualStyleBackColor = False
        '
        'ButtonVyberTiskarny
        '
        Me.ButtonVyberTiskarny.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonVyberTiskarny.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonVyberTiskarny.Location = New System.Drawing.Point(78, 230)
        Me.ButtonVyberTiskarny.Margin = New System.Windows.Forms.Padding(2)
        Me.ButtonVyberTiskarny.Name = "ButtonVyberTiskarny"
        Me.ButtonVyberTiskarny.Size = New System.Drawing.Size(115, 60)
        Me.ButtonVyberTiskarny.TabIndex = 9
        Me.ButtonVyberTiskarny.Text = "Výběr tiskárny (F7)"
        Me.ButtonVyberTiskarny.UseVisualStyleBackColor = False
        '
        'ButtonTisk
        '
        Me.ButtonTisk.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonTisk.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonTisk.Location = New System.Drawing.Point(255, 146)
        Me.ButtonTisk.Margin = New System.Windows.Forms.Padding(2)
        Me.ButtonTisk.Name = "ButtonTisk"
        Me.ButtonTisk.Size = New System.Drawing.Size(115, 60)
        Me.ButtonTisk.TabIndex = 10
        Me.ButtonTisk.Text = "Tisk (F11)"
        Me.ButtonTisk.UseVisualStyleBackColor = False
        '
        'CheckedListBoxVyber
        '
        Me.CheckedListBoxVyber.CheckOnClick = True
        Me.CheckedListBoxVyber.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CheckedListBoxVyber.FormattingEnabled = True
        Me.CheckedListBoxVyber.Items.AddRange(New Object() {"vše", "pouze ubytování"})
        Me.CheckedListBoxVyber.Location = New System.Drawing.Point(149, 77)
        Me.CheckedListBoxVyber.Margin = New System.Windows.Forms.Padding(2)
        Me.CheckedListBoxVyber.Name = "CheckedListBoxVyber"
        Me.CheckedListBoxVyber.Size = New System.Drawing.Size(140, 38)
        Me.CheckedListBoxVyber.TabIndex = 22
        '
        'PrintRekapitulaceObjednavek
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(628, 415)
        Me.Controls.Add(Me.CheckedListBoxVyber)
        Me.Controls.Add(Me.ButtonTisk)
        Me.Controls.Add(Me.ButtonVyberTiskarny)
        Me.Controls.Add(Me.ButtonNastaveniStranky)
        Me.Controls.Add(Me.ButtonNahledDokumentu)
        Me.Controls.Add(Me.ButtonDnes)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.DateTimePickerDo)
        Me.Controls.Add(Me.DateTimePickerOd)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ButtonKonec)
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "PrintRekapitulaceObjednavek"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ř"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ButtonKonec As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents DateTimePickerOd As DateTimePicker
    Friend WithEvents DateTimePickerDo As DateTimePicker
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents ButtonDnes As Button
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents PageSetupDialog1 As PageSetupDialog
    Friend WithEvents ButtonNahledDokumentu As Button
    Friend WithEvents ButtonNastaveniStranky As Button
    Friend WithEvents ButtonVyberTiskarny As Button
    Friend WithEvents ButtonTisk As Button
    Friend WithEvents CheckedListBoxVyber As CheckedListBox
End Class
