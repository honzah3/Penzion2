<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FiltrDatumVyberObjednavek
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FiltrDatumVyberObjednavek))
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.DateTimePickerOd = New System.Windows.Forms.DateTimePicker()
        Me.DateTimePickerDo = New System.Windows.Forms.DateTimePicker()
        Me.LabelOd = New System.Windows.Forms.Label()
        Me.LabelDo = New System.Windows.Forms.Label()
        Me.LabelInfo = New System.Windows.Forms.Label()
        Me.CheckBoxUbyt = New System.Windows.Forms.CheckBox()
        Me.CheckBoxRest = New System.Windows.Forms.CheckBox()
        Me.ButtonDnes = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.CheckBoxBudova1 = New System.Windows.Forms.CheckBox()
        Me.CheckBoxBudova2 = New System.Windows.Forms.CheckBox()
        Me.CheckBoxBudova3 = New System.Windows.Forms.CheckBox()
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar()
        Me.SuspendLayout()
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(244, 264)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(115, 60)
        Me.ButtonKonec.TabIndex = 0
        Me.ButtonKonec.Text = "Výběr (F2)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'DateTimePickerOd
        '
        Me.DateTimePickerOd.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DateTimePickerOd.Location = New System.Drawing.Point(107, 77)
        Me.DateTimePickerOd.MaxDate = New Date(2040, 12, 31, 0, 0, 0, 0)
        Me.DateTimePickerOd.MinDate = New Date(2012, 1, 1, 0, 0, 0, 0)
        Me.DateTimePickerOd.Name = "DateTimePickerOd"
        Me.DateTimePickerOd.Size = New System.Drawing.Size(137, 23)
        Me.DateTimePickerOd.TabIndex = 1
        '
        'DateTimePickerDo
        '
        Me.DateTimePickerDo.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DateTimePickerDo.Location = New System.Drawing.Point(327, 77)
        Me.DateTimePickerDo.MaxDate = New Date(2040, 12, 31, 0, 0, 0, 0)
        Me.DateTimePickerDo.MinDate = New Date(2012, 1, 1, 0, 0, 0, 0)
        Me.DateTimePickerDo.Name = "DateTimePickerDo"
        Me.DateTimePickerDo.Size = New System.Drawing.Size(137, 23)
        Me.DateTimePickerDo.TabIndex = 2
        '
        'LabelOd
        '
        Me.LabelOd.AutoSize = True
        Me.LabelOd.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelOd.Location = New System.Drawing.Point(31, 80)
        Me.LabelOd.Name = "LabelOd"
        Me.LabelOd.Size = New System.Drawing.Size(76, 17)
        Me.LabelOd.TabIndex = 3
        Me.LabelOd.Text = "Datum Od:"
        '
        'LabelDo
        '
        Me.LabelDo.AutoSize = True
        Me.LabelDo.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelDo.Location = New System.Drawing.Point(252, 80)
        Me.LabelDo.Name = "LabelDo"
        Me.LabelDo.Size = New System.Drawing.Size(75, 17)
        Me.LabelDo.TabIndex = 4
        Me.LabelDo.Text = "Datum Do:"
        '
        'LabelInfo
        '
        Me.LabelInfo.AutoSize = True
        Me.LabelInfo.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelInfo.Location = New System.Drawing.Point(30, 38)
        Me.LabelInfo.Name = "LabelInfo"
        Me.LabelInfo.Size = New System.Drawing.Size(139, 17)
        Me.LabelInfo.TabIndex = 5
        Me.LabelInfo.Tag = "NoScale"
        Me.LabelInfo.Text = "Výběr podle datumů:"
        '
        'CheckBoxUbyt
        '
        Me.CheckBoxUbyt.AutoSize = True
        Me.CheckBoxUbyt.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CheckBoxUbyt.Location = New System.Drawing.Point(144, 161)
        Me.CheckBoxUbyt.Name = "CheckBoxUbyt"
        Me.CheckBoxUbyt.Size = New System.Drawing.Size(90, 21)
        Me.CheckBoxUbyt.TabIndex = 6
        Me.CheckBoxUbyt.Text = "Ubytování"
        Me.CheckBoxUbyt.UseVisualStyleBackColor = True
        '
        'CheckBoxRest
        '
        Me.CheckBoxRest.AutoSize = True
        Me.CheckBoxRest.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CheckBoxRest.Location = New System.Drawing.Point(144, 185)
        Me.CheckBoxRest.Name = "CheckBoxRest"
        Me.CheckBoxRest.Size = New System.Drawing.Size(100, 21)
        Me.CheckBoxRest.TabIndex = 7
        Me.CheckBoxRest.Text = "Restaurace"
        Me.CheckBoxRest.UseVisualStyleBackColor = True
        '
        'ButtonDnes
        '
        Me.ButtonDnes.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonDnes.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonDnes.Location = New System.Drawing.Point(485, 71)
        Me.ButtonDnes.Name = "ButtonDnes"
        Me.ButtonDnes.Size = New System.Drawing.Size(75, 31)
        Me.ButtonDnes.TabIndex = 8
        Me.ButtonDnes.Text = "Dnes"
        Me.ButtonDnes.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label1.Location = New System.Drawing.Point(29, 136)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(133, 17)
        Me.Label1.TabIndex = 9
        Me.Label1.Tag = "NoScale"
        Me.Label1.Text = "Výběr podle služeb:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label2.Location = New System.Drawing.Point(280, 136)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(131, 17)
        Me.Label2.TabIndex = 10
        Me.Label2.Tag = "NoScale"
        Me.Label2.Text = "Výběr podle budov:"
        '
        'CheckBoxBudova1
        '
        Me.CheckBoxBudova1.AutoSize = True
        Me.CheckBoxBudova1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CheckBoxBudova1.Location = New System.Drawing.Point(389, 161)
        Me.CheckBoxBudova1.Name = "CheckBoxBudova1"
        Me.CheckBoxBudova1.Size = New System.Drawing.Size(86, 21)
        Me.CheckBoxBudova1.TabIndex = 11
        Me.CheckBoxBudova1.Text = "budova 1"
        Me.CheckBoxBudova1.UseVisualStyleBackColor = True
        '
        'CheckBoxBudova2
        '
        Me.CheckBoxBudova2.AutoSize = True
        Me.CheckBoxBudova2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CheckBoxBudova2.Location = New System.Drawing.Point(389, 183)
        Me.CheckBoxBudova2.Name = "CheckBoxBudova2"
        Me.CheckBoxBudova2.Size = New System.Drawing.Size(86, 21)
        Me.CheckBoxBudova2.TabIndex = 12
        Me.CheckBoxBudova2.Text = "budova 2"
        Me.CheckBoxBudova2.UseVisualStyleBackColor = True
        '
        'CheckBoxBudova3
        '
        Me.CheckBoxBudova3.AutoSize = True
        Me.CheckBoxBudova3.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CheckBoxBudova3.Location = New System.Drawing.Point(389, 205)
        Me.CheckBoxBudova3.Name = "CheckBoxBudova3"
        Me.CheckBoxBudova3.Size = New System.Drawing.Size(86, 21)
        Me.CheckBoxBudova3.TabIndex = 13
        Me.CheckBoxBudova3.Text = "budova 3"
        Me.CheckBoxBudova3.UseVisualStyleBackColor = True
        '
        'ProgressBar1
        '
        Me.ProgressBar1.Location = New System.Drawing.Point(140, 232)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(321, 23)
        Me.ProgressBar1.TabIndex = 14
        Me.ProgressBar1.Visible = False
        '
        'FiltrDatumVyberObjednavek
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(599, 353)
        Me.Controls.Add(Me.ProgressBar1)
        Me.Controls.Add(Me.CheckBoxBudova3)
        Me.Controls.Add(Me.CheckBoxBudova2)
        Me.Controls.Add(Me.CheckBoxBudova1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ButtonDnes)
        Me.Controls.Add(Me.CheckBoxRest)
        Me.Controls.Add(Me.CheckBoxUbyt)
        Me.Controls.Add(Me.LabelInfo)
        Me.Controls.Add(Me.LabelDo)
        Me.Controls.Add(Me.LabelOd)
        Me.Controls.Add(Me.DateTimePickerDo)
        Me.Controls.Add(Me.DateTimePickerOd)
        Me.Controls.Add(Me.ButtonKonec)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FiltrDatumVyberObjednavek"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Výběr dle datumu a služeb"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ButtonKonec As System.Windows.Forms.Button
    Friend WithEvents DateTimePickerOd As System.Windows.Forms.DateTimePicker
    Friend WithEvents DateTimePickerDo As System.Windows.Forms.DateTimePicker
    Friend WithEvents LabelOd As System.Windows.Forms.Label
    Friend WithEvents LabelDo As System.Windows.Forms.Label
    Friend WithEvents LabelInfo As System.Windows.Forms.Label
    Friend WithEvents CheckBoxUbyt As CheckBox
    Friend WithEvents CheckBoxRest As CheckBox
    Friend WithEvents ButtonDnes As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents CheckBoxBudova1 As CheckBox
    Friend WithEvents CheckBoxBudova2 As CheckBox
    Friend WithEvents CheckBoxBudova3 As CheckBox
    Friend WithEvents ProgressBar1 As Windows.Forms.ProgressBar
End Class
