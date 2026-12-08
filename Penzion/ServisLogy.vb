Public Class ServisLogy
    Private Sub TblLogyBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblLogyBindingNavigatorSaveItem.Click

        Try
            Me.Validate()
            Me.TblLogyBindingSource.EndEdit()
            Me.TableAdapterManager.UpdateAll(Me.DataPenzionDataSet)
            MsgBox("Tabulka byla uložena.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch
            MsgBox("Tabulka nebyla uložena !!!", MsgBoxStyle.Critical, "Systémová zpráva")
        End Try

    End Sub

    Private Sub ServisLogy_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

        'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.tblLogy'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.TblLogyTableAdapter.Fill(Me.DataPenzionDataSet.tblLogy)

        Cursor = Cursors.Default

    End Sub

    Private Sub ServisLogy_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        My.Forms.Servis.Show()

    End Sub

    Private Sub ServisLogy_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Try
            Me.Validate()
            Me.TblLogyBindingSource.EndEdit()
            Me.TableAdapterManager.UpdateAll(Me.DataPenzionDataSet)
            'MsgBox("Tabulka byla uložena.", MsgBoxStyle.Information, "Systémová zpráva")
            Cursor = Cursors.WaitCursor

        Catch
            MsgBox("Tabulka nebyla uložena !!!", MsgBoxStyle.Critical, "Systémová zpráva")
        End Try

    End Sub

    Private Sub ServisLogy_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.Escape Then Me.Close()

    End Sub



End Class