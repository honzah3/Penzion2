Public Class Pomocny

    Private Sub TblPomocnaBindingNavigatorSaveItem_Click(sender As System.Object, e As System.EventArgs) Handles TblPomocnaBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.TblPomocnaBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

    End Sub

    Private Sub Pomocny_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Cursor = Cursors.WaitCursor
    End Sub

    Private Sub Pomocny_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        ' F2 - Uzavření formuláře
        If e.KeyCode = Keys.F2 Then
            Me.Close()
        End If

    End Sub
    Private Sub FormPomocny_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

        'Call subCopyFromDiskGoogle()
        'TODO: This line of code loads data into the 'DataPenzionDataSet.tblPomocna' table. You can move, or remove it, as needed.
        Me.TblPomocnaTableAdapter.Fill(Me.DataPenzionDataSet.tblPomocna)

    End Sub

    Private Sub Pomocny_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        My.Forms.Servis.Show()
    End Sub

    Private Sub Pomocny_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default

    End Sub


End Class