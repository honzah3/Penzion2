Imports System.Drawing.Printing

Public Class PrintPrehledObjednavek

    Private X As Integer = 5
    Private Y As Integer = 0

    Private FormData As DataGridView = My.Forms.PrehledObjednavek.QryObjednavkaDataGridView

    ' Určuje celkový počet vytisknutých řádek
    Private PrRadky As Integer = 0
    ' Určuje číslo aktuálně tisknuté stránky
    Private PrStrana As Integer = 1
    ' Určuje počet řádků na jednu stránku
    Private PrRadkyCelkem As Integer

    Private Lmargin, Rmargin, Tmargin, Bmargin As Integer
    Private SirkaStranky, VyskaStranky As Integer

    Private PísmoNadpisu As New Font("Arial", 16, FontStyle.Bold)
    Private PísmoPodNadpisu As New Font("Arial", 12, FontStyle.Bold)
    Private PísmoHlavickyTabulky As New Font("Arial", 10, FontStyle.Bold)
    Private PísmoTisku As New Font("Arial", 10)
    Private PísmoCislaStranky As New Font("Arial", 10, GraphicsUnit.Point)

    Private row As Integer = 0

    Private Sub PrintDocument1_BeginPrint(sender As Object, e As System.Drawing.Printing.PrintEventArgs) Handles PrintDocument1.BeginPrint

        Me.PrintPreviewDialog1.WindowState = FormWindowState.Maximized
        My.Forms.InfoPrint.Show()
        Application.DoEvents()

        ' Načtení dat
        FormData = My.Forms.PrehledObjednavek.QryObjednavkaDataGridView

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
            VyskaStranky = .Height - Tmargin - Bmargin + 20
        End With

        ' Vypočte počet řádků na jednu stránku
        PrRadkyCelkem = (VyskaStranky / 30) - 3

        PrStrana = 1
        PrRadky = 0
        row = 0
        X = 5
        Y = 0

    End Sub

    Private Sub PrintDocument1_EndPrint(sender As Object, e As System.Drawing.Printing.PrintEventArgs) Handles PrintDocument1.EndPrint

        My.Forms.InfoPrint.Close()
        Me.ButtonKonec.Select()

    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage

        Try
            Dim strPodnadpis As String

            'Zapne anti-aliasing textu
            e.Graphics.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAlias

            Y = 0
            If PrStrana = 1 Then

                ' Výběr textu podnadpisu
                strPodnadpis = My.Forms.PrehledObjednavek.Text

                ' Nadpis dokumentu
                e.Graphics.DrawString("PŘEHLED OBJEDNÁVEK", PísmoNadpisu, Brushes.Black, 0, Y)
                Y = Y + 30
                e.Graphics.DrawString(strPodnadpis, PísmoPodNadpisu, Brushes.Black, 0, Y)
                Y = Y + 60

                ' Hlavička tabulky
                e.Graphics.DrawString("Č.obj.", PísmoHlavickyTabulky, Brushes.Black, X, Y)
                e.Graphics.DrawString("Zákazník", PísmoHlavickyTabulky, Brushes.Black, X + 45, Y)
                e.Graphics.DrawString("Datum", PísmoHlavickyTabulky, Brushes.Black, X + 180, Y)
                e.Graphics.DrawString("Datum", PísmoHlavickyTabulky, Brushes.Black, X + 300, Y)
                e.Graphics.DrawString("Počet", PísmoHlavickyTabulky, Brushes.Black, X + 430, Y)
                e.Graphics.DrawString("Počet", PísmoHlavickyTabulky, Brushes.Black, X + 480, Y)
                e.Graphics.DrawString("Počet", PísmoHlavickyTabulky, Brushes.Black, X + 530, Y)
                e.Graphics.DrawString("Poznámka", PísmoHlavickyTabulky, Brushes.Black, X + 580, Y)

                Y = Y + 20
                e.Graphics.DrawString("Od", PísmoHlavickyTabulky, Brushes.Black, X + 180, Y)
                e.Graphics.DrawString("Do", PísmoHlavickyTabulky, Brushes.Black, X + 300, Y)
                e.Graphics.DrawString("nocí", PísmoHlavickyTabulky, Brushes.Black, X + 430, Y)
                e.Graphics.DrawString("ubyt.", PísmoHlavickyTabulky, Brushes.Black, X + 480, Y)
                e.Graphics.DrawString("rest.", PísmoHlavickyTabulky, Brushes.Black, X + 530, Y)

                Y = Y + 30
                PrRadky = 3
            Else
                ' Hlavička tabulky na dalších stránkách
                e.Graphics.DrawString("Č.obj.", PísmoHlavickyTabulky, Brushes.Black, X, Y)
                e.Graphics.DrawString("Zákazník", PísmoHlavickyTabulky, Brushes.Black, X + 45, Y)
                e.Graphics.DrawString("Datum", PísmoHlavickyTabulky, Brushes.Black, X + 180, Y)
                e.Graphics.DrawString("Datum", PísmoHlavickyTabulky, Brushes.Black, X + 300, Y)
                e.Graphics.DrawString("Počet", PísmoHlavickyTabulky, Brushes.Black, X + 430, Y)
                e.Graphics.DrawString("Počet", PísmoHlavickyTabulky, Brushes.Black, X + 480, Y)
                e.Graphics.DrawString("Počet", PísmoHlavickyTabulky, Brushes.Black, X + 530, Y)
                e.Graphics.DrawString("Poznámka", PísmoHlavickyTabulky, Brushes.Black, X + 580, Y)

                Y = Y + 20
                e.Graphics.DrawString("Od", PísmoHlavickyTabulky, Brushes.Black, X + 180, Y)
                e.Graphics.DrawString("Do", PísmoHlavickyTabulky, Brushes.Black, X + 300, Y)
                e.Graphics.DrawString("nocí", PísmoHlavickyTabulky, Brushes.Black, X + 430, Y)
                e.Graphics.DrawString("ubyt.", PísmoHlavickyTabulky, Brushes.Black, X + 480, Y)
                e.Graphics.DrawString("rest.", PísmoHlavickyTabulky, Brushes.Black, X + 530, Y)

                Y = Y + 30
            End If

            ' Tabulka
            Do While row < FormData.RowCount
                strID_Objednavka = FormData.Rows(row).Cells(0).Value

                ' Sestavení Datumu OD a dne v týdnu
                Dim datOd As Date = FormData.Rows(row).Cells(2).Value
                datOd = Format(datOd, "d")
                Dim strDenOd As String = Format(datOd, "ddd")
                Dim strDatOd As String = CStr(datOd) & " (" & strDenOd & ")"

                ' Sestavení Datumu DO a dne v týdnu
                Dim datDo As Date = FormData.Rows(row).Cells(4).Value
                datDo = Format(datDo, "d")
                Dim strDenDo As String = Format(datDo, "ddd")
                Dim strDatDo As String = CStr(datDo) & " (" & strDenDo & ")"

                e.Graphics.DrawString(row + 1, PísmoTisku, Brushes.Black, X - 40, Y)

                ' Číslo objednxávky
                e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(0).Value).Trim(), PísmoTisku, Brushes.Black, X, Y)

                ' Zákazník
                e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(1).Value).Trim(), PísmoTisku, Brushes.Black, X + 40, Y)

                ' Datum OD
                'e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(2).Value).Trim(), PísmoTisku, Brushes.Black, X + 200, Y)
                e.Graphics.DrawString(strDatOd, PísmoTisku, Brushes.Black, X + 180, Y)

                ' Datum DO
                'e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(4).Value).Trim(), PísmoTisku, Brushes.Black, X + 300, Y)
                e.Graphics.DrawString(strDatDo, PísmoTisku, Brushes.Black, X + 300, Y)

                ' Počet nocí
                e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(6).Value).Trim(), PísmoTisku, Brushes.Black, X + 440, Y)

                ' Počet ubytovaných
                If Not IsDBNull(FormData.Rows(row).Cells(8).Value) Then
                    e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(8).Value).Trim(), PísmoTisku, Brushes.Black, X + 490, Y)
                Else
                    'e.Graphics.DrawString("", PísmoTisku, Brushes.Black, X + 510, Y)
                End If

                ' Počet restaurace
                If Not IsDBNull(FormData.Rows(row).Cells(14).Value) Then
                    e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(14).Value).Trim(), PísmoTisku, Brushes.Black, X + 540, Y)
                Else
                    'e.Graphics.DrawString("", PísmoTisku, Brushes.Black, X + 570, Y)
                End If

                ' Poznámka
                If Not IsDBNull(FormData.Rows(row).Cells(19).Value) Then
                    Dim strPoznamka As String = CStr(FormData.Rows(row).Cells(19).Value).Trim()
                    If strPoznamka <> Nothing Then
                        If strPoznamka.Length > 20 Then strPoznamka = strPoznamka.Substring(0, 20)
                        e.Graphics.DrawString(strPoznamka, PísmoTisku, Brushes.Black, X + 590, Y)
                    End If
                End If

                ' Značka X
                If FormData.Rows(row).Cells(20).Value = True Then
                    e.Graphics.DrawString("X", PísmoHlavickyTabulky, Brushes.Black, X + 680, Y)
                End If

                Y = Y + 33
                row += 1
                PrRadky += 1

                ' Kontrola konce stránky
                If PrRadky >= (PrStrana * PrRadkyCelkem) - 2 Then Exit Do

            Loop

            ' Nová stránka
            Dim strCount As Int16 = FormData.RowCount
            If FormData.RowCount >= PrRadky - 1 Then

                e.Graphics.DrawString("Strana " & PrStrana, PísmoCislaStranky, Brushes.Black, (SirkaStranky / 2) - 30, VyskaStranky)

                e.HasMorePages = True
                PrStrana += 1
                Y = 0
            Else
                e.Graphics.DrawString("Strana " & PrStrana, PísmoCislaStranky, Brushes.Black, (SirkaStranky / 2) - 30, VyskaStranky)
                e.HasMorePages = False
            End If

        Catch

            MsgBox("Chyba přípravy tisku.", MsgBoxStyle.Critical, "Systémová zpráva")
            Me.ButtonKonec.Select()
        End Try


    End Sub

    Private Sub ButtonPrint_Click(sender As System.Object, e As System.EventArgs) Handles ButtonPrint.Click

        PrintDocument1.Print()

    End Sub

    Private Sub ButtonKonec_Click(sender As System.Object, e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub PrintPrehledObjednavek_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        ' ESC
        If e.KeyCode = Keys.Escape Then
            Me.PrintPreviewDialog1.Close()
        End If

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

    End Sub

    Private Sub ButtonPrintDialog_Click(sender As System.Object, e As System.EventArgs) Handles ButtonPrintDialog.Click

        Me.PrintDialog1.ShowDialog()

    End Sub

    Private Sub ButtonPageSetupDialog_Click(sender As System.Object, e As System.EventArgs) Handles ButtonPageSetupDialog.Click

        Me.PageSetupDialog1.PageSettings = Me.PrintDocument1.DefaultPageSettings

        If Me.PageSetupDialog1.ShowDialog() = Windows.Forms.DialogResult.OK Then
            Me.PrintDocument1.DefaultPageSettings = Me.PageSetupDialog1.PageSettings
        End If

    End Sub

    Private Sub ButtonPrintPreviewDialog_Click(sender As System.Object, e As System.EventArgs) Handles ButtonPrintPreviewDialog.Click

        Me.PrintPreviewDialog1.Document = Me.PrintDocument1
        Me.PrintPreviewDialog1.ShowDialog()

    End Sub

    Private Sub PrintPrehledObjednavek_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

    Private Sub PrintPrehledObjednavek_Load(sender As Object, e As EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

    End Sub


End Class