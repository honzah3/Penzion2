Public Class TypPokoje

    Private Sub RegTypPokojeBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RegTypPokojeBindingNavigatorSaveItem.Click

        Try
            Me.Validate()
            Me.RegTypPokojeBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")
        Catch ex As Exception
            MsgBox("Záznam nebyl uložen!!!" & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Chyba v položce Pořadí")
        End Try

    End Sub

    Private Sub TypPokoje_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        Call subCopyToDiskGoogle()
        My.Forms.Ciselniky.Show()

    End Sub

    Private Sub TypPokoje_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            Me.Validate()
            Me.RegTypPokojeBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            'MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")
            Cursor = Cursors.WaitCursor

        Catch ex As Exception
            MsgBox("Záznam nebyl uložen!!!" & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Chyba v položce Pořadí")
        End Try


    End Sub

    Private Sub TypPokoje_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        'Call subCopyFromDiskGoogle()
        'TODO: This line of code loads data into the 'DataPenzionDataSet.regTypPokoje' table. You can move, or remove it, as needed.
        Me.RegTypPokojeTableAdapter.Fill(Me.DataPenzionDataSet.regTypPokoje)

        ' Nastavení přístupových práv
        Select Case admCiselniky
            Case 1
                Me.RegTypPokojeDataGridView.ReadOnly = False
                Me.Text = "Typy pokojů"
            Case 2
                Me.RegTypPokojeDataGridView.ReadOnly = True
                Me.RegTypPokojeBindingNavigator.Visible = False
                Me.Text = "Typy pokojů (jen pro čtení)"

            Case Else
                MsgBox("Přístup odepřen", MsgBoxStyle.Information, "Systémová zpráva")
                Me.Close()
        End Select

    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click
        Me.Close()

    End Sub

    Private Sub RegTypPokojeDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles RegTypPokojeDataGridView.CellEndEdit

        Try
            Cursor = Cursors.WaitCursor
            Me.Validate()
            Me.RegTypPokojeBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            'Call subCopyFromDiskGoogle()
            'TODO: This line of code loads data into the 'DataPenzionDataSet.regTypPokoje' table. You can move, or remove it, as needed.
            Me.RegTypPokojeTableAdapter.Fill(Me.DataPenzionDataSet.regTypPokoje)


            'MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")
            'Cursor = Cursors.WaitCursor

        Catch ex As Exception
            MsgBox("Záznam nebyl uložen!!!" & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Chyba v položce Pořadí")
        End Try

    End Sub


    Private Sub TypPokoje_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub
End Class