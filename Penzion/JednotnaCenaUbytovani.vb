Imports System.Math

Public Class JednotnaCenaUbytovani
    Private strCenaDospeli_bezK As Single
    Private strCenaDeti_6_15_bezK As Single
    Private strCenaDeti_2_6_bezK As Single
    Private strCenaDeti_0_2_bezK As Single
    Private strCenaDospeli_sK As Single
    Private strCenaDeti_6_15_sK As Single
    Private strCenaDeti_2_6_sK As Single
    Private strCenaDeti_0_2_sK As Single
    Private strCenaPes As Single
    Private strCenaPristylka As Single
    Private strDPH As Single
    Private strKoeficient As Double
    Private strZaokrouhleni As Single

    Private Sub RegCenikyJednotnaCenaBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles RegCenikyJednotnaCenaBindingNavigatorSaveItem.Click

        Try
            Me.Validate()
            Me.RegCenikyJednotnaCenaBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub JednotnaCenaUbytovani_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try

            If strPismo > 0 Then
                ZmenLabel(Me, strPismo)
                MakeExcludedControlsExplicit(Me)
                Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
                ApplyFontToForm(Me, appFont)
            End If


            'Call subCopyFromDiskGoogle()

            Dim cn As New ADODB.Connection
            Dim rsCen As New ADODB.Recordset
            Dim rsJedCen As New ADODB.Recordset

            Dim strFilter As String

            cn.Open(con)
            rsJedCen.Open("regCenikyJednotnaCena", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "ID_Obj=" & strID_Objednavka
            rsJedCen.Filter = strFilter

            If rsJedCen.EOF Then
                rsJedCen.AddNew()
                rsJedCen.Fields("ID_Obj").Value = strID_Objednavka
                rsJedCen.Fields("Dospeli_bezK").Value = 0
                rsJedCen.Fields("Dospeli_bezK_bezDPH").Value = 0
                rsJedCen.Fields("Dite_6_15_bezK").Value = 0
                rsJedCen.Fields("Dite_2_6_bezK").Value = 0
                rsJedCen.Fields("Dite_0_2_bezK").Value = 0

                rsJedCen.Fields("Dospeli_sK").Value = 0
                rsJedCen.Fields("Dospeli_sK_bezDPH").Value = 0
                rsJedCen.Fields("Dite_6_15_sK").Value = 0
                rsJedCen.Fields("Dite_2_6_sK").Value = 0
                rsJedCen.Fields("Dite_0_2_sK").Value = 0

                rsJedCen.Fields("Pes").Value = 0
                rsJedCen.Fields("Pristylka").Value = 0
                rsJedCen.Update()
            End If

            rsJedCen.Close()
            cn.Close()


            'TODO: Tento řádek načte data do tabulky 'DatapenzionDataSet.regCenikyJednotnaCena'. Můžete jej přesunout nebo jej odstranit podle potřeby.
            Me.RegCenikyJednotnaCenaTableAdapter.Fill(Me.DatapenzionDataSet.regCenikyJednotnaCena)

            Dim source1 As New BindingSource
            source1.DataSource = Me.RegCenikyJednotnaCenaBindingSource
            strFilter = "ID_Obj=" & strID_Objednavka
            source1.Filter = strFilter
            Me.RegCenikyJednotnaCenaBindingNavigator.BindingSource = source1


            cn.Open(con)
            rsCen.Open("regCenikyUbytovani", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "Zobrazit = True"
            rsCen.Filter = strFilter

            ' Naplnění proměnných z ceníku
            strCenaDospeli_bezK = rsCen.Fields("Dospeli_bezK").Value
            strCenaDeti_6_15_bezK = rsCen.Fields("Dite_6_15_bezK").Value
            strCenaDeti_2_6_bezK = rsCen.Fields("Dite_2_6_bezK").Value
            strCenaDeti_0_2_bezK = rsCen.Fields("Dite_0_2_bezK").Value
            strCenaDospeli_sK = rsCen.Fields("Dospeli_sK").Value
            strCenaDeti_6_15_sK = rsCen.Fields("Dite_6_15_sK").Value
            strCenaDeti_2_6_sK = rsCen.Fields("Dite_2_6_sK").Value
            strCenaDeti_0_2_sK = rsCen.Fields("Dite_0_2_sK").Value
            strCenaPes = rsCen.Fields("Pes").Value
            strCenaPristylka = rsCen.Fields("Pristylka").Value

            strDPH = rsCen.Fields("DPH").Value

            ' Naplnění labelů z ceníku
            Me.LabelDospeli_bezK.Text = rsCen.Fields("Dospeli_bezK").Value & " Kč"
            Me.LabelDeti6_15_bezK.Text = rsCen.Fields("Dite_6_15_bezK").Value & " Kč)"
            Me.LabelDeti2_6_bezK.Text = rsCen.Fields("Dite_2_6_bezK").Value & " Kč"
            Me.LabelDeti0_2_bezK.Text = rsCen.Fields("Dite_0_2_bezK").Value & " Kč"
            Me.LabelDospeli_sK.Text = rsCen.Fields("Dospeli_sK").Value & " Kč"
            Me.LabelDeti6_15_sK.Text = rsCen.Fields("Dite_6_15_sK").Value & " Kč"
            Me.LabelDeti2_6_sK.Text = rsCen.Fields("Dite_2_6_sK").Value & " Kč"
            Me.LabelDeti0_2_sK.Text = rsCen.Fields("Dite_0_2_sK").Value & " Kč"
            Me.LabelPes.Text = rsCen.Fields("Pes").Value & " Kč"
            Me.LabelPristylka.Text = rsCen.Fields("Pristylka").Value & " Kč"
            Me.LabelDPH.Text = "DPH = " & strDPH & " %"

            rsCen.Close()
            cn.Close()

            ' Přístupová práva
            Call JednotnaCenaRights()


            Me.Dospeli_bezK_bezDPHTextBox.Select()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try


    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub ButtonVymazat_Click(sender As Object, e As EventArgs) Handles ButtonVymazat.Click

        Try
            ' Vymazání všech položek
            Me.Dospeli_bezK_sDPHTextBox.Text = 0
            Me.Dospeli_bezK_bezDPHTextBox.Text = 0
            Me.Dite_6_15_bezKTextBox.Text = 0
            Me.Dite_2_6_bezKTextBox.Text = 0
            Me.Dite_0_2_bezKTextBox.Text = 0
            Me.Dospeli_sK_sDPHTextBox.Text = 0
            Me.Dospeli_sK_bezDPHTextBox.Text = 0
            Me.Dite_6_15_sKTextBox.Text = 0
            Me.Dite_2_6_sKTextBox.Text = 0
            Me.Dite_0_2_sKTextBox.Text = 0
            Me.PesTextBox.Text = 0
            Me.PristylkaTextBox.Text = 0

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Dospeli_bezK_sDPHTextBox_Enter(sender As Object, e As EventArgs) Handles Dospeli_bezK_sDPHTextBox.Enter

        Try
            strOld = Me.Dospeli_bezK_sDPHTextBox.Text

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            StrJmenoLog=fncJmenoZakaznika(strZak)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Dospeli_bezK_sDPHTextBox_Leave(sender As Object, e As EventArgs) Handles Dospeli_bezK_sDPHTextBox.Leave

        Try
            strNew = Me.Dospeli_bezK_sDPHTextBox.Text

            If Me.Dospeli_bezK_sDPHTextBox.Text = 0 Then Exit Sub

            If strNew <> strOld Then
                ' Výpočet ceny bez DPH
                strKoeficient = strDPH / (100 + strDPH)
                Dospeli_bezK_bezDPHTextBox.Text = Dospeli_bezK_sDPHTextBox.Text - Dospeli_bezK_sDPHTextBox.Text * strKoeficient
                strZaokrouhleni = Dospeli_bezK_bezDPHTextBox.Text
                strZaokrouhleni = Round(strZaokrouhleni, 2, MidpointRounding.AwayFromZero)
                Dospeli_bezK_bezDPHTextBox.Text = strZaokrouhleni

                ' Výpočet položek s koupelnou
                If Dospeli_sK_sDPHTextBox.Text = 0 Then
                    Dospeli_sK_sDPHTextBox.Text = Dospeli_bezK_sDPHTextBox.Text
                    Dospeli_sK_bezDPHTextBox.Text = Dospeli_bezK_bezDPHTextBox.Text
                End If

                Call subVypocetDeti()

                Call subLog("PLATBY (" & strJmenoLog & "): JEDNOTNÁ CENA změna - Dospělí bez koupelny (s DPH) - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If


            'If Me.Dite_6_15_bezKTextBox.Text = 0 Then Me.Dite_6_15_bezKTextBox.Text = strCenaDeti_6_15_bezK

            'If Me.Dite_2_6_bezKTextBox.Text = 0 Then Me.Dite_2_6_bezKTextBox.Text = strCenaDeti_2_6_bezK
            'If Me.Dite_0_2_bezKTextBox.Text = 0 Then Me.Dite_0_2_bezKTextBox.Text = strCenaDeti_0_2_bezK


            'If Me.Dospeli_sK_sDPHTextBox.Text = 0 Then Me.Dospeli_sK_sDPHTextBox.Text = Me.Dospeli_bezK_sDPHTextBox.Text
            'If Me.Dite_6_15_sKTextBox.Text = 0 Then Me.Dite_6_15_sKTextBox.Text = strCenaDeti_6_15_sK

            'If Me.Dite_2_6_sKTextBox.Text = 0 Then Me.Dite_2_6_sKTextBox.Text = strCenaDeti_2_6_sK
            'If Me.Dite_0_2_sKTextBox.Text = 0 Then Me.Dite_0_2_sKTextBox.Text = strCenaDeti_0_2_sK



            'If Me.PesTextBox.Text = 0 Then Me.PesTextBox.Text = strCenaPes
            'If Me.PristylkaTextBox.Text = 0 Then Me.PristylkaTextBox.Text = strCenaPristylka

            'Me.DPHTextBox.Text = strDPH



        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Dite_6_15_bezKTextBox_Enter(sender As Object, e As EventArgs) Handles Dite_6_15_bezKTextBox.Enter

        Try
            strOld = Me.Dite_6_15_bezKTextBox.Text

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            StrJmenoLog=fncJmenoZakaznika(strZak)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Dite_6_15_sKTextBox_Enter(sender As Object, e As EventArgs) Handles Dite_6_15_sKTextBox.Enter

        Try
            strOld = Me.Dite_6_15_sKTextBox.Text

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            StrJmenoLog=fncJmenoZakaznika(strZak)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Dospeli_sK_sDPHTextBox_Enter(sender As Object, e As EventArgs) Handles Dospeli_sK_sDPHTextBox.Enter

        Try
            strOld = Me.Dospeli_sK_sDPHTextBox.Text

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            StrJmenoLog=fncJmenoZakaznika(strZak)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Dite_2_6_bezKTextBox_Enter(sender As Object, e As EventArgs) Handles Dite_2_6_bezKTextBox.Enter

        Try
            strOld = Me.Dite_2_6_bezKTextBox.Text

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            StrJmenoLog=fncJmenoZakaznika(strZak)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Dite_2_6_sKTextBox_Enter(sender As Object, e As EventArgs) Handles Dite_2_6_sKTextBox.Enter

        Try
            strOld = Me.Dite_2_6_sKTextBox.Text

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            StrJmenoLog=fncJmenoZakaznika(strZak)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Dite_0_2_sKTextBox_Enter(sender As Object, e As EventArgs) Handles Dite_0_2_sKTextBox.Enter

        Try
            strOld = Me.Dite_0_2_sKTextBox.Text

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            StrJmenoLog=fncJmenoZakaznika(strZak)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Dite_0_2_bezKTextBox_Enter(sender As Object, e As EventArgs) Handles Dite_0_2_bezKTextBox.Enter

        Try
            strOld = Me.Dite_0_2_bezKTextBox.Text

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            StrJmenoLog=fncJmenoZakaznika(strZak)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Dite_6_15_bezKTextBox_Leave(sender As Object, e As EventArgs) Handles Dite_6_15_bezKTextBox.Leave

        Try
            strNew = Me.Dite_6_15_bezKTextBox.Text

            If strNew <> strOld Then
                Call subLog("PLATBY (" & strJmenoLog & "): JEDNOTNÁ CENA změna - Deti_6_15 bez koupelny - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Dite_6_15_sKTextBox_Leave(sender As Object, e As EventArgs) Handles Dite_6_15_sKTextBox.Leave

        Try
            strNew = Me.Dite_6_15_sKTextBox.Text

            If strNew <> strOld Then
                Call subLog("PLATBY (" & strJmenoLog & "): JEDNOTNÁ CENA změna - Deti_6_15 s koupelnou - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Dite_2_6_bezKTextBox_Leave(sender As Object, e As EventArgs) Handles Dite_2_6_bezKTextBox.Leave

        Try
            strNew = Me.Dite_2_6_bezKTextBox.Text

            If strNew <> strOld Then
                Call subLog("PLATBY (" & strJmenoLog & "): JEDNOTNÁ CENA změna - Deti_2_6 bez koupelny - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Dite_2_6_sKTextBox_Leave(sender As Object, e As EventArgs) Handles Dite_2_6_sKTextBox.Leave

        Try
            strNew = Me.Dite_2_6_sKTextBox.Text

            If strNew <> strOld Then
                Call subLog("PLATBY (" & strJmenoLog & "): JEDNOTNÁ CENA změna - Deti_6_15 s koupelnou - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Dite_0_2_bezKTextBox_Leave(sender As Object, e As EventArgs) Handles Dite_0_2_bezKTextBox.Leave

        Try
            strNew = Me.Dite_0_2_bezKTextBox.Text

            If strNew <> strOld Then
                Call subLog("PLATBY (" & strJmenoLog & "): JEDNOTNÁ CENA změna - Deti_0_2 bez koupelny - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Dite_0_2_sKTextBox_Leave(sender As Object, e As EventArgs) Handles Dite_0_2_sKTextBox.Leave

        Try
            strNew = Me.Dite_0_2_bezKTextBox.Text

            If strNew <> strOld Then
                Call subLog("PLATBY (" & strJmenoLog & "): JEDNOTNÁ CENA změna - Deti_0_2 s koupelnou - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Dospeli_sK_sDPHTextBox_Leave(sender As Object, e As EventArgs) Handles Dospeli_sK_sDPHTextBox.Leave

        Try
            strNew = Me.Dospeli_sK_sDPHTextBox.Text

            If Me.Dospeli_sK_sDPHTextBox.Text = 0 Then Exit Sub
            strKoeficient = strDPH / (100 + strDPH)

            If strNew <> strOld Then
                ' Výpočet ceny bez DPH
                Dospeli_sK_bezDPHTextBox.Text = Dospeli_sK_sDPHTextBox.Text - Dospeli_sK_sDPHTextBox.Text * strKoeficient
                strZaokrouhleni = Dospeli_sK_bezDPHTextBox.Text
                strZaokrouhleni = Round(strZaokrouhleni, 2, MidpointRounding.AwayFromZero)
                Dospeli_sK_bezDPHTextBox.Text = strZaokrouhleni

                Call subLog("PLATBY (" & strJmenoLog & "): JEDNOTNÁ CENA změna - Dospělí s koupelnou (s DPH) - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub JednotnaCenaUbytovani_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        Try

            My.Forms.Platby.Show()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub PesTextBox_Enter(sender As Object, e As EventArgs) Handles PesTextBox.Enter

        Try
            strOld = Me.PesTextBox.Text

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            StrJmenoLog=fncJmenoZakaznika(strZak)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub PesTextBox_Leave(sender As Object, e As EventArgs) Handles PesTextBox.Leave

        Try
            strNew = Me.PesTextBox.Text

            If strNew <> strOld Then
                Call subLog("PLATBY (" & strJmenoLog & "): JEDNOTNÁ CENA změna - Pes - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub PristylkaTextBox_Leave(sender As Object, e As EventArgs) Handles PristylkaTextBox.Leave

        Try
            strNew = Me.PristylkaTextBox.Text

            If strNew <> strOld Then
                Call subLog("PLATBY (" & strJmenoLog & "):  JEDNOTNÁ CENA změna - Přistýlka - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub PristylkaTextBox_Enter(sender As Object, e As EventArgs) Handles PristylkaTextBox.Enter

        Try
            strOld = Me.PristylkaTextBox.Text

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            StrJmenoLog=fncJmenoZakaznika(strZak)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub JednotnaCenaUbytovani_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Try
            Me.Validate()
            Me.RegCenikyJednotnaCenaBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            Dim cn As New ADODB.Connection
            Dim rsPlaSou As New ADODB.Recordset
            Dim strFilter As String

            cn.Open(con)
            rsPlaSou.Open("tblPlatbyZaUbytovaniSouhrn", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)


            If Me.Dospeli_bezK_sDPHTextBox.Text = 0 Then

                strPlatneCeniky = True
                strJednotnaCena = False
                strCenaZaDum = False

                strFilter = "ID_Obj=" & strID_Objednavka
                rsPlaSou.Filter = strFilter

                rsPlaSou.Fields("PlatneCeniky").Value = True
                rsPlaSou.Fields("JednotnaCena").Value = False
                rsPlaSou.Fields("CenaZaDum").Value = False
                rsPlaSou.Update()
            Else

                strPlatneCeniky = False
                strJednotnaCena = True
                strCenaZaDum = False

                strFilter = "ID_Obj=" & strID_Objednavka
                rsPlaSou.Filter = strFilter

                rsPlaSou.Fields("PlatneCeniky").Value = False
                rsPlaSou.Fields("JednotnaCena").Value = True
                rsPlaSou.Fields("CenaZaDum").Value = False
                rsPlaSou.Update()

            End If

            rsPlaSou.Close()
            cn.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub subVypocetDeti()

        Try
            If Me.Dite_6_15_bezKTextBox.Text = 0 Then Me.Dite_6_15_bezKTextBox.Text = strCenaDeti_6_15_bezK

            If Me.Dite_2_6_bezKTextBox.Text = 0 Then Me.Dite_2_6_bezKTextBox.Text = strCenaDeti_2_6_bezK
            If Me.Dite_0_2_bezKTextBox.Text = 0 Then Me.Dite_0_2_bezKTextBox.Text = strCenaDeti_0_2_bezK


            If Me.Dospeli_sK_sDPHTextBox.Text = 0 Then Me.Dospeli_sK_sDPHTextBox.Text = Me.Dospeli_bezK_sDPHTextBox.Text
            If Me.Dite_6_15_sKTextBox.Text = 0 Then Me.Dite_6_15_sKTextBox.Text = strCenaDeti_6_15_sK

            If Me.Dite_2_6_sKTextBox.Text = 0 Then Me.Dite_2_6_sKTextBox.Text = strCenaDeti_2_6_sK
            If Me.Dite_0_2_sKTextBox.Text = 0 Then Me.Dite_0_2_sKTextBox.Text = strCenaDeti_0_2_sK



            If Me.PesTextBox.Text = 0 Then Me.PesTextBox.Text = strCenaPes
            If Me.PristylkaTextBox.Text = 0 Then Me.PristylkaTextBox.Text = strCenaPristylka

            Me.DPHTextBox.Text = strDPH

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Dospeli_bezK_bezDPHTextBox_Enter(sender As Object, e As EventArgs) Handles Dospeli_bezK_bezDPHTextBox.Enter

        Try
            strOld = Me.Dospeli_bezK_bezDPHTextBox.Text

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            StrJmenoLog=fncJmenoZakaznika(strZak)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Dospeli_bezK_bezDPHTextBox_Leave(sender As Object, e As EventArgs) Handles Dospeli_bezK_bezDPHTextBox.Leave

        Try
            strNew = Me.Dospeli_bezK_bezDPHTextBox.Text

            If Me.Dospeli_bezK_bezDPHTextBox.Text = 0 Then Exit Sub

            If strNew <> strOld Then
                ' Výpočet ceny bez DPH
                strKoeficient = 1 + (strDPH / 100)
                Dospeli_bezK_sDPHTextBox.Text = Dospeli_bezK_bezDPHTextBox.Text * strKoeficient
                strZaokrouhleni = Dospeli_bezK_sDPHTextBox.Text
                strZaokrouhleni = Round(strZaokrouhleni, 2, MidpointRounding.AwayFromZero)
                Dospeli_bezK_sDPHTextBox.Text = strZaokrouhleni

                ' Výpočet položek s koupelnou
                If Dospeli_sK_bezDPHTextBox.Text = 0 Then
                    Dospeli_sK_bezDPHTextBox.Text = Dospeli_bezK_bezDPHTextBox.Text
                    Dospeli_sK_sDPHTextBox.Text = Dospeli_bezK_sDPHTextBox.Text
                End If

                Call subVypocetDeti()

                Call subLog("PLATBY (" & strJmenoLog & "): JEDNOTNÁ CENA změna - Dospělí bez koupelny (bez DPH) - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()

                Me.Validate()
                Me.RegCenikyJednotnaCenaBindingSource.EndEdit()
                Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Dospeli_sK_bezDPHTextBox_Enter(sender As Object, e As EventArgs) Handles Dospeli_sK_bezDPHTextBox.Enter

        Try
            strOld = Me.Dospeli_sK_bezDPHTextBox.Text

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            StrJmenoLog=fncJmenoZakaznika(strZak)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Private Sub Dospeli_sK_bezDPHTextBox_Leave(sender As Object, e As EventArgs) Handles Dospeli_sK_bezDPHTextBox.Leave

        Try
            strNew = Me.Dospeli_sK_bezDPHTextBox.Text

            If Me.Dospeli_sK_bezDPHTextBox.Text = 0 Then Exit Sub

            strKoeficient = 1 + (strDPH / 100)

            If strNew <> strOld Then
                ' Výpočet ceny bez DPH
                Dospeli_sK_sDPHTextBox.Text = Dospeli_sK_bezDPHTextBox.Text * strKoeficient
                strZaokrouhleni = Dospeli_sK_sDPHTextBox.Text
                strZaokrouhleni = Round(strZaokrouhleni, 2, MidpointRounding.AwayFromZero)
                Dospeli_sK_sDPHTextBox.Text = strZaokrouhleni

                Call subLog("PLATBY (" & strJmenoLog & "): JEDNOTNÁ CENA změna - Dospělí s koupelnou (bez DPH) - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()

                Me.Validate()
                Me.RegCenikyJednotnaCenaBindingSource.EndEdit()
                Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub JednotnaCenaUbytovani_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.Enter Then

            If TabIndex <> 30 Then

                SendKeys.Send("{TAB}")

            End If

        End If

    End Sub

    Private Sub DPHTextBox_Enter(sender As Object, e As EventArgs) Handles DPHTextBox.Enter

        Try
            strOld = Me.DPHTextBox.Text

            ' Načtení proměnných a jména pro logy
            strObj = strID_Objednavka
            strZak = strID_Zakaznik
            StrJmenoLog=fncJmenoZakaznika(strZak)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub DPHTextBox_Leave(sender As Object, e As EventArgs) Handles DPHTextBox.Leave

        Try
            strNew = Me.DPHTextBox.Text

            If MsgBox("Chceš opravdu změnit sazbu DPH?", 36, "Změna DPH") = MsgBoxResult.No Then
                Me.DPHTextBox.Text = strOld
                Exit Sub
            End If

            If Me.DPHTextBox.Text = 0 Then
                Exit Sub
            Else
                strDPH = DPHTextBox.Text
            End If



            If strNew <> strOld Then

                ' Výpočet ceny bez koupelny
                strKoeficient = 1 + (strDPH / 100)
                Dospeli_bezK_sDPHTextBox.Text = Dospeli_bezK_bezDPHTextBox.Text * strKoeficient
                strZaokrouhleni = Dospeli_bezK_sDPHTextBox.Text
                strZaokrouhleni = Round(strZaokrouhleni, 2, MidpointRounding.AwayFromZero)
                Dospeli_bezK_sDPHTextBox.Text = strZaokrouhleni

                ' Výpočet ceny s koupelnou
                Dospeli_sK_sDPHTextBox.Text = Dospeli_sK_bezDPHTextBox.Text * strKoeficient
                strZaokrouhleni = Dospeli_sK_sDPHTextBox.Text
                strZaokrouhleni = Round(strZaokrouhleni, 2, MidpointRounding.AwayFromZero)
                Dospeli_sK_sDPHTextBox.Text = strZaokrouhleni

                Call subLog("PLATBY (" & strJmenoLog & "): JEDNOTNÁ CENA změna sazby DPH - z: " & strOld & " - na: " & strNew, strObj, strZak)
                Call subCopyToDiskGoogle()

                Me.Validate()
                Me.RegCenikyJednotnaCenaBindingSource.EndEdit()
                Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub JednotnaCenaUbytovani_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        Cursor = Cursors.Default
    End Sub

    Private Sub JednotnaCenaUbytovani_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged

        If Me.Visible = True Then

            ' Okno se otvírá

        Else
            ' Okno se zavírá

        End If

    End Sub


End Class