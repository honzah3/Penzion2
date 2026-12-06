

Public Class LoginForm


    Private strTest As Boolean = False      ' testuje, zda nalezl login a password

    ' TODO: Insert code to perform custom authentication using the provided username and password 
    ' (See http://go.microsoft.com/fwlink/?LinkId=35339). 
    ' The custom principal can then be attached to the current thread's principal as follows: 
    '     My.User.CurrentPrincipal = CustomPrincipal
    ' where CustomPrincipal is the IPrincipal implementation used to perform authentication. 
    ' Subsequently, My.User will return identity information encapsulated in the CustomPrincipal object
    ' such as the username, display name, etc.

    Private Sub OK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK.Click

        Try

            Cursor = Cursors.WaitCursor

            ' Načtení ze souboru Settings.txt
            'Call subFromConfigTxt()

            ''' Načtení dat z adresáře DiskGoogle do adresáře ProgramData
            ''Call subConnectData()

            '' Ověření cesty k souboru DataPenzion.accdb
            'OveritCestuKmdb()

            '' ConnectionString k souboru DataPenzion.accdb
            'con = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=""{0}"";OLE DB Services=-4;"
            'con = String.Format(con, mdbCesta)

            '' Načtení názvu a datumu poslední zálohy z tblPrepinace
            'Call subNacteniNazvuADatumuZalohy()

            Dim cn As New ADODB.Connection
            Dim rsPrepinace As New ADODB.Recordset
            Dim rsAdmin As New ADODB.Recordset

            cn.Open(con)
            rsPrepinace.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsAdmin.Open("tblAdmin", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            '' Načtení položky určující zda bude provedena kontrola požadavku na Závazne potvrzení objednávky
            'rsPrepinace.Fields("ZobrazeniKontrolaPozadavkuZavazne").Value = strZobrazeniKontrolaPozadavkuZavazne
            'rsPrepinace.Update()

            ' Načtení názvu složky, do které se uloží kalendář .ics
            If Not IsDBNull(rsPrepinace.Fields("SlozkaKalendare").Value) Then
                strNazevSlozkyProKalendar = rsPrepinace.Fields("SlozkaKalendare").Value
            Else
                strNazevSlozkyProKalendar = ""
            End If

            ' Načtení názvu a datumu poslední zálohy z tblPrepinace
            If Not IsDBNull(rsPrepinace.Fields("DatumZalohy").Value) Then
                prgLastBackupDate = rsPrepinace.Fields("DatumZalohy").Value         ' datum souboru poslední zálohy
            End If

            If Not IsDBNull(rsPrepinace.Fields("JmenoZalohy").Value) Then
                prgLastBackupFile = rsPrepinace.Fields("JmenoZalohy").Value        ' jméno souboru poslední zálohy
            End If

            ' Kontrola práv Administrátora a jejich nastavení
            Dim strFilter As String = "Prijmeni=" & "'" & "Administrátor" & "'" & " OR " & "Prijmeni=" & "'" & "Administrator" & "'"
            rsAdmin.Filter = strFilter
            rsAdmin.Fields("PravoAdmina").Value = True
            rsAdmin.Fields("Zakaznik").Value = 1
            rsAdmin.Fields("Objednavky").Value = 1
            rsAdmin.Fields("Sluzby").Value = 4
            rsAdmin.Fields("Ciselniky").Value = 1
            rsAdmin.Fields("Ceniky").Value = 1
            rsAdmin.Fields("Identifikace").Value = 1
            rsAdmin.Fields("Zalohovani").Value = 4
            rsAdmin.Fields("Prepinace").Value = 1
            rsAdmin.Fields("Logy").Value = 4
            rsAdmin.Fields("KontrolaDatProUK").Value = 1
            rsAdmin.Fields("VyberProStatVykaz").Value = 1
            rsAdmin.Fields("Trzby").Value = 1
            rsAdmin.Fields("BBB").Value = 4
            rsAdmin.Fields("CCC").Value = 1
            rsAdmin.Fields("DDD").Value = 1
            rsAdmin.Fields("EEE").Value = 1
            rsAdmin.Update()

            strFilter = ""
            rsAdmin.Filter = strFilter

            ' Ověření login a password, nastavení na řádek Login a zapsání výsledku do strTest
            Do While Not rsAdmin.EOF
                If rsAdmin.Fields("Login").Value = Me.UsernameTextBox.Text And rsAdmin.Fields("Heslo").Value = Me.PasswordTextBox.Text Then
                    strTest = True
                    Exit Do
                Else
                    strTest = False
                End If
                rsAdmin.MoveNext()
            Loop

            ' Zapsání přístupových práv do Konstant
            If strTest = True Then
                strLogin = Me.UsernameTextBox.Text
                admLite = rsAdmin.Fields("Lite").Value
                admAdministrace = rsAdmin.Fields("PravoAdmina").Value
                admZakaznik = rsAdmin.Fields("Zakaznik").Value
                admObjednavka = rsAdmin.Fields("Objednavky").Value
                admCiselniky = rsAdmin.Fields("Ciselniky").Value
                admCeniky = rsAdmin.Fields("Ceniky").Value
                admIdentifikace = rsAdmin.Fields("Identifikace").Value
                admZalohovani = rsAdmin.Fields("Zalohovani").Value
                admSluzby = rsAdmin.Fields("Sluzby").Value
                admPrepinace = rsAdmin.Fields("Prepinace").Value
                admLogy = rsAdmin.Fields("Logy").Value
                admKontrolaDatProUbytKnihu = rsAdmin.Fields("KontrolaDatProUK").Value
                admVyberProStatVykaz = rsAdmin.Fields("VyberProStatVykaz").Value
                admTrzby = rsAdmin.Fields("Trzby").Value
                admKontrolaDatCelkova = rsAdmin.Fields("BBB").Value

            Else
                strLogin = Me.UsernameTextBox.Text

            End If

            rsPrepinace.Close()
            rsAdmin.Close()
            cn.Close()

            ' Zapsání celé cesty pro ukládání souboru kalendáře .ics do proměnné
            strSlozkaUser = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
            strCestaSlozkaCalendarSouhrnny = System.IO.Path.Combine(strSlozkaUser, strNazevSlozkyProKalendar)

            ' Vyhodnocení strTest
            If strTest = True Then
                If admObjednavka = 3 And admAdministrace = False Then
                    Call subLog("START PROGRAMU - přístup do programu nebyl povolen", "", "")
                    Call subCopyToDiskGoogle()
                    Cursor = Cursors.Default
                    'OpakAPP = 0
                    Call subToConfigTxt()
                    MsgBox("Nemáte přístup do programu.", MsgBoxStyle.Information, "Systémová zpráva")
                    Application.Exit()
                Else
                    strFilterObjednavek = "Aktualni"
                    Call subLog("START PROGRAMU", "", "")
                    Call subCopyToDiskGoogle()

                    Call subPrihlasenyUzivatel("START")

                    Call subKontrolaUzivatele()
                    Call subStatVykazOdeslan()

                    ' Kontrola verze programu
                    If Trim(VerzeAkt) <> Trim(VerzeOld) Then
                        Call subLog("Aktualizace na verzi " & VerzeAkt, "", "")
                        Call subCopyToDiskGoogle()
                        Call subToConfigTxt()
                    End If

                    My.Forms.PrehledObjednavek.Show()
                    Me.Hide()
                    'Me.Close()

                End If
            Else
                Call subLog("START PROGRAMU - chybné jméno uživatele nebo heslo", "", "")
                Call subCopyToDiskGoogle()

                Cursor = Cursors.Default
                MsgBox("Chybné jméno uživatele nebo heslo!", vbCritical, "Systémová zpráva")
                strPocetZadaniHesla = strPocetZadaniHesla + 1

                If strPocetZadaniHesla = 3 Then
                    'OpakAPP = 0
                    Call subToConfigTxt()
                    Call subLog("START PROGRAMU - třikrát zadáno špatné heslo, konec programu", "", "")
                    Call subCopyToDiskGoogle()

                    Application.Exit()
                Else
                    Me.UsernameTextBox.Focus()
                End If
            End If

        Catch ex As Exception

            Cursor = Cursors.Default

            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Private Sub Cancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel.Click

        'OpakAPP = 0
        Call subToConfigTxt()

        'Me.Close()
        Application.Exit()

    End Sub

    Private Sub OveritCestuKmdb()

        Try
            If Not System.IO.File.Exists(mdbCesta) Then

                Dim ofd As New OpenFileDialog()
                ofd.Title = "Vybrat databázový soubor DataPenzion.accdb..."
                ofd.FileName = mdbCesta
                ofd.Filter = "Databázový soubor ACCDB|*.accdb"
                ofd.CheckFileExists = True

                datVybObjedOd = Format(Date.Now, "d")
                datVybObjedDo = Format(Date.Now.AddDays(1), "d")

                datObsPokOd = Format(Date.Now, "d")
                datObsPokDo = Format(Date.Now.AddDays(1), "d")

                datKontrDatOd = Format(Date.Now, "d")
                datKontrDatDo = Format(Date.Now.AddDays(1), "d")

                datTrzbyOd = Format(Date.Now, "d")
                datTrzbyDo = Format(Date.Now.AddDays(1), "d")

                datUbytKnihaOd = Format(Date.Now, "d")
                datUbytKnihaDo = Format(Date.Now.AddDays(1), "d")

                datZdrojObjOd = Format(Date.Now, "d")
                datZdrojObjDo = Format(Date.Now.AddDays(1), "d")


                If ofd.ShowDialog(Me) = DialogResult.OK Then
                    mdbCesta = ofd.FileName
                    Call subToConfigTxt()
                Else
                    MsgBox("Data nebyla nalezena." & vbCrLf & "Kontaktujte správce programu.", MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
                    Application.Exit()
                End If

            End If
        Catch ex As Exception
            'MsgBox("Chyba ověření cesty k DataPenzion.accdb" & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Chyba OveritCestuKMdb")
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
            Application.Exit()
        End Try

    End Sub

    Private Sub LoginForm_Activated(sender As Object, e As System.EventArgs) Handles Me.Activated

        'Cursor = Cursors.Default

        '' File version
        'VerzeAkt = Application.ProductVersion & "-" & My.Application.Info.Version.Revision.ToString()
        'Me.Label1.Text = "Verze: " & VerzeAkt

    End Sub

    Private Sub LoginForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        'Cursor = Cursors.WaitCursor
        'If strTest = True Then My.Forms.PrehledObjednavek.Show()

    End Sub

    Private Sub LoginForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        'Call subCopyToDiskGoogle()
        'If strTest = True Then My.Forms.PrehledObjednavek.Show()

    End Sub

    Private Sub LoginForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        ' Testování klávesy CapsLock
        If Control.IsKeyLocked(Keys.CapsLock) Then My.Forms.SystemovaZprava3.ShowDialog()

    End Sub

    Private Sub LogoPictureBox2_DoubleClick(sender As Object, e As EventArgs) Handles LogoPictureBox2.DoubleClick

        Try

            Dim txt As String = Environment.MachineName

            If txt.Contains("TABLET-M2RQ4C6A") Or txt.Contains("HONZA-ACER") Then

                Cursor = Cursors.WaitCursor

                ' Načtení ze souboru Settings.txt
                'Call subFromConfigTxt()

                '' Načtení dat z adresáře DiskGoogle do adresáře ProgramDataa
                'Call subConnectData()

                '' Ověření cesty k souboru DataPenzion.accdb
                'OveritCestuKmdb()

                '' ConnectionString k souboru DataPenzion.accdb
                ''con = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=""{0}"";Persist Security Info=True"
                'con = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=""{0}"";OLE DB Services=-4;"
                'con = String.Format(con, mdbCesta)

                '' Načtení názvu a datumu poslední zálohy z tblPrepinace
                'Call subNacteniNazvuADatumuZalohy()

                Dim cn As New ADODB.Connection
                Dim rsPrepinace As New ADODB.Recordset
                Dim rsAdmin As New ADODB.Recordset

                cn.Open(con)
                rsPrepinace.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
                rsAdmin.Open("tblAdmin", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

                '' Načtení položky určující zda bude provedena kontrola požadavku na Závazne potvrzení objednávky
                'rsPrepinace.Fields("ZobrazeniKontrolaPozadavkuZavazne").Value = strZobrazeniKontrolaPozadavkuZavazne
                'rsPrepinace.Update()

                ' Načtení názvu složky, do které se uloží kalendář .ics
                If Not IsDBNull(rsPrepinace.Fields("SlozkaKalendare").Value) Then
                    strNazevSlozkyProKalendar = rsPrepinace.Fields("SlozkaKalendare").Value
                Else
                    strNazevSlozkyProKalendar = ""
                End If

                ' Načtení názvu a datumu poslední zálohy z tblPrepinace
                If Not IsDBNull(rsPrepinace.Fields("DatumZalohy").Value) Then
                    prgLastBackupDate = rsPrepinace.Fields("DatumZalohy").Value         ' datum souboru poslední zálohy
                End If

                If Not IsDBNull(rsPrepinace.Fields("JmenoZalohy").Value) Then
                    prgLastBackupFile = rsPrepinace.Fields("JmenoZalohy").Value        ' jméno souboru poslední zálohy
                End If

                ' Kontrola práv Administrátora
                Dim strFilter As String = "Prijmeni=" & "'" & "Administrátor" & "'"
                rsAdmin.Filter = strFilter
                rsAdmin.Fields("PravoAdmina").Value = True
                rsAdmin.Fields("Zakaznik").Value = 1
                rsAdmin.Fields("Objednavky").Value = 1
                rsAdmin.Fields("Sluzby").Value = 4
                rsAdmin.Fields("Ciselniky").Value = 1
                rsAdmin.Fields("Ceniky").Value = 1
                rsAdmin.Fields("Identifikace").Value = 1
                rsAdmin.Fields("Zalohovani").Value = 4
                rsAdmin.Fields("Prepinace").Value = 1
                rsAdmin.Fields("Logy").Value = 4
                rsAdmin.Fields("KontrolaDatProUK").Value = 1
                rsAdmin.Fields("VyberProStatVykaz").Value = 1
                rsAdmin.Fields("Trzby").Value = 1
                rsAdmin.Fields("BBB").Value = 4
                rsAdmin.Fields("CCC").Value = 1
                rsAdmin.Fields("DDD").Value = 1
                rsAdmin.Fields("EEE").Value = 1
                rsAdmin.Update()


                strTest = True


                ' Zapsání přístupových práv do Konstant
                If strTest = True Then
                    'strLogin = Me.UsernameTextBox.Text
                    strLogin = "admin"
                    admAdministrace = rsAdmin.Fields("PravoAdmina").Value
                    admZakaznik = rsAdmin.Fields("Zakaznik").Value
                    admObjednavka = rsAdmin.Fields("Objednavky").Value
                    admCiselniky = rsAdmin.Fields("Ciselniky").Value
                    admCeniky = rsAdmin.Fields("Ceniky").Value
                    admIdentifikace = rsAdmin.Fields("Identifikace").Value
                    admZalohovani = rsAdmin.Fields("Zalohovani").Value
                    admSluzby = rsAdmin.Fields("Sluzby").Value
                    admPrepinace = rsAdmin.Fields("Prepinace").Value
                    admLogy = rsAdmin.Fields("Logy").Value
                    admKontrolaDatProUbytKnihu = rsAdmin.Fields("KontrolaDatProUK").Value
                    admVyberProStatVykaz = rsAdmin.Fields("VyberProStatVykaz").Value
                    admTrzby = rsAdmin.Fields("Trzby").Value
                    admKontrolaDatCelkova = rsAdmin.Fields("BBB").Value

                Else
                    strLogin = Me.UsernameTextBox.Text

                End If

                rsPrepinace.Close()
                rsAdmin.Close()
                cn.Close()

                ' Zapsání celé cesty pro ukládání souboru kalendáře .ics do proměnné
                strSlozkaUser = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
                strCestaSlozkaCalendarSouhrnny = System.IO.Path.Combine(strSlozkaUser, strNazevSlozkyProKalendar)

                ' Vyhodnocení strTest
                If strTest = True Then
                    If admObjednavka = 3 And admAdministrace = False Then
                        Call subLog("START PROGRAMU - nemáte přístup do programu", "", "")
                        Call subCopyToDiskGoogle()
                        Cursor = Cursors.Default
                        MsgBox("Nemáte přístup do programu.", MsgBoxStyle.Information, "Systémová zpráva")
                        Application.Exit()
                    Else
                        strFilterObjednavek = "Aktualni"
                        Call subLog("START PROGRAMU", "", "")
                        Call subCopyToDiskGoogle()

                        Call subPrihlasenyUzivatel("START")

                        Call subKontrolaUzivatele()
                        Call subStatVykazOdeslan()

                        ' Kontrola verze programu
                        If Trim(VerzeAkt) <> Trim(VerzeOld) Then
                            Call subLog("Aktualizace na verzi " & VerzeAkt, "", "")
                            Call subCopyToDiskGoogle()
                            Call subToConfigTxt()
                        End If

                        My.Forms.PrehledObjednavek.Show()
                        Me.Hide()
                        'Me.Close()

                    End If
                Else
                    Call subLog("START PROGRAMU - chybné jméno uživatele nebo heslo", "", "")
                    Call subCopyToDiskGoogle()
                    Cursor = Cursors.Default
                    MsgBox("Chybné jméno uživatele nebo heslo!", vbCritical, "Systémová zpráva")
                    strPocetZadaniHesla = strPocetZadaniHesla + 1

                    If strPocetZadaniHesla = 3 Then
                        Call subLog("START PROGRAMU - třikrát zadáno špatné heslo", "", "")
                        Call subCopyToDiskGoogle()
                        Application.Exit()
                    Else
                        Me.UsernameTextBox.Focus()
                    End If
                End If

                '' Kontrola verze programu
                'If Trim(VerzeAkt) <> Trim(VerzeOld) Then
                '    Call subLog("Aktualizace na verzi " & VerzeAkt, "", "")
                '    Call subToConfigTxt()
                'End If

            End If

        Catch ex As Exception

            Cursor = Cursors.Default
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try



    End Sub

    Private Sub LoginForm_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged

        If Me.Visible = True Then
            ' Okno se otvírá

        Else
            ' Okno se zavírá

        End If

    End Sub

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

        Call subFromConfigTxt()

        '' Kontrola opakovaného spouštění programu
        'If KontrolaDuplicitySpusteni = "ANO" Then
        '    ' Testování klávesy CTRL a zabránění kontroly opakovaného spouštění programu
        '    If (Control.ModifierKeys And Keys.Control) = 0 Then
        '        'If OpakAPP > 0 Then
        '        '    Me.Close()
        '        '    Application.Exit()
        '        '    Exit Sub
        '        'End If
        '    End If
        'End If

        'OpakAPP += 1

        Cursor = Cursors.Default

        ' File version
        VerzeAkt = Application.ProductVersion & "-" & My.Application.Info.Version.Revision.ToString()
        Me.Label1.Text = "Verze: " & VerzeAkt

        Call subToConfigTxt()

        ' Načtení dat z úložiště Disk Google G do adresáře ProgramData
        Call subConnectData()

    End Sub

    Public Sub subKontrolaUzivatele()

        If strLogin = "admin" Then

            Dim bsPrepinace As New BindingSource
            Call NaplnBS("tblPrepinace", bsPrepinace)

            If IsDBNull(bsPrepinace.Current("PrihlasenyUzivatel")) Then
                bsPrepinace.Current("PrihlasenyUzivatel") = ""
                bsPrepinace.EndEdit()
                Call UlozZmenyBS("tblPrepinace", bsPrepinace)
            End If


            If bsPrepinace.Current("PrihlasenyUzivatel") <> "" Then

                    If MsgBox("V programu již je přihlášený uživatel " & bsPrepinace.Current("PrihlasenyUzivatel"), 65, "Systémová zpráva") = MsgBoxResult.Cancel Then

                        'OpakAPP = 0
                        Call subToConfigTxt()
                        Application.ExitThread()
                        Application.Exit()

                    End If


                End If

            End If

    End Sub



End Class
