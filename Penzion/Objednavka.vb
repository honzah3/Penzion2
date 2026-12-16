Imports System.ComponentModel

Public Class Objednavka

    Private strEmail As String

    Private Sub TblObjednavkaBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblObjednavkaBindingNavigatorSaveItem.Click

        'Uložení(dat)
        Call SubSaveObjednavka()

    End Sub

    Private Sub Objednavka_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        Try

            Cursor = Cursors.WaitCursor

            If strNovaObjednavka = True And Me.CheckBoxUbytovani.CheckState = CheckState.Checked Then
                ' Když je nová objednávka na ubytování
                strNovaObsazenost = True
                strNovaPlatba = True

                If admLite = False Then
                    My.Forms.Obsazenost.Show()
                Else
                    My.Forms.PrehledObjednavek.Show()
                End If

                strNovaObjednavka = False

            Else
                ' Když se přepíná do okna PrehledObjednavek
                strNovaObjednavka = False
                strNovaObsazenost = False
                strNovaPlatba = False

                If strCloseToPrehled = True Then
                    'strNovaObjednavka = False
                    'strNovaPlatba = False
                    If strRezimOpravyChybKontrolyDat = False Then
                        My.Forms.PrehledObjednavek.Show()
                    Else
                        My.Forms.KontrolaDatCelkova.Show()
                    End If
                End If

            End If

            'strFilterObjednavek = strFilterObjednavekOld

            ' Zobrazení návratového kódu
            Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Objednavka_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            If Me.CheckBoxUbytovani.CheckState = CheckState.Checked And Me.DatumDoDateTimePicker.Value <= Me.DatumOdDateTimePicker.Value Then
                MsgBox("Datum Do musí být větší než Datum Od." & vbCrLf & "Oprav datum.", 16, "Systémová zpráva")
                Me.DatumDoDateTimePicker.Focus()
                e.Cancel = True
                Exit Sub
            End If

            If Me.CheckBoxUbytovani.CheckState = CheckState.Unchecked And Me.CheckBoxAkceRestaurace.CheckState = CheckState.Unchecked Then
                MsgBox("Musí být zatrženo Ubytování nebo Akce v restauraci." & vbCrLf & "", 16, "Systémová zpráva")
                e.Cancel = True
                Exit Sub
            End If

            '' Zjištění příjmení a jména zákazníka
            strZakaznik = Me.PrijmeniTextBox.Text & " " & Me.JmenoTextBox.Text

            ' Přepočet počtu nocí
            Call PocetNoci()

            'Uložení(dat)
            Call SubSaveObjednavka()
            Call subCopyToDiskGoogle()

            ' Načtení ID Objednávky a Zákazníka
            strID_Zakaznik = Me.ID_ZakaznikTextBox.Text
            strID_Objednavka = Me.IDTextBox.Text

            ' Zapsání záznamu do Ubytovací knihy
            If strZruseno = False And strNovaObjednavka = True Then
                Call subPridaniZaznamuUbytovaciKniha()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Objednavka_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        Try

            ' Vynucený Konec programu
            If Control.ModifierKeys = 131072 And e.KeyCode = Keys.Delete Then
                Call SubExit()
            End If

            'Nápověda
            If e.KeyCode = Keys.F1 Then
                My.Forms.HelpObjednavka.ShowDialog()
            End If

            ' F2 - Zákazník
            If e.KeyCode = Keys.F2 Then
                Cursor = Cursors.WaitCursor
                strNovyZakaznik = "False"
                strID_Zakaznik = Me.ID_ZakaznikTextBox.Text
                strID_Objednavka = Me.IDTextBox.Text

                'Call subWriteBackKod("O")
                My.Forms.Zakaznik.Show()
                My.Forms.Zakaznik.TblZakaznikBindingSource.Position = My.Forms.Zakaznik.TblZakaznikBindingSource.Find("ID", strID_Zakaznik)
                strCloseToPrehled = False
                Me.Close()

            End If

            ' F4 - Obsazenost
            If e.KeyCode = Keys.F4 Then

                If Me.CheckBoxUbytovani.Checked = True Then

                    Cursor = Cursors.WaitCursor
                    'Uložení dat
                    Call SubSaveObjednavka()

                    ' Zjištění ID Objednávky a ID Zakaznika
                    strID_Objednavka = Me.IDTextBox.Text
                    strID_Zakaznik = Me.ID_ZakaznikTextBox.Text

                    ' Zjištění příjmení a jména zákazníka
                    strZakaznik = Me.PrijmeniTextBox.Text & " " & Me.JmenoTextBox.Text

                    ' Načtení proměnných pro zápis logů a načtní jména
                    strObj = strID_Objednavka
                    strZak = strID_Zakaznik
                    strJmenoLog = fncJmenoZakaznika(strZak)

                    strCloseToPrehled = False

                    If strNovaObjednavka = True Then
                        strNovaObsazenost = True
                        strNovaPlatba = True
                    Else
                        strNovaObsazenost = False
                        strNovaPlatba = False
                        My.Forms.Obsazenost.Show()
                    End If

                    Me.Close()

                End If

            End If

            ' F5 - Platby
            If e.KeyCode = Keys.F5 Then

                If Me.CheckBoxUbytovani.Checked = True Then

                    Cursor = Cursors.WaitCursor
                    'Uložení dat
                    Call SubSaveObjednavka()

                    ' Zjištění příjmení a jména zákazníka
                    strZakaznik = Me.PrijmeniTextBox.Text & " " & Me.JmenoTextBox.Text

                    ' Zjištění ID Objednávky a ID Zakaznika
                    strID_Objednavka = Me.IDTextBox.Text
                    strID_Zakaznik = Me.ID_ZakaznikTextBox.Text

                    ' Kontrola ubytování hostů
                    Call subKontrolaPoctuUbytovanychZObjednavek(False)
                    Call subVysledekKontroly()

                    If strVysledekKontrolyUbytovani > 1 Then

                        MsgBox("Chyba v ubytování na pokojích. Nelze přejít do modulu Platby." & vbCrLf & strStringChybaUbytovani, MsgBoxStyle.Critical, "Systémová zpráva")
                        Exit Sub

                    End If

                    strCloseToPrehled = False

                    My.Forms.Platby.Show()
                    Me.Close()

                End If

            End If

            ' F8 - Poznámka
            If e.KeyCode = Keys.F8 Then
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)

                strCloseToPrehled = False
                strPoznamkaClose = "Objednavka"
                My.Forms.Poznamka.Show()
                Me.Close()
            End If


            ' F9 - Odblokování když ZAPLACENO
            If admObjednavka = 1 Then
                If e.KeyCode = Keys.F9 And strZaplaceno = True Then
                    strZaplaceno = False
                    Me.Text = "Objednávka"
                    Me.LabelZaplaceno.Visible = False
                    Call ObjednavkaRights()
                End If
            End If

            '    ' Zrušení objednávky
            '    If e.KeyCode = Keys.Delete Then
            '        If strZruseno = False Then
            '            If MsgBox("Chcete opravdu zrušit tuto objednávku?", MsgBoxStyle.OkCancel) = vbOK Then
            '                strZruseno = True
            '                Me.Text = "Zrušená objednávka"
            '                Me.ButtonZruseniObjednavky.Text = "Obnovení objednávky"
            '                Me.ButtonZruseniObjednavky.BackColor = Color.LightGreen
            '                Me.LabelZruseno.Visible = True
            '                Me.TblObjednavkaBindingSource.Current("Zruseno") = True

            '                Me.ZrusenoDneTextBox.Visible = True
            '                Me.ZrusenoDneLabel.Visible = True
            '                Me.ZrusenoDneTextBox.Text = Date.Now

            '                Me.LabelZavazneObjednano.Visible = False
            '                Me.LabelZaplaceno.Visible = False
            '                Me.LabelZruseno.Visible = True

            '                'Uložení(dat)
            '                Call SubSaveObjednavka()

            '                ' Vymazání z Ubytovací knihy podrobně
            '                strID_Zakaznik = Me.ID_ZakaznikTextBox.Text
            '                strID_Objednavka = Me.IDTextBox.Text

            '                If strZruseno = True Then
            '                    Call SubVymazaniZaznamu()
            '                End If

            '                ' Načtení proměnných a jména pro logy
            '                strObj = strID_Objednavka
            '                strZak = strID_Zakaznik
            '                StrJmenoLog=fncJmenoZakaznika(strZak)

            '                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") OBJEDNÁVKA ZRUŠENA", strObj, strZak)
            '            Else
            '                Exit Sub
            '            End If
            '        Else
            '            Exit Sub
            '        End If
            '    End If

            '    ' Obnovení objednávky
            '    If Control.ModifierKeys = 131072 And e.KeyCode = Keys.Insert Then
            '        If strZruseno = True Then
            '            If MsgBox("Chcete opravdu obnovit tuto objednávku?", MsgBoxStyle.OkCancel) = vbOK Then
            '                strZruseno = False
            '                Me.Text = "Objednávka"
            '                Me.ButtonZruseniObjednavky.Text = "Zrušení objednávky"
            '                Me.ButtonZruseniObjednavky.BackColor = Color.LightPink
            '                Me.LabelZruseno.Visible = False
            '                Me.TblObjednavkaBindingSource.Current("Zruseno") = False

            '                Me.ZrusenoDneTextBox.Text = "0"
            '                Me.ZrusenoDneTextBox.Visible = False
            '                Me.ZrusenoDneLabel.Visible = False

            '                ' Zobrazení labelů Závazně objednáno a Zaplaceno
            '                Dim strZavazneDatum As String
            '                strZavazneDatum = CStr(Me.TextBoxZavazneDatum.Text)
            '                If Not IsNothing(strZavazneDatum) And strZavazneDatum <> "0" Then
            '                    Me.LabelZavazneObjednano.Visible = True
            '                End If

            '                If strZaplaceno = True Then
            '                    Me.LabelZavazneObjednano.Visible = False
            '                    Me.LabelZaplaceno.Visible = True
            '                End If

            '                'Uložení(dat)
            '                Call SubSaveObjednavka()

            '                ' Zapsání do Ubytovací knihy podrobně
            '                strID_Zakaznik = Me.ID_ZakaznikTextBox.Text
            '                strID_Objednavka = Me.IDTextBox.Text

            '                If strZruseno = False Then
            '                    Call subPridaniZaznamuUbytovaciKniha()
            '                End If

            '                ' Načtení proměnných a jména pro logy
            '                strObj = strID_Objednavka
            '                strZak = strID_Zakaznik
            '                StrJmenoLog=fncJmenoZakaznika(strZak)

            '                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") OBJEDNÁVKA OBNOVENA", strObj, strZak)
            '            Else
            '                Exit Sub
            '            End If
            '        Else
            '            Exit Sub
            '        End If
            '    End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Objednavka_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            If strPismo > 0 Then
                ZmenLabel(Me, strPismo)
                MakeExcludedControlsExplicit(Me)
                Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
                ApplyFontToForm(Me, appFont)
            End If

            'Me.AutoScaleMode = AutoScaleMode.Dpi

            'Call subCopyFromDiskGoogle()

            'TODO: This line of code loads data into the 'DataPenzionDataSet.regKomunikaceZavazne' table. You can move, or remove it, as needed.
            'Me.RegKomunikaceZavazneTableAdapter.FillByText(Me.DataPenzionDataSet.regKomunikaceZavazne)
            'TODO: This line of code loads data into the 'DataPenzionDataSet.regKomunikace' table. You can move, or remove it, as needed.
            Me.RegKomunikaceTableAdapter.FillByText(Me.DataPenzionDataSet.regKomunikace)
            'TODO: This line of code loads data into the 'DataPenzionDataSet.tblZakaznik' table. You can move, or remove it, as needed.
            Me.TblZakaznikTableAdapter.Fill(Me.DataPenzionDataSet.tblZakaznik)
            'TODO: This line of code loads data into the 'DataPenzionDataSet.tblObjednavka' table. You can move, or remove it, as needed.
            Me.TblObjednavkaTableAdapter.Fill(Me.DataPenzionDataSet.tblObjednavka)

            Me.TblObjednavkaBindingSource.Position = Me.TblObjednavkaBindingSource.Find("ID", strID_Objednavka)
            Me.TblZakaznikBindingSource.Position = Me.TblZakaznikBindingSource.Find("ID", strID_Zakaznik)

            ' Proměnná určuje, zda se při zavření přepne do PrehledObjednavek
            strCloseToPrehled = True

            ' Proměnná určuje, zda byla objednávka zaplacena
            strZaplaceno = Me.TblObjednavkaBindingSource.Current("Zaplaceno").ToString()

            ' Proměnná určuje, zda byla objednávka zrušena
            strZruseno = Me.TblObjednavkaBindingSource.Current("Zruseno").ToString()


            '' Přístup k položkám UBYTOVÁNÍ, STRAVOVANI, AKCE V RESTAURACI
            'Call SubObjednavkaPristup()

            ' ZÁVAZNĚ OBJEDNÁNO
            Dim strZavazneDatum As String
            strZavazneDatum = CStr(Me.TextBoxZavazneDatum.Text)

            If strZavazneDatum = Nothing Or strZavazneDatum = "0" Or strZaplaceno = True Then
                Me.LabelZavazneObjednano.Visible = False
            Else
                ' vycentrování umístění položky
                Dim strFormSirka As Integer = Me.Width
                Dim strPolozkaSirka As Integer = Me.LabelZavazneObjednano.Size.Width
                Dim strX As Integer = strFormSirka / 2 - strPolozkaSirka / 2
                Dim strY As Integer = Me.LabelZavazneObjednano.Location.Y
                Me.LabelZavazneObjednano.Location = New Point(strX, strY)

                Me.LabelZavazneObjednano.Visible = True
            End If

            ' ZAPLACENO
            If strZaplaceno = True Then

                ' vycentrování umístění položky
                Dim strFormSirka As Integer = Me.Width
                Dim strPolozkaSirka As Integer = Me.LabelZaplaceno.Size.Width
                Dim strX As Integer = strFormSirka / 2 - strPolozkaSirka / 2
                Dim strY As Integer = Me.LabelZaplaceno.Location.Y
                Me.LabelZaplaceno.Location = New Point(strX, strY)

                Me.LabelZavazneObjednano.Visible = False
                Me.LabelZruseno.Visible = False
                Me.LabelZaplaceno.Visible = True

                Me.ButtonZruseniObjednavky.Visible = False

            Else
                Me.LabelZaplaceno.Visible = False
                Me.ButtonZruseniObjednavky.Visible = True
            End If

            ' ZRUŠENO
            If strZruseno = True Then
                ' text v tlačítku ZRUŠENÍ OBJEDNÁVKY
                Me.ButtonZruseniObjednavky.Text = "Obnovení objednávky"
                Me.ButtonZruseniObjednavky.BackColor = Color.LightGreen

                ' vycentrování umístění položky
                Dim strFormSirka As Integer = Me.Width
                Dim strPolozkaSirka As Integer = Me.LabelZruseno.Size.Width
                Dim strX As Integer = strFormSirka / 2 - strPolozkaSirka / 2
                Dim strY As Integer = Me.LabelZruseno.Location.Y
                Me.LabelZruseno.Location = New Point(strX, strY)

                Me.LabelZavazneObjednano.Visible = False
                Me.LabelZaplaceno.Visible = False
                Me.LabelZruseno.Visible = True

                ' nastavení nadpisu a visible Zrušeno dne
                Me.Text = "Zrušená objednávka"
                Me.ZrusenoDneTextBox.Visible = True
                Me.ZrusenoDneLabel.Visible = True

                Me.ButtonKonec.Select()
            Else
                ' text v tlačítku ZRUŠENÍ OBJEDNÁVKY
                Me.ButtonZruseniObjednavky.Text = "Zrušení objednávky"
                Me.ButtonZruseniObjednavky.BackColor = Color.LightPink
                Me.LabelZruseno.Visible = False

                ' nastavení nadpisu a visible Zrušeno dne
                Me.ZrusenoDneTextBox.Visible = False
                Me.ZrusenoDneLabel.Visible = False
                If strZaplaceno = True Then
                    Me.Text = "Objednávka (záznam uzamčen)"
                Else
                    Me.Text = "Objednávka"
                End If

            End If


            ' Visible labelu POVOLIT EXPORT DO KALENDÁŘE
            'If CalendarCheckBox.Checked = True And strPrirustkovyCalendar = True Then
            '    Me.ButtonUvolneni.Visible = True
            'Else
            '    Me.ButtonUvolneni.Visible = False
            'End If


            '' Přístup k položkám UBYTOVÁNÍ, STRAVOVANI, AKCE V RESTAURACI
            'Call SubObjednavkaPristup()

            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' OTESTOVÁNÍ PŘEPÍNAČŮ
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            Dim cn As New ADODB.Connection
            Dim rsPrep As New ADODB.Recordset

            cn.Open(con)
            rsPrep.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            ' PŘEPÍNAČ Kalendář
            strPrirustkovyCalendar = rsPrep.Fields("CalendarPrirustkovy").Value

            'If strPrirustkovyCalendar = True Then
            '    'Me.ButtonUvolneni.Visible = True
            '    Me.CalendarCheckBox.Visible = True
            '    Me.CalendarLabel2.Visible = True
            'Else
            '    'Me.ButtonUvolneni.Visible = False
            '    Me.CalendarCheckBox.Visible = False
            '    Me.CalendarLabel2.Visible = False
            'End If

            ' PŘEPÍNAČ Projednáno s Liborem dne
            If strProjednanoSLiborem = "ANO" Then
                Me.DatumLiborTextBox.Visible = True
                Me.DatumLiborLabel.Visible = True
            Else
                'If strLogin = "admin" Then
                '    Me.DatumLiborTextBox.Visible = True
                '    Me.DatumLiborLabel.Visible = True
                'Else
                Me.DatumLiborTextBox.Visible = False
                Me.DatumLiborLabel.Visible = False
                'End If
            End If

            rsPrep.Close()

            ' Automatické generování MAILU
            Dim rsZak As New ADODB.Recordset
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            Dim strFilter As String
            strFilter = "ID=" & Me.ID_ZakaznikTextBox.Text
            rsZak.Filter = strFilter

            If Not IsDBNull(rsZak.Fields("E-mail").Value) Then
                strEmail = rsZak.Fields("E-mail").Value
                'Me.ButtonMail.Enabled = True
            Else
                'Me.ButtonMail.Enabled = False
                strEmail = "0"
            End If

            rsZak.Close()
            cn.Close()


            ' Kontrola překročení počtu lůžek VISIBLE
            If Me.CheckBoxUbytovani.Checked = True And fncPrekroceniPoctuLuzek(Me.IDTextBox.Text) = True Then
                Me.KontrolaPrekroceniPoctuLuzekCheckBox.Visible = True
                Me.KontrolaPrekroceniPoctuLuzekLabel.Visible = True
            Else
                Me.KontrolaPrekroceniPoctuLuzekCheckBox.Visible = False
                Me.KontrolaPrekroceniPoctuLuzekLabel.Visible = False
            End If

            'Me.ClientSize = New Size(Me.Width, Me.Height + 3)

            ' Stanovení dne v týdnu
            Dim dOd As DateTime = Me.DatumOdDateTimePicker.Value
            Dim dDo As DateTime = Me.DatumDoDateTimePicker.Value
            Me.TextBoxDenOd.Text = dOd.ToString("ddd")
            Me.TextBoxDenDo.Text = dDo.ToString("ddd")

            If strNovaObjednavka = "False" Then
                Me.ButtonKonec.Focus()
            End If


            ' Přístupová práva
            Call ObjednavkaRights()

            ' Přístp k tlačítkům podle admLite
            If admLite = True Then
                Me.ButtonObsazeniPokoju.Visible = False
                Me.ButtonPlatby.Visible = False
            End If

            ' ID pro logování
            strObj = Me.IDTextBox.Text
            'strObj = strID_Objednavka
            strZak = strID_Zakaznik


            '' Položky závazného potvrzení pouze pro Ubytování
            'If Me.CheckBoxUbytovani.Checked = False Then
            '    Me.ZavaznePozadavekDatumLabel2.Visible = False
            'Else
            '    Me.ZavaznePozadavekDatumLabel2.Visible = True
            'End If



            'Me.ButtonKonec.Width = 200
            'Me.ButtonKonec.Height = 100
            'Me.ButtonKonec.Location = New Point(996, 450)
            'Me.ButtonKonec.Visible = True


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CheckBoxUbytovani_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles CheckBoxUbytovani.Click

        Try
            If Me.CheckBoxUbytovani.Checked = False Then
                If MsgBox("Opravdu chcete zrušit Ubytování?", 36, "Systémová zpráva") = vbNo Then
                    Me.CheckBoxUbytovani.Checked = True
                Else
                    Call ZrusitUbytovani()

                    ' Načtení proměnných a jména pro logy
                    strObj = strID_Objednavka
                    strZak = strID_Zakaznik
                    strJmenoLog = fncJmenoZakaznika(strZak)

                    Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna UBYTOVÁNÍ - na: " & Me.CheckBoxUbytovani.CheckState, strObj, strZak)
                    Call subCopyToDiskGoogle()
                End If
            Else
                If Me.DatumDoDateTimePicker.Value <= Me.DatumOdDateTimePicker.Value Then
                    MsgBox("Datum Do musí být větší než Datum Od.", 16, "Systémová zpráva")
                    Me.CheckBoxUbytovani.Checked = False
                    Me.DatumDoDateTimePicker.Focus()
                Else
                    Me.TextBoxDospeli.Focus()
                End If

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)

                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna UBYTOVÁNÍ - na: " & Me.CheckBoxUbytovani.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()

            End If

            ' Kontrola překročení počtu lůžek VISIBLE
            If Me.CheckBoxUbytovani.Checked = True And fncPrekroceniPoctuLuzek(Me.IDTextBox.Text) = True Then
                Me.KontrolaPrekroceniPoctuLuzekCheckBox.Visible = True
                Me.KontrolaPrekroceniPoctuLuzekLabel.Visible = True
            Else
                Me.KontrolaPrekroceniPoctuLuzekCheckBox.Visible = False
                Me.KontrolaPrekroceniPoctuLuzekLabel.Visible = False
            End If

            If strNovaObjednavka = "True" Then
                If Me.CheckBoxUbytovani.Checked = True Then
                    If Me.DatumDoDateTimePicker.Value <= Me.DatumOdDateTimePicker.Value Then
                        MsgBox("Datum Do musí být větší než Datum Od.", 16, "Systémová zpráva")
                        Me.DatumDoDateTimePicker.Focus()
                    Else
                        Me.TextBoxDospeli.Focus()
                    End If
                End If
            End If

            ' Automatické generování mailu 
            Dim cn As New ADODB.Connection
            Dim rsZak As New ADODB.Recordset
            cn.Open(con)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            Dim strFilter As String
            strFilter = "ID=" & Me.ID_ZakaznikTextBox.Text
            rsZak.Filter = strFilter

            If Not IsDBNull(rsZak.Fields("E-mail").Value) Then
                strEmailKomu = rsZak.Fields("E-mail").Value
            Else
                strEmailKomu = "0"
            End If

            If strEmailKomu <> "0" And Me.CheckBoxUbytovani.Checked And strZruseno = False And strZaplaceno = False Then
                Me.ButtonMail.Enabled = True
            Else
                Me.ButtonMail.Enabled = False
            End If

            rsZak.Close()
            cn.Close()


            ' Nastavení přístupu do položek
            Call UbytovaniEnabled()
            Call StravovaniEnabled()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CheckBoxStravovani_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles CheckBoxStravovani.Click

        Try
            If Me.CheckBoxStravovani.Checked = False Then

                If MsgBox("Opravdu chcete zrušit Stravování?", 36, "Systémová zpráva") = vbNo Then
                    Me.CheckBoxStravovani.CheckState = CheckState.Checked
                Else
                    Call ZrusitStravovani()

                    ' Načtení proměnných a jména pro logy
                    strObj = strID_Objednavka
                    strZak = strID_Zakaznik
                    strJmenoLog = fncJmenoZakaznika(strZak)
                    Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna STRAVOVÁNÍ - na: " & Me.CheckBoxStravovani.CheckState, strObj, strZak)
                    Call subCopyToDiskGoogle()
                End If

            Else
                Me.TextBoxVecerePocet.Focus()

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna STRAVOVÁNÍ - na: " & Me.CheckBoxStravovani.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

            If strNovaObjednavka = "True" Then
                If Me.CheckBoxStravovani.CheckState = 1 Then
                    Me.TextBoxVecerePocet.Focus()
                End If
            End If

            Call StravovaniEnabled()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonZakaznik_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonZakaznik.Click

        Cursor = Cursors.WaitCursor

        strNovyZakaznik = "False"
        strID_Zakaznik = Me.ID_ZakaznikTextBox.Text
        strID_Objednavka = Me.IDTextBox.Text

        'Call subWriteBackKod("O")
        My.Forms.Zakaznik.Show()
        My.Forms.Zakaznik.TblZakaznikBindingSource.Position = My.Forms.Zakaznik.TblZakaznikBindingSource.Find("ID", strID_Zakaznik)
        strCloseToPrehled = False
        Me.Close()

    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click


        'strCloseToPrehled = True
        Cursor = Cursors.WaitCursor

        Me.Close()

    End Sub

    Private Sub DatumOdDateTimePicker_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles DatumOdDateTimePicker.Enter

        strOld = Me.DatumOdDateTimePicker.Value
        ''strID = Me.IDTextBox.Text

    End Sub

    Private Sub DatumOdDateTimePicker_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DatumOdDateTimePicker.Leave

        Try

            ' Přepočet počtu nocí
            Call PocetNoci()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub DatumOdDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DatumOdDateTimePicker.ValueChanged

        Try
            Me.DatumOdDateTimePicker.Value = Me.DatumOdDateTimePicker.Value.Date

            Dim dOd As DateTime = Me.DatumOdDateTimePicker.Value
            Me.TextBoxDenOd.Text = dOd.ToString("ddd")

            If strNovaObjednavka = "True" Then Me.DatumDoDateTimePicker.Value = Me.DatumOdDateTimePicker.Value.Date

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub DatumDoDateTimePicker_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles DatumDoDateTimePicker.Enter

        strOld = Me.DatumDoDateTimePicker.Value
        ''strID = Me.IDTextBox.Text

    End Sub

    Private Sub ButtonZruseniObjednavky_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonZruseniObjednavky.Click

        Try
            If strZruseno = True Then
                If MsgBox("Chcete opravdu obnovit tuto objednávku?", MsgBoxStyle.OkCancel) = vbOK Then
                    strZruseno = False
                    Me.Text = "Objednávka"
                    Me.ButtonZruseniObjednavky.Text = "Zrušení objednávky"
                    Me.ButtonZruseniObjednavky.BackColor = Color.LightPink
                    Me.LabelZruseno.Visible = False
                    Me.TblObjednavkaBindingSource.Current("Zruseno") = False
                    Me.ZrusenoDneTextBox.Text = "0"
                    Me.ZrusenoDneTextBox.Visible = False
                    Me.ZrusenoDneLabel.Visible = False

                    'Uložení(dat)
                    Call SubSaveObjednavka()

                    ' Zapsání do Ubytovací knihy podrobně
                    strID_Zakaznik = Me.ID_ZakaznikTextBox.Text
                    strID_Objednavka = Me.IDTextBox.Text
                    ''strID = Me.IDTextBox.Text

                    ' Zobrazení labelů Závazně objednáno a Zaplaceno
                    Dim strZavazneDatum As String
                    strZavazneDatum = CStr(Me.TextBoxZavazneDatum.Text)
                    If Not IsNothing(strZavazneDatum) And strZavazneDatum <> "0" Then
                        Me.LabelZavazneObjednano.Visible = True
                    End If

                    If strZaplaceno = True Then
                        Me.LabelZavazneObjednano.Visible = False
                        Me.LabelZaplaceno.Visible = True
                    End If

                    If strZruseno = False Then
                        Call subPridaniZaznamuUbytovaciKniha()
                    End If

                    ''strID = Me.IDTextBox.Text

                    ' Načtení proměnných a jména pro logy
                    strObj = strID_Objednavka
                    strZak = strID_Zakaznik
                    strJmenoLog = fncJmenoZakaznika(strZak)
                    Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") OBJEDNÁVKA OBNOVENA", strObj, strZak)
                    Call subCopyToDiskGoogle()

                End If

            Else
                If MsgBox("Chcete opravdu zrušit tuto objednávku?", MsgBoxStyle.OkCancel) = vbOK Then
                    strZruseno = True
                    Me.Text = "Zrušená objednávka"
                    Me.ButtonZruseniObjednavky.Text = "Obnovení objednávky"
                    Me.ButtonZruseniObjednavky.BackColor = Color.LightGreen

                    ' vycentrování umístění položky
                    Dim strFormSirka As Integer = Me.Width
                    Dim strPolozkaSirka As Integer = Me.LabelZruseno.Size.Width
                    Dim strX As Integer = strFormSirka / 2 - strPolozkaSirka / 2
                    Dim strY As Integer = Me.LabelZruseno.Location.Y
                    Me.LabelZruseno.Location = New Point(strX, strY)

                    Me.LabelZavazneObjednano.Visible = False
                    Me.LabelZaplaceno.Visible = False
                    Me.LabelZruseno.Visible = True

                    Me.TblObjednavkaBindingSource.Current("Zruseno") = True

                    Me.ZrusenoDneTextBox.Visible = True
                    Me.ZrusenoDneLabel.Visible = True
                    Me.ZrusenoDneTextBox.Text = Date.Now

                    strNovaObjednavka = False
                    strNovaObsazenost = False

                    'Uložení(dat)
                    Call SubSaveObjednavka()

                    ' Vymazání z Ubytovací knihy podrobně
                    strID_Zakaznik = Me.ID_ZakaznikTextBox.Text
                    strID_Objednavka = Me.IDTextBox.Text
                    ''strID = Me.IDTextBox.Text

                    If strZruseno = True Then
                        Call SubVymazaniZaznamu()
                    End If

                    ' Načtení proměnných a jména pro logy
                    strObj = strID_Objednavka
                    strZak = strID_Zakaznik
                    strJmenoLog = fncJmenoZakaznika(strZak)
                    Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") OBJEDNÁVKA ZRUŠENA", strObj, strZak)
                    Call subCopyToDiskGoogle()
                End If

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub PocetNoci()

        Try
            Dim PocetNociOld As Integer = 0
            Dim PocetNociNew As Integer = 0
            Dim strFilter As String
            'Dim ZmenaPoctuNociUplna As Boolean = True
            Dim strZmenaPoctuNoci As Boolean = False        ' změna počtu nocí v Objednavka


            ' Výpočet počtu nocí
            PocetNociOld = Me.TextBoxPocetNoci.Text

            Dim ts As TimeSpan
            Dim dt1 As DateTime
            Dim dt2 As DateTime

            dt1 = Me.DatumDoDateTimePicker.Value
            dt2 = Me.DatumOdDateTimePicker.Value
            ts = (dt1 - dt2)
            Me.TextBoxPocetNoci.Text = ts.TotalDays

            PocetNociNew = Me.TextBoxPocetNoci.Text

            If PocetNociOld <> PocetNociNew Then
                strZmenaPoctuNoci = True
            Else
                strZmenaPoctuNoci = False
            End If

            ' Oprava počtu nocí v tblObsazenost
            If strNovaObjednavka = False And strZmenaPoctuNoci = True Then
                Dim cn As New ADODB.Connection
                Dim rsObs As New ADODB.Recordset
                cn.Open(con)
                rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
                strFilter = "ID_Objednavka=" & Me.IDTextBox.Text
                rsObs.Filter = strFilter

                'If strZmenaPoctuNoci = True Then
                Do While Not rsObs.BOF And Not rsObs.EOF
                    'If rsObs.Fields("PocetNoci").Value <> PocetNociNew Then
                    rsObs.Fields("PocetNoci").Value = PocetNociNew
                    rsObs.Update()
                    'End If
                    rsObs.MoveNext()
                Loop
                'End If
                rsObs.Close()
                cn.Close()


            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ObjPrijataTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles ObjPrijataTextBox.DoubleClick

        Me.ObjPrijataTextBox.Text = Now.Date

    End Sub

    Private Sub ObjPrijataTextBox_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles ObjPrijataTextBox.Enter

        strOld = Me.ObjPrijataTextBox.Text
        ''strID = Me.IDTextBox.Text

    End Sub

    Private Sub ObjPrijataTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles ObjPrijataTextBox.Leave

        Try
            strNew = Me.ObjPrijataTextBox.Text
            If strNew <> strOld And strNovaObjednavka = "False" And strObj <> "" Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Objednávka přijata - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TextBoxDospeli_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxDospeli.Enter

        strOld = Me.TextBoxDospeli.Text
        ''strID = Me.IDTextBox.Text

    End Sub

    Private Sub TextBoxDospeli_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxDospeli.Leave

        Try
            strNew = Me.TextBoxDospeli.Text
            If strNew <> strOld And strNovaObjednavka = "False" And strObj <> "" Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna počtu ubytovaných Dospělí - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TextBoxDeti_6_15_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxDeti_6_15.Enter

        strOld = Me.TextBoxDeti_6_15.Text
        ''strID = Me.IDTextBox.Text

    End Sub

    Private Sub TextBoxDeti_6_15_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxDeti_6_15.Leave

        Try
            strNew = Me.TextBoxDeti_6_15.Text
            If strNew <> strOld And strNovaObjednavka = "False" And strObj <> "" Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna počtu ubytovaných Děti 6-15 - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TextBoxDeti_2_6_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxDeti_2_6.Enter

        strOld = Me.TextBoxDeti_2_6.Text
        ''strID = Me.IDTextBox.Text

    End Sub

    Private Sub TextBoxDeti_2_6_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxDeti_2_6.Leave

        Try
            strNew = Me.TextBoxDeti_2_6.Text
            If strNew <> strOld And strNovaObjednavka = "False" And strObj <> "" Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna počtu ubytovaných Děti 2-6 - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TextBoxDeti_0_2_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxDeti_0_2.Enter

        strOld = Me.TextBoxDeti_0_2.Text
        ''strID = Me.IDTextBox.Text

    End Sub

    Private Sub TextBoxDeti_0_2_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxDeti_0_2.Leave

        Try
            strNew = Me.TextBoxDeti_0_2.Text
            If strNew <> strOld And strNovaObjednavka = "False" And strObj <> "" Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna počtu ubytovaných Děti 0-2 - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TextBoxSnidanePocet_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxSnidanePocet.Enter

        If Me.TextBoxSnidanePocet.Text = "" Then Me.TextBoxSnidanePocet.Text = 0

        strOld = Me.TextBoxSnidanePocet.Text
        ''strID = Me.IDTextBox.Text

    End Sub

    Private Sub TextBoxSnidanePocet_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxSnidanePocet.Leave

        Try
            strNew = Me.TextBoxSnidanePocet.Text
            If strNew <> strOld And strNovaObjednavka = "False" And strObj <> "" Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna počtů Snídaně - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TextBoxObedPocet_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxObedPocet.Enter

        If Me.TextBoxObedPocet.Text = "" Then Me.TextBoxObedPocet.Text = 0

        strOld = Me.TextBoxObedPocet.Text
        ''strID = Me.IDTextBox.Text

    End Sub

    Private Sub TextBoxObedPocet_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxObedPocet.Leave

        Try
            strNew = Me.TextBoxObedPocet.Text
            If strNew <> strOld And strNovaObjednavka = "False" And strObj <> "" Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna počtů Oběd - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TextBoxVecerePocet_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxVecerePocet.Enter

        If Me.TextBoxVecerePocet.Text = "" Then Me.TextBoxVecerePocet.Text = 0

        strOld = Me.TextBoxVecerePocet.Text
        ''strID = Me.IDTextBox.Text

    End Sub

    Private Sub TextBoxVecerePocet_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxVecerePocet.Leave

        Try
            strNew = Me.TextBoxVecerePocet.Text
            If strNew <> strOld And strNovaObjednavka = "False" And strObj <> "" Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna počtů Večeře - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TextBoxPolopenzePocet_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxPolopenzePocet.Enter

        If Me.TextBoxPolopenzePocet.Text = "" Then Me.TextBoxPolopenzePocet.Text = 0

        strOld = Me.TextBoxPolopenzePocet.Text
        'strID = Me.IDTextBox.Text

    End Sub

    Private Sub TextBoxPolopenzePocet_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxPolopenzePocet.Leave

        Try
            strNew = Me.TextBoxPolopenzePocet.Text
            If strNew <> strOld And strNovaObjednavka = "False" And strObj <> "" Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna počtů Polopenze - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TextBoxPlnaPenzePocet_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxPlnaPenzePocet.Enter

        If Me.TextBoxPlnaPenzePocet.Text = "" Then Me.TextBoxPlnaPenzePocet.Text = 0

        strOld = Me.TextBoxPlnaPenzePocet.Text
        'strID = Me.IDTextBox.Text

    End Sub

    Private Sub TextBoxPlnaPenzePocet_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxPlnaPenzePocet.Leave

        Try
            strNew = Me.TextBoxPlnaPenzePocet.Text
            If strNew <> strOld And strNovaObjednavka = "False" And strObj <> "" Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna počtů Plná penze - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CheckBoxSal_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles CheckBoxSal.Click

        ' Načtení proměnných a jména pro logy
        strObj = strID_Objednavka
        strZak = strID_Zakaznik
        strJmenoLog = fncJmenoZakaznika(strZak)

        If Me.CheckBoxSal.CheckState = CheckState.Unchecked And strNovaObjednavka = "False" Then
            Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Sál - na: " & Me.CheckBoxSal.CheckState, strObj, strZak)
            Call subCopyToDiskGoogle()
        Else
            Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Sál - na: " & Me.CheckBoxSal.CheckState, strObj, strZak)
            Call subCopyToDiskGoogle()
        End If

    End Sub

    Private Sub CheckBoxKola_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles CheckBoxKola.Click

        Try
            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            strJmenoLog = fncJmenoZakaznika(strZak)
            If Me.CheckBoxKola.CheckState = CheckState.Unchecked And strNovaObjednavka = "False" Then
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Kola - na: " & Me.CheckBoxKola.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            Else
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Kola - na: " & Me.CheckBoxKola.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CheckBoxDetskaPostylka_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles CheckBoxDetskaPostylka.Click

        Try

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik

            strJmenoLog = fncJmenoZakaznika(strZak)
            If Me.CheckBoxDetskaPostylka.CheckState = CheckState.Unchecked And strNovaObjednavka = "False" Then
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Dětská postýlka - na: " & Me.CheckBoxDetskaPostylka.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            Else
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Dětská postýlka - na: " & Me.CheckBoxDetskaPostylka.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub OdpovedOdeslanaDatumTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles OdpovedOdeslanaDatumTextBox.DoubleClick

        Me.OdpovedOdeslanaDatumTextBox.Text = Now.Date

    End Sub

    Private Sub OdpovedOdeslanaDatumTextBox_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles OdpovedOdeslanaDatumTextBox.Enter

        strOld = Me.OdpovedOdeslanaDatumTextBox.Text
        'strID = Me.IDTextBox.Text

    End Sub

    Private Sub OdpovedOdeslanaDatumTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles OdpovedOdeslanaDatumTextBox.Leave

        Try
            strNew = Me.OdpovedOdeslanaDatumTextBox.Text
            If strNew <> strOld And strNovaObjednavka = "False" And strObj <> "" Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Odpověď odeslána - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try


    End Sub

    Private Sub TextBoxZavazneDatum_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxZavazneDatum.DoubleClick

        Me.TextBoxZavazneDatum.Text = Now.Date

    End Sub

    Private Sub TextBoxZavazneDatum_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxZavazneDatum.Enter

        strOld = Me.TextBoxZavazneDatum.Text
        'strID = Me.IDTextBox.Text

    End Sub

    Private Sub TextBoxZavazneDatum_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxZavazneDatum.Leave

        Try
            strNew = Me.TextBoxZavazneDatum.Text
            If strNew <> strOld And strNovaObjednavka = "False" And strObj <> "" Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Závazně datum - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TextBoxZalohaVyzadana_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxZalohaVyzadana.Enter

        strOld = Me.TextBoxZalohaVyzadana.Text
        'strID = Me.IDTextBox.Text

    End Sub

    Private Sub TextBoxZalohaVyzadana_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxZalohaVyzadana.Leave

        Try
            strNew = Me.TextBoxZalohaVyzadana.Text
            If strNew <> strOld And strNovaObjednavka = "False" And strObj <> "" Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") Záloha vyžádána - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TextBoxZalohaZaplacena_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxZalohaZaplacena.Enter

        strOld = Me.TextBoxZalohaZaplacena.Text
        'strID = Me.IDTextBox.Text

    End Sub

    Private Sub TextBoxZalohaZaplacena_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxZalohaZaplacena.Leave

        Try
            strNew = Me.TextBoxZalohaZaplacena.Text
            If strNew <> strOld And strNovaObjednavka = "False" And strObj <> "" Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Záloha zaplacena - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub DatumDoDateTimePicker_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles DatumDoDateTimePicker.Validating

        Try
            If Me.DatumDoDateTimePicker.Value < Me.DatumOdDateTimePicker.Value Then
                MsgBox("Datum Do musí být větší nebo rovno Datum Od.", 16, "Systémová zpráva")
                Me.DatumDoDateTimePicker.Focus()
                Exit Sub
            End If

            If Me.CheckBoxUbytovani.CheckState = CheckState.Checked And Me.DatumDoDateTimePicker.Value <= Me.DatumOdDateTimePicker.Value Then
                MsgBox("Datum Do musí být větší než Datum Od.", 16, "Systémová zpráva")
                Me.DatumDoDateTimePicker.Focus()
                Exit Sub
            End If


            strNew = Me.DatumDoDateTimePicker.Value

            If strNovaObjednavka = "True" Then
                '' Přepočet počtu nocí
                'Call PocetNoci()

                'Uložení dat
                Call SubSaveObjednavka()

            Else

                If strNew <> strOld Then
                    If MsgBox("Opravdu chcete změnit Datum Do?", 36, "Systémová zpráva") = vbNo Then
                        Me.DatumDoDateTimePicker.Value = strOld
                        'Exit Sub
                    Else
                        '' Přepočet počtu nocí
                        'Call PocetNoci()

                        'Me.CalendarCheckBox.Checked = False

                        'Uložení dat
                        Call SubSaveObjednavka()

                        If Me.CheckBoxUbytovani.Checked = True Then
                            SubOpravaDatumuVUbytKnizeDo(strID_Objednavka, Me.DatumDoDateTimePicker.Value)
                            MsgBox("Zkontroluj (oprav) datum v Ubytovací knize.", MsgBoxStyle.Exclamation, "Změna Datumu Do")
                        End If

                        ' Načtení proměnných a jména pro logy
                        strObj = strID_Objednavka
                        strZak = strID_Zakaznik
                        strJmenoLog = fncJmenoZakaznika(strZak)
                        Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Datum Do - z: " & strOld & " - na: " & strNew, strObj, strZak)
                        Call subCopyToDiskGoogle()
                    End If
                End If
            End If

            ' Přepočet počtu nocí
            Call PocetNoci()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub DatumDoDateTimePicker_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DatumDoDateTimePicker.ValueChanged

        Try
            Me.DatumDoDateTimePicker.Value = Me.DatumDoDateTimePicker.Value.Date

            Dim dDo As DateTime = Me.DatumDoDateTimePicker.Value
            Me.TextBoxDenDo.Text = dDo.ToString("ddd")

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub PoznamkaTextBox_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles PoznamkaTextBox.Enter

        strOld = Me.PoznamkaTextBox.Text
        'strID = Me.IDTextBox.Text

    End Sub

    Private Sub PoznamkaTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles PoznamkaTextBox.Leave

        Try
            Dim strLogPoznamka As String
            strNew = Me.PoznamkaTextBox.Text
            If strNew <> strOld And strNovaObjednavka = "False" And strObj <> "" Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)

                strLogPoznamka = "OBJEDNÁVKA (" & strJmenoLog & "): změna Poznámka" & vbCrLf & " - z: " & strOld & vbCrLf & " - na: " & strNew

                If Len(strLogPoznamka) > 250 Then
                    strLogPoznamka = Strings.Left(strLogPoznamka, 249)
                End If

                Call subLog(strLogPoznamka, strObj, strZak)
                Call subCopyToDiskGoogle()

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub OdpovedOdeslanaDatumTextBox_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles OdpovedOdeslanaDatumTextBox.MouseDoubleClick

        Me.OdpovedOdeslanaDatumTextBox.Text = Now.Date

    End Sub

    Private Sub ObjPrijataTextBox_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles ObjPrijataTextBox.MouseDoubleClick

        Me.ObjPrijataTextBox.Text = Now.Date

    End Sub

    Private Sub TextBoxZavazneDatum_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles TextBoxZavazneDatum.MouseDoubleClick

        Me.TextBoxZavazneDatum.Text = Now.Date

    End Sub

    Private Sub ButtonObsazeniPokoju_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonObsazeniPokoju.Click

        Try
            Cursor = Cursors.WaitCursor

            'Uložení dat
            Call SubSaveObjednavka()

            ' Zjištění ID Objednávky a ID Zakaznika
            strID_Objednavka = Me.IDTextBox.Text
            strID_Zakaznik = Me.ID_ZakaznikTextBox.Text

            ' Zjištění příjmení a jména zákazníka
            strZakaznik = Me.PrijmeniTextBox.Text & " " & Me.JmenoTextBox.Text



            strCloseToPrehled = False

            If strNovaObjednavka = True Then
                strNovaObsazenost = True
                strNovaPlatba = True
            Else
                strNovaObsazenost = False
                strNovaPlatba = False
                My.Forms.Obsazenost.Show()
            End If

            Me.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonPlatby_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonPlatby.Click

        Try
            Cursor = Cursors.WaitCursor

            'Uložení dat
            Call SubSaveObjednavka()


            ' Zjištění příjmení a jména zákazníka
            strZakaznik = Me.PrijmeniTextBox.Text & " " & Me.JmenoTextBox.Text

            ' Zjištění ID Objednávky a ID_Zakaznika
            strID_Objednavka = Me.IDTextBox.Text
            strID_Zakaznik = Me.ID_ZakaznikTextBox.Text

            ' Kontrola ubytování hostů
            Call subKontrolaPoctuUbytovanychZObjednavek(False)
            Call subVysledekKontroly()

            If strVysledekKontrolyUbytovani > 1 Then

                MsgBox("Chyba v ubytování na pokojích. Nelze přejít do modulu Platby." & vbCrLf & strStringChybaUbytovani, MsgBoxStyle.Critical, "Systémová zpráva")
                Exit Sub
            End If

            strCloseToPrehled = False

            My.Forms.Platby.Show()
            Me.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CheckBoxAkceRestaurace_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles CheckBoxAkceRestaurace.Click

        Try
            If Me.CheckBoxAkceRestaurace.Checked = False Then
                If MsgBox("Opravdu chcete zrušit Akce v restauraci?", 36, "Systémová zpráva") = vbNo Then
                    Me.CheckBoxAkceRestaurace.CheckState = CheckState.Checked
                Else
                    ' Načtení proměnných a jména pro logy
                    strObj = strID_Objednavka
                    strZak = strID_Zakaznik
                    strJmenoLog = fncJmenoZakaznika(strZak)

                    Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna AKCE V RESTAURACI - na: " & Me.CheckBoxAkceRestaurace.CheckState, strObj, strZak)
                    Call subCopyToDiskGoogle()

                    Me.PocetOsobAkceTextBox.Text = 0
                    Me.CheckBoxSvatba.Checked = False
                    Me.CheckBoxSvatbaVMiste.Checked = False
                    Me.CheckBoxNajem.Checked = False
                    Me.CheckBoxOslava.Checked = False
                End If
            Else
                Me.PocetOsobAkceTextBox.Focus()

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna AKCE V RESTAURACI - na: " & Me.CheckBoxAkceRestaurace.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

            If strNovaObjednavka = "TRUE" Then
                If Me.CheckBoxAkceRestaurace.Checked = True Then
                    Me.PocetOsobAkceTextBox.Focus()
                End If
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CheckBoxAkceRestaurace_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBoxAkceRestaurace.CheckedChanged

        Try
            If Me.CheckBoxAkceRestaurace.CheckState = 1 Then
                Me.PocetOsobAkceTextBox.Enabled = True
                Me.CheckBoxSvatba.Enabled = True
                Me.CheckBoxSvatbaVMiste.Enabled = True
                Me.CheckBoxNajem.Enabled = True
                Me.CheckBoxOslava.Enabled = True
            Else
                Me.PocetOsobAkceTextBox.Enabled = False
                Me.CheckBoxSvatba.Enabled = False
                Me.CheckBoxSvatbaVMiste.Enabled = False
                Me.CheckBoxNajem.Enabled = False
                Me.CheckBoxOslava.Enabled = False
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub PocetOsobAkceTextBox_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles PocetOsobAkceTextBox.Enter

        strOld = Me.PocetOsobAkceTextBox.Text
        'strID = Me.IDTextBox.Text

    End Sub

    Private Sub PocetOsobAkceTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles PocetOsobAkceTextBox.Leave

        Try
            strNew = Me.PocetOsobAkceTextBox.Text
            If strNew <> strOld And strNovaObjednavka = "False" And strObj <> "" Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)

                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna počtu osob Akce v restauraci - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CheckBoxNajem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBoxNajem.Click

        Try
            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            strJmenoLog = fncJmenoZakaznika(strZak)

            If Me.CheckBoxNajem.CheckState = CheckState.Unchecked And strNovaObjednavka = "False" Then
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Nájem - na: " & Me.CheckBoxNajem.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            Else
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Nájem - na: " & Me.CheckBoxNajem.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CheckBoxOslava_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBoxOslava.Click

        Try
            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            strJmenoLog = fncJmenoZakaznika(strZak)

            If Me.CheckBoxOslava.CheckState = CheckState.Unchecked And strNovaObjednavka = "False" Then
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Oslava - na: " & Me.CheckBoxOslava.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            Else
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Oslava - na: " & Me.CheckBoxOslava.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CheckBoxSvatbaVMiste_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles CheckBoxSvatbaVMiste.Click

        Try
            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            strJmenoLog = fncJmenoZakaznika(strZak)

            If Me.CheckBoxSvatbaVMiste.CheckState = CheckState.Unchecked And strNovaObjednavka = "False" Then
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Svatba v místě - na: " & Me.CheckBoxSvatbaVMiste.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            Else
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Svatba v místě - na: " & Me.CheckBoxSvatbaVMiste.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CheckBoxSvatba_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles CheckBoxSvatba.Click

        Try
            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            strJmenoLog = fncJmenoZakaznika(strZak)

            If Me.CheckBoxSvatba.CheckState = CheckState.Unchecked And strNovaObjednavka = "False" Then
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Svatba - na: " & Me.CheckBoxSvatba.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            Else
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Svatba - na: " & Me.CheckBoxSvatba.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub SnidaneCheckBox_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SnidaneCheckBox.Click

        Try
            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            strJmenoLog = fncJmenoZakaznika(strZak)

            If Me.SnidaneCheckBox.CheckState = CheckState.Unchecked And strNovaObjednavka = "False" Then
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Snídaně - na: " & Me.SnidaneCheckBox.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            Else
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Snídaně - na: " & Me.SnidaneCheckBox.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ObedCheckBox_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ObedCheckBox.Click

        Try
            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            strJmenoLog = fncJmenoZakaznika(strZak)

            If Me.ObedCheckBox.CheckState = CheckState.Unchecked And strNovaObjednavka = "False" Then
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Oběd - na: " & Me.ObedCheckBox.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            Else
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Oběd - na: " & Me.ObedCheckBox.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub VecereCheckBox_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles VecereCheckBox.Click

        Try
            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            strJmenoLog = fncJmenoZakaznika(strZak)

            If Me.VecereCheckBox.CheckState = CheckState.Unchecked And strNovaObjednavka = "False" Then
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Večeře - na: " & Me.VecereCheckBox.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            Else
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Večeře - na: " & Me.VecereCheckBox.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub PolopenzeCheckBox_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles PolopenzeCheckBox.Click

        Try
            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            strJmenoLog = fncJmenoZakaznika(strZak)

            If Me.PolopenzeCheckBox.CheckState = CheckState.Unchecked And strNovaObjednavka = "False" Then
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Polopenze - na: " & Me.PolopenzeCheckBox.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            Else
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Polopenze - na: " & Me.PolopenzeCheckBox.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub PlnaPenzeCheckBox_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles PlnaPenzeCheckBox.Click

        Try
            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            strJmenoLog = fncJmenoZakaznika(strZak)

            If Me.PlnaPenzeCheckBox.CheckState = CheckState.Unchecked And strNovaObjednavka = "False" Then
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Plná penze - na: " & Me.PlnaPenzeCheckBox.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            Else
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Plná penze - na: " & Me.PlnaPenzeCheckBox.CheckState, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ZrusitStravovani()

        Try
            Me.SnidaneCheckBox.Checked = False
            Me.ObedCheckBox.Checked = False
            Me.VecereCheckBox.Checked = False
            Me.PolopenzeCheckBox.Checked = False
            Me.PlnaPenzeCheckBox.Checked = False
            Me.TextBoxSnidanePocet.Text = 0
            Me.TextBoxObedPocet.Text = 0
            Me.TextBoxVecerePocet.Text = 0
            Me.TextBoxPolopenzePocet.Text = 0
            Me.TextBoxPlnaPenzePocet.Text = 0

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ZrusitUbytovani()

        Try
            Me.TextBoxDospeli.Text = 0
            Me.TextBoxDeti_6_15.Text = 0
            Me.TextBoxDeti_2_6.Text = 0
            Me.TextBoxDeti_0_2.Text = 0
            Me.TextBoxPes.Text = 0
            Me.CheckBoxStravovani.Checked = False

            ' Vymazání položek
            Dim cn As New ADODB.Connection
            Dim rsObs As New ADODB.Recordset
            Dim rsPla As New ADODB.Recordset
            Dim rsPlaSou As New ADODB.Recordset
            Dim rsUbytKniha As New ADODB.Recordset

            Dim strFilter As String
            cn.Open(con)
            rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsPla.Open("tblPlatbyZaUbytovani", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsPlaSou.Open("tblPlatbyZaUbytovaniSouhrn", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsUbytKniha.Open("tblUbytovaciKniha", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "ID_Objednavka=" & Me.IDTextBox.Text
            rsObs.Filter = strFilter
            Do While Not rsObs.BOF And Not rsObs.EOF
                rsObs.Delete()
                rsObs.MoveNext()
            Loop

            strFilter = "ID_Obj=" & Me.IDTextBox.Text
            rsPla.Filter = strFilter
            Do While Not rsPla.BOF And Not rsPla.EOF
                rsPla.Delete()
                rsPla.MoveNext()
            Loop

            strFilter = "ID_Obj=" & Me.IDTextBox.Text
            rsPlaSou.Filter = strFilter
            Do While Not rsPlaSou.BOF And Not rsPlaSou.EOF
                rsPlaSou.Delete()
                rsPlaSou.MoveNext()
            Loop

            strFilter = "ID_Objednavka=" & Me.IDTextBox.Text
            rsUbytKniha.Filter = strFilter
            Do While Not rsUbytKniha.BOF And Not rsUbytKniha.EOF
                rsUbytKniha.Delete()
                rsUbytKniha.MoveNext()
            Loop

            rsObs.Close()
            rsPla.Close()
            rsPlaSou.Close()
            rsUbytKniha.Close()
            cn.Close()


            Call ZrusitStravovani()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub UbytovaniEnabled()

        Try
            If Me.CheckBoxUbytovani.Checked = True Then
                Me.TextBoxDospeli.Enabled = True
                Me.TextBoxDeti_6_15.Enabled = True
                Me.TextBoxDeti_2_6.Enabled = True
                Me.TextBoxDeti_0_2.Enabled = True
                Me.TextBoxPes.Enabled = True
                Me.ButtonObsazeniPokoju.Enabled = True
                'Me.ButtonPlatby.Enabled = True
                Me.CheckBoxStravovani.Enabled = True

                If Me.DatumDoDateTimePicker.Value > Me.DatumOdDateTimePicker.Value Then
                    Me.TextBoxDospeli.Focus()
                End If

            Else
                Me.TextBoxDospeli.Enabled = False
                Me.TextBoxDeti_6_15.Enabled = False
                Me.TextBoxDeti_2_6.Enabled = False
                Me.TextBoxDeti_0_2.Enabled = False
                Me.TextBoxPes.Enabled = False
                Me.ButtonObsazeniPokoju.Enabled = False
                Me.ButtonPlatby.Enabled = False
                Me.CheckBoxStravovani.Enabled = False
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub StravovaniEnabled()

        Try
            If Me.CheckBoxStravovani.Checked = True Then
                Me.TextBoxSnidanePocet.Enabled = True
                Me.TextBoxObedPocet.Enabled = True
                Me.TextBoxVecerePocet.Enabled = True
                Me.TextBoxPolopenzePocet.Enabled = True
                Me.TextBoxPlnaPenzePocet.Enabled = True
                Me.SnidaneCheckBox.Enabled = True
                Me.ObedCheckBox.Enabled = True
                Me.VecereCheckBox.Enabled = True
                Me.PolopenzeCheckBox.Enabled = True
                Me.PlnaPenzeCheckBox.Enabled = True
                Me.SnidaneCheckBox.Focus()
            Else
                Me.TextBoxSnidanePocet.Enabled = False
                Me.TextBoxObedPocet.Enabled = False
                Me.TextBoxVecerePocet.Enabled = False
                Me.TextBoxPolopenzePocet.Enabled = False
                Me.TextBoxPlnaPenzePocet.Enabled = False
                Me.SnidaneCheckBox.Enabled = False
                Me.ObedCheckBox.Enabled = False
                Me.VecereCheckBox.Enabled = False
                Me.PolopenzeCheckBox.Enabled = False
                Me.PlnaPenzeCheckBox.Enabled = False
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub SnidaneCheckBox_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles SnidaneCheckBox.CheckedChanged

        If SnidaneCheckBox.Checked = True Then
            Me.TextBoxSnidanePocet.Focus()
        Else
            Me.TextBoxSnidanePocet.Text = 0
        End If

    End Sub

    Private Sub ObedCheckBox_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles ObedCheckBox.CheckedChanged

        If ObedCheckBox.Checked = True Then
            Me.TextBoxObedPocet.Focus()
        Else
            Me.TextBoxObedPocet.Text = 0
        End If

    End Sub

    Private Sub VecereCheckBox_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles VecereCheckBox.CheckedChanged

        If VecereCheckBox.Checked = True Then
            Me.TextBoxVecerePocet.Focus()
        Else
            Me.TextBoxVecerePocet.Text = 0
        End If

    End Sub

    Private Sub PolopenzeCheckBox_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles PolopenzeCheckBox.CheckedChanged

        If PolopenzeCheckBox.Checked = True Then
            Me.TextBoxPolopenzePocet.Focus()
        Else
            Me.TextBoxPolopenzePocet.Text = 0
        End If

    End Sub

    Private Sub PlnaPenzeCheckBox_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles PlnaPenzeCheckBox.CheckedChanged

        If PlnaPenzeCheckBox.Checked = True Then
            Me.TextBoxPlnaPenzePocet.Focus()
        Else
            Me.TextBoxPlnaPenzePocet.Text = 0
        End If

    End Sub

    Private Sub SubSaveObjednavka()

        Try
            Me.Validate()
            Me.TblObjednavkaBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            'If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")



        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ZrusenoDneTextBox_Enter(sender As Object, e As EventArgs) Handles ZrusenoDneTextBox.Enter

        strOld = Me.ZrusenoDneTextBox.Text
        'strID = Me.IDTextBox.Text

    End Sub

    Private Sub ZrusenoDneTextBox_Leave(sender As Object, e As EventArgs) Handles ZrusenoDneTextBox.Leave

        strNew = Me.ZrusenoDneTextBox.Text
        If strNew <> strOld And strNovaObjednavka = "False" And strObj <> "" Then

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            strJmenoLog = fncJmenoZakaznika(strZak)

            Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Zrušeno dne - z: " & strOld & " - na: " & strNew, strObj, strZak)
            Call subCopyToDiskGoogle()
        End If

    End Sub

    Private Sub TextBoxPes_Enter(sender As Object, e As EventArgs) Handles TextBoxPes.Enter
        strOld = Me.TextBoxPes.Text
        'strID = Me.IDTextBox.Text
    End Sub

    Private Sub TextBoxPes_Leave(sender As Object, e As EventArgs) Handles TextBoxPes.Leave
        strNew = Me.TextBoxPes.Text
        If strNew <> strOld And strNovaObjednavka = "False" And strObj <> "" Then

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            strJmenoLog = fncJmenoZakaznika(strZak)

            Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna počtu Psů - z: " & strOld & " - na: " & strNew, strObj, strZak)
            Call subCopyToDiskGoogle()
        End If
    End Sub

    Private Sub DatumLiborTextBox_DoubleClick(sender As Object, e As EventArgs) Handles DatumLiborTextBox.DoubleClick

        Me.DatumLiborTextBox.Text = Now.Date

    End Sub

    Private Sub TextBoxZavazneDatum_TextChanged(sender As Object, e As EventArgs) Handles TextBoxZavazneDatum.TextChanged

        Try
            ' Visible labelu ZÁVAZNĚ OBJEDNÁNO
            'Dim strZavazneDatum As String
            'strZavazneDatum = CStr(Me.TextBoxZavazneDatum.Text)

            If TextBoxZavazneDatum.Text = Nothing Then TextBoxZavazneDatum.Text = "0"

            If Me.TextBoxZavazneDatum.Text = "0" Then
                Me.LabelZavazneObjednano.Visible = False
                Me.ComboBoxZavazneForma.Text = Nothing
            Else
                Me.LabelZavazneObjednano.Visible = True
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CheckBoxTubus_Click(sender As Object, e As EventArgs) Handles CheckBoxTubus.Click

        ' Načtení proměnných a jména pro logy
        strObj = strID_Objednavka
        strZak = strID_Zakaznik
        strJmenoLog = fncJmenoZakaznika(strZak)

        If Me.CheckBoxTubus.CheckState = CheckState.Unchecked And strNovaObjednavka = "False" Then
            Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Tubus - na: " & Me.CheckBoxTubus.CheckState, strObj, strZak)
            Call subCopyToDiskGoogle()
        Else
            Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Tubus - na: " & Me.CheckBoxTubus.CheckState, strObj, strZak)
            Call subCopyToDiskGoogle()
        End If

    End Sub

    Private Sub DatumDoDateTimePicker_Leave(sender As Object, e As EventArgs) Handles DatumDoDateTimePicker.Leave

        Try

            ' Přepočet počtu nocí
            Call PocetNoci()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonMail_Click(sender As Object, e As EventArgs) Handles ButtonMail.Click

        If strEmail = "0" Then
            MsgBox("Zákazník nemá mailovou adresu.", MsgBoxStyle.Exclamation, "Systémová zpráva")
            Exit Sub
        End If

        strID_Objednavka = Me.IDTextBox.Text
        strID_Zakaznik = Me.ID_ZakaznikTextBox.Text
        strJmenoZakaznika = Trim(Me.PrijmeniTextBox.Text & " " & Me.JmenoTextBox.Text)

        Call SubSaveObjednavka()

        My.Forms.MailVyber.Show()
        strCloseToPrehled = False
        'Me.Hide()
        Me.Close()

    End Sub

    Private Sub ButtonKonec1_Click(sender As Object, e As EventArgs)

        'strCloseToPrehled = True
        Cursor = Cursors.WaitCursor

        Me.Close()

    End Sub

    Private Sub ZavaznePozadavekCheckBox_CheckedChanged(sender As Object, e As EventArgs) Handles ZavaznePozadavekCheckBox.CheckedChanged

        If Me.ZavaznePozadavekCheckBox.Checked = True Then
            If Me.ZavaznePozadavekDatumTextBox.Text = "0" Or IsDBNull(Me.ZavaznePozadavekDatumTextBox.Text) Then
                Me.ZavaznePozadavekDatumTextBox.Text = Now.Date
            End If
        Else
            ZavaznePozadavekDatumTextBox.Text = 0
        End If

    End Sub

    Private Sub ZavaznePozadavekDatumTextBox_Enter(sender As Object, e As EventArgs) Handles ZavaznePozadavekDatumTextBox.Enter

        strOldEnter = Me.ZavaznePozadavekDatumTextBox.Text

    End Sub

    Private Sub Objednavka_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged

        If Me.Visible = True Then
            ' Objednavka se otvírá

            Me.ButtonKonec.Select()

            ' Zobrazení návratového kódu
            Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        Else
            ' Objednavka se zavírá

            ' Zobrazení návratového kódu
            Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End If

    End Sub

    Private Sub PoznamkaTextBox_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles PoznamkaTextBox.MouseDoubleClick

        ' Načtení proměnných pro zápis logů a načtení jména
        strObj = strID_Objednavka
        strZak = strID_Zakaznik
        strJmenoLog = fncJmenoZakaznika(strZak)

        strCloseToPrehled = False
        strPoznamkaClose = "Objednavka"
        My.Forms.Poznamka.Show()
        Me.Close()

    End Sub

    Private Sub ObjPrijataTextBox_TextChanged(sender As Object, e As EventArgs) Handles ObjPrijataTextBox.TextChanged

        If ObjPrijataTextBox.Text = Nothing Then ObjPrijataTextBox.Text = "0"

        If Me.ObjPrijataTextBox.Text = "0" Then
            Me.ComboBoxObjednavkaForma.Text = Nothing
        End If

    End Sub

    Private Sub OdpovedOdeslanaDatumTextBox_TextChanged(sender As Object, e As EventArgs) Handles OdpovedOdeslanaDatumTextBox.TextChanged

        If OdpovedOdeslanaDatumTextBox.Text = Nothing Then OdpovedOdeslanaDatumTextBox.Text = "0"

        If Me.OdpovedOdeslanaDatumTextBox.Text = "0" Then
            Me.ComboBoxOdpovedOdeslanaForma.Text = Nothing
        End If

    End Sub

    Private Sub ZalohaZaplacenaDneTextBox_DoubleClick(sender As Object, e As EventArgs) Handles ZalohaZaplacenaDneTextBox.DoubleClick

        Me.ZalohaZaplacenaDneTextBox.Text = Now.Date

    End Sub

    Private Sub ButtonPrint_Click(sender As Object, e As EventArgs) Handles ButtonPrint.Click

        My.Forms.PrintObjednavka.ShowDialog()

    End Sub

    Private Sub DatumOdDateTimePicker_Validating(sender As Object, e As CancelEventArgs) Handles DatumOdDateTimePicker.Validating

        Try
            strNew = Me.DatumOdDateTimePicker.Value
            Dim dOd As DateTime

            If strNovaObjednavka = "True" Then

                ' Zapsání do DatumDo
                Me.DatumDoDateTimePicker.Value = Me.DatumOdDateTimePicker.Value.Date
                ' Den v DatumDo
                Me.DatumOdDateTimePicker.Value = Me.DatumOdDateTimePicker.Value.Date
                dOd = Me.DatumOdDateTimePicker.Value
                Me.TextBoxDenOd.Text = dOd.ToString("ddd")


                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)
                Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") nová objednávka Datum Od: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            Else
                If strNew <> strOld Then
                    If MsgBox("Opravdu chcete změnit Datum Od?", 36, "Systémová zpráva") = vbNo Then
                        Me.DatumOdDateTimePicker.Value = strOld
                        'Exit Sub
                    Else
                        ' U objednávky automaticky doplní Datum Do = Datum Od (nebo DatumOd + 1)
                        If Me.CheckBoxUbytovani.Checked = True Then
                            If DateTime.Compare(DatumOdDateTimePicker.Value.Date, DatumDoDateTimePicker.Value.Date) >= 0 Then
                                Me.DatumDoDateTimePicker.Value = Me.DatumOdDateTimePicker.Value.Date.AddDays(1)
                            End If
                        Else
                            Me.DatumDoDateTimePicker.Value = Me.DatumOdDateTimePicker.Value.Date
                        End If

                        ' Den v DatumDo
                        Me.DatumOdDateTimePicker.Value = Me.DatumOdDateTimePicker.Value.Date
                        dOd = Me.DatumOdDateTimePicker.Value
                        Me.TextBoxDenOd.Text = dOd.ToString("ddd")

                        '' Přepočítání počtu nocí
                        'Call PocetNoci()

                        If Me.CheckBoxUbytovani.Checked = True Then
                            SubOpravaDatumuVUbytKnizeOd(strID_Objednavka, Me.DatumOdDateTimePicker.Value)
                            MsgBox("Zkontroluj (oprav) datum v Ubytovací knize.", MsgBoxStyle.Exclamation, "Změna Datumu Od")
                        End If

                        'Me.CalendarCheckBox.Checked = False

                        'Uložení dat
                        Call SubSaveObjednavka()

                        ' Načtení proměnných a jména pro logy
                        strObj = strID_Objednavka
                        strZak = strID_Zakaznik
                        strJmenoLog = fncJmenoZakaznika(strZak)
                        Call subLog("OBJEDNÁVKA (" & strJmenoLog & ") změna Datum Od - z: " & strOld & " - na: " & strNew, strObj, strZak)
                        Call subCopyToDiskGoogle()
                        'Me.DatumDoDateTimePicker.Select()

                    End If

                End If
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TextBoxDospeli_Validating(sender As Object, e As CancelEventArgs) Handles TextBoxDospeli.Validating

        Try

            If Me.CheckBoxUbytovani.Checked = True Then

                If IsDBNull(Me.TextBoxDospeli.Text) Or IsNothing(Me.TextBoxDospeli.Text) Or Me.TextBoxDospeli.Text = 0 Then
                    MsgBox("Je-li zatrženo Ubytování, musí být vyplněn počet osob.", MsgBoxStyle.Critical, "Chyba zadání dat")
                    'e.Cancel = True
                    Me.CheckBoxUbytovani.CheckState = CheckState.Unchecked
                End If

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Objednavka_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        'Me.ButtonKonec.Select()

    End Sub


End Class