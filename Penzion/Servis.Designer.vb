<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Servis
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Servis))
        Me.ButtonZakaznici = New System.Windows.Forms.Button()
        Me.ButtonObjednavky = New System.Windows.Forms.Button()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.ButtonObsazenost = New System.Windows.Forms.Button()
        Me.ButtonPaltbyPoPokojich = New System.Windows.Forms.Button()
        Me.ButtonPlatbySouhrn = New System.Windows.Forms.Button()
        Me.ButtonKonstanty = New System.Windows.Forms.Button()
        Me.ButtonUbytovaciKniha = New System.Windows.Forms.Button()
        Me.ButtonStatistika = New System.Windows.Forms.Button()
        Me.ButtonVycisteniUbytKniha = New System.Windows.Forms.Button()
        Me.ButtonZalohaProjektu = New System.Windows.Forms.Button()
        Me.ButtonPomocna = New System.Windows.Forms.Button()
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar()
        Me.ButtonPorovnani = New System.Windows.Forms.Button()
        Me.ButtonLogy = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'ButtonZakaznici
        '
        Me.ButtonZakaznici.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonZakaznici.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonZakaznici.Location = New System.Drawing.Point(84, 38)
        Me.ButtonZakaznici.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonZakaznici.Name = "ButtonZakaznici"
        Me.ButtonZakaznici.Size = New System.Drawing.Size(180, 92)
        Me.ButtonZakaznici.TabIndex = 0
        Me.ButtonZakaznici.Text = "tbl &Zákazníci (Alt+Z)"
        Me.ButtonZakaznici.UseVisualStyleBackColor = False
        '
        'ButtonObjednavky
        '
        Me.ButtonObjednavky.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonObjednavky.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonObjednavky.Location = New System.Drawing.Point(84, 175)
        Me.ButtonObjednavky.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonObjednavky.Name = "ButtonObjednavky"
        Me.ButtonObjednavky.Size = New System.Drawing.Size(180, 92)
        Me.ButtonObjednavky.TabIndex = 1
        Me.ButtonObjednavky.Text = "tbl &Objednávky (Alt+O)"
        Me.ButtonObjednavky.UseVisualStyleBackColor = False
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(566, 477)
        Me.ButtonKonec.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(180, 92)
        Me.ButtonKonec.TabIndex = 9
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'ButtonObsazenost
        '
        Me.ButtonObsazenost.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonObsazenost.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonObsazenost.Location = New System.Drawing.Point(84, 312)
        Me.ButtonObsazenost.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonObsazenost.Name = "ButtonObsazenost"
        Me.ButtonObsazenost.Size = New System.Drawing.Size(180, 92)
        Me.ButtonObsazenost.TabIndex = 2
        Me.ButtonObsazenost.Text = "tbl O&bsazenost pokojů (Alt+B)"
        Me.ButtonObsazenost.UseVisualStyleBackColor = False
        '
        'ButtonPaltbyPoPokojich
        '
        Me.ButtonPaltbyPoPokojich.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonPaltbyPoPokojich.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPaltbyPoPokojich.Location = New System.Drawing.Point(324, 38)
        Me.ButtonPaltbyPoPokojich.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonPaltbyPoPokojich.Name = "ButtonPaltbyPoPokojich"
        Me.ButtonPaltbyPoPokojich.Size = New System.Drawing.Size(180, 92)
        Me.ButtonPaltbyPoPokojich.TabIndex = 3
        Me.ButtonPaltbyPoPokojich.Text = "tbl Platby" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "(&jednotlivě) (Alt+J)"
        Me.ButtonPaltbyPoPokojich.UseVisualStyleBackColor = False
        '
        'ButtonPlatbySouhrn
        '
        Me.ButtonPlatbySouhrn.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonPlatbySouhrn.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPlatbySouhrn.Location = New System.Drawing.Point(324, 175)
        Me.ButtonPlatbySouhrn.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonPlatbySouhrn.Name = "ButtonPlatbySouhrn"
        Me.ButtonPlatbySouhrn.Size = New System.Drawing.Size(180, 92)
        Me.ButtonPlatbySouhrn.TabIndex = 4
        Me.ButtonPlatbySouhrn.Text = "tbl Platby (sou&hrn) (Alt+H)"
        Me.ButtonPlatbySouhrn.UseVisualStyleBackColor = False
        '
        'ButtonKonstanty
        '
        Me.ButtonKonstanty.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonKonstanty.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonstanty.Location = New System.Drawing.Point(1048, 38)
        Me.ButtonKonstanty.Name = "ButtonKonstanty"
        Me.ButtonKonstanty.Size = New System.Drawing.Size(180, 92)
        Me.ButtonKonstanty.TabIndex = 6
        Me.ButtonKonstanty.Text = "&Nastavení proměnných (Alt+N)"
        Me.ButtonKonstanty.UseVisualStyleBackColor = False
        '
        'ButtonUbytovaciKniha
        '
        Me.ButtonUbytovaciKniha.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonUbytovaciKniha.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonUbytovaciKniha.Location = New System.Drawing.Point(566, 38)
        Me.ButtonUbytovaciKniha.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonUbytovaciKniha.Name = "ButtonUbytovaciKniha"
        Me.ButtonUbytovaciKniha.Size = New System.Drawing.Size(180, 92)
        Me.ButtonUbytovaciKniha.TabIndex = 5
        Me.ButtonUbytovaciKniha.Text = "tbl &Ubytovací kniha (Alt+U)"
        Me.ButtonUbytovaciKniha.UseVisualStyleBackColor = False
        '
        'ButtonStatistika
        '
        Me.ButtonStatistika.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonStatistika.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonStatistika.Location = New System.Drawing.Point(566, 175)
        Me.ButtonStatistika.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonStatistika.Name = "ButtonStatistika"
        Me.ButtonStatistika.Size = New System.Drawing.Size(180, 92)
        Me.ButtonStatistika.TabIndex = 11
        Me.ButtonStatistika.Text = "tbl &Statistika (Alt+S)"
        Me.ButtonStatistika.UseVisualStyleBackColor = False
        '
        'ButtonVycisteniUbytKniha
        '
        Me.ButtonVycisteniUbytKniha.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonVycisteniUbytKniha.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonVycisteniUbytKniha.Location = New System.Drawing.Point(807, 175)
        Me.ButtonVycisteniUbytKniha.Name = "ButtonVycisteniUbytKniha"
        Me.ButtonVycisteniUbytKniha.Size = New System.Drawing.Size(180, 92)
        Me.ButtonVycisteniUbytKniha.TabIndex = 18
        Me.ButtonVycisteniUbytKniha.Text = "&Vyčištění tabulky Ubytovací kniha (Alt+V)"
        Me.ButtonVycisteniUbytKniha.UseVisualStyleBackColor = False
        '
        'ButtonZalohaProjektu
        '
        Me.ButtonZalohaProjektu.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonZalohaProjektu.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonZalohaProjektu.Location = New System.Drawing.Point(1048, 312)
        Me.ButtonZalohaProjektu.Name = "ButtonZalohaProjektu"
        Me.ButtonZalohaProjektu.Size = New System.Drawing.Size(180, 92)
        Me.ButtonZalohaProjektu.TabIndex = 20
        Me.ButtonZalohaProjektu.Text = "Záloha &projektu (Alt+P)"
        Me.ButtonZalohaProjektu.UseVisualStyleBackColor = False
        '
        'ButtonPomocna
        '
        Me.ButtonPomocna.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonPomocna.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPomocna.Location = New System.Drawing.Point(324, 312)
        Me.ButtonPomocna.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonPomocna.Name = "ButtonPomocna"
        Me.ButtonPomocna.Size = New System.Drawing.Size(180, 92)
        Me.ButtonPomocna.TabIndex = 22
        Me.ButtonPomocna.Text = "Pomocná &tabulka pro tisk účtu (Alt+T)"
        Me.ButtonPomocna.UseVisualStyleBackColor = False
        '
        'ProgressBar1
        '
        Me.ProgressBar1.Location = New System.Drawing.Point(396, 423)
        Me.ProgressBar1.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(556, 23)
        Me.ProgressBar1.TabIndex = 23
        Me.ProgressBar1.Visible = False
        '
        'ButtonPorovnani
        '
        Me.ButtonPorovnani.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonPorovnani.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPorovnani.Location = New System.Drawing.Point(807, 312)
        Me.ButtonPorovnani.Name = "ButtonPorovnani"
        Me.ButtonPorovnani.Size = New System.Drawing.Size(180, 92)
        Me.ButtonPorovnani.TabIndex = 24
        Me.ButtonPorovnani.Text = "Kontrola osob zapsaných v &UK a v ZAK (Alt+U)"
        Me.ButtonPorovnani.UseVisualStyleBackColor = False
        '
        'ButtonLogy
        '
        Me.ButtonLogy.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonLogy.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonLogy.Location = New System.Drawing.Point(566, 312)
        Me.ButtonLogy.Name = "ButtonLogy"
        Me.ButtonLogy.Size = New System.Drawing.Size(180, 92)
        Me.ButtonLogy.TabIndex = 25
        Me.ButtonLogy.Text = "&Logy (Alt+L)"
        Me.ButtonLogy.UseVisualStyleBackColor = False
        '
        'Servis
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(1302, 622)
        Me.Controls.Add(Me.ButtonLogy)
        Me.Controls.Add(Me.ButtonPorovnani)
        Me.Controls.Add(Me.ProgressBar1)
        Me.Controls.Add(Me.ButtonPomocna)
        Me.Controls.Add(Me.ButtonZalohaProjektu)
        Me.Controls.Add(Me.ButtonVycisteniUbytKniha)
        Me.Controls.Add(Me.ButtonStatistika)
        Me.Controls.Add(Me.ButtonUbytovaciKniha)
        Me.Controls.Add(Me.ButtonKonstanty)
        Me.Controls.Add(Me.ButtonPlatbySouhrn)
        Me.Controls.Add(Me.ButtonPaltbyPoPokojich)
        Me.Controls.Add(Me.ButtonObsazenost)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(Me.ButtonObjednavky)
        Me.Controls.Add(Me.ButtonZakaznici)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Servis"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Servisní služby"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents ButtonZakaznici As Button
    Friend WithEvents ButtonObjednavky As Button
    Friend WithEvents ButtonKonec As Button
    Friend WithEvents ButtonObsazenost As Button
    Friend WithEvents ButtonPaltbyPoPokojich As Button
    Friend WithEvents ButtonPlatbySouhrn As Button
    Friend WithEvents ButtonKonstanty As Button
    Friend WithEvents ButtonUbytovaciKniha As Button
    Friend WithEvents ButtonStatistika As Button
    Friend WithEvents ButtonVycisteniUbytKniha As Button
    Friend WithEvents ButtonZalohaProjektu As Button
    Friend WithEvents ButtonPomocna As Button
    Friend WithEvents ProgressBar1 As Windows.Forms.ProgressBar
    Friend WithEvents ButtonPorovnani As Button
    Friend WithEvents ButtonLogy As Button
End Class
