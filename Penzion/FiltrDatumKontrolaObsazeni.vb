Imports System.ComponentModel

Public Class FiltrDatumKontrolaObsazeni
    'Private strOpenForm As Boolean
    Private Sub ButtonKontrola_Click(sender As Object, e As EventArgs) Handles ButtonKontrola.Click

        strKontrolaObsazenostiPokojuVysledek = 1

        Call subKontrolaObsazeniPokoju()

        If strVybraneObjednavky = True Then
            Me.Close()
            My.Forms.KontrolaPokoju.Show()

        End If


    End Sub

    Private Sub FiltrDatumKontrolaObsazeni_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        ' F2 - Výběr objednávek
        If e.KeyCode = Keys.F2 Then
            strKontrolaObsazenostiPokojuVysledek = 1
            Call subKontrolaObsazeniPokoju()
            Me.Close()
            My.Forms.KontrolaPokoju.Show()

        End If

        ' F3 - Plán úklidu
        If e.KeyCode = Keys.F3 Then
            strKontrolaObsazenostiPokojuVysledek = 1
            Call subKontrolaObsazeniPokoju()
            Me.Close()
            My.Forms.PrintProPokojskou.Show()

        End If

    End Sub

    Private Sub DateTimePickerOd_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerOd.ValueChanged

        datObsPokOd = Me.DateTimePickerOd.Value.Date
        DOd = datObsPokOd
        Me.Validate()

    End Sub

    Private Sub DateTimePickerDo_Validating(sender As Object, e As CancelEventArgs) Handles DateTimePickerDo.Validating

        ' Kontrola, zda datum Do není menší než datum Od
        If DateTime.Compare(DateTimePickerDo.Value, DateTimePickerOd.Value) < 0 Then
            DateTimePickerDo.Value = DateTimePickerOd.Value
        End If

    End Sub

    Private Sub DateTimePickerDo_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerDo.ValueChanged

        datObsPokDo = Me.DateTimePickerDo.Value.Date
        DDo = datObsPokDo
        Me.Validate()

    End Sub

    Private Sub FiltrDatumKontrolaObsazeni_Load(sender As Object, e As EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If



        If datObsPokOd = #12:00:00 AM# Then
            Me.DateTimePickerOd.Value = Date.Now
            Me.DateTimePickerDo.Value = Date.Now

            DOd = DateTimePickerOd.Value.Date
            DDo = DateTimePickerDo.Value.Date

            datObsPokOd = DOd
            datObsPokDo = DDo
        Else
            DOd = datObsPokOd
            DDo = datObsPokDo

            Me.DateTimePickerOd.Value = DOd
            Me.DateTimePickerDo.Value = DDo
        End If

        If Not strUklidDatum = #1/1/0001 12:00:00 AM# Then
            Me.DateTimePickerOd.Value = strUklidDatum
            DOd = strUklidDatum
        End If


        ' Přepínání zda při uzavření okna provést kontrolu nebo do Přehledu
        strKontrolaObsazenostiPokojuVysledek = 9

        ' Nastavení výběru budov
        If strVyberBudovy = 123 Then
            Me.CheckBoxBudova1.CheckState = CheckState.Checked
            Me.CheckBoxBudova2.CheckState = CheckState.Checked
            Me.CheckBoxBudova3.CheckState = CheckState.Checked
        End If

        Select Case strVyberBudovy
            Case 123
                Me.CheckBoxBudova1.CheckState = CheckState.Checked
                Me.CheckBoxBudova2.CheckState = CheckState.Checked
                Me.CheckBoxBudova3.CheckState = CheckState.Checked
            Case 1
                Me.CheckBoxBudova1.CheckState = CheckState.Checked
                Me.CheckBoxBudova2.CheckState = CheckState.Unchecked
                Me.CheckBoxBudova3.CheckState = CheckState.Unchecked
            Case 2
                Me.CheckBoxBudova1.CheckState = CheckState.Unchecked
                Me.CheckBoxBudova2.CheckState = CheckState.Checked
                Me.CheckBoxBudova3.CheckState = CheckState.Unchecked
            Case 3
                Me.CheckBoxBudova1.CheckState = CheckState.Unchecked
                Me.CheckBoxBudova2.CheckState = CheckState.Unchecked
                Me.CheckBoxBudova3.CheckState = CheckState.Checked
            Case 12
                Me.CheckBoxBudova1.CheckState = CheckState.Checked
                Me.CheckBoxBudova2.CheckState = CheckState.Checked
                Me.CheckBoxBudova3.CheckState = CheckState.Unchecked
            Case 13
                Me.CheckBoxBudova1.CheckState = CheckState.Checked
                Me.CheckBoxBudova2.CheckState = CheckState.Unchecked
                Me.CheckBoxBudova3.CheckState = CheckState.Checked
            Case 23
                Me.CheckBoxBudova1.CheckState = CheckState.Unchecked
                Me.CheckBoxBudova2.CheckState = CheckState.Checked
                Me.CheckBoxBudova3.CheckState = CheckState.Checked
            Case Else
                Me.CheckBoxBudova1.CheckState = CheckState.Checked
                Me.CheckBoxBudova2.CheckState = CheckState.Checked
                Me.CheckBoxBudova3.CheckState = CheckState.Checked
        End Select

        'strOpenForm = True

    End Sub

    Private Sub ButtonDnes_Click(sender As Object, e As EventArgs) Handles ButtonDnes.Click

        If MsgBox("Opravdu chcete nastavit dnešní datum?", 33, "Nastavení datumů") = 2 Then Exit Sub

        Me.DateTimePickerOd.Value = Date.Now
        Me.DateTimePickerDo.Value = Me.DateTimePickerOd.Value.Date.AddDays(1)

    End Sub

    Private Sub FiltrDatumKontrolaObsazeni_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        Cursor = Cursors.WaitCursor

        If strKontrolaObsazenostiPokojuVysledek = 9 Then My.Forms.PrehledObjednavek.Show()

    End Sub

    Private Sub FiltrDatumKontrolaObsazeni_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        DOd = datObsPokOd
        DDo = datObsPokDo

        ' Výpočet položky strVyberBudovy
        If boolBudova1 = True And boolBudova2 = False And boolBudova3 = False Then strVyberBudovy = 1
        If boolBudova1 = False And boolBudova2 = True And boolBudova3 = False Then strVyberBudovy = 2
        If boolBudova1 = False And boolBudova2 = False And boolBudova3 = True Then strVyberBudovy = 3
        If boolBudova1 = True And boolBudova2 = True And boolBudova3 = False Then strVyberBudovy = 12
        If boolBudova1 = True And boolBudova2 = False And boolBudova3 = True Then strVyberBudovy = 13
        If boolBudova1 = False And boolBudova2 = True And boolBudova3 = True Then strVyberBudovy = 23
        If boolBudova1 = True And boolBudova2 = True And boolBudova3 = True Then strVyberBudovy = 123

        If boolBudova1 = False And boolBudova2 = False And boolBudova3 = False Then
            boolBudova1 = True
            boolBudova2 = True
            boolBudova3 = True
            strVyberBudovy = 123
        End If

        Cursor = Cursors.WaitCursor

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub ButtonUklid_Click(sender As Object, e As EventArgs) Handles ButtonUklid.Click

        Cursor = Cursors.WaitCursor
        strKontrolaObsazenostiPokojuVysledek = 1
        Call subKontrolaObsazeniPokoju()
        Me.Close()
        My.Forms.PrintProPokojskou.Show()

    End Sub

    Private Sub CheckBoxBudova1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxBudova1.CheckedChanged

        If CheckBoxBudova1.CheckState = CheckState.Checked Then
            boolBudova1 = True
        Else
            boolBudova1 = False
        End If

    End Sub

    Private Sub CheckBoxBudova2_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxBudova2.CheckedChanged

        If CheckBoxBudova2.CheckState = CheckState.Checked Then
            boolBudova2 = True
        Else
            boolBudova2 = False
        End If

    End Sub

    Private Sub CheckBoxBudova3_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxBudova3.CheckedChanged

        If CheckBoxBudova3.CheckState = CheckState.Checked Then
            boolBudova3 = True
        Else
            boolBudova3 = False
        End If

    End Sub

    Private Sub FiltrDatumKontrolaObsazeni_Activated(sender As Object, e As EventArgs) Handles Me.Activated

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