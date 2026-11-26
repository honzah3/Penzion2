Module ModuleObjednavkaZdroje

    Public Sub SubObjednavkaZdrojePocet()
        Try
            Dim cn As New ADODB.Connection
            Dim rsObj As New ADODB.Recordset
            Dim rsZdroj As New ADODB.Recordset
            Dim rsPocet As New ADODB.Recordset
            Dim strFilter As String = ""
            Dim strFilterDatum As String = ""

            Dim strIDZdroje As Integer = 0
            Dim strNazevZdroje As String = ""
            Dim strPocetRealizovanych As Integer = 0
            Dim strPocetVsech As Integer = 0

            cn.Open(con)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsZdroj.Open("regKomunikace", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsPocet.Open("tblObjednavkyZdrojePocet", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            Do While Not rsPocet.BOF And Not rsPocet.EOF
                rsPocet.Delete()
                rsPocet.MoveNext()
            Loop

            strFilterDatum = "DatumOd>=#" & DOd & "# AND " & "DatumOd<=#" & DDo & "#"

            Do While Not rsZdroj.BOF And Not rsZdroj.EOF

                If rsZdroj.Fields("ID").Value > 1 And rsZdroj.Fields("ID").Value <> 21 Then

                    strFilter = strFilterDatum & " AND " & "ID_ObjForma=" & rsZdroj.Fields("ID").Value & " And " & "Ubytovani = True" & " And " & "Zruseno = False"
                    rsObj.Filter = strFilter
                    strPocetRealizovanych = rsObj.RecordCount

                    strFilter = strFilterDatum & " AND " & "ID_ObjForma=" & rsZdroj.Fields("ID").Value & " And " & "Ubytovani = True"
                    rsObj.Filter = strFilter
                    strPocetVsech = rsObj.RecordCount

                    rsPocet.AddNew()
                    rsPocet.Fields("IDZdroje").Value = rsZdroj.Fields("ID").Value
                    rsPocet.Fields("NazevZdroje").Value = rsZdroj.Fields("ObjForma").Value
                    rsPocet.Fields("PocetObjednavekRealizovanych").Value = strPocetRealizovanych
                    rsPocet.Fields("PocetObjednavekVsech").Value = strPocetVsech
                    rsPocet.Update()
                End If

                rsZdroj.MoveNext()
            Loop

            rsPocet.Close()
            rsObj.Close()
            rsZdroj.Close()
            cn.Close()


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "ModuleObjednavkaZdroje_SubObjednavkaZdrojePocet")
        End Try

    End Sub







End Module
