Imports System.ComponentModel
Imports System.Globalization
Imports System.Math


Public Class Platby

    Private zobrazujeZpravu As Boolean = False
    Private strCloseToPrehled As Boolean = True

    Private Sub TblPlatbyZaUbytovaniSouhrnBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblPlatbyZaUbytovaniSouhrnBindingNavigatorSaveItem.Click

        'Uložení dat
        Call SavePlatby()

    End Sub

    Private Sub Platby_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        Try

            strNovaObjednavka = False
            strNovaObsazenost = False
            strNovaPlatba = False

            If strCloseToPrehled = True Then

                If strRezimOpravyChybKontrolyDat = False Then
                    My.Forms.PrehledObjednavek.Show()
                Else
                    My.Forms.KontrolaDatCelkova.Show()
                End If

            End If

            Cursor = Cursors.WaitCursor

            ' Zobrazení návratového kódu
            Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Platby_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            If strCenaZaDum = True And IDComboBoxBudova.Text = "" Then
                MsgBox("Je nutno vybrat budovu.", MsgBoxStyle.Critical, "Systémová zpráva")
                e.Cancel = True
                Me.IDComboBoxBudova.Select()
            End If

            'If TextBoxCenik.Text = "" And strPlatneCeniky = True Then
            If strZaplaceno = False Then
                If strID_Ceniku = 0 And strPlatneCeniky = True Then
                    MsgBox("Je nutno vybrat ceník.", MsgBoxStyle.Critical, "Systémová zpráva")
                    e.Cancel = True
                End If
            End If

            'Uložení dat
            Call SavePlatby()
            Call subCopyToDiskGoogle()

            'strNovaObjednavka = "False"

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Platby_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        Try

            ' Vynucený Konec programu
            If Control.ModifierKeys = 131072 And e.KeyCode = Keys.Delete Then
                Call SubExit()
            End If

            ' F1 - Nápověda
            If e.KeyCode = Keys.F1 Then
                My.Forms.HelpPlatby.ShowDialog()
            End If

            ' F2 - Zákazník
            If e.KeyCode = Keys.F2 Then
                My.Forms.Zakaznik.Show()
                strCloseToPrehled = False
                Me.Close()
            End If

            ' F3 - Objednávka
            If e.KeyCode = Keys.F3 Then
                My.Forms.Objednavka.Show()
                strCloseToPrehled = False
                Me.Close()
            End If

            ' F4 - Obsazenost
            If e.KeyCode = Keys.F4 Then
                My.Forms.Obsazenost.Show()
                strCloseToPrehled = False
                Me.Close()
            End If

            ' F5 - Nastavit Zaplaceno
            If e.KeyCode = Keys.F5 Then
                If admObjednavka = 1 Then
                    Call SubNastavitZaplaceno()
                Else
                    MsgBox("Neplatná volba", MsgBoxStyle.Exclamation, "Systémová zpráva")
                End If
            End If

            ' F11 - Tisk
            If e.KeyCode = Keys.F11 Then

                'Call subWriteBackKod("Q")
                Call subTiskUctu()
                My.Forms.Pomocny.Show()
                My.Forms.Pomocny.Hide()
                My.Forms.PrintUcty.Show()
                My.Forms.PrintUcty.Text = "Tisk účtu"
                strCloseToPrehled = False
                Me.Close()

            End If

            'If e.KeyCode = Keys.Enter Then
            '    'Private myActiveControl As Control
            '    'As String = Me.myActiveControl

            '    If Me.Select = Me.ButtonKonec Then

            '    End If

            '    'If myActiveControl = 53 Then
            '    '    MsgBox("ANO")
            '    'End If

            '    Me.SelectNextControl(Me.ActiveControl, True, True, True, True)
            '        e.SuppressKeyPress = True
            '        e.Handled = True
            '    End If

            ' Vytvoření dokumentu pro tisk Platba.txt
            If e.Alt And e.KeyCode = Keys.T Then
                Call subTiskPlatba()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Platby_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            If strPismo > 0 Then
                ZmenLabel(Me, strPismo)
                MakeExcludedControlsExplicit(Me)
                Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
                ApplyFontToForm(Me, appFont)
            End If

            ' Nastavení proměnných pro logování
            strObj = strID_Objednavka
            strZak = strID_Zakaznik

            Me.ID_ObjTextBox.Text = strObj
            Me.ID_ZakTextBox.Text = strZak

            strJmenoLog = fncJmenoZakaznika(strZak)

            strCloseToPrehled = True

            'Call subCopyFromDiskGoogle()

            'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.regCenikyUbytovani'. Můžete jej přesunout nebo jej odstranit podle potřeby.
            Me.RegCenikyUbytovaniTableAdapter.Fill(Me.DataPenzionDataSet.regCenikyUbytovani)

            'TODO: This line of code loads data into the 'DataPenzionDataSet.regBudovy' table. You can move, or remove it, as needed.
            Me.RegBudovyTableAdapter.Fill(Me.DataPenzionDataSet.regBudovy)
            'TODO: This line of code loads data into the 'DataPenzionDataSet.regPlacenoKomu' table. You can move, or remove it, as needed.
            Me.RegPlacenoKomuTableAdapter.Fill(Me.DataPenzionDataSet.regPlacenoKomu)
            'TODO: This line of code loads data into the 'DataPenzionDataSet.regZpusobUhrady' table. You can move, or remove it, as needed.
            Me.RegZpusobUhradyTableAdapter.Fill(Me.DataPenzionDataSet.regZpusobUhrady)
            'TODO: This line of code loads data into the 'DataPenzionDataSet.tblPlatbyZaUbytovaniSouhrn' table. You can move, or remove it, as needed.
            Me.TblPlatbyZaUbytovaniSouhrnTableAdapter.Fill(Me.DataPenzionDataSet.tblPlatbyZaUbytovaniSouhrn)

            ' Zjistí zda existuje záznam podle čísla objednávky

            Dim foundIndex As Integer = TblPlatbyZaUbytovaniSouhrnBindingSource.Find("ID_Obj", strID_Objednavka)

            If foundIndex = -1 Then
                Me.PlatneCenikyCheckBox.Visible = True
                Me.CenaZaDumCheckBox.Visible = True
                Me.JednotnaCenaCheckBox.Visible = True
                Me.ZaplacenoCheckBox.Visible = True

                Me.PlatneCenikyCheckBox.Checked = True
                Me.JednotnaCenaCheckBox.Checked = False
                Me.CenaZaDumCheckBox.Checked = False
                Me.ZaplacenoCheckBox.Checked = False

                strID_Ceniku = 0
            Else
                Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Position = Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Find("ID_Obj", strID_Objednavka)

                If Not IsDBNull(Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Current("ID_Cenik")) Then
                    strID_Ceniku = Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Current("ID_Cenik")
                Else
                    strID_Ceniku = 0
                End If

            End If

            ' Test zda zaplaceno

            If Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Current("Zaplaceno") = True Then
                strZaplaceno = True
            Else
                strZaplaceno = False
            End If



            ' Načtení pomocných proměnných = zobrazení - načtení hodnot - skrytí
            ''''''''''''''''''''''''''''''''''''''''''''''''
            Me.PlatneCenikyCheckBox.Visible = True
            Me.CenaZaDumCheckBox.Visible = True
            Me.JednotnaCenaCheckBox.Visible = True
            Me.ZaplacenoCheckBox.Visible = True

            If Me.PlatneCenikyCheckBox.Checked = True Then
                strPlatneCeniky = True
            Else
                strPlatneCeniky = False
            End If

            If Me.JednotnaCenaCheckBox.Checked = True Then
                strJednotnaCena = True
            Else
                strJednotnaCena = False
            End If

            If Me.CenaZaDumCheckBox.Checked = True Then
                strCenaZaDum = True
            Else
                strCenaZaDum = False
            End If

            Me.PlatneCenikyCheckBox.Visible = False
            Me.CenaZaDumCheckBox.Visible = False
            Me.JednotnaCenaCheckBox.Visible = False
            Me.ZaplacenoCheckBox.Visible = False


            ' Jméno zákazníka
            Me.TextBoxZakaznik.Text = strZakaznik

            ' Doplnění proměnných
            Dim cn As New ADODB.Connection

            Dim rsObj As New ADODB.Recordset
            Dim strFilter As String

            cn.Open(con)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "ID=" & strID_Objednavka
            rsObj.Filter = strFilter

            Me.TextBoxPocetNoci.Text = rsObj.Fields("PocetNoci").Value
            Me.TextBoxDospeli.Text = rsObj.Fields("Dospeli").Value
            Me.TextBoxDeti_6_15.Text = rsObj.Fields("Deti_6_15").Value
            Me.TextBoxDeti_2_6.Text = rsObj.Fields("Deti_2_6").Value
            Me.TextBoxDeti_0_2.Text = rsObj.Fields("Deti_0_2").Value
            Me.TextBoxPes.Text = rsObj.Fields("PesPocet").Value


            If Me.Platba_CelkemTextBox.Text > 0 And Not IsDBNull(Me.Platba_CelkemTextBox.Text) And Me.Platba_CelkemTextBox.Text <> "" Then
                strPlatbaCelkem = Me.Platba_CelkemTextBox.Text
            Else
                strPlatbaCelkem = 0
            End If

            ' Přepočet plateb
            'If IsDBNull(Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Current("ID_Cenik")) Then
            '    Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Current("ID_Cenik") = 0
            'End If

            'strID_Ceniku = Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Current("ID_Cenik")

            Me.Refresh()

            ' Výběr ceníku (v roce 2013 to nějak blblo)
            If strZaplaceno = False Then
                If strID_Ceniku = 0 And strPlatneCeniky = True Then
                    strCenikyVyber = False
                    My.Forms.CenikyVyber.ShowDialog()
                    Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Current("ID_Cenik") = strID_Ceniku
                End If

                Call subPlatby()

            End If

            ' Znovunačtení hodnot

            'TODO: This line of code loads data into the 'DataPenzionDataSet.tblPlatbyZaUbytovaniSouhrn' table. You can move, or remove it, as needed.
            Me.TblPlatbyZaUbytovaniSouhrnTableAdapter.Fill(Me.DataPenzionDataSet.tblPlatbyZaUbytovaniSouhrn)

            ' Vyhledání záznamu podle čísla objednávky
            Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Position = Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Find("ID_Obj", strID_Objednavka)

            Me.Refresh()

            ''''''''''''''''''''''''''''''
            ' Když ZAPLACENO
            ''''''''''''''''''''''''''''''
            Call SubZaplaceno()

            ' Nastaví provádění ověření (validace) u všech prvků
            Me.CausesValidation = True

            ' Nastavení textu v popisu metody výpočtu
            If strPlatneCeniky = True Then
                Me.TextBoxMetodaVypoctu.Text = "Cena vypočtena dle platného ceníku."
                Me.IDComboBoxBudova.Visible = False
                Me.LabelBudova.Visible = False
                Me.ButtonPlatbyPoPokojich.Visible = True
                Me.TextBoxCenik.Visible = True
                Me.Label9.Visible = True
                Me.ButtonZmenaCeniku.Visible = True
            End If

            If strJednotnaCena = True Then
                Me.TextBoxMetodaVypoctu.Text = "Cena vypočtena dle stanovené jednotné ceny."
                Me.IDComboBoxBudova.Visible = False
                Me.LabelBudova.Visible = False
                Me.ButtonPlatbyPoPokojich.Visible = True
                Me.TextBoxCenik.Visible = False
                Me.Label9.Visible = False
                Me.ButtonZmenaCeniku.Visible = False
            End If

            If strCenaZaDum = True Then
                Me.TextBoxMetodaVypoctu.Text = "Cena vypočtena dle ceny stanovené za celý dům."
                Me.IDComboBoxBudova.Visible = True
                Me.LabelBudova.Visible = True
                Me.ButtonPlatbyPoPokojich.Visible = False
                Me.TextBoxCenik.Visible = False
                Me.Label9.Visible = False
                Me.ButtonZmenaCeniku.Visible = False
            End If

            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' Kontrola regCenikyJednotnaCena a vymazání nulových řádků
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            Dim rsJedCen As New ADODB.Recordset
            rsJedCen.Open("regCenikyJednotnaCena", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "ID_Obj=" & strID_Objednavka
            rsJedCen.Filter = strFilter

            Do While Not rsJedCen.EOF
                If rsJedCen.Fields("Dospeli_bezK").Value = 0 And rsJedCen.Fields("Dospeli_sK").Value = 0 And rsJedCen.Fields("Dite_6_15_bezK").Value = 0 And rsJedCen.Fields("Dite_6_15_sK").Value = 0 And rsJedCen.Fields("Dite_2_6_bezK").Value = 0 And rsJedCen.Fields("Dite_2_6_sK").Value = 0 And rsJedCen.Fields("Dite_0_2_bezK").Value = 0 And rsJedCen.Fields("Dite_0_2_sK").Value = 0 And rsJedCen.Fields("Pes").Value = 0 And rsJedCen.Fields("Pristylka").Value = 0 Then
                    rsJedCen.Delete()
                End If
                rsJedCen.MoveNext()
            Loop

            rsJedCen.Close()
            rsObj.Close()
            cn.Close()


            ' Přístupová práva
            Call PlatbyRights()

            ' Naplnění položky Ceník
            Me.RegCenikyUbytovaniBindingSource.Position = Me.RegCenikyUbytovaniBindingSource.Find("ID", strID_Ceniku)
            Me.TextBoxCenik.Text = Me.RegCenikyUbytovaniBindingSource.Current("Popis")


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub ButtonPlatbyPoPokojich_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonPlatbyPoPokojich.Click

        Try

            strCloseToPrehled = False
            'Call subWriteBackKod("Q")
            My.Forms.PlatbyPoPokojich.Show()

            Me.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub SlevaKčTextBox_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles SlevaKčTextBox.Enter

        strOld = Me.SlevaKčTextBox.Text
        strObj = strID_Objednavka
        strZak = strID_Zakaznik


    End Sub


    Private Sub Sleva_TextBox_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles Sleva_TextBox.Enter

        strOld = Me.Sleva_TextBox.Text
        strObj = strID_Objednavka
        strZak = strID_Zakaznik

    End Sub

    Private Sub Sleva_TextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles Sleva_TextBox.Leave

        Try
            strNew = Me.Sleva_TextBox.Text

            'If Me.SlevaKčTextBox.Text = 0 Or strOld <> strNew And strNew <> 0 Then
            If strOld <> strNew Then
                Me.SlevaKčTextBox.Text = Me.Sleva_TextBox.Text * Me.Platba_CelkemTextBox.Text / 100
                Me.SlevaKčTextBox.Text = FormatNumber(Me.SlevaKčTextBox.Text, 0)
            Else
                'Me.SlevaKčTextBox.Text = 0
            End If

            If IsDBNull(Me.SlevaKčTextBox.Text) Then
                Me.SlevaKčTextBox.Text = 0
            End If

            If IsDBNull(Me.Sleva_TextBox.Text) Then
                Me.Sleva_TextBox.Text = 0
            End If

            Call SavePlatby()

            ' Přepočet plateb
            strID_Ceniku = Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Current("ID_Cenik")
            If strID_Ceniku = 0 And strPlatneCeniky = True Then
                My.Forms.CenikyVyber.ShowDialog()
                Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Current("ID_Cenik") = strID_Ceniku
            End If

            Call subPlatby()


            'TODO: This line of code loads data into the 'DataPenzionDataSet.tblPlatbyZaUbytovaniSouhrn' table. You can move, or remove it, as needed.
            Me.TblPlatbyZaUbytovaniSouhrnTableAdapter.Fill(Me.DataPenzionDataSet.tblPlatbyZaUbytovaniSouhrn)
            ' Vyhledání záznamu podle čísla objednávky
            Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Position = Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Find("ID_Obj", strID_Objednavka)


            If strNew <> strOld Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)

                Call subLog("PLATBY (" & strJmenoLog & ") změna Sleva % - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Sleva_TextBox_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Sleva_TextBox.Validated

        Try

            If Me.Sleva_TextBox.Text < 0 Or Me.Sleva_TextBox.Text > 100 Then
                MsgBox("Procento slevy musí být v rozmezí 0-100 %", MsgBoxStyle.Exclamation, "Chyba v položce")
                Me.Sleva_TextBox.Select()
                Exit Sub
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonJednotnaCena_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonJednotnaCena.Click

        Try
            strPlatneCeniky = False
            strJednotnaCena = True
            strCenaZaDum = False


            Me.PlatneCenikyCheckBox.Visible = True
            Me.CenaZaDumCheckBox.Visible = True
            Me.JednotnaCenaCheckBox.Visible = True
            Me.ZaplacenoCheckBox.Visible = True

            Me.PlatneCenikyCheckBox.Checked = False
            Me.JednotnaCenaCheckBox.Checked = True
            Me.CenaZaDumCheckBox.Checked = False

            Me.PlatneCenikyCheckBox.Visible = False
            Me.CenaZaDumCheckBox.Visible = False
            Me.JednotnaCenaCheckBox.Visible = False
            Me.ZaplacenoCheckBox.Visible = False


            Call SavePlatby()

            If strJednotnaCena = True Then
                Me.TextBoxMetodaVypoctu.Text = "Cena vypočtena dle stanovené jednotné ceny."
                Me.IDComboBoxBudova.Visible = False
                Me.LabelBudova.Visible = False
                Me.Platba_CelkemTextBox.ReadOnly = True
                Me.Platba_CelkemTextBox.BackColor = Color.Empty
                Me.TextBoxCenik.Visible = False
                Me.Label9.Visible = False
                Me.ButtonZmenaCeniku.Visible = False
            End If

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            strJmenoLog = fncJmenoZakaznika(strZak)

            If strJednotnaCena = True Then
                Call subLog("PLATBY (" & strJmenoLog & ") - Nastavení jednotné ceny", strObj, strZak)
                Call subCopyToDiskGoogle()
            Else
                Call subLog("PLATBY (" & strJmenoLog & ") - Nastavení jednotné ceny ukončeno", strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

            Call SubTlacitkaPristup()

            'Call subWriteBackKod("Q")
            My.Forms.JednotnaCenaUbytovani.Show()
            strCloseToPrehled = False
            Me.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub SlevaKčTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles SlevaKčTextBox.Leave

        Try
            strNew = Me.SlevaKčTextBox.Text

            'If Me.Sleva_TextBox.Text = 0 Or strOld <> strNew And strNew <> 0 Then
            If strOld <> strNew Then
                Me.Sleva_TextBox.Text = Me.SlevaKčTextBox.Text * 100 / Me.Platba_CelkemTextBox.Text
                'Me.Sleva_TextBox.Text = FormatNumber(Me.Sleva_TextBox.Text, 2)
            Else
                'Me.Sleva_TextBox.Text = 0
            End If

            If IsDBNull(Me.SlevaKčTextBox.Text) Then
                Me.SlevaKčTextBox.Text = 0
            End If

            If IsDBNull(Me.Sleva_TextBox.Text) Then
                Me.Sleva_TextBox.Text = 0
            End If

            Call SavePlatby()

            ' Přepočet plateb
            strID_Ceniku = Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Current("ID_Cenik")
            If strID_Ceniku = 0 And strPlatneCeniky = True Then
                My.Forms.CenikyVyber.ShowDialog()
                Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Current("ID_Cenik") = strID_Ceniku
            End If

            Call subPlatby()


            'TODO: This line of code loads data into the 'DataPenzionDataSet.tblPlatbyZaUbytovaniSouhrn' table. You can move, or remove it, as needed.
            Me.TblPlatbyZaUbytovaniSouhrnTableAdapter.Fill(Me.DataPenzionDataSet.tblPlatbyZaUbytovaniSouhrn)
            ' Vyhledání záznamu podle čísla objednávky
            Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Position = Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Find("ID_Obj", strID_Objednavka)

            If strNew <> strOld Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)

                Call subLog("PLATBY (" & strJmenoLog & ") změna Sleva Kč - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub DatumSplatnostiTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles DatumSplatnostiTextBox.DoubleClick

        Try
            If admObjednavka = 1 Then
                Me.DatumSplatnostiTextBox.Text = DateAdd(DateInterval.Day, 14, Now.Date)
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub DatumSplatnostiTextBox_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles DatumSplatnostiTextBox.Enter

        Try
            strOld = Me.DatumSplatnostiTextBox.Text
            strObj = strID_Objednavka
            strZak = strID_Zakaznik


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub DatumSplatnostiTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DatumSplatnostiTextBox.Leave

        Try
            strNew = Me.DatumSplatnostiTextBox.Text

            If IsDBNull(strNew) Or strNew = "" Then
                strNew = "?"
                Me.DatumSplatnostiTextBox.Text = "?"
            End If

            If strNew <> strOld And strNew <> "?" Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)

                Call subLog("PLATBY (" & strJmenoLog & ") změna Datum splatnosti - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub DatumVystaveniTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles DatumVystaveniTextBox.DoubleClick

        Try
            If admObjednavka = 1 Then
                Me.DatumVystaveniTextBox.Text = Now.Date
                Call SubSplatnostFaktury()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub DatumVystaveniTextBox_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles DatumVystaveniTextBox.Enter

        Try
            strOld = Me.DatumVystaveniTextBox.Text
            strObj = strID_Objednavka
            strZak = strID_Zakaznik


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub DatumVystaveniTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DatumVystaveniTextBox.Leave

        Try

            'Dim d As Date
            'If Me.DatumVystaveniTextBox.Text <> "" And Me.DatumVystaveniTextBox.Text <> "?" Then
            '    If JePlatneDatum(Me.DatumVystaveniTextBox.Text, d) = False Then

            '        MsgBox("Není zadáno platné datum vystavení faktury.", MsgBoxStyle.Exclamation, "Chyba v položce")
            '        Me.DatumVystaveniTextBox.Select()

            '        Exit Sub
            '    End If
            'End If


            strNew = Me.DatumVystaveniTextBox.Text

            If IsDBNull(strNew) Or strNew = "" Then
                strNew = "?"
                Me.DatumVystaveniTextBox.Text = "?"
            End If

            'Call SubSplatnostFaktury()

            If strNew <> strOld And strNew <> "?" Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)

                Call subLog("PLATBY (" & strJmenoLog & ") změna Datum vystavení - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub DatumZaplaceniTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles DatumZaplaceniTextBox.DoubleClick

        Try
            If admObjednavka = 1 Then
                Me.DatumZaplaceniTextBox.Text = Now.Date
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub DatumZaplaceniTextBox_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles DatumZaplaceniTextBox.Enter

        Try
            strOld = Me.DatumZaplaceniTextBox.Text
            strObj = strID_Objednavka
            strZak = strID_Zakaznik


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub DatumZaplaceniTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DatumZaplaceniTextBox.Leave

        Try
            strNew = Me.DatumZaplaceniTextBox.Text

            If IsDBNull(strNew) Or strNew = "" Then
                strNew = "?"
                Me.DatumZaplaceniTextBox.Text = "?"
            End If

            If strNew <> strOld And strNew <> "?" Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)

                Call subLog("PLATBY (" & strJmenoLog & ") změna Datum zaplacení - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CisloFakturyTextBox_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles CisloFakturyTextBox.Enter

        Try
            strOld = Me.CisloFakturyTextBox.Text
            strObj = strID_Objednavka
            strZak = strID_Zakaznik


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CisloFakturyTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles CisloFakturyTextBox.Leave

        Try
            strNew = Me.CisloFakturyTextBox.Text

            If IsDBNull(strNew) Or strNew = "" Then
                strNew = "0"
                Me.CisloFakturyTextBox.Text = "0"
            End If

            If strNew <> strOld And strNew <> "0" Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)

                Call subLog("PLATBY (" & strJmenoLog & ") změna Číslo faktury - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ID_PlacenoKomuComboBox_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles ID_PlacenoKomuComboBox.Enter

        Try
            strOld = Me.ID_PlacenoKomuComboBox.Text
            strObj = strID_Objednavka
            strZak = strID_Zakaznik


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ID_PlacenoKomuComboBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles ID_PlacenoKomuComboBox.Leave

        Try
            strNew = Me.ID_PlacenoKomuComboBox.Text

            If strNew <> strOld Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)

                Call subLog("PLATBY (" & strJmenoLog & ") změna Placeno komu - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ID_ZpusobUhradyComboBox_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles ID_ZpusobUhradyComboBox.Enter

        Try
            strOld = Me.ID_ZpusobUhradyComboBox.Text
            strObj = strID_Objednavka
            strZak = strID_Zakaznik


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ID_ZpusobUhradyComboBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles ID_ZpusobUhradyComboBox.Leave

        Try
            strNew = Me.ID_ZpusobUhradyComboBox.Text

            If strNew <> strOld Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)

                Call subLog("PLATBY (" & strJmenoLog & ") změna Způsob úhrady - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Platba_CelkemTextBox_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles Platba_CelkemTextBox.Enter

        Try
            strOld = Me.Platba_CelkemTextBox.Text
            strObj = strID_Objednavka
            strZak = strID_Zakaznik


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Platba_CelkemTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles Platba_CelkemTextBox.Leave

        Try
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' Přepočet, když je zatrženo Cena za dům a není Zaplaceno
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            If strZaplaceno = False Then
                'If strCenaZaDum = True Then
                '    strPlatbaCelkem = Me.Platba_CelkemTextBox.Text
                'End If

                strPlatbaCelkem = Me.Platba_CelkemTextBox.Text

                Call SavePlatby()

                ' Přepočet plateb
                strID_Ceniku = Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Current("ID_Cenik")
                If strID_Ceniku = 0 And strPlatneCeniky = True Then
                    My.Forms.CenikyVyber.ShowDialog()
                    Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Current("ID_Cenik") = strID_Ceniku
                End If

                Call subPlatby()


                'TODO: This line of code loads data into the 'DataPenzionDataSet.tblPlatbyZaUbytovaniSouhrn' table. You can move, or remove it, as needed.
                Me.TblPlatbyZaUbytovaniSouhrnTableAdapter.Fill(Me.DataPenzionDataSet.tblPlatbyZaUbytovaniSouhrn)
                ' Vyhledání záznamu podle čísla objednávky
                Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Position = Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Find("ID_Obj", strID_Objednavka)

            End If

            strNew = Me.Platba_CelkemTextBox.Text

            If strNew <> strOld Then

                ' Načtení proměnných a jména pro logy
                strObj = strID_Objednavka
                strZak = strID_Zakaznik
                strJmenoLog = fncJmenoZakaznika(strZak)

                Call subLog("PLATBY (" & strJmenoLog & ") změna Platba celkem - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

            If strCenaZaDum = True And Me.IDComboBoxBudova.Text = "" Then
                Me.IDComboBoxBudova.Select()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonCenaZaDum_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonCenaZaDum.Click

        Try
            strPlatneCeniky = False
            strJednotnaCena = False
            strCenaZaDum = True


            Me.PlatneCenikyCheckBox.Visible = True
            Me.CenaZaDumCheckBox.Visible = True
            Me.JednotnaCenaCheckBox.Visible = True
            Me.ZaplacenoCheckBox.Visible = True

            Me.PlatneCenikyCheckBox.Checked = False
            Me.JednotnaCenaCheckBox.Checked = False
            Me.CenaZaDumCheckBox.Checked = True

            Me.PlatneCenikyCheckBox.Visible = False
            Me.CenaZaDumCheckBox.Visible = False
            Me.JednotnaCenaCheckBox.Visible = False
            Me.ZaplacenoCheckBox.Visible = False

            Call SavePlatby()

            If strCenaZaDum = True Then
                Me.TextBoxMetodaVypoctu.Text = "Cena vypočtena dle ceny stanovené za celý dům."
                Me.IDComboBoxBudova.Visible = True
                Me.IDComboBoxBudova.Enabled = True
                Me.LabelBudova.Visible = True
                Me.Platba_CelkemTextBox.Text = 0
                strPlatbaCelkem = 0
                Me.Platba_CelkemTextBox.ReadOnly = False
                Me.Platba_CelkemTextBox.BackColor = Color.LightGreen
                Me.Platba_CelkemTextBox.Select()
                Me.TextBoxCenik.Visible = False
                Me.Label9.Visible = False
                Me.ButtonZmenaCeniku.Visible = False
            Else
                Me.IDComboBoxBudova.Visible = False
                Me.IDComboBoxBudova.Enabled = False
                Me.LabelBudova.Visible = False

                Me.Platba_CelkemTextBox.ReadOnly = True
                Me.Platba_CelkemTextBox.BackColor = Color.Empty
            End If

            ' Přepočet plateb

            Call subPlatby()


            'TODO: This line of code loads data into the 'DataPenzionDataSet.tblPlatbyZaUbytovaniSouhrn' table. You can move, or remove it, as needed.
            Me.TblPlatbyZaUbytovaniSouhrnTableAdapter.Fill(Me.DataPenzionDataSet.tblPlatbyZaUbytovaniSouhrn)
            ' Vyhledání záznamu podle čísla objednávky
            Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Position = Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Find("ID_Obj", strID_Objednavka)

            Call SubTlacitkaPristup()

            Call PlatbyRights()

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            strJmenoLog = fncJmenoZakaznika(strZak)

            If strCenaZaDum = True Then
                Call subLog("PLATBY (" & strJmenoLog & ") - Cena za dům zapnuto", strObj, strZak)
                Call subCopyToDiskGoogle()
            Else
                Call subLog("PLATBY (" & strJmenoLog & ") - Cena za dům vypnuto", strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub SavePlatby()

        Try

            Me.Validate()
            Me.TblPlatbyZaUbytovaniSouhrnBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            'If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As Exception
            'Debug.WriteLine(ex.ToString())
            'MessageBox.Show("Chyba při ukládání: " & ex.Message)
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub SubNastavitZaplaceno()

        Try

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            strJmenoLog = fncJmenoZakaznika(strZak)

            ''''''''''''''''''''''''''''''''''''''
            ' Změna položky ZAPLACENO
            ''''''''''''''''''''''''''''''''''''''
            If strZaplaceno = False Then
                strZaplaceno = True
                Me.ZaplacenoCheckBox.Visible = True
                Me.ZaplacenoCheckBox.Checked = True
                Me.ZaplacenoCheckBox.Visible = False

            Else
                strZaplaceno = False
                Me.ZaplacenoCheckBox.Visible = True
                Me.ZaplacenoCheckBox.Checked = False
                Me.ZaplacenoCheckBox.Visible = False

            End If

            ' Zápis do logů
            If strZaplaceno = True Then
                strOld = "FALSE"
                strNew = "TRUE"

                Call subLog("PLATBY (" & strJmenoLog & ") nastavení ZAPLACENO - zamknutí záznamu", strObj, strZak)
                Call subCopyToDiskGoogle()
            Else
                strOld = "TRUE"
                strNew = "FALSE"

                Call subLog("PLATBY (" & strJmenoLog & ") zrušení ZAPLACENO - odemknutí záznamu", strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

            ''Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Current("Zaplaceno") = strZaplaceno

            ' Kontrola práv
            Call PlatbyRights()

            ' Nastavení Enable tlačítek
            Call SubZaplaceno()

            ' Uložení dat
            Call SavePlatby()

            ' ''''''''''''''''''''''''''''''''''''''
            ' Zapsání do tblObjednavka
            ' ''''''''''''''''''''''''''''''''''''''
            Dim cn As New ADODB.Connection
            Dim rsObj As New ADODB.Recordset
            Dim strFilter As String

            cn.Open(con)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            strFilter = "ID=" & strID_Objednavka
            rsObj.Filter = strFilter

            rsObj.Fields("Zaplaceno").Value = strZaplaceno

            rsObj.Update()
            rsObj.Close()
            cn.Close()


            ' Uložení dat
            Call SavePlatby()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonCenaDleCeniku_Click(sender As System.Object, e As System.EventArgs) Handles ButtonCenaDleCeniku.Click

        Try
            strPlatneCeniky = True
            strJednotnaCena = False
            strCenaZaDum = False

            Me.PlatneCenikyCheckBox.Visible = True
            Me.CenaZaDumCheckBox.Visible = True
            Me.JednotnaCenaCheckBox.Visible = True
            Me.ZaplacenoCheckBox.Visible = True

            Me.PlatneCenikyCheckBox.Checked = True
            Me.JednotnaCenaCheckBox.Checked = False
            Me.CenaZaDumCheckBox.Checked = False

            Me.PlatneCenikyCheckBox.Visible = False
            Me.CenaZaDumCheckBox.Visible = False
            Me.JednotnaCenaCheckBox.Visible = False
            Me.ZaplacenoCheckBox.Visible = False

            Call SavePlatby()

            If strPlatneCeniky = True Then
                Me.TextBoxMetodaVypoctu.Text = "Cena vypočtena dle platného ceníku."
                Me.IDComboBoxBudova.Visible = False
                Me.LabelBudova.Visible = False
                Me.Platba_CelkemTextBox.ReadOnly = True
                Me.Platba_CelkemTextBox.BackColor = Color.Empty
                Me.TextBoxCenik.Visible = True
                Me.Label9.Visible = True
                Me.ButtonZmenaCeniku.Visible = True
            End If

            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' Kontrola regCenikyJednotnaCena a vymazání případných řádků k této objednávce
            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            Dim cn As New ADODB.Connection
            Dim rsJedCen As New ADODB.Recordset

            Dim strFilter As String

            cn.Open(con)
            rsJedCen.Open("regCenikyJednotnaCena", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "ID_Obj=" & strID_Objednavka
            rsJedCen.Filter = strFilter

            Do While Not rsJedCen.EOF
                rsJedCen.Delete()
                rsJedCen.MoveNext()
            Loop

            rsJedCen.Close()
            cn.Close()


            ' Přepočet plateb

            Call subPlatby()


            'TODO: This line of code loads data into the 'DataPenzionDataSet.tblPlatbyZaUbytovaniSouhrn' table. You can move, or remove it, as needed.
            Me.TblPlatbyZaUbytovaniSouhrnTableAdapter.Fill(Me.DataPenzionDataSet.tblPlatbyZaUbytovaniSouhrn)

            ' Vyhledání záznamu podle čísla objednávky
            Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Position = Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Find("ID_Obj", strID_Objednavka)


            Call SubTlacitkaPristup()

            Call PlatbyRights()

            Me.ButtonKonec.Focus()

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            strJmenoLog = fncJmenoZakaznika(strZak)

            If strPlatneCeniky = True Then
                Call subLog("PLATBY (" & strJmenoLog & ") - Cena dle ceníku zapnuto", strObj, strZak)
                Call subCopyToDiskGoogle()
            Else
                Call subLog("PLATBY (" & strJmenoLog & ") - Cena dle ceníku vypnuto", strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ID_ZpusobUhradyComboBox_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles ID_ZpusobUhradyComboBox.SelectedIndexChanged

        Try
            If Me.ID_ZpusobUhradyComboBox.Text.Contains("faktur") = True Or Me.ID_ZpusobUhradyComboBox.Text.Contains("Faktur") = True Then
                Me.CisloFakturyTextBox.Focus()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonTisk_Click(sender As System.Object, e As System.EventArgs) Handles ButtonTisk.Click

        Try
            Call subTiskUctu()
            My.Forms.Pomocny.Show()
            My.Forms.Pomocny.Hide()

            My.Forms.PrintUcty.Show()
            My.Forms.PrintUcty.Text = "Tisk účtu"
            strCloseToPrehled = False
            Me.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ID_ZpusobUhradyComboBox_TextChanged(sender As Object, e As EventArgs) Handles ID_ZpusobUhradyComboBox.TextChanged

        Try

            ' Test zda zaplaceno
            If Me.ZaplacenoCheckBox.Checked = True Then
                strZaplaceno = True
            Else
                strZaplaceno = False
            End If

            If (Me.ID_ZpusobUhradyComboBox.Text.Contains("faktur") = True Or Me.ID_ZpusobUhradyComboBox.Text.Contains("Faktur") = True) And strZaplaceno = False Then
                Me.CisloFakturyTextBox.Enabled = True
                Me.DatumVystaveniTextBox.Enabled = True
                Me.DatumSplatnostiTextBox.Enabled = True
            Else
                Me.CisloFakturyTextBox.Enabled = False
                Me.DatumVystaveniTextBox.Enabled = False
                Me.DatumSplatnostiTextBox.Enabled = False
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub SubZaplaceno()

        Try
            If strZaplaceno = True Then
                Me.Text = "Platby (záznam uzamčen)"

                ' vycentrování umístění položky
                Dim strFormSirka As Integer = Me.Width
                Dim strPolozkaSirka As Integer = Me.LabelZaplaceno.Size.Width
                Dim strX As Integer = strFormSirka / 2 - strPolozkaSirka / 2
                Dim strY As Integer = Me.LabelZaplaceno.Location.Y
                Me.LabelZaplaceno.Location = New Point(strX, strY)

                Me.LabelZaplaceno.Visible = True

                Me.ButtonZaplaceno.Text = "Zrušit ZAPLACENO (F5)"
                Me.ButtonZaplaceno.BackColor = Color.FromArgb(120, 255, 193, 204)



                Me.Platba_CelkemTextBox.ReadOnly = True
                Me.Sleva_TextBox.ReadOnly = True
                Me.SlevaKčTextBox.ReadOnly = True

                Me.ID_ZpusobUhradyComboBox.Enabled = False
                Me.CisloFakturyTextBox.Enabled = False
                Me.DatumZaplaceniTextBox.Enabled = False
                Me.DatumVystaveniTextBox.Enabled = False
                Me.DatumSplatnostiTextBox.Enabled = False
                Me.ID_PlacenoKomuComboBox.Enabled = False

                Me.ButtonCenaDleCeniku.Enabled = False
                Me.ButtonCenaZaDum.Enabled = False
                Me.ButtonJednotnaCena.Enabled = False
                Me.IDComboBoxBudova.Enabled = False

                Me.ButtonZmenaCeniku.Enabled = False

                ' Nastavení barev
                Me.ID_ZpusobUhradyComboBox.BackColor = Color.Empty
                Me.ID_ZpusobUhradyComboBox.ForeColor = Color.Black

                Me.CisloFakturyTextBox.BackColor = Color.Empty
                Me.CisloFakturyTextBox.ForeColor = Color.Black

                Me.DatumZaplaceniTextBox.BackColor = Color.Empty
                Me.DatumZaplaceniTextBox.ForeColor = Color.Black

                Me.DatumVystaveniTextBox.BackColor = Color.Empty
                Me.DatumVystaveniTextBox.ForeColor = Color.Black

                Me.DatumSplatnostiTextBox.BackColor = Color.Empty
                Me.DatumSplatnostiTextBox.ForeColor = Color.Black

                Me.ID_PlacenoKomuComboBox.BackColor = Color.Empty
                Me.ID_PlacenoKomuComboBox.ForeColor = Color.Black

                Me.Platba_CelkemTextBox.BackColor = Color.Empty
                Me.Platba_CelkemTextBox.ForeColor = Color.Black
                Me.Sleva_TextBox.BackColor = Color.Empty
                Me.Sleva_TextBox.ForeColor = Color.Black

                Me.SlevaKčTextBox.BackColor = Color.Empty
                Me.SlevaKčTextBox.ForeColor = Color.Black

                Me.ButtonCenaDleCeniku.BackColor = Color.Empty
                Me.ButtonCenaZaDum.BackColor = Color.Empty
                Me.ButtonJednotnaCena.BackColor = Color.Empty

                Me.IDComboBoxBudova.BackColor = Color.Empty

            Else
                Me.Text = "Platby"

                Me.LabelZaplaceno.Visible = False

                Me.ButtonZaplaceno.Text = "Nastavit ZAPLACENO (F5)"
                Me.ButtonZaplaceno.BackColor = Color.FromArgb(120, 165, 251, 213)

                If strPlatneCeniky = True Or strJednotnaCena = True Then
                    Me.Platba_CelkemTextBox.ReadOnly = True
                    Me.Platba_CelkemTextBox.Enabled = True
                    Me.Platba_CelkemTextBox.BackColor = Color.Empty
                    Me.Platba_CelkemTextBox.ForeColor = Color.Black
                End If

                If strCenaZaDum = True Then
                    Me.Platba_CelkemTextBox.ReadOnly = False
                    Me.Platba_CelkemTextBox.Enabled = True
                    Me.Platba_CelkemTextBox.BackColor = Color.LightGreen
                    Me.Platba_CelkemTextBox.ForeColor = Color.Black
                End If

                Me.Sleva_TextBox.ReadOnly = False
                Me.Sleva_TextBox.Enabled = True
                Me.SlevaKčTextBox.ReadOnly = False
                Me.SlevaKčTextBox.Enabled = True

                Me.ID_ZpusobUhradyComboBox.Enabled = True

                Me.ButtonZmenaCeniku.Enabled = True

                ' Způsob úhrady Fakturou/Hotově
                If Me.ID_ZpusobUhradyComboBox.Text.Contains("faktur") = True Or Me.ID_ZpusobUhradyComboBox.Text.Contains("Faktur") = True Then
                    Me.CisloFakturyTextBox.Enabled = True
                    Me.DatumVystaveniTextBox.Enabled = True
                    Me.DatumSplatnostiTextBox.Enabled = True
                Else
                    Me.CisloFakturyTextBox.Enabled = False
                    Me.DatumVystaveniTextBox.Enabled = False
                    Me.DatumSplatnostiTextBox.Enabled = False
                End If

                Me.DatumZaplaceniTextBox.ReadOnly = False
                Me.DatumZaplaceniTextBox.Enabled = True
                Me.ID_PlacenoKomuComboBox.Enabled = True

                ' Přístup k tlačítkům
                Call SubTlacitkaPristup()


                ' Nastavení barev
                Me.ID_ZpusobUhradyComboBox.BackColor = Color.LightGreen
                Me.ID_ZpusobUhradyComboBox.ForeColor = Color.Black

                Me.CisloFakturyTextBox.BackColor = Color.LightGreen
                Me.CisloFakturyTextBox.ForeColor = Color.Black

                Me.DatumZaplaceniTextBox.BackColor = Color.LightGreen
                Me.DatumZaplaceniTextBox.ForeColor = Color.Black

                Me.DatumVystaveniTextBox.BackColor = Color.LightGreen
                Me.DatumVystaveniTextBox.ForeColor = Color.Black

                Me.DatumSplatnostiTextBox.BackColor = Color.LightGreen
                Me.DatumSplatnostiTextBox.ForeColor = Color.Black

                Me.ID_PlacenoKomuComboBox.BackColor = Color.LightGreen
                Me.ID_PlacenoKomuComboBox.ForeColor = Color.Black

                Me.Sleva_TextBox.BackColor = Color.LightGreen
                Me.Sleva_TextBox.ForeColor = Color.Black

                Me.SlevaKčTextBox.BackColor = Color.LightGreen
                Me.SlevaKčTextBox.ForeColor = Color.Black

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub SubTlacitkaPristup()

        Try
            ' Nastavení přístupů
            If strPlatneCeniky = True Then
                Me.ButtonCenaDleCeniku.Enabled = True
                Me.ButtonJednotnaCena.Enabled = True
                Me.ButtonCenaZaDum.Enabled = True

                Me.IDComboBoxBudova.Visible = False
            End If

            If strJednotnaCena = True Then
                Me.ButtonCenaDleCeniku.Enabled = True
                Me.ButtonJednotnaCena.Enabled = True
                Me.ButtonCenaZaDum.Enabled = True

                Me.IDComboBoxBudova.Visible = False
            End If

            If strCenaZaDum = True Then
                Me.ButtonCenaDleCeniku.Enabled = True
                Me.ButtonJednotnaCena.Enabled = True
                Me.ButtonCenaZaDum.Enabled = True

                Me.IDComboBoxBudova.Visible = True
                Me.IDComboBoxBudova.Enabled = True
            End If

            ' Nastavení barev
            If strPlatneCeniky = True Then
                Me.ButtonCenaDleCeniku.BackColor = Color.LightGreen
                Me.ButtonCenaDleCeniku.ForeColor = Color.Black

                Me.ButtonJednotnaCena.BackColor = Color.Moccasin
                Me.ButtonJednotnaCena.ForeColor = Color.Black

                Me.ButtonCenaZaDum.BackColor = Color.Moccasin
                Me.ButtonCenaZaDum.ForeColor = Color.Black
            End If

            If strJednotnaCena = True Then
                Me.ButtonCenaDleCeniku.BackColor = Color.Moccasin
                Me.ButtonCenaDleCeniku.ForeColor = Color.Black

                Me.ButtonJednotnaCena.BackColor = Color.LightGreen
                Me.ButtonJednotnaCena.ForeColor = Color.Black

                Me.ButtonCenaZaDum.BackColor = Color.Moccasin
                Me.ButtonCenaZaDum.ForeColor = Color.Black

            End If

            If strCenaZaDum = True Then
                Me.ButtonCenaDleCeniku.BackColor = Color.Moccasin
                Me.ButtonCenaDleCeniku.ForeColor = Color.Black

                Me.ButtonJednotnaCena.BackColor = Color.Moccasin
                Me.ButtonJednotnaCena.ForeColor = Color.Black

                Me.ButtonCenaZaDum.BackColor = Color.LightGreen
                Me.ButtonCenaZaDum.ForeColor = Color.Black

                Me.IDComboBoxBudova.BackColor = Color.Empty

                Me.Platba_CelkemTextBox.Focus()
                Me.IDComboBoxBudova.BackColor = Color.LightGreen
            Else
                Me.IDComboBoxBudova.BackColor = Color.Empty
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonCenik_Click(sender As Object, e As EventArgs) Handles ButtonCenik.Click

        strCenySDPH = True
        strOtevreniCeniku = "VseBezSloupceVyber"

        My.Forms.CenikyUbytovani.Show()

    End Sub

    Private Sub ButtonZakaznik_Click(sender As Object, e As EventArgs) Handles ButtonZakaznik.Click

        Try
            strCloseToPrehled = False

            My.Forms.Zakaznik.Show()
            Me.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonObjednavka_Click(sender As Object, e As EventArgs) Handles ButtonObjednavka.Click

        Try
            strCloseToPrehled = False
            strNovaObjednavka = "False"
            My.Forms.Objednavka.Show()
            Me.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonObsazenost_Click(sender As Object, e As EventArgs) Handles ButtonObsazenost.Click

        Try
            strCloseToPrehled = False

            My.Forms.Obsazenost.Show()
            Me.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub


    Private Sub SubSplatnostFaktury()

        ' Výpočet datumu splatnosti faktury
        Try
            Dim strFilter As String = ""
            Dim cn As New ADODB.Connection
            Dim rsPrep As New ADODB.Recordset

            cn.Open(con)
            rsPrep.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            If rsPrep.Fields("pxx7").Value > 0 And Me.DatumVystaveniTextBox.Text <> "?" Then

                Me.DatumSplatnostiTextBox.Text = DateAdd(DateInterval.Day, rsPrep.Fields("pxx7").Value, CDate(Me.DatumVystaveniTextBox.Text))

            End If

            rsPrep.Close()
            cn.Close()


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try


    End Sub

    Private Sub ButtonZaplaceno_Click(sender As Object, e As EventArgs) Handles ButtonZaplaceno.Click

        Call SubNastavitZaplaceno()

    End Sub

    Private Sub Platby_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged

        Try

            If Me.Visible = True Then
                ' Platby se otvírá

                ' Zobrazení návratového kódu
                Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

            Else
                ' Platby se zavírá

                ' Zobrazení návratového kódu
                Call SubNavratovyKod(Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonZmenaCeniku_Click(sender As Object, e As EventArgs) Handles ButtonZmenaCeniku.Click

        Try

            ' Nastavení strID_Ceniku
            strID_Ceniku = Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Current("ID_Cenik")

            '' Otevírání okna CenikyVyber tlačítkem z Platby (TRUE) nebo automaticky při nové platbě (FALSE)
            strCenikyVyber = True
            My.Forms.CenikyVyber.ShowDialog()

            ' Zapsání nové hodnoty strID_Ceniku
            Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Find("ID_Obj", strID_Objednavka)
            Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Current("ID_Cenik") = strID_Ceniku

            ' Naplnění položky Ceník textem
            Me.RegCenikyUbytovaniBindingSource.Position = Me.RegCenikyUbytovaniBindingSource.Find("ID", strID_Ceniku)
            Me.TextBoxCenik.Text = Me.RegCenikyUbytovaniBindingSource.Current("Popis")

            'Uložení dat
            Call SavePlatby()

            ' Přepočet plateb
            Call subPlatby()



            'TODO: This line of code loads data into the 'DataPenzionDataSet.tblPlatbyZaUbytovaniSouhrn' table. You can move, or remove it, as needed.
            Me.TblPlatbyZaUbytovaniSouhrnTableAdapter.Fill(Me.DataPenzionDataSet.tblPlatbyZaUbytovaniSouhrn)
            ' Vyhledání záznamu podle čísla objednávky
            Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Position = Me.TblPlatbyZaUbytovaniSouhrnBindingSource.Find("ID_Obj", strID_Objednavka)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonCelaBudova_Click(sender As Object, e As EventArgs) Handles ButtonCelaBudova.Click

        strCenySDPH = True
        strOtevreniCeniku = "VybranyCenik"
        My.Forms.CenikCelaBudova.Show()

    End Sub

    Private Sub Platby_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        'Me.ButtonKonec.Select()

    End Sub

    Private Sub DatumVystaveniTextBox_Validating(sender As Object, e As CancelEventArgs) Handles DatumVystaveniTextBox.Validating

        If zobrazujeZpravu Then Return

        Dim d As Date
        If DatumVystaveniTextBox.Text.Trim() <> "" AndAlso DatumVystaveniTextBox.Text.Trim() <> "?" AndAlso Not JePlatneDatum(DatumVystaveniTextBox.Text, d) Then
            e.Cancel = True
            zobrazujeZpravu = True
            Try
                MessageBox.Show("Neplatné datum.", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Finally
                zobrazujeZpravu = False
            End Try
        Else

            Call SubSplatnostFaktury()

        End If

    End Sub

    Private Function JePlatneDatum(text As String, ByRef datum As Date) As Boolean
        text = text.Replace("/", ".")
        Dim formaty() As String = {"d.M.yyyy", "dd.MM.yyyy", "d. M. yyyy", "d.M.yy"}
        Return Date.TryParseExact(text.Trim(), formaty,
                                  CultureInfo.GetCultureInfo("cs-CZ"),
                                  DateTimeStyles.None, datum)
    End Function




End Class