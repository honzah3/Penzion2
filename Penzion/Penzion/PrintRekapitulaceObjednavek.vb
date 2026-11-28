Imports System.ComponentModel
Imports System.Drawing.Printing

Public Class PrintRekapitulaceObjednavek

    Private X As Integer = 0
    Private Y As Integer = 0

    Private PrRadky As Integer = 0
    Private PrRadkyCelkem As Integer = 0
    Private PrStrana As Integer = 1

    Private Lmargin, Rmargin, Tmargin, Bmargin As Integer
    Private SirkaStranky, VyskaStranky As Integer

    Private PismoHlavicky As Font
    Private PismoNadpisu As Font
    Private PismoPodNadpisu As Font
    Private PismoTabulky As Font
    Private PismoCislaStrany As Font
    Private PismoZahlavi As Font

    Private cn As New ADODB.Connection
    Private rsData As New ADODB.Recordset


    'Private CisloZaznamu As Double = 0
    'Private linesPerPage As Single = 0

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click

        Me.Close()
    End Sub

    Private Sub PrintRekapitulaceObjednavek_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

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

    Private Sub PrintRekapitulaceObjednavek_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        My.Forms.KontrolniSestavy.Show()

    End Sub

    Private Sub DateTimePickerOd_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerOd.ValueChanged

        datKontrDatOd = DateTimePickerOd.Value.Date
        DOd = datKontrDatOd

    End Sub

    Private Sub ButtonDnes_Click(sender As Object, e As EventArgs) Handles ButtonDnes.Click

        Me.DateTimePickerOd.Value = Date.Now
        'Me.DateTimePickerDo.Value = Date.Now

        datKontrDatOd = Me.DateTimePickerOd.Value.Date
        'datKontrDatDo = Me.DateTimePickerDo.Value.Date

        DOd = datKontrDatOd
        'DDo = datKontrDatDo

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
            If DateTime.Compare(DateTimePickerDo.Value, DateTimePickerOd.Value) < 0 Then
                MsgBox("Datum Do musí být větší nebo rovno Datum Od", MsgBoxStyle.Critical, "Systémová zpráva")
                Me.DateTimePickerDo.Select()
                Exit Sub
            End If

            datKontrDatOd = Me.DateTimePickerOd.Value.Date
            datKontrDatDo = Me.DateTimePickerDo.Value.Date

            'DOd = datKontrDatOd
            'DDo = datKontrDatDo

            ' Výběr záznamů z ubytovací knihy
            Dim cn1 As New ADODB.Connection
            Dim rsData1 As New ADODB.Recordset
            Dim strFilter As String = ""

            cn1.Open(con)
            rsData1.Open("qryRekapitulace", cn1, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            If strVyber = 0 Then
                strFilter = "DatumDo>=#" & datKontrDatOd & "# AND " & "DatumOd<=#" & datKontrDatDo & "#"
            Else
                strFilter = "DatumDo>=#" & datKontrDatOd & "# AND " & "DatumOd<=#" & datKontrDatDo & "# AND Ubytovani='A'"
            End If

            rsData1.Filter = strFilter

            ' Konec když neexistují záznamy
            If rsData1.BOF And rsData1.EOF Then
                MsgBox("Ve vybraném období nejsou žádné objednávky.", MsgBoxStyle.Information, "Systémová zpráva")
            Else
                Me.PrintPreviewDialog1.Document = Me.PrintDocument1
                Me.PrintPreviewDialog1.ShowDialog()
            End If

            rsData1.Close()
            cn1.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "PrintRekapitulaceObjednavek_ButtonNahledDokumentu")
        End Try

    End Sub

    Private Sub ButtonTisk_Click(sender As Object, e As EventArgs) Handles ButtonTisk.Click
        Try
            'If DateTime.Compare(DateTimePickerDo.Value, DateTimePickerOd.Value) < 0 Then

            '    MsgBox("Datum Do musí být větší nebo rovno Datum Od", MsgBoxStyle.Critical, "Systémová zpráva")
            '    Me.DateTimePickerDo.Select()
            '    Exit Sub
            'End If

            datKontrDatOd = Me.DateTimePickerOd.Value.Date
            datKontrDatDo = Me.DateTimePickerDo.Value.Date

            'DOd = datKontrDatOd
            'DDo = datKontrDatDo

            ' Výběr záznamů z ubytovací knihy
            Dim cn1 As New ADODB.Connection
            Dim rsData1 As New ADODB.Recordset
            Dim strFilter As String = ""

            cn1.Open(con)
            rsData1.Open("qryRekapitulace", cn1, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            If strVyber = 0 Then
                strFilter = "DatumDo>=#" & datKontrDatOd & "# AND " & "DatumOd<=#" & datKontrDatDo & "#"
            Else
                strFilter = "DatumDo>=#" & datKontrDatOd & "# AND " & "DatumOd<=#" & datKontrDatDo & "# AND Ubytovani='A'"
            End If

            rsData1.Filter = strFilter

            ' Konec když neexistují záznamy
            If rsData1.BOF And rsData1.EOF Then
                MsgBox("Ve vybraném období nejsou žádné objednávky.", MsgBoxStyle.Information, "Systémová zpráva")
            Else
                PrintDocument1.Print()
            End If

            rsData1.Close()
            cn1.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "PrintRekapitulaceObjednavek_ButtonNahledDokumentu")
        End Try

    End Sub

    Private Sub PrintRekapitulaceObjednavek_Load(sender As Object, e As EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        DateTimePickerOd.Value = datKontrDatOd
        DateTimePickerDo.Value = datKontrDatDo

        DOd = datKontrDatOd
        DDo = datKontrDatDo

        CheckedListBoxVyber.SetItemChecked(0, True)
        CheckedListBoxVyber.SetItemChecked(1, False)
        strVyber = 0

        Dim cn As New ADODB.Connection
        Dim rsObj As New ADODB.Recordset
        Dim strFilter As String

        cn.Open(con)
        rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        strFilter = "(" & "DatumOd>=#" & datKontrDatOd & "# AND " & "DatumOd<=#" & datKontrDatDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                        & " OR " _
                        & "(" & "DatumDo>=#" & datKontrDatOd & "# AND " & "DatumDo<=#" & datKontrDatDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                        & " OR " _
                        & "(" & "DatumOd<=#" & datKontrDatOd & "# AND " & "DatumDo>=#" & datKontrDatDo & "# AND  " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")" _
                        & " OR " _
                        & "(" & "DatumOd>=#" & datKontrDatOd & "# AND " & "DatumDo<=#" & datKontrDatDo & "# AND " & "Zruseno=False" & " AND " & "Ubytovani=True" & ")"

        rsObj.Filter = strFilter

        Cursor = Cursors.WaitCursor

        'Nastavení Progress Bar
        ' i = počet záznamů ve výběru Objednávek
        Dim i As Integer = rsObj.RecordCount

        If i > 0 Then
            My.Forms.KontrolniSestavy.ProgressBar1.Maximum = i
            My.Forms.KontrolniSestavy.ProgressBar1.Value = 0
            My.Forms.KontrolniSestavy.ProgressBar1.Visible = True
            My.Forms.KontrolniSestavy.LabelPorovnani.Text = "Kontrola plateb v období " & datKontrDatOd & " - " & datKontrDatDo
            My.Forms.KontrolniSestavy.LabelPorovnani.Visible = True
            My.Forms.KontrolniSestavy.LabelPorovnani.Refresh()
        End If

        strID_ObjednavkaOld = strID_Objednavka
        strID_ZakaznikOld = strID_Zakaznik

        If Not rsObj.BOF And Not rsObj.EOF Then
            Do While Not rsObj.EOF
                strID_Objednavka = rsObj.Fields("ID").Value
                strID_Zakaznik = rsObj.Fields("ID_Zakaznik").Value
                Call subPlatby()

                If i > 0 Then
                    My.Forms.KontrolniSestavy.ProgressBar1.Value = My.Forms.KontrolniSestavy.ProgressBar1.Value + 1
                End If

                rsObj.MoveNext()
            Loop
        End If

        strID_Zakaznik = strID_ZakaznikOld
        strID_Objednavka = strID_ObjednavkaOld

        If i > 0 Then
            My.Forms.KontrolniSestavy.ProgressBar1.Visible = False
            My.Forms.KontrolniSestavy.LabelPorovnani.Visible = False
        End If

        rsObj.Close()
        cn.Close()


    End Sub

    Private Sub PrintRekapitulaceObjednavek_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        datKontrDatOd = Me.DateTimePickerOd.Value.Date
        datKontrDatDo = Me.DateTimePickerDo.Value.Date

    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument1.PrintPage

        Try

            'Zapne anti-aliasing textu - nastaveno ve vlastnostech PrintPreviewDialog1
            'e.Graphics.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAlias

            X = 0
            Y = 0

            ' ZÁHLAVÍ STRÁNKY
            Dim textZahlavi As String = "Penzion a restaurace Žlebská Lhotka"
            ' vycentrování textu
            Dim stringSize As New SizeF
            stringSize = e.Graphics.MeasureString(textZahlavi, PismoZahlavi)
            Dim strSize As String = stringSize.Width
            X = (e.MarginBounds.Width - stringSize.Width) / 2
            Dim drawFormat As New StringFormat
            drawFormat.LineAlignment = StringAlignment.Center
            e.Graphics.DrawString(textZahlavi, PismoZahlavi, Brushes.Black, X, Y)
            ' podtržení záhlaví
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
                e.Graphics.DrawString("PŘEHLED OBJEDNÁVEK", PismoNadpisu, Brushes.Black, 0, Y)

                PrRadky += 1
                Y = PrRadky * PismoNadpisu.GetHeight(e.Graphics)

                e.Graphics.DrawString("za období", PismoPodNadpisu, Brushes.Black, 0, Y)
                e.Graphics.DrawString("od:", PismoPodNadpisu, Brushes.Black, 120, Y)
                e.Graphics.DrawString(datKontrDatOd, PismoPodNadpisu, Brushes.Black, 160, Y)
                e.Graphics.DrawString("do:", PismoPodNadpisu, Brushes.Black, 270, Y)
                e.Graphics.DrawString(datKontrDatDo, PismoPodNadpisu, Brushes.Black, 310, Y)

                If strVyber = 1 Then e.Graphics.DrawString("(pouze ubytování)", PismoPodNadpisu, Brushes.Black, 420, Y)

                PrRadky += 3
                'PrRadky += 2
                'Y = PrRadky * PismoHlavicky.GetHeight(e.Graphics)

            End If

            PrRadky += 2

            ' OBSAH DOKUMENTU
            ' Print each line of the file.


            'While PrRadky < PrRadkyCelkem

            Y = PrRadky * PismoHlavicky.GetHeight(e.Graphics)

            ' HLAVIČKA DOKUMENTU
            e.Graphics.DrawString("ID_Obj", PismoHlavicky, Brushes.Black, 0, Y)
            e.Graphics.DrawString("ID_Zak", PismoHlavicky, Brushes.Black, 50, Y)
            e.Graphics.DrawString("Datum Od", PismoHlavicky, Brushes.Black, 100, Y)
            e.Graphics.DrawString("Datum Do", PismoHlavicky, Brushes.Black, 170, Y)
            e.Graphics.DrawString("Příjmení", PismoHlavicky, Brushes.Black, 250, Y)
            e.Graphics.DrawString("Počet", PismoHlavicky, Brushes.Black, 370, Y)
            e.Graphics.DrawString("Forma", PismoHlavicky, Brushes.Black, 420, Y)
            e.Graphics.DrawString("Přijata", PismoHlavicky, Brushes.Black, 560, Y)
            e.Graphics.DrawString("Počet", PismoHlavicky, Brushes.Black, 640, Y)
            e.Graphics.DrawString("Ceník", PismoHlavicky, Brushes.Black, 720, Y)
            e.Graphics.DrawString("Ubytování", PismoHlavicky, Brushes.Black, 810, Y)
            e.Graphics.DrawString("Cena s DPH", PismoHlavicky, Brushes.Black, 890, Y)

            PrRadky += 1
            Y = PrRadky * PismoHlavicky.GetHeight(e.Graphics)

            e.Graphics.DrawString("nocí", PismoHlavicky, Brushes.Black, 370, Y)
            e.Graphics.DrawString("objednávky", PismoHlavicky, Brushes.Black, 420, Y)
            e.Graphics.DrawString("dne", PismoHlavicky, Brushes.Black, 560, Y)
            e.Graphics.DrawString("ubytov.", PismoHlavicky, Brushes.Black, 640, Y)
            'e.Graphics.DrawString("ceny", PismoHlavicky, Brushes.Black, 720, Y)

            PrRadky += 2
            Y = PrRadky * PismoHlavicky.GetHeight(e.Graphics)

            ' TĚLO DOKUMENTU
            While PrRadky < PrRadkyCelkem
                If Not rsData.BOF And Not rsData.EOF Then

                    PrRadky += 1
                    Y = PrRadky * PismoHlavicky.GetHeight(e.Graphics)

                    'strPolozka = "ID_Obj"
                    If Not IsDBNull(rsData.Fields("ID_Obj").Value) Then
                        e.Graphics.DrawString(rsData.Fields("ID_Obj").Value, PismoTabulky, Brushes.Black, 0, Y)
                    End If

                    'strPolozka = "ID_Zakaznik"
                    If Not IsDBNull(rsData.Fields("ID_Zakaznik").Value) Then
                        e.Graphics.DrawString(rsData.Fields("ID_Zakaznik").Value, PismoTabulky, Brushes.Black, 50, Y)
                    End If

                    'strPolozka = "DatumOd"
                    If Not IsDBNull(rsData.Fields("DatumOd").Value) Then
                        e.Graphics.DrawString(rsData.Fields("DatumOd").Value, PismoTabulky, Brushes.Black, 100, Y)
                    End If

                    'strPolozka = "DatumDo"
                    If Not IsDBNull(rsData.Fields("DatumDo").Value) Then
                        e.Graphics.DrawString(rsData.Fields("DatumDo").Value, PismoTabulky, Brushes.Black, 170, Y)
                    End If

                    'strPolozka = "Prijmeni"
                    If Not IsDBNull(rsData.Fields("Prijmeni").Value) Then
                        e.Graphics.DrawString(rsData.Fields("Prijmeni").Value, PismoTabulky, Brushes.Black, 250, Y)
                    End If

                    'PrRadky += 1
                    'Y = PrRadky * PismoHlavicky.GetHeight(e.Graphics)

                    'strPolozka = "PocetNoci"
                    If Not IsDBNull(rsData.Fields("PocetNoci").Value) Then
                        e.Graphics.DrawString(rsData.Fields("PocetNoci").Value, PismoTabulky, Brushes.Black, 380, Y)
                    End If

                    'PrRadky += 1
                    'Y = PrRadky * PismoHlavicky.GetHeight(e.Graphics)

                    'strPolozka = "ObjForma"
                    If Not IsDBNull(rsData.Fields("ObjForma").Value) Then
                        e.Graphics.DrawString(rsData.Fields("ObjForma").Value, PismoTabulky, Brushes.Black, 420, Y)
                    End If

                    'strPolozka = "ObjPrijata"
                    If Not IsDBNull(rsData.Fields("ObjPrijata").Value) Then
                        e.Graphics.DrawString(rsData.Fields("ObjPrijata").Value, PismoTabulky, Brushes.Black, 560, Y)
                    End If

                    'strPolozka = "PocetOsob"
                    If Not IsDBNull(rsData.Fields("PocetOsob").Value) Then
                        e.Graphics.DrawString(rsData.Fields("PocetOsob").Value, PismoTabulky, Brushes.Black, 640, Y)
                    End If

                    'strPolozka = "VypocetCeny"
                    If Not IsDBNull(rsData.Fields("VypocetCeny").Value) Then
                        e.Graphics.DrawString(rsData.Fields("VypocetCeny").Value, PismoTabulky, Brushes.Black, 720, Y)
                    End If

                    'PrRadky += 1
                    'Y = PrRadky * PismoTabulky.GetHeight(e.Graphics)

                    'strPolozka = "Ubytovani"
                    If Not IsDBNull(rsData.Fields("Ubytovani").Value) Then
                        'e.Graphics.DrawString(rsData.Fields("Ubytovani").Value, PismoTabulky, Brushes.Black, 840, Y)
                        If rsData.Fields("Ubytovani").Value = "A" Then
                            e.Graphics.DrawString("Ano", PismoTabulky, Brushes.Black, 840, Y)
                        Else
                            e.Graphics.DrawString("Ne", PismoTabulky, Brushes.Black, 840, Y)
                        End If
                    Else
                        e.Graphics.DrawString("Ne", PismoTabulky, Brushes.Black, 840, Y)
                    End If

                    'strPolozka = "CelkemCena"
                    If Not IsDBNull(rsData.Fields("CelkemSDPHPoSleve").Value) Then
                        e.Graphics.DrawString(rsData.Fields("CelkemSDPHPoSleve").Value, PismoTabulky, Brushes.Black, 900, Y)
                    End If

                    PrRadky += 1
                    Y = PrRadky * PismoTabulky.GetHeight(e.Graphics)

                    ' Podtržení
                    X = 0
                    Do While X <= e.MarginBounds.Width
                        e.Graphics.DrawString("-", PismoTabulky, Brushes.Black, X, Y)
                        X = X + 4
                    Loop

                    PrRadky += 1
                    Y = PrRadky * PismoTabulky.GetHeight(e.Graphics)

                    rsData.MoveNext()

                    If rsData.BOF And rsData.EOF Then
                        Exit While
                    End If

                Else

                    Exit While
                End If

            End While

            ' If more lines exist, print another page.
            If Not rsData.BOF And Not rsData.EOF Then
                e.Graphics.DrawString("Strana " & PrStrana, PismoCislaStrany, Brushes.Black, (e.MarginBounds.Width / 2) - 30, e.PageBounds.Height - 130)
                PrStrana += 1
                e.HasMorePages = True
            Else
                e.Graphics.DrawString("Strana " & PrStrana, PismoCislaStrany, Brushes.Black, (e.MarginBounds.Width / 2) - 30, e.PageBounds.Height - 130)
                e.HasMorePages = False
                rsData.Close()
                cn.Close()


            End If

        Catch ex As Exception
            MsgBox(ex)
        End Try

    End Sub

    Private Sub PrintDocument1_BeginPrint(sender As Object, e As PrintEventArgs) Handles PrintDocument1.BeginPrint

        Dim strFilter As String = ""

        ' Maximalizace okna a upozorňovací okno
        Me.PrintPreviewDialog1.WindowState = FormWindowState.Maximized

        My.Forms.InfoPrint.Show()
        Application.DoEvents()

        ' Tisk dokumentu na šířku
        PrintDocument1.DefaultPageSettings.Landscape = True

        ' Načte okraje do lokálních proměnných
        With PrintDocument1.DefaultPageSettings.Margins
            If PrintDocument1.DefaultPageSettings.Landscape = True Then
                Lmargin = .Left
                Rmargin = .Right
                Tmargin = .Top
                Bmargin = .Bottom
            Else
                Lmargin = .Top
                Rmargin = .Bottom
                Tmargin = .Right
                Bmargin = .Left
            End If
        End With

        ' Převezme nastavení okrajů z originálního nastavení - nastaveno ve vlastnostech PrintDocument1
        'PrintDocument1.OriginAtMargins = True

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
        PrRadkyCelkem = (VyskaStranky / 15) + 3

        ' Nastaví stránku a řádky
        PrStrana = 1
        PrRadky = 0
        X = 5
        Y = 0

        PismoNadpisu = New Font("Arial", 20, FontStyle.Bold)
        PismoPodNadpisu = New Font("Arial", 12, FontStyle.Bold)
        PismoHlavicky = New Font("Arial", 9, FontStyle.Bold)
        PismoTabulky = New Font("Arial", 9, FontStyle.Regular)
        PismoCislaStrany = New Font("Arial", 8, FontStyle.Regular)
        PismoZahlavi = New Font("Arial", 8, FontStyle.Regular)

        ' Výběr záznamů z ubytovací knihy
        cn.Open(con)
        rsData.Open("qryRekapitulace", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        If strVyber = 0 Then
            strFilter = "DatumDo>=#" & datKontrDatOd & "# AND " & "DatumOd<=#" & datKontrDatDo & "#"
        Else
            strFilter = "DatumDo>=#" & datKontrDatOd & "# AND " & "DatumOd<=#" & datKontrDatDo & "# AND Ubytovani='A'"
        End If

        rsData.Filter = strFilter
        rsData.MoveFirst()

    End Sub

    Private Sub PrintDocument1_EndPrint(sender As Object, e As PrintEventArgs) Handles PrintDocument1.EndPrint

        My.Forms.InfoPrint.Close()
        Me.ButtonKonec.Focus()

    End Sub

    Private Sub CheckedListBoxVyber_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CheckedListBoxVyber.SelectedIndexChanged
        If CheckedListBoxVyber.GetItemChecked(0) Then strVyber = "0"
        If CheckedListBoxVyber.GetItemChecked(1) Then strVyber = "1"
    End Sub

    Private Sub CheckedListBoxVyber_Click(sender As Object, e As EventArgs) Handles CheckedListBoxVyber.Click
        If CheckedListBoxVyber.GetItemChecked(0) = False Then CheckedListBoxVyber.SetItemChecked(0, True)
        If CheckedListBoxVyber.GetItemChecked(0) = True Then CheckedListBoxVyber.SetItemChecked(0, False)

        If CheckedListBoxVyber.GetItemChecked(1) = False Then CheckedListBoxVyber.SetItemChecked(1, True)
        If CheckedListBoxVyber.GetItemChecked(1) = True Then CheckedListBoxVyber.SetItemChecked(1, False)
    End Sub

    Private Sub DateTimePickerDo_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerDo.ValueChanged

        datKontrDatDo = DateTimePickerDo.Value
        DDo = datKontrDatDo

    End Sub

    Private Sub DateTimePickerOd_Validated(sender As Object, e As EventArgs) Handles DateTimePickerOd.Validated

        If DateTime.Compare(datKontrDatDo, datKontrDatOd) < 0 Then
            DateTimePickerDo.Value = DateTimePickerOd.Value
            datKontrDatDo = DateTimePickerDo.Value
            DDo = datKontrDatDo
        End If

    End Sub

    Private Sub DateTimePickerDo_Validating(sender As Object, e As CancelEventArgs) Handles DateTimePickerDo.Validating

        If DateTime.Compare(DateTimePickerDo.Value, DateTimePickerOd.Value) < 0 Then

            MsgBox("Datum Do musí být větší nebo rovno Datum Od", MsgBoxStyle.Critical, "Systémová zpráva")
            e.Cancel = True

        End If

    End Sub

    Private Sub PrintRekapitulaceObjednavek_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub
End Class