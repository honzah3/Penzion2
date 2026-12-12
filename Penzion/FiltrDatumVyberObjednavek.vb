Imports System.ComponentModel

Public Class FiltrDatumVyberObjednavek
    Private zaviraniProgramove As Boolean

    Private Sub ButtonKonec_Click(sender As System.Object, e As System.EventArgs) Handles ButtonKonec.Click

        Cursor = Cursors.WaitCursor
        'Call SubVyberObjednavek()

        zaviraniProgramove = True
        Me.Close()

    End Sub

    Private Sub FiltrDatumVyberObjednavek_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        ' ESC - Ukončení programu
        If e.KeyCode = Keys.Escape Then
            strFilterObjednavek = "Aktualni"
            Me.Close()
        End If

        ' F2 - Výběr objednávek
        If e.KeyCode = Keys.F2 Then

            Cursor = Cursors.WaitCursor
            'Call SubVyberObjednavek()

            zaviraniProgramove = True
            Me.Close()

        End If

    End Sub

    Private Sub DateTimePickerOd_ValueChanged(sender As System.Object, e As System.EventArgs) Handles DateTimePickerOd.ValueChanged

        datVybObjedOd = Me.DateTimePickerOd.Value.Date
        DOd = datVybObjedOd
        Me.Validate()

    End Sub

    Private Sub DateTimePickerDo_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles DateTimePickerDo.Validating

        ' Kontrola, zda datum Do není menší než datum Od
        If DateTime.Compare(DateTimePickerDo.Value, DateTimePickerOd.Value) < 0 Then
            DateTimePickerDo.Value = DateTimePickerOd.Value
        End If

    End Sub

    Private Sub DateTimePickerDo_ValueChanged(sender As System.Object, e As System.EventArgs) Handles DateTimePickerDo.ValueChanged

        datVybObjedDo = Me.DateTimePickerDo.Value.Date
        DDo = datVybObjedDo
        Me.Validate()

    End Sub

    Private Sub FiltrDatumVyberObjednavek_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        Me.CheckBoxRest.Checked = boolRest
        Me.CheckBoxUbyt.Checked = boolUbyt

        If datVybObjedOd = #12:00:00 AM# Then
            Me.DateTimePickerOd.Value = Date.Now
            Me.DateTimePickerDo.Value = Date.Now

            DOd = DateTimePickerOd.Value.Date
            DDo = DateTimePickerDo.Value.Date

            datVybObjedOd = DOd
            datVybObjedDo = DDo
        Else
            DOd = datVybObjedOd
            DDo = datVybObjedDo

            Me.DateTimePickerOd.Value = DOd
            Me.DateTimePickerDo.Value = DDo
        End If

        Me.CheckBoxBudova1.Checked = boolBudova1
        Me.CheckBoxBudova2.Checked = boolBudova2
        Me.CheckBoxBudova3.Checked = boolBudova3

        zaviraniProgramove = False

    End Sub

    Private Sub CheckBoxRest_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxRest.CheckedChanged

        If Me.CheckBoxUbyt.Checked = False And Me.CheckBoxRest.Checked = False Then
            MsgBox("Musí být vybráno alespoň jedno zatržítko," & vbCrLf & "Ubytování nebo Restaurace.", MsgBoxStyle.Critical, "Systémová zpráva")
            Me.CheckBoxRest.Checked = True
            Me.CheckBoxUbyt.Checked = True
            Me.CheckBoxRest.Focus()
        End If
        boolRest = Me.CheckBoxRest.Checked

    End Sub

    Private Sub CheckBoxUbyt_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxUbyt.CheckedChanged

        If Me.CheckBoxUbyt.Checked = False And Me.CheckBoxRest.Checked = False Then
            MsgBox("Musí být vybráno alespoň jedno zatržítko," & vbCrLf & "Ubytování nebo Restaurace.", MsgBoxStyle.Critical, "Systémová zpráva")
            Me.CheckBoxRest.Checked = True
            Me.CheckBoxUbyt.Checked = True
            Me.CheckBoxUbyt.Focus()
        End If

        'If Me.CheckBoxUbyt.Checked = False Then
        '    CheckBoxBudova1.Enabled = False
        '    CheckBoxBudova2.Enabled = False
        '    CheckBoxBudova3.Enabled = False
        '    boolBudova1 = True
        '    boolBudova2 = True
        '    boolBudova3 = True
        'Else
        '    CheckBoxBudova1.Enabled = True
        '    CheckBoxBudova2.Enabled = True
        '    CheckBoxBudova3.Enabled = True
        'End If

        boolUbyt = Me.CheckBoxUbyt.Checked

    End Sub

    Private Sub FiltrDatumVyberObjednavek_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        If e.CloseReason = CloseReason.UserClosing AndAlso zaviraniProgramove Then

            'MsgBox("strFilterObjednavek=" & strFilterObjednavek & vbCrLf & "strFilterObjednavekOld=" & strFilterObjednavekOld)
            Call SubVyberObjednavek()
        Else
            strFilterObjednavek = strFilterObjednavekOld
        End If

    End Sub

    Private Sub ButtonDnes_Click(sender As Object, e As EventArgs) Handles ButtonDnes.Click

        If MsgBox("Opravdu chcete nastavit dnešní datum?", 33, "Nastavení datumů") = 2 Then Exit Sub

        Me.DateTimePickerOd.Value = Date.Now
        Me.DateTimePickerDo.Value = Date.Now

    End Sub

    Private Sub CheckBoxBudova1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxBudova1.CheckedChanged

        If CheckBoxBudova1.CheckState = CheckState.Checked Then
            boolBudova1 = True
        Else
            boolBudova1 = False
        End If

        If boolBudova1 = False And boolBudova2 = False And boolBudova3 = False Then
            CheckBoxBudova1.Checked = True
            CheckBoxBudova2.Checked = True
            CheckBoxBudova3.Checked = True
            boolBudova1 = True
            boolBudova2 = True
            boolBudova3 = True
            MsgBox("Musí být vybrána alespoň jedna budova.", MsgBoxStyle.Critical, "Systémová zpráva")
        End If

        'Call SubUbytovaniCheckBox()

    End Sub

    Private Sub CheckBoxBudova2_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxBudova2.CheckedChanged

        If CheckBoxBudova2.CheckState = CheckState.Checked Then
            boolBudova2 = True
        Else
            boolBudova2 = False
        End If

        If boolBudova1 = False And boolBudova2 = False And boolBudova3 = False Then
            CheckBoxBudova1.Checked = True
            CheckBoxBudova2.Checked = True
            CheckBoxBudova3.Checked = True
            boolBudova1 = True
            boolBudova2 = True
            boolBudova3 = True
            MsgBox("Musí být vybrána alespoň jedna budova.", MsgBoxStyle.Critical, "Systémová zpráva")
        End If

        'Call SubUbytovaniCheckBox()

    End Sub

    Private Sub CheckBoxBudova3_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxBudova3.CheckedChanged

        If CheckBoxBudova3.CheckState = CheckState.Checked Then
            boolBudova3 = True
        Else
            boolBudova3 = False
        End If

        If boolBudova1 = False And boolBudova2 = False And boolBudova3 = False Then
            CheckBoxBudova1.Checked = True
            CheckBoxBudova2.Checked = True
            CheckBoxBudova3.Checked = True
            boolBudova1 = True
            boolBudova2 = True
            boolBudova3 = True
            MsgBox("Musí být vybrána alespoň jedna budova.", MsgBoxStyle.Critical, "Systémová zpráva")
        End If

    End Sub

    Private Sub FiltrDatumVyberObjednavek_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

    Private Sub DateTimePickerOd_Validating(sender As Object, e As CancelEventArgs) Handles DateTimePickerOd.Validating

        ' Kontrola, zda datum Do není menší než datum Od
        If DateTime.Compare(DateTimePickerDo.Value, DateTimePickerOd.Value) < 0 Then
            DateTimePickerDo.Value = DateTimePickerOd.Value
        End If

    End Sub


    Public Sub SubVyberObjednavek()

        Try

            Cursor = Cursors.WaitCursor

            strFilterObjednavek = "VyberDatumu"
            strFilterObjednavekOld = strFilterObjednavek

            DOd = datVybObjedOd
            DDo = datVybObjedDo

            If boolBudova1 = True And boolBudova2 = False And boolBudova3 = False Then Call SubVyberObjednavekDleBudovy(1)
            If boolBudova1 = False And boolBudova2 = True And boolBudova3 = False Then Call SubVyberObjednavekDleBudovy(2)
            If boolBudova1 = False And boolBudova2 = False And boolBudova3 = True Then Call SubVyberObjednavekDleBudovy(3)
            If boolBudova1 = True And boolBudova2 = True And boolBudova3 = False Then Call SubVyberObjednavekDleBudovy(12)
            If boolBudova1 = True And boolBudova2 = False And boolBudova3 = True Then Call SubVyberObjednavekDleBudovy(13)
            If boolBudova1 = False And boolBudova2 = True And boolBudova3 = True Then Call SubVyberObjednavekDleBudovy(23)
            If boolBudova1 = True And boolBudova2 = True And boolBudova3 = True Then Call SubVyberObjednavekDleBudovy(123)

            If boolBudova1 = False And boolBudova2 = False And boolBudova3 = False Then
                boolBudova1 = True
                boolBudova2 = True
                boolBudova3 = True
                Call SubVyberObjednavekDleBudovy(123)
            End If


            ' Nastavení textu nadpisu v Přehledu objednávek
            strTextNadpisu = "Výběr objednávek podle datumů " & DOd & " - " & DDo

            If boolBudova1 = True And boolBudova2 = False And boolBudova3 = False Then strTextNadpisu = strTextNadpisu & ", budova 1"
            If boolBudova1 = False And boolBudova2 = True And boolBudova3 = False Then strTextNadpisu = strTextNadpisu & ", budova 2"
            If boolBudova1 = False And boolBudova2 = False And boolBudova3 = True Then strTextNadpisu = strTextNadpisu & ", budova 3"
            If boolBudova1 = True And boolBudova2 = True And boolBudova3 = False Then strTextNadpisu = strTextNadpisu & ", budovy 1 a 2"
            If boolBudova1 = True And boolBudova2 = False And boolBudova3 = True Then strTextNadpisu = strTextNadpisu & ", budovy 1 a 3"
            If boolBudova1 = False And boolBudova2 = True And boolBudova3 = True Then strTextNadpisu = strTextNadpisu & ", budovy 2 a 3"
            If boolBudova1 = True And boolBudova2 = True And boolBudova3 = True Then strTextNadpisu = strTextNadpisu & ", budovy 1, 2, 3"

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub


End Class