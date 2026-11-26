Imports System.ComponentModel

Public Class DatumStatistikaZdroju
    Private Sub DatumStatistikaZdroju_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        My.Forms.Sluzby.Show()

    End Sub

    Private Sub DatumStatistikaZdroju_Load(sender As Object, e As EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        Cursor = Cursors.Default

        If datZdrojObjOd = #1/1/0001 12:00:00 AM# Or datZdrojObjDo = #1/1/0001 12:00:00 AM# Then

            datZdrojObjOd = Format(Now(), "d")
            datZdrojObjDo = Format(Now(), "d")

            'datZdrojObjOd = Format(datZdrojObjOd, "d")
            'datZdrojObjDo = Format(datZdrojObjDo, "d")

            DOd = datZdrojObjOd
            DDo = datZdrojObjDo

            Me.DateTimePickerOd.Value = DOd
            Me.DateTimePickerDo.Value = DDo

        Else
            DOd = datZdrojObjOd
            DDo = datZdrojObjDo

            Me.DateTimePickerOd.Value = DOd
            Me.DateTimePickerDo.Value = DDo
        End If

    End Sub

    Private Sub DateTimePickerDo_Validating(sender As Object, e As CancelEventArgs) Handles DateTimePickerDo.Validating

        ' Kontrola, zda datum Do není menší než datum Od
        If DateTime.Compare(DateTimePickerDo.Value, DateTimePickerOd.Value) < 0 Then
            DateTimePickerDo.Value = DateTimePickerOd.Value
        End If

    End Sub

    Private Sub DateTimePickerDo_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerDo.ValueChanged

        datZdrojObjDo = Me.DateTimePickerDo.Value.Date
        DDo = datZdrojObjDo
        Me.Validate()

    End Sub

    Private Sub DateTimePickerOd_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerOd.ValueChanged
        Try

            datZdrojObjOd = Me.DateTimePickerOd.Value.Date
            DOd = datZdrojObjOd
            Me.Validate()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "DateTimePickerOd_ValueChanged")
        End Try

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub ButtonZdroje_Click(sender As Object, e As EventArgs) Handles ButtonZdroje.Click

        Cursor = Cursors.WaitCursor
        Call SubObjednavkaZdrojePocet()
        Cursor = Cursors.Default

        My.Forms.ObjednavkaZdrojePocet.Show()
        Me.Hide()

    End Sub

    Private Sub DatumStatistikaZdroju_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

    Private Sub DateTimePickerOd_Validating(sender As Object, e As CancelEventArgs) Handles DateTimePickerOd.Validating

        ' Kontrola, zda datum Do není menší než datum Od
        If DateTime.Compare(DateTimePickerDo.Value, DateTimePickerOd.Value) < 0 Then
            DateTimePickerDo.Value = DateTimePickerOd.Value
        End If

    End Sub


End Class