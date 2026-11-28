
Imports System.Data.SqlClient
Imports ADODB

Public Class Konstanty
    Private Sub Konstanty_Load(sender As Object, e As EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        Dim cn As New ADODB.Connection
        Dim rsVerze As New ADODB.Recordset
        cn.Open(con)
        rsVerze.Open("tblVerzeDat", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        ' APLIKACE
        TextBoxNazevProgramu.Text = My.Application.Info.Title
        TextBoxDescription.Text = My.Application.Info.Description
        TextBoxCompany.Text = My.Application.Info.CompanyName
        TextBoxCopyright.Text = My.Application.Info.Copyright
        TextBoxVerzeProgramu.Text = Application.ProductVersion
        TextBoxVerzeSestaveni.Text = My.Application.Info.Version.ToString
        TextBoxVerzeDat.Text = rsVerze.Fields("VerzeDat").Value
        TextBoxRevizeDat.Text = rsVerze.Fields("RevizeDat").Value

        If System.Deployment.Application.ApplicationDeployment.IsNetworkDeployed Then
            Me.TextBoxVerzePublikovani.Text = System.Deployment.Application.ApplicationDeployment.CurrentDeployment.CurrentVersion.ToString()
        Else
            Me.TextBoxVerzePublikovani.Text = Application.ProductVersion
        End If


        ' CESTY
        TextBoxCon.Text = con

        'TextBoxCestaKDatovemuSouboru.Text = HlavniAdresar
        TextBoxCestaKDatovemuSouboru.Text = System.IO.Path.Combine(HlavniAdresar, NazevDatabaze)
        'TextBoxMdbCesta.Text = mdbCesta

        Dim PracovniAdresar As String = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData)
        TextBoxProgramData.Text = System.IO.Path.Combine(PracovniAdresar, NazevProgramu, NazevDatabaze)

        TextBoxDirectoryPath.Text = My.Application.Info.DirectoryPath
        TextBoxCestaExeSoubor.Text = Application.ExecutablePath

        Dim strRoaming As String = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)
        TextBoxConfig.Text = System.IO.Path.Combine(strRoaming, "Penzion", strSettings)

        TextBoxZalohaCesta.Text = AdresarZaloha
        TextBoxZalohaNazev.Text = prgLastBackupFile
        TextBoxZalohaDatum.Text = prgLastBackupDate

        TextBoxProjectSource.Text = strProjectSource
        TextBoxProjectDestination.Text = strProjectDestination
        TextBoxKalendar.Text = strCestaSlozkaCalendarSouhrnny
        TextBoxKalendar.Text = System.IO.Path.Combine(TextBoxKalendar.Text, "Penzion.ics")

        ' DATUMY
        'datVybObjedOd           ' pomocná proměnná Datum Od pro výběr objednávek
        'datVybObjedDo           ' pomocná proměnná Datum Do pro výběr objednávek
        'datObsPokOd             ' pomocná proměnná Datum Od pro kontrolu obsazení pokojů
        'datObsPokDo             ' pomocná proměnná Datum Do pro kontrolu obsazení pokojů
        'datKontrDatOd           ' pomocná proměnná Datum Od pro kontrolu dat
        'datKontrDatDo           ' pomocná proměnná Dme.buatum Do pro kontrolu dat
        'datTrzbyOd              ' pomocná proměnná Datum Od pro výpočet tržeb
        'datTrzbyDo              ' pomocná proměnná Datum Do pro výpočet tržeb
        'datUbytKnihaOd          ' pomocná proměnná Datum Od pro tisk Ubytovací knihy
        'datUbytKnihaDo          ' pomocná proměnná Datum Do pro tisk Ubytovací knihy
        'datStatVykazOdeslani    ' datum odeslání posledního statistického výkazu

        datVybObjedOd = Format(datVybObjedOd, "d")
        Me.TextBoxVyberObjednavekOd.Text = datVybObjedOd
        datVybObjedDo = Format(datVybObjedDo, "d")
        Me.TextBoxVyberObjednavekDo.Text = datVybObjedDo

        datObsPokOd = Format(datObsPokOd, "d")
        Me.TextBoxKontrolaObsazeniPokojuOd.Text = datObsPokOd
        datObsPokDo = Format(datObsPokDo, "d")
        Me.TextBoxKontrolaObsazeniPokojuDo.Text = datObsPokDo

        datKontrDatOd = Format(datKontrDatOd, "d")
        Me.TextBoxKontrolaDatOd.Text = datKontrDatOd
        datKontrDatDo = Format(datKontrDatDo, "d")
        Me.TextBoxKontrolaDatDo.Text = datKontrDatDo

        datTrzbyOd = Format(datTrzbyOd, "d")
        Me.TextBoxVypocetTrzebOd.Text = datTrzbyOd
        datTrzbyDo = Format(datTrzbyDo, "d")
        Me.TextBoxVypocetTrzebDo.Text = datTrzbyDo

        datUbytKnihaOd = Format(datUbytKnihaOd, "d")
        Me.TextBoxUbytovaciKnihaOd.Text = datUbytKnihaOd
        datUbytKnihaDo = Format(datUbytKnihaDo, "d")
        Me.TextBoxUbytovaciKnihaDo.Text = datUbytKnihaDo

        datStatVykazOdeslani = Format(datStatVykazOdeslani, "d")
        Me.TextBoxStatistickyVykaz.Text = datStatVykazOdeslani

        rsVerze.Close()
        cn.Close()

    End Sub

    Private Sub Konstanty_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Cursor = Cursors.WaitCursor

    End Sub

    Private Sub Konstanty_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        Call subCopyToDiskGoogle()
        My.Forms.Servis.Show()

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub Konstanty_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

    Private Sub Konstanty_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Me.Visible = True Then
            ' Okno se otvírá

        Else
            ' Okno se zavírá


        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        If MsgBox("Chceš opravdu změnit cestu k hlavnímu úložišti dat?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Systémová zpráva") = MsgBoxResult.No Then Exit Sub

        Dim ofd As New OpenFileDialog()
        ofd.Title = "Vybrat databázový soubor DataPenzion.accdb..."
        'ofd.FileName = HlavniAdresar
        ofd.FileName = ""
        ofd.Filter = "Databázový soubor ACCDB|*.accdb"
        ofd.CheckFileExists = True

        If ofd.ShowDialog(Me) = DialogResult.OK Then
            'Dim cesta As String = System.IO.Path.GetDirectoryName(ofd.FileName)
            'HlavniAdresar = ofd.FileName
            HlavniAdresar = System.IO.Path.GetDirectoryName(ofd.FileName) & "\"
            Call subToConfigTxt()

            Me.TextBoxCestaKDatovemuSouboru.Text = HlavniAdresar

            MsgBox("Restartujte program.", MsgBoxStyle.Exclamation, "Systémová zpráva")
            Application.Exit()

        Else
            MsgBox("Databázový soubor DataPenzion.accdb" & vbCrLf & "nebyl vybrán.", MsgBoxStyle.Critical, "Systémová zpráva")
        End If
    End Sub


End Class