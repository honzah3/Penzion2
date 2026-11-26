Imports System.Drawing.Printing

Public Class PrintStatistika

    Private X As Integer = 0
    Private Y As Integer = 0

    'Private GridMyData As DataGridView = My.Forms.StatistikaSuma.TblStatistikaSumaDataGridView
    Private GridMyData As DataGridView = My.Forms.StatistikaSuma.QryStatistikaSumaDataGridView
    Private GridMyData327 As DataGridView = My.Forms.StatistikaSuma327.QryStatistikaSuma327DataGridView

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
    Private PísmoHlavicky As New Font("Arial", 10, FontStyle.Bold)
    Private PísmoTabulky As New Font("Arial", 10)
    Private PísmoCislaStrany As New Font("Arial", 10, GraphicsUnit.Point)

    Private row As Integer = 0
    Private col As Integer = 0

    Private cn As New ADODB.Connection
    Private rsIDENT As New ADODB.Recordset

    Private Sub ButtonTisk_Click(sender As System.Object, e As System.EventArgs) Handles ButtonTisk.Click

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

        Me.PrintPreviewDialog1.Document = Me.PrintDocument1
        Me.PrintPreviewDialog1.ShowDialog()

    End Sub

    Private Sub ButtonKonec_Click(sender As System.Object, e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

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

        GridMyData = My.Forms.StatistikaSuma.QryStatistikaSumaDataGridView
        GridMyData327 = My.Forms.StatistikaSuma327.QryStatistikaSuma327DataGridView

        cn.Open(con)
        rsIDENT.Open("tblIdentifikace", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
    End Sub

    Private Sub PrintDocument1_EndPrint(sender As Object, e As System.Drawing.Printing.PrintEventArgs) Handles PrintDocument1.EndPrint

        rsIDENT.Close()
        cn.Close()

        My.Forms.InfoPrint.Close()
        Me.ButtonKonec.Focus()

    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage

        Dim strMesic As Integer = 0
        Dim strMesicPrac As Integer = 0
        Dim strZeme As String = ""

        Try

            'Zapne anti-aliasing textu
            e.Graphics.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAlias

            Y = 0
            If PrStrana = 1 Then

                ''''''''''''''''''''''''''''''''''''
                ' Nadpis dokumentu
                ''''''''''''''''''''''''''''''''''''
                e.Graphics.DrawString("STATISTICKÝ VÝKAZ CR 2-04", PísmoNadpisu, Brushes.Black, 0, Y)
                Y = Y + 50
                e.Graphics.DrawString("BUDOVA:", PísmoPodNadpisu, Brushes.Black, 0, Y)
                e.Graphics.DrawString(CStr(GridMyData.Rows(0).Cells(0).Value).Trim(), PísmoPodNadpisu, Brushes.Black, 150, Y)
                Y = Y + 30
                e.Graphics.DrawString("PAGINA:", PísmoPodNadpisu, Brushes.Black, 0, Y)
                e.Graphics.DrawString(My.Forms.StatistikaSuma.TextBoxPagina.Text, PísmoPodNadpisu, Brushes.Black, 150, Y)
                e.Graphics.DrawString("IČO:", PísmoPodNadpisu, Brushes.Black, 300, Y)
                e.Graphics.DrawString(My.Forms.StatistikaSuma.TextBoxICO.Text, PísmoPodNadpisu, Brushes.Black, 350, Y)
                Y = Y + 30
                e.Graphics.DrawString("OBDOBÍ:", PísmoPodNadpisu, Brushes.Black, 0, Y)
                e.Graphics.DrawString(My.Forms.StatistikaSuma.TextBoxNadpis.Text, PísmoPodNadpisu, Brushes.Black, 150, Y)
                Y = Y + 30
                e.Graphics.DrawString("ADRESA:", PísmoPodNadpisu, Brushes.Black, 0, Y)
                Dim strAdresa As String
                If My.Forms.StatistikaSuma.TextBoxPagina.Text = "5301017" Then
                    strAdresa = rsIDENT.Fields("Ulice1").Value & ", " & rsIDENT.Fields("PSČ1").Value & " " & rsIDENT.Fields("Mesto1").Value
                Else
                    strAdresa = rsIDENT.Fields("Ulice3").Value & ", " & rsIDENT.Fields("PSČ3").Value & " " & rsIDENT.Fields("Mesto3").Value
                End If

                e.Graphics.DrawString(strAdresa, PísmoPodNadpisu, Brushes.Black, 150, Y)
                Y = Y + 30

                e.Graphics.DrawString("TELEFON:", PísmoPodNadpisu, Brushes.Black, 0, Y)
                Dim strTelefon As String
                If My.Forms.StatistikaSuma.TextBoxPagina.Text = "5301017" Then
                    strTelefon = rsIDENT.Fields("Telefon1").Value
                Else
                    strTelefon = rsIDENT.Fields("Telefon2").Value
                End If

                e.Graphics.DrawString(strTelefon, PísmoPodNadpisu, Brushes.Black, 150, Y)

                Y = Y + 60

                    ''''''''''''''''''''''''''''''''''''
                    'Hlavička tabulky 326
                    ''''''''''''''''''''''''''''''''''''
                    e.Graphics.DrawString("TABULKA 326", PísmoHlavicky, Brushes.Black, X, Y)
                    Y = Y + 25
                    e.Graphics.DrawString("Země", PísmoHlavicky, Brushes.Black, X, Y)
                    e.Graphics.DrawString("1. měsíc", PísmoHlavicky, Brushes.Black, X + 160, Y)
                    e.Graphics.DrawString("2. měsíc", PísmoHlavicky, Brushes.Black, X + 330, Y)
                    e.Graphics.DrawString("3. měsíc", PísmoHlavicky, Brushes.Black, X + 500, Y)
                    Y = Y + 20
                    e.Graphics.DrawString("Počet", PísmoHlavicky, Brushes.Black, X + 150, Y)
                    e.Graphics.DrawString("Počet", PísmoHlavicky, Brushes.Black, X + 220, Y)
                    e.Graphics.DrawString("Počet", PísmoHlavicky, Brushes.Black, X + 320, Y)
                    e.Graphics.DrawString("Počet", PísmoHlavicky, Brushes.Black, X + 390, Y)
                    e.Graphics.DrawString("Počet", PísmoHlavicky, Brushes.Black, X + 490, Y)
                    e.Graphics.DrawString("Počet", PísmoHlavicky, Brushes.Black, X + 560, Y)
                    Y = Y + 20
                    e.Graphics.DrawString("příjezdů", PísmoHlavicky, Brushes.Black, X + 150, Y)
                    e.Graphics.DrawString("přenocování", PísmoHlavicky, Brushes.Black, X + 220, Y)
                    e.Graphics.DrawString("příjezdů", PísmoHlavicky, Brushes.Black, X + 320, Y)
                    e.Graphics.DrawString("přenocování", PísmoHlavicky, Brushes.Black, X + 390, Y)
                    e.Graphics.DrawString("příjezdů", PísmoHlavicky, Brushes.Black, X + 490, Y)
                    e.Graphics.DrawString("přenocování", PísmoHlavicky, Brushes.Black, X + 560, Y)
                    Y = Y + 20
                    e.Graphics.DrawString("hostů", PísmoHlavicky, Brushes.Black, X + 150, Y)
                    e.Graphics.DrawString("hostů", PísmoHlavicky, Brushes.Black, X + 220, Y)
                    e.Graphics.DrawString("hostů", PísmoHlavicky, Brushes.Black, X + 320, Y)
                    e.Graphics.DrawString("hostů", PísmoHlavicky, Brushes.Black, X + 390, Y)
                    e.Graphics.DrawString("hostů", PísmoHlavicky, Brushes.Black, X + 490, Y)
                    e.Graphics.DrawString("hostů", PísmoHlavicky, Brushes.Black, X + 560, Y)

                    Y = Y + 30
                End If

                ''''''''''''''''''''''''''''''''''''
                ' Tabulka 326
                ''''''''''''''''''''''''''''''''''''
                strZeme = CStr(GridMyData.Rows(0).Cells(1).Value).Trim()
            strMesic = GridMyData.Rows(0).Cells(2).Value
            strMesicPrac = strMesic

            Do While row < GridMyData.RowCount
                If strZeme = CStr(GridMyData.Rows(row).Cells(1).Value).Trim() Then

                    strMesicPrac = GridMyData.Rows(row).Cells(2).Value

                    e.Graphics.DrawString(CStr(GridMyData.Rows(row).Cells(1).Value).Trim(), PísmoTabulky, Brushes.Black, X, Y)

                    Select Case strMesicPrac
                        Case strMesic
                            e.Graphics.DrawString(CStr(GridMyData.Rows(row).Cells(3).Value).Trim(), PísmoTabulky, Brushes.Black, X + 170, Y)
                            e.Graphics.DrawString(CStr(GridMyData.Rows(row).Cells(4).Value).Trim(), PísmoTabulky, Brushes.Black, X + 250, Y)
                        Case strMesic + 1
                            e.Graphics.DrawString(CStr(GridMyData.Rows(row).Cells(3).Value).Trim(), PísmoTabulky, Brushes.Black, X + 340, Y)
                            e.Graphics.DrawString(CStr(GridMyData.Rows(row).Cells(4).Value).Trim(), PísmoTabulky, Brushes.Black, X + 420, Y)
                        Case strMesic + 2
                            e.Graphics.DrawString(CStr(GridMyData.Rows(row).Cells(3).Value).Trim(), PísmoTabulky, Brushes.Black, X + 510, Y)
                            e.Graphics.DrawString(CStr(GridMyData.Rows(row).Cells(4).Value).Trim(), PísmoTabulky, Brushes.Black, X + 590, Y)
                    End Select

                    row += 1
                Else

                    PrRadky += 1
                    ' Kontrola konce stránky
                    If PrRadky >= (PrStrana * PrRadkyCelkem) Then Exit Do

                    Y = Y + 30
                    strZeme = CStr(GridMyData.Rows(row).Cells(1).Value).Trim()

                End If
            Loop

            Y = Y + 60

            ''''''''''''''''''''''''''''''''''''
            'Hlavička tabulky 327
            ''''''''''''''''''''''''''''''''''''
            e.Graphics.DrawString("TABULKA 327", PísmoHlavicky, Brushes.Black, X, Y)
            Y = Y + 25
            e.Graphics.DrawString("1. měsíc čtvrtletí", PísmoHlavicky, Brushes.Black, X + 160, Y)
            e.Graphics.DrawString("2. měsíc čtvrtletí", PísmoHlavicky, Brushes.Black, X + 330, Y)
            e.Graphics.DrawString("3. měsíc čtvrtletí", PísmoHlavicky, Brushes.Black, X + 500, Y)
            Y = Y + 30

          
            ''''''''''''''''''''''''''''''''''''
            ' Tabulka 327
            ''''''''''''''''''''''''''''''''''''
            row = 0
            'strZeme = CStr(GridMyData327.Rows(0).Cells(1).Value).Trim()
            strMesic = GridMyData327.Rows(0).Cells(0).Value
            strMesicPrac = strMesic
            col = 1

            'Do While row < GridMyData327.RowCount


            Do While col < 7
                    'If CStr(GridMyData.Rows(row).Cells(1).Value).Trim() = "Česká republika" Then

                    strMesicPrac = GridMyData327.Rows(row).Cells(2).Value

                    Select Case col
                        Case 1
                            e.Graphics.DrawString("Průměrný počet pokojů", PísmoTabulky, Brushes.Black, X, Y)
                        Case 2
                            e.Graphics.DrawString("Počet lůžek bez přistýlek", PísmoTabulky, Brushes.Black, X, Y)
                        Case 3
                            e.Graphics.DrawString("Počet míst pro stany", PísmoTabulky, Brushes.Black, X, Y)
                            Y = Y + 15
                            e.Graphics.DrawString("a karavany", PísmoTabulky, Brushes.Black, X, Y)
                        Case 4
                            e.Graphics.DrawString("Počet pokojů pro osoby", PísmoTabulky, Brushes.Black, X, Y)
                            Y = Y + 15
                            e.Graphics.DrawString("na invalidním vozíku", PísmoTabulky, Brushes.Black, X, Y)
                        Case 5
                            e.Graphics.DrawString("Počet provozních dnů", PísmoTabulky, Brushes.Black, X, Y)
                        Case 6
                            e.Graphics.DrawString("Počet obsazených pokojů", PísmoTabulky, Brushes.Black, X, Y)
                            Y = Y + 15
                            e.Graphics.DrawString("za jednotlivé dny", PísmoTabulky, Brushes.Black, X, Y)
                    End Select

                    e.Graphics.DrawString(CStr(GridMyData327.Rows(row).Cells(col).Value).Trim(), PísmoTabulky, Brushes.Black, X + 210, Y)

                If strRokStat = 2025 Then
                    row += 1
                    e.Graphics.DrawString(CStr(GridMyData327.Rows(row).Cells(col).Value).Trim(), PísmoTabulky, Brushes.Black, X + 380, Y)
                    row += 1
                    e.Graphics.DrawString(CStr(GridMyData327.Rows(row).Cells(col).Value).Trim(), PísmoTabulky, Brushes.Black, X + 550, Y)
                End If

                Y = Y + 30
                    col += 1
                    row = 0


                'End If

            Loop

            'Loop

        Catch

            MsgBox("Chyba přípravy tisku.", MsgBoxStyle.Critical, "Systémová zpráva")
            Me.ButtonKonec.Select()
        End Try

    End Sub

    Private Sub PrintStatistika_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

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

    Private Sub PrintStatistika_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

    Private Sub PrintStatistika_Load(sender As Object, e As EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

    End Sub


End Class