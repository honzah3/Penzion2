Module ModuleKontrolaObsazeniPokoju

    ' Kontrola kolizí v obsazení pokojů a stanovení úklidu
    Public Sub subKontrolaObsazeniPokoju()

        Try

            Dim cn As New ADODB.Connection
            Dim rsObs As New ADODB.Recordset
            Dim rsObj As New ADODB.Recordset
            Dim rsPok As New ADODB.Recordset
            Dim rsKontrolaPokoju As New ADODB.Recordset
            Dim rsKontrolaQry As New ADODB.Recordset

            Dim strFilter As String

            cn.Open(con)
            rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsObj.Open("qryObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsPok.Open("regPokoje", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsKontrolaPokoju.Open("tblKontrolaPokoju", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)

            ' Značí zda jsou ve zvoleném termínu nějaké vybrané objednávky
            strVybraneObjednavky = True

            'Výmaz tabulky tblKontrolaPokoju
            Do While rsKontrolaPokoju.RecordCount > 0
                rsKontrolaPokoju.Delete()
                rsKontrolaPokoju.MoveNext()
            Loop

            ' Provedení kontroly dat v ModuleKontrola.vb
            Call subKontrolaObsazenosti()

            Select Case strKontrolaObsazenostiPokojuVysledek
                Case 2
                    MsgBox("Kontrolu nelze úspěšně dokončit." & vbCrLf & "Nutno nejprve doplnit čísla pokojů pro všechny objednávky.", MsgBoxStyle.Critical, "Systémová zpráva")
                Case 3
                    MsgBox("Pro vybrané datum není uzavřena žádná objednávka", MsgBoxStyle.Information, "Systémová zpráva")
                    Exit Sub
            End Select

            strFilter = "(" & "DatumOd>=#" & DOd & "# AND " & "DatumOd<=#" & DDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                        & " OR " _
                        & "(" & "DatumDo>=#" & DOd & "# AND " & "DatumDo<=#" & DDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                        & " OR " _
                        & "(" & "DatumOd<=#" & DOd & "# AND " & "DatumDo>=#" & DDo & "# AND  " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                        & " OR " _
                        & "(" & "DatumOd>=#" & DOd & "# AND " & "DatumDo<=#" & DDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")"

            rsObj.Filter = strFilter

            ' Konec když neexistují objednávky
            If rsObj.BOF And rsObj.EOF Then
                MsgBox("Pro vybrané datumy nejsou žádné objednávky.", MsgBoxStyle.Exclamation, "Systémová zpráva")
                strVybraneObjednavky = False
                Exit Sub
            End If


            If Not rsObj.BOF And Not rsObj.EOF Then
                Do While Not rsObj.BOF And Not rsObj.EOF
                    strFilter = "ID_Objednavka=" & rsObj.Fields("ID").Value
                    rsObs.Filter = strFilter

                    Do While Not rsObs.BOF And Not rsObs.EOF
                        strFilter = "ID=" & rsObs.Fields("ID_pokoj").Value
                        rsPok.Filter = strFilter

                        rsKontrolaPokoju.AddNew()
                        rsKontrolaPokoju.Fields("ID_Objednavka").Value = rsObj.Fields("ID").Value
                        rsKontrolaPokoju.Fields("ID_Zakaznik").Value = rsObj.Fields("ID_Zakaznik").Value
                        rsKontrolaPokoju.Fields("ZakaznikJmeno").Value = rsObj.Fields("ZakaznikJmeno").Value
                        rsKontrolaPokoju.Fields("DatumOd").Value = rsObj.Fields("DatumOd").Value
                        rsKontrolaPokoju.Fields("DatumDo").Value = rsObj.Fields("DatumDo").Value
                        rsKontrolaPokoju.Fields("CisloPokoje").Value = rsPok.Fields("CisloPokoje").Value
                        rsKontrolaPokoju.Fields("PocetLuzek").Value = rsPok.Fields("PocetLuzek").Value
                        rsKontrolaPokoju.Fields("PocetPristylek").Value = rsPok.Fields("PocetPristylek").Value
                        rsKontrolaPokoju.Fields("Koupelna").Value = rsPok.Fields("Koupelna").Value
                        rsKontrolaPokoju.Fields("PocetUbytovanych").Value = rsObs.Fields("Dospeli").Value + rsObs.Fields("Deti_6_15").Value + rsObs.Fields("Deti_2_6").Value + rsObs.Fields("PristylkaPocet").Value

                        rsObs.MoveNext()
                    Loop

                    rsObj.MoveNext()
                Loop
                If Not rsKontrolaPokoju.BOF And Not rsKontrolaPokoju.EOF Then
                    rsKontrolaPokoju.MoveFirst()
                End If

            Else

                MsgBox("Ve stanoveném termínu nejsou přijaty žádné objednávky.", vbInformation, "Systémová zpráva")
                rsObs.Close()
                rsObj.Close()
                rsPok.Close()
                rsKontrolaPokoju.Close()
                cn.Close()


                strVybraneObjednavky = False
                Exit Sub

            End If

            'Kontrola zda je třeba rychle uklidit nebo zda je kolize v obsazení pokojů

            Dim strPomCisloPokoje As Integer
            Dim strPomDatumDo As Date
            Dim strPomID_Objednavka As Integer

            rsKontrolaQry.Open("qryKontrolaPokoju", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)

            Do While Not rsKontrolaQry.BOF And Not rsKontrolaQry.EOF

                'strPomCisloPokoje = rsKontrolaQry.Fields("CisloPokoje").Value

                If rsKontrolaQry.Fields("CisloPokoje").Value = strPomCisloPokoje And strPomDatumDo = rsKontrolaQry.Fields("DatumOd").Value And rsKontrolaQry.Fields("ID_Objednavka").Value <> strPomID_Objednavka Then
                    rsKontrolaQry.MovePrevious()
                    rsKontrolaQry.Fields("Uklidit").Value = True
                    rsKontrolaQry.Update()
                    rsKontrolaQry.MoveNext()
                Else
                    rsKontrolaQry.Fields("Uklidit").Value = False
                    rsKontrolaQry.Update()
                End If

                If rsKontrolaQry.Fields("CisloPokoje").Value = strPomCisloPokoje And strPomDatumDo > rsKontrolaQry.Fields("DatumOd").Value And rsKontrolaQry.Fields("ID_Objednavka").Value <> strPomID_Objednavka Then
                    rsKontrolaQry.Fields("Kolize").Value = True
                    rsKontrolaQry.MovePrevious()
                    rsKontrolaQry.Fields("Kolize").Value = True
                    rsKontrolaQry.MoveNext()
                Else
                    rsKontrolaQry.Fields("Kolize").Value = False
                    rsKontrolaQry.Update()
                End If

                strPomCisloPokoje = rsKontrolaQry.Fields("CisloPokoje").Value
                strPomDatumDo = rsKontrolaQry.Fields("DatumDo").Value
                strPomID_Objednavka = rsKontrolaQry.Fields("ID_Objednavka").Value
                rsKontrolaQry.MoveNext()
            Loop

            rsObs.Close()
            rsObj.Close()
            rsPok.Close()
            rsKontrolaQry.Close()
            rsKontrolaPokoju.Close()
            cn.Close()


        Catch ex As System.Exception

            Dim strMessageError As String = ex.Message

            Dim strCaption As String = System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name

            System.Windows.Forms.MessageBox.Show(strMessageError, strCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Sub

End Module
