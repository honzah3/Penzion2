Public Class CenikSluzeb
    Private Sub RegCenikSluzbyBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles RegCenikSluzbyBindingNavigatorSaveItem.Click

        Try
            Me.Validate()
            Me.RegCenikSluzbyBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As Exception
            MsgBox("Data nebyla uložena." & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CenikSluzeb_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try

            If strPismo > 0 Then
                ZmenLabel(Me, strPismo)
                MakeExcludedControlsExplicit(Me)
                Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
                ApplyFontToForm(Me, appFont)
            End If


            'Call subCopyFromDiskGoogle()

            'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.regCenikSluzby'. Můžete jej přesunout nebo jej odstranit podle potřeby.
            Me.RegCenikSluzbyTableAdapter.Fill(Me.DataPenzionDataSet.regCenikSluzby)

            Me.RegCenikSluzbyBindingSource.Sort = "Poradi ASC"

            ' Proměnná určuje, že se zobrazují ceny s DPH
            strCenySDPH = True

            ' Přístupová práva
            Call CenikyRights()
            If admAdministrace = True Then Me.ButtonPoradi.Visible = True

            Me.RegCenikSluzbyDataGridView.ClearSelection()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CenikSluzeb_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Try
            Me.Validate()
            Me.RegCenikSluzbyBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        Catch ex As Exception
            MsgBox("Data nebyla uložena." & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CenikSluzeb_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        Call subCopyToDiskGoogle()
        My.Forms.Sluzby.Show()

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click

        Me.Close()
    End Sub

    Private Sub ButtonPoradi_Click(sender As Object, e As EventArgs) Handles ButtonPoradi.Click

        Try

            If Me.RegCenikSluzbyDataGridView.Columns("Poradi").Visible = False Then
                Me.RegCenikSluzbyDataGridView.Columns("Poradi").Visible = True
                Me.ButtonPoradi.Text = "Skrýt pořadí"
            Else
                Me.RegCenikSluzbyDataGridView.Columns("Poradi").Visible = False
                Me.ButtonPoradi.Text = "Zobrazit pořadí"
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try


    End Sub


    Private Sub RegCenikSluzbyDataGridView_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles RegCenikSluzbyDataGridView.CellValueChanged
        'Try
        '    Me.Validate()
        '    Me.RegCenikSluzbyBindingSource.EndEdit()
        '    Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        '    'MsgBox("Data byla uložena.", MsgBoxStyle.Information, "Systémová zpráva")

        'Catch ex As Exception
        '    MsgBox("Data nebyla uložena." & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        'End Try
    End Sub

    Private Sub CenikSluzeb_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        ButtonKonec.Select()

    End Sub

    Private Sub RegCenikSluzbyDataGridView_CellValidating(sender As Object, e As DataGridViewCellValidatingEventArgs) Handles RegCenikSluzbyDataGridView.CellValidating

        Try
            Dim dgv = DirectCast(sender, DataGridView)
            If dgv.Columns(e.ColumnIndex).Name <> "Poradi" Then Return

            Dim newText = If(e.FormattedValue IsNot Nothing, e.FormattedValue.ToString().Trim(), String.Empty)
            If String.IsNullOrEmpty(newText) Then Return

            For i As Integer = 0 To dgv.Rows.Count - 1
                If i = e.RowIndex Then Continue For
                Dim row = dgv.Rows(i)
                If row.IsNewRow Then Continue For
                Dim cellVal = If(row.Cells(e.ColumnIndex).Value IsNot Nothing, row.Cells(e.ColumnIndex).Value.ToString().Trim(), String.Empty)
                If String.Equals(cellVal, newText, StringComparison.OrdinalIgnoreCase) Then
                    e.Cancel = True
                    MessageBox.Show("Hodnota Pořadí už existuje.")
                    Exit For
                End If
            Next
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub


End Class