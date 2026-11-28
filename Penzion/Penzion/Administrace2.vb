Public Class Administrace2
    Private strSluzby As Boolean = True

    Private Sub TblAdminBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblAdminBindingNavigatorSaveItem.Click

        Try

            For i As Integer = 0 To Me.TblAdminDataGridView.Rows.Count - 1
                If IsDBNull(Me.TblAdminDataGridView(1, i).Value) Or IsNothing(Me.TblAdminDataGridView(1, i).Value) Then
                    MsgBox("V položce Příjmení nesmí být prázdná hodnota." & vbCrLf & "Záznam nebude uložen.", MsgBoxStyle.Critical, "Systémová zpráva")
                    Exit Sub
                End If

                If IsDBNull(Me.TblAdminDataGridView(3, i).Value) Or IsNothing(Me.TblAdminDataGridView(3, i).Value) Then
                    MsgBox("V položce Login nesmí být prázdná hodnota." & vbCrLf & "Záznam nebude uložen.", MsgBoxStyle.Critical, "Systémová zpráva")
                    Exit Sub
                End If

                If IsDBNull(Me.TblAdminDataGridView(4, i).Value) Or IsNothing(Me.TblAdminDataGridView(4, i).Value) Then
                    MsgBox("V položce Heslo nesmí být prázdná hodnota." & vbCrLf & "Záznam nebude uložen.", MsgBoxStyle.Critical, "Systémová zpráva")
                    Exit Sub
                End If
            Next i

            Me.Validate()
            Me.TblAdminBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Administrace_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            If strPismo > 0 Then
                ZmenLabel(Me, strPismo)
                MakeExcludedControlsExplicit(Me)
                Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
                ApplyFontToForm(Me, appFont)
            End If


            'Call subCopyFromDiskGoogle()

            'TODO: This line of code loads data into the 'DataPenzionDataSet.regPrava' table. You can move, or remove it, as needed.
            Me.RegPravaTableAdapter.FillByPrava(Me.DataPenzionDataSet.regPrava)
            'TODO: This line of code loads data into the 'DataPenzionDataSet.tblAdmin' table. You can move, or remove it, as needed.
            Me.TblAdminTableAdapter.Fill(Me.DataPenzionDataSet.tblAdmin)

            ' Podbarvení jednotlivých buněk DGV podle jejich hodnoty
            Call SubColorDGV()

            Me.TblAdminDataGridView.CurrentCell = Me.TblAdminDataGridView(1, 0)

            Me.RegPravaDataGridView.ClearSelection()
            Me.TblAdminDataGridView.ClearSelection()

            Me.ButtonKonec.Select()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub SubColorDGV()

        Try
            ' Podbarvení jednotlivých buněk DGV podle jejich hodnoty - prochází řádky
            Dim strPocetRadku As Integer = Me.TblAdminDataGridView.Rows.Count

            For i As Integer = 0 To strPocetRadku - 1

                Call SubColorCell(i)

            Next i

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub SubColorCell(ByVal radek As Integer)

        ' Podbarvení jednotlivých buněk DGV podle jejich hodnoty - prochází sloupce
        Try

            For sloupec As Integer = 6 To 18
                If radek > -1 And Not IsDBNull(Me.TblAdminDataGridView(sloupec, radek).Value) Then

                    Me.TblAdminDataGridView.CurrentCell = Me.TblAdminDataGridView(sloupec, radek)

                    Select Case Me.TblAdminDataGridView(sloupec, radek).Value
                        Case 1
                            Me.TblAdminDataGridView.CurrentCell.Style.BackColor = Color.LightGreen
                        Case 2
                            Me.TblAdminDataGridView.CurrentCell.Style.BackColor = Color.LightPink
                        Case 3
                            Me.TblAdminDataGridView.CurrentCell.Style.BackColor = Color.Coral
                        Case 4
                            Me.TblAdminDataGridView.CurrentCell.Style.BackColor = Color.LightGreen
                        Case 5
                            Me.TblAdminDataGridView.CurrentCell.Style.BackColor = Color.Coral
                    End Select

                End If

            Next sloupec

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub TblAdminDataGridView_CellBeginEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs) Handles TblAdminDataGridView.CellBeginEdit

        Try
            Dim strNovyZaznam As Boolean = False

            strRadekAdministrace = e.RowIndex
            strSloupec = e.ColumnIndex

            If Not IsDBNull(TblAdminDataGridView(e.ColumnIndex, e.RowIndex).Value) Then
                strOld = TblAdminDataGridView(e.ColumnIndex, e.RowIndex).Value
            End If

            If e.ColumnIndex = 5 Then
                If Not IsDBNull(Me.TblAdminDataGridView.CurrentCell.Value) Then
                    strPravoAdmina = Me.TblAdminDataGridView.CurrentCell.Value
                End If
            End If

            ' Vyplnění sloupců u nového záznamu a potom skok na začátek
            If IsDBNull(TblAdminDataGridView(5, e.RowIndex).Value) Then
                TblAdminDataGridView(5, e.RowIndex).Value = False
            End If

            If IsDBNull(TblAdminDataGridView(6, e.RowIndex).Value) Then
                strNovyZaznam = True
            End If

            For i As Integer = 6 To 18
                If IsDBNull(TblAdminDataGridView(i, e.RowIndex).Value) Then TblAdminDataGridView(i, e.RowIndex).Value = 3
            Next i

            If strNovyZaznam = True Then TblAdminDataGridView.CurrentCell = TblAdminDataGridView(1, e.RowIndex)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TblAdminDataGridView_CellParsing(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellParsingEventArgs) Handles TblAdminDataGridView.CellParsing

        Try
            If Me.TblAdminDataGridView.CurrentCell.ColumnIndex = 5 Then
                If MsgBox("Měníte práva administrátora." & vbCrLf & "Opravdu to chcete?", 52, "Systémová zpráva") = MsgBoxResult.No Then
                    If strPravoAdmina Then
                        Me.TblAdminDataGridView.CurrentCell.Value = vbTrue
                    Else
                        Me.TblAdminDataGridView.CurrentCell.Value = vbFalse
                    End If
                    Me.TblAdminBindingSource.EndEdit()
                    Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
                End If
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonPlnyPristup_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonPlnyPristup.Click

        Try

            If MsgBox("Chceš použít rychlé nastavení?", MsgBoxStyle.Question & MsgBoxStyle.YesNo, "Rychlé nastavení") = MsgBoxResult.No Then Exit Sub

            strRadekAdministrace = Me.TblAdminDataGridView.CurrentCell.RowIndex

            If Not Me.TblAdminDataGridView(3, strRadekAdministrace).Value = "admin" Then
                Me.TblAdminDataGridView(5, strRadekAdministrace).Value = vbFalse
                Me.TblAdminDataGridView(6, strRadekAdministrace).Value = vbFalse
                Me.TblAdminDataGridView(7, strRadekAdministrace).Value = 1
                Me.TblAdminDataGridView(8, strRadekAdministrace).Value = 1
                Me.TblAdminDataGridView(9, strRadekAdministrace).Value = 1
                Me.TblAdminDataGridView(10, strRadekAdministrace).Value = 1
                Me.TblAdminDataGridView(11, strRadekAdministrace).Value = 1
                Me.TblAdminDataGridView(12, strRadekAdministrace).Value = 1
                Me.TblAdminDataGridView(13, strRadekAdministrace).Value = 1
                Me.TblAdminDataGridView(14, strRadekAdministrace).Value = 1
                Me.TblAdminDataGridView(15, strRadekAdministrace).Value = 1
                Me.TblAdminDataGridView(16, strRadekAdministrace).Value = 1
                Me.TblAdminDataGridView(17, strRadekAdministrace).Value = 1
                Me.TblAdminDataGridView(18, strRadekAdministrace).Value = 1
                Me.TblAdminDataGridView(19, strRadekAdministrace).Value = 1
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonJenProCteni_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonJenProCteni.Click

        If MsgBox("Chceš použít rychlé nastavení?", MsgBoxStyle.Question & MsgBoxStyle.YesNo, "Rychlé nastavení") = MsgBoxResult.No Then Exit Sub

        Try
            strRadekAdministrace = Me.TblAdminDataGridView.CurrentCell.RowIndex

            If Not Me.TblAdminDataGridView(3, strRadekAdministrace).Value = "admin" Then
                Me.TblAdminDataGridView(5, strRadekAdministrace).Value = vbFalse
                Me.TblAdminDataGridView(6, strRadekAdministrace).Value = vbFalse
                Me.TblAdminDataGridView(7, strRadekAdministrace).Value = 2
                Me.TblAdminDataGridView(8, strRadekAdministrace).Value = 2
                Me.TblAdminDataGridView(9, strRadekAdministrace).Value = 2
                Me.TblAdminDataGridView(10, strRadekAdministrace).Value = 2
                Me.TblAdminDataGridView(11, strRadekAdministrace).Value = 2
                Me.TblAdminDataGridView(12, strRadekAdministrace).Value = 2
                Me.TblAdminDataGridView(13, strRadekAdministrace).Value = 2
                Me.TblAdminDataGridView(14, strRadekAdministrace).Value = 2
                Me.TblAdminDataGridView(15, strRadekAdministrace).Value = 2
                Me.TblAdminDataGridView(16, strRadekAdministrace).Value = 2
                Me.TblAdminDataGridView(17, strRadekAdministrace).Value = 2
                Me.TblAdminDataGridView(18, strRadekAdministrace).Value = 2
                Me.TblAdminDataGridView(19, strRadekAdministrace).Value = 2
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonZadnyPristup_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonZadnyPristup.Click

        If MsgBox("Chceš použít rychlé nastavení?", MsgBoxStyle.Question & MsgBoxStyle.YesNo, "Rychlé nastavení") = MsgBoxResult.No Then Exit Sub

        Try
            strRadekAdministrace = Me.TblAdminDataGridView.CurrentCell.RowIndex

            If Not Me.TblAdminDataGridView(3, strRadekAdministrace).Value = "admin" Then
                Me.TblAdminDataGridView(5, strRadekAdministrace).Value = vbFalse
                Me.TblAdminDataGridView(6, strRadekAdministrace).Value = vbFalse
                Me.TblAdminDataGridView(7, strRadekAdministrace).Value = 3
                Me.TblAdminDataGridView(8, strRadekAdministrace).Value = 3
                Me.TblAdminDataGridView(9, strRadekAdministrace).Value = 3
                Me.TblAdminDataGridView(10, strRadekAdministrace).Value = 3
                Me.TblAdminDataGridView(11, strRadekAdministrace).Value = 3
                Me.TblAdminDataGridView(12, strRadekAdministrace).Value = 3
                Me.TblAdminDataGridView(13, strRadekAdministrace).Value = 3
                Me.TblAdminDataGridView(14, strRadekAdministrace).Value = 3
                Me.TblAdminDataGridView(15, strRadekAdministrace).Value = 3
                Me.TblAdminDataGridView(16, strRadekAdministrace).Value = 3
                Me.TblAdminDataGridView(17, strRadekAdministrace).Value = 3
                Me.TblAdminDataGridView(18, strRadekAdministrace).Value = 3
                Me.TblAdminDataGridView(19, strRadekAdministrace).Value = 3
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonAdministrace1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonAdministrace1.Click

        Try

            For i As Integer = 0 To Me.TblAdminDataGridView.Rows.Count - 1
                If IsDBNull(Me.TblAdminDataGridView(1, i).Value) Or IsNothing(Me.TblAdminDataGridView(1, i).Value) Then
                    MsgBox("V položce Příjmení nesmí být prázdná hodnota." & vbCrLf & "Záznam nebude uložen.", MsgBoxStyle.Critical, "Systémová zpráva")
                    Exit Sub
                End If

                If IsDBNull(Me.TblAdminDataGridView(3, i).Value) Or IsNothing(Me.TblAdminDataGridView(3, i).Value) Then
                    MsgBox("V položce Login nesmí být prázdná hodnota." & vbCrLf & "Záznam nebude uložen.", MsgBoxStyle.Critical, "Systémová zpráva")
                    Exit Sub
                End If

                If IsDBNull(Me.TblAdminDataGridView(4, i).Value) Or IsNothing(Me.TblAdminDataGridView(4, i).Value) Then
                    MsgBox("V položce Heslo nesmí být prázdná hodnota." & vbCrLf & "Záznam nebude uložen.", MsgBoxStyle.Critical, "Systémová zpráva")
                    Exit Sub
                End If
            Next i

            Me.Validate()
            Me.TblAdminBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            strSluzby = False

            Cursor = Cursors.WaitCursor
            My.Forms.Administrace1.Show()
            Me.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Administrace_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Try

            For i As Integer = 0 To Me.TblAdminDataGridView.Rows.Count - 1
                If IsDBNull(Me.TblAdminDataGridView(1, i).Value) Or IsNothing(Me.TblAdminDataGridView(1, i).Value) Then
                    MsgBox("V položce Příjmení nesmí být prázdná hodnota." & vbCrLf & "Záznam nebude uložen.", MsgBoxStyle.Critical, "Systémová zpráva")
                    Exit Sub
                End If

                If IsDBNull(Me.TblAdminDataGridView(3, i).Value) Or IsNothing(Me.TblAdminDataGridView(3, i).Value) Then
                    MsgBox("V položce Login nesmí být prázdná hodnota." & vbCrLf & "Záznam nebude uložen.", MsgBoxStyle.Critical, "Systémová zpráva")
                    Exit Sub
                End If

                If IsDBNull(Me.TblAdminDataGridView(4, i).Value) Or IsNothing(Me.TblAdminDataGridView(4, i).Value) Then
                    MsgBox("V položce Heslo nesmí být prázdná hodnota." & vbCrLf & "Záznam nebude uložen.", MsgBoxStyle.Critical, "Systémová zpráva")
                    Exit Sub
                End If
            Next i

            Me.Validate()
            Me.TblAdminBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            Cursor = Cursors.WaitCursor

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TblAdminDataGridView_CellMouseDown(sender As Object, e As DataGridViewCellMouseEventArgs) Handles TblAdminDataGridView.CellMouseDown

        ' Po najetí myší na buňku se získá fokus
        Try
            If e.RowIndex > -1 Then
                If e.ColumnIndex >= 6 Then
                    Me.TblAdminDataGridView.CurrentCell = Me.TblAdminDataGridView(e.ColumnIndex, e.RowIndex)
                End If
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TblAdminDataGridView_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles TblAdminDataGridView.CellValueChanged

        Try
            If e.RowIndex > -1 Then Call SubColorCell(e.RowIndex)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TblAdminDataGridView_CellMouseMove(sender As Object, e As DataGridViewCellMouseEventArgs) Handles TblAdminDataGridView.CellMouseMove

        Try
            If e.RowIndex > -1 And e.ColumnIndex > 6 Then
                Me.TblAdminDataGridView.CurrentCell = Me.TblAdminDataGridView(1, e.RowIndex)
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TblAdminDataGridView_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles TblAdminDataGridView.DataError
        Try

        Catch

        End Try
    End Sub

    Private Sub Administrace_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        Try

            Call subCopyToDiskGoogle()
            If strSluzby = True Then My.Forms.Sluzby.Show()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TblAdminDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles TblAdminDataGridView.CellEndEdit

        Try
            ' Nultý řádek nelze změnit
            If e.RowIndex = 0 Then
                TblAdminDataGridView(strSloupec, 0).Value = strOld
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub


    Private Sub Administrace2_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        ButtonKonec.Select()

    End Sub
End Class