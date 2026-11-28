<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DatumStatistikaZdroju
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DatumStatistikaZdroju))
        Me.ButtonZdroje = New System.Windows.Forms.Button()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.LabelInfo = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DateTimePickerDo = New System.Windows.Forms.DateTimePicker()
        Me.DateTimePickerOd = New System.Windows.Forms.DateTimePicker()
        Me.SuspendLayout()
        '
        'ButtonZdroje
        '
        Me.ButtonZdroje.BackColor = System.Drawing.SystemColors.ControlLight
        Me.ButtonZdroje.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonZdroje.Location = New System.Drawing.Point(225, 242)
        Me.ButtonZdroje.Name = "ButtonZdroje"
        Me.ButtonZdroje.Size = New System.Drawing.Size(200, 100)
        Me.ButtonZdroje.TabIndex = 0
        Me.ButtonZdroje.Text = "Zdroje objednávek"
        Me.ButtonZdroje.UseVisualStyleBackColor = False
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(514, 242)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(200, 100)
        Me.ButtonKonec.TabIndex = 1
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'LabelInfo
        '
        Me.LabelInfo.AutoSize = True
        Me.LabelInfo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelInfo.Location = New System.Drawing.Point(57, 65)
        Me.LabelInfo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LabelInfo.Name = "LabelInfo"
        Me.LabelInfo.Size = New System.Drawing.Size(649, 25)
        Me.LabelInfo.TabIndex = 11
        Me.LabelInfo.Tag = "NoScale"
        Me.LabelInfo.Text = "Určete datum Od - Do pro zpracování statistiky zdrojů objednávek:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label2.Location = New System.Drawing.Point(509, 135)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(105, 25)
        Me.Label2.TabIndex = 10
        Me.Label2.Text = "Datum Do:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label1.Location = New System.Drawing.Point(58, 135)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(107, 25)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "Datum Od:"
        '
        'DateTimePickerDo
        '
        Me.DateTimePickerDo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DateTimePickerDo.Location = New System.Drawing.Point(623, 129)
        Me.DateTimePickerDo.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.DateTimePickerDo.MaxDate = New Date(2040, 12, 31, 0, 0, 0, 0)
        Me.DateTimePickerDo.MinDate = New Date(2012, 1, 1, 0, 0, 0, 0)
        Me.DateTimePickerDo.Name = "DateTimePickerDo"
        Me.DateTimePickerDo.Size = New System.Drawing.Size(258, 30)
        Me.DateTimePickerDo.TabIndex = 8
        '
        'DateTimePickerOd
        '
        Me.DateTimePickerOd.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DateTimePickerOd.Location = New System.Drawing.Point(172, 129)
        Me.DateTimePickerOd.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.DateTimePickerOd.MaxDate = New Date(2040, 12, 31, 0, 0, 0, 0)
        Me.DateTimePickerOd.MinDate = New Date(2012, 1, 1, 0, 0, 0, 0)
        Me.DateTimePickerOd.Name = "DateTimePickerOd"
        Me.DateTimePickerOd.Size = New System.Drawing.Size(258, 30)
        Me.DateTimePickerOd.TabIndex = 7
        '
        'DatumStatistikaZdroju
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(945, 391)
        Me.Controls.Add(Me.LabelInfo)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.DateTimePickerDo)
        Me.Controls.Add(Me.DateTimePickerOd)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(Me.ButtonZdroje)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "DatumStatistikaZdroju"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Výběr období pro Statistiku zdrojů objednávek"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ButtonZdroje As Button
    Friend WithEvents ButtonKonec As Button
    Friend WithEvents LabelInfo As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents DateTimePickerDo As DateTimePicker
    Friend WithEvents DateTimePickerOd As DateTimePicker
End Class
