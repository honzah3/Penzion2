Public Class KontrolniSestavy
    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click

        Me.Close()
    End Sub

    Private Sub KontrolniSestavy_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        My.Forms.Sluzby.Show()
    End Sub

    Private Sub ButtonRekapitulaceObjednavek_Click(sender As Object, e As EventArgs) Handles ButtonRekapitulaceObjednavek.Click
        Cursor = Cursors.WaitCursor
        My.Forms.PrintRekapitulaceObjednavek.Show()
        Me.Hide()

    End Sub

    Private Sub ButtonZdrojeObjednavek_Click(sender As Object, e As EventArgs) Handles ButtonZdrojeObjednavek.Click

        My.Forms.DatumStatistikaZdroju.Show()
        Me.Hide()

    End Sub

    Private Sub KontrolniSestavy_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

    Private Sub KontrolniSestavy_Load(sender As Object, e As EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

    End Sub



End Class