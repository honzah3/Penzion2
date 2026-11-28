Imports System.ComponentModel
Imports System.Drawing.Printing

Public Class PrintUbytovaciKnihaKontrola

    Private strPoplatekCelkem As Integer = 0
    Private X As Integer = 0
    Private Y As Integer = 0

    Private PrRadky As Integer = 0
    Private PrRadkyCelkem As Integer = 0
    Private PrStrana As Integer = 1

    Private Lmargin, Rmargin, Tmargin, Bmargin As Integer
    Private SirkaStranky, VyskaStranky As Integer

    'Private PismoHlavicky As Font
    'Private PismoNadpisu As Font
    'Private PismoPodNadpisu As Font
    'Private PismoTabulky As Font
    'Private PismoCislaStrany As Font
    'Private PismoZahlavi As Font

    Private PismoNadpisu = New Font("Arial", 20, FontStyle.Bold)
    Private PismoPodNadpisu = New Font("Arial", 12, FontStyle.Bold)
    Private PismoHlavicky = New Font("Arial", 10, FontStyle.Regular)
    Private PismoTabulky = New Font("Arial", 10, FontStyle.Bold)
    Private PismoCislaStrany = New Font("Arial", 8, FontStyle.Regular)
    Private PismoZahlavi = New Font("Arial", 8, FontStyle.Regular)

    'Private CisloZaznamu As Double = 0
    'Private linesPerPage As Single = 0

    Private cn As New ADODB.Connection
    Private rsUK As New ADODB.Recordset

    Private Sub PrintDocument1_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage

        Try

            'Zapne anti-aliasing textu
            e.Graphics.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAlias

            'Dim units As GraphicsUnit = GraphicsUnit.Millimeter

            X = 0
            Y = 0

            ' ZÁHLAVÍ STRÁNKY
            Dim textZahlavi As String

            If strProvozovna = "1" Then
                textZahlavi = "Penzion Žlebská Lhotka, Žlebská Lhotka 37, 538 43 Žlebské Chvalovice"
            Else
                textZahlavi = "Penzion a restaurace Žlebská Lhotka, Žlebská Lhotka 35-36, 538 43 Žlebské Chvalovice"
            End If

            If strVyber = 1 Then
                textZahlavi = "Penzion a restaurace Žlebská Lhotka, Žlebská Lhotka 35-37, 538 43 Žlebské Chvalovice"
            End If

            ' Vycentrování textu
            Dim stringSize As New SizeF
            stringSize = e.Graphics.MeasureString(textZahlavi, PismoZahlavi)
            Dim strSize As String = stringSize.Width
            X = (e.MarginBounds.Width - stringSize.Width) / 2
            Dim drawFormat As New StringFormat
            drawFormat.LineAlignment = StringAlignment.Center
            e.Graphics.DrawString(textZahlavi, PismoZahlavi, Brushes.Black, X, Y)

            ' Podtržení záhlaví
            X = 0
            Y = Y + 10
            Do While X <= e.MarginBounds.Width
                e.Graphics.DrawString("-", PismoTabulky, Brushes.Black, X, Y)
                X = X + 4
            Loop

            ' NADPIS DOKUMENTU
            PrRadky = 1
            If PrStrana = 1 Then
                Y = PrRadky * PismoNadpisu.GetHeight(e.Graphics)

                Select Case PrintPoplatek
                    Case 1
                        e.Graphics.DrawString("POPLATEK Z POBYTU", PismoNadpisu, Brushes.Black, 0, Y)
                        PrRadky += 1
                        Y = PrRadky * PismoNadpisu.GetHeight(e.Graphics)

                        e.Graphics.DrawString("za období", PismoPodNadpisu, Brushes.Black, 0, Y)
                        e.Graphics.DrawString("od:", PismoPodNadpisu, Brushes.Black, 120, Y)
                        'e.Graphics.DrawString(strDatumFltOd, PismoPodNadpisu, Brushes.Black, 160, Y)
                        e.Graphics.DrawString(DOd, PismoPodNadpisu, Brushes.Black, 160, Y)
                        e.Graphics.DrawString("do:", PismoPodNadpisu, Brushes.Black, 270, Y)
                        'e.Graphics.DrawString(strDatumFltDo, PismoPodNadpisu, Brushes.Black,  310, Y)
                        e.Graphics.DrawString(DDo, PismoPodNadpisu, Brushes.Black, 310, Y)

                        PrRadky += 2

                    Case 2
                        'e.Graphics.DrawString("UBYTOVACÍ KNIHA (kontrolní sestava pro poplatek z pobytu)", PismoNadpisu, Brushes.Black, 0, Y)
                        e.Graphics.DrawString("UBYTOVACÍ KNIHA", PismoNadpisu, Brushes.Black, 0, Y)

                        PrRadky += 1
                        Y = PrRadky * PismoNadpisu.GetHeight(e.Graphics)
                        e.Graphics.DrawString("(kontrolní sestava pro poplatek z pobytu)", PismoPodNadpisu, Brushes.Black, 0, Y)

                        PrRadky += 3
                        Y = PrRadky * PismoPodNadpisu.GetHeight(e.Graphics)

                        e.Graphics.DrawString("za období", PismoPodNadpisu, Brushes.Black, 0, Y)
                        e.Graphics.DrawString("od:", PismoPodNadpisu, Brushes.Black, 120, Y)
                        'e.Graphics.DrawString(strDatumFltOd, PismoPodNadpisu, Brushes.Black, 160, Y)
                        e.Graphics.DrawString(DOd, PismoPodNadpisu, Brushes.Black, 160, Y)
                        e.Graphics.DrawString("do:", PismoPodNadpisu, Brushes.Black, 270, Y)
                        'e.Graphics.DrawString(strDatumFltDo, PismoPodNadpisu, Brushes.Black,  310, Y)
                        e.Graphics.DrawString(DDo, PismoPodNadpisu, Brushes.Black, 310, Y)

                        PrRadky += 1

                End Select

                'PrRadky += 1
                'Y = PrRadky * PismoNadpisu.GetHeight(e.Graphics)

                'e.Graphics.DrawString("za období", PismoPodNadpisu, Brushes.Black, 0, Y)
                'e.Graphics.DrawString("od:", PismoPodNadpisu, Brushes.Black, 120, Y)
                ''e.Graphics.DrawString(strDatumFltOd, PismoPodNadpisu, Brushes.Black, 160, Y)
                'e.Graphics.DrawString(DOd, PismoPodNadpisu, Brushes.Black, 160, Y)
                'e.Graphics.DrawString("do:", PismoPodNadpisu, Brushes.Black, 270, Y)
                ''e.Graphics.DrawString(strDatumFltDo, PismoPodNadpisu, Brushes.Black,  310, Y)
                'e.Graphics.DrawString(DDo, PismoPodNadpisu, Brushes.Black, 310, Y)

                'PrRadky += 1

            End If

            PrRadky += 2


            ' OBSAH DOKUMENTU

            ' Nastavení výšky řádku
            Dim VyskaRadkuHlavicky As Single = PismoHlavicky.GetHeight(e.Graphics) + 1
            Dim VyskaRadkuTabulky As Single = PismoTabulky.GetHeight(e.Graphics) + 1

            ' Počet řádků na stránku
            While PrRadky < PrRadkyCelkem

                Y = PrRadky * VyskaRadkuHlavicky

                If Not rsUK.BOF And Not rsUK.EOF Then

                    e.Graphics.DrawString("ID_Obj:", PismoHlavicky, Brushes.Black, 0, Y)
                    e.Graphics.DrawString("Firma/Příjmení", PismoHlavicky, Brushes.Black, 150, Y)
                    e.Graphics.DrawString("Jméno", PismoHlavicky, Brushes.Black, 350, Y)
                    'e.Graphics.DrawString("Číslo pokoje:", PismoHlavicky, Brushes.Black, 500, Y)

                    PrRadky += 1
                    Y = PrRadky * VyskaRadkuHlavicky

                    'strPolozka = "ID Objednávky"
                    If Not IsDBNull(rsUK.Fields("ID").Value) Then
                        e.Graphics.DrawString(rsUK.Fields("ID").Value, PismoTabulky, Brushes.Black, 0, Y)
                    End If

                    'strPolozka = "Příjmení"
                    If Not IsDBNull(rsUK.Fields("Prijmeni").Value) Then
                        e.Graphics.DrawString(rsUK.Fields("Prijmeni").Value, PismoTabulky, Brushes.Black, 150, Y)
                    End If

                    'strPolozka = "Jméno"
                    If Not IsDBNull(rsUK.Fields("Jmeno").Value) Then
                        e.Graphics.DrawString(rsUK.Fields("Jmeno").Value, PismoTabulky, Brushes.Black, 350, Y)
                    End If

                    ''strPolozka = "Pokoje1"
                    'If Not IsDBNull(rsUK.Fields("Pokoje1").Value) Then
                    '    e.Graphics.DrawString(rsUK.Fields("Pokoje1").Value, PismoTabulky, Brushes.Black, 500, Y)
                    'End If

                    PrRadky += 1.4
                    Y = PrRadky * VyskaRadkuHlavicky

                    e.Graphics.DrawString("Datum Od:", PismoHlavicky, Brushes.Black, 0, Y)
                    e.Graphics.DrawString("Datum Do:", PismoHlavicky, Brushes.Black, 150, Y)
                    e.Graphics.DrawString("Budova:", PismoHlavicky, Brushes.Black, 350, Y)

                    ''strPolozka = "Pokoje2"
                    'If Not IsDBNull(rsUK.Fields("Pokoje2").Value) Then
                    '    e.Graphics.DrawString(rsUK.Fields("Pokoje2").Value, PismoTabulky, Brushes.Black, 500, Y)
                    'End If

                    PrRadky += 1
                    Y = PrRadky * VyskaRadkuHlavicky

                    'strPolozka = "Datum Od"
                    If Not IsDBNull(rsUK.Fields("DatumOd").Value) Then
                        e.Graphics.DrawString(rsUK.Fields("DatumOd").Value, PismoTabulky, Brushes.Black, 0, Y)
                    End If

                    'strPolozka = "Datum Do"
                    If Not IsDBNull(rsUK.Fields("DatumDo").Value) Then
                        e.Graphics.DrawString(rsUK.Fields("DatumDo").Value, PismoTabulky, Brushes.Black, 150, Y)
                    End If

                    'strPolozka = "Budova"
                    If Not IsDBNull(rsUK.Fields("ID_Budova").Value) Then
                        e.Graphics.DrawString(rsUK.Fields("ID_Budova").Value, PismoTabulky, Brushes.Black, 350, Y)
                    End If

                    ''strPolozka = "Pokoje3"
                    'If Not IsDBNull(rsUK.Fields("Pokoje3").Value) Then
                    '    e.Graphics.DrawString(rsUK.Fields("Pokoje3").Value, PismoTabulky, Brushes.Black, 500, Y)
                    'End If

                    PrRadky += 1.4
                    Y = PrRadky * VyskaRadkuTabulky

                    e.Graphics.DrawString("Počet dospělých:", PismoHlavicky, Brushes.Black, 0, Y)
                    e.Graphics.DrawString("Počet nocí:", PismoHlavicky, Brushes.Black, 150, Y)
                    'e.Graphics.DrawString("Výběr:", PismoHlavicky, Brushes.Black, 350, Y)
                    e.Graphics.DrawString("Poplatek:", PismoHlavicky, Brushes.Black, 500, Y)

                    PrRadky += 1
                    Y = PrRadky * VyskaRadkuHlavicky

                    'strPolozka = "Dospělí"
                    If Not IsDBNull(rsUK.Fields("Dospeli").Value) Then
                        e.Graphics.DrawString(rsUK.Fields("Dospeli").Value, PismoTabulky, Brushes.Black, 0, Y)
                    End If

                    'strPolozka = "Počet Nocí"
                    If Not IsDBNull(rsUK.Fields("PocetNoci").Value) Then
                        e.Graphics.DrawString(rsUK.Fields("PocetNoci").Value, PismoTabulky, Brushes.Black, 150, Y)
                    End If

                    ''strPolozka = "Výběr pro Ubytovací knihu"
                    'If Not IsDBNull(rsUK.Fields("VyberProUbytKnihu").Value) Then
                    '    e.Graphics.DrawString(rsUK.Fields("VyberProUbytKnihu").Value, PismoTabulky, Brushes.Black, 350, Y)
                    'End If

                    'strPolozka = "Poplatek"
                    If Not IsDBNull(rsUK.Fields("Poplatek").Value) Then
                        e.Graphics.DrawString(rsUK.Fields("Poplatek").Value, PismoTabulky, Brushes.Black, 500, Y)
                        strPoplatekCelkem = strPoplatekCelkem + rsUK.Fields("Poplatek").Value
                    End If

                    PrRadky += 1.4
                    Y = PrRadky * VyskaRadkuTabulky

                    ' Podtržení
                    X = 0
                    Do While X <= e.MarginBounds.Width
                        e.Graphics.DrawString("-", PismoTabulky, Brushes.Black, X, Y)
                        X = X + 4
                    Loop

                    PrRadky += 2
                    Y = PrRadky * VyskaRadkuTabulky


                    rsUK.MoveNext()
                    If rsUK.BOF And rsUK.EOF Then
                        Exit While
                    End If
                Else

                    Exit While
                End If

            End While

            ' If more lines exist, print another page.
            If Not rsUK.BOF And Not rsUK.EOF Then
                'e.Graphics.DrawString("Strana " & PrStrana, PismoCislaStrany, Brushes.Black, (e.MarginBounds.Width / 2) - 30, e.PageBounds.Height - 130)
                e.Graphics.DrawString("Strana " & PrStrana, PismoCislaStrany, Brushes.Black, (e.MarginBounds.Width / 2) - 30, e.PageBounds.Height - 150)
                PrStrana += 1
                e.HasMorePages = True
            Else
                Y = Y + 10
                e.Graphics.DrawString("Poplatek celkem:  " & strPoplatekCelkem & " Kč", PismoTabulky, Brushes.Black, 0, Y)
                strPoplatekCelkem = 0

                'e.Graphics.DrawString("Strana " & PrStrana, PismoCislaStrany, Brushes.Black, (e.MarginBounds.Width / 2) - 30, e.PageBounds.Height - 130)
                e.Graphics.DrawString("Strana " & PrStrana, PismoCislaStrany, Brushes.Black, (e.MarginBounds.Width / 2) - 30, e.PageBounds.Height - 150)
                e.HasMorePages = False
                rsUK.Close()
                cn.Close()


            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "PrintUbytovaciKniha_PrintDocument1_PrintPage")
        End Try

    End Sub

    Private Sub PrintDocument1_BeginPrint(sender As Object, e As PrintEventArgs) Handles PrintDocument1.BeginPrint

        Dim strFilter As String = ""

        ' Maximalizace okna a upozorňovací okno
        Me.PrintPreviewDialog1.WindowState = FormWindowState.Maximized

        My.Forms.InfoPrint.Show()
        Application.DoEvents()

        ' Načte okraje do lokálních proměnných
        With PrintDocument1.DefaultPageSettings.Margins
            'If PrintDocument1.DefaultPageSettings.Landscape = False Then
            Lmargin = .Left
            Rmargin = .Right
            Tmargin = .Top
            Bmargin = .Bottom
            'Else
            '    Lmargin = .Top
            '    Rmargin = .Bottom
            '    Tmargin = .Right
            '    Bmargin = .Left
            'End If
        End With

        ' Převezme nastavení okrajů z originálního nastavení
        PrintDocument1.OriginAtMargins = True

        ' Vypočte šířku a výšku stránky 
        With PrintDocument1.DefaultPageSettings.PaperSize
            If PrintDocument1.DefaultPageSettings.Landscape = False Then
                ' na výšku
                SirkaStranky = .Width - Lmargin - Rmargin
                VyskaStranky = .Height - Tmargin - Bmargin
            Else
                ' na šířku
                VyskaStranky = .Width - Lmargin - Rmargin
                SirkaStranky = .Height - Tmargin - Bmargin
            End If
        End With

        ' Vypočte počet řádků na jednu stránku
        'PrRadkyCelkem = (VyskaStranky / 15) - 8
        PrRadkyCelkem = (VyskaStranky / 15) - 15

        ' Nastaví stránku a řádky
        PrStrana = 1
        PrRadky = 0
        X = 5
        Y = 0

        'PismoNadpisu = New Font("Arial", 20, FontStyle.Bold)
        'PismoPodNadpisu = New Font("Arial", 12, FontStyle.Bold)
        'PismoHlavicky = New Font("Arial", 10, FontStyle.Regular)
        'PismoTabulky = New Font("Arial", 10, FontStyle.Bold)
        'PismoCislaStrany = New Font("Arial", 8, FontStyle.Regular)
        'PismoZahlavi = New Font("Arial", 8, FontStyle.Regular)


        Call SubUbytovaciKnihaKontrolniSestava()

        ' Výběr záznamů z ubytovací knihy
        cn.Open(con)
        'rsUK.Open("qryUbytovaciKnihaPrint", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        rsUK.Open("tblUbytovaciKnihaKontrola", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)


        'strFilter = "DatumDo>=#" & DOd & "# AND " & "DatumOd<=#" & DDo & "#"

        'If strProvozovna = "1" Then
        '    strFilter = strFilter & " AND ID_Budova=3"
        'Else
        '    strFilter = strFilter & " AND ID_Budova<3"
        'End If

        'If strVyber = "0" Then
        '    strFilter = strFilter & " And VyberProUbytKnihu = True"
        'End If

        'rsUK.Filter = strFilter

        If rsUK.BOF And rsUK.EOF Then
            MsgBox("Pro vybraný interval nejsou žádné záznamy v Ubytovací knize", MsgBoxStyle.Information, "Systémová zpráva")
            rsUK.Close()
            cn.Close()


            Exit Sub
        Else
            rsUK.MoveFirst()
            'CisloZaznamu = rsUK.Fields("ID").Value
        End If

    End Sub

    Private Sub PrintDocument1_EndPrint(sender As Object, e As PrintEventArgs) Handles PrintDocument1.EndPrint

        My.Forms.InfoPrint.Close()
        Me.ButtonKonec.Focus()
    End Sub

    Private Sub PrintUbytovaciKniha_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        ' F7 - Výběr tiskárny
        If e.KeyCode = Keys.F7 Then Me.PrintDialog1.ShowDialog()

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
        If e.KeyCode = Keys.F11 Then PrintDocument1.Print()


    End Sub

    Private Sub PrintUbytovaciKniha_Load(sender As Object, e As EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

        DOd = datUbytKnihaOd
        DDo = datUbytKnihaDo

        Select Case PrintPoplatek
            Case 1
                Me.Text = "Přehled poplatků z pobytu"
            Case 2
                Me.Text = "Kontrola dat pro Ubytovací knihu"
        End Select


    End Sub

    Private Sub PrintUbytovaciKniha_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        Select Case PrintPoplatek
            Case 1
                My.Forms.UbytovaciKniha.Show()
            Case 2
                My.Forms.UbytovaciKnihaKontrola.Show()
        End Select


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

        'strPocetZaznamu = rsObj.Recordprradky
        strPocetZaznamu = rsObj.RecordCount

        rsObj.Close()
        cn.Close()


        Return strPocetZaznamu

    End Function

    Private Sub ButtonTisk_Click(sender As Object, e As EventArgs) Handles ButtonTisk.Click
        DOd = datUbytKnihaOd
        DDo = datUbytKnihaDo

        PrintDocument1.Print()
    End Sub

    Private Sub ButtonVyberTiskarny_Click(sender As Object, e As EventArgs) Handles ButtonVyberTiskarny.Click
        Me.PrintDialog1.ShowDialog()
    End Sub

    Private Sub ButtonNastaveniStranky_Click(sender As Object, e As EventArgs) Handles ButtonNastaveniStranky.Click

        Me.PageSetupDialog1.PageSettings = Me.PrintDocument1.DefaultPageSettings

        If Me.PageSetupDialog1.ShowDialog() = Windows.Forms.DialogResult.OK Then
            Me.PrintDocument1.DefaultPageSettings = Me.PageSetupDialog1.PageSettings
        End If
    End Sub

    Private Sub ButtonNahledDokumentu_Click(sender As Object, e As EventArgs) Handles ButtonNahledDokumentu.Click
        DOd = datUbytKnihaOd
        DDo = datUbytKnihaDo

        Me.PrintPreviewDialog1.Document = Me.PrintDocument1
        Me.PrintPreviewDialog1.ShowDialog()

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click
        Me.Close()
    End Sub

    Private Sub PrintUbytovaciKnihaKontrola_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub


End Class