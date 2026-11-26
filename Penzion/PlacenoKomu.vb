Public Class PlacenoKomu

    Private Sub RegPlacenoKomuBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RegPlacenoKomuBindingNavigatorSaveItem.Click

        Try
            Me.Validate()
            Me.RegPlacenoKomuBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")
        Catch ex As Exception
            MsgBox("Záznam nebyl uložen!!!" & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Systémová zpráva")
        End Try

    End Sub

    Private Sub PlacenoKomu_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        Call subCopyToDiskGoogle()
        My.Forms.Ciselniky.Show()

    End Sub

    Private Sub PlacenoKomu_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Me.Validate()
        Me.RegPlacenoKomuBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
        Cursor = Cursors.WaitCursor
    End Sub

    Private Sub PlacenoKomu_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

        'Call subCopyFromDiskGoogle()
        'TODO: This line of code loads data into the 'DataPenzionDataSet.regPlacenoKomu' table. You can move, or remove it, as needed.
        Me.RegPlacenoKomuTableAdapter.Fill(Me.DataPenzionDataSet.regPlacenoKomu)

        ' Nastavení přístupových práv
        Select Case admCiselniky
            Case 1
                Me.RegPlacenoKomuDataGridView.ReadOnly = False
                Me.Text = "Placeno komu"
            Case 2
                Me.RegPlacenoKomuDataGridView.ReadOnly = True
                Me.RegPlacenoKomuBindingNavigator.Visible = False
                Me.Text = "Placeno komu  (jen pro čtení)"
            Case Else
                MsgBox("Přístup odepřen", MsgBoxStyle.Exclamation, "Systémová zpráva")
                Me.Close()
        End Select

    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click
        Me.Close()
    End Sub

    Private Sub PlacenoKomu_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub


End Class