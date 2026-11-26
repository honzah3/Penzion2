Module ModuleTrzby

    Private strDatOd As Date
    Private strDatDo As Date
    Private strCisloObjednavky As String = ""
    'Private strJmenoZakaznika As String = ""

    Public Sub VypocetTrzeb()

        Try

            Dim cn As New ADODB.Connection
            Dim rsPlaSou As New ADODB.Recordset
            Dim rsPla As New ADODB.Recordset
            Dim rsObj As New ADODB.Recordset
            Dim rsObs As New ADODB.Recordset
            Dim rsZak As New ADODB.Recordset

            Dim strFilterObj As String = ""
            Dim strFilterObjZaplaceno As String = ""
            Dim strFilterPla As String = ""
            Dim strFilter2 As String = ""

            Dim strTrzbaCelkem As Double = 0
            Dim strTrzba1 As Double = 0
            Dim strTrzba2 As Double = 0
            Dim strTrzba3 As Double = 0
            Dim strTrzbaKontrolniSoucet As Double = 0
            Dim strTrzba As Double = 0

            Dim strZpusobVypoctuPlatby As String = ""
            Dim strFilterPlaSou As String = ""

            Dim strFilterZakaznika As String

            cn.Open(con)
            rsPlaSou.Open("tblPlatbyZaUbytovaniSouhrn", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsPla.Open("tblPlatbyZaUbytovani", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            strDatOd = DOd
            strDatDo = DDo

            ' Kontrola zda vybraný interval není starší než 1.1 2014
            If DateTime.Compare(DOd, #1/1/2014#) < 0 Or DateTime.Compare(DDo, #1/1/2014#) < 0 Then
                MsgBox("Nelze provést výpočet pro objednávky před 1.1.2014", MsgBoxStyle.Critical, "Systémová zpráva")
                Exit Sub
            End If

            ' Filtr všech objenávek podle datumů
            strFilterObj = "((DatumOd<=#" & strDatOd & "# AND " & "DatumDo>=#" & strDatOd & "#)" & " AND " & "Zruseno=False" & " AND " & "Ubytovani=True)" _
                            & " OR " _
                            & "((DatumOd>=#" & strDatOd & "# AND " & "DatumDo<=#" & strDatDo & "#)" & " AND " & "Zruseno=False" & " AND " & "Ubytovani=True)" _
                            & " OR " _
                            & "((DatumOd<=#" & strDatDo & "# AND " & "DatumDo>=#" & strDatDo & "#)" & " AND " & "Zruseno=False" & " AND " & "Ubytovani=True)"

            ' Filtr nezaplacencýh objenávek podle datumů
            strFilterObjZaplaceno = "((DatumOd<=#" & strDatOd & "# AND " & "DatumDo>=#" & strDatOd & "#)" & " AND Zruseno=False AND Ubytovani=True AND Zaplaceno=False)" _
                            & " Or " _
                            & "((DatumOd>=#" & strDatOd & "# And " & "DatumDo<=#" & strDatDo & "#)" & " And Zruseno=False And Ubytovani=True AND Zaplaceno=False)" _
                            & " OR " _
                            & "((DatumOd<=#" & strDatDo & "# AND " & "DatumDo>=#" & strDatDo & "#)" & " AND Zruseno=False AND Ubytovani=True And Zaplaceno=False)"


            ' Počet všech vybraných objednávek
            rsObj.Filter = strFilterObj
            Dim i As Integer = rsObj.RecordCount

            ' Počet nezaplacených vybraných objednávek
            rsObj.Filter = strFilterObjZaplaceno
            Dim j As Integer = rsObj.RecordCount


            ' Kontrola zda jsou vybrané nějaké objednávky
            rsObj.Filter = strFilterObj
            If rsObj.BOF And rsObj.EOF Then

                My.Forms.Trzby.TextBoxTrzby1.Text = 0
                My.Forms.Trzby.TextBoxTrzby2.Text = 0
                My.Forms.Trzby.TextBoxTrzby3.Text = 0
                My.Forms.Trzby.TextBoxTrzbyCelkem.Text = 0
                My.Forms.Trzby.TextBoxTrzbyKontrolniSoucet.Text = 0

                MsgBox("Ve vybraném období nejsou žádné objednávky.", MsgBoxStyle.Exclamation, "Systémová zpráva")
                Exit Sub
            End If


            ' Nastavení ProgressBar
            My.Forms.Trzby.ProgressBarTrzby.Visible = True
            My.Forms.Trzby.LabelPrepocetTrzeb.Visible = True
            My.Forms.Trzby.LabelPrepocetTrzeb.Refresh()

            My.Forms.Trzby.ProgressBarTrzby.Minimum = 0
            My.Forms.Trzby.ProgressBarTrzby.Maximum = j
            My.Forms.Trzby.ProgressBarTrzby.Value = 0


            ' Kontrola zda jsou u všech objednávek vypočteny platby
            ''Do While Not rsObj.EOF
            '    strCisloObjednavky = rsObj.Fields("ID").Value
            '    strFilterPlaSou = "ID_Obj=" & strCisloObjednavky
            '    rsPlaSou.Filter = strFilterPlaSou

            '    'If rsPlaSou.BOF Or rsPlaSou.EOF Then
            '    strZaplaceno = False
            '    strID_Objednavka = rsObj.Fields("ID").Value
            '    strID_Zakaznik = rsObj.Fields("ID_Zakaznik").Value
            '    rsPla.Close()
            '    rsPlaSou.Close()

            '    Call subPlatby()

            '    rsPla.Open("tblPlatbyZaUbytovani", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            '    rsPlaSou.Open("tblPlatbyZaUbytovaniSouhrn", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            '    strFilterPlaSou = "ID_Obj=" & rsObj.Fields("ID").Value
            '    rsPlaSou.Filter = strFilterPlaSou

            '    'End If


            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' Přepočet plateb u všech nezaplacených objednávek
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            '''
            strID_ObjednavkaOld = strID_Objednavka
            strID_ZakaznikOld = strID_Zakaznik

            rsObj.Filter = strFilterObjZaplaceno
            Do While Not rsObj.EOF
                My.Forms.Trzby.ProgressBarTrzby.Value = My.Forms.Trzby.ProgressBarTrzby.Value + 1

                strID_Objednavka = rsObj.Fields("ID").Value
                strID_Zakaznik = rsObj.Fields("ID_Zakaznik").Value

                ' Vyhledání jména Zakaznika
                strFilterZakaznika = "ID=" & strID_Zakaznik
                rsZak.Filter = strFilterZakaznika
                strJmenoZakaznika = rsZak.Fields("Prijmeni").Value
                If Not IsDBNull(rsZak.Fields("Jmeno").Value) Then
                    strJmenoZakaznika = strJmenoZakaznika & " " & rsZak.Fields("Jmeno").Value
                End If

                ' Nalezení ID ceníku
                strFilterPlaSou = "ID_Obj=" & strID_Objednavka
                rsPlaSou.Filter = strFilterPlaSou
                strID_Ceniku = rsPlaSou.Fields("ID_Cenik").Value

                Call subPlatby()

                rsObj.MoveNext()
            Loop

            strID_Zakaznik = strID_ZakaznikOld
            strID_Objednavka = strID_ObjednavkaOld


            rsObj.Filter = strFilterObj
            rsObj.MoveFirst()

            ''''''''''''''''''''''''''''''''''''''''''''''''
            ' Výpočet tržeb
            ''''''''''''''''''''''''''''''''''''''''''''''''
            Do While Not rsObj.EOF
                'My.Forms.Trzby.ProgressBarTrzby.Value = My.Forms.Trzby.ProgressBarTrzby.Value + 1

                strCisloObjednavky = rsObj.Fields("ID").Value

                ''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                ' Z tblPatbyZaUbytovaniSouhrn počítán Kontrolní součet
                ''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                strFilterPla = "ID_Obj=" & rsObj.Fields("ID").Value
                rsPlaSou.Filter = strFilterPla

                If Not rsPlaSou.EOF Then
                    strTrzbaKontrolniSoucet = strTrzbaKontrolniSoucet + rsPlaSou.Fields("CelkemSDPHPoSleve").Value

                    ' Způsob výpočtu platby:
                    If rsPlaSou.Fields("PlatneCeniky").Value = True Then
                        strZpusobVypoctuPlatby = "PlatneCeniky"
                    End If

                    If rsPlaSou.Fields("JednotnaCena").Value = True Then
                        strZpusobVypoctuPlatby = "JednotnaCena"
                    End If

                    If rsPlaSou.Fields("CenaZaDum").Value = True Then
                        strZpusobVypoctuPlatby = "CenaZaDum"
                    End If
                End If

                ''''''''''''''''''''''''''''''''''''''''''
                ' Z tblPatbyZaUbytovani proveden výpočet
                ''''''''''''''''''''''''''''''''''''''''''
                rsPla.Filter = strFilterPla

                If strZpusobVypoctuPlatby = "PlatneCeniky" Or strZpusobVypoctuPlatby = "JednotnaCena" Then

                    Do While Not rsPla.EOF

                        strTrzba = rsPla.Fields("Platba_Dospeli").Value + rsPla.Fields("Platba_Deti_6_15").Value + rsPla.Fields("Platba_Deti_2_6").Value + rsPla.Fields("Platba_Deti_0_2").Value + rsPla.Fields("Platba_Pes").Value + rsPla.Fields("Platba_Pristylka").Value

                        ' Oprava Null položek v Sleva% a SlevaKč
                        If IsDBNull(rsPlaSou.Fields("Sleva%").Value) Then
                            rsPlaSou.Fields("Sleva%").Value = 0
                            rsPlaSou.Update()
                        End If

                        If IsDBNull(rsPlaSou.Fields("SlevaKč").Value) Then
                            rsPlaSou.Fields("SlevaKč").Value = 0
                            rsPlaSou.Update()
                        End If

                        ' Výpočet ceny o slevě

                        If rsPlaSou.Fields("Sleva%").Value > 0 Then
                            strTrzba = strTrzba - strTrzba * (rsPlaSou.Fields("Sleva%").Value / 100)
                        End If


                        Select Case rsPla.Fields("ID_Bud").Value
                            Case 1
                                strTrzba1 = strTrzba1 + strTrzba
                            Case 2
                                strTrzba2 = strTrzba2 + strTrzba
                            Case 3
                                strTrzba3 = strTrzba3 + strTrzba
                        End Select

                        strTrzbaCelkem = strTrzbaCelkem + strTrzba

                        rsPla.MoveNext()
                    Loop

                End If

                If strZpusobVypoctuPlatby = "CenaZaDum" Then
                    strTrzba = rsPlaSou.Fields("CelkemSDPHPoSleve").Value
                    strFilter2 = "ID_Objednavka=" & rsObj.Fields("ID").Value
                    rsObs.Filter = strFilter2

                    Select Case rsObs.Fields("ID_Budova").Value
                        Case 1
                            strTrzba1 = strTrzba1 + strTrzba
                        Case 2
                            strTrzba2 = strTrzba2 + strTrzba
                        Case 3
                            strTrzba3 = strTrzba3 + strTrzba
                    End Select
                    strTrzbaCelkem = strTrzbaCelkem + strTrzba
                End If

                rsObj.MoveNext()
            Loop

            My.Forms.Trzby.TextBoxTrzby1.Text = strTrzba1
            My.Forms.Trzby.TextBoxTrzby2.Text = strTrzba2
            My.Forms.Trzby.TextBoxTrzby3.Text = strTrzba3
            My.Forms.Trzby.TextBoxTrzbyCelkem.Text = strTrzbaCelkem
            My.Forms.Trzby.TextBoxTrzbyKontrolniSoucet.Text = strTrzbaKontrolniSoucet

            My.Forms.Trzby.TextBoxTrzby1.Text = FormatCurrency(My.Forms.Trzby.TextBoxTrzby1.Text)
            My.Forms.Trzby.TextBoxTrzby2.Text = FormatCurrency(My.Forms.Trzby.TextBoxTrzby2.Text)
            My.Forms.Trzby.TextBoxTrzby3.Text = FormatCurrency(My.Forms.Trzby.TextBoxTrzby3.Text)
            My.Forms.Trzby.TextBoxTrzbyCelkem.Text = FormatCurrency(My.Forms.Trzby.TextBoxTrzbyCelkem.Text)
            My.Forms.Trzby.TextBoxTrzbyKontrolniSoucet.Text = FormatCurrency(My.Forms.Trzby.TextBoxTrzbyKontrolniSoucet.Text)

            rsPlaSou.Close()
            rsPla.Close()
            rsObj.Close()
            rsObs.Close()
            rsZak.Close()
            cn.Close()


            My.Forms.Trzby.ProgressBarTrzby.Visible = False
            My.Forms.Trzby.LabelPrepocetTrzeb.Visible = False

            If strPrepocetTrzebButton = True Then
                MsgBox("Přepočet tržeb byl úspěšně dokončen.", MsgBoxStyle.Information, "Tržby")
            End If

        Catch ex As Exception

            Dim strMsg As String
            strMsg = "Chyba při výpočtu tržeb." & vbCrLf & "Číslo objednávky: " & strID_Objednavka & "  Zákazník: " & strJmenoZakaznika & vbCrLf & "Není stanoven ceník." & vbCrLf & "Spusťte Služby\Kontrola dat."
            MsgBox(strMsg, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Public Sub subTrzbyPrehled(ByVal IDBudova As Integer)

        Try

            Dim cn As New ADODB.Connection
            Dim rsPla As New ADODB.Recordset
            Dim rsPlaSou As New ADODB.Recordset
            Dim rsObj As New ADODB.Recordset
            Dim rsZak As New ADODB.Recordset
            Dim rsBud As New ADODB.Recordset
            'Dim rsDPH As New ADODB.Recordset
            Dim rsTrzPreh As New ADODB.Recordset
            'Dim rsCeniky As New ADODB.Recordset

            Dim strFilterObj As String
            Dim strFilterZak As String
            Dim strFilterPla As String
            Dim strFilterPlaSou As String

            Dim strTrzbaSDPH As Double = 0
            Dim strSazbaDPH As Integer = 0
            Dim strTrzbaBezDPH As Double = 0
            Dim strVyseDPH As Double = 0

            Dim strZpusobVypoctuPlatby As String = ""
            Dim strID_Budovy As Integer = 0

            cn.Open(con)
            rsPla.Open("tblPlatbyZaUbytovani", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsPlaSou.Open("tblPlatbyZaUbytovaniSouhrn", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsObj.Open("qryObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsBud.Open("regBudovy", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            'rsDPH.Open("regDPH", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsTrzPreh.Open("tblTrzbyPrehled", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            'rsCeniky.Open("regCenikyUbytovani", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            strDatOd = DOd
            strDatDo = DDo

            'Výmaz tabulky tblTrzbyPrehled
            Do While Not rsTrzPreh.BOF And Not rsTrzPreh.EOF
                rsTrzPreh.Delete()
                rsTrzPreh.MoveNext()
            Loop


            ' Kontrola zda vybraný interval není starší než 1.1 2014
            If DateTime.Compare(DOd, #1/1/2014#) < 0 Or DateTime.Compare(DDo, #1/1/2014#) < 0 Then
                MsgBox("Nelze provést výpočet pro objednávky před 1.1.2014", MsgBoxStyle.Critical, "Sysstémová zpráva")
                Exit Sub
            End If

            'Nastavení filtru tblObjednavka
            strFilterObj = "((DatumOd<=#" & strDatOd & "# AND " & "DatumDo>=#" & strDatOd & "#)" & " AND " & "Zruseno=False" & " AND " & "Ubytovani=True)" _
                        & " OR " _
                        & "((DatumOd>=#" & strDatOd & "# AND " & "DatumDo<=#" & strDatDo & "#)" & " AND " & "Zruseno=False" & " AND " & "Ubytovani=True)" _
                        & " OR " _
                        & "((DatumOd<=#" & strDatDo & "# AND " & "DatumDo>=#" & strDatDo & "#)" & " AND " & "Zruseno=False" & " AND " & "Ubytovani=True)"

            rsObj.Filter = strFilterObj

            'Prolistování vyfiltrovaného seznamu objednávek

            Do While Not rsObj.EOF

                strCisloObjednavky = rsObj.Fields("ID").Value

                ' Nalezení zůsobu výpočtu platby vybrané objednávky
                strFilterPlaSou = "ID_Obj=" & rsObj.Fields("ID").Value
                rsPlaSou.Filter = strFilterPlaSou

                If Not rsPlaSou.EOF Then
                    If rsPlaSou.Fields("PlatneCeniky").Value = True Then
                        strZpusobVypoctuPlatby = "PlatneCeniky"
                    End If

                    If rsPlaSou.Fields("JednotnaCena").Value = True Then
                        strZpusobVypoctuPlatby = "JednotnaCena"
                    End If

                    If rsPlaSou.Fields("CenaZaDum").Value = True Then
                        strZpusobVypoctuPlatby = "CenaZaDum"
                    End If
                Else
                    strZaplaceno = False
                    strID_Objednavka = rsObj.Fields("ID").Value
                    strID_Zakaznik = rsObj.Fields("ID_Zakaznik").Value
                    rsPla.Close()
                    rsPlaSou.Close()

                    Call subPlatby()

                    rsPla.Open("tblPlatbyZaUbytovani", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
                    rsPlaSou.Open("tblPlatbyZaUbytovaniSouhrn", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
                    strFilterPlaSou = "ID_Obj=" & rsObj.Fields("ID").Value
                    rsPlaSou.Filter = strFilterPlaSou
                End If

                'Výpočet platby dle Platných ceníků nebo dle Jednotné ceny
                strTrzbaSDPH = 0
                If strZpusobVypoctuPlatby = "PlatneCeniky" Or strZpusobVypoctuPlatby = "JednotnaCena" Then
                    strFilterPla = "ID_Obj=" & rsObj.Fields("ID").Value & " AND " & "ID_Bud=" & IDBudova
                    rsPla.Filter = strFilterPla

                    If Not rsPla.EOF Then
                        Do While Not rsPla.EOF
                            strTrzbaSDPH = strTrzbaSDPH + rsPla.Fields("Platba_Dospeli").Value + rsPla.Fields("Platba_Deti_6_15").Value + rsPla.Fields("Platba_Deti_2_6").Value + rsPla.Fields("Platba_Deti_0_2").Value + rsPla.Fields("Platba_Pes").Value + rsPla.Fields("Platba_Pristylka").Value
                            rsPla.MoveNext()
                        Loop
                    Else
                        strTrzbaSDPH = 0
                    End If

                Else
                    'Výpočet platby podle Ceny za celý dům
                    strID_Budovy = rsPlaSou.Fields("ID_Bud").Value

                    If strID_Budovy = 0 Then
                        MsgBox("U metody 'Platba za celý dům' není uvedena Budova" & vbCrLf _
                           & "Číslo objednávky=" & rsPlaSou.Fields("ID_Obj").Value & vbCrLf _
                           & "Výpočet bude přerušen.", MsgBoxStyle.Critical, "Systémová zpráva")
                        'Výmaz tabulky tblTrzbyPrehled
                        rsTrzPreh.MoveFirst()
                        Do While Not rsTrzPreh.BOF And Not rsTrzPreh.EOF
                            rsTrzPreh.Delete()
                            rsTrzPreh.MoveNext()
                        Loop
                        rsPla.Close()
                        rsObj.Close()
                        rsZak.Close()
                        rsBud.Close()
                        'rsDPH.Close()
                        'rsCeniky.Close()
                        rsTrzPreh.Close()
                        cn.Close()


                        Exit Sub
                    End If

                    If IDBudova = strID_Budovy Then
                        'strTrzbaSDPH = strTrzbaSDPH + rsPlaSou.Fields("Platba_Celkem").Value
                        strTrzbaSDPH = rsPlaSou.Fields("Platba_Celkem").Value
                    Else
                        strTrzbaSDPH = 0
                    End If

                End If

                ' Oprava Null položek v Sleva% a SlevaKč
                If IsDBNull(rsPlaSou.Fields("Sleva%").Value) Then
                    rsPlaSou.Fields("Sleva%").Value = 0
                    rsPlaSou.Update()
                End If

                If IsDBNull(rsPlaSou.Fields("SlevaKč").Value) Then
                    rsPlaSou.Fields("SlevaKč").Value = 0
                    rsPlaSou.Update()
                End If

                If strTrzbaSDPH > 0 Then
                    '   Výpočet slevy
                    If rsPlaSou.Fields("Sleva%").Value > 0 Then
                        strTrzbaSDPH = strTrzbaSDPH - strTrzbaSDPH * (rsPlaSou.Fields("Sleva%").Value / 100)
                    End If

                    'strTrzbaSDPH = strTrzbaSDPH - rsPlaSou.Fields("SlevaKč").Value


                    ' Sazba DPH
                    'strFilterDPH = "Cinnost='Ubytování'"
                    'rsDPH.Filter = strFilterDPH
                    strSazbaDPH = rsPlaSou.Fields("SazbaDPH%").Value

                    ' Tržba bez DPH a výše DPH
                    strTrzbaBezDPH = strTrzbaSDPH * 100 / (100 + strSazbaDPH)
                    strVyseDPH = strTrzbaSDPH * strSazbaDPH / (100 + strSazbaDPH)

                    'Formát čísel
                    strTrzbaSDPH = FormatCurrency(strTrzbaSDPH)
                    strTrzbaBezDPH = FormatCurrency(strTrzbaBezDPH)
                    strVyseDPH = FormatCurrency(strVyseDPH)

                    ' Zapsání dat do tabulky TrzbyPrehled
                    rsTrzPreh.AddNew()

                    rsTrzPreh.Fields("ID_Obj").Value = rsObj.Fields("ID").Value

                    strFilterZak = "ID=" & rsObj.Fields("ID_Zakaznik").Value
                    rsZak.Filter = strFilterZak
                    rsTrzPreh.Fields("ID_Zak").Value = rsObj.Fields("ID_Zakaznik").Value
                    rsTrzPreh.Fields("Zakaznik").Value = rsZak.Fields("Prijmeni").Value & " " & rsZak.Fields("Jmeno").Value

                    rsTrzPreh.Fields("DatumOd").Value = rsObj.Fields("DatumOd").Value
                    rsTrzPreh.Fields("DatumDo").Value = rsObj.Fields("DatumDo").Value
                    rsTrzPreh.Fields("PocetNoci").Value = rsObj.Fields("PocetNoci").Value
                    rsTrzPreh.Fields("PocetUbytovanych").Value = rsObj.Fields("Dospeli").Value + rsObj.Fields("Deti_6_15").Value + rsObj.Fields("Deti_2_6").Value + rsObj.Fields("Deti_0_2").Value

                    rsTrzPreh.Fields("SazbaDPH%").Value = strSazbaDPH

                    rsTrzPreh.Fields("PlatbaSDPH").Value = strTrzbaSDPH
                    rsTrzPreh.Fields("PlatbaBezDPH").Value = strTrzbaBezDPH
                    rsTrzPreh.Fields("DPH").Value = strVyseDPH

                    rsTrzPreh.Update()
                End If

                rsObj.MoveNext()
            Loop

            rsPla.Close()
            rsObj.Close()
            rsZak.Close()
            rsBud.Close()
            'rsDPH.Close()
            rsTrzPreh.Close()
            'rsCeniky.Close()
            cn.Close()


        Catch ex As Exception

            Dim strMsg As String
            strMsg = "Chyba při výpočtu přehledu tržeb." & vbCrLf & "Číslo objednávky= " & strID_Objednavka & vbCrLf & ex.Message
            MsgBox(strMsg, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub


End Module
