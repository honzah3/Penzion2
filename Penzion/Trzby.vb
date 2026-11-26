Imports System.ComponentModel

Public Class Trzby

    Private Sub ButtonKonec_Click(sender As System.Object, e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub Trzby_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        Call subCopyToDiskGoogle()
        My.Forms.Sluzby.Show()

    End Sub

    Private Sub Trzby_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        If datTrzbyOd = #12:00:00 AM# Then
            Me.DateTimePickerOd.Value = Date.Now
            Me.DateTimePickerDo.Value = Date.Now

            DOd = Me.DateTimePickerOd.Value
            DDo = Me.DateTimePickerDo.Value

            datTrzbyOd = DOd
            datTrzbyDo = DDo
        Else
            DOd = datTrzbyOd
            DDo = datTrzbyDo

            Me.DateTimePickerOd.Value = DOd
            Me.DateTimePickerDo.Value = DDo
        End If

        strPrepocetTrzebButton = False

        ' Spuštění procedury přesunuto  do Shown
        'Call VypocetTrzeb()

    End Sub

    Private Sub ButtonPrepocet_Click(sender As System.Object, e As System.EventArgs) Handles ButtonPrepocet.Click
        Try
            'If DateTime.Compare(DateTimePickerDo.Value, DateTimePickerOd.Value) < 0 Then
            '    MsgBox("Datum Do musí být větší nebo rovno Datum Od", MsgBoxStyle.Critical, "Systémová zpráva")
            '    Me.DateTimePickerDo.Select()
            '    Exit Sub
            'End If

            DOd = datTrzbyOd
            DDo = datTrzbyDo

            strPrepocetTrzebButton = True

            Cursor = Cursors.WaitCursor
            Call VypocetTrzeb()
            Cursor = Cursors.Default

        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "ButtonPrepocet_Click")

        End Try

    End Sub

    Private Sub ButtonBudova3_Click(sender As System.Object, e As System.EventArgs) Handles ButtonBudova3.Click

        'If DateTime.Compare(DateTimePickerDo.Value, DateTimePickerOd.Value) < 0 Then

        '    MsgBox("Datum Do musí být větší nebo rovno Datum Od", MsgBoxStyle.Critical, "Systémová zpráva")
        '    Me.DateTimePickerDo.Select()
        '    Exit Sub
        'End If

        Cursor = Cursors.WaitCursor

        Call subTrzbyPrehled(3)
        strPrehledTrzebNadpis = "budova 3, období " & DOd & " - " & DDo

        My.Forms.TrzbyPrehled.Show()
        My.Forms.TrzbyPrehled.Text = My.Forms.TrzbyPrehled.Text & " - " & strPrehledTrzebNadpis
        Me.Hide()

    End Sub

    Private Sub ButtonBudova2_Click(sender As System.Object, e As System.EventArgs) Handles ButtonBudova2.Click

        'If DateTime.Compare(DateTimePickerDo.Value, DateTimePickerOd.Value) < 0 Then

        '    MsgBox("Datum Do musí být větší nebo rovno Datum Od", MsgBoxStyle.Critical, "Systémová zpráva")
        '    Me.DateTimePickerDo.Select()
        '    Exit Sub
        'End If

        Cursor = Cursors.WaitCursor

        Call subTrzbyPrehled(2)

        strPrehledTrzebNadpis = "budova 2, období " & DOd & " - " & DDo
        My.Forms.TrzbyPrehled.Show()
        My.Forms.TrzbyPrehled.Text = My.Forms.TrzbyPrehled.Text & " - " & strPrehledTrzebNadpis
        Me.Hide()

    End Sub

    Private Sub ButtonBudova1_Click(sender As System.Object, e As System.EventArgs) Handles ButtonBudova1.Click

        'If DateTime.Compare(DateTimePickerDo.Value, DateTimePickerOd.Value) < 0 Then

        '    MsgBox("Datum Do musí být větší nebo rovno Datum Od", MsgBoxStyle.Critical, "Systémová zpráva")
        '    Me.DateTimePickerDo.Select()
        '    Exit Sub
        'End If

        Cursor = Cursors.WaitCursor

        Call subTrzbyPrehled(1)

        strPrehledTrzebNadpis = "budova 1, období " & DOd & " - " & DDo

        My.Forms.TrzbyPrehled.Show()
        My.Forms.TrzbyPrehled.Text = My.Forms.TrzbyPrehled.Text & " - " & strPrehledTrzebNadpis
        Me.Hide()

    End Sub

    Private Sub DateTimePickerOd_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerOd.ValueChanged

        datTrzbyOd = Me.DateTimePickerOd.Value.Date
        DOd = datTrzbyOd
        Me.Validate()

    End Sub

    Private Sub DateTimePickerDo_Validating(sender As Object, e As CancelEventArgs) Handles DateTimePickerDo.Validating

        ' Kontrola, zda datum Do není menší než datum Od
        If DateTime.Compare(DateTimePickerDo.Value, DateTimePickerOd.Value) < 0 Then
            DateTimePickerDo.Value = DateTimePickerOd.Value
        End If

    End Sub

    Private Sub Trzby_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        Me.Text = "Tržby za období " & DOd & " - " & DDo

        Cursor = Cursors.WaitCursor
        Call VypocetTrzeb()
        Cursor = Cursors.Default

    End Sub

    Private Sub Trzby_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub


    Private Sub DateTimePickerDo_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerDo.ValueChanged

        datTrzbyDo = Me.DateTimePickerDo.Value.Date
        DDo = datTrzbyDo
        Me.Validate()

    End Sub

    Private Sub DateTimePickerOd_Validating(sender As Object, e As CancelEventArgs) Handles DateTimePickerOd.Validating

        ' Kontrola, zda datum Do není menší než datum Od
        If DateTime.Compare(DateTimePickerDo.Value, DateTimePickerOd.Value) < 0 Then
            DateTimePickerDo.Value = DateTimePickerOd.Value
        End If

    End Sub



End Class