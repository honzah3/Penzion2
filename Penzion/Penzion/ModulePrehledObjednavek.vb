Module ModulePrehledObjednavek

    Public strCislaPokoju1 As String = ""
    Public strCislaPokoju2 As String = ""
    Public strCislaPokoju3 As String = ""

    Public PocetZaznamu As Integer = 0
    Public strPrijmeni As String = ""
    Public strPolozka As String = ""
    Public boZadnyZaznam As Boolean = False

    Private strIDObjednavky As Integer = 0

    Public Sub subPrehledObjednavek()

        Try

            Dim cn As New ADODB.Connection
            Dim rsUK As New ADODB.Recordset
            Dim rsObj As New ADODB.Recordset
            Dim rsPok As New ADODB.Recordset

            'Private strIDObjednavky As Integer = 0
            Dim strRecordCount As Integer = 0

            Dim i As Integer = 0
            Dim strFilter As String = ""

            'Dim strDatFltOd As Date
            'Dim strDatFltDo As Date

            'strDatFltOd = CDate(strDatumFltOd)
            'strDatFltDo = CDate(strDatumFltDo)

            'strDatFltOd = DOd
            'strDatFltDo = DDo

            cn.Open(con)
            rsUK.Open("tblPrehledObjednavekPodrobne", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsObj.Open("qryObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsPok.Open("qryPokojeUbytovaciKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            ' Vymazání tabulky
            Do While Not rsUK.BOF And Not rsUK.EOF
                rsUK.Delete()
                rsUK.MoveNext()
            Loop

            strCislaPokoju1 = ""
            strCislaPokoju2 = ""
            strCislaPokoju3 = ""

            strFilter = "DatumDo>=#" & DOd & "# AND " & "DatumOd<=#" & DDo & "#" & " AND Zruseno=False AND Ubytovani=True"

            rsObj.Filter = strFilter

            strRecordCount = rsObj.RecordCount

            Do While Not rsObj.BOF And Not rsObj.EOF
                rsUK.AddNew()

                strIDObjednavky = rsObj.Fields("ID").Value

                rsUK.Fields("ID_Objednavka").Value = rsObj.Fields("ID").Value
                rsUK.Fields("ID_Zakaznik").Value = rsObj.Fields("ID_Zakaznik").Value

                rsUK.Fields("Prijmeni").Value = rsObj.Fields("Prijmeni").Value
                If Not IsDBNull(rsObj.Fields("Jmeno").Value) Then rsUK.Fields("Jmeno").Value = rsObj.Fields("Jmeno").Value
                If Not IsDBNull(rsObj.Fields("CisloOP").Value.ToString) Then rsUK.Fields("CisloOP").Value = rsObj.Fields("CisloOP").Value.ToString

                If Not IsDBNull(rsObj.Fields("Zeme").Value) Then rsUK.Fields("Zeme").Value = rsObj.Fields("Zeme").Value
                If Not IsDBNull(rsObj.Fields("Mesto").Value) Then rsUK.Fields("Mesto").Value = rsObj.Fields("Mesto").Value
                If Not IsDBNull(rsObj.Fields("Ulice").Value) Then rsUK.Fields("Ulice").Value = rsObj.Fields("Ulice").Value

                rsUK.Fields("DatumOd").Value = rsObj.Fields("DatumOd").Value.ToString
                rsUK.Fields("DatumDo").Value = rsObj.Fields("DatumDo").Value.ToString
                If Not IsDBNull(rsObj.Fields("UbytovaniCelkem").Value) Then rsUK.Fields("PocetOsob").Value = rsObj.Fields("UbytovaniCelkem").Value

                rsUK.Fields("VyberProUbytKnihu").Value = rsObj.Fields("VyberProUbytKnihu").Value

                strFilter = "ID=" & strIDObjednavky
                rsPok.Filter = strFilter

                For j As Integer = 1 To rsPok.RecordCount

                    Select Case j
                        Case 1 To 5
                            If strCislaPokoju1 = "" Then
                                strCislaPokoju1 = rsPok.Fields("CisloPokoje").Value
                            Else
                                strCislaPokoju1 = strCislaPokoju1 & ", " & rsPok.Fields("CisloPokoje").Value
                            End If

                        Case 6 To 10
                            If strCislaPokoju2 = "" Then
                                strCislaPokoju2 = rsPok.Fields("CisloPokoje").Value
                            Else
                                strCislaPokoju2 = strCislaPokoju2 & ", " & rsPok.Fields("CisloPokoje").Value
                            End If

                        Case 11 To 15
                            If strCislaPokoju3 = "" Then
                                strCislaPokoju3 = rsPok.Fields("CisloPokoje").Value
                            Else
                                strCislaPokoju3 = strCislaPokoju3 & ", " & rsPok.Fields("CisloPokoje").Value
                            End If

                    End Select

                    rsUK.Fields("Pokoje1").Value = strCislaPokoju1
                    rsUK.Fields("Pokoje2").Value = strCislaPokoju2
                    rsUK.Fields("Pokoje3").Value = strCislaPokoju3

                    rsUK.Update()
                    rsPok.MoveNext()

                Next

                strCislaPokoju1 = ""
                strCislaPokoju2 = ""
                strCislaPokoju3 = ""

                rsObj.MoveNext()
            Loop

            If rsUK.RecordCount = 0 Then
                boZadnyZaznam = True
            Else
                boZadnyZaznam = False
            End If

            rsPok.Close()
            rsObj.Close()
            rsUK.Close()
            cn.Close()


        Catch ex As Exception

            Dim strMessageError As String = “Chyba v modulu subPrehledObjednavek." & vbCrLf & ex.Message
            Dim strCaption As String = "Systémová zpráva"
            MessageBox.Show(strMessageError, strCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Sub





End Module
