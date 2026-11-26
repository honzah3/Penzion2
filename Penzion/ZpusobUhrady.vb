Public Class ZpusobUhrady

    Private Sub RegZpusobUhradyBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RegZpusobUhradyBindingNavigatorSaveItem.Click
        Dim strCapture As String = "Click"

        Try
            Me.Validate()
            Me.RegZpusobUhradyBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, sender.name & "_" & strCapture)
        End Try

    End Sub

    Private Sub ZpusobUhrady_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        Call subCopyToDiskGoogle()
        My.Forms.Ciselniky.Show()

    End Sub

    Private Sub ZpusobUhrady_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Me.Validate()
        Me.RegZpusobUhradyBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
        Cursor = Cursors.WaitCursor

    End Sub

    Private Sub ZpusobUhrady_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        'Call subCopyFromDiskGoogle()
        'TODO: This line of code loads data into the 'DataPenzionDataSet.regZpusobUhrady' table. You can move, or remove it, as needed.
        Me.RegZpusobUhradyTableAdapter.Fill(Me.DataPenzionDataSet.regZpusobUhrady)

        ' Nastavení přístupových práv
        Select Case admCiselniky
            Case 1
                Me.RegZpusobUhradyDataGridView.ReadOnly = False
                Me.Text = "Způsob úhrady"
            Case 2
                Me.RegZpusobUhradyDataGridView.ReadOnly = True
                Me.RegZpusobUhradyBindingNavigator.Visible = False
                Me.Text = "Způsob úhrady  (jen pro čtení)"
            Case Else
                MsgBox("Přístup odepřen", MsgBoxStyle.Information, "Systémová zpráva")
                Me.Close()
        End Select

    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub


    Private Sub ZpusobUhrady_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub
End Class