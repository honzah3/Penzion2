Public Class LogZaznam

    Private Sub TblLogBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblLogBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.TblLogBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

    End Sub

    Private Sub LogZaznam_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

        'Call subCopyFromDiskGoogle()
        'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.tblLogy'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.TblLogyTableAdapter.Fill(Me.DataPenzionDataSet.tblLogy)
        'TODO: This line of code loads data into the 'DataPenzionDataSet.tblLog' table. You can move, or remove it, as needed.
        Me.TblLogyTableAdapter.Fill(Me.DataPenzionDataSet.tblLogy)
        Me.TblLogBindingSource.Position = Me.TblLogBindingSource.Find("ID", strID_Log)

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub LogZaznam_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

End Class