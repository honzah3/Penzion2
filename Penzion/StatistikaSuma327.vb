Public Class StatistikaSuma327

    Private Sub StatistikaSuma327_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        'Call subCopyFromDiskGoogle()
        'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.qryStatistikaSuma327'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.QryStatistikaSuma327TableAdapter.Fill(Me.DataPenzionDataSet.qryStatistikaSuma327)

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub StatistikaSuma327_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        'My.Forms.StatistikaSuma.Show()

    End Sub

    Private Sub StatistikaSuma327_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Cursor = Cursors.WaitCursor
        My.Forms.StatistikaSuma.Show()
        e.Cancel = True
        Me.Hide()

    End Sub

    Private Sub StatistikaSuma327_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub


End Class