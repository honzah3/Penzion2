Public Class UbytovaciKnihaKontrola

    Private Sub UbytovaciKnihaObjednavkaVyber_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        'Call subCopyFromDiskGoogle()
        'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.qryObjednavkaVyberUbytKniha'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.QryObjednavkaVyberUbytKnihaTableAdapter.Fill(Me.DataPenzionDataSet.qryObjednavkaVyberUbytKniha)

        Dim strDateOd As String = Format(DOd, "MM/dd/yyyy")
        Dim strDateDo As String = Format(DDo, "MM/dd/yyyy")

        Dim strFilter As String = "((" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumOd<=#" & strDateDo & "# AND " & "DatumDo>=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateDo & "#))"

        'If strVyber = 0 Then

        ' Kontrola zda je pro každou objednávku zápis v tabulce obsazenosti pokojů, pokud ne, zobrazí se hláška
        'Call subKontrolaZaznamuObsazenost(strID_Objednavka, strDateOd, strDateDo)



        Select Case strProvozovna

            Case 0
                strFilter = strFilter & " AND ID_Budova<3"

            Case 1
                strFilter = strFilter & " AND ID_Budova=3"

            Case Else

        End Select

        'End If

        strFilter = strFilter & " AND Zruseno=False AND Ubytovani=True"

        Dim source1 As New BindingSource
        source1.DataSource = Me.QryObjednavkaVyberUbytKnihaBindingSource
        Me.QryObjednavkaVyberUbytKnihaDataGridView.DataSource = source1
        Me.QryObjednavkaVyberUbytKnihaBindingNavigator.BindingSource = source1
        source1.Filter = strFilter

        Select Case strProvozovna
            Case 0
                Me.Text = "Výběr pro Ubytovací knihu - Penzion a restaurace 35-36, období " & DOd & " - " & DDo
            Case 1
                Text = "Výběr pro Ubytovací knihu - Penzion 37, období " & DOd & " - " & DDo
            Case Else
                Text = "Výběr z Ubytovací knihy pro Statistický výkaz, období " & DOd & " - " & DDo
        End Select

        'If strVyber = 1 Then
        '    Me.Text = "Výběr pro Ubytovací knihu - Penzion a restaurace 35-37, období " & DOd & " - " & DDo
        'End If

        LabelPink.Visible = False
        TextBoxPink.Visible = False


        ' Zapsání položky Vyber do Objednávek
        Dim PocetRadku As Integer = source1.Count

        If PocetRadku > 0 Then
            Dim cn As New ADODB.Connection
            Dim rsObj As New ADODB.Recordset

            cn.Open(con)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            For i As Integer = 1 To PocetRadku

                ' Zapíše do Objednávek hodnotu z Gridu do tabulky tblObjednavka, sloupec VyberProUbytKnihu
                Me.QryObjednavkaVyberUbytKnihaDataGridView.CurrentCell = Me.QryObjednavkaVyberUbytKnihaDataGridView(8, i - 1)

                strID_Objednavka = Me.QryObjednavkaVyberUbytKnihaDataGridView(0, i - 1).Value
                Dim boolVyber As Boolean = Me.QryObjednavkaVyberUbytKnihaDataGridView(8, i - 1).Value

                'Dim strFilter As String = "ID=" & strID_Objednavka
                strFilter = "ID=" & strID_Objednavka
                rsObj.Filter = strFilter
                Dim strRecordCount As Integer = rsObj.RecordCount

                If strRecordCount > 0 Then
                    rsObj.Fields("VyberProUbytKnihu").Value = boolVyber
                    rsObj.Update()
                End If

            Next i

            rsObj.Close()
            cn.Close()

        End If

        ' Skok na sloupec 8
        If source1.Count > 0 Then
            Me.QryObjednavkaVyberUbytKnihaDataGridView.CurrentCell = Me.QryObjednavkaVyberUbytKnihaDataGridView(8, 0)
        End If

    End Sub

    Private Sub UbytovaciKnihaObjednavkaVyber_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Try
            Me.Validate()
            Me.QryObjednavkaVyberUbytKnihaBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        Catch ex As Exception
            MsgBox("Data nebyla uložena." & vbCrLf & ex.Message, MsgBoxStyle.Critical, "UbytovaciKniha_FormClosing")
        End Try

    End Sub

    Private Sub UbytovaciKnihaObjednavkaVyber_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        'Call subCopyToDiskGoogle()
        My.Forms.UbytovaciKnihaNastaveni.Show()

    End Sub

    Private Sub QryObjednavkaVyberUbytKnihaDataGridView_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles QryObjednavkaVyberUbytKnihaDataGridView.CellValueChanged

        Try
            If e.ColumnIndex = 8 And e.RowIndex >= 0 Then

                strID_Objednavka = Me.QryObjednavkaVyberUbytKnihaDataGridView(0, e.RowIndex).Value
                Dim boolVyber As Boolean = Me.QryObjednavkaVyberUbytKnihaDataGridView(8, e.RowIndex).Value

                Dim cn As New ADODB.Connection
                Dim rsObj As New ADODB.Recordset

                Dim strRecordCount As Integer = 0

                cn.Open(con)
                rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

                Dim strFilter As String = "ID=" & strID_Objednavka
                rsObj.Filter = strFilter
                rsObj.Fields("VyberProUbytKnihu").Value = boolVyber
                rsObj.Update()

                rsObj.Close()
                cn.Close()

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "UbytovaciKnihaObjednavkaVyber_CellValueChanged")

        End Try

    End Sub

    Private Sub QryObjednavkaVyberUbytKnihaDataGridView_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles QryObjednavkaVyberUbytKnihaDataGridView.CellFormatting

        ' OBARVENÍ BUŇKY S ROZDÍLNÝM POČTEM NOCÍ

        ' Výpočet počtu nocí
        Dim strPocetNociProColor As Integer = 0
        Dim ts As TimeSpan
        Dim dt1 As DateTime
        Dim dt2 As DateTime

        If Me.QryObjednavkaVyberUbytKnihaDataGridView(1, e.RowIndex).Value < datUbytKnihaOd Then
            dt1 = Me.QryObjednavkaVyberUbytKnihaDataGridView(2, e.RowIndex).Value
            dt2 = datUbytKnihaOd
        End If

        If Me.QryObjednavkaVyberUbytKnihaDataGridView(2, e.RowIndex).Value > datUbytKnihaDo Then
            dt1 = datUbytKnihaDo
            dt2 = Me.QryObjednavkaVyberUbytKnihaDataGridView(1, e.RowIndex).Value
        End If

        If dt1 <> #12:00:00# And dt2 > #12:00:00# Then
            ts = (dt1 - dt2)
            strPocetNociProColor = ts.TotalDays + 1
        Else
            strPocetNociProColor = 0
        End If

        ' Obarvení řádku
        Dim row As DataGridViewRow = Me.QryObjednavkaVyberUbytKnihaDataGridView.Rows(e.RowIndex)
        With row

            If e.ColumnIndex = 6 Then
                If strPocetNociProColor > 0 Then
                    e.CellStyle.BackColor = Color.Pink
                    LabelPink.Visible = True
                    TextBoxPink.Visible = True
                    TextBoxBlue.Visible = True
                End If
            End If

        End With

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub ButtonTisk_Click(sender As Object, e As EventArgs) Handles ButtonTisk.Click

        PrintPoplatek = 2
        My.Forms.PrintUbytovaciKnihaKontrola.Show()
        Me.Hide()

    End Sub

    Private Sub QryObjednavkaVyberUbytKnihaBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles QryObjednavkaVyberUbytKnihaBindingNavigatorSaveItem.Click

        Try
            Me.Validate()
            Me.QryObjednavkaVyberUbytKnihaBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As Exception
            MsgBox("Záznam nebyl uložen!!!" & vbCrLf & ex.Message, MsgBoxStyle.Critical, "BindingNavigator_SaveItem")
        End Try

    End Sub

    Private Sub ButtonPouzeVybrane_Click(sender As Object, e As EventArgs) Handles ButtonPouzeVybrane.Click
        Try
            Dim source1 As New BindingSource
            'Dim strFilter As String
            Dim strDateOd As String = Format(DOd, "MM/dd/yyyy")
            Dim strDateDo As String = Format(DDo, "MM/dd/yyyy")

            source1.DataSource = (Me.QryObjednavkaVyberUbytKnihaBindingSource)


            Dim strFilter As String = "((" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumOd<=#" & strDateDo & "# AND " & "DatumDo>=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateDo & "#))"

            strFilter = strFilter & " AND VyberProUbytKnihu=True"

            'If strVyber = 0 Then
            If strProvozovna = "1" Then
                    strFilter = strFilter & " AND ID_Budova=3"
                Else
                    strFilter = strFilter & " AND ID_Budova<3"
                End If
            'End If

            strFilter = strFilter & " AND Zruseno=False AND Ubytovani=True"



            source1.Filter = strFilter

            Me.QryObjednavkaVyberUbytKnihaDataGridView.DataSource = source1
            Me.QryObjednavkaVyberUbytKnihaBindingNavigator.BindingSource = source1

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "UbytovaciKnihaKontrola - ButtonPouzeVybrane")
        End Try

    End Sub

    Private Sub ButtonPouzeNevybrane_Click(sender As Object, e As EventArgs) Handles ButtonPouzeNevybrane.Click
        Try
            Dim source1 As New BindingSource
            'Dim strFilter As String
            Dim strDateOd As String = Format(DOd, "MM/dd/yyyy")
            Dim strDateDo As String = Format(DDo, "MM/dd/yyyy")

            source1.DataSource = (Me.QryObjednavkaVyberUbytKnihaBindingSource)


            Dim strFilter As String = "((" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumOd<=#" & strDateDo & "# AND " & "DatumDo>=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateDo & "#))"

            strFilter = strFilter & "AND VyberProUbytKnihu = False"

            'If strVyber = 0 Then
            If strProvozovna = "1" Then
                    strFilter = strFilter & " AND ID_Budova=3"
                Else
                    strFilter = strFilter & " AND ID_Budova<3"
                End If
            'End If

            strFilter = strFilter & " AND Zruseno=False AND Ubytovani=True"


            source1.Filter = strFilter

            Me.QryObjednavkaVyberUbytKnihaDataGridView.DataSource = source1
            Me.QryObjednavkaVyberUbytKnihaBindingNavigator.BindingSource = source1

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "UbytovaciKnihaKontrola - ButtonPouzeNevybrane")
        End Try

    End Sub

    Private Sub ButtonVse_Click(sender As Object, e As EventArgs) Handles ButtonVse.Click

        Try

            Dim source1 As New BindingSource
            'Dim strFilter As String
            Dim strDateOd As String = Format(DOd, "MM/dd/yyyy")
            Dim strDateDo As String = Format(DDo, "MM/dd/yyyy")

            source1.DataSource = (Me.QryObjednavkaVyberUbytKnihaBindingSource)

            'strFilter = "VyberProUbytKnihu = TRUE OR VyberProUbytKnihu = FALSE"


            Dim strFilter As String = "((" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                        & " OR " _
                        & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                        & " OR " _
                        & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumOd<=#" & strDateDo & "# AND " & "DatumDo>=#" & strDateDo & "#)" _
                        & " OR " _
                        & "(" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateDo & "#))"

            'If strVyber = 0 Then
            If strProvozovna = "1" Then
                    strFilter = strFilter & " AND ID_Budova=3"
                Else
                    strFilter = strFilter & " AND ID_Budova<3"
                End If
            'End If

            strFilter = strFilter & " AND Zruseno=False AND Ubytovani=True"


            source1.Filter = strFilter

            Me.QryObjednavkaVyberUbytKnihaDataGridView.DataSource = source1
            Me.QryObjednavkaVyberUbytKnihaBindingNavigator.BindingSource = source1

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "UbytovaciKnihaKontrola - ButtonVse")
        End Try

    End Sub


    Private Sub UbytovaciKnihaKontrola_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        Dim strFilter As String
        Dim PomBudova As Integer = 0
        Dim strResult As Boolean

        Dim cn As New ADODB.Connection
        Dim rsUK As New ADODB.Recordset

        cn.Open(con)
        rsUK.Open("QryObjednavkaVyberUbytKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        For i As Integer = 0 To QryObjednavkaVyberUbytKnihaDataGridView.Rows.Count - 1

            strFilter = "ID=" & QryObjednavkaVyberUbytKnihaDataGridView(0, i).Value
            rsUK.Filter = strFilter

            If rsUK.RecordCount > 1 Then
                PomBudova = 0
                strResult = False

                Do While Not rsUK.EOF
                    If PomBudova = 0 Then
                        PomBudova = rsUK.Fields("ID_Budova").Value
                    Else
                        If PomBudova = 1 And rsUK.Fields("ID_Budova").Value = 2 And strResult = False Then strResult = False
                        If PomBudova = 2 And rsUK.Fields("ID_Budova").Value = 1 And strResult = False Then strResult = False
                        If PomBudova = 1 And rsUK.Fields("ID_Budova").Value = 3 Then strResult = True
                        If PomBudova = 2 And rsUK.Fields("ID_Budova").Value = 3 Then strResult = True
                        If PomBudova = 3 And rsUK.Fields("ID_Budova").Value = 1 Then strResult = True
                        If PomBudova = 3 And rsUK.Fields("ID_Budova").Value = 2 Then strResult = True
                    End If

                    rsUK.MoveNext()
                Loop

                If rsUK.RecordCount > 1 And strResult = True Then
                    QryObjednavkaVyberUbytKnihaDataGridView.Rows(i).DefaultCellStyle.BackColor = Color.LightBlue
                    LabelPink.Visible = True
                    TextBoxPink.Visible = True
                    TextBoxBlue.Visible = True
                End If

            End If

        Next i

        rsUK.Close()
        cn.Close()

    End Sub

    Private Sub UbytovaciKnihaKontrola_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

    Private Sub UbytovaciKnihaKontrola_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged

        Try

            If Me.Visible = True Then

                ' Objednavka se otvírá

            Else
                ' Objednavka se zavírá

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "UbytovaciKnihaKontrola_VisibleChanged")
        End Try

    End Sub

    'Private Sub subKontrolaZaznamuObsazenost(ByVal IDObjed As String, ByVal DateOd As String, ByVal DateDo As String)

    '    Try
    '        Dim dateOdParsed As DateTime = DateTime.ParseExact(DateOd, "MM.dd.yyyy", System.Globalization.CultureInfo.InvariantCulture)
    '        Dim dateDoParsed As DateTime = DateTime.ParseExact(DateDo, "MM.dd.yyyy", System.Globalization.CultureInfo.InvariantCulture)

    '        ' Místo Format() použijte ToString() s InvariantCulture
    '        Dim strDateOd As String = dateOdParsed.ToString("M/d/yyyy", System.Globalization.CultureInfo.InvariantCulture)
    '        Dim strDateDo As String = dateDoParsed.ToString("M/d/yyyy", System.Globalization.CultureInfo.InvariantCulture)



    '        Dim cn As New ADODB.Connection
    '        Dim rsObj As New ADODB.Recordset
    '        Dim rsObs As New ADODB.Recordset

    '        cn.Open(con)
    '        rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
    '        rsObs.Open("qryObsazenostProVyberUbytKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)


    '        'Dim strFilter As String = "((" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
    '        '        & " OR " _
    '        '        & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
    '        '        & " OR " _
    '        '        & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumOd<=#" & strDateDo & "# AND " & "DatumDo>=#" & strDateDo & "#)" _
    '        '        & " OR " _
    '        '        & "(" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateDo & "#)" _
    '        '        & " And " _
    '        '        & "Zruseno = 0" & " AND " & "Ubytovani = 1"


    '        Dim strFilter As String = "(" & "DatumOd>=#" & strDateOd & "# And " & "DatumOd<=#" & strDateDo & "# And " & "Zruseno=False And Ubytovani=True" & ")" _
    '                    & " Or " _
    '                    & "(" & "DatumDo>=#" & strDateOd & "# And " & "DatumDo<=#" & strDateDo & "# And " & "Zruseno=False And Ubytovani=True" & ")" _
    '                    & " Or " _
    '                    & "(" & "DatumOd<=#" & strDateOd & "# And " & "DatumDo>=#" & strDateDo & "# And  " & "Zruseno=False And Ubytovani=True" & ")" _
    '                    & " Or " _
    '                    & "(" & "DatumOd>=#" & strDateOd & "# And " & "DatumDo<=#" & strDateDo & "# And " & "Zruseno=False And Ubytovani=True" & ")"
    '        'strFilter = strFilter & " AND Zruseno = 0 AND Ubytovani = 1"


    '        rsObj.Filter = strFilter

    '        For i = 0 To rsObj.RecordCount - 1

    '            strFilter = "ID_Objednavka=" & rsObj.Fields("ID").Value
    '            rsObs.Filter = strFilter

    '            If rsObs.RecordCount = 0 Then
    '                MsgBox("Záznam s ID Objednavky=" & rsObj.Fields("ID").Value & " nebyl nalezen v obsazení pokojů." & vbCrLf & "Doplňte obsazení pokojů pro tuto objednávku. ", MsgBoxStyle.Exclamation, "subKontrolaZaznamuObsazenost")
    '            End If

    '            rsObj.MoveNext()

    '        Next i

    '        MsgBox("Kontrola obsazenosti dokončena.", MsgBoxStyle.Information, "subKontrolaZaznamuObsazenost")

    '        rsObs.Close()
    '        rsObj.Close()
    '        cn.Close()

    '    Catch ex As Exception
    '        MsgBox(ex.Message, MsgBoxStyle.Exclamation, "subKontrolaZaznamuObsazenost")
    '    End Try




    'Try
    '    Dim dateOdParsed As DateTime = DateTime.ParseExact(DateOd, "MM.dd.yyyy", System.Globalization.CultureInfo.InvariantCulture)
    '    Dim dateDoParsed As DateTime = DateTime.ParseExact(DateDo, "MM.dd.yyyy", System.Globalization.CultureInfo.InvariantCulture)

    '    ' Místo Format() použijte ToString() s InvariantCulture
    '    Dim strDateOd As String = dateOdParsed.ToString("M/d/yyyy", System.Globalization.CultureInfo.InvariantCulture)
    '    Dim strDateDo As String = dateDoParsed.ToString("M/d/yyyy", System.Globalization.CultureInfo.InvariantCulture)

    '    Dim cn As New ADODB.Connection
    '    Dim rsObj As New ADODB.Recordset
    '    Dim rsObs As New ADODB.Recordset

    '    cn.Open(con)

    '    ' Filtr přímo v SQL query místo .Filter
    '    Dim strSQL As String = "SELECT * FROM tblObjednavka WHERE " _
    '    & "((DatumOd<=#" & strDateOd & "# AND DatumDo>=#" & strDateOd & "# AND DatumDo<=#" & strDateDo & "#)" _
    '    & " OR (DatumOd>=#" & strDateOd & "# AND DatumDo<=#" & strDateDo & "#)" _
    '    & " OR (DatumOd>=#" & strDateOd & "# AND DatumOd<=#" & strDateDo & "# AND DatumDo>=#" & strDateDo & "#)" _
    '    & " OR (DatumOd<=#" & strDateOd & "# AND DatumDo>=#" & strDateDo & "#))" _
    '    & " AND Zruseno = 0 AND Ubytovani = 1"

    '    rsObj.Open(strSQL, cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
    '    rsObs.Open("qryObsazenostProVyberUbytKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

    '    Dim strFilter As String
    '    For i = 0 To rsObj.RecordCount - 1
    '        strFilter = "ID_Objednavka=" & rsObj.Fields("ID").Value
    '        rsObs.Filter = strFilter

    '        If rsObs.RecordCount = 0 Then
    '            MsgBox("Záznam s ID Objednavky=" & IDObjed & " nebyl nalezen v obsazení pokojů." & vbCrLf & "Doplňte obsazení pokojů pro tuto objednávku. ", MsgBoxStyle.Exclamation, "subKontrolaZaznamuObsazenost")
    '        End If
    '        rsObj.MoveNext()
    '    Next i

    '    MsgBox("Kontrola obsazenosti dokončena.", MsgBoxStyle.Information, "subKontrolaZaznamuObsazenost")

    '    rsObs.Close()
    '    rsObj.Close()
    '    cn.Close()

    'Catch ex As Exception
    '    MsgBox(ex.Message, MsgBoxStyle.Exclamation, "subKontrolaZaznamuObsazenost")
    'End Try


    'End Sub

End Class