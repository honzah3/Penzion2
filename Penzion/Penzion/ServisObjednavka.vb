Public Class ServisObjednavka
    Private Sub TblObjednavkaBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblObjednavkaBindingNavigatorSaveItem.Click
        Try
            Me.Validate()
            Me.TblObjednavkaBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch
            MsgBox("Tabulka nebyla uložena !!!", MsgBoxStyle.Critical, "Systémová zpráva")
        End Try

    End Sub

    Private Sub ServisObjednavka_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

        'Call subCopyFromDiskGoogle()
        'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.tblObjednavka'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.TblObjednavkaTableAdapter.Fill(Me.DataPenzionDataSet.tblObjednavka)

    End Sub

    Private Sub ServisObjednavka_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Me.Validate()
        Me.TblObjednavkaBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
        Cursor = Cursors.WaitCursor
    End Sub

    Private Sub ServisObjednavka_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        My.Forms.Servis.Show()
    End Sub

    Private Sub ServisObjednavka_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then Me.Close()
    End Sub

    Private Sub ServisObjednavka_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default

    End Sub





End Class