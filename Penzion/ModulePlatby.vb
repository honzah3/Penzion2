Imports System.Math
Module ModulePlatby

    Public Sub subPlatby()

        Try

            ' Kontrola pomocných proměnných

            Dim cn As New ADODB.Connection
            Dim rsPlaSou As New ADODB.Recordset
            Dim rsPoplZaSluzby As New ADODB.Recordset
            'Dim rsCen As New ADODB.Recordset
            Dim strFilter As String

            cn.Open(con)
            rsPlaSou.Open("tblPlatbyZaUbytovaniSouhrn", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsPoplZaSluzby.Open("regCenikSluzby", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            ' Poplatek za ubytování
            strFilter = "NazevSluzby Like 'Poplatek za pobyt*'"
            rsPoplZaSluzby.Filter = strFilter

            If Not rsPoplZaSluzby.BOF And Not rsPoplZaSluzby.EOF Then
                strPoplatekZaOsobu = rsPoplZaSluzby.Fields("Cena").Value
            Else
                strPoplatekZaOsobu = 0
                MsgBox("Nebyla nalezena sazba za Poplatek z pobytu.", MsgBoxStyle.Exclamation, "ModulePlatby_subPlatby")
            End If



            strFilter = "ID_Obj=" & strID_Objednavka
            rsPlaSou.Filter = strFilter

            ' Načtení proměnných
            If rsPlaSou.BOF Or rsPlaSou.EOF Then
                strPlatneCeniky = True
                strJednotnaCena = False
                strCenaZaDum = False
                strZaplaceno = False
                strZbyvaDoplatitOld = 0
            Else
                strPlatneCeniky = rsPlaSou.Fields("PlatneCeniky").Value
                strJednotnaCena = rsPlaSou.Fields("JednotnaCena").Value
                strCenaZaDum = rsPlaSou.Fields("CenaZaDum").Value
                strZaplaceno = rsPlaSou.Fields("Zaplaceno").Value
                strZbyvaDoplatitOld = rsPlaSou.Fields("ZbyvaDoplatit").Value
                strZbyvaDoplatitOld = Round(strZbyvaDoplatitOld, 2, MidpointRounding.AwayFromZero)

                If Not IsDBNull(rsPlaSou.Fields("ID_Cenik").Value) Then
                    strID_Ceniku = rsPlaSou.Fields("ID_Cenik").Value
                Else
                    rsPlaSou.Fields("ID_Cenik").Value = 0
                    rsPlaSou.Update()
                End If
            End If

            ' Ještě jedna kontrola
            If strPlatneCeniky = False And strJednotnaCena = False And strCenaZaDum = False Then
                strPlatneCeniky = True
            End If

            rsPoplZaSluzby.Close()
            rsPlaSou.Close()
            cn.Close()


            ''''''''''''''''''''''''''''''''''''''''''''''''
            ' Kontrola položky strID_Ceniku
            ''''''''''''''''''''''''''''''''''''''''''''''''
            If strID_Ceniku = 0 And (strPlatneCeniky = True Or strJednotnaCena = True) Then

                My.Forms.CenikyVyber.ShowDialog()

            End If

            ''''''''''''''''''''''''''''''''''''''''''''''''
            ' Konec když ZAPLACENO EXIT
            ''''''''''''''''''''''''''''''''''''''''''''''''
            If strZaplaceno = True Then
                Exit Sub
            End If

            ''''''''''''''''''''''''''''''''''''''''''''''''
            ' Když Cena dle ceníku
            ''''''''''''''''''''''''''''''''''''''''''''''''
            If strPlatneCeniky = True Then
                Call subPlatbyDleCenikuAJednotneCeny()
            End If

            ''''''''''''''''''''''''''''''''''''''''''''''''
            ' Když Cena dle Jednotné ceny
            ''''''''''''''''''''''''''''''''''''''''''''''''
            If strJednotnaCena = True Then
                Call subPlatbyDleCenikuAJednotneCeny()
            End If

            ''''''''''''''''''''''''''''''''''''''''''''''''
            ' Když Cena za celý dům
            ''''''''''''''''''''''''''''''''''''''''''''''''
            If strCenaZaDum = True Then
                Call subPlatbyCenaZaDum()
            End If

            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' Součet plateb a zápis do tblPlatbyZaUbytovaniSouhrn
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            Call subPlatbySouhrn()


        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Public Sub subPlatbyCenaZaDum()

        Try

            Dim cn As New ADODB.Connection
            Dim rsPlaSou As New ADODB.Recordset
            Dim rsPla As New ADODB.Recordset
            Dim rsObs As New ADODB.Recordset
            Dim rsPok As New ADODB.Recordset

            Dim strFilter As String
            cn.Open(con)
            rsPlaSou.Open("tblPlatbyZaUbytovaniSouhrn", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsPla.Open("tblPlatbyZaUbytovani", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsPok.Open("regPokoje", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)


            ' Výběr záznamů z tblPlatbyZaUbytovani podle ID Objednávky
            strFilter = "ID_Obj=" & strID_Objednavka
            rsPla.Filter = strFilter

            ' Vymaže vybrané záznamy z tabulky tblPlatbyZaUbytovani (po pokojích)
            Do While Not rsPla.EOF
                rsPla.Delete()
                rsPla.MoveNext()
            Loop

            ' Výběr záznamů z tblObsazenost podle ID Objednávky
            strFilter = "ID_Objednavka=" & strID_Objednavka
            rsObs.Filter = strFilter

            Do While Not rsObs.BOF And Not rsObs.EOF

                ' Vyhledání čísla pokoje
                strFilter = "ID=" & rsObs.Fields("ID_Pokoj").Value
                rsPok.Filter = strFilter
                Dim strCisloPokoje As Integer = rsPok.Fields("CisloPokoje").Value

                ' Vyhledání počtu ubytovaných 
                Dim strPocetDospeli As Integer = rsObs.Fields("Dospeli").Value
                Dim strPocetDeti_6_15 As Integer = rsObs.Fields("Deti_6_15").Value
                Dim strPocetDeti_2_6 As Integer = rsObs.Fields("Deti_2_6").Value
                Dim strPocetDeti_0_2 As Integer = rsObs.Fields("Deti_0_2").Value
                'Dim strPocetPes As Integer = rsObs.Fields("Pes").Value
                'Dim strPocetPristylka As Integer = rsObs.Fields("PristylkaPocet").Value
                'Dim strPocetPristylkaPracovni As Integer = strPocetPristylka
                Dim strPocetNoci As Integer = rsObs.Fields("PocetNoci").Value

                ' Zapsání nového záznamu do tblPlatbyZaUbytovani
                rsPla.AddNew()
                rsPla.Fields("Pokoj").Value = strCisloPokoje
                rsPla.Fields("ID_Obj").Value = strID_Objednavka
                rsPla.Fields("ID_Zak").Value = strID_Zakaznik
                rsPla.Fields("ID_Obs").Value = rsObs.Fields("ID").Value
                rsPla.Fields("ID_Bud").Value = rsPok.Fields("ID_Budova").Value
                rsPla.Fields("PocetNoci").Value = strPocetNoci

                rsPla.Fields("Dospeli").Value = strPocetDospeli
                rsPla.Fields("Deti_6_15").Value = strPocetDeti_6_15
                rsPla.Fields("Deti_2_6").Value = strPocetDeti_2_6
                rsPla.Fields("Deti_0_2").Value = strPocetDeti_0_2
                rsPla.Fields("Poplatek").Value = strPocetDospeli * strPocetNoci * strPoplatekZaOsobu

                rsPla.Update()

                rsObs.MoveNext()
            Loop

            rsPok.Close()
            rsPla.Close()
            rsPlaSou.Close()
            rsObs.Close()
            cn.Close()


        Catch ex As System.Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub subPlatbyDleCenikuAJednotneCeny()

        ' -----------------------------------------------
        ' Výpočet plateb dle ceníků nebo dle jednotné ceny
        ' -----------------------------------------------

        Try

            Dim cn As New ADODB.Connection
            Dim rsPlaSou As New ADODB.Recordset
            Dim rsPla As New ADODB.Recordset
            Dim rsObs As New ADODB.Recordset
            Dim rsObj As New ADODB.Recordset
            Dim rsPok As New ADODB.Recordset
            Dim rsCen As New ADODB.Recordset
            'Dim rsDPH As New ADODB.Recordset
            Dim rsJedCen As New ADODB.Recordset

            Dim strFilter As String

            cn.Open(con)
            rsPla.Open("tblPlatbyZaUbytovani", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsPok.Open("regPokoje", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsCen.Open("regCenikyUbytovani", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            'rsDPH.Open("regDPH", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsJedCen.Open("regCenikyJednotnaCena", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            ''''''''''''''''''''''''''''''''''''''''''''
            ' Vymazání PlatbyZaUbytovani
            ''''''''''''''''''''''''''''''''''''''''''''

            ' Výběr záznamů z tblPlatbyZaUbytovani
            strFilter = "ID_Obj=" & strID_Objednavka
            rsPla.Filter = strFilter

            ' Vymazání záznamů z tblPlatbyZaUbytovani
            If Not rsPla.BOF And Not rsPla.EOF Then
                Do While Not rsPla.EOF
                    rsPla.Delete()
                    rsPla.MoveNext()
                Loop
            End If


            ''''''''''''''''''''''''''''''''''''''''''''
            ' Výpočet pro každý záznam v tblObsazenost
            ''''''''''''''''''''''''''''''''''''''''''''

            ' Výběr záznamů z tblObsazenost podle ID Objednávky
            strFilter = "ID_Objednavka=" & strID_Objednavka
            rsObs.Filter = strFilter

            'MsgBox(rsObs.RecordCount)

            Do While Not rsObs.EOF

                ''''''''''''''''''''''''''
                ' Vyhledání Typu pokoje
                ''''''''''''''''''''''''''
                strFilter = "ID=" & rsObs.Fields("ID_Pokoj").Value
                rsPok.Filter = strFilter
                Dim strTypPokoje As Integer = rsPok.Fields("ID_TypPokoje").Value

                ''''''''''''''''''
                ' Číslo pokoje
                ''''''''''''''''''
                Dim strCisloPokoje As Integer = rsPok.Fields("CisloPokoje").Value

                ''''''''''''''''''''''''''''''''''''''''''
                ' Vyhledání zda je pokoj s koupelnou
                ''''''''''''''''''''''''''''''''''''''''''
                Dim strKoupelna As Boolean = rsPok.Fields("Koupelna").Value

                ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                ' Vyhledání cen ubytování z Ceníku
                ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                strFilter = "ID=" & strID_Ceniku
                rsCen.Filter = strFilter


                ''''''''''''''''''''''''''''''''''''
                ' NASTAVENÍ CENY
                ''''''''''''''''''''''''''''''''''''
                Dim strCenaDospeli As Double = 0
                Dim strCenaDeti_6_15 As Double = 0
                Dim strCenaDeti_2_6 As Double = 0
                Dim strCenaDeti_0_2 As Double = 0

                'Dim strCenaDospeli_bezK As Double = 0
                'Dim strCenaDeti_6_15_bezK As Double = 0
                'Dim strCenaDeti_2_6_bezK As Double = 0
                'Dim strCenaDeti_0_2_bezK As Double = 0

                'Dim strCenaDospeli_sK As Double = 0
                'Dim strCenaDeti_6_15_sK As Double = 0
                'Dim strCenaDeti_2_6_sK As Double = 0
                'Dim strCenaDeti_0_2_sK As Double = 0

                Dim strCenaPes As Double = 0
                Dim strCenaPristylka As Double = 0

                ''''''''''''''''''''''''''''''''''
                ' Cena  podle platných ceníků
                ''''''''''''''''''''''''''''''''''
                If strPlatneCeniky = True Then
                    If strKoupelna = True Then
                        strCenaDospeli = rsCen.Fields("Dospeli_sK").Value
                        strCenaDeti_6_15 = rsCen.Fields("Dite_6_15_sK").Value
                        strCenaDeti_2_6 = rsCen.Fields("Dite_2_6_sK").Value
                        strCenaDeti_0_2 = rsCen.Fields("Dite_0_2_sK").Value
                        strCenaPes = rsCen.Fields("Pes").Value
                        strCenaPristylka = rsCen.Fields("Pristylka").Value

                    Else
                        strCenaDospeli = rsCen.Fields("Dospeli_bezK").Value
                        strCenaDeti_6_15 = rsCen.Fields("Dite_6_15_bezK").Value
                        strCenaDeti_2_6 = rsCen.Fields("Dite_2_6_bezK").Value
                        strCenaDeti_0_2 = rsCen.Fields("Dite_0_2_bezK").Value
                        strCenaPes = rsCen.Fields("Pes").Value
                        strCenaPristylka = rsCen.Fields("Pristylka").Value

                    End If
                End If

                ''''''''''''''''''''''''''''''''''
                ' Cena  podle jednotné ceny
                ''''''''''''''''''''''''''''''''''
                If strJednotnaCena = True Then

                    strFilter = "ID_Obj=" & strID_Objednavka
                    rsJedCen.Filter = strFilter

                    If Not rsJedCen.BOF And Not rsJedCen.EOF Then

                        If strKoupelna = True Then

                            If rsJedCen.Fields("Dospeli_sK").Value > 0 Then
                                strCenaDospeli = rsJedCen.Fields("Dospeli_sK").Value
                            End If

                            If rsJedCen.Fields("Dite_6_15_sK").Value > 0 Then
                                strCenaDeti_6_15 = rsJedCen.Fields("Dite_6_15_sK").Value
                            End If

                            If rsJedCen.Fields("Dite_2_6_sK").Value > 0 Then
                                strCenaDeti_2_6 = rsJedCen.Fields("Dite_2_6_sK").Value
                            End If

                            If rsJedCen.Fields("Dite_0_2_sK").Value > 0 Then
                                strCenaDeti_0_2 = rsJedCen.Fields("Dite_0_2_sK").Value
                            End If
                        Else

                            If rsJedCen.Fields("Dospeli_bezK").Value > 0 Then
                                strCenaDospeli = rsJedCen.Fields("Dospeli_bezK").Value
                            End If

                            If rsJedCen.Fields("Dite_6_15_bezK").Value > 0 Then
                                strCenaDeti_6_15 = rsJedCen.Fields("Dite_6_15_bezK").Value
                            End If

                            If rsJedCen.Fields("Dite_2_6_bezK").Value > 0 Then
                                strCenaDeti_2_6 = rsJedCen.Fields("Dite_2_6_bezK").Value
                            End If

                            If rsJedCen.Fields("Dite_0_2_bezK").Value > 0 Then
                                strCenaDeti_0_2 = rsJedCen.Fields("Dite_0_2_bezK").Value
                            End If

                        End If

                        If rsJedCen.Fields("Pes").Value > 0 Then
                            strCenaPes = rsJedCen.Fields("Pes").Value
                        End If

                        If rsJedCen.Fields("Pristylka").Value > 0 Then
                            strCenaPristylka = rsJedCen.Fields("Pristylka").Value
                        End If

                    End If
                End If


                ''''''''''''''''
                ' Počet nocí
                ''''''''''''''''
                Dim strPocetNoci As Integer = rsObs.Fields("PocetNoci").Value



                ''''''''''''''''''''''''''''''''''
                ' VÝPOČET PLATBY
                ''''''''''''''''''''''''''''''''''

                Dim strPlatbaDospeli As Double
                Dim strPlatbaDeti_6_15 As Double
                Dim strPlatbaDeti_2_6 As Double
                Dim strPlatbaDeti_0_2 As Double
                Dim strPlatbaPes As Double
                Dim strPlatbaPristylka As Double

                ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                ' Kontrola zda není prázdná hodnota Null v položce tblObsazenost
                ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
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

                If IsDBNull(rsObs.Fields("Pes").Value) Then
                    rsObs.Fields("Pes").Value = 0
                    rsObs.Update()
                End If

                If IsDBNull(rsObs.Fields("Pristylka").Value) Then
                    rsObs.Fields("Pristylka").Value = 0
                    rsObs.Update()
                End If

                ''''''''''''''''''''''
                ' Počet ubytovaných 
                ''''''''''''''''''''''
                Dim strPocetDospeli As Integer = rsObs.Fields("Dospeli").Value
                Dim strPocetDeti_6_15 As Integer = rsObs.Fields("Deti_6_15").Value
                Dim strPocetDeti_2_6 As Integer = rsObs.Fields("Deti_2_6").Value
                Dim strPocetDeti_0_2 As Integer = rsObs.Fields("Deti_0_2").Value
                Dim strPocetPes As Integer = rsObs.Fields("Pes").Value
                Dim strPocetPristylka As Integer = rsObs.Fields("PristylkaPocet").Value
                Dim strPocetPristylkaPracovni As Integer = strPocetPristylka

                '''''''''''''''''''''''''
                '' Umístění na přistýlku
                '''''''''''''''''''''''''
                'If strPocetPristylkaPracovni > 0 Then
                '    If strPocetDeti_2_6 >= strPocetPristylkaPracovni Then
                '        strPocetDeti_2_6 = strPocetDeti_2_6 - strPocetPristylkaPracovni
                '        strPocetPristylkaPracovni = 0
                '    Else
                '        strPocetPristylkaPracovni = strPocetPristylkaPracovni - strPocetDeti_2_6
                '        strPocetDeti_2_6 = 0
                '    End If
                'End If

                'If strPocetPristylkaPracovni > 0 Then
                '    If strPocetDeti_6_15 >= strPocetPristylkaPracovni Then
                '        strPocetDeti_6_15 = strPocetDeti_6_15 - strPocetPristylkaPracovni
                '        strPocetPristylkaPracovni = 0
                '    Else
                '        strPocetPristylkaPracovni = strPocetPristylkaPracovni - strPocetDeti_6_15
                '        strPocetDeti_6_15 = 0
                '    End If
                'End If

                'If strPocetPristylkaPracovni > 0 Then
                '    If strPocetDospeli >= strPocetPristylkaPracovni Then
                '        strPocetDospeli = strPocetDospeli - strPocetPristylkaPracovni
                '        strPocetPristylkaPracovni = 0
                '    Else
                '        strPocetPristylkaPracovni = strPocetPristylkaPracovni - strPocetDospeli
                '        strPocetDospeli = 0
                '    End If
                'End If

                ''''''''''''''''''''''''''''
                ' Výpočet plateb
                ''''''''''''''''''''''''''''
                strPlatbaDospeli = strCenaDospeli * rsObs.Fields("PocetNoci").Value * strPocetDospeli
                strPlatbaDeti_6_15 = strCenaDeti_6_15 * rsObs.Fields("PocetNoci").Value * strPocetDeti_6_15
                strPlatbaDeti_2_6 = strCenaDeti_2_6 * rsObs.Fields("PocetNoci").Value * strPocetDeti_2_6
                strPlatbaDeti_0_2 = strCenaDeti_0_2 * rsObs.Fields("PocetNoci").Value * strPocetDeti_0_2
                strPlatbaPes = strCenaPes * rsObs.Fields("PocetNoci").Value * strPocetPes
                strPlatbaPristylka = strCenaPristylka * rsObs.Fields("PocetNoci").Value * strPocetPristylka

                ''Započítání slevy pro jednotlivé pokoje (strSleva je Sleva v %)
                'Dim strSleva As Integer = 0
                'If IsDBNull(My.Forms.Platby.SlevaKčTextBox.Text) Or My.Forms.Platby.SlevaKčTextBox.Text = "" Then

                'Else
                '    strSleva = My.Forms.Platby.Sleva_TextBox.Text
                'End If

                'If strSleva > 0 Then
                '    If strPlatbaDospeli > 0 Then strPlatbaDospeli = strPlatbaDospeli - strPlatbaDospeli * strSleva / 100
                '    If strPlatbaDeti_6_15 Then strPlatbaDeti_6_15 = strPlatbaDeti_6_15 - strPlatbaDeti_6_15 * strSleva / 100
                '    If strPlatbaDeti_2_6 > 0 Then strPlatbaDeti_2_6 = strPlatbaDeti_2_6 - strPlatbaDeti_2_6 * strSleva / 100
                '    If strPlatbaDeti_0_2 > 0 Then strPlatbaDeti_0_2 = strPlatbaDeti_0_2 - strPlatbaDeti_0_2 * strSleva / 100
                '    If strPlatbaPes > 0 Then strPlatbaPes = strPlatbaPes - strPlatbaPes * strSleva / 100
                '    If strPlatbaPristylka > 0 Then strPlatbaPristylka = strPlatbaPristylka - strPlatbaPristylka * strSleva / 100
                'End If

                ''''''''''''''''''''''''''''''''''''''''''''''
                ' Zapsání plateb do tblPlatbyZaUbytovani
                ''''''''''''''''''''''''''''''''''''''''''''''
                ' Zapsání vstupních údajů (objednávka, budova, pokoj, počet nocí)
                rsPla.AddNew()
                rsPla.Fields("Pokoj").Value = strCisloPokoje
                rsPla.Fields("ID_Obj").Value = strID_Objednavka
                rsPla.Fields("ID_Zak").Value = strID_Zakaznik
                rsPla.Fields("ID_Obs").Value = rsObs.Fields("ID").Value
                rsPla.Fields("ID_Bud").Value = rsPok.Fields("ID_Budova").Value
                rsPla.Fields("PocetNoci").Value = strPocetNoci

                ' Zapsání počtu ubytovaných
                rsPla.Fields("Dospeli").Value = strPocetDospeli
                rsPla.Fields("Deti_6_15").Value = strPocetDeti_6_15
                rsPla.Fields("Deti_2_6").Value = strPocetDeti_2_6
                rsPla.Fields("Deti_0_2").Value = strPocetDeti_0_2

                ' Zapsání cen podle ceníku nebo podle jednotných cen
                rsPla.Fields("Cena_Dospeli").Value = strCenaDospeli
                rsPla.Fields("Cena_Deti_6_15").Value = strCenaDeti_6_15
                rsPla.Fields("Cena_Deti_2_6").Value = strCenaDeti_2_6
                rsPla.Fields("Cena_Deti_0_2").Value = strCenaDeti_0_2
                rsPla.Fields("Cena_Pes").Value = strCenaPes
                rsPla.Fields("Cena_Pristylka").Value = strCenaPristylka

                ' Zapsání plateb
                rsPla.Fields("Platba_Dospeli").Value = strPlatbaDospeli
                rsPla.Fields("Platba_Deti_6_15").Value = strPlatbaDeti_6_15
                rsPla.Fields("Platba_Deti_2_6").Value = strPlatbaDeti_2_6
                rsPla.Fields("Platba_Deti_0_2").Value = strPlatbaDeti_0_2
                rsPla.Fields("Platba_Pes").Value = strPlatbaPes
                rsPla.Fields("Platba_Pristylka").Value = strPlatbaPristylka
                rsPla.Fields("Poplatek").Value = strPocetDospeli * strPocetNoci * strPoplatekZaOsobu

                rsPla.Update()

                rsObs.MoveNext()
            Loop

            ''''''''''''''''''''''''''''''''''''''''''
            ' Výpočet položky strPlatbaCelkem
            ''''''''''''''''''''''''''''''''''''''''''
            strFilter = "ID_Obj=" & strID_Objednavka
            rsPlaSou.Filter = strFilter
            rsPla.Filter = strFilter

            'If rsPla.RecordCount = 0 Then
            '    Exit Sub
            'End If

            strPlatbaCelkem = 0

            Do While Not rsPla.EOF

                strPlatbaCelkem = strPlatbaCelkem _
                    + rsPla.Fields("Platba_Dospeli").Value _
                    + rsPla.Fields("Platba_Deti_6_15").Value _
                    + rsPla.Fields("Platba_Deti_2_6").Value _
                    + rsPla.Fields("Platba_Deti_0_2").Value _
                    + rsPla.Fields("Platba_Pes").Value _
                    + rsPla.Fields("Platba_Pristylka").Value

                rsPla.MoveNext()
            Loop

            rsPla.Close()
            rsObs.Close()
            rsObj.Close()
            rsPok.Close()
            rsCen.Close()
            rsJedCen.Close()
            'rsDPH.Close()
            cn.Close()


        Catch ex As System.Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub subPlatbySouhrn()
        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        ' Výpočet souhrnu plateb
        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        Try
            Dim cn As New ADODB.Connection
            Dim rsPlaSou As New ADODB.Recordset
            Dim rsPla As New ADODB.Recordset
            Dim rsObs As New ADODB.Recordset
            Dim rsObj As New ADODB.Recordset
            Dim rsZak As New ADODB.Recordset
            'Dim rsDPH As New ADODB.Recordset
            Dim rsCenik As New ADODB.Recordset
            Dim rsCenikZaDum As New ADODB.Recordset
            Dim rsJedCen As New ADODB.Recordset

            Dim strFilter As String

            cn.Open(con)
            rsPlaSou.Open("tblPlatbyZaUbytovaniSouhrn", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsPla.Open("tblPlatbyZaUbytovani", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsCenik.Open("regCenikyUbytovani", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsCenikZaDum.Open("regCenikUbytovaniCelaBudova", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsJedCen.Open("regCenikyJednotnaCena", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            ''''''''''''''''''''''''''''''''''''''
            ' Zapsání souhrnných údajů
            ''''''''''''''''''''''''''''''''''''''

            strFilter = "ID_Obj=" & strID_Objednavka
            rsPlaSou.Filter = strFilter

            ' Když není pro ID objednávky záznam, vytvoří se nový záznam
            If rsPlaSou.EOF Then
                rsPlaSou.AddNew()

                ' Zapsání ID Ceníku do nového záznamu
                rsPlaSou.Fields("ID_Cenik").Value = strID_Ceniku
            Else
                ' Když Cena za dům
                If strCenaZaDum = True Then
                    If IsDBNull(rsPlaSou.Fields("Platba_celkem").Value) Then
                        strPlatbaCelkem = 0
                    Else
                        strPlatbaCelkem = rsPlaSou.Fields("Platba_celkem").Value
                    End If
                End If

                ' Když cena podle ceníku nebo jednotná cena
                If strPlatneCeniky = True Or strJednotnaCena = True Then
                    rsPlaSou.Fields("ID_Cenik").Value = strID_Ceniku
                End If
            End If

            rsPlaSou.Fields("ID_Obj").Value = strID_Objednavka
            rsPlaSou.Fields("ID_Zak").Value = strID_Zakaznik

            strPlatbaCelkem = Round(strPlatbaCelkem, 2, MidpointRounding.AwayFromZero)
            rsPlaSou.Fields("Platba_Celkem").Value = strPlatbaCelkem

            ' Sazba DPH
            Dim strDPH As Integer
            If strPlatneCeniky = True Then
                strFilter = "ID=" & rsPlaSou.Fields("ID_Cenik").Value
                rsCenik.Filter = strFilter
                strDPH = rsCenik.Fields("DPH").Value
                rsPlaSou.Fields("SazbaDPH%").Value = strDPH
            End If

            If strJednotnaCena = True Then
                strFilter = "ID_Obj=" & strID_Objednavka
                rsJedCen.Filter = strFilter
                strDPH = rsJedCen.Fields("DPH").Value
                rsPlaSou.Fields("SazbaDPH%").Value = strDPH
            End If

            If strCenaZaDum = True Then
                strDPH = rsCenikZaDum.Fields("DPH").Value
                rsPlaSou.Fields("SazbaDPH%").Value = strDPH
            End If

            ' Ceny s DPH a bez DPH
            Dim strKoeficient As Double = strDPH / (100 + strDPH)
            strKoeficient = FormatNumber(strKoeficient, 4)

            Dim strVyseDPH As Double = strPlatbaCelkem * strKoeficient
            Dim strCenaSDPH As Double = strPlatbaCelkem
            Dim strCenaBezDPH As Double = strCenaSDPH - strVyseDPH

            strCenaBezDPH = Round(strCenaBezDPH, 2, MidpointRounding.AwayFromZero)
            strVyseDPH = Round(strVyseDPH, 2, MidpointRounding.AwayFromZero)
            strCenaSDPH = Round(strCenaSDPH, 2, MidpointRounding.AwayFromZero)

            'rsPlaSou.Fields("CenaCelkemBezDPH").Value = CStr(strCenaBezDPH)
            'rsPlaSou.Fields("DPH").Value = CStr(strVyseDPH)
            'rsPlaSou.Fields("CenaCelkemSDPH").Value = CStr(strCenaSDPH)

            rsPlaSou.Fields("CenaCelkemBezDPH").Value = strCenaBezDPH
            rsPlaSou.Fields("DPH").Value = strVyseDPH
            rsPlaSou.Fields("CenaCelkemSDPH").Value = strCenaSDPH

            ''''''''''''''''''''''
            ' SLEVA Kč
            ''''''''''''''''''''''
            '' Sleva v % 
            'Dim strSlevaProcentoInt As Integer
            'If IsDBNull(rsPlaSou.Fields("Sleva%").Value) Then
            '    strSlevaProcentoInt = 0
            'Else
            '    strSlevaProcentoInt = rsPlaSou.Fields("Sleva%").Value
            'End If

            '' Sleva v Kč původní
            'Dim strSlevaKčIntOld As Integer
            'If IsDBNull(rsPlaSou.Fields("SlevaKč").Value) Then
            '    strSlevaKčIntOld = 0
            'Else
            '    strSlevaKčIntOld = rsPlaSou.Fields("SlevaKč").Value
            'End If

            '' Sleva v Kč nová vypočtená z nové položky strPlatbaCelkem
            'Dim strSlevaKčIntNew As Integer = strSlevaProcentoInt * strPlatbaCelkem / 100

            '' Porovnání Slevy v Kč


            'If strSlevaKčIntOld <> strSlevaKčIntNew Then
            '    strSlevaKč = strSlevaKčIntNew
            '    rsPlaSou.Fields("SlevaKč").Value = strSlevaKčIntNew
            'Else
            '    strSlevaKč = strSlevaKčIntOld
            'End If

            ''If strSlevaText = "" Then
            ''    strSlevaKč = 0
            ''Else
            ''    strSlevaKč = CInt(strSlevaText)
            ''End If

            Dim strSlevaKč As Double = 0

            If IsDBNull(rsPlaSou.Fields("SlevaKč").Value) Then
                strSlevaKč = 0
            Else
                strSlevaKč = rsPlaSou.Fields("SlevaKč").Value
            End If

            ' Výpočet platby po slevě
            Dim strPlatbaCelkemPoSleve As Double = strPlatbaCelkem - strSlevaKč
            strPlatbaCelkemPoSleve = Round(strPlatbaCelkemPoSleve, 2, MidpointRounding.AwayFromZero)

            ' Cena s DPH po slevě
            Dim strCenaSDPHPoSleve As Double = strPlatbaCelkemPoSleve
            strCenaSDPHPoSleve = Round(strCenaSDPHPoSleve, 2, MidpointRounding.AwayFromZero)

            Dim strVyseDPHPoSleve As Double = strPlatbaCelkemPoSleve * strKoeficient
            strVyseDPHPoSleve = Round(strVyseDPHPoSleve, 2, MidpointRounding.AwayFromZero)

            Dim strCenaBezDPHPoSleve As Double = strCenaSDPHPoSleve - strVyseDPHPoSleve
            strCenaBezDPHPoSleve = Round(strCenaBezDPHPoSleve, 2, MidpointRounding.AwayFromZero)



            ''''''''''''''''''''''''''
            ' ZÁPIS DO rsPlaSou
            ''''''''''''''''''''''''''

            rsPlaSou.Fields("CelkemBezDPHPoSleve").Value = strCenaBezDPHPoSleve
            rsPlaSou.Fields("DPHPoSleve").Value = strVyseDPHPoSleve
            rsPlaSou.Fields("CelkemSDPHPoSleve").Value = strCenaSDPHPoSleve

            ' Načtení zálohy z Objednávek
            strFilter = "ID=" & strID_Objednavka
            rsObj.Filter = strFilter

            ' Záloha zaplacena
            Dim strZalohaZaplacena As Double
            If IsDBNull(rsObj.Fields("ZalohaZaplacena").Value) Then
                strZalohaZaplacena = 0
            Else
                strZalohaZaplacena = rsObj.Fields("ZalohaZaplacena").Value
            End If
            strZalohaZaplacena = Round(strZalohaZaplacena, 2, MidpointRounding.AwayFromZero)

            ' Zbývá doplatit
            strZbyvaDoplatit = strCenaSDPHPoSleve - strZalohaZaplacena
            strZbyvaDoplatit = Round(strZbyvaDoplatit, 2, MidpointRounding.AwayFromZero)

            ' Zápis do rsPlaSou
            rsPlaSou.Fields("ZalohaZaplacena").Value = strZalohaZaplacena
            rsPlaSou.Fields("ZbyvaDoplatit").Value = strZbyvaDoplatit

            ' Zapsání zatržítek
            rsPlaSou.Fields("PlatneCeniky").Value = strPlatneCeniky
            rsPlaSou.Fields("JednotnaCena").Value = strJednotnaCena
            rsPlaSou.Fields("CenaZaDum").Value = strCenaZaDum

            If strCenaZaDum = False Then
                rsPlaSou.Fields("ID_Bud").Value = 0
            End If

            rsPlaSou.Update()


            ' Kontrola IsDbNull v položce SlevaKč
            Do While Not rsPlaSou.BOF And Not rsPlaSou.EOF
                If IsDBNull(rsPlaSou.Fields("SlevaKč").Value) Then
                    rsPlaSou.Fields("SlevaKč").Value = 0
                    rsPlaSou.Update()
                End If
                rsPlaSou.MoveNext()
            Loop

            strFilter = "ID=" & strID_Zakaznik
            rsZak.Filter = strFilter
            Dim JmenoZakaznika As String = rsZak.Fields("Prijmeni").Value & " " & rsZak.Fields("Jmeno").Value

            ' Zpráva o změně platby
            If strZbyvaDoplatitOld <> strZbyvaDoplatit Then
                Dim strCapture As String = "Změna účtované platby u objednávky " & JmenoZakaznika & ":" & vbCrLf & "- původní cena " & strZbyvaDoplatitOld & vbCrLf & "- nová cena " & strZbyvaDoplatit
                Call subLog("PLATBY ZMĚNA (" & strJmenoLog & "): Změna účtované platby u objednávky - původní cena " & strZbyvaDoplatitOld & " - nová cena " & strZbyvaDoplatit, strID_Objednavka, strID_Zakaznik)
                Call subCopyToDiskGoogle()
                MsgBox(strCapture, MsgBoxStyle.Information, "Změna platby (objednávka " & strID_Objednavka & ")")
            End If

            rsJedCen.Close()
            rsPlaSou.Close()
            rsPla.Close()
            rsObs.Close()
            rsObj.Close()
            rsZak.Close()
            rsCenik.Close()
            rsCenikZaDum.Close()
            cn.Close()


        Catch ex As System.Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Private Sub SavePlatbyInModule()

        Try
            ' Uložení proměnných které určují metodu výpočtu ceny
            'My.Forms.Platby.TblPlatbyZaUbytovaniSouhrnBindingSource.Current("PlatneCeniky") = strPlatneCeniky
            'My.Forms.Platby.TblPlatbyZaUbytovaniSouhrnBindingSource.Current("JednotnaCena") = strJednotnaCena
            'My.Forms.Platby.TblPlatbyZaUbytovaniSouhrnBindingSource.Current("CenaZaDum") = strCenaZaDum
            'My.Forms.Platby.TblPlatbyZaUbytovaniSouhrnBindingSource.Current("Zaplaceno") = strZaplaceno

            My.Forms.Platby.Validate()
            My.Forms.Platby.TblPlatbyZaUbytovaniSouhrnBindingSource.EndEdit()
            My.Forms.Platby.TableAdapterManager.UpdateAll(My.Forms.Platby.DataPenzionDataSet)

        Catch ex As System.Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub



End Module
