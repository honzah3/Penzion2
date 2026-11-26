<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FiltrDatumKontrolaObsazeni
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FiltrDatumKontrolaObsazeni))
        Me.DateTimePickerOd = New System.Windows.Forms.DateTimePicker()
        Me.DateTimePickerDo = New System.Windows.Forms.DateTimePicker()
        Me.ButtonKontrola = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ButtonDnes = New System.Windows.Forms.Button()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.LabelInfo = New System.Windows.Forms.Label()
        Me.ButtonUklid = New System.Windows.Forms.Button()
        Me.CheckBoxBudova3 = New System.Windows.Forms.CheckBox()
        Me.CheckBoxBudova2 = New System.Windows.Forms.CheckBox()
        Me.CheckBoxBudova1 = New System.Windows.Forms.CheckBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'DateTimePickerOd
        '
        Me.DateTimePickerOd.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DateTimePickerOd.Location = New System.Drawing.Point(112, 73)
        Me.DateTimePickerOd.MaxDate = New Date(2040, 12, 31, 0, 0, 0, 0)
        Me.DateTimePickerOd.MinDate = New Date(2012, 1, 1, 0, 0, 0, 0)
        Me.DateTimePickerOd.Name = "DateTimePickerOd"
        Me.DateTimePickerOd.Size = New System.Drawing.Size(137, 23)
        Me.DateTimePickerOd.TabIndex = 0
        '
        'DateTimePickerDo
        '
        Me.DateTimePickerDo.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DateTimePickerDo.Location = New System.Drawing.Point(331, 75)
        Me.DateTimePickerDo.MaxDate = New Date(2040, 12, 31, 0, 0, 0, 0)
        Me.DateTimePickerDo.MinDate = New Date(2012, 1, 1, 0, 0, 0, 0)
        Me.DateTimePickerDo.Name = "DateTimePickerDo"
        Me.DateTimePickerDo.Size = New System.Drawing.Size(137, 23)
        Me.DateTimePickerDo.TabIndex = 1
        '
        'ButtonKontrola
        '
        Me.ButtonKontrola.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonKontrola.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKontrola.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKontrola.Location = New System.Drawing.Point(67, 237)
        Me.ButtonKontrola.Name = "ButtonKontrola"
        Me.ButtonKontrola.Size = New System.Drawing.Size(115, 60)
        Me.ButtonKontrola.TabIndex = 2
        Me.ButtonKontrola.Text = "Kontrola obsazení pokojů (F2)"
        Me.ButtonKontrola.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label1.Location = New System.Drawing.Point(34, 80)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(76, 17)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Datum Od:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label2.Location = New System.Drawing.Point(256, 80)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(75, 17)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Datum Do:"
        '
        'ButtonDnes
        '
        Me.ButtonDnes.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonDnes.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonDnes.Location = New System.Drawing.Point(485, 69)
        Me.ButtonDnes.Name = "ButtonDnes"
        Me.ButtonDnes.Size = New System.Drawing.Size(75, 35)
        Me.ButtonDnes.TabIndex = 7
        Me.ButtonDnes.Text = "Dnes"
        Me.ButtonDnes.UseVisualStyleBackColor = False
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(251, 237)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(115, 60)
        Me.ButtonKonec.TabIndex = 8
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'LabelInfo
        '
        Me.LabelInfo.AutoSize = True
        Me.LabelInfo.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelInfo.Location = New System.Drawing.Point(33, 42)
        Me.LabelInfo.Name = "LabelInfo"
        Me.LabelInfo.Size = New System.Drawing.Size(216, 17)
        Me.LabelInfo.TabIndex = 9
        Me.LabelInfo.Tag = "NoScale"
        Me.LabelInfo.Text = "Výběr objednávek podle datumů:"
        '
        'ButtonUklid
        '
        Me.ButtonUklid.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonUklid.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonUklid.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonUklid.Location = New System.Drawing.Point(431, 237)
        Me.ButtonUklid.Name = "ButtonUklid"
        Me.ButtonUklid.Size = New System.Drawing.Size(115, 60)
        Me.ButtonUklid.TabIndex = 10
        Me.ButtonUklid.Text = "Plán úklidu (F3)"
        Me.ButtonUklid.UseVisualStyleBackColor = False
        '
        'CheckBoxBudova3
        '
        Me.CheckBoxBudova3.AutoSize = True
        Me.CheckBoxBudova3.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CheckBoxBudova3.Location = New System.Drawing.Point(271, 175)
        Me.CheckBoxBudova3.Name = "CheckBoxBudova3"
        Me.CheckBoxBudova3.Size = New System.Drawing.Size(86, 21)
        Me.CheckBoxBudova3.TabIndex = 17
        Me.CheckBoxBudova3.Text = "budova 3"
        Me.CheckBoxBudova3.UseVisualStyleBackColor = True
        '
        'CheckBoxBudova2
        '
        Me.CheckBoxBudova2.AutoSize = True
        Me.CheckBoxBudova2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CheckBoxBudova2.Location = New System.Drawing.Point(271, 153)
        Me.CheckBoxBudova2.Name = "CheckBoxBudova2"
        Me.CheckBoxBudova2.Size = New System.Drawing.Size(86, 21)
        Me.CheckBoxBudova2.TabIndex = 16
        Me.CheckBoxBudova2.Text = "budova 2"
        Me.CheckBoxBudova2.UseVisualStyleBackColor = True
        '
        'CheckBoxBudova1
        '
        Me.CheckBoxBudova1.AutoSize = True
        Me.CheckBoxBudova1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CheckBoxBudova1.Location = New System.Drawing.Point(271, 131)
        Me.CheckBoxBudova1.Name = "CheckBoxBudova1"
        Me.CheckBoxBudova1.Size = New System.Drawing.Size(86, 21)
        Me.CheckBoxBudova1.TabIndex = 15
        Me.CheckBoxBudova1.Text = "budova 1"
        Me.CheckBoxBudova1.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label3.Location = New System.Drawing.Point(119, 129)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(131, 17)
        Me.Label3.TabIndex = 14
        Me.Label3.Tag = "NoScale"
        Me.Label3.Text = "Výběr podle budov:"
        '
        'FiltrDatumKontrolaObsazeni
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(599, 339)
        Me.Controls.Add(Me.CheckBoxBudova3)
        Me.Controls.Add(Me.CheckBoxBudova2)
        Me.Controls.Add(Me.CheckBoxBudova1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.ButtonUklid)
        Me.Controls.Add(Me.LabelInfo)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(Me.ButtonDnes)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ButtonKontrola)
        Me.Controls.Add(Me.DateTimePickerDo)
        Me.Controls.Add(Me.DateTimePickerOd)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FiltrDatumKontrolaObsazeni"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Obsazení pokojů a plán úklidu"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DateTimePickerOd As DateTimePicker
    Friend WithEvents DateTimePickerDo As DateTimePicker
    Friend WithEvents ButtonKontrola As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents ButtonDnes As Button
    Friend WithEvents ButtonKonec As Button
    Friend WithEvents LabelInfo As Label
    Friend WithEvents ButtonUklid As Button
    Friend WithEvents CheckBoxBudova3 As CheckBox
    Friend WithEvents CheckBoxBudova2 As CheckBox
    Friend WithEvents CheckBoxBudova1 As CheckBox
    Friend WithEvents Label3 As Label
End Class
