Public Class ServisLogQry
    Private Sub ServisLogQry_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

        'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.qryLogy'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.QryLogyTableAdapter.Fill(Me.DataPenzionDataSet.qryLogy)

        Cursor = Cursors.Default

    End Sub

    Private Sub QryLogyBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles QryLogyBindingNavigatorSaveItem.Click

        Try
            Me.Validate()
            Me.QryLogyBindingSource.EndEdit()
            Me.TableAdapterManager.UpdateAll(Me.DataPenzionDataSet)
            MsgBox("Tabulka byla uložena.", MsgBoxStyle.Information, "Systémová zpráva")
        Catch
            MsgBox("Tabulka nebyla uložena !!!", MsgBoxStyle.Critical, "Systémová zpráva")
        End Try

    End Sub

    Private Sub ServisLogQry_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Me.Validate()
        Me.QryLogyBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
        Cursor = Cursors.WaitCursor

    End Sub

    Private Sub ServisLogQry_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        My.Forms.Servis.Show()

    End Sub

    Private Sub ServisLogQry_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.Escape Then Me.Close()

    End Sub



End Class