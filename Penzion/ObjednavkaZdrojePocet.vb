Public Class ObjednavkaZdrojePocet
    Private Sub TblObjednavkyZdrojePocetBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblObjednavkyZdrojePocetBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.TblObjednavkyZdrojePocetBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

    End Sub

    Private Sub ObjednavkaZdrojePocet_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

        'Call subCopyFromDiskGoogle()
        'TODO: Tento řádek načte data do tabulky 'DatapenzionDataSet.tblObjednavkyZdrojePocet'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.TblObjednavkyZdrojePocetTableAdapter.Fill(Me.DatapenzionDataSet.tblObjednavkyZdrojePocet)

        Me.Text = "Zdroje objednávek ubytování v období " & DOd & " - " & DDo

        Me.TblObjednavkyZdrojePocetDataGridView.ClearSelection()

    End Sub

    Private Sub ObjednavkaZdrojePocet_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        My.Forms.DatumStatistikaZdroju.Show()

    End Sub

    Private Sub ObjednavkaZdrojePocet_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.Escape Then Me.Close()

    End Sub

    Private Sub ObjednavkaZdrojePocet_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default

    End Sub


End Class