Imports System.ComponentModel

Public Class Prepinace


    Private Sub TblPrepinaceBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblPrepinaceBindingNavigatorSaveItem.Click
        Try
            Me.Validate()
            Me.TblPrepinaceBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As Exception
            MsgBox("Data nebyla uložena." & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Prepinace_TblPrepinaceBindingNavigatorSaveItem_Click")
        End Try

    End Sub

    Private Sub Prepinace_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        Call subCopyToDiskGoogle()
        My.Forms.Sluzby.Show()

    End Sub

    Private Sub Prepinace_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Me.Validate()
        Me.TblPrepinaceBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
        Cursor = Cursors.WaitCursor
    End Sub

    Private Sub Prepinace_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

        Call subCopyFromDiskGoogle()

        'TODO: This line of code loads data into the 'DataPenzionDataSet.tblPrepinace' table. You can move, or remove it, as needed.
        Me.TblPrepinaceTableAdapter.Fill(Me.DataPenzionDataSet.tblPrepinace)

        Me.DatumZalohyTextBox.Text = CDate(Me.DatumZalohyTextBox.Text)

        Select Case strProjednanoSLiborem
            Case "ANO"
                Me.CheckBoxProjednanoSLiborem.Checked = True
            Case "NE"
                Me.CheckBoxProjednanoSLiborem.Checked = False
            Case Else
                Me.CheckBoxProjednanoSLiborem.Checked = True
        End Select

        Select Case strCenaZaDumBarva
            Case "ANO"
                Me.CheckBoxCenaZaDumBarva.Checked = True
            Case "NE"
                Me.CheckBoxCenaZaDumBarva.Checked = False
            Case Else
                Me.CheckBoxCenaZaDumBarva.Checked = True
        End Select

        Select Case strZobrazeniKontrolaPozadavkuZavazne
            Case "NE"
                Me.ZobrazeniKontrolaPozadavkuZavazneCheckBox.Checked = False
            Case "ANO"
                Me.ZobrazeniKontrolaPozadavkuZavazneCheckBox.Checked = True
        End Select

        'Select Case KontrolaDuplicitySpusteni
        '    Case "NE"
        '        Me.KontrolaDuplicitySpusteniCheckBox.Checked = False
        '    Case "ANO"
        '        Me.KontrolaDuplicitySpusteniCheckBox.Checked = True
        'End Select

        Select Case strNavratovyKod
            Case "NE"
                Me.CheckBoxNavratovyKod.Checked = False
                Me.CheckBoxProtokolNK.Enabled = False
            Case "ANO"
                Me.CheckBoxNavratovyKod.Checked = True
                Me.CheckBoxProtokolNK.Enabled = True
        End Select

        Select Case strProtokolNK
            Case "NE"
                Me.CheckBoxProtokolNK.Checked = False
            Case "ANO"
                Me.CheckBoxProtokolNK.Checked = True
        End Select

        Select Case strMessageObsazeniPokoju
            Case "NE"
                Me.MessageObsazeniPokojuCheckBox.Checked = False
            Case "ANO"
                Me.MessageObsazeniPokojuCheckBox.Checked = True
        End Select

        Select Case strAdresyMailKopie
            Case "ANO"
                Me.CheckBoxAdresyMailKopie.Checked = True
            Case "NE"
                Me.CheckBoxAdresyMailKopie.Checked = False
        End Select

        Me.TextBoxPismo.Text = strPismo.ToString
        Me.TextBoxTypPisma.Text = TypPisma


        ' Přístupová práva
        Call PrepinaceRights()

        Me.TextBoxCestaKalendare.Text = strCestaSlozkaCalendarSouhrnny & "\Penzion.ics"

        Me.TextBoxUserPath.Text = strSlozkaUser
        Me.Label13.Text = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) & "\"

    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub MessageObsazeniPokojuCheckBox_CheckedChanged(sender As Object, e As EventArgs) Handles MessageObsazeniPokojuCheckBox.CheckedChanged

        If Me.MessageObsazeniPokojuCheckBox.CheckState = CheckState.Checked Then
            strMessageObsazeniPokoju = "ANO"
        Else
            strMessageObsazeniPokoju = "NE"
        End If

        'strMessageObsazeniPokoju = Me.MessageObsazeniPokojuCheckBox.Checked

    End Sub

    Private Sub ZobrazeniKontrolaPozadavkuZavazneCheckBox_CheckedChanged(sender As Object, e As EventArgs) Handles ZobrazeniKontrolaPozadavkuZavazneCheckBox.CheckedChanged

        If ZobrazeniKontrolaPozadavkuZavazneCheckBox.CheckState = CheckState.Checked Then
            strZobrazeniKontrolaPozadavkuZavazne = "ANO"
        Else
            strZobrazeniKontrolaPozadavkuZavazne = "NE"
        End If

    End Sub

    Private Sub CheckBoxNavratovyKod_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxNavratovyKod.CheckedChanged

        If CheckBoxNavratovyKod.CheckState = CheckState.Checked Then
            strNavratovyKod = "ANO"
            CheckBoxProtokolNK.Enabled = True
        Else
            strNavratovyKod = "NE"
            strProtokolNK = "NE"
            CheckBoxProtokolNK.CheckState = CheckState.Unchecked
            CheckBoxProtokolNK.Enabled = False
        End If

    End Sub

    Private Sub CheckBoxProjednanoSLiborem_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxProjednanoSLiborem.CheckedChanged

        If Me.CheckBoxProjednanoSLiborem.CheckState = CheckState.Checked Then
            strProjednanoSLiborem = "ANO"
        Else
            strProjednanoSLiborem = "NE"
        End If

    End Sub

    Private Sub KontrolaDuplicitySpusteniCheckBox_CheckedChanged(sender As Object, e As EventArgs) Handles KontrolaDuplicitySpusteniCheckBox.CheckedChanged

        'If Me.KontrolaDuplicitySpusteniCheckBox.CheckState = CheckState.Checked Then
        '    KontrolaDuplicitySpusteni = "ANO"
        'Else
        '    KontrolaDuplicitySpusteni = "NE"
        'End If

    End Sub

    Private Sub CheckBoxCenaZaDumBarva_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxCenaZaDumBarva.CheckedChanged

        If Me.CheckBoxCenaZaDumBarva.CheckState = CheckState.Checked Then
            strCenaZaDumBarva = "ANO"
        Else
            strCenaZaDumBarva = "NE"
        End If

    End Sub

    Private Sub Pxx3TextBox_Validating(sender As Object, e As CancelEventArgs) Handles Pxx3TextBox.Validating

        If Pxx3TextBox.Text > 10 Then
            MsgBox("Hodnota může být v rozsahu 0 až " & Year(Now) - 2012 & ".", MsgBoxStyle.Critical, "Chyba dat")
            Pxx3TextBox.Focus()
        End If

    End Sub

    Private Sub CheckBoxProtokolNK_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxProtokolNK.CheckedChanged

        If CheckBoxProtokolNK.CheckState = CheckState.Checked Then
            strProtokolNK = "ANO"
            If CheckBoxProtokolNK.Enabled = True Then My.Forms.ProtokolNK.ShowDialog()

        Else
            strProtokolNK = "NE"
        End If

    End Sub

    Private Sub CheckBoxAdresyMailKopie_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxAdresyMailKopie.CheckedChanged

        If Me.CheckBoxAdresyMailKopie.CheckState = CheckState.Checked Then
            strAdresyMailKopie = "ANO"
        Else
            strAdresyMailKopie = "NE"
        End If

    End Sub

    Private Sub RokHistorieTextBox_Validating(sender As Object, e As CancelEventArgs) Handles RokHistorieTextBox.Validating

        Try
            If RokHistorieTextBox.Text < 2012 And RokHistorieTextBox.Text > 0 Then
                MsgBox("Rok historie musí být větší nebo roven 2012.", MsgBoxStyle.Critical, "Špatně zadaný rok")
                RokHistorieTextBox.Select()
            End If

            If RokHistorieTextBox.Text > Year(Now) Then
                MsgBox("Rok historie nesmí být větší než aktuální rok.", MsgBoxStyle.Critical, "Špatně zadaný rok")
                RokHistorieTextBox.Select()
            End If

        Catch ex As Exception

            If ex.Message.Contains("Převod řetězce") = True Then
                MsgBox("Rok historie musí být číslo.", MsgBoxStyle.Critical, "Špatně zadaný rok")
                RokHistorieTextBox.Select()
            Else
                MsgBox(ex.Message, MsgBoxStyle.Critical, "Systémová zpráva")
            End If

        End Try

    End Sub

    Private Sub SlozkaKalendareTextBox_Leave(sender As Object, e As EventArgs) Handles SlozkaKalendareTextBox.Leave

        Try
            Me.Validate()
            Me.TblPrepinaceBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            strSlozkaUser = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
            strNazevSlozkyProKalendar = SlozkaKalendareTextBox.Text
            strCestaSlozkaCalendarSouhrnny = System.IO.Path.Combine(strSlozkaUser, strNazevSlozkyProKalendar)
            Me.TextBoxCestaKalendare.Text = strCestaSlozkaCalendarSouhrnny & "\Penzion.ics"

        Catch ex As Exception

            Cursor = Cursors.Default
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try


    End Sub

    Private Sub SlozkaKalendareTextBox_Validating(sender As Object, e As CancelEventArgs) Handles SlozkaKalendareTextBox.Validating

        Try
            strSlozkaUser = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
            strNazevSlozkyProKalendar = SlozkaKalendareTextBox.Text
            strCestaSlozkaCalendarSouhrnny = System.IO.Path.Combine(strSlozkaUser, strNazevSlozkyProKalendar)

            If Not System.IO.Directory.Exists(strCestaSlozkaCalendarSouhrnny) Then

                MsgBox("Složka " & strNazevSlozkyProKalendar & " neexistuje." & vbCrLf & "Zadej správný název složky.", MsgBoxStyle.Critical, "Systémová zpráva")
                SlozkaKalendareTextBox.Select()

            End If

        Catch ex As Exception

            Cursor = Cursors.Default
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Private Sub TextBoxUserPath_Enter(sender As Object, e As EventArgs) Handles TextBoxUserPath.Enter

        Me.ButtonKonec.Select()

    End Sub

    Private Sub Prepinace_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

    Private Sub TextBoxPismo_Validating(sender As Object, e As CancelEventArgs) Handles TextBoxPismo.Validating

        Try

            ' Ověření, zda strPismo je číslo
            If Single.TryParse(TextBoxPismo.Text, TextBoxPismo.Text) Then

                strPismo = Me.TextBoxPismo.Text

            End If

        Catch ex As Exception
            'MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

            MessageBox.Show("V položce musí být platné číslo!")
            e.Cancel = True

        End Try

    End Sub

    Private Sub TextBoxPismo_Validated(sender As Object, e As EventArgs) Handles TextBoxPismo.Validated

        strPismo = Me.TextBoxPismo.Text

    End Sub

    Private Sub TextBoxTypPisma_Validating(sender As Object, e As CancelEventArgs) Handles TextBoxTypPisma.Validating

        ' Ověření zda typ písma existuje
        CreateFontSafely(TextBoxTypPisma.Text, strPismo)

    End Sub
    Private Sub TextBoxTypPisma_Validated(sender As Object, e As EventArgs) Handles TextBoxTypPisma.Validated

        TypPisma = TextBoxTypPisma.Text

    End Sub


End Class