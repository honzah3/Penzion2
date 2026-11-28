Public Class Administrace1
    Private strSluzby As Boolean = True
    Private strNovyZaznam As Boolean = False

    Private Sub TblAdminBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblAdminBindingNavigatorSaveItem.Click

        Try
            If IsDBNull(Me.PrijmeniTextBox.Text) Or IsNothing(Me.PrijmeniTextBox.Text) Or Me.PrijmeniTextBox.Text = "" Then
                MsgBox("V položce Příjmení nesmí být prázdná hodnota." & vbCrLf & "Záznam nebude uložen.", MsgBoxStyle.Critical, "Systémová zpráva")
                Exit Sub
            End If

            If IsDBNull(Me.LoginTextBox.Text) Or IsNothing(Me.LoginTextBox.Text) Or Me.LoginTextBox.Text = "" Then
                MsgBox("V položce Login nesmí být prázdná hodnota." & vbCrLf & "Záznam nebude uložen.", MsgBoxStyle.Critical, "Systémová zpráva")
                Exit Sub
            End If

            If IsDBNull(Me.HesloTextBox.Text) Or IsNothing(Me.HesloTextBox.Text) Or Me.HesloTextBox.Text = "" Then
                MsgBox("V položce Heslo nesmí být prázdná hodnota." & vbCrLf & "Záznam nebude uložen.", MsgBoxStyle.Critical, "Systémová zpráva")
                Exit Sub
            End If

            Me.Validate()
            Me.TblAdminBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Administrace1_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        Try

            Call subCopyToDiskGoogle()
            If strSluzby = True Then My.Forms.Sluzby.Show()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Administrace1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        Try

            'Call subCopyFromDiskGoogle()
            'TODO: This line of code loads data into the 'DataPenzionDataSet.regPrava' table. You can move, or remove it, as needed.
            Me.RegPravaTableAdapter.Fill(Me.DataPenzionDataSet.regPrava)
            'TODO: This line of code loads data into the 'DataPenzionDataSet.tblAdmin' table. You can move, or remove it, as needed.
            Me.TblAdminTableAdapter.Fill(Me.DataPenzionDataSet.tblAdmin)

            strRadekAdministrace = Me.TblAdminDataGridView.CurrentCell.RowIndex
            If strRadekAdministrace = 0 Then
                Me.PrijmeniTextBox.Enabled = False
                Me.JmenoTextBox.Enabled = False
                Me.LoginTextBox.Enabled = False
                Me.PravoAdminaCheckBox.Enabled = False

                Me.ZakaznikComboBox.Enabled = True
                Me.ObjednavkyComboBox.Enabled = True

                Me.SluzbyComboBox.Enabled = True
                Me.ZalohovaniComboBox.Enabled = True
                Me.CiselnikyComboBox.Enabled = True
                Me.IdentifikaceComboBox.Enabled = True
                Me.CenikyComboBox.Enabled = True
                Me.ComboBoxKontrolaDatProUK.Enabled = True
                Me.ComboBoxLogy.Enabled = True
                Me.ComboBoxPrepinace.Enabled = True
                Me.ComboBoxTrzby.Enabled = True
                Me.ComboBoxVyberProSV.Enabled = True
                Me.CelkovaKontrolaDatComboBox.Enabled = True

                SubColor()
            Else
                Me.PrijmeniTextBox.Enabled = True
                Me.JmenoTextBox.Enabled = True
                Me.LoginTextBox.Enabled = True
                Me.PravoAdminaCheckBox.Enabled = True
                Me.ZakaznikComboBox.Enabled = True
                Me.ObjednavkyComboBox.Enabled = True
                Me.SluzbyComboBox.Enabled = True

                If Me.SluzbyComboBox.SelectedValue > 1 Then
                    Me.CenikyComboBox.Enabled = False
                    Me.ComboBoxKontrolaDatProUK.Enabled = False
                    Me.ComboBoxLogy.Enabled = False
                    Me.ComboBoxPrepinace.Enabled = False
                    Me.ComboBoxTrzby.Enabled = False
                    Me.ComboBoxVyberProSV.Enabled = False
                    Me.CiselnikyComboBox.Enabled = False
                    Me.IdentifikaceComboBox.Enabled = False
                    Me.ZalohovaniComboBox.Enabled = False
                    Me.CelkovaKontrolaDatComboBox.Enabled = False
                Else
                    Me.CenikyComboBox.Enabled = True
                    Me.ComboBoxKontrolaDatProUK.Enabled = True
                    Me.ComboBoxLogy.Enabled = True
                    Me.ComboBoxPrepinace.Enabled = True
                    Me.ComboBoxTrzby.Enabled = True
                    Me.ComboBoxVyberProSV.Enabled = True
                    Me.CiselnikyComboBox.Enabled = True
                    Me.IdentifikaceComboBox.Enabled = True
                    Me.ZalohovaniComboBox.Enabled = True
                    Me.CelkovaKontrolaDatComboBox.Enabled = True
                End If
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub ButtonAdministrace2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonAdministrace2.Click

        Try

            If IsDBNull(Me.PrijmeniTextBox.Text) Or IsNothing(Me.PrijmeniTextBox.Text) Or Me.PrijmeniTextBox.Text = "" Then
                MsgBox("V položce Příjmení nesmí být prázdná hodnota." & vbCrLf & "Záznam nebude uložen.", MsgBoxStyle.Critical, "Systémová zpráva")
                Exit Sub
            End If

            If IsDBNull(Me.LoginTextBox.Text) Or IsNothing(Me.LoginTextBox.Text) Or Me.LoginTextBox.Text = "" Then
                MsgBox("V položce Login nesmí být prázdná hodnota." & vbCrLf & "Záznam nebude uložen.", MsgBoxStyle.Critical, "Systémová zpráva")
                Exit Sub
            End If

            If IsDBNull(Me.HesloTextBox.Text) Or IsNothing(Me.HesloTextBox.Text) Or Me.HesloTextBox.Text = "" Then
                MsgBox("V položce Heslo nesmí být prázdná hodnota." & vbCrLf & "Záznam nebude uložen.", MsgBoxStyle.Critical, "Systémová zpráva")
                Exit Sub
            End If

            Me.Validate()
            Me.TblAdminBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            strSluzby = False

            Cursor = Cursors.WaitCursor
            My.Forms.Administrace2.Show()
            Me.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ZakaznikComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ZakaznikComboBox.SelectedIndexChanged

        Try
            Select Case Me.ZakaznikComboBox.SelectedValue
                Case 1
                    Me.ZakaznikComboBox.BackColor = Color.LightGreen
                Case 2
                    Me.ZakaznikComboBox.BackColor = Color.LightPink
                Case 3
                    Me.ZakaznikComboBox.BackColor = Color.Coral
                Case 4
                    Me.ZakaznikComboBox.BackColor = Color.LightGreen
                Case 5
                    Me.ZakaznikComboBox.BackColor = Color.Coral
            End Select

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ObjednavkyComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ObjednavkyComboBox.SelectedIndexChanged

        Try
            Select Case Me.ObjednavkyComboBox.SelectedValue
                Case 1
                    Me.ObjednavkyComboBox.BackColor = Color.LightGreen
                Case 2
                    Me.ObjednavkyComboBox.BackColor = Color.LightPink
                Case 3
                    Me.ObjednavkyComboBox.BackColor = Color.Coral
                Case 4
                    Me.ObjednavkyComboBox.BackColor = Color.LightGreen
                Case 5
                    Me.ObjednavkyComboBox.BackColor = Color.Coral
            End Select

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CiselnikyComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CiselnikyComboBox.SelectedIndexChanged

        Try
            Select Case Me.CiselnikyComboBox.SelectedValue
                Case 1
                    Me.CiselnikyComboBox.BackColor = Color.LightGreen
                Case 2
                    Me.CiselnikyComboBox.BackColor = Color.LightPink
                Case 3
                    Me.CiselnikyComboBox.BackColor = Color.Coral
                Case 4
                    Me.CiselnikyComboBox.BackColor = Color.LightGreen
                Case 5
                    Me.CiselnikyComboBox.BackColor = Color.Coral
            End Select

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CenikyComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CenikyComboBox.SelectedIndexChanged

        Try
            Select Case Me.CenikyComboBox.SelectedValue
                Case 1
                    Me.CenikyComboBox.BackColor = Color.LightGreen
                Case 2
                    Me.CenikyComboBox.BackColor = Color.LightPink
                Case 3
                    Me.CenikyComboBox.BackColor = Color.Coral
                Case 4
                    Me.CenikyComboBox.BackColor = Color.LightGreen
                Case 5
                    Me.CenikyComboBox.BackColor = Color.Coral
            End Select

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub IdentifikaceComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles IdentifikaceComboBox.SelectedIndexChanged

        Try
            Select Case Me.IdentifikaceComboBox.SelectedValue
                Case 1
                    Me.IdentifikaceComboBox.BackColor = Color.LightGreen
                Case 2
                    Me.IdentifikaceComboBox.BackColor = Color.LightPink
                Case 3
                    Me.IdentifikaceComboBox.BackColor = Color.Coral
                Case 4
                    Me.IdentifikaceComboBox.BackColor = Color.LightGreen
                Case 5
                    Me.IdentifikaceComboBox.BackColor = Color.Coral
            End Select

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ZalohovaniComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ZalohovaniComboBox.SelectedIndexChanged

        Try
            Select Case Me.ZalohovaniComboBox.SelectedValue
                Case 1
                    Me.ZalohovaniComboBox.BackColor = Color.LightGreen
                Case 2
                    Me.ZalohovaniComboBox.BackColor = Color.LightPink
                Case 3
                    Me.ZalohovaniComboBox.BackColor = Color.Coral
                Case 4
                    Me.ZalohovaniComboBox.BackColor = Color.LightGreen
                Case 5
                    Me.ZalohovaniComboBox.BackColor = Color.Coral
            End Select

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TblAdminDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles TblAdminDataGridView.CellEnter

        Try
            strRadekAdministrace = e.RowIndex
            If strRadekAdministrace = 0 Then
                Me.PrijmeniTextBox.Enabled = False
                Me.JmenoTextBox.Enabled = False
                Me.LoginTextBox.Enabled = False
                Me.PravoAdminaCheckBox.Enabled = False

                Me.ZakaznikComboBox.Enabled = True
                Me.ObjednavkyComboBox.Enabled = True

                Me.SluzbyComboBox.Enabled = True
                Me.ZalohovaniComboBox.Enabled = True
                Me.CiselnikyComboBox.Enabled = True
                Me.IdentifikaceComboBox.Enabled = True
                Me.CenikyComboBox.Enabled = True
                Me.ComboBoxKontrolaDatProUK.Enabled = True
                Me.ComboBoxLogy.Enabled = True
                Me.ComboBoxPrepinace.Enabled = True
                Me.ComboBoxTrzby.Enabled = True
                Me.ComboBoxVyberProSV.Enabled = True
                Me.CelkovaKontrolaDatComboBox.Enabled = True
            Else
                Me.PrijmeniTextBox.Enabled = True
                Me.JmenoTextBox.Enabled = True
                Me.LoginTextBox.Enabled = True
                Me.PravoAdminaCheckBox.Enabled = True

                Me.ZakaznikComboBox.Enabled = True
                Me.ObjednavkyComboBox.Enabled = True
                Me.SluzbyComboBox.Enabled = True

                If Me.SluzbyComboBox.SelectedValue = 1 Or Me.SluzbyComboBox.SelectedValue = 4 Then
                    Me.CenikyComboBox.Enabled = True
                    Me.ComboBoxKontrolaDatProUK.Enabled = True
                    Me.ComboBoxLogy.Enabled = True
                    Me.ComboBoxPrepinace.Enabled = True
                    Me.ComboBoxTrzby.Enabled = True
                    Me.ComboBoxVyberProSV.Enabled = True
                    Me.CiselnikyComboBox.Enabled = True
                    Me.IdentifikaceComboBox.Enabled = True
                    Me.ZalohovaniComboBox.Enabled = True
                    Me.CelkovaKontrolaDatComboBox.Enabled = True
                    Call SubColor()
                Else
                    Me.CenikyComboBox.Enabled = False
                    Me.ComboBoxKontrolaDatProUK.Enabled = False
                    Me.ComboBoxLogy.Enabled = False
                    Me.ComboBoxPrepinace.Enabled = False
                    Me.ComboBoxTrzby.Enabled = False
                    Me.ComboBoxVyberProSV.Enabled = False
                    Me.CiselnikyComboBox.Enabled = False
                    Me.IdentifikaceComboBox.Enabled = False
                    Me.ZalohovaniComboBox.Enabled = False
                    Me.CelkovaKontrolaDatComboBox.Enabled = False
                End If
            End If

            'If IsDBNull(Me.TblAdminDataGridView(0, TblAdminDataGridView.CurrentCell.RowIndex).Value) Then
            '    Me.PrijmeniTextBox.Focus()
            'Else
            '    Me.ButtonKonec.Focus()
            'End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub PrijmeniTextBox_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles PrijmeniTextBox.Enter

        Try
            If IsDBNull(Me.PrijmeniTextBox.Text) Or Me.PrijmeniTextBox.Text = "" Or IsNothing(Me.PrijmeniTextBox.Text) Then
                strOld = "0"
            Else
                strOld = Me.PrijmeniTextBox.Text
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub PrijmeniTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles PrijmeniTextBox.Leave

        Try

            strNew = Me.PrijmeniTextBox.Text

            ' První písmeno velké
            Dim strPrijmeni As String = Me.PrijmeniTextBox.Text
            If strPrijmeni <> vbNullString Then
                Me.PrijmeniTextBox.Text = strPrijmeni.Substring(0, 1).ToUpper() & strPrijmeni.Substring(1)
            End If

            If strNovyZaznam = True And PrijmeniTextBox.Text <> "" Then

                Me.PravoAdminaCheckBox.Checked = False
                Me.ZakaznikComboBox.SelectedValue = 3
                Me.ObjednavkyComboBox.SelectedValue = 3
                Me.SluzbyComboBox.SelectedValue = 5
                Me.CenikyComboBox.SelectedValue = 3
                Me.IdentifikaceComboBox.SelectedValue = 3
                Me.ZalohovaniComboBox.SelectedValue = 5
                Me.CiselnikyComboBox.SelectedValue = 3
                Me.ComboBoxPrepinace.SelectedValue = 3
                Me.ComboBoxKontrolaDatProUK.SelectedValue = 3
                Me.ComboBoxVyberProSV.SelectedValue = 3
                Me.ComboBoxTrzby.SelectedValue = 3
                Me.ComboBoxLogy.SelectedValue = 5
                Me.CelkovaKontrolaDatComboBox.SelectedValue = 5


                strNovyZaznam = False

            End If

            Call SubColor()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub PravoAdminaCheckBox_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles PravoAdminaCheckBox.Enter

        Try
            strPravoAdmina = Me.PravoAdminaCheckBox.Checked

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub SluzbyComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles SluzbyComboBox.SelectedIndexChanged

        Try
            Select Case Me.SluzbyComboBox.SelectedValue
                Case 1
                    Me.SluzbyComboBox.BackColor = Color.LightGreen
                Case 2
                    Me.SluzbyComboBox.BackColor = Color.LightPink
                Case 3
                    Me.SluzbyComboBox.BackColor = Color.Coral
                Case 4
                    Me.SluzbyComboBox.BackColor = Color.LightGreen
                Case 5
                    Me.SluzbyComboBox.BackColor = Color.Coral
            End Select

            If Me.SluzbyComboBox.SelectedValue = 1 Or Me.SluzbyComboBox.SelectedValue = 4 Then
                Me.CenikyComboBox.Enabled = True
                Me.ComboBoxKontrolaDatProUK.Enabled = True
                Me.ComboBoxLogy.Enabled = True
                Me.ComboBoxPrepinace.Enabled = True
                Me.ComboBoxTrzby.Enabled = True
                Me.ComboBoxVyberProSV.Enabled = True
                Me.CiselnikyComboBox.Enabled = True
                Me.IdentifikaceComboBox.Enabled = True
                Me.ZalohovaniComboBox.Enabled = True
                Me.CelkovaKontrolaDatComboBox.Enabled = True
            Else
                Me.CenikyComboBox.Enabled = False
                Me.ComboBoxKontrolaDatProUK.Enabled = False
                Me.ComboBoxLogy.Enabled = False
                Me.ComboBoxPrepinace.Enabled = False
                Me.ComboBoxTrzby.Enabled = False
                Me.ComboBoxVyberProSV.Enabled = False
                Me.CiselnikyComboBox.Enabled = False
                Me.IdentifikaceComboBox.Enabled = False
                Me.ZalohovaniComboBox.Enabled = False
                Me.ComboBoxKontrolaDatProUK.Enabled = False
                Me.CelkovaKontrolaDatComboBox.Enabled = False
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Administrace1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Try
            If IsDBNull(Me.PrijmeniTextBox.Text) Or IsNothing(Me.PrijmeniTextBox.Text) Or Me.PrijmeniTextBox.Text = "" Then
                MsgBox("V položce Příjmení nesmí být prázdná hodnota." & vbCrLf & "Záznam nebude uložen.", MsgBoxStyle.Critical, "Systémová zpráva")
                Exit Sub
            End If

            If IsDBNull(Me.LoginTextBox.Text) Or IsNothing(Me.LoginTextBox.Text) Or Me.LoginTextBox.Text = "" Then
                MsgBox("V položce Login nesmí být prázdná hodnota." & vbCrLf & "Záznam nebude uložen.", MsgBoxStyle.Critical, "Systémová zpráva")
                Exit Sub
            End If

            If IsDBNull(Me.HesloTextBox.Text) Or IsNothing(Me.HesloTextBox.Text) Or Me.HesloTextBox.Text = "" Then
                MsgBox("V položce Heslo nesmí být prázdná hodnota." & vbCrLf & "Záznam nebude uložen.", MsgBoxStyle.Critical, "Systémová zpráva")
                Exit Sub
            End If

            Me.Validate()
            Me.TblAdminBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            Cursor = Cursors.WaitCursor

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub TblAdminDataGridView_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles TblAdminDataGridView.DataError
        Try

        Catch


        End Try

    End Sub

    Private Sub ComboBoxPrepinace_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxPrepinace.SelectedIndexChanged

        Try
            Select Case Me.ComboBoxPrepinace.SelectedValue

                Case 1
                    Me.ComboBoxPrepinace.BackColor = Color.LightGreen
                Case 2
                    Me.ComboBoxPrepinace.BackColor = Color.LightPink
                Case 3
                    Me.ComboBoxPrepinace.BackColor = Color.Coral
                Case 4
                    Me.ComboBoxPrepinace.BackColor = Color.LightGreen
                Case 5
                    Me.ComboBoxPrepinace.BackColor = Color.Coral
            End Select

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ComboBoxLogy_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxLogy.SelectedIndexChanged

        Try
            Select Case Me.ComboBoxLogy.SelectedValue

                Case 1
                    Me.ComboBoxLogy.BackColor = Color.LightGreen
                Case 2
                    Me.ComboBoxLogy.BackColor = Color.LightPink
                Case 3
                    Me.ComboBoxLogy.BackColor = Color.Coral
                Case 4
                    Me.ComboBoxLogy.BackColor = Color.LightGreen
                Case 5
                    Me.ComboBoxLogy.BackColor = Color.Coral
            End Select

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ComboBoxKontrolaDatProUK_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxKontrolaDatProUK.SelectedValueChanged

        Try
            Select Case Me.ComboBoxKontrolaDatProUK.SelectedValue

                Case 1
                    Me.ComboBoxKontrolaDatProUK.BackColor = Color.LightGreen
                Case 2
                    Me.ComboBoxKontrolaDatProUK.BackColor = Color.LightPink
                Case 3
                    Me.ComboBoxKontrolaDatProUK.BackColor = Color.Coral
                Case 4
                    Me.ComboBoxKontrolaDatProUK.BackColor = Color.LightGreen
                Case 5
                    Me.ComboBoxKontrolaDatProUK.BackColor = Color.Coral
            End Select

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ComboBoxVyberProSV_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxVyberProSV.SelectedIndexChanged

        Try
            Select Case Me.ComboBoxVyberProSV.SelectedValue

                Case 1
                    Me.ComboBoxVyberProSV.BackColor = Color.LightGreen
                Case 2
                    Me.ComboBoxVyberProSV.BackColor = Color.LightPink
                Case 3
                    Me.ComboBoxVyberProSV.BackColor = Color.Coral
                Case 4
                    Me.ComboBoxVyberProSV.BackColor = Color.LightGreen
                Case 5
                    Me.ComboBoxVyberProSV.BackColor = Color.Coral
            End Select

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ComboBoxTrzby_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxTrzby.SelectedIndexChanged

        Try
            Select Case Me.ComboBoxTrzby.SelectedValue
                Case 1
                    Me.ComboBoxTrzby.BackColor = Color.LightGreen
                Case 2
                    Me.ComboBoxTrzby.BackColor = Color.LightPink
                Case 3
                    Me.ComboBoxTrzby.BackColor = Color.Coral
                Case 4
                    Me.ComboBoxTrzby.BackColor = Color.LightGreen
                Case 5
                    Me.ComboBoxTrzby.BackColor = Color.Coral
            End Select

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub JmenoTextBox_Leave(sender As Object, e As EventArgs) Handles JmenoTextBox.Leave

        Try
            ' První písmeno velké
            Dim strJmeno As String = Me.JmenoTextBox.Text
            If strJmeno <> vbNullString Then
                Me.JmenoTextBox.Text = strJmeno.Substring(0, 1).ToUpper() & strJmeno.Substring(1)
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub SubColor()
        Try
            Select Case Me.ZakaznikComboBox.SelectedValue
                Case 1
                    Me.ZakaznikComboBox.BackColor = Color.LightGreen
                Case 2
                    Me.ZakaznikComboBox.BackColor = Color.LightPink
                Case 3
                    Me.ZakaznikComboBox.BackColor = Color.Coral
                Case 4
                    Me.ZakaznikComboBox.BackColor = Color.LightGreen
                Case 5
                    Me.ZakaznikComboBox.BackColor = Color.Coral
            End Select

            Select Case Me.ObjednavkyComboBox.SelectedValue
                Case 1
                    Me.ObjednavkyComboBox.BackColor = Color.LightGreen
                Case 2
                    Me.ObjednavkyComboBox.BackColor = Color.LightPink
                Case 3
                    Me.ObjednavkyComboBox.BackColor = Color.Coral
                Case 4
                    Me.ObjednavkyComboBox.BackColor = Color.LightGreen
                Case 5
                    Me.ObjednavkyComboBox.BackColor = Color.Coral
            End Select

            Select Case Me.CiselnikyComboBox.SelectedValue
                Case 1
                    Me.CiselnikyComboBox.BackColor = Color.LightGreen
                Case 2
                    Me.CiselnikyComboBox.BackColor = Color.LightPink
                Case 3
                    Me.CiselnikyComboBox.BackColor = Color.Coral
                Case 4
                    Me.CiselnikyComboBox.BackColor = Color.LightGreen
                Case 5
                    Me.CiselnikyComboBox.BackColor = Color.Coral
            End Select

            Select Case Me.CenikyComboBox.SelectedValue
                Case 1
                    Me.CenikyComboBox.BackColor = Color.LightGreen
                Case 2
                    Me.CenikyComboBox.BackColor = Color.LightPink
                Case 3
                    Me.CenikyComboBox.BackColor = Color.Coral
                Case 4
                    Me.CenikyComboBox.BackColor = Color.LightGreen
                Case 5
                    Me.CenikyComboBox.BackColor = Color.Coral
            End Select

            Select Case Me.IdentifikaceComboBox.SelectedValue
                Case 1
                    Me.IdentifikaceComboBox.BackColor = Color.LightGreen
                Case 2
                    Me.IdentifikaceComboBox.BackColor = Color.LightPink
                Case 3
                    Me.IdentifikaceComboBox.BackColor = Color.Coral
                Case 4
                    Me.IdentifikaceComboBox.BackColor = Color.LightGreen
                Case 5
                    Me.IdentifikaceComboBox.BackColor = Color.Coral
            End Select

            Select Case Me.ZalohovaniComboBox.SelectedValue
                Case 1
                    Me.ZalohovaniComboBox.BackColor = Color.LightGreen
                Case 2
                    Me.ZalohovaniComboBox.BackColor = Color.LightPink
                Case 3
                    Me.ZalohovaniComboBox.BackColor = Color.Coral
                Case 4
                    Me.ZalohovaniComboBox.BackColor = Color.LightGreen
                Case 5
                    Me.ZalohovaniComboBox.BackColor = Color.Coral
            End Select

            Select Case Me.SluzbyComboBox.SelectedValue
                Case 1
                    Me.SluzbyComboBox.BackColor = Color.LightGreen
                Case 2
                    Me.SluzbyComboBox.BackColor = Color.LightPink
                Case 3
                    Me.SluzbyComboBox.BackColor = Color.Coral
                Case 4
                    Me.SluzbyComboBox.BackColor = Color.LightGreen
                Case 5
                    Me.SluzbyComboBox.BackColor = Color.Coral
            End Select

            Select Case Me.ComboBoxPrepinace.SelectedValue
                Case 1
                    Me.ComboBoxPrepinace.BackColor = Color.LightGreen
                Case 2
                    Me.ComboBoxPrepinace.BackColor = Color.LightPink
                Case 3
                    Me.ComboBoxPrepinace.BackColor = Color.Coral
                Case 4
                    Me.ComboBoxPrepinace.BackColor = Color.LightGreen
                Case 5
                    Me.ComboBoxPrepinace.BackColor = Color.Coral
            End Select

            Select Case Me.ComboBoxLogy.SelectedValue
                Case 1
                    Me.ComboBoxLogy.BackColor = Color.LightGreen
                Case 2
                    Me.ComboBoxLogy.BackColor = Color.LightPink
                Case 3
                    Me.ComboBoxLogy.BackColor = Color.Coral
                Case 4
                    Me.ComboBoxLogy.BackColor = Color.LightGreen
                Case 5
                    Me.ComboBoxLogy.BackColor = Color.Coral
            End Select

            Select Case Me.ComboBoxKontrolaDatProUK.SelectedValue
                Case 1
                    Me.ComboBoxKontrolaDatProUK.BackColor = Color.LightGreen
                Case 2
                    Me.ComboBoxKontrolaDatProUK.BackColor = Color.LightPink
                Case 3
                    Me.ComboBoxKontrolaDatProUK.BackColor = Color.Coral
                Case 4
                    Me.ComboBoxKontrolaDatProUK.BackColor = Color.LightGreen
                Case 5
                    Me.ComboBoxKontrolaDatProUK.BackColor = Color.Coral
            End Select

            Select Case Me.ComboBoxVyberProSV.SelectedValue
                Case 1
                    Me.ComboBoxVyberProSV.BackColor = Color.LightGreen
                Case 2
                    Me.ComboBoxVyberProSV.BackColor = Color.LightPink
                Case 3
                    Me.ComboBoxVyberProSV.BackColor = Color.Coral
                Case 4
                    Me.ComboBoxVyberProSV.BackColor = Color.LightGreen
                Case 5
                    Me.ComboBoxVyberProSV.BackColor = Color.Coral
            End Select

            Select Case Me.ComboBoxTrzby.SelectedValue
                Case 1
                    Me.ComboBoxTrzby.BackColor = Color.LightGreen
                Case 2
                    Me.ComboBoxTrzby.BackColor = Color.LightPink
                Case 3
                    Me.ComboBoxTrzby.BackColor = Color.Coral
                Case 4
                    Me.ComboBoxTrzby.BackColor = Color.LightGreen
                Case 5
                    Me.ComboBoxTrzby.BackColor = Color.Coral
            End Select

            Select Case Me.CelkovaKontrolaDatComboBox.SelectedValue
                Case 1
                    Me.CelkovaKontrolaDatComboBox.BackColor = Color.LightGreen
                Case 2
                    Me.CelkovaKontrolaDatComboBox.BackColor = Color.LightPink
                Case 3
                    Me.CelkovaKontrolaDatComboBox.BackColor = Color.Coral
                Case 4
                    Me.CelkovaKontrolaDatComboBox.BackColor = Color.LightGreen
                Case 5
                    Me.CelkovaKontrolaDatComboBox.BackColor = Color.Coral
            End Select

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub PravoAdminaCheckBox_Leave(sender As Object, e As EventArgs) Handles PravoAdminaCheckBox.Leave

        Try
            If strPravoAdmina <> Me.PravoAdminaCheckBox.Checked Then
                If MsgBox("Měníte práva administrátora." & vbCrLf & "Opravdu to chcete?", 52, "Systémová zpráva") = MsgBoxResult.No Then

                    If strPravoAdmina Then
                        Me.PravoAdminaCheckBox.Checked = vbTrue
                    Else
                        Me.PravoAdminaCheckBox.Checked = vbFalse
                    End If

                    Me.TblAdminBindingSource.EndEdit()
                    Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
                End If

                If Me.PravoAdminaCheckBox.Checked = vbTrue And Me.LiteCheckBox.Checked = vbTrue Then
                    MsgBox("Administrátor nemůže používat odlehčenou verzi programu", MsgBoxStyle.Information, "Systémová zpráva")
                    Me.LiteCheckBox.Checked = vbFalse
                    'admLite = Me.LiteCheckBox.Checked
                End If

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CelkovaKontrolaDatComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CelkovaKontrolaDatComboBox.SelectedIndexChanged

        Try
            Select Case Me.CelkovaKontrolaDatComboBox.SelectedValue
                Case 1
                    Me.CelkovaKontrolaDatComboBox.BackColor = Color.LightGreen
                Case 2
                    Me.CelkovaKontrolaDatComboBox.BackColor = Color.LightPink
                Case 3
                    Me.CelkovaKontrolaDatComboBox.BackColor = Color.Coral
                Case 4
                    Me.CelkovaKontrolaDatComboBox.BackColor = Color.LightGreen
                Case 5
                    Me.CelkovaKontrolaDatComboBox.BackColor = Color.Coral
            End Select

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub BindingNavigatorAddNewItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorAddNewItem.Click

        Try
            strNovyZaznam = True
            Me.PrijmeniTextBox.Select()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub


    Private Sub LiteCheckBox_Leave(sender As Object, e As EventArgs) Handles LiteCheckBox.Leave

        Try
            If Me.PravoAdminaCheckBox.Checked = vbTrue Then
                MsgBox("Administrátor nemůže používat odlehčenou verzi programu", MsgBoxStyle.Information, "Systémová zpráva")
                Me.LiteCheckBox.Checked = vbFalse
            Else
                'admLite = Me.LiteCheckBox.Checked
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Administrace1_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        ButtonKonec.Select()

    End Sub


End Class