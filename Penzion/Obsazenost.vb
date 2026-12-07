Imports System.ComponentModel

Public Class Obsazenost

    Private strMouseMove As Boolean
    Private TempObsazenostDataTable As New DataPenzionDataSet.tblObsazenostDataTable
    Private strCloseToPrehled As Boolean = True
    Private strOpakovaniZpravy As String = 0
    Private UKBudova1 As Boolean = False
    Private UKBudova2 As Boolean = False
    Private UKBudova3 As Boolean = False

    Private Sub TblObsazenostBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblObsazenostBindingNavigatorSaveItem.Click

        'Uložení dat
        Call SaveObsazenost()

    End Sub

    Private Sub Obsazenost_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            If strVysledekKontrolyUbytovani > 1 And strNovaObsazenost = True Then

                MsgBox("Počet obsazených lůžek nesouhlasí s objednávkou (viz F10)." & vbCrLf & "Opravte obsazení lůžek.", MsgBoxStyle.Critical, "Chyba v obsazení pokojů")

                e.Cancel = True
            End If

            'Cursor = Cursors.WaitCursor

            Call subBudovaProUK()

            'Uložení dat
            Call SaveObsazenost()
            Call subCopyToDiskGoogle()
            Call subCopyFromDiskGoogle()

            If strCloseToPrehled = True Then

                ' Přechod do jiného okna
                If strRezimOpravyChybKontrolyDat = False Then

                    If strNovaPlatba = True Then
                        ' Přechod do Plateb
                        My.Forms.Platby.Show()
                        strNovaPlatba = False
                        strNovaObsazenost = False
                    Else
                        strNovaObjednavka = False
                        strNovaObsazenost = False
                        strNovaPlatba = False

                        ' Přechod do Přehledu objednávek
                        My.Forms.PrehledObjednavek.Show()
                    End If

                Else

                    ' Přechod do režimu Kontrola dat
                    My.Forms.KontrolaDatCelkova.Show()

                End If

            End If



        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Obsazenost_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        Try

            ' Vynucený Konec programu
            If Control.ModifierKeys = 131072 And e.KeyCode = Keys.Delete Then
                Call SubExit()
            End If

            ' ESC
            If e.KeyCode = Keys.Escape Then
                Me.Close()

            End If

            ' Nápověda
            If e.KeyCode = Keys.F1 Then
                My.Forms.HelpObsazeniPokoju.ShowDialog()

            End If

            ' F2 - Zákazník
            If e.KeyCode = Keys.F2 Then

                If strNovaObsazenost = True Then
                    If strVysledekKontrolyUbytovani > 1 And strNovaObjednavka = True Then

                        MsgBox("Počet obsazených lůžek nesouhlasí s objednávkou (viz F10)." & vbCrLf & "Opravte obsazení lůžek.", MsgBoxStyle.Critical, "Chyba v obsazení pokojů")

                        Exit Sub
                    End If
                End If

                Cursor = Cursors.WaitCursor
                My.Forms.Zakaznik.Show()
                strCloseToPrehled = False
                Me.Close()
            End If

            ' F3 - Objednávka
            If e.KeyCode = Keys.F3 Then

                If strNovaObsazenost = True Then

                    If strVysledekKontrolyUbytovani > 1 And strNovaObjednavka = True Then

                        MsgBox("Počet obsazených lůžek nesouhlasí s objednávkou (viz F10)." & vbCrLf & "Opravte obsazení lůžek.", MsgBoxStyle.Critical, "Chyba v obsazení pokojů")

                        Exit Sub
                    End If
                End If

                Cursor = Cursors.WaitCursor
                My.Forms.Objednavka.Show()
                strCloseToPrehled = False
                Me.Close()
            End If

            ' F5 - Platby
            If e.KeyCode = Keys.F5 Then

                If strNovaObsazenost = True Then
                    If strVysledekKontrolyUbytovani > 1 And strNovaObjednavka = True Then

                        MsgBox("Počet obsazených lůžek nesouhlasí s objednávkou (viz F10)." & vbCrLf & "Opravte obsazení lůžek.", MsgBoxStyle.Critical, "Chyba v obsazení pokojů")

                        Exit Sub
                    End If
                End If

                Cursor = Cursors.WaitCursor
                strRadekObsazenost = Me.TblObsazenostDataGridView.CurrentCell.RowIndex

                My.Forms.Platby.Show()
                strCloseToPrehled = False
                Me.Close()

            End If

            ' F9 - Odblokování když ZAPLACENO
            If admObjednavka = 1 Then
                If e.KeyCode = Keys.F9 And strZaplaceno = True Then
                    strZaplaceno = False
                    Me.Text = "Obsazenost"
                    Me.LabelZaplaceno.Visible = False
                    Call ObsazenostRights()
                End If
            End If

            ' Výsledek kontroly počtu ubytovaných hostů
            If e.KeyCode = Keys.F10 Then
                Call subKontrolaPoctuUbytovanych("0")

                If strVysledekKontrolyUbytovani = 1 Then
                    MsgBox("Ubytování je v pořádku.", MsgBoxStyle.Information, "Kontrola počtu ubytovaných")
                Else
                    MsgBox(strStringChybaUbytovani, MsgBoxStyle.Critical, "Kontrola počtu ubytovaných")
                End If
            End If

            If e.KeyCode = Keys.Tab Then
                strRadekObsazenost = Me.TblObsazenostDataGridView.CurrentCell.RowIndex
                strSloupec = Me.TblObsazenostDataGridView.CurrentCell.ColumnIndex
                If strSloupec = 0 Then
                    Me.TblObsazenostDataGridView.CurrentCell = Me.TblObsazenostDataGridView(1, strRadekObsazenost)
                End If
            End If

            If e.Modifiers = Keys.Shift And e.KeyCode = Keys.Tab Then
                strRadekObsazenost = Me.TblObsazenostDataGridView.CurrentCell.RowIndex
                strSloupec = Me.TblObsazenostDataGridView.CurrentCell.ColumnIndex
                If strSloupec = 2 Then
                    Me.TblObsazenostDataGridView.CurrentCell = Me.TblObsazenostDataGridView(1, strRadekObsazenost)
                End If
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Obsazenost_KeyUp(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyUp

        Try

            '' POSUN NA VEDLEJŠÍ BUŇKU PO STISKU ENTER
            'If e.KeyCode = Keys.Enter Then
            '    Dim řádek As Integer = Me.TblObsazenostDataGridView.CurrentRow.Index
            '    Dim sloupec As Integer = Me.TblObsazenostDataGridView.CurrentCell.ColumnIndex

            '    ' Startovací sloupec vždy 2
            '    If sloupec = 0 Or sloupec = 1 Then
            '        sloupec = 2
            '    End If

            '    ' Konec řádku, posun na další řádek
            '    If sloupec >= Me.TblObsazenostDataGridView.ColumnCount - 5 Then
            '        řádek += 1
            '        'sloupec = -1
            '        sloupec = 3
            '    End If

            '    If řádek = 0 Then
            '        Me.TblObsazenostDataGridView.CurrentCell = Me.TblObsazenostDataGridView.Rows(řádek).Cells(sloupec + 1)
            '    End If

            '    If řádek > 0 Then
            '        Me.TblObsazenostDataGridView.CurrentCell = Me.TblObsazenostDataGridView.Rows(řádek - 1).Cells(sloupec + 1)
            '    End If
            'End If

            ''If e.KeyValue >= 48 And e.KeyValue <= 57 Then
            ''    'Call SaveObsazenost()
            ''    Me.TblObsazenostDataGridView.EndEdit()
            ''End If

            ' Přepočet kontroly Obsazenost po stisknutí čísla
            If e.KeyCode >= Keys.KeyCode.NumPad0 OrElse e.KeyCode <= Keys.KeyCode.NumPad9 Then
                If Me.TblObsazenostDataGridView.CurrentCell.ColumnIndex >= 4 And Me.TblObsazenostDataGridView.CurrentCell.ColumnIndex <= 8 Then
                    Me.Validate()
                End If
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Obsazenost_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            If strPismo > 0 Then
                ZmenLabel(Me, strPismo)
                MakeExcludedControlsExplicit(Me)
                Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
                ApplyFontToForm(Me, appFont)
            End If

            ' Výška DGV na stránce
            Me.TblObsazenostDataGridView.Height = Me.Height - 160
            Me.ListViewObsazenostPokoje.Height = Me.Height - 280

            'Call subCopyFromDiskGoogle()

            'TODO: This line of code loads data into the 'DataPenzionDataSet.regPokoje' table. You can move, or remove it, as needed.
            Me.RegPokojeTableAdapter.Fill(Me.DataPenzionDataSet.regPokoje)
            'TODO: This line of code loads data into the 'DataPenzionDataSet.tblObsazenost' table. You can move, or remove it, as needed.
            Me.TblObsazenostTableAdapter.FillBy(Me.DataPenzionDataSet.tblObsazenost)

            strCloseToPrehled = True

            ' Výběr záznamu z tblObsazenost
            Dim source1 As New BindingSource
            Dim strFilter As String
            source1.DataSource = Me.TblObsazenostBindingSource
            strFilter = "ID_Objednavka=" & strID_Objednavka
            source1.Filter = strFilter

            Me.TblObsazenostDataGridView.DataSource = source1
            Me.TblObsazenostBindingNavigator.BindingSource = source1

            strOld = 0
            strNew = 0

            Me.TextBoxZakaznik.Text = strZakaznik
            Me.TextBoxID_Obj.Text = strID_Objednavka

            Dim cn As New ADODB.Connection
            Dim rsPla As New ADODB.Recordset
            Dim rsObs As New ADODB.Recordset

            cn.Open(con)
            rsPla.Open("tblPlatbyZaUbytovaniSouhrn", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "ID_Obj=" & strID_Objednavka
            rsPla.Filter = strFilter
            strFilter = "ID_Objednavka=" & strID_Objednavka
            rsObs.Filter = strFilter

            ' Nový záznam v OBSAZENOST
            If rsObs.RecordCount = 0 Then
                strNovaObsazenost = True
            Else
                strNovaObsazenost = False
            End If

            ' Posouzení zda ZAPLACENO
            If Not rsPla.BOF And Not rsPla.EOF Then
                strZaplaceno = rsPla.Fields("Zaplaceno").Value
            Else
                strZaplaceno = False
            End If

            If Not rsPla.BOF And Not rsPla.EOF Then
                If strZaplaceno = True Then
                    ' vycentrování umístění položky
                    Dim strFormSirka As Integer = Me.Width
                    Dim strPolozkaSirka As Integer = Me.LabelZaplaceno.Size.Width
                    Dim strX As Integer = strFormSirka / 2 - strPolozkaSirka / 2
                    Dim strY As Integer = Me.LabelZaplaceno.Location.Y
                    Me.LabelZaplaceno.Location = New Point(strX, strY)

                    Me.LabelZaplaceno.Visible = True
                Else
                    Me.LabelZaplaceno.Visible = False
                End If
            Else
                Me.LabelZaplaceno.Visible = False
            End If

            '' Úprava nadpisu okna podle položky ZAPLACENO 
            'If strZaplaceno = True Then
            '    Me.Text = Me.Text & " (záznam uzamčen)"
            'Else
            '    'Me.Text = "Obsazení pokojů"
            'End If

            ' Přístup k tlačítkům podle položky ZAPLACENO 
            If strZaplaceno = True Then
                Me.ButtonBudova1.Enabled = False
                Me.ButtonBudova2.Enabled = False
                Me.ButtonBudova3.Enabled = False
                Me.ButtonVymazatVse.Enabled = False
            Else
                Me.ButtonBudova1.Enabled = True
                Me.ButtonBudova2.Enabled = True
                Me.ButtonBudova3.Enabled = True
                Me.ButtonVymazatVse.Enabled = True
            End If

            ' Porovnání počtu ubytovaných na pokojích (obsazenost) s celkovým požadavkem na ubytování v tblObjednavka 
            If strNovaObsazenost = True Then
                strVysledekKontrolyUbytovani = 7
                Call subVysledekKontroly()
            Else
                Call subKontrolaPoctuUbytovanych(strMessageObsazeniPokoju)
                Call subVysledekKontroly()
            End If

            ' Kontrola souběžně obsazených pokojů pro okno ListView
            Call subObsazenePokoje()

            rsPla.Close()
            rsObs.Close()
            cn.Close()


            ' Nastavení strID pro logování
            strObj = strID_Objednavka
            strZak = strID_Zakaznik

            ' Přístupová práva
            Call ObsazenostRights()
            'Me.ClientSize = New Size(Me.Width + 15, Me.Height)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Obsazenost_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        Try

            'If strCloseToPrehled = True Then

            '    ' Přechod do jiného okna
            '    If strRezimOpravyChybKontrolyDat = False Then

            '        If strNovaPlatba = True Then
            '            ' Přechod do Plateb
            '            My.Forms.Platby.Show()
            '            strNovaPlatba = False
            '            strNovaObsazenost = False
            '        Else
            '            strNovaObjednavka = False
            '            strNovaObsazenost = False
            '            strNovaPlatba = False

            '            ' Přechod do Přehledu objednávek
            '            My.Forms.PrehledObjednavek.Show()
            '        End If

            '    Else

            '        ' Přechod do režimu Kontrola dat
            '        My.Forms.KontrolaDatCelkova.Show()

            '    End If

            'End If

            Cursor = Cursors.WaitCursor

            '' Zobrazení návratového kódu
            'Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TblObsazenostDataGridView_CellBeginEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs) Handles TblObsazenostDataGridView.CellBeginEdit

        Try
            strRadekObsazenost = e.RowIndex
            strSloupec = e.ColumnIndex

            ' Načtení původní hodnoty v aktuální buňce
            If IsDBNull(Me.TblObsazenostDataGridView(strSloupec, strRadekObsazenost).Value) Or IsNothing(Me.TblObsazenostDataGridView(strSloupec, strRadekObsazenost).Value) Then
                strOld = 0
            Else
                strOld = Me.TblObsazenostDataGridView(strSloupec, strRadekObsazenost).Value
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TblObsazenostDataGridView_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles TblObsazenostDataGridView.CellEndEdit

        Try
            strRadekObsazenost = e.RowIndex
            strSloupec = e.ColumnIndex

            Select Case strSloupec
                Case 0      ' Změna ve sloupci Číslo pokoje  
                    If IsDBNull(Me.TblObsazenostDataGridView(strSloupec, strRadekObsazenost).Value) Or IsNothing(Me.TblObsazenostDataGridView(strSloupec, strRadekObsazenost).Value) Then
                        strNew = 0
                        strPokoj = 0
                    Else
                        strNew = Me.TblObsazenostDataGridView(strSloupec, strRadekObsazenost).Value
                        strPokoj = Me.TblObsazenostDataGridView(strSloupec, strRadekObsazenost).Value
                    End If

                    Call SubVypocetPolozek(True, strRadekObsazenost, strSloupec)

                    ' Message o výsledku Kontroly počtu ubytovaných
                    Call subKontrolaPoctuUbytovanych(strMessageObsazeniPokoju)
                    Call subVysledekKontroly()

                    Me.TblObsazenostDataGridView.CurrentCell = Me.TblObsazenostDataGridView(4, strRadekObsazenost)
                    strMouseMove = False

                Case 4 To 8     ' Změna ve sloupcích Počet přistýlek, Počet nocí, Dospělí, Děti..., Pes
                    If IsDBNull(Me.TblObsazenostDataGridView(strSloupec, strRadekObsazenost).Value) Or IsNothing(Me.TblObsazenostDataGridView(strSloupec, strRadekObsazenost).Value) Then
                        Me.TblObsazenostDataGridView(strSloupec, strRadekObsazenost).Value = 0
                        strNew = 0
                        strPokoj = 0
                    Else
                        strNew = Me.TblObsazenostDataGridView(strSloupec, strRadekObsazenost).Value
                        strPokoj = Me.TblObsazenostDataGridView(0, strRadekObsazenost).Value
                    End If

                    If strOld <> strNew Then
                        Call SubVypocetPolozek(True, e.RowIndex, e.ColumnIndex)
                    End If

                    ' Message o výsledku Kontroly počtu ubytovaných
                    Call subKontrolaPoctuUbytovanych(strMessageObsazeniPokoju)
                    Call subVysledekKontroly()

                    strMouseMove = True
            End Select

            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' Kontrola zda počet ubytovaných nepřekračuje kapacitu lůžek 
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            Dim strPocetUbytovanych As Integer = 0

            If IsDBNull(Me.TblObsazenostDataGridView(1, e.RowIndex).Value) Then Me.TblObsazenostDataGridView(1, e.RowIndex).Value = 0
            If IsDBNull(Me.TblObsazenostDataGridView(2, e.RowIndex).Value) Then Me.TblObsazenostDataGridView(2, e.RowIndex).Value = 0

            Dim strKapacitaLuzek As Integer = Me.TblObsazenostDataGridView(1, e.RowIndex).Value + Me.TblObsazenostDataGridView(2, e.RowIndex).Value

            If e.ColumnIndex >= 4 And e.ColumnIndex <= 6 Then

                strPocetUbytovanych = Me.TblObsazenostDataGridView(4, e.RowIndex).Value + Me.TblObsazenostDataGridView(5, e.RowIndex).Value + Me.TblObsazenostDataGridView(6, e.RowIndex).Value

                If strPocetUbytovanych > strKapacitaLuzek Then
                    MsgBox("Počet ubytovaných nesmí být větší než počet lůžek.", MsgBoxStyle.Critical, "Systémová zpráva")
                End If

                If strPocetUbytovanych < strKapacitaLuzek And Me.TblObsazenostDataGridView(2, e.RowIndex).Value > 0 Then
                    MsgBox("Je nastavena přistýlka a přitom počet ubytovaných je menší než počet lůžek.", MsgBoxStyle.Critical, "Systémová zpráva")
                End If


            End If

            'Call SaveObsazenost()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub BindingNavigatorDeleteItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BindingNavigatorDeleteItem.Click

        Try
            strRadekObsazenost = Me.TblObsazenostDataGridView.CurrentCell.RowIndex

            Dim strPrijmeni As String
            Dim strOldPokoj As Integer

            Dim cn As New ADODB.Connection
            Dim rsPok As New ADODB.Recordset
            Dim rsZak As New ADODB.Recordset
            Dim rsObs As New ADODB.Recordset
            Dim strFilter As String

            cn.Open(con)
            rsPok.Open("regPokoje", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            ' Vyhledání Čísla pokoje a Příjmení pro zápis do logů
            strFilter = "ID=" & Me.TblObsazenostDataGridView(0, strRadekObsazenost).Value
            rsPok.Filter = strFilter
            strOldPokoj = rsPok.Fields("CisloPokoje").Value

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            strJmenoLog = fncJmenoZakaznika(strZak)

            strFilter = "ID=" & strID_Zakaznik
            rsZak.Filter = strFilter
            strPrijmeni = rsZak.Fields("Prijmeni").Value

            ' Vymazání záznamu z tabulky
            Dim strID_Zaznam As Integer
            rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            strID_Zaznam = Me.TblObsazenostDataGridView(11, strRadekObsazenost).Value
            strFilter = "ID=" & strID_Zaznam
            rsObs.Filter = strFilter
            rsObs.Delete()
            Me.TblObsazenostTableAdapter.FillBy(Me.DataPenzionDataSet.tblObsazenost)

            rsPok.Close()
            rsZak.Close()
            rsObs.Close()
            cn.Close()



            Call subLog("OBSAZENOST (" & strJmenoLog & ") smazání pokoje - číslo: " & strOldPokoj, strObj, strZak)
            Call subCopyToDiskGoogle()

            ' Porovnání počtu ubytovaných na pokojích (obsazenost) s celkovým požadavkem na ubytování v tblObjednavka 
            ' Message o výsledku Kontroly počtu ubytovaných
            Call subKontrolaPoctuUbytovanych(strMessageObsazeniPokoju)
            Call subVysledekKontroly()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub BindingNavigatorAddNewItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BindingNavigatorAddNewItem.Click

        Try
            Dim strPrijmeni As String

            ' Počet řádků v DGV
            Dim strPocetRadku As Integer = 0
            strPocetRadku = Me.TblObsazenostDataGridView.RowCount

            If strPocetRadku > 0 Then
                strRadekObsazenost = Me.TblObsazenostDataGridView.CurrentCell.RowIndex

                Dim cn As New ADODB.Connection
                Dim rsZak As New ADODB.Recordset
                Dim strFilter As String

                cn.Open(con)
                rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

                'strID = Me.TblObsazenostDataGridView(11, strRadekObsazenost).Value
                strFilter = "ID=" & strID_Zakaznik
                rsZak.Filter = strFilter
                strPrijmeni = rsZak.Fields("Prijmeni").Value
                rsZak.Close()
                cn.Close()


            Else
                strPrijmeni = "Zatím neznámé příjmení"
                strRadekObsazenost = 0
            End If

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            strJmenoLog = fncJmenoZakaznika(strZak)

            Call subLog("OBSAZENOST (" & strJmenoLog & ") přidání pokoje", "", "")
            Call subCopyToDiskGoogle()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub SubVypocetPolozek(ByVal strLog As Boolean, ByVal strCisloRadku As Integer, ByVal strCisloSloupce As Integer)

        Try
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' Výpočet položek v tabulce tblObsazenost
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            Dim strPocetLuzek As Integer = 0
            'Dim strPocetPristylek As Integer = 0
            Dim strBudova As Integer
            Dim strPocetNoci As Integer = 0
            Dim strDospeli As Integer = 0
            Dim strPrijmeni As String
            Dim strOldPokoj As Integer = 0
            Dim strNewPokoj As Integer = 0
            Dim strPocetUbytovanych As Integer = 0

            ' Vyhledání dat v recordsetu
            Dim cn As New ADODB.Connection
            Dim rsPok As New ADODB.Recordset
            Dim rsBud As New ADODB.Recordset
            Dim rsObj As New ADODB.Recordset
            Dim rsZak As New ADODB.Recordset

            Dim strFilter As String

            cn.Open(con)
            rsPok.Open("regPokoje", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsBud.Open("regBudovy", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            If strPokoj > 0 And strCisloSloupce = 0 Then

                ' Položky Počet lůžek a Dospělí
                strFilter = "ID=" & Me.TblObsazenostDataGridView(0, strCisloRadku).Value
                rsPok.Filter = strFilter

                If Not rsPok.EOF Then
                    strPocetLuzek = rsPok.Fields("PocetLuzek").Value
                    'strPocetPristylek = rsPok.Fields("PocetPristylek").Value
                    strDospeli = strPocetLuzek

                    ' Položka Budova
                    strFilter = "ID=" & rsPok.Fields("ID_Budova").Value
                    rsBud.Filter = strFilter
                    strBudova = rsBud.Fields("CisloBudovy").Value

                    ' Položka Počet nocí
                    strFilter = "ID=" & strID_Objednavka
                    rsObj.Filter = strFilter
                    strPocetNoci = rsObj.Fields("PocetNoci").Value


                    ' Nulování položek Dospělí, Děti, Pes, Přistýlka

                    If IsDBNull(Me.TblObsazenostDataGridView(2, strCisloRadku).Value) Then
                        Me.TblObsazenostDataGridView(2, strCisloRadku).Value = 0                     ' Přistýlka
                    End If

                    If IsDBNull(Me.TblObsazenostDataGridView(3, strCisloRadku).Value) Then
                        Me.TblObsazenostDataGridView(3, strCisloRadku).Value = 0        ' Počet nocí
                    End If

                    If IsDBNull(Me.TblObsazenostDataGridView(4, strCisloRadku).Value) Then
                        Me.TblObsazenostDataGridView(4, strCisloRadku).Value = 0                    ' Dospělí
                    End If

                    If IsDBNull(Me.TblObsazenostDataGridView(5, strCisloRadku).Value) Then
                        Me.TblObsazenostDataGridView(5, strCisloRadku).Value = 0                     ' Deti 6-15
                    End If

                    If IsDBNull(Me.TblObsazenostDataGridView(6, strCisloRadku).Value) Then
                        Me.TblObsazenostDataGridView(6, strCisloRadku).Value = 0                     ' Deti 2-6
                    End If

                    If IsDBNull(Me.TblObsazenostDataGridView(7, strCisloRadku).Value) Then
                        Me.TblObsazenostDataGridView(7, strCisloRadku).Value = 0                     ' Deti 0-2
                    End If

                    If IsDBNull(Me.TblObsazenostDataGridView(8, strCisloRadku).Value) Then
                        Me.TblObsazenostDataGridView(8, strCisloRadku).Value = 0                     ' Pes
                    End If


                    ' První naplnění řádku v DGV

                    strPocetUbytovanych = Me.TblObsazenostDataGridView(4, strCisloRadku).Value + Me.TblObsazenostDataGridView(5, strCisloRadku).Value + Me.TblObsazenostDataGridView(6, strCisloRadku).Value + Me.TblObsazenostDataGridView(7, strCisloRadku).Value

                    Me.TblObsazenostDataGridView(11, strCisloRadku).Value = strID_Objednavka     ' ID objednávky
                    Me.TblObsazenostDataGridView(13, strCisloRadku).Value = rsPok.Fields("ID_Budova").Value ' ID budovy
                    Me.TblObsazenostDataGridView(1, strCisloRadku).Value = strPocetLuzek         ' Počet lůžek
                    'Me.TblObsazenostDataGridView(2, strCisloRadku).Value = strPocetPristylek     ' Počet přistýlek
                    Me.TblObsazenostDataGridView(14, strCisloRadku).Value = strBudova            ' Budova

                    If Me.TblObsazenostDataGridView(3, strCisloRadku).Value = 0 Then
                        Me.TblObsazenostDataGridView(3, strCisloRadku).Value = strPocetNoci      ' Počet nocí
                    End If

                    ' Předvyplní počet dospělých podle počtu lůžek
                    If strPocetUbytovanych = 0 Then
                        Me.TblObsazenostDataGridView(4, strCisloRadku).Value = strDospeli        ' Dospělí
                    End If

                End If

            End If


            ' Záznam do logů (strLog je True nebo False a určuje, zda se provede záznam do logů)
            If strLog Then
                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)

                strFilter = "ID=" & strID_Zakaznik
                rsZak.Filter = strFilter
                strPrijmeni = rsZak.Fields("Prijmeni").Value & " " & rsZak.Fields("Jmeno").Value

                Select Case strSloupec
                    Case 0      ' Zápis změny pokoje
                        If strOld > 0 Then
                            strFilter = "ID=" & strOld
                            rsPok.Filter = strFilter
                            strOldPokoj = rsPok.Fields("CisloPokoje").Value
                        Else
                            strOldPokoj = 0
                        End If

                        If strNew > 0 Then
                            strFilter = "ID=" & strNew
                            rsPok.Filter = strFilter
                            strNewPokoj = rsPok.Fields("CisloPokoje").Value
                        End If

                        If strOldPokoj = 0 Then
                            Call subLog("OBSAZENOST (" & strJmenoLog & ") nový pokoj - číslo: " & strNewPokoj, strObj, strZak)
                            Call subCopyToDiskGoogle()
                        Else
                            If strOldPokoj <> strNewPokoj Then
                                Call subLog("OBSAZENOST (" & strJmenoLog & ") změna čísla pokoje - z: " & strOldPokoj & "   na: " & strNewPokoj, strObj, strZak)
                                Call subCopyToDiskGoogle()
                            End If
                        End If

                    Case 2      ' Zápis změny ostatních položek
                        strFilter = "ID=" & Me.TblObsazenostDataGridView(0, strCisloRadku).Value
                        rsPok.Filter = strFilter
                        strOldPokoj = rsPok.Fields("CisloPokoje").Value
                        Call subLog("OBSAZENOST (" & strJmenoLog & ", čís. pokoje " & strOldPokoj & ") změna Počet přistýlek - z: " & strOld & "   na: " & strNew, strObj, strZak)
                        Call subCopyToDiskGoogle()
                    Case 3
                        strFilter = "ID=" & Me.TblObsazenostDataGridView(0, strCisloRadku).Value
                        rsPok.Filter = strFilter
                        strOldPokoj = rsPok.Fields("CisloPokoje").Value
                        Call subLog("OBSAZENOST (" & strJmenoLog & ", čís. pokoje " & strOldPokoj & ") změna Počet nocí - z: " & strOld & "   na: " & strNew, strObj, strZak)
                        Call subCopyToDiskGoogle()
                    Case 4
                        strFilter = "ID=" & Me.TblObsazenostDataGridView(0, strCisloRadku).Value
                        rsPok.Filter = strFilter
                        strOldPokoj = rsPok.Fields("CisloPokoje").Value
                        Call subLog("OBSAZENOST (" & strJmenoLog & ", čís. pokoje " & strOldPokoj & ") změna Dospělí - z: " & strOld & "   na: " & strNew, strObj, strZak)
                        Call subCopyToDiskGoogle()
                    Case 5
                        strFilter = "ID=" & Me.TblObsazenostDataGridView(0, strCisloRadku).Value
                        rsPok.Filter = strFilter
                        strOldPokoj = rsPok.Fields("CisloPokoje").Value
                        Call subLog("OBSAZENOST (" & strJmenoLog & ", čís. pokoje " & strOldPokoj & ") změna Děti 6-15 - z: " & strOld & "   na: " & strNew, strObj, strZak)
                        Call subCopyToDiskGoogle()
                    Case 6
                        strFilter = "ID=" & Me.TblObsazenostDataGridView(0, strCisloRadku).Value
                        rsPok.Filter = strFilter
                        strOldPokoj = rsPok.Fields("CisloPokoje").Value
                        Call subLog("OBSAZENOST (" & strJmenoLog & ", čís. pokoje " & strOldPokoj & ") změna Děti 2-6 - z: " & strOld & "   na: " & strNew, strObj, strZak)
                        Call subCopyToDiskGoogle()
                    Case 7
                        strFilter = "ID=" & Me.TblObsazenostDataGridView(0, strCisloRadku).Value
                        rsPok.Filter = strFilter
                        strOldPokoj = rsPok.Fields("CisloPokoje").Value
                        Call subLog("OBSAZENOST (" & strJmenoLog & ", čís. pokoje " & strOldPokoj & ") Děti 0-2 - z: " & strOld & "   na: " & strNew, strObj, strZak)
                        Call subCopyToDiskGoogle()
                    Case 8
                        strFilter = "ID=" & Me.TblObsazenostDataGridView(0, strCisloRadku).Value
                        rsPok.Filter = strFilter
                        strOldPokoj = rsPok.Fields("CisloPokoje").Value
                        Call subLog("OBSAZENOST (" & strJmenoLog & ", čís. pokoje " & strOldPokoj & ") změna Pes - z: " & strOld & "   na: " & strNew, strObj, strZak)
                        Call subCopyToDiskGoogle()
                End Select
            End If

            rsPok.Close()
            rsBud.Close()
            rsObj.Close()
            rsZak.Close()
            cn.Close()


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click

        strCloseToPrehled = True

        Me.Close()

    End Sub

    Private Sub ButtonPlatba_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonPlatba.Click

        Try

            If strNovaObsazenost = True Then
                If strVysledekKontrolyUbytovani > 1 And strNovaObjednavka = True Then

                    MsgBox("Počet obsazených lůžek nesouhlasí s objednávkou (viz F10)." & vbCrLf & "Opravte obsazení lůžek.", MsgBoxStyle.Critical, "Chyba v obsazení pokojů")

                    Exit Sub
                End If
            End If

            strCloseToPrehled = False
            strID_Objednavka = Me.TextBoxID_Obj.Text


            Cursor = Cursors.WaitCursor
            'strRadekObsazenost = Me.TblObsazenostDataGridView.CurrentCell.RowIndex

            Call SaveObsazenost()
            My.Forms.Platby.Show()
            Me.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TblObsazenostDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles TblObsazenostDataGridView.CellContentClick

        Try

            strSloupec = e.ColumnIndex
            strRadekObsazenost = e.RowIndex

            Dim strPocetRadku As Integer = TblObsazenostDataGridView.RowCount


            Select Case strSloupec

                Case 0
                    If e.RowIndex > -1 Then
                        Me.TblObsazenostDataGridView.CurrentCell = Me.TblObsazenostDataGridView(4, e.RowIndex)
                        strMouseMove = False
                        Me.TblObsazenostDataGridView.EndEdit()
                    End If

                Case 10     ' DELETE - SMAZÁNÍ POKOJE

                    ' ''''''''''''''''''''''''''''''
                    ' Vymazání řádku z DGV
                    ' ''''''''''''''''''''''''''''''

                    If e.RowIndex = strPocetRadku - 1 Then
                        Exit Sub
                    End If

                    Dim strPrijmeni As String = ""
                    Dim strOldPokoj As Integer

                    Dim cn As New ADODB.Connection
                    Dim rsPok As New ADODB.Recordset
                    Dim rsZak As New ADODB.Recordset
                    Dim strFilter As String

                    cn.Open(con)
                    rsPok.Open("regPokoje", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
                    rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

                    ' Vyhledání Čísla pokoje a Příjmení pro zápis do logů
                    If Not IsDBNull(Me.TblObsazenostDataGridView(0, strRadekObsazenost).Value) Then
                        strFilter = "ID=" & Me.TblObsazenostDataGridView(0, strRadekObsazenost).Value
                        rsPok.Filter = strFilter
                        strOldPokoj = rsPok.Fields("CisloPokoje").Value

                        ' Načtení proměnných a jména pro logy
                        strObj = strID_Objednavka
                        strZak = strID_Zakaznik
                        strJmenoLog = fncJmenoZakaznika(strZak)

                        strFilter = "ID=" & strID_Zakaznik
                        rsZak.Filter = strFilter
                        strPrijmeni = rsZak.Fields("Prijmeni").Value
                    End If

                    rsPok.Close()
                    rsZak.Close()
                    cn.Close()


                    Me.TblObsazenostDataGridView.Rows.RemoveAt(strRadekObsazenost)

                    Call subLog("OBSAZENOST (" & strJmenoLog & ") smazání pokoje - číslo: " & strOldPokoj, strObj, strZak)
                    Call subCopyToDiskGoogle()

                    ' Porovnání počtu ubytovaných na pokojích (obsazenost) s celkovým požadavkem na ubytování v tblObjednavka 
                    ' Message o výsledku Kontroly počtu ubytovaných
                    Call subKontrolaPoctuUbytovanych(strMessageObsazeniPokoju)
                    Call subVysledekKontroly()

            End Select

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TblObsazenostDataGridView_CellParsing(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellParsingEventArgs) Handles TblObsazenostDataGridView.CellParsing

        Try
            ' Podle Čísla pokoje vyhledá ID_Pokoje
            If strNew = 0 And strSloupec = 0 Then
                Dim cn As New ADODB.Connection
                Dim rsPok As New ADODB.Recordset
                Dim strFilter As String

                cn.Open(con)
                rsPok.Open("regPokoje", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

                If e.ColumnIndex = 0 Then
                    strFilter = "CisloPokoje=" & e.Value
                    rsPok.Filter = strFilter
                End If

                strNew = rsPok.Fields("ID").Value

                rsPok.Close()
                cn.Close()


            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TblObsazenostDataGridView_CellValidating(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellValidatingEventArgs) Handles TblObsazenostDataGridView.CellValidating

        Try
            ''''''''''''''''''''''''''''''''''''
            ' Kontrola zda v buňce je číslo 
            ''''''''''''''''''''''''''''''''''''
            strKontrolaRadek = -1
            If e.ColumnIndex >= 2 And e.ColumnIndex <= 8 Then
                Me.TblObsazenostDataGridView.Rows(e.RowIndex).ErrorText = ""
                Dim newInteger As Integer
                '' Don't try to validate the 'new row' until finished editing since there is not any point in validating its initial value.
                'If dataGridView1.Rows(e.RowIndex).IsNewRow Then Return
                If Not Integer.TryParse(e.FormattedValue.ToString(), newInteger) Then
                    strKontrolaRadek = e.RowIndex
                    e.Cancel = True
                    Me.TblObsazenostDataGridView.Rows(e.RowIndex).ErrorText = "Hodnota musí být číslo."
                    Exit Sub
                End If
            End If

            '' Kontrola počtu ubytovaných 
            'If e.ColumnIndex >= 4 And e.ColumnIndex <= 7 Then
            '    Call subKontrolaPoctuUbytovanych(strMessageObsazeniPokoju)
            '    Call subVysledekKontroly()
            'End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TblObsazenostDataGridView_UserAddedRow(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewRowEventArgs) Handles TblObsazenostDataGridView.UserAddedRow

        Try
            ''''''''''''''''''''''''''''''''''''''''''
            ' NOVÝ POKOJ
            ''''''''''''''''''''''''''''''''''''''''''
            Me.Validate()
            'Me.TblObsazenostBindingSource.EndEdit()
            'Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
            Me.TblObsazenostDataGridView.Refresh()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonBudova1_Click(sender As System.Object, e As System.EventArgs) Handles ButtonBudova1.Click

        Try
            Dim rs As MsgBoxResult = MsgBox("Opravdu chcete použít rychlé vyplnění...?", 292, "Systémová zpráva")
            If rs = MsgBoxResult.No Then
                Exit Sub
            End If

            Dim cn As New ADODB.Connection
            Dim rsPok As New ADODB.Recordset

            Dim strFilter As String = ""
            Dim strID_Pokoj As Integer = 0
            Dim strPocetPokoju As Integer = 0
            Dim strPocetZaznamu As Integer = 0

            Dim j As Integer = 0

            ' i - počet pokojů v domě
            ' j - počet záznamů v DGV

            cn.Open(con)
            rsPok.Open("qryPokoje", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "ID_Budova = 1"
            rsPok.Filter = strFilter

            strPocetPokoju = rsPok.RecordCount
            strPocetZaznamu = Me.TblObsazenostDataGridView.RowCount
            j = strPocetZaznamu - 1

            For i As Integer = 1 To strPocetPokoju
                strPokoj = rsPok.Fields("ID").Value
                strNew = strPokoj
                Me.TblObsazenostBindingSource.AddNew()
                Me.TblObsazenostDataGridView(0, j).Value = strPokoj

                Call SubVypocetPolozek(False, j, 0)
                j = j + 1
                rsPok.MoveNext()
            Next i

            rsPok.Close()
            cn.Close()


            ' Zápis do logu
            Call subLog("OBSAZENOST (" & strJmenoLog & ") rychlé vyplnění Budova 1", strObj, strZak)
            Call subCopyToDiskGoogle()

            ' Message o výsledku Kontroly počtu ubytovaných
            Call subKontrolaPoctuUbytovanych(strMessageObsazeniPokoju)
            Call subVysledekKontroly()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonBudova2_Click(sender As System.Object, e As System.EventArgs) Handles ButtonBudova2.Click

        Try
            Dim rs As MsgBoxResult = MsgBox("Opravdu chcete použít rychlé vyplnění...?", 292, "Systémová zpráva")
            If rs = MsgBoxResult.No Then
                Exit Sub
            End If

            Dim cn As New ADODB.Connection
            Dim rsPok As New ADODB.Recordset

            Dim strFilter As String = ""
            Dim strID_Pokoj As Integer = 0
            Dim strPocetPokoju As Integer = 0
            Dim strPocetZaznamu As Integer = 0

            Dim j As Integer = 0

            ' i - počet pokojů v domě
            ' j - počet záznamů v DGV

            cn.Open(con)
            rsPok.Open("regPokoje", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "ID_Budova = 2"
            rsPok.Filter = strFilter
            strPocetPokoju = rsPok.RecordCount
            strPocetZaznamu = Me.TblObsazenostDataGridView.RowCount
            j = strPocetZaznamu - 1

            For i As Integer = 1 To strPocetPokoju
                strPokoj = rsPok.Fields("ID").Value
                strNew = strPokoj
                Me.TblObsazenostBindingSource.AddNew()
                Me.TblObsazenostDataGridView(0, j).Value = strPokoj

                Call SubVypocetPolozek(False, j, 0)
                j = j + 1
                rsPok.MoveNext()
            Next i

            rsPok.Close()
            cn.Close()


            ' Zápis do logu
            Call subLog("OBSAZENOST (" & strJmenoLog & ") rychlé vyplnění Budova 2", strObj, strZak)
            Call subCopyToDiskGoogle()

            ' Message o výsledku Kontroly počtu ubytovaných
            Call subKontrolaPoctuUbytovanych(strMessageObsazeniPokoju)
            Call subVysledekKontroly()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonBudova3_Click(sender As System.Object, e As System.EventArgs) Handles ButtonBudova3.Click

        Try
            Dim rs As MsgBoxResult = MsgBox("Opravdu chcete použít rychlé vyplnění...?", 292, "Systémová zpráva")
            If rs = MsgBoxResult.No Then
                Exit Sub
            End If

            Dim cn As New ADODB.Connection
            Dim rsPok As New ADODB.Recordset

            Dim strFilter As String = ""
            Dim strID_Pokoj As Integer = 0
            Dim strPocetPokoju As Integer = 0
            Dim strPocetZaznamu As Integer = 0
            Dim j As Integer = 0

            ' i - počet pokojů v domě
            ' j - počet záznamů v DGV

            cn.Open(con)
            rsPok.Open("regPokoje", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "ID_Budova = 3"
            rsPok.Filter = strFilter
            strPocetPokoju = rsPok.RecordCount
            strPocetZaznamu = Me.TblObsazenostDataGridView.RowCount
            j = strPocetZaznamu - 1

            For i As Integer = 1 To strPocetPokoju
                strPokoj = rsPok.Fields("ID").Value
                strNew = strPokoj
                Me.TblObsazenostBindingSource.AddNew()
                Me.TblObsazenostDataGridView(0, j).Value = strPokoj

                Call SubVypocetPolozek(False, j, 0)
                j = j + 1
                rsPok.MoveNext()
            Next i

            rsPok.Close()
            cn.Close()


            ' Zápis do logu
            Call subLog("OBSAZENOST (" & strJmenoLog & ") rychlé vyplnění Budova 3", strObj, strZak)
            Call subCopyToDiskGoogle()

            ' Message o výsledku Kontroly počtu ubytovaných
            Call subKontrolaPoctuUbytovanych(strMessageObsazeniPokoju)
            Call subVysledekKontroly()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonVymazatVse_Click(sender As System.Object, e As System.EventArgs) Handles ButtonVymazatVse.Click

        Try
            Dim rs As MsgBoxResult = MsgBox("Opravdu chcete vymazat vše...?", 292, "Systémová zpráva")
            If rs = MsgBoxResult.No Then
                Exit Sub
            End If

            ''''''''''''''''''''''''''''''''''''''''''''''''''
            ' SMAZÁNÍ POKOJŮ
            ''''''''''''''''''''''''''''''''''''''''''''''''''
            Dim strPocetRadku As Integer = 0
            Dim strPrijmeni As String = ""
            Dim strOldPokoj As Integer = 0

            Dim cn As New ADODB.Connection
            Dim rsPok As New ADODB.Recordset
            Dim rsZak As New ADODB.Recordset
            Dim strFilter As String = ""

            strPocetRadku = Me.TblObsazenostDataGridView.RowCount

            ' Vymazání řádkŮ z DGV
            cn.Open(con)
            rsPok.Open("regPokoje", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            strJmenoLog = fncJmenoZakaznika(strZak)

            strZak = strID_Zakaznik
            strFilter = "ID=" & strID_Zakaznik
            rsZak.Filter = strFilter
            strPrijmeni = rsZak.Fields("Prijmeni").Value

            Do While strPocetRadku > 1

                ' Vyhledání Čísla pokoje a Příjmení pro zápis do logů
                If Not IsDBNull(Me.TblObsazenostDataGridView(0, 0).Value) And Not IsNothing(Me.TblObsazenostDataGridView(0, 0).Value) Then

                    Me.TblObsazenostDataGridView.Rows.RemoveAt(0)

                End If

                strPocetRadku = strPocetRadku - 1

            Loop

            Call subLog("OBSAZENOST (" & strJmenoLog & ") Hromadné smazání pokojů", strObj, strZak)
            Call subCopyToDiskGoogle()

            ' Porovnání počtu ubytovaných na pokojích (obsazenost) s celkovým požadavkem na ubytování v tblObjednavka 
            ' Message o výsledku Kontroly počtu ubytovaných
            Call subKontrolaPoctuUbytovanych(strMessageObsazeniPokoju)
            Call subVysledekKontroly()

            rsPok.Close()
            rsZak.Close()
            cn.Close()


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub SaveObsazenost()

        Try
            Me.Validate()
            Me.TblObsazenostBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            'If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

            'Catch dbcx As Data.DBConcurrencyException
            'Dim response As Windows.Forms.DialogResult
            'response = MessageBox.Show(CreateMessage(CType(dbcx.Row, DataPenzionDataSet.tblObsazenostRow)), "Obsazenost_SaveObsazenost_Výjimka souběhu", MessageBoxButtons.YesNo)
            'ProcessDialogResult(response)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Function CreateMessage(ByVal cr As DataPenzionDataSet.tblObsazenostRow) As String

        Try
            Return "Databáze: " & GetRowData(GetCurrentRowInDB(cr), Data.DataRowVersion.Default) & vbCrLf &
               "Originál: " & GetRowData(cr, Data.DataRowVersion.Original) & vbCrLf &
               "Navrženo: " & GetRowData(cr, Data.DataRowVersion.Current) & vbCrLf &
               "Chcete aktualizovat databázi s navrhovanou hodnotou?"

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Function

    Private Function GetRowData(ByVal custRow As DataPenzionDataSet.tblObsazenostRow, ByVal RowVersion As Data.DataRowVersion) As String

        Try
            Dim rowData As String = ""

            For i As Integer = 0 To custRow.ItemArray.Length - 1
                rowData &= custRow.Item(i, RowVersion).ToString() & " "
            Next

            Return rowData

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Function

    Private Function GetCurrentRowInDB(ByVal RowWithError As DataPenzionDataSet.tblObsazenostRow) As DataPenzionDataSet.tblObsazenostRow

        Try
            Me.TblObsazenostTableAdapter.Fill(TempObsazenostDataTable)

            Dim currentRowInDb As DataPenzionDataSet.tblObsazenostRow =
            TempObsazenostDataTable.FindByID(RowWithError.ID)

            Return currentRowInDb

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Function

    'Private Sub ProcessDialogResult(ByVal response As Windows.Forms.DialogResult)

    '    Try
    '        Select Case response

    '            Case Windows.Forms.DialogResult.Yes
    '                DataPenzionDataSet.tblObsazenost.Merge(TempObsazenostDataTable, True)
    '                'SaveObsazenost()

    '            Case Windows.Forms.DialogResult.No
    '                DataPenzionDataSet.tblObsazenost.Merge(TempObsazenostDataTable)
    '                MsgBox("Uložení dat zrušeno.")
    '        End Select

    ''            Catch ex As Exception
    '        MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " &  System.Reflection.MethodBase.GetCurrentMethod.Name)
    '    End Try
    'End Sub

    Private Sub TblObsazenostDataGridView_CellMouseEnter(sender As Object, e As DataGridViewCellEventArgs) Handles TblObsazenostDataGridView.CellMouseEnter

        Try
            Dim strPocetRadku As Integer = 0
            strPocetRadku = TblObsazenostDataGridView.RowCount

            If e.ColumnIndex = 0 And e.RowIndex >= 0 And e.RowIndex <= strPocetRadku - 1 Then
                'If strMouseMove = True Then
                TblObsazenostDataGridView.CurrentCell = TblObsazenostDataGridView.Rows(e.RowIndex).Cells(e.ColumnIndex)
                'End If
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TblObsazenostDataGridView_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles TblObsazenostDataGridView.CellMouseClick

        Try

            If e.RowIndex > -1 Then
                TblObsazenostDataGridView.CurrentCell = TblObsazenostDataGridView.Rows(e.RowIndex).Cells(e.ColumnIndex)
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TblObsazenostDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles TblObsazenostDataGridView.CellEnter

        Try
            If e.ColumnIndex > 0 Then
                strMouseMove = True
            End If

            strOpakovaniZpravy = 0

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonZakaznik_Click(sender As Object, e As EventArgs) Handles ButtonZakaznik.Click

        Try

            If strNovaObsazenost = True Then
                If strVysledekKontrolyUbytovani > 1 And strNovaObjednavka = True Then

                    MsgBox("Počet obsazených lůžek nesouhlasí s objednávkou (viz F10)." & vbCrLf & "Opravte obsazení lůžek.", MsgBoxStyle.Critical, "Chyba v obsazení pokojů")

                    Exit Sub
                End If
            End If

            strCloseToPrehled = False
            strID_Objednavka = Me.TextBoxID_Obj.Text

            Cursor = Cursors.WaitCursor
            My.Forms.Zakaznik.Show()
            Me.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonObjednavka_Click(sender As Object, e As EventArgs) Handles ButtonObjednavka.Click

        Try

            If strNovaObsazenost = True Then
                If strVysledekKontrolyUbytovani > 1 And strNovaObjednavka = True Then

                    MsgBox("Počet obsazených lůžek nesouhlasí s objednávkou (viz F10)." & vbCrLf & "Opravte obsazení lůžek.", MsgBoxStyle.Critical, "Chyba v obsazení pokojů")

                    Exit Sub
                End If
            End If

            strCloseToPrehled = False
            strID_Objednavka = Me.TextBoxID_Obj.Text

            Cursor = Cursors.WaitCursor
            strNovaObjednavka = "False"
            My.Forms.Objednavka.Show()
            Me.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TblObsazenostDataGridView_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs) Handles TblObsazenostDataGridView.CurrentCellDirtyStateChanged

        Try

            'If strSloupec >= 4 Then

            '    'Call SaveObsazenost()
            '    ' Kontrola počtu ubytovaných
            '    Call subKontrolaPoctuUbytovanych(strMessageObsazeniPokoju)
            '    Call subVysledekKontroly()

            'End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TblObsazenostDataGridView_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles TblObsazenostDataGridView.DataError

        Try

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub subBudovaProUK()

        Try
            ' Kontrola čísla budovy v Ubytovací knize

            Cursor.Current = System.Windows.Forms.Cursors.WaitCursor

            Dim strPocetZaznamu As Integer = 0
            Dim strPocetOpravenychZaznamu As Integer = 0

            Dim strPocetPokoju1 As Integer = 0
            Dim strPocetPokoju2 As Integer = 0
            Dim strPocetPokoju3 As Integer = 0

            Dim strFilter As String = ""
            Dim strBudovaPokoje As Integer = 0
            Dim strBudovaUK As Integer = 0
            Dim strPrijmeni As String = ""
            Dim strJmeno As String = ""
            Dim strCisloOP As String = ""
            Dim strPSC As String = ""
            Dim strMesto As String = ""
            Dim strUlice As String = ""
            Dim intZeme As Integer = 1
            Dim strDatumOd As Date
            Dim strDatumDo As Date

            Dim ObsBudova1 As Boolean = False
            Dim ObsBudova2 As Boolean = False
            Dim ObsBudova3 As Boolean = False

            Dim cn As New ADODB.Connection
            Dim rsPokoje As New ADODB.Recordset
            Dim rsUK As New ADODB.Recordset
            Dim rsObs As New ADODB.Recordset
            Dim rsPrepinace As New ADODB.Recordset


            cn.Open(con)
            rsPokoje.Open("regPokoje", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsUK.Open("tblUbytovaciKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsPrepinace.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            strID_Objednavka = Me.TextBoxID_Obj.Text
            strFilter = "ID_Objednavka=" & strID_Objednavka
            rsUK.Filter = strFilter

            ' KONTROLA A OPRAVA ČÍSLA BUDOVY V UBYTOVACÍ KNIZE
            Do While Not rsUK.BOF And Not rsUK.EOF

                ' Vynulování proměnných
                strPocetPokoju1 = 0
                strPocetPokoju2 = 0
                strPocetPokoju3 = 0
                ObsBudova1 = False
                ObsBudova2 = False
                ObsBudova3 = False

                ' Počet zkontrolovaných záznamů v Ubytovací kniha
                strPocetZaznamu = strPocetZaznamu + 1

                ' Naplnění proměnných
                'strID_Objednavka = rsUK.Fields("ID_Objednavka").Value
                strBudovaUK = rsUK.Fields("ID_Budova").Value
                strPrijmeni = rsUK.Fields("Prijmeni").Value
                If Not IsDBNull(rsUK.Fields("Jmeno").Value) Then
                    strJmeno = rsUK.Fields("Jmeno").Value
                Else
                    strJmeno = ""
                End If

                If Not IsDBNull(rsUK.Fields("CisloOP").Value) Then
                    strCisloOP = rsUK.Fields("CisloOP").Value
                Else
                    strCisloOP = ""
                End If

                If Not IsDBNull(rsUK.Fields("PSC").Value) Then
                    strPSC = rsUK.Fields("PSC").Value
                Else
                    strPSC = ""
                End If

                If Not IsDBNull(rsUK.Fields("Mesto").Value) Then
                    strMesto = rsUK.Fields("Mesto").Value
                Else
                    strMesto = ""
                End If

                If Not IsDBNull(rsUK.Fields("Ulice").Value) Then
                    strUlice = rsUK.Fields("Ulice").Value
                Else
                    strUlice = ""
                End If

                If Not IsDBNull(rsUK.Fields("ID_Zeme").Value) Then
                    intZeme = rsUK.Fields("ID_Zeme").Value
                Else
                    MsgBox("Není uvedena Země zákazníka", MsgBoxStyle.Exclamation, "Chyba dat")
                End If

                strDatumOd = rsUK.Fields("DatumOd").Value
                strDatumDo = rsUK.Fields("DatumDo").Value


                ' V Obsazenost počet pokojů pro jednotlivé budovy
                For i As Integer = 0 To Me.TblObsazenostDataGridView.Rows.Count - 2
                    strFilter = "ID=" & Me.TblObsazenostDataGridView(0, i).Value
                    rsPokoje.Filter = strFilter
                    strBudovaPokoje = rsPokoje.Fields("ID_Budova").Value

                    Select Case strBudovaPokoje
                        Case 1
                            strPocetPokoju1 = strPocetPokoju1 + 1
                        Case 2
                            strPocetPokoju2 = strPocetPokoju2 + 1
                        Case 3
                            strPocetPokoju3 = strPocetPokoju3 + 1
                    End Select
                Next i

                ' Vyhodnocení položky Budova v Obsazenost
                If strPocetPokoju1 > 0 Then
                    ObsBudova1 = True
                End If

                If strPocetPokoju2 > 0 Then
                    ObsBudova2 = True
                End If

                If strPocetPokoju3 > 0 Then
                    ObsBudova3 = True
                End If

                ' Vyhodnocení položky Budova v Ubytovací kniha
                Call SubTestBudovaUK(strID_Objednavka)

                ' OPRAVA POLOŽKY BUDOVA1 V UBYTOVACÍ KNIHA
                If ObsBudova1 = True And ObsBudova2 = False And ObsBudova3 = False Then
                    'If UKBudova1 = False And (UKBudova2 = True Or UKBudova3 = True) Then
                    If UKBudova1 = False And rsUK.Fields("ID_Budova").Value = 0 Then
                        rsUK.Fields("ID_Budova").Value = 1
                        rsUK.Update()

                        ' Načtení proměnných a jména pro logy
                        strObj = strID_Objednavka
                        strZak = strID_Zakaznik
                        strJmenoLog = fncJmenoZakaznika(strZak)

                        Call subLog("OBSAZENOST (" & strJmenoLog & ") oprava položky Budova v Ubytovací knize - z " & strBudovaUK & " na 1", strObj, strZak)
                        Call subCopyToDiskGoogle()
                        strPocetOpravenychZaznamu = strPocetOpravenychZaznamu + 1
                    End If
                End If

                If ObsBudova1 = True And (ObsBudova2 = True Or ObsBudova3 = True) Then
                    If UKBudova1 = False Then
                        rsUK.AddNew()
                        rsUK.Fields("ID_Objednavka").Value = strID_Objednavka
                        rsUK.Fields("ID_Zakaznik").Value = strID_Zakaznik
                        rsUK.Fields("Prijmeni").Value = strPrijmeni
                        rsUK.Fields("Jmeno").Value = strJmeno
                        rsUK.Fields("CisloOP").Value = strCisloOP
                        rsUK.Fields("PSC").Value = strPSC
                        rsUK.Fields("Mesto").Value = strMesto
                        rsUK.Fields("Ulice").Value = strUlice
                        rsUK.Fields("ID_Budova").Value = 1
                        rsUK.Fields("DatumOd").Value = strDatumOd
                        rsUK.Fields("DatumDo").Value = strDatumDo
                        rsUK.Fields("ID_Zeme").Value = intZeme
                        rsUK.Fields("Pokoje1").Value = " - aut"
                        rsUK.Update()

                        ' Načtení proměnných a jména pro logy
                        strObj = strID_Objednavka
                        strZak = strID_Zakaznik
                        strJmenoLog = fncJmenoZakaznika(strZak)

                        Call subLog("OBSAZENOST (" & strJmenoLog & ") do Ubytovací knihy automaticky doplněn záznam s položkou Budova 1", strObj, strZak)
                        Call subCopyToDiskGoogle()
                        strPocetOpravenychZaznamu = strPocetOpravenychZaznamu + 1
                    End If
                End If

                ' OPRAVA POLOŽKY BUDOVA2 V UBYTOVACÍ KNIHA
                If ObsBudova2 = True And ObsBudova1 = False And ObsBudova3 = False Then
                    'If UKBudova2 = False And (UKBudova1 = True Or UKBudova3 = True) Then
                    If UKBudova2 = False And rsUK.Fields("ID_Budova").Value = 0 Then
                        rsUK.Fields("ID_Budova").Value = 2
                        rsUK.Update()

                        ' Načtení proměnných a jména pro logy
                        strObj = strID_Objednavka
                        strZak = strID_Zakaznik
                        strJmenoLog = fncJmenoZakaznika(strZak)

                        Call subLog("OBSAZENOST (" & strJmenoLog & ") oprava položky Budova v Ubytovací knize - z " & strBudovaUK & " na 2", strObj, strZak)
                        Call subCopyToDiskGoogle()
                        strPocetOpravenychZaznamu = strPocetOpravenychZaznamu + 1
                    End If
                End If

                If ObsBudova2 = True And (ObsBudova1 = True Or ObsBudova3 = True) Then
                    If UKBudova2 = False Then
                        rsUK.AddNew()
                        rsUK.Fields("ID_Objednavka").Value = strID_Objednavka
                        rsUK.Fields("ID_Zakaznik").Value = strID_Zakaznik
                        rsUK.Fields("Prijmeni").Value = strPrijmeni
                        rsUK.Fields("Jmeno").Value = strJmeno
                        rsUK.Fields("CisloOP").Value = strCisloOP
                        rsUK.Fields("PSC").Value = strPSC
                        rsUK.Fields("Mesto").Value = strMesto
                        rsUK.Fields("Ulice").Value = strUlice
                        rsUK.Fields("ID_Budova").Value = 2
                        rsUK.Fields("DatumOd").Value = strDatumOd
                        rsUK.Fields("DatumDo").Value = strDatumDo
                        rsUK.Fields("ID_Zeme").Value = intZeme
                        rsUK.Fields("Pokoje1").Value = " - aut"
                        rsUK.Update()

                        ' Načtení proměnných a jména pro logy
                        strObj = strID_Objednavka
                        strZak = strID_Zakaznik
                        strJmenoLog = fncJmenoZakaznika(strZak)

                        Call subLog("OBSAZENOST (" & strJmenoLog & ") do Ubytovací knihy automaticky doplněn záznam s položkou Budova 2", strObj, strZak)
                        Call subCopyToDiskGoogle()
                        strPocetOpravenychZaznamu = strPocetOpravenychZaznamu + 1
                    End If
                End If

                ' OPRAVA POLOŽKY BUDOVA3 V UBYTOVACÍ KNIHA
                If ObsBudova3 = True And ObsBudova1 = False And ObsBudova2 = False Then
                    'If UKBudova3 = False And (UKBudova1 = True Or UKBudova2 = True) Then
                    If UKBudova3 = False And rsUK.Fields("ID_Budova").Value = 0 Then
                        rsUK.Fields("ID_Budova").Value = 3
                        rsUK.Update()

                        ' Načtení proměnných a jména pro logy
                        strObj = strID_Objednavka
                        strZak = strID_Zakaznik
                        strJmenoLog = fncJmenoZakaznika(strZak)

                        Call subLog("OBSAZENOST (" & strJmenoLog & ") oprava položky Budova v Ubytovací knize - z " & strBudovaUK & " na 3", strObj, strZak)
                        Call subCopyToDiskGoogle()
                        strPocetOpravenychZaznamu = strPocetOpravenychZaznamu + 1
                    End If
                End If

                If ObsBudova3 = True And (ObsBudova1 = True Or ObsBudova2 = True) Then
                    If UKBudova3 = False Then
                        rsUK.AddNew()
                        rsUK.Fields("ID_Objednavka").Value = strID_Objednavka
                        rsUK.Fields("ID_Zakaznik").Value = strID_Zakaznik
                        rsUK.Fields("Prijmeni").Value = strPrijmeni
                        rsUK.Fields("Jmeno").Value = strJmeno
                        rsUK.Fields("CisloOP").Value = strCisloOP
                        rsUK.Fields("PSC").Value = strPSC
                        rsUK.Fields("Mesto").Value = strMesto
                        rsUK.Fields("Ulice").Value = strUlice
                        rsUK.Fields("ID_Budova").Value = 3
                        rsUK.Fields("DatumOd").Value = strDatumOd
                        rsUK.Fields("DatumDo").Value = strDatumDo
                        rsUK.Fields("ID_Zeme").Value = intZeme
                        rsUK.Fields("Pokoje1").Value = " - aut"
                        rsUK.Update()

                        ' Načtení proměnných a jména pro logy
                        strObj = strID_Objednavka
                        strZak = strID_Zakaznik
                        strJmenoLog = fncJmenoZakaznika(strZak)

                        Call subLog("OBSAZENOST (" & strJmenoLog & ") do Ubytovací knihy automaticky doplněn záznam s položkou Budova 3", strObj, strZak)
                        Call subCopyToDiskGoogle()
                        strPocetOpravenychZaznamu = strPocetOpravenychZaznamu + 1
                    End If
                End If

                rsUK.MoveNext()
            Loop


            ' Vymazání záznamu s položkou Budova =0 v Ubytovací knize
            Dim PocetZaznamu As Integer = rsUK.RecordCount
            rsUK.MoveFirst()
            If PocetZaznamu > 1 Then
                For i = 1 To PocetZaznamu
                    If rsUK.Fields("ID_Budova").Value = 0 Then
                        rsUK.Delete()
                        'Exit For
                    End If
                    rsUK.MoveNext()
                Next i
            End If


            ' Závěrečná zpráva
            Cursor.Current = System.Windows.Forms.Cursors.Default

            If strPocetOpravenychZaznamu > 0 Then
                'MsgBox("Zkontroluj Ubytovací knihu.", MsgBoxStyle.Information, "Ubytovací kniha")
            Else
                'MsgBox("Záznam v Ubytovací knize OK.", MsgBoxStyle.Information, "Kontrola záznamu v Ubytovací knize")
            End If


            rsPokoje.Close()
            rsUK.Close()
            rsObs.Close()
            rsPrepinace.Close()
            cn.Close()


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub SubTestBudovaUK(ByVal strID_Objed As Integer)

        Try

            UKBudova1 = False
            UKBudova2 = False
            UKBudova3 = False

            Dim cn As New ADODB.Connection
            Dim rsUK As New ADODB.Recordset
            Dim strFilter As String = ""

            cn.Open(con)
            rsUK.Open("tblUbytovaciKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "ID_Objednavka=" & strID_Objed
            rsUK.Filter = strFilter

            Do While Not rsUK.BOF And Not rsUK.EOF

                Dim strCisloBudovy As Integer = rsUK.Fields("ID_Budova").Value

                Select Case strCisloBudovy
                    Case 1
                        UKBudova1 = True
                    Case 2
                        UKBudova2 = True
                    Case 3
                        UKBudova3 = True
                End Select

                rsUK.MoveNext()
            Loop

            rsUK.Close()
            cn.Close()


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Obsazenost_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged

        Try

            If Me.Visible = True Then
                ' Obsazenost se otvírá

                ' Zobrazení návratového kódu
                Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

            Else
                ' Obsazenost se zavírá

                ' Zobrazení návratového kódu
                Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Obsazenost_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub


End Class