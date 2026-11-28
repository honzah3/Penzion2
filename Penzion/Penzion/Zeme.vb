Public Class Zeme

    Private Sub RegZemeBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RegZemeBindingNavigatorSaveItem.Click

        Try
            Me.Validate()
            Me.RegZemeBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As Exception
            MsgBox("Záznam nebyl uložen!!!" & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Systémová zpráva")
        End Try

    End Sub

    Private Sub Zeme_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        Call subCopyToDiskGoogle()
        My.Forms.Ciselniky.Show()

    End Sub

    Private Sub Zeme_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Me.Validate()
        Me.RegZemeBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
        Cursor = Cursors.WaitCursor
    End Sub

    Private Sub Zeme_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        'Call subCopyFromDiskGoogle()
        'TODO: This line of code loads data into the 'DataPenzionDataSet.regZeme' table. You can move, or remove it, as needed.
        Me.RegZemeTableAdapter.FillBy(Me.DataPenzionDataSet.regZeme)

        ' Nastavení přístupových práv
        Select Case admCiselniky
            Case 1
                Me.RegZemeDataGridView.ReadOnly = False
                Me.Text = "Země"
            Case 2
                Me.RegZemeDataGridView.ReadOnly = True
                Me.RegZemeBindingNavigator.Visible = False
                Me.Text = "Země  (jen pro čtení)"
            Case Else
                MsgBox("Přístup odepřen", MsgBoxStyle.Information, "Systémová zpráva")
                Me.Close()
        End Select

    End Sub

    Private Sub FillByToolStripButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FillByToolStripButton.Click
        Try
            Me.RegZemeTableAdapter.FillBy(Me.DataPenzionDataSet.regZeme)
        Catch ex As System.Exception
            System.Windows.Forms.MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click
        Me.Close()

    End Sub


    Private Sub Zeme_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub
End Class