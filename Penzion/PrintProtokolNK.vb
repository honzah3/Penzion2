Imports System.Drawing.Printing

Public Class PrintProtokolNK
    Private X As Integer = 0
    Private Y As Integer = 0

    Private PrRadky As Single = 0
    Private PrRadkyCelkem As Single = 0
    Private PrStrana As Integer = 1

    Private Lmargin, Rmargin, Tmargin, Bmargin As Integer
    Private SirkaStranky, VyskaStranky As Integer

    Private PismoHlavicky As Font
    Private PismoNadpisu As Font
    Private PismoPodNadpisu As Font
    Private PismoTabulky As Font
    Private PismoCislaStrany As Font
    Private PismoZahlavi As Font

    'Private CisloZaznamu As Double = 0
    'Private linesPerPage As Single = 0

    Private cn As New ADODB.Connection
    Private rsPNK As New ADODB.Recordset

    Private strZadneZaznamy As Boolean = False

    Private Sub ButtonTisk_Click(sender As Object, e As EventArgs) Handles ButtonTisk.Click

        PrintDocument1.Print()

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click
        Me.Close()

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

        Try

            Me.PrintPreviewDialog1.Document = Me.PrintDocument1
            Me.PrintPreviewDialog1.ShowDialog()

        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Private Sub PrintDocument1_BeginPrint(sender As Object, e As PrintEventArgs) Handles PrintDocument1.BeginPrint

        Try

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
                    SirkaStranky = .Width - Lmargin - Rmargin
                    VyskaStranky = .Height - Tmargin - Bmargin
                Else
                    VyskaStranky = .Width - Lmargin - Rmargin
                    SirkaStranky = .Height - Tmargin - Bmargin
                End If
            End With

            ' Vypočte počet řádků na jednu stránku
            PrRadkyCelkem = (VyskaStranky / 15) - 5

            ' Nastaví stránku a řádky
            PrStrana = 1
            PrRadky = 0
            X = 5
            Y = 0

            PismoNadpisu = New Font("Arial", 20, FontStyle.Bold)
            PismoPodNadpisu = New Font("Arial", 12, FontStyle.Bold)
            PismoHlavicky = New Font("Arial", 10, FontStyle.Regular)
            PismoTabulky = New Font("Arial", 10, FontStyle.Bold)
            PismoCislaStrany = New Font("Arial", 8, FontStyle.Regular)
            PismoZahlavi = New Font("Arial", 8, FontStyle.Regular)

            ' Výběr záznamů z ubytovací knihy
            cn.Open(con)
            rsPNK.Open("tblProtokolNK", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            If rsPNK.BOF And rsPNK.EOF Then
                My.Forms.InfoPrint.Close()
                rsPNK.Close()
                cn.Close()


                strZadneZaznamy = True

                MsgBox("V tabulce Návratového kódu nejsou žádné záznamy.", MsgBoxStyle.Information, "Systémová zpráva")
                Exit Sub

            Else

                strZadneZaznamy = False

                rsPNK.MoveFirst()
                'CisloZaznamu = rsPNK.Fields("ID").Value
            End If

        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument1.PrintPage

        Try

            If strZadneZaznamy = True Then Exit Sub

            'Zapne anti-aliasing textu
            e.Graphics.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAlias
            'Dim units As GraphicsUnit = GraphicsUnit.Millimeter

            X = 0
            Y = 0

            ' ZÁHLAVÍ STRÁNKY
            'Dim textZahlavi As String

            'If strProvozovna = "1" Then
            '    textZahlavi = "Penzion Žlebská Lhotka, Žlebská Lhotka 37, 538 43 Žlebské Chvalovice"
            'Else
            '    textZahlavi = "Penzion a restaurace Žlebská Lhotka, Žlebská Lhotka 35-36, 538 43 Žlebské Chvalovice"
            'End If

            'If strVyber = 1 Then
            '    textZahlavi = "Penzion a restaurace Žlebská Lhotka, Žlebská Lhotka 35-37, 538 43 Žlebské Chvalovice"
            'End If

            '' Vycentrování textu záhlaví
            'Dim stringSize As New SizeF
            'stringSize = e.Graphics.MeasureString(textZahlavi, PismoZahlavi)
            'Dim strSize As String = stringSize.Width
            'X = (e.MarginBounds.Width - stringSize.Width) / 2
            'Dim drawFormat As New StringFormat
            'drawFormat.LineAlignment = StringAlignment.Center
            'e.Graphics.DrawString(textZahlavi, PismoZahlavi, Brushes.Black, X, Y)

            '' Podtržení záhlaví
            'X = 0
            'Y = Y + 10
            'Do While X <= e.MarginBounds.Width
            '    e.Graphics.DrawString("-", PismoTabulky, Brushes.Black, X, Y)
            '    X = X + 4
            'Loop

            ' NADPIS DOKUMENTU
            PrRadky = 1
            If PrStrana = 1 Then
                Y = PrRadky * PismoNadpisu.GetHeight(e.Graphics)
                e.Graphics.DrawString("PROTOKOL NÁVRATOVÉHO KÓDU", PismoNadpisu, Brushes.Black, 0, Y)

                'PrRadky += 1
                'Y = PrRadky * PismoNadpisu.GetHeight(e.Graphics)

                'e.Graphics.DrawString("za období", PismoPodNadpisu, Brushes.Black, 0, Y)
                'e.Graphics.DrawString("od:", PismoPodNadpisu, Brushes.Black, 120, Y)
                ''e.Graphics.DrawString(strDatumFltOd, PismoPodNadpisu, Brushes.Black, 160, Y)
                'e.Graphics.DrawString(DOd, PismoPodNadpisu, Brushes.Black, 160, Y)
                'e.Graphics.DrawString("do:", PismoPodNadpisu, Brushes.Black, 270, Y)
                ''e.Graphics.DrawString(strDatumFltDo, PismoPodNadpisu, Brushes.Black,  310, Y)
                'e.Graphics.DrawString(DDo, PismoPodNadpisu, Brushes.Black, 310, Y)

                PrRadky += 2
            End If

            PrRadky += 2

            ' OBSAH DOKUMENTU
            ' Print each line of the file.
            While PrRadky < PrRadkyCelkem

                Y = PrRadky * PismoHlavicky.GetHeight(e.Graphics)

                If Not rsPNK.BOF And Not rsPNK.EOF Then

                    e.Graphics.DrawString("Událost", PismoHlavicky, Brushes.Black, 0, Y)
                    e.Graphics.DrawString("Návratový kód", PismoHlavicky, Brushes.Black, 150, Y)
                    e.Graphics.DrawString("Návratový kód Old", PismoHlavicky, Brushes.Black, 250, Y)
                    e.Graphics.DrawString("ID objednávky", PismoHlavicky, Brushes.Black, 400, Y)
                    e.Graphics.DrawString("ID zákazníka", PismoHlavicky, Brushes.Black, 500, Y)

                    PrRadky += 1
                    Y = PrRadky * PismoHlavicky.GetHeight(e.Graphics)

                    'strPolozka = "Udalost"
                    If Not IsDBNull(rsPNK.Fields("Udalost").Value) Then
                        e.Graphics.DrawString(rsPNK.Fields("Udalost").Value, PismoTabulky, Brushes.Black, 0, Y)
                    End If

                    PrRadky += 1
                    Y = PrRadky * PismoHlavicky.GetHeight(e.Graphics)

                    'strPolozka = "NavratovyKod"
                    If Not IsDBNull(rsPNK.Fields("NavratovyKod").Value) Then
                        e.Graphics.DrawString(rsPNK.Fields("NavratovyKod").Value, PismoTabulky, Brushes.Black, 150, Y)
                    End If

                    'strPolozka = "NavratovyKodOld"
                    If Not IsDBNull(rsPNK.Fields("NavratovyKodOld").Value) Then
                        e.Graphics.DrawString(rsPNK.Fields("NavratovyKodOld").Value, PismoTabulky, Brushes.Black, 250, Y)
                    End If

                    'strPolozka = "ID_Objednavka"
                    If Not IsDBNull(rsPNK.Fields("ID_Objednavka").Value) Then
                        e.Graphics.DrawString(rsPNK.Fields("ID_Objednavka").Value, PismoTabulky, Brushes.Black, 400, Y)
                    End If

                    'strPolozka = "ID_Zakaznik"
                    If Not IsDBNull(rsPNK.Fields("ID_Zakaznik").Value) Then
                        e.Graphics.DrawString(rsPNK.Fields("ID_Zakaznik").Value, PismoTabulky, Brushes.Black, 500, Y)
                    End If

                    PrRadky += 1.5
                    Y = PrRadky * PismoHlavicky.GetHeight(e.Graphics)

                    PrRadky += 1.5
                    Y = PrRadky * PismoTabulky.GetHeight(e.Graphics)


                    rsPNK.MoveNext()
                    If rsPNK.BOF And rsPNK.EOF Then
                        Exit While
                    End If
                Else

                    Exit While
                End If

            End While

            ' If more lines exist, print another page.
            If Not rsPNK.BOF And Not rsPNK.EOF Then
                e.Graphics.DrawString("Strana " & PrStrana, PismoCislaStrany, Brushes.Black, (e.MarginBounds.Width / 2) - 30, e.PageBounds.Height - 130)
                PrStrana += 1
                e.HasMorePages = True
            Else
                e.Graphics.DrawString("Strana " & PrStrana, PismoCislaStrany, Brushes.Black, (e.MarginBounds.Width / 2) - 30, e.PageBounds.Height - 130)
                e.HasMorePages = False
                rsPNK.Close()
                cn.Close()


            End If

        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Private Sub PrintDocument1_EndPrint(sender As Object, e As PrintEventArgs) Handles PrintDocument1.EndPrint

        If strZadneZaznamy = False Then
            My.Forms.InfoPrint.Close()
            Me.ButtonKonec.Focus()

        Else
            Me.Close()

        End If

    End Sub

    Private Sub PrintProtokolNK_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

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

    Private Sub PrintProtokolNK_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

    Private Sub PrintProtokolNK_Load(sender As Object, e As EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

    End Sub


End Class