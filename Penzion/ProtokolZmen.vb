Imports System.Data.OleDb

Public Class ProtokolZmen
    Private Sub TblProtokolZmenBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblProtokolZmenBindingNavigatorSaveItem.Click

        Try

            Me.Validate()
            Me.TblProtokolZmenBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As OleDbException
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ProtokolZmen_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try

            If strPismo > 0 Then
                ZmenLabel(Me, strPismo)
                MakeExcludedControlsExplicit(Me)
                Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
                ApplyFontToForm(Me, appFont)
            End If


            'Call subCopyFromDiskGoogle()
            'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.tblProtokolZmen'. Můžete jej přesunout nebo jej odstranit podle potřeby.
            Me.TblProtokolZmenTableAdapter.Fill(Me.DataPenzionDataSet.tblProtokolZmen)

        Catch ex As OleDbException
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ProtokolZmen_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        Try

            My.Forms.ZalohaKoduProjektu.Show()

        Catch ex As OleDbException
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ProtokolZmen_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Try
            Me.Validate()
            Me.TblProtokolZmenBindingSource.EndEdit()

            'Me.TableAdapterManager.UpdateAll(Me.DataPenzionDataSet)
           

            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        Catch ex As OleDbException
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TblProtokolZmenDataGridView_CellMouseDoubleClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles TblProtokolZmenDataGridView.CellMouseDoubleClick

        Try
            Me.Validate()
            Me.TblProtokolZmenBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            strRadekProtokolZmen = e.RowIndex
            strID_ProtokolZmen = Me.TblProtokolZmenDataGridView(0, e.RowIndex).Value
            My.Forms.ProtokolZmenPopisZmen.ShowDialog()

            'MsgBox("Data byla uložena.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As OleDbException
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try


    End Sub

    Private Sub TblProtokolZmenDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles TblProtokolZmenDataGridView.CellEnter

        Try
            'Dim StrPatySloupec As Boolean = False

            If IsDBNull(Me.TblProtokolZmenDataGridView(1, e.RowIndex).Value) Then
                Me.TblProtokolZmenDataGridView(1, e.RowIndex).Value = DateAndTime.Now.Date
                Me.TblProtokolZmenDataGridView(2, e.RowIndex).Value = DateAndTime.Now.Hour & ":" & DateAndTime.Now.Minute
                Me.TblProtokolZmenDataGridView(3, e.RowIndex).Value = Application.ProductVersion
                Me.TblProtokolZmenDataGridView(4, e.RowIndex).Value = My.Application.Info.Version.ToString()

                'Me.Validate()
                'Me.TblProtokolZmenBindingSource.EndEdit()
                'Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

                'StrPatySloupec = True
            End If

            'If StrPatySloupec = True Then Me.TblProtokolZmenDataGridView.CurrentCell = Me.TblProtokolZmenDataGridView(5, e.RowIndex)

        Catch ex As OleDbException
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ProtokolZmen_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Try

            Cursor = Cursors.Default

            'Call subCopyFromDiskGoogle()
            'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.tblProtokolZmen'. Můžete jej přesunout nebo jej odstranit podle potřeby.
            Me.TblProtokolZmenTableAdapter.Fill(Me.DataPenzionDataSet.tblProtokolZmen)

        Catch ex As OleDbException
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ProtokolZmen_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        Try

            strSloupec = Me.TblProtokolZmenDataGridView.CurrentCell.ColumnIndex
            Dim strCaption As String = "ProtokolZmen_KeyDown"

            If e.KeyCode = Keys.Enter And strSloupec = 5 Then
                Me.Validate()
                Me.TblProtokolZmenBindingSource.EndEdit()
                Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

                strRadekProtokolZmen = Me.TblProtokolZmenDataGridView.CurrentCell.RowIndex
                strID_ProtokolZmen = Me.TblProtokolZmenDataGridView(0, strRadekProtokolZmen).Value
                My.Forms.ProtokolZmenPopisZmen.ShowDialog()
            End If

            If e.KeyCode = Keys.Insert Then TblProtokolZmenBindingSource.AddNew()

            'MsgBox("Data byla uložena.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As OleDbException
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub BindingNavigatorDeleteItem_MouseDown(sender As Object, e As MouseEventArgs) Handles BindingNavigatorDeleteItem.MouseDown

        Try

            Dim result As MsgBoxResult = MsgBox("Opravdu chceš záznam smazat...?", 292, "Systémová zpráva")

            If result = MsgBoxResult.No Then
                BindingNavigatorDeleteItem.Checked = False
            Else
                Me.TblProtokolZmenBindingSource.RemoveAt(Me.TblProtokolZmenBindingSource.Position)
                Me.TblProtokolZmenTableAdapter.Update(Me.DataPenzionDataSet.tblProtokolZmen)
            End If

        Catch ex As OleDbException
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs)

        Try

            Me.Close()

        Catch ex As OleDbException
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

End Class