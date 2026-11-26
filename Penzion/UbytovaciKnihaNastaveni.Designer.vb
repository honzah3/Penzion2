<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UbytovaciKnihaNastaveni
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UbytovaciKnihaNastaveni))
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DateTimePickerDo = New System.Windows.Forms.DateTimePicker()
        Me.DateTimePickerOd = New System.Windows.Forms.DateTimePicker()
        Me.LabelInfo = New System.Windows.Forms.Label()
        Me.ButtonSeznamHostu = New System.Windows.Forms.Button()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.ButtonUbytovaciKniha = New System.Windows.Forms.Button()
        Me.CheckedListBoxProvozovna = New System.Windows.Forms.CheckedListBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.CheckedListBoxVyber = New System.Windows.Forms.CheckedListBox()
        Me.ButtonVyberObjednavek = New System.Windows.Forms.Button()
        Me.ButtonKontrolaBudova = New System.Windows.Forms.Button()
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.ButtonTiskPO = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label2.Location = New System.Drawing.Point(483, 97)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(105, 25)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "Datum Do:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label1.Location = New System.Drawing.Point(126, 97)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(107, 25)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "Datum Od:"
        '
        'DateTimePickerDo
        '
        Me.DateTimePickerDo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DateTimePickerDo.Location = New System.Drawing.Point(597, 89)
        Me.DateTimePickerDo.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.DateTimePickerDo.MaxDate = New Date(2040, 12, 31, 0, 0, 0, 0)
        Me.DateTimePickerDo.MinDate = New Date(2012, 1, 1, 0, 0, 0, 0)
        Me.DateTimePickerDo.Name = "DateTimePickerDo"
        Me.DateTimePickerDo.Size = New System.Drawing.Size(204, 30)
        Me.DateTimePickerDo.TabIndex = 6
        '
        'DateTimePickerOd
        '
        Me.DateTimePickerOd.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DateTimePickerOd.Location = New System.Drawing.Point(248, 89)
        Me.DateTimePickerOd.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.DateTimePickerOd.MaxDate = New Date(2040, 12, 31, 0, 0, 0, 0)
        Me.DateTimePickerOd.MinDate = New Date(2012, 1, 1, 0, 0, 0, 0)
        Me.DateTimePickerOd.Name = "DateTimePickerOd"
        Me.DateTimePickerOd.Size = New System.Drawing.Size(204, 30)
        Me.DateTimePickerOd.TabIndex = 5
        '
        'LabelInfo
        '
        Me.LabelInfo.AutoSize = True
        Me.LabelInfo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelInfo.Location = New System.Drawing.Point(62, 35)
        Me.LabelInfo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LabelInfo.Name = "LabelInfo"
        Me.LabelInfo.Size = New System.Drawing.Size(411, 25)
        Me.LabelInfo.TabIndex = 9
        Me.LabelInfo.Tag = "NoScale"
        Me.LabelInfo.Text = "Nastavení parametrů pro ubytovací knihu:"
        '
        'ButtonSeznamHostu
        '
        Me.ButtonSeznamHostu.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonSeznamHostu.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ButtonSeznamHostu.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonSeznamHostu.Location = New System.Drawing.Point(57, 248)
        Me.ButtonSeznamHostu.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonSeznamHostu.Name = "ButtonSeznamHostu"
        Me.ButtonSeznamHostu.Size = New System.Drawing.Size(180, 92)
        Me.ButtonSeznamHostu.TabIndex = 10
        Me.ButtonSeznamHostu.Text = "Seznam hostů v Ubytovací knize"
        Me.ButtonSeznamHostu.UseVisualStyleBackColor = False
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(393, 566)
        Me.ButtonKonec.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(180, 92)
        Me.ButtonKonec.TabIndex = 11
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'ButtonUbytovaciKniha
        '
        Me.ButtonUbytovaciKniha.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonUbytovaciKniha.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonUbytovaciKniha.ForeColor = System.Drawing.Color.Maroon
        Me.ButtonUbytovaciKniha.Location = New System.Drawing.Point(282, 313)
        Me.ButtonUbytovaciKniha.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonUbytovaciKniha.Name = "ButtonUbytovaciKniha"
        Me.ButtonUbytovaciKniha.Size = New System.Drawing.Size(398, 145)
        Me.ButtonUbytovaciKniha.TabIndex = 14
        Me.ButtonUbytovaciKniha.Tag = "NoScale"
        Me.ButtonUbytovaciKniha.Text = "Ubytovací kniha"
        Me.ButtonUbytovaciKniha.UseVisualStyleBackColor = False
        '
        'CheckedListBoxProvozovna
        '
        Me.CheckedListBoxProvozovna.CheckOnClick = True
        Me.CheckedListBoxProvozovna.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CheckedListBoxProvozovna.FormattingEnabled = True
        Me.CheckedListBoxProvozovna.Items.AddRange(New Object() {"Penzion a restaurace 35-36", "Penzion 37"})
        Me.CheckedListBoxProvozovna.Location = New System.Drawing.Point(282, 165)
        Me.CheckedListBoxProvozovna.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.CheckedListBoxProvozovna.Name = "CheckedListBoxProvozovna"
        Me.CheckedListBoxProvozovna.Size = New System.Drawing.Size(398, 85)
        Me.CheckedListBoxProvozovna.TabIndex = 15
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label3.Location = New System.Drawing.Point(138, 165)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(122, 25)
        Me.Label3.TabIndex = 16
        Me.Label3.Text = "Provozovna:"
        '
        'CheckedListBoxVyber
        '
        Me.CheckedListBoxVyber.CheckOnClick = True
        Me.CheckedListBoxVyber.FormattingEnabled = True
        Me.CheckedListBoxVyber.Items.AddRange(New Object() {"Výběr", "Vše"})
        Me.CheckedListBoxVyber.Location = New System.Drawing.Point(138, 575)
        Me.CheckedListBoxVyber.Name = "CheckedListBoxVyber"
        Me.CheckedListBoxVyber.Size = New System.Drawing.Size(132, 50)
        Me.CheckedListBoxVyber.TabIndex = 18
        Me.CheckedListBoxVyber.Visible = False
        '
        'ButtonVyberObjednavek
        '
        Me.ButtonVyberObjednavek.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonVyberObjednavek.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonVyberObjednavek.Location = New System.Drawing.Point(57, 366)
        Me.ButtonVyberObjednavek.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonVyberObjednavek.Name = "ButtonVyberObjednavek"
        Me.ButtonVyberObjednavek.Size = New System.Drawing.Size(180, 92)
        Me.ButtonVyberObjednavek.TabIndex = 20
        Me.ButtonVyberObjednavek.Text = "Výběr záznamů pro Ubytovací knihu"
        Me.ButtonVyberObjednavek.UseVisualStyleBackColor = False
        Me.ButtonVyberObjednavek.Visible = False
        '
        'ButtonKontrolaBudova
        '
        Me.ButtonKontrolaBudova.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonKontrolaBudova.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ButtonKontrolaBudova.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKontrolaBudova.Location = New System.Drawing.Point(722, 366)
        Me.ButtonKontrolaBudova.Name = "ButtonKontrolaBudova"
        Me.ButtonKontrolaBudova.Size = New System.Drawing.Size(180, 92)
        Me.ButtonKontrolaBudova.TabIndex = 21
        Me.ButtonKontrolaBudova.Text = "Kontrola Ubytovací knihy"
        Me.ButtonKontrolaBudova.UseVisualStyleBackColor = False
        Me.ButtonKontrolaBudova.Visible = False
        '
        'ProgressBar1
        '
        Me.ProgressBar1.Location = New System.Drawing.Point(138, 525)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(645, 23)
        Me.ProgressBar1.TabIndex = 22
        Me.ProgressBar1.Visible = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label4.Location = New System.Drawing.Point(134, 489)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(227, 25)
        Me.Label4.TabIndex = 23
        Me.Label4.Text = "Kontrola Ubytovací knihy"
        Me.Label4.Visible = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label5.Location = New System.Drawing.Point(670, 489)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(71, 25)
        Me.Label5.TabIndex = 24
        Me.Label5.Text = "Label5"
        Me.Label5.Visible = False
        '
        'ButtonTiskPO
        '
        Me.ButtonTiskPO.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonTiskPO.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ButtonTiskPO.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonTiskPO.Location = New System.Drawing.Point(722, 248)
        Me.ButtonTiskPO.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonTiskPO.Name = "ButtonTiskPO"
        Me.ButtonTiskPO.Size = New System.Drawing.Size(180, 92)
        Me.ButtonTiskPO.TabIndex = 25
        Me.ButtonTiskPO.Text = "Tisk přehledu objednávek (F9)"
        Me.ButtonTiskPO.UseVisualStyleBackColor = False
        '
        'UbytovaciKnihaNastaveni
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(954, 694)
        Me.Controls.Add(Me.ButtonTiskPO)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.ProgressBar1)
        Me.Controls.Add(Me.ButtonKontrolaBudova)
        Me.Controls.Add(Me.ButtonVyberObjednavek)
        Me.Controls.Add(Me.CheckedListBoxVyber)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.CheckedListBoxProvozovna)
        Me.Controls.Add(Me.ButtonUbytovaciKniha)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(Me.ButtonSeznamHostu)
        Me.Controls.Add(Me.LabelInfo)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.DateTimePickerDo)
        Me.Controls.Add(Me.DateTimePickerOd)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "UbytovaciKnihaNastaveni"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Ubytovací kniha"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents DateTimePickerDo As DateTimePicker
    Friend WithEvents DateTimePickerOd As DateTimePicker
    Friend WithEvents LabelInfo As Label
    Friend WithEvents ButtonSeznamHostu As Button
    Friend WithEvents ButtonKonec As Button
    Friend WithEvents ButtonUbytovaciKniha As Button
    Friend WithEvents CheckedListBoxProvozovna As CheckedListBox
    Friend WithEvents Label3 As Label
    Friend WithEvents CheckedListBoxVyber As CheckedListBox
    Friend WithEvents ButtonVyberObjednavek As Button
    Friend WithEvents ButtonKontrolaBudova As Button
    Friend WithEvents ProgressBar1 As Windows.Forms.ProgressBar
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents ButtonTiskPO As Button
End Class
