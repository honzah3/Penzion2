Imports System.Drawing.Printing

Public Class PrintUcty
    Private X As Integer = 0
    Private Y As Integer = 0

    Private GridMyData As DataGridView = My.Forms.Pomocny.PomocnaDataGridView

    ' Určuje celkový počet vytisknutých řádek
    Private PrRadky As Single = 0
    ' Určuje číslo aktuálně tisknuté stránky
    Private PrStrana As Integer = 1
    ' Určuje počet řádků na jednu stránku
    Private PrRadkyCelkem As Single

    Private Lmargin, Rmargin, Tmargin, Bmargin As Integer
    Private SirkaStranky, VyskaStranky As Integer

    Private PísmoNadpisu As New Font("Arial", 16, FontStyle.Bold)
    Private PísmoPodNadpisu As New Font("Arial", 12, FontStyle.Bold)
    Private PísmoHlavicky As New Font("Arial", 10, FontStyle.Bold)
    Private PísmoTabulky As New Font("Arial", 10)
    Private PísmoCislaStrany As New Font("Arial", 10, GraphicsUnit.Point)
    Private PísmoCeny As New Font("Arial", 12, FontStyle.Bold)

    Private row As Integer = 0

    Private Mena As String = 0

    Private Sub ButtonKonec_Click(sender As System.Object, e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub ButtonTisk_Click(sender As System.Object, e As System.EventArgs) Handles ButtonTisk.Click

        PrintDocument1.Print()

    End Sub

    Private Sub ButtonPrintDialog1_Click(sender As System.Object, e As System.EventArgs) Handles ButtonPrintDialog1.Click

        Me.PrintDialog1.ShowDialog()

    End Sub

    Private Sub ButtonPageSetupDialog1_Click(sender As System.Object, e As System.EventArgs) Handles ButtonPageSetupDialog1.Click

        Me.PageSetupDialog1.PageSettings = Me.PrintDocument1.DefaultPageSettings

        If Me.PageSetupDialog1.ShowDialog() = Windows.Forms.DialogResult.OK Then
            Me.PrintDocument1.DefaultPageSettings = Me.PageSetupDialog1.PageSettings
        End If

    End Sub

    Private Sub ButtonPrintPreviewDialog1_Click(sender As System.Object, e As System.EventArgs) Handles ButtonPrintPreviewDialog1.Click

        Me.PrintPreviewDialog1.Document = Me.PrintDocument1
        Me.PrintPreviewDialog1.ShowDialog()

    End Sub

    Private Sub PrintDocument1_BeginPrint(sender As Object, e As System.Drawing.Printing.PrintEventArgs) Handles PrintDocument1.BeginPrint

        Me.PrintPreviewDialog1.WindowState = FormWindowState.Maximized
        My.Forms.InfoPrint.Show()
        Application.DoEvents()

        ' Načte okraje do lokálních proměnných
        With PrintDocument1.DefaultPageSettings.Margins
            Lmargin = .Left
            Rmargin = .Right
            Tmargin = .Top
            Bmargin = .Bottom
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
        PrRadkyCelkem = (VyskaStranky / 30) - 1

        PrStrana = 1
        PrRadky = 0
        row = 0
        X = 5
        Y = 0

        GridMyData = My.Forms.Pomocny.PomocnaDataGridView

    End Sub

    Private Sub PrintDocument1_EndPrint(sender As Object, e As System.Drawing.Printing.PrintEventArgs) Handles PrintDocument1.EndPrint

        My.Forms.InfoPrint.Close()
        Me.ButtonKonec.Select()

    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage

        Try

            'Zapne anti-aliasing textu
            e.Graphics.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAlias

            Y = 0
            If PrStrana = 1 Then

                ' Nadpis dokumentu
                e.Graphics.DrawString("ÚČET ZA UBYTOVÁNÍ", PísmoNadpisu, Brushes.Black, 0, Y)
                Y = Y + 30
                e.Graphics.DrawString("V PENZIONU ŽLEBSKÁ LHOTKA", PísmoPodNadpisu, Brushes.Black, 0, Y)
                Y = Y + 60

                'MsgBox(GridMyData.RowCount)

                e.Graphics.DrawString("Zákazník:", PísmoHlavicky, Brushes.Black, X, Y)
                e.Graphics.DrawString(CStr(GridMyData.Rows(0).Cells(3).Value).Trim(), PísmoTabulky, Brushes.Black, X + 200, Y)
                Y = Y + 30
                e.Graphics.DrawString("Termín pobytu:", PísmoHlavicky, Brushes.Black, X, Y)
                e.Graphics.DrawString(CStr(GridMyData.Rows(0).Cells(4).Value).Trim() & " - " & CStr(GridMyData.Rows(0).Cells(5).Value).Trim(), PísmoTabulky, Brushes.Black, X + 200, Y)
                Y = Y + 20
                e.Graphics.DrawString("Počet nocí celkem: ", PísmoHlavicky, Brushes.Black, X, Y)
                e.Graphics.DrawString(CStr(GridMyData.Rows(0).Cells(6).Value).Trim(), PísmoTabulky, Brushes.Black, X + 200, Y)
                Y = Y + 30

                e.Graphics.DrawString("Počet ubytovaných celkem: ", PísmoHlavicky, Brushes.Black, X, Y)
                e.Graphics.DrawString(CStr(GridMyData.Rows(0).Cells(7).Value).Trim(), PísmoTabulky, Brushes.Black, X + 200, Y)
                Y = Y + 20

                e.Graphics.DrawString("z toho", PísmoHlavicky, Brushes.Black, X, Y)
                Y = Y + 20
                'PrRadky += 2

                Dim strPocetOsob As Integer = 0
                For i As Integer = 0 To GridMyData.RowCount - 1
                    strPocetOsob = strPocetOsob + CStr(GridMyData.Rows(i).Cells(12).Value).Trim()
                Next i
                e.Graphics.DrawString("Dospělí: ", PísmoHlavicky, Brushes.Black, X, Y)
                'e.Graphics.DrawString(CStr(GridMyData.Rows(0).Cells(12).Value).Trim(), PísmoTabulky, Brushes.Black, X + 200, Y)
                e.Graphics.DrawString(strPocetOsob, PísmoTabulky, Brushes.Black, X + 200, Y)
                Y = Y + 20
                'PrRadky += 2

                strPocetOsob = 0
                For i As Integer = 0 To GridMyData.RowCount - 1
                    strPocetOsob = strPocetOsob + CStr(GridMyData.Rows(i).Cells(14).Value).Trim()
                Next i
                e.Graphics.DrawString("Děti 6-15: ", PísmoHlavicky, Brushes.Black, X, Y)
                'e.Graphics.DrawString(CStr(GridMyData.Rows(0).Cells(14).Value).Trim(), PísmoTabulky, Brushes.Black, X + 200, Y)
                e.Graphics.DrawString(strPocetOsob, PísmoTabulky, Brushes.Black, X + 200, Y)
                Y = Y + 20
                'PrRadky += 2

                strPocetOsob = 0
                For i As Integer = 0 To GridMyData.RowCount - 1
                    strPocetOsob = strPocetOsob + CStr(GridMyData.Rows(i).Cells(16).Value).Trim()
                Next i
                e.Graphics.DrawString("Děti 2-6: ", PísmoHlavicky, Brushes.Black, X, Y)
                'e.Graphics.DrawString(CStr(GridMyData.Rows(0).Cells(16).Value).Trim(), PísmoTabulky, Brushes.Black, X + 200, Y)
                e.Graphics.DrawString(strPocetOsob, PísmoTabulky, Brushes.Black, X + 200, Y)
                Y = Y + 20
                'PrRadky += 2

                strPocetOsob = 0
                For i As Integer = 0 To GridMyData.RowCount - 1
                    strPocetOsob = strPocetOsob + CStr(GridMyData.Rows(i).Cells(18).Value).Trim()
                Next i
                e.Graphics.DrawString("Děti 0-2: ", PísmoHlavicky, Brushes.Black, X, Y)
                'e.Graphics.DrawString(CStr(GridMyData.Rows(0).Cells(18).Value).Trim(), PísmoTabulky, Brushes.Black, X + 200, Y)
                e.Graphics.DrawString(strPocetOsob, PísmoTabulky, Brushes.Black, X + 200, Y)
                Y = Y + 45
                'PrRadky += 2


                If GridMyData.Rows(0).Cells(8).Value > 0 Then
                    ' Hlavička tabulky - nic když cena za celý dům
                    e.Graphics.DrawString("Pokoj", PísmoHlavicky, Brushes.Black, X, Y)
                    e.Graphics.DrawString("Počet nocí", PísmoHlavicky, Brushes.Black, X + 100, Y)
                    e.Graphics.DrawString("Počet", PísmoHlavicky, Brushes.Black, X + 220, Y)
                    e.Graphics.DrawString("Cena", PísmoHlavicky, Brushes.Black, X + 350, Y)

                    If Not IsDBNull(GridMyData.Rows(row).Cells(34).Value) Then
                        e.Graphics.DrawString("Jméno", PísmoHlavicky, Brushes.Black, X + 450, Y)
                    End If

                    Y = Y + 20
                    e.Graphics.DrawString("ubytovaných", PísmoHlavicky, Brushes.Black, X + 220, Y)

                    Y = Y + 30
                    PrRadky = 8
                Else
                    Y = Y + 10
                    e.Graphics.DrawString("Cena za celý dům:", PísmoHlavicky, Brushes.Black, X, Y)
                    Y = Y + 20
                End If

            End If

            ' Tabulka
            Do While row < GridMyData.RowCount
                If GridMyData.Rows(row).Cells(8).Value > 0 Then

                    e.Graphics.DrawString(CStr(GridMyData.Rows(row).Cells(8).Value).Trim(), PísmoTabulky, Brushes.Black, X, Y)
                    e.Graphics.DrawString(CStr(GridMyData.Rows(row).Cells(10).Value).Trim(), PísmoTabulky, Brushes.Black, X + 130, Y)
                    e.Graphics.DrawString(CStr(GridMyData.Rows(row).Cells(9).Value).Trim(), PísmoTabulky, Brushes.Black, X + 250, Y)

                    Mena = FormatCurrency(GridMyData.Rows(row).Cells(11).Value, 2, TriState.False, TriState.False, TriState.True)
                    If Mena.StartsWith(",") Or Mena.StartsWith(".") Then Mena = "0" & Mena
                    e.Graphics.DrawString(Mena, PísmoTabulky, Brushes.Black, X + 350, Y)

                    If Not IsDBNull(GridMyData.Rows(row).Cells(34).Value) Then
                        e.Graphics.DrawString(CStr(GridMyData.Rows(row).Cells(34).Value).Trim(), PísmoTabulky, Brushes.Black, X + 450, Y)
                    End If

                    Y = Y + 25
                End If

                row += 1
                PrRadky += 1
                ' Kontrola konce stránky
                If PrRadky + 15 >= (PrStrana * PrRadkyCelkem) Then Exit Do
            Loop

            'End If

            ' Nová stránka
            If GridMyData.RowCount - 1 > PrRadky + 15 Then

                e.Graphics.DrawString("Strana " & PrStrana, PísmoCislaStrany, Brushes.Black, (SirkaStranky / 2) - 30, VyskaStranky)

                e.HasMorePages = True
                PrStrana += 1
                Y = 0
            Else
                e.Graphics.DrawString("Strana " & PrStrana, PísmoCislaStrany, Brushes.Black, (SirkaStranky / 2) - 30, VyskaStranky)
                e.HasMorePages = False
            End If

            ' Souhrnné částky

            If GridMyData.Rows(0).Cells(35).Value = True Then
                Y = Y + 20
                e.Graphics.DrawString("CENA ZA PRONÁJEM CELÉHO DOMU", PísmoHlavicky, Brushes.Black, X, Y)
                Y = Y + 20
            End If

            If row = GridMyData.RowCount Then
                ' Sleva
                If IsDBNull(GridMyData.Rows(0).Cells(28).Value) Then GridMyData.Rows(0).Cells(28).Value = 0

                If GridMyData.Rows(0).Cells(28).Value > 0 Then
                    Y = Y + 30
                    e.Graphics.DrawString("Sleva v %: ", PísmoHlavicky, Brushes.Black, X, Y)
                    e.Graphics.DrawString(CStr(GridMyData.Rows(0).Cells(27).Value).Trim() & " %", PísmoTabulky, Brushes.Black, X + 170, Y)
                    Y = Y + 20

                    e.Graphics.DrawString("Sleva v Kč: ", PísmoHlavicky, Brushes.Black, X, Y)
                    Mena = FormatCurrency(GridMyData.Rows(0).Cells(28).Value, 2, TriState.False, TriState.False, TriState.True)
                    If Mena.StartsWith(",") Or Mena.StartsWith(".") Then Mena = "0" & Mena
                    e.Graphics.DrawString(Mena, PísmoTabulky, Brushes.Black, X + 170, Y)
                    Y = Y + 20
                End If

                Y = Y + 30
                    e.Graphics.DrawString("Cena bez DPH:", PísmoCeny, Brushes.Black, X, Y)
                    Mena = FormatCurrency(GridMyData.Rows(0).Cells(31).Value, 2, TriState.False, TriState.False, TriState.True)
                    If Mena.StartsWith(",") Or Mena.StartsWith(".") Then Mena = "0" & Mena
                    e.Graphics.DrawString(Mena, PísmoCeny, Brushes.Black, X + 170, Y)
                Y = Y + 25

                e.Graphics.DrawString("DPH:", PísmoCeny, Brushes.Black, X, Y)
                    Mena = FormatCurrency(GridMyData.Rows(0).Cells(30).Value, 2, TriState.False, TriState.False, TriState.True)
                    If Mena.StartsWith(",") Or Mena.StartsWith(".") Then Mena = "0" & Mena
                    e.Graphics.DrawString(Mena, PísmoCeny, Brushes.Black, X + 170, Y)
                Y = Y + 25

                e.Graphics.DrawString("Cena včetně DPH: ", PísmoCeny, Brushes.Black, X, Y)
                    Mena = FormatCurrency(GridMyData.Rows(0).Cells(29).Value, 2, TriState.False, TriState.False, TriState.True)
                    If Mena.StartsWith(",") Or Mena.StartsWith(".") Then Mena = "0" & Mena
                    e.Graphics.DrawString(Mena, PísmoCeny, Brushes.Black, X + 170, Y)
                    Y = Y + 30
                End If

        Catch

            MsgBox("Chyba přípravy tisku.", MsgBoxStyle.Critical, "Systémová zpráva")
            Me.ButtonKonec.Select()
        End Try

    End Sub

    Private Sub PrintDocument2_BeginPrint(sender As Object, e As System.Drawing.Printing.PrintEventArgs) Handles PrintDocument2.BeginPrint

        Me.PrintPreviewDialog2.WindowState = FormWindowState.Maximized
        My.Forms.InfoPrint.Show()
        Application.DoEvents()

        ' Načte okraje do lokálních proměnných
        With PrintDocument2.DefaultPageSettings.Margins
            Lmargin = .Left
            Rmargin = .Right
            Tmargin = .Top
            Bmargin = .Bottom
        End With

        ' Převezme nastavení okrajů z originálního nastavení
        PrintDocument2.OriginAtMargins = True

        ' Vypočte šířku a výšku stránky 
        With PrintDocument2.DefaultPageSettings.PaperSize
            If PrintDocument2.DefaultPageSettings.Landscape = False Then
                SirkaStranky = .Width - Lmargin - Rmargin
                VyskaStranky = .Height - Tmargin - Bmargin
            Else
                VyskaStranky = .Width - Lmargin - Rmargin
                SirkaStranky = .Height - Tmargin - Bmargin
            End If
        End With

        ' Vypočte počet řádků na jednu stránku
        PrRadkyCelkem = (VyskaStranky / 30) - 1

        PrStrana = 1
        PrRadky = 0
        row = 0
        X = 5
        Y = 0

        GridMyData = My.Forms.Pomocny.PomocnaDataGridView

    End Sub

    Private Sub PrintDocument2_EndPrint(sender As Object, e As System.Drawing.Printing.PrintEventArgs) Handles PrintDocument2.EndPrint

        My.Forms.InfoPrint.Close()
        Me.ButtonKonec.Select()

    End Sub

    Private Sub PrintDocument2_PrintPage(sender As System.Object, e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocument2.PrintPage

        Try

            GridMyData = My.Forms.Pomocny.PomocnaDataGridView

            'Zapne anti-aliasing textu
            e.Graphics.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAlias

            Y = 0
            If PrStrana = 1 Then

                ' Nadpis dokumentu
                e.Graphics.DrawString("PODROBNÝ ROZPIS ÚČTU ZA UBYTOVÁNÍ", PísmoNadpisu, Brushes.Black, 0, Y)
                Y = Y + 30
                'PrRadky += 1
                e.Graphics.DrawString("V PENZIONU ŽLEBSKÁ LHOTKA", PísmoPodNadpisu, Brushes.Black, 0, Y)
                Y = Y + 60
                'PrRadky += 4

                e.Graphics.DrawString("Zákazník:", PísmoHlavicky, Brushes.Black, X, Y)
                e.Graphics.DrawString(CStr(GridMyData.Rows(0).Cells(3).Value).Trim(), PísmoTabulky, Brushes.Black, X + 200, Y)
                Y = Y + 30
                'PrRadky += 1

                e.Graphics.DrawString("Termín pobytu:", PísmoHlavicky, Brushes.Black, X, Y)
                e.Graphics.DrawString(CStr(GridMyData.Rows(0).Cells(4).Value).Trim() & " - " & CStr(GridMyData.Rows(0).Cells(5).Value).Trim(), PísmoTabulky, Brushes.Black, X + 200, Y)
                Y = Y + 20
                'PrRadky += 1

                e.Graphics.DrawString("Počet nocí celkem: ", PísmoHlavicky, Brushes.Black, X, Y)
                e.Graphics.DrawString(CStr(GridMyData.Rows(0).Cells(6).Value).Trim(), PísmoTabulky, Brushes.Black, X + 200, Y)
                Y = Y + 30
                'PrRadky += 1

                e.Graphics.DrawString("Počet ubytovaných celkem: ", PísmoHlavicky, Brushes.Black, X, Y)
                e.Graphics.DrawString(CStr(GridMyData.Rows(0).Cells(7).Value).Trim(), PísmoTabulky, Brushes.Black, X + 200, Y)
                Y = Y + 20
                'PrRadky += 2

                e.Graphics.DrawString("z toho", PísmoHlavicky, Brushes.Black, X, Y)
                Y = Y + 20
                'PrRadky += 2

                Dim strPocetOsob As Integer = 0
                For i As Integer = 0 To GridMyData.RowCount - 1
                    strPocetOsob = strPocetOsob + CStr(GridMyData.Rows(i).Cells(12).Value).Trim()
                Next i
                e.Graphics.DrawString("Dospělí: ", PísmoHlavicky, Brushes.Black, X, Y)
                'e.Graphics.DrawString(CStr(GridMyData.Rows(0).Cells(12).Value).Trim(), PísmoTabulky, Brushes.Black, X + 200, Y)
                e.Graphics.DrawString(strPocetOsob, PísmoTabulky, Brushes.Black, X + 200, Y)
                Y = Y + 20
                'PrRadky += 2

                strPocetOsob = 0
                For i As Integer = 0 To GridMyData.RowCount - 1
                    strPocetOsob = strPocetOsob + CStr(GridMyData.Rows(i).Cells(14).Value).Trim()
                Next i
                e.Graphics.DrawString("Děti 6-15: ", PísmoHlavicky, Brushes.Black, X, Y)
                'e.Graphics.DrawString(CStr(GridMyData.Rows(0).Cells(14).Value).Trim(), PísmoTabulky, Brushes.Black, X + 200, Y)
                e.Graphics.DrawString(strPocetOsob, PísmoTabulky, Brushes.Black, X + 200, Y)
                Y = Y + 20
                'PrRadky += 2

                strPocetOsob = 0
                For i As Integer = 0 To GridMyData.RowCount - 1
                    strPocetOsob = strPocetOsob + CStr(GridMyData.Rows(i).Cells(16).Value).Trim()
                Next i
                e.Graphics.DrawString("Děti 2-6: ", PísmoHlavicky, Brushes.Black, X, Y)
                'e.Graphics.DrawString(CStr(GridMyData.Rows(0).Cells(16).Value).Trim(), PísmoTabulky, Brushes.Black, X + 200, Y)
                e.Graphics.DrawString(strPocetOsob, PísmoTabulky, Brushes.Black, X + 200, Y)
                Y = Y + 20
                'PrRadky += 2

                strPocetOsob = 0
                For i As Integer = 0 To GridMyData.RowCount - 1
                    strPocetOsob = strPocetOsob + CStr(GridMyData.Rows(i).Cells(18).Value).Trim()
                Next i
                e.Graphics.DrawString("Děti 0-2: ", PísmoHlavicky, Brushes.Black, X, Y)
                'e.Graphics.DrawString(CStr(GridMyData.Rows(0).Cells(18).Value).Trim(), PísmoTabulky, Brushes.Black, X + 200, Y)
                e.Graphics.DrawString(strPocetOsob, PísmoTabulky, Brushes.Black, X + 200, Y)
                Y = Y + 30
                'PrRadky += 2



                ' Sleva
                If IsDBNull(GridMyData.Rows(0).Cells(28).Value) Then GridMyData.Rows(0).Cells(28).Value = 0

                If GridMyData.Rows(0).Cells(28).Value > 0 Then
                    e.Graphics.DrawString("Sleva v %: ", PísmoHlavicky, Brushes.Black, X, Y)
                    e.Graphics.DrawString(CStr(GridMyData.Rows(0).Cells(27).Value).Trim() & " %", PísmoTabulky, Brushes.Black, X + 170, Y)
                    Y = Y + 20
                    'PrRadky += 1

                    Mena = FormatCurrency(GridMyData.Rows(0).Cells(28).Value, 2, TriState.False, TriState.False, TriState.True)
                    If Mena.StartsWith(",") Or Mena.StartsWith(".") Then Mena = "0" & Mena
                    e.Graphics.DrawString("Sleva v Kč: ", PísmoHlavicky, Brushes.Black, X, Y)
                    e.Graphics.DrawString(Mena, PísmoTabulky, Brushes.Black, X + 170, Y)
                    Y = Y + 30
                    'PrRadky += 2
                End If

                ' Souhrnné částky
                Y = Y + 20
                'PrRadky += 1

                If GridMyData.Rows(0).Cells(35).Value = True Then
                    e.Graphics.DrawString("CENA ZA PRONÁJEM CELÉHO DOMU", PísmoHlavicky, Brushes.Black, X, Y)
                    Y = Y + 30
                    'PrRadky += 2
                End If

                Mena = FormatCurrency(GridMyData.Rows(0).Cells(31).Value, 2, TriState.False, TriState.False, TriState.True)
                If Mena.StartsWith(",") Or Mena.StartsWith(".") Then Mena = "0" & Mena
                e.Graphics.DrawString("Cena bez DPH:", PísmoCeny, Brushes.Black, X, Y)
                e.Graphics.DrawString(Mena, PísmoCeny, Brushes.Black, X + 170, Y)
                Y = Y + 25
                'PrRadky += 1

                Mena = FormatCurrency(GridMyData.Rows(0).Cells(30).Value, 2, TriState.False, TriState.False, TriState.True)
                If Mena.StartsWith(",") Or Mena.StartsWith(".") Then Mena = "0" & Mena
                e.Graphics.DrawString("DPH:", PísmoCeny, Brushes.Black, X, Y)
                e.Graphics.DrawString(Mena, PísmoCeny, Brushes.Black, X + 170, Y)
                Y = Y + 25
                'PrRadky += 1

                Mena = FormatCurrency(GridMyData.Rows(0).Cells(29).Value, 2, TriState.False, TriState.False, TriState.True)
                If Mena.StartsWith(",") Or Mena.StartsWith(".") Then Mena = "0" & Mena
                e.Graphics.DrawString("Cena včetně DPH: ", PísmoCeny, Brushes.Black, X, Y)
                e.Graphics.DrawString(Mena, PísmoCeny, Brushes.Black, X + 170, Y)
                Y = Y + 50
                'PrRadky += 4
            End If

            ' Tabulka
            Do While row < GridMyData.RowCount

                e.Graphics.DrawString("Pokoj:", PísmoHlavicky, Brushes.Black, X, Y)
                e.Graphics.DrawString(CStr(GridMyData.Rows(row).Cells(8).Value).Trim(), PísmoTabulky, Brushes.Black, X + 50, Y)
                e.Graphics.DrawString("Počet nocí:", PísmoHlavicky, Brushes.Black, X + 100, Y)
                e.Graphics.DrawString(CStr(GridMyData.Rows(row).Cells(10).Value).Trim(), PísmoTabulky, Brushes.Black, X + 180, Y)
                e.Graphics.DrawString("Ubytovaných:", PísmoHlavicky, Brushes.Black, X + 210, Y)
                e.Graphics.DrawString(CStr(GridMyData.Rows(row).Cells(9).Value).Trim(), PísmoTabulky, Brushes.Black, X + 310, Y)

                e.Graphics.DrawString("Cena:", PísmoHlavicky, Brushes.Black, X + 340, Y)
                Mena = FormatCurrency(GridMyData.Rows(row).Cells(11).Value, 2, TriState.False, TriState.False, TriState.True)
                If Mena.StartsWith(",") Or Mena.StartsWith(".") Then Mena = "0" & Mena
                e.Graphics.DrawString(Mena, PísmoTabulky, Brushes.Black, X + 390, Y)

                If Not IsDBNull(GridMyData.Rows(row).Cells(34).Value) Then
                    e.Graphics.DrawString(CStr(GridMyData.Rows(row).Cells(34).Value).Trim(), PísmoTabulky, Brushes.Black, X + 480, Y)
                End If

                Y = Y + 35
                PrRadky += 1

                Dim A As Integer = X + 90
                Dim B As Integer = X + 200
                Dim C As Integer = X + 280
                Dim D As Integer = X + 390


                If GridMyData.Rows(row).Cells(12).Value > 0 Then
                    e.Graphics.DrawString("Počet dospělí:", PísmoTabulky, Brushes.Black, A, Y)
                    e.Graphics.DrawString(CStr(GridMyData.Rows(row).Cells(12).Value).Trim(), PísmoTabulky, Brushes.Black, B, Y)
                    e.Graphics.DrawString("Cena dospělí:", PísmoTabulky, Brushes.Black, C, Y)
                    Mena = FormatCurrency(GridMyData.Rows(row).Cells(13).Value, 2, TriState.False, TriState.False, TriState.True)
                    If Mena.StartsWith(",") Or Mena.StartsWith(".") Then Mena = "0" & Mena
                    e.Graphics.DrawString(Mena, PísmoTabulky, Brushes.Black, D, Y)
                    Y = Y + 20
                    PrRadky += 1
                End If

                If GridMyData.Rows(row).Cells(14).Value > 0 Then
                    e.Graphics.DrawString("Počet děti 6-15:", PísmoTabulky, Brushes.Black, A, Y)
                    e.Graphics.DrawString(CStr(GridMyData.Rows(row).Cells(14).Value).Trim(), PísmoTabulky, Brushes.Black, B, Y)
                    e.Graphics.DrawString("Cena děti 6-15:", PísmoTabulky, Brushes.Black, C, Y)
                    Mena = FormatCurrency(GridMyData.Rows(row).Cells(15).Value, 2, TriState.False, TriState.False, TriState.True)
                    If Mena.StartsWith(",") Or Mena.StartsWith(".") Then Mena = "0" & Mena
                    e.Graphics.DrawString(Mena, PísmoTabulky, Brushes.Black, D, Y)
                    Y = Y + 20
                    PrRadky += 1
                End If


                If GridMyData.Rows(row).Cells(16).Value > 0 Then
                    e.Graphics.DrawString("Počet děti 2-6:", PísmoTabulky, Brushes.Black, A, Y)
                    e.Graphics.DrawString(CStr(GridMyData.Rows(row).Cells(16).Value).Trim(), PísmoTabulky, Brushes.Black, B, Y)
                    e.Graphics.DrawString("Cena děti 2-6:", PísmoTabulky, Brushes.Black, C, Y)
                    Mena = FormatCurrency(GridMyData.Rows(row).Cells(17).Value, 2, TriState.False, TriState.False, TriState.True)
                    If Mena.StartsWith(",") Or Mena.StartsWith(".") Then Mena = "0" & Mena
                    e.Graphics.DrawString(Mena, PísmoTabulky, Brushes.Black, D, Y)
                    Y = Y + 20
                    PrRadky += 1
                End If


                If GridMyData.Rows(row).Cells(18).Value > 0 Then
                    e.Graphics.DrawString("Počet děti 0-2:", PísmoTabulky, Brushes.Black, A, Y)
                    e.Graphics.DrawString(CStr(GridMyData.Rows(row).Cells(18).Value).Trim(), PísmoTabulky, Brushes.Black, B, Y)
                    e.Graphics.DrawString("Cena děti 0-2:", PísmoTabulky, Brushes.Black, C, Y)
                    Mena = FormatCurrency(GridMyData.Rows(row).Cells(19).Value, 2, TriState.False, TriState.False, TriState.True)
                    If Mena.StartsWith(",") Or Mena.StartsWith(".") Then Mena = "0" & Mena
                    e.Graphics.DrawString(Mena, PísmoTabulky, Brushes.Black, D, Y)
                    Y = Y + 20
                    PrRadky += 1
                End If

                If GridMyData.Rows(row).Cells(20).Value > 0 And GridMyData.Rows(row).Cells(21).Value > 0 Then
                    e.Graphics.DrawString("Počet přistýlek:", PísmoTabulky, Brushes.Black, A, Y)
                    e.Graphics.DrawString(CStr(GridMyData.Rows(row).Cells(20).Value).Trim(), PísmoTabulky, Brushes.Black, B, Y)
                    e.Graphics.DrawString("Cena přistýlek:", PísmoTabulky, Brushes.Black, C, Y)
                    Mena = FormatCurrency(GridMyData.Rows(row).Cells(21).Value, 2, TriState.False, TriState.False, TriState.True)
                    If Mena.StartsWith(",") Or Mena.StartsWith(".") Then Mena = "0" & Mena
                    e.Graphics.DrawString(Mena, PísmoTabulky, Brushes.Black, D, Y)
                    Y = Y + 20
                    PrRadky += 1
                End If

                If GridMyData.Rows(row).Cells(22).Value > 0 Then
                    e.Graphics.DrawString("Počet psů:", PísmoTabulky, Brushes.Black, A, Y)
                    e.Graphics.DrawString(CStr(GridMyData.Rows(row).Cells(22).Value).Trim(), PísmoTabulky, Brushes.Black, B, Y)
                    e.Graphics.DrawString("Cena psů:", PísmoTabulky, Brushes.Black, C, Y)
                    Mena = FormatCurrency(GridMyData.Rows(row).Cells(23).Value, 2, TriState.False, TriState.False, TriState.True)
                    If Mena.StartsWith(",") Or Mena.StartsWith(".") Then Mena = "0" & Mena
                    e.Graphics.DrawString(Mena, PísmoTabulky, Brushes.Black, D, Y)
                    Y = Y + 20
                    PrRadky += 1
                End If

                Y = Y + 40
                row += 1
                PrRadky += 1

                ' Kontrola konce stránky
                If PrRadky + 15 >= (PrStrana * PrRadkyCelkem) Then Exit Do

            Loop

            ' Nová stránka
            If PrRadkyCelkem <= PrRadky + 15 Then
                'If PrRadkyCelkem <= PrRadky Then

                e.Graphics.DrawString("Strana " & PrStrana, PísmoCislaStrany, Brushes.Black, (SirkaStranky / 2) - 30, VyskaStranky)

                e.HasMorePages = True
                PrStrana += 1
                PrRadky = 1
                Y = 0
            Else
                e.Graphics.DrawString("Strana " & PrStrana, PísmoCislaStrany, Brushes.Black, (SirkaStranky / 2) - 30, VyskaStranky)
                e.HasMorePages = False
            End If

        Catch ex As Exception

            MsgBox("Chyba přípravy tisku." & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Systémová zpráva")
            Me.ButtonKonec.Select()
        End Try

    End Sub

    Private Sub ButtonTiskPodrobne_Click(sender As System.Object, e As System.EventArgs) Handles ButtonTiskPodrobne.Click

        PrintDocument2.Print()

    End Sub

    Private Sub ButtonPrintDialog2_Click(sender As System.Object, e As System.EventArgs) Handles ButtonPrintDialog2.Click

        Me.PrintDialog2.ShowDialog()

    End Sub

    Private Sub ButtonPageSetupDialog2_Click(sender As System.Object, e As System.EventArgs) Handles ButtonPageSetupDialog2.Click

        Me.PageSetupDialog2.PageSettings = Me.PrintDocument2.DefaultPageSettings

        If Me.PageSetupDialog2.ShowDialog() = Windows.Forms.DialogResult.OK Then
            Me.PrintDocument2.DefaultPageSettings = Me.PageSetupDialog2.PageSettings
        End If

    End Sub

    Private Sub ButtonPrintPreviewDialog2_Click(sender As System.Object, e As System.EventArgs) Handles ButtonPrintPreviewDialog2.Click

        Me.PrintPreviewDialog2.Document = Me.PrintDocument2
        Me.PrintPreviewDialog2.ShowDialog()

    End Sub

    Private Sub PrintUcty_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown


        ' F4 - Výběr tiskárny 1
        If e.KeyCode = Keys.F4 Then
            Me.PrintDialog1.ShowDialog()
        End If

        ' F5 - Nastavení stránky 1
        If e.KeyCode = Keys.F5 Then
            Me.PageSetupDialog1.PageSettings = Me.PrintDocument1.DefaultPageSettings

            If Me.PageSetupDialog1.ShowDialog() = Windows.Forms.DialogResult.OK Then
                Me.PrintDocument1.DefaultPageSettings = Me.PageSetupDialog1.PageSettings
            End If
        End If

        ' F6 - Náhled dokumentu 1
        If e.KeyCode = Keys.F6 Then
            Me.PrintPreviewDialog1.Document = Me.PrintDocument1
            Me.PrintPreviewDialog1.ShowDialog()
        End If

        ' F7 - Výběr tiskárny 2
        If e.KeyCode = Keys.F7 Then
            Me.PrintDialog2.ShowDialog()
        End If

        ' F8 - Nastavení stránky 2
        If e.KeyCode = Keys.F8 Then
            Me.PageSetupDialog2.PageSettings = Me.PrintDocument2.DefaultPageSettings

            If Me.PageSetupDialog2.ShowDialog() = Windows.Forms.DialogResult.OK Then
                Me.PrintDocument2.DefaultPageSettings = Me.PageSetupDialog2.PageSettings
            End If
        End If

        ' F9 - Náhled dokumentu 2
        If e.KeyCode = Keys.F9 Then
            Me.PrintPreviewDialog2.Document = Me.PrintDocument2
            Me.PrintPreviewDialog2.ShowDialog()
        End If

        'F10 - Tisk
        If e.KeyCode = Keys.F10 Then
            PrintDocument1.Print()
        End If

        ' F11 - Tisk podrobně
        If e.KeyCode = Keys.F11 Then
            PrintDocument2.Print()
        End If

        ' Otevření formuláře Pomocny
        If e.Alt And e.KeyCode = Keys.Q Then
            My.Forms.Pomocny.Show()
        End If

    End Sub

    Private Sub PrintUcty_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

        My.Forms.Pomocny.TblPomocnaTableAdapter.Fill(My.Forms.Pomocny.DataPenzionDataSet.tblPomocna)
        'My.Forms.Pomocny.Show()
        'My.Forms.Pomocny.Hide()


        If GridMyData.RowCount = 0 Then

            Me.ButtonPageSetupDialog1.Enabled = False
            Me.ButtonPageSetupDialog2.Enabled = False
            Me.ButtonPrintDialog1.Enabled = False
            Me.ButtonPrintDialog2.Enabled = False
            Me.ButtonPrintPreviewDialog1.Enabled = False
            Me.ButtonPrintPreviewDialog2.Enabled = False
            Me.ButtonTisk.Enabled = False
            Me.ButtonTiskPodrobne.Enabled = False

            MsgBox("Žádný záznam k tisku", MsgBoxStyle.Information, "Systémová zpráva")
            Exit Sub
        Else

            Me.ButtonPageSetupDialog1.Enabled = True
            Me.ButtonPageSetupDialog2.Enabled = True
            Me.ButtonPrintDialog1.Enabled = True
            Me.ButtonPrintDialog2.Enabled = True
            Me.ButtonPrintPreviewDialog1.Enabled = True
            Me.ButtonPrintPreviewDialog2.Enabled = True
            Me.ButtonTisk.Enabled = True
            Me.ButtonTiskPodrobne.Enabled = True

        End If

        ' Když cena za celý dům
        If GridMyData.Rows(0).Cells(8).Value = 0 Then
            Me.ButtonPageSetupDialog2.Enabled = False
            Me.ButtonPrintDialog2.Enabled = False
            Me.ButtonPrintPreviewDialog2.Enabled = False
            Me.ButtonTiskPodrobne.Enabled = False
        Else
            Me.ButtonPageSetupDialog2.Enabled = True
            Me.ButtonPrintDialog2.Enabled = True
            Me.ButtonPrintPreviewDialog2.Enabled = True
            Me.ButtonTiskPodrobne.Enabled = True
        End If

    End Sub

    Private Sub PrintUcty_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        My.Forms.Platby.Show()

    End Sub

    Private Sub PrintUcty_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub


End Class