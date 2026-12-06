Imports System.Linq.Expressions

Module ModuleCalendar

    Public Class iCal

        Public Sub VygenerujICS(ByVal cesta As String)

            ''''''''''''''''''''''''''''''''''''''
            ' Pro kalendář Thunderbild
            ''''''''''''''''''''''''''''''''''''''

            Try

                Dim calendar As DDay.iCal.iCalendar = New DDay.iCal.iCalendar()

                Dim cn As New ADODB.Connection

                cn.Open(con)

                ' Nastavení přepínačů pro export dat
                Dim rsPrep As New ADODB.Recordset
                Dim strGoogle As Boolean
                Dim strThunderbild As Boolean
                Dim strAkceRestaurace As Boolean

                rsPrep.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

                strGoogle = rsPrep.Fields("CalendarGoogle").Value
                strThunderbild = rsPrep.Fields("CalendarThunderbild").Value
                strAkceRestaurace = rsPrep.Fields("AkceRestaurace").Value

                rsPrep.Close()

                ' Export do kalendáře
                Dim rsObj As New ADODB.Recordset
                Dim rsZak As New ADODB.Recordset
                Dim rsPla As New ADODB.Recordset

                Dim strFilter As String = ""

                Dim strPocetZaznamu As Integer = 0

                rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
                rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
                rsPla.Open("tblPlatbyZaUbytovaniSouhrn", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

                ' Filter podle stavu přepínače Akce v restauraci (zahrnout / nezahrnout) 
                If strAkceRestaurace = True Then
                    strFilter = "Zruseno=False AND Calendar=FALSE"
                Else
                    strFilter = "Zruseno=False AND Calendar=FALSE AND Ubytovani=True "
                End If

                rsObj.Filter = strFilter
                strPocetZaznamu = 0

                ' Počet vyfiltrovaných záznamů tblObjednavka
                Do While Not rsObj.EOF
                    strPocetZaznamu = strPocetZaznamu + 1
                    rsObj.MoveNext()
                Loop

                ' Export do kalendáře
                Dim strStart As String

                Dim strNazev As String = ""
                'Dim strPoznamka As String = ""
                Dim strPlatba As String = ""

                Dim strPocetNoci As Integer
                Dim strRok As Integer
                Dim strMesic As Integer
                Dim strDen As Integer
                Dim intPocetOsobUbyt As Integer = 0
                Dim strPocetOsobUbyt As String = ""
                Dim intPocetOsobAkce As Integer = 0
                Dim strPocetOsobAkce As String = ""
                Dim strZakPrJm As String
                Dim i As Integer = 1


                ' Cyklus, který zapíše položky do souboru ics

                If strPocetZaznamu > 0 Then
                    rsObj.MoveFirst()
                End If

                Do While i <= strPocetZaznamu

                    strStart = rsObj.Fields("DatumOd").Value
                    strRok = Year(strStart)
                    strMesic = Month(strStart)
                    strDen = Microsoft.VisualBasic.DateAndTime.Day(strStart)
                    strPocetNoci = rsObj.Fields("PocetNoci").Value + 1

                    If rsObj.Fields("AkceRestaurace").Value = True Then
                        If rsObj.Fields("Ubytovani").Value = False Then
                            If IsDBNull(rsObj.Fields("PocetOsobAkce").Value) Then
                                intPocetOsobAkce = 0
                            Else
                                intPocetOsobAkce = rsObj.Fields("PocetOsobAkce").Value
                            End If
                            intPocetOsobUbyt = 0
                        Else
                            If IsDBNull(rsObj.Fields("PocetOsobAkce").Value) Then
                                intPocetOsobAkce = 0
                            Else
                                intPocetOsobAkce = rsObj.Fields("PocetOsobAkce").Value
                            End If
                            intPocetOsobUbyt = rsObj.Fields("Dospeli").Value + rsObj.Fields("Deti_6_15").Value + rsObj.Fields("Deti_2_6").Value + rsObj.Fields("Deti_0_2").Value
                        End If
                    Else
                        intPocetOsobUbyt = rsObj.Fields("Dospeli").Value + rsObj.Fields("Deti_6_15").Value + rsObj.Fields("Deti_2_6").Value + rsObj.Fields("Deti_0_2").Value
                        intPocetOsobAkce = 0
                    End If

                    strFilter = "ID=" & rsObj.Fields("ID_Zakaznik").Value
                    rsZak.Filter = strFilter
                    strZakPrJm = rsZak.Fields("Prijmeni").Value & " " & rsZak.Fields("Jmeno").Value

                    Select Case intPocetOsobUbyt
                        Case 1
                            strPocetOsobUbyt = intPocetOsobUbyt & " osoba"
                        Case 2, 3, 4
                            strPocetOsobUbyt = intPocetOsobUbyt & " osoby"
                        Case Else
                            strPocetOsobUbyt = intPocetOsobUbyt & " osob"
                    End Select

                    Select Case intPocetOsobAkce
                        Case 1
                            strPocetOsobAkce = intPocetOsobAkce & " osoba"
                        Case 2, 3, 4
                            strPocetOsobAkce = intPocetOsobAkce & " osoby"
                        Case Else
                            strPocetOsobAkce = intPocetOsobAkce & " osob"
                    End Select

                    If Not IsDBNull(rsObj.Fields("Poznamka").Value) Then
                        strPoznamka = rsObj.Fields("Poznamka").Value
                    End If

                    If rsObj.Fields("AkceRestaurace").Value = True Then
                        If rsObj.Fields("Ubytovani").Value = False Then
                            strNazev = "REST: " & strZakPrJm & " - " & strPocetOsobAkce
                            strPlatba = ""
                        Else
                            strNazev = "UBYT+REST: " & strZakPrJm & " - akce: " & strPocetOsobAkce & " - ubyt: " & strPocetOsobUbyt

                            strFilter = "ID_Obj=" & rsObj.Fields("ID").Value
                            rsPla.Filter = strFilter

                            If Not rsPla.BOF And Not rsPla.EOF Then strPlatba = "Cena: " & rsPla.Fields("CelkemSDPHPoSleve").Value

                        End If
                    Else
                        strNazev = "UBYT: " & strZakPrJm & " - " & strPocetOsobUbyt

                        strFilter = "ID_Obj=" & rsObj.Fields("ID").Value
                        rsPla.Filter = strFilter

                        If Not rsPla.BOF And Not rsPla.EOF Then strPlatba = "Cena: " & rsPla.Fields("CelkemSDPHPoSleve").Value

                    End If

                    ZapisPolozky(calendar, strRok, strMesic, strDen, strPocetNoci, strNazev, strPlatba, strPoznamka)

                    rsObj.MoveNext()
                    i = i + 1

                Loop

                rsObj.Close()
                rsZak.Close()

                Dim serializer As DDay.iCal.Serialization.iCalendar.iCalendarSerializer = New DDay.iCal.Serialization.iCalendar.iCalendarSerializer()
                serializer.Serialize(calendar, cesta)

                ' Zápis do logů a msgbox
                If strThunderbild = True And strGoogle = False Then
                    MsgBox("Data pro kalendář Thunderbild byla úspěšně vygenerována.", 64, "Systémová zpráva")
                    strObj = My.Forms.Objednavka.IDTextBox.Text
                    strZak = ""
                    Call subLog("KALENDÁŘ: data pro kalendář Thunderbild byla úspěšně vygenerována", "", "")
                    Call subCopyToDiskGoogle()
                End If

                cn.Close()


            Catch ex As System.Exception

                strObj = ""
                strZak = ""
                Call subLog("KALENDÁŘ: Chyba - data pro kalendář Thunderbild nebyla vygenerována", "", "")
                Call subCopyToDiskGoogle()

                Dim strMessageError As String = “Chyba v modulu VygenerujICS.“ & vbCrLf & ex.Message
                Dim strCaption As String = "Systémová zpráva"
                System.Windows.Forms.MessageBox.Show(strMessageError, strCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)

            End Try

        End Sub

        Private Sub ZapisPolozky(ByVal calendar As DDay.iCal.iCalendar, ByVal strRok As Integer, ByVal strMesic As Integer, ByVal strDen As Integer, ByVal strPocetNoci As Integer, ByVal strNazev As String, ByVal strPoznamka As String, ByVal strPlatba As String)

            Try
                Dim evt As DDay.iCal.Event = calendar.Create(Of DDay.iCal.Event)()

                evt.Start = New DDay.iCal.iCalDateTime(strRok, strMesic, strDen, 8, 0, 0)
                'evt.End = evt.Start.AddHours(2) ' This also sets the duration
                'evt.DTStamp = evt.Start.AddDays(strPocetNoci)
                evt.End = evt.Start.AddDays(strPocetNoci)
                evt.IsAllDay = True
                evt.Summary = strNazev
                'evt.Location = "Místo penzion"
                evt.Description = strPlatba & vbCrLf & strPoznamka

            Catch ex As System.Exception

                strObj = ""
                strZak = ""
                Call subLog("KALENDÁŘ: Chyba v modulu Zápis položky", "", "")
                Call subCopyToDiskGoogle()

                Dim strMessageError As String = “Chyba v modulu ZapisPolozky.“ & vbCrLf & ex.Message
                Dim strCaption As String = "Systémová zpráva"
                System.Windows.Forms.MessageBox.Show(strMessageError, strCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)

            End Try

        End Sub

        Public Sub CalendarPrirustkovyIcs(ByVal cesta As String)

            ''''''''''''''''''''''''''''''''''''''
            ' Pro kalendář Google
            ''''''''''''''''''''''''''''''''''''''

            Try

                Dim calendar As DDay.iCal.iCalendar = New DDay.iCal.iCalendar()

                Dim cn As New ADODB.Connection

                cn.Open(con)

                ' Nastavení přepínačů pro export dat
                Dim rsPrep As New ADODB.Recordset
                Dim strGoogle As Boolean
                Dim strThunderbild As Boolean
                Dim strAkceRestaurace As Boolean

                rsPrep.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

                ' Kalendář pro Google generovat / negenerovat
                strGoogle = rsPrep.Fields("CalendarPrirustkovy").Value

                ' Kalendář pro Thunderbild generovat / negenerovat
                strThunderbild = rsPrep.Fields("CalendarSouhrnny").Value

                ' Akce v restauraci do exportu  zahrnout / nezahrnout 
                strAkceRestaurace = rsPrep.Fields("AkceRestaurace").Value

                rsPrep.Close()

                ' Export do kalendáře
                Dim rsObj As New ADODB.Recordset
                Dim rsZak As New ADODB.Recordset
                Dim rsPla As New ADODB.Recordset

                'Dim strDate As String
                Dim strFilter As String = ""
                Dim strPocetZaznamu As Integer = 0



                rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
                rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
                rsPla.Open("tblPlatbyZaUbytovaniSouhrn", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

                ' Filter podle stavu přepínače Akce v restauraci (zahrnout / nezahrnout) 
                If strAkceRestaurace = True Then
                    strFilter = "Zruseno=False AND Calendar=False"
                Else
                    strFilter = "Zruseno=False AND Calendar=False AND Ubytovani=True"
                End If

                rsObj.Filter = strFilter

                strPocetZaznamu = 0

                ' Počet vybraných záznamů
                Do While Not rsObj.EOF
                    strPocetZaznamu = strPocetZaznamu + 1
                    rsObj.MoveNext()
                Loop

                Dim strStart As String

                Dim strNazev As String = ""
                'Dim strPoznamka As String = ""
                Dim strPlatba As String

                Dim strPocetNoci As Integer = 0
                Dim strRok As Integer = "2014"
                Dim strMesic As Integer = "01"
                Dim strDen As Integer = "01"
                Dim intPocetOsobUbyt As Integer = 0
                Dim strPocetOsobUbyt As String = ""
                Dim intPocetOsobAkce As Integer = 0
                Dim strPocetOsobAkce As String = ""
                Dim strZakPrJm As String = ""
                Dim strOsoba As String = ""
                Dim i As Integer = 1


                ' Export do kalendáře
                ''''''''''''''''''''''''''''''''''''''''''''''''''''''
                If strPocetZaznamu > 0 Then

                    rsObj.MoveFirst()

                    Do While i <= strPocetZaznamu
                        strStart = rsObj.Fields("DatumOd").Value
                        strRok = Year(strStart)
                        strMesic = Month(strStart)
                        strDen = Microsoft.VisualBasic.DateAndTime.Day(strStart)
                        strPocetNoci = rsObj.Fields("PocetNoci").Value + 1

                        If rsObj.Fields("AkceRestaurace").Value = True Then
                            If rsObj.Fields("Ubytovani").Value = False Then
                                If IsDBNull(rsObj.Fields("PocetOsobAkce").Value) Then
                                    intPocetOsobAkce = 0
                                Else
                                    intPocetOsobAkce = rsObj.Fields("PocetOsobAkce").Value
                                End If
                                intPocetOsobUbyt = 0
                            Else
                                If IsDBNull(rsObj.Fields("PocetOsobAkce").Value) Then
                                    intPocetOsobAkce = 0
                                Else
                                    intPocetOsobAkce = rsObj.Fields("PocetOsobAkce").Value
                                End If
                                intPocetOsobUbyt = rsObj.Fields("Dospeli").Value + rsObj.Fields("Deti_6_15").Value + rsObj.Fields("Deti_2_6").Value + rsObj.Fields("Deti_0_2").Value
                            End If
                        Else
                            intPocetOsobUbyt = rsObj.Fields("Dospeli").Value + rsObj.Fields("Deti_6_15").Value + rsObj.Fields("Deti_2_6").Value + rsObj.Fields("Deti_0_2").Value
                            intPocetOsobAkce = 0
                        End If

                        strFilter = "ID=" & rsObj.Fields("ID_Zakaznik").Value
                        rsZak.Filter = strFilter
                        strZakPrJm = rsZak.Fields("Prijmeni").Value & " " & rsZak.Fields("Jmeno").Value

                        Select Case intPocetOsobUbyt
                            Case 1
                                strPocetOsobUbyt = intPocetOsobUbyt & " osoba"
                            Case 2, 3, 4
                                strPocetOsobUbyt = intPocetOsobUbyt & " osoby"
                            Case Else
                                strPocetOsobUbyt = intPocetOsobUbyt & " osob"
                        End Select

                        Select Case intPocetOsobAkce
                            Case 1
                                strPocetOsobAkce = intPocetOsobAkce & " osoba"
                            Case 2, 3, 4
                                strPocetOsobAkce = intPocetOsobAkce & " osoby"
                            Case Else
                                strPocetOsobAkce = intPocetOsobAkce & " osob"
                        End Select

                        If rsObj.Fields("AkceRestaurace").Value = True Then
                            If rsObj.Fields("Ubytovani").Value = False Then
                                strNazev = "REST: " & strZakPrJm & " - " & strPocetOsobAkce
                                strPlatba = ""
                            Else
                                strNazev = "UBYT+REST: " & strZakPrJm & " - akce: " & strPocetOsobAkce & " - ubyt: " & strPocetOsobUbyt

                                strFilter = "ID_Obj=" & rsObj.Fields("ID").Value
                                rsPla.Filter = strFilter
                                If Not rsPla.BOF And Not rsPla.EOF Then strPlatba = "Cena: " & rsPla.Fields("CelkemSDPHPoSleve").Value

                            End If
                        Else
                            strNazev = "UBYT: " & strZakPrJm & " - " & strPocetOsobUbyt

                            strFilter = "ID_Obj=" & rsObj.Fields("ID").Value
                            rsPla.Filter = strFilter
                            If Not rsPla.BOF And Not rsPla.EOF Then strPlatba = "Cena: " & rsPla.Fields("CelkemSDPHPoSleve").Value
                        End If


                        If Not IsDBNull(rsObj.Fields("Poznamka").Value) Then
                            strPoznamka = rsObj.Fields("Poznamka").Value
                        End If

                        ZapisPolozky(calendar, strRok, strMesic, strDen, strPocetNoci, strNazev, strPlatba, strPoznamka)

                        ' V tblObjednavky změní položku Calendar=True
                        rsObj.Fields("Calendar").Value = True
                        rsObj.Update()

                        rsObj.MoveNext()
                        i = i + 1
                    Loop

                End If

                rsObj.Close()
                rsZak.Close()

                Dim serializer As DDay.iCal.Serialization.iCalendar.iCalendarSerializer = New DDay.iCal.Serialization.iCalendar.iCalendarSerializer()
                serializer.Serialize(calendar, cesta)

                ' Nastavení textu
                Dim strTextMsg As String
                Select Case strPocetZaznamu
                    Case 1
                        strTextMsg = "Exportován 1 záznam."
                    Case 2, 3, 4
                        strTextMsg = "Exportovány " & strPocetZaznamu & " záznamy."
                    Case Else
                        strTextMsg = "Exportováno " & strPocetZaznamu & " záznamů."
                End Select

                ' Nastavení odpovědní zprávy a zápisu do logů
                If strPocetZaznamu = 0 Then
                    MsgBox("PŘÍRŮSTKOVÝ KALENDÁŘ" & vbCrLf & "Není žádný záznam pro export do přírůstkového kalendáře.", 48, "Systémová zpráva")
                Else
                    MsgBox("PŘÍRŮSTKOVÝ KALENDÁŘ" & vbCrLf & "Data pro přírůstkový kalendář byla úspěšně vygenerován." & vbCrLf & strTextMsg, 64, "Systémová zpráva")
                    strObj = ""
                    strZak = ""
                    Call subLog("EXPORT do přírůstkového kalendáře, exportováno " & strPocetZaznamu & " záznamů", "", "")
                    Call subCopyToDiskGoogle()
                End If

                cn.Close()


            Catch ex As System.Exception

                strObj = ""
                strZak = ""
                Call subLog("KALENDÁŘ: Chyba - data pro kalendář Google nebyla vygenerována", "", "")
                Call subCopyToDiskGoogle()

                Dim strMessageError As String = “Chyba v modulu CalendarPrirustkovyICS.“ & vbCrLf & ex.Message
                Dim strCaption As String = "Systémová zpráva"
                System.Windows.Forms.MessageBox.Show(strMessageError, strCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)

            End Try

        End Sub

        Public Sub SouhrnnyIcs(ByVal cesta As String)

            ''''''''''''''''''''''''''''''''''''''
            ' Souhrnný kalendář
            ''''''''''''''''''''''''''''''''''''''
            Try

                Dim calendar As DDay.iCal.iCalendar = New DDay.iCal.iCalendar()

                Dim cn As New ADODB.Connection

                cn.Open(con)

                ' Nastavení přepínačů pro export dat
                Dim rsPrep As New ADODB.Recordset
                Dim strGoogle As Boolean
                Dim strThunderbild As Boolean
                Dim strAkceRestaurace As Boolean
                Dim strDatum As Date

                rsPrep.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

                ' Kalendář pro Google generovat / negenerovat
                strGoogle = rsPrep.Fields("CalendarPrirustkovy").Value

                ' Kalendář pro Thunderbild generovat / negenerovat
                strThunderbild = rsPrep.Fields("CalendarSouhrnny").Value

                ' Akce v restauraci do exportu  zahrnout / nezahrnout 
                strAkceRestaurace = rsPrep.Fields("AkceRestaurace").Value

                rsPrep.Close()

                ' Export do kalendáře
                Dim rsObj As New ADODB.Recordset
                Dim rsZak As New ADODB.Recordset
                Dim rsPla As New ADODB.Recordset
                Dim rsUK As New ADODB.Recordset

                Dim strFilter As String = ""
                Dim strPocetZaznamu As Integer = 0

                rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
                rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
                rsPla.Open("tblPlatbyZaUbytovaniSouhrn", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
                rsUK.Open("tblUbytovaciKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

                ' Dnešní datum a tři měsíce zpátky
                strDatum = Today
                'strDatum = strDatum.AddMonths(-3)

                ' Filter podle stavu přepínače Akce v restauraci (zahrnout / nezahrnout) 
                If strAkceRestaurace = True Then
                    strFilter = "(Ubytovani=True AND Zruseno=False AND DatumDo>=#" & strDatum & "#)" & " OR " & "(AkceRestaurace=True AND Zruseno=False AND DatumDo>=#" & strDatum & "#)"
                Else
                    strFilter = "Ubytovani=True AND Zruseno=False AND DatumDo>=#" & strDatum & "#"
                End If

                rsObj.Filter = strFilter

                strPocetZaznamu = 0

                strPocetZaznamu = rsObj.RecordCount

                Dim strStart As String

                Dim strNazev As String = ""
                'Dim strPoznamka As String = ""
                Dim strPlatba As String = ""

                Dim strPocetNoci As Integer = 0
                Dim strRok As Integer = "2014"
                Dim strMesic As Integer = "01"
                Dim strDen As Integer = "01"
                Dim intPocetOsobUbyt As Integer = 0
                Dim strPocetOsobUbyt As String = ""
                Dim intPocetOsobAkce As Integer = 0
                Dim strPocetOsobAkce As String = ""
                Dim strZakPrJm As String = ""
                Dim strOsoba As String = ""
                Dim strSvatba As String = ""
                Dim strOslava As String = ""
                Dim strNajem As String = ""
                Dim i As Integer = 1


                ' Export do kalendáře
                ''''''''''''''''''''''''''''''''''''''''''''''''''''''
                If strPocetZaznamu > 0 Then

                    rsObj.MoveFirst()

                    Do While i <= strPocetZaznamu
                        strStart = rsObj.Fields("DatumOd").Value
                        strRok = Year(strStart)
                        strMesic = Month(strStart)
                        strDen = Microsoft.VisualBasic.DateAndTime.Day(strStart)
                        strPocetNoci = rsObj.Fields("PocetNoci").Value + 1

                        If rsObj.Fields("SvatbaVMiste").Value = True Then
                            strSvatba = ", svatba v místě"
                        Else
                            If rsObj.Fields("Svatba").Value = True Then
                                strSvatba = ", svatba"
                            Else
                                strSvatba = ""
                            End If
                        End If

                        If rsObj.Fields("Oslava").Value = True Then
                            strOslava = ", oslava"
                        Else
                            strOslava = ""
                        End If

                        If rsObj.Fields("Najem").Value = True Then
                            strNajem = ", pronájem celého objektu"
                        Else
                            strNajem = ""
                        End If

                        If rsObj.Fields("AkceRestaurace").Value = True Then
                            If rsObj.Fields("Ubytovani").Value = False Then
                                If IsDBNull(rsObj.Fields("PocetOsobAkce").Value) Then
                                    intPocetOsobAkce = 0
                                Else
                                    intPocetOsobAkce = rsObj.Fields("PocetOsobAkce").Value
                                End If
                                intPocetOsobUbyt = 0
                            Else
                                If IsDBNull(rsObj.Fields("PocetOsobAkce").Value) Then
                                    intPocetOsobAkce = 0
                                Else
                                    intPocetOsobAkce = rsObj.Fields("PocetOsobAkce").Value
                                End If
                                intPocetOsobUbyt = rsObj.Fields("Dospeli").Value + rsObj.Fields("Deti_6_15").Value + rsObj.Fields("Deti_2_6").Value + rsObj.Fields("Deti_0_2").Value
                            End If
                        Else
                            intPocetOsobUbyt = rsObj.Fields("Dospeli").Value + rsObj.Fields("Deti_6_15").Value + rsObj.Fields("Deti_2_6").Value + rsObj.Fields("Deti_0_2").Value
                            intPocetOsobAkce = 0
                        End If

                        strFilter = "ID=" & rsObj.Fields("ID_Zakaznik").Value
                        rsZak.Filter = strFilter
                        strZakPrJm = rsZak.Fields("Prijmeni").Value & " " & rsZak.Fields("Jmeno").Value

                        Select Case intPocetOsobUbyt
                            Case 1
                                strPocetOsobUbyt = intPocetOsobUbyt & " osoba"
                            Case 2, 3, 4
                                strPocetOsobUbyt = intPocetOsobUbyt & " osoby"
                            Case Else
                                strPocetOsobUbyt = intPocetOsobUbyt & " osob"
                        End Select

                        Select Case intPocetOsobAkce
                            Case 1
                                strPocetOsobAkce = intPocetOsobAkce & " osoba"
                            Case 2, 3, 4
                                strPocetOsobAkce = intPocetOsobAkce & " osoby"
                            Case Else
                                strPocetOsobAkce = intPocetOsobAkce & " osob"
                        End Select

                        ' Doplnění budovy
                        strFilter = "ID_Objednavka=" & rsObj.Fields("ID").Value
                        Dim strBudova As String = ""
                        rsUK.Filter = strFilter

                        If rsUK.RecordCount > 0 Then
                            rsUK.MoveFirst()

                            Do While Not rsUK.BOF And Not rsUK.EOF

                                If rsUK.Fields("ID_Budova").Value = 1 Or rsUK.Fields("ID_Budova").Value = 2 Then
                                    If strBudova.Contains("1") = False Then strBudova = strBudova & "1"
                                End If

                                If rsUK.Fields("ID_Budova").Value = 3 Then
                                    If strBudova.Contains("3") = False Then strBudova = strBudova & "3"
                                End If

                                rsUK.MoveNext()

                            Loop
                        End If


                        If rsObj.Fields("AkceRestaurace").Value = True Then
                            If rsObj.Fields("Ubytovani").Value = False Then
                                strNazev = "REST: " & strZakPrJm & " - " & strPocetOsobAkce & strSvatba & strOslava & strNajem
                                strPlatba = ""
                            Else
                                If strBudova = "" Then
                                    strNazev = "UBYT+REST: " & strZakPrJm & " - akce: " & strPocetOsobAkce & " - ubyt: " & strPocetOsobUbyt & strSvatba & strOslava & strNajem
                                Else
                                    strNazev = "UBYT_" & strBudova & "+REST: " & strZakPrJm & " - akce: " & strPocetOsobAkce & " - ubyt: " & strPocetOsobUbyt & strSvatba & strOslava & strNajem
                                End If

                                strFilter = "ID_Obj=" & rsObj.Fields("ID").Value
                                rsPla.Filter = strFilter
                                If Not rsPla.BOF And Not rsPla.EOF Then strPlatba = "Cena: " & rsPla.Fields("CelkemSDPHPoSleve").Value
                            End If

                        Else

                            If strBudova = "" Then
                                strNazev = "UBYT: " & strZakPrJm & " - " & strPocetOsobUbyt
                            Else
                                strNazev = "UBYT_" & strBudova & " : " & strZakPrJm & " - " & strPocetOsobUbyt
                            End If

                            strFilter = "ID_Obj=" & rsObj.Fields("ID").Value
                            rsPla.Filter = strFilter
                            If Not rsPla.BOF And Not rsPla.EOF Then strPlatba = "Cena: " & rsPla.Fields("CelkemSDPHPoSleve").Value

                            End If

                            If Not IsDBNull(rsObj.Fields("Poznamka").Value) Then
                            strPoznamka = rsObj.Fields("Poznamka").Value
                        End If

                        ZapisPolozky(calendar, strRok, strMesic, strDen, strPocetNoci, strNazev, strPoznamka, strPlatba)

                        ' V tblObjednavky změní položku Calendar=True
                        rsObj.Fields("Calendar").Value = True
                        rsObj.Update()

                        rsObj.MoveNext()
                        i = i + 1
                    Loop

                End If

                rsObj.Close()
                rsZak.Close()
                rsUK.Close()

                Dim serializer As DDay.iCal.Serialization.iCalendar.iCalendarSerializer = New DDay.iCal.Serialization.iCalendar.iCalendarSerializer()
                serializer.Serialize(calendar, cesta)

                ' Nastavení textu
                Dim strTextMsg As String
                Select Case strPocetZaznamu
                    Case 1
                        strTextMsg = "Exportován 1 záznam."
                    Case 2, 3, 4
                        strTextMsg = "Exportovány " & strPocetZaznamu & " záznamy."
                    Case Else
                        strTextMsg = "Exportováno " & strPocetZaznamu & " záznamů."
                End Select

                ' Nastavení odpovědní zprávy a zápisu do logů (při manuálním nebo automatickém exportu)
                If strPocetZaznamu = 0 Then
                    MsgBox("SOUHRNNÝ KALENDÁŘ" & vbCrLf & "Není žádný záznam pro export do souhrnného kalendáře.", 48, "Systémová zpráva")
                Else
                    strObj = ""
                    strZak = ""

                    ' FALSE je manuálně, TRUE je automaticky (při ukončení programu)
                    If strCalendarAutoOrMan = False Then
                        MsgBox("SOUHRNNÝ KALENDÁŘ" & vbCrLf & "Data pro souhrnný kalendář byla úspěšně vygenerována." & vbCrLf & strTextMsg, 64, "Systémová zpráva")
                        Call subLog("EXPORT do souhrnného kalendáře, exportováno " & strPocetZaznamu & " záznamů", "", "")
                        Call subCopyToDiskGoogle()
                    Else
                        'My.Forms.FormExit.LabelCalendar.Text = strTextMsg
                        Call subLog("AUTOMATICKÝ EXPORT do kalendáře, exportováno " & strPocetZaznamu & " záznamů", "", "")
                        Call subCopyToDiskGoogle()
                    End If
                End If

                cn.Close()


            Catch ex As System.Exception

                strObj = ""
                strZak = ""
                Call subLog("KALENDÁŘ: Chyba - data pro souhrnný kalendář nebyla vygenerována", "", "")
                Call subCopyToDiskGoogle()
                Dim strMessageError As String = “Chyba v modulu SouhrnnyICS.“ & vbCrLf & ex.Message
                Dim strCaption As String = "Systémová zpráva"
                System.Windows.Forms.MessageBox.Show(strMessageError, strCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)

            End Try

        End Sub

    End Class

    Public Sub myCalendar()

        ''''''''''''''''''''''''''''''''''''''''''''''''''''
        ' Generování zápisu do kalendáře .ics
        ''''''''''''''''''''''''''''''''''''''''''''''''''''
        Try

            Dim cn As New ADODB.Connection
            Dim rsPrep As New ADODB.Recordset

            Dim strPrirustkovyCalendar As Boolean
            Dim strSouhrnnyCalendar As Boolean

            ''''''''''''''''''''''''''''''''''''''''''''''
            ' Otestování přepínačů pro výběr kalendář
            ''''''''''''''''''''''''''''''''''''''''''''''
            cn.Open(con)
            rsPrep.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            strPrirustkovyCalendar = rsPrep.Fields("CalendarPrirustkovy").Value
            strSouhrnnyCalendar = rsPrep.Fields("CalendarSouhrnny").Value

            rsPrep.Close()
            cn.Close()


            If strPrirustkovyCalendar = False And strSouhrnnyCalendar = False Then
                MsgBox("Není vybrán žádný kalendář pro export dat." & vbCrLf & "Data nebudou eportována.", MsgBoxStyle.Information, "Systémová zpráva")
                Exit Sub
            End If

            If MsgBox("Opravdu chcete vygenerovat data do kalendáře?", 36, "Systémová zpráva") = vbNo Then
                Exit Sub
            End If

            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' Kontrola existence složky Calendar, případně její vytvoření
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            strSlozkaUser = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
            Dim strSlozkaCalendar As String = System.IO.Path.Combine(strSlozkaUser, "Calendar")
            strCestaSlozkaCalendarSouhrnny = System.IO.Path.Combine(strSlozkaUser, strNazevSlozkyProKalendar)

            If Not System.IO.Directory.Exists(strSlozkaCalendar) Then
                System.IO.Directory.CreateDirectory(strSlozkaCalendar)
            End If

            ''''''''''''''''''''''''''''''''''''''''''''''
            ' Vygenerování souborů pro export do kalendáře
            ''''''''''''''''''''''''''''''''''''''''''''''
            Dim kalendar As iCal = New iCal

            If strSouhrnnyCalendar = True Then
                kalendar.SouhrnnyIcs(strCestaSlozkaCalendarSouhrnny & "\Penzion.ics")
            End If

            If strPrirustkovyCalendar = True Then
                kalendar.CalendarPrirustkovyIcs(strSlozkaCalendar & "\CalendarPrirustkovy.ics")
            End If

        Catch ex As System.Exception

            Dim strMessageError As String = “Chyba v modulu myCalendar.“ & vbCrLf & ex.Message
            Dim strCaption As String = "Systémová zpráva"
            System.Windows.Forms.MessageBox.Show(strMessageError, strCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Sub

    Public Sub endCalendar()

        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        ' Automatické generování zápisu do kalendáře .ics při ukončení programu
        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        Try
            Dim cn As New ADODB.Connection
            Dim rsPrep As New ADODB.Recordset

            Dim strCalendarAuto As Boolean

            ' Proměnná strZmenaDat určuje, zda byla změněna data nebo jenom prohlížena

            ''''''''''''''''''''''''''''''''''''''''''''''
            ' Otestování přepínačů pro výběr kalendář
            ''''''''''''''''''''''''''''''''''''''''''''''
            cn.Open(con)
            rsPrep.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            strCalendarAuto = rsPrep.Fields("CalendarAuto").Value

            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' Kontrola existence složky Calendar, případně její vytvoření
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            'strNazevSlozkyProKalendar = rsPrep.Fields("SlozkaKalendare").Value
            strSlozkaUser = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
            strCestaSlozkaCalendarSouhrnny = System.IO.Path.Combine(strSlozkaUser, strNazevSlozkyProKalendar)
            'strSlozkaCalendarSouhrnny = System.IO.Path.Combine(strSlozkaUser, "Disk Google\Penzion")

            If Not System.IO.Directory.Exists(strCestaSlozkaCalendarSouhrnny) Then
                'System.IO.Directory.CreateDirectory(strSlozkaCalendar)
                MsgBox("Neexistuje složka " & strNazevSlozkyProKalendar & "." & vbCrLf & "Výstup do kalendáře nebude generován!", MsgBoxStyle.Critical, "Systémová zpráva")
                'MsgBox("Neexistuje složka Disk Google\Penzion." & vbCrLf & "Výstup do kalendáře nebude generován!", MsgBoxStyle.Critical, "Systémová zpráva")
                Exit Sub
            End If

            ''''''''''''''''''''''''''''''''''''''''''''''
            ' Vygenerování souborů pro export do kalendáře
            ''''''''''''''''''''''''''''''''''''''''''''''
            Dim kalendar As iCal = New iCal

            If strCalendarAuto = True And strZmenaDat = True Then
                kalendar.SouhrnnyIcs(strCestaSlozkaCalendarSouhrnny & "\Penzion.ics")
            End If

            rsPrep.Close()
            cn.Close()


        Catch ex As System.Exception

            Dim strMessageError As String = “Chyba v ModuleCalendar_endCalendar.“ & vbCrLf & ex.Message
            Dim strCaption As String = "Systémová zpráva"
            System.Windows.Forms.MessageBox.Show(strMessageError, strCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Sub


End Module
