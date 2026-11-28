<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Statistika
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Statistika))
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.LabelCtvrtleti = New System.Windows.Forms.Label()
        Me.ComboBoxRok = New System.Windows.Forms.ComboBox()
        Me.ComboBoxCtvrtleti = New System.Windows.Forms.ComboBox()
        Me.ButtonVypocet = New System.Windows.Forms.Button()
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.GroupBoxBudova = New System.Windows.Forms.GroupBox()
        Me.RadioButtonBudova3 = New System.Windows.Forms.RadioButton()
        Me.RadioButtonBudova1a2 = New System.Windows.Forms.RadioButton()
        Me.ButtonStatistickyVykazVyber = New System.Windows.Forms.Button()
        Me.ComboBoxMesic = New System.Windows.Forms.ComboBox()
        Me.Labelmesic = New System.Windows.Forms.Label()
        Me.GroupBoxBudova.SuspendLayout()
        Me.SuspendLayout()
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(225, 341)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(115, 60)
        Me.ButtonKonec.TabIndex = 0
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label1.Location = New System.Drawing.Point(156, 81)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(35, 16)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Rok:"
        '
        'LabelCtvrtleti
        '
        Me.LabelCtvrtleti.AutoSize = True
        Me.LabelCtvrtleti.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelCtvrtleti.Location = New System.Drawing.Point(137, 108)
        Me.LabelCtvrtleti.Name = "LabelCtvrtleti"
        Me.LabelCtvrtleti.Size = New System.Drawing.Size(53, 16)
        Me.LabelCtvrtleti.TabIndex = 6
        Me.LabelCtvrtleti.Text = "Čtvrtletí:"
        '
        'ComboBoxRok
        '
        Me.ComboBoxRok.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ComboBoxRok.FormattingEnabled = True
        Me.ComboBoxRok.Items.AddRange(New Object() {"2011", "2012", "2013", "2014", "2015", "2016", "2017", "2018", "2019", "2020", "2021", "2022", "2023", "2024", "2025", "2026", "2027", "2028", "2029", "2030", "2031", "2032", "2033", "2034", "2035", "2036", "2037", "2038", "2039", "2040"})
        Me.ComboBoxRok.Location = New System.Drawing.Point(196, 78)
        Me.ComboBoxRok.Name = "ComboBoxRok"
        Me.ComboBoxRok.Size = New System.Drawing.Size(64, 24)
        Me.ComboBoxRok.TabIndex = 8
        '
        'ComboBoxCtvrtleti
        '
        Me.ComboBoxCtvrtleti.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ComboBoxCtvrtleti.FormattingEnabled = True
        Me.ComboBoxCtvrtleti.Items.AddRange(New Object() {"1", "2", "3", "4"})
        Me.ComboBoxCtvrtleti.Location = New System.Drawing.Point(196, 105)
        Me.ComboBoxCtvrtleti.Name = "ComboBoxCtvrtleti"
        Me.ComboBoxCtvrtleti.Size = New System.Drawing.Size(64, 24)
        Me.ComboBoxCtvrtleti.TabIndex = 9
        '
        'ButtonVypocet
        '
        Me.ButtonVypocet.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonVypocet.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonVypocet.Location = New System.Drawing.Point(349, 211)
        Me.ButtonVypocet.Name = "ButtonVypocet"
        Me.ButtonVypocet.Size = New System.Drawing.Size(115, 60)
        Me.ButtonVypocet.TabIndex = 11
        Me.ButtonVypocet.Text = "&Výpočet statistiky"
        Me.ButtonVypocet.UseVisualStyleBackColor = False
        '
        'ProgressBar1
        '
        Me.ProgressBar1.Location = New System.Drawing.Point(96, 302)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(367, 16)
        Me.ProgressBar1.TabIndex = 13
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label5.Location = New System.Drawing.Point(47, 31)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(329, 16)
        Me.Label5.TabIndex = 16
        Me.Label5.Text = "Zadání podmínek pro zpracování statistického výkazu:"
        '
        'GroupBoxBudova
        '
        Me.GroupBoxBudova.Controls.Add(Me.RadioButtonBudova3)
        Me.GroupBoxBudova.Controls.Add(Me.RadioButtonBudova1a2)
        Me.GroupBoxBudova.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.GroupBoxBudova.Location = New System.Drawing.Point(303, 61)
        Me.GroupBoxBudova.Margin = New System.Windows.Forms.Padding(2)
        Me.GroupBoxBudova.Name = "GroupBoxBudova"
        Me.GroupBoxBudova.Padding = New System.Windows.Forms.Padding(2)
        Me.GroupBoxBudova.Size = New System.Drawing.Size(161, 92)
        Me.GroupBoxBudova.TabIndex = 18
        Me.GroupBoxBudova.TabStop = False
        Me.GroupBoxBudova.Text = "Budova"
        '
        'RadioButtonBudova3
        '
        Me.RadioButtonBudova3.AutoSize = True
        Me.RadioButtonBudova3.Checked = True
        Me.RadioButtonBudova3.Location = New System.Drawing.Point(37, 52)
        Me.RadioButtonBudova3.Margin = New System.Windows.Forms.Padding(2)
        Me.RadioButtonBudova3.Name = "RadioButtonBudova3"
        Me.RadioButtonBudova3.Size = New System.Drawing.Size(81, 20)
        Me.RadioButtonBudova3.TabIndex = 3
        Me.RadioButtonBudova3.TabStop = True
        Me.RadioButtonBudova3.Text = "budova 3"
        Me.RadioButtonBudova3.UseVisualStyleBackColor = True
        '
        'RadioButtonBudova1a2
        '
        Me.RadioButtonBudova1a2.AutoSize = True
        Me.RadioButtonBudova1a2.Location = New System.Drawing.Point(37, 32)
        Me.RadioButtonBudova1a2.Margin = New System.Windows.Forms.Padding(2)
        Me.RadioButtonBudova1a2.Name = "RadioButtonBudova1a2"
        Me.RadioButtonBudova1a2.Size = New System.Drawing.Size(95, 20)
        Me.RadioButtonBudova1a2.TabIndex = 2
        Me.RadioButtonBudova1a2.Text = "budova 1+2"
        Me.RadioButtonBudova1a2.UseVisualStyleBackColor = True
        '
        'ButtonStatistickyVykazVyber
        '
        Me.ButtonStatistickyVykazVyber.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonStatistickyVykazVyber.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonStatistickyVykazVyber.Location = New System.Drawing.Point(96, 211)
        Me.ButtonStatistickyVykazVyber.Margin = New System.Windows.Forms.Padding(2)
        Me.ButtonStatistickyVykazVyber.Name = "ButtonStatistickyVykazVyber"
        Me.ButtonStatistickyVykazVyber.Size = New System.Drawing.Size(115, 60)
        Me.ButtonStatistickyVykazVyber.TabIndex = 19
        Me.ButtonStatistickyVykazVyber.Text = "Výběr pro Statistický výkaz"
        Me.ButtonStatistickyVykazVyber.UseVisualStyleBackColor = False
        '
        'ComboBoxMesic
        '
        Me.ComboBoxMesic.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ComboBoxMesic.FormattingEnabled = True
        Me.ComboBoxMesic.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12"})
        Me.ComboBoxMesic.Location = New System.Drawing.Point(196, 134)
        Me.ComboBoxMesic.Name = "ComboBoxMesic"
        Me.ComboBoxMesic.Size = New System.Drawing.Size(64, 24)
        Me.ComboBoxMesic.TabIndex = 21
        '
        'Labelmesic
        '
        Me.Labelmesic.AutoSize = True
        Me.Labelmesic.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Labelmesic.Location = New System.Drawing.Point(145, 137)
        Me.Labelmesic.Name = "Labelmesic"
        Me.Labelmesic.Size = New System.Drawing.Size(46, 16)
        Me.Labelmesic.TabIndex = 20
        Me.Labelmesic.Text = "Měsíc:"
        '
        'Statistika
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(556, 422)
        Me.Controls.Add(Me.ComboBoxMesic)
        Me.Controls.Add(Me.Labelmesic)
        Me.Controls.Add(Me.ButtonStatistickyVykazVyber)
        Me.Controls.Add(Me.GroupBoxBudova)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.ProgressBar1)
        Me.Controls.Add(Me.ButtonVypocet)
        Me.Controls.Add(Me.ComboBoxCtvrtleti)
        Me.Controls.Add(Me.ComboBoxRok)
        Me.Controls.Add(Me.LabelCtvrtleti)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ButtonKonec)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Statistika"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Statistický výkaz"
        Me.GroupBoxBudova.ResumeLayout(False)
        Me.GroupBoxBudova.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ButtonKonec As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents LabelCtvrtleti As System.Windows.Forms.Label
    Friend WithEvents ComboBoxRok As System.Windows.Forms.ComboBox
    Friend WithEvents ComboBoxCtvrtleti As System.Windows.Forms.ComboBox
    Friend WithEvents ButtonVypocet As System.Windows.Forms.Button
    Friend WithEvents ProgressBar1 As System.Windows.Forms.ProgressBar
    Friend WithEvents Label5 As Label
    Friend WithEvents GroupBoxBudova As GroupBox
    Friend WithEvents RadioButtonBudova3 As RadioButton
    Friend WithEvents RadioButtonBudova1a2 As RadioButton
    Friend WithEvents ButtonStatistickyVykazVyber As Button
    Friend WithEvents ComboBoxMesic As ComboBox
    Friend WithEvents Labelmesic As Label
End Class
