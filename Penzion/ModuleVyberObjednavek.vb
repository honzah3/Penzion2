Module ModuleVyberObjednavek
    Private strPocetRadku As Integer = 0
    Public Sub SubVyberObjednavekDleBudovy(ByVal intBudova As Integer)

        Try

            Dim strFilter As String
            Dim boRest1 As Boolean = False
            Dim boUbyt1 As Boolean = True

            Dim strDateOd = DOd
            Dim strDateDo = DDo

            Dim cn As New ADODB.Connection
            Dim rsObj As New ADODB.Recordset
            Dim rsObs As New ADODB.Recordset

            cn.Open(con)
            rsObj.Open("qryObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            ' Filtr Přehledu objednávek jenom nezrušených /všech objednávek
            If boolZruseno = True Then
                strFilter = "(" & "DatumOd>=#" & strDateOd & "# And " & "DatumOd<=#" & strDateDo & "# And " & "Zruseno=False And Ubytovani=True" & ")" _
                        & " Or " _
                        & "(" & "DatumDo>=#" & strDateOd & "# And " & "DatumDo<=#" & strDateDo & "# And " & "Zruseno=False And Ubytovani=True" & ")" _
                        & " Or " _
                        & "(" & "DatumOd<=#" & strDateOd & "# And " & "DatumDo>=#" & strDateDo & "# And  " & "Zruseno=False And Ubytovani=True" & ")" _
                        & " Or " _
                        & "(" & "DatumOd>=#" & strDateOd & "# And " & "DatumDo<=#" & strDateDo & "# And " & "Zruseno=False And Ubytovani=True" & ")"
            Else
                strFilter = "(" & "DatumOd>=#" & strDateOd & "# And " & "DatumOd<=#" & strDateDo & "# And " & "Ubytovani=True" & ")" _
                    & " Or " _
                    & "(" & "DatumDo>=#" & strDateOd & "# And " & "DatumDo<=#" & strDateDo & "# And " & "Ubytovani=True" & ")" _
                    & " Or " _
                    & "(" & "DatumOd<=#" & strDateOd & "# And " & "DatumDo>=#" & strDateDo & "# And  " & "Ubytovani=True" & ")" _
                    & " Or " _
                    & "(" & "DatumOd>=#" & strDateOd & "# And " & "DatumDo<=#" & strDateDo & "# And " & "Ubytovani=True" & ")"
            End If

            rsObj.Filter = strFilter

            'strPocetRadku = rsObj.RecordCount

            'MsgBox("Počet řádků = " & strPocetRadku)
            'Exit Sub

            Do While Not rsObj.BOF And Not rsObj.EOF

                Select Case intBudova
                    Case 1
                        strFilter = "ID_Objednavka=" & rsObj.Fields("ID").Value & " AND " & "Budova=1"
                    Case 2
                        strFilter = "ID_Objednavka=" & rsObj.Fields("ID").Value & " AND " & "Budova=2"
                    Case 3
                        strFilter = "ID_Objednavka=" & rsObj.Fields("ID").Value & " AND " & "Budova=3"
                    Case 12
                        strFilter = "(ID_Objednavka=" & rsObj.Fields("ID").Value & " AND " & "Budova=1)" & " OR " & "(ID_Objednavka=" & rsObj.Fields("ID").Value & " AND " & "Budova=2)"
                    Case 13
                        strFilter = "(ID_Objednavka=" & rsObj.Fields("ID").Value & " AND " & "Budova=1)" & " OR " & "(ID_Objednavka=" & rsObj.Fields("ID").Value & " AND " & "Budova=3)"
                    Case 23
                        strFilter = "(ID_Objednavka=" & rsObj.Fields("ID").Value & " AND " & "Budova=2)" & " OR " & "(ID_Objednavka=" & rsObj.Fields("ID").Value & " AND " & "Budova=3)"
                    Case Else
                        strFilter = "(ID_Objednavka=" & rsObj.Fields("ID").Value & " AND " & "Budova=1)" & " OR " & "(ID_Objednavka=" & rsObj.Fields("ID").Value & " AND " & "Budova=2)" & " OR " & "(ID_Objednavka=" & rsObj.Fields("ID").Value & " AND " & "Budova=3)"
                End Select

                rsObs.Filter = strFilter
                strPocetRadku = rsObs.RecordCount
                If strPocetRadku > 0 Then
                    rsObj.Fields("VyberBudovy").Value = True
                Else
                    rsObj.Fields("VyberBudovy").Value = False
                End If

                rsObj.Update()
                rsObj.MoveNext()
            Loop


            rsObj.Close()
            rsObs.Close()
            cn.Close()


        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, "ModuleVyberObjednavek")

        End Try

    End Sub






End Module
