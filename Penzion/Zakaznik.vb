Imports System.ComponentModel
Imports System.Globalization

Public Class Zakaznik

    Private strCloseToPrehled As Boolean = True
    Private strLoad As Boolean = False

    Private Sub TblZakaznikBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblZakaznikBindingNavigatorSaveItem.Click

        Try

            Me.Validate()
            Me.TblZakaznikBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As Exception

            MsgBox("Záznam nebyl uložen !!!" & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Private Sub Zakaznik_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Try

            Cursor = Cursors.WaitCursor

            Me.Validate()
            Me.TblZakaznikBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            ' Aktualizace záznamů v Ubytovací knize
            strID_Zakaznik = Me.IDTextBox.Text
            Call SubAktualizaceZaznamuUK(strID_Zakaznik)

            Call subCopyToDiskGoogle()

            ' Návratový kód
            strFilterObjednavek = strFilterObjednavekOld

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Zakaznik_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        Try

            ' Vynucený Konec programu
            If Control.ModifierKeys = 131072 And e.KeyCode = Keys.Delete Then
                Call SubExit()
            End If

            ' INSERT - Nová objednávka
            If e.KeyCode = Keys.Insert Then
                Me.Validate()
                Me.TblZakaznikBindingSource.EndEdit()
                Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
                Call subCopyToDiskGoogle()

                strCloseToPrehled = False
                Call NovaObjednavka()
            End If

            ' F1 - Nápověda
            If e.KeyCode = Keys.F1 Then
                My.Forms.HelpZakaznici.ShowDialog()
            End If

            ' F3 - Objednávky
            If e.KeyCode = Keys.F3 Then
                Me.Validate()
                Me.TblZakaznikBindingSource.EndEdit()
                Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

                Call subCopyToDiskGoogle()
                Cursor = Cursors.WaitCursor
                strNovaObjednavka = False
                My.Forms.Objednavka.Show()
                strCloseToPrehled = False
                Me.Close()
            End If

            ' F4 - Obsazenost
            If e.KeyCode = Keys.F4 Then
                Me.Validate()
                Me.TblZakaznikBindingSource.EndEdit()
                Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

                Call subCopyToDiskGoogle()
                Cursor = Cursors.WaitCursor
                strNovaObsazenost = False
                My.Forms.Obsazenost.Show()
                strCloseToPrehled = False
                Me.Close()
            End If

            ' F5 - Platby
            If e.KeyCode = Keys.F5 Then
                Me.Validate()
                Me.TblZakaznikBindingSource.EndEdit()
                Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

                Call subCopyToDiskGoogle()
                Cursor = Cursors.WaitCursor
                My.Forms.Platby.Show()
                strCloseToPrehled = False
                Me.Close()
            End If

            ' F6 - Hledat zákazníka
            If e.KeyCode = Keys.F6 Then
                Dim strHledat As String

                strID_Zakaznik = Me.IDTextBox.Text                  ' uloží do proměnné ID zákazníka

                strHledat = InputBox("Zadej příjmení zákazníka:", "Hledání zákazníka")

                If strHledat = vbNullString Then                    ' kontrola zadání hledaného příjmení
                    MsgBox("Nebylo zadáno příjmení nebo bylo stisknuto Storno." & vbCrLf & "Hledání je přerušeno.", , "Systémová zpráva")
                    Exit Sub
                End If

                ' Vyhledání příjmení v recordsetu
                Dim cn As New ADODB.Connection
                Dim rs As New ADODB.Recordset
                Dim strFilter As String


                cn.Open(con)
                rs.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

                ' Hledání přesného Příjmení
                strFilter = "Prijmeni Like " & "'" & strHledat & "'"
                rs.Find(strFilter)

                ' Hledání přibližného Příjmení
                If rs.EOF Then
                    rs.Close()
                    rs.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
                    strFilter = "Prijmeni Like " & "'" & strHledat & "*" & "'"
                    rs.Find(strFilter)
                End If


                If Not rs.EOF Then
                    strHledat = rs.Fields("Prijmeni").Value
                End If

                rs.Close()
                cn.Close()

                ' Vyhledání příjmení
                Dim foundindex As Integer = Me.TblZakaznikBindingSource.Find("Prijmeni", strHledat)

                If foundindex > -1 Then
                    Me.TblZakaznikBindingSource.Position = foundindex
                    strID_Zakaznik = Me.IDTextBox.Text

                    strVarovani = Me.VarovaniCheckBox.Checked

                    If strVarovani = True Then
                        Me.PrijmeniTextBox.BackColor = Color.Tomato
                        Me.PrijmeniTextBox.ForeColor = Color.Yellow
                        Me.JmenoTextBox.BackColor = Color.Tomato
                        Me.JmenoTextBox.ForeColor = Color.Yellow
                        MessageBox.Show("POZOR!" & vbCrLf & "Problémový zákazník.", "Varování", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Else
                        Me.PrijmeniTextBox.BackColor = Color.FromArgb(255, 255, 255, 128)
                        Me.PrijmeniTextBox.ForeColor = Color.Maroon
                        Me.JmenoTextBox.BackColor = Color.FromArgb(255, 255, 255, 128)
                        Me.JmenoTextBox.ForeColor = Color.Maroon
                    End If

                    Me.TblZakaznikBindingSource.Position = Me.TblZakaznikBindingSource.Find("ID", strID_Zakaznik)
                    Me.ButtonKonec.Select()

                Else
                    MessageBox.Show("Zákazník nebyl nalezen")
                End If
            End If

            ' F7 - Přehled zákazníků
            If e.KeyCode = Keys.F7 Then

                strID_Zakaznik = Me.IDTextBox.Text
                strID_ZakaznikOld = strID_Zakaznik

                My.Forms.ZakaznikPrehled.Show()
                My.Forms.ZakaznikPrehled.TblZakaznikBindingSource.Position = My.Forms.ZakaznikPrehled.TblZakaznikBindingSource.Find("ID", strID_Zakaznik)

                Me.Hide()
            End If

            ' F8 - Všechny objednávky tohoto zákazníka
            If e.KeyCode = Keys.F8 Then

                Cursor = Cursors.WaitCursor

                ' Vyhledání všech objednávek podle strID_Zakaznik
                strID_Zakaznik = Me.IDTextBox.Text

                ' Filtr objednávek
                strNovaObjednavka = False
                strFilterObjednavekOld = strFilterObjednavek
                strFilterObjednavek = "JednohoZakaznika"

                Me.Close()

            End If


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Zakaznik_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        Try

            'Call subCopyFromDiskGoogle()

            'TODO: This line of code loads data into the 'DataPenzionDataSet.regZeme' table. You can move, or remove it, as needed.
            Me.RegZemeTableAdapter.FillByZeme(Me.DataPenzionDataSet.regZeme)
            'TODO: This line of code loads data into the 'DataPenzionDataSet.tblZakaznik' table. You can move, or remove it, as needed.
            Me.TblZakaznikTableAdapter.FillBy(Me.DataPenzionDataSet.tblZakaznik)

            strCloseToPrehled = True
            strLoad = True

            Dim foundindex As Integer = Me.TblZakaznikBindingSource.Find("ID", strID_Zakaznik)

            If foundindex > -1 Then
                Me.TblZakaznikBindingSource.Position = foundindex
            Else
                '   MessageBox.Show("Zákazník nebyl nalezen")
            End If

            If strNovyZakaznik = "True" Then

                Me.Text = "Nový zákazník"

                ' První písmeno velké
                Dim strPrijmeni As String = Me.PrijmeniTextBox.Text
                If strPrijmeni <> vbNullString Then
                    Me.PrijmeniTextBox.Text = strPrijmeni.Substring(0, 1).ToUpper() & strPrijmeni.Substring(1)
                End If

                'End If

            Else

                strVarovani = Me.VarovaniCheckBox.Checked

                If strVarovani = True Then
                    Me.PrijmeniTextBox.BackColor = Color.Tomato
                    Me.PrijmeniTextBox.ForeColor = Color.Yellow
                    Me.JmenoTextBox.BackColor = Color.Tomato
                    Me.JmenoTextBox.ForeColor = Color.Yellow
                    MessageBox.Show("POZOR!" & vbCrLf & "Problémový zákazník.", "Varování", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Else
                    Me.PrijmeniTextBox.BackColor = Color.FromArgb(255, 255, 255, 128)
                    Me.PrijmeniTextBox.ForeColor = Color.Maroon
                    Me.JmenoTextBox.BackColor = Color.FromArgb(255, 255, 255, 128)
                    Me.JmenoTextBox.ForeColor = Color.Maroon
                End If

                Me.ButtonKonec.Select()

            End If

            ' Přístupová práva
            Call ZakaznikRights()

            ' Přístp k tlačítkům podle admLite
            If admLite = True Then
                Me.ButtonObsazenost.Visible = False
                Me.ButtonPlatby.Visible = False
            End If

            ' Návratový kód
            strFilterObjednavekOld = strFilterObjednavek

            If strNovaObjednavka = True Then
                ' Udržení ID Zákazníka, protože PrehledObjednavek.Hide() ho změní
                Dim strIDPom_Zak = strID_Zakaznik
                My.Forms.PrehledObjednavek.Hide()
                strID_Zakaznik = strIDPom_Zak
            End If

            ' Zobrazení Delete pro Administrátora 
            If admAdministrace = True Then Me.BindingNavigatorDeleteItem.Visible = True

            ' Skrýt AddNewItem
            Me.BindingNavigatorAddNewItem.Visible = False

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonNovaObjednavka_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonNovaObjednavka.Click

        Me.Validate()
        Me.TblZakaznikBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        Call subCopyToDiskGoogle()

        strCloseToPrehled = False

        Call NovaObjednavka()


    End Sub

    Private Sub ButtonHledatZakaznika_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonHledatZakaznika.Click

        Try
            Dim strHledat As String

            strHledat = InputBox("Zadej příjmení zákazníka:", "Hledání zákazníka")

            If strHledat = vbNullString Then                    ' kontrola zadání hledaného příjmení
                MsgBox("Nebylo zadáno příjmení nebo bylo stisknuto Storno." & vbCrLf & "Hledání je přerušeno.", , "Systémová zpráva")
                Exit Sub
            End If

            ' Vyhledání příjmení v recordsetu
            Dim cn As New ADODB.Connection
            Dim rs As New ADODB.Recordset
            Dim strFilter As String


            cn.Open(con)
            rs.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            ' Hledání přesného Příjmení
            strFilter = "Prijmeni Like " & "'" & strHledat & "'"
            rs.Find(strFilter)

            ' Hledání přibližného Příjmení
            If rs.EOF Then
                rs.Close()
                rs.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
                strFilter = "Prijmeni Like " & "'" & strHledat & "*" & "'"
                rs.Find(strFilter)
            End If


            If Not rs.EOF Then
                strHledat = rs.Fields("Prijmeni").Value
            End If

            rs.Close()
            cn.Close()

            ' Vyhledání příjmení v BindingSource
            Dim foundindex As Integer = Me.TblZakaznikBindingSource.Find("Prijmeni", strHledat)

            If foundindex > -1 Then
                Me.TblZakaznikBindingSource.Position = foundindex

                ' Změna ID Zákazníka - nepřístupná tlačítka
                Dim strID_HledanyZakaznik As Integer = Me.IDTextBox.Text
                If strID_HledanyZakaznik <> strID_Zakaznik Then
                    Me.ButtonObjednavky.Enabled = False
                    Me.ButtonObsazenost.Enabled = False
                    Me.ButtonPlatby.Enabled = False
                    strID_Zakaznik = strID_HledanyZakaznik
                    strJmenoZakaznika = Me.PrijmeniTextBox.Text & " " & Me.JmenoTextBox.Text
                Else
                    Me.ButtonObjednavky.Enabled = True
                    Me.ButtonObsazenost.Enabled = True
                    Me.ButtonPlatby.Enabled = True
                End If

                strVarovani = Me.VarovaniCheckBox.Checked

                If strVarovani = True Then
                    Me.PrijmeniTextBox.BackColor = Color.Tomato
                    Me.PrijmeniTextBox.ForeColor = Color.Yellow
                    Me.JmenoTextBox.BackColor = Color.Tomato
                    Me.JmenoTextBox.ForeColor = Color.Yellow
                    MessageBox.Show("POZOR!" & vbCrLf & "Problémový zákazník.", "Varování", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Else
                    Me.PrijmeniTextBox.BackColor = Color.FromArgb(255, 255, 255, 128)
                    Me.PrijmeniTextBox.ForeColor = Color.Maroon
                    Me.JmenoTextBox.BackColor = Color.FromArgb(255, 255, 255, 128)
                    Me.JmenoTextBox.ForeColor = Color.Maroon
                End If

                Me.ButtonKonec.Select()

            Else
                MessageBox.Show("Zákazník nebyl nalezen")
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonObjednavkyTohotoZakaznika_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonObjednavkyTohotoZakaznika.Click

        Cursor = Cursors.WaitCursor

        Try

            ' Vyhledání všech objednávek podle strID_Zakaznik
            strID_Zakaznik = Me.IDTextBox.Text
            strJmenoZakaznika = Me.PrijmeniTextBox.Text & " " & Me.JmenoTextBox.Text

            ' Návratový kód
            strFilterObjednavekOld = strFilterObjednavek
            strFilterObjednavek = "JednohoZakaznika"

            'strCloseToPrehled = True
            'Me.Close()

            strNovaObjednavka = False

            Me.Hide()
            My.Forms.PrehledObjednavek.Show()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click

        Cursor = Cursors.WaitCursor

        Me.Close()

    End Sub

    Private Sub JmenoTextBox_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles JmenoTextBox.Enter

        strOld = Me.JmenoTextBox.Text

    End Sub

    Private Sub JmenoTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles JmenoTextBox.Leave

        Try

            Me.JmenoTextBox.Text = Me.JmenoTextBox.Text.Trim

            strNew = Me.JmenoTextBox.Text

            ' První písmeno velké
            If strNew <> vbNullString Then
                strNew = strNew.Substring(0, 1).ToUpper() & strNew.Substring(1)
            End If


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub PrijmeniTextBox_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles PrijmeniTextBox.Enter

        strOld = Me.PrijmeniTextBox.Text
        strObj = ""
        strZak = Me.IDTextBox.Text

    End Sub

    Private Sub PrijmeniTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles PrijmeniTextBox.Leave

        Try

            Me.PrijmeniTextBox.Text = Me.PrijmeniTextBox.Text.Trim

            strNew = Me.PrijmeniTextBox.Text

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub FillByToolStripButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FillByToolStripButton.Click

        Try
            Me.TblZakaznikTableAdapter.FillBy(Me.DataPenzionDataSet.tblZakaznik)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub FillByZemeToolStripButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FillByZemeToolStripButton.Click

        Try
            Me.RegZemeTableAdapter.FillByZeme(Me.DataPenzionDataSet.regZeme)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub E_mailTextBox_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles E_mailTextBox.Enter

        strOld = Me.E_mailTextBox.Text

        strObj = ""
        strZak = Me.IDTextBox.Text

    End Sub

    Private Sub E_mailTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles E_mailTextBox.Leave

        Try
            Me.E_mailTextBox.Text = Me.E_mailTextBox.Text.Trim()

            strNew = Me.E_mailTextBox.Text

            ' Načtení proměnných pro logy
            strObj = ""
            strZak = strID_Zakaznik


            If strNew <> "" And Not IsDBNull(strNew) Then

                If strNovyZakaznik = "True" Then
                    Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") E-mail:  " & strNew, strObj, strZak)
                    Call subCopyToDiskGoogle()
                Else
                    If strNew <> strOld Then
                        Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") změna E-mail - z: " & strOld & "  na: " & strNew, strObj, strZak)
                        Call subCopyToDiskGoogle()
                    End If
                End If

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub PoznamkaTextBox_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles PoznamkaTextBox.Enter

        strOld = Me.PoznamkaTextBox.Text

        strObj = ""
        strZak = Me.IDTextBox.Text

    End Sub

    Private Sub PoznamkaTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles PoznamkaTextBox.Leave

        Try
            Dim strLogPoznamka As String
            strNew = Me.PoznamkaTextBox.Text

            ' Načtení proměnných pro logy
            strObj = ""
            strZak = strID_Zakaznik


            If strNew <> "" And Not IsDBNull(strNew) Then

                If strNovyZakaznik = "True" Then
                    strLogPoznamka = "ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") Poznámka: " & vbCrLf & strNew
                    If Len(strLogPoznamka) > 250 Then
                        strLogPoznamka = "ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") Poznámka:  " & vbCrLf & strNew
                        If Len(strLogPoznamka) > 250 Then
                            strLogPoznamka = "ZÁKAZNÍK (" & PrijmeniTextBox.Text & ") Poznámka - nový záznam"
                        End If
                    End If

                    Call subLog(strLogPoznamka, strObj, strZak)
                    Call subCopyToDiskGoogle()
                Else
                    If strNew <> strOld Then
                        strLogPoznamka = "ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") změna Poznámka" & vbCrLf & "- z: " & strOld & vbCrLf & "  na: " & strNew
                        If Len(strLogPoznamka) > 250 Then
                            strLogPoznamka = "ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") změna Poznámka" & vbCrLf & "  na: " & strNew
                            If Len(strLogPoznamka) > 250 Then
                                strLogPoznamka = "ZÁKAZNÍK (" & PrijmeniTextBox.Text & ") změna Poznámka - změna záznamu"
                            End If
                        End If

                        Call subLog(strLogPoznamka, strObj, strZak)
                    End If
                End If

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub DatumNarozeniTextBox_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles DatumNarozeniTextBox.Enter

        strOld = Me.DatumNarozeniTextBox.Text

        strObj = ""
        strZak = Me.IDTextBox.Text

    End Sub

    Private Sub DatumNarozeniTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DatumNarozeniTextBox.Leave

        Try

            strNew = Me.DatumNarozeniTextBox.Text

            If strNew <> "" And Not IsDBNull(strNew) Then

                Dim strDatNar As String = Me.DatumNarozeniTextBox.Text

                ' Úprava datumu narození do formátu datumu dd.MM.yyyy
                strDatNar = strDatNar.Replace("/", ".")
                If strDatNar.IndexOf(".") = 1 Then strDatNar = "0" & strDatNar
                If strDatNar.LastIndexOf(".") = 4 Then strDatNar = strDatNar.Substring(0, 3) & "0" & strDatNar.Substring(3)
                Me.DatumNarozeniTextBox.Text = strDatNar

                ' Doplnění století do roku narození
                If Len(strDatNar) < 10 Then
                    Dim strRok As Integer = strDatNar.Substring(6, 2)
                    If strRok > 35 Then
                        strDatNar = strDatNar.Substring(0, 6) & "19" & strDatNar.Substring(6, 2)
                    Else
                        strDatNar = strDatNar.Substring(0, 6) & "20" & strDatNar.Substring(6, 2)
                    End If

                    Me.DatumNarozeniTextBox.Text = strDatNar
                    strNew = Me.DatumNarozeniTextBox.Text
                End If

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try



    End Sub

    Private Sub TitulTextBox_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles TitulTextBox.Enter

        strOld = Me.TitulTextBox.Text

        strObj = ""
        strZak = Me.IDTextBox.Text

    End Sub

    Private Sub TitulTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles TitulTextBox.Leave

        Try
            strNew = Me.TitulTextBox.Text

            ' Načtení proměnných pro logy
            strObj = ""
            strZak = strID_Zakaznik


            If strNew <> "" And Not IsDBNull(strNew) Then

                If strNovyZakaznik = "True" Then
                    Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") Titul:  " & strNew, strObj, strZak)
                    Call subCopyToDiskGoogle()
                Else
                    If strNew <> strOld Then
                        Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") změna Titul - z: " & strOld & "  na: " & strNew, strObj, strZak)
                        Call subCopyToDiskGoogle()
                    End If
                End If

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CisloOPTextBox_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles CisloOPTextBox.Enter

        strOld = Me.CisloOPTextBox.Text

        strObj = ""
        strZak = Me.IDTextBox.Text

    End Sub

    Private Sub CisloOPTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles CisloOPTextBox.Leave

        Try

            strNew = Me.CisloOPTextBox.Text

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonPrehled_Click(sender As System.Object, e As System.EventArgs) Handles ButtonPrehled.Click

        Try
            strID_Zakaznik = Me.IDTextBox.Text

            strID_ZakaznikOld = strID_Zakaznik

            My.Forms.ZakaznikPrehled.Show()
            My.Forms.ZakaznikPrehled.TblZakaznikBindingSource.Position = My.Forms.ZakaznikPrehled.TblZakaznikBindingSource.Find("ID", strID_Zakaznik)

            ' Posun DGV, aby vybraný řádek nebyl skrytý
            Dim strPocetRadku As String = My.Forms.ZakaznikPrehled.TblZakaznikDataGridView.Rows.Count
            Dim strPosun As Integer = 0

            If My.Forms.ZakaznikPrehled.TblZakaznikBindingSource.Position < strPocetRadku - 11 Then
                My.Forms.ZakaznikPrehled.TblZakaznikBindingSource.Position = My.Forms.ZakaznikPrehled.TblZakaznikBindingSource.Position + 10
                My.Forms.ZakaznikPrehled.TblZakaznikBindingSource.Position = My.Forms.ZakaznikPrehled.TblZakaznikBindingSource.Position - 10
            Else
                strPosun = (strPocetRadku - 1) - My.Forms.ZakaznikPrehled.TblZakaznikBindingSource.Position
                My.Forms.ZakaznikPrehled.TblZakaznikBindingSource.Position = My.Forms.ZakaznikPrehled.TblZakaznikBindingSource.Position + strPosun
                My.Forms.ZakaznikPrehled.TblZakaznikBindingSource.Position = My.Forms.ZakaznikPrehled.TblZakaznikBindingSource.Position - strPosun
            End If

            Me.Hide()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub BindingNavigatorAddNewItem_Click(sender As Object, e As System.EventArgs) Handles BindingNavigatorAddNewItem.Click

        Try

            strNovyZakaznik = "True"
            'Me.ButtonNovaObjednavka.Enabled = False
            Me.Text = "Nový zákazník"
            'Me.VarovaniCheckBox.CheckState = False


            Call subLog("ZÁKAZNÍK : Nový zákazník", "", "")
            Call subCopyToDiskGoogle()
            Me.PrijmeniTextBox.Focus()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub NovaObjednavka()

        Try
            Cursor = Cursors.WaitCursor

            ' Vytvoření nové objednávky
            Dim strDatum As Date
            Dim cn As New ADODB.Connection
            Dim rs As New ADODB.Recordset

            cn.Open(con)
            rs.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            strDatum = Today

            rs.AddNew()
            rs.Fields("ID_Zakaznik").Value = Me.IDTextBox.Text
            rs.Fields("DatumOd").Value = strDatum
            rs.Fields("DatumDo").Value = strDatum
            rs.Fields("VyberProUbytKnihu").Value = True
            rs.Update()

            'Zjištění ID Objednávky a ID Zákazníka
            strID_Objednavka = rs.Fields("ID").Value
            strID_Zakaznik = Me.IDTextBox.Text

            rs.Close()
            cn.Close()


            ' Načtení proměnných pro logy
            strObj = ""
            strZak = strID_Zakaznik

            Call subLog("OBJEDNÁVKA (" & Me.PrijmeniTextBox.Text & " " & Me.JmenoTextBox.Text & ") NOVÁ OBJEDNÁVKA", strObj, strZak)
            Call subCopyToDiskGoogle()

            strNovaObjednavka = True

            My.Forms.Objednavka.Show()
            Me.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub DeleteZaznam()

        Try
            ' Vyhledání záznamu v recordsetu
            Dim cn As New ADODB.Connection
            Dim rs As New ADODB.Recordset
            Dim strFilter As String

            cn.Open(con)
            rs.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "ID=" & strID_NewZakaznik
            rs.Filter = strFilter

            If Not rs.BOF And Not rs.EOF Then
                rs.Delete()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub PSC_MaskedTextBox_Leave(sender As Object, e As System.EventArgs) Handles PSC_MaskedTextBox.Leave

        Try
            Dim strMyPSC As String = Trim(Me.PSC_MaskedTextBox.Text)

            If strMyPSC = Nothing Then
                Me.PSC_MaskedTextBox.Text = ""
            End If

            If FncPSC(Me.PSC_MaskedTextBox.Text) = "" Then
                'Me.MestoTextBox.Text = ""
            Else
                Me.MestoTextBox.Text = FncPSC(Me.PSC_MaskedTextBox.Text)
            End If

            strNew = strMyPSC

            ' Načtení proměnných pro logy
            strObj = ""
            strZak = strID_Zakaznik

            If strNew <> "" And Not IsDBNull(strNew) Then

                If strNovyZakaznik = "True" Then
                    Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") PSČ:  " & strNew, strObj, strZak)
                    Call subCopyToDiskGoogle()
                Else
                    If strNew <> strOld Then
                        Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") změna PSČ - z: " & strOld & "  na: " & strNew, strObj, strZak)
                        Call subCopyToDiskGoogle()
                    End If
                End If

            End If


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub UliceTextBox_Leave(sender As Object, e As System.EventArgs) Handles UliceTextBox.Leave

        Try

            strNew = Me.UliceTextBox.Text

            ' Načtení proměnných pro logy
            strObj = ""
            strZak = strID_Zakaznik

            If strNew <> "" And Not IsDBNull(strNew) Then

                If strNovyZakaznik = "True" Then
                    Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") Ulice:  " & strNew, strObj, strZak)
                    Call subCopyToDiskGoogle()
                Else
                    If strNew <> strOld Then
                        Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") změna Ulice - z: " & strOld & "  na: " & strNew, strObj, strZak)
                        Call subCopyToDiskGoogle()
                    End If
                End If

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub MestoTextBox_Leave(sender As Object, e As System.EventArgs) Handles MestoTextBox.Leave

        Try
            Dim strMesto = Me.MestoTextBox.Text

            If FncMesto(strMesto) = "" Then
                Me.MestoTextBox.Text = strMesto
                Me.PSC_MaskedTextBox.Text = ""
            Else
                Me.PSC_MaskedTextBox.Text = FncMesto(Me.MestoTextBox.Text)
            End If

            strNew = strMesto

            ' Načtení proměnných pro logy
            strObj = ""
            strZak = strID_Zakaznik


            If strNew <> "" And Not IsDBNull(strNew) Then

                If strNovyZakaznik = "True" Then
                    Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") Město:  " & strNew, strObj, strZak)
                    Call subCopyToDiskGoogle()
                Else
                    If strNew <> strOld Then
                        Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") změna Město - z: " & strOld & "  na: " & strNew, strObj, strZak)
                        Call subCopyToDiskGoogle()
                    End If
                End If

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Zeme_ComboBox_Leave(sender As Object, e As System.EventArgs) Handles Zeme_ComboBox.Leave

        Try

            strNew = Me.Zeme_ComboBox.Text

            ' Načtení proměnných pro logy
            strObj = ""
            strZak = strID_Zakaznik

            If strNew <> "" And Not IsDBNull(strNew) Then

                If strNovyZakaznik = "True" Then
                    Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") Země: " & strNew, strObj, strZak)
                    Call subCopyToDiskGoogle()
                Else
                    If strNew <> strOld Then
                        Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") změna Země - z: " & strOld & " na: " & strNew, strObj, strZak)
                        Call subCopyToDiskGoogle()
                    End If
                End If

            End If


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Zakaznik_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        Try
            If strCloseToPrehled = True Then
                Cursor = Cursors.WaitCursor

                strID_Zakaznik = Me.IDTextBox.Text
                strJmenoZakaznika = Me.PrijmeniTextBox.Text & " " & Me.JmenoTextBox.Text
                strNovaObjednavka = False

                If strRezimOpravyChybKontrolyDat = False Then
                    My.Forms.PrehledObjednavek.Show()
                Else
                    My.Forms.KontrolaDatCelkova.Show()
                End If

            End If

            ' Zobrazení návratového kódu
            Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub BindingNavigatorMoveNextItem_MouseUp(sender As Object, e As MouseEventArgs) Handles BindingNavigatorMoveNextItem.MouseUp

        Try
            strID_Zakaznik = Me.IDTextBox.Text

            strVarovani = Me.VarovaniCheckBox.Checked

            If strVarovani = True Then
                Me.PrijmeniTextBox.BackColor = Color.Tomato
                Me.PrijmeniTextBox.ForeColor = Color.Yellow
                Me.JmenoTextBox.BackColor = Color.Tomato
                Me.JmenoTextBox.ForeColor = Color.Yellow
                MessageBox.Show("POZOR!" & vbCrLf & "Problémový zákazník.", "Varování", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Me.PrijmeniTextBox.BackColor = Color.FromArgb(255, 255, 255, 128)
                Me.PrijmeniTextBox.ForeColor = Color.Maroon
                Me.JmenoTextBox.BackColor = Color.FromArgb(255, 255, 255, 128)
                Me.JmenoTextBox.ForeColor = Color.Maroon
            End If

            'Me.TblZakaznikBindingSource.Position = Me.TblZakaznikBindingSource.Find("ID", strID_Zakaznik)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub BindingNavigatorMovePreviousItem_MouseUp(sender As Object, e As MouseEventArgs) Handles BindingNavigatorMovePreviousItem.MouseUp

        Try
            strID_Zakaznik = Me.IDTextBox.Text

            strVarovani = Me.VarovaniCheckBox.Checked

            If strVarovani = True Then
                Me.PrijmeniTextBox.BackColor = Color.Tomato
                Me.PrijmeniTextBox.ForeColor = Color.Yellow
                Me.JmenoTextBox.BackColor = Color.Tomato
                Me.JmenoTextBox.ForeColor = Color.Yellow
                MessageBox.Show("POZOR!" & vbCrLf & "Problémový zákazník.", "Varování", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Me.PrijmeniTextBox.BackColor = Color.FromArgb(255, 255, 255, 128)
                Me.PrijmeniTextBox.ForeColor = Color.Maroon
                Me.JmenoTextBox.BackColor = Color.FromArgb(255, 255, 255, 128)
                Me.JmenoTextBox.ForeColor = Color.Maroon
            End If

            'Me.TblZakaznikBindingSource.Position = Me.TblZakaznikBindingSource.Find("ID", strID_Zakaznik)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub BindingNavigatorMoveFirstItem_MouseUp(sender As Object, e As MouseEventArgs) Handles BindingNavigatorMoveFirstItem.MouseUp

        Try
            strID_Zakaznik = Me.IDTextBox.Text

            strVarovani = Me.VarovaniCheckBox.Checked

            If strVarovani = True Then
                Me.PrijmeniTextBox.BackColor = Color.Tomato
                Me.PrijmeniTextBox.ForeColor = Color.Yellow
                Me.JmenoTextBox.BackColor = Color.Tomato
                Me.JmenoTextBox.ForeColor = Color.Yellow
                MessageBox.Show("POZOR!" & vbCrLf & "Problémový zákazník.", "Varování", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Me.PrijmeniTextBox.BackColor = Color.FromArgb(255, 255, 255, 128)
                Me.PrijmeniTextBox.ForeColor = Color.Maroon
                Me.JmenoTextBox.BackColor = Color.FromArgb(255, 255, 255, 128)
                Me.JmenoTextBox.ForeColor = Color.Maroon
            End If

            'Me.TblZakaznikBindingSource.Position = Me.TblZakaznikBindingSource.Find("ID", strID_Zakaznik)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub BindingNavigatorMoveLastItem_MouseUp(sender As Object, e As MouseEventArgs) Handles BindingNavigatorMoveLastItem.MouseUp

        Try
            strID_Zakaznik = Me.IDTextBox.Text

            strVarovani = Me.VarovaniCheckBox.Checked

            If strVarovani = True Then
                Me.PrijmeniTextBox.BackColor = Color.Tomato
                Me.PrijmeniTextBox.ForeColor = Color.Yellow
                Me.JmenoTextBox.BackColor = Color.Tomato
                Me.JmenoTextBox.ForeColor = Color.Yellow
                MessageBox.Show("POZOR!" & vbCrLf & "Problémový zákazník.", "Varování", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Me.PrijmeniTextBox.BackColor = Color.FromArgb(255, 255, 255, 128)
                Me.PrijmeniTextBox.ForeColor = Color.Maroon
                Me.JmenoTextBox.BackColor = Color.FromArgb(255, 255, 255, 128)
                Me.JmenoTextBox.ForeColor = Color.Maroon
            End If

            'Me.TblZakaznikBindingSource.Position = Me.TblZakaznikBindingSource.Find("ID", strID_Zakaznik)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonObjednavky_Click(sender As Object, e As EventArgs) Handles ButtonObjednavky.Click

        Try
            Me.Validate()
            Me.TblZakaznikBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            Call subCopyToDiskGoogle()

            strCloseToPrehled = False

            Cursor = Cursors.WaitCursor

            strNovaObjednavka = False

            My.Forms.Objednavka.Show()
            Me.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonObsazenost_Click(sender As Object, e As EventArgs) Handles ButtonObsazenost.Click

        Try
            Me.Validate()
            Me.TblZakaznikBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            Call subCopyToDiskGoogle()

            strCloseToPrehled = False

            Cursor = Cursors.WaitCursor
            strNovaObsazenost = False
            My.Forms.Obsazenost.Show()

            Me.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonPlatby_Click(sender As Object, e As EventArgs) Handles ButtonPlatby.Click

        Try
            Me.Validate()
            Me.TblZakaznikBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            Call subCopyToDiskGoogle()

            strCloseToPrehled = False

            Cursor = Cursors.WaitCursor
            My.Forms.Platby.Show()

            Me.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub VarovaniCheckBox_Click(sender As Object, e As EventArgs) Handles VarovaniCheckBox.Click

        Try

            ' Načtení proměnných pro logy
            strObj = ""
            strZak = strID_Zakaznik

            strVarovani = Me.VarovaniCheckBox.Checked

            Dim strJmenoLog As String = Me.PrijmeniTextBox.Text
            If Me.JmenoTextBox.Text <> "" Then strJmenoLog = strJmenoLog & " " & Me.JmenoTextBox.Text

            If strVarovani = True Then
                Call subLog("ZÁKAZNÍK (" & strJmenoLog & ") NASTAVENO Problémový zákazník", strObj, strZak)
                Call subCopyToDiskGoogle()
            Else
                Call subLog("ZÁKAZNÍK (" & strJmenoLog & ") ZRUŠENO nastavení Problémový zákazník", strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub MestoTextBox_Enter(sender As Object, e As EventArgs) Handles MestoTextBox.Enter

        strOld = Me.MestoTextBox.Text

        strObj = ""
        strZak = Me.IDTextBox.Text
        'End If

    End Sub

    Private Sub PSC_MaskedTextBox_Enter(sender As Object, e As EventArgs) Handles PSC_MaskedTextBox.Enter

        strOld = Me.PSC_MaskedTextBox.Text

        strObj = ""
        strZak = Me.IDTextBox.Text

    End Sub

    Private Sub UliceTextBox_Enter(sender As Object, e As EventArgs) Handles UliceTextBox.Enter

        strOld = Me.UliceTextBox.Text

        strObj = ""
        strZak = Me.IDTextBox.Text

    End Sub

    Private Sub Zeme_ComboBox_Enter(sender As Object, e As EventArgs) Handles Zeme_ComboBox.Enter

        strOld = Me.Zeme_ComboBox.Text

        strObj = ""
        strZak = Me.IDTextBox.Text

    End Sub

    Private Sub Zakaznik_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged

        If Me.Visible = True Then

            ' Zákazník se otvírá

            ' Zobrazení návratového kódu
            Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        Else

            ' Zákazník se zavírá


            ' Zobrazení návratového kódu
            Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End If

    End Sub

    Private Sub Telefon1TextBox_Enter(sender As Object, e As EventArgs) Handles Telefon1TextBox.Enter

        strOld = Me.Telefon1TextBox.Text

        strObj = ""
        strZak = Me.IDTextBox.Text

    End Sub

    Private Sub Telefon1TextBox_Leave(sender As Object, e As EventArgs) Handles Telefon1TextBox.Leave

        Try

            strNew = Me.Telefon1TextBox.Text

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Telefon2TextBox_Enter(sender As Object, e As EventArgs) Handles Telefon2TextBox.Enter

        strOld = Me.Telefon2TextBox.Text

        strObj = ""
        strZak = Me.IDTextBox.Text

    End Sub

    Private Sub Telefon2TextBox_Leave(sender As Object, e As EventArgs) Handles Telefon2TextBox.Leave

        Try

            strNew = Me.Telefon2TextBox.Text

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Telefon1TextBox_Validating(sender As Object, e As CancelEventArgs) Handles Telefon1TextBox.Validating

        ' Odstranění počátečních a koncových mezer
        Me.Telefon1TextBox.Text = Me.Telefon1TextBox.Text.Trim
        ' Odstranění mezer uvnitř textu
        Me.Telefon1TextBox.Text = Me.Telefon1TextBox.Text.Replace(" ", "")

        ' Chyba když je číslo menší než 9 znaků 
        If Telefon1TextBox.Text.Length > 0 AndAlso Telefon1TextBox.Text.Length < 9 Then
            MsgBox("Špatně zadaný telefon.", MsgBoxStyle.Critical, "Systémová zpráva")
            Telefon1TextBox.Select()
            Exit Sub
        End If

        ' Ověření, zda je zadáno číslo
        Try
            Dim PomocnyString As String = Telefon1TextBox.Text
            Dim PomocneCislo As Long = 0

            If PomocnyString.Length = 13 Then
                PomocnyString = PomocnyString.Substring(1)
            End If

            If PomocnyString.Length = 9 Or PomocnyString.Length = 12 Then
                PomocneCislo = Long.Parse(PomocnyString)
            End If


            ' Vložení mezer do telefonního čísla
            Dim strPocetZnaku As Integer
            strPocetZnaku = Me.Telefon1TextBox.Text.Length
            Select Case strPocetZnaku
                Case 9
                    Me.Telefon1TextBox.Text = Me.Telefon1TextBox.Text.Substring(0, 3) & " " & Me.Telefon1TextBox.Text.Substring(3, 3) & " " & Me.Telefon1TextBox.Text.Substring(6, 3)
                    strNew = Me.Telefon1TextBox.Text
                Case 13
                    Me.Telefon1TextBox.Text = Me.Telefon1TextBox.Text.Substring(0, 4) & " " & Me.Telefon1TextBox.Text.Substring(4, 3) & " " & Me.Telefon1TextBox.Text.Substring(7, 3) & " " & Me.Telefon1TextBox.Text.Substring(10, 3)
                    strNew = Me.Telefon1TextBox.Text
                Case Else
                    If strPocetZnaku > 0 Then MsgBox("Zkontroluj, zda je správeně zapsáno telefonní číslo.", MsgBoxStyle.Critical, "Systémová zpráva")
            End Select


        Catch ex As Exception
            MsgBox("V položce Telefon musí být číslo.", MsgBoxStyle.Critical, "Systémová zpráva")
            Telefon1TextBox.Select()
            Exit Sub
        End Try


    End Sub

    Private Sub Telefon2TextBox_Validating(sender As Object, e As CancelEventArgs) Handles Telefon2TextBox.Validating

        ' Odstranění počátečních a koncových mezer
        Me.Telefon2TextBox.Text = Me.Telefon2TextBox.Text.Trim
        ' Odstranění mezer uvnitř textu
        Me.Telefon2TextBox.Text = Me.Telefon2TextBox.Text.Replace(" ", "")

        ' Chyba když je číslo menší než 9 znaků 
        If Telefon2TextBox.Text.Length > 0 AndAlso Telefon2TextBox.Text.Length < 9 Then
            MsgBox("Špatně zadaný telefon.", MsgBoxStyle.Critical, "Systémová zpráva")
            Telefon2TextBox.Select()
            Exit Sub
        End If

        ' Ověření, zda je zadáno číslo
        Try
            Dim PomocnyString As String = Telefon2TextBox.Text
            Dim PomocneCislo As Long = 0

            If PomocnyString.Length = 13 Then
                PomocnyString = PomocnyString.Substring(1)
            End If

            If PomocnyString.Length = 9 Or PomocnyString.Length = 12 Then
                PomocneCislo = Long.Parse(PomocnyString)
            End If

            ' Vložení mezer do telefonního čísla
            Dim strPocetZnaku As Integer
            strPocetZnaku = Me.Telefon2TextBox.Text.Length
            Select Case strPocetZnaku
                Case 9
                    Me.Telefon2TextBox.Text = Me.Telefon2TextBox.Text.Substring(0, 3) & " " & Me.Telefon2TextBox.Text.Substring(3, 3) & " " & Me.Telefon2TextBox.Text.Substring(6, 3)
                    strNew = Me.Telefon2TextBox.Text
                Case 13
                    Me.Telefon2TextBox.Text = Me.Telefon2TextBox.Text.Substring(0, 4) & " " & Me.Telefon2TextBox.Text.Substring(4, 3) & " " & Me.Telefon2TextBox.Text.Substring(7, 3) & " " & Me.Telefon2TextBox.Text.Substring(10, 3)
                    strNew = Me.Telefon2TextBox.Text
                Case Else
                    If strPocetZnaku > 0 Then MsgBox("Zkontroluj, zda je správeně zapsáno telefonní číslo.", MsgBoxStyle.Critical, "Systémová zpráva")
            End Select

        Catch ex As Exception
            MsgBox("V položce Telefon musí být číslo.", MsgBoxStyle.Critical, "Systémová zpráva")
            Telefon2TextBox.Select()
            Exit Sub
        End Try


    End Sub

    Private Sub Telefon1TextBox_Validated(sender As Object, e As EventArgs) Handles Telefon1TextBox.Validated

        ' Načtení proměnných pro logy
        strObj = ""
        strZak = strID_Zakaznik

        strNew = Me.Telefon1TextBox.Text

        If strNew <> "" And Not IsDBNull(strNew) Then

            If strNovyZakaznik = "True" Then
                Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") Telefon 1 - " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            Else
                If strNew <> strOld Then
                    Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") změna Telefon 1 - z: " & strOld & " - na: " & strNew, strObj, strZak)
                    Call subCopyToDiskGoogle()
                End If
            End If

        End If

    End Sub

    Private Sub Telefon2TextBox_Validated(sender As Object, e As EventArgs) Handles Telefon2TextBox.Validated

        ' Načtení proměnných pro logy
        strObj = ""
        strZak = strID_Zakaznik

        strNew = Me.Telefon2TextBox.Text

        If strNew <> "" And Not IsDBNull(strNew) Then

            If strNovyZakaznik = "True" Then
                Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") Telefon 2 - " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            Else
                If strNew <> strOld Then
                    Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") změna Telefon 2 - z: " & strOld & " - na: " & strNew, strObj, strZak)
                    Call subCopyToDiskGoogle()
                End If
            End If

        End If

    End Sub

    Private Function JePlatneDatum(Vstup As String) As Boolean

        Dim Datum As DateTime
        Return DateTime.TryParseExact(Vstup, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, Datum)

    End Function

    Private Sub DatumNarozeniTextBox_Validating(sender As Object, e As CancelEventArgs) Handles DatumNarozeniTextBox.Validating

        If IsDBNull(Me.DatumNarozeniTextBox.Text) Or Me.DatumNarozeniTextBox.Text = "" Then

            ' nic

        Else

            If Not JePlatneDatum(DatumNarozeniTextBox.Text) Then
                MessageBox.Show("Zadej platné datum ve formátu dd.MM.yyyy.")
                e.Cancel = True
            End If

        End If

    End Sub

    Private Sub PrijmeniTextBox_Validating(sender As Object, e As CancelEventArgs) Handles PrijmeniTextBox.Validating

        Try

            If IsDBNull(Me.PrijmeniTextBox.Text) Or Me.PrijmeniTextBox.Text = "" Then
                MsgBox("Příjmení musí být vyplněno!", MsgBoxStyle.Critical, "Systémová zpráva")
                e.Cancel = True
            End If

            ' První písmeno velké
            Dim strPrijmeni As String = Me.PrijmeniTextBox.Text
            If strPrijmeni <> vbNullString Then
                Me.PrijmeniTextBox.Text = strPrijmeni.Substring(0, 1).ToUpper() & strPrijmeni.Substring(1)
            End If

            ' Příjmení bez diakriiky
            Me.PrijmeniNoDiaTextBox.Text = RemoveDiacritic(Me.PrijmeniTextBox.Text)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub JmenoTextBox_Validating(sender As Object, e As CancelEventArgs) Handles JmenoTextBox.Validating

        Try
            ' První písmeno velké
            Dim strJmeno As String = Me.JmenoTextBox.Text
            If strJmeno <> vbNullString Then
                Me.JmenoTextBox.Text = strJmeno.Substring(0, 1).ToUpper() & strJmeno.Substring(1)
            End If


            ' První písmeno velké
            If strNew <> vbNullString Then
                strNew = strNew.Substring(0, 1).ToUpper() & strNew.Substring(1)
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub UliceTextBox_Validating(sender As Object, e As CancelEventArgs) Handles UliceTextBox.Validating

        ' První písmeno velké
        Dim strUlice As String = Me.UliceTextBox.Text
        If strUlice <> vbNullString Then
            Me.UliceTextBox.Text = strUlice.Substring(0, 1).ToUpper() & strUlice.Substring(1)
        End If

    End Sub

    Private Sub MestoTextBox_Validating(sender As Object, e As CancelEventArgs) Handles MestoTextBox.Validating

        ' První písmeno velké
        Dim strMesto As String = Me.MestoTextBox.Text
        If strMesto <> vbNullString Then
            Me.MestoTextBox.Text = strMesto.Substring(0, 1).ToUpper() & strMesto.Substring(1)
        End If

    End Sub

    Private Sub PrijmeniTextBox_Validated(sender As Object, e As EventArgs) Handles PrijmeniTextBox.Validated

        Try

            ' Zápis do logů
            If strNew <> "" And Not IsDBNull(strNew) Then

                If strNovyZakaznik = True Then
                    'strJmenoLog = strNew
                    Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & ") - NOVÝ ZÁKAZNÍK - Příjmení:  " & strNew, strObj, strZak)
                    Call subCopyToDiskGoogle()
                Else
                    ' Načtení proměnných a jména pro logy
                    strObj = ""
                    strZak = strID_Zakaznik
                    'StrJmenoLog=fncJmenoZakaznika(strZak)

                    If strNew <> strOld Then
                        Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & ") změna Příjmení - z: " & strOld & "  na: " & strNew, strObj, strZak)
                        Call subCopyToDiskGoogle()
                    End If
                End If

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub JmenoTextBox_Validated(sender As Object, e As EventArgs) Handles JmenoTextBox.Validated

        Try

            'Načtení proměnných pro logy
            strObj = ""
            strZak = strID_Zakaznik


            If strNew <> "" And Not IsDBNull(strNew) Then

                If strNovyZakaznik = "True" Then
                    Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & ") - NOVÝ ZÁKAZNÍK - Jméno:  " & strNew, strObj, strZak)
                    Call subCopyToDiskGoogle()
                Else
                    If strNew <> strOld Then
                        Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & ") změna Jméno - z: " & strOld & "  na: " & strNew, strObj, strZak)
                        Call subCopyToDiskGoogle()
                    End If
                End If

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try


    End Sub

    Private Sub DatumNarozeniTextBox_Validated(sender As Object, e As EventArgs) Handles DatumNarozeniTextBox.Validated

        Try

            If strNew <> "" And Not IsDBNull(strNew) Then

                ' Načtení proměnných pro logy
                strObj = ""
                strZak = strID_Zakaznik


                If strNovyZakaznik = "True" Then
                    Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") Datum narození:  " & strNew, strObj, strZak)
                    Call subCopyToDiskGoogle()
                Else
                    If strNew <> strOld Then
                        Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") změna Datum narození - z: " & strOld & "  na: " & strNew, strObj, strZak)
                        Call subCopyToDiskGoogle()
                    End If
                End If

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CisloOPTextBox_Validated(sender As Object, e As EventArgs) Handles CisloOPTextBox.Validated


        ' Načtení proměnných pro logy
        strObj = ""
        strZak = strID_Zakaznik


        If strNew <> "" And Not IsDBNull(strNew) Then

            If strNovyZakaznik = "True" Then
                Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") Číslo OP:  " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            Else
                If strNew <> strOld Then
                    Call subLog("ZÁKAZNÍK (" & Me.PrijmeniTextBox.Text & Me.JmenoTextBox.Text & ") změna Číslo OP - z: " & strOld & "  na: " & strNew, strObj, strZak)
                    Call subCopyToDiskGoogle()
                End If
            End If

        End If

    End Sub

    Private Sub VarovaniCheckBox_CheckedChanged(sender As Object, e As EventArgs) Handles VarovaniCheckBox.CheckedChanged

        If Me.VarovaniCheckBox.Checked = True Then
            Me.PrijmeniTextBox.BackColor = Color.Tomato
            Me.PrijmeniTextBox.ForeColor = Color.Yellow
            Me.JmenoTextBox.BackColor = Color.Tomato
            Me.JmenoTextBox.ForeColor = Color.Yellow
            'MessageBox.Show("POZOR!" & vbCrLf & "Problémový zákazník.", "Varování", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Else
            Me.PrijmeniTextBox.BackColor = Color.FromArgb(255, 255, 255, 128)
            Me.PrijmeniTextBox.ForeColor = Color.Maroon
            Me.JmenoTextBox.BackColor = Color.FromArgb(255, 255, 255, 128)
            Me.JmenoTextBox.ForeColor = Color.Maroon
        End If

    End Sub


    Private Sub Zakaznik_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub


End Class