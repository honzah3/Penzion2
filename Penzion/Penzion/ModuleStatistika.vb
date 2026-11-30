Imports System.Globalization
Imports WindowsApplication1.DataPenzionDataSetTableAdapters

Module ModuleStatistika

    Private PocetObjednavekCelkem As Integer = 0
    Private intID_Obj As Integer
    Public strBudova As String = ""
    Private strZeme As String = ""
    Private intPocetPokoju As Integer = 0
    Private intPocetMistStanyKaravany As Integer = 0
    Private intPocetPokojuProInvalidy As Integer = 0
    Private intPocetLuzek As Integer = 0
    Private intPocetDnuProvozu As Integer = 0
    Private strFilter As String

    Public Sub subVyberStatistika(ByVal intVyberBudovu As Integer, ByVal strPocitaneObdobi As Integer, ByVal strRok As Integer)

        Try

            Dim strPom As String
            ' Datum pro rok 2026 a další
            Dim strDatumOd As Date
            Dim strDatumDo As Date
            ' Datum pro rok 2025 a předchozí
            Dim strDatumOd_1 As Date
            Dim strDatumDo_1 As Date
            Dim strDatumOd_2 As Date
            Dim strDatumDo_2 As Date
            Dim strDatumOd_3 As Date
            Dim strDatumDo_3 As Date

            ' Zapsání roku Statistického výkazu
            strRokStat = strRok

            ' Určení datumů v jednotlivých čtvrtletích (2025) nebo měsících (2026 a dále) 
            If strRok = 2025 Then

                ' Určení datumů v jednotlivých čtvrtletích
                Select Case strPocitaneObdobi
                    Case 1
                        strPom = "1.1." & strRok
                        strDatumOd_1 = CDate(strPom)
                        strPom = "31.1." & strRok
                        strDatumDo_1 = CDate(strPom)
                        strMonth_1 = 1

                        strPom = "1.2." & strRok
                        strDatumOd_2 = CDate(strPom)

                        If strRok Mod 4 = 0 Then
                            strPom = "29.2." & strRok
                        Else
                            strPom = "28.2." & strRok
                        End If
                        strDatumDo_2 = CDate(strPom)
                        strMonth_2 = 2

                        strPom = "1.3." & strRok
                        strDatumOd_3 = CDate(strPom)
                        strPom = "31.3." & strRok
                        strDatumDo_3 = CDate(strPom)
                        strMonth_3 = 3
                    Case 2
                        strPom = "1.4." & strRok
                        strDatumOd_1 = CDate(strPom)
                        strPom = "30.4." & strRok
                        strDatumDo_1 = CDate(strPom)
                        strMonth_1 = 4

                        strPom = "1.5." & strRok
                        strDatumOd_2 = CDate(strPom)
                        strPom = "31.5." & strRok
                        strDatumDo_2 = CDate(strPom)
                        strMonth_2 = 5

                        strPom = "1.6." & strRok
                        strDatumOd_3 = CDate(strPom)
                        strPom = "30.6." & strRok
                        strDatumDo_3 = CDate(strPom)
                        strMonth_3 = 6
                    Case 3
                        strPom = "1.7." & strRok
                        strDatumOd_1 = CDate(strPom)
                        strPom = "31.7." & strRok
                        strDatumDo_1 = CDate(strPom)
                        strMonth_1 = 7

                        strPom = "1.8." & strRok
                        strDatumOd_2 = CDate(strPom)
                        strPom = "31.8." & strRok
                        strDatumDo_2 = CDate(strPom)
                        strMonth_2 = 8

                        strPom = "1.9." & strRok
                        strDatumOd_3 = CDate(strPom)
                        strPom = "30.9." & strRok
                        strDatumDo_3 = CDate(strPom)
                        strMonth_3 = 9
                    Case 4
                        strPom = "1.10." & strRok
                        strDatumOd_1 = CDate(strPom)
                        strPom = "31.10." & strRok
                        strDatumDo_1 = CDate(strPom)
                        strMonth_1 = 10

                        strPom = "1.11." & strRok
                        strDatumOd_2 = CDate(strPom)
                        strPom = "30.11." & strRok
                        strDatumDo_2 = CDate(strPom)
                        strMonth_2 = 11

                        strPom = "1.12." & strRok
                        strDatumOd_3 = CDate(strPom)
                        strPom = "31.12." & strRok
                        strDatumDo_3 = CDate(strPom)
                        strMonth_3 = 12
                End Select

            Else

                ' Určení datumů v jednotlivých měsících
                Select Case strPocitaneObdobi
                    Case 1
                        strPom = "1.1." & strRok
                        strDatumOd = CDate(strPom)
                        strPom = "31.1." & strRok
                        strDatumDo = CDate(strPom)
                        strMonth = 1
                    Case 2
                        strPom = "1.2." & strRok
                        strDatumOd = CDate(strPom)
                        If JePrestupny(strRok) Then
                            strPom = "29.2." & strRok
                        Else
                            strPom = "28.2." & strRok
                        End If
                        strDatumDo = CDate(strPom)
                        strMonth = 2
                    Case 3
                        strPom = "1.3." & strRok
                        strDatumOd = CDate(strPom)
                        strPom = "31.3." & strRok
                        strDatumDo = CDate(strPom)
                        strMonth = 3
                    Case 4
                        strPom = "1.4." & strRok
                        strDatumOd = CDate(strPom)
                        strPom = "30.4." & strRok
                        strDatumDo = CDate(strPom)
                        strMonth = 4
                    Case 5
                        strPom = "1.5." & strRok
                        strDatumOd = CDate(strPom)
                        strPom = "31.5." & strRok
                        strDatumDo = CDate(strPom)
                        strMonth = 5
                    Case 6
                        strPom = "1.6." & strRok
                        strDatumOd = CDate(strPom)
                        strPom = "30.6." & strRok
                        strDatumDo = CDate(strPom)
                        strMonth = 6
                    Case 7
                        strPom = "1.7." & strRok
                        strDatumOd = CDate(strPom)
                        strPom = "31.7." & strRok
                        strDatumDo = CDate(strPom)
                        strMonth = 7
                    Case 8
                        strPom = "1.8." & strRok
                        strDatumOd = CDate(strPom)
                        strPom = "31.8." & strRok
                        strDatumDo = CDate(strPom)
                        strMonth = 8
                    Case 9
                        strPom = "1.9." & strRok
                        strDatumOd = CDate(strPom)
                        strPom = "30.9." & strRok
                        strDatumDo = CDate(strPom)
                        strMonth = 9
                    Case 10
                        strPom = "1.10." & strRok
                        strDatumOd = CDate(strPom)
                        strPom = "31.10." & strRok
                        strDatumDo = CDate(strPom)
                        strMonth = 10
                    Case 11
                        strPom = "1.11." & strRok
                        strDatumOd = CDate(strPom)
                        strPom = "30.11." & strRok
                        strDatumDo = CDate(strPom)
                        strMonth = 11
                    Case 12
                        strPom = "1.12." & strRok
                        strDatumOd = CDate(strPom)
                        strPom = "31.12." & strRok
                        strDatumDo = CDate(strPom)
                        strMonth = 12
                End Select

                MonthOd = strDatumOd
                MonthDo = strDatumDo

            End If

            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' ZPRACOVÁNÍ STATISTIKY
            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            Dim cn As New ADODB.Connection
            Dim rsStat As New ADODB.Recordset
            Dim rsObj As New ADODB.Recordset
            Dim rsPrepinace As New ADODB.Recordset

            cn.Open(con)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsStat.Open("tblStatistika", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsPrepinace.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            ' Vymazání tblStatistika
            Do While Not rsStat.EOF
                rsStat.Delete()
                rsStat.MoveNext()
            Loop

            ' Počet objednávek 2025 roční, od 2026 měsíční
            If strRok = 2025 Then
                strFilter = "DatumOd>=#" & strDatumOd_1 & "# AND " & "DatumOd<=#" & strDatumDo_3 & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & " AND " & "VyberProUbytKnihu=True"
            Else

                DOd = MonthOd
                DDo = MonthDo

                strFilter = "(" & "DatumOd>=#" & DOd & "# AND " & "DatumOd<=#" & DDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & " AND " & "VyberProUbytKnihu=True" & ")" _
                        & " OR " _
                        & "(" & "DatumDo>=#" & DOd & "# AND " & "DatumDo<=#" & DDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & " AND " & "VyberProUbytKnihu=True" & ")" _
                        & " OR " _
                        & "(" & "DatumOd<=#" & DOd & "# AND " & "DatumDo>=#" & DDo & "# AND  " & "Zruseno=False" & " AND " & "Ubytovani=True" & " AND " & "VyberProUbytKnihu=True" & ")" _
                        & " OR " _
                        & "(" & "DatumOd>=#" & DOd & "# AND " & "DatumDo<=#" & DDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & " AND " & "VyberProUbytKnihu=True" & ")"



            End If
            rsObj.Filter = strFilter

            PocetObjednavekCelkem = rsObj.RecordCount

            If PocetObjednavekCelkem > 0 Then rsObj.MoveFirst()

            ' Nastavení Progress Bar
            My.Forms.Statistika.ProgressBar1.Maximum = PocetObjednavekCelkem
            My.Forms.Statistika.ProgressBar1.Value = 0


            ' ZPRACOVÁNÍ STATISTIKY

            Call subNaplneniPromennych(intVyberBudovu)

            If strRok = 2025 Then
                ' První měsíc
                strFilter = "DatumOd>=#" & strDatumOd_1 & "# AND " & "DatumOd<=#" & strDatumDo_1 & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & " AND " & "VyberProUbytKnihu=True"
                rsObj.Filter = strFilter
                Do While Not rsObj.EOF
                    intID_Obj = rsObj.Fields("ID").Value
                    strDatumOd = rsObj.Fields("DatumOd").Value
                    strDatumDo = rsObj.Fields("DatumDo").Value

                    ' Výpočet tabulky
                    Call subVypocetTabulky326(intID_Obj, strDatumOd, strDatumDo, 7, strMonth_1, strRok)

                    My.Forms.Statistika.ProgressBar1.Value = My.Forms.Statistika.ProgressBar1.Value + 1
                    rsObj.MoveNext()
                Loop

                ' Druhý měsíc
                strFilter = ("DatumOd>=#" & strDatumOd & "# AND " & "DatumOd<=#" & strDatumDo) & "# OR " & ("DatumOd<=#" & strDatumOd & "# AND " & "DatumDo>=#" & strDatumOd) & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & " AND " & "VyberProUbytKnihu=True"
                rsObj.Filter = strFilter
                Do While Not rsObj.EOF
                    intID_Obj = rsObj.Fields("ID").Value
                    strDatumOd = rsObj.Fields("DatumOd").Value
                    strDatumDo = rsObj.Fields("DatumDo").Value

                    ' Výpočet tabulky
                    Call subVypocetTabulky326(intID_Obj, strDatumOd, strDatumDo, 7, strMonth_2, strRok)

                    My.Forms.Statistika.ProgressBar1.Value = My.Forms.Statistika.ProgressBar1.Value + 1
                    rsObj.MoveNext()
                Loop

                ' Třetí měsíc
                strFilter = "DatumOd>=#" & strDatumOd_3 & "# AND " & "DatumOd<=#" & strDatumDo_3 & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & " AND " & "VyberProUbytKnihu=True"
                rsObj.Filter = strFilter
                Do While Not rsObj.EOF
                    intID_Obj = rsObj.Fields("ID").Value
                    strDatumOd = rsObj.Fields("DatumOd").Value
                    strDatumDo = rsObj.Fields("DatumDo").Value

                    ' Výpočet tabulky
                    Call subVypocetTabulky326(intID_Obj, strDatumOd, strDatumDo, 7, strMonth_3, strRok)

                    My.Forms.Statistika.ProgressBar1.Value = My.Forms.Statistika.ProgressBar1.Value + 1
                    rsObj.MoveNext()
                Loop

            Else

                ' Počítaný měsíc
                strFilter = "(" & "DatumOd>=#" & DOd & "# AND " & "DatumOd<=#" & DDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & " AND " & "VyberProUbytKnihu=True" & ")" _
                        & " OR " _
                        & "(" & "DatumDo>=#" & DOd & "# AND " & "DatumDo<=#" & DDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & " AND " & "VyberProUbytKnihu=True" & ")" _
                        & " OR " _
                        & "(" & "DatumOd<=#" & DOd & "# AND " & "DatumDo>=#" & DDo & "# AND  " & "Zruseno=False" & " AND " & "Ubytovani=True" & " AND " & "VyberProUbytKnihu=True" & ")" _
                        & " OR " _
                        & "(" & "DatumOd>=#" & DOd & "# AND " & "DatumDo<=#" & DDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & " AND " & "VyberProUbytKnihu=True" & ")"


                rsObj.Filter = strFilter
                Do While Not rsObj.EOF
                    intID_Obj = rsObj.Fields("ID").Value
                    strDatumOd = rsObj.Fields("DatumOd").Value
                    strDatumDo = rsObj.Fields("DatumDo").Value

                    ' Výpočet tabulky
                    Call subVypocetTabulky326(intID_Obj, strDatumOd, strDatumDo, intVyberBudovu, strMonth, strRok)

                    My.Forms.Statistika.ProgressBar1.Value = My.Forms.Statistika.ProgressBar1.Value + 1
                    rsObj.MoveNext()
                Loop

            End If

            My.Forms.Statistika.ProgressBar1.Visible = False

            rsObj.Close()
            rsStat.Close()
            rsPrepinace.Close()
            cn.Close()


        Catch ex As Exception

            MsgBox("Chyba v subVyberStatistika." & vbCrLf & "ID_Obj = " & intID_Obj & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Systémová zpráva")

        End Try


    End Sub

    Public Sub subStatistikaVypis(ByVal strMonth As Integer, ByVal strRok As Integer, ByVal intVyberBudovu As Integer)

        Try

            Dim cn As New ADODB.Connection
            Dim rsPrepinace As New ADODB.Recordset

            cn.Open(con)
            rsPrepinace.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            Call subStatistikaSuma(strMonth, strRok, intVyberBudovu)

            ' Zapsání datumu odeslání Statistického výkazu
            datStatVykazOdeslani = Format(Date.Now, "d")
            rsPrepinace.Fields("pxx4").Value = datStatVykazOdeslani
            rsPrepinace.Update()

            rsPrepinace.Close()
            cn.Close()

        Catch ex As Exception

            MsgBox("Chyba v subStatistikaVypis" & vbCrLf & "ID_Obj = " & intID_Obj & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Systémová zpráva")

        End Try

    End Sub

    Function JePrestupny(rok As Integer) As Boolean
        Return (rok Mod 400 = 0) Or ((rok Mod 4 = 0) And (rok Mod 100 <> 0))
    End Function


    Private Sub subNaplneniPromennych(ByVal intVyberBudovy As Integer)

        Dim cn As New ADODB.Connection
        Dim rsBud As New ADODB.Recordset
        Dim rsPrepinace As New ADODB.Recordset
        Dim strFilter As String

        cn.Open(con)
        rsBud.Open("regBudovy", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        rsPrepinace.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        Select Case intVyberBudovy

            Case 3
                strFilter = "ID=" & 3
                rsBud.Filter = strFilter
                strBudova = "Budova 3"

            Case 12
                strFilter = "ID=" & 1 & " OR " & "ID=" & 2
                rsBud.Filter = strFilter
                strBudova = "Budova 1 + 2"

            Case 7
                strFilter = "ID=" & 1 & " OR " & "ID=" & 2 & " OR " & "ID=" & 3
                rsBud.Filter = strFilter
                strBudova = "Budova 1 + 2 + 3"
        End Select

        intPocetPokoju = 0
        intPocetLuzek = 0
        Do While Not rsBud.EOF
            intPocetPokoju = intPocetPokoju + rsBud.Fields("PocetPokoju").Value
            intPocetLuzek = intPocetLuzek + rsBud.Fields("PocetLuzek").Value
            rsBud.MoveNext()
        Loop

        intPocetMistStanyKaravany = rsPrepinace.Fields("PocetMistStanyKaravany").Value

        Select Case intVyberBudovy

            Case 3
                intPocetPokojuProInvalidy = rsPrepinace.Fields("PocetPokojuProInvalidy3").Value

            Case 12
                intPocetPokojuProInvalidy = rsPrepinace.Fields("PocetPokojuProInvalidy1").Value + rsPrepinace.Fields("PocetPokojuProInvalidy2").Value

            Case 7
                intPocetPokojuProInvalidy = rsPrepinace.Fields("PocetPokojuProInvalidy1").Value + rsPrepinace.Fields("PocetPokojuProInvalidy2").Value + rsPrepinace.Fields("PocetPokojuProInvalidy3").Value
        End Select

        rsBud.Close()
        rsPrepinace.Close()
        cn.Close()


    End Sub

    Private Sub subVypocetTabulky326(ByVal intIDObj As Integer, ByVal DatumOd As Date, ByVal DatumDo As Date, ByVal intVyberBudovy As Integer, ByVal Month As Integer, ByVal Rok As Integer)

        Select Case intVyberBudovy

            Case 3
                Call subTabulka326(intID_Obj, DatumOd, DatumDo, 3, Month, Rok)

            Case 12
                Call subTabulka326(intID_Obj, DatumOd, DatumDo, 1, Month, Rok)
                Call subTabulka326(intID_Obj, DatumOd, DatumDo, 2, Month, Rok)

            Case 7
                Call subTabulka326(intID_Obj, DatumOd, DatumDo, 1, Month, Rok)
                Call subTabulka326(intID_Obj, DatumOd, DatumDo, 2, Month, Rok)
                Call subTabulka326(intID_Obj, DatumOd, DatumDo, 3, Month, Rok)
        End Select

    End Sub

    Private Sub subTabulka326(ByVal intID_Objednavka As Integer, ByVal strDatumOd As Date, ByVal strDatumDo As Date, ByVal intBud As Integer, ByVal strMonth As Integer, ByVal strRok As Integer)

        Try

            Dim strPocetHostu As Integer = 0
            Dim intIDZeme As Integer = 0

            Dim cn As New ADODB.Connection
            Dim rsObs As New ADODB.Recordset
            Dim rsStat As New ADODB.Recordset
            Dim rsObj As New ADODB.Recordset
            Dim rsPrepinace As New ADODB.Recordset

            Dim strFilter As String

            cn.Open(con)
            rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsStat.Open("tblStatistika", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsObj.Open("qryObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsPrepinace.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            ' Filtr pokojů z tblObsazenost
            strFilter = "ID_Objednavka=" & intID_Objednavka & " AND " & "ID_Budova=" & intBud
            rsObs.Filter = strFilter

            ' Zápis do tblStatistika
            If rsObs.RecordCount > 0 Then

                Do While Not rsObs.BOF And Not rsObs.EOF
                    ' Filtr v qryObjednavka
                    strFilter = "ID=" & rsObs.Fields("ID_Objednavka").Value
                    rsObj.Filter = strFilter

                    rsStat.AddNew()

                    rsStat.Fields("ID_Objednavka").Value = intID_Objednavka
                    rsStat.Fields("ID_Pokoj").Value = rsObs.Fields("ID_Pokoj").Value

                    rsStat.Fields("ID_Budova").Value = rsObs.Fields("ID_Budova").Value
                    rsStat.Fields("ID_Mesic").Value = Month(strDatumOd)

                    intIDZeme = VratIDZeme(intID_Objednavka)

                    Do While intIDZeme = 0
                        intIDZeme = VratIDZeme(intID_Objednavka)
                    Loop

                    rsStat.Fields("ID_Zeme").Value = intIDZeme

                    rsStat.Fields("DatumOd").Value = strDatumOd
                    rsStat.Fields("DatumDo").Value = strDatumDo

                    If Not IsDBNull(rsObs.Fields("Dospeli").Value) Then
                        strPocetHostu = rsObs.Fields("Dospeli").Value
                    Else
                        strPocetHostu = 0
                    End If

                    If Not IsDBNull(rsObs.Fields("Deti_6_15").Value) Then
                        strPocetHostu = strPocetHostu + rsObs.Fields("Deti_6_15").Value
                    End If

                    If Not IsDBNull(rsObs.Fields("Deti_2_6").Value) Then
                        strPocetHostu = strPocetHostu + rsObs.Fields("Deti_2_6").Value
                    End If

                    If Not IsDBNull(rsObs.Fields("Deti_0_2").Value) Then
                        strPocetHostu = strPocetHostu + rsObs.Fields("Deti_0_2").Value
                    End If

                    rsStat.Fields("PocetHostu").Value = strPocetHostu

                    ' ----------------------------------------------------------------------------------------------
                    Dim PocetNoci As Integer

                    If Month(strDatumOd) = Month(MonthOd) And Month(strDatumDo) = Month(MonthDo) Then
                        If rsObj.Fields("DatumDo").Value > strDatumDo Then
                            PocetNoci = (strDatumDo - strDatumOd).Days
                            rsStat.Fields("PocetPrenocovani").Value = PocetNoci * strPocetHostu
                            rsStat.Fields("PocetObsazeniPokoju").Value = PocetNoci
                        Else
                            PocetNoci = (strDatumDo - strDatumOd).Days
                            rsStat.Fields("PocetPrenocovani").Value = rsObs.Fields("PocetNoci").Value * strPocetHostu
                            rsStat.Fields("PocetObsazeniPokoju").Value = PocetNoci
                        End If
                    End If

                    If Month(strDatumOd) < Month(MonthOd) And Month(strDatumDo) = Month(MonthDo) Then
                        PocetNoci = (strDatumDo - MonthOd).Days
                        rsStat.Fields("PocetPrenocovani").Value = PocetNoci * strPocetHostu
                        rsStat.Fields("PocetObsazeniPokoju").Value = PocetNoci
                    End If

                    If Month(strDatumOd) = Month(MonthOd) And Month(strDatumDo) > Month(MonthDo) Then
                        PocetNoci = (MonthDo - strDatumOd).Days
                        rsStat.Fields("PocetPrenocovani").Value = PocetNoci * strPocetHostu
                        rsStat.Fields("PocetObsazeniPokoju").Value = PocetNoci
                    End If

                    ' ----------------------------------------------------------------------------------------------

                    rsStat.Fields("PocetPokoju").Value = intPocetPokoju
                    rsStat.Fields("PocetLuzek").Value = intPocetLuzek
                    rsStat.Fields("PocetMistProStanyKaravany").Value = intPocetMistStanyKaravany
                    rsStat.Fields("PocetPokojuProInvalidy").Value = intPocetPokojuProInvalidy

                    rsStat.Fields("PocetDnuProvozu").Value = DateTime.DaysInMonth(strRok, strMonth)

                    rsStat.Fields("StatistickyVykaz").Value = rsObs.Fields("StatistickyVykaz").Value

                    If Not rsObj.BOF And Not rsObj.EOF Then
                        rsStat.Fields("Zakaznik").Value = rsObj.Fields("ZakaznikJmeno").Value
                    End If

                    rsStat.Fields("ID_Obsazenost").Value = rsObs.Fields("ID").Value

                    rsStat.Update()

                    rsObs.MoveNext()
                Loop


            End If

            rsObs.Close()
            rsStat.Close()
            rsObj.Close()
            cn.Close()


        Catch

            MsgBox("Chyba v subTabulka326." & vbCrLf & "ID_Obj = " & intID_Objednavka & vbCrLf & Err.Description, MsgBoxStyle.Critical, "Systémová zpráva")

        End Try

    End Sub

    Private Function VratIDZeme(ByVal strObj As Integer)

        Dim cn As New ADODB.Connection
        Dim rsObj As New ADODB.Recordset
        Dim rsZak As New ADODB.Recordset

        Dim strFilterObj As String = ""
        Dim strFilterZak As String = ""
        Dim intID_Zakaznik As Integer
        Dim intZeme As Integer = 0

        cn.Open(con)
        rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        strFilterObj = "ID=" & strObj
        rsObj.Filter = strFilterObj
        intID_Zakaznik = rsObj.Fields("ID_Zakaznik").Value

        strFilterZak = "ID=" & intID_Zakaznik
        rsZak.Filter = strFilterZak

        If rsZak.RecordCount > 0 Then
            intZeme = rsZak.Fields("ID_Zeme").Value
        Else
            intZeme = 1
        End If

        rsObj.Close()
        rsZak.Close()
        cn.Close()


        Return intZeme

    End Function

    Private Function VratCisloBudovy(ByVal strPokoj As Integer)

        Dim cn As New ADODB.Connection
        Dim rsPok As New ADODB.Recordset
        Dim rsBud As New ADODB.Recordset

        Dim strFilterPok As String = ""
        Dim strFilterBud As String = ""
        Dim strIDBud As Integer     ' ID budovy
        Dim intBud As Integer       ' číslo budovy

        cn.Open(con)
        rsPok.Open("regPokoje", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        rsBud.Open("regBudovy", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        strFilterPok = "ID=" & strPokoj
        rsPok.Filter = strFilterPok
        strIDBud = rsPok.Fields("ID_Budova").Value

        strFilterBud = "ID=" & strIDBud
        rsBud.Filter = strFilterBud
        intBud = rsBud.Fields("CisloBudovy").Value

        rsPok.Close()
        rsBud.Close()
        cn.Close()


        Return intBud

    End Function

    Private Function VratPocetLuzek(ByVal intBud As Integer)

        Dim cn As New ADODB.Connection
        Dim rsBud As New ADODB.Recordset

        Dim strFilter As String = ""
        Dim strPocetLuzek As Integer

        cn.Open(con)
        rsBud.Open("regBudovy", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        strFilter = "CisloBudovy=" & intBud
        rsBud.Filter = strFilter
        strPocetLuzek = rsBud.Fields("PocetLuzek").Value

        rsBud.Close()
        cn.Close()


        Return strPocetLuzek

    End Function

    Private Function VratPocetPokoju(ByVal intBud As Integer)

        Dim cn As New ADODB.Connection
        Dim rsPok As New ADODB.Recordset
        Dim rsBud As New ADODB.Recordset

        Dim strFilterBud As String = ""
        Dim strFilterPok As String = ""
        Dim strPocetPokoju As Integer
        Dim strIDBud As Integer

        cn.Open(con)
        rsPok.Open("regPokoje", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        rsBud.Open("regBudovy", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        strFilterBud = "CisloBudovy=" & intBud
        rsBud.Filter = strFilterBud
        strIDBud = rsBud.Fields("ID").Value

        strFilterPok = "ID_Budova=" & strIDBud
        rsPok.Filter = strFilterPok

        strPocetPokoju = 0
        Do While Not rsPok.EOF
            strPocetPokoju = strPocetPokoju + 1
            rsPok.MoveNext()
        Loop

        rsPok.Close()
        rsBud.Close()
        cn.Close()


        Return strPocetPokoju
    End Function

    Private Function VratPocetObsazeniPokoju(ByVal intID_Objednavka As Integer, ByVal intBud As Integer)

        Dim cn As New ADODB.Connection
        Dim rsObs As New ADODB.Recordset

        Dim strFilter As String = ""
        Dim strPocetObsazeniPokoju As Integer = 0

        cn.Open(con)
        rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        strFilter = "ID_Objednavka=" & intID_Objednavka & " AND " & "Budova=" & intBud
        rsObs.Filter = strFilter

        Do While Not rsObs.EOF
            strPocetObsazeniPokoju = strPocetObsazeniPokoju + rsObs.Fields("PocetNoci").Value
            rsObs.MoveNext()
        Loop

        rsObs.Close()
        cn.Close()


        Return strPocetObsazeniPokoju
    End Function

    Public Function VratPagina(intID_Bud As Integer)

        Dim cn As New ADODB.Connection
        Dim rsIdent As New ADODB.Recordset
        Dim rsStat As New ADODB.Recordset

        Dim strPagina As String = ""

        cn.Open(con)
        rsIdent.Open("tblIdentifikace", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        rsStat.Open("tblStatistika", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        'intID_Bud = rsStat.Fields("ID_Budova").Value

        Select Case intID_Bud
            Case 12
                If Not IsDBNull(rsIdent.Fields("PAGINA1").Value) Then strPagina = rsIdent.Fields("PAGINA1").Value
            'Case 2
            '    If Not IsDBNull(rsIdent.Fields("PAGINA2").Value) Then strPagina = rsIdent.Fields("PAGINA2").Value
            Case 3
                If Not IsDBNull(rsIdent.Fields("PAGINA3").Value) Then strPagina = rsIdent.Fields("PAGINA3").Value
                'Case 4
                '    If rsIdent.Fields("PAGINA1").Value = rsIdent.Fields("PAGINA2").Value Then
                '        strPagina = rsIdent.Fields("PAGINA1").Value
            Case Else
                MsgBox("Nelze stanovit PAGINA." & vbCrLf & "Každá budova má jiné PAGINA", MsgBoxStyle.Exclamation, "Systémová zpráva")

        End Select

        rsStat.Close()
        rsIdent.Close()
        cn.Close()


        Return strPagina

    End Function

    Public Function VratICO(intID_Bud As Integer)

        Dim cn As New ADODB.Connection
        Dim rsIdent As New ADODB.Recordset
        Dim rsStat As New ADODB.Recordset

        Dim strICO As String = ""

        cn.Open(con)
        rsIdent.Open("tblIdentifikace", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        rsStat.Open("tblStatistika", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        Select Case intID_Bud
            Case 12
                If Not IsDBNull(rsIdent.Fields("ICO1").Value) Then strICO = rsIdent.Fields("ICO1").Value
            'Case 2
            '    If Not IsDBNull(rsIdent.Fields("ICO2").Value) Then strICO = rsIdent.Fields("ICO2").Value
            Case 3
                If Not IsDBNull(rsIdent.Fields("ICO3").Value) Then strICO = rsIdent.Fields("ICO3").Value
                'Case 4
                '    If rsIdent.Fields("ICO1").Value = rsIdent.Fields("ICO2").Value Then
                '        strICO = rsIdent.Fields("ICO1").Value
            Case Else
                MsgBox("Nelze stanovit IČO." & vbCrLf & "Každá budova má jiné IČO", MsgBoxStyle.Exclamation, "Systémová zpráva")
        End Select

        rsStat.Close()
        rsIdent.Close()
        cn.Close()


        Return strICO

    End Function

    Public Function vratCtvrtleti()

        Dim intCtvrtleti As Integer = 0
        Dim strCtvrtleti As String = ""

        intCtvrtleti = My.Forms.Statistika.ComboBoxCtvrtleti.Text
        Select Case intCtvrtleti
            Case 1
                strCtvrtleti = "1. čtvrtletí " & My.Forms.Statistika.ComboBoxRok.Text
            Case 2
                strCtvrtleti = "2. čtvrtletí " & My.Forms.Statistika.ComboBoxRok.Text
            Case 3
                strCtvrtleti = "3. čtvrtletí " & My.Forms.Statistika.ComboBoxRok.Text
            Case 4
                strCtvrtleti = "4. čtvrtletí " & My.Forms.Statistika.ComboBoxRok.Text
        End Select

        Return strCtvrtleti

    End Function

    Public Sub subStatistikaSuma(ByVal strMonth As Integer, ByVal strRok As Integer, ByVal intVyberBudovu As Integer)

        Try

            Dim cn As New ADODB.Connection
            Dim rsStatSuma As New ADODB.Recordset
            Dim rsStat As New ADODB.Recordset
            'Dim rsZeme As New ADODB.Recordset
            Dim rsPrepinace As New ADODB.Recordset
            Dim rsBudovy As New ADODB.Recordset

            Dim strFilter As String = ""
            Dim strFilter1 As String = ""
            Dim strFilter2 As String = ""

            Dim intPocetZaznamuZeme As Integer = 0

            Dim intIDZeme As Integer = 1

            Dim intPocetHostu As Integer = 0
            Dim intPocetPrenocovani As Integer = 0
            Dim intPocetObsazeniPokoju As Integer = 0

            cn.Open(con)
            rsStatSuma.Open("tblStatistikaSuma", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsStat.Open("tblStatistika", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            'rsZeme.Open("regZeme", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            ' Úprava rsZeme podle Copilota
            Dim rsZeme As New ADODB.Recordset
            rsZeme.CursorLocation = ADODB.CursorLocationEnum.adUseClient
            rsZeme.Open("regZeme", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            rsPrepinace.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsBudovy.Open("regBudovy", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            ' Počet záznamů v regZeme
            intPocetZaznamuZeme = rsZeme.RecordCount

            ' Vymazání tblStatistikaSuma
            Do While Not rsStatSuma.EOF
                rsStatSuma.Delete()
                rsStatSuma.MoveNext()
            Loop

            ' Vyplnění tblStatistikaSuma
            Dim i As Integer = 1

            Select Case intVyberBudovu

                'Case 7
                '    strFilter = "StatistickyVykaz=True" & " AND " & "ID_Budova = 1 Or ID_Budova = 2 Or ID_Budova = 3"
                '    'strFilter = "ID_Mesic=" & strMonth & " AND " & "StatistickyVykaz=True" & " AND " & "ID_Budova = 1 Or ID_Budova = 2 Or ID_Budova = 3"

                Case 12
                    'strFilter1 = "StatistickyVykaz=True" & " AND " & "ID_Budova = 1 Or ID_Budova = 2"
                    strFilter1 = "StatistickyVykaz=True" & " AND " & "ID_Budova < 3"

                Case 3
                    strFilter1 = "StatistickyVykaz=True" & " AND " & "ID_Budova = 3"

            End Select

            rsStat.Filter = strFilter1

            Dim strPocetStat As Integer = rsStat.RecordCount

            Do While i <= intPocetZaznamuZeme

                intIDZeme = rsZeme.Fields("ID").Value

                strFilter2 = "ID_Zeme=" & intIDZeme & " AND " & strFilter1
                'strFilter2 = "(" & strFilter1 & ") AND ID_Zeme=" & intIDZeme
                'strFilter2 = "ID_Zeme=" & intIDZeme
                rsStat.Filter = strFilter2

                If Not rsStat.BOF And Not rsStat.EOF Then

                    strZeme = VratNazevZeme(rsStat.Fields("ID_Zeme").Value)

                    Do While Not rsStat.EOF

                        intPocetHostu = intPocetHostu + rsStat.Fields("PocetHostu").Value
                        intPocetPrenocovani = intPocetPrenocovani + rsStat.Fields("PocetPrenocovani").Value

                        Select Case intVyberBudovu
                            Case 3
                                strBudova = "Budova 3"
                                strFilter = "CisloBudovy=3"
                                rsBudovy.Filter = strFilter
                                intPocetPokoju = rsBudovy.Fields("PocetPokoju").Value
                                intPocetPokojuProInvalidy = rsPrepinace.Fields("PocetPokojuProInvalidy3").Value
                                intPocetLuzek = rsBudovy.Fields("PocetLuzek").Value
                            Case 12
                                strBudova = "Budovy 1+2"
                                strFilter = "CisloBudovy=1"
                                rsBudovy.Filter = strFilter
                                intPocetPokoju = rsBudovy.Fields("PocetPokoju").Value
                                intPocetPokojuProInvalidy = rsPrepinace.Fields("PocetPokojuProInvalidy1").Value
                                intPocetLuzek = rsBudovy.Fields("PocetLuzek").Value

                                strFilter = "CisloBudovy=2"
                                rsBudovy.Filter = strFilter
                                intPocetPokoju = intPocetPokoju + rsBudovy.Fields("PocetPokoju").Value
                                intPocetPokojuProInvalidy = intPocetPokojuProInvalidy + rsPrepinace.Fields("PocetPokojuProInvalidy2").Value
                                intPocetLuzek = intPocetLuzek + rsBudovy.Fields("PocetLuzek").Value
                        End Select

                        intPocetMistStanyKaravany = rsPrepinace.Fields("PocetMistStanyKaravany").Value
                        intPocetDnuProvozu = rsStat.Fields("PocetDnuProvozu").Value
                        intPocetObsazeniPokoju = intPocetObsazeniPokoju + rsStat.Fields("PocetObsazeniPokoju").Value

                        rsStat.MoveNext()

                    Loop

                    rsStatSuma.AddNew()
                    rsStatSuma.Fields("Budova").Value = strBudova
                    rsStatSuma.Fields("Mesic").Value = strMonth
                    rsStatSuma.Fields("ID_Zeme").Value = intIDZeme
                    rsStatSuma.Fields("Zeme").Value = strZeme
                    rsStatSuma.Fields("PocetHostu").Value = intPocetHostu
                    rsStatSuma.Fields("PocetPrenocovani").Value = intPocetPrenocovani
                    rsStatSuma.Fields("PocetPokoju").Value = intPocetPokoju
                    rsStatSuma.Fields("PocetMistProStanyKaravany").Value = intPocetMistStanyKaravany
                    rsStatSuma.Fields("PocetPokojuProInvalidy").Value = intPocetPokojuProInvalidy
                    rsStatSuma.Fields("PocetLuzek").Value = intPocetLuzek
                    rsStatSuma.Fields("PocetDnuProvozu").Value = intPocetDnuProvozu
                    rsStatSuma.Fields("PocetObsazeniPokoju").Value = intPocetObsazeniPokoju
                    rsStatSuma.Update()

                    intPocetHostu = 0
                    intPocetPrenocovani = 0
                    intPocetObsazeniPokoju = 0

                Else
                    ' Když počet ubytovaných hostů je 0

                    If strPocetStat = 0 Then

                        intPocetHostu = 0
                        intPocetPrenocovani = 0

                        Select Case intVyberBudovu
                            Case 3
                                strBudova = "Budova 3"
                                strFilter = "CisloBudovy=3"
                                rsBudovy.Filter = strFilter
                                intPocetPokoju = rsBudovy.Fields("PocetPokoju").Value
                                intPocetPokojuProInvalidy = rsPrepinace.Fields("PocetPokojuProInvalidy3").Value
                                intPocetLuzek = rsBudovy.Fields("PocetLuzek").Value
                            Case 12
                                strBudova = "Budovy 1 a 2"
                                strFilter = "CisloBudovy=1"
                                rsBudovy.Filter = strFilter
                                intPocetPokoju = rsBudovy.Fields("PocetPokoju").Value
                                intPocetPokojuProInvalidy = rsPrepinace.Fields("PocetPokojuProInvalidy1").Value
                                intPocetLuzek = rsBudovy.Fields("PocetLuzek").Value

                                strFilter = "CisloBudovy=2"
                                rsBudovy.Filter = strFilter
                                intPocetPokoju = intPocetPokoju + rsBudovy.Fields("PocetPokoju").Value
                                intPocetPokojuProInvalidy = intPocetPokojuProInvalidy + rsPrepinace.Fields("PocetPokojuProInvalidy2").Value
                                intPocetLuzek = intPocetLuzek + rsBudovy.Fields("PocetLuzek").Value
                        End Select

                        intPocetMistStanyKaravany = rsPrepinace.Fields("PocetMistStanyKaravany").Value
                        intPocetDnuProvozu = DateTime.DaysInMonth(strRok, strMonth)
                        intPocetObsazeniPokoju = 0

                        rsStatSuma.AddNew()
                        rsStatSuma.Fields("Budova").Value = strBudova
                        rsStatSuma.Fields("Mesic").Value = strMonth
                        rsStatSuma.Fields("ID_Zeme").Value = intIDZeme
                        rsStatSuma.Fields("Zeme").Value = strZeme
                        rsStatSuma.Fields("PocetHostu").Value = intPocetHostu
                        rsStatSuma.Fields("PocetPrenocovani").Value = intPocetPrenocovani
                        rsStatSuma.Fields("PocetPokoju").Value = intPocetPokoju
                        rsStatSuma.Fields("PocetMistProStanyKaravany").Value = intPocetMistStanyKaravany
                        rsStatSuma.Fields("PocetPokojuProInvalidy").Value = intPocetPokojuProInvalidy
                        rsStatSuma.Fields("PocetLuzek").Value = intPocetLuzek
                        rsStatSuma.Fields("PocetDnuProvozu").Value = intPocetDnuProvozu
                        rsStatSuma.Fields("PocetObsazeniPokoju").Value = intPocetObsazeniPokoju
                        rsStatSuma.Update()

                        Exit Do

                    End If

                End If

                rsZeme.MoveNext()
                i += 1

            Loop

            rsZeme.MoveFirst()
            i = 1

            rsPrepinace.Close()
            rsBudovy.Close()
            rsStat.Close()
            rsStatSuma.Close()
            rsZeme.Close()
            cn.Close()

            Select Case intVyberBudovu

                Case 12
                    Call subLog("STATISTICKÝ VÝKAZ - Zpracován statistický výkaz pro budovy 1 a 2", "", "")
                    Call subCopyToDiskGoogle()
                Case 3
                    Call subLog("STATISTICKÝ VÝKAZ - Zpracován statistický výkaz pro budovu 3", "", "")
                    Call subCopyToDiskGoogle()

            End Select



        Catch

            My.Forms.Statistika.ProgressBar1.Visible = False
            MsgBox(Err.Description, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
            Call subLog("STATISTICKÝ VÝKAZ - statistický výkaz nebyl zpracován", "", "")
            Call subCopyToDiskGoogle()
        End Try
    End Sub

    Private Function VratNazevZeme(ByVal strIDZeme As Integer)

        Dim strZeme As String = ""

        Dim cn As New ADODB.Connection
        Dim rsZeme As New ADODB.Recordset

        Dim strFilter As String = ""

        cn.Open(con)
        rsZeme.Open("regZeme", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        strFilter = "ID=" & strIDZeme
        rsZeme.Filter = strFilter

        strZeme = rsZeme.Fields("Zeme").Value

        rsZeme.Close()
        cn.Close()


        Return strZeme
    End Function

    Private Function VratNazevBudovy(ByVal strIDBudova As Integer)

        'Dim strBudova As String = ""

        Dim cn As New ADODB.Connection
        Dim rsBudova As New ADODB.Recordset

        Dim strFilter As String = ""

        cn.Open(con)
        rsBudova.Open("regBudovy", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        strFilter = "ID=" & strIDBudova
        rsBudova.Filter = strFilter

        strBudova = rsBudova.Fields("Budova").Value

        rsBudova.Close()
        cn.Close()


        Return strBudova
    End Function

    Public Sub subStatistickyVykazVyberUlozeni()

        Dim cn As New ADODB.Connection
        Dim rsStat As New ADODB.Recordset
        Dim rsObs As New ADODB.Recordset

        Dim strFilter As String = ""

        cn.Open(con)
        rsStat.Open("tblStatistika", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        Do While Not rsStat.BOF And Not rsStat.EOF
            strFilter = "ID=" & rsStat.Fields("ID_Obsazenost").Value
            rsObs.Filter = strFilter
            rsObs.Fields("StatistickyVykaz").Value = rsStat.Fields("StatistickyVykaz").Value
            rsObs.Update()

            rsStat.MoveNext()
        Loop

        rsStat.Close()
        rsObs.Close()
        cn.Close()


    End Sub

    Public Function vratMesic()

        Dim intMesic As Integer = 0
        Dim strMesic As String = ""

        intMesic = My.Forms.Statistika.ComboBoxMesic.Text

        Select Case intMesic
            Case 1
                strMesic = "leden " & My.Forms.Statistika.ComboBoxRok.Text
            Case 2
                strMesic = "únor " & My.Forms.Statistika.ComboBoxRok.Text
            Case 3
                strMesic = "březen " & My.Forms.Statistika.ComboBoxRok.Text
            Case 4
                strMesic = "duben " & My.Forms.Statistika.ComboBoxRok.Text

            Case 5
                strMesic = "květen " & My.Forms.Statistika.ComboBoxRok.Text
            Case 6
                strMesic = "červen " & My.Forms.Statistika.ComboBoxRok.Text
            Case 7
                strMesic = "červenec " & My.Forms.Statistika.ComboBoxRok.Text
            Case 8
                strMesic = "srpen " & My.Forms.Statistika.ComboBoxRok.Text

            Case 9
                strMesic = "září " & My.Forms.Statistika.ComboBoxRok.Text
            Case 10
                strMesic = "říjen " & My.Forms.Statistika.ComboBoxRok.Text
            Case 11
                strMesic = "listopad " & My.Forms.Statistika.ComboBoxRok.Text
            Case 12
                strMesic = "prosinec " & My.Forms.Statistika.ComboBoxRok.Text
        End Select

        Return strMesic

    End Function

End Module
