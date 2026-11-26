Imports System.Drawing.Printing
Public Class PrintPrehledTrzeb

    Private X As Integer = 5
    Private Y As Integer = 0

    Private FormData As DataGridView = My.Forms.TrzbyPrehled.TblTrzbyPrehledDataGridView

    ' Určuje celkový počet vytisknutých řádek
    Private PrRadky As Integer = 0
    ' Určuje číslo aktuálně tisknuté stránky
    Private PrStrana As Int16 = 1
    ' Určuje počet řádků na jednu stránku
    Private PrRadkyCelkem As Integer

    Private Lmargin, Rmargin, Tmargin, Bmargin As Integer
    Private SirkaStranky, VyskaStranky As Integer

    Private PísmoNadpisu As New Font("Arial", 16, FontStyle.Bold)
    Private PísmoPodNadpisu As New Font("Arial", 10, FontStyle.Bold)
    Private PísmoHlavicky As New Font("Arial", 10, FontStyle.Bold)
    Private PísmoTabulky As New Font("Arial", 10)
    Private PísmoCislaStranky As New Font("Arial", 10, GraphicsUnit.Point)

    Private strTrzbaSDPH As Double = 0
    Private strDPH As Integer = 0
    Private strTrzbaBezDPH As Double = 0

    Private row As Integer = 0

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

    Private Sub ButtonPrintDialog_Click(sender As System.Object, e As System.EventArgs) Handles ButtonPrintDialog.Click

        Me.PrintDialog1.ShowDialog()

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
        PrRadkyCelkem = (VyskaStranky / 30) - 2

        PrStrana = 1
        PrRadky = 0
        row = 0
        X = 5
        Y = 0

        FormData = My.Forms.TrzbyPrehled.TblTrzbyPrehledDataGridView
        Call VypocetSouhrnu()

    End Sub

    Private Sub PrintDocument1_EndPrint(sender As Object, e As System.Drawing.Printing.PrintEventArgs) Handles PrintDocument1.EndPrint

        My.Forms.InfoPrint.Close()
        Me.ButtonKonec.Select()

    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage

        Try
            Dim strPodnadpis As String = strPrehledTrzebNadpis

            'Zapne anti-aliasing textu
            e.Graphics.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAlias

            Y = 0
            If PrStrana = 1 Then

                ' Nadpis dokumentu
                e.Graphics.DrawString("PŘEHLED TRŽEB", PísmoNadpisu, Brushes.Black, 0, Y)
                Y = Y + 30
                e.Graphics.DrawString(strPodnadpis, PísmoPodNadpisu, Brushes.Black, 0, Y)
                Y = Y + 60

                ' Hlavička tabulky
                e.Graphics.DrawString("Č.obj.", PísmoHlavicky, Brushes.Black, X, Y)
                e.Graphics.DrawString("Zákazník", PísmoHlavicky, Brushes.Black, X + 45, Y)
                e.Graphics.DrawString("Datum Od", PísmoHlavicky, Brushes.Black, X + 240, Y)
                e.Graphics.DrawString("Datum Do", PísmoHlavicky, Brushes.Black, X + 330, Y)

                e.Graphics.DrawString("Platba bez", PísmoHlavicky, Brushes.Black, X + 430, Y)
                e.Graphics.DrawString("DPH", PísmoHlavicky, Brushes.Black, X + 430, Y + 15)
                e.Graphics.DrawString("DPH", PísmoHlavicky, Brushes.Black, X + 510, Y)
                e.Graphics.DrawString("Platba s", PísmoHlavicky, Brushes.Black, X + 570, Y)
                e.Graphics.DrawString("DPH", PísmoHlavicky, Brushes.Black, X + 570, Y + 15)

                Y = Y + 45
                PrRadky = 3
                row = 0

            End If


            ' Tabulka
            Do While row < FormData.RowCount
                e.Graphics.DrawString(row + 1, PísmoTabulky, Brushes.Black, X - 30, Y)
                e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(1).Value).Trim(), PísmoTabulky, Brushes.Black, X, Y)
                e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(3).Value).Trim(), PísmoTabulky, Brushes.Black, X + 45, Y)
                e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(4).Value).Trim(), PísmoTabulky, Brushes.Black, X + 240, Y)
                e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(5).Value).Trim(), PísmoTabulky, Brushes.Black, X + 330, Y)
                e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(9).Value).Trim(), PísmoTabulky, Brushes.Black, X + 440, Y)
                e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(10).Value).Trim(), PísmoTabulky, Brushes.Black, X + 510, Y)
                e.Graphics.DrawString(CStr(FormData.Rows(row).Cells(11).Value).Trim(), PísmoTabulky, Brushes.Black, X + 570, Y)

                Y = Y + 30
                row += 1
                PrRadky += 1
                ' Kontrola konce stránky
                If PrRadky >= (PrStrana * PrRadkyCelkem) Then Exit Do
            Loop

            ' Nová stránka
            If FormData.RowCount - 1 > PrRadky Then

                e.Graphics.DrawString("Strana " & PrStrana, PísmoCislaStranky, Brushes.Black, (SirkaStranky / 2) - 30, VyskaStranky)

                e.HasMorePages = True
                PrStrana += 1
                Y = 0
            Else
                e.Graphics.DrawString("Strana " & PrStrana, PísmoCislaStranky, Brushes.Black, (SirkaStranky / 2) - 30, VyskaStranky)
                e.HasMorePages = False
                'End If

                '' Souhrnné částky
                'If row = FormData.RowCount Then

                'If PrRadky >= PrRadkyCelkem Then
                '    e.HasMorePages = True
                'End If

                Y = Y + 15
                e.Graphics.DrawString("Cena bez DPH:", PísmoHlavicky, Brushes.Black, X, Y)
                e.Graphics.DrawString(strTrzbaBezDPH & " Kč", PísmoTabulky, Brushes.Black, X + 150, Y)
                Y = Y + 25

                e.Graphics.DrawString("DPH:", PísmoHlavicky, Brushes.Black, X, Y)
                e.Graphics.DrawString(strDPH & " Kč", PísmoTabulky, Brushes.Black, X + 150, Y)
                Y = Y + 25
                e.Graphics.DrawString("Cena včetně DPH: ", PísmoHlavicky, Brushes.Black, X, Y)
                e.Graphics.DrawString(strTrzbaSDPH & " Kč", PísmoTabulky, Brushes.Black, X + 150, Y)
            End If

        Catch

            MsgBox("Chyba přípravy tisku.", MsgBoxStyle.Critical, "Systémová zpráva")
            Me.ButtonKonec.Select()
        End Try

    End Sub

    Private Sub VypocetSouhrnu()

        Dim cn As New ADODB.Connection
        Dim rsTrzPreh As New ADODB.Recordset

        cn.Open(con)
        rsTrzPreh.Open("tblTrzbyPrehled", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

        strTrzbaSDPH = 0
        strDPH = 0
        strTrzbaBezDPH = 0

        Do While Not rsTrzPreh.BOF And Not rsTrzPreh.EOF
            strTrzbaBezDPH = strTrzbaBezDPH + rsTrzPreh.Fields("PlatbaBezDPH").Value
            strDPH = strDPH + rsTrzPreh.Fields("DPH").Value
            strTrzbaSDPH = strTrzbaSDPH + rsTrzPreh.Fields("PlatbaSDPH").Value

            rsTrzPreh.MoveNext()
        Loop

    End Sub

    Private Sub PrintPrehledTrzeb_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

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

    Private Sub ButtonKonec_Click(sender As System.Object, e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub ButtonPrint_Click(sender As System.Object, e As System.EventArgs) Handles ButtonPrint.Click

        PrintDocument1.Print()

    End Sub

    Private Sub PrintPrehledTrzeb_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

    Private Sub PrintPrehledTrzeb_Load(sender As Object, e As EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

    End Sub



End Class