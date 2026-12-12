Imports System.ComponentModel
Imports System.Linq.Expressions

Public Class PrehledObjednavek

    Private strFilter As String
    Private strPocetZaznamuPotvrzeniRezervace As Integer

    Private Sub PrehledObjednavek_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            Cursor = Cursors.WaitCursor

            ' Uložení dat
            Me.Validate()
            Me.QryObjednavkaBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            ' Zobrazení návratového kódu
            Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name & "_1")


            Select Case strFilterObjednavek

                Case "Aktualni"
                    strFilterObjednavek = "Aktualni"
                    strFilterObjednavekOld = strFilterObjednavek

                Case "Nezrusene"
                    strFilterObjednavek = "Aktualni"
                    Call SubFilterObjednavek()
                    Call SubButtonEnabled()
                    Call SubCenaZaDum()
                    Call SubSkokNaStejneIDObjednavky()
                    strFilterObjednavekOld = strFilterObjednavek
                    e.Cancel = True

                Case "Vsechny"
                    strFilterObjednavek = "Aktualni"
                    Call SubFilterObjednavek()
                    Call SubButtonEnabled()
                    Call SubCenaZaDum()
                    Call SubSkokNaStejneIDObjednavky()
                    strFilterObjednavekOld = strFilterObjednavek
                    e.Cancel = True

                Case "Nezaplacene"
                    strFilterObjednavek = strFilterObjednavekOld
                    Call SubFilterObjednavek()
                    Call SubButtonEnabled()
                    Call SubCenaZaDum()
                    Call SubSkokNaStejneIDObjednavky()
                    e.Cancel = True

                Case "VyberDatumu"
                    strFilterObjednavek = strFilterObjednavekOld
                    If strFilterObjednavek = "VyberDatumu" Then strFilterObjednavek = "Aktualni"    ' chyba v strFiltrObjednavekOld
                    Call SubFilterObjednavek()
                    Call SubButtonEnabled()
                    Call SubCenaZaDum()
                    Call SubSkokNaStejneIDObjednavky()
                    e.Cancel = True

                Case "JednohoZakaznika"
                    strFilterObjednavek = strFilterObjednavekOld
                    My.Forms.Zakaznik.Show()
                    Me.Hide()
                    e.Cancel = True

                Case "NovyZakaznik"
                    'strFilterObjednavek = "Aktualni"
                    strFilterObjednavek = strFilterObjednavekOld
                    My.Forms.Zakaznik.Show()
                    Me.Hide()
                    e.Cancel = True

                Case Else
                    strFilterObjednavek = "Aktualni"
                    strFilterObjednavekOld = strFilterObjednavek

                    Call SubFilterObjednavek()
                    Call SubCenaZaDum()
                    Call SubButtonEnabled()

                    e.Cancel = True

            End Select

            ' Podbarvení ceny za dům
            'Call SubCenaZaDum()
            'Call SubFilterObjednavek()


            ' Zobrazení návratového kódu
            Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name & "_2")

            Cursor = Cursors.Default

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub PrehledObjednavek_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        Try
            If QryObjednavkaDataGridView.Rows.Count = 0 Then
                Exit Sub
            End If

            ' Vynucený Konec programu
            If Control.ModifierKeys = 131072 And e.KeyCode = Keys.Delete Then
                Call SubExit()
            End If


            ' Klávesa ENTER - otevření Objednávky nebo Poznámky
            If e.KeyCode = Keys.Enter Then

                ' Zjištění ID Objednávky a ID Zákazníka
                strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
                strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value
                strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value

                Cursor = Cursors.WaitCursor

                If Me.QryObjednavkaDataGridView.CurrentCell.ColumnIndex = 19 Then

                    ' Otevření formuláře POZNÁMKA

                    ' Pro zápis textu do form Poznámka
                    If IsDBNull(Me.QryObjednavkaDataGridView(19, strRadekPrehled).Value) Then
                        strPoznamka = ""
                    Else
                        strPoznamka = Me.QryObjednavkaDataGridView(19, strRadekPrehled).Value
                    End If

                    ' Příprava pro zápis do logů
                    strObj = Me.QryObjednavkaDataGridView(0, strRadekPrehled).Value
                    strOld = strPoznamka

                    ' Načtení proměnných pro zápis logů a načtní jména
                    strObj = strID_Objednavka
                    strZak = strID_Zakaznik
                    StrJmenoLog=fncJmenoZakaznika(strZak)

                    'strEnter = True ' testuje zda byla naposledy stisknuta klávesa ENTER

                    'Me.Hide()

                    My.Forms.Poznamka.ShowDialog()

                    'Call subCopyFromDiskGoogle()
                    'TODO: This line of code loads data into the 'DataPenzionDataSet.qryObjednavka' table. You can move, or remove it, as needed.
                    Me.QryObjednavkaTableAdapter.Fill(Me.DataPenzionDataSet.qryObjednavka)
                    'Call SubSkokNaStejneIDObjednavky()
                    Call SubCenaZaDum()

                    Exit Sub

                Else

                    ' FORM OBJEDNAVKA
                    strNovaObjednavka = "False"

                    Call SubOpenObjednavka()

                    Exit Sub

                End If

                Cursor = Cursors.Default

            Else

                'strEnter = False    ' testuje zda byla naposledy stisknuta klávesa ENTER

            End If

            ' Klávesa INSERT - nová objednávka
            If e.KeyCode = Keys.Insert Then

                Cursor = Cursors.WaitCursor

                ' Zjištění ID Objednávky a ID Zákazníka
                strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
                strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value
                strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value

                strFilterObjednavekOld = strFilterObjednavek
                strFilterObjednavek = "NovyZakaznik"

                Call SubNovaObjednavka()

                If strStorno = False Then
                    If strFilterObjednavek = "NovyZakaznik" Then
                        strFilterObjednavek = strFilterObjednavekOld
                        My.Forms.Zakaznik.Show()
                        'My.Forms.Zakaznik.PrijmeniTextBox.Focus()
                        My.Forms.Zakaznik.JmenoTextBox.Focus()

                        ' Příjmení bez diakriiky
                        My.Forms.Zakaznik.PrijmeniNoDiaTextBox.Text = RemoveDiacritic(My.Forms.Zakaznik.PrijmeniTextBox.Text)

                    Else

                    End If

                    Me.Hide()
                Else

                End If

                '' Zobrazení návratového kódu
                'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

                Cursor = Cursors.Default

                Exit Sub


            End If

            ' F1 - Nápověda
            If e.KeyCode = Keys.F1 Then
                My.Forms.HelpPrehledObjednavek.ShowDialog()
            End If

            'F2 - Zákazníci
            If e.KeyCode = Keys.F2 Then

                'strRadekPrehledOld = Me.QryObjednavkaBindingSource.Position

                If admObjednavka > 2 Then
                    MsgBox("Přístup není povolen.", 48, "Systémová zpráva")
                    Exit Sub
                End If

                Cursor = Cursors.WaitCursor

                strNovyZakaznik = "False"
                strNovaObjednavka = False

                ' Nastavení filtru objednávek
                If strFilterObjednavek = "JednohoZakaznika" Then strFilterObjednavek = strFilterObjednavekOld

                ' Zjištění ID Objednávky a ID Zákazníka
                strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
                strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value
                strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value

                My.Forms.Zakaznik.Show()
                My.Forms.Zakaznik.TblZakaznikBindingSource.Position = My.Forms.Zakaznik.TblZakaznikBindingSource.Find("ID", strID_Zakaznik)
                Me.Hide()

                '' Zobrazení návratového kódu
                'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

                Exit Sub

            End If

            ' F3 - Objednávka
            If e.KeyCode = Keys.F3 Then

                Cursor = Cursors.WaitCursor

                'strRadekPrehledOld = Me.QryObjednavkaBindingSource.Position

                ' Zjištění ID Objednávky a ID Zákazníka
                strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
                strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value
                strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value

                strNovaObjednavka = "False"

                Call SubOpenObjednavka()

                '' Zobrazení návratového kódu
                'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

                Cursor = Cursors.Default

                Exit Sub

            End If

            If Me.QryObjednavkaDataGridView(7, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value = True Then

                ' F4 - Obsazenost
                If e.KeyCode = Keys.F4 And ButtonObsazeniPokoju.Visible = True Then
                    'strRadekPrehledOld = Me.QryObjednavkaBindingSource.Position

                    If admObjednavka > 2 Then
                        MsgBox("Přístup není povolen.", 48, "Systémová zpráva")
                        Exit Sub
                    End If

                    Cursor = Cursors.WaitCursor

                    ' Zjištění ID Objednávky a ID Zákazníka
                    strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
                    strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value
                    strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value

                    ' Zjištění příjmení a jména zákazníka
                    strZakaznik = Me.QryObjednavkaDataGridView(1, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value

                    ' Načtení proměnných pro zápis logů a načtení jména
                    strObj = strID_Objednavka
                    strZak = strID_Zakaznik
                    strJmenoLog = fncJmenoZakaznika(strZak)

                    My.Forms.Obsazenost.Show()

                    Me.Hide()

                    '' Zobrazení návratového kódu
                    'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

                    Cursor = Cursors.Default

                    Exit Sub

                End If

                ' F5 - Platba
                If e.KeyCode = Keys.F5 And ButtonPlatby.Visible = True Then
                    'strRadekPrehledOld = Me.QryObjednavkaBindingSource.Position

                    If admObjednavka > 2 Then
                        MsgBox("Přístup není povolen.", 48, "Systémová zpráva")
                        Exit Sub
                    End If

                    Cursor = Cursors.WaitCursor
                    'strBackKodZmena = False

                    ' Zjištění ID Objednávky a ID Zákazníka
                    strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
                    strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value
                    strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value

                    ' Kontrola ubytování hostů
                    Call subKontrolaPoctuUbytovanychZObjednavek(False)
                    Call subVysledekKontroly()

                    If strVysledekKontrolyUbytovani > 1 Then
                        Cursor = Cursors.Default
                        MsgBox("Chyba v ubytování na pokojích. Nelze přejít Do modulu Platby." & vbCrLf & strStringChybaUbytovani, MsgBoxStyle.Critical, "Systémová zpráva")
                        Exit Sub
                    End If

                    ' Zjištění příjmení a jména zákazníka
                    strZakaznik = Me.QryObjednavkaDataGridView(1, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value

                    ' Načtení proměnných pro zápis logů a načtní jména
                    strObj = strID_Objednavka
                    strZak = strID_Zakaznik
                    strJmenoLog = fncJmenoZakaznika(strZak)

                    My.Forms.Platby.Show()

                    Me.Hide()

                    '' Zobrazení návratového kódu
                    'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

                    Exit Sub

                End If
            End If

            ' F6 - Aktuálně platné objednávky
            If e.KeyCode = Keys.F6 Then

                Cursor = Cursors.WaitCursor

                strFilterObjednavek = "Aktualni"
                strFilterObjednavekOld = strFilterObjednavek

                Call SubFilterObjednavek()

                ' Přístup k tlačítkům
                Call SubButtonEnabled()

                ' Podbarvení ceny za dům
                Call SubCenaZaDum()

                ' Skok na stejné ID Objednávky jako před  filtrem 
                Call SubSkokNaStejneIDObjednavky()

                ' Zobrazení návratového kódu
                Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

                Cursor = Cursors.Default

            End If

            ' F7 - Všechny objednávky nezrušené
            If e.KeyCode = Keys.F7 Then

                Cursor = Cursors.WaitCursor

                If admObjednavka > 2 Then
                    MsgBox("Přístup není povolen.", 48, "Systémová zpráva")
                    Exit Sub
                End If

                ' Filtr objednávek
                strFilterObjednavek = "Nezrusene"
                strFilterObjednavekOld = strFilterObjednavek

                Call SubFilterObjednavek()

                ' Aktuální řádek první nahoře
                Me.QryObjednavkaDataGridView.FirstDisplayedCell = Me.QryObjednavkaDataGridView.CurrentCell


                ' Přístup k tlačítkům
                Call SubButtonEnabled()

                ' Podbarvení ceny za dům
                Call SubCenaZaDum()

                ' Skok na stejné ID Objednávky jako před  filtrem 
                Call SubSkokNaStejneIDObjednavky()

                'Me.Label1.Visible = False
                'Me.Label2.Visible = False

                ' Zobrazení návratového kódu
                Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

                Cursor = Cursors.Default

            End If

            ' F8 - Všechny objednávky včetně zrušených
            If e.KeyCode = Keys.F8 Then

                If admObjednavka > 2 Then
                    MsgBox("Přístup není povolen.", 48, "Systémová zpráva")
                    Exit Sub
                End If

                Cursor = Cursors.WaitCursor

                ' Filtr objednávek
                strFilterObjednavek = "Vsechny"
                strFilterObjednavekOld = strFilterObjednavek

                Call SubFilterObjednavek()

                ' Aktuální řádek první nahoře
                Me.QryObjednavkaDataGridView.FirstDisplayedCell = Me.QryObjednavkaDataGridView.CurrentCell

                ' Přístup k tlačítkům
                Call SubButtonEnabled()

                ' Podbarvení ceny za dům
                Call SubCenaZaDum()

                ' Skok na stejné ID Objednávky jako před  filtrem 
                Call SubSkokNaStejneIDObjednavky()

                'Me.Label1.Visible = False
                'Me.Label2.Visible = False

                ' Zobrazení návratového kódu
                Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

                Cursor = Cursors.Default

            End If

            ' F9 - Výběr objednávek
            If e.KeyCode = Keys.F9 And ButtonFiltrDatum.Visible = True Then

                If admObjednavka > 2 Then
                    MsgBox("Přístup není povolen.", 48, "Systémová zpráva")
                    Exit Sub
                End If

                strFilterObjednavekOld = strFilterObjednavek
                strFilterObjednavek = "VyberDatumu"

                ' Zjištění ID Objednávky a ID Zákazníka
                strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
                strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value
                strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value

                '  Otevření okna pro nastavení datumů
                My.Forms.FiltrDatumVyberObjednavek.ShowDialog()

                'Call subCopyFromDiskGoogle()
                'TODO: This line of code loads data into the 'DataPenzionDataSet.qryObjednavka' table. You can move, or remove it, as needed.
                Me.QryObjednavkaTableAdapter.Fill(Me.DataPenzionDataSet.qryObjednavka)

                ' Když ve form FiltrDatumVyberObjednavek stisknuto ESC - zrušení výběru objednávek
                If strFilterObjednavek = "Aktualni" Then
                    Call SubFilterObjednavek()
                    Call SubButtonEnabled()
                    Call SubCenaZaDum()
                    Call SubSkokNaStejneIDObjednavky()
                    Exit Sub
                End If

                ' Výběr objednávek
                Call SubFilterObjednavek()

                Call SubButtonEnabled()

                ' Test když není vybrán žádný záznam v Přehledu objednávek
                If Me.QryObjednavkaDataGridView.RowCount = 0 Then
                    MsgBox("Není vybrán žádný záznam.", MsgBoxStyle.Exclamation, "Systémová zpráva")
                    strFilterObjednavek = "Aktualni"
                    Call SubFilterObjednavek()
                    Call SubButtonEnabled()
                End If

                ' Podbarvení ceny za dům
                Call SubCenaZaDum()

                '' Zobrazení návratového kódu
                'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

            End If

            ' F10 - Nezaplacené objednávky
            If e.KeyCode = Keys.F10 And ButtonNezaplacene.Visible = True Then
                If admObjednavka > 2 Then
                    MsgBox("Přístup není povolen.", 48, "Systémová zpráva")
                    Exit Sub
                End If

                strFilterObjednavekOld = strFilterObjednavek

                strFilterObjednavek = "Nezaplacene"
                Call SubFilterObjednavek()

                ' Přístup k tlačítkům
                Call SubButtonEnabled()

                ' Podbarvení ceny za dům
                Call SubCenaZaDum()

                'Skok na stejné ID Objednávky jako před  filtrem 
                'Call SubSkokNaStejneIDObjednavky()

                '' Zobrazení návratového kódu
                'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

            End If

            ' F11 - Ubytovací kniha
            If e.KeyCode = Keys.F11 Then
                If Me.QryObjednavkaDataGridView.RowCount > 0 Then

                    Cursor = Cursors.WaitCursor

                    ' Zjištění ID Objednávky a ID Zákazníka
                    strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
                    strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value
                    strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value

                    ' Aktualizace záznamu v tbl UbytovaciKniha
                    strZruseno = Me.QryObjednavkaDataGridView(20, strRadekPrehled).Value
                    If strZruseno = False Then
                        Call subPridaniZaznamuUbytovaciKniha()
                    End If

                    My.Forms.UbytovaciKnihaZapis.Show()

                    Me.Hide()

                    '' Zobrazení návratového kódu
                    'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

                Else
                    strRadekPrehled = -1
                End If

            End If

            ' F12

            '' Alt + T - Vytvoření dokumentu pro tisk PrehleObjednavek.txt
            'If e.Alt And e.KeyCode = Keys.T Then
            '    If admObjednavka > 2 Then
            '        MsgBox("Přístup není povolen.", 48, "Systémová zpráva")
            '        Exit Sub
            '    End If

            '    ' Zjištění ID Objednávky a ID Zákazníka
            '    strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value
            '    strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value

            '    Cursor = Cursors.WaitCursor
            '    Call subTiskPrehledObjednavek()
            'End If

            ' Alt + G - Graf obsazenosti
            If e.Alt And e.KeyCode = Keys.G Then

                Cursor = Cursors.WaitCursor

                ' Zjištění ID Objednávky a ID Zákazníka
                strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
                strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value
                strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value

                My.Forms.ObsazenostGraf.Show()
                Me.Hide()

            End If

            ' Alt + P - okno Kontrola potvrzení závaznosti objednávky
            ' (nejdříve kontrola počtu záznamů a ošetření když 0)
            If e.Alt And e.KeyCode = Keys.P Then
                Dim cn As New ADODB.Connection
                Dim rsKontrola As New ADODB.Recordset

                cn.Open(con)
                rsKontrola.Open("qryObjednavkaAktivni", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
                strFilter = "ZavaznePozadavek = TRUE"
                rsKontrola.Filter = strFilter
                Dim strPocetZaznamu As Integer = rsKontrola.RecordCount
                rsKontrola.Close()
                cn.Close()


                Cursor = Cursors.Default

                If strPocetZaznamu > 0 Then
                    My.Forms.KontrolaPotvrzeniObjednavky.ShowDialog()
                Else
                    MsgBox("Kontrola potvrzení závazné objednávky." & vbCrLf & "Žádný záznam nebyl nelezen.", MsgBoxStyle.Information, "Systémová zpráva")
                End If
            End If

            ' Alt + O - Kontrola potvrzení závazné objednávky ZAP/VYP
            If e.Alt And e.KeyCode = Keys.O Then

                If admObjednavka >= 2 Then
                    MsgBox("Přístup není povolen.", 48, "Systémová zpráva")
                    Exit Sub
                End If

                strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
                strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value
                Me.QryObjednavkaBindingSource.Position = Me.QryObjednavkaBindingSource.Find("ID", strID_Objednavka)

                Dim cn As New ADODB.Connection
                Dim rsObj As New ADODB.Recordset
                cn.Open(con)

                rsObj.Open("qryObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
                strFilter = "ID=" & Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value
                rsObj.Filter = strFilter

                If rsObj.Fields("ZavaznePozadavek").Value = False Then
                    rsObj.Fields("ZavaznePozadavek").Value = True
                    rsObj.Fields("ZavaznePozadavekDatum").Value = Now.Date
                    rsObj.Update()
                    MsgBox("Kontrola požadavku na závazné potvrzení objednávky ZAPNUTO" & vbCrLf & "Datum nastavení požadavku: " & rsObj.Fields("ZavaznePozadavekDatum").Value, MsgBoxStyle.Information, "Nastavení požadavku kontroly")
                Else
                    rsObj.Fields("ZavaznePozadavek").Value = False
                    rsObj.Fields("ZavaznePozadavekDatum").Value = Nothing
                    rsObj.Update()
                    MsgBox("Kontrola požadavku na závazné potvrzení objednávky VYPNUTO", MsgBoxStyle.Information, "Nastavení požadavku kontroly")
                End If

                rsObj.Close()
                cn.Close()


                Me.QryObjednavkaBindingSource.Position = Me.QryObjednavkaBindingSource.Find("ID", strID_Objednavka)
                Me.QryObjednavkaBindingSource.ResetCurrentItem()

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try


    End Sub

    Private Sub PrehledObjednavek_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            ' Výška DGV na stránce
            Me.QryObjednavkaDataGridView.Height = Me.Height - 120

            ' Nastavení  šířky sloupců pro tablet
            Dim txt As String = My.User.Name
            If txt.Contains("TABLET-M2RQ4C6A") Then
                ' Ujistíme se, že sloupce jsou již vytvořené
                If QryObjednavkaDataGridView.Columns.Count = 0 Then Exit Sub

                ' Pro správné použití FillWeight musí být AutoSizeColumnsMode = Fill
                If QryObjednavkaDataGridView.AutoSizeColumnsMode <> DataGridViewAutoSizeColumnsMode.Fill Then
                    QryObjednavkaDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                End If

                ' Nastavení FillWeight
                If QryObjednavkaDataGridView.Columns.Contains("DatumOd") Then
                    QryObjednavkaDataGridView.Columns("DatumOd").FillWeight = 300
                End If
                If QryObjednavkaDataGridView.Columns.Contains("DatumDo") Then
                    QryObjednavkaDataGridView.Columns("DatumDo").FillWeight = 300
                End If

            End If

            '' Nastavení výšky řádků
            'If txt.Contains("HONZA-ACER") Then
            '    ' Zajistíme, že automatické přepočty řádků jsou vypnuté
            '    QryObjednavkaDataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None

            '    ' Šířka pro nové řádky
            '    QryObjednavkaDataGridView.RowTemplate.Height = 35

            '    ' A okamžitě aplikujeme na všechny existující řádky
            '    For Each r As DataGridViewRow In QryObjednavkaDataGridView.Rows
            '        r.Height = 35
            '    Next


            'End If

            ' Výška řádku DGV
            'Me.QryObjednavkaDataGridView.RowTemplate.MinimumHeight = 25
            'Me.QryObjednavkaDataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None

            'Me.QryObjednavkaDataGridView.RowTemplate.Height = 30
            'Me.QryObjednavkaDataGridView.RowTemplate.MinimumHeight = 25

            'For Each row As DataGridViewRow In Me.QryObjednavkaDataGridView.Rows
            '    row.Height = 30
            '    row.MinimumHeight = 25
            'Next



            Try

                Call subCopyFromDiskGoogle()

                'TODO: This line of code loads data into the 'DataPenzionDataSet.tblVerzeDat' table. You can move, or remove it, as needed.
                Me.TblVerzeDatTableAdapter.Fill(Me.DataPenzionDataSet.tblVerzeDat)
                'TODO: This line of code loads data into the 'DataPenzionDataSet.qryObjednavka' table. You can move, or remove it, as needed.
                Me.QryObjednavkaTableAdapter.Fill(Me.DataPenzionDataSet.qryObjednavka)

                'NastavVyskuRadku()

                ' Umístění poznámky a podbarvení Cena za dům
                Dim strX As Integer = Label1.Location.X
                Dim strY As Integer = ButtonKonec.Location.Y + ButtonKonec.Size.Height + 40
                Label1.Location = New Point(strX, strY)

                strX = Label2.Location.X
                Label2.Location = New Point(strX, strY)



            Catch ex As Exception
                MsgBox("Data nebyla nalezena." & vbCrLf & ex.Message & vbCrLf & vbCrLf & "Kontaktujte správce programu.", MsgBoxStyle.Critical, "Systémová zpráva")
                Application.Exit()
                Exit Sub
            End Try


            ' FILTR OBJEDNÁVEK - strFiltrObjednavek
            ' Aktualni - aktuálně platné
            ' Nezrusene - všechny nezrušené
            ' Vsechny - všechny včetně zrušených
            ' Nezaplacene - nezaplacené
            ' VyberDatumu - výběr podle datumu
            ' X - Přehled objednávek - Aktuální objednávky
            ' JednohoZakaznika - objednávky jednoho zákazníka

            ' Zobrazení návratového kódu
            Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name & "_1")


            strFilterObjednavekOld = strFilterObjednavek

            Select Case strFilterObjednavek
                Case "Aktualni"
                    strFilterObjednavek = "Aktualni"
                    Call SubFilterObjednavek()

                Case "Nezrusene"
                    strFilterObjednavek = "Nezrusene"
                    Call SubFilterObjednavek()

                Case "Vsechny"
                    strFilterObjednavek = "Vsechny"
                    Call SubFilterObjednavek()

                Case "Nezaplacene"
                    strFilterObjednavek = "Nezaplacene"
                    Call SubFilterObjednavek()

                Case "VyberDatumu"
                    strFilterObjednavek = "VyberDatumu"
                    Call SubFilterObjednavek()

                Case "JednohoZakaznika"
                    strFilterObjednavek = "JednohoZakaznika"
                    Call SubFilterObjednavek()

            End Select

            ' Otevření FormExit
            boolFormExitShow = True

            ' Otestování přepínačů 
            Dim cn As New ADODB.Connection
            Dim rsprep As New ADODB.Recordset
            cn.Open(con)
            rsprep.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            strPrirustkovyCalendar = rsprep.Fields("CalendarPrirustkovy").Value
            rsprep.Close()

            ' Podbarvení ceny za dům
            If strFilterObjednavek = "Aktualni" Then
                Call SubCenaZaDum()
            Else
                Me.Label1.Visible = False
                Me.Label2.Visible = False
            End If

            '' Zobrazení pracovní oblasti
            'If rsprep.Fields("pxx1").Value = True Then
            '    Dim strObrazovka As String = Windows.Forms.Screen.FromControl(Me).ToString
            '    Dim strSirka As Integer = Windows.Forms.Screen.GetWorkingArea(Me).Width
            '    Dim strVyska As Integer = Windows.Forms.Screen.GetWorkingArea(Me).Height
            '    MsgBox("Displej " & strObrazovka & vbCrLf & vbCrLf _
            '    & "Pracovní oblast " & strSirka & " x " & strVyska & vbCrLf _
            '    & "DGV šířka  " & QryObjednavkaDataGridView.Width)
            'End If

            ' Kontrola počtu záznamů v Objednávka Aktuální kde je zaslán požadavek na potvrzení rezervace
            Dim rsKontrola As New ADODB.Recordset
            rsKontrola.Open("qryObjednavkaAktivni", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            strFilter = "ZavaznePozadavek = True And ZavazneDatum = Null"
            rsKontrola.Filter = strFilter
            strPocetZaznamuPotvrzeniRezervace = rsKontrola.RecordCount
            rsKontrola.Close()

            '' Zobrazení okna Potvrzení objednávky
            'If strZobrazeniKontrolaPozadavkuZavazne = "ANO" And strZobrazeniOkna = 1 And strPocetZaznamu > 0 Then
            '    My.Forms.KontrolaPotvrzeniObjednavky.ShowDialog()
            'End If

            '' Okno Potvrzení objednávky již příště neotvírat
            'strZobrazeniOkna = 0

            ' Nastavení proměnné
            strNovaObjednavka = False

            ' Přístup k tlačítkům
            Call SubButtonEnabled()

            cn.Close()


            ' Zjištění ID Objednávky
            If strID_Objednavka = 0 Then
                strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value
            End If

            ' Přístup k tlačítkům
            Call SubButtonEnabled()


            ' Nastavení šířky Poznámka podle veikosti displeje
            If QryObjednavkaDataGridView.Width > 1200 Then
                Dim koef As Single = (QryObjednavkaDataGridView.Width - 1145) / 100
                QryObjednavkaDataGridView.Columns(19).FillWeight = 250 * koef
            End If


            Cursor = Cursors.Default

            ' Zobrazení návratového kódu
            Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name & "_2")

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    'Private Sub QryObjednavkaDataGridView_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs) Handles QryObjednavkaDataGridView.DataBindingComplete

    '    For Each row As DataGridViewRow In QryObjednavkaDataGridView.Rows
    '        row.Height = 25
    '        row.MinimumHeight = 25
    '    Next

    'End Sub

    Private Sub ButtonZakaznik_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonZakaznik.Click

        Try
            'strRadekPrehledOld = Me.QryObjednavkaBindingSource.Position

            If admObjednavka > 2 Then
                MsgBox("Přístup není povolen.", 48, "Systémová zpráva")
                Exit Sub
            End If

            If admZakaznik > 2 Then
                MsgBox("Přístup není povolen.", 48, "Systémová zpráva")
                Exit Sub
            End If

            Cursor = Cursors.WaitCursor

            ' Zjištění ID Objednávky a ID Zákazníka
            strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
            strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value
            strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value

            strNovyZakaznik = "False"
            strNovaObjednavka = False

            ' Nastavení filtru objednávek
            If strFilterObjednavek = "JednohoZakaznika" Then strFilterObjednavek = strFilterObjednavekOld


            My.Forms.Zakaznik.Show()
            My.Forms.Zakaznik.TblZakaznikBindingSource.Position = My.Forms.Zakaznik.TblZakaznikBindingSource.Find("ID", strID_Zakaznik)

            Me.Hide()
            'Me.Close()

            '' Zobrazení návratového kódu
            'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonNezrusene_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonNezrusene.Click

        Try

            If admObjednavka > 2 Then
                MsgBox("Přístup není povolen.", 48, "Systémová zpráva")
                Exit Sub
            End If

            Cursor = Cursors.WaitCursor

            ' Zjištění ID Objednávky a ID Zákazníka
            strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
            strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value
            strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value

            strFilterObjednavek = "Nezrusene"
            strFilterObjednavekOld = strFilterObjednavek

            Call SubFilterObjednavek()

            ' Aktuální řádek první nahoře
            Me.QryObjednavkaDataGridView.FirstDisplayedCell = Me.QryObjednavkaDataGridView.CurrentCell

            ' Přístup k tlačítkům
            Call SubButtonEnabled()

            ' Podbarvení ceny za dům
            Call SubCenaZaDum()

            'Skok na stejné ID Objednávky jako před  filtrem 
            Call SubSkokNaStejneIDObjednavky()

            'Me.Label1.Visible = False
            'Me.Label2.Visible = False

            ' Zobrazení návratového kódu
            Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

            Cursor = Cursors.Default

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click

        'If strFilterObjednavek = "JednohoZakaznika" Then
        '    strFilterObjednavek = strFilterObjednavekOld
        'End If

        Me.Close()

    End Sub

    Private Sub ButtonNovaObjednavka_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonNovaObjednavka.Click

        Try

            Cursor = Cursors.WaitCursor

            ' Zjištění ID Zákazníka
            strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
            strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value
            strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value

            strFilterObjednavekOld = strFilterObjednavek
            strFilterObjednavek = "NovyZakaznik"

            Call SubNovaObjednavka()

            If strStorno = False Then
                If strFilterObjednavek = "NovyZakaznik" Then
                    strFilterObjednavek = strFilterObjednavekOld
                    My.Forms.Zakaznik.Show()
                    'My.Forms.Zakaznik.PrijmeniTextBox.Focus()
                    My.Forms.Zakaznik.JmenoTextBox.Focus()

                    ' Příjmení bez diakriiky
                    My.Forms.Zakaznik.PrijmeniNoDiaTextBox.Text = RemoveDiacritic(My.Forms.Zakaznik.PrijmeniTextBox.Text)

                Else

                End If

                Me.Hide()
            Else

            End If

            '' Zobrazení návratového kódu
            'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

            Cursor = Cursors.Default

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonVsechny_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonVsechny.Click

        Try

            If admObjednavka > 2 Then
                MsgBox("Přístup není povolen.", 48, "Systémová zpráva")
                Exit Sub
            End If

            Cursor = Cursors.WaitCursor

            ' Zjištění ID Objednávky a ID Zákazníka
            strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
            strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value
            strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value

            strFilterObjednavek = "Vsechny"
            strFilterObjednavekOld = strFilterObjednavek

            Call SubFilterObjednavek()

            ' Aktuální řádek první nahoře
            Me.QryObjednavkaDataGridView.FirstDisplayedCell = Me.QryObjednavkaDataGridView.CurrentCell


            ' Přístup k tlačítkům
            Call SubButtonEnabled()

            ' Podbarvení ceny za dům
            Call SubCenaZaDum()

            'Skok na stejné ID Objednávky jako před  filtrem 
            Call SubSkokNaStejneIDObjednavky()

            'Me.Label1.Visible = False
            'Me.Label2.Visible = False

            ' Zobrazení návratového kódu
            Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

            Cursor = Cursors.Default

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonAktualni_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonAktualni.Click

        Try

            Cursor = Cursors.WaitCursor

            strFilterObjednavek = "Aktualni"
            strFilterObjednavekOld = strFilterObjednavek

            Call SubFilterObjednavek()
            Call SubButtonEnabled()
            Call SubCenaZaDum()
            Call SubSkokNaStejneIDObjednavky()

            ' Zobrazení návratového kódu
            Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

            Cursor = Cursors.Default

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonSluzby_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonSluzby.Click

        Try
            If admSluzby = 1 Or admSluzby = 4 Then
                Cursor = Cursors.WaitCursor

                ' Zjištění ID Objednávky a ID Zákazníka
                strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
                strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value
                strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value

                My.Forms.Sluzby.Show()

                Me.Hide()
                'Me.Close()

                '' Zobrazení návratového kódu
                'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

            Else
                MsgBox("Přístup není povolen.", MsgBoxStyle.Exclamation, "Systémová zpráva")
                Exit Sub
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub SubOpenObjednavka()

        Try

            If admObjednavka = 3 Then
                MsgBox("Přístup není povolen.", 48, "Systémová zpráva")
            Else

                strNovaObjednavka = "False"

                Cursor = Cursors.WaitCursor

                ' Zjištění ID Objednávky a ID_Zakaznika
                strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
                strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value
                strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value

                ' Zjištění příjmení a jména zákazníka
                strZakaznik = Me.QryObjednavkaDataGridView(1, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value

                My.Forms.Objednavka.Show()

                Me.Hide()
                'Me.Close()

                '' Zobrazení návratového kódu
                'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonObsazeniPokoju_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonObsazeniPokoju.Click

        Try
            'strRadekPrehledOld = Me.QryObjednavkaBindingSource.Position

            If admObjednavka > 2 Then
                MsgBox("Přístup není povolen.", 48, "Systémová zpráva")
                Exit Sub
            End If

            Cursor = Cursors.WaitCursor

            ' Zjištění ID Objednávky a ID Zakaznika
            strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
            strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value
            strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value

            ' Zjištění příjmení a jména zákazníka
            strZakaznik = Me.QryObjednavkaDataGridView(1, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value

            ' Načtení proměnných pro zápis logů a načtení jména
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            StrJmenoLog=fncJmenoZakaznika(strZak)

            My.Forms.Obsazenost.Show()

            Me.Hide()
            'Me.Close()

            '' Zobrazení návratového kódu
            'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonNezaplacene_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonNezaplacene.Click

        Try

            If admObjednavka > 2 Then
                MsgBox("Přístup není povolen.", 48, "Systémová zpráva")
                Exit Sub
            End If

            strFilterObjednavekOld = strFilterObjednavek

            strFilterObjednavek = "Nezaplacene"
            Call SubFilterObjednavek()

            ' Přístup k tlačítkům
            Call SubButtonEnabled()

            ' Podbarvení ceny za dům
            Call SubCenaZaDum()

            'Skok na stejné ID Objednávky jako před  filtrem 
            'Call SubSkokNaStejneIDObjednavky()

            '' Zobrazení návratového kódu
            'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonPlatby_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonPlatby.Click

        Try
            'strRadekPrehledOld = Me.QryObjednavkaBindingSource.Position

            If admObjednavka > 2 Then
                MsgBox("Přístup není povolen.", 48, "Systémová zpráva")
                Exit Sub
            End If

            Cursor = Cursors.WaitCursor

            ' Zjištění ID Objednávky a ID Zákazníka
            strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
            strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value
            strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value

            ' Kontrola ubytování hostů
            Call subKontrolaPoctuUbytovanychZObjednavek(False)
            Call subVysledekKontroly()

            If strVysledekKontrolyUbytovani > 1 Then

                MsgBox("Chyba v ubytování na pokojích. Nelze přejít Do modulu Platby." & vbCrLf & strStringChybaUbytovani, MsgBoxStyle.Critical, "Systémová zpráva")
                Exit Sub

            End If

            ' Zjištění příjmení a jména zákazníka
            strZakaznik = Me.QryObjednavkaDataGridView(1, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value

            ' Načtení proměnných pro zápis logů a načtení jména
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            StrJmenoLog=fncJmenoZakaznika(strZak)

            My.Forms.Platby.Show()

            Me.Hide()
            'Me.Close()

            '' Zobrazení návratového kódu
            'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub QryObjednavkaDataGridView_CellMouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles QryObjednavkaDataGridView.CellMouseDoubleClick

        Try

            strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
            strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value
            strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value

            If e.ColumnIndex = 19 Then

                ' OTEVŘENÍ POZNÁMKY - double click
                'strEnter = False

                strObj = Me.QryObjednavkaDataGridView(0, strRadekPrehled).Value
                If IsDBNull(Me.QryObjednavkaDataGridView(19, strRadekPrehled).Value) Then
                    strPoznamka = ""
                Else
                    strPoznamka = Me.QryObjednavkaDataGridView(19, strRadekPrehled).Value
                End If

                ' Pro zápis do logů
                strOld = strPoznamka

                ' Načtení proměnných pro zápis logů a načtení jména
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                StrJmenoLog=fncJmenoZakaznika(strZak)

                boolFormExitShow = False
                strPoznamkaClose = "Prehled"

                My.Forms.Poznamka.Show()

                ''Call subCopyFromDiskGoogle()
                ''TODO: This line of code loads data into the 'DataPenzionDataSet.qryObjednavka' table. You can move, or remove it, as needed.
                'Me.QryObjednavkaTableAdapter.Fill(Me.DataPenzionDataSet.qryObjednavka)
                ''Call SubSkokNaStejneIDObjednavky()
                'Call SubCenaZaDum()

                'Cursor = Cursors.Default

                Me.Close()

            Else
                ' OTEVŘENÍ OBJEDNÁVKY - double click

                strNovaObjednavka = "False"
                If strRadekPrehled > -1 Then
                    Cursor = Cursors.WaitCursor
                    SubOpenObjednavka()
                End If

            End If

            '' Zobrazení návratového kódu
            'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

            Cursor = Cursors.Default

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonObjednavky_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonObjednavky.Click

        'strRadekPrehledOld = Me.QryObjednavkaBindingSource.Position

        Cursor = Cursors.WaitCursor
        Call SubOpenObjednavka()

        '' Zobrazení návratového kódu
        'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

    End Sub

    Private Sub SubNovaObjednavka()

        Try

            Dim strMsg As String
            strStorno = False

            strPrijmeniNove = InputBox("Zadejte příjmení zákazníka:", "Nový zákazník")

            If strPrijmeniNove = vbNullString Then
                MsgBox("Nebylo zadáno příjmení nebo bylo stisknuto Storno." & vbCrLf & "Nová objednávka nebude vytvořena.", , "Systémová zpráva")
                strFilterObjednavek = strFilterObjednavekOld
                strStorno = True
                Exit Sub
            End If

            Cursor = Cursors.WaitCursor

            ' Odstranění velkých písmen a diakritiky
            Dim strPrijmeniNoveNoDia As String = RemoveDiacritic(strPrijmeniNove)

            ' Vyhledání příjmení v recordsetu
            Dim cn As New ADODB.Connection
            Dim rs As New ADODB.Recordset

            cn.Open(con)
            rs.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "PrijmeniNoDia Like " & "'" & strPrijmeniNoveNoDia & "*" & "'"
            rs.Filter = strFilter

            ' Hledání existujícího zákazníka
            If rs.BOF Or rs.EOF Then
                ' Zákazník nenalezen = Nový zákazník
                rs.AddNew("Prijmeni", strPrijmeniNove)
                rs.Fields("ID_Zeme").Value = 1
                rs.Update()
                strID_Zakaznik = rs.Fields("ID").Value
                strNovyZakaznik = "True"

            Else
                ' Zákazník nalezen

                strMsg = "V databázi již existuje zákazník s tímto příjmením." & vbCrLf

                Do While Not rs.EOF
                    strMsg = strMsg & vbCrLf & rs.Fields("Prijmeni").Value & " " & rs.Fields("Jmeno").Value
                    rs.MoveNext()
                Loop

                strMsg = strMsg & vbCrLf & vbCrLf & "Chceš použít k objednávce záznam již existujícího zákazníka?"

                If MsgBox(strMsg, 36, "Systémová zpráva") = vbYes Then
                    ' Chci existujícího zákazníka
                    rs.MoveFirst()
                    strID_Zakaznik = rs.Fields("ID").Value
                    strNovyZakaznik = False
                Else
                    ' Chci nového zákazníka
                    rs.AddNew("Prijmeni", strPrijmeniNove)
                    rs.Fields("ID_Zeme").Value = 1
                    rs.Update()
                    strID_Zakaznik = rs.Fields("ID").Value
                    strNovyZakaznik = True
                End If

                Cursor = Cursors.WaitCursor

            End If

            rs.Close()
            cn.Close()


            strNovaObjednavka = True

            '' Zobrazení návratového kódu
            'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonFiltrDatum_Click(sender As System.Object, e As System.EventArgs) Handles ButtonFiltrDatum.Click

        Try

            If admObjednavka > 2 Then
                MsgBox("Přístup není povolen.", 48, "Systémová zpráva")
                Exit Sub
            End If

            strFilterObjednavekOld = strFilterObjednavek

            ' Když FALSE, tak budou zobrazeny nezrušené objednávky, když TRUE, tak budou zobrazeny všechny objednávky včetně zrušených   
            Select Case strFilterObjednavek
                Case "Aktualni"
                    boolZruseno = False
                Case "Nezrusene"
                    boolZruseno = False
                Case "Vsechny"
                    boolZruseno = True
            End Select

            strFilterObjednavek = "VyberDatumu"

            ' Zjištění ID Objednávky a ID Zákazníka
            strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
            strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value
            strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value

            '  Otevření okna pro nastavení datumů
            My.Forms.FiltrDatumVyberObjednavek.ShowDialog()

            'Call subCopyFromDiskGoogle()
            'TODO: This line of code loads data into the 'DataPenzionDataSet.qryObjednavka' table. You can move, or remove it, as needed.
            Me.QryObjednavkaTableAdapter.Fill(Me.DataPenzionDataSet.qryObjednavka)

            ' Když ve form FiltrDatumVyberObjednavek stisknuto ESC - zrušení výběru objednávek
            If strFilterObjednavek = "Aktualni" Then
                Call SubFilterObjednavek()
                Call SubButtonEnabled()
                Call SubCenaZaDum()
                Call SubSkokNaStejneIDObjednavky()
                Exit Sub
            End If

            ' Výběr objednávek
            Try
                Call SubFilterObjednavek()
                Call SubButtonEnabled()

                ' Test když není vybrán žádný záznam v Přehledu objednávek
                If Me.QryObjednavkaDataGridView.RowCount = 0 Then
                    MsgBox("Není vybrán žádný záznam.", MsgBoxStyle.Exclamation, "Systémová zpráva")

                    strFilterObjednavek = "Aktualni"
                    Call SubFilterObjednavek()
                    Call SubButtonEnabled()
                End If

                ' Podbarvení ceny za dům
                Call SubCenaZaDum()

                '' Zobrazení návratového kódu
                'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

            Catch ex As Exception

                ' Přístup k tlačítkům
                Call SubButtonEnabled()

                MsgBox("Nejsou vybrány žádné objednávky.", MsgBoxStyle.Information, "Systémová zpráva")

                Me.ButtonGraf.Visible = False
            End Try

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub SubButtonEnabled()

        Try

            ' Není žádná objednávka
            If QryObjednavkaDataGridView.Rows.Count = 0 Then
                Me.ButtonZakaznik.Enabled = False
                Me.ButtonObjednavky.Enabled = False
                Me.ButtonObsazeniPokoju.Enabled = False
                Me.ButtonPlatby.Enabled = False
                Me.ButtonFiltrDatum.Enabled = False
                Me.ButtonNezaplacene.Enabled = False
                Me.ButtonGraf.Enabled = False
                Me.ButtonUbytovaciKniha.Enabled = False
                Me.ButtonKontrolaObsazeniPokoju.Enabled = False
                Me.ButtonPrint.Enabled = False
                Exit Sub
            End If


            If strID_Objednavka > 0 Then

                ' Přístup k tlačítkům podle návratového kódu
                Select Case strFilterObjednavek
                    Case "Aktualni", "VyberDatumu"
                        'Me.ButtonNovaObjednavka.Enabled = True
                        Me.ButtonAktualni.Enabled = True
                        Me.ButtonNezrusene.Enabled = True
                        Me.ButtonVsechny.Enabled = True
                        Me.ButtonSluzby.Enabled = True

                        ' Přístup podle nastavení zatržítka Ubytování
                        Call subPristupPodleUbytovani()

                        ' Přístup k tlačítku Nová objednávka podle přístupových práv
                        'If admObjednavka = 1 And admZakaznik = 1 Then
                        If admObjednavka = 1 Then
                            Me.ButtonNovaObjednavka.Enabled = True
                        Else
                            Me.ButtonNovaObjednavka.Enabled = False
                        End If

                    Case "Nezrusene", "Vsechny"
                        'Me.ButtonNovaObjednavka.Enabled = True
                        Me.ButtonAktualni.Enabled = True
                        Me.ButtonNezrusene.Enabled = True
                        Me.ButtonVsechny.Enabled = True
                        Me.ButtonSluzby.Enabled = True

                        ' Přístup podle nastavení zatržítka Ubytování
                        Call subPristupPodleUbytovani()

                        ' Přístup k tlačítku Nová objednávka podle přístupových práv
                        'If admObjednavka = 1 And admZakaznik = 1 Then
                        If admObjednavka = 1 Then
                            Me.ButtonNovaObjednavka.Enabled = True
                        Else
                            Me.ButtonNovaObjednavka.Enabled = False
                        End If

                    Case "Nezaplacene"
                        Me.ButtonNovaObjednavka.Enabled = False
                        Me.ButtonAktualni.Enabled = True
                        Me.ButtonNezrusene.Enabled = True
                        Me.ButtonVsechny.Enabled = True
                        Me.ButtonPlatby.Enabled = True

                        Me.ButtonZakaznik.Enabled = False
                        Me.ButtonObjednavky.Enabled = False
                        Me.ButtonFiltrDatum.Enabled = False
                        Me.ButtonGraf.Enabled = False
                        Me.ButtonUbytovaciKniha.Enabled = False
                        Me.ButtonKontrolaObsazeniPokoju.Enabled = False
                        Me.ButtonPrint.Enabled = False
                        Me.ButtonSluzby.Enabled = False

                    Case "JednohoZakaznika"
                        Me.ButtonZakaznik.Enabled = True
                        Me.ButtonObjednavky.Enabled = True
                        Me.ButtonObsazeniPokoju.Enabled = True
                        Me.ButtonPlatby.Enabled = True
                        Me.ButtonUbytovaciKniha.Enabled = True

                        Me.ButtonAktualni.Enabled = False
                        Me.ButtonFiltrDatum.Enabled = False
                        Me.ButtonGraf.Enabled = False
                        Me.ButtonKontrolaObsazeniPokoju.Enabled = False
                        Me.ButtonNezaplacene.Enabled = False
                        Me.ButtonNezrusene.Enabled = False
                        Me.ButtonNovaObjednavka.Enabled = False
                        Me.ButtonPrint.Enabled = False
                        Me.ButtonSluzby.Enabled = False
                        Me.ButtonVsechny.Enabled = False

                    Case Else
                        Me.ButtonNovaObjednavka.Enabled = True
                        Me.ButtonAktualni.Enabled = True
                        Me.ButtonNezrusene.Enabled = True
                        Me.ButtonVsechny.Enabled = True
                        Me.ButtonSluzby.Enabled = True

                        ' Přístup podle nastavení zatržítka Ubytování
                        Call subPristupPodleUbytovani()

                        ' Přístup k tlačítku Nová objednávka podle přístupových práv
                        If admObjednavka = 1 Then
                            Me.ButtonNovaObjednavka.Enabled = True
                        Else
                            Me.ButtonNovaObjednavka.Enabled = False
                        End If

                End Select


                ' Přístp k tlačítkům podle admLite
                If admLite = True Then
                    Me.ButtonNezaplacene.Visible = False
                    Me.ButtonObsazeniPokoju.Visible = False
                    Me.ButtonPlatby.Visible = False
                End If


            End If

            '' Zobrazení návratového kódu
            'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonKontrolaObsazeniPokoju_Click(sender As System.Object, e As System.EventArgs) Handles ButtonKontrolaObsazeniPokoju.Click

        Try
            Cursor = Cursors.WaitCursor
            'Nastavení proměnné určuje odkud se spouští ModuleKontrola.vb
            strKontrolaObsazenostiPokoju = True

            ' Zjištění ID Objednávky a ID Zákazníka
            strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
            strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value
            strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentRow.Index).Value

            ' Výběr datumu pro úklid když je vybráno DatumDo
            If Me.QryObjednavkaDataGridView.CurrentCell.ColumnIndex = 4 Then
                Dim Radek As Integer = Me.QryObjednavkaDataGridView.CurrentCell.RowIndex
                strUklidDatum = Me.QryObjednavkaDataGridView.CurrentCell.Value
                Me.QryObjednavkaDataGridView.CurrentCell = Me.QryObjednavkaDataGridView(0, Radek)
            Else
                strUklidDatum = Nothing
            End If

            ' Nastavení proměnné pro výběr budovy
            strVyberBudovy = 123

            My.Forms.FiltrDatumKontrolaObsazeni.Show()

            Me.Hide()

            '' Zobrazení návratového kódu
            'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonPrint_Click(sender As System.Object, e As System.EventArgs) Handles ButtonPrint.Click

        My.Forms.PrintPrehledObjednavek.ShowDialog()

    End Sub

    Private Sub SubSkokNaStejneIDObjednavky()

        Try
            ' Skok na stejné ID Objednávky jako před  filtrem 

            If strRadekPrehled > -1 And Me.QryObjednavkaDataGridView.Rows.Count > 0 Then
                'Me.QryObjednavkaDataGridView.CurrentCell = Me.QryObjednavkaDataGridView(0, strRadekPrehled)
                Me.QryObjednavkaBindingSource.Position = Me.QryObjednavkaBindingSource.Find("ID", strID_Objednavka)

            Else
                If Me.QryObjednavkaDataGridView.Rows.Count > 0 Then
                    Me.QryObjednavkaDataGridView.CurrentCell = Me.QryObjednavkaDataGridView(0, 0)
                End If

            End If

            '' Zobrazení návratového kódu
            'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonUbytovaciKniha_Click(sender As Object, e As EventArgs) Handles ButtonUbytovaciKniha.Click

        Try
            If Me.QryObjednavkaDataGridView.RowCount > 0 Then

                Cursor = Cursors.WaitCursor

                ' Zjištění ID Objednávky a ID Zákazníka
                strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
                strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value
                strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value

                ' Aktualizace záznamu v tbl UbytovaciKniha
                strZruseno = Me.QryObjednavkaDataGridView(20, strRadekPrehled).Value
                If strZruseno = False Then
                    Call subPridaniZaznamuUbytovaciKniha()
                End If

                My.Forms.UbytovaciKnihaZapis.Show()

                Me.Hide()

                '' Zobrazení návratového kódu
                'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

            Else
                strRadekPrehled = -1
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub QryObjednavkaDataGridView_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles QryObjednavkaDataGridView.DataError

        Try


        Catch ex As Exception

        End Try

    End Sub

    Private Sub ButtonGraf_Click(sender As Object, e As EventArgs) Handles ButtonGraf.Click

        Try
            Cursor = Cursors.WaitCursor

            My.Forms.ObsazenostGraf.Show()

            Me.Hide()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub PrehledObjednavek_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        Try
            ' Zjištění ID Objednávky a ID Zákazníka
            strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
            strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value
            strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value

            If strNovaObjednavka = False And boolFormExitShow = True Then
                My.Forms.FormExit.Show()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub QryObjednavkaDataGridView_RowPrePaint(sender As Object, e As DataGridViewRowPrePaintEventArgs) Handles QryObjednavkaDataGridView.RowPrePaint

        ' Podbarvení zrušených objednávek

        Try

            Dim row As DataGridViewRow = Me.QryObjednavkaDataGridView.Rows(e.RowIndex)

            With row
                If (.Cells(20).Value = True) Then

                    .DefaultCellStyle.BackColor = Color.Pink

                End If

                ' ---------------------------------------------
                '  Nastavení výšky řádku DGV
                ' ---------------------------------------------
                'QryObjednavkaDataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None
                'QryObjednavkaDataGridView.Rows(e.RowIndex).Height = 25
                'QryObjednavkaDataGridView.DefaultCellStyle.WrapMode = DataGridViewTriState.False

            End With

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub QryObjednavkaDataGridView_KeyUp(sender As Object, e As KeyEventArgs) Handles QryObjednavkaDataGridView.KeyUp

        Try

            ' Klávesy šipka dolů a nahoru
            If e.KeyCode = Keys.Down Then
                ' Zjištění ID Objednávky a ID Zákazníka
                strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
                strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value
                strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value
                Call SubButtonEnabled()
            End If

            If e.KeyCode = Keys.Up Then
                ' Zjištění ID Objednávky a ID Zákazníka
                strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
                strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value
                strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value
                Call SubButtonEnabled()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub PrehledObjednavek_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged

        Try

            If Me.Visible = True Then

                ' PrehledObjednavek se otvírá
                Cursor = Cursors.WaitCursor

                If strPismo > 0 Then
                    ZmenLabel(Me, strPismo)
                    MakeExcludedControlsExplicit(Me)
                    Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
                    ApplyFontToForm(Me, appFont)
                End If


                'Call subCopyFromDiskGoogle()

                ''TODO: This line of code loads data into the 'DataPenzionDataSet.tblVerzeDat' table. You can move, or remove it, as needed.
                'Me.TblVerzeDatTableAdapter.Fill(Me.DataPenzionDataSet.tblVerzeDat)
                ''TODO: This line of code loads data into the 'DataPenzionDataSet.qryObjednavka' table. You can move, or remove it, as needed.
                'Me.QryObjednavkaTableAdapter.Fill(Me.DataPenzionDataSet.qryObjednavka)

                Me.TblVerzeDatTableAdapter.Fill(Me.DataPenzionDataSet.tblVerzeDat)
                Me.QryObjednavkaTableAdapter.Fill(Me.DataPenzionDataSet.qryObjednavka)

                If strFilterObjednavek = "VyberDatumu" Then

                    Dim strFilterDatumu As String

                    strFilterDatumu = "(DatumOd<=#" & Format$(CDate(DDo), "MM/dd/yyyy") & "# And DatumDo>=#" & Format$(CDate(DOd), "MM/dd/yyyy") & "#)"

                    If boolZruseno Then
                        strFilterDatumu &= " AND Zruseno=True"
                    Else
                        strFilterDatumu &= " AND Zruseno=False"
                    End If

                    If boolUbyt AndAlso boolRest Then
                        If boolBudova1 = True OrElse boolBudova2 = True Then
                            strFilterDatumu &= " AND ((Ubytovani=True AND VyberBudovy=True) OR AkceRestaurace=True)"
                        Else
                            strFilterDatumu &= " AND ((Ubytovani=True AND VyberBudovy=True))"
                        End If

                    ElseIf boolUbyt Then
                            strFilterDatumu &= " AND Ubytovani=True AND VyberBudovy=True"

                        ElseIf boolRest Then
                            If boolBudova1 = True OrElse boolBudova2 = True Then
                                strFilterDatumu &= " AND AkceRestaurace=True"
                            Else
                                strFilterDatumu &= " AND 1=0"
                            End If

                        Else
                            strFilterDatumu &= " AND ID=-1"
                    End If

                    Me.QryObjednavkaBindingSource.Filter = strFilterDatumu

                Else
                    Call SubFilterObjednavek()
                End If




                Select Case strFilterObjednavek
                    Case "Aktualni"
                        strFilterObjednavek = "Aktualni"
                        Call SubFilterObjednavek()
                        Call SubButtonEnabled()
                        Call SubCenaZaDum()
                        Call SubSkokNaStejneIDObjednavky()
                    Case "Nezrusene"
                        strFilterObjednavek = "Nezrusene"
                        Call SubFilterObjednavek()
                        Call SubButtonEnabled()
                        Call SubCenaZaDum()
                        Call SubSkokNaStejneIDObjednavky()
                    Case "Vsechny"
                        strFilterObjednavek = "Vsechny"
                        Call SubFilterObjednavek()
                        Call SubButtonEnabled()
                        Call SubCenaZaDum()
                        Call SubSkokNaStejneIDObjednavky()
                    Case "Nezaplacene"
                        strFilterObjednavek = "Nezaplacene"
                        Call SubFilterObjednavek()
                        Call SubButtonEnabled()
                    Case "VyberDatumu"
                        strFilterObjednavek = "VyberDatumu"
                        'Call SubFilterObjednavek()
                        Call SubButtonEnabled()
                        Call SubCenaZaDum()
                        Call SubSkokNaStejneIDObjednavky()
                    Case "JednohoZakaznika"
                        strFilterObjednavek = "JednohoZakaznika"
                        Call SubFilterObjednavek()
                        Call SubButtonEnabled()
                        Call SubCenaZaDum()
                        Call SubSkokNaStejneIDObjednavky()
                End Select

                'If strFilterObjednavek <> "JednohoZakaznika" Then
                '    Call SubFilterObjednavek()
                '    Call SubButtonEnabled()
                '    Call SubCenaZaDum()
                '    Call SubSkokNaStejneIDObjednavky()
                'End If

                ' Zobrazení tlačítka Služby
                If admSluzby = 5 Then
                    Me.ButtonSluzby.Visible = False
                End If

                Cursor = Cursors.Default
                Me.ButtonKonec.Select()

            Else

                ' PrehledObjednavek se zavírá
                If Me.QryObjednavkaDataGridView.Rows.Count > 0 Then
                    strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
                    strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value
                    strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value
                End If



            End If

            ' Zobrazení návratového kódu
            Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub SubFilterObjednavek()

        ' Aktualni - aktuálně platné
        ' Nezrusene - všechny nezrušené
        ' Vsechny - všechny včetně zrušených
        ' Nezaplacene - nezaplacené
        ' VyberDatumu - výběr podle datumu
        ' X - Přehled objednávek - Aktuální objednávky
        ' JednohoZakaznika - objednávky jednoho zákazníka


        Try

            Dim cn As New ADODB.Connection
            cn.Open(con)
            Dim rsPrepinace As New ADODB.Recordset
            rsPrepinace.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            Dim strRokHistorie As Integer = rsPrepinace.Fields("RokHistorie").Value

            ' Oprava roku historie
            If strRokHistorie < 2012 Then
                strRokHistorie = 2012
                rsPrepinace.Fields("RokHistorie").Value = 2012
                rsPrepinace.Update()
            End If

            rsPrepinace.Close()
            cn.Close()


            Dim strDate As String

            Select Case strFilterObjednavek

                Case "Aktualni"    ' aktuálně platné
                    strDate = Format(Today, "M/d/yyyy")
                    strFilter = "Zruseno=False" & " And " & "DatumDo>=#" & strDate & "#"

                    Me.Text = "Přehled aktuálních objednávek"

                    Me.QryObjednavkaBindingSource.Filter = strFilter
                    Me.QryObjednavkaBindingNavigator.BindingSource.Filter = strFilter

                    ' Skok na stejné ID Objednávky jako před  filtrem 
                    Call SubSkokNaStejneIDObjednavky()

                Case "Nezrusene"    ' všechny nezrušené
                    Dim strDatum As Date = CDate("1/1/" & strRokHistorie)
                    strFilter = "DatumOd>=#" & strDatum & "# And " & "Zruseno=False"
                    Me.Text = "Přehled všech nezrušených objednávek od 1.1." & strRokHistorie

                    Me.QryObjednavkaBindingSource.Filter = strFilter
                    Me.QryObjednavkaBindingNavigator.BindingSource.Filter = strFilter

                    ' Skok na stejné ID Objednávky jako před  filtrem 
                    Call SubSkokNaStejneIDObjednavky()

                Case "Vsechny"    ' všechny včetně zrušených
                    Dim strDatum As Date = CDate("1/1/" & strRokHistorie)
                    strFilter = "DatumOd>=#" & strDatum & "#"
                    Me.Text = "Přehled všech objednávek včetně zrušených od 1.1." & strRokHistorie

                    Me.QryObjednavkaBindingSource.Filter = strFilter
                    Me.QryObjednavkaBindingNavigator.BindingSource.Filter = strFilter

                    ' Skok na stejné ID Objednávky jako před  filtrem 
                    Call SubSkokNaStejneIDObjednavky()

                Case "Nezaplacene"    ' nezaplacené
                    strDate = Format(Today, "M/d/yyyy")
                    strFilter = "Zruseno=False" & " And " & "Zaplaceno=False" & " And " & "Ubytovani=True" & " And " & "DatumOd<=#" & strDate & "#"

                    Me.Text = "Přehled nezaplacených objednávek"

                    Me.QryObjednavkaBindingSource.Filter = strFilter
                    Me.QryObjednavkaBindingNavigator.BindingSource.Filter = strFilter

                    If Me.QryObjednavkaBindingSource.Count = 0 Then

                        ' Když je vše zaplaceno
                        MsgBox("Všechny objednávky jsou zaplacené.", MsgBoxStyle.Information, "Systémová zpráva")

                        strFilterObjednavek = strFilterObjednavekOld
                        Call SubFilterObjednavek()

                    End If

                Case "VyberDatumu"    ' výběr podle datumu

                    Dim strDateOd As String = ""
                    Dim strDateDo As String = ""

                    Try

                        If DOd = #12:00:00 AM# Then
                            strDateOd = Format(Today, "M/d/yyyy")
                        Else
                            strDateOd = Format(DOd, "M/d/yyyy")
                        End If

                        If DDo = #12:00:00 AM# Then
                            strDateDo = Format(Today, "M/d/yyyy")
                        Else
                            strDateDo = Format(DDo, "M/d/yyyy")
                        End If

                        strFilter = "(DatumOd<=#" & strDateDo & "# And " & "DatumDo>=#" & strDateOd & "#)"

                        If boolZruseno = False Then
                            strFilter = strFilter & " AND Zruseno=False"
                        Else
                            'strFilter = strFilter & " AND Zruseno=True"
                        End If


                        ' Ubytování / restaurace
                        If boolUbyt AndAlso boolRest Then
                            If boolBudova1 = True OrElse boolBudova2 = True Then
                                strFilter &= " AND ((Ubytovani=True AND VyberBudovy=True) OR AkceRestaurace=True)"
                            Else
                                strFilter &= " AND ((Ubytovani=True AND VyberBudovy=True))"
                            End If

                        ElseIf boolUbyt Then
                                strFilter &= " AND Ubytovani=True AND VyberBudovy=True"

                            ElseIf boolRest Then
                                If boolBudova1 = True OrElse boolBudova2 = True Then
                                    strFilter &= " AND AkceRestaurace=True"
                                Else
                                    strFilter &= " AND 1=0"
                                End If

                            Else
                                strFilter &= " AND ID=-1"
                        End If

                        ' Filtr budov
                        'If Not (boolBudova1 AndAlso boolBudova2 AndAlso boolBudova3) Then
                        '    strFilter &= " AND VyberBudovy=True"
                        'End If

                        Me.QryObjednavkaBindingSource.Filter = strFilter
                        Me.QryObjednavkaBindingNavigator.BindingSource.Filter = strFilter

                        ' Text nadpisu vytvořenv ve frm FiltrDatumVyberObjednavek
                        Me.Text = strTextNadpisu

                        'Skok na stejné ID Objednávky jako před  filtrem 
                        Call SubSkokNaStejneIDObjednavky()

                    Catch ex As Exception
                        'Cursor = Cursors.Default

                        Dim strMessageError As String = “Není vybrán žádný záznam.“ & vbCrLf & ex.Message
                        Dim strCaption1 As String = "Systémová zpráva"
                        MessageBox.Show(strMessageError, strCaption1, MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try

                Case "JednohoZakaznika"   ' objednávky jednoho zákazníka

                    My.Forms.PrehledObjednavek.Text = "Objednávky jednoho zákazníka (" & strJmenoZakaznika & ")"

                    '' Nastavení filtru podle Ubytovací knihy
                    'strFilter = fncNastavitFilter()

                    ' Když není záznam v Ubytovací knize tak nastavení filtru podle Zákazníka v Objednávkách
                    'If strFilter = "" Then
                    strFilter = "ID_Zakaznik=" & strID_Zakaznik
                    'End If

                    ' Filter záznamů
                    Me.QryObjednavkaBindingSource.Filter = strFilter
                    Me.QryObjednavkaBindingNavigator.BindingSource.Filter = strFilter

                    ' Skok na stejné ID Objednávky jako před  filtrem 
                    'Call SubSkokNaStejneIDObjednavky()

                Case "NovyZakaznik"     ' při zakládání nové objednávky
                    strDate = Format(Today, "M/d/yyyy")
                    strFilter = "Zruseno=False" & " And " & "DatumDo>=#" & strDate & "#"

                    Me.Text = "Přehled aktuálních objednávek"

                    Me.QryObjednavkaBindingSource.Filter = strFilter
                    Me.QryObjednavkaBindingNavigator.BindingSource.Filter = strFilter

                    ' Skok na stejné ID Objednávky jako před  filtrem 
                    Call SubSkokNaStejneIDObjednavky()

                Case Else

                    strFilterObjednavek = "Aktualni"
                    Call SubFilterObjednavek()

                    ' Skok na stejné ID Objednávky jako před  filtrem 
                    Call SubSkokNaStejneIDObjednavky()

            End Select

            '' Zobrazení návratového kódu
            'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub SubCenaZaDum()

        Try

            If strCenaZaDumBarva = "ANO" Then

                Dim cn As New ADODB.Connection
                Dim rsPlaSou As New ADODB.Recordset

                cn.Open(con)
                rsPlaSou.Open("tblPlatbyZaUbytovaniSouhrn", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

                strFilter = ""

                Dim strPocetRadku As Integer = Me.QryObjednavkaDataGridView.Rows.Count

                If strPocetRadku > 0 Then

                    For i As Integer = 0 To strPocetRadku - 1

                        If Me.QryObjednavkaDataGridView(7, i).Value = True And Year(Me.QryObjednavkaDataGridView(2, i).Value) >= Year(Now) Then
                            strFilter = "ID_Obj=" & Me.QryObjednavkaDataGridView(0, i).Value
                            rsPlaSou.Filter = strFilter

                            If Not rsPlaSou.BOF And Not rsPlaSou.EOF Then
                                If rsPlaSou.Fields("CenaZaDum").Value = True Then
                                    Me.QryObjednavkaDataGridView(1, i).Style.BackColor = Color.LightGreen
                                End If
                            End If

                        End If

                    Next i

                    'Me.QryObjednavkaDataGridView.CurrentCell = Me.QryObjednavkaDataGridView(0, strRadekPrehled)

                    rsPlaSou.Close()
                    cn.Close()

                   

                Else
                    Me.Label1.Visible = False
                    Me.Label2.Visible = False
                    rsPlaSou.Close()
                    cn.Close()

                   

                    Exit Sub

                End If

                Me.Label1.Visible = True
                Me.Label2.Visible = True
            Else
                Me.Label1.Visible = False
                Me.Label2.Visible = False

            End If

            Call SubSkokNaStejneIDObjednavky()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub QryObjednavkaDataGridView_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles QryObjednavkaDataGridView.CellMouseClick

        Try
            strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
            strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value
            strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value

            Call SubButtonEnabled()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub subPristupPodleUbytovani()

        Try

            ' Přístup k tlačítkům podle Ubytování
            Dim strUbytovani As Boolean

            strRadekPrehled = Me.QryObjednavkaDataGridView.CurrentRow.Index
            strID_Objednavka = Me.QryObjednavkaDataGridView(0, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value
            strID_Zakaznik = Me.QryObjednavkaDataGridView(21, Me.QryObjednavkaDataGridView.CurrentCell.RowIndex).Value

            If strRadekPrehled > -1 Then
                strUbytovani = Me.QryObjednavkaDataGridView(7, strRadekPrehled).Value
            End If

            ' Podle nastavení Ubytování 
            If strUbytovani = True Then
                Me.ButtonZakaznik.Enabled = True
                Me.ButtonObjednavky.Enabled = True
                Me.ButtonObsazeniPokoju.Enabled = True
                Me.ButtonPlatby.Enabled = True
                Me.ButtonFiltrDatum.Enabled = True
                Me.ButtonNezaplacene.Enabled = True
                Me.ButtonGraf.Enabled = True
                Me.ButtonUbytovaciKniha.Enabled = True
                Me.ButtonKontrolaObsazeniPokoju.Enabled = True
                Me.ButtonPrint.Enabled = True
            Else
                Me.ButtonZakaznik.Enabled = True
                Me.ButtonObjednavky.Enabled = True
                Me.ButtonObsazeniPokoju.Enabled = False
                Me.ButtonPlatby.Enabled = False
                Me.ButtonFiltrDatum.Enabled = True
                Me.ButtonNezaplacene.Enabled = True
                Me.ButtonGraf.Enabled = True
                Me.ButtonUbytovaciKniha.Enabled = False
                Me.ButtonKontrolaObsazeniPokoju.Enabled = True
                Me.ButtonPrint.Enabled = True
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Function fncNastavitFilter()
        Try

            Cursor = Cursors.WaitCursor

            Dim cn As New ADODB.Connection
            Dim rsUbyt As New ADODB.Recordset
            Dim strNastavitFilter As String = ""
            Dim strFilterUK As String = ""

            cn.Open(con)
            rsUbyt.Open("tblUbytovaciKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            strFilterUK = "ID_Zakaznik=" & strID_Zakaznik
            rsUbyt.Filter = strFilterUK

            Dim strPocetZaznamuUK As Integer = rsUbyt.RecordCount

            If strPocetZaznamuUK = 0 Or strPocetZaznamuUK = -1 Then

                'MsgBox("Nebyl nalezen žádný záznam v Ubytovací knize")
                strNastavitFilter = ""

            Else

                strNastavitFilter = "ID"
                Do While Not rsUbyt.BOF And Not rsUbyt.EOF

                    If strNastavitFilter = "ID" Then
                        strNastavitFilter = "ID=" & rsUbyt.Fields("ID_Objednavka").Value
                    Else
                        strNastavitFilter = strNastavitFilter & " Or " & "ID=" & rsUbyt.Fields("ID_Objednavka").Value
                    End If

                    rsUbyt.MoveNext()
                Loop

                If strPocetZaznamuUK > 0 Then
                    strNastavitFilter = "(" & strNastavitFilter & ")" & " AND " & "Zruseno=False"
                Else
                    strNastavitFilter = ""
                End If

            End If

            rsUbyt.Close()
            cn.Close()
           

            Return strNastavitFilter

            Cursor = Cursors.Default

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Function

    Private Sub PrehledObjednavek_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default

    End Sub

    Private Sub PrehledObjednavek_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        ' Zobrazení okna žádosti o Potvrzení rezervace objednávky
        If strZobrazeniKontrolaPozadavkuZavazne = "ANO" And strZobrazeniOkna = 1 And strPocetZaznamuPotvrzeniRezervace > 0 Then
            My.Forms.KontrolaPotvrzeniObjednavky.ShowDialog()
        End If

        ' Okno Potvrzení objednávky již příště neotvírat
        strZobrazeniOkna = 0


        'MsgBox("Šířka displeje = " & Me.Width & vbCrLf & "Šířka DGV = " & QryObjednavkaDataGridView.Width & vbCrLf & "Váha sloupce = " & QryObjednavkaDataGridView.Columns(19).FillWeight)

    End Sub

    Private Sub NastavVyskuRadku()

        QryObjednavkaDataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None

        For Each row As DataGridViewRow In QryObjednavkaDataGridView.Rows
            row.Height = 40
        Next

    End Sub


End Class