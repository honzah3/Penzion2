Module ModuleTisk

    Public Sub subTiskPrehledObjednavek()

        ''''''''''''''''''''''''''''''''''''''''
        ' Tisk z Přehledu objednávek
        ''''''''''''''''''''''''''''''''''''''''
        Try

            Dim cn As New ADODB.Connection
            Dim rsObj As New ADODB.Recordset
            Dim rsObs As New ADODB.Recordset
            Dim rsPok As New ADODB.Recordset
            Dim strFilter As String = ""
            Dim strDate As Date = Today
            Dim strZaznam As String = ""
            Dim strDateOd As Date
            Dim strDateDo As Date
            Dim strID_Obj As Integer
            Dim strPokoje As String = ""

            cn.Open(con)
            rsObj.Open("qryObjednavka", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)
            rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)
            rsPok.Open("regPokoje", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)

            'strFilter = "Zruseno=False" & " AND " & "Ubytovani=True" & " AND " & "DatumDo>=#" & strDate & "#"
            ' PrehledObjednavekFiltr = 11 je výběr objednávek podle datumů

            If strFilterObjednavek = "VyberDatumu" Then
                If DOd = #12:00:00 AM# Then
                    strDateOd = Today
                Else
                    strDateOd = DOd
                End If

                If DDo = #12:00:00 AM# Then
                    strDateDo = Today
                Else
                    strDateDo = DDo
                End If

                strFilter = "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumOd<=#" & strDateDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                        & " OR " _
                        & "(" & "DatumDo>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                        & " OR " _
                        & "(" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateDo & "# AND  " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                        & " OR " _
                        & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")"

            Else
                strFilter = "Zruseno=False" & " AND " & "DatumDo>=#" & strDate & "#"
            End If


            rsObj.Filter = strFilter

            Do While Not rsObj.BOF And Not rsObj.EOF
                strID_Obj = rsObj.Fields("ID").Value
                strPokoje = ""

                strZaznam = strZaznam & vbCrLf & "Zákazník: " & rsObj.Fields("ZakaznikJmeno").Value & vbCrLf &
                "Datum Od: " & rsObj.Fields("DatumOd").Value & "      " &
                "Datum Do: " & rsObj.Fields("DatumDo").Value & vbCrLf

                If rsObj.Fields("Ubytovani").Value = True Then
                    Select Case rsObj.Fields("UbytovaniCelkem").Value
                        Case 1
                            strZaznam = strZaznam & "Ubytování: " & rsObj.Fields("UbytovaniCelkem").Value & " osoba" & vbCrLf
                        Case 2, 3, 4
                            strZaznam = strZaznam & "Ubytování: " & rsObj.Fields("UbytovaniCelkem").Value & " osoby" & vbCrLf
                        Case Else
                            strZaznam = strZaznam & "Ubytování: " & rsObj.Fields("UbytovaniCelkem").Value & " osob" & vbCrLf
                    End Select
                End If

                If rsObj.Fields("AkceRestaurace").Value = True Then
                    Select Case rsObj.Fields("UbytovaniCelkem").Value
                        Case 1
                            strZaznam = strZaznam & "Restaurace: " & rsObj.Fields("PocetOsobAkce").Value & " osoba" & vbCrLf
                        Case 2, 3, 4
                            strZaznam = strZaznam & "Restaurace: " & rsObj.Fields("PocetOsobAkce").Value & " osoby" & vbCrLf
                        Case Else
                            strZaznam = strZaznam & "Restaurace: " & rsObj.Fields("PocetOsobAkce").Value & " osob" & vbCrLf
                    End Select
                End If

                strFilter = "ID_Objednavka=" & strID_Obj
                rsObs.Filter = strFilter
                If rsObs.RecordCount > 0 Then
                    Do While Not rsObs.BOF And Not rsObs.EOF
                        strFilter = "ID=" & rsObs.Fields("ID_Pokoj").Value
                        rsPok.Filter = strFilter
                        If strPokoje = "" Then
                            strPokoje = "Pokoj: " & rsPok.Fields("CisloPokoje").Value
                        Else
                            strPokoje = strPokoje & ", " & rsPok.Fields("CisloPokoje").Value
                        End If
                        rsObs.MoveNext()
                    Loop
                    strZaznam = strZaznam &
                    strPokoje & vbCrLf
                Else
                    strZaznam = strZaznam &
                    "Pokoje: neurčeno" & vbCrLf
                End If



                If Not IsDBNull(rsObj.Fields("Poznamka").Value) Then
                    strZaznam = strZaznam &
                    "Poznámka: " & rsObj.Fields("Poznamka").Value & vbCrLf
                End If

                rsObj.MoveNext()
            Loop

            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' Kontrola existence složky pro uložení souboru, případně její vytvoření
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            strSlozkaUser = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
            Dim strSlozkaSoubor As String = System.IO.Path.Combine(strSlozkaUser, "Dokumenty\Penzion")

            If Not System.IO.Directory.Exists(strSlozkaSoubor) Then
                System.IO.Directory.CreateDirectory(strSlozkaSoubor)
            End If

            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' Vytvoření souboru PrehledObjednavek.txt
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            Dim strSoubor As String
            strSoubor = strSlozkaSoubor & "\PrehledObjednavek.txt"

            'My.Computer.FileSystem.WriteAllText(Environment.CurrentDirectory & "\PrehledObjednavek.txt"

            If strFilterObjednavek = "Aktualni" Then
                My.Computer.FileSystem.WriteAllText(strSlozkaSoubor & "\PrehledObjednavek.txt",
                    "PŘEHLED OBJEDNÁVEK pro termín " & strDateOd & " - " & strDateDo & vbCrLf & "(vygenerováno " & Today & ")" & vbCrLf & vbCrLf &
                    strZaznam &
                    vbCrLf & vbCrLf, False)

            Else
                My.Computer.FileSystem.WriteAllText(strSlozkaSoubor & "\PrehledObjednavek.txt",
                    "PŘEHLED OBJEDNÁVEK" & vbCrLf & "(vygenerováno " & Today & ")" & vbCrLf & vbCrLf &
                    strZaznam &
                    vbCrLf & vbCrLf, False)
            End If

            rsObj.Close()
            rsObs.Close()
            rsPok.Close()
            cn.Close()


            MsgBox("Soubor PrehledObjednavek.txt byl úspěšně vygenerován." & vbCrLf & strSoubor, MsgBoxStyle.Information, "Systémová zpráva")


        Catch ex As System.Exception

            Dim strMessageError As String = “Chyba v modulu subTiskPrehledObjednavek." & vbCrLf & ex.Message
            Dim strCaption As String = "Systémová zpráva"
            System.Windows.Forms.MessageBox.Show(strMessageError, strCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Sub

    Public Sub subTiskPlatba()

        ''''''''''''''''''''''''''''''''''''''''''''''''''
        ' Tisk Plateb za ubytování přes Alt+T do souboru
        ''''''''''''''''''''''''''''''''''''''''''''''''''

        Try

            Dim cn As New ADODB.Connection
            Dim rsObj As New ADODB.Recordset
            Dim rsZak As New ADODB.Recordset
            Dim rsPlaSouhrn As New ADODB.Recordset
            Dim rsPla As New ADODB.Recordset
            Dim rsObs As New ADODB.Recordset

            Dim strFilter As String = ""
            Dim strZaznam As String = ""
            'Dim strZakaznik As String = ""
            Dim strHlavicka As String = ""
            Dim strPlatbyPoPokojich As String = ""
            Dim strPlatbySouhrn As String = ""

            cn.Open(con)
            rsObj.Open("qryObjednavka", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)
            rsPlaSouhrn.Open("tblPlatbyZaUbytovaniSouhrn", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)
            rsPla.Open("tblPlatbyZaUbytovani", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)
            rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "ID=" & strID_Objednavka
            rsObj.Filter = strFilter

            strFilter = "ID_Obj=" & strID_Objednavka
            rsPla.Filter = strFilter
            rsPlaSouhrn.Filter = strFilter

            If rsPlaSouhrn.BOF And rsPlaSouhrn.EOF Then
                MsgBox("Nejsou určeny pokoje pro ubytování." & vbCrLf &
                "Soubor Platba.txt nebyl vygenerován", MsgBoxStyle.Critical, "Systémová zpráva")

                Exit Sub
            End If

            'strZakaznik = My.Forms.Platby.TextBoxZakaznik.Text
            strHlavicka = "Zákazník:         " & strZakaznik & vbCrLf & vbCrLf &
            "Termín pobytu:    " & rsObj.Fields("DatumOd").Value & " - " & rsObj.Fields("DatumDo").Value &
            "     " & "Počet nocí: " & rsObj.Fields("PocetNoci").Value

            Dim strDospeli As String = ""
            Dim strDeti_6_15 As String = ""
            Dim strDeti_2_6 As String = ""
            Dim strDeti_0_2 As String = ""
            Dim strPes As String = ""
            Dim strPristylka As String = ""

            Do While Not rsPla.BOF And Not rsPla.EOF
                strFilter = "ID=" & rsPla.Fields("ID_Obs").Value
                rsObs.Filter = strFilter

                If rsPla.Fields("Platba_Dospeli").Value > 0 Then
                    strDospeli = "      Dospělí (" & rsObs.Fields("Dospeli").Value & ")       = " & rsPla.Fields("Platba_Dospeli").Value & " Kč" & vbCrLf
                Else
                    strDospeli = ""
                End If

                If rsPla.Fields("Platba_Deti_6_15").Value > 0 Then
                    strDeti_6_15 = "      Děti 6-15 (" & rsObs.Fields("Deti_6_15").Value & ")     = " & rsPla.Fields("Platba_Deti_6_15").Value & " Kč" & vbCrLf
                Else
                    strDeti_6_15 = ""
                End If

                If rsPla.Fields("Platba_Deti_2_6").Value > 0 Then
                    strDeti_2_6 = "      Děti 2-6 (" & rsObs.Fields("Deti_2_6").Value & ")      = " & rsPla.Fields("Platba_Deti_2_6").Value & " Kč" & vbCrLf
                Else
                    strDeti_2_6 = ""
                End If

                If rsPla.Fields("Platba_Deti_0_2").Value > 0 Then
                    strDeti_0_2 = "      Děti 0-2 (" & rsObs.Fields("Deti_0_2").Value & ")      = " & rsPla.Fields("Platba_Deti_0_2").Value & " Kč" & vbCrLf
                Else
                    strDeti_0_2 = ""
                End If

                If rsPla.Fields("Platba_Pes").Value > 0 Then
                    strPes = "      Pes (" & rsObs.Fields("Pes").Value & ")           = " & rsPla.Fields("Platba_Pes").Value & " Kč" & vbCrLf
                Else
                    strPes = ""
                End If

                If rsPla.Fields("Platba_Pristylka").Value > 0 Then
                    strPristylka = "      Přistýlka (" & rsObs.Fields("PristylkaPocet").Value & ")     = " & rsPla.Fields("Platba_Pristylka").Value & " Kč" & vbCrLf
                Else
                    strPristylka = ""
                End If

                strPlatbyPoPokojich = strPlatbyPoPokojich & "Pokoj " & rsPla.Fields("Pokoj").Value &
                "     " & "- počet nocí " & rsPla.Fields("PocetNoci").Value & vbCrLf &
                strDospeli &
                strDeti_6_15 &
                strDeti_2_6 &
                strDeti_0_2 &
                strPes &
                strPristylka &
                vbCrLf

                rsPla.MoveNext()
            Loop

            strPlatbySouhrn = "Cena bez DPH        = " & rsPlaSouhrn.Fields("CelkemBezDPHPoSleve").Value & " Kč" &
            vbCrLf &
            "DPH " & rsPlaSouhrn.Fields("SazbaDPH%").Value & "%             = " & rsPlaSouhrn.Fields("DPHPoSLeve").Value & " Kč" &
            vbCrLf &
            "Cena včetně DPH     = " & rsPlaSouhrn.Fields("CelkemSDPHPoSleve").Value & " Kč"

            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' Kontrola existence složky pro uložení souboru, případně její vytvoření pro tisk do souboru .txt
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            Dim strSlozkaSoubor As String = ""
            strSlozkaUser = ""

            strSlozkaUser = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
            strSlozkaSoubor = System.IO.Path.Combine(strSlozkaUser, "Dokumenty\Penzion")

            If Not System.IO.Directory.Exists(strSlozkaSoubor) Then
                System.IO.Directory.CreateDirectory(strSlozkaSoubor)
            End If

            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' Vytvoření souboru platba.txt
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            Dim strSoubor As String

            strSoubor = strSlozkaSoubor & "\Platba.txt"

            My.Computer.FileSystem.WriteAllText(strSlozkaSoubor & "\Platba.txt",
            "KALKULACE CENY ZA UBYTOVÁNÍ V PENZIONU ŽLEBSKÁ LHOTKA" & vbCrLf & vbCrLf & vbCrLf &
            strHlavicka & vbCrLf & vbCrLf &
            strPlatbyPoPokojich & vbCrLf &
            strPlatbySouhrn &
            vbCrLf, False)

            MsgBox("Soubor Platba.txt byl úspěšně vygenerován." & vbCrLf & strSoubor, MsgBoxStyle.Information, "Systémová zpráva")

            rsObj.Close()
            rsZak.Close()
            rsPlaSouhrn.Close()
            rsPla.Close()
            cn.Close()


        Catch ex As System.Exception

            Dim strMessageError As String = “Chyba v modulu subTiskPlatba." & vbCrLf & ex.Message
            Dim strCaption As String = "Systémová zpráva"
            System.Windows.Forms.MessageBox.Show(strMessageError, strCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Sub

    Public Sub subTiskKontrolaObsazeniPokoju()

        ''''''''''''''''''''''''''''''''''''''''
        ' Tisk z Kontroly obsazení pokojů
        ''''''''''''''''''''''''''''''''''''''''
        Try

            Dim cn As New ADODB.Connection
            Dim rsKontrola As New ADODB.Recordset
            Dim strZaznam As String = ""
            Dim strDateOd As Date
            Dim strDateDo As Date
            Dim strPomCisloPokoje As Integer
            Dim strPomDatumDo As Date

            cn.Open(con)
            rsKontrola.Open("qryKontrolaPokoju", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)

            ' Datumy termínu kontroly
            If DOd = #12:00:00 AM# Then
                strDateOd = Today
            Else
                strDateOd = DOd
            End If

            If DDo = #12:00:00 AM# Then
                strDateDo = Today
            Else
                strDateDo = DDo
            End If

            ' Generování záznamu
            Do While Not rsKontrola.BOF And Not rsKontrola.EOF
                If strZaznam = "" Then
                    strPomCisloPokoje = rsKontrola.Fields("CisloPokoje").Value
                End If

                If rsKontrola.Fields("CisloPokoje").Value <> strPomCisloPokoje Then
                    strZaznam = strZaznam & vbCrLf & "---------------------------------------------------------" & vbCrLf
                End If

                If rsKontrola.Fields("CisloPokoje").Value = strPomCisloPokoje And strPomDatumDo = rsKontrola.Fields("DatumOd").Value Then
                    strZaznam = strZaznam & "                        POZOR!!! NUTNO RYCHLE PŘEVLÉKNOUT" & vbCrLf
                End If

                If rsKontrola.Fields("CisloPokoje").Value = strPomCisloPokoje And strPomDatumDo > rsKontrola.Fields("DatumOd").Value Then
                    strZaznam = strZaznam & "                        !!!  KOLIZE UBYTOVÁNÍ  !!!" & vbCrLf
                End If

                strZaznam = strZaznam & vbCrLf & "Číslo pokoje: " & rsKontrola.Fields("CisloPokoje").Value & vbCrLf &
                "Datum Od: " & rsKontrola.Fields("DatumOd").Value & "      " &
                "Datum Do: " & rsKontrola.Fields("DatumDo").Value & vbCrLf &
                "Zákazník: " & rsKontrola.Fields("ZakaznikJmeno").Value & vbCrLf &
                "Počet ubytovaných: " & rsKontrola.Fields("PocetUbytovanych").Value & vbCrLf

                strPomCisloPokoje = rsKontrola.Fields("CisloPokoje").Value
                strPomDatumDo = rsKontrola.Fields("DatumDo").Value
                rsKontrola.MoveNext()
            Loop

            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' Kontrola existence složky pro uložení souboru, případně její vytvoření
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            strSlozkaUser = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
            Dim strSlozkaSoubor As String = System.IO.Path.Combine(strSlozkaUser, "Dokumenty\Penzion")

            If Not System.IO.Directory.Exists(strSlozkaSoubor) Then
                System.IO.Directory.CreateDirectory(strSlozkaSoubor)
            End If

            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' Vytvoření souboru PrehledObjednavek.txt
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            Dim strSoubor As String
            strSoubor = strSlozkaSoubor & "\KontrolaObsazeniPokoju.txt"

            'My.Computer.FileSystem.WriteAllText(Environment.CurrentDirectory & "\PrehledObjednavek.txt"

            My.Computer.FileSystem.WriteAllText(strSlozkaSoubor & "\KontrolaObsazeniPokoju.txt",
                    "KONTROLA OBSAZENÍ POKOJŮ pro termín " & strDateOd & " - " & strDateDo & vbCrLf & "(vygenerováno " & Today & ")" & vbCrLf & vbCrLf &
                    strZaznam &
                    vbCrLf & vbCrLf, False)

            rsKontrola.Close()
            cn.Close()


            MsgBox("Soubor KontrolaObsazeniPokoju.txt byl úspěšně vygenerován." & vbCrLf & strSoubor, MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As System.Exception

            Dim strMessageError As String = “Chyba v modulu subTiskKontrolaObsazeniPokoju." & vbCrLf & ex.Message
            Dim strCaption As String = "Systémová zpráva"
            System.Windows.Forms.MessageBox.Show(strMessageError, strCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Sub

    Public Sub subTiskPrehledTrzeb()

        ''''''''''''''''''''''''''''''''''''''''
        ' Tisk z Přehledu tržeb
        ''''''''''''''''''''''''''''''''''''''''
        Try

            Dim cn As New ADODB.Connection
            Dim rsObj As New ADODB.Recordset
            Dim rsPrehTrz As New ADODB.Recordset

            Dim strFilter As String = ""
            Dim strDate As Date = Today
            Dim strZaznam As String = ""

            Dim strDateOd As Date
            Dim strDateDo As Date

            'Dim strID_Obj As Integer
            Dim strPokoje As String = ""

            cn.Open(con)
            rsObj.Open("qryObjednavka", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)
            rsPrehTrz.Open("tblTrzbyPrehled", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)

            ' Vytvoření položek zápisu pro tisk

            Do While Not rsPrehTrz.EOF
                strFilter = "ID=" & rsPrehTrz.Fields("ID_Obj").Value
                rsObj.Filter = strFilter

                strZaznam = strZaznam & vbCrLf & "Zákazník: " & rsObj.Fields("ZakaznikJmeno").Value & vbCrLf
                strZaznam = strZaznam & "Datum Od: " & rsObj.Fields("DatumOd").Value & "      " & "Datum Do: " & rsObj.Fields("DatumDo").Value & vbCrLf

                strZaznam = strZaznam & "Platba s DPH    " & rsPrehTrz.Fields("PlatbaSDPH").Value & " Kč" & vbCrLf
                strZaznam = strZaznam & "DPH             " & rsPrehTrz.Fields("DPH").Value & " Kč" & vbCrLf
                strZaznam = strZaznam & "Platba bez DPH  " & rsPrehTrz.Fields("PlatbaBezDPH").Value & " Kč"
                strZaznam = strZaznam & vbCrLf & vbCrLf

                rsPrehTrz.MoveNext()
            Loop

            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' Kontrola existence složky pro uložení souboru, případně její vytvoření
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            strSlozkaUser = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
            Dim strSlozkaSoubor As String = System.IO.Path.Combine(strSlozkaUser, "Dokumenty\Penzion")

            If Not System.IO.Directory.Exists(strSlozkaSoubor) Then
                System.IO.Directory.CreateDirectory(strSlozkaSoubor)
            End If

            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' Vytvoření souboru PrehledTrzeb.txt
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            Dim strSoubor As String
            strSoubor = strSlozkaSoubor & "\PrehledTrzeb.txt"

            'My.Computer.FileSystem.WriteAllText(Environment.CurrentDirectory & "\PrehledTrzeb.txt"

            If strFilterObjednavek = "VyberDatumu" Then
                My.Computer.FileSystem.WriteAllText(strSlozkaSoubor & "\PrehledTrzeb.txt",
                    "PŘEHLED TRŽEB pro termín " & strDateOd & " - " & strDateDo & vbCrLf & "(vygenerováno " & Today & ")" & vbCrLf & vbCrLf &
                    strZaznam &
                    vbCrLf & vbCrLf, False)

            Else
                My.Computer.FileSystem.WriteAllText(strSlozkaSoubor & "\PrehledTrzeb.txt",
                    "PŘEHLED TRŽEB" & vbCrLf & "(vygenerováno " & Today & ")" & vbCrLf & vbCrLf &
                    strZaznam &
                    vbCrLf & vbCrLf, False)
            End If

            rsObj.Close()
            rsPrehTrz.Close()
            cn.Close()


            MsgBox("Soubor PrehledTrzeb.txt byl úspěšně vygenerován." & vbCrLf & strSoubor, MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As System.Exception

            Dim strMessageError As String = “Chyba v modulu subTiskPrehledTrzeb." & vbCrLf & ex.Message
            Dim strCaption As String = "Systémová zpráva"
            System.Windows.Forms.MessageBox.Show(strMessageError, strCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Sub

    Public Sub subTiskUctu()

        ''''''''''''''''''''''''''''''''''''''''''''''''''
        ' Tisk Plateb za ubytování přes Alt+T do souboru
        ''''''''''''''''''''''''''''''''''''''''''''''''''

        Try

            Dim cn As New ADODB.Connection
            Dim rsObj As New ADODB.Recordset
            Dim rsPlaSouhrn As New ADODB.Recordset
            Dim rsPla As New ADODB.Recordset
            Dim rsObs As New ADODB.Recordset
            Dim rsPok As New ADODB.Recordset
            Dim rsPom As New ADODB.Recordset

            Dim strFilter As String = ""
            Dim strZaznam As String = ""
            'Dim strZakaznik As String = ""
            Dim strHlavicka As String = ""
            Dim strPlatbyPoPokojich As String = ""
            Dim strPlatbySouhrn As String = ""

            cn.Open(con)
            rsObj.Open("qryObjednavka", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)
            rsPlaSouhrn.Open("tblPlatbyZaUbytovaniSouhrn", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)
            rsPla.Open("tblPlatbyZaUbytovani", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)
            rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)
            rsPok.Open("regPokoje", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)
            rsPom.Open("tblPomocna", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)

            ' Výmaz tabulky tblPomocna (rsPom)
            Do While Not rsPom.BOF And Not rsPom.EOF
                rsPom.Delete()
                rsPom.MoveNext()
            Loop

            ' Filtr tabulek podle čísla objednávky
            strFilter = "ID=" & My.Forms.Platby.ID_ObjTextBox.Text
            rsObj.Filter = strFilter
            strFilter = "ID_Obj=" & My.Forms.Platby.ID_ObjTextBox.Text
            rsPla.Filter = strFilter
            rsPlaSouhrn.Filter = strFilter
            strFilter = "ID_Objednavka=" & My.Forms.Platby.ID_ObjTextBox.Text
            rsObs.Filter = strFilter

            If Not rsPla.BOF And Not rsPla.EOF Then
                Do While Not rsPla.BOF And Not rsPla.EOF
                    rsPom.AddNew()
                    rsPom.Fields("ID_Obj").Value = rsObj.Fields("ID").Value
                    rsPom.Fields("CisloObjednavky").Value = rsObj.Fields("ID").Value
                    rsPom.Fields("Zakaznik").Value = rsObj.Fields("ZakaznikJmeno").Value
                    rsPom.Fields("Datum_Od").Value = rsObj.Fields("DatumOd").Value
                    rsPom.Fields("Datum_Do").Value = rsObj.Fields("DatumDo").Value
                    rsPom.Fields("PocetNociCelkem").Value = rsObj.Fields("PocetNoci").Value
                    rsPom.Fields("UbytovanoCelkem").Value = rsObj.Fields("Dospeli").Value + rsObj.Fields("Deti_6_15").Value + rsObj.Fields("Deti_2_6").Value + rsObj.Fields("Deti_0_2").Value

                    rsPom.Fields("CisloPokoje").Value = rsPla.Fields("Pokoj").Value
                    rsPom.Fields("PocetNoci").Value = rsPla.Fields("PocetNoci").Value

                    'strFilter = "ID_Objednavka=" & My.Forms.Platby.ID_ObjTextBox.Text & "CisloPokoje=" & rsPla.Fields("Pokoj").Value
                    strFilter = "CisloPokoje=" & rsPla.Fields("Pokoj").Value
                    rsPok.Filter = strFilter
                    'strFilter = "ID_Objednavka=" & My.Forms.Platby.ID_ObjTextBox.Text & " AND " & "ID_Pokoj=" & rsPok.Fields("ID").Value
                    strFilter = "ID=" & rsPla.Fields("ID_Obs").Value
                    rsObs.Filter = strFilter

                    'rsPom.Fields("PocetUbytovanych").Value = rsObs.Fields("Dospeli").Value + rsObs.Fields("Deti_6_15").Value +
                    '    rsObs.Fields("Deti_2_6").Value + rsObs.Fields("Deti_0_2").Value + rsObs.Fields("PristylkaPocet").Value

                    rsPom.Fields("PocetUbytovanych").Value = rsObs.Fields("Dospeli").Value + rsObs.Fields("Deti_6_15").Value +
                        rsObs.Fields("Deti_2_6").Value + rsObs.Fields("Deti_0_2").Value

                    rsPom.Fields("PocetDospeli").Value = rsObs.Fields("Dospeli").Value

                    rsPom.Fields("PocetDeti_6_15").Value = rsObs.Fields("Deti_6_15").Value
                    rsPom.Fields("PocetDeti_2_6").Value = rsObs.Fields("Deti_2_6").Value
                    rsPom.Fields("PocetDeti_0_2").Value = rsObs.Fields("Deti_0_2").Value
                    rsPom.Fields("PocetPristylka").Value = rsObs.Fields("PristylkaPocet").Value
                    rsPom.Fields("PocetPes").Value = rsObs.Fields("Pes").Value
                    rsPom.Fields("JmenoUbytovaneho").Value = rsObs.Fields("JmenoUbytovaneho").Value

                    rsPom.Fields("PlatbaCelkemZaPokoj").Value = rsPla.Fields("Platba_Dospeli").Value +
                            rsPla.Fields("Platba_Deti_6_15").Value + rsPla.Fields("Platba_Deti_2_6").Value +
                            rsPla.Fields("Platba_Deti_0_2").Value + rsPla.Fields("Platba_Pristylka").Value +
                            rsPla.Fields("Platba_Pes").Value
                    rsPom.Fields("PlatbaDospeli").Value = rsPla.Fields("Platba_Dospeli").Value
                    rsPom.Fields("PlatbaDeti_6_15").Value = rsPla.Fields("Platba_Deti_6_15").Value
                    rsPom.Fields("PlatbaDeti_2_6").Value = rsPla.Fields("Platba_Deti_2_6").Value
                    rsPom.Fields("PlatbaDeti_0_2").Value = rsPla.Fields("Platba_Deti_0_2").Value
                    rsPom.Fields("PlatbaPristylka").Value = rsPla.Fields("Platba_Pristylka").Value
                    rsPom.Fields("PlatbaPes").Value = rsPla.Fields("Platba_Pes").Value

                    rsPom.Fields("PlatbaSDPH").Value = rsPlaSouhrn.Fields("Platba_Celkem").Value
                    rsPom.Fields("DPH").Value = rsPlaSouhrn.Fields("DPH").Value
                    rsPom.Fields("PlatbaBezDPH").Value = rsPlaSouhrn.Fields("Platba_Celkem").Value - rsPlaSouhrn.Fields("DPH").Value
                    rsPom.Fields("Sleva%").Value = rsPlaSouhrn.Fields("Sleva%").Value
                    rsPom.Fields("SlevaKč").Value = rsPlaSouhrn.Fields("SlevaKč").Value
                    rsPom.Fields("PlatbaSDPHPoSleve").Value = rsPlaSouhrn.Fields("CelkemSDPHPoSLeve").Value
                    rsPom.Fields("DPHPoSleve").Value = rsPlaSouhrn.Fields("DPHPoSleve").Value
                    rsPom.Fields("PlatbaBezDPHPoSleve").Value = rsPlaSouhrn.Fields("CelkemBezDPHPoSleve").Value
                    rsPom.Fields("ZaplacenaZaloha").Value = rsPlaSouhrn.Fields("ZalohaZaplacena").Value
                    rsPom.Fields("ZbyvaDoplatit").Value = rsPlaSouhrn.Fields("ZbyvaDoplatit").Value
                    rsPom.Fields("CenaZaDum").Value = rsPlaSouhrn.Fields("CenaZaDum").Value

                    rsPom.Update()
                    rsPla.MoveNext()
                Loop

            Else
                ' Cena za celý dům
                rsPom.AddNew()
                rsPom.Fields("ID_Obj").Value = rsObj.Fields("ID").Value
                rsPom.Fields("CisloObjednavky").Value = rsObj.Fields("ID").Value
                rsPom.Fields("Zakaznik").Value = rsObj.Fields("ZakaznikJmeno").Value
                rsPom.Fields("Datum_Od").Value = rsObj.Fields("DatumOd").Value
                rsPom.Fields("Datum_Do").Value = rsObj.Fields("DatumDo").Value
                rsPom.Fields("PocetNociCelkem").Value = rsObj.Fields("PocetNoci").Value
                rsPom.Fields("UbytovanoCelkem").Value = rsObj.Fields("Dospeli").Value + rsObj.Fields("Deti_6_15").Value + rsObj.Fields("Deti_2_6").Value + rsObj.Fields("Deti_0_2").Value

                rsPom.Fields("PlatbaSDPH").Value = rsPlaSouhrn.Fields("Platba_Celkem").Value
                rsPom.Fields("DPH").Value = rsPlaSouhrn.Fields("DPH").Value
                rsPom.Fields("PlatbaBezDPH").Value = rsPlaSouhrn.Fields("Platba_Celkem").Value - rsPlaSouhrn.Fields("DPH").Value
                rsPom.Fields("Sleva%").Value = rsPlaSouhrn.Fields("Sleva%").Value
                rsPom.Fields("SlevaKč").Value = rsPlaSouhrn.Fields("SlevaKč").Value
                rsPom.Fields("PlatbaSDPHPoSleve").Value = rsPlaSouhrn.Fields("CelkemSDPHPoSLeve").Value
                rsPom.Fields("DPHPoSleve").Value = rsPlaSouhrn.Fields("DPHPoSleve").Value
                rsPom.Fields("PlatbaBezDPHPoSleve").Value = rsPlaSouhrn.Fields("CelkemBezDPHPoSleve").Value
                rsPom.Fields("ZaplacenaZaloha").Value = rsPlaSouhrn.Fields("ZalohaZaplacena").Value
                rsPom.Fields("ZbyvaDoplatit").Value = rsPlaSouhrn.Fields("ZbyvaDoplatit").Value

                rsPom.Update()
            End If

            'MsgBox("Pomocná tabulka byla úspěšně vygenerována.", MsgBoxStyle.Information, "Systémová zpráva")

            rsObj.Close()
            rsPlaSouhrn.Close()
            rsPla.Close()
            rsObs.Close()
            rsPok.Close()
            rsPom.Close()
            cn.Close()


        Catch ex As System.Exception

            My.Forms.InfoPrint.Close()

            Dim strMessageError As String = “Chyba v modulu subTiskPlatba." & vbCrLf & ex.Message
            Dim strCaption As String = "Systémová zpráva"
            System.Windows.Forms.MessageBox.Show(strMessageError, strCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Sub


End Module
