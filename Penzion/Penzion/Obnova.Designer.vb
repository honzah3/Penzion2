<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Obnova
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Obnova))
        Me.TextBoxNazevPosledniZalohy = New System.Windows.Forms.TextBox()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.ButtonObnova = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ButtonVybratSoubor = New System.Windows.Forms.Button()
        Me.RadioButtonVybrat = New System.Windows.Forms.RadioButton()
        Me.RadioButtonPosledni = New System.Windows.Forms.RadioButton()
        Me.GroupBoxButton = New System.Windows.Forms.GroupBox()
        Me.TextBoxCesta = New System.Windows.Forms.TextBox()
        Me.GroupBoxButton.SuspendLayout()
        Me.SuspendLayout()
        '
        'TextBoxNazevPosledniZalohy
        '
        Me.TextBoxNazevPosledniZalohy.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxNazevPosledniZalohy.Location = New System.Drawing.Point(267, 43)
        Me.TextBoxNazevPosledniZalohy.Name = "TextBoxNazevPosledniZalohy"
        Me.TextBoxNazevPosledniZalohy.ReadOnly = True
        Me.TextBoxNazevPosledniZalohy.Size = New System.Drawing.Size(267, 22)
        Me.TextBoxNazevPosledniZalohy.TabIndex = 0
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(378, 210)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(130, 69)
        Me.ButtonKonec.TabIndex = 1
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'ButtonObnova
        '
        Me.ButtonObnova.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonObnova.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonObnova.Location = New System.Drawing.Point(207, 210)
        Me.ButtonObnova.Name = "ButtonObnova"
        Me.ButtonObnova.Size = New System.Drawing.Size(130, 69)
        Me.ButtonObnova.TabIndex = 2
        Me.ButtonObnova.Text = "&Obnova dat"
        Me.ButtonObnova.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label1.Location = New System.Drawing.Point(101, 46)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(146, 16)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Název poslední zálohy:"
        '
        'ButtonVybratSoubor
        '
        Me.ButtonVybratSoubor.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonVybratSoubor.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonVybratSoubor.Location = New System.Drawing.Point(558, 146)
        Me.ButtonVybratSoubor.Name = "ButtonVybratSoubor"
        Me.ButtonVybratSoubor.Size = New System.Drawing.Size(115, 44)
        Me.ButtonVybratSoubor.TabIndex = 4
        Me.ButtonVybratSoubor.Text = "Vybrat soubor..."
        Me.ButtonVybratSoubor.UseVisualStyleBackColor = False
        '
        'RadioButtonVybrat
        '
        Me.RadioButtonVybrat.AutoSize = True
        Me.RadioButtonVybrat.Location = New System.Drawing.Point(18, 42)
        Me.RadioButtonVybrat.Name = "RadioButtonVybrat"
        Me.RadioButtonVybrat.Size = New System.Drawing.Size(132, 20)
        Me.RadioButtonVybrat.TabIndex = 6
        Me.RadioButtonVybrat.Text = "jiný soubor zálohy"
        Me.RadioButtonVybrat.UseVisualStyleBackColor = True
        '
        'RadioButtonPosledni
        '
        Me.RadioButtonPosledni.AutoSize = True
        Me.RadioButtonPosledni.Checked = True
        Me.RadioButtonPosledni.Location = New System.Drawing.Point(18, 19)
        Me.RadioButtonPosledni.Name = "RadioButtonPosledni"
        Me.RadioButtonPosledni.Size = New System.Drawing.Size(164, 20)
        Me.RadioButtonPosledni.TabIndex = 5
        Me.RadioButtonPosledni.TabStop = True
        Me.RadioButtonPosledni.Text = "poslední soubor zálohy"
        Me.RadioButtonPosledni.UseVisualStyleBackColor = True
        '
        'GroupBoxButton
        '
        Me.GroupBoxButton.Controls.Add(Me.RadioButtonPosledni)
        Me.GroupBoxButton.Controls.Add(Me.RadioButtonVybrat)
        Me.GroupBoxButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.GroupBoxButton.Location = New System.Drawing.Point(103, 78)
        Me.GroupBoxButton.Name = "GroupBoxButton"
        Me.GroupBoxButton.Size = New System.Drawing.Size(191, 69)
        Me.GroupBoxButton.TabIndex = 8
        Me.GroupBoxButton.TabStop = False
        Me.GroupBoxButton.Text = "Vybrat soubor pro obnovu:"
        '
        'TextBoxCesta
        '
        Me.TextBoxCesta.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxCesta.Location = New System.Drawing.Point(34, 157)
        Me.TextBoxCesta.Name = "TextBoxCesta"
        Me.TextBoxCesta.ReadOnly = True
        Me.TextBoxCesta.Size = New System.Drawing.Size(500, 22)
        Me.TextBoxCesta.TabIndex = 9
        '
        'Obnova
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(707, 313)
        Me.Controls.Add(Me.TextBoxCesta)
        Me.Controls.Add(Me.GroupBoxButton)
        Me.Controls.Add(Me.ButtonVybratSoubor)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ButtonObnova)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(Me.TextBoxNazevPosledniZalohy)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Obnova"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Výběr zálohy pro obnovu dat"
        Me.GroupBoxButton.ResumeLayout(False)
        Me.GroupBoxButton.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TextBoxNazevPosledniZalohy As System.Windows.Forms.TextBox
    Friend WithEvents ButtonKonec As System.Windows.Forms.Button
    Friend WithEvents ButtonObnova As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents ButtonVybratSoubor As System.Windows.Forms.Button
    Friend WithEvents RadioButtonVybrat As System.Windows.Forms.RadioButton
    Friend WithEvents RadioButtonPosledni As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBoxButton As System.Windows.Forms.GroupBox
    Friend WithEvents TextBoxCesta As System.Windows.Forms.TextBox
End Class
