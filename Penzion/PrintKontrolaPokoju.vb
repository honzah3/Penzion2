Imports System.Drawing.Printing

Public Class PrintKontrolaPokoju
    Private X As Integer = 5
    Private Y As Integer = 0

    Private FormData As DataGridView = My.Forms.KontrolaPokoju.QryKontrolaPokojuDataGridView


    ' Určuje celkový počet vytisknutých řádek
    Private PrRadky As Integer = 0
    ' Určuje číslo aktuálně tisknuté stránky
    Private PrStrana As Int16 = 1
    ' Určuje počet řádků na jednu stránku
    Private PrRadkyCelkem As Integer

    Private Lmargin, Rmargin, Tmargin, Bmargin As Integer
    Private SirkaStranky, VyskaStranky As Integer

    Private PísmoNadpisu As New Font("Arial", 16, FontStyle.Bold)
    Private PísmoPodNadpisu As New Font("Arial", 12, FontStyle.Bold)
    Private PísmoHlavickyTabulky As New Font("Arial", 10, FontStyle.Bold)
    Private PísmoTisku As New Font("Arial", 10)
    Private PísmoTiskuBold As New Font("Arial", 10, FontStyle.Bold)
    Private PísmoCislaStrany As New Font("Arial", 10, GraphicsUnit.Point)

    Private row As Integer = 0

    Private Sub ButtonTisk_Click(sender As System.Object, e As System.EventArgs) Handles ButtonTisk.Click

        PrintDocument1.Print()

    End Sub

    Private Sub PrintKontrolaPokoju_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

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

        ' F11 - Tisk
        If e.KeyCode = Keys.F11 Then
            PrintDocument1.Print()
        End If

        ' Otevření formuláře Pomocny
        If e.Alt And e.KeyCode = Keys.Q Then
            My.Forms.Pomocny.ShowDialog()
        End If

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
            SirkaStranky = .Width - Lmargin - Rmargin
            VyskaStranky = .Height - Tmargin - Bmargin
        End With

        ' Vypočte počet řádků na jednu stránku
        PrRadkyCelkem = (VyskaStranky / 30) - 1

        PrStrana = 1
        PrRadky = 0
        row = 0
        X = 5
        Y = 0

        FormData = My.Forms.KontrolaPokoju.QryKontrolaPokojuDataGridView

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
                e.Graphics.DrawString("OBSAZENÉ POKOJE", PísmoNadpisu, Brushes.Black, 0, Y)
                Y = Y + 30
                e.Graphics.DrawString("v termínu od " & DOd & " do " & DDo, PísmoPodNadpisu, Brushes.Black, 0, Y)
                Y = Y + 60

                ' Hlavička tabulky
                e.Graphics.DrawString("Čís.pok.", PísmoHlavickyTabulky, Brushes.Black, X, Y)
                e.Graphics.DrawString("Zákazník", PísmoHlavickyTabulky, Brushes.Black, X + 60, Y)
                e.Graphics.DrawString("Datum Od", PísmoHlavickyTabulky, Brushes.Black, X + 240, Y)
                e.Graphics.DrawString("Datum Do", PísmoHlavickyTabulky, Brushes.Black, X + 330, Y)
                e.Graphics.DrawString("Poč.ubyt.", PísmoHlavickyTabulky, Brushes.Black, X + 420, Y)
                e.Graphics.DrawString("Uklidit", PísmoHlavickyTabulky, Brushes.Black, X + 510, Y)
                e.Graphics.DrawString("Kolize", PísmoHlavickyTabulky, Brushes.Black, X + 590, Y)

                Y = Y + 30
                PrRadky = 3
            End If

            row = 0

            ' Tabulka
            Do While row < FormData.RowCount
                If FormData.Rows(row).Cells(11).Value Or FormData.Rows(row).Cells(12).Value Then
                    e.Graphics.DrawString("!!!", PísmoTisku, Brushes.Black, X - 30, Y)
                    e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(1).Value).Trim(), PísmoTiskuBold, Brushes.Black, X, Y)
                    e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(2).Value).Trim(), PísmoTiskuBold, Brushes.Black, X + 60, Y)
                    e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(5).Value).Trim(), PísmoTiskuBold, Brushes.Black, X + 240, Y)
                    e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(6).Value).Trim(), PísmoTiskuBold, Brushes.Black, X + 330, Y)
                    e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(10).Value).Trim(), PísmoTiskuBold, Brushes.Black, X + 440, Y)
                    If FormData.Rows(row).Cells(11).Value Then
                        e.Graphics.DrawString("ANO", PísmoTiskuBold, Brushes.Black, X + 520, Y)
                    End If
                    If FormData.Rows(row).Cells(12).Value Then
                        e.Graphics.DrawString("ANO", PísmoTiskuBold, Brushes.Black, X + 600, Y)
                    End If

                Else
                    e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(1).Value).Trim(), PísmoTisku, Brushes.Black, X, Y)
                    e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(2).Value).Trim(), PísmoTisku, Brushes.Black, X + 60, Y)
                    e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(5).Value).Trim(), PísmoTisku, Brushes.Black, X + 240, Y)
                    e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(6).Value).Trim(), PísmoTisku, Brushes.Black, X + 330, Y)
                    e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(10).Value).Trim(), PísmoTisku, Brushes.Black, X + 440, Y)
                    If FormData.Rows(row).Cells(11).Value Then
                        e.Graphics.DrawString("ANO", PísmoTisku, Brushes.Black, X + 520, Y)
                    End If
                    If FormData.Rows(row).Cells(12).Value Then
                        e.Graphics.DrawString("ANO", PísmoTisku, Brushes.Black, X + 600, Y)
                    End If
                End If
                Y = Y + 30
                row += 1
                PrRadky += 1
                ' Kontrola konce stránky
                If PrRadky >= (PrStrana * PrRadkyCelkem) Then Exit Do
            Loop

            ' Nová stránka
            If FormData.RowCount - 1 > PrRadky Then

                e.Graphics.DrawString("Strana " & PrStrana, PísmoCislaStrany, Brushes.Black, (SirkaStranky / 2) - 30, VyskaStranky)

                e.HasMorePages = True
                PrStrana += 1
                Y = 0
            Else
                e.Graphics.DrawString("Strana " & PrStrana, PísmoCislaStrany, Brushes.Black, (SirkaStranky / 2) - 30, VyskaStranky)
                e.HasMorePages = False
            End If

        Catch

            MsgBox("Chyba přípravy tisku.", MsgBoxStyle.Critical, "Systémová zpráva")
            Me.ButtonKonec.Select()
        End Try

    End Sub

    Private Sub ButtonKonec_Click(sender As System.Object, e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub ButtonPrintDialog_Click(sender As System.Object, e As System.EventArgs) Handles ButtonPrintDialog.Click

        Me.PrintDialog1.ShowDialog()

    End Sub

    Private Sub ButtonPrintPreviewDialog_Click(sender As System.Object, e As System.EventArgs) Handles ButtonPrintPreviewDialog.Click

        Me.PrintPreviewDialog1.Document = Me.PrintDocument1
        Me.PrintPreviewDialog1.ShowDialog()

    End Sub

    Private Sub ButtonPageSetupDialog_Click(sender As System.Object, e As System.EventArgs) Handles ButtonPageSetupDialog.Click

        Me.PageSetupDialog1.PageSettings = Me.PrintDocument1.DefaultPageSettings

        If Me.PageSetupDialog1.ShowDialog() = Windows.Forms.DialogResult.OK Then
            Me.PrintDocument1.DefaultPageSettings = Me.PageSetupDialog1.PageSettings
        End If

    End Sub

    Private Sub PrintKontrolaPokoju_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        My.Forms.KontrolaPokoju.Show()

    End Sub

    Private Sub PrintKontrolaPokoju_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

    Private Sub PrintKontrolaPokoju_Load(sender As Object, e As EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

    End Sub

End Class