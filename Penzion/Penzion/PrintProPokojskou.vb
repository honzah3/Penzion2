Imports System.Drawing.Printing

Public Class PrintProPokojskou
    Private X As Integer = 5
    Private Y As Integer = 0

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
    Private PísmoHlavickyTabulky As New Font("Arial", 11, FontStyle.Bold)
    Private PísmoTisku As New Font("Arial", 11)
    Private PísmoTiskuBold As New Font("Arial", 11, FontStyle.Bold)
    Private PísmoCislaStrany As New Font("Arial", 10, GraphicsUnit.Point)
    Private PísmoPoznamka As New Font("Arial", 10, FontStyle.Italic)

    Private row As Integer = 0

    Private cn As New ADODB.Connection
    Private rsData As New ADODB.Recordset

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub ButtonPrintDialog_Click(sender As Object, e As EventArgs) Handles ButtonPrintDialog.Click

        Me.PrintDialog1.ShowDialog()

    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage

        Try

            'Zapne anti-aliasing textu
            e.Graphics.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAlias

            Y = 0
            If PrStrana = 1 Then

                ' Nadpis dokumentu
                If strVyberBudovy = 123 Then e.Graphics.DrawString("PLÁN ÚKLIDU POKOJŮ V BUDOVÁCH 1, 2, 3", PísmoNadpisu, Brushes.Black, 0, Y)
                If strVyberBudovy = 1 Then e.Graphics.DrawString("PLÁN ÚKLIDU POKOJŮ V BUDOVĚ 1", PísmoNadpisu, Brushes.Black, 0, Y)
                If strVyberBudovy = 2 Then e.Graphics.DrawString("PLÁN ÚKLIDU POKOJŮ V BUDOVĚ 2", PísmoNadpisu, Brushes.Black, 0, Y)
                If strVyberBudovy = 3 Then e.Graphics.DrawString("PLÁN ÚKLIDU POKOJŮ V BUDOVĚ 3", PísmoNadpisu, Brushes.Black, 0, Y)
                If strVyberBudovy = 12 Then e.Graphics.DrawString("PLÁN ÚKLIDU POKOJŮ V BUDOVÁCH 1 a 2", PísmoNadpisu, Brushes.Black, 0, Y)
                If strVyberBudovy = 13 Then e.Graphics.DrawString("PLÁN ÚKLIDU POKOJŮ V BUDOVÁCH 1 a 3", PísmoNadpisu, Brushes.Black, 0, Y)
                If strVyberBudovy = 23 Then e.Graphics.DrawString("PLÁN ÚKLIDU POKOJŮ V BUDOVÁCH 2 a 3", PísmoNadpisu, Brushes.Black, 0, Y)
                Y = Y + 30

                e.Graphics.DrawString("v termínu od " & DOd & " do " & DDo, PísmoPodNadpisu, Brushes.Black, 0, Y)

                ' Poznámka
                Y = Y + 40
                e.Graphics.DrawString("Poznámka:  'rychle dopoledne uklidit' značí, že odpoledne přijedou noví hosté", PísmoPoznamka, Brushes.Black, 0, Y)

                Y = Y + 60
                ' Hlavička tabulky
                e.Graphics.DrawString("Datum úklidu", PísmoHlavickyTabulky, Brushes.Black, X, Y)
                e.Graphics.DrawString("Číslo", PísmoHlavickyTabulky, Brushes.Black, X + 130, Y)
                e.Graphics.DrawString("Jméno", PísmoHlavickyTabulky, Brushes.Black, X + 220, Y)
                e.Graphics.DrawString("Počet", PísmoHlavickyTabulky, Brushes.Black, X + 400, Y)

                PrRadky += 1
                Y = Y + PrRadky * PísmoHlavickyTabulky.GetHeight(e.Graphics)

                'e.Graphics.DrawString("Datum úklidu", PísmoHlavickyTabulky, Brushes.Black, X, Y)
                e.Graphics.DrawString("pokoje", PísmoHlavickyTabulky, Brushes.Black, X + 130, Y)
                e.Graphics.DrawString("zákazníka", PísmoHlavickyTabulky, Brushes.Black, X + 220, Y)
                e.Graphics.DrawString("ubytovaných", PísmoHlavickyTabulky, Brushes.Black, X + 400, Y)

                Y = Y + 30
                PrRadky = 3
            End If

            'Y = PrRadky * PísmoNadpisu.GetHeight(e.Graphics)

            row = 0

            ' Datumy pro vložení prázdného řádku mezi dny
            Dim strDatumOld As Date = "01/01/01"
            Dim strDatumNow As Date

            ' Tabulka
            Do While Not rsData.BOF And Not rsData.EOF

                strDatumNow = rsData.Fields("DatumDo").Value
                If strDatumOld <> "01/01/01" Then
                    If DateAndTime.DateDiff(DateInterval.Day, strDatumNow, strDatumOld) < 0 Then
                        Y = Y + 30
                        PrRadky += 1
                    End If
                End If

                If rsData.Fields("DatumDo").Value <= DDo Then
                    If rsData.Fields("Uklidit").Value = True Or rsData.Fields("Kolize").Value = True Then
                        'e.Graphics.DrawString("!!!", PísmoTisku, Brushes.Black, X - 30, Y)
                        e.Graphics.DrawString(rsData.Fields("DatumDo").Value, PísmoTiskuBold, Brushes.Black, X, Y)
                        e.Graphics.DrawString(rsData.Fields("CisloPokoje").Value, PísmoTiskuBold, Brushes.Black, X + 140, Y)
                        e.Graphics.DrawString(rsData.Fields("ZakaznikJmeno").Value, PísmoTiskuBold, Brushes.Black, X + 220, Y)
                        e.Graphics.DrawString(rsData.Fields("PocetUbytovanych").Value, PísmoTiskuBold, Brushes.Black, X + 440, Y)
                        e.Graphics.DrawString("rychle dopoledne uklidit", PísmoTiskuBold, Brushes.Black, X + 490, Y)
                    Else
                        e.Graphics.DrawString(rsData.Fields("DatumDo").Value, PísmoTisku, Brushes.Black, X, Y)
                        e.Graphics.DrawString(rsData.Fields("CisloPokoje").Value, PísmoTisku, Brushes.Black, X + 140, Y)
                        e.Graphics.DrawString(rsData.Fields("ZakaznikJmeno").Value, PísmoTisku, Brushes.Black, X + 220, Y)
                        e.Graphics.DrawString(rsData.Fields("PocetUbytovanych").Value, PísmoTisku, Brushes.Black, X + 440, Y)
                    End If

                    Y = Y + 30
                    PrRadky += 1

                    strDatumOld = rsData.Fields("DatumDo").Value

                End If

                row += 1

                rsData.MoveNext()

                ' Kontrola konce stránky
                If PrRadky >= (PrStrana * PrRadkyCelkem) Then Exit Do

            Loop

            ' Nová stránka
            If rsData.RecordCount - 1 > PrRadky Then
                e.Graphics.DrawString("Strana " & PrStrana, PísmoCislaStrany, Brushes.Black, (SirkaStranky / 2) - 30, VyskaStranky)

                e.HasMorePages = True
                PrStrana += 1
                Y = 0
            Else
                e.Graphics.DrawString("Strana " & PrStrana, PísmoCislaStrany, Brushes.Black, (SirkaStranky / 2) - 30, VyskaStranky)
                e.HasMorePages = False
                rsData.Close()
                cn.Close()


            End If

        Catch

            MsgBox("Chyba přípravy tisku.", MsgBoxStyle.Critical, "Systémová zpráva")
            Me.ButtonKonec.Select()
        End Try

    End Sub

    Private Sub ButtonPageSetupDialog_Click(sender As Object, e As EventArgs) Handles ButtonPageSetupDialog.Click

        Me.PageSetupDialog1.PageSettings = Me.PrintDocument1.DefaultPageSettings

        If Me.PageSetupDialog1.ShowDialog() = Windows.Forms.DialogResult.OK Then
            Me.PrintDocument1.DefaultPageSettings = Me.PageSetupDialog1.PageSettings
        End If

    End Sub

    Private Sub ButtonPrintPreviewDialog_Click(sender As Object, e As EventArgs) Handles ButtonPrintPreviewDialog.Click

        Me.PrintPreviewDialog1.Document = Me.PrintDocument1
        Me.PrintPreviewDialog1.ShowDialog()

    End Sub

    Private Sub ButtonTisk_Click(sender As Object, e As EventArgs) Handles ButtonTisk.Click

        PrintDocument1.Print()

    End Sub

    Private Sub PrintProPokojskou_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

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

    Private Sub PrintDocument1_BeginPrint(sender As Object, e As PrintEventArgs) Handles PrintDocument1.BeginPrint

        cn.Open(con)
        If strVyberBudovy = 123 Then rsData.Open("qryKontrolaPokojuPokojska", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        If strVyberBudovy = 1 Then rsData.Open("qryKontrolaPokojuPokojska1", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        If strVyberBudovy = 2 Then rsData.Open("qryKontrolaPokojuPokojska2", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        If strVyberBudovy = 3 Then rsData.Open("qryKontrolaPokojuPokojska3", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        If strVyberBudovy = 12 Then rsData.Open("qryKontrolaPokojuPokojska12", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        If strVyberBudovy = 13 Then rsData.Open("qryKontrolaPokojuPokojska13", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        If strVyberBudovy = 23 Then rsData.Open("qryKontrolaPokojuPokojska23", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)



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

    End Sub

    Private Sub PrintDocument1_EndPrint(sender As Object, e As PrintEventArgs) Handles PrintDocument1.EndPrint

        My.Forms.InfoPrint.Close()
        Me.ButtonKonec.Select()

    End Sub

    Private Sub PrintProPokojskou_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        My.Forms.FiltrDatumKontrolaObsazeni.Show()

    End Sub

    Private Sub PrintProPokojskou_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

    Private Sub PrintProPokojskou_Load(sender As Object, e As EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

    End Sub


End Class