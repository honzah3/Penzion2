Public Class KontrolaPokoju

    Private Sub KontrolaPokoju_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        'Call subCopyToDiskGoogle()
        My.Forms.FiltrDatumKontrolaObsazeni.Show()

    End Sub

    Private Sub KontrolaPokoju_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        ' F11 - Tisk kontroly obsazení pokojů
        If e.KeyCode = Keys.F11 Then
            My.Forms.PrintKontrolaPokoju.ShowDialog()
        End If

        ' F12 - Tisk pro pokojskou
        If e.KeyCode = Keys.F12 Then
            My.Forms.PrintProPokojskou.Show()
            Me.Hide()
        End If

        ' Alt+T - Vytvoření dokumentu pro tisk PrehleObjednavek.txt
        If e.Alt And e.KeyCode = Keys.T Then
            Call subTiskKontrolaObsazeniPokoju()
        End If

    End Sub

    Private Sub KontrolaPokoju_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        'Call subCopyFromDiskGoogle()
        'TODO: This line of code loads data into the 'DataPenzionDataSet.tblKontrolaPokoju' table. You can move, or remove it, as needed.
        'Me.TblKontrolaPokojuTableAdapter.Fill(Me.DataPenzionDataSet.tblKontrolaPokoju)
        'TODO: This line of code loads data into the 'DataPenzionDataSet.qryObjednavka' table. You can move, or remove it, as needed.
        Me.QryObjednavkaTableAdapter.Fill(Me.DataPenzionDataSet.qryObjednavka)
        'TODO: This line of code loads data into the 'DataPenzionDataSet.qryKontrolaPokoju' table. You can move, or remove it, as needed.
        If strVyberBudovy = 1 Then Me.QryKontrolaPokojuTableAdapter.FillBy1(Me.DataPenzionDataSet.qryKontrolaPokoju)
        If strVyberBudovy = 2 Then Me.QryKontrolaPokojuTableAdapter.FillBy2(Me.DataPenzionDataSet.qryKontrolaPokoju)
        If strVyberBudovy = 3 Then Me.QryKontrolaPokojuTableAdapter.FillBy3(Me.DataPenzionDataSet.qryKontrolaPokoju)
        If strVyberBudovy = 12 Then Me.QryKontrolaPokojuTableAdapter.FillBy12(Me.DataPenzionDataSet.qryKontrolaPokoju)
        If strVyberBudovy = 13 Then Me.QryKontrolaPokojuTableAdapter.FillBy13(Me.DataPenzionDataSet.qryKontrolaPokoju)
        If strVyberBudovy = 23 Then Me.QryKontrolaPokojuTableAdapter.FillBy23(Me.DataPenzionDataSet.qryKontrolaPokoju)
        If strVyberBudovy = 123 Then Me.QryKontrolaPokojuTableAdapter.Fill123(Me.DataPenzionDataSet.qryKontrolaPokoju)

        Me.Text = "Obsazené pokoje v termínu od " & DOd & " do " & DDo

        If strVyberBudovy = 1 Then Me.Text = Me.Text & " - budova 1"
        If strVyberBudovy = 2 Then Me.Text = Me.Text & " - budova 2"
        If strVyberBudovy = 3 Then Me.Text = Me.Text & " - budova 3"
        If strVyberBudovy = 12 Then Me.Text = Me.Text & " - budovy 1 a 2"
        If strVyberBudovy = 13 Then Me.Text = Me.Text & " - budovy 1 a 3"
        If strVyberBudovy = 23 Then Me.Text = Me.Text & " - budovy 2 a 3"
        If strVyberBudovy = 123 Then Me.Text = Me.Text & " - budovy 1, 2, 3"

    End Sub

    Private Sub QryKontrolaPokojuDataGridView_RowPrePaint(sender As Object, e As System.Windows.Forms.DataGridViewRowPrePaintEventArgs) Handles QryKontrolaPokojuDataGridView.RowPrePaint

        Dim row As DataGridViewRow = Me.QryKontrolaPokojuDataGridView.Rows(e.RowIndex)
        With row

            If (.Cells(11).Value = True) Then
                .DefaultCellStyle.BackColor = Color.Yellow
            End If

            If (.Cells(12).Value = True) Then
                .DefaultCellStyle.BackColor = Color.OrangeRed
            End If
        End With

    End Sub

    Private Sub ButtonPrint_Click(sender As System.Object, e As System.EventArgs) Handles ButtonPrint.Click

        My.Forms.PrintKontrolaPokoju.ShowDialog()

    End Sub

    Private Sub ButtonKolize_Click(sender As System.Object, e As System.EventArgs) Handles ButtonKolize.Click

        Me.QryKontrolaPokojuBindingSource3.Filter = "Kolize=" & True & " OR " & "Uklidit=" & True

    End Sub

    Private Sub ButtonVse_Click(sender As System.Object, e As System.EventArgs) Handles ButtonVse.Click

        QryKontrolaPokojuBindingSource3.RemoveFilter()

    End Sub

    Private Sub ButtonKonec_Click_1(sender As Object, e As EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub KontrolaPokoju_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Cursor = Cursors.WaitCursor

    End Sub

    Private Sub TiskProPokojskou_Click(sender As Object, e As EventArgs) Handles TiskProPokojskou.Click

        My.Forms.PrintProPokojskou.Show()
        Me.Hide()

    End Sub


    Private Sub KontrolaPokoju_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub
End Class