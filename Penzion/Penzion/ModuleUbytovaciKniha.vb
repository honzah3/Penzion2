Module ModuleUbytovaciKniha

    Private strFilter As String = ""
    Private strIDObjednavky As Integer = 0      ' proměnná pro subKontrolaBudova
    Private strIDZakaznika As Integer = 0      ' proměnná pro subKontrolaBudova
    Private strCisloObjednavkyPoplatek As Integer = 0
    Private UKBudova1 As Boolean = False
    Private UKBudova2 As Boolean = False
    Private UKBudova3 As Boolean = False

    Public Sub SubVycisteniUbytovaciKniha(ByVal HlaseniBezZavad As Boolean)

        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        ' Porovnávají se záznamy v Ubytovací knize a v evidenci Objednávek.
        ' Když se zruší ubytování v Objednávce anebo neexistuje odpovídající záznam v Objednávce, vymaže se  záznam z Ubytovací knihy
        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''


        ' Oprava tabulky tblUbytovaciKniha
        Try

            Dim strDatFltOd As Date
            Dim strDatFltDo As Date
            Dim strRokOd As Integer = 0
            Dim strRokDo As Integer = 0

            Dim cn As New ADODB.Connection
            Dim rsUK As New ADODB.Recordset
            Dim rsObj As New ADODB.Recordset
            Dim rsPrep As New ADODB.Recordset

            Dim strRecordCountOBJ As Integer = 0
            Dim strRecordCountUK As Integer = 0
            strPocetSmazanychZaznamu = 0

            cn.Open(con)
            rsUK.Open("tblUbytovaciKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsPrep.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)



            'If DOd = #01/01/0001# Or DDo = #01/01/0001# Then

            '    ' žádný filtr, vyčistí se všechny záznamy v UK

            'Else

            '    strDatFltOd = DOd
            '    strDatFltDo = DDo
            '    strFilter = "(" & "DatumOd>=#" & strDatFltOd & "# AND " & "DatumOd<=#" & strDatFltDo & "#)" _
            '                & " OR " _
            '                & "(" & "DatumDo>=#" & strDatFltOd & "# AND " & "DatumDo<=#" & strDatFltDo & "#)" _
            '                & " OR " _
            '                & "(" & "DatumOd<=#" & strDatFltOd & "# AND " & "DatumDo>=#" & strDatFltDo & "#)" _
            '                & " OR " _
            '                & "(" & "DatumOd>=#" & strDatFltOd & "# AND " & "DatumDo<=#" & strDatFltDo & "#)"
            '    rsUK.Filter = strFilter
            'End If

            ' FALSE - kontrola ze Služby / Kontrola
            ' TRUE - kontrola ze Servis / Vyčištění tabulky UK
            If HlaseniBezZavad = False Then

                strDatFltOd = DOd
                strDatFltDo = DDo

            Else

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
            End If

            strFilter = "(" & "DatumOd>=#" & strDatFltOd & "# AND " & "DatumOd<=#" & strDatFltDo & "#)" _
                            & " OR " _
                            & "(" & "DatumDo>=#" & strDatFltOd & "# AND " & "DatumDo<=#" & strDatFltDo & "#)" _
                            & " OR " _
                            & "(" & "DatumOd<=#" & strDatFltOd & "# AND " & "DatumDo>=#" & strDatFltDo & "#)" _
                            & " OR " _
                            & "(" & "DatumOd>=#" & strDatFltOd & "# AND " & "DatumDo<=#" & strDatFltDo & "#)"
            rsUK.Filter = strFilter

            strFilter = "(" & "DatumOd>=#" & strDatFltOd & "# AND " & "DatumOd<=#" & strDatFltDo & "#" & " AND Zruseno=False AND Ubytovani=True)" _
                            & " OR " _
                            & "(" & "DatumDo>=#" & strDatFltOd & "# AND " & "DatumDo<=#" & strDatFltDo & "#" & " AND Zruseno=False AND Ubytovani=True)" _
                            & " OR " _
                            & "(" & "DatumOd<=#" & strDatFltOd & "# AND " & "DatumDo>=#" & strDatFltDo & "#" & " AND Zruseno=False AND Ubytovani=True)" _
                            & " OR " _
                            & "(" & "DatumOd>=#" & strDatFltOd & "# AND " & "DatumDo<=#" & strDatFltDo & "#" & " And Zruseno=False And Ubytovani=True)"
            'strFilter = strFilter & " AND Zruseno=False AND Ubytovani=True"
            rsObj.Filter = strFilter

            ' Počet záznamů v evidenci objednávek
            strRecordCountOBJ = rsObj.RecordCount
            strRecordCountUK = rsUK.RecordCount

            ' Nastavení Progress Bar v Servis a v Kontrola dat
            ' i = počet záznamů v Ubytovací knize
            Dim i As Integer = rsUK.RecordCount

            My.Forms.Servis.ProgressBar1.Maximum = i
            My.Forms.Servis.ProgressBar1.Value = 0
            My.Forms.Servis.ProgressBar1.Visible = True

            My.Forms.KontrolaDat.ProgressBar2.Maximum = i
            My.Forms.KontrolaDat.ProgressBar2.Value = 0
            My.Forms.KontrolaDat.ProgressBar2.Visible = True
            My.Forms.KontrolaDat.LabelProgress.Visible = True
            My.Forms.KontrolaDat.LabelProgress.Text = "Vyčištění tabulky UK"
            My.Forms.KontrolaDat.LabelProgress.Refresh()



            ' Když se zruší ubytování v Objednávce anebo neexistuje odpovídající záznam v Objednávce, vymaže se  záznam z Ubytovací knihy
            Do While Not rsUK.BOF And Not rsUK.EOF

                If Not IsDBNull(rsUK.Fields("ID_Objednavka").Value) Then
                    strIDObjednavky = rsUK.Fields("ID_Objednavka").Value
                    If Not IsDBNull(rsUK.Fields("ID_Zakaznik").Value) And Not IsNothing(rsUK.Fields("ID_Zakaznik").Value) Then
                        strIDZakaznika = rsUK.Fields("ID_Zakaznik").Value
                    End If

                Else
                    strIDObjednavky = 0
                    strZak = rsUK.Fields("ID_Zakaznik").Value
                    rsUK.Delete()
                    Call subLog("UBYTOVACÍ KNIHA vyčištění tabulky - smazán záznam s číslem objednávky " & strObj, strObj, strZak)
                    Call subCopyToDiskGoogle()
                    strPocetSmazanychZaznamu = strPocetSmazanychZaznamu + 1
                End If


                strObj = strIDObjednavky

                If strIDObjednavky > 0 Then

                    strFilter = "ID=" & strIDObjednavky
                    rsObj.Filter = strFilter

                    If Not rsObj.BOF And Not rsObj.EOF Then
                        If rsObj.Fields("Ubytovani").Value = False Then
                            If Not IsDBNull(rsUK.Fields("ID_Zakaznik").Value) And Not IsNothing(rsUK.Fields("ID_Zakaznik").Value) Then
                                strZak = rsUK.Fields("ID_Zakaznik").Value
                            Else
                                strZak = ""
                            End If

                            rsUK.Delete()
                            Call subLog("UBYTOVACÍ KNIHA vyčištění tabulky - smazán záznam s číslem objednávky " & strObj, strObj, strZak)
                            Call subCopyToDiskGoogle()
                            strPocetSmazanychZaznamu = strPocetSmazanychZaznamu + 1
                        End If
                    Else
                        If Not IsDBNull(rsUK.Fields("ID_Zakaznik").Value) And Not IsNothing(rsUK.Fields("ID_Zakaznik").Value) Then
                            strZak = rsUK.Fields("ID_Zakaznik").Value
                        Else
                            strZak = ""
                        End If

                        rsUK.Delete()
                        Call subLog("UBYTOVACÍ KNIHA vyčištění tabulky - smazán záznam s číslem objednávky " & strObj, strObj, strZak)
                        Call subCopyToDiskGoogle()
                        strPocetSmazanychZaznamu = strPocetSmazanychZaznamu + 1
                    End If

                End If

                rsUK.MoveNext()
                My.Forms.Servis.ProgressBar1.Value = My.Forms.Servis.ProgressBar1.Value + 1
                My.Forms.KontrolaDat.ProgressBar2.Value = My.Forms.KontrolaDat.ProgressBar2.Value + 1
            Loop

            My.Forms.Servis.ProgressBar1.Visible = False

            My.Forms.KontrolaDat.ProgressBar2.Visible = False
            My.Forms.KontrolaDat.LabelProgress.Visible = False
            'strRecordCount = rsUK.RecordCount

            rsObj.Close()
            rsUK.Close()
            rsPrep.Close()
            cn.Close()

            ' Zapíše Hlášení bez závad jenom když je spuštěno z Ubytovací knihy, nikoliv z Kontroly dat
            If strPocetSmazanychZaznamu = 0 Then
                If HlaseniBezZavad = True Then Call subLog("UBYTOVACÍ KNIHA vyčištění tabulky - bez závad, zkontrolováno " & strRecordCountUK & " záznamů v UK a " & strRecordCountOBJ & " záznamů v OBJ", "", "")
                Call subCopyToDiskGoogle()
            Else
                Call subLog("UBYTOVACÍ KNIHA vyčištění tabulky - smazáno " & strPocetSmazanychZaznamu & " záznamů", "", "")
                Call subCopyToDiskGoogle()

                MsgBox("Vyčištění tabulky tblUbytovaciKniha (viz záznam logů):" & vbCrLf _
                 & "- počet kontrolovaných záznamů v evidenci objednávek " & strRecordCountOBJ & vbCrLf _
                 & "- počet kontrolovaných záznamů v Ubytovací knize " & i & vbCrLf _
                 & "- v Ubytovací knize smazáno záznamů " & strPocetSmazanychZaznamu, MsgBoxStyle.Information, "Systémová zpráva")

            End If

            'If strPocetSmazanychZaznamu > 0 Then
            '    MsgBox("Vyčištění tabulky tblUbytovaciKniha (viz záznam logů):" & vbCrLf _
            '       & "- počet kontrolovaných záznamů v evidenci objednávek " & strRecordCount & vbCrLf _
            '       & "- počet kontrolovaných záznamů v Ubytovací knize " & i & vbCrLf _
            '       & "- v Ubytovací knize smazáno záznamů " & strPocetSmazanychZaznamu, MsgBoxStyle.Information, "Systémová zpráva")
            'Else
            '    'MsgBox("Vyčištění Ubytovaci knihy bez závad")
            '    Call subLog("UBYTOVACÍ KNIHA vyčištění tabulky - bez závad", "", "")
            'End If

            Call subCopyToDiskGoogle()

        Catch ex As Exception

            MsgBox("Chyba výpočtu tblUbytovaciKniha." & vbCrLf & "Chyba v objednávce číslo " & strIDObjednavky & vbCrLf & "Zákazník číslo " & strIDZakaznika & vbCrLf & ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try


    End Sub

    Public Sub SubVymazaniZaznamu()

        ' Vymazání záznamu z tblUbytovaciKniha
        Try
            Dim cn As New ADODB.Connection
            Dim rsUKP As New ADODB.Recordset

            'Dim strFilter As String = "ID_Objednavka=" & strID_Objednavka
            strFilter = "ID_Objednavka=" & strID_Objednavka

            cn.Open(con)
            rsUKP.Open("tblUbytovaciKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            rsUKP.Filter = strFilter

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            strJmenoLog = fncJmenoZakaznika(strZak)

            ' Vymazání záznamů z tabulky tblUbytovaciKniha
            Do While Not rsUKP.BOF And Not rsUKP.EOF
                Dim strIDUK As String = rsUKP.Fields("ID").Value
                Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") - vymazání záznamu ", strObj, strZak)
                Call subCopyToDiskGoogle()
                rsUKP.Delete()
                rsUKP.MoveNext()
            Loop

            rsUKP.Close()
            cn.Close()


            '' Načtení proměnných a jména pro logy
            'strObj = strID_Objednavka
            'strZak = strID_Zakaznik
            'strJmenoLog = fncJmenoZakaznika(strZak)
            'Dim strIDUK As String = rsUKP.Fields("ID").Value
            'Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") - vymazání záznamu ", strObj, strZak)

        Catch ex As Exception
            MsgBox("Chyba vymazání záznamu z tblUbytovaciKniha" & vbCrLf & ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub subPridaniZaznamuUbytovaciKniha()

        ' Přidání nového záznamu nebo oprava existujícího záznamu v tblUbytovaciKniha podle qryObjednavka
        Try
            Dim cn As New ADODB.Connection
            Dim rsUKP As New ADODB.Recordset
            Dim rsObj As New ADODB.Recordset

            Dim strRecordCount As Integer = 0

            cn.Open(con)
            rsUKP.Open("tblUbytovaciKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsObj.Open("qryObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            ' Filtr v tabulce tblUbytovaciKniha
            strFilter = "ID_Objednavka=" & strID_Objednavka
            rsUKP.Filter = strFilter
            strRecordCount = rsUKP.RecordCount

            ' Filtr v tabulce qryObjednavka
            strFilter = "ID=" & strID_Objednavka
            rsObj.Filter = strFilter

            ' Ukončení když není Ubytování
            If rsObj.Fields("Ubytovani").Value = False Then
                Exit Sub
            End If

            ' Načtení čísla zákazníka z Objednávek
            strFilter = "ID=" & strID_Objednavka
            rsObj.Filter = strFilter
            strIDZakaznika = rsObj.Fields("ID_Zakaznik").Value

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strIDZakaznika
            strJmenoLog = fncJmenoZakaznika(strZak)


            Select Case strRecordCount
                Case 0      ' první záznam
                    Do While Not rsObj.BOF And Not rsObj.EOF

                        rsUKP.AddNew()
                        rsUKP.Fields("ID_Objednavka").Value = rsObj.Fields("ID").Value
                        rsUKP.Fields("ID_Zakaznik").Value = rsObj.Fields("ID_Zakaznik").Value

                        rsUKP.Fields("Prijmeni").Value = rsObj.Fields("Prijmeni").Value
                        If Not IsDBNull(rsObj.Fields("Jmeno").Value) Then rsUKP.Fields("Jmeno").Value = rsObj.Fields("Jmeno").Value

                        If Not IsDBNull(rsObj.Fields("CisloOP").Value.ToString) Then rsUKP.Fields("CisloOP").Value = rsObj.Fields("CisloOP").Value
                        If Not IsDBNull(rsObj.Fields("DatumNarozeni").Value.ToString) Then rsUKP.Fields("DatumNarozeni").Value = rsObj.Fields("DatumNarozeni").Value
                        If Not IsDBNull(rsObj.Fields("ID_Zeme").Value) Then rsUKP.Fields("ID_Zeme").Value = rsObj.Fields("ID_Zeme").Value
                        If Not IsDBNull(rsObj.Fields("PSC").Value) Then rsUKP.Fields("PSC").Value = rsObj.Fields("PSC").Value
                        If Not IsDBNull(rsObj.Fields("Mesto").Value) Then rsUKP.Fields("Mesto").Value = rsObj.Fields("Mesto").Value
                        If Not IsDBNull(rsObj.Fields("Ulice").Value) Then rsUKP.Fields("Ulice").Value = rsObj.Fields("Ulice").Value

                        rsUKP.Fields("DatumOd").Value = rsObj.Fields("DatumOd").Value.ToString
                        rsUKP.Fields("DatumDo").Value = rsObj.Fields("DatumDo").Value.ToString
                        rsUKP.Fields("Vyber").Value = True
                        rsUKP.Update()

                        rsObj.MoveNext()
                    Loop

                    Call subLog("UBYTOVACÍ KNIHA - přidání záznamu (" & strJmenoLog & ")", strObj, strZak)
                    Call subCopyToDiskGoogle()

                Case 1      ' oprava (aktualizace) prvního záznamu, pouze pokud je stejné příjmení v rsUKP a rsObj

                    Do While Not rsObj.BOF And Not rsObj.EOF

                        If rsUKP.Fields("Prijmeni").Value = rsObj.Fields("Prijmeni").Value Then


                            If rsUKP.Fields("Prijmeni").Value <> rsObj.Fields("Prijmeni").Value Then
                                Dim strIDUK As String = rsUKP.Fields("ID").Value
                                Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace Příjmení z: " & rsUKP.Fields("Prijmeni").Value & " - na: " & rsObj.Fields("Prijmeni").Value, strObj, strZak)
                                Call subCopyToDiskGoogle()
                                rsUKP.Fields("Prijmeni").Value = rsObj.Fields("Prijmeni").Value
                            End If

                            If Not IsDBNull(rsObj.Fields("Jmeno").Value) Then
                                If rsUKP.Fields("Jmeno").Value <> rsObj.Fields("Jmeno").Value Then
                                    Dim strIDUK As String = rsUKP.Fields("ID").Value
                                    Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace Jméno z: " & rsUKP.Fields("Jmeno").Value & " - na: " & rsObj.Fields("Jmeno").Value, strObj, strZak)
                                    Call subCopyToDiskGoogle()
                                    rsUKP.Fields("Jmeno").Value = rsObj.Fields("Jmeno").Value
                                End If
                            Else
                                rsUKP.Fields("Jmeno").Value = ""
                            End If

                            If Not IsDBNull(rsObj.Fields("CisloOP").Value) Then
                                If rsUKP.Fields("CisloOP").Value <> rsObj.Fields("CisloOP").Value Then
                                    Dim strIDUK As String = rsUKP.Fields("ID").Value
                                    Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace Číslo OP z: " & rsUKP.Fields("CisloOP").Value & " - na: " & rsObj.Fields("CisloOP").Value, strObj, strZak)
                                    Call subCopyToDiskGoogle()
                                    rsUKP.Fields("CisloOP").Value = rsObj.Fields("CisloOP").Value
                                End If
                            Else
                                rsUKP.Fields("CisloOP").Value = ""
                            End If

                            If Not IsDBNull(rsObj.Fields("DatumNarozeni").Value) Then
                                If rsUKP.Fields("DatumNarozeni").Value <> rsObj.Fields("DatumNarozeni").Value Then
                                    Dim strIDUK As String = rsUKP.Fields("ID").Value
                                    Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace Datum narození z: " & rsUKP.Fields("DatumNarozeni").Value & " - na: " & rsObj.Fields("DatumNarozeni").Value, strObj, strZak)
                                    Call subCopyToDiskGoogle()
                                    rsUKP.Fields("DatumNarozeni").Value = rsObj.Fields("DatumNarozeni").Value
                                End If
                            Else
                                rsUKP.Fields("DatumNarozeni").Value = ""
                            End If

                            If Not IsDBNull(rsObj.Fields("ID_Zeme").Value) Then
                                If rsUKP.Fields("ID_Zeme").Value <> rsObj.Fields("ID_Zeme").Value Then
                                    Dim strIDUK As String = rsUKP.Fields("ID").Value
                                    Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace ID Země z: " & rsUKP.Fields("ID_Zeme").Value & " - na: " & rsObj.Fields("ID_Zeme").Value, strObj, strZak)
                                    Call subCopyToDiskGoogle()
                                    rsUKP.Fields("ID_Zeme").Value = rsObj.Fields("ID_Zeme").Value
                                End If
                            Else
                                IsDBNull(rsUKP.Fields("ID_Zeme").Value)
                            End If

                            If Not IsDBNull(rsObj.Fields("PSC").Value) And Not IsDBNull(rsObj.Fields("PSC").Value) Then
                                If rsUKP.Fields("PSC").Value <> rsObj.Fields("PSC").Value Then
                                    Dim strIDUK As String = rsUKP.Fields("ID").Value
                                    Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace PSČ z: " & rsUKP.Fields("PSC").Value & " - na: " & rsObj.Fields("PSC").Value, strObj, strZak)
                                    Call subCopyToDiskGoogle()
                                    rsUKP.Fields("PSC").Value = rsObj.Fields("PSC").Value
                                End If
                            Else
                                rsUKP.Fields("PSC").Value = ""
                            End If

                            If Not IsDBNull(rsObj.Fields("Mesto").Value) Then
                                If rsUKP.Fields("Mesto").Value <> rsObj.Fields("Mesto").Value Then
                                    Dim strIDUK As String = rsUKP.Fields("ID").Value
                                    Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace Město z: " & rsUKP.Fields("Mesto").Value & " - na: " & rsObj.Fields("Mesto").Value, strObj, strZak)
                                    Call subCopyToDiskGoogle()
                                    rsUKP.Fields("Mesto").Value = rsObj.Fields("Mesto").Value
                                End If
                            Else
                                rsUKP.Fields("Mesto").Value = ""
                            End If

                            If Not IsDBNull(rsObj.Fields("Ulice").Value) Then
                                If rsUKP.Fields("Ulice").Value <> rsObj.Fields("Ulice").Value Then
                                    Dim strIDUK As String = rsUKP.Fields("ID").Value
                                    Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace Ulice z: " & rsUKP.Fields("Ulice").Value & " - na: " & rsObj.Fields("Ulice").Value, strObj, strZak)
                                    Call subCopyToDiskGoogle()
                                    rsUKP.Fields("Ulice").Value = rsObj.Fields("Ulice").Value
                                End If
                            Else
                                rsUKP.Fields("Ulice").Value = ""
                            End If

                            If IsDBNull(rsUKP.Fields("DatumOd").Value) Then
                                If rsUKP.Fields("DatumOd").Value <> rsObj.Fields("DatumOd").Value Then
                                    Dim strIDUK As String = rsUKP.Fields("ID").Value
                                    Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace Datum Od z: " & rsUKP.Fields("DatumOd").Value & " - na " & rsObj.Fields("DatumOd").Value.ToString, strObj, strZak)
                                    Call subCopyToDiskGoogle()
                                    rsUKP.Fields("DatumOd").Value = rsObj.Fields("DatumOd").Value.ToString
                                End If
                            Else
                                'rsUKP.Fields("DatumOd").Value = ""
                                If rsUKP.Fields("DatumOd").Value <> rsObj.Fields("DatumOd").Value Then
                                    Dim strIDUK As String = rsUKP.Fields("ID").Value
                                    Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace Datum Od z: " & rsUKP.Fields("DatumOd").Value & " - na " & rsObj.Fields("DatumOd").Value.ToString, strObj, strZak)
                                    Call subCopyToDiskGoogle()
                                    rsUKP.Fields("DatumOd").Value = rsObj.Fields("DatumOd").Value.ToString
                                End If
                            End If

                            If IsDBNull(rsUKP.Fields("DatumDo").Value) Then
                                If rsUKP.Fields("DatumDo").Value <> rsObj.Fields("DatumDo").Value Then
                                    Dim strIDUK As String = rsUKP.Fields("ID").Value
                                    Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace Datum Do z: " & rsUKP.Fields("DatumDo").Value & " - na: " & rsObj.Fields("DatumDo").Value.ToString, strObj, strZak)
                                    Call subCopyToDiskGoogle()
                                    rsUKP.Fields("DatumDo").Value = rsObj.Fields("DatumDo").Value.ToString
                                End If
                            Else
                                'rsUKP.Fields("DatumOd").Value = ""
                                If rsUKP.Fields("DatumDo").Value <> rsObj.Fields("DatumDo").Value Then
                                    Dim strIDUK As String = rsUKP.Fields("ID").Value
                                    Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace Datum Do z: " & rsUKP.Fields("DatumDo").Value & " - na: " & rsObj.Fields("DatumDo").Value.ToString, strObj, strZak)
                                    Call subCopyToDiskGoogle()
                                    rsUKP.Fields("DatumDo").Value = rsObj.Fields("DatumDo").Value.ToString
                                End If
                            End If

                            rsUKP.Update()

                        End If

                        rsObj.MoveNext()

                    Loop

                Case Else   ' již vyplněno více záznamů
                    'MsgBox("Nelze opravit ubytovací knihu (více záznamů pro tuto objednávku)", MsgBoxStyle.Information, "ModuleUbytovaciKniha_subPridaniZaznamuUbytovaciKniha")
            End Select

            rsObj.Close()
            rsUKP.Close()
            cn.Close()


        Catch ex As Exception
            MsgBox("Chyba přidání záznamu do tblUbytovaciKniha" & vbCrLf & ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub SubAktualizaceZaznamuUK(ByVal strIDZak As Integer)

        ' Aktualizace záznamu v tblUbytovaciKniha podle tblZakaznik 

        Try
            'Dim boAktualizovano As Boolean = False

            Dim cn As New ADODB.Connection
            Dim rsUKP As New ADODB.Recordset
            Dim rsZak As New ADODB.Recordset

            Dim strRecordCount As Integer = 0

            cn.Open(con)
            rsUKP.Open("tblUbytovaciKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            ' Filter z UK
            strFilter = "ID_Zakaznik=" & strIDZak
            rsUKP.Filter = strFilter
            strRecordCount = rsUKP.RecordCount

            ' Filter z Zakaznik
            strFilter = "ID=" & strIDZak
            rsZak.Filter = strFilter

            ' Pokud záznam neexistuje, tak konec
            If strRecordCount = 0 Then
                rsUKP.Close()
                cn.Close()


                Exit Sub
            End If

            ' Načtení proměnných pro zápis logů a načtní jména
            strObj = strID_Objednavka
            strZak = strIDZak
            strJmenoLog = fncJmenoZakaznika(strZak)

            ' Aktualizace záznamu v tabulce tblUbytovaciKniha podle záznamu v tblZakaznik
            Do While Not rsUKP.BOF And Not rsUKP.EOF

                If IsDBNull(rsUKP.Fields("Prijmeni").Value) Then
                    rsUKP.Fields("Prijmeni").Value = ""
                    rsUKP.Update()
                End If

                If rsUKP.Fields("ID_Zakaznik").Value = 0 Or IsDBNull(rsUKP.Fields("ID_Zakaznik").Value) Then
                    Dim strIDUK As String = rsUKP.Fields("ID").Value
                    Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace ID_Zakaznik z: " & rsUKP.Fields("ID_Zakaznik").Value & " - na: " & strZak, strObj, strZak)
                    Call subCopyToDiskGoogle()
                    rsUKP.Fields("ID_Zakaznik").Value = strZak
                End If


                If rsUKP.Fields("Prijmeni").Value = "" Or My.Forms.Zakaznik.PrijmeniTextBox.Text = "" Then
                    If rsUKP.Fields("Prijmeni").Value = "" And My.Forms.Zakaznik.PrijmeniTextBox.Text <> "" Then
                        Dim strIDUK As String = rsUKP.Fields("ID").Value
                        Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace Příjmení z: " & rsUKP.Fields("Prijmeni").Value & " - na: " & My.Forms.Zakaznik.PrijmeniTextBox.Text, strObj, strZak)
                        Call subCopyToDiskGoogle()
                        rsUKP.Fields("Prijmeni").Value = My.Forms.Zakaznik.PrijmeniTextBox.Text
                        'boAktualizovano = True
                    Else
                        If rsUKP.Fields("Prijmeni").Value <> "" And My.Forms.Zakaznik.PrijmeniTextBox.Text = "" Then
                            MsgBox("V UK ID=" & rsUKP.Fields("ID").Value & " není zadáno Příjmení", MsgBoxStyle.Critical, "subAktualizaceZaznamuUK")
                        End If
                    End If
                Else
                    If My.Forms.Zakaznik.PrijmeniTextBox.Text <> rsUKP.Fields("Prijmeni").Value Then
                        Dim strIDUK As String = rsUKP.Fields("ID").Value
                        Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace Příjmení z: " & rsUKP.Fields("Prijmeni").Value & " - na: " & My.Forms.Zakaznik.PrijmeniTextBox.Text, strObj, strZak)
                        Call subCopyToDiskGoogle()
                        rsUKP.Fields("Prijmeni").Value = My.Forms.Zakaznik.PrijmeniTextBox.Text
                        'boAktualizovano = True
                    End If
                End If



                If IsDBNull(rsUKP.Fields("Jmeno").Value) Then
                    rsUKP.Fields("Jmeno").Value = ""
                    rsUKP.Update()
                End If

                If rsUKP.Fields("Jmeno").Value = "" Or My.Forms.Zakaznik.JmenoTextBox.Text = "" Then
                    If rsUKP.Fields("Jmeno").Value = "" And My.Forms.Zakaznik.JmenoTextBox.Text <> "" Then
                        Dim strIDUK As String = rsUKP.Fields("ID").Value
                        Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace Jméno z: " & rsUKP.Fields("Jmeno").Value & " - na: " & My.Forms.Zakaznik.JmenoTextBox.Text, strObj, strZak)
                        Call subCopyToDiskGoogle()
                        rsUKP.Fields("Jmeno").Value = My.Forms.Zakaznik.JmenoTextBox.Text
                        'boAktualizovano = True
                    Else
                        If rsUKP.Fields("Jmeno").Value <> "" And My.Forms.Zakaznik.JmenoTextBox.Text = "" Then
                            'MsgBox("Jmeno NIC")
                        End If
                    End If
                Else
                    If My.Forms.Zakaznik.JmenoTextBox.Text <> rsUKP.Fields("Jmeno").Value Then
                        Dim strIDUK As String = rsUKP.Fields("ID").Value
                        Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace Jméno z: " & rsUKP.Fields("Jmeno").Value & " - na: " & My.Forms.Zakaznik.JmenoTextBox.Text, strObj, strZak)
                        Call subCopyToDiskGoogle()
                        rsUKP.Fields("Jmeno").Value = My.Forms.Zakaznik.JmenoTextBox.Text
                        'boAktualizovano = True
                    End If
                End If

                ' Oprava hodnot NULL CisloOP
                If IsDBNull(rsUKP.Fields("CisloOP").Value) Then
                    rsUKP.Fields("CisloOP").Value = ""
                    rsUKP.Update()
                End If

                If rsUKP.Fields("CisloOP").Value = "" Or My.Forms.Zakaznik.CisloOPTextBox.Text = "" Then
                    If (IsDBNull(rsUKP.Fields("CisloOP").Value) Or rsUKP.Fields("CisloOP").Value = "") And My.Forms.Zakaznik.CisloOPTextBox.Text <> "" Then
                        Dim strIDUK As String = rsUKP.Fields("ID").Value
                        Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace Číslo OP z: " & rsUKP.Fields("CisloOP").Value & " - na: " & My.Forms.Zakaznik.CisloOPTextBox.Text, strObj, strZak)
                        Call subCopyToDiskGoogle()
                        rsUKP.Fields("CisloOP").Value = My.Forms.Zakaznik.CisloOPTextBox.Text
                        'boAktualizovano = True
                    Else
                        If Not IsDBNull(rsUKP.Fields("CisloOP").Value) And rsUKP.Fields("CisloOP").Value <> "" And My.Forms.Zakaznik.CisloOPTextBox.Text = "" Then
                            'MsgBox("CisloOP NIC")
                        End If
                    End If
                Else
                    If My.Forms.Zakaznik.CisloOPTextBox.Text <> rsUKP.Fields("CisloOP").Value Then
                        Dim strIDUK As String = rsUKP.Fields("ID").Value
                        Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace Číslo OP z: " & rsUKP.Fields("CisloOP").Value & " - na: " & My.Forms.Zakaznik.CisloOPTextBox.Text, strObj, strZak)
                        Call subCopyToDiskGoogle()
                        rsUKP.Fields("CisloOP").Value = My.Forms.Zakaznik.CisloOPTextBox.Text
                        'boAktualizovano = True
                    End If
                End If


                ' Oprava hodnot NULL DatumNarozeni
                If IsDBNull(rsUKP.Fields("DatumNarozeni").Value) Then
                    rsUKP.Fields("DatumNarozeni").Value = ""
                    rsUKP.Update()
                End If

                If IsDBNull(rsUKP.Fields("DatumNarozeni").Value) Or IsDBNull(My.Forms.Zakaznik.DatumNarozeniTextBox.Text) Then
                    If IsDBNull(rsUKP.Fields("DatumNarozeni").Value) And Not IsDBNull(My.Forms.Zakaznik.DatumNarozeniTextBox.Text) Then
                        Dim strIDUK As String = rsUKP.Fields("ID").Value
                        Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace Datum narození z: " & rsUKP.Fields("DatumNarozeni").Value & " - na: " & My.Forms.Zakaznik.DatumNarozeniTextBox.Text, strObj, strZak)
                        Call subCopyToDiskGoogle()
                        rsUKP.Fields("DatumNarozeni").Value = My.Forms.Zakaznik.DatumNarozeniTextBox.Text                        'boAktualizovano = True
                    Else
                        If Not IsDBNull(rsUKP.Fields("DatumNarozeni").Value) And IsDBNull(My.Forms.Zakaznik.DatumNarozeniTextBox.Text) Then
                            'MsgBox("DatumNarozeni NIC")
                        End If
                    End If
                Else
                    If My.Forms.Zakaznik.DatumNarozeniTextBox.Text <> rsUKP.Fields("DatumNarozeni").Value Then
                        Dim strIDUK As String = rsUKP.Fields("ID").Value
                        Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace Datum narození z: " & rsUKP.Fields("DatumNarozeni").Value & " - na: " & My.Forms.Zakaznik.DatumNarozeniTextBox.Text, strObj, strZak)
                        Call subCopyToDiskGoogle()
                        rsUKP.Fields("DatumNarozeni").Value = My.Forms.Zakaznik.DatumNarozeniTextBox.Text
                        'boAktualizovano = True
                    End If
                End If


                ' Oprava hodnot NULL ID_Zeme

                'If IsDBNull(rsUKP.Fields("ID_Zeme").Value) Then
                '    rsUKP.Fields("CisloOP").Value = 0
                '    rsUKP.Update()
                'End If

                If IsDBNull(rsUKP.Fields("ID_Zeme").Value) Or IsDBNull(My.Forms.Zakaznik.Zeme_ComboBox.SelectedValue) Then
                    If IsDBNull(rsUKP.Fields("ID_Zeme").Value) And Not IsDBNull(My.Forms.Zakaznik.Zeme_ComboBox.SelectedValue) Then
                        Dim strIDUK As String = rsUKP.Fields("ID").Value
                        Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace ID Země z: " & rsUKP.Fields("ID_Zeme").Value & " - na: " & My.Forms.Zakaznik.Zeme_ComboBox.SelectedValue, strObj, strZak)
                        rsUKP.Fields("ID_Zeme").Value = My.Forms.Zakaznik.Zeme_ComboBox.SelectedValue
                        Call subCopyToDiskGoogle()
                        'boAktualizovano = True
                    Else
                        If Not IsDBNull(rsUKP.Fields("ID_Zeme").Value) And IsDBNull(My.Forms.Zakaznik.Zeme_ComboBox.SelectedValue) Then
                            'MsgBox("Zeme NIC")
                        End If
                    End If
                Else
                    If rsUKP.Fields("ID_Zeme").Value <> My.Forms.Zakaznik.Zeme_ComboBox.SelectedValue Then
                        Dim strIDUK As String = rsUKP.Fields("ID").Value
                        Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace ID Země z: " & rsUKP.Fields("ID_Zeme").Value & " - na: " & My.Forms.Zakaznik.Zeme_ComboBox.SelectedValue, strObj, strZak)
                        rsUKP.Fields("ID_Zeme").Value = My.Forms.Zakaznik.Zeme_ComboBox.SelectedValue
                        Call subCopyToDiskGoogle()
                        'boAktualizovano = True
                    End If
                End If

                ' Oprava hodnot NULL PSC
                If IsDBNull(rsUKP.Fields("PSC").Value) Then
                    rsUKP.Fields("PSC").Value = ""
                    rsUKP.Update()
                End If

                If rsUKP.Fields("PSC").Value = "" Or My.Forms.Zakaznik.PSC_MaskedTextBox.Text = "" Then
                    If rsUKP.Fields("PSC").Value = "" And My.Forms.Zakaznik.PSC_MaskedTextBox.Text <> "" Then
                        Dim strIDUK As String = rsUKP.Fields("ID").Value
                        Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace PSČ z: " & rsUKP.Fields("PSC").Value & " - na: " & My.Forms.Zakaznik.PSC_MaskedTextBox.Text, strObj, strZak)
                        rsUKP.Fields("PSC").Value = My.Forms.Zakaznik.PSC_MaskedTextBox.Text
                        Call subCopyToDiskGoogle()
                        'boAktualizovano = True
                    Else
                        If rsUKP.Fields("PSC").Value <> "" And My.Forms.Zakaznik.PSC_MaskedTextBox.Text = "" Then
                            'MsgBox("PSC NIC")
                        End If
                    End If
                Else
                    If rsUKP.Fields("PSC").Value <> My.Forms.Zakaznik.PSC_MaskedTextBox.Text Then
                        Dim strIDUK As String = rsUKP.Fields("ID").Value
                        Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace PSČ z: " & rsUKP.Fields("PSC").Value & " - na: " & My.Forms.Zakaznik.PSC_MaskedTextBox.Text, strObj, strZak)
                        rsUKP.Fields("PSC").Value = My.Forms.Zakaznik.PSC_MaskedTextBox.Text
                        Call subCopyToDiskGoogle()
                        'boAktualizovano = True
                    End If
                End If

                ' Oprava hodnot NULL Mesto
                If IsDBNull(rsUKP.Fields("Mesto").Value) Then
                    rsUKP.Fields("Mesto").Value = ""
                    rsUKP.Update()
                End If

                If rsUKP.Fields("Mesto").Value = "" Or My.Forms.Zakaznik.MestoTextBox.Text = "" Then
                    If rsUKP.Fields("Mesto").Value = "" And My.Forms.Zakaznik.MestoTextBox.Text <> "" Then
                        rsUKP.Fields("Mesto").Value = My.Forms.Zakaznik.MestoTextBox.Text
                        Dim strIDUK As String = rsUKP.Fields("ID").Value
                        Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace Město z: " & rsUKP.Fields("Mesto").Value & " - na: " & My.Forms.Zakaznik.MestoTextBox.Text, strObj, strZak)
                        Call subCopyToDiskGoogle()
                        'boAktualizovano = True
                    Else
                        If rsUKP.Fields("Mesto").Value <> "" And My.Forms.Zakaznik.MestoTextBox.Text = "" Then
                            'MsgBox("Mesto NIC")
                        End If
                    End If
                Else
                    If rsUKP.Fields("Mesto").Value <> My.Forms.Zakaznik.MestoTextBox.Text Then
                        Dim strIDUK As String = rsUKP.Fields("ID").Value
                        Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace Město z: " & rsUKP.Fields("Mesto").Value & " - na: " & My.Forms.Zakaznik.MestoTextBox.Text, strObj, strZak)
                        Call subCopyToDiskGoogle()
                        rsUKP.Fields("Mesto").Value = My.Forms.Zakaznik.MestoTextBox.Text
                        'boAktualizovano = True
                    End If
                End If

                ' Oprava hodnot NULL Ulice
                If IsDBNull(rsUKP.Fields("Ulice").Value) Then
                    rsUKP.Fields("Ulice").Value = ""
                    rsUKP.Update()
                End If

                If rsUKP.Fields("Ulice").Value = "" Or My.Forms.Zakaznik.UliceTextBox.Text = "" Then
                    If rsUKP.Fields("Ulice").Value = "" And My.Forms.Zakaznik.UliceTextBox.Text <> "" Then
                        Dim strIDUK As String = rsUKP.Fields("ID").Value
                        Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace Ulice z: " & rsUKP.Fields("Ulice").Value & " - na: " & My.Forms.Zakaznik.UliceTextBox.Text, strObj, strZak)
                        Call subCopyToDiskGoogle()
                        rsUKP.Fields("Ulice").Value = My.Forms.Zakaznik.UliceTextBox.Text
                        'boAktualizovano = True
                    Else
                        If rsUKP.Fields("Ulice").Value <> "" And My.Forms.Zakaznik.UliceTextBox.Text = "" Then
                            'MsgBox("Ulice NIC")
                        End If
                    End If
                Else
                    If rsUKP.Fields("Ulice").Value <> My.Forms.Zakaznik.UliceTextBox.Text Then
                        Dim strIDUK As String = rsUKP.Fields("ID").Value
                        Call subLog("UBYTOVACÍ KNIHA (" & strIDUK & " - " & strJmenoLog & ") aktualizace Ulice z: " & rsUKP.Fields("Ulice").Value & " - na: " & My.Forms.Zakaznik.UliceTextBox.Text, strObj, strZak)
                        Call subCopyToDiskGoogle()
                        rsUKP.Fields("Ulice").Value = My.Forms.Zakaznik.UliceTextBox.Text
                        'boAktualizovano = True
                    End If
                End If


                rsUKP.Update()

                rsUKP.MoveNext()
            Loop

            rsUKP.Close()
            rsZak.Close()
            cn.Close()


        Catch ex As Exception

            MsgBox("Chyba aktualizace záznamu v tblUbytovaciKniha" & vbCrLf & ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Public Sub SubAktualizaceZaznamuZak(ByVal strSloupec As Integer, ByVal strIDZak As Integer, strEndEdit As String, ByVal strIDZakUK As Integer)

        ' Aktualizace záznamu v tblZakaznik podle tblUbytovaciKniha 

        Try

            '   Neaktualizuje se záznam objednávajícího zákazníka
            If strZak = strIDZakUK Then
                Exit Sub
            End If

            Dim cn As New ADODB.Connection
            Dim rsZak As New ADODB.Recordset

            If Not IsDBNull(strIDZak) And strIDZak > 0 Then

                cn.Open(con)
                rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

                strFilter = "ID=" & strIDZak
                rsZak.Filter = strFilter

                ' Aktualizace záznamu v tabulce tblZakaznik podle záznamu v tblUbytovaciKniha 
                Select Case strSloupec
                    Case 0
                        rsZak.Fields("Prijmeni").Value = strEndEdit
                    Case 1
                        rsZak.Fields("Jmeno").Value = strEndEdit
                    Case 2
                        rsZak.Fields("CisloOP").Value = strEndEdit
                    Case 3
                        rsZak.Fields("DatumNarozeni").Value = strEndEdit
                    Case 4
                        rsZak.Fields("Ulice").Value = strEndEdit
                    Case 5
                        rsZak.Fields("PSC").Value = strEndEdit
                        rsZak.Fields("Mesto").Value = My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(6, strRadekUbytovaciKniha).Value
                    Case 6
                        rsZak.Fields("Mesto").Value = strEndEdit
                        rsZak.Fields("PSC").Value = My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(5, strRadekUbytovaciKniha).Value
                    Case 7
                        rsZak.Fields("ID_Zeme").Value = strEndEdit
                End Select

                rsZak.Update()

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strIDZak
                strJmenoLog = fncJmenoZakaznika(strZak)

                Call subLog("ZÁKAZNÍK - aktualizace záznamu podle změny v ubytovací knize (" & strJmenoLog & ")", strObj, strZak)
                Call subCopyToDiskGoogle()

                rsZak.Close()
                cn.Close()


            End If

        Catch ex As Exception

            MsgBox("Chyba aktualizace záznamu v tblZakaznik" & vbCrLf & ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Public Sub SubVyhledaniDleOP(ByVal strCisOP As String, ByVal Radek As Integer)

        ' Vyhledání záznamu v tblUbytovaciKniha podle čísla OP 
        Try

            Dim cn As New ADODB.Connection
            Dim rsUKP As New ADODB.Recordset

            Dim strRecordCount As Integer = 0

            cn.Open(con)
            rsUKP.Open("tblUbytovaciKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            ' Pokud záznam neexistuje, konec procedury
            strFilter = "CisloOP='" & strCisOP & "'"
            rsUKP.Filter = strFilter
            strRecordCount = rsUKP.RecordCount

            If strRecordCount = 0 Then
                rsUKP.Close()
                cn.Close()


                Exit Sub
            End If

            ' Vyplnění aktuálního záznamu v tabulce tblUbytovaciKniha
            If Not rsUKP.BOF And Not rsUKP.EOF Then
                My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(0, Radek).Value = rsUKP.Fields("Prijmeni").Value
                My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(1, Radek).Value = rsUKP.Fields("Jmeno").Value
                My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(3, Radek).Value = rsUKP.Fields("DatumNarozeni").Value
                My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(4, Radek).Value = rsUKP.Fields("Ulice").Value
                My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(5, Radek).Value = rsUKP.Fields("PSC").Value
                My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(6, Radek).Value = rsUKP.Fields("Mesto").Value
                My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(7, Radek).Value = rsUKP.Fields("ID_Zeme").Value
                My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(8, Radek).Value = My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(7, 0).Value
                My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(9, Radek).Value = My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(8, 0).Value
                My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(13, Radek).Value = strID_Objednavka
            End If

            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            Call subLog("UBYTOVACÍ KNIHA - vyplnění aktuálního záznamu (" & rsUKP.Fields("Prijmeni").Value & " " & rsUKP.Fields("Jmeno").Value & ")", strObj, strZak)
            Call subCopyToDiskGoogle()

            rsUKP.Close()
            cn.Close()


        Catch ex As Exception

            MsgBox("Chyba v subVyhledaniDleOP" & vbCrLf & ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try
    End Sub

    Public Sub SubVyhledaniDleJmena(ByVal strPrijmeni As String, ByVal strJmeno As String, ByVal Radek As Integer)

        ' Vyhledání záznamu v tblUbytovaciKniha podle Příjmení a Jména

        Try

            ' Naplnění pomocných Public proměnných pro okno UbytovaciKnihaVyber
            strPrijmeniVyber = strPrijmeni
            strJmenoVyber = strJmeno

            Dim cn As New ADODB.Connection
            Dim rsUKP As New ADODB.Recordset

            Dim strRecordCount As Integer = 0

            cn.Open(con)
            rsUKP.Open("tblUbytovaciKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            ' Nastavení filtru
            strFilter = "Prijmeni='" & strPrijmeni & "'" & " AND " & "Jmeno='" & strJmeno & "'"
            rsUKP.Filter = strFilter

            ' Pokud záznam neexistuje, konec procedury
            strRecordCount = rsUKP.RecordCount
            If strRecordCount = 0 Then
                rsUKP.Close()
                cn.Close()
                Exit Sub
            End If

            ' Otevření formuláře UbytovaciKnihaVyber
            My.Forms.UbytovaciKnihaVyber.ShowDialog()
            My.Forms.UbytovaciKnihaZapis.Refresh()

            '' Vyplnění aktuálního záznamu v tabulce tblUbytovaciKniha
            'If Not rsUKP.BOF And Not rsUKP.EOF Then
            '    My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(0, Radek).Value = rsUKP.Fields("Prijmeni").Value
            '    My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(1, Radek).Value = rsUKP.Fields("Jmeno").Value
            '    My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(2, Radek).Value = rsUKP.Fields("CisloOP").Value
            '    My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(3, Radek).Value = rsUKP.Fields("DatumNarozeni").Value
            '    My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(4, Radek).Value = rsUKP.Fields("Ulice").Value
            '    My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(5, Radek).Value = rsUKP.Fields("PSC").Value
            '    My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(6, Radek).Value = rsUKP.Fields("Mesto").Value
            '    My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(7, Radek).Value = rsUKP.Fields("ID_Zeme").Value
            '    My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(8, Radek).Value = My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(7, 0).Value
            '    My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(9, Radek).Value = My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(8, 0).Value
            '    My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(13, Radek).Value = strID_Objednavka
            'End If

            ' Naplnění proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            strJmenoLog = fncJmenoZakaznika(strZak)

            Call subLog("UBYTOVACÍ KNIHA - vyplnění aktuálního záznamu (" & rsUKP.Fields("Prijmeni").Value & " " & rsUKP.Fields("Jmeno").Value & ")", strObj, strZak)
            Call subCopyToDiskGoogle()

            rsUKP.Close()
            cn.Close()


        Catch ex As Exception

            MsgBox("Chyba subVyhledaniDleJmena" & vbCrLf & ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try


    End Sub

    Public Sub subPoplatekZPobytu()

        Try
            Dim strFilter As String = ""
            Dim cn As New ADODB.Connection
            Dim rsUKKS As New ADODB.Recordset

            cn.Open(con)
            rsUKKS.Open("tblUbytovaciKnihaKontrola", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            strPoplatekCelkem = 0
            Do While Not rsUKKS.BOF And Not rsUKKS.EOF
                strPoplatekCelkem = strPoplatekCelkem + rsUKKS.Fields("Poplatek").Value
                rsUKKS.MoveNext()
            Loop

            rsUKKS.Close()
            cn.Close()


            'MsgBox("Poplatek za pobyt celkem:   " & strPoplatekCelkem & " Kč", MsgBoxStyle.Information, "Poplatek za pobyt")

        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Function VratVyber(ByVal strObj As Integer)

        Try
            Dim strFilter As String = ""
            Dim cn As New ADODB.Connection
            Dim rsObj As New ADODB.Recordset

            cn.Open(con)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "ID=" & strObj
            rsObj.Filter = strFilter
            If Not rsObj.BOF And Not rsObj.EOF Then
                bolVyber = rsObj.Fields("VyberProUbytKnihu").Value
            End If

            Return bolVyber

            rsObj.Close()
            cn.Close()


        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Function

    Public Sub SubUbytovaciKnihaKontrolniSestava()

        Try
            Dim strFilter As String = ""
            Dim strPocetNoci As Integer = 0
            Dim PoplatekCena As Integer

            Dim date1 As Date
            Dim date2 As Date
            Dim days As Long

            Dim cn As New ADODB.Connection
            Dim rsUKKS As New ADODB.Recordset
            Dim rsUK As New ADODB.Recordset
            Dim rsCenik As New ADODB.Recordset

            cn.Open(con)

            rsUKKS.Open("tblUbytovaciKnihaKontrola", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsUK.Open("qryObjednavkaVyberUbytKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsCenik.Open("regCenikSluzby", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "NazevSluzby Like 'Poplatek za pobyt*'"
            rsCenik.Filter = strFilter

            If Not rsCenik.BOF And Not rsCenik.EOF Then
                PoplatekCena = rsCenik.Fields("Cena").Value
            Else
                PoplatekCena = 0
                MsgBox("Nebyla nalezena sazba za Poplatek z pobytu.", MsgBoxStyle.Exclamation, "ModuleUbytovaciKniha_subUbytovaciKnihaKontrolniSestava")
            End If


            ' Vymazání záznamů z tabulky
            Do While Not rsUKKS.BOF And Not rsUKKS.EOF
                rsUKKS.Delete()
                rsUKKS.MoveNext()
            Loop

            ' Nastavení filtru (pro strVyber=1 filtr pouze podle datumu)
            strFilter = "DatumDo>=#" & DOd & "# AND " & "DatumOd<=#" & DDo & "#"

            If strVyber = 0 Then
                Select Case strProvozovna
                    Case 0
                        strFilter = strFilter & " And ID_Budova<3" & " AND VyberProUbytKnihu = True"
                    Case 1
                        strFilter = strFilter & " AND ID_Budova=3" & " AND VyberProUbytKnihu = True"
                End Select
            End If

            rsUK.Filter = strFilter

            Do While Not rsUK.BOF And Not rsUK.EOF
                rsUKKS.AddNew()
                rsUKKS.Fields("ID_Obj").Value = rsUK.Fields("ID").Value
                rsUKKS.Fields("DatumOd").Value = rsUK.Fields("DatumOd").Value
                rsUKKS.Fields("DatumDo").Value = rsUK.Fields("DatumDo").Value
                rsUKKS.Fields("Prijmeni").Value = rsUK.Fields("Prijmeni").Value
                rsUKKS.Fields("Jmeno").Value = rsUK.Fields("Jmeno").Value
                rsUKKS.Fields("Dospeli").Value = rsUK.Fields("Dospeli").Value


                ' STANOVENÍ POČTU NOCÍ days

                ' Uvnitř vybraného intervalu
                If DOd <= rsUK.Fields("DatumOd").Value And DDo >= rsUK.Fields("DatumDo").Value Then
                    days = rsUK.Fields("PocetNoci").Value
                End If

                ' Začátek před vybraným intervalem
                If DOd > rsUK.Fields("DatumOd").Value And DDo >= rsUK.Fields("DatumDo").Value Then
                    'strPocetNoci = rsUK.Fields("PocetNoci").Value
                    date2 = rsUK.Fields("DatumDo").Value
                    date1 = DOd
                    days = DateDiff(DateInterval.Day, date1, date2)
                End If

                ' Konec za vybraným intervalem
                If DOd <= rsUK.Fields("DatumOd").Value And DDo < rsUK.Fields("DatumDo").Value Then
                    date2 = DDo
                    date1 = rsUK.Fields("DatumOd").Value
                    days = DateDiff(DateInterval.Day, date1, date2)
                End If

                ' Začátek před vybraným intervalem a konec za vybraným intervalem
                If DOd > rsUK.Fields("DatumOd").Value And DDo < rsUK.Fields("DatumDo").Value Then
                    date2 = DDo
                    date1 = DOd
                    days = DateDiff(DateInterval.Day, date1, date2)
                End If

                strPocetNoci = days
                rsUKKS.Fields("PocetNoci").Value = strPocetNoci

                rsUKKS.Fields("Poplatek").Value = strPocetNoci * PoplatekCena * rsUK.Fields("Dospeli").Value
                rsUKKS.Fields("ID_Budova").Value = rsUK.Fields("ID_Budova").Value
                rsUKKS.Fields("VyberProUbytKnihu").Value = rsUK.Fields("VyberProUbytKnihu").Value
                rsUKKS.Update()
                rsUK.MoveNext()
            Loop

            rsCenik.Close()
            rsUK.Close()
            rsUKKS.Close()
            cn.Close()


        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Function PocetNociProPoplatek(ByVal DatObjOd As Date, ByVal DatObjDo As Date)

        Try
            ' Výpočet počtu nocí

            Dim days As Integer

            If DatObjOd >= DOd And DatObjDo > DDo Then
                days = DateDiff(DateInterval.Day, DatObjOd, DDo)
            End If

            If DatObjOd >= DOd And DatObjDo <= DDo Then
                days = DateDiff(DateInterval.Day, DatObjOd, DatObjDo)
            End If

            If DatObjOd < DOd And DatObjDo <= DDo Then
                days = DateDiff(DateInterval.Day, DOd, DatObjDo) + 1
            End If

            Return days

        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Function


    Private Sub ApplyDateRangeFilterToBS(bs As BindingSource, ByVal DOd As Date, ByVal DDo As Date)

        ' Nastavení filtru BS podle datumů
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
                    Case Else
                        UKBudova1 = False
                        UKBudova2 = False
                        UKBudova3 = False
                End Select

                rsUK.MoveNext()
            Loop

            rsUK.Close()
            cn.Close()


        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try
    End Sub

    Public Sub SubOpravaDatumuVUbytKnizeOd(ByVal strID_Objed As Integer, ByVal DatOd As Date)

        ' Oprava datumů v Ubytovací knize při změně datumů v Objednavka
        Try
            Dim cn As New ADODB.Connection
            Dim rsUK As New ADODB.Recordset
            Dim strFilter As String = ""

            cn.Open(con)
            rsUK.Open("tblUbytovaciKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "ID_Objednavka=" & strID_Objed
            rsUK.Filter = strFilter

            Do While Not rsUK.BOF And Not rsUK.EOF
                rsUK.Fields("DatumOd").Value = DatOd
                rsUK.Update()

                rsUK.MoveNext()
            Loop

            rsUK.Close()
            cn.Close()


            Call subLog("UBYTOVACÍ KNIHA změna datumu Od na " & DatOd, strID_Objed, "")
            Call subCopyToDiskGoogle()

        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Public Sub SubOpravaDatumuVUbytKnizeDo(ByVal strID_Objed As Integer, ByVal DatDO As Date)

        ' Oprava datumů v Ubytovací knize při změně datumů v Objednavka
        Try
            Dim cn As New ADODB.Connection
            Dim rsUK As New ADODB.Recordset
            Dim strFilter As String = ""

            cn.Open(con)
            rsUK.Open("tblUbytovaciKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "ID_Objednavka=" & strID_Objed
            rsUK.Filter = strFilter

            Do While Not rsUK.BOF And Not rsUK.EOF
                rsUK.Fields("DatumDo").Value = DatDO
                rsUK.Update()

                rsUK.MoveNext()
            Loop

            Call subLog("UBYTOVACÍ KNIHA změna datumu Do na " & DatDO, strID_Objed, "")
            Call subCopyToDiskGoogle()

            rsUK.Close()
            cn.Close()


        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub



End Module
