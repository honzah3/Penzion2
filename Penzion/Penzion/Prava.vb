Public Class Prava

    Private Sub RegPravaBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RegPravaBindingNavigatorSaveItem.Click

        Try
            Me.Validate()
            Me.RegPravaBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As Exception
            MsgBox("Záznam nebyl uložen!!!" & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Systémová zpráva")
        End Try

    End Sub

    Private Sub Prava_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        My.Forms.Ciselniky.Show()

    End Sub

    Private Sub Prava_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Me.Validate()
        Me.RegPravaBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
        Cursor = Cursors.WaitCursor
    End Sub

    Private Sub Prava_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

        'Call subCopyFromDiskGoogle()
        'TODO: This line of code loads data into the 'DataPenzionDataSet.regPrava' table. You can move, or remove it, as needed.
        Me.RegPravaTableAdapter.Fill(Me.DataPenzionDataSet.regPrava)

        ' Nastavení přístupových práv
        Select Case admCiselniky
            Case 1
                Me.RegPravaDataGridView.ReadOnly = False
                Me.Text = "Přístupová práva"
            Case 2
                Me.RegPravaDataGridView.ReadOnly = True
                Me.RegPravaBindingNavigator.Visible = False
                Me.Text = "Přístupová práva  (jen pro čtení)"
            Case Else
                MsgBox("Přístup odepřen", MsgBoxStyle.Exclamation, "Systémová zpráva")
                Me.Close()
        End Select

    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click
        Me.Close()

    End Sub

    Private Sub Prava_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub


End Class