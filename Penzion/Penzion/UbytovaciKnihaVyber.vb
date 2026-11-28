Public Class UbytovaciKnihaVyber

    Private Sub TblUbytovaciKnihaBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblUbytovaciKnihaBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.TblUbytovaciKnihaBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

    End Sub

    Private Sub UbytovaciKnihaVyber_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        'Call subCopyFromDiskGoogle()
        'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.tblUbytovaciKniha'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.TblUbytovaciKnihaTableAdapter.Fill(Me.DataPenzionDataSet.tblUbytovaciKniha)

        ' Filtr ubytovací knihy
        Dim strfilter As String = "Prijmeni='" & strPrijmeniVyber & "'" & " AND " & "Jmeno='" & strJmenoVyber & "'"
        Dim source1 As New BindingSource
        source1.DataSource = Me.TblUbytovaciKnihaBindingSource
        source1.Filter = strfilter
        source1.Sort = "CisloOP DESC"
        Me.TblUbytovaciKnihaBindingNavigator.BindingSource = source1

        Me.Cursor = Cursors.Default
        Me.ButtonOK.Select()

    End Sub

    Private Sub UbytovaciKnihaVyber_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.F2 Then
            strUKVyplneni = True
            Call SubVyplneniZaznamu()
            Me.Close()
        End If

        If e.KeyCode = Keys.Escape Then
            strUKVyplneni = False
            Me.Close()
        End If

    End Sub

    Private Sub ButtonZrus_Click(sender As Object, e As EventArgs) Handles ButtonZrus.Click

        strUKVyplneni = False
        Me.Close()

    End Sub

    Private Sub SubVyplneniZaznamu()

        Try
            ' Vyplnění aktuálního záznamu v tabulce tblUbytovaciKniha

            My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(0, strRadekVyber).Value = Me.PrijmeniTextBox.Text
            My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(1, strRadekVyber).Value = Me.JmenoTextBox.Text
            My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(2, strRadekVyber).Value = Me.CisloOPTextBox.Text
            My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(3, strRadekVyber).Value = Me.DatumNarozeniTextBox.Text
            My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(4, strRadekVyber).Value = Me.UliceTextBox.Text
            My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(5, strRadekVyber).Value = Me.PSCTextBox.Text
            My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(6, strRadekVyber).Value = Me.MestoTextBox.Text
            My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(7, strRadekVyber).Value = Me.ID_ZemeTextBox.Text

            If strRadekVyber > 0 Then
                My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(8, strRadekVyber).Value = My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(8, strRadekVyber - 1).Value
                My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(9, strRadekVyber).Value = My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(9, strRadekVyber - 1).Value
                My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(12, strRadekVyber).Value = strID_Zakaznik
                My.Forms.UbytovaciKnihaZapis.TblUbytovaciKnihaDataGridView(13, strRadekVyber).Value = strID_Objednavka
            End If

            Me.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " &  System.Reflection.MethodBase.GetCurrentMethod.Name)
            Me.Close()
        End Try

    End Sub

    Private Sub ButtonOK_Click(sender As Object, e As EventArgs) Handles ButtonOK.Click

        strUKVyplneni = True
        Call SubVyplneniZaznamu()
        Me.Close()

    End Sub

    Private Sub UbytovaciKnihaVyber_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Cursor = Cursors.WaitCursor

    End Sub

    Private Sub BindingNavigatorMoveNextItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveNextItem.Click

        Me.TblUbytovaciKnihaBindingSource.MoveNext()

    End Sub

    Private Sub BindingNavigatorMovePreviousItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMovePreviousItem.Click

        Me.TblUbytovaciKnihaBindingSource.MovePrevious()

    End Sub

    Private Sub BindingNavigatorMoveFirstItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveFirstItem.Click

        Me.TblUbytovaciKnihaBindingSource.MoveFirst()

    End Sub

    Private Sub BindingNavigatorMoveLastItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveLastItem.Click

        Me.TblUbytovaciKnihaBindingSource.MoveLast()

    End Sub

    Private Sub UbytovaciKnihaVyber_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default

    End Sub
End Class