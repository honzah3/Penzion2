Module ModuleObsazenePokoje
    ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
    ' Výpočet obsazených pokojů podle data objednávky do ListView v frmObsazenost
    ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
    Public Sub subObsazenePokoje()

        Try

            Dim cn As New ADODB.Connection
            Dim rsObs As New ADODB.Recordset
            Dim rsObj As New ADODB.Recordset
            Dim rsPok As New ADODB.Recordset

            Dim strFilter As String
            'Dim strFilter1 As String
            'Dim strFilter2 As String
            Dim strDatumOd As Date
            Dim strDatumDo As Date

            cn.Open(con)
            rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsObj.Open("qryObjednavka", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsPok.Open("regPokoje", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            ' Zjištění datumů aktivní objednávky

            strFilter = "ID=" & strID_Objednavka
            rsObj.Filter = strFilter
            strDatumOd = rsObj.Fields("DatumOd").Value
            strDatumDo = rsObj.Fields("DatumDo").Value

            'strDatumOd = Format(strDatumOd, "M/d/yyyy")
            'strDatumDo = Format(strDatumDo, "M/d/yyyy")

            strFilter = "(" & "DatumOd>=#" & strDatumOd & "# AND " & "DatumOd<=#" & strDatumDo & "# AND " & "ID<>" & strID_Objednavka & " AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                & " OR " _
                & "(" & "DatumDo>=#" & strDatumOd & "# AND " & "DatumDo<=#" & strDatumDo & "# AND " & "ID<>" & strID_Objednavka & " AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                & " OR " _
                & "(" & "DatumOd<=#" & strDatumOd & "# AND " & "DatumDo>=#" & strDatumDo & "# AND " & "ID<>" & strID_Objednavka & " AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                & " OR " _
                & "(" & "DatumOd>=#" & strDatumOd & "# AND " & "DatumDo<=#" & strDatumDo & "# AND " & "ID<>" & strID_Objednavka & " AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")"

            rsObj.Filter = strFilter

            Dim strCisObj As Integer
            Dim strID_Pok As Integer
            Dim strCisloPokoje As String
            Dim strZakaznikObsazeno As String = ""
            Dim strObj As String

            My.Forms.Obsazenost.ListViewObsazenostPokoje.Clear()

            Do While Not rsObj.BOF And Not rsObj.EOF
                strCisObj = rsObj.Fields("ID").Value

                strFilter = "ID_Objednavka=" & strCisObj
                rsObs.Filter = strFilter

                Do While Not rsObs.BOF And Not rsObs.EOF
                    If Not IsDBNull(rsObs.Fields("ID_Pokoj").Value) Then
                        strID_Pok = rsObs.Fields("ID_Pokoj").Value
                        strFilter = "ID=" & strID_Pok
                        rsPok.Filter = strFilter
                        strCisloPokoje = rsPok.Fields("CisloPokoje").Value.ToString
                        strZakaznikObsazeno = rsObj.Fields("ZakaznikJmeno").Value
                        strObj = rsObs.Fields("ID_Objednavka").Value.ToString

                        My.Forms.Obsazenost.ListViewObsazenostPokoje.Items.Add(strCisloPokoje & "    " & strZakaznikObsazeno & " - " & strObj)
                    End If

                    rsObs.MoveNext()
                Loop

                rsObj.MoveNext()
            Loop

            My.Forms.Obsazenost.ListViewObsazenostPokoje.View = View.List
            My.Forms.Obsazenost.ListViewObsazenostPokoje.Sorting = SortOrder.Ascending
            My.Forms.Obsazenost.ListViewObsazenostPokoje.LabelEdit = False
            My.Forms.Obsazenost.ListViewObsazenostPokoje.AllowColumnReorder = False
            My.Forms.Obsazenost.ListViewObsazenostPokoje.GridLines = True

            rsObs.Close()
            rsObj.Close()
            rsPok.Close()
            cn.Close()


        Catch ex As Exception
            MsgBox("Chyba v modulu subObsazenePokoje." & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Systémová zpráva")

            My.Forms.Obsazenost.ListViewObsazenostPokoje.Items.Add("Souběžně obsazené pokoje nemohly")
            My.Forms.Obsazenost.ListViewObsazenostPokoje.Items.Add("být zpracovány!")
        End Try

    End Sub

   

End Module
