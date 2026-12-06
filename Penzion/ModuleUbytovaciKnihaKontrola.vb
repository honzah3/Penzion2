Imports System.Runtime.CompilerServices

Module ModuleUbytovaciKnihaKontrola

    Private strPocetOpravenychZaznamu = 0
    Private strPocetZaznamu As Integer = 0
    Private ts As TimeSpan
    Private dt1 As DateTime
    Private dt2 As DateTime
    Private PocetNoci As Integer
    Private PoplatekCena As Integer

    Private bsPokoje As New BindingSource
    Private bsUK As New BindingSource
    Private bsObs As New BindingSource
    Private bsPrepinace As New BindingSource
    Private bsObj As New BindingSource
    Private bsCenik As New BindingSource
    Private bsZak As New BindingSource

    Private strFilter As String


    Private Sub ApplyDateRangeFilterToBS(bs As BindingSource, ByVal DOd As Date, ByVal DDo As Date, ByVal Zrus As Boolean)

        ' ==========================================
        ' NASTAVENÍ FILTRU BINDINGSOURCE PODLE DATUMŮ
        ' ==========================================

        Try
            If bs Is Nothing Then Return

            ' Pokud nejsou datumy nastaveny, zrušíme filtr
            If DOd = Date.MinValue Or DDo = Date.MinValue Then
                bs.Filter = ""
                Return
            End If

            ' DataRowView/BindingSource očekává americký formát dat v RowFilter: M/d/yyyy nebo MM/dd/yyyy
            Dim odStr As String = Format(DOd, "M/d/yyyy")
            Dim doStr As String = Format(DDo, "M/d/yyyy")

            Dim strFilter As String = "(" _
            & "(DatumOd <= #" & odStr & "# AND DatumDo >= #" & odStr & "# AND DatumDo <= #" & doStr & "#)" _
            & " OR " _
            & "(DatumOd >= #" & odStr & "# AND DatumDo <= #" & doStr & "#)" _
            & " OR " _
            & "(DatumOd >= #" & odStr & "# AND DatumOd <= #" & doStr & "# AND DatumDo >= #" & doStr & "#)" _
            & " OR " _
            & "(DatumOd <= #" & odStr & "# AND DatumDo >= #" & doStr & "#)" _
            & ")"

            If Zrus = True Then
                strFilter = strFilter & " And " & "Zruseno = False"
            End If

            ' Pokusíme se aplikovat filtr (může vyhodit chybu pokud zdroj nepodporuje filtrování)
            Try
                bs.Filter = strFilter

            Catch ex As Exception
                ' Pokud BindingSource není navázaný na DataTable/DataView, filtr nelze aplikovat
                MsgBox("Filtrovat BindingSource nelze: " & ex.Message, MsgBoxStyle.Exclamation, "Filtr")
                Return
            End Try

            ' Volitelně zajistíme, že je pozice na první záznam
            If bs.Count > 0 Then
                bs.Position = 0
            Else
                ' žádné vyhovující záznamy
            End If

        Catch ex As Exception
            MsgBox("Chyba při aplikaci filtru: " & ex.Message, MsgBoxStyle.Critical, "ApplyDateRangeFilterToBS")
        End Try

    End Sub

    Public Sub SubKontrolaUK()

        Try

            Dim i As Integer

            NaplnBS("regPokoje", bsPokoje)
            NaplnBS("tblUbytovaciKniha", bsUK)
            NaplnBS("tblObsazenost", bsObs)
            NaplnBS("tblPrepinace", bsPrepinace)
            NaplnBS("tblObjednavka", bsObj)
            NaplnBS("regCenikSluzby", bsCenik)
            NaplnBS("tblZakaznik", bsZak)


            ' NASTAVENÍ FILTRU UBYTOVACÍ KNIHY V BINDINGSOURCE
            Call ApplyDateRangeFilterToBS(bsUK, DOd, DDo, False)


            ' Nastavení ProgressBar
            My.Forms.UbytovaciKnihaNastaveni.ProgressBar1.Visible = True
            My.Forms.UbytovaciKnihaNastaveni.Label4.Visible = True
            My.Forms.UbytovaciKnihaNastaveni.Label5.Visible = False


            ' VYMAZÁNÍ ZRUŠENÉ OBJEDNÁVKY Z UBYTOVACÍ KNIHY
            My.Forms.UbytovaciKnihaNastaveni.ProgressBar1.Maximum = bsUK.Count
            My.Forms.UbytovaciKnihaNastaveni.Label5.Text = bsUK.Count & " záznamů"
            My.Forms.UbytovaciKnihaNastaveni.Label5.Refresh()
            My.Forms.UbytovaciKnihaNastaveni.Label4.Text = "Vymazání zrušených objednávek"
            My.Forms.UbytovaciKnihaNastaveni.Label4.Refresh()
            My.Forms.UbytovaciKnihaNastaveni.ProgressBar1.Value = 0

            'Threading.Thread.Sleep(500)

            Call SubDoplneniIDZakaznika()

            For i = 1 To bsUK.Count

                If IsDBNull(bsUK.Current("ID_Objednavka")) Then
                    MsgBox("V UK v řádku " & bsUK.Current("ID") & " není uvedeno ID objednávky.", MsgBoxStyle.Critical, "Kontrola UK")
                End If

                strFilter = "ID=" & bsUK.Current("ID_Objednavka")
                bsObj.Filter = strFilter

                If IsDBNull(bsUK.Current("ID_Zakaznik")) Then
                    'MsgBox("V UK v řádku " & bsUK.Current("ID") & " není uvedeno ID zákazníka.", MsgBoxStyle.Critical, "Kontrola UK")
                    'Call SubDoplneniIDZakaznika()
                End If


                If bsObj.Count = 0 OrElse (Not IsDBNull(bsObj.Current("Zruseno")) AndAlso bsObj.Current("Zruseno") = True) Then
                    strObj = bsUK.Current("ID_Objednavka")
                    strZak = bsUK.Current("ID_Zakaznik")

                    If strZak > 0 Then
                        strJmenoLog = fncJmenoZakaznika(strZak)
                    Else
                        strJmenoLog = ""
                    End If

                    Call subLog("UBYTOVACÍ KNIHA zrušení záznamu " & strJmenoLog & " (" & bsUK.Current("DatumOd") & " - " & bsUK.Current("DatumDo") & ")", strObj, strZak)
                    Call subCopyToDiskGoogle()
                    strPocetOpravenychZaznamu += 1
                    bsUK.RemoveCurrent()
                    bsUK.MoveNext()
                End If

                'My.Forms.UbytovaciKnihaNastaveni.ProgressBar1.Value = My.Forms.UbytovaciKnihaNastaveni.ProgressBar1.Value + 1

                My.Forms.UbytovaciKnihaNastaveni.ProgressBar1.Value = i

                bsUK.MoveNext()

                Threading.Thread.Sleep(10)

            Next i

            bsUK.EndEdit()


            ' NASTAVENÍ FILTRU OBJEDNÁVEK
            Call ApplyDateRangeFilterToBS(bsObj, DOd, DDo, True)


            ' KONTROLA A OPRAVA ČÍSLA BUDOVY V UBYTOVACÍ KNIZE

            My.Forms.UbytovaciKnihaNastaveni.ProgressBar1.Maximum = bsObj.Count
            My.Forms.UbytovaciKnihaNastaveni.Label5.Text = bsObj.Count & " záznamů"
            My.Forms.UbytovaciKnihaNastaveni.Label5.Refresh()
            My.Forms.UbytovaciKnihaNastaveni.Label4.Text = "Oprava čísla budovy"
            My.Forms.UbytovaciKnihaNastaveni.Label4.Refresh()
            My.Forms.UbytovaciKnihaNastaveni.ProgressBar1.Value = 0

            strPocetOpravenychZaznamu = 0

            For i = 1 To bsObj.Count

                PocetZaznamu += 1

                ' Načtení proměnných
                strObj = bsObj.Current("ID")
                strZak = bsObj.Current("ID_Zakaznik")
                strJmenoLog = fncJmenoZakaznika(strZak)

                strFilter = "ID_Objednavka=" & strObj
                bsUK.Filter = strFilter

                Select Case bsUK.Count
                    Case 0

                        Call SubDoplneniZaznamuDoUK()

                    Case 1
                        boolBudova1 = False
                        boolBudova2 = False
                        boolBudova3 = False

                        strFilter = "ID_Objednavka=" & strObj
                        bsObs.Filter = strFilter
                        For j As Integer = 1 To bsObs.Count
                            If bsObs.Current("ID_Budova") = 1 Then boolBudova1 = True
                            If bsObs.Current("ID_Budova") = 2 Then boolBudova2 = True
                            If bsObs.Current("ID_Budova") = 3 Then boolBudova3 = True
                        Next j

                        If boolBudova1 = True Then
                            If IsDBNull(bsUK.Current("ID_Budova")) Then bsUK.Current("ID_Budova") = 0
                            If bsUK.Current("ID_Budova") <> 1 Then
                                bsUK.Current("ID_Budova") = 1
                                bsUK.Current("Pokoje1") = " - aut"
                                strPocetOpravenychZaznamu += 1
                                Call subLog("UBYTOVACÍ KNIHA doplnění Budova 1 u " & strJmenoLog, strObj, strZak)
                                Call subCopyToDiskGoogle()
                            End If
                        End If

                        If boolBudova2 = True Then
                            If IsDBNull(bsUK.Current("ID_Budova")) Then bsUK.Current("ID_Budova") = 0
                            If bsUK.Current("ID_Budova") <> 2 Then
                                bsUK.Current("ID_Budova") = 2
                                bsUK.Current("Pokoje1") = " - aut"
                                strPocetOpravenychZaznamu += 1
                                Call subLog("UBYTOVACÍ KNIHA doplnění Budova 2 u " & strJmenoLog, strObj, strZak)
                                Call subCopyToDiskGoogle()
                            End If
                        End If

                        If boolBudova3 = True Then
                            If IsDBNull(bsUK.Current("ID_Budova")) Then bsUK.Current("ID_Budova") = 0
                            If bsUK.Current("ID_Budova") <> 3 Then
                                bsUK.Current("ID_Budova") = 3
                                bsUK.Current("Pokoje1") = " - aut"
                                strPocetOpravenychZaznamu += 1
                                Call subLog("UBYTOVACÍ KNIHA doplnění Budova 3 u " & strJmenoLog, strObj, strZak)
                                Call subCopyToDiskGoogle()
                            End If
                        End If

                        bsUK.EndEdit()

                    Case Else
                        boolBudova1 = False
                        boolBudova2 = False
                        boolBudova3 = False

                        strFilter = "ID_Objednavka=" & strObj
                        bsObs.Filter = strFilter

                        For j As Integer = 1 To bsObs.Count
                            If bsObs.Current("ID_Budova") = 1 Then boolBudova1 = True
                            If bsObs.Current("ID_Budova") = 2 Then boolBudova2 = True
                            If bsObs.Current("ID_Budova") = 3 Then boolBudova3 = True
                            bsObs.MoveNext()
                        Next j

                        For j As Integer = 1 To bsUK.Count

                            If bsUK.Current("ID_Zakaznik") = bsObj.Current("ID_Zakaznik") And bsUK.Current("ID_Budova") = 0 Then

                                If boolBudova1 = True Then
                                    If IsDBNull(bsUK.Current("ID_Budova")) Then bsUK.Current("ID_Budova") = 0
                                    If bsUK.Current("ID_Budova") <> 1 Then
                                            bsUK.Current("ID_Budova") = 1
                                            bsUK.Current("Pokoje1") = " - aut"
                                            strPocetOpravenychZaznamu += 1
                                        Call subLog("UBYTOVACÍ KNIHA doplnění Budova 1 u " & strJmenoLog, strObj, strZak)
                                        Call subCopyToDiskGoogle()
                                    End If
                                    End If

                                If boolBudova2 = True Then
                                    If IsDBNull(bsUK.Current("ID_Budova")) Then bsUK.Current("ID_Budova") = 0
                                    If bsUK.Current("ID_Budova") <> 2 Then
                                        bsUK.Current("ID_Budova") = 2
                                        bsUK.Current("Pokoje1") = " - aut"
                                        strPocetOpravenychZaznamu += 1
                                        Call subLog("UBYTOVACÍ KNIHA doplnění Budova 2 u " & strJmenoLog, strObj, strZak)
                                        Call subCopyToDiskGoogle()
                                    End If
                                End If

                                If boolBudova3 = True Then
                                    If IsDBNull(bsUK.Current("ID_Budova")) Then bsUK.Current("ID_Budova") = 0
                                    If bsUK.Current("ID_Budova") <> 3 Then
                                        bsUK.Current("ID_Budova") = 3
                                        bsUK.Current("Pokoje1") = " - aut"
                                        strPocetOpravenychZaznamu += 1
                                        Call subLog("UBYTOVACÍ KNIHA doplnění Budova 3 u " & strJmenoLog, strObj, strZak)
                                        Call subCopyToDiskGoogle()
                                    End If
                                End If

                            Else
                                'If boolBudova1 = True Then
                                '    Call SubDoplneniZaznamuDoUK()
                                '    strPocetOpravenychZaznamu += 1
                                '    Call subLog("UBYTOVACÍ KNIHA doplnění nového záznamu do UK s Budova 1 u " & strJmenoLog, strObj, strZak)
                                'End If

                                'If boolBudova2 = True Then
                                '    Call SubDoplneniZaznamuDoUK()
                                '    strPocetOpravenychZaznamu += 1
                                '    Call subLog("UBYTOVACÍ KNIHA doplnění nového záznamu do UK s Budova 2 u " & strJmenoLog, strObj, strZak)
                                'End If

                                'If boolBudova3 = True Then
                                '    Call SubDoplneniZaznamuDoUK()
                                '    strPocetOpravenychZaznamu += 1
                                '    Call subLog("UBYTOVACÍ KNIHA doplnění nového záznamu do UK s Budova 3 u " & strJmenoLog, strObj, strZak)
                                'End If

                            End If

                            bsUK.EndEdit()

                        Next

                End Select

                My.Forms.UbytovaciKnihaNastaveni.ProgressBar1.Value = My.Forms.UbytovaciKnihaNastaveni.ProgressBar1.Value + 1

                bsObj.MoveNext()

            Next i

            ' KONTROLA ZDA JE VE VŠECH ZÁZNAMECH UBYTOVACÍ KNIHY UVEDENA BUDOVA

            ' NASTAVENÍ FILTRU UBYTOVACÍ KNIHY V BINDINGSOURCE
            Call ApplyDateRangeFilterToBS(bsUK, DOd, DDo, False)

            strPocetZaznamu = bsUK.Count

            My.Forms.UbytovaciKnihaNastaveni.ProgressBar1.Maximum = bsUK.Count
            My.Forms.UbytovaciKnihaNastaveni.Label5.Text = bsUK.Count & " záznamů"
            My.Forms.UbytovaciKnihaNastaveni.Label5.Refresh()
            My.Forms.UbytovaciKnihaNastaveni.Label4.Text = "Kontrola zda je ve všech záznamech uvedena budova"
            My.Forms.UbytovaciKnihaNastaveni.Label4.Refresh()
            My.Forms.UbytovaciKnihaNastaveni.ProgressBar1.Value = 0

            'Threading.Thread.Sleep(500)

            for j as integer = 1 To bsUK.Count

                If bsUK.Current("ID_Budova") = 0 Then
                    strObj = bsUK.Current("ID_Objednavka")
                    strZak = bsUK.Current("ID_Zakaznik")
                    If strZak > 0 Then
                        strJmenoLog = fncJmenoZakaznika(strZak)
                    Else
                        strJmenoLog = ""
                    End If

                    Call subLog("UBYTOVACÍ KNIHA není uvedeno číslo budovy u " & strJmenoLog, strObj, strZak)
                    Call subCopyToDiskGoogle()

                    strPocetOpravenychZaznamu += 1
                End If

                My.Forms.UbytovaciKnihaNastaveni.ProgressBar1.Value = My.Forms.UbytovaciKnihaNastaveni.ProgressBar1.Value + 1

                Threading.Thread.Sleep(10)

            Next j

            UlozZmenyBS("regPokoje", bsPokoje)
            UlozZmenyBS("tblUbytovaciKniha", bsUK)
            UlozZmenyBS("tblObsazenost", bsObs)
            UlozZmenyBS("tblPrepinace", bsPrepinace)
            UlozZmenyBS("tblObjednavka", bsObj)
            UlozZmenyBS("regCenikSluzby", bsCenik)
            UlozZmenyBS("tblZakaznik", bsZak)


            ' Zkopírování databáze do hlavního úložiště dat
            Call subCopyToDiskGoogle()


            ' Ukončení ProgressBar
            My.Forms.UbytovaciKnihaNastaveni.ProgressBar1.Visible = False
            My.Forms.UbytovaciKnihaNastaveni.Label4.Visible = False
            My.Forms.UbytovaciKnihaNastaveni.Label5.Visible = False

            If strPocetOpravenychZaznamu > 0 Then
                Call subLog("UBYTOVACÍ KNIHA Zkontrolováno celkem " & strPocetZaznamu & " záznamů ", "", "")
                Call subCopyToDiskGoogle()
                MsgBox("Zkontrolováno celkem " & strPocetZaznamu & " záznamů v Ubytovací knize." & vbCrLf & "Opraveno " & strPocetOpravenychZaznamu & " záznamů (viz záznam logů).", MsgBoxStyle.Information, "Kontrola Ubytovací knihy")
            Else
                Call subLog("UBYTOVACÍ KNIHA Zkontrolováno celkem " & strPocetZaznamu & " záznamů, opraveno " & strPocetOpravenychZaznamu & " záznamů.", "", "")
                Call subCopyToDiskGoogle()
                MsgBox("Zkontrolováno celkem " & strPocetZaznamu & " záznamů v Ubytovací knize." & vbCrLf & "Opraveno " & strPocetOpravenychZaznamu & " záznamů.", MsgBoxStyle.Information, "Kontrola Ubytovací knihy")
            End If

        Catch ex As Exception
            MsgBox(ex.Message & " - " & strJmenoLog, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub


    Public Sub SubDoplneniZaznamuDoUK()

        ' NAČTENÍ POPLATKU Z POBYTU
        strFilter = "NazevSluzby Like 'Poplatek za pobyt*'"
        bsCenik.Filter = strFilter

        If bsCenik.Count > 0 Then
            PoplatekCena = bsCenik.Current("Cena")
        Else
            PoplatekCena = 0
            MsgBox("Nebyla nalezena sazba za Poplatek z pobytu.", MsgBoxStyle.Exclamation, "Systémová zpráva")
        End If


        ' POČET NOCÍ
        dt1 = bsObj.Current("DatumOd")
        dt2 = bsObj.Current("DatumDo")
        ts = dt2 - dt1
        PocetNoci = ts.TotalDays

        boolBudova1 = False
        boolBudova2 = False
        boolBudova3 = False


        strFilter = "ID_Objednavka=" & strObj
        bsObs.Filter = strFilter
        for j as integer = 1 To bsObs.Count
            If bsObs.Current("ID_Budova") = 1 Then boolBudova1 = True
            If bsObs.Current("ID_Budova") = 2 Then boolBudova2 = True
            If bsObs.Current("ID_Budova") = 3 Then boolBudova3 = True
            bsObs.MoveNext()
        Next j

        If boolBudova1 = True Then
            bsUK.AddNew()
            bsUK.Current("ID_Objednavka") = bsObj.Current("ID")
            bsUK.Current("ID_Zakaznik") = bsObj.Current("ID_Zakaznik")
            bsUK.Current("DatumOd") = bsObj.Current("DatumOd")
            bsUK.Current("DatumDo") = bsObj.Current("DatumDo")

            strFilter = "ID=" & strZak
            bsZak.Filter = strFilter
            bsUK.Current("Prijmeni") = bsZak.Current("Prijmeni")
            bsUK.Current("Jmeno") = bsZak.Current("Jmeno")
            bsUK.Current("DatumNarozeni") = bsZak.Current("DatumNarozeni")
            bsUK.Current("CisloOP") = bsZak.Current("CisloOP")
            bsUK.Current("Ulice") = bsZak.Current("Ulice")
            bsUK.Current("Mesto") = bsZak.Current("Mesto")
            bsUK.Current("PSC") = bsZak.Current("PSC")
            bsUK.Current("ID_Zeme") = bsZak.Current("ID_Zeme")
            bsUK.Current("ID_Budova") = 1
            bsUK.Current("Poplatek") = PocetNoci * PoplatekCena

            bsUK.EndEdit()
            strPocetOpravenychZaznamu += 1
            Call subLog("UBYTOVACÍ KNIHA doplnění záznamu do UK s nastavením Budova=1 u " & strJmenoLog, strObj, strZak)
            Call subCopyToDiskGoogle()
        End If

        If boolBudova2 = True Then
            bsUK.AddNew()
            bsUK.Current("ID_Objednavka") = bsObj.Current("ID")
            bsUK.Current("ID_Zakaznik") = bsObj.Current("ID_Zakaznik")
            bsUK.Current("DatumOd") = bsObj.Current("DatumOd")
            bsUK.Current("DatumDo") = bsObj.Current("DatumDo")

            strFilter = "ID=" & strZak
            bsZak.Filter = strFilter
            bsUK.Current("Prijmeni") = bsZak.Current("Prijmeni")
            bsUK.Current("Jmeno") = bsZak.Current("Jmeno")
            bsUK.Current("DatumNarozeni") = bsZak.Current("DatumNarozeni")
            bsUK.Current("CisloOP") = bsZak.Current("CisloOP")
            bsUK.Current("Ulice") = bsZak.Current("Ulice")
            bsUK.Current("Mesto") = bsZak.Current("Mesto")
            bsUK.Current("PSC") = bsZak.Current("PSC")
            bsUK.Current("ID_Zeme") = bsZak.Current("ID_Zeme")
            bsUK.Current("ID_Budova") = 2
            bsUK.Current("Poplatek") = PocetNoci * PoplatekCena
            bsUK.EndEdit()
            strPocetOpravenychZaznamu += 1
            Call subLog("UBYTOVACÍ KNIHA doplnění záznamu do UK s nastavením Budova=2 u " & strJmenoLog, strObj, strZak)
            Call subCopyToDiskGoogle()
        End If

        If boolBudova3 = True Then
            bsUK.AddNew()
            bsUK.Current("ID_Objednavka") = bsObj.Current("ID")
            bsUK.Current("ID_Zakaznik") = bsObj.Current("ID_Zakaznik")
            bsUK.Current("DatumOd") = bsObj.Current("DatumOd")
            bsUK.Current("DatumDo") = bsObj.Current("DatumDo")

            strFilter = "ID=" & strZak
            bsZak.Filter = strFilter
            bsUK.Current("Prijmeni") = bsZak.Current("Prijmeni")
            bsUK.Current("Jmeno") = bsZak.Current("Jmeno")
            bsUK.Current("DatumNarozeni") = bsZak.Current("DatumNarozeni")
            bsUK.Current("CisloOP") = bsZak.Current("CisloOP")
            bsUK.Current("Ulice") = bsZak.Current("Ulice")
            bsUK.Current("Mesto") = bsZak.Current("Mesto")
            bsUK.Current("PSC") = bsZak.Current("PSC")
            bsUK.Current("ID_Zeme") = bsZak.Current("ID_Zeme")
            bsUK.Current("ID_Budova") = 3
            bsUK.Current("Poplatek") = PocetNoci * PoplatekCena
            bsUK.EndEdit()
            strPocetOpravenychZaznamu += 1
            Call subLog("UBYTOVACÍ KNIHA doplnění záznamu do UK s nastavením Budova=3 u " & strJmenoLog, strObj, strZak)
            Call subCopyToDiskGoogle()
        End If

        bsUK.EndEdit()

    End Sub

End Module
