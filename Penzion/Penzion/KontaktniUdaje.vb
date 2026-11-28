Public Class KontaktniUdaje

    Private Sub RegPredvolbyBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RegPredvolbyBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.TblIdentifikaceBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

    End Sub

    Private Sub Identifikace_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        My.Forms.Sluzby.Show()

    End Sub

    Private Sub Identifikace_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Me.Validate()
        Me.TblIdentifikaceBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
        Cursor = Cursors.WaitCursor
    End Sub

    Private Sub Identifikace_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        'Call subCopyFromDiskGoogle()
        'TODO: This line of code loads data into the 'DataPenzionDataSet.tblIdentifikace' table. You can move, or remove it, as needed.
        Me.TblIdentifikaceTableAdapter.Fill(Me.DataPenzionDataSet.tblIdentifikace)

        ' Přístupová práva
        Call IdentifikaceRights()

    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub MaskedTextBoxPSC_Leave(sender As Object, e As EventArgs) Handles MaskedTextBoxPSC.Leave
        Me.MestoTextBox.Text = fncPSC(Me.MaskedTextBoxPSC.Text)
    End Sub

    Private Sub MaskedTextBoxPSC1_Leave(sender As Object, e As EventArgs) Handles MaskedTextBoxPSC1.Leave
        Me.Mesto1TextBox.Text = fncPSC(Me.MaskedTextBoxPSC1.Text)
    End Sub

    Private Sub MaskedTextBoxPSC2_Leave(sender As Object, e As EventArgs) Handles MaskedTextBoxPSC2.Leave
        Me.Mesto2TextBox.Text = fncPSC(Me.MaskedTextBoxPSC2.Text)
    End Sub

    Private Sub MaskedTextBoxPSC3_Leave(sender As Object, e As EventArgs) Handles MaskedTextBoxPSC3.Leave
        Me.Mesto3TextBox.Text = fncPSC(Me.MaskedTextBoxPSC3.Text)
    End Sub


    Private Sub KontaktniUdaje_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub


End Class