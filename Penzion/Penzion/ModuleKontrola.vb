Module Kontrola
    Public strKontrolaBezZavad As Boolean
    Private strCisloObjednavky As Integer
    'Private strJmenoZakaznika As String
    Private strIDZakaznika As Integer
    Private strIDObjednavka As Integer
    Private strPocetObjednavek As Integer = 0
    Private strDatObjOd As Date
    Private strDatObjDo As Date
    Private strPocetLuzekNaPokoji As Integer
    Private strPocetObsazenychLuzekNaPokoji As Integer
    Private strChybiObsazenost As Integer = 0

    Public Sub subKontrola()

        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        ' Hlavní modul pro proceduru kontroly dat
        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

        Try

            Dim cn As New ADODB.Connection
            Dim rsKontrola As New ADODB.Recordset
            Dim rsObj As New ADODB.Recordset
            Dim strFilter As String
            Dim strDatFltOd As Date
            Dim strDatFltDo As Date

            cn.Open(con)
            rsKontrola.Open("tblKontrolaDat", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            ' Výmaz položky
            strChybiObsazenost = 0

            ' Výmaz tblKontrola
            Do While Not rsKontrola.BOF And Not rsKontrola.EOF
                rsKontrola.Delete()
                rsKontrola.MoveNext()
            Loop

            ' KDYŽ NENÍ ŽÁDNÝ ZÁZNAM PRO KONTROLU - UKONČENO
            strDatFltOd = DOd
            strDatFltDo = DDo
            strFilter = "(" & "DatumOd>=#" & strDatFltOd & "# AND " & "DatumOd<=#" & strDatFltDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                        & " OR " _
                        & "(" & "DatumDo>=#" & strDatFltOd & "# AND " & "DatumDo<=#" & strDatFltDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                        & " OR " _
                        & "(" & "DatumOd<=#" & strDatFltOd & "# AND " & "DatumDo>=#" & strDatFltDo & "# AND  " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                        & " OR " _
                        & "(" & "DatumOd>=#" & strDatFltOd & "# AND " & "DatumDo<=#" & strDatFltDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")"

            rsObj.Filter = strFilter

            If rsObj.BOF Or rsObj.EOF Then
                strKontrolaObsazenostiPokojuVysledek = 3
                'Call subZapisKontrola(0, "", strDatFltOd, strDatFltDo, "Ve vybraném intervalu nejsou žádné objednávky.", 0)
                MsgBox("Ve vybraném období nejsou žádné objednávky.", MsgBoxStyle.Information, "Systémová zpráva")
                strVysledekKontrolyDat = True
                rsObj.Close()
                rsKontrola.Close()
                cn.Close()


                Exit Sub
            End If

            rsObj.Close()
            rsKontrola.Close()
            cn.Close()



            ' KDYŽ EXISTUJE ZÁZNAM PRO KONTROLU - POKRAČOVÁNÍ

            ' Kontrola obsazenosti
            Call subKontrolaObsazenosti()

            ' Kontrola ceny za celý dům
            Call subKontrolaCenyZaCelyDum()

            ' Kontrola počtu ubytovaných pro všechny objednávky
            Call subCelkovaKontrolaPoctuUbytovanych()

            ' Kontrola překročení počtu lůžek na pokoji
            Call subKontrolaPrekroceniPoctuLuzekNaPokojich()

            ' Kontrola Zákazníků
            Call subKontrolaZakazniku()

            ' Kontrola duplicity Zákazníků
            Call subDuplicitaZakazniku()

            ' Kontrola stanovení ceníku v platbách
            Call SubKontrolaCeniku()

            ' Kontrola referenční integrity
            Call subKontrolaReferecniIntegrity()

            ' Vyčištění UK
            Call SubVycisteniUbytovaciKniha(False)

            ' Porovnání evidence osob v UK a Zak
            Call subPorovnaniUkZak(False)

            cn.Open(con)
            rsKontrola.Open("tblKontrolaDat", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            ' Ukončení Progress Bar
            My.Forms.ProgressBar.Close()

            '' Výsledek kontroly refernční integrity
            'If strChybiObsazenost > 0 Then
            '    MsgBox("Byla opravena referenční integrita." & vbCrLf & "Podrobnosti viz Záznam logů." & vbCrLf & vbCrLf & "Celkem zkontrolováno " & strPocetObjednavek & " objednávek.", MsgBoxStyle.Critical, "Kontrola dat")
            'End If

            ' Výsledek kontroly dat
            If rsKontrola.RecordCount = 0 Then
                strObj = ""
                strZak = ""

                Call subLog("CELKOVÁ KONTROLA DAT bez závad, celkem zkontrolováno " & strPocetObjednavek & " objednávek.", "", "")
                Call subCopyToDiskGoogle()

                MsgBox("Kontrola dat bez závad." & vbCrLf & "Celkem zkontrolováno " & strPocetObjednavek & " objednávek.", MsgBoxStyle.Information, "Kontrola dat")
                My.Forms.KontrolaDat.ButtonVysledekKontroly.Visible = False
                My.Forms.KontrolaDat.ButtonKontrolaDat.Visible = True
                'strVysledekKontrolyDat = True

            Else
                strObj = ""
                strZak = ""
                Call subLog("CELKOVÁ KONTROLA DAT - při kontrole dat byly nalezeny chyby.", "", "")
                Call subCopyToDiskGoogle()

                MsgBox("Při kontrole dat byly nalezeny chyby!" & vbCrLf & vbCrLf & "Podrobnosti naleznete v tabulce Výsledek kontroly dat." & vbCrLf & "Celkem zkontrolováno " & strPocetObjednavek & " objednávek.", MsgBoxStyle.Critical, "Kontrola dat")
                My.Forms.KontrolaDat.ButtonVysledekKontroly.Visible = True
                My.Forms.KontrolaDat.ButtonKontrolaDat.Visible = False
                'strVysledekKontrolyDat = False

            End If


            rsKontrola.Close()
            cn.Close()


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub subZapisKontrola(ByVal strIDObjednavka As Integer, ByVal strZakaznik As String, ByVal strDatumObjOd As Date, ByVal strDatumObjDo As Date, ByVal strPopisChyby As String, ByVal strIDZakaznika As Integer)

        ''''''''''''''''''''''''''''
        ' Zápis do tblKontrola
        ''''''''''''''''''''''''''''

        Try

            Dim cn As New ADODB.Connection
            Dim rsKontrola As New ADODB.Recordset

            cn.Open(con)
            rsKontrola.Open("tblKontrolaDat", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            Dim strDatObjOd As String = Format(strDatumObjOd, "Short Date")
            Dim strDatObjDo As String = Format(strDatumObjDo, "Short Date")

            rsKontrola.AddNew()

            rsKontrola.Fields("ID_Objednavka").Value = strIDObjednavka
            rsKontrola.Fields("ZakaznikJmeno").Value = strZakaznik

            ' ošetření hodnoty Null
            If strDatumObjOd = "01.01.1900" Then
                rsKontrola.Fields("DatumOd").Value = ""
            Else
                rsKontrola.Fields("DatumOd").Value = strDatObjOd
            End If

            If strDatumObjDo = "01.01.1900" Then
                rsKontrola.Fields("DatumDo").Value = ""
            Else
                rsKontrola.Fields("DatumDo").Value = strDatObjDo
            End If

            rsKontrola.Fields("PopisChyby").Value = strPopisChyby
            rsKontrola.Fields("ID_Zakaznika").Value = strIDZakaznika
            rsKontrola.Update()

            rsKontrola.Close()
            cn.Close()


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub subKontrolaObsazenosti()

        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        ' Kontrola Obsazenosti pokojů
        ' Tato procedura se spouští z modulu subKontrola
        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

        Dim strFilter As String = ""

        Dim cn As New ADODB.Connection
        Dim rsObs As New ADODB.Recordset
        Dim rsObj As New ADODB.Recordset
        Dim rsZak As New ADODB.Recordset
        Dim rsKontrola As New ADODB.Recordset

        Dim strIDObjednavky As Integer = 0
        Dim strUbytovanoCelkem As Integer = 0
        Dim strUbytovanoObsazenost As Integer = 0
        Dim strRecordCount As Integer = 0

        Dim i As Integer = 0

        Dim strDatFltOd As Date
        Dim strDatFltDo As Date

        strKontrolaBezZavad = True

        Try

            cn.Open(con)
            rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsKontrola.Open("tblKontrolaDat", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            ' Výběr objednávek pro kontrolu
            If strKontrolaObsazenostiPokoju = True Then
                strDatFltOd = DOd
                strDatFltDo = DDo
            Else
                strDatFltOd = DOd
                strDatFltDo = DDo
            End If

            strFilter = "(" & "DatumOd>=#" & strDatFltOd & "# And " & "DatumOd<=#" & strDatFltDo & "# And " & "Zruseno=False" & " And " & "Ubytovani=True" & ")" _
                        & " Or " _
                        & "(" & "DatumDo>=#" & strDatFltOd & "# And " & "DatumDo<=#" & strDatFltDo & "# And " & "Zruseno=False" & " And " & "Ubytovani=True" & ")" _
                        & " Or " _
                        & "(" & "DatumOd<=#" & strDatFltOd & "# And " & "DatumDo>=#" & strDatFltDo & "# And  " & "Zruseno=False" & " And " & "Ubytovani=True" & ")" _
                        & " Or " _
                        & "(" & "DatumOd>=#" & strDatFltOd & "# And " & "DatumDo<=#" & strDatFltDo & "# And " & "Zruseno=False" & " And " & "Ubytovani=True" & ")"

            rsObj.Filter = strFilter

            ' Konec když neexistují objednávky
            If rsObj.BOF And rsObj.EOF Then Exit Sub


            ' Počet vybraných objednávek
            If rsObj.BOF Or rsObj.EOF Then
                strKontrolaObsazenostiPokojuVysledek = 3
                Call subZapisKontrola(0, "", strDatFltOd, strDatFltDo, "Ve vybraném intervalu nejsou žádné objednávky.", 0)
                Exit Sub
            Else
                strKontrolaObsazenostiPokojuVysledek = 1
                i = rsObj.RecordCount
            End If


            ' Nastavení Progress Bar
            If strRezimOpravyChybKontrolyDat = False Then
                My.Forms.KontrolaDat.ProgressBar2.Maximum = i
                My.Forms.KontrolaDat.ProgressBar2.Value = 0
                My.Forms.KontrolaDat.ProgressBar2.Visible = True

                My.Forms.KontrolaDat.LabelProgress.Visible = True
                My.Forms.KontrolaDat.LabelProgress.Text = "Kontrola obsazenosti pokojů"
                My.Forms.KontrolaDat.LabelProgress.Refresh()
            Else
                My.Forms.ProgressBar.ProgressBar2.Maximum = i
                My.Forms.ProgressBar.ProgressBar2.Value = 0
                My.Forms.ProgressBar.ProgressBar2.Visible = True

                My.Forms.ProgressBar.LabelProgress.Visible = True
                My.Forms.ProgressBar.LabelProgress.Text = "Kontrola obsazenosti pokojů"
                My.Forms.ProgressBar.LabelProgress.Refresh()

            End If

            ''''''''''''''''''''''''''''''''''
            ' Kontrola objednávek
            ''''''''''''''''''''''''''''''''''
            rsObj.MoveFirst()
            strPocetObjednavek = 0

            Do While Not rsObj.BOF And Not rsObj.EOF

                ' Nastavení Progress Bar
                If strRezimOpravyChybKontrolyDat = False Then
                    My.Forms.KontrolaDat.ProgressBar2.Value = My.Forms.KontrolaDat.ProgressBar2.Value + 1
                Else
                    'My.Forms.KontrolaDatCelkova.ProgressBar2.Value = My.Forms.KontrolaDatCelkova.ProgressBar2.Value + 1
                    My.Forms.ProgressBar.ProgressBar2.Value = My.Forms.ProgressBar.ProgressBar2.Value + 1
                End If

                strIDObjednavky = rsObj.Fields("ID").Value

                If strIDObjednavky = 358 Then
                    MsgBox("STOP")
                End If

                strPocetObjednavek = strPocetObjednavek + 1
                strIDZakaznika = rsObj.Fields("ID_Zakaznik").Value
                strCisloObjednavky = strIDObjednavky

                ' Naplnění datumů objednávky
                strDatObjOd = rsObj.Fields("DatumOd").Value
                strDatObjDo = rsObj.Fields("DatumDo").Value

                ' Uložení jména zákazníka do proměnné
                strFilter = "ID=" & rsObj.Fields("ID_Zakaznik").Value
                rsZak.Filter = strFilter
                strJmenoZakaznika = rsZak.Fields("Prijmeni").Value & " " & rsZak.Fields("Jmeno").Value

                ' Požadavek na ubytování - počet osob
                strUbytovanoCelkem = rsObj.Fields("Dospeli").Value + rsObj.Fields("Deti_6_15").Value + rsObj.Fields("Deti_2_6").Value + rsObj.Fields("Deti_0_2").Value

                ' Kontrola nenulového počtu dnů na ubytování
                If subPocetNoci(strDatObjDo, strDatObjOd) = 0 Then
                    Call subZapisKontrola(strIDObjednavky, strJmenoZakaznika, strDatObjOd, strDatObjDo, "Počet nocí ubytování je 0.", strIDZakaznika)
                End If

                ''''''''''''''''''''''''''''
                ' OBSAZENOST
                ''''''''''''''''''''''''''''
                ' Výběr pokojů z tblObsazenost
                strFilter = "ID_Objednavka=" & rsObj.Fields("ID").Value
                rsObs.Filter = strFilter

                ' Kontrola položek NULL a nahrazení nulou
                Do While Not rsObs.BOF And Not rsObs.EOF
                    If IsDBNull(rsObs.Fields("PocetNoci").Value) Then
                        rsObs.Fields("PocetNoci").Value = rsObj.Fields("PocetNoci").Value
                        rsObs.Update()
                    End If

                    If IsDBNull(rsObs.Fields("Dospeli").Value) Then
                        rsObs.Fields("Dospeli").Value = 0
                        rsObs.Update()
                    End If

                    If IsDBNull(rsObs.Fields("Deti_6_15").Value) Then
                        rsObs.Fields("Deti_6_15").Value = 0
                        rsObs.Update()
                    End If

                    If IsDBNull(rsObs.Fields("Deti_2_6").Value) Then
                        rsObs.Fields("Deti_2_6").Value = 0
                        rsObs.Update()
                    End If

                    If IsDBNull(rsObs.Fields("Deti_0_2").Value) Then
                        rsObs.Fields("Deti_0_2").Value = 0
                        rsObs.Update()
                    End If

                    If IsDBNull(rsObs.Fields("PristylkaPocet").Value) Then
                        rsObs.Fields("PristylkaPocet").Value = 0
                        rsObs.Update()
                    End If

                    If IsDBNull(rsObs.Fields("Pes").Value) Then
                        rsObs.Fields("Pes").Value = 0
                        rsObs.Update()
                    End If

                    rsObs.MoveNext()
                Loop

                If Not rsObs.BOF Then
                    rsObs.MoveFirst()
                End If

                If rsObs.BOF Or rsObs.EOF Then
                    Call subZapisKontrola(strIDObjednavky, strJmenoZakaznika, strDatObjOd, strDatObjDo, "Není uvedeno ve kterých pokojích byl zákazník ubytován.", strIDZakaznika)
                    strKontrolaBezZavad = False
                Else
                    strUbytovanoObsazenost = 0
                    Do While Not rsObs.BOF And Not rsObs.EOF
                        strUbytovanoObsazenost = strUbytovanoObsazenost + rsObs.Fields("Dospeli").Value + rsObs.Fields("Deti_6_15").Value + rsObs.Fields("Deti_2_6").Value + rsObs.Fields("Deti_0_2").Value
                        rsObs.MoveNext()
                    Loop

                    rsObs.MoveFirst()

                    If strUbytovanoCelkem <> strUbytovanoObsazenost Then
                        Call subZapisKontrola(strIDObjednavky, strJmenoZakaznika, strDatObjOd, strDatObjDo, "Nesouhlasí požadavek na ubytování v objednávce a počet ubytovaných v pokojích.", strIDZakaznika)
                    End If

                    ' Kontrola položky Počet nocí v tblObsazenost
                    Do While Not rsObs.BOF And Not rsObs.EOF
                        If IsDBNull(rsObs.Fields("PocetNoci").Value) Or rsObs.Fields("PocetNoci").Value = 0 Then
                            rsObs.Fields("PocetNoci").Value = rsObj.Fields("PocetNoci").Value
                            rsObs.Update()
                            Call subZapisKontrola(strIDObjednavky, strJmenoZakaznika, strDatObjOd, strDatObjDo, "V tblObsazenost není uveden Počet nocí.", strIDZakaznika)
                        End If
                        rsObs.MoveNext()
                    Loop
                End If

                rsObj.MoveNext()
            Loop

            ' Nastavení Progress Bar
            If strRezimOpravyChybKontrolyDat = False Then
                My.Forms.KontrolaDat.ProgressBar2.Visible = False
                My.Forms.KontrolaDat.LabelProgress.Visible = False
            Else
                My.Forms.ProgressBar.ProgressBar2.Visible = False
                My.Forms.ProgressBar.LabelProgress.Visible = False
            End If

            rsObs.Close()
            rsObj.Close()
            rsZak.Close()
            rsKontrola.Close()
            cn.Close()


        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Private Function subPocetNoci(ByVal dt1 As DateTime, ByVal dt2 As DateTime)

        ' Výpočet počtu nocí
        Dim ts As TimeSpan

        ts = (dt1 - dt2)
        Return ts.TotalDays

    End Function

    Public Sub subKontrolaCenyZaCelyDum()

        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        ' Kontrola výpočtu Ceny za celý dům
        ' Tato procedura se spouští z modulu subKontrola
        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        Try

            Dim cn As New ADODB.Connection
            Dim rsPlaSou As New ADODB.Recordset
            Dim rsObj As New ADODB.Recordset
            Dim rsZak As New ADODB.Recordset
            Dim rsKontrola As New ADODB.Recordset
            Dim strIDObjednavky As Integer = 0
            Dim strDatumOd As Date
            Dim strDatumDo As Date

            Dim strFilter As String = ""
            Dim i As Integer = 0

            strKontrolaBezZavad = True

            cn.Open(con)
            rsPlaSou.Open("tblPlatbyZaUbytovaniSouhrn", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsKontrola.Open("tblKontrolaDat", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            ' Výběr objednávek pro kontrolu
            Dim strDatFltOd As Date
            Dim strDatFltDo As Date

            strDatFltOd = DOd
            strDatFltDo = DDo

            strFilter = "(" & "DatumOd>=#" & strDatFltOd & "# And " & "DatumOd<=#" & strDatFltDo & "# And " & "Zruseno=False" & " And " & "Ubytovani=True" & ")" _
                  & " Or " _
                  & "(" & "DatumDo>=#" & strDatFltOd & "# And " & "DatumDo<=#" & strDatFltDo & "# And " & "Zruseno=False" & " And " & "Ubytovani=True" & ")" _
                  & " Or " _
                  & "(" & "DatumOd<=#" & strDatFltOd & "# And " & "DatumDo>=#" & strDatFltDo & "# And  " & "Zruseno=False" & " And " & "Ubytovani=True" & ")" _
                  & " Or " _
                  & "(" & "DatumOd>=#" & strDatFltOd & "# And " & "DatumDo<=#" & strDatFltDo & "# And " & "Zruseno=False" & " And " & "Ubytovani=True" & ")"

            rsObj.Filter = strFilter

            ' Nastavení Progress Bar
            i = rsObj.RecordCount

            If strRezimOpravyChybKontrolyDat = False Then
                My.Forms.KontrolaDat.ProgressBar2.Maximum = i
                My.Forms.KontrolaDat.ProgressBar2.Value = 0
                My.Forms.KontrolaDat.ProgressBar2.Visible = True

                My.Forms.KontrolaDat.LabelProgress.Visible = True
                My.Forms.KontrolaDat.LabelProgress.Text = "Kontrola ceny za celý dům"
                My.Forms.KontrolaDat.LabelProgress.Refresh()
            Else
                My.Forms.ProgressBar.ProgressBar2.Maximum = i
                My.Forms.ProgressBar.ProgressBar2.Value = 0
                My.Forms.ProgressBar.ProgressBar2.Visible = True

                My.Forms.ProgressBar.LabelProgress.Visible = True
                My.Forms.ProgressBar.LabelProgress.Text = "Kontrola ceny za celý dům"
                My.Forms.ProgressBar.LabelProgress.Refresh()
            End If

            ' Prohledání Objednávek
            Do While Not rsObj.BOF And Not rsObj.EOF

                ' Nastavení Progress Bar
                If strRezimOpravyChybKontrolyDat = False Then
                    My.Forms.KontrolaDat.ProgressBar2.Value = My.Forms.KontrolaDat.ProgressBar2.Value + 1
                Else
                    My.Forms.ProgressBar.ProgressBar2.Value = My.Forms.ProgressBar.ProgressBar2.Value + 1
                End If

                ' Uložení čísla objednávky, jména zákazníka a datumů Od a Do do proměnných
                strIDObjednavky = rsObj.Fields("ID").Value
                strDatumOd = rsObj.Fields("DatumOd").Value
                strDatumDo = rsObj.Fields("DatumDo").Value
                strFilter = "ID=" & rsObj.Fields("ID_Zakaznik").Value
                rsZak.Filter = strFilter
                strJmenoZakaznika = rsZak.Fields("Prijmeni").Value & " " & rsZak.Fields("Jmeno").Value
                strIDZakaznika = rsObj.Fields("ID_Zakaznik").Value

                ' Prohledání tblPlatbyZaUbytovaniSouhrn
                strFilter = "ID_Obj=" & rsObj.Fields("ID").Value
                rsPlaSou.Filter = strFilter

                Do While Not rsPlaSou.BOF And Not rsPlaSou.EOF
                    If rsPlaSou.Fields("CenaZaDum").Value = True Then
                        If rsPlaSou.Fields("ID_Bud").Value = 0 Then
                            Call subZapisKontrola(strIDObjednavky, strJmenoZakaznika, strDatumOd, strDatumDo, "Pro metodu výpočtu 'Cena za dům' není stanovena budova.", strIDZakaznika)
                            strKontrolaBezZavad = False
                        End If
                    Else
                        If rsPlaSou.Fields("ID_Bud").Value > 0 Then
                            Call subZapisKontrola(strIDObjednavky, strJmenoZakaznika, strDatumOd, strDatumDo, "Pro metodu výpočtu 'Dle ceníku' je stanovena budova.", strIDZakaznika)
                            strKontrolaBezZavad = False
                        End If
                    End If

                    rsPlaSou.MoveNext()
                Loop

                rsObj.MoveNext()
            Loop

            rsPlaSou.Close()
            rsObj.Close()
            rsZak.Close()
            rsKontrola.Close()
            cn.Close()


            ' Nastavení Progress Bar
            If strRezimOpravyChybKontrolyDat = False Then
                My.Forms.KontrolaDat.ProgressBar2.Visible = False
                My.Forms.KontrolaDat.LabelProgress.Visible = False
            Else
                My.Forms.ProgressBar.ProgressBar2.Visible = False
                My.Forms.ProgressBar.LabelProgress.Visible = False
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Public Sub SubKontrolaCeniku()
        Try
            Dim cn As New ADODB.Connection
            Dim rsPlaSou As New ADODB.Recordset
            Dim rsObj As New ADODB.Recordset
            Dim rsZak As New ADODB.Recordset
            Dim rsKontrola As New ADODB.Recordset
            Dim strIDObjednavky As Integer = 0
            Dim strDatumOd As Date
            Dim strDatumDo As Date

            Dim strFilter As String = ""
            Dim i As Integer = 0

            strKontrolaBezZavad = True

            cn.Open(con)
            rsPlaSou.Open("tblPlatbyZaUbytovaniSouhrn", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsKontrola.Open("tblKontrolaDat", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            ' Výběr objednávek pro kontrolu
            Dim strDatFltOd As Date
            Dim strDatFltDo As Date

            strDatFltOd = DOd
            strDatFltDo = DDo

            strFilter = "(" & "DatumOd>=#" & strDatFltOd & "# And " & "DatumOd<=#" & strDatFltDo & "# And " & "Zruseno=False" & " And " & "Ubytovani=True" & ")" _
                  & " Or " _
                  & "(" & "DatumDo>=#" & strDatFltOd & "# And " & "DatumDo<=#" & strDatFltDo & "# And " & "Zruseno=False" & " And " & "Ubytovani=True" & ")" _
                  & " Or " _
                  & "(" & "DatumOd<=#" & strDatFltOd & "# And " & "DatumDo>=#" & strDatFltDo & "# And  " & "Zruseno=False" & " And " & "Ubytovani=True" & ")" _
                  & " Or " _
                  & "(" & "DatumOd>=#" & strDatFltOd & "# And " & "DatumDo<=#" & strDatFltDo & "# And " & "Zruseno=False" & " And " & "Ubytovani=True" & ")"

            rsObj.Filter = strFilter

            ' Nastavení Progress Bar
            i = rsObj.RecordCount

            If strRezimOpravyChybKontrolyDat = False Then
                My.Forms.KontrolaDat.ProgressBar2.Maximum = i
                My.Forms.KontrolaDat.ProgressBar2.Value = 0
                My.Forms.KontrolaDat.ProgressBar2.Visible = True

                My.Forms.KontrolaDat.LabelProgress.Visible = True
                My.Forms.KontrolaDat.LabelProgress.Text = "Kontrola nastavení ceníku u plateb"
                My.Forms.KontrolaDat.LabelProgress.Refresh()
            Else
                My.Forms.ProgressBar.ProgressBar2.Maximum = i
                My.Forms.ProgressBar.ProgressBar2.Value = 0
                My.Forms.ProgressBar.ProgressBar2.Visible = True

                My.Forms.ProgressBar.LabelProgress.Visible = True
                My.Forms.ProgressBar.LabelProgress.Text = "Kontrola nastavení ceníku u plateb"
                My.Forms.ProgressBar.LabelProgress.Refresh()
            End If

            ' Prohledání Objednávek
            Do While Not rsObj.BOF And Not rsObj.EOF

                ' Nastavení Progress Bar
                If strRezimOpravyChybKontrolyDat = False Then
                    My.Forms.KontrolaDat.ProgressBar2.Value = My.Forms.KontrolaDat.ProgressBar2.Value + 1
                Else
                    My.Forms.ProgressBar.ProgressBar2.Value = My.Forms.ProgressBar.ProgressBar2.Value + 1
                End If

                ' Uložení čísla objednávky, jména zákazníka a datumů Od a Do do proměnných
                strIDObjednavky = rsObj.Fields("ID").Value
                strDatumOd = rsObj.Fields("DatumOd").Value
                strDatumDo = rsObj.Fields("DatumDo").Value
                strFilter = "ID=" & rsObj.Fields("ID_Zakaznik").Value
                rsZak.Filter = strFilter
                strJmenoZakaznika = rsZak.Fields("Prijmeni").Value & " " & rsZak.Fields("Jmeno").Value
                strIDZakaznika = rsObj.Fields("ID_Zakaznik").Value

                ' Prohledání tblPlatbyZaUbytovaniSouhrn

                strFilter = "ID_Obj=" & rsObj.Fields("ID").Value
                rsPlaSou.Filter = strFilter

                ' Neexistuje zápis v tblPlatbyZaUbytovaniSouhrn
                If rsPlaSou.RecordCount = 0 Then
                    Call subZapisKontrola(strIDObjednavky, strJmenoZakaznika, strDatumOd, strDatumDo, "Pro metodu výpočtu 'Cena dle ceníku' není stanoven ceník.", strIDZakaznika)
                    strKontrolaBezZavad = False
                End If

                ' Zápis v tblPlatbyZaUbytovaniSouhrn existuje
                Do While Not rsPlaSou.BOF And Not rsPlaSou.EOF
                    If rsPlaSou.Fields("PlatneCeniky").Value = True Then

                        If IsDBNull(rsPlaSou.Fields("ID_Cenik").Value) Then
                            Call subZapisKontrola(strIDObjednavky, strJmenoZakaznika, strDatumOd, strDatumDo, "Pro metodu výpočtu 'Cena dle ceníku' není stanoven ceník.", strIDZakaznika)
                            strKontrolaBezZavad = False
                        Else
                            If rsPlaSou.Fields("ID_Cenik").Value = 0 Then
                                Call subZapisKontrola(strIDObjednavky, strJmenoZakaznika, strDatumOd, strDatumDo, "Pro metodu výpočtu 'Cena dle ceníku' není stanoven ceník.", strIDZakaznika)
                                strKontrolaBezZavad = False
                            End If
                        End If

                    Else
                        'If rsPlaSou.Fields("ID_Bud").Value > 0 Then
                        '    Call subZapisKontrola(strIDObjednavky, strJmenoZakaznika, strDatumOd, strDatumDo, "Pro metodu výpočtu 'Cena dle ceníku' je stanoven ceník.", strIDZakaznika)
                        'strKontrolaBezZavad = False
                        'End If
                        strKontrolaBezZavad = True
                    End If

                    rsPlaSou.MoveNext()
                Loop

                rsObj.MoveNext()
            Loop

            rsPlaSou.Close()
            rsObj.Close()
            rsZak.Close()
            rsKontrola.Close()
            cn.Close()


            ' Nastavení Progress Bar
            If strRezimOpravyChybKontrolyDat = False Then
                My.Forms.KontrolaDat.ProgressBar2.Visible = False
                My.Forms.KontrolaDat.LabelProgress.Visible = False
            Else
                My.Forms.ProgressBar.ProgressBar2.Visible = False
                My.Forms.ProgressBar.LabelProgress.Visible = False
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Public Sub subKontrolaPoctuUbytovanych(ByVal strMessage As String)

        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        ' Kontrola počtu ubytovaných na pokojích (obsazenost) s celkovým požadavkem na ubytování v tblObjednavka
        ' Tato procedura se spouští pouze z formuláře Obsazenost !!!
        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        ' Když strMessage="ANO", pak se zobrazí okno s výsledkem kontroly.
        ' Když strMessage="NE", pak se výsledek kontroly zapíše do tabulky tblKontrola a vyvolá se v okně Kontrola.

        Try

            Dim strObjednanoDospeli As Integer = 0
            Dim strObjednanoDeti6_15 As Integer = 0
            Dim strObjednanoDeti2_6 As Integer = 0
            Dim strObjednanoDeti0_2 As Integer = 0
            Dim strObjednanoPes As Integer = 0
            'Dim strObjednanoPristylka As Integer = 0

            Dim strUbytovanoDospeli As Integer = 0
            Dim strUbytovanoDeti6_15 As Integer = 0
            Dim strUbytovanoDeti2_6 As Integer = 0
            Dim strUbytovanoDeti0_2 As Integer = 0
            Dim strUbytovanoPes As Integer = 0
            'Dim strUbytovanoPristylka As Integer = 0

            Dim strUbytovanoDospeli_Suma As Integer = 0
            Dim strUbytovanoDeti6_15_Suma As Integer = 0
            Dim strUbytovanoDeti2_6_Suma As Integer = 0
            Dim strUbytovanoDeti0_2_Suma As Integer = 0
            Dim strUbytovanoPes_Suma As Integer = 0
            'Dim strUbytovanoPristylka_Suma As Integer = 0

            Dim strDatumOd As Date
            Dim strDatumDo As Date

            Dim cn As New ADODB.Connection
            Dim rsObj As New ADODB.Recordset

            Dim strFilter As String

            cn.Open(con)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            strIDObjednavka = strID_Objednavka
            strIDZakaznika = strID_Zakaznik

            strFilter = "ID=" & strIDObjednavka
            rsObj.Filter = strFilter

            strDatumOd = rsObj.Fields("DatumOd").Value
            strDatumDo = rsObj.Fields("DatumDo").Value

            'Počty objednaných
            strObjednanoDospeli = rsObj.Fields("Dospeli").Value
            If IsDBNull(strObjednanoDospeli) Then strObjednanoDospeli = 0

            strObjednanoDeti6_15 = rsObj.Fields("Deti_6_15").Value
            If IsDBNull(strObjednanoDeti6_15) Then strObjednanoDeti6_15 = 0

            strObjednanoDeti2_6 = rsObj.Fields("Deti_2_6").Value
            If IsDBNull(strObjednanoDeti2_6) Then strObjednanoDeti2_6 = 0

            strObjednanoDeti0_2 = rsObj.Fields("Deti_0_2").Value
            If IsDBNull(strObjednanoDeti0_2) Then strObjednanoDeti0_2 = 0

            strObjednanoPes = rsObj.Fields("PesPocet").Value
            If IsDBNull(strObjednanoPes) Then strObjednanoPes = 0

            Dim strPocetRadkuDGV As Integer = 0
            strPocetRadkuDGV = My.Forms.Obsazenost.TblObsazenostDataGridView.RowCount
            Dim strRadek As Integer = 0

            ' Počet ubytovaných
            Do While strRadek < strPocetRadkuDGV - 1

                If IsDBNull(My.Forms.Obsazenost.TblObsazenostDataGridView(4, strRadek).Value) Then
                    strUbytovanoDospeli = 0
                Else
                    strUbytovanoDospeli = My.Forms.Obsazenost.TblObsazenostDataGridView(4, strRadek).Value
                End If
                strUbytovanoDospeli_Suma = strUbytovanoDospeli_Suma + strUbytovanoDospeli

                If IsDBNull(My.Forms.Obsazenost.TblObsazenostDataGridView(5, strRadek).Value) Then
                    strUbytovanoDeti6_15 = 0
                Else
                    strUbytovanoDeti6_15 = My.Forms.Obsazenost.TblObsazenostDataGridView(5, strRadek).Value
                End If
                strUbytovanoDeti6_15_Suma = strUbytovanoDeti6_15_Suma + strUbytovanoDeti6_15

                If IsDBNull(My.Forms.Obsazenost.TblObsazenostDataGridView(6, strRadek).Value) Then
                    strUbytovanoDeti2_6 = 0
                Else
                    strUbytovanoDeti2_6 = My.Forms.Obsazenost.TblObsazenostDataGridView(6, strRadek).Value
                End If
                strUbytovanoDeti2_6_Suma = strUbytovanoDeti2_6_Suma + strUbytovanoDeti2_6

                If IsDBNull(My.Forms.Obsazenost.TblObsazenostDataGridView(7, strRadek).Value) Then
                    strUbytovanoDeti0_2 = 0
                Else
                    strUbytovanoDeti0_2 = My.Forms.Obsazenost.TblObsazenostDataGridView(7, strRadek).Value
                End If
                strUbytovanoDeti0_2_Suma = strUbytovanoDeti0_2_Suma + strUbytovanoDeti0_2

                If IsDBNull(My.Forms.Obsazenost.TblObsazenostDataGridView(8, strRadek).Value) Then
                    strUbytovanoPes = 0
                Else
                    strUbytovanoPes = My.Forms.Obsazenost.TblObsazenostDataGridView(8, strRadek).Value
                End If
                strUbytovanoPes_Suma = strUbytovanoPes_Suma + strUbytovanoPes

                'If IsDBNull(My.Forms.Obsazenost.TblObsazenostDataGridView(8, strRadek).Value) Then
                '    strUbytovanoPristylka = 0
                'Else
                '    strUbytovanoPristylka = My.Forms.Obsazenost.TblObsazenostDataGridView(8, strRadek).Value
                'End If
                'strUbytovanoPristylka_Suma = strUbytovanoPristylka_Suma + strUbytovanoPristylka

                strRadek = strRadek + 1
            Loop

            ' Zpracování výsledku kontroly ubytování (Messages)
            ' 1  kontrola bez závad
            ' 2  chyba v počtu Dospělí
            ' 3  chyba v počtu Děti_6_15
            ' 4  chyba v počtu Děti_2_6
            ' 5  chyba v počtu Děti_0_2
            ' 6  chyba v počtu Pes

            strVysledekKontrolyUbytovani = 1
            strStringChybaUbytovani = ""

            '' Součet Ubytováno Dospělí a UbytovánoPřistýlka
            'strUbytovanoDospeli_Suma = strUbytovanoDospeli_Suma + strUbytovanoPristylka_Suma

            ' Porovnání objednaných a ubytovaných
            If strObjednanoDospeli <> strUbytovanoDospeli_Suma Then
                strVysledekKontrolyUbytovani = 2

                'If strMessage = "ANO" Then
                strStringChybaUbytovani = "Objednávka číslo " & strIDObjednavka & "    Zákazník: " & strZakaznik & vbCrLf _
                    & "Dospělí:      " & "objednáno " _
                    & strObjednanoDospeli & "   ubytováno " _
                    & strUbytovanoDospeli_Suma
                'Else
                Call subZapisKontrola(strIDObjednavka, strZakaznik, strDatumOd, strDatumDo, "Nesouhlasí ubytování Dospělí. Objednáno: " & strObjednanoDospeli & ", Ubytováno: " & strUbytovanoDospeli_Suma, strIDZakaznika)
                'End If

            End If

            If strObjednanoDeti6_15 <> strUbytovanoDeti6_15_Suma Then

                strVysledekKontrolyUbytovani = 3
                'If strMessage = "ANO" Then
                If strStringChybaUbytovani = "" Then
                    strStringChybaUbytovani = "Objednávka číslo " & strIDObjednavka & "    Zákazník: " & strZakaznik & vbCrLf _
                        & "Děti 6-15:   " & "objednáno " _
                        & strObjednanoDeti6_15 & "   ubytováno: " _
                        & strUbytovanoDeti6_15_Suma
                Else
                    strStringChybaUbytovani = strStringChybaUbytovani & vbCrLf _
                    & "Děti 6-15:   " & "objednáno " _
                    & strObjednanoDeti6_15 & "   ubytováno: " _
                    & strUbytovanoDeti6_15_Suma
                End If
                Call subZapisKontrola(strIDObjednavka, strZakaznik, strDatumOd, strDatumDo, "Nesouhlasí ubytování Děti 6-15. Objednáno: " & strObjednanoDeti6_15 & ", Ubytováno: " & strUbytovanoDeti6_15_Suma, strIDZakaznika)
            End If

            If strObjednanoDeti2_6 <> strUbytovanoDeti2_6_Suma Then

                strVysledekKontrolyUbytovani = 4

                'If strMessage = "ANO" Then
                If strStringChybaUbytovani = "" Then
                    strStringChybaUbytovani = "Objednávka číslo " & strIDObjednavka & "    Zákazník: " & strZakaznik & vbCrLf _
                    & "Děti 2-6:     " & "objednáno " _
                    & strObjednanoDeti2_6 & "   ubytováno: " _
                    & strUbytovanoDeti2_6_Suma
                Else
                    strStringChybaUbytovani = strStringChybaUbytovani & vbCrLf _
                    & "Děti 2-6:     " & "objednáno " _
                    & strObjednanoDeti2_6 & "   ubytováno: " _
                    & strUbytovanoDeti2_6_Suma
                End If
                Call subZapisKontrola(strIDObjednavka, strZakaznik, strDatumOd, strDatumDo, "Nesouhlasí ubytování Děti 2-6. Objednáno: " & strObjednanoDeti2_6 & ", Ubytováno: " & strUbytovanoDeti2_6_Suma, strIDZakaznika)
            End If

            If strObjednanoDeti0_2 <> strUbytovanoDeti0_2_Suma Then
                strVysledekKontrolyUbytovani = 5

                'If strMessage = "ANO" Then
                If strStringChybaUbytovani = "" Then
                    strStringChybaUbytovani = "Objednávka číslo " & strIDObjednavka & "    Zákazník: " & strZakaznik & vbCrLf _
                    & "Děti 0-2:     " & "objednáno " _
                    & strObjednanoDeti0_2 & "   ubytováno: " _
                    & strUbytovanoDeti0_2_Suma
                Else
                    strStringChybaUbytovani = strStringChybaUbytovani & vbCrLf _
                    & "Děti 0-2:     " & "objednáno " _
                    & strObjednanoDeti0_2 & "   ubytováno: " _
                    & strUbytovanoDeti0_2_Suma
                End If
                Call subZapisKontrola(strIDObjednavka, strZakaznik, strDatumOd, strDatumDo, "Nesouhlasí ubytování Děti 0-2. Objednáno: " & strObjednanoDeti0_2 & ", Ubytováno: " & strUbytovanoDeti0_2_Suma, strIDZakaznika)
            End If

            If strObjednanoPes <> strUbytovanoPes_Suma Then
                strVysledekKontrolyUbytovani = 6

                'If strMessage = "ANO" Then
                If strStringChybaUbytovani = "" Then
                    strStringChybaUbytovani = "Objednávka číslo " & strIDObjednavka & "    Zákazník: " & strZakaznik & vbCrLf _
                    & "Pes:             " & "objednáno: " _
                    & strObjednanoPes & "   ubytováno: " & strUbytovanoPes_Suma
                Else
                    strStringChybaUbytovani = strStringChybaUbytovani & vbCrLf _
                    & "Pes:             " & "objednáno: " _
                    & strObjednanoPes & "   ubytováno: " & strUbytovanoPes_Suma
                End If
                Call subZapisKontrola(strIDObjednavka, strZakaznik, strDatumOd, strDatumDo, "Nesouhlasí nastavení Pes. Objednáno: " & strObjednanoPes & ", Ubytováno: " & strUbytovanoPes_Suma, strIDZakaznika)
            End If

            'If strUbytovanoPristylka > 0 Then

            '    If strMessage = "ANO" Then
            '        If strStringChybaUbytovani = "" Then
            '            strStringChybaUbytovani = "Objednávka číslo " & strIDObjednavka & "    Zákazník: " & strZakaznik & vbCrLf _
            '            & "Přistýlka ubytováno: " & strUbytovanoPristylka_Suma
            '        Else
            '            strStringChybaUbytovani = strStringChybaUbytovani & vbCrLf _
            '            & "Přistýlka ubytováno: " & strUbytovanoPristylka_Suma
            '        End If
            '    Else
            '        'Call subZapisKontrola(strIDObjednavka, strZakaznik, strDatumOd, strDatumDo, "Nesouhlasí nastavení Pes. Objednáno: " & strObjednanoPes & ", Ubytováno: " & strUbytovanoPes_Suma, strIDZakaznika)
            '    End If

            'End If

            If strMessage = "ANO" Then
                If strVysledekKontrolyUbytovani = 1 Then
                    MsgBox("Kontrola ubytování bez závad.", MsgBoxStyle.Information, "Kontrola počtu ubytovaných")
                Else
                    MsgBox(strStringChybaUbytovani, MsgBoxStyle.Critical, "Kontrola počtu ubytovaných")
                End If
            End If

            rsObj.Close()
            cn.Close()


        Catch ex As System.Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Public Sub subVysledekKontroly()

        Try
            Select Case strVysledekKontrolyUbytovani
                Case 1
                    My.Forms.Obsazenost.TextBoxVysledekKontroly.Text = "Ubytování hostů v pořádku."
                    My.Forms.Obsazenost.TextBoxVysledekKontroly.BackColor = Color.GreenYellow
                    My.Forms.Obsazenost.TextBoxVysledekKontroly.ForeColor = Color.Maroon
                    My.Forms.Obsazenost.ButtonPlatba.Enabled = True
                    strNovaObjednavka = False
                    strNovaObsazenost = False
                Case 2
                    My.Forms.Obsazenost.TextBoxVysledekKontroly.Text = "Chyba v položce Dospělí (více F10)"
                    My.Forms.Obsazenost.TextBoxVysledekKontroly.BackColor = Color.Tomato
                    My.Forms.Obsazenost.TextBoxVysledekKontroly.ForeColor = Color.Yellow
                    My.Forms.Obsazenost.ButtonPlatba.Enabled = False
                Case 3
                    My.Forms.Obsazenost.TextBoxVysledekKontroly.Text = "Chyba v položce Děti 6-15 (více F10)"
                    My.Forms.Obsazenost.TextBoxVysledekKontroly.BackColor = Color.Tomato
                    My.Forms.Obsazenost.TextBoxVysledekKontroly.ForeColor = Color.Yellow
                    My.Forms.Obsazenost.ButtonPlatba.Enabled = False
                Case 4
                    My.Forms.Obsazenost.TextBoxVysledekKontroly.Text = "Chyba v položce Děti 2-6 (více F10)"
                    My.Forms.Obsazenost.TextBoxVysledekKontroly.BackColor = Color.Tomato
                    My.Forms.Obsazenost.TextBoxVysledekKontroly.ForeColor = Color.Yellow
                    My.Forms.Obsazenost.ButtonPlatba.Enabled = False
                Case 5
                    My.Forms.Obsazenost.TextBoxVysledekKontroly.Text = "Chyba v položce Děti 0-2 (více F10)"
                    My.Forms.Obsazenost.TextBoxVysledekKontroly.BackColor = Color.Tomato
                    My.Forms.Obsazenost.TextBoxVysledekKontroly.ForeColor = Color.Yellow
                    My.Forms.Obsazenost.ButtonPlatba.Enabled = False
                Case 6
                    My.Forms.Obsazenost.TextBoxVysledekKontroly.Text = "Chyba v položce Pes (více F10)"
                    My.Forms.Obsazenost.TextBoxVysledekKontroly.BackColor = Color.Tomato
                    My.Forms.Obsazenost.TextBoxVysledekKontroly.ForeColor = Color.Yellow
                    My.Forms.Obsazenost.ButtonPlatba.Enabled = False
                Case 7
                    My.Forms.Obsazenost.TextBoxVysledekKontroly.Text = "Není žádné ubytování"
                    My.Forms.Obsazenost.TextBoxVysledekKontroly.BackColor = Color.Tomato
                    My.Forms.Obsazenost.TextBoxVysledekKontroly.ForeColor = Color.Yellow
                    My.Forms.Obsazenost.ButtonPlatba.Enabled = False
            End Select

            My.Forms.Obsazenost.TextBoxVysledekKontroly.Refresh()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub subKontrolaPoctuUbytovanychZObjednavek(strMessage As Boolean)

        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        ' Kontrola počtu ubytovaných na pokojích (obsazenost) s celkovým požadavkem na ubytování v tblObjednavka
        ' Tato procedura se spouští pouze z formulářů Přehled objednávek a Objednávka !!!
        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        ' Když strMessage=TRUE, pak se zobrazí okno s výsledkem kontroly.
        ' Když strMessage=FALSE, pak se výsledek kontroly zapíše do tabulky tblKontrola a vyvolá se v okně Kontrola.

        Try

            Dim strObjednanoDospeli As Integer = 0
            Dim strObjednanoDeti6_15 As Integer = 0
            Dim strObjednanoDeti2_6 As Integer = 0
            Dim strObjednanoDeti0_2 As Integer = 0
            Dim strObjednanoPes As Integer = 0
            'Dim strObjednanoPristylka As Integer = 0

            Dim strUbytovanoDospeli As Integer = 0
            Dim strUbytovanoDeti6_15 As Integer = 0
            Dim strUbytovanoDeti2_6 As Integer = 0
            Dim strUbytovanoDeti0_2 As Integer = 0
            Dim strUbytovanoPes As Integer = 0
            'Dim strUbytovanoPristylka As Integer = 0

            Dim cn As New ADODB.Connection
            Dim rsObj As New ADODB.Recordset
            Dim rsObs As New ADODB.Recordset

            Dim strFilter As String

            cn.Open(con)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "ID=" & strID_Objednavka
            rsObj.Filter = strFilter
            strFilter = "ID_Objednavka=" & strID_Objednavka
            rsObs.Filter = strFilter

            strObjednanoDospeli = rsObj.Fields("Dospeli").Value
            strObjednanoDeti6_15 = rsObj.Fields("Deti_6_15").Value
            strObjednanoDeti2_6 = rsObj.Fields("Deti_2_6").Value
            strObjednanoDeti0_2 = rsObj.Fields("Deti_0_2").Value
            strObjednanoPes = rsObj.Fields("PesPocet").Value

            Do While Not rsObs.BOF And Not rsObs.EOF
                strUbytovanoDospeli = strUbytovanoDospeli + rsObs.Fields("Dospeli").Value
                strUbytovanoDeti6_15 = strUbytovanoDeti6_15 + rsObs.Fields("Deti_6_15").Value
                strUbytovanoDeti2_6 = strUbytovanoDeti2_6 + rsObs.Fields("Deti_2_6").Value
                strUbytovanoDeti0_2 = strUbytovanoDeti0_2 + rsObs.Fields("Deti_0_2").Value
                strUbytovanoPes = strUbytovanoPes + rsObs.Fields("Pes").Value
                'strUbytovanoPristylka = strUbytovanoPristylka + rsObs.Fields("PristylkaPocet").Value
                rsObs.MoveNext()
            Loop

            ' Výsledek kontroly ubytování
            strVysledekKontrolyUbytovani = 1

            If strObjednanoDospeli <> strUbytovanoDospeli Then
                If strObjednanoDospeli <> strUbytovanoDospeli Then
                    strVysledekKontrolyUbytovani = 2
                    strStringChybaUbytovani = "Nesouhlasí ubytování Dospělí." & vbCrLf & "Objednáno: " _
                        & strObjednanoDospeli & vbCrLf & "Ubytováno: " _
                        & strUbytovanoDospeli

                    If strMessage Then MsgBox(strStringChybaUbytovani, MsgBoxStyle.Critical, "Kontrola počtu ubytovaných")

                End If
            Else
                If strObjednanoDeti6_15 <> strUbytovanoDeti6_15 Then
                    strVysledekKontrolyUbytovani = 3
                    'If strObjednanoDeti6_15 <> strUbytovanoDeti6_15 + strUbytovanoPristylka Then
                    If strObjednanoDeti6_15 <> strUbytovanoDeti6_15 Then
                        'strStringChybaUbytovani = "Nesouhlasí ubytování Děti 6-15." & vbCrLf & "Objednáno: " _
                        '& strObjednanoDeti6_15 & vbCrLf & "Ubytováno: " _
                        '& strUbytovanoDeti6_15 + strUbytovanoPristylka
                        strStringChybaUbytovani = "Nesouhlasí ubytování Děti 6-15." & vbCrLf & "Objednáno: " _
                        & strObjednanoDeti6_15 & vbCrLf & "Ubytováno: " _
                        & strUbytovanoDeti6_15

                        If strMessage Then MsgBox(strStringChybaUbytovani, MsgBoxStyle.Critical, "Kontrola počtu ubytovaných")

                    End If
                Else
                    If strObjednanoDeti2_6 <> strUbytovanoDeti2_6 Then
                        strVysledekKontrolyUbytovani = 4
                        'If strObjednanoDeti2_6 <> strUbytovanoDeti2_6 + strUbytovanoPristylka Then
                        If strObjednanoDeti2_6 <> strUbytovanoDeti2_6 Then
                            'strStringChybaUbytovani = "Nesouhlasí ubytování Děti 2-6." & vbCrLf & "Objednáno: " _
                            '& strObjednanoDeti2_6 & vbCrLf & "Ubytováno: " _
                            '& strUbytovanoDeti2_6 + strUbytovanoPristylka
                            strStringChybaUbytovani = "Nesouhlasí ubytování Děti 2-6." & vbCrLf & "Objednáno: " _
                            & strObjednanoDeti2_6 & vbCrLf & "Ubytováno: " _
                            & strUbytovanoDeti2_6

                            If strMessage Then MsgBox(strStringChybaUbytovani, MsgBoxStyle.Critical, "Kontrola počtu ubytovaných")

                        End If
                    Else
                        If strObjednanoDeti0_2 <> strUbytovanoDeti0_2 Then
                            strVysledekKontrolyUbytovani = 5
                            'strStringChybaUbytovani = "Nesouhlasí ubytování Děti 0-2." & vbCrLf & "Objednáno: " _
                            '& strObjednanoDeti0_2 & vbCrLf & "Ubytováno: " _
                            '& strUbytovanoDeti0_2 + strUbytovanoPristylka
                            strStringChybaUbytovani = "Nesouhlasí ubytování Děti 0-2." & vbCrLf & "Objednáno: " _
                            & strObjednanoDeti0_2 & vbCrLf & "Ubytováno: " _
                            & strUbytovanoDeti0_2

                            If strMessage Then MsgBox(strStringChybaUbytovani, MsgBoxStyle.Critical, "Kontrola počtu ubytovaných")

                        Else
                            If strObjednanoPes <> strUbytovanoPes Then
                                strVysledekKontrolyUbytovani = 6
                                strStringChybaUbytovani = "Nesouhlasí nastavení Pes." & vbCrLf & "Objednáno: " _
                                & strObjednanoPes & vbCrLf & "Ubytováno: " & strUbytovanoPes

                                If strMessage Then MsgBox(strStringChybaUbytovani, MsgBoxStyle.Critical, "Kontrola počtu ubytovaných")

                            End If
                        End If
                    End If
                End If
            End If

            rsObj.Close()
            rsObs.Close()
            cn.Close()


        Catch ex As System.Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Public Sub subCelkovaKontrolaPoctuUbytovanych()

        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        ' Kontrola počtu ubytovaných na pokojích (obsazenost) s celkovým požadavkem na ubytování v tblObjednavka
        ' Tato procedura se spouští z modulu subKontrola
        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

        Try

            ' Celková kontrola počtu ubytovaných
            Dim strFilter As String = ""
            Dim strDatFltOd As Date
            Dim strDatFltDo As Date

            Dim cn As New ADODB.Connection
            Dim rsObj As New ADODB.Recordset

            strDatFltOd = DOd
            strDatFltDo = DDo

            cn.Open(con)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "(" & "DatumOd>=#" & strDatFltOd & "# AND " & "DatumOd<=#" & strDatFltDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                        & " OR " _
                        & "(" & "DatumDo>=#" & strDatFltOd & "# AND " & "DatumDo<=#" & strDatFltDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                        & " OR " _
                        & "(" & "DatumOd<=#" & strDatFltOd & "# AND " & "DatumDo>=#" & strDatFltDo & "# AND  " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                        & " OR " _
                        & "(" & "DatumOd>=#" & strDatFltOd & "# AND " & "DatumDo<=#" & strDatFltDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")"
            rsObj.Filter = strFilter

            If rsObj.BOF Or rsObj.EOF Then
                'Call subZapisKontrola(0, "", strDatFltOd, strDatFltDo, "Ve vybraném intervalu nejsou žádné objednávky pro kontrolu obsazenosti pokojů.", "")
                MsgBox("Ve vybraném intervalu nejsou žádné objednávky pro kontrolu obsazenosti pokojů.", MsgBoxStyle.Critical, "Systémová zpráva")
                Exit Sub
            End If

            ' Nastavení Progress Bar
            If strRezimOpravyChybKontrolyDat = False Then
                My.Forms.KontrolaDat.ProgressBar2.Maximum = rsObj.RecordCount
                My.Forms.KontrolaDat.ProgressBar2.Value = 0
                My.Forms.KontrolaDat.ProgressBar2.Visible = True

                My.Forms.KontrolaDat.LabelProgress.Visible = True
                My.Forms.KontrolaDat.LabelProgress.Text = "Kontrola počtu ubytovaných na pokojích"
                My.Forms.KontrolaDat.LabelProgress.Refresh()
            Else
                My.Forms.ProgressBar.ProgressBar2.Maximum = rsObj.RecordCount
                My.Forms.ProgressBar.ProgressBar2.Value = 0
                My.Forms.ProgressBar.ProgressBar2.Visible = True

                My.Forms.ProgressBar.LabelProgress.Visible = True
                My.Forms.ProgressBar.LabelProgress.Text = "Kontrola počtu ubytovaných na pokojích"
                My.Forms.ProgressBar.LabelProgress.Refresh()
            End If

            ' Procházení objednávek
            Do While Not rsObj.BOF And Not rsObj.EOF

                ' Nastavení Progress Bar
                If strRezimOpravyChybKontrolyDat = False Then
                    My.Forms.KontrolaDat.ProgressBar2.Value = My.Forms.KontrolaDat.ProgressBar2.Value + 1
                Else
                    My.Forms.ProgressBar.ProgressBar2.Value = My.Forms.ProgressBar.ProgressBar2.Value + 1
                End If

                strIDObjednavka = rsObj.Fields("ID").Value
                strObj = strIDObjednavka
                strCisloObjednavky = strIDObjednavka
                strIDZakaznika = rsObj.Fields("ID_Zakaznik").Value
                strZak = strIDZakaznika

                Call subKontrolaPoctuUbytovanychProCelkovouKontrolu(False)

                rsObj.MoveNext()
            Loop

            ' Nastavení Progress Bar
            If strRezimOpravyChybKontrolyDat = False Then
                My.Forms.KontrolaDat.ProgressBar2.Visible = False
                My.Forms.KontrolaDat.LabelProgress.Visible = False
            Else
                My.Forms.ProgressBar.ProgressBar2.Visible = False
                My.Forms.ProgressBar.LabelProgress.Visible = False
            End If

            rsObj.Close()
            cn.Close()


        Catch ex As System.Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Public Sub subKontrolaPoctuUbytovanychProCelkovouKontrolu(ByVal strMessage As Boolean)

        Try
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' Kontrola počtu ubytovaných na pokojích (obsazenost) s celkovým požadavkem na ubytování v tblObjednavka
            ' Tato procedura se spouští pouze z modulu subCelkovaKontrolaPoctuUbytovanych pro modul Kontrola
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' Když strMessage=TRUE, pak se zobrazí okno s výsledkem kontroly.
            ' Když strMessage=FALSE, pak se výsledek kontroly zapíše do tabulky tblKontrola a vyvolá se v okně Kontrola.

            Dim strObjednanoDospeli As Integer = 0
            Dim strObjednanoDeti6_15 As Integer = 0
            Dim strObjednanoDeti2_6 As Integer = 0
            Dim strObjednanoDeti0_2 As Integer = 0
            Dim strObjednanoPes As Integer = 0
            'Dim strObjednanoPristylka As Integer = 0

            Dim strUbytovanoDospeli As Integer = 0
            Dim strUbytovanoDeti6_15 As Integer = 0
            Dim strUbytovanoDeti2_6 As Integer = 0
            Dim strUbytovanoDeti0_2 As Integer = 0
            Dim strUbytovanoPes As Integer = 0
            'Dim strUbytovanoPristylka As Integer = 0
            Dim strDatumOd As Date
            Dim strDatumDo As Date

            Dim cn As New ADODB.Connection
            Dim rsObj As New ADODB.Recordset
            Dim rsObs As New ADODB.Recordset
            Dim rsZak As New ADODB.Recordset

            Dim strFilter As String

            cn.Open(con)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "ID=" & strIDObjednavka
            rsObj.Filter = strFilter

            strFilter = "ID_Objednavka=" & strIDObjednavka
            rsObs.Filter = strFilter

            ' Uložení jména zákazníka do proměnné
            strFilter = "ID=" & rsObj.Fields("ID_Zakaznik").Value
            rsZak.Filter = strFilter
            strJmenoZakaznika = rsZak.Fields("Prijmeni").Value & " " & rsZak.Fields("Jmeno").Value

            strDatumOd = rsObj.Fields("DatumOd").Value
            strDatumDo = rsObj.Fields("DatumDo").Value

            strObjednanoDospeli = rsObj.Fields("Dospeli").Value
            strObjednanoDeti6_15 = rsObj.Fields("Deti_6_15").Value
            strObjednanoDeti2_6 = rsObj.Fields("Deti_2_6").Value
            strObjednanoDeti0_2 = rsObj.Fields("Deti_0_2").Value
            strObjednanoPes = rsObj.Fields("PesPocet").Value

            Do While Not rsObs.BOF And Not rsObs.EOF
                If IsDBNull(rsObs.Fields("Dospeli").Value) Then rsObs.Fields("Dospeli").Value = 0
                If IsDBNull(rsObs.Fields("Deti_6_15").Value) Then rsObs.Fields("Deti_6_15").Value = 0
                If IsDBNull(rsObs.Fields("Deti_2_6").Value) Then rsObs.Fields("Deti_2_6").Value = 0
                If IsDBNull(rsObs.Fields("Deti_0_2").Value) Then rsObs.Fields("Deti_0_2").Value = 0
                If IsDBNull(rsObs.Fields("Pes").Value) Then rsObs.Fields("Pes").Value = 0

                strUbytovanoDospeli = strUbytovanoDospeli + rsObs.Fields("Dospeli").Value
                strUbytovanoDeti6_15 = strUbytovanoDeti6_15 + rsObs.Fields("Deti_6_15").Value
                strUbytovanoDeti2_6 = strUbytovanoDeti2_6 + rsObs.Fields("Deti_2_6").Value
                strUbytovanoDeti0_2 = strUbytovanoDeti0_2 + rsObs.Fields("Deti_0_2").Value
                strUbytovanoPes = strUbytovanoPes + rsObs.Fields("Pes").Value
                'strUbytovanoPristylka = strUbytovanoPristylka + rsObs.Fields("PristylkaPocet").Value
                rsObs.MoveNext()
            Loop

            '' Součet Ubytováno Dospělí a UbytovánoPřistýlka
            'strUbytovanoDospeli = strUbytovanoDospeli + strUbytovanoPristylka

            ' Výsledek kontroly ubytování (Messages)
            ' 1  kontrola bez závad
            ' 2  chyba v počtu Dospělí
            ' 3  chyba v počtu Děti_6_15
            ' 4  chyba v počtu Děti_2_6
            ' 5  chyba v počtu Děti_0_2
            ' 6  chyba v počtu Pes

            If strObjednanoDospeli <> strUbytovanoDospeli Then
                If strObjednanoDospeli <> strUbytovanoDospeli Then
                    strVysledekKontrolyUbytovani = 2
                    strStringChybaUbytovani = "Objednávka číslo " & strIDObjednavka & "    Zákazník: " & strJmenoZakaznika & vbCrLf _
                    & "Nesouhlasí ubytování Dospělí." & vbCrLf & "Objednáno: " _
                    & strObjednanoDospeli & vbCrLf & "Ubytováno: " _
                    & strUbytovanoDospeli

                    If strMessage Then
                        MsgBox(strStringChybaUbytovani, MsgBoxStyle.Critical, "Kontrola počtu ubytovaných")
                    Else
                        Call subZapisKontrola(strIDObjednavka, strJmenoZakaznika, strDatumOd, strDatumDo, "Nesouhlasí ubytování Dospělí. Objednáno: " & strObjednanoDospeli & ", Ubytováno: " & strUbytovanoDospeli, strIDZakaznika)
                    End If

                End If
            Else
                If strObjednanoDeti6_15 <> strUbytovanoDeti6_15 Then
                    strVysledekKontrolyUbytovani = 3
                    'If strObjednanoDeti6_15 <> strUbytovanoDeti6_15 + strUbytovanoPristylka Then
                    If strObjednanoDeti6_15 <> strUbytovanoDeti6_15 Then
                        strStringChybaUbytovani = "Objednávka číslo " & strIDObjednavka & "    Zákazník: " & strJmenoZakaznika & vbCrLf _
                        & "Nesouhlasí ubytování Děti 6-15." & vbCrLf & "Objednáno: " _
                        & strObjednanoDeti6_15 & vbCrLf & "Ubytováno: " _
                        & strUbytovanoDeti6_15

                        If strMessage Then
                            MsgBox(strStringChybaUbytovani, MsgBoxStyle.Critical, "Kontrola počtu ubytovaných")
                        Else
                            Call subZapisKontrola(strIDObjednavka, strJmenoZakaznika, strDatumOd, strDatumDo, "Nesouhlasí ubytování Děti 6-15. Objednáno: " & strObjednanoDeti6_15 & ", Ubytováno: " & strUbytovanoDeti6_15, strIDZakaznika)
                        End If

                    End If
                Else
                    If strObjednanoDeti2_6 <> strUbytovanoDeti2_6 Then
                        strVysledekKontrolyUbytovani = 4
                        'If strObjednanoDeti2_6 <> strUbytovanoDeti2_6 + strUbytovanoPristylka Then
                        If strObjednanoDeti2_6 <> strUbytovanoDeti2_6 Then
                            strStringChybaUbytovani = "Objednávka číslo " & strIDObjednavka & "    Zákazník: " & strJmenoZakaznika & vbCrLf _
                            & "Nesouhlasí ubytování Děti 2-6." & vbCrLf & "Objednáno: " _
                            & strObjednanoDeti2_6 & vbCrLf & "Ubytováno: " _
                            & strUbytovanoDeti2_6

                            If strMessage Then
                                MsgBox(strStringChybaUbytovani, MsgBoxStyle.Critical, "Kontrola počtu ubytovaných")
                            Else
                                Call subZapisKontrola(strIDObjednavka, strJmenoZakaznika, strDatumOd, strDatumDo, "Nesouhlasí ubytování Děti 2-6. Objednáno: " & strObjednanoDeti2_6 & ", Ubytováno: " & strUbytovanoDeti2_6, strIDZakaznika)
                            End If

                        End If
                    Else
                        If strObjednanoDeti0_2 <> strUbytovanoDeti0_2 Then
                            strVysledekKontrolyUbytovani = 5
                            strStringChybaUbytovani = "Objednávka číslo " & strIDObjednavka & "    Zákazník: " & strJmenoZakaznika & vbCrLf _
                            & "Nesouhlasí ubytování Děti 0-2." & vbCrLf & "Objednáno: " _
                            & strObjednanoDeti0_2 & vbCrLf & "Ubytováno: " _
                            & strUbytovanoDeti0_2

                            If strMessage Then
                                MsgBox(strStringChybaUbytovani, MsgBoxStyle.Critical, "Kontrola počtu ubytovaných")
                            Else
                                Call subZapisKontrola(strIDObjednavka, strJmenoZakaznika, strDatumOd, strDatumDo, "Nesouhlasí ubytování Děti 0-2. Objednáno: " & strObjednanoDeti0_2 & ", Ubytováno: " & strUbytovanoDeti0_2, strIDZakaznika)
                            End If

                        Else
                            If strObjednanoPes <> strUbytovanoPes Then
                                strVysledekKontrolyUbytovani = 6
                                strStringChybaUbytovani = "Objednávka číslo " & strIDObjednavka & "    Zákazník: " & strJmenoZakaznika & vbCrLf _
                                & "Nesouhlasí nastavení Pes." & vbCrLf & "Objednáno: " _
                                & strObjednanoPes & vbCrLf & "Ubytováno: " & strUbytovanoPes

                                If strMessage Then
                                    MsgBox(strStringChybaUbytovani, MsgBoxStyle.Critical, "Kontrola počtu ubytovaných")
                                Else
                                    Call subZapisKontrola(strIDObjednavka, strJmenoZakaznika, strDatumOd, strDatumDo, "Nesouhlasí nastavení Pes. Objednáno: " & strObjednanoPes & ", Ubytováno: " & strUbytovanoPes, strIDZakaznika)
                                End If

                            End If
                        End If
                    End If
                End If
            End If

            rsObj.Close()
            rsObs.Close()
            rsZak.Close()
            cn.Close()


        Catch ex As System.Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Public Sub subKontrolaZakazniku()

        '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        ' Kontrola Zákazníků
        ' Tato procedura se spouští z modulu subKontrola
        '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

        Try

            Dim cn As New ADODB.Connection
            Dim rsZak As New ADODB.Recordset
            Dim rsKontrola As New ADODB.Recordset

            Dim strID_Zeme As Integer = 0
            Dim i As Integer = 0

            strKontrolaBezZavad = True

            cn.Open(con)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsKontrola.Open("tblKontrolaDat", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            i = rsZak.RecordCount

            ' Nastavení Progress Bar
            If strRezimOpravyChybKontrolyDat = False Then
                My.Forms.KontrolaDat.ProgressBar2.Maximum = i
                My.Forms.KontrolaDat.ProgressBar2.Value = 0
                My.Forms.KontrolaDat.ProgressBar2.Visible = True

                My.Forms.KontrolaDat.LabelProgress.Visible = True
                My.Forms.KontrolaDat.LabelProgress.Text = "Kontrola zákazníků"
                My.Forms.KontrolaDat.LabelProgress.Refresh()
            Else
                My.Forms.ProgressBar.ProgressBar2.Maximum = i
                My.Forms.ProgressBar.ProgressBar2.Value = 0
                My.Forms.ProgressBar.ProgressBar2.Visible = True

                My.Forms.ProgressBar.LabelProgress.Visible = True
                My.Forms.ProgressBar.LabelProgress.Text = "Kontrola zákazníků"
                My.Forms.ProgressBar.LabelProgress.Refresh()
            End If


            ' Prohledání Zákazníků
            Do While Not rsZak.BOF And Not rsZak.EOF

                strJmenoZakaznika = rsZak.Fields("Prijmeni").Value & " " & rsZak.Fields("Jmeno").Value
                strIDZakaznika = rsZak.Fields("ID").Value

                ' Nastavení Progress Bar
                If strRezimOpravyChybKontrolyDat = False Then
                    My.Forms.KontrolaDat.ProgressBar2.Value = My.Forms.KontrolaDat.ProgressBar2.Value + 1
                Else
                    My.Forms.ProgressBar.ProgressBar2.Value = My.Forms.ProgressBar.ProgressBar2.Value + 1
                End If

                If IsDBNull(rsZak.Fields("Prijmeni").Value) Then
                    Call subZapisKontrola(0, strJmenoZakaznika, vbNullChar, vbNullChar, "Není uvedeno Příjmení zákazníka.", strIDZakaznika)
                    strKontrolaBezZavad = False
                End If

                If IsDBNull(rsZak.Fields("ID_Zeme").Value) Then
                    strID_Zeme = 0
                Else
                    strID_Zeme = rsZak.Fields("ID_Zeme").Value
                End If

                If strID_Zeme = 0 Then
                    ' dt supluje hodnotu Null
                    Dim dt As Date = CDate("1.1.1900")
                    Call subZapisKontrola(0, strJmenoZakaznika, dt, dt, "Není uvedena Země zákazníka.", strIDZakaznika)
                    strKontrolaBezZavad = False
                End If

                rsZak.MoveNext()
            Loop

            rsZak.Close()
            rsKontrola.Close()
            cn.Close()


            ' Nastavení Progress Bar
            If strRezimOpravyChybKontrolyDat = False Then
                My.Forms.KontrolaDat.ProgressBar2.Visible = False
                My.Forms.KontrolaDat.LabelProgress.Visible = False
            Else
                My.Forms.ProgressBar.ProgressBar2.Visible = False
                My.Forms.ProgressBar.LabelProgress.Visible = False
            End If

        Catch ex As System.Exception

            MsgBox(strJmenoZakaznika & " - ID=" & strIDZakaznika & ": " & ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Public Sub subDuplicitaZakazniku1111()

        '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        ' Odstranění duplicitních záznamů z tblZakaznik
        ' Tato procedura se spouští z modulu subKontrola
        '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

        Try

            Dim cn As New ADODB.Connection
            Dim rsZak As New ADODB.Recordset
            Dim rsKontrola As New ADODB.Recordset

            'Dim strID_Zeme As Integer = 0
            Dim i As Integer = 0

            strKontrolaBezZavad = True

            cn.Open(con)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsKontrola.Open("tblKontrolaDat", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            i = rsZak.RecordCount

            ' Nastavení Progress Bar
            If strRezimOpravyChybKontrolyDat = False Then
                My.Forms.KontrolaDat.ProgressBar2.Maximum = i
                My.Forms.KontrolaDat.ProgressBar2.Value = 0
                My.Forms.KontrolaDat.ProgressBar2.Visible = True

                My.Forms.KontrolaDat.LabelProgress.Visible = True
                My.Forms.KontrolaDat.LabelProgress.Text = "Kontrola duplicity zákazníků"
                My.Forms.KontrolaDat.LabelProgress.Refresh()
            Else
                My.Forms.ProgressBar.ProgressBar2.Maximum = i
                My.Forms.ProgressBar.ProgressBar2.Value = 0
                My.Forms.ProgressBar.ProgressBar2.Visible = True

                My.Forms.ProgressBar.LabelProgress.Visible = True
                My.Forms.ProgressBar.LabelProgress.Text = "Kontrola duplicity zákazníků"
                My.Forms.ProgressBar.LabelProgress.Refresh()
            End If


            ' Výběr pouze záznamů doplněných z UK  
            Dim strFilterZakazniku As String = "Poznamka Like 'Doplněno%'"
            rsZak.Filter = strFilterZakazniku


            ' Prohledání Zákazníků
            Do While Not rsZak.BOF And Not rsZak.EOF

                strJmenoZakaznika = rsZak.Fields("Prijmeni").Value & " " & rsZak.Fields("Jmeno").Value
                strIDZakaznika = rsZak.Fields("ID").Value

                Dim PrijmeniZakaznika As String = rsZak.Fields("Prijmeni").Value
                Dim JmenoZakaznika As String
                If Not IsDBNull(rsZak.Fields("Jmeno").Value) Then
                    JmenoZakaznika = rsZak.Fields("Jmeno").Value
                Else
                    JmenoZakaznika = ""
                End If

                'Dim UliceZakaznika As String
                'If Not IsDBNull(rsZak.Fields("Ulice").Value) Then
                '    UliceZakaznika = rsZak.Fields("Ulice").Value
                'Else
                '    UliceZakaznika = ""
                'End If

                'Dim MestoZakaznika As String
                'If Not IsDBNull(rsZak.Fields("Mesto").Value) Then
                '    MestoZakaznika = rsZak.Fields("Mesto").Value
                'Else
                '    MestoZakaznika = ""
                'End If

                'Dim FilterZakaznika As String = "Prijmeni='" & PrijmeniZakaznika & "' AND Jmeno='" & JmenoZakaznika & "' AND Ulice='" & UliceZakaznika & "' AND Mesto='" & MestoZakaznika & "'"
                Dim FilterJednohoZakaznika As String = "Prijmeni='" & PrijmeniZakaznika & "' AND Jmeno='" & JmenoZakaznika & "'"

                rsZak.Filter = FilterJednohoZakaznika

                'If rsZak.RecordCount > 1 Then
                '    ' Záznam je duplicitní, ponechat záznam s nejmenším ID a ostatní smazat
                '    Dim minID As Integer = rsZak.Fields("ID").Value
                '    Do While Not rsZak.BOF And Not rsZak.EOF
                '        If rsZak.Fields("ID").Value < minID Then
                '            minID = rsZak.Fields("ID").Value
                '        End If
                '        rsZak.MoveNext()
                '    Loop

                '    ' Smazat záznamy s ID větším než minID

                '    FilterJednohoZakaznika = FilterJednohoZakaznika & " AND ID<>" & minID
                '    rsZak.Filter = FilterJednohoZakaznika

                '    Do While Not rsZak.BOF And Not rsZak.EOF
                '        strZak = rsZak.Fields("ID").Value
                '        Call subLog("ZÁKAZNÍK - vymazání duplicity " & PrijmeniZakaznika & " " & JmenoZakaznika, "", strZak)
                '        rsZak.Delete()
                '        rsZak.MoveNext()
                '    Loop

                'End If
                Dim toDelete As New System.Collections.Generic.List(Of Integer)

                If rsZak.RecordCount > 1 Then
                    ' najít minID
                    Dim minID As Integer
                    rsZak.MoveFirst()
                    minID = rsZak.Fields("ID").Value
                    Do While Not rsZak.EOF
                        If rsZak.Fields("ID").Value < minID Then minID = rsZak.Fields("ID").Value
                        rsZak.MoveNext()
                    Loop

                    ' sesbírat ID k odstranění (vše kromě minID)
                    rsZak.Filter = FilterJednohoZakaznika & " AND ID<>" & minID
                    If Not (rsZak.BOF And rsZak.EOF) Then
                        rsZak.MoveFirst()
                        Do While Not rsZak.EOF
                            toDelete.Add(CInt(rsZak.Fields("ID").Value))
                            rsZak.MoveNext()
                        Loop
                    End If

                    ' mazání mimo iteraci (rychle přes SQL)
                    For Each delId As Integer In toDelete
                        cn.Execute("DELETE FROM tblZakaznik WHERE ID=" & delId)
                        Call subLog("ZÁKAZNÍK - vymazání duplicity " & PrijmeniZakaznika & " " & JmenoZakaznika, "", delId)
                        Call subCopyToDiskGoogle()
                    Next
                End If





                ' Nastavení Progress Bar
                If strRezimOpravyChybKontrolyDat = False Then
                    My.Forms.KontrolaDat.ProgressBar2.Value = My.Forms.KontrolaDat.ProgressBar2.Value + 1
                Else
                    My.Forms.ProgressBar.ProgressBar2.Value = My.Forms.ProgressBar.ProgressBar2.Value + 1
                End If

                rsZak.Filter = strFilterZakazniku

                rsZak.Find("ID=" & strIDZakaznika)
                rsZak.MoveNext()

            Loop

            rsZak.Close()
            rsKontrola.Close()
            cn.Close()


            ' Nastavení Progress Bar
            If strRezimOpravyChybKontrolyDat = False Then
                My.Forms.KontrolaDat.ProgressBar2.Visible = False
                My.Forms.KontrolaDat.LabelProgress.Visible = False
            Else
                My.Forms.ProgressBar.ProgressBar2.Visible = False
                My.Forms.ProgressBar.LabelProgress.Visible = False
            End If

        Catch ex As System.Exception

            MsgBox(strJmenoZakaznika & " - ID=" & strIDZakaznika & ": " & ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try


    End Sub

    Public Sub subDuplicitaZakazniku()
        Try
            Dim cn As New ADODB.Connection
            Dim rsGroups As New ADODB.Recordset
            Dim rsFind As New ADODB.Recordset

            cn.Open(con)

            ' Najít skupiny duplicit (nahrazení NZ pomocí IIf(IsNull(...),'',...))
            Dim sqlGroups As String = "SELECT IIf(IsNull(Prijmeni),'',Prijmeni) AS PrijmeniN, " &
                                  "IIf(IsNull(Jmeno),'',Jmeno) AS JmenoN, MIN(ID) AS KeepID, COUNT(*) AS Pocet " &
                                  "FROM tblZakaznik " &
                                  "WHERE Poznamka Like 'Doplněno%' " &
                                  "GROUP BY IIf(IsNull(Prijmeni),'',Prijmeni), IIf(IsNull(Jmeno),'',Jmeno) " &
                                  "HAVING COUNT(*)>1"

            rsGroups.Open(sqlGroups, cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockReadOnly)

            Dim toDelete As New System.Collections.Generic.List(Of Integer)

            ' Sesbírat všechna ID k odstranění (neprovádět DELETE během čtení skupin)
            Do While Not rsGroups.EOF
                Dim p As String = CStr(rsGroups.Fields("PrijmeniN").Value)
                Dim j As String = CStr(rsGroups.Fields("JmenoN").Value)
                Dim keepId As Integer = CInt(rsGroups.Fields("KeepID").Value)

                Dim sqlFind As String = "SELECT ID FROM tblZakaznik " &
                                    "WHERE IIf(IsNull(Prijmeni),'',Prijmeni)='" & Replace(p, "'", "''") & "' " &
                                    "AND IIf(IsNull(Jmeno),'',Jmeno)='" & Replace(j, "'", "''") & "' " &
                                    "AND ID<>" & keepId

                rsFind.Open(sqlFind, cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockReadOnly)

                If Not (rsFind.BOF And rsFind.EOF) Then
                    rsFind.MoveFirst()
                    Do While Not rsFind.EOF
                        toDelete.Add(CInt(rsFind.Fields("ID").Value))
                        rsFind.MoveNext()
                    Loop
                End If
                rsFind.Close()

                rsGroups.MoveNext()
            Loop

            rsGroups.Close()

            ' Nastavit progressbar podle počtu k odstranění
            Dim total As Integer = toDelete.Count
            If strRezimOpravyChybKontrolyDat = False Then
                My.Forms.KontrolaDat.ProgressBar2.Maximum = If(total > 0, total, 1)
                My.Forms.KontrolaDat.ProgressBar2.Value = 0
                My.Forms.KontrolaDat.ProgressBar2.Visible = (total > 0)
                My.Forms.KontrolaDat.LabelProgress.Visible = (total > 0)
                My.Forms.KontrolaDat.LabelProgress.Text = "Odstranění duplicitních zákazníků"
                My.Forms.KontrolaDat.LabelProgress.Refresh()
            Else
                My.Forms.ProgressBar.ProgressBar2.Maximum = If(total > 0, total, 1)
                My.Forms.ProgressBar.ProgressBar2.Value = 0
                My.Forms.ProgressBar.ProgressBar2.Visible = (total > 0)
                My.Forms.ProgressBar.LabelProgress.Visible = (total > 0)
                My.Forms.ProgressBar.LabelProgress.Text = "Odstranění duplicitních zákazníků"
                My.Forms.KontrolaDat.LabelProgress.Refresh()
            End If

            ' Provest mazani mimo čtení recordsetů
            Dim rsInfo As New ADODB.Recordset
            For Each delId As Integer In toDelete
                Dim sPrijmeni As String = ""
                Dim sJmeno As String = ""

                ' Načíst jméno před smazáním
                rsInfo.Open("SELECT Prijmeni, Jmeno FROM tblZakaznik WHERE ID=" & delId, cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockReadOnly)
                If Not (rsInfo.BOF And rsInfo.EOF) Then
                    If Not IsDBNull(rsInfo.Fields("Prijmeni").Value) Then sPrijmeni = CStr(rsInfo.Fields("Prijmeni").Value)
                    If Not IsDBNull(rsInfo.Fields("Jmeno").Value) Then sJmeno = CStr(rsInfo.Fields("Jmeno").Value)
                End If
                rsInfo.Close()

                ' Smazat a zapsat do logu včetně jména
                cn.Execute("DELETE FROM tblZakaznik WHERE ID=" & delId)
                Call subLog("ZÁKAZNÍK - vymazání duplicity " & sPrijmeni & " " & sJmeno & " ID=" & delId, "", delId)
                Call subCopyToDiskGoogle()

                ' Aktualizovat ProgressBar
                If strRezimOpravyChybKontrolyDat = False Then
                    If My.Forms.KontrolaDat.ProgressBar2.Value < My.Forms.KontrolaDat.ProgressBar2.Maximum Then
                        My.Forms.KontrolaDat.ProgressBar2.Value += 1
                    End If
                Else
                    If My.Forms.ProgressBar.ProgressBar2.Value < My.Forms.ProgressBar.ProgressBar2.Maximum Then
                        My.Forms.ProgressBar.ProgressBar2.Value += 1
                    End If
                End If
            Next

            ' Skryt progress
            If strRezimOpravyChybKontrolyDat = False Then
                My.Forms.KontrolaDat.ProgressBar2.Visible = False
                My.Forms.KontrolaDat.LabelProgress.Visible = False
            Else
                My.Forms.ProgressBar.ProgressBar2.Visible = False
                My.Forms.ProgressBar.LabelProgress.Visible = False
            End If

            cn.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub


    Public Sub subKontrolaPrekroceniPoctuLuzekNaPokojich()

        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        ' Kontrola překročení počtu lůžek na pokojích
        ' Tato procedura se spouští z modulu subKontrola
        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

        Try

            Dim strFilter As String = ""
            Dim strDatFltOd As Date
            Dim strDatFltDo As Date

            'Dim strPocetLuzekNaPokoji As Integer = 0
            'Dim strPocetObsazenychLuzekNaPokoji As Integer = 0

            Dim cn As New ADODB.Connection
            Dim rsObj As New ADODB.Recordset
            Dim rsObs As New ADODB.Recordset
            Dim rsZak As New ADODB.Recordset
            Dim rsPok As New ADODB.Recordset

            strDatFltOd = DOd
            strDatFltDo = DDo

            cn.Open(con)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsPok.Open("regPokoje", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "(" & "DatumOd>=#" & strDatFltOd & "# AND " & "DatumOd<=#" & strDatFltDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                        & " OR " _
                        & "(" & "DatumDo>=#" & strDatFltOd & "# AND " & "DatumDo<=#" & strDatFltDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                        & " OR " _
                        & "(" & "DatumOd<=#" & strDatFltOd & "# AND " & "DatumDo>=#" & strDatFltDo & "# AND  " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                        & " OR " _
                        & "(" & "DatumOd>=#" & strDatFltOd & "# AND " & "DatumDo<=#" & strDatFltDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")"
            rsObj.Filter = strFilter

            If rsObj.BOF Or rsObj.EOF Then
                'Call subZapisKontrola(0, "", strDatFltOd, strDatFltDo, "Ve vybraném intervalu nejsou žádné objednávky pro kontrolu překročení počtu lůžek na pokojích.", "")
                MsgBox("Ve vybraném intervalu nejsou žádné objednávky pro kontrolu překročení počtu lůžek na pokojích.", MsgBoxStyle.Critical, "Systémová zpráva")
                Exit Sub
            End If

            ' Nastavení Progress Bar
            If strRezimOpravyChybKontrolyDat = False Then
                My.Forms.KontrolaDat.ProgressBar2.Maximum = rsObj.RecordCount
                My.Forms.KontrolaDat.ProgressBar2.Value = 0
                My.Forms.KontrolaDat.ProgressBar2.Visible = True

                My.Forms.KontrolaDat.LabelProgress.Visible = True
                My.Forms.KontrolaDat.LabelProgress.Text = "Kontrola překročení počtu lůžek na pokojích"
                My.Forms.KontrolaDat.LabelProgress.Refresh()
            Else
                My.Forms.ProgressBar.ProgressBar2.Maximum = rsObj.RecordCount
                My.Forms.ProgressBar.ProgressBar2.Value = 0
                My.Forms.ProgressBar.ProgressBar2.Visible = True

                My.Forms.ProgressBar.LabelProgress.Visible = True
                My.Forms.ProgressBar.LabelProgress.Text = "Kontrola překročení počtu lůžek na pokojích"
                My.Forms.ProgressBar.LabelProgress.Refresh()
            End If


            ' Procházení objednávek
            Do While Not rsObj.BOF And Not rsObj.EOF

                ' Nastavení Progress Bar
                If strRezimOpravyChybKontrolyDat = False Then
                    My.Forms.KontrolaDat.ProgressBar2.Value = My.Forms.KontrolaDat.ProgressBar2.Value + 1
                Else
                    My.Forms.ProgressBar.ProgressBar2.Value = My.Forms.ProgressBar.ProgressBar2.Value + 1
                End If

                strIDObjednavka = rsObj.Fields("ID").Value
                strCisloObjednavky = strIDObjednavka
                strIDZakaznika = rsObj.Fields("ID_Zakaznik").Value
                Dim strKontrolaPrekroceniLuzek As Boolean = rsObj.Fields("KontrolaPrekroceniPoctuLuzek").Value

                ' Vyhledání jména zákazníka
                strFilter = "ID=" & strIDZakaznika
                rsZak.Filter = strFilter
                strJmenoZakaznika = rsZak.Fields("Prijmeni").Value & " " & rsZak.Fields("Jmeno").Value

                ' Nastavení datumů
                strDatObjOd = rsObj.Fields("DatumOd").Value
                strDatObjDo = rsObj.Fields("DatumDo").Value

                If strKontrolaPrekroceniLuzek = True Then

                    ' Vyhledání obsazených pokojů v tblObsazenost
                    strFilter = "ID_Objednavka=" & strIDObjednavka
                    rsObs.Filter = strFilter

                    Do While Not rsObs.BOF And Not rsObs.EOF

                        ' Odstranění dbNull v Počtu lůžek
                        If IsDBNull(rsObs.Fields("PocetLuzek").Value) Then
                            strFilter = "ID=" & rsObs.Fields("ID_Pokoj").Value
                            rsPok.Filter = strFilter

                            rsObs.Fields("PocetLuzek").Value = rsPok.Fields("PocetLuzek").Value
                            rsObs.Update()
                        End If

                        ' Odstranění dbNull v Počtu přistýlek
                        If IsDBNull(rsObs.Fields("PristylkaPocet").Value) Then
                            rsObs.Fields("PristylkaPocet").Value = 0
                            rsObs.Update()
                        End If

                        strPocetObsazenychLuzekNaPokoji = rsObs.Fields("Dospeli").Value + rsObs.Fields("Deti_6_15").Value + rsObs.Fields("Deti_2_6").Value
                        strPocetLuzekNaPokoji = rsObs.Fields("PocetLuzek").Value + rsObs.Fields("PristylkaPocet").Value


                        ' Vyhledání čísla pokoje
                        strFilter = "ID=" & rsObs.Fields("ID_Pokoj").Value
                        rsPok.Filter = strFilter
                        Dim strCisloPokoje As Integer = rsPok.Fields("CisloPokoje").Value

                        If strPocetObsazenychLuzekNaPokoji > strPocetLuzekNaPokoji Then
                            Call subZapisKontrola(strIDObjednavka, strJmenoZakaznika, strDatObjOd, strDatObjDo, "Překročen počet lůžek na pokoji " & strCisloPokoje, strIDZakaznika)
                        End If

                        If strPocetObsazenychLuzekNaPokoji < strPocetLuzekNaPokoji And rsObs.Fields("PristylkaPocet").Value > 0 Then
                            Call subZapisKontrola(strIDObjednavka, strJmenoZakaznika, strDatObjOd, strDatObjDo, "Zbytečně nastavené přistýlky na pokoji " & strCisloPokoje, strIDZakaznika)
                        End If

                        rsObs.MoveNext()
                    Loop

                End If

                rsObj.MoveNext()
            Loop

            ' Ukončení Progress Bar
            If strRezimOpravyChybKontrolyDat = False Then
                My.Forms.KontrolaDat.ProgressBar2.Visible = False
                My.Forms.KontrolaDat.LabelProgress.Visible = False
            Else
                My.Forms.ProgressBar.ProgressBar2.Visible = False
                My.Forms.ProgressBar.LabelProgress.Visible = False
            End If


            rsObj.Close()
            rsObs.Close()
            rsPok.Close()
            rsZak.Close()
            cn.Close()


        Catch ex As System.Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Public Sub subKontrolaPrekroceniPoctuLuzekCheckBox()

        ' Nastavení CheckBox na True pro všechny objednávky (počáteční stav)
        Try
            Dim cn As New ADODB.Connection
            Dim rsObj As New ADODB.Recordset

            cn.Open(con)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            Dim strPocetZaznamu As Integer = rsObj.RecordCount

            For i As Integer = 1 To strPocetZaznamu


                rsObj.Fields("KontrolaPrekroceniPoctuLuzek").Value = True
                rsObj.Update()

                rsObj.MoveNext()
            Next i


            rsObj.Close()
            cn.Close()


            MsgBox("Nastavení bylo úspěšně dokončeno", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try


    End Sub

    Public Function fncPrekroceniPoctuLuzek(ByVal strIDObjPL As Integer)

        Try
            Dim strFilter As String
            Dim strPrekroceniPoctuLuzek As Boolean = False

            Dim cn As New ADODB.Connection
            'Dim rsObj As New ADODB.Recordset
            Dim rsObs As New ADODB.Recordset
            'Dim rsZak As New ADODB.Recordset
            Dim rsPok As New ADODB.Recordset

            cn.Open(con)
            'rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            'rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsPok.Open("regPokoje", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)


            ' Vyhledání obsazených pokojů v tblObsazenost
            strFilter = "ID_Objednavka=" & strIDObjPL
            rsObs.Filter = strFilter

            Do While Not rsObs.BOF And Not rsObs.EOF

                ' Odstranění dbNull v Počtu lůžek
                If IsDBNull(rsObs.Fields("PocetLuzek").Value) Then
                    strFilter = "ID=" & rsObs.Fields("ID_Pokoj").Value
                    rsPok.Filter = strFilter

                    rsObs.Fields("PocetLuzek").Value = rsPok.Fields("PocetLuzek").Value
                    rsObs.Update()
                End If

                ' Odstranění dbNull v Počtu přistýlek
                If IsDBNull(rsObs.Fields("PristylkaPocet").Value) Then
                    rsObs.Fields("PristylkaPocet").Value = 0
                    rsObs.Update()
                End If

                strPocetObsazenychLuzekNaPokoji = rsObs.Fields("Dospeli").Value + rsObs.Fields("Deti_6_15").Value + rsObs.Fields("Deti_2_6").Value
                strPocetLuzekNaPokoji = rsObs.Fields("PocetLuzek").Value + rsObs.Fields("PristylkaPocet").Value

                '' Vyhledání počtu lůžek na pokoji
                'strFilter = "ID=" & rsObs.Fields("ID_Pokoj").Value
                'rsPok.Filter = strFilter
                'Dim strCisloPokoje As Integer = rsPok.Fields("CisloPokoje").Value

                If strPocetObsazenychLuzekNaPokoji > strPocetLuzekNaPokoji Then
                    strPrekroceniPoctuLuzek = True
                End If

                rsObs.MoveNext()

            Loop

            Return strPrekroceniPoctuLuzek

            rsObs.Close()
            rsPok.Close()
            cn.Close()


        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Function

    Sub subKontrolaReferecniIntegrity()


        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        ' Kontrola Referenční integrity Objednávka, Obsazenost a Platby
        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

        Dim strFilter As String = ""

        Dim cn As New ADODB.Connection
        Dim rsObs As New ADODB.Recordset
        Dim rsObj As New ADODB.Recordset
        Dim rsPla As New ADODB.Recordset
        Dim rsPlaZaUbyt As New ADODB.Recordset
        Dim rsPlaZaUbytSou As New ADODB.Recordset
        Dim rsZak As New ADODB.Recordset

        Dim strIDObjednavky As Integer = 0
        Dim strObjednavkyCelkem As Integer = 0

        Dim strPlatbySmazane As Integer = 0
        Dim strPlatbySmazaneSouhrn As Integer = 0
        Dim strRecordCount As Integer = 0

        Dim i As Integer = 0

        Dim strDatFltOd As Date
        Dim strDatFltDo As Date

        Dim strFilterPlatby As String

        Try

            cn.Open(con)
            rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsPla.Open("tblPlatby", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsPlaZaUbyt.Open("tblPlatbyZaUbytovani", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsPlaZaUbytSou.Open("tblPlatbyZaUbytovaniSouhrn", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            ' Výběr objednávek pro kontrolu
            strDatFltOd = My.Forms.KontrolaDat.DateTimePickerOd.Value
            strDatFltDo = My.Forms.KontrolaDat.DateTimePickerDo.Value

            'strFilter = "(" & "DatumOd>=#" & strDatFltOd & "# And " & "DatumOd<=#" & strDatFltDo & "# And  " & "Ubytovani=True" & ")" _
            '            & " Or " _
            '            & "(" & "DatumDo>=#" & strDatFltOd & "# And " & "DatumDo<=#" & strDatFltDo & "# And  " & "Ubytovani=True" & ")" _
            '            & " Or " _
            '            & "(" & "DatumOd<=#" & strDatFltOd & "# And " & "DatumDo>=#" & strDatFltDo & "# And " & "Ubytovani=True" & ")" _
            '            & " Or " _
            '            & "(" & "DatumOd>=#" & strDatFltOd & "# And " & "DatumDo<=#" & strDatFltDo & "# And " & "Ubytovani=True" & ")"

            strFilter = "(" & "DatumOd>=#" & strDatFltOd & "# AND " & "DatumOd<=#" & strDatFltDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                        & " OR " _
                        & "(" & "DatumDo>=#" & strDatFltOd & "# AND " & "DatumDo<=#" & strDatFltDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                        & " OR " _
                        & "(" & "DatumOd<=#" & strDatFltOd & "# AND " & "DatumDo>=#" & strDatFltDo & "# AND  " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                        & " OR " _
                        & "(" & "DatumOd>=#" & strDatFltOd & "# AND " & "DatumDo<=#" & strDatFltDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")"


            'strFilter = "(" & "DatumOd>=#" & strDatFltOd & "# AND " & "DatumOd<=#" & strDatFltDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
            '            & " OR " _
            '            & "(" & "DatumDo>=#" & strDatFltOd & "# AND " & "DatumDo<=#" & strDatFltDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
            '            & " OR " _
            '            & "(" & "DatumOd<=#" & strDatFltOd & "# AND " & "DatumDo>=#" & strDatFltDo & "# AND  " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
            '            & " OR " _
            '            & "(" & "DatumOd>=#" & strDatFltOd & "# AND " & "DatumDo<=#" & strDatFltDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")"

            rsObj.Filter = strFilter

            ' Konec když neexistují objednávky, tak Konec
            If rsObj.BOF And rsObj.EOF Then Exit Sub

            '' Vynulování položky
            'strChybiObsazenost = 0

            ' Počet vybraných objednávek
            strRecordCount = rsObj.RecordCount
            strObjednavkyCelkem = strRecordCount
            i = rsObj.RecordCount

            ' Nastavení Progress Bar
            My.Forms.KontrolaDat.ProgressBar2.Maximum = i
            My.Forms.KontrolaDat.ProgressBar2.Value = 0
            My.Forms.KontrolaDat.ProgressBar2.Visible = True

            My.Forms.KontrolaDat.LabelProgress.Visible = True
            My.Forms.KontrolaDat.LabelProgress.Text = "Kontrola referenční integrity"
            My.Forms.KontrolaDat.LabelProgress.Refresh()

            ''''''''''''''''''''''''''''''''''''''''''''
            ' Kontrola Objednavka - Obsazenost - Platby
            ''''''''''''''''''''''''''''''''''''''''''''
            'strPocetObjednavek = 0
            Do While Not rsObj.BOF And Not rsObj.EOF

                strIDObjednavky = rsObj.Fields("ID").Value
                strObj = rsObj.Fields("ID").Value
                strZak = rsObj.Fields("ID_Zakaznik").Value
                'strPocetObjednavek = strPocetObjednavek + 1
                'strCisloObjednavky = strIDObjednavky

                ' Uložení jména zákazníka do proměnné
                strFilter = "ID=" & rsObj.Fields("ID_Zakaznik").Value
                rsZak.Filter = strFilter
                strJmenoZakaznika = rsZak.Fields("Prijmeni").Value & " " & rsZak.Fields("Jmeno").Value

                ' Nastavení Progress Bar
                My.Forms.KontrolaDat.ProgressBar2.Value = My.Forms.KontrolaDat.ProgressBar2.Value + 1

                ' Výběr pokojů z tblObsazenost
                strFilter = "ID_Objednavka=" & rsObj.Fields("ID").Value
                rsObs.Filter = strFilter

                ' Výmaz Platby když neexistuje Obsazenost
                If rsObs.BOF And rsObs.EOF Then

                    Call subZapisKontrola(strObj, strJmenoZakaznika, strDatFltOd, strDatFltDo, "K Objednávce číslo " & strObj & " není zapsána Obsazenost (viz Logy).", strZak)

                    Call subLog("REFERENČNÍ INTEGRITA - k objednávce číslo " & strObj & " není zapsána Obsazenost", strObj, strZak)
                    Call subCopyToDiskGoogle()

                    strFilterPlatby = "ID_Objednavka=" & strIDObjednavky
                    rsPla.Filter = strFilterPlatby

                    strFilterPlatby = "ID_Obj=" & strIDObjednavky
                    rsPlaZaUbyt.Filter = strFilterPlatby
                    rsPlaZaUbytSou.Filter = strFilterPlatby

                    Do While Not rsPla.BOF And Not rsPla.EOF
                        rsPla.Delete()
                        strPlatbySmazane = strPlatbySmazane + 1

                        Call subLog("REFERENČNÍ INTEGRITA - smazána platba v tblPlatby", strObj, strZak)
                        Call subCopyToDiskGoogle()

                        rsPla.MoveNext()
                    Loop

                    Do While Not rsPlaZaUbyt.BOF And Not rsPlaZaUbyt.EOF
                        rsPlaZaUbyt.Delete()
                        strPlatbySmazane = strPlatbySmazane + 1

                        Call subLog("REFERENČNÍ INTEGRITA - smazána platba v tblPlatbyZaUbytovani", strObj, strZak)
                        Call subCopyToDiskGoogle()

                        rsPlaZaUbyt.MoveNext()
                    Loop

                    Do While Not rsPlaZaUbytSou.BOF And Not rsPlaZaUbytSou.EOF
                        rsPlaZaUbytSou.Delete()
                        strPlatbySmazaneSouhrn = strPlatbySmazaneSouhrn + 1

                        Call subLog("REFERENČNÍ INTEGRITA - smazána platba v tblPlatbyZaUbytovaniSouhrn", strObj, strZak)
                        Call subCopyToDiskGoogle()

                        rsPlaZaUbytSou.MoveNext()
                    Loop

                    strChybiObsazenost = strChybiObsazenost + 1

                End If

                rsObj.MoveNext()
            Loop

            ' Ukončení Progress Bar
            My.Forms.KontrolaDat.ProgressBar2.Visible = False
            My.Forms.KontrolaDat.LabelProgress.Visible = False


            '' Výsledek kontroly
            'If strChybiObsazenost = 0 Then
            '    strObj = ""
            '    strZak = ""
            '    Call subLog("REFERENČNÍ INTEGRITA bez závad, celkem zkontrolováno " & strObjednavkyCelkem & " objednávek.", "", "")
            'Else
            '    strObj = ""
            '    strZak = ""
            '    Call subLog("REFERENČNÍ INTEGRITA - celkem zkontrolováno " & strObjednavkyCelkem & " objednávek, zápis v Obsazenost nemá " & strChybiObsazenost & " objednávek, smazáno " & strPlatbySmazane & " plateb.", "", "")
            'End If

            'MsgBox("Celkový počet objednávek: " & strObjednavkyCelkem & vbCrLf & "Chybí zápis v Obsazenost " & strChybiObsazenost & vbCrLf & "Počet smazaných plateb: " & strPlatbySmazane, MsgBoxStyle.Information, "Kontrola referenční integrity")

            rsPla.Close()
            rsPlaZaUbyt.Close()
            rsPlaZaUbytSou.Close()
            cn.Close()


        Catch ex As Exception

            ' Ukončení Progress Bar
            My.Forms.KontrolaDat.ProgressBar2.Visible = False
            My.Forms.KontrolaDat.LabelProgress.Visible = False

            rsPla.Close()
            rsZak.Close()
            rsPlaZaUbyt.Close()
            rsPlaZaUbytSou.Close()
            cn.Close()


            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try



    End Sub




End Module

