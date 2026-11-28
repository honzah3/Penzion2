Imports System.Drawing.Printing

Public Class PrintObjednavka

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
    Private PísmoHlavickyTabulky As New Font("Arial", 10, FontStyle.Regular)
    Private PísmoTisku As New Font("Arial", 10)
    Private PísmoCislaStranky As New Font("Arial", 10, GraphicsUnit.Point)

    Private row As Integer = 0

    'Private cn As New ADODB.Connection
    'Private rsObj As New ADODB.Recordset



    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub ButtonPrintDialog_Click(sender As Object, e As EventArgs) Handles ButtonPrintDialog.Click

        Me.PrintDialog1.ShowDialog()

    End Sub

    Private Sub ButtonPageSetupDialog_Click(sender As Object, e As EventArgs) Handles ButtonPageSetupDialog.Click

        ' Nastavení defaultních okrajů
        Me.PrintDialog1.Document.DefaultPageSettings.Margins.Left = 79
        Me.PrintDialog1.Document.DefaultPageSettings.Margins.Right = 79
        Me.PrintDialog1.Document.DefaultPageSettings.Margins.Top = 59
        Me.PrintDialog1.Document.DefaultPageSettings.Margins.Bottom = 59

        Me.PageSetupDialog1.PageSettings = Me.PrintDocument1.DefaultPageSettings

        If Me.PageSetupDialog1.ShowDialog() = Windows.Forms.DialogResult.OK Then
            Me.PrintDocument1.DefaultPageSettings = Me.PageSetupDialog1.PageSettings
        End If

    End Sub

    Private Sub ButtonPrintPreviewDialog_Click(sender As Object, e As EventArgs) Handles ButtonPrintPreviewDialog.Click

        Me.PrintPreviewDialog1.Document = Me.PrintDocument1
        Me.PrintPreviewDialog1.ShowDialog()

    End Sub

    Private Sub ButtonPrint_Click(sender As Object, e As EventArgs) Handles ButtonPrint.Click

        PrintDocument1.Print()

    End Sub

    Private Sub PrintDocument1_BeginPrint(sender As Object, e As PrintEventArgs) Handles PrintDocument1.BeginPrint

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

        '' Nastavení dat
        'cn.Open(con)
        'rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        'Dim strFilter As String = "ID=" & My.Forms.Objednavka.IDTextBox.Text
        'rsObj.Filter = strFilter

    End Sub

    Private Sub PrintDocument1_EndPrint(sender As Object, e As PrintEventArgs) Handles PrintDocument1.EndPrint

        My.Forms.InfoPrint.Close()
        Me.ButtonKonec.Select()

    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument1.PrintPage

        Try

            'Zapne anti-aliasing textu
            e.Graphics.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAlias
            'Dim units As GraphicsUnit = GraphicsUnit.Millimeter

            X = 0
            Y = 0


            ' ZÁHLAVÍ STRÁNKY
            Dim textZahlavi As String = ""

            'If strProvozovna = "1" Then
            '    textZahlavi = "Penzion Žlebská Lhotka, Žlebská Lhotka 37, 538 43 Žlebské Chvalovice"
            'Else
            '    textZahlavi = "Penzion a restaurace Žlebská Lhotka, Žlebská Lhotka 35-36, 538 43 Žlebské Chvalovice"
            'End If

            'If strVyber = 1 Then
            textZahlavi = "Penzion a restaurace Žlebská Lhotka, Žlebská Lhotka 35-37, 538 43 Žlebské Chvalovice"
            'End If

            ' Vycentrování textu záhlaví
            Dim stringSize As New SizeF
            stringSize = e.Graphics.MeasureString(textZahlavi, PísmoHlavickyTabulky)
            Dim strSize As String = stringSize.Width
            X = (e.MarginBounds.Width - stringSize.Width) / 2
            Dim drawFormat As New StringFormat
            drawFormat.LineAlignment = StringAlignment.Center
            e.Graphics.DrawString(textZahlavi, PísmoHlavickyTabulky, Brushes.Black, X, Y)

            ' Podtržení záhlaví
            X = 0
            Y = Y + 10
            Do While X <= e.MarginBounds.Width
                e.Graphics.DrawString("-", PísmoHlavickyTabulky, Brushes.Black, X, Y)
                X = X + 4
            Loop



            ' NADPIS DOKUMENTU
            PrRadky = 2
            If PrStrana = 1 Then
                Y = PrRadky * PísmoNadpisu.GetHeight(e.Graphics)
                e.Graphics.DrawString("OBJEDNÁVKA", PísmoNadpisu, Brushes.Black, (SirkaStranky / 2) - 70, Y)

                PrRadky += 2
                Y = PrRadky * PísmoNadpisu.GetHeight(e.Graphics)

                e.Graphics.DrawString("Zákazník:", PísmoPodNadpisu, Brushes.Black, 0, Y)
                e.Graphics.DrawString(My.Forms.Objednavka.PrijmeniTextBox.Text & " " & My.Forms.Objednavka.JmenoTextBox.Text, PísmoPodNadpisu, Brushes.Black, 100, Y)


                PrRadky += 1
                Y = PrRadky * PísmoNadpisu.GetHeight(e.Graphics)

                e.Graphics.DrawString("Datum od:", PísmoPodNadpisu, Brushes.Black, 0, Y)
                e.Graphics.DrawString(My.Forms.Objednavka.DatumOdDateTimePicker.Text, PísmoPodNadpisu, Brushes.Black, 100, Y)

                e.Graphics.DrawString("do:", PísmoPodNadpisu, Brushes.Black, 280, Y)
                e.Graphics.DrawString(My.Forms.Objednavka.DatumDoDateTimePicker.Text, PísmoPodNadpisu, Brushes.Black, 320, Y)

                PrRadky += 1
                Y = PrRadky * PísmoNadpisu.GetHeight(e.Graphics)

                e.Graphics.DrawString("Číslo objednávky:", PísmoHlavickyTabulky, Brushes.Black, 0, Y)
                e.Graphics.DrawString(My.Forms.Objednavka.IDTextBox.Text, PísmoHlavickyTabulky, Brushes.Black, 150, Y)


                ' OBSAH DOKUMENTU

                PrRadky += 4
                Y = PrRadky * PísmoHlavickyTabulky.GetHeight(e.Graphics)

                ' Ubytování
                If My.Forms.Objednavka.CheckBoxUbytovani.Checked = True Then

                    PrRadky += 2
                    Y = PrRadky * PísmoHlavickyTabulky.GetHeight(e.Graphics)

                    e.Graphics.DrawString("UBYTOVÁNÍ:", PísmoPodNadpisu, Brushes.Black, 0, Y)

                    PrRadky += 2
                    Y = PrRadky * PísmoHlavickyTabulky.GetHeight(e.Graphics)

                    e.Graphics.DrawString("Počet nocí:", PísmoHlavickyTabulky, Brushes.Black, 0, Y)
                    e.Graphics.DrawString(My.Forms.Objednavka.TextBoxPocetNoci.Text, PísmoHlavickyTabulky, Brushes.Black, 180, Y)

                    PrRadky += 1
                    Y = PrRadky * PísmoHlavickyTabulky.GetHeight(e.Graphics)

                    Dim strPocetDeti As Integer = My.Forms.Objednavka.TextBoxDeti_6_15.Text + My.Forms.Objednavka.TextBoxDeti_2_6.Text + My.Forms.Objednavka.TextBoxDeti_0_2.Text
                    Dim strPocetOsobCelkem As Integer = My.Forms.Objednavka.TextBoxDospeli.Text + strPocetDeti

                    e.Graphics.DrawString("Počet osob celkem:", PísmoHlavickyTabulky, Brushes.Black, 0, Y)
                    e.Graphics.DrawString(strPocetOsobCelkem, PísmoHlavickyTabulky, Brushes.Black, 180, Y)

                    e.Graphics.DrawString("Z toho dětí:", PísmoHlavickyTabulky, Brushes.Black, 300, Y)
                    e.Graphics.DrawString(strPocetDeti, PísmoHlavickyTabulky, Brushes.Black, 400, Y)

                    'PrRadky += 2
                    'Y = PrRadky * PísmoHlavickyTabulky.GetHeight(e.Graphics)

                End If

                ' Akce v restauraci
                If My.Forms.Objednavka.CheckBoxAkceRestaurace.Checked = True Then

                    PrRadky += 2
                    Y = PrRadky * PísmoHlavickyTabulky.GetHeight(e.Graphics)

                    e.Graphics.DrawString("AKCE V RESTAURACI:", PísmoPodNadpisu, Brushes.Black, 0, Y)

                    PrRadky += 2
                    Y = PrRadky * PísmoHlavickyTabulky.GetHeight(e.Graphics)

                    e.Graphics.DrawString("Počet osob:", PísmoHlavickyTabulky, Brushes.Black, 0, Y)
                    e.Graphics.DrawString(My.Forms.Objednavka.PocetOsobAkceTextBox.Text, PísmoHlavickyTabulky, Brushes.Black, 180, Y)

                    Dim strTextPozadavku As String = ""

                    If My.Forms.Objednavka.CheckBoxSvatba.Checked = True Then strTextPozadavku = strTextPozadavku & "svatba"

                    If My.Forms.Objednavka.CheckBoxSvatbaVMiste.Checked = True Then
                        If strTextPozadavku = "" Then
                            strTextPozadavku = "svatba v místě"
                        Else
                            strTextPozadavku = strTextPozadavku & ", svatba v místě"
                        End If
                    End If

                    If My.Forms.Objednavka.CheckBoxNajem.Checked = True Then
                        If strTextPozadavku = "" Then
                            strTextPozadavku = "nájem celého objektu"
                        Else
                            strTextPozadavku = strTextPozadavku & ", nájem celého objektu"
                        End If
                    End If

                    If My.Forms.Objednavka.CheckBoxTubus.Checked = True Then
                        If strTextPozadavku = "" Then
                            strTextPozadavku = "tubus"
                        Else
                            strTextPozadavku = strTextPozadavku & ", tubus"
                        End If
                    End If

                    If My.Forms.Objednavka.CheckBoxSal.Checked = True Then
                        If strTextPozadavku = "" Then
                            strTextPozadavku = "sál"
                        Else
                            strTextPozadavku = strTextPozadavku & ", sál"
                        End If
                    End If

                    If My.Forms.Objednavka.CheckBoxOslava.Checked = True Then
                        If strTextPozadavku = "" Then
                            strTextPozadavku = "oslava"
                        Else
                            strTextPozadavku = strTextPozadavku & ", oslava"
                        End If
                    End If

                    PrRadky += 1
                    Y = PrRadky * PísmoHlavickyTabulky.GetHeight(e.Graphics)
                    e.Graphics.DrawString(strTextPozadavku, PísmoHlavickyTabulky, Brushes.Black, 0, Y)


                End If

                ' Doplňující informace
                PrRadky += 2
                Y = PrRadky * PísmoHlavickyTabulky.GetHeight(e.Graphics)

                e.Graphics.DrawString("DALŠÍ INFORMACE:", PísmoPodNadpisu, Brushes.Black, 0, Y)

                PrRadky += 2
                Y = PrRadky * PísmoHlavickyTabulky.GetHeight(e.Graphics)

                e.Graphics.DrawString(My.Forms.Objednavka.PoznamkaTextBox.Text, PísmoTisku, Brushes.Black, 0, Y)


                PrRadky += 2

            Else






            End If




            PrRadky += 2

            ' OBSAH DOKUMENTU
            ' Print each line of the file.
            'While PrRadky < PrRadkyCelkem

            '    Y = PrRadky * PísmoHlavickyTabulky.GetHeight(e.Graphics)

            '    If Not rsObj.BOF And Not rsObj.EOF Then

            '        e.Graphics.DrawString("Datum od:", PísmoHlavickyTabulky, Brushes.Black, 0, Y)
            '        e.Graphics.DrawString("Datum do:", PísmoHlavickyTabulky, Brushes.Black, 150, Y)
            '        e.Graphics.DrawString("Návratový kód Old", PísmoHlavickyTabulky, Brushes.Black, 250, Y)
            '        e.Graphics.DrawString("ID objednávky", PísmoHlavickyTabulky, Brushes.Black, 400, Y)
            '        e.Graphics.DrawString("ID zákazníka", PísmoHlavickyTabulky, Brushes.Black, 500, Y)

            '        PrRadky += 1
            '        Y = PrRadky * PísmoHlavickyTabulky.GetHeight(e.Graphics)

            '        'strPolozka = "Udalost"
            '        If Not IsDBNull(rsPNK.Fields("Udalost").Value) Then
            '            e.Graphics.DrawString(rsPNK.Fields("Udalost").Value, PísmoTisku, Brushes.Black, 0, Y)
            '        End If

            '        PrRadky += 1
            '        Y = PrRadky * PísmoHlavickyTabulky.GetHeight(e.Graphics)

            '        'strPolozka = "NavratovyKod"
            '        If Not IsDBNull(rsPNK.Fields("NavratovyKod").Value) Then
            '            e.Graphics.DrawString(rsPNK.Fields("NavratovyKod").Value, PísmoTisku, Brushes.Black, 150, Y)
            '        End If

            '        'strPolozka = "NavratovyKodOld"
            '        If Not IsDBNull(rsPNK.Fields("NavratovyKodOld").Value) Then
            '            e.Graphics.DrawString(rsPNK.Fields("NavratovyKodOld").Value, PísmoTisku, Brushes.Black, 250, Y)
            '        End If

            '        'strPolozka = "ID_Objednavka"
            '        If Not IsDBNull(rsPNK.Fields("ID_Objednavka").Value) Then
            '            e.Graphics.DrawString(rsPNK.Fields("ID_Objednavka").Value, PísmoTisku, Brushes.Black, 400, Y)
            '        End If

            '        'strPolozka = "ID_Zakaznik"
            '        If Not IsDBNull(rsPNK.Fields("ID_Zakaznik").Value) Then
            '            e.Graphics.DrawString(rsPNK.Fields("ID_Zakaznik").Value, PísmoTisku, Brushes.Black, 500, Y)
            '        End If

            '        PrRadky += 1.5
            '        Y = PrRadky * PísmoHlavickyTabulky.GetHeight(e.Graphics)

            '        PrRadky += 1.5
            '        Y = PrRadky * PísmoTisku.GetHeight(e.Graphics)


            '        rsPNK.MoveNext()
            '        If rsPNK.BOF And rsPNK.EOF Then
            '            Exit While
            '        End If
            '    Else

            '        Exit While
            '    End If

            'End While

            '' If more lines exist, print another page.
            'If Not rsObj.BOF And Not rsObj.EOF Then
            '    e.Graphics.DrawString("Strana " & PrStrana, PísmoCislaStranky, Brushes.Black, (e.MarginBounds.Width / 2) - 30, e.PageBounds.Height - 130)
            '    PrStrana += 1
            '    e.HasMorePages = True
            'Else
            '    e.Graphics.DrawString("Strana " & PrStrana, PísmoCislaStranky, Brushes.Black, (e.MarginBounds.Width / 2) - 30, e.PageBounds.Height - 130)
            '    e.HasMorePages = False
            '    rsObj.Close()
            '    cn.Close()
           

            'End If

        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Private Sub PrintObjednavka_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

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

    Private Sub PrintObjednavka_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

    Private Sub PrintObjednavka_Load(sender As Object, e As EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

    End Sub

End Class