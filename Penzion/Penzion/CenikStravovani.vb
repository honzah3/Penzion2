Public Class CenikStravovani

    Private Sub RegCenikStravovaniBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RegCenikStravovaniBindingNavigatorSaveItem.Click

        Try
            If strCenySDPH = True Then
                Me.Validate()
                Me.RegCenikStravovaniBindingSource.EndEdit()
                Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

                If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

            Else
                MsgBox("Data nebyla uložena." & vbCrLf & "Přepněte do režimu Ceny s DPH", MsgBoxStyle.Exclamation, "Systémová zpráva")
            End If

        Catch ex As Exception
            MsgBox("Data nebyla uložena." & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " &  System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CenikStravovani_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        Call subCopyToDiskGoogle()
        My.Forms.Sluzby.Show()

    End Sub

    Private Sub CenikStravovani_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Try
            If strCenySDPH = True Then
                Me.Validate()
                Me.RegCenikStravovaniBindingSource.EndEdit()
                Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
            Else
                MsgBox("Data nebyla uložena, protože jsou zobrazeny ceny bez DPH." & vbCrLf & "Pro uložení dat přepněte zobrazení cen na ceny s DPH.", MsgBoxStyle.Exclamation, "Systémová zpráva")
                e.Cancel = True
            End If

            Cursor = Cursors.WaitCursor

        Catch ex As Exception
            MsgBox("Data nebyla uložena." & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " &  System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CenikStravovani_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            If strPismo > 0 Then
                ZmenLabel(Me, strPismo)
                MakeExcludedControlsExplicit(Me)
                Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
                ApplyFontToForm(Me, appFont)
            End If


            'Call subCopyFromDiskGoogle()
            'TODO: This line of code loads data into the 'DataPenzionDataSet.regCenikStravovani' table. You can move, or remove it, as needed.
            Me.RegCenikStravovaniTableAdapter.Fill(Me.DataPenzionDataSet.regCenikStravovani)

            Me.RegCenikStravovaniBindingNavigator.Visible = True

            Me.RegCenikStravovaniBindingSource.Sort = "Poradi ASC"

            ' Proměnná určuje, že se zobrazují ceny s DPH
            strCenySDPH = True

            ' Přístupová práva
            Call CenikyRights()
            If admAdministrace = True Then Me.ButtonPoradi.Visible = True

            Me.RegCenikStravovaniDataGridView.ClearSelection()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " &  System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Buttonkonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click
        Try
            Me.Close()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Private Sub ButtonCenyBezDPH_Click(sender As Object, e As EventArgs) Handles ButtonCenyBezDPH.Click

        Try

            ' Přepínání cen s DPH a bez DPH
            If strCenySDPH = True Then
                strCenySDPH = False
            Else
                strCenySDPH = True
            End If

            Call SubCenyBezDPH()

            Call CenikyRights()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " &  System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub SubCenyBezDPH()

        Try

            If Me.ButtonCenyBezDPH.Text = "Zobrazit ceny bez DPH" Then


                Dim strKoeficient As Double
                Dim strPocetRadku As Integer = Me.RegCenikStravovaniDataGridView.Rows.Count
                If strPocetRadku = 0 Then Exit Sub

                For i As Integer = 0 To strPocetRadku - 1
                    strKoeficient = Me.RegCenikStravovaniDataGridView(2, i).Value / (100 + Me.RegCenikStravovaniDataGridView(2, i).Value)
                    Me.RegCenikStravovaniDataGridView(1, i).Value = Me.RegCenikStravovaniDataGridView(1, i).Value - Me.RegCenikStravovaniDataGridView(1, i).Value * strKoeficient
                Next i

                Me.ButtonCenyBezDPH.Text = "Zobrazit ceny s DPH"
                'Me.LabelDPH.Text = "Ceny jsou uvedeny bez DPH"

                Me.RegCenikStravovaniDataGridView.ReadOnly = True
                My.Forms.CenikStravovani.RegCenikStravovaniBindingNavigator.Visible = False

            Else

                'Call subCopyFromDiskGoogle()
                'TODO: This line of code loads data into the 'DataPenzionDataSet.regCenikStravovani' table. You can move, or remove it, as needed.
                Me.RegCenikStravovaniTableAdapter.Fill(Me.DataPenzionDataSet.regCenikStravovani)

                Me.ButtonCenyBezDPH.Text = "Zobrazit ceny bez DPH"
                'Me.LabelDPH.Text = "Ceny jsou uvedeny včetně DPH " & strDPH & " %"
                Me.RegCenikStravovaniDataGridView.ReadOnly = False

                If admCeniky = 1 Then
                    My.Forms.CenikStravovani.RegCenikStravovaniBindingNavigator.Visible = True
                End If
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " &  System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub RegCenikStravovaniDataGridView_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles RegCenikStravovaniDataGridView.DataError
        Try

        Catch ex As Exception

        End Try

    End Sub

    Private Sub ButtonPoradi_Click(sender As Object, e As EventArgs) Handles ButtonPoradi.Click

        Try
            If Me.RegCenikStravovaniDataGridView.Columns("Poradi").Visible = False Then
                Me.RegCenikStravovaniDataGridView.Columns("Poradi").Visible = True
                Me.ButtonPoradi.Text = "Skrýt pořadí"
            Else
                Me.RegCenikStravovaniDataGridView.Columns("Poradi").Visible = False
                Me.ButtonPoradi.Text = "Zobrazit pořadí"
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " &  System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub


    Private Sub RegCenikStravovaniDataGridView_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles RegCenikStravovaniDataGridView.CellValueChanged
        Try
            'If strCenySDPH = True Then
            '    Me.Validate()
            '    Me.RegCenikStravovaniBindingSource.EndEdit()
            '    Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
            '    'MsgBox("Data byla uložena.", MsgBoxStyle.Information, "Systémová zpráva")
            'Else
            '    'MsgBox("Data nebyla uložena." & vbCrLf & "Přepněte do režimu Ceny s DPH", MsgBoxStyle.Exclamation, "Systémová zpráva")
            'End If

            'If e.ColumnIndex.Name = "Pořadí" Then
            '    Dim strPoradi As Integer = Me.RegCenikStravovaniDataGridView("Poradi").Value
            'End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Private Sub RegCenikStravovaniDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles RegCenikStravovaniDataGridView.CellEndEdit
        Try
            If strCenySDPH = True Then
                Dim strDPH As Integer = Me.RegCenikStravovaniDataGridView(2, e.RowIndex).Value

                For i As Integer = 0 To Me.RegCenikStravovaniDataGridView.RowCount - 1
                    Me.RegCenikStravovaniDataGridView(2, i).Value = strDPH
                Next i
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CenikStravovani_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        ButtonKonec.Select()

    End Sub

    Private Sub RegCenikStravovaniDataGridView_CellValidating(sender As Object, e As DataGridViewCellValidatingEventArgs) Handles RegCenikStravovaniDataGridView.CellValidating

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