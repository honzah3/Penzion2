Public Class KontrolaPotvrzeniObjednavky
    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click
        Me.Close()
    End Sub

    Private Sub KontrolaPotvrzeniObjednavky_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

        'Call subCopyFromDiskGoogle()
        'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.qryObjednavkaAktivni'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.QryObjednavkaAktivniTableAdapter.FillBy(Me.DataPenzionDataSet.qryObjednavkaAktivni)

    End Sub

    Private Sub QryObjednavkaAktivniDataGridView_CellMouseDoubleClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles QryObjednavkaAktivniDataGridView.CellMouseDoubleClick


        strID_Objednavka = QryObjednavkaAktivniDataGridView(0, e.RowIndex).Value
        strID_Zakaznik = QryObjednavkaAktivniDataGridView(3, e.RowIndex).Value
        Cursor = Cursors.WaitCursor

        My.Forms.PrehledObjednavek.Close()
        Me.Close()
        My.Forms.Objednavka.Show()
        'My.Forms.Objednavka.TblObjednavkaBindingSource.Find("ID", ID_Obj)

    End Sub


    Private Sub KontrolaPotvrzeniObjednavky_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub
End Class