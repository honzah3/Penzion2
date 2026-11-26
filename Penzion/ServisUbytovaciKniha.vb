Public Class ServisUbytovaciKniha
    Private Sub TblUbytovaciKnihaBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblUbytovaciKnihaBindingNavigatorSaveItem.Click
        Try
            Me.Validate()
            Me.TblUbytovaciKnihaBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch
            MsgBox("Tabulka nebyla uložena !!!", MsgBoxStyle.Critical, "Systémová zpráva")
        End Try

    End Sub

    Private Sub ServisUbytovaciKniha_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        'Call subCopyFromDiskGoogle()
        'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.regZeme'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.RegZemeTableAdapter.Fill(Me.DataPenzionDataSet.regZeme)
        'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.tblUbytovaciKniha'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.TblUbytovaciKnihaTableAdapter.Fill(Me.DataPenzionDataSet.tblUbytovaciKniha)

    End Sub

    Private Sub ServisUbytovaciKniha_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then Me.Close()
    End Sub

    Private Sub ServisUbytovaciKniha_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Me.Validate()
        Me.TblUbytovaciKnihaBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
        Cursor = Cursors.WaitCursor
    End Sub

    Private Sub ServisUbytovaciKniha_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        My.Forms.Servis.Show()
    End Sub

    Private Sub TblUbytovaciKnihaDataGridView_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles TblUbytovaciKnihaDataGridView.DataError
        Try

        Catch

        End Try

    End Sub

    Private Sub ServisUbytovaciKniha_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        Cursor = Cursors.Default
    End Sub
End Class