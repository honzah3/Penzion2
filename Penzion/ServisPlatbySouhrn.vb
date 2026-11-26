Public Class ServisPlatbySouhrn
    Private Sub TblPlatbyZaUbytovaniSouhrnBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblPlatbyZaUbytovaniSouhrnBindingNavigatorSaveItem.Click
        Try
            Me.Validate()
            Me.TblPlatbyZaUbytovaniSouhrnBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch
            MsgBox("Tabulka nebyla uložena !!!", MsgBoxStyle.Critical, "Systémová zpráva")
        End Try

    End Sub

    Private Sub ServisPlatbySouhrn_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

        'Call subCopyFromDiskGoogle()
        'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.tblPlatbyZaUbytovaniSouhrn'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.TblPlatbyZaUbytovaniSouhrnTableAdapter.Fill(Me.DataPenzionDataSet.tblPlatbyZaUbytovaniSouhrn)

    End Sub

    Private Sub ServisPlatbySouhrn_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Me.Validate()
        Me.TblPlatbyZaUbytovaniSouhrnBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
        Cursor = Cursors.WaitCursor
    End Sub

    Private Sub ServisPlatbySouhrn_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        My.Forms.Servis.Show()
    End Sub

    Private Sub ServisPlatbySouhrn_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then Me.Close()
    End Sub

    Private Sub ServisPlatbySouhrn_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        Cursor = Cursors.Default
    End Sub
End Class