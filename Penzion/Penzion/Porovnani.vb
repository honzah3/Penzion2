Public Class Porovnani
    Private Sub TblPorovnaniBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblPorovnaniBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.TblPorovnaniBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

    End Sub

    Private Sub Porovnani_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'Call subCopyFromDiskGoogle()
        'TODO: Tento řádek načte data do tabulky 'DatapenzionDataSet.regZeme'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.RegZemeTableAdapter.Fill(Me.DatapenzionDataSet.regZeme)
        'TODO: Tento řádek načte data do tabulky 'DatapenzionDataSet.tblPorovnani'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.TblPorovnaniTableAdapter.Fill(Me.DatapenzionDataSet.tblPorovnani)

        If strRok = Year(Now) Then
            Me.Text = Me.Text & "(v roce " & strRok & ")"
        Else
            If strRok <> 1111 Then
                Me.Text = Me.Text & "(od roku " & strRok & " do současnosti)"
            Else
                Me.Text = Me.Text & "(všechny roky do současnosti)"
            End If

        End If

        If Me.TblPorovnaniDataGridView.Rows.Count = 0 Then
            Me.Label1.Visible = False
            Me.ButtonDoplneni.Enabled = False
            Call subLog("UBYTOVACÍ KNIHA - porovnání UK a Zak, všechna data jsou aktuální. Zkontrolováno " & strZkontrolovanoUK & " záznamů.", "", "")
            Call subCopyToDiskGoogle()
            MsgBox("Všechna data jsou aktuální." & vbCrLf & "Zkontrolováno " & strZkontrolovanoUK & " záznamů v UK.", MsgBoxStyle.Information, "Systémová zpráva")
        Else
            Me.Label1.Visible = True
            Me.ButtonDoplneni.Enabled = True
        End If

    End Sub

    Private Sub Porovnani_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        'My.Forms.KontrolaDat.Show()

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click
        Me.Close()

    End Sub

    Private Sub TblPorovnaniDataGridView_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles TblPorovnaniDataGridView.DataError
        Try

        Catch ex As Exception

        End Try
    End Sub

    Private Sub ButtonDoplneni_Click(sender As Object, e As EventArgs) Handles ButtonDoplneni.Click

        Call subDoplneniUKdoZak()

    End Sub

    Private Sub Porovnani_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub


End Class