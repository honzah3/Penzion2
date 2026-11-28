<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Ciselniky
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Ciselniky))
        Me.ButtonBudovy = New System.Windows.Forms.Button()
        Me.ButtonTypPokoje = New System.Windows.Forms.Button()
        Me.ButtonPokoje = New System.Windows.Forms.Button()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.ButtonKomunikace = New System.Windows.Forms.Button()
        Me.ButtonPlacenoKomu = New System.Windows.Forms.Button()
        Me.ButtonPrava = New System.Windows.Forms.Button()
        Me.ButtonZakaznikKategorie = New System.Windows.Forms.Button()
        Me.ButtonZeme = New System.Windows.Forms.Button()
        Me.ButtonZpusobUhraby = New System.Windows.Forms.Button()
        Me.ButtonPSC = New System.Windows.Forms.Button()
        Me.ButtonMail = New System.Windows.Forms.Button()
        Me.ButtonSMTP = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'ButtonBudovy
        '
        Me.ButtonBudovy.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonBudovy.Location = New System.Drawing.Point(62, 174)
        Me.ButtonBudovy.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonBudovy.Name = "ButtonBudovy"
        Me.ButtonBudovy.Size = New System.Drawing.Size(172, 92)
        Me.ButtonBudovy.TabIndex = 0
        Me.ButtonBudovy.Text = "Seznam &budov"
        Me.ButtonBudovy.UseVisualStyleBackColor = True
        '
        'ButtonTypPokoje
        '
        Me.ButtonTypPokoje.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonTypPokoje.Location = New System.Drawing.Point(62, 406)
        Me.ButtonTypPokoje.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonTypPokoje.Name = "ButtonTypPokoje"
        Me.ButtonTypPokoje.Size = New System.Drawing.Size(172, 92)
        Me.ButtonTypPokoje.TabIndex = 1
        Me.ButtonTypPokoje.Text = "&Typy pokojů"
        Me.ButtonTypPokoje.UseVisualStyleBackColor = True
        '
        'ButtonPokoje
        '
        Me.ButtonPokoje.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPokoje.Location = New System.Drawing.Point(62, 291)
        Me.ButtonPokoje.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonPokoje.Name = "ButtonPokoje"
        Me.ButtonPokoje.Size = New System.Drawing.Size(172, 92)
        Me.ButtonPokoje.TabIndex = 2
        Me.ButtonPokoje.Text = "&Pokoje v budovách a jejich vybavení"
        Me.ButtonPokoje.UseVisualStyleBackColor = True
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(408, 546)
        Me.ButtonKonec.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(172, 92)
        Me.ButtonKonec.TabIndex = 11
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'ButtonKomunikace
        '
        Me.ButtonKomunikace.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKomunikace.Location = New System.Drawing.Point(292, 57)
        Me.ButtonKomunikace.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonKomunikace.Name = "ButtonKomunikace"
        Me.ButtonKomunikace.Size = New System.Drawing.Size(172, 92)
        Me.ButtonKomunikace.TabIndex = 5
        Me.ButtonKomunikace.Text = "Objednávka přišla od"
        Me.ButtonKomunikace.UseVisualStyleBackColor = True
        '
        'ButtonPlacenoKomu
        '
        Me.ButtonPlacenoKomu.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPlacenoKomu.Location = New System.Drawing.Point(526, 57)
        Me.ButtonPlacenoKomu.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonPlacenoKomu.Name = "ButtonPlacenoKomu"
        Me.ButtonPlacenoKomu.Size = New System.Drawing.Size(172, 92)
        Me.ButtonPlacenoKomu.TabIndex = 6
        Me.ButtonPlacenoKomu.Text = "Pl&aceno komu"
        Me.ButtonPlacenoKomu.UseVisualStyleBackColor = True
        '
        'ButtonPrava
        '
        Me.ButtonPrava.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPrava.Location = New System.Drawing.Point(62, 57)
        Me.ButtonPrava.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonPrava.Name = "ButtonPrava"
        Me.ButtonPrava.Size = New System.Drawing.Size(172, 92)
        Me.ButtonPrava.TabIndex = 7
        Me.ButtonPrava.Text = "Příst&upová práva"
        Me.ButtonPrava.UseVisualStyleBackColor = True
        '
        'ButtonZakaznikKategorie
        '
        Me.ButtonZakaznikKategorie.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonZakaznikKategorie.Location = New System.Drawing.Point(764, 57)
        Me.ButtonZakaznikKategorie.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonZakaznikKategorie.Name = "ButtonZakaznikKategorie"
        Me.ButtonZakaznikKategorie.Size = New System.Drawing.Size(172, 92)
        Me.ButtonZakaznikKategorie.TabIndex = 8
        Me.ButtonZakaznikKategorie.Text = "Zákazník kate&gorie"
        Me.ButtonZakaznikKategorie.UseVisualStyleBackColor = True
        '
        'ButtonZeme
        '
        Me.ButtonZeme.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonZeme.Location = New System.Drawing.Point(764, 174)
        Me.ButtonZeme.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonZeme.Name = "ButtonZeme"
        Me.ButtonZeme.Size = New System.Drawing.Size(172, 92)
        Me.ButtonZeme.TabIndex = 9
        Me.ButtonZeme.Text = "&Země"
        Me.ButtonZeme.UseVisualStyleBackColor = True
        '
        'ButtonZpusobUhraby
        '
        Me.ButtonZpusobUhraby.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonZpusobUhraby.Location = New System.Drawing.Point(526, 174)
        Me.ButtonZpusobUhraby.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonZpusobUhraby.Name = "ButtonZpusobUhraby"
        Me.ButtonZpusobUhraby.Size = New System.Drawing.Size(172, 92)
        Me.ButtonZpusobUhraby.TabIndex = 10
        Me.ButtonZpusobUhraby.Text = "Způsob ú&hrady"
        Me.ButtonZpusobUhraby.UseVisualStyleBackColor = True
        '
        'ButtonPSC
        '
        Me.ButtonPSC.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPSC.Location = New System.Drawing.Point(764, 289)
        Me.ButtonPSC.Name = "ButtonPSC"
        Me.ButtonPSC.Size = New System.Drawing.Size(172, 92)
        Me.ButtonPSC.TabIndex = 12
        Me.ButtonPSC.Text = "P&SČ"
        Me.ButtonPSC.UseVisualStyleBackColor = True
        '
        'ButtonMail
        '
        Me.ButtonMail.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonMail.Location = New System.Drawing.Point(292, 289)
        Me.ButtonMail.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonMail.Name = "ButtonMail"
        Me.ButtonMail.Size = New System.Drawing.Size(172, 92)
        Me.ButtonMail.TabIndex = 13
        Me.ButtonMail.Text = "Nastavení textu &mailů"
        Me.ButtonMail.UseVisualStyleBackColor = True
        '
        'ButtonSMTP
        '
        Me.ButtonSMTP.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonSMTP.Location = New System.Drawing.Point(292, 408)
        Me.ButtonSMTP.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonSMTP.Name = "ButtonSMTP"
        Me.ButtonSMTP.Size = New System.Drawing.Size(172, 92)
        Me.ButtonSMTP.TabIndex = 14
        Me.ButtonSMTP.Text = "&Nastavení SMTP"
        Me.ButtonSMTP.UseVisualStyleBackColor = True
        '
        'Ciselniky
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(992, 657)
        Me.Controls.Add(Me.ButtonSMTP)
        Me.Controls.Add(Me.ButtonMail)
        Me.Controls.Add(Me.ButtonPSC)
        Me.Controls.Add(Me.ButtonZpusobUhraby)
        Me.Controls.Add(Me.ButtonZeme)
        Me.Controls.Add(Me.ButtonZakaznikKategorie)
        Me.Controls.Add(Me.ButtonPrava)
        Me.Controls.Add(Me.ButtonPlacenoKomu)
        Me.Controls.Add(Me.ButtonKomunikace)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(Me.ButtonPokoje)
        Me.Controls.Add(Me.ButtonTypPokoje)
        Me.Controls.Add(Me.ButtonBudovy)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Ciselniky"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Číselníky a seznamy"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ButtonBudovy As System.Windows.Forms.Button
    Friend WithEvents ButtonTypPokoje As System.Windows.Forms.Button
    Friend WithEvents ButtonPokoje As System.Windows.Forms.Button
    Friend WithEvents ButtonKonec As System.Windows.Forms.Button
    Friend WithEvents ButtonKomunikace As System.Windows.Forms.Button
    Friend WithEvents ButtonPlacenoKomu As System.Windows.Forms.Button
    Friend WithEvents ButtonPrava As System.Windows.Forms.Button
    Friend WithEvents ButtonZakaznikKategorie As System.Windows.Forms.Button
    Friend WithEvents ButtonZeme As System.Windows.Forms.Button
    Friend WithEvents ButtonZpusobUhraby As System.Windows.Forms.Button
    Friend WithEvents ButtonPSC As Button
    Friend WithEvents ButtonMail As Button
    Friend WithEvents ButtonSMTP As Button
End Class
