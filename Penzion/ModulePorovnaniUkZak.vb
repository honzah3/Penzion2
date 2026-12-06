Module ModulePorovnaniUkZak
    Private strPrijmeni As String
    Private strJmeno As String
    Private strMesto As String

    Public Sub subPorovnaniUkZak(ByVal KontrolaServis As Boolean)

        Try

            Dim strFilter As String
            Dim strDatFltOd As Date
            Dim strDatFltDo As Date

            Dim cn As New ADODB.Connection
            Dim rsUK As New ADODB.Recordset
            'Dim rsZak As New ADODB.Recordset
            'Dim rsObj As New ADODB.Recordset
            Dim rsPrep As New ADODB.Recordset
            Dim rsPorovnani As New ADODB.Recordset

            Dim strRokOd As Integer = 0
            Dim strRokDo As Integer = 0

            strZkontrolovanoUK = 0

            cn.Open(con)
            rsUK.Open("tblUbytovaciKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsPrep.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsPorovnani.Open("tblPorovnani", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)


            ' Přepíná kontrolu ---
            ' True = kontrola z okna Servis (dle nastavení v Přepínače),
            ' False = kontrola z okna Služby (dle nastaveného datumu)
            If KontrolaServis = True Then
                ' Výběr z tabulky UbytovacíKniha od roku pxx2 - pxx3 do současnosti (pxx3=0 znamená vše) 
                If rsPrep.Fields("pxx3").Value > 0 Then

                    strRokOd = DateAndTime.Year(rsPrep.Fields("pxx2").Value) - rsPrep.Fields("pxx3").Value + 1
                    strDatFltOd = DateSerial(strRokOd, 1, 1)
                    strRokDo = DateAndTime.Year(rsPrep.Fields("pxx2").Value)
                    strDatFltDo = DateSerial(strRokDo, 12, 31)

                Else

                    If MsgBox("Opravdu chceš porovnat vše?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Porovnání UK a Zak") = MsgBoxResult.No Then Exit Sub

                    strRokOd = 2010
                    strDatFltOd = DateSerial(strRokOd, 1, 1)
                    strRokDo = DateAndTime.Year(rsPrep.Fields("pxx2").Value)
                    strDatFltDo = DateSerial(strRokDo, 12, 31)

                End If

            Else

                strRok = DateAndTime.Year(rsPrep.Fields("pxx2").Value) - rsPrep.Fields("pxx3").Value + 1
                strDatFltOd = DOd
                strDatFltDo = DDo

            End If


            strFilter = "(" & "DatumOd>=#" & strDatFltOd & "# AND " & "DatumOd<=#" & strDatFltDo & "#)" _
                           & " OR " _
                           & "(" & "DatumDo>=#" & strDatFltOd & "# AND " & "DatumDo<=#" & strDatFltDo & "#)" _
                           & " OR " _
                           & "(" & "DatumOd<=#" & strDatFltOd & "# AND " & "DatumDo>=#" & strDatFltDo & "#)" _
                           & " OR " _
                           & "(" & "DatumOd>=#" & strDatFltOd & "# AND " & "DatumDo<=#" & strDatFltDo & "#)"
            rsUK.Filter = strFilter

            ' Výmaz tabulky Porovnani
            Do While Not rsPorovnani.BOF And Not rsPorovnani.EOF
                rsPorovnani.Delete()
                rsPorovnani.MoveNext()
            Loop

            ' Nastavení Progress Bar
            ' i = počet záznamů v Ubytovací knize
            Dim i As Integer = rsUK.RecordCount

            My.Forms.Servis.ProgressBar1.Maximum = i
            My.Forms.Servis.ProgressBar1.Value = 0
            My.Forms.Servis.ProgressBar1.Visible = True

            My.Forms.KontrolaDat.ProgressBar2.Maximum = i
            My.Forms.KontrolaDat.ProgressBar2.Value = 0
            My.Forms.KontrolaDat.ProgressBar2.Visible = True
            My.Forms.KontrolaDat.LabelProgress.Text = "Porovnání evidence osob v tabulkách UK a Zakaznik"
            My.Forms.KontrolaDat.LabelProgress.Visible = True
            My.Forms.KontrolaDat.LabelProgress.Refresh()


            ' Porovnání UK a ZAK
            Do While Not rsUK.BOF And Not rsUK.EOF

                If IsDBNull(rsUK.Fields("DatumOd").Value) Or IsDBNull(rsUK.Fields("Prijmeni").Value) Then

                    ' Kontrola a odstranění prázdných záznamů 
                    Call subLog("UBYTOVACÍ KNIHA - odstraněn prázdný záznam  ID=" & rsUK.Fields("ID").Value, strObj, strZak)
                    Call subCopyToDiskGoogle()
                    rsUK.Delete()

                Else

                    ' Porovnání UK a Zak podle stanoveného počtu roků
                    If strRok <> 1111 Then
                        If rsPrep.Fields("pxx3").Value = 0 Then
                            ' Všechny roky
                            Call subProceduraPorovnani(rsUK.Fields("ID").Value)
                            strZkontrolovanoUK = strZkontrolovanoUK + 1
                        Else
                            ' Roky od strRok do Dnes 
                            If Year(rsUK.Fields("DatumOd").Value) >= strRok Then
                                'If rsUK.Fields("ID").Value >= 5290 Then
                                '    MsgBox("Záznamy od ID=" & rsUK.Fields("ID").Value & " budou porovnávány.", MsgBoxStyle.Information, "Porovnání UK a Zak")
                                'End If
                                Call subProceduraPorovnani(rsUK.Fields("ID").Value)
                                    strZkontrolovanoUK = strZkontrolovanoUK + 1
                                End If
                            End If

                    Else

                        ' Všechny roky
                        Call subProceduraPorovnani(rsUK.Fields("ID").Value)
                            strZkontrolovanoUK = strZkontrolovanoUK + 1

                    End If

                End If

                    My.Forms.Servis.ProgressBar1.Value = My.Forms.Servis.ProgressBar1.Value + 1
                    My.Forms.KontrolaDat.ProgressBar2.Value = My.Forms.KontrolaDat.ProgressBar2.Value + 1

                    rsUK.MoveNext()

                Loop


                My.Forms.Servis.ProgressBar1.Visible = False

            My.Forms.KontrolaDat.ProgressBar2.Visible = False
            My.Forms.KontrolaDat.LabelProgress.Visible = False

            rsPrep.Fields("pxx2").Value = DateAndTime.Now
            rsPrep.Update()

            rsUK.Close()
            rsPrep.Close()
            rsPorovnani.Close()
            cn.Close()


            ' Doplnění ID zákazníka
            Call SubDoplneniIDZakaznika()

            ' Zobrazení protokolu o kontrole porovnání UK a Zak
            cn.Open(con)
            rsPorovnani.Open("tblPorovnani", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            If rsPorovnani.RecordCount > 0 Then My.Forms.Porovnani.Show()

            rsPorovnani.Close()
            cn.Close()


        Catch ex As Exception
            'My.Forms.KontrolniSestavy.ProgressBar1.Visible = False
            'My.Forms.KontrolniSestavy.LabelPorovnani.Visible = False
            'My.Forms.KontrolniSestavy.LabelRok.Visible = False

            MsgBox("Chyba v UK" & vbCrLf & ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try


    End Sub

    Public Sub subDoplneniUKdoZak()

        Try

            If MsgBox("Chceš opravdu zapsat data z Ubytovací knihy Do Zákazníků?", 33, "Zápis dat z UK") = MsgBoxResult.Cancel Then Exit Sub

            Dim cn As New ADODB.Connection
            Dim rsZak As New ADODB.Recordset
            Dim rsPorovnani As New ADODB.Recordset

            cn.Open(con)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsPorovnani.Open("tblPorovnani", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            Dim strPocetZaznamu As Integer = rsPorovnani.RecordCount

            If strPocetZaznamu = 0 Then
                MsgBox("V Ubytovací knize nejsou žádné záznamy k doplnění do Zákazníků?", 33, "Zápis dat z UK")
                Exit Sub
            End If

            Call subLog("UBYTOVACÍ KNIHA - Z UK do evidence Zákazníků doplněno " & strPocetZaznamu & " záznamů.", "", "")
            Call subCopyToDiskGoogle()

            Do While Not rsPorovnani.BOF And Not rsPorovnani.EOF
                rsZak.AddNew()
                rsZak.Fields("Prijmeni").Value = rsPorovnani.Fields("Prijmeni").Value
                rsZak.Fields("Jmeno").Value = rsPorovnani.Fields("Jmeno").Value

                rsZak.Fields("Mesto").Value = rsPorovnani.Fields("Mesto").Value
                rsZak.Fields("CisloOP").Value = rsPorovnani.Fields("CisloOP").Value
                rsZak.Fields("DatumNarozeni").Value = rsPorovnani.Fields("DatumNarozeni").Value
                rsZak.Fields("ID_Zeme").Value = rsPorovnani.Fields("ID_Zeme").Value
                rsZak.Fields("Ulice").Value = rsPorovnani.Fields("Ulice").Value
                rsZak.Fields("PSC").Value = rsPorovnani.Fields("PSC").Value
                rsZak.Fields("Poznamka").Value = rsPorovnani.Fields("Poznamka").Value
                rsZak.Fields("PrijmeniNoDia").Value = rsPorovnani.Fields("PrijmeniNoDia").Value
                rsZak.Fields("Varovani").Value = rsPorovnani.Fields("Varovani").Value

                rsZak.Update()

                Call subLog("ZÁKAZNÍK - Z UK do evidence Zákazníků doplněno: " & rsPorovnani.Fields("Prijmeni").Value & "  " & rsPorovnani.Fields("Jmeno").Value, "", "")
                Call subCopyToDiskGoogle()

                rsPorovnani.MoveNext()
            Loop

            MsgBox("Doplnění dat z Ubytovací knihy Do Zákazníků proběhlo úspěšně." & vbCrLf & "Bylo doplněno " & strPocetZaznamu & " záznamů.", MsgBoxStyle.Information, "Systémová zpráva")


            rsPorovnani.MoveFirst()

            Do While Not rsPorovnani.BOF And Not rsPorovnani.EOF
                rsPorovnani.Delete()
                rsPorovnani.MoveNext()
            Loop

            Dim PocetRadku As Integer = My.Forms.Porovnani.TblPorovnaniDataGridView.Rows.Count
            For i As Integer = 0 To PocetRadku - 1
                My.Forms.Porovnani.TblPorovnaniDataGridView.Rows.Remove(My.Forms.Porovnani.TblPorovnaniDataGridView.CurrentRow)
            Next i


            If rsPorovnani.RecordCount = 0 Then
                My.Forms.Porovnani.ButtonDoplneni.Enabled = False
            End If

            rsZak.Close()
            rsPorovnani.Close()
            cn.Close()


        Catch ex As Exception
            MsgBox("Doplnění dat z Ubytovací knihy Do Zákazníků nebylo úspěšné!." & vbCrLf & ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub subProceduraPorovnani(ByVal ID_UK As Integer)

        ' Naplnění tabulky Porovnani

        Try
            Dim IDZakaznika As Integer = 0
            Dim strFilter As String
            Dim strZakaznikObjednatel As String = ""

            Dim cn As New ADODB.Connection
            Dim rsUK As New ADODB.Recordset
            Dim rsZak As New ADODB.Recordset
            Dim rsObj As New ADODB.Recordset
            Dim rsPorovnani As New ADODB.Recordset

            cn.Open(con)
            rsUK.Open("tblUbytovaciKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsPorovnani.Open("tblPorovnani", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "ID=" & ID_UK
            rsUK.Filter = strFilter

            ' Načtení ID a jména zákazníka, města a poznámky
            If IsDBNull(rsUK.Fields("ID_Zakaznik").Value) Then
                IDZakaznika = 0
            Else
                IDZakaznika = rsUK.Fields("ID_Zakaznik").Value
            End If

            strPrijmeni = rsUK.Fields("Prijmeni").Value

            If IsDBNull(rsUK.Fields("Jmeno").Value) Or IsNothing(rsUK.Fields("Jmeno").Value) Then
                strJmeno = ""
            Else
                strJmeno = rsUK.Fields("Jmeno").Value
            End If

            If IsDBNull(rsUK.Fields("Mesto").Value) Or IsNothing(rsUK.Fields("Mesto").Value) Then
                strMesto = ""
            Else
                strMesto = rsUK.Fields("Mesto").Value
            End If

            ' Načtení informace do Poznámka
            strFilter = "ID=" & rsUK.Fields("ID_Objednavka").Value
            rsObj.Filter = strFilter

            ' Vyhledání jména ZakaznikObjednatel
            If Not rsObj.BOF And Not rsObj.EOF Then
                strFilter = "ID=" & rsObj.Fields("ID_Zakaznik").Value
                rsZak.Filter = strFilter
                strZakaznikObjednatel = rsZak.Fields("Prijmeni").Value
                If Not IsDBNull(rsZak.Fields("Jmeno").Value) Then
                    strZakaznikObjednatel = strZakaznikObjednatel & " " & rsZak.Fields("Jmeno").Value
                End If

                strVarovani = rsZak.Fields("Varovani").Value

                If strVarovani = True Then
                    strPoznamka = "Doplněno z Ubytovací knihy. Objednávka č. " & rsObj.Fields("ID").Value & ", PROBLÉMOVÝ ZÁKAZNÍK:   " & rsObj.Fields("ID_Zakaznik").Value & " - " & strZakaznikObjednatel
                Else
                    strPoznamka = "Doplněno z Ubytovací knihy. Objednávka č. " & rsObj.Fields("ID").Value & ", Zákazník: " & rsObj.Fields("ID_Zakaznik").Value & " - " & strZakaznikObjednatel
                End If
            End If

            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' Porovnání záznamu v UK a Zak, chybějící doplnit do Porovnani
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            If IDZakaznika = 0 Or IsDBNull(IDZakaznika) Then
                'strFilter = "Prijmeni='" & strPrijmeni & "' AND " & "Jmeno='" & strJmeno & "'"

                strFilter = "Prijmeni='" & strPrijmeni & "'"
                If strJmeno <> "" Then
                    strFilter = strFilter & " AND " & "Jmeno='" & strJmeno & "'"
                End If

                'MsgBox("V ubytovací knize není uvedeno ID zákazníka u záznamu " & strPrijmeni & " " & strJmeno & "(ID_UK=" & ID_UK & ")" & vbCrLf & "Záznam bude porovnán podle jména a příjmení.", MsgBoxStyle.Information, "Porovnání UK a Zak")
                Call subLog("UBYTOVACÍ KNIHA - v záznamu ID_UK=" & ID_UK & " není uvedeno ID zákazníka. Záznam bude porovnán podle jména a příjmení.", "", "")
                Call subCopyToDiskGoogle()

            Else

                strFilter = "ID=" & IDZakaznika

            End If

            rsZak.Filter = strFilter

                ' Do tabulky Porovnani zapsat záznam z UK, který ještě není v Zakaznik
                If rsZak.RecordCount = 0 Then

                ' Nezapisovat duplicitní záznam
                rsPorovnani.Filter = strFilter

                If rsPorovnani.RecordCount = 0 Then
                    rsPorovnani.AddNew()
                    rsPorovnani.Fields("Prijmeni").Value = strPrijmeni
                    rsPorovnani.Fields("Jmeno").Value = strJmeno
                    rsPorovnani.Fields("Mesto").Value = strMesto
                    rsPorovnani.Fields("CisloOP").Value = rsUK.Fields("CisloOP").Value
                    rsPorovnani.Fields("DatumNarozeni").Value = rsUK.Fields("DatumNarozeni").Value
                    rsPorovnani.Fields("ID_Zeme").Value = rsUK.Fields("ID_Zeme").Value
                    rsPorovnani.Fields("Ulice").Value = rsUK.Fields("Ulice").Value
                    rsPorovnani.Fields("PSC").Value = rsUK.Fields("PSC").Value
                    rsPorovnani.Fields("Poznamka").Value = strPoznamka
                    rsPorovnani.Fields("PrijmeniNoDia").Value = RemoveDiacritic(strPrijmeni)

                    If strVarovani = True Then
                        rsPorovnani.Fields("Varovani").Value = True
                    Else
                        rsPorovnani.Fields("Varovani").Value = False
                    End If

                    rsPorovnani.Update()
                End If

            End If

            rsUK.Close()
            rsZak.Close()
            rsObj.Close()
            rsPorovnani.Close()
            cn.Close()


        Catch ex As Exception
            MsgBox(strPrijmeni & " " & strJmeno & vbCrLf & ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try


    End Sub

    Public Sub SubDoplneniIDZakaznika()

        Try

            ' Doplnění ID zákazníka z tbl Zakaznik do tbl UK, pokud existuje. Jinak bude v Ubytovací knize ID_Zakaznik=0
            Dim strFilter As String = ""

            Dim cn As New ADODB.Connection
            Dim rsUK As New ADODB.Recordset
            Dim rsZak As New ADODB.Recordset

            cn.Open(con)
            rsUK.Open("tblUbytovaciKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            While Not rsUK.BOF And Not rsUK.EOF

                ' Odstranění Null a doplnění číslice 0
                If IsDBNull(rsUK.Fields("ID_Zakaznik").Value) Or IsNothing(rsUK.Fields("ID_Zakaznik").Value) Then
                    rsUK.Fields("ID_Zakaznik").Value = 0
                    rsUK.Update()
                End If

                ' Vyhledání zákazníka a načtení ID
                If rsUK.Fields("ID_Zakaznik").Value = 0 Or IsDBNull(rsUK.Fields("ID_Zakaznik").Value) Or IsNothing(rsUK.Fields("ID_Zakaznik").Value) Then

                    strFilter = "Prijmeni='" & rsUK.Fields("Prijmeni").Value & "' AND " & "Jmeno='" & rsUK.Fields("Jmeno").Value & "'"
                    rsZak.Filter = strFilter

                    If Not rsZak.BOF And Not rsZak.EOF Then
                        If Not IsDBNull(rsZak.Fields("ID").Value) Then
                            Dim idZak As Integer = rsZak.Fields("ID").Value
                            rsUK.Fields("ID_Zakaznik").Value = rsZak.Fields("ID").Value
                            rsUK.Update()
                            Call subLog("UBYTOVACÍ KNIHA - doplnění ID Zákazníka:  " & rsUK.Fields("Prijmeni").Value & " " & rsUK.Fields("Jmeno").Value, "", idZak)
                            Call subCopyToDiskGoogle()
                        Else
                            Call subLog("UBYTOVACÍ KNIHA - nemohlo být doplněno ID Zákazníka v záznamu " & rsUK.Fields("ID").Value, "", "")
                            Call subCopyToDiskGoogle()
                        End If
                    End If

                End If

                rsUK.MoveNext()

            End While

            rsUK.Close()
            rsZak.Close()
            cn.Close()


        Catch ex As Exception
            MsgBox(strPrijmeni & " " & strJmeno & vbCrLf & ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub subDoplneniZaznamuzUKdoZak(ByVal IDObj As Integer, ByVal Prijmeni As String, ByVal Jmeno As String, ByVal RowIndex As Integer)
        Try

            Dim strFilter As String = ""
            Dim strZakaznikObjednatel As String = ""

            Dim cn As New ADODB.Connection
            'Dim rsUK As New ADODB.Recordset
            Dim rsZak As New ADODB.Recordset
            Dim rsObj As New ADODB.Recordset

            cn.Open(con)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)


            strFilter = "ID=" & IDObj
            rsObj.Filter = strFilter

            ' Načtení informace do Poznámka

            ' Vyhledání jména ZakaznikObjednatel
            If Not rsObj.BOF And Not rsObj.EOF Then

                strFilter = "ID=" & rsObj.Fields("ID_Zakaznik").Value

                rsZak.Filter = strFilter

                strZakaznikObjednatel = rsZak.Fields("Prijmeni").Value

                If Not IsDBNull(rsZak.Fields("Jmeno").Value) Then
                    strZakaznikObjednatel = strZakaznikObjednatel & " " & rsZak.Fields("Jmeno").Value
                End If

                strVarovani = rsZak.Fields("Varovani").Value

                If strVarovani = True Then
                    strPoznamka = "Doplněno z Ubytovací knihy. Objednávka č. " & rsObj.Fields("ID").Value & ", PROBLÉMOVÝ ZÁKAZNÍK: " & rsObj.Fields("ID_Zakaznik").Value & " - " & strZakaznikObjednatel
                Else
                    strPoznamka = "Doplněno z Ubytovací knihy. Objednávka č. " & rsObj.Fields("ID").Value & ", Zákazník: " & rsObj.Fields("ID_Zakaznik").Value & " - " & strZakaznikObjednatel

                End If

            End If

            ' Doplnění ID Zákazníka, když existuje. Když neexistuje tak nic

            strFilter = "Prijmeni='" & Prijmeni & "' AND " & "Jmeno='" & Jmeno & "'"

            rsZak.Filter = strFilter
            Dim strPocetZaznamu As Integer = rsZak.RecordCount
            Dim bolZakazniExist As Boolean

            ' Doplnění ID zákazníka do Ubytovací knihy, pokud existuje v Zakaznik
            If strPocetZaznamu > 0 Then
                If Not IsDBNull(rsZak.Fields("ID").Value) Then
                    bolZakazniExist = True
                    My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView("IDZakaznik", RowIndex).Value = rsZak.Fields("ID").Value
                Else
                    bolZakazniExist = False
                End If
            Else
                bolZakazniExist = False
            End If


            ' Zápis z UK do Zak

            If bolZakazniExist = False And Prijmeni <> "" And Not IsDBNull(Prijmeni) Then
                rsZak.AddNew()
                rsZak.Fields("Prijmeni").Value = My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView("Prijmeni", RowIndex).Value

                If IsDBNull(My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView("Jmeno", RowIndex).Value) Then
                    rsZak.Fields("Jmeno").Value = ""
                Else
                    rsZak.Fields("Jmeno").Value = My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView("Jmeno", RowIndex).Value
                End If

                If IsDBNull(My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView("OP", RowIndex).Value) Then
                    rsZak.Fields("CisloOP").Value = ""
                Else
                    rsZak.Fields("CisloOP").Value = My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView("OP", RowIndex).Value
                End If

                If IsDBNull(My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView("DatumNarozeni", RowIndex).Value) Then
                    rsZak.Fields("DatumNarozeni").Value = ""
                Else
                    rsZak.Fields("DatumNarozeni").Value = My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView("DatumNarozeni", RowIndex).Value
                End If

                If IsDBNull(My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView("Ulice", RowIndex).Value) Then
                    rsZak.Fields("Ulice").Value = ""
                Else
                    rsZak.Fields("Ulice").Value = My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView("Ulice", RowIndex).Value
                End If

                If IsDBNull(My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView("Mesto", RowIndex).Value) Then
                    rsZak.Fields("Mesto").Value = ""
                Else
                    rsZak.Fields("Mesto").Value = My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView("Mesto", RowIndex).Value
                End If

                If IsDBNull(My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView("PSC", RowIndex).Value) Then
                    rsZak.Fields("PSC").Value = ""
                Else
                    rsZak.Fields("PSC").Value = My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView("PSC", RowIndex).Value
                End If

                If IsDBNull(My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView("Zeme", RowIndex).Value) Then
                    rsZak.Fields("ID_Zeme").Value = 0
                Else
                    rsZak.Fields("ID_Zeme").Value = My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView("Zeme", RowIndex).Value
                End If

                rsZak.Fields("PrijmeniNoDia").Value = RemoveDiacritic(Prijmeni)

                rsZak.Fields("Poznamka").Value = strPoznamka

                If strVarovani = True Then
                    rsZak.Fields("Varovani").Value = True
                Else
                    rsZak.Fields("Varovani").Value = False
                End If

                rsZak.Update()

                Call subLog("UBYTOVACÍ KNIHA - z UK do evidence Zákazníků doplněno:  " & Prijmeni & " " & Jmeno, IDObj, "")
                Call subLog("ZÁKAZNÍK - z UK do evidence Zákazníků doplněno:  " & Prijmeni & " " & Jmeno, IDObj, "")
                Call subCopyToDiskGoogle()
            End If

            rsObj.Close()
            rsZak.Close()
            cn.Close()


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub



End Module
