Public Class ProtokolZmenPopisZmen
    Private Sub TblProtokolZmenBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblProtokolZmenBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.TblProtokolZmenBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

    End Sub

    Private Sub ProtokolZmenPopisZmen_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        'Call subCopyFromDiskGoogle()
        'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.tblProtokolZmen'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.TblProtokolZmenTableAdapter.Fill(Me.DataPenzionDataSet.tblProtokolZmen)
        Me.TblProtokolZmenBindingSource.Position = Me.TblProtokolZmenBindingSource.Find("ID", strID_ProtokolZmen)

    End Sub

    Private Sub ProtokolZmenPopisZmen_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Dim strCaption As String = "ProtokolZmenPopisZmen_FormClosing"

        Try
            Me.Validate()
            Me.TblProtokolZmenBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            'MsgBox("Data byla uložena.", MsgBoxStyle.Information, "Systémová zpráva")
        Catch ex As Exception
            Dim strMessageError As String = ex.Message
            MessageBox.Show(strMessageError, strCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try


    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click

        Me.Close()
    End Sub

    Private Sub ProtokolZmenPopisZmen_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub


End Class