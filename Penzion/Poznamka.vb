Public Class Poznamka

    Private Sub TblObjednavkaBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblObjednavkaBindingNavigatorSaveItem.Click
        Dim strCaption As String = "Poznamka_TblObjednavkaBindingNavigatorSaveItem_Click"

        Try
            Me.Validate()
            Me.TblObjednavkaBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As Exception
            Dim strMessageError As String = ex.Message
            MessageBox.Show(strMessageError, strCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub Poznamka_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim strCaption As String = "Poznamka_Load"

        Try

            If strPismo > 0 Then
                ZmenLabel(Me, strPismo)
                MakeExcludedControlsExplicit(Me)
                Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
                ApplyFontToForm(Me, appFont)
            End If

            'Call subCopyFromDiskGoogle()
            'TODO: This line of code loads data into the 'DataPenzionDataSet.tblObjednavka' table. You can move, or remove it, as needed.
            Me.TblObjednavkaTableAdapter.Fill(Me.DataPenzionDataSet.tblObjednavka)

            Me.TblObjednavkaBindingSource.Position = Me.TblObjednavkaBindingSource.Find("ID", strID_Objednavka)

            ' Přístupová práva
            Call PoznamkaRights()

            Me.Text = "Doplňující informace   (" & strJmenoLog & ")"

            Me.PoznamkaTextBox.SelectedText = Nothing

        Catch ex As Exception
            Dim strMessageError As String = ex.Message
            MessageBox.Show(strMessageError, strCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub ButtonKonec_Click(sender As System.Object, e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub Poznamka_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Try
            'If My.Forms.Objednavka.Visible = False Then

            Cursor = Cursors.WaitCursor

            Dim strLogPoznamka As String
            Dim strRadekPomocna As Integer

            strRadekPomocna = strRadekPrehled


            Me.Validate()
            Me.TblObjednavkaBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            strNew = Me.PoznamkaTextBox.Text

            If strNew <> strOld Then
                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                StrJmenoLog=fncJmenoZakaznika(strZak)

                strLogPoznamka = "OBJEDNÁVKA (" & strJmenoLog & "): změna Poznámka" & vbCrLf & " - z: " & strOld & vbCrLf & " - na: " & strNew

                If Len(strLogPoznamka) > 250 Then
                    strLogPoznamka = Strings.Left(strLogPoznamka, 249)
                End If

                Call subLog(strLogPoznamka, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

            If strPoznamkaClose = "Prehled" Then
                My.Forms.PrehledObjednavek.Show()
            Else
                My.Forms.Objednavka.Show()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Poznamka_FormClosing")

        End Try

    End Sub

    Private Sub Poznamka_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        ' Test zda je Poznámka otevřena z Přehledu objednávek nebo z Objednávek

        'Dim strResult As Boolean = False

        'For Each f As Form In My.Application.OpenForms
        '    If f.Name = "PrehledObjednavek" Then

        '        ' Skok na stejné ID objednávky
        '        strResult = True
        '        Dim foundindex As Integer = My.Forms.PrehledObjednavek.QryObjednavkaBindingSource.Find("ID", strID_Objednavka)

        '        If foundindex > -1 And My.Forms.PrehledObjednavek.QryObjednavkaDataGridView.Rows.Count > 0 Then
        '            My.Forms.PrehledObjednavek.QryObjednavkaBindingSource.Position = foundindex
        '            My.Forms.PrehledObjednavek.QryObjednavkaDataGridView.CurrentCell = My.Forms.PrehledObjednavek.QryObjednavkaDataGridView(0, foundindex)
        '            'My.Forms.PrehledObjednavek.QryObjednavkaDataGridView.FirstDisplayedScrollingRowIndex = My.Forms.PrehledObjednavek.QryObjednavkaDataGridView.CurrentCell.RowIndex
        '        Else
        '            If My.Forms.PrehledObjednavek.QryObjednavkaDataGridView.Rows.Count > 0 Then
        '                My.Forms.PrehledObjednavek.QryObjednavkaDataGridView.CurrentCell = My.Forms.PrehledObjednavek.QryObjednavkaDataGridView(0, 0)
        '            End If
        '        End If

        '        Exit For
        '    Else
        '        strResult = False
        '        My.Forms.Objednavka.ButtonKonec.Select()
        '        My.Forms.Objednavka.Refresh()
        '    End If
        'Next



    End Sub

    Private Sub Poznamka_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub


End Class