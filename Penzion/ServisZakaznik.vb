Public Class ServisZakaznik
    Private Sub TblZakaznikBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblZakaznikBindingNavigatorSaveItem.Click
        Try
            Me.Validate()
            Me.TblZakaznikBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch
            MsgBox("Chyba uložení tabulky." & vbCrLf & "Záznam nelze smazat, protože existuje" & vbCrLf & "odpovídající záznam v tblObjednavky", MsgBoxStyle.Critical, "Systémová zpráva")
        End Try

    End Sub

    Private Sub ServisZakaznik_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        'Call subCopyFromDiskGoogle()
        'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.regZeme'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.RegZemeTableAdapter.Fill(Me.DataPenzionDataSet.regZeme)
        'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.tblZakaznik'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.TblZakaznikTableAdapter.Fill(Me.DataPenzionDataSet.tblZakaznik)

    End Sub

    Private Sub ServisZakaznik_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Try
            Me.Validate()
            Me.TblZakaznikBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
            Cursor = Cursors.WaitCursor
        Catch
            MsgBox("Chyba uložení tabulky." & vbCrLf & "Záznam nelze smazat, protože existuje" & vbCrLf & "odpovídající záznam v tblObjednavky", MsgBoxStyle.Critical, "Systémová zpráva")
        End Try

    End Sub

    Private Sub TblZakaznikDataGridView_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles TblZakaznikDataGridView.DataError
        Try


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Systémová zpráva")
        End Try
    End Sub

    Private Sub ServisZakaznik_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        My.Forms.Servis.Show()
    End Sub

    Private Sub ServisZakaznik_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then Me.Close()
    End Sub

    Private Sub ServisZakaznik_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        Cursor = Cursors.Default
    End Sub

    Private Sub TblZakaznikDataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles TblZakaznikDataGridView.CellContentClick

    End Sub
End Class