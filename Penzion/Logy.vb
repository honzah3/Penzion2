Public Class Logy
    Private Sub TblLogBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblLogBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.TblLogyBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

    End Sub

    Private Sub Logy_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

        'Call subCopyFromDiskGoogle()
        'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.tblLogy'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.TblLogyTableAdapter.FillByRazeni(Me.DataPenzionDataSet.tblLogy)

    End Sub

    Private Sub Logy_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        'Call subCopyToDiskGoogle()
        My.Forms.Sluzby.Show()

    End Sub

    Private Sub ButtonNeStartKonec_Click(sender As Object, e As EventArgs) Handles ButtonNeStartKonec.Click

        Dim source1 As New BindingSource
        Dim strFilter As String

        source1.DataSource = (Me.TblLogBindingSource)

        'strFilter = "LogText <> 'START PROGRAMU'" & " And " & "LogText <> 'KONEC PROGRAMU'"

        strFilter = "LogText <> 'START PROGRAMU'" & " AND NOT " & "LogText Like 'KONEC PROGRAMU*'"

        source1.Filter = strFilter

        Me.TblLogyDataGridView.DataSource = source1
        Me.TblLogyBindingNavigator.BindingSource = source1
    End Sub

    Private Sub ButtonVsechnyZaznamy_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonVsechnyZaznamy.Click

        Dim source1 As New BindingSource
        source1.DataSource = (Me.TblLogBindingSource)
        source1.Filter = True

        Me.TblLogyDataGridView.DataSource = source1
        Me.TblLogyBindingNavigator.BindingSource = source1

        Me.Text = "Záznam logů"

    End Sub

    Private Sub ButtonPouzeZakaznik_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonPouzeZakaznik.Click

        Dim source1 As New BindingSource
        Dim strFilter As String

        source1.DataSource = (Me.TblLogBindingSource)

        strFilter = "LogText Like 'ZÁKAZNÍK*'"

        source1.Filter = strFilter

        Me.TblLogyDataGridView.DataSource = source1
        Me.TblLogyBindingNavigator.BindingSource = source1

    End Sub

    Private Sub ButtonPouzeObjednavka_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonPouzeObjednavka.Click

        Dim source1 As New BindingSource
        Dim strFilter As String

        source1.DataSource = (Me.TblLogBindingSource)

        strFilter = "LogText Like 'OBJEDNÁVKA*'"

        source1.Filter = strFilter

        Me.TblLogyDataGridView.DataSource = source1
        Me.TblLogyBindingNavigator.BindingSource = source1

    End Sub

    Private Sub ButtonIDZakaznika_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonIDZakaznika.Click

        Try

            Dim strPomocna As String
            Dim strFilter As String

            strPomocna = InputBox("Zadejte ID zákazníka:", "Výběr záznamů dle ID zákazníka")

            If strPomocna = "" Then
                MsgBox("Nebyl vybrán žádný zákazník.", MsgBoxStyle.Exclamation, "Systémová zpráva")
                Exit Sub
            End If

            Dim cn As New ADODB.Connection
            Dim rs As New ADODB.Recordset
            cn.Open(con)
            rs.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            strFilter = "ID=" & strPomocna
            rs.Filter = strFilter
            If rs.BOF Or rs.EOF Then
                MsgBox("Zákazník nebyl nalezen.", MsgBoxStyle.Exclamation, "Systémová zpráva")
                Exit Sub
            End If
            Me.Text = "Záznam logů - vybrán zákazník " & rs.Fields("Prijmeni").Value & " " & rs.Fields("Jmeno").Value
            rs.Close()
            cn.Close()

            Dim source1 As New BindingSource
            source1.DataSource = (Me.TblLogBindingSource)
            strFilter = "logZakaz Like '" & strPomocna & "'"
            source1.Filter = strFilter

            Me.TblLogyDataGridView.DataSource = source1
            Me.TblLogyBindingNavigator.BindingSource = source1

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Výběr dle ID zákazníka")
        End Try

    End Sub

    Private Sub ButtonIDObjednavky_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonIDObjednavky.Click

        Try
            Dim strPomocna As String
            Dim strFilter As String
            Dim strObjednavka As String

            strObjednavka = InputBox("Zadejte ID objednávky:", "Výběr záznamů dle ID objednávky")

            If strObjednavka = "" Then
                MsgBox("Nebyla vybrána žádná objednávka.", MsgBoxStyle.Exclamation, "Systémová zpráva")
                Exit Sub
            End If

            Dim source1 As New BindingSource
            source1.DataSource = (Me.TblLogBindingSource)
            'strFilter = "logObjed Like '" & strPomocna & "' AND NOT " & "LogText Like 'OBJEDNÁVKA*'"
            strFilter = "logObjed Like '" & strObjednavka & "'"
            source1.Filter = strFilter

            If source1.Count = 0 Then
                MsgBox("Objednávka nebyla nalezena.", MsgBoxStyle.Exclamation, "Systémová zpráva")
                Exit Sub
            End If

            Me.TblLogyDataGridView.DataSource = source1
            Me.TblLogyBindingNavigator.BindingSource = source1

            'Me.TblLogyBindingSource.MoveFirst()
            'strPomocna = Me.TblLogyBindingSource.Current("logZakaz")
            strPomocna = Me.TblLogyDataGridView(2, 0).Value

            If Not IsDBNull(strPomocna) Then
                Dim cn As New ADODB.Connection
                Dim rs As New ADODB.Recordset
                cn.Open(con)
                rs.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
                strFilter = "ID=" & strPomocna
                rs.Filter = strFilter
                If rs.BOF Or rs.EOF Then
                    Me.Text = "Záznam logů - vybrána objednávka " & strObjednavka
                Else
                    Me.Text = "Záznam logů - vybrána objednávka " & strObjednavka & " - " & rs.Fields("Prijmeni").Value & " " & rs.Fields("Jmeno").Value
                End If

                rs.Close()
                cn.Close()

            Else
                Me.Text = "Záznam logů - vybrána objednávka " & strObjednavka
            End If


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Výběr dle ID objednávky")
        End Try

    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub Log_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Cursor = Cursors.WaitCursor

    End Sub

    Private Sub ButtonPouzeObsazenost_Click(sender As Object, e As EventArgs) Handles ButtonPouzeObsazenost.Click

        Dim source1 As New BindingSource
        Dim strFilter As String

        source1.DataSource = (Me.TblLogBindingSource)

        strFilter = "LogText Like 'OBSAZENOST*'"

        source1.Filter = strFilter

        Me.TblLogyDataGridView.DataSource = source1
        Me.TblLogyBindingNavigator.BindingSource = source1

    End Sub

    Private Sub ButtonPouzePlatby_Click(sender As Object, e As EventArgs) Handles ButtonPouzePlatby.Click

        Dim source1 As New BindingSource
        Dim strFilter As String

        source1.DataSource = (Me.TblLogBindingSource)

        strFilter = "LogText Like 'PLATBY*'"

        source1.Filter = strFilter

        Me.TblLogyDataGridView.DataSource = source1
        Me.TblLogyBindingNavigator.BindingSource = source1

    End Sub

    Private Sub TblLogDataGridView_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs)

        ' Záznam logu - Click
        strRadekLogy = Me.TblLogyDataGridView.CurrentCell.RowIndex
        'strEnter = False

        strID_Log = Me.TblLogyDataGridView(5, strRadekLogy).Value             'pro zápis do logů

        My.Forms.LogZaznam.ShowDialog()

    End Sub

    Private Sub ButtonZmenyUbytovaciKniha_Click(sender As Object, e As EventArgs) Handles ButtonZmenyUbytovaciKniha.Click

        Dim source1 As New BindingSource
        Dim strFilter As String

        source1.DataSource = (Me.TblLogBindingSource)

        strFilter = "LogText Like 'UBYTOVACÍ KNIHA*'"

        source1.Filter = strFilter

        Me.TblLogyDataGridView.DataSource = source1
        Me.TblLogyBindingNavigator.BindingSource = source1

    End Sub

    Private Sub TblLogyDataGridView_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles TblLogyDataGridView.CellDoubleClick

        strRadekLogy = Me.TblLogyDataGridView.CurrentCell.RowIndex
        strID_Log = Me.TblLogyDataGridView(5, strRadekLogy).Value
        My.Forms.LogZaznam.ShowDialog()

    End Sub

    Private Sub ButtonLibor_Click(sender As Object, e As EventArgs) Handles ButtonLibor.Click
        Dim source1 As New BindingSource
        Dim strFilter As String

        source1.DataSource = (Me.TblLogBindingSource)

        strFilter = "Login Like 'LIBOR-HP*'"

        source1.Filter = strFilter

        Me.TblLogyDataGridView.DataSource = source1
        Me.TblLogyBindingNavigator.BindingSource = source1
    End Sub

    Private Sub Logy_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

    Private Sub Logy_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Me.Visible = True Then
            ' Okno se otvírá

        Else
            ' Okno se zavírá


        End If

    End Sub


    Private Sub TblLogyDataGridView_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles TblLogyDataGridView.CellFormatting
        '' Ověření, že existuje aktuální řádek
        'Dim row = Me.TblLogyDataGridView.CurrentRow
        'If row Is Nothing Then Return

        '' Získat text z buňky ve sloupci index 3
        'Dim cellObj = row.Cells(3).Value
        'Dim text As String = If(cellObj Is Nothing, String.Empty, cellObj.ToString())

        '' Porovnání bez rozlišení velikosti písmen
        'If text.IndexOf("START PROGRAMU", StringComparison.OrdinalIgnoreCase) >= 0 Then
        '    row.DefaultCellStyle.BackColor = Color.LightGreen
        'ElseIf text.IndexOf("KONEC PROGRAMU", StringComparison.OrdinalIgnoreCase) >= 0 Then
        '    row.DefaultCellStyle.BackColor = Color.LightGreen
        'ElseIf text.IndexOf("UBYTOVACÍ KNIHA", StringComparison.OrdinalIgnoreCase) >= 0 Then
        '    row.DefaultCellStyle.BackColor = Color.LightCoral
        'Else
        '    ' ponechat výchozí barvu
        'End If

        If e.RowIndex < 0 Then Return
        Dim dgv = DirectCast(sender, DataGridView)
        If dgv.Rows(e.RowIndex).IsNewRow Then Return

        Dim obj = dgv.Rows(e.RowIndex).Cells(3).Value
        Dim text As String = If(obj Is Nothing, String.Empty, obj.ToString())

        If text.IndexOf("START PROGRAMU", StringComparison.OrdinalIgnoreCase) >= 0 Then
            dgv.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.LightGray
            dgv.Rows(e.RowIndex).DefaultCellStyle.ForeColor = Color.Black
        ElseIf text.IndexOf("KONEC PROGRAMU", StringComparison.OrdinalIgnoreCase) >= 0 Then
            dgv.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.LightGray
            dgv.Rows(e.RowIndex).DefaultCellStyle.ForeColor = Color.Black
        ElseIf text.IndexOf("UBYTOVACÍ KNIHA", StringComparison.OrdinalIgnoreCase) >= 0 Then
            'dgv.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.LightSkyBlue
            dgv.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.LightBlue
            dgv.Rows(e.RowIndex).DefaultCellStyle.ForeColor = Color.Black
        ElseIf text.IndexOf("OBSAZENOST", StringComparison.OrdinalIgnoreCase) >= 0 Then
            'dgv.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.Lime
            dgv.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.LightGreen
            dgv.Rows(e.RowIndex).DefaultCellStyle.ForeColor = Color.Black
        ElseIf text.IndexOf("OBJEDNÁVKA", StringComparison.OrdinalIgnoreCase) >= 0 Then
            dgv.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.LightPink
            dgv.Rows(e.RowIndex).DefaultCellStyle.ForeColor = Color.Black
        ElseIf text.IndexOf("PLATBY", StringComparison.OrdinalIgnoreCase) >= 0 Then
            dgv.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.LightGoldenrodYellow
            dgv.Rows(e.RowIndex).DefaultCellStyle.ForeColor = Color.Black
        ElseIf text.IndexOf("ZÁKAZNÍK", StringComparison.OrdinalIgnoreCase) >= 0 Then
            'dgv.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.LightSalmon
            dgv.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.Aqua
            dgv.Rows(e.RowIndex).DefaultCellStyle.ForeColor = Color.Black
        Else
            ' volitelně obnovit výchozí barvu
            dgv.Rows(e.RowIndex).DefaultCellStyle.BackColor = dgv.RowsDefaultCellStyle.BackColor
            dgv.Rows(e.RowIndex).DefaultCellStyle.ForeColor = dgv.RowsDefaultCellStyle.ForeColor
        End If


    End Sub
End Class