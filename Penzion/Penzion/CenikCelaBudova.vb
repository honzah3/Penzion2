Public Class CenikCelaBudova
    Private Sub RegCenikUbytovaniCelaBudovaBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles RegCenikUbytovaniCelaBudovaBindingNavigatorSaveItem.Click

        Try

            Me.Validate()
            Me.RegCenikUbytovaniCelaBudovaBindingSource.EndEdit()

            Call subSaveData(Me.DatapenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As Exception
            MsgBox("Data nebyla uložena." & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CenikCelaBudova_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try

            If strPismo > 0 Then
                ZmenLabel(Me, strPismo)
                MakeExcludedControlsExplicit(Me)
                Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
                ApplyFontToForm(Me, appFont)
            End If


            'Call subCopyFromDiskGoogle()
            'TODO: Tento řádek načte data do tabulky 'DatapenzionDataSet.regCenikUbytovaniCelaBudova'. Můžete jej přesunout nebo jej odstranit podle potřeby.
            Me.RegCenikUbytovaniCelaBudovaTableAdapter.Fill(Me.DatapenzionDataSet.regCenikUbytovaniCelaBudova)

            Me.RegCenikUbytovaniCelaBudovaBindingSource.Sort = "Poradi ASC"

            ' Přístupová práva
            Call CenikyRights()

            Me.RegCenikUbytovaniCelaBudovaDataGridView.ClearSelection()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click

        Me.Close()
    End Sub

    Private Sub CenikCelaBudova_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Try

            If Me.ButtonCenyBezDPH.Text = "Zobrazit ceny bez DPH" Then
                Me.Validate()
                Me.RegCenikUbytovaniCelaBudovaBindingSource.EndEdit()
                Call subSaveData(Me.DatapenzionDataSet, Me.TableAdapterManager)
            Else
                MsgBox("Data nebyla uložena, protože jsou zobrazeny ceny bez DPH." & vbCrLf & "Pro uložení dat přepněte zobrazení cen na ceny s DPH.", MsgBoxStyle.Exclamation, "Systémová zpráva")
                e.Cancel = True
            End If

            Me.ButtonPoradi.Visible = True

        Catch ex As Exception
            MsgBox("Data nebyla uložena." & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CenikCelaBudova_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        Try

            Call subCopyToDiskGoogle()
            If strOtevreniCeniku = "Vse" Then
                My.Forms.Sluzby.Show()
            Else
                'strOtevreniFormPlatby = False
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub RegCenikUbytovaniCelaBudovaDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles RegCenikUbytovaniCelaBudovaDataGridView.CellEndEdit
        If strCenySDPH = True Then
            Dim strDPH As Integer = Me.RegCenikUbytovaniCelaBudovaDataGridView(2, e.RowIndex).Value

            For i As Integer = 0 To Me.RegCenikUbytovaniCelaBudovaDataGridView.RowCount - 1
                Me.RegCenikUbytovaniCelaBudovaDataGridView(2, i).Value = strDPH
            Next i
        End If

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
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub SubCenyBezDPH()

        Try

            If Me.ButtonCenyBezDPH.Text = "Zobrazit ceny bez DPH" Then

                Dim strKoeficient As Double
                Dim strPocetRadku As Integer = Me.RegCenikUbytovaniCelaBudovaDataGridView.Rows.Count
                If strPocetRadku = 0 Then Exit Sub

                For i As Integer = 0 To strPocetRadku - 1
                    strKoeficient = Me.RegCenikUbytovaniCelaBudovaDataGridView(2, i).Value / (100 + Me.RegCenikUbytovaniCelaBudovaDataGridView(2, i).Value)
                    Me.RegCenikUbytovaniCelaBudovaDataGridView(1, i).Value = Me.RegCenikUbytovaniCelaBudovaDataGridView(1, i).Value - Me.RegCenikUbytovaniCelaBudovaDataGridView(1, i).Value * strKoeficient
                Next i

                Me.ButtonCenyBezDPH.Text = "Zobrazit ceny s DPH"
                'Me.LabelDPH.Text = "Ceny jsou uvedeny bez DPH"

                Me.RegCenikUbytovaniCelaBudovaDataGridView.ReadOnly = True
                My.Forms.CenikStravovani.RegCenikStravovaniBindingNavigator.Visible = False

            Else

                'Call subCopyFromDiskGoogle()
                'TODO: This line of code loads data into the 'DataPenzionDataSet.regCenikStravovani' table. You can move, or remove it, as needed.
                Me.RegCenikUbytovaniCelaBudovaTableAdapter.Fill(Me.DatapenzionDataSet.regCenikUbytovaniCelaBudova)

                Me.ButtonCenyBezDPH.Text = "Zobrazit ceny bez DPH"
                'Me.LabelDPH.Text = "Ceny jsou uvedeny včetně DPH " & strDPH & " %"
                Me.RegCenikUbytovaniCelaBudovaDataGridView.ReadOnly = False

                If admCeniky = 1 Then
                    My.Forms.CenikCelaBudova.RegCenikUbytovaniCelaBudovaBindingNavigator.Visible = True
                End If

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonPoradi_Click_1(sender As Object, e As EventArgs) Handles ButtonPoradi.Click

        Try

            If Me.RegCenikUbytovaniCelaBudovaDataGridView.Columns("Poradi").Visible = False Then
                Me.RegCenikUbytovaniCelaBudovaDataGridView.Columns("Poradi").Visible = True
                Me.ButtonPoradi.Text = "Skrýt pořadí"
            Else
                Me.RegCenikUbytovaniCelaBudovaDataGridView.Columns("Poradi").Visible = False
                Me.ButtonPoradi.Text = "Zobrazit pořadí"
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub RegCenikUbytovaniCelaBudovaDataGridView_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles RegCenikUbytovaniCelaBudovaDataGridView.CellValueChanged

        'Try
        '    If strCenySDPH = True Then
        '        Me.Validate()
        '        Me.RegCenikUbytovaniCelaBudovaBindingSource.EndEdit()
        '        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        '    End If

        'Catch ex As Exception
        '    MsgBox("Data nebyla uložena." & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        'End Try

    End Sub

    Private Sub CenikCelaBudova_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        ButtonKonec.Select()

    End Sub

    Private Sub RegCenikUbytovaniCelaBudovaDataGridView_CellValidating(sender As Object, e As DataGridViewCellValidatingEventArgs) Handles RegCenikUbytovaniCelaBudovaDataGridView.CellValidating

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