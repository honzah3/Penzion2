Imports System.ComponentModel


Public Class PrintPodrobnyPrehledObjednavek

    ' Počet řádek pro výpočet yPos
    Private Radek As Integer = 0

    ' Celkový počet vytisknutých řádek
    Private prRadky As Integer = 0

    ' Určuje číslo aktuálně tisknuté stránky
    Private prStrana As Integer = 1

    ' Určuje zda se bude tisknout na stránce Nadpis dokumentu
    Private NadpisDokumentu As Boolean = True

    ' Okraje a rozměry stránky
    Private Lmargin, Rmargin, Tmargin, Bmargin As Integer

    ' Nastavení písma
    Private PismoNadpisu As New Font("Arial", 20, FontStyle.Bold)
    Private PismoPodNadpisu As New Font("Arial", 12, FontStyle.Bold)
    Private PismoTabulky As New Font("Arial", 10, FontStyle.Bold)
    Private PismoHlavicky As New Font("Arial", 9)
    Private PismoCislaStrany As New Font("Arial", 10, GraphicsUnit.Point)
    Private PismoZahlavi As Font

    Private yPos As Single = 0
    Private linesPerPage As Integer = 0

    Private row As Integer = 0

    Private cn As New ADODB.Connection
    Private rsUK As New ADODB.Recordset

    Private Sub ButtonTisk_Click(sender As System.Object, e As System.EventArgs) Handles ButtonTisk.Click

        DOd = datUbytKnihaOd
        DDo = datUbytKnihaDo

        ' Kontrola, zda výběr není bez záznamů
        cn.Open(con)
        'rsUK.Open("qryPrehledObjednavekPodrobne", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        'Dim strFilter As String = "DatumDo>=#" & DOd & "# AND " & "DatumOd<=#" & DDo & "#"

        Select Case strProvozovna
            Case 0
                'strFilter = strFilter & " AND ID_Budova<3" & " AND VyberProUbytKnihu=True"
                rsUK.Open("qryPrehledObjednavekPodrobneBudova1a2", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            Case 1
                'strFilter = strFilter & " AND ID_Budova=3" & " AND VyberProUbytKnihu=True"
                rsUK.Open("qryPrehledObjednavekPodrobneBudova3", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        End Select


        Dim strFilter As String = "((" & "DatumOd<=#" & DOd & "# AND " & "DatumDo>=#" & DOd & "# AND " & "DatumDo<=#" & DDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & DOd & "# AND " & "DatumDo<=#" & DDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & DOd & "# AND " & "DatumOd<=#" & DDo & "# AND " & "DatumDo>=#" & DDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd<=#" & DOd & "# AND " & "DatumDo>=#" & DDo & "#))"

        'Select Case strProvozovna
        '    Case 0
        '        strFilter = strFilter & " AND ID_Budova<3" & " AND VyberProUbytKnihu=True"
        '    Case 1
        '        strFilter = strFilter & " AND ID_Budova=3" & " AND VyberProUbytKnihu=True"
        'End Select

        rsUK.Filter = strFilter

        If rsUK.BOF And rsUK.EOF Then
            MsgBox("Pro vybraný interval nejsou žádné záznamy.", MsgBoxStyle.Information, "Systémová zpráva")
            rsUK.Close()
            cn.Close()
            Exit Sub
        Else
            rsUK.Close()
            cn.Close()

        End If

        Call subPrehledObjednavek()

        PrintDocument1.Print()

    End Sub

    Private Sub ButtonVyberTiskarny_Click(sender As System.Object, e As System.EventArgs) Handles ButtonVyberTiskarny.Click

        Me.PrintDialog1.ShowDialog()

    End Sub

    Private Sub ButtonNastaveniStranky_Click(sender As System.Object, e As System.EventArgs) Handles ButtonNastaveniStranky.Click

        Me.PageSetupDialog1.PageSettings = Me.PrintDocument1.DefaultPageSettings

        If Me.PageSetupDialog1.ShowDialog() = Windows.Forms.DialogResult.OK Then
            Me.PrintDocument1.DefaultPageSettings = Me.PageSetupDialog1.PageSettings
        End If

    End Sub

    Private Sub ButtonNahledDokumentu_Click(sender As System.Object, e As System.EventArgs) Handles ButtonNahledDokumentu.Click

        DOd = datUbytKnihaOd
        DDo = datUbytKnihaDo

        Call subPrehledObjednavek()


        ' Kontrola, zda výběr není bez záznamů
        cn.Open(con)
        'rsUK.Open("qryPrehledObjednavekPodrobne", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        'Dim strFilter As String = "DatumDo>=#" & DOd & "# AND " & "DatumOd<=#" & DDo & "#"
        'Select Case strProvozovna
        '    Case 0
        '        strFilter = strFilter & " AND ID_Budova<3" & " AND VyberProUbytKnihu=True"
        '    Case 1
        '        strFilter = strFilter & " AND ID_Budova=3" & " AND VyberProUbytKnihu=True"
        'End Select

        Select Case strProvozovna
            Case 0
                'strFilter = strFilter & " AND ID_Budova<3" & " AND VyberProUbytKnihu=True"
                rsUK.Open("qryPrehledObjednavekPodrobneBudova1a2", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            Case 1
                'strFilter = strFilter & " AND ID_Budova=3" & " AND VyberProUbytKnihu=True"
                rsUK.Open("qryPrehledObjednavekPodrobneBudova3", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        End Select


        Dim strFilter As String = "((" & "DatumOd<=#" & DOd & "# AND " & "DatumDo>=#" & DOd & "# AND " & "DatumDo<=#" & DDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & DOd & "# AND " & "DatumDo<=#" & DDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & DOd & "# AND " & "DatumOd<=#" & DDo & "# AND " & "DatumDo>=#" & DDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd<=#" & DOd & "# AND " & "DatumDo>=#" & DDo & "#))"

        rsUK.Filter = strFilter

        If rsUK.BOF And rsUK.EOF Then
            MsgBox("Pro vybraný interval nejsou žádné záznamy.", MsgBoxStyle.Information, "Systémová zpráva")
            rsUK.Close()
            cn.Close()


            Exit Sub
        Else
            rsUK.Close()
            cn.Close()


        End If

        Me.PrintPreviewDialog1.Document = Me.PrintDocument1
        Me.PrintPreviewDialog1.ShowDialog()

    End Sub

    Private Sub ButtonKonec_Click(sender As System.Object, e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub PrintDocument1_BeginPrint(sender As Object, e As System.Drawing.Printing.PrintEventArgs) Handles PrintDocument1.BeginPrint

        ' Maximalizace okna a upozorňovací okno
        Me.PrintPreviewDialog1.WindowState = FormWindowState.Maximized

        My.Forms.InfoPrint.Show()
        Application.DoEvents()

        ' Načtení okraje do lokálních proměnných
        With PrintDocument1.DefaultPageSettings.Margins
            Lmargin = .Left
            Rmargin = .Right
            Tmargin = .Top
            Bmargin = .Bottom
        End With

        ' Převezme nastavení okrajů z originálního nastavení
        PrintDocument1.OriginAtMargins = True

        ' Nastavení pomocných proměnných
        prStrana = 1
        prRadky = 0
        row = 0

        Radek = 0
        NadpisDokumentu = True

        ' Výběr záznamů z ubytovací knihy
        cn.Open(con)
        'rsUK.Open("qryPrehledObjednavekPodrobne", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        'Dim strFilter As String = "DatumDo>=#" & DOd & "# AND " & "DatumOd<=#" & DDo & "#"

        'If strVyber = 0 Then
        '    Select Case strProvozovna
        '        Case 0
        '            strFilter = strFilter & " AND ID_Budova<3" & " AND VyberProUbytKnihu=True"
        '        Case 1
        '            strFilter = strFilter & " AND ID_Budova=3" & " AND VyberProUbytKnihu=True"
        '    End Select
        'End If

        Select Case strProvozovna
            Case 0
                'strFilter = strFilter & " AND ID_Budova<3" & " AND VyberProUbytKnihu=True"
                rsUK.Open("qryPrehledObjednavekPodrobneBudova1a2", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            Case 1
                'strFilter = strFilter & " AND ID_Budova=3" & " AND VyberProUbytKnihu=True"
                rsUK.Open("qryPrehledObjednavekPodrobneBudova3", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        End Select


        Dim strFilter As String = "((" & "DatumOd<=#" & DOd & "# AND " & "DatumDo>=#" & DOd & "# AND " & "DatumDo<=#" & DDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & DOd & "# AND " & "DatumDo<=#" & DDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & DOd & "# AND " & "DatumOd<=#" & DDo & "# AND " & "DatumDo>=#" & DDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd<=#" & DOd & "# AND " & "DatumDo>=#" & DDo & "#))"

        rsUK.Filter = strFilter

        If rsUK.BOF And rsUK.EOF Then
            MsgBox("Pro vybraný interval nejsou žádné záznamy.", MsgBoxStyle.Information, "Systémová zpráva")
            rsUK.Close()
            cn.Close()


            Exit Sub
        Else
            rsUK.MoveFirst()
            'CisloZaznamu = rsUK.Fields("ID").Value
        End If

    End Sub

    Private Sub PrintDocument1_EndPrint(sender As Object, e As System.Drawing.Printing.PrintEventArgs) Handles PrintDocument1.EndPrint

        rsUK.Close()
        cn.Close()


        My.Forms.InfoPrint.Close()
        Me.ButtonKonec.Focus()

    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage

        Try

            'Zapne anti-aliasing textu
            e.Graphics.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAlias
            Dim units As GraphicsUnit = GraphicsUnit.Millimeter

            ' Počet řádků
            linesPerPage = e.MarginBounds.Height / PismoTabulky.GetHeight(e.Graphics)

            ' ZÁHLAVÍ STRÁNKY
            Dim measureString As String = ""

            If strProvozovna = "1" Then
                measureString = "Penzion Žlebská Lhotka, Žlebská Lhotka 37, 538 43 Žlebské Chvalovice"
            Else
                measureString = "Penzion a restaurace Žlebská Lhotka, Žlebská Lhotka 35-36, 538 43 Žlebské Chvalovice"
            End If

            If strVyber = 1 Then
                measureString = "Penzion a restaurace Žlebská Lhotka, Žlebská Lhotka 35-37, 538 43 Žlebské Chvalovice"
            End If

            Dim stringFont As New Font("Arial", 10)
            Dim stringSize As New SizeF
            stringSize = e.Graphics.MeasureString(measureString, stringFont)
            Dim strSize As String = stringSize.Width

            'vycentrování textu
            Dim x As Single
            x = (e.MarginBounds.Width - stringSize.Width) / 2

            ' ZÁHLAVÍ DOKUMENTU
            Dim drawFormat As New StringFormat
            drawFormat.LineAlignment = StringAlignment.Center

            e.Graphics.DrawString(measureString, PismoTabulky, Brushes.Black, x, 0)

            x = 0
            Do While x <= e.MarginBounds.Width
                e.Graphics.DrawString("-", PismoTabulky, Brushes.Black, x, 20)
                x = x + 4
            Loop

            ' NADPIS DOKUMENTU
            If NadpisDokumentu = True Then

                prRadky += 1
                prRadky += 1

                e.Graphics.DrawString("PODROBNÝ PŘEHLED OBJEDNÁVEK", PismoNadpisu, Brushes.Black, 0, 50)

                prRadky += 1
                e.Graphics.DrawString("za období", PismoPodNadpisu, Brushes.Black, 0, 90)
                e.Graphics.DrawString("od:", PismoPodNadpisu, Brushes.Black, 120, 90)
                'e.Graphics.DrawString(strDatumFltOd, PismoPodNadpisu, Brushes.Black, 160, 90)
                e.Graphics.DrawString(DOd, PismoPodNadpisu, Brushes.Black, 160, 90)
                e.Graphics.DrawString("do:", PismoPodNadpisu, Brushes.Black, 270, 90)
                'e.Graphics.DrawString(strDatumFltDo, PismoPodNadpisu, Brushes.Black, 310, 90)
                e.Graphics.DrawString(DDo, PismoPodNadpisu, Brushes.Black, 310, 90)

                prRadky += 1
                NadpisDokumentu = False
                Radek += 2

            End If

            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' ZÁZNAMY Podrobný přehled objednávek
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            'PocetZaznamu = rsUK.RecordCount
            'rsUK.Move(NumRecords:=row)

            Do While row < rsUK.RecordCount

                prRadky += 1
                yPos = Tmargin + Radek * PismoTabulky.GetHeight(e.Graphics)

                e.Graphics.DrawString("Příjmení:", PismoHlavicky, Brushes.Black, 0, yPos)
                e.Graphics.DrawString("Země:", PismoHlavicky, Brushes.Black, 150, yPos)
                e.Graphics.DrawString("Datum Od:", PismoHlavicky, Brushes.Black, 350, yPos)
                e.Graphics.DrawString("Číslo pokoje:", PismoHlavicky, Brushes.Black, 500, yPos)

                prRadky += 1
                Radek += 1
                yPos = Tmargin + Radek * PismoTabulky.GetHeight(e.Graphics)

                strPrijmeni = rsUK.Fields("Prijmeni").Value

                strPolozka = "Prijmeni"
                If Not IsDBNull(rsUK.Fields("Prijmeni").Value) Then
                    e.Graphics.DrawString(rsUK.Fields("Prijmeni").Value, PismoTabulky, Brushes.Black, 0, yPos)
                End If

                strPolozka = "Zeme"
                If Not IsDBNull(rsUK.Fields("Zeme").Value) Then
                    e.Graphics.DrawString(rsUK.Fields("Zeme").Value, PismoTabulky, Brushes.Black, 150, yPos)
                End If

                strPolozka = "DatumOd"
                If Not IsDBNull(rsUK.Fields("DatumOd").Value) Then
                    e.Graphics.DrawString(rsUK.Fields("DatumOd").Value, PismoTabulky, Brushes.Black, 350, yPos)
                End If

                strPolozka = "Pokoje1"
                If Not IsDBNull(rsUK.Fields("Pokoje1").Value) Then
                    e.Graphics.DrawString(rsUK.Fields("Pokoje1").Value, PismoTabulky, Brushes.Black, 500, yPos)
                End If

                prRadky += 1
                Radek += 1
                yPos = Tmargin + Radek * PismoTabulky.GetHeight(e.Graphics)

                e.Graphics.DrawString("Jméno:", PismoHlavicky, Brushes.Black, 0, yPos)
                e.Graphics.DrawString("Město:", PismoHlavicky, Brushes.Black, 150, yPos)
                e.Graphics.DrawString("Datum Do:", PismoHlavicky, Brushes.Black, 350, yPos)

                strPolozka = "Pokoje2"
                If Not IsDBNull(rsUK.Fields("Pokoje2").Value) Then
                    e.Graphics.DrawString(rsUK.Fields("Pokoje2").Value, PismoTabulky, Brushes.Black, 500, yPos)
                End If

                prRadky += 1
                Radek += 1
                yPos = Tmargin + Radek * PismoTabulky.GetHeight(e.Graphics)

                strPolozka = "Jmeno"
                If Not IsDBNull(rsUK.Fields("Jmeno").Value) Then
                    e.Graphics.DrawString(rsUK.Fields("Jmeno").Value, PismoTabulky, Brushes.Black, 0, yPos)
                End If

                strPolozka = "Mesto"
                If Not IsDBNull(rsUK.Fields("Mesto").Value) Then
                    e.Graphics.DrawString(rsUK.Fields("Mesto").Value, PismoTabulky, Brushes.Black, 150, yPos)
                End If

                strPolozka = "DatumDo"
                If Not IsDBNull(rsUK.Fields("DatumDo").Value) Then
                    e.Graphics.DrawString(rsUK.Fields("DatumDo").Value, PismoTabulky, Brushes.Black, 350, yPos)
                End If

                strPolozka = "Pokoje3"
                If Not IsDBNull(rsUK.Fields("Pokoje3").Value) Then
                    e.Graphics.DrawString(rsUK.Fields("Pokoje3").Value, PismoTabulky, Brushes.Black, 500, yPos)
                End If

                prRadky += 1
                Radek += 1
                yPos = Tmargin + Radek * PismoTabulky.GetHeight(e.Graphics)

                e.Graphics.DrawString("Číslo OP:", PismoHlavicky, Brushes.Black, 0, yPos)
                e.Graphics.DrawString("Ulice, číslo:", PismoHlavicky, Brushes.Black, 150, yPos)
                e.Graphics.DrawString("Počet osob:", PismoHlavicky, Brushes.Black, 350, yPos)
                e.Graphics.DrawString("Číslo objednávky:", PismoHlavicky, Brushes.Black, 500, yPos)

                prRadky += 1
                Radek += 1
                yPos = Tmargin + Radek * PismoTabulky.GetHeight(e.Graphics)

                strPolozka = "CisloOP"
                If Not IsDBNull(rsUK.Fields("CisloOP").Value) Then
                    e.Graphics.DrawString(rsUK.Fields("CisloOP").Value, PismoTabulky, Brushes.Black, 0, yPos)
                End If

                strPolozka = "Ulice"
                If Not IsDBNull(rsUK.Fields("Ulice").Value) Then
                    e.Graphics.DrawString(rsUK.Fields("Ulice").Value, PismoTabulky, Brushes.Black, 150, yPos)
                End If

                strPolozka = "PocetOsob"
                If Not IsDBNull(rsUK.Fields("PocetOsob").Value) Then
                    e.Graphics.DrawString(rsUK.Fields("PocetOsob").Value, PismoTabulky, Brushes.Black, 350, yPos)
                End If

                strPolozka = "ID_Objednavka"
                If Not IsDBNull(rsUK.Fields("ID_Objednavka").Value) Then
                    e.Graphics.DrawString(rsUK.Fields("ID_Objednavka").Value, PismoTabulky, Brushes.Black, 500, yPos)
                End If

                Radek += 1
                yPos = Tmargin + Radek * PismoTabulky.GetHeight(e.Graphics)

                prRadky += 1
                x = 0
                Do While x <= e.MarginBounds.Width
                    e.Graphics.DrawString("-", PismoTabulky, Brushes.Black, x, yPos)
                    x = x + 4
                Loop

                prRadky += 1
                prRadky += 1
                Radek += 1
                yPos = Tmargin + Radek * PismoTabulky.GetHeight(e.Graphics)
                Radek += 1
                yPos = Tmargin + Radek * PismoTabulky.GetHeight(e.Graphics)

                'x = 0

                row += 1

                rsUK.MoveNext()

                ' Kontrola konce stránky
                If prRadky >= (prStrana * (linesPerPage)) Then Exit Do

            Loop

            ' Nová stránka
            If rsUK.RecordCount > row Then
                e.Graphics.DrawString("Strana " & prStrana, PismoCislaStrany, Brushes.Black, (e.MarginBounds.Width / 2) - 30, e.PageBounds.Height - 150)
                e.HasMorePages = True
                prStrana += 1
                Radek = 0
            Else
                e.Graphics.DrawString("Strana " & prStrana, PismoCislaStrany, Brushes.Black, (e.MarginBounds.Width / 2) - 30, e.PageBounds.Height - 150)
                e.HasMorePages = False

            End If



        Catch ex As Exception
            If boZadnyZaznam = False Then
                Cursor = Cursors.Default
                MsgBox("Chyba přípravy tisku v položce:" & vbCrLf & "Příjmení = " & strPrijmeni & vbCrLf & "Položka = " & strPolozka & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Systémová zpráva")
            Else
                Cursor = Cursors.Default
                MsgBox("Pro vybraný interval není žádný záznam.", MsgBoxStyle.Critical, "Systémová zpráva")
            End If

            Me.ButtonKonec.Select()

        End Try

    End Sub

    Private Sub PrintPodrobnyPrehledObjednavek_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        ' F7 - Výběr tiskárny
        If e.KeyCode = Keys.F7 Then
            Me.PrintDialog1.ShowDialog()
        End If

        ' F8 - Nastavení stránky
        If e.KeyCode = Keys.F8 Then
            Me.PageSetupDialog1.PageSettings = Me.PrintDocument1.DefaultPageSettings

            If Me.PageSetupDialog1.ShowDialog() = Windows.Forms.DialogResult.OK Then
                Me.PrintDocument1.DefaultPageSettings = Me.PageSetupDialog1.PageSettings
            End If
        End If

        ' F9 - Náhled dokumentu
        If e.KeyCode = Keys.F9 Then
            Me.PrintPreviewDialog1.Document = Me.PrintDocument1
            Me.PrintPreviewDialog1.ShowDialog()
        End If

        'F11 - Tisk
        If e.KeyCode = Keys.F11 Then
            PrintDocument1.Print()
        End If

    End Sub

    Private Sub PrintPodrobnyPrehledObjednavek_Load(sender As Object, e As EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

        DOd = datUbytKnihaOd
        DDo = datUbytKnihaDo

    End Sub

    Private Function VratPocetZaznamu()

        Dim cn As New ADODB.Connection
        Dim rsObj As New ADODB.Recordset

        Dim strFilter As String = ""
        Dim strPocetZaznamu As Integer = 0

        Dim strDatFltOd As Date
        Dim strDatFltDo As Date

        strDatFltOd = DOd
        strDatFltDo = DDo

        cn.Open(con)
        rsObj.Open("qryObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        strFilter = "DatumDo>=#" & strDatFltOd & "# AND " & "DatumOd<=#" & strDatFltDo & "#" & " AND Zruseno=False AND Ubytovani=True"
        rsObj.Filter = strFilter

        strPocetZaznamu = rsObj.RecordCount
        rsObj.Close()
        cn.Close()


        Return strPocetZaznamu

    End Function
    Private Sub PrintPodrobnyPrehledObjednavek_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        My.Forms.UbytovaciKnihaNastaveni.Show()

    End Sub

    Private Sub PrintPodrobnyPrehledObjednavek_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub


End Class