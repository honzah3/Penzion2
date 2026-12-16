Imports System.Net.Mail


Public Class Mail

    Private Noci As Integer = 0
    Private Dospeli As Integer = 0
    Private Deti As Integer = 0
    Private Osoby As Integer = 0
    Private DatumOd As String
    Private DatumDo As String
    Private strMailError As Boolean = False

    Private Sub Mail_Load(sender As Object, e As EventArgs) Handles Me.Load

        Try

            If strPismo > 0 Then
                ZmenLabel(Me, strPismo)
                MakeExcludedControlsExplicit(Me)
                Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
                ApplyFontToForm(Me, appFont)
            End If


            'Call subCopyFromDiskGoogle()
            'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.tblMail'. Můžete jej přesunout nebo jej odstranit podle potřeby.
            Me.TblMailTableAdapter.Fill(Me.DataPenzionDataSet.tblMail)
            'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.tblMailSMTP'. Můžete jej přesunout nebo jej odstranit podle potřeby.
            Me.TblMailSMTPTableAdapter.Fill(Me.DataPenzionDataSet.tblMailSMTP)

            Dim cn As New ADODB.Connection
            Dim rsObj As New ADODB.Recordset
            Dim rsZak As New ADODB.Recordset
            Dim rsMail As New ADODB.Recordset
            Dim rsMailSMTP As New ADODB.Recordset

            Dim strFilter As String

            cn.Open(con)
            rsObj.Open("qryObjednavka", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsMail.Open("tblMail", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsMailSMTP.Open("tblMailSMTP", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "ID=" & strID_Zakaznik
            rsZak.Filter = strFilter

            ' Načtení e-mailové adresy KOMU
            If Not rsZak.BOF And Not rsZak.EOF Then
                If Not IsDBNull(rsZak.Fields("E-mail").Value) Then
                    strEmailKomu = rsZak.Fields("E-mail").Value
                Else
                    strEmailKomu = "0"
                End If
            Else
                strEmailKomu = "0"
            End If


            strFilter = "ID=" & strID_Objednavka
            rsObj.Filter = strFilter

            ' Načtení položek z Objednávky
            strJmenoZakaznika = rsObj.Fields("ZakaznikJmeno").Value
            DatumOd = rsObj.Fields("DatumOd").Value
            DatumDo = rsObj.Fields("DatumDo").Value
            Noci = rsObj.Fields("PocetNoci").Value
            Dospeli = rsObj.Fields("Dospeli").Value
            Deti = CInt(rsObj.Fields("Deti_6_15").Value) + CInt(rsObj.Fields("Deti_2_6").Value) + CInt(rsObj.Fields("Deti_0_2").Value)
            Osoby = Dospeli + Deti

            Me.Text = "Mail zákazníkovi " & strJmenoZakaznika

            strFilter = "ID=" & strID_Mailu
            rsMail.Filter = strFilter

            strCisloMailu = rsMail.Fields("CisloMailu").Value

            ' Načtení nastavení SMTP
            strSMTP_ID = rsMailSMTP.Fields("ID").Value
            strSMTP = rsMailSMTP.Fields("SMTP").Value
            strPort = rsMailSMTP.Fields("Port").Value
            strMailLogin = rsMailSMTP.Fields("DomenaLogin").Value
            strMailPassword = rsMailSMTP.Fields("DomenaPassword").Value
            strOd = rsMailSMTP.Fields("MailKdo").Value

            If Not IsDBNull(rsMailSMTP.Fields("MailKdoJmeno").Value) Then
                strOdJmeno = rsMailSMTP.Fields("MailKdoJmeno").Value
            Else
                strOdJmeno = ""
            End If

            ' Načtení položek do formuláře Mail
            Me.TextBoxOd.Text = rsMailSMTP.Fields("DomenaLogin").Value
            Me.TextBoxKomu.Text = strEmailKomu
            Me.TextBoxPredmet.Text = rsMail.Fields("MailPredmet").Value
            Me.TextBoxText.Text = textZpravy()

            ' ID pro logování
            strObj = strID_Objednavka
            strZak = strID_Zakaznik

            ' Zobrazení comboboxu přepínání OD a volby pro odeslání kopií mailů
            If strAdresyMailKopie = "ANO" Then
                Me.CheckBoxHonza.Visible = True
                Me.CheckBoxInfo.Visible = True
                Me.ComboBoxOd.Visible = True
                Me.Label6.Visible = True
            Else
                Me.CheckBoxHonza.Visible = False
                Me.CheckBoxInfo.Visible = False

                Me.CheckBoxHonza.Checked = CheckState.Checked
                Me.CheckBoxInfo.Checked = CheckState.Checked

                Me.ComboBoxOd.Visible = False
                Me.Label6.Visible = False
            End If


            rsMail.Close()
            rsMailSMTP.Close()
            rsObj.Close()
            rsZak.Close()
            cn.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub Mail_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.F10 Then

            ' Odeslání Mailu
            Try
                If MsgBox("Opravdu chceš mail odeslat?", 292, "Odesílání mailu") = vbNo Then
                    MsgBox("Akce zrušena uživatelem.", MsgBoxStyle.Exclamation, "Zrušení mailu")
                    Exit Sub
                End If

                Cursor = Cursors.WaitCursor

                Call SubMailZakaznikovi()

                If strMailError = False Then
                    If Me.CheckBoxHonza.Checked = True Then Call SubMailHirschj_Volny_cz()
                    If Me.CheckBoxInfo.Checked = True Then Call SubMailInfo_zlebskalhotka_cz()
                End If

            Catch ex As Exception
                Cursor = Cursors.Default
                MsgBox("Odeslání mailu se nezdařilo." & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
                Exit Sub
            End Try

            Try
                Dim cn As New ADODB.Connection
                Dim rsObj As New ADODB.Recordset
                Dim strFilter As String

                cn.Open(con)
                rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

                strFilter = "ID=" & strID_Objednavka
                rsObj.Filter = strFilter

                ' Zapsání do Odpověď odeslána
                rsObj.Fields("OdpovedOdeslanaDatum").Value = Now.Date
                rsObj.Fields("ID_OdpovedOdeslanaForma").Value = 21

                ' Zapsání do Poznámka
                If IsDBNull(rsObj.Fields("Poznamka").Value) Or rsObj.Fields("Poznamka").Value = "" Or rsObj.Fields("Poznamka").Value = Nothing Then
                    rsObj.Fields("Poznamka").Value = strPoznamka
                    rsObj.Update()
                Else
                    rsObj.Fields("Poznamka").Value = rsObj.Fields("Poznamka").Value & vbCrLf & strPoznamka
                    rsObj.Update()
                End If

                ' Zapsání do Zaslán požadavek na závazné potvrzení objednávky
                If strID_Mailu = 1 Then
                    rsObj.Fields("ZavaznePozadavek").Value = True
                    rsObj.Fields("ZavaznePozadavekDatum").Value = Now.Date
                End If

                ' Zapsání do Závazně objednáno
                If strID_Mailu = 2 Then
                    rsObj.Fields("ZavazneDatum").Value = Now.Date
                    rsObj.Fields("ID_ZavazneForma").Value = 21
                End If

                ' Po odeslání Storno nastavit Zrušení objednávky
                If strID_Mailu = 5 Then
                    rsObj.Fields("ZrusenoDne").Value = Now.Date
                    rsObj.Fields("Zruseno").Value = True
                End If

                rsObj.Update()
                rsObj.Close()
                cn.Close()

            Catch ex As Exception
                Cursor = Cursors.Default
                MsgBox("Zapsání mailu do Poznámky se nezdařilo." & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
            End Try

        End If


    End Sub

    Private Sub ButtonOdeslat_Click(sender As Object, e As EventArgs) Handles ButtonOdeslat.Click

        Try

            If MsgBox("Opravdu chceš mail odeslat?", 292, "Odesílání mailu") = vbNo Then

                MsgBox("Akce zrušena uživatelem.", MsgBoxStyle.Exclamation, "Zrušení mailu")
                Exit Sub

            End If

            Cursor = Cursors.WaitCursor
            strPoznamka = ""

            Call SubMailZakaznikovi()

            If strMailError = False Then
                If Me.CheckBoxHonza.Checked = True Then Call SubMailHirschj_Volny_cz()
                If Me.CheckBoxInfo.Checked = True Then Call SubMailInfo_zlebskalhotka_cz()
            End If

        Catch ex As Exception
            Cursor = Cursors.Default
            MsgBox("Odeslání mailu se nezdařilo." & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
            Exit Sub
        End Try

        ' Odeslání Mailu
        If strMailError = False Then

            Try
                Dim cn As New ADODB.Connection
                Dim rsObj As New ADODB.Recordset
                Dim strFilter As String

                cn.Open(con)
                rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
                strFilter = "ID=" & strID_Objednavka
                rsObj.Filter = strFilter

                ' Zapsání do Odpověď odeslána
                rsObj.Fields("OdpovedOdeslanaDatum").Value = Now.Date
                rsObj.Fields("ID_OdpovedOdeslanaForma").Value = 21

                ' Zapsání do Poznámka
                If IsDBNull(rsObj.Fields("Poznamka").Value) Or rsObj.Fields("Poznamka").Value = "" Or rsObj.Fields("Poznamka").Value = Nothing Then
                    rsObj.Fields("Poznamka").Value = strPoznamka
                    rsObj.Update()
                Else
                    rsObj.Fields("Poznamka").Value = rsObj.Fields("Poznamka").Value & vbCrLf & strPoznamka
                    rsObj.Update()
                End If

                ' Zapsání do Zaslán požadavek na závazné potvrzení objednávky
                If strID_Mailu = 1 Then
                    rsObj.Fields("ZavaznePozadavek").Value = True
                    rsObj.Fields("ZavaznePozadavekDatum").Value = Now.Date
                End If

                ' Zapsání do Závazně objednáno
                If strID_Mailu = 2 Then
                    rsObj.Fields("ZavazneDatum").Value = Now.Date
                    rsObj.Fields("ID_ZavazneForma").Value = 21
                End If

                ' Po odeslání Storno nastavit Zrušení objednávky
                If strID_Mailu = 5 Then
                    rsObj.Fields("ZrusenoDne").Value = Now.Date
                    rsObj.Fields("Zruseno").Value = True
                End If

                rsObj.Update()

                rsObj.Close()
                cn.Close()

            Catch ex As Exception
                Cursor = Cursors.Default
                MsgBox("Zapsání mailu do Poznámky se nezdařilo." & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
            End Try

        End If

    End Sub

    Private Sub TblObjednavkaBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblObjednavkaBindingNavigatorSaveItem.Click
        'Me.Validate()
        'Me.TblObjednavkaBindingSource.EndEdit()
        'Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        'If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")
    End Sub

    Private Sub Mail_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        'Call subCopyToDiskGoogle()
        My.Forms.Objednavka.Show()

        'Call subCopyFromDiskGoogle()
        'TODO: This line of code loads data into the 'DataPenzionDataSet.tblObjednavka' table. You can move, or remove it, as needed.
        My.Forms.Objednavka.TblObjednavkaTableAdapter.Fill(My.Forms.Objednavka.DataPenzionDataSet.tblObjednavka)

        My.Forms.Objednavka.TblObjednavkaBindingSource.Position = My.Forms.Objednavka.TblObjednavkaBindingSource.Find("ID", strID_Objednavka)

    End Sub

    Function textZpravy()

        Try

            Dim cn As New ADODB.Connection
            Dim rsMail As New ADODB.Recordset

            Dim strFilter As String = ""

            cn.Open(con)
            rsMail.Open("tblMail", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "ID=" & strID_Mailu
            rsMail.Filter = strFilter


            Dim textUvod As String = rsMail.Fields("TextUvod").Value

            Dim Text1 As String
            Dim Text2 As String
            Dim Text3 As String
            Dim Text4 As String
            Dim Text5 As String
            Dim Text6 As String

            If Not IsDBNull(rsMail.Fields("Text1").Value) Then
                Text1 = rsMail.Fields("Text1").Value
            Else
                Text1 = ""
            End If

            If Not IsDBNull(rsMail.Fields("Text2").Value) Then
                Text2 = rsMail.Fields("Text2").Value
            Else
                Text2 = ""
            End If

            If Not IsDBNull(rsMail.Fields("Text3").Value) Then
                Text3 = rsMail.Fields("Text3").Value
            Else
                Text3 = ""
            End If

            If Not IsDBNull(rsMail.Fields("Text4").Value) Then
                Text4 = rsMail.Fields("Text4").Value
            Else
                Text4 = ""
            End If

            If Not IsDBNull(rsMail.Fields("Text5").Value) Then
                Text5 = rsMail.Fields("Text5").Value
            Else
                Text5 = ""
            End If

            If Not IsDBNull(rsMail.Fields("Text6").Value) Then
                Text6 = rsMail.Fields("Text6").Value
            Else
                Text6 = ""
            End If

            Dim TextDatum As String = DatumOd & " - " & DatumDo

            Dim strPocetNoci As String
            Select Case Noci
                Case 1
                    strPocetNoci = Noci & " noc"
                Case 2, 3, 4
                    strPocetNoci = Noci & " noci"
                Case Else
                    strPocetNoci = Noci & " nocí"
            End Select
            TextDatum = TextDatum & " (" & strPocetNoci & ")"

            ' Počet osob
            Dim textPocetOsob As String
            Select Case Osoby
                Case 0
                    textPocetOsob = ""
                Case 1
                    textPocetOsob = Osoby & " osoba"
                Case 2, 3, 4
                    textPocetOsob = Osoby & " osoby"
                Case Else
                    textPocetOsob = Osoby & " osob"
            End Select

            ' Počet Dospělých
            Dim textPocetDospeli As String
            Select Case Dospeli
                Case 0
                    textPocetDospeli = ""
                Case 1
                    textPocetDospeli = Dospeli & " dospělého"
                Case 2, 3, 4
                    textPocetDospeli = Dospeli & " dospělí"
                Case Else
                    textPocetDospeli = Dospeli & " dospělých"
            End Select

            ' Počet Dětí
            Dim textPocetDeti As String
            Select Case Deti
                Case 0
                    textPocetDeti = ""
                Case 1
                    textPocetDeti = Deti & " dítě"
                Case 2, 3, 4
                    textPocetDeti = Deti & " děti"
                Case Else
                    textPocetDeti = Deti & " dětí"
            End Select

            ' Vytvoření položky TextPocetOsob
            If Deti > 0 Then
                textPocetOsob = " pro " & textPocetOsob & " (" & textPocetDospeli & " a " & textPocetDeti & ")"
            Else
                textPocetOsob = " pro " & textPocetOsob
            End If

            ' Sestavení podpisu podle nastavení ComboBoxOd
            Dim textPozdrav = rsMail.Fields("TextPozdrav").Value
            Dim textPodpis1 = ""
            Dim textPodpis2 = ""
            Dim textPodpis3 = ""

            Select Case Me.ComboBoxOd.SelectedValue
                Case 1
                    If Not IsDBNull(rsMail.Fields("TextPodpis1").Value) Then
                        textPodpis1 = rsMail.Fields("TextPodpis1").Value
                        textPodpis2 = ""
                    Else
                        textPodpis1 = ""
                        textPodpis2 = ""
                    End If
                Case 2
                    If Not IsDBNull(rsMail.Fields("TextPodpis2").Value) Then
                        textPodpis2 = rsMail.Fields("TextPodpis2").Value
                    Else
                        textPodpis2 = ""
                    End If

                    If Not IsDBNull(rsMail.Fields("TextPodpis3").Value) Then
                        textPodpis3 = rsMail.Fields("TextPodpis3").Value
                    Else
                        textPodpis3 = ""
                    End If
            End Select

            ' Sestavení textu zprávy
            textZpravy = textUvod

            If Text1 <> "" Then
                textZpravy = textZpravy & vbCrLf & Text1
            End If

            Select Case strID_Mailu
                Case 1  ' potvrzení volné kapacity
                    textZpravy = textZpravy & " " & TextDatum & " " & textPocetOsob & " "
                Case 2  ' potvrzení rezervace
                    textZpravy = textZpravy & " " & TextDatum & " " & textPocetOsob & " "
                Case 3  ' odmítnutí požadavku
                    textZpravy = textZpravy & " " & TextDatum & " "
                Case 4  ' upomínka
                    textZpravy = textZpravy & " " & TextDatum & " "
                Case 5  ' storno
                    textZpravy = textZpravy & " " & TextDatum & " "
            End Select


            If Text2 <> "" Then
                If Text2 = "." Then
                    textZpravy = RTrim(textZpravy) & Text2
                Else
                    textZpravy = textZpravy & Text2
                End If

            End If

            If Text3 <> "" Then
                textZpravy = textZpravy & vbCrLf & Text3
            End If

            If Text4 <> "" Then
                textZpravy = textZpravy & vbCrLf & Text4
            End If

            If Text5 <> "" Then
                textZpravy = textZpravy & vbCrLf & Text5
            End If

            If Text6 <> "" Then
                textZpravy = textZpravy & vbCrLf & Text6
            End If

            textZpravy = textZpravy & vbCrLf & textPozdrav

            If textPodpis1 <> "" Then
                textZpravy = textZpravy & vbCrLf & textPodpis1
            End If

            If textPodpis2 <> "" Then
                textZpravy = textZpravy & vbCrLf & textPodpis2
            End If

            If textPodpis3 <> "" Then
                textZpravy = textZpravy & vbCrLf & textPodpis3
            End If

            rsMail.Close()
            cn.Close()

            Return textZpravy

        Catch ex As Exception
            MsgBox("Zpráva nebyla vytvořena." & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Function

    Private Sub SubMailZakaznikovi()

        Dim Mail As New System.Net.Mail.MailMessage
        Dim SMTP As New Net.Mail.SmtpClient(strSMTP)

        SMTP.Host = strSMTP
        SMTP.UseDefaultCredentials = False
        SMTP.Credentials = New System.Net.NetworkCredential(strMailLogin, strMailPassword)
        SMTP.Port = strPort
        SMTP.EnableSsl = True
        'SMTP.ClientCertificates - certifikát pro odesílanou poštu

        If strOdJmeno = "" Then
            Mail.From = New System.Net.Mail.MailAddress(Me.TextBoxOd.Text)
        Else
            Mail.From = New System.Net.Mail.MailAddress(Me.TextBoxOd.Text, "Jan Hirsch")
        End If

        Mail.To.Add(New System.Net.Mail.MailAddress(Me.TextBoxKomu.Text))
        Mail.Subject = Me.TextBoxPredmet.Text
        Mail.Body = Me.TextBoxText.Text

        Try
            SMTP.Send(Mail)

            strMailError = False
            MsgBox("Mail byl úspěšně odeslán.", MsgBoxStyle.Information, "Odesílání mailu")

        Catch ex As Exception
            Cursor = Cursors.Default
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
            strMailError = True
            Exit Sub
        End Try

        ' Zápis do Logů
        Call subLog("AUTOMATICKY GENEROVANÝ MAIL     " & strCisloMailu & "     OD:  " & Me.TextBoxOd.Text & "     KOMU:  " & TextBoxKomu.Text, strObj, strZak)
        If strID_Mailu = 5 Then
            Call subLog("OBJEDNÁVKA     (" & strJmenoZakaznika & ")     zrušení objednávky", strObj, strZak)
        End If

        Call subCopyToDiskGoogle()

        ' Zápis do Poznámky
        If strPoznamka = "" Then
            strPoznamka = "- " & strCisloMailu & "     OD:  " & Me.TextBoxOd.Text & "     KOMU:  " & Me.TextBoxKomu.Text & "     (" & System.DateTime.Now.ToString & ") "
        Else
            strPoznamka = strPoznamka & vbCrLf & "- " & strCisloMailu & "     OD:  " & Me.TextBoxOd.Text & "     KOMU:  " & Me.TextBoxKomu.Text & "     (" & System.DateTime.Now.ToString & ") "
        End If

        Mail.Dispose()

    End Sub

    Private Sub SubMailHirschj_Volny_cz()

        Try
            Dim Mail As New System.Net.Mail.MailMessage
            Dim SMTP As New Net.Mail.SmtpClient(strSMTP)

            SMTP.Host = strSMTP
            SMTP.UseDefaultCredentials = False
            SMTP.Credentials = New System.Net.NetworkCredential(strMailLogin, strMailPassword)
            SMTP.Port = strPort
            SMTP.EnableSsl = True
            'SMTP.ClientCertificates - certifikát pro odesílanou poštu

            ' Odeslání kopie mailu na hirschj@volny.cz
            If Me.CheckBoxHonza.Checked = True Then
                If strOdJmeno = "" Then
                    Mail.From = New System.Net.Mail.MailAddress(Me.TextBoxOd.Text)
                Else
                    Mail.From = New System.Net.Mail.MailAddress(Me.TextBoxOd.Text, "Jan Hirsch")
                End If

                Mail.To.Add(New System.Net.Mail.MailAddress("hirschj@volny.cz"))
                Mail.Subject = Me.TextBoxPredmet.Text & " - KOPIE"
                Mail.Body = "Toto je kopie mailu pro " & strJmenoZakaznika & vbCrLf & vbCrLf & Me.TextBoxText.Text
                SMTP.Send(Mail)

                ' Zápis do Logů
                Call subLog("AUTOMATICKY GENEROVANÝ MAIL (kopie)     " & strCisloMailu & "     OD:  " & Me.TextBoxOd.Text & "     KOMU: hirschj@volny.cz", strObj, strZak)
                Call subCopyToDiskGoogle()

                ' Zápis do Poznámky
                If strPoznamka = "" Then
                    strPoznamka = "- " & strCisloMailu & " (kopie)     OD:  " & Me.TextBoxOd.Text & "     KOMU:  hirschj@volny.cz" & "     (" & System.DateTime.Now.ToString & ") "
                Else
                    strPoznamka = strPoznamka & vbCrLf & "- " & strCisloMailu & " (kopie)     OD:  " & Me.TextBoxOd.Text & "     KOMU:  hirschj@volny.cz" & "     (" & System.DateTime.Now.ToString & ") "
                End If

            End If

            Mail.Dispose()

        Catch ex As Exception

            Cursor = Cursors.Default
            MsgBox("Odeslání mailu se nezdařilo." & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub SubMailInfo_zlebskalhotka_cz()

        Try
            Dim Mail As New System.Net.Mail.MailMessage
            Dim SMTP As New Net.Mail.SmtpClient(strSMTP)

            SMTP.Host = strSMTP
            SMTP.UseDefaultCredentials = False
            SMTP.Credentials = New System.Net.NetworkCredential(strMailLogin, strMailPassword)
            SMTP.Port = strPort
            SMTP.EnableSsl = True
            'SMTP.ClientCertificates - certifikát pro odesílanou poštu

            ' Odeslání kopie mailu na info@zlebskalhotka.cz
            If Me.CheckBoxInfo.Checked = True Then
                If strOdJmeno = "" Then
                    Mail.From = New System.Net.Mail.MailAddress(Me.TextBoxOd.Text)
                Else
                    Mail.From = New System.Net.Mail.MailAddress(Me.TextBoxOd.Text, "Jan Hirsch")
                End If

                Mail.To.Add(New System.Net.Mail.MailAddress("info@zlebskalhotka.cz"))
                Mail.Subject = Me.TextBoxPredmet.Text & " - KOPIE"
                Mail.Body = "Toto je kopie mailu pro " & strJmenoZakaznika & vbCrLf & vbCrLf & Me.TextBoxText.Text
                SMTP.Send(Mail)

                ' Zápis do Logů
                Call subLog("AUTOMATICKY GENEROVANÝ MAIL (kopie)     " & strCisloMailu & "     OD:  " & Me.TextBoxOd.Text & "     KOMU:  info@zlebskalhotka.cz", strObj, strZak)
                Call subCopyToDiskGoogle()

                ' Zápis do Poznámky
                If strPoznamka = "" Then
                    strPoznamka = "- " & strCisloMailu & " (kopie)     OD:  " & Me.TextBoxOd.Text & "     KOMU:  info@zlebskalhotka.cz" & "     (" & System.DateTime.Now.ToString & ") "
                Else
                    strPoznamka = strPoznamka & vbCrLf & "- " & strCisloMailu & " (kopie)     OD:  " & Me.TextBoxOd.Text & "     KOMU:  info@zlebskalhotka.cz" & "     (" & System.DateTime.Now.ToString & ") "
                End If

            End If

            Mail.Dispose()

        Catch ex As Exception

            Cursor = Cursors.Default
            MsgBox("Odeslání mailu se nezdařilo." & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try


    End Sub

    Private Sub ComboBoxOd_TextChanged(sender As Object, e As EventArgs) Handles ComboBoxOd.TextChanged

        Dim cn As New ADODB.Connection
        Dim rsMailSMTP As New ADODB.Recordset

        Dim strFilter As String = ""

        cn.Open(con)
        rsMailSMTP.Open("tblMailSMTP", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

        If Not IsNothing(Me.ComboBoxOd.SelectedValue) Then
            strFilter = "ID=" & Me.ComboBoxOd.SelectedValue
            rsMailSMTP.Filter = strFilter
        End If

        If rsMailSMTP.BOF Or rsMailSMTP.EOF Then
            rsMailSMTP.Close()
            cn.Close()
            Exit Sub

        End If

        ' Načtení nastavení SMTP
        strSMTP_ID = rsMailSMTP.Fields("ID").Value
        strSMTP = rsMailSMTP.Fields("SMTP").Value
        strPort = rsMailSMTP.Fields("Port").Value
        strMailLogin = rsMailSMTP.Fields("DomenaLogin").Value
        strMailPassword = rsMailSMTP.Fields("DomenaPassword").Value
        strOd = rsMailSMTP.Fields("MailKdo").Value

        If Not IsDBNull(rsMailSMTP.Fields("MailKdoJmeno").Value) Then
            strOdJmeno = rsMailSMTP.Fields("MailKdoJmeno").Value
        Else
            strOdJmeno = ""
        End If

        ' Načtení položek do formuláře Mail
        Me.TextBoxOd.Text = rsMailSMTP.Fields("DomenaLogin").Value
        Me.TextBoxText.Text = textZpravy()

        If strSMTP_ID = 2 Then
            Me.CheckBoxInfo.Checked = CheckState.Unchecked
        End If

        rsMailSMTP.Close()
        cn.Close()

    End Sub

    Private Sub Mail_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

    Private Sub Mail_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged

        If Me.Visible = True Then
            ' Okno se otvírá

        Else
            ' Okno se zavírá


        End If

    End Sub


End Class