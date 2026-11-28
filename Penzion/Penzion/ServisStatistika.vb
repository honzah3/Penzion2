Public Class ServisStatistika
    Private Sub TblStatistikaBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblStatistikaBindingNavigatorSaveItem.Click
        Try
            Me.Validate()
            Me.TblStatistikaBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch
            MsgBox("Tabulka nebyla uložena !!!", MsgBoxStyle.Critical, "Systémová zpráva")
        End Try

    End Sub

    Private Sub ServisStatistika_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

        'Call subCopyFromDiskGoogle()
        'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.tblStatistika'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.TblStatistikaTableAdapter.Fill(Me.DataPenzionDataSet.tblStatistika)

    End Sub

    Private Sub ServisStatistika_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Me.Validate()
        Me.TblStatistikaBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
        Cursor = Cursors.WaitCursor
    End Sub

    Private Sub ServisStatistika_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        My.Forms.Servis.Show()
    End Sub

    Private Sub ServisStatistika_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then Me.Close()
    End Sub

    Private Sub ServisStatistika_InputLanguageChanged(sender As Object, e As InputLanguageChangedEventArgs) Handles Me.InputLanguageChanged
        Cursor = Cursors.Default
    End Sub

    Private Sub ServisStatistika_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default

    End Sub
End Class