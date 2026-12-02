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

            ' Inicializace teploměru
            Dim i As Integer
            'My.Forms.FiltrDatumVyberObjednavek.ProgressBar1.Maximum = i
            My.Forms.FiltrDatumVyberObjednavek.ProgressBar1.Value = 0
            My.Forms.FiltrDatumVyberObjednavek.ProgressBar1.Visible = True
            'My.Forms.FiltrDatumVyberObjednavek.LabelProgress.Visible = True

            ' Filtr Přehledu objednávek jenom nezrušených /všech objednávek
            'If boolZruseno = False Then
            '    strFilter = "(" & "DatumOd>=#" & strDateOd & "# And " & "DatumOd<=#" & strDateDo & "# And " & "Zruseno=False And Ubytovani=True" & ")" _
            '            & " Or " _
            '            & "(" & "DatumDo>=#" & strDateOd & "# And " & "DatumDo<=#" & strDateDo & "# And " & "Zruseno=False And Ubytovani=True" & ")" _
            '            & " Or " _
            '            & "(" & "DatumOd<=#" & strDateOd & "# And " & "DatumDo>=#" & strDateDo & "# And  " & "Zruseno=False And Ubytovani=True" & ")" _
            '            & " Or " _
            '            & "(" & "DatumOd>=#" & strDateOd & "# And " & "DatumDo<=#" & strDateDo & "# And " & "Zruseno=False And Ubytovani=True" & ")"
            'Else
            '    strFilter = "(" & "DatumOd>=#" & strDateOd & "# And " & "DatumOd<=#" & strDateDo & "# And " & "Ubytovani=True" & ")" _
            '        & " Or " _
            '        & "(" & "DatumDo>=#" & strDateOd & "# And " & "DatumDo<=#" & strDateDo & "# And " & "Ubytovani=True" & ")" _
            '        & " Or " _
            '        & "(" & "DatumOd<=#" & strDateOd & "# And " & "DatumDo>=#" & strDateDo & "# And  " & "Ubytovani=True" & ")" _
            '        & " Or " _
            '        & "(" & "DatumOd>=#" & strDateOd & "# And " & "DatumDo<=#" & strDateDo & "# And " & "Ubytovani=True" & ")"
            'End If

            strFilter = "(DatumOd<=#" & strDateDo & "# And " & "DatumDo>=#" & strDateOd & "#)"

            If boolZruseno = False Then
                strFilter = strFilter & " AND Zruseno=False"
            Else
                strFilter = strFilter & " AND Zruseno=True"
            End If

            rsObj.Filter = strFilter
            i = rsObj.RecordCount
            My.Forms.FiltrDatumVyberObjednavek.ProgressBar1.Maximum = i

            Do While Not rsObj.BOF And Not rsObj.EOF

                My.Forms.FiltrDatumVyberObjednavek.ProgressBar1.Value = My.Forms.FiltrDatumVyberObjednavek.ProgressBar1.Value + 1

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

            ' Ukončení teploměru
            My.Forms.FiltrDatumVyberObjednavek.ProgressBar1.Visible = False
            'My.Forms.FiltrDatumVyberObjednavek.LabelProgress.Visible = False

        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, "ModuleVyberObjednavek")

        End Try

    End Sub

End Module
