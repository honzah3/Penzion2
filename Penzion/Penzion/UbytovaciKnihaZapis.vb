Imports System.ComponentModel
Imports System.Globalization
Imports System.Data
Imports System.Data.OleDb

Public Class UbytovaciKnihaZapis
    Private strBeginEdit As String = ""

    Private Sub TblUbytovaciKnihaBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblUbytovaciKnihaBindingNavigatorSaveItem.Click

        Try
            Me.Validate()
            Me.TblUbytovaciKnihaBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            'Me.TblUbytovaciKnihaTableAdapter.FillBy(Me.DataPenzionDataSet.tblUbytovaciKniha)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As Exception
            MsgBox("Záznam nebyl uložen." & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub UbytovaciKnihaZapis_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try
            If strPismo > 0 Then
                ZmenLabel(Me, strPismo)
                MakeExcludedControlsExplicit(Me)
                Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
                ApplyFontToForm(Me, appFont)
            End If


            'Call subCopyFromDiskGoogle()
            'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.regBudovy'. Můžete jej přesunout nebo jej odstranit podle potřeby.
            Me.RegBudovyTableAdapter.Fill(Me.DataPenzionDataSet.regBudovy)

            'TODO: This line of code loads data into the 'DataPenzionDataSet.regZeme' table. You can move, or remove it, as needed.
            Me.RegZemeTableAdapter.FillByZeme(Me.DataPenzionDataSet.regZeme)
            'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.tblUbytovaciKnihaPodrobne'. Můžete jej přesunout nebo jej odstranit podle potřeby.
            Me.TblUbytovaciKnihaTableAdapter.FillBy(Me.DataPenzionDataSet.tblUbytovaciKniha)

            ' Filtr ubytovací knihy
            Dim strFilter As String = "ID_Objednavka =" & strID_Objednavka
            Dim source1 As New BindingSource
            source1.DataSource = Me.TblUbytovaciKnihaBindingSource
            source1.Filter = strfilter
            Me.TblUbytovaciKnihaDataGridView.DataSource = source1
            Me.TblUbytovaciKnihaBindingNavigator.BindingSource = source1

            ' zapnutí zalamování pro všechny hlavičky
            Me.TblUbytovaciKnihaDataGridView.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True
            ' přidat odsazení, aby text nebyl u okrajů
            Me.TblUbytovaciKnihaDataGridView.ColumnHeadersDefaultCellStyle.Padding = New Padding(3)


            If TblUbytovaciKnihaDataGridView.Rows.Count - 1 = 1 Then
                Me.TblUbytovaciKnihaBindingNavigator.DeleteItem.Enabled = False
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub UbytovaciKnihaZapis_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        Try

            If e.KeyCode = Keys.F6 Then Call SubPredvyplneni()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub UbytovaciKnihaZapis_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        Try

            Cursor = Cursors.WaitCursor
            My.Forms.PrehledObjednavek.Show()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TblUbytovaciKnihaDataGridView_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles TblUbytovaciKnihaDataGridView.DataError
        Try

        Catch ex As Exception
            MsgBox("Chyba Ubytovací kniha." & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TblUbytovaciKnihaDataGridView_CellBeginEdit(sender As Object, e As DataGridViewCellCancelEventArgs) Handles TblUbytovaciKnihaDataGridView.CellBeginEdit

        Try

            ' Kontrola, zda se jedná o zákazníka, který je objednávající a má zapsané jméno v Zákaznících
            Dim cn As New ADODB.Connection
            Dim rsZak As New ADODB.Recordset
            Dim rsObj As New ADODB.Recordset

            cn.Open(con)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            '  Kontrola, zda ID_Zakaznik je Null, pak se jedná o nový zápis ubytovaného, který není objednávající zákazník. Kontrola záznamu v Zákaznících se provede jen u objednávajícího zákazníka, který má zapsané jméno v Zákaznících.
            If Not IsDBNull(Me.TblUbytovaciKnihaDataGridView.CurrentRow.Cells(12).Value) Then
                Dim strFilter As String = Me.TblUbytovaciKnihaDataGridView.CurrentRow.Cells(12).Value

                rsZak.Filter = "ID=" & strFilter

                If TblUbytovaciKnihaDataGridView.CurrentCell.ColumnIndex <> 11 Then
                    ' Kontrola zápisu Poznámky v Zákaznících, zda obsahuje text "Doplněno z Ubytovací knihy"
                    If Not IsDBNull(rsZak.Fields("Poznamka").Value) Then
                        ' Poznámka obsahuje text
                        Dim strPoznamka As String = rsZak.Fields("Poznamka").Value
                        If strPoznamka.Contains("Doplněno z Ubytovací knihy") = False Then
                            Dim strZakaznik As String = rsZak.Fields("Prijmeni").Value & " " & rsZak.Fields("Jmeno").Value
                            Call subLog("UBYTOVACÍ KNIHA - nelze měnit údaje zákazníka " & strZakaznik, strObj, strZak)
                            Call subCopyToDiskGoogle()
                            MsgBox("Nelze měnit jméno zákazníka uvedené v Objednávkách." & vbCrLf & "Doplňte jména ubytovaných pro tuto objednávku a potom" & vbCrLf & "řádek se jménem zákazníka, např. je-li to název firmy, smažte." & vbCrLf & vbCrLf & "Pokud potřebujete změnit údaje objednávajícíhozákazníka," & vbCrLf & "přejděte do okna Zákazníci.", MsgBoxStyle.Critical, "Systémová zpráva")
                            e.Cancel = True
                            Exit Sub
                        End If
                    Else
                        ' Poznámka neobsahuje žádnýtext
                        Dim strZakaznik As String = rsZak.Fields("Prijmeni").Value & " " & rsZak.Fields("Jmeno").Value
                        Call subLog("UBYTOVACÍ KNIHA - nelze měnit údaje zákazníka " & strZakaznik, strObj, strZak)
                        Call subCopyToDiskGoogle()
                        MsgBox("Nelze měnit jméno zákazníka uvedené v Objednávkách." & vbCrLf & "Doplňte jména ubytovaných pro tuto objednávku a potom" & vbCrLf & "řádek se jménem zákazníka, např. je-li to název firmy, smažte." & vbCrLf & vbCrLf & "Pokud potřebujete změnit údaje objednávajícího zákazníka," & vbCrLf & "přejděte do okna Zákazníci.", MsgBoxStyle.Critical, "Systémová zpráva")
                        e.Cancel = True
                        Exit Sub
                    End If
                End If

                rsZak.Close()
                    rsObj.Close()
                    cn.Close()

                End If


                strRadekUbytovaciKniha = e.RowIndex
            strSloupec = e.ColumnIndex

            ' Zjistí zda se jedná o nový záznam (je poslední v tabulce) nebo o úpravu již existujícího záznamu
            Dim strPocetRadkuEndEdit As Integer = Me.TblUbytovaciKnihaDataGridView.Rows.Count
            If strPocetRadkuEndEdit - 1 <> e.RowIndex Then
                ' Když se NEJEDNÁ o nový záznam (není poslední v tabulce)
            Else
                ' Když se JEDNÁ o nový záznam (je poslední v tabulce)
                If e.ColumnIndex <= 1 Then
                    Call subLog("UBYTOVACÍ KNIHA (" & strJmenoLog & ") - nový záznam", strObj, strZak)
                    Call subCopyToDiskGoogle()
                End If
            End If




            If IsDBNull(Me.TblUbytovaciKnihaDataGridView(e.ColumnIndex, e.RowIndex).Value) Then
                strBeginEdit = ""
            Else
                strBeginEdit = Me.TblUbytovaciKnihaDataGridView(e.ColumnIndex, e.RowIndex).Value
            End If

            If e.ColumnIndex = 0 Then
                ' předvyplnění čísla objednávky
                Me.TblUbytovaciKnihaDataGridView(13, e.RowIndex).Value = strID_Objednavka
                ' předvyplnění Země
                Me.TblUbytovaciKnihaDataGridView(7, e.RowIndex).Value = 1

                ' předvyplnění datumů
                Me.TblUbytovaciKnihaDataGridView(8, e.RowIndex).Value = Me.TblUbytovaciKnihaDataGridView(8, 0).Value
                Me.TblUbytovaciKnihaDataGridView(9, e.RowIndex).Value = Me.TblUbytovaciKnihaDataGridView(9, 0).Value
            End If

            ' Vyplnění Budova podle prvního řádku 
            If e.RowIndex > 0 And e.ColumnIndex = 0 Then
                If IsDBNull(Me.TblUbytovaciKnihaDataGridView(10, e.RowIndex).Value) Then
                    Me.TblUbytovaciKnihaDataGridView(10, e.RowIndex).Value = Me.TblUbytovaciKnihaDataGridView(10, 0).Value
                End If
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TblUbytovaciKnihaDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles TblUbytovaciKnihaDataGridView.CellEndEdit

        Try
            Dim strEndEdit As String = ""
            Dim strIDZak As Integer = 0
            Dim strPocetRadkuEndEdit As Integer = 0


            ' Úprava datumu narození do formátu datumu dd.MM.yyyy
            If e.ColumnIndex = 3 Then
                Dim strDatNar As String = Me.TblUbytovaciKnihaDataGridView(3, e.RowIndex).Value
                strDatNar = strDatNar.Replace("/", ".")
                If strDatNar.IndexOf(".") = 1 Then strDatNar = "0" & strDatNar
                If strDatNar.LastIndexOf(".") = 4 Then strDatNar = strDatNar.Substring(0, 3) & "0" & strDatNar.Substring(3)

                ' Doplnění století
                If Len(strDatNar) < 10 Then
                    Dim strRok As String
                    strRok = strDatNar.Substring(6, 2)
                    If strRok > 30 Then
                        strDatNar = strDatNar.Substring(0, 6) & "19" & strRok
                    Else
                        strDatNar = strDatNar.Substring(0, 6) & "20" & strRok
                    End If
                End If

                Me.TblUbytovaciKnihaDataGridView(3, e.RowIndex).Value = strDatNar
            End If

            ' Kontrola, zda je formát datum
            If e.ColumnIndex = 3 Then
                If Not JePlatneDatum(Me.TblUbytovaciKnihaDataGridView(3, e.RowIndex).Value) Then
                    MessageBox.Show("Zadej platné datum ve formátu dd.MM.yyyy.")
                    Me.TblUbytovaciKnihaDataGridView.CurrentCell = Me.TblUbytovaciKnihaDataGridView(3, e.RowIndex)
                    Exit Sub
                End If
            End If



            ' Příprava pro záznam Logů
            Dim strNazevSloupce As String
            Select Case e.ColumnIndex
                Case 0
                    strNazevSloupce = "Příjmení"
                Case 1
                    strNazevSloupce = "Jméno"
                Case 2
                    strNazevSloupce = "Číslo OP"
                Case 3
                    strNazevSloupce = "Datum narození"
                Case 4
                    strNazevSloupce = "Ulice"
                Case 5
                    strNazevSloupce = "PSČ"
                Case 6
                    strNazevSloupce = "Město"
                Case 7
                    strNazevSloupce = "Země"
                Case 8
                    strNazevSloupce = "Datum OD"
                Case 9
                    strNazevSloupce = "Datum DO"
                Case 10
                    strNazevSloupce = "Budova"
                Case 11
                    strNazevSloupce = "Pokoj"
            End Select

            ' Vyhledání již existujícího záznamu
            If IsDBNull(Me.TblUbytovaciKnihaDataGridView(2, e.RowIndex).Value) Then

                Select Case e.ColumnIndex
                    Case 1
                        ' Vyhledání záznamu dle Příjmení a Jména
                        strRadekVyber = e.RowIndex

                        If IsDBNull(Me.TblUbytovaciKnihaDataGridView(1, e.RowIndex).Value) Then
                            Me.TblUbytovaciKnihaDataGridView(1, e.RowIndex).Value = ""
                        End If

                        Call SubVyhledaniDleJmena(Me.TblUbytovaciKnihaDataGridView(0, e.RowIndex).Value, Me.TblUbytovaciKnihaDataGridView(1, e.RowIndex).Value, e.RowIndex)

                    Case 2
                        ' Vyhledání záznamu dle OP
                        strRadekVyber = e.RowIndex

                        If IsDBNull(Me.TblUbytovaciKnihaDataGridView(1, e.RowIndex).Value) Then
                            Me.TblUbytovaciKnihaDataGridView(1, e.RowIndex).Value = ""
                        End If

                        Call SubVyhledaniDleOP(Me.TblUbytovaciKnihaDataGridView(2, e.RowIndex).Value, e.RowIndex)
                End Select
            End If


            'Zápis do logů
            strPocetRadkuEndEdit = Me.TblUbytovaciKnihaDataGridView.Rows.Count

            If Not IsDBNull(Me.TblUbytovaciKnihaDataGridView(12, e.RowIndex).Value) Then

                ' Pouze pro objednávajícího zákazníka - Nastavení EndEdit
                If IsDBNull(Me.TblUbytovaciKnihaDataGridView(e.ColumnIndex, e.RowIndex).Value) Then
                    strEndEdit = ""
                Else
                    strEndEdit = Me.TblUbytovaciKnihaDataGridView(e.ColumnIndex, e.RowIndex).Value
                End If

                ' Když změna, tak zápis do Logů a aktualizace záznamu v Zákaznících
                If strBeginEdit <> strEndEdit Then
                    If Not IsDBNull(Me.TblUbytovaciKnihaDataGridView(12, e.RowIndex).Value) Then
                        strIDZak = Me.TblUbytovaciKnihaDataGridView(12, e.RowIndex).Value
                    Else
                        strIDZak = 0
                    End If

                    ' Načtení proměnných a jména pro logy
                    strObj = strID_Objednavka
                    strZak = strID_Zakaznik
                    strJmenoLog = fncJmenoZakaznika(strZak)
                    Dim strJmenoOpraveneho As String = TblUbytovaciKnihaDataGridView(0, e.RowIndex).Value & " " & TblUbytovaciKnihaDataGridView(1, e.RowIndex).Value

                    Call subLog("UBYTOVACÍ KNIHA (" & strJmenoLog & "):  - změna u " & strJmenoOpraveneho & " - " & strNazevSloupce & " z: " & strBeginEdit & " - na: " & strEndEdit, strObj, strZak)
                    Call subCopyToDiskGoogle()

                    If e.ColumnIndex <= 6 And strIDZak > 0 Then
                        Dim strIDZakUK As String = Me.TblUbytovaciKnihaDataGridView(12, e.RowIndex).Value
                        If Not IsDBNull(strIDZakUK) Then
                            Call SubAktualizaceZaznamuZak(e.ColumnIndex, strIDZak, strEndEdit, strIDZakUK)
                        Else

                            Call SubAktualizaceZaznamuZak(e.ColumnIndex, strIDZak, strEndEdit, 0)
                        End If

                    End If

                End If

            Else
                ' Pouze pro další ubytované - Když se NEJEDNÁ o nový záznam (není poslední v tabulce)
                If strPocetRadkuEndEdit - 1 <> e.RowIndex Then

                    ' Pro ostatní ubytované, když změna, tak zápis do Logů
                    strEndEdit = Me.TblUbytovaciKnihaDataGridView(e.ColumnIndex, e.RowIndex).Value
                    If strBeginEdit <> strEndEdit Then
                        'strIDZak = Me.TblUbytovaciKnihaDataGridView(11, e.RowIndex).Value

                        ' Načtení proměnných a jména pro logy
                        strObj = strID_Objednavka
                        strZak = strID_Zakaznik
                        StrJmenoLog=fncJmenoZakaznika(strZak)

                        Call subLog("UBYTOVACÍ KNIHA (" & strJmenoLog & "):  - změna " & strNazevSloupce & " z: " & strBeginEdit & " - na: " & strEndEdit, strObj, strZak)
                        Call subCopyToDiskGoogle()
                    End If
                Else
                    ' Pouze pro další ubytované - Když se JEDNÁ o nový záznam (je poslední v tabulce)
                    If e.ColumnIndex <= 1 Then

                        ' Načtení proměnných a jména pro logy
                        strObj = strID_Objednavka
                        strZak = strID_Zakaznik
                        StrJmenoLog=fncJmenoZakaznika(strZak)

                        Call subLog("UBYTOVACÍ KNIHA - nový záznam : " & strJmenoLog, strObj, strZak)
                        Call subCopyToDiskGoogle()
                    End If
                End If
            End If

            Me.Validate()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click

        Try
            Me.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Private Sub BindingNavigatorDeleteItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorDeleteItem.Click

        Try
            strRadekUbytovaciKniha = Me.TblUbytovaciKnihaDataGridView.CurrentRow.Index

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            strJmenoLog = fncJmenoZakaznika(strZak)

            Dim strVymazaneJmeno As String = Me.TblUbytovaciKnihaDataGridView(0, strRadekUbytovaciKniha).Value & " " & Me.TblUbytovaciKnihaDataGridView(1, strRadekUbytovaciKniha).Value

            Call subLog("UBYTOVACÍ KNIHA (" & strJmenoLog & "): - vymazání záznamu  " & strVymazaneJmeno, strObj, strZak)
            Call subCopyToDiskGoogle()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub UbytovaciKnihaZapis_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Try

            Me.Validate()
            Me.TblUbytovaciKnihaBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
            'If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As Exception
            MsgBox("Záznam nebyl uložen." & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

        Cursor = Cursors.WaitCursor

    End Sub

    Private Sub SubPredvyplneni()
        Try

            Dim strPredchoziRadek As Integer = Me.TblUbytovaciKnihaDataGridView.CurrentCell.RowIndex - 1

            If strPredchoziRadek < 0 Then
                MsgBox("Kurzor je nutno umístit  na nový řádek.", MsgBoxStyle.Exclamation, "Systémová zpráva")
                Exit Sub
            End If

            Dim strAktualniRadek As Integer = Me.TblUbytovaciKnihaDataGridView.CurrentCell.RowIndex

            If Not IsDBNull(Me.TblUbytovaciKnihaDataGridView(4, strPredchoziRadek).Value) Then Me.TblUbytovaciKnihaDataGridView(4, strAktualniRadek).Value = Me.TblUbytovaciKnihaDataGridView(4, strPredchoziRadek).Value
            If Not IsDBNull(Me.TblUbytovaciKnihaDataGridView(5, strPredchoziRadek).Value) Then Me.TblUbytovaciKnihaDataGridView(5, strAktualniRadek).Value = Me.TblUbytovaciKnihaDataGridView(5, strPredchoziRadek).Value
            If Not IsDBNull(Me.TblUbytovaciKnihaDataGridView(6, strPredchoziRadek).Value) Then Me.TblUbytovaciKnihaDataGridView(6, strAktualniRadek).Value = Me.TblUbytovaciKnihaDataGridView(6, strPredchoziRadek).Value
            If Not IsDBNull(Me.TblUbytovaciKnihaDataGridView(7, strPredchoziRadek).Value) Then Me.TblUbytovaciKnihaDataGridView(7, strAktualniRadek).Value = Me.TblUbytovaciKnihaDataGridView(7, strPredchoziRadek).Value
            If Not IsDBNull(Me.TblUbytovaciKnihaDataGridView(8, strPredchoziRadek).Value) Then Me.TblUbytovaciKnihaDataGridView(8, strAktualniRadek).Value = Me.TblUbytovaciKnihaDataGridView(8, strPredchoziRadek).Value
            If Not IsDBNull(Me.TblUbytovaciKnihaDataGridView(9, strPredchoziRadek).Value) Then Me.TblUbytovaciKnihaDataGridView(9, strAktualniRadek).Value = Me.TblUbytovaciKnihaDataGridView(9, strPredchoziRadek).Value
            If Not IsDBNull(Me.TblUbytovaciKnihaDataGridView(10, strPredchoziRadek).Value) Then Me.TblUbytovaciKnihaDataGridView(10, strAktualniRadek).Value = Me.TblUbytovaciKnihaDataGridView(10, strPredchoziRadek).Value
            If Not IsDBNull(Me.TblUbytovaciKnihaDataGridView(11, strPredchoziRadek).Value) Then Me.TblUbytovaciKnihaDataGridView(11, strAktualniRadek).Value = Me.TblUbytovaciKnihaDataGridView(11, strPredchoziRadek).Value
            'If Not IsDBNull(Me.TblUbytovaciKnihaDataGridView(12, strPredchoziRadek).Value) Then Me.TblUbytovaciKnihaDataGridView(12, strAktualniRadek).Value = Me.TblUbytovaciKnihaDataGridView(12, strPredchoziRadek).Value
            If Not IsDBNull(Me.TblUbytovaciKnihaDataGridView(13, strPredchoziRadek).Value) Then Me.TblUbytovaciKnihaDataGridView(13, strAktualniRadek).Value = Me.TblUbytovaciKnihaDataGridView(13, strPredchoziRadek).Value

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub UložitToolStripButton_Click(sender As Object, e As EventArgs) Handles UložitToolStripButton.Click

        '    ' Uložení záznamu z BindingNavigator

        Try
            Me.Validate()
            Me.TblUbytovaciKnihaBindingSource.EndEdit()
            Me.TableAdapterManager.UpdateAll(Me.DataPenzionDataSet)

            Call RefreshData()

            Call subCopyToDiskGoogle()

            MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Uložení záznamu")

        Catch ex As DBConcurrencyException
            MessageBox.Show("Souběžné změny v databázi. Aktualizujte data před uložením.")
        Catch ex As Exception
            MessageBox.Show("Chyba při ukládání: " & ex.Message)
        End Try

    End Sub

    Private Sub RefreshData()
        Me.TblUbytovaciKnihaTableAdapter.FillBy(Me.DataPenzionDataSet.tblUbytovaciKniha)
        Me.TblUbytovaciKnihaBindingSource.ResetBindings(False)
    End Sub


    Private Sub TblUbytovaciKnihaDataGridView_RowLeave(sender As Object, e As DataGridViewCellEventArgs) Handles TblUbytovaciKnihaDataGridView.RowLeave

        Try

            ' Když prázdný řádek, tak konec
            If IsDBNull(Me.TblUbytovaciKnihaDataGridView(0, e.RowIndex).Value) Then Exit Sub

            Dim strFilter As String = "ID_Objednavka =" & strID_Objednavka

            Me.TblUbytovaciKnihaBindingSource.Filter = strFilter


            If Me.TblUbytovaciKnihaBindingSource.Count > 1 Then

                If e.RowIndex > 0 Then

                    Me.Refresh()

                    strRadek = e.RowIndex

                    Dim Prijmeni As String
                    If Not IsDBNull(Me.TblUbytovaciKnihaDataGridView(0, e.RowIndex).Value) Then
                        Prijmeni = Me.TblUbytovaciKnihaDataGridView(0, e.RowIndex).Value
                    End If

                    Dim Jmeno As String
                    If Not IsDBNull(Me.TblUbytovaciKnihaDataGridView(1, e.RowIndex).Value) Then
                        Jmeno = Me.TblUbytovaciKnihaDataGridView(1, e.RowIndex).Value
                    Else
                        Jmeno = ""
                    End If

                    Call subDoplneniZaznamuzUKdoZak(Me.TblUbytovaciKnihaBindingSource.Current("ID_Objednavka"), Prijmeni, Jmeno, e.RowIndex)

                End If
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TblUbytovaciKnihaDataGridView_CellValidating(sender As Object, e As DataGridViewCellValidatingEventArgs) Handles TblUbytovaciKnihaDataGridView.CellValidating

        Try

            Dim strPSC As String = ""
            Dim strUlice As String = ""
            Dim strMesto As String = ""

            ' Doplnění mezery do PSČ
            If e.ColumnIndex = 4 Then
                If Not IsDBNull(Me.TblUbytovaciKnihaDataGridView(5, e.RowIndex).Value) Then
                    strPSC = Me.TblUbytovaciKnihaDataGridView(5, e.RowIndex).Value
                Else
                    strPSC = ""
                End If

                Dim strDelka As Integer = strPSC.Length

                If strDelka = 5 Then
                    strPSC = strPSC.Substring(0, 3) & " " & strPSC.Substring(3, 2)
                    Me.TblUbytovaciKnihaDataGridView(5, e.RowIndex).Value = strPSC
                End If

            End If

            ' Konrola počtu řádků v Ubytovací knize
            If TblUbytovaciKnihaDataGridView.Rows.Count - 1 = 1 Then
                Me.TblUbytovaciKnihaBindingNavigator.DeleteItem.Enabled = False
            Else
                Me.TblUbytovaciKnihaBindingNavigator.DeleteItem.Enabled = True
            End If


            '' Výpočet budovy podle čísla pokoje
            'If e.ColumnIndex = 11 Then
            '    ' Vyhledání čísel pokojů v jednotlivých budovách
            '    Dim strFilter As String = ""

            '    Dim cn As New ADODB.Connection
            '    Dim rsBud As New ADODB.Recordset
            '    cn.Open(con)
            '    rsBud.Open("regBudovy", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            '    Dim intJednaOd As Integer
            '    Dim intJednaDo As Integer
            '    Dim intDvaOd As Integer
            '    Dim intDvaDo As Integer
            '    Dim intTriOd As Integer
            '    Dim intTriDo As Integer

            '    ' Načtení čísel pokojů v budovách
            '    strFilter = "CisloBudovy =" & 1
            '    rsBud.Filter = strFilter
            '    intJednaOd = rsBud.Fields("CisloPokojeOd").Value
            '    intJednaDo = rsBud.Fields("CisloPokojeDo").Value

            '    strFilter = "CisloBudovy = " & 2
            '    rsBud.Filter = strFilter
            '    intDvaOd = rsBud.Fields("CisloPokojeOd").Value
            '    intDvaDo = rsBud.Fields("CisloPokojeDo").Value

            '    strFilter = "CisloBudovy = " & 3
            '    rsBud.Filter = strFilter
            '    intTriOd = rsBud.Fields("CisloPokojeOd").Value
            '    intTriDo = rsBud.Fields("CisloPokojeDo").Value

            '    rsBud.Close()
            '    cn.Close()


            '    ' Stanovení čísla budovy podle čísla pokoje; když je zapsáno víc pokojů, procedura se přeskočí
            '    If e.ColumnIndex = 11 And Not IsDBNull(TblUbytovaciKnihaDataGridView(11, e.RowIndex).Value) Then

            '        If TblUbytovaciKnihaDataGridView(11, e.RowIndex).Value <> "aut" And TblUbytovaciKnihaDataGridView(11, e.RowIndex).Value <> "- aut" Then

            '            Select Case TblUbytovaciKnihaDataGridView(e.ColumnIndex, e.RowIndex).Value
            '                Case intJednaOd To intJednaDo
            '                    TblUbytovaciKnihaDataGridView(10, e.RowIndex).Value = 1
            '                Case intDvaOd To intDvaDo
            '                    TblUbytovaciKnihaDataGridView(10, e.RowIndex).Value = 2
            '                Case intTriOd To intTriDo
            '                    TblUbytovaciKnihaDataGridView(10, e.RowIndex).Value = 3
            '                Case Else
            '                    MsgBox("Toto číslo pokoje neexistuje.", MsgBoxStyle.Exclamation, "Systémová zpráva")
            '                    TblUbytovaciKnihaDataGridView(15, e.RowIndex).Value = vbNull
            '            End Select

            '        End If
            '    End If
            'End If


        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Private Sub TblUbytovaciKnihaDataGridView_CellValidated(sender As Object, e As DataGridViewCellEventArgs) Handles TblUbytovaciKnihaDataGridView.CellValidated

        Try

            Dim strPSC As String = ""
            Dim strUlice As String = ""
            Dim strMesto As String = ""

            ' První písmeno velké a TRIM

            'Příjmení
            If e.ColumnIndex = 0 And Not IsDBNull(Me.TblUbytovaciKnihaDataGridView(0, e.RowIndex).Value) Then
                If Me.TblUbytovaciKnihaDataGridView(0, e.RowIndex).Value <> "" Then
                    strPrijmeni = Me.TblUbytovaciKnihaDataGridView(0, e.RowIndex).Value
                    Me.TblUbytovaciKnihaDataGridView(0, e.RowIndex).Value = Trim(strPrijmeni.Substring(0, 1).ToUpper & strPrijmeni.Substring(1))
                End If
            End If

            ' Jméno
            If e.ColumnIndex = 1 And Not IsDBNull(Me.TblUbytovaciKnihaDataGridView(1, e.RowIndex).Value) Then
                If Me.TblUbytovaciKnihaDataGridView(1, e.RowIndex).Value <> "" Then
                    Dim strJmeno As String = Me.TblUbytovaciKnihaDataGridView(1, e.RowIndex).Value
                    Me.TblUbytovaciKnihaDataGridView(1, e.RowIndex).Value = Trim(strJmeno.Substring(0, 1).ToUpper & strJmeno.Substring(1))
                End If
            End If

            ' Ulice
            If e.ColumnIndex = 4 And Not IsDBNull(Me.TblUbytovaciKnihaDataGridView(4, e.RowIndex).Value) Then
                If Me.TblUbytovaciKnihaDataGridView(4, e.RowIndex).Value <> "" Then
                    If IsDBNull(Me.TblUbytovaciKnihaDataGridView(4, e.RowIndex).Value) Then
                        Me.TblUbytovaciKnihaDataGridView(4, e.RowIndex).Value = Nothing
                    End If
                    strUlice = Me.TblUbytovaciKnihaDataGridView(4, e.RowIndex).Value
                    If Not IsNothing(strUlice) Then
                        Me.TblUbytovaciKnihaDataGridView(4, e.RowIndex).Value = Trim(strUlice.Substring(0, 1).ToUpper & strUlice.Substring(1))
                    End If
                End If
            End If

            ' Město
            If e.ColumnIndex = 6 And Not IsDBNull(Me.TblUbytovaciKnihaDataGridView(6, e.RowIndex).Value) Then
                If Me.TblUbytovaciKnihaDataGridView(6, e.RowIndex).Value <> "" Then
                    strMesto = Me.TblUbytovaciKnihaDataGridView(6, e.RowIndex).Value
                    If strMesto <> "" Then
                        Me.TblUbytovaciKnihaDataGridView(6, e.RowIndex).Value = Trim(strMesto.Substring(0, 1).ToUpper & strMesto.Substring(1))
                    End If
                End If
            End If

            Dim dgvPSC As String = ""
            Dim dgvMesto As String = ""

            ' Výpočet položky Město dle PSČ
            If e.ColumnIndex = 5 And Not IsDBNull(Me.TblUbytovaciKnihaDataGridView(5, e.RowIndex).Value) Then
                If Me.TblUbytovaciKnihaDataGridView(5, e.RowIndex).Value <> "" Then
                    dgvPSC = Me.TblUbytovaciKnihaDataGridView(5, e.RowIndex).Value
                    If FncPSC(dgvPSC) <> "" Then
                        strMesto = FncPSC(dgvPSC)
                        Me.TblUbytovaciKnihaDataGridView(6, e.RowIndex).Value = strMesto
                    End If
                End If
            End If

            ' Výpočet položky PSČ dle Město
            If e.ColumnIndex = 6 And Not IsDBNull(Me.TblUbytovaciKnihaDataGridView(6, e.RowIndex).Value) Then
                If Me.TblUbytovaciKnihaDataGridView(6, e.RowIndex).Value <> "" Then
                    dgvMesto = Me.TblUbytovaciKnihaDataGridView(6, e.RowIndex).Value
                    If FncMesto(dgvMesto) <> "" Then
                        strPSC = FncMesto(dgvMesto)
                        Me.TblUbytovaciKnihaDataGridView(5, e.RowIndex).Value = strPSC
                    End If
                End If
            End If



            ' Výpočet čísla budovy

            ' Výpočet budovy podle čísla pokoje
            If e.ColumnIndex = 11 Then
                ' Vyhledání čísel pokojů v jednotlivých budovách
                Dim strFilter As String = ""

                Dim cn As New ADODB.Connection
                Dim rsBud As New ADODB.Recordset
                cn.Open(con)
                rsBud.Open("regBudovy", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

                Dim intJednaOd As Integer
                Dim intJednaDo As Integer
                Dim intDvaOd As Integer
                Dim intDvaDo As Integer
                Dim intTriOd As Integer
                Dim intTriDo As Integer

                ' Načtení čísel pokojů v budovách
                strFilter = "CisloBudovy =" & 1
                rsBud.Filter = strFilter
                intJednaOd = rsBud.Fields("CisloPokojeOd").Value
                intJednaDo = rsBud.Fields("CisloPokojeDo").Value

                strFilter = "CisloBudovy = " & 2
                rsBud.Filter = strFilter
                intDvaOd = rsBud.Fields("CisloPokojeOd").Value
                intDvaDo = rsBud.Fields("CisloPokojeDo").Value

                strFilter = "CisloBudovy = " & 3
                rsBud.Filter = strFilter
                intTriOd = rsBud.Fields("CisloPokojeOd").Value
                intTriDo = rsBud.Fields("CisloPokojeDo").Value

                rsBud.Close()
                cn.Close()

                ' Stanovení čísla budovy podle čísla pokoje; když je zapsáno víc pokojů, procedura se přeskočí
                If e.ColumnIndex = 11 And Not IsDBNull(TblUbytovaciKnihaDataGridView(11, e.RowIndex).Value) Then

                    If TblUbytovaciKnihaDataGridView(11, e.RowIndex).Value <> "aut" And TblUbytovaciKnihaDataGridView(11, e.RowIndex).Value <> "- aut" Then


                        Select Case TblUbytovaciKnihaDataGridView(e.ColumnIndex, e.RowIndex).Value
                            Case intJednaOd To intJednaDo
                                TblUbytovaciKnihaDataGridView(10, e.RowIndex).Value = 1
                            Case intDvaOd To intDvaDo
                                TblUbytovaciKnihaDataGridView(10, e.RowIndex).Value = 2
                            Case intTriOd To intTriDo
                                TblUbytovaciKnihaDataGridView(10, e.RowIndex).Value = 3
                            Case Else
                                MsgBox("Toto číslo pokoje neexistuje.", MsgBoxStyle.Exclamation, "Systémová zpráva")
                                TblUbytovaciKnihaDataGridView(15, e.RowIndex).Value = vbNull
                        End Select

                    End If

                End If
            End If


        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Private Sub UbytovaciKnihaZapis_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged

        If Me.Visible = True Then
            ' Objednavka se otvírá

            Try
                Cursor = Cursors.Default

                ' Přístupová práva
                Select Case admObjednavka
                    Case 1
                        Me.TblUbytovaciKnihaDataGridView.ReadOnly = False
                        Me.Text = "Ubytovací kniha"
                    Case 2
                        Me.TblUbytovaciKnihaDataGridView.ReadOnly = True
                        Me.Text = "Ubytovací kniha  (jen pro čtení)"
                    Case 3
                        Me.Close()
                        MsgBox("Přístup odepřen", MsgBoxStyle.Information, "Systémová zpráva")
                End Select

            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
            End Try

        Else
            ' Objednavka se zavírá



        End If
    End Sub

    Private Function JePlatneDatum(Vstup As String) As Boolean

        Try

            Dim Datum As DateTime
            Return DateTime.TryParseExact(Vstup, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, Datum)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
            Return False
        End Try

    End Function


End Class
