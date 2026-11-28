<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Trzby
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Trzby))
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.ButtonPrepocet = New System.Windows.Forms.Button()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.TextBoxTrzby1 = New System.Windows.Forms.TextBox()
        Me.TextBoxTrzby2 = New System.Windows.Forms.TextBox()
        Me.TextBoxTrzby3 = New System.Windows.Forms.TextBox()
        Me.TextBoxTrzbyCelkem = New System.Windows.Forms.TextBox()
        Me.TextBoxTrzbyKontrolniSoucet = New System.Windows.Forms.TextBox()
        Me.ButtonBudova1 = New System.Windows.Forms.Button()
        Me.ButtonBudova2 = New System.Windows.Forms.Button()
        Me.ButtonBudova3 = New System.Windows.Forms.Button()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.DateTimePickerOd = New System.Windows.Forms.DateTimePicker()
        Me.DateTimePickerDo = New System.Windows.Forms.DateTimePicker()
        Me.ProgressBarTrzby = New System.Windows.Forms.ProgressBar()
        Me.LabelPrepocetTrzeb = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(408, 386)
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
        Me.Label1.Location = New System.Drawing.Point(113, 58)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(62, 16)
        Me.Label1.TabIndex = 3
        Me.Label1.Tag = "NoScale"
        Me.Label1.Text = "Interval:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label2.Location = New System.Drawing.Point(193, 58)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(23, 16)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "od"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label3.Location = New System.Drawing.Point(385, 59)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(23, 16)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "do"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label4.Location = New System.Drawing.Point(143, 116)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(64, 16)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "Budova 1"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label5.Location = New System.Drawing.Point(143, 155)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(64, 16)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Budova 2"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label6.Location = New System.Drawing.Point(143, 195)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(64, 16)
        Me.Label6.TabIndex = 11
        Me.Label6.Text = "Budova 3"
        '
        'ButtonPrepocet
        '
        Me.ButtonPrepocet.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonPrepocet.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPrepocet.Location = New System.Drawing.Point(244, 386)
        Me.ButtonPrepocet.Name = "ButtonPrepocet"
        Me.ButtonPrepocet.Size = New System.Drawing.Size(115, 60)
        Me.ButtonPrepocet.TabIndex = 12
        Me.ButtonPrepocet.Text = "Přepočet"
        Me.ButtonPrepocet.UseVisualStyleBackColor = False
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label7.Location = New System.Drawing.Point(103, 275)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(104, 16)
        Me.Label7.TabIndex = 14
        Me.Label7.Text = "Kontrolní součet:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label8.Location = New System.Drawing.Point(151, 249)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(56, 16)
        Me.Label8.TabIndex = 15
        Me.Label8.Text = "Celkem:"
        '
        'TextBoxTrzby1
        '
        Me.TextBoxTrzby1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.TextBoxTrzby1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxTrzby1.Location = New System.Drawing.Point(213, 113)
        Me.TextBoxTrzby1.Name = "TextBoxTrzby1"
        Me.TextBoxTrzby1.ReadOnly = True
        Me.TextBoxTrzby1.Size = New System.Drawing.Size(100, 22)
        Me.TextBoxTrzby1.TabIndex = 22
        '
        'TextBoxTrzby2
        '
        Me.TextBoxTrzby2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.TextBoxTrzby2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxTrzby2.Location = New System.Drawing.Point(213, 152)
        Me.TextBoxTrzby2.Name = "TextBoxTrzby2"
        Me.TextBoxTrzby2.ReadOnly = True
        Me.TextBoxTrzby2.Size = New System.Drawing.Size(100, 22)
        Me.TextBoxTrzby2.TabIndex = 23
        '
        'TextBoxTrzby3
        '
        Me.TextBoxTrzby3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.TextBoxTrzby3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxTrzby3.Location = New System.Drawing.Point(213, 192)
        Me.TextBoxTrzby3.Name = "TextBoxTrzby3"
        Me.TextBoxTrzby3.ReadOnly = True
        Me.TextBoxTrzby3.Size = New System.Drawing.Size(100, 22)
        Me.TextBoxTrzby3.TabIndex = 24
        '
        'TextBoxTrzbyCelkem
        '
        Me.TextBoxTrzbyCelkem.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxTrzbyCelkem.Location = New System.Drawing.Point(213, 246)
        Me.TextBoxTrzbyCelkem.Name = "TextBoxTrzbyCelkem"
        Me.TextBoxTrzbyCelkem.ReadOnly = True
        Me.TextBoxTrzbyCelkem.Size = New System.Drawing.Size(100, 22)
        Me.TextBoxTrzbyCelkem.TabIndex = 25
        '
        'TextBoxTrzbyKontrolniSoucet
        '
        Me.TextBoxTrzbyKontrolniSoucet.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxTrzbyKontrolniSoucet.Location = New System.Drawing.Point(213, 272)
        Me.TextBoxTrzbyKontrolniSoucet.Name = "TextBoxTrzbyKontrolniSoucet"
        Me.TextBoxTrzbyKontrolniSoucet.ReadOnly = True
        Me.TextBoxTrzbyKontrolniSoucet.Size = New System.Drawing.Size(100, 22)
        Me.TextBoxTrzbyKontrolniSoucet.TabIndex = 26
        '
        'ButtonBudova1
        '
        Me.ButtonBudova1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonBudova1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonBudova1.Location = New System.Drawing.Point(519, 149)
        Me.ButtonBudova1.Name = "ButtonBudova1"
        Me.ButtonBudova1.Size = New System.Drawing.Size(115, 60)
        Me.ButtonBudova1.TabIndex = 27
        Me.ButtonBudova1.Text = "Budova &1"
        Me.ButtonBudova1.UseVisualStyleBackColor = False
        '
        'ButtonBudova2
        '
        Me.ButtonBudova2.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonBudova2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonBudova2.Location = New System.Drawing.Point(519, 215)
        Me.ButtonBudova2.Name = "ButtonBudova2"
        Me.ButtonBudova2.Size = New System.Drawing.Size(115, 60)
        Me.ButtonBudova2.TabIndex = 28
        Me.ButtonBudova2.Text = "Budova &2"
        Me.ButtonBudova2.UseVisualStyleBackColor = False
        '
        'ButtonBudova3
        '
        Me.ButtonBudova3.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonBudova3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonBudova3.Location = New System.Drawing.Point(519, 281)
        Me.ButtonBudova3.Name = "ButtonBudova3"
        Me.ButtonBudova3.Size = New System.Drawing.Size(115, 60)
        Me.ButtonBudova3.TabIndex = 29
        Me.ButtonBudova3.Text = "Budova &3"
        Me.ButtonBudova3.UseVisualStyleBackColor = False
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label9.Location = New System.Drawing.Point(444, 106)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(173, 16)
        Me.Label9.TabIndex = 30
        Me.Label9.Text = "Přehled tržeb dle zákazníků:"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label10.Location = New System.Drawing.Point(456, 122)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(143, 16)
        Me.Label10.TabIndex = 31
        Me.Label10.Text = "(pro kontrolu účetnictví)"
        '
        'DateTimePickerOd
        '
        Me.DateTimePickerOd.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DateTimePickerOd.Location = New System.Drawing.Point(216, 56)
        Me.DateTimePickerOd.MaxDate = New Date(2040, 12, 31, 0, 0, 0, 0)
        Me.DateTimePickerOd.MinDate = New Date(2012, 1, 1, 0, 0, 0, 0)
        Me.DateTimePickerOd.Name = "DateTimePickerOd"
        Me.DateTimePickerOd.Size = New System.Drawing.Size(137, 22)
        Me.DateTimePickerOd.TabIndex = 32
        '
        'DateTimePickerDo
        '
        Me.DateTimePickerDo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DateTimePickerDo.Location = New System.Drawing.Point(408, 56)
        Me.DateTimePickerDo.MaxDate = New Date(2040, 12, 31, 0, 0, 0, 0)
        Me.DateTimePickerDo.MinDate = New Date(2012, 1, 1, 0, 0, 0, 0)
        Me.DateTimePickerDo.Name = "DateTimePickerDo"
        Me.DateTimePickerDo.Size = New System.Drawing.Size(137, 22)
        Me.DateTimePickerDo.TabIndex = 33
        '
        'ProgressBarTrzby
        '
        Me.ProgressBarTrzby.Location = New System.Drawing.Point(216, 347)
        Me.ProgressBarTrzby.Name = "ProgressBarTrzby"
        Me.ProgressBarTrzby.Size = New System.Drawing.Size(332, 23)
        Me.ProgressBarTrzby.TabIndex = 34
        Me.ProgressBarTrzby.Visible = False
        '
        'LabelPrepocetTrzeb
        '
        Me.LabelPrepocetTrzeb.AutoSize = True
        Me.LabelPrepocetTrzeb.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelPrepocetTrzeb.Location = New System.Drawing.Point(216, 328)
        Me.LabelPrepocetTrzeb.Name = "LabelPrepocetTrzeb"
        Me.LabelPrepocetTrzeb.Size = New System.Drawing.Size(103, 16)
        Me.LabelPrepocetTrzeb.TabIndex = 35
        Me.LabelPrepocetTrzeb.Text = "Přepočet tržeb..."
        Me.LabelPrepocetTrzeb.Visible = False
        '
        'Trzby
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(783, 481)
        Me.Controls.Add(Me.LabelPrepocetTrzeb)
        Me.Controls.Add(Me.ProgressBarTrzby)
        Me.Controls.Add(Me.DateTimePickerDo)
        Me.Controls.Add(Me.DateTimePickerOd)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.ButtonBudova3)
        Me.Controls.Add(Me.ButtonBudova2)
        Me.Controls.Add(Me.ButtonBudova1)
        Me.Controls.Add(Me.TextBoxTrzbyKontrolniSoucet)
        Me.Controls.Add(Me.TextBoxTrzbyCelkem)
        Me.Controls.Add(Me.TextBoxTrzby3)
        Me.Controls.Add(Me.TextBoxTrzby2)
        Me.Controls.Add(Me.TextBoxTrzby1)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.ButtonPrepocet)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ButtonKonec)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Trzby"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Tržby"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ButtonKonec As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents ButtonPrepocet As System.Windows.Forms.Button
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents TextBoxTrzby1 As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxTrzby2 As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxTrzby3 As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxTrzbyCelkem As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxTrzbyKontrolniSoucet As System.Windows.Forms.TextBox
    Friend WithEvents ButtonBudova1 As System.Windows.Forms.Button
    Friend WithEvents ButtonBudova2 As System.Windows.Forms.Button
    Friend WithEvents ButtonBudova3 As System.Windows.Forms.Button
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents DateTimePickerOd As DateTimePicker
    Friend WithEvents DateTimePickerDo As DateTimePicker
    Friend WithEvents ProgressBarTrzby As Windows.Forms.ProgressBar
    Friend WithEvents LabelPrepocetTrzeb As Label
End Class
