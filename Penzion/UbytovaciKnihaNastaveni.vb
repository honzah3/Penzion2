Imports System.ComponentModel
Public Class UbytovaciKnihaNastaveni

    Private strVyberUK_AltF12 As Boolean

    Private Sub UbytovaciKnihaNastaveni_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.F9 Then
            datUbytKnihaOd = Me.DateTimePickerOd.Value.Date
            datUbytKnihaDo = Me.DateTimePickerDo.Value.Date

            DOd = datUbytKnihaOd
            DDo = datUbytKnihaDo

            My.Forms.PrintPodrobnyPrehledObjednavek.Show()
            Me.Hide()
        End If

        ' Zobrazení/skrytí tlačítka pro výběr záznamů pro Ubytovací knihu
        Dim cn As New ADODB.Connection
        Dim rsPrep As New ADODB.Recordset
        cn.Open(con)
        rsPrep.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        strVyberUK_AltF12 = rsPrep.Fields("UKPrepinacAltF12").Value

        If e.Alt And e.KeyCode = Keys.F12 Then
            If ButtonVyberObjednavek.Visible = True Then

                ButtonVyberObjednavek.Visible = False
                ButtonSeznamHostu.Visible = False

                strVyberUK_AltF12 = False
                rsPrep.Fields("UKPrepinacAltF12").Value = True
                rsPrep.Update()
            Else
                ButtonVyberObjednavek.Visible = True
                ButtonSeznamHostu.Visible = True

                strVyberUK_AltF12 = True
                rsPrep.Fields("UKPrepinacAltF12").Value = False
                rsPrep.Update()
            End If

        End If

        'End If

        rsPrep.Close()
        cn.Close()

    End Sub

    Private Sub DateTimePickerOd_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerOd.ValueChanged

        datUbytKnihaOd = Me.DateTimePickerOd.Value.Date
        DOd = datUbytKnihaOd
        Me.Validate()

        'Me.ButtonKontrolaBudova.Visible = True
        'Me.CheckedListBoxProvozovna.Enabled = True
        'Me.ButtonUbytovaciKniha.Enabled = True
        'Me.ButtonSeznamHostu.Enabled = True
        'Me.ButtonTiskPO.Enabled = True

    End Sub

    Private Sub UbytovaciKnihaNastaveni_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        datUbytKnihaOd = Me.DateTimePickerOd.Value.Date
        datUbytKnihaDo = Me.DateTimePickerDo.Value.Date

        DOd = datUbytKnihaOd
        DDo = datUbytKnihaDo

        Cursor = Cursors.WaitCursor

    End Sub

    Private Sub UbytovaciKnihaNastaveni_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        'Call subCopyToDiskGoogle()
        My.Forms.Sluzby.Show()

    End Sub

    Private Sub ButtonSeznamHostu_Click(sender As Object, e As EventArgs) Handles ButtonSeznamHostu.Click

        datUbytKnihaOd = Me.DateTimePickerOd.Value.Date
        datUbytKnihaDo = Me.DateTimePickerDo.Value.Date

        DOd = datUbytKnihaOd
        DDo = datUbytKnihaDo

        ' Konec když neexistují záznamy
        Dim cn As New ADODB.Connection
        Dim rsUK As New ADODB.Recordset

        Dim strDateOd As String = Format(DOd, "M/d/yyyy")
        Dim strDateDo As String = Format(DDo, "M/d/yyyy")

        cn.Open(con)
        rsUK.Open("qryUbytovaciKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        Dim strFilter As String = "((" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumOd<=#" & strDateDo & "# AND " & "DatumDo>=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateDo & "#))"
        rsUK.Filter = strFilter

        If rsUK.RecordCount <= 0 Then
            MsgBox("Pro vybrané období nejsou žádné záznamy v Ubytovací knize.", MsgBoxStyle.Exclamation, "Systémová zpráva")
        Else
            My.Forms.SeznamUbytovanych.Show()
            Me.Hide()
        End If

        rsUK.Close()
        cn.Close()

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub UbytovaciKnihaNastaveni_Load(sender As Object, e As EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        If datUbytKnihaOd = #12:00:00 AM# Then
            Me.DateTimePickerOd.Value = Date.Now
            Me.DateTimePickerDo.Value = Date.Now

            DOd = DateTimePickerOd.Value.Date
            DDo = DateTimePickerDo.Value.Date

            datUbytKnihaOd = DOd
            datUbytKnihaDo = DDo

            Me.ButtonKontrolaBudova.Visible = False
        Else
            DOd = datUbytKnihaOd
            DDo = datUbytKnihaDo

            Me.DateTimePickerOd.Value = DOd
            Me.DateTimePickerDo.Value = DDo

            Me.ButtonKontrolaBudova.Visible = False
        End If

        Me.Text = "Ubytovací kniha " & DOd & " - " & DDo

        CheckedListBoxProvozovna.SetItemChecked(0, False)
        CheckedListBoxProvozovna.SetItemChecked(1, True)
        strProvozovna = 1

        CheckedListBoxVyber.SetItemChecked(0, True)
        CheckedListBoxVyber.SetItemChecked(1, False)
        strVyber = 0


        Me.CausesValidation = True
        Me.ButtonKonec.Select()

    End Sub

    Private Sub ButtonTiskPO_Click(sender As Object, e As EventArgs) Handles ButtonTiskPO.Click

        datUbytKnihaOd = Me.DateTimePickerOd.Value.Date
        datUbytKnihaDo = Me.DateTimePickerDo.Value.Date

        DOd = datUbytKnihaOd
        DDo = datUbytKnihaDo

        ' Konec když neexistují záznamy
        Dim cn As New ADODB.Connection
        Dim rsUK As New ADODB.Recordset

        Dim strDateOd As String = Format(DOd, "d")
        Dim strDateDo As String = Format(DDo, "d")

        cn.Open(con)
        rsUK.Open("qryUbytovaciKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        Dim strFilter As String = "((" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumOd<=#" & strDateDo & "# AND " & "DatumDo>=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateDo & "#))"
        rsUK.Filter = strFilter

        If rsUK.RecordCount <= 0 Then
            MsgBox("Pro vybrané období nejsou žádné záznamy v Ubytovací knize.", MsgBoxStyle.Exclamation, "Systémová zpráva")
        Else
            My.Forms.PrintPodrobnyPrehledObjednavek.Show()
            Me.Hide()
        End If

        rsUK.Close()
        cn.Close()


    End Sub
    Private Sub ButtonUbytovaciKniha_Click(sender As Object, e As EventArgs) Handles ButtonUbytovaciKniha.Click

        datUbytKnihaOd = Me.DateTimePickerOd.Value.Date
        datUbytKnihaDo = Me.DateTimePickerDo.Value.Date

        DOd = datUbytKnihaOd
        DDo = datUbytKnihaDo

        ' Konec když neexistují záznamy
        Dim cn As New ADODB.Connection
        Dim rsUK As New ADODB.Recordset

        Dim strDateOd As String = Format(DOd, "M/d/yyyy")
        Dim strDateDo As String = Format(DDo, "M/d/yyyy")

        cn.Open(con)
        rsUK.Open("qryUbytovaciKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        Dim strFilter As String = "((" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumOd<=#" & strDateDo & "# AND " & "DatumDo>=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateDo & "#))"
        rsUK.Filter = strFilter

        If rsUK.RecordCount <= 0 Then
            MsgBox("Pro vybrané období nejsou žádné záznamy v Ubytovací knize.", MsgBoxStyle.Exclamation, "Systémová zpráva")
        Else
            My.Forms.UbytovaciKniha.Show()
            Me.Hide()
        End If

        rsUK.Close()
        cn.Close()


    End Sub

    Private Sub CheckedListBoxProvozovna_Click(sender As Object, e As EventArgs) Handles CheckedListBoxProvozovna.Click

        If CheckedListBoxProvozovna.GetItemChecked(0) = False Then CheckedListBoxProvozovna.SetItemChecked(0, True)
        If CheckedListBoxProvozovna.GetItemChecked(1) = False Then CheckedListBoxProvozovna.SetItemChecked(1, True)

        If CheckedListBoxProvozovna.GetItemChecked(0) = True Then CheckedListBoxProvozovna.SetItemChecked(0, False)
        If CheckedListBoxProvozovna.GetItemChecked(1) = True Then CheckedListBoxProvozovna.SetItemChecked(1, False)

    End Sub

    Private Sub CheckedListBoxProvozovna_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CheckedListBoxProvozovna.SelectedIndexChanged

        If CheckedListBoxProvozovna.GetItemChecked(0) Then strProvozovna = "0"
        If CheckedListBoxProvozovna.GetItemChecked(1) Then strProvozovna = "1"

    End Sub

    Private Sub ButtonVyberObjednavek_Click(sender As Object, e As EventArgs) Handles ButtonVyberObjednavek.Click
        datUbytKnihaOd = Me.DateTimePickerOd.Value.Date
        datUbytKnihaDo = Me.DateTimePickerDo.Value.Date

        DOd = datUbytKnihaOd
        DDo = datUbytKnihaDo

        ' Konec když neexistují záznamy
        Dim cn As New ADODB.Connection
        Dim rsUK As New ADODB.Recordset

        Dim strDateOd As String = Format(DOd, "M/d/yyyy")
        Dim strDateDo As String = Format(DDo, "M/d/yyyy")

        cn.Open(con)
        rsUK.Open("qryUbytovaciKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        Dim strFilter As String = "((" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumOd<=#" & strDateDo & "# AND " & "DatumDo>=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateDo & "#))"
        rsUK.Filter = strFilter

        If rsUK.RecordCount <= 0 Then
            MsgBox("Pro vybrané období nejsou žádné záznamy v Ubytovací knize.", MsgBoxStyle.Exclamation, "Systémová zpráva")
        Else

            ' Kontrola zda pro vybrané objednávky je záznam v obsazenosti pokojů
            Call subKontrolaZaznamuObsazenost(rsUK.Fields("ID_Objednavka").Value, strDateOd, strDateDo)

            My.Forms.UbytovaciKnihaKontrola.Show()
            Me.Hide()
        End If

        rsUK.Close()
        cn.Close()


    End Sub

    Private Sub DateTimePickerDo_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerDo.ValueChanged

        datUbytKnihaDo = Me.DateTimePickerDo.Value.Date
        DDo = datUbytKnihaDo
        Me.Validate()

        'Me.ButtonKontrolaBudova.Visible = True

    End Sub

    Private Sub ButtonKontrolaBudova_Click(sender As Object, e As EventArgs) Handles ButtonKontrolaBudova.Click

        Cursor = Cursors.WaitCursor
        Call SubKontrolaUK()
        Cursor = Cursors.Default

    End Sub

    Private Sub UbytovaciKnihaNastaveni_Shown(sender As Object, e As EventArgs) Handles Me.Shown


        Dim cn As New ADODB.Connection
        Dim rsPrep As New ADODB.Recordset
        cn.Open(con)
        rsPrep.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        strVyberUK_AltF12 = rsPrep.Fields("UKPrepinacAltF12").Value
        rsPrep.Close()
        cn.Close()

        My.Forms.UbytovaciKnihaNastaveni.DateTimePickerOd.Enabled = False
        My.Forms.UbytovaciKnihaNastaveni.DateTimePickerDo.Enabled = False
        My.Forms.UbytovaciKnihaNastaveni.CheckedListBoxProvozovna.Enabled = False
        'My.Forms.UbytovaciKnihaNastaveni.CheckedListBoxVyber.Enabled = False
        My.Forms.UbytovaciKnihaNastaveni.ButtonUbytovaciKniha.Enabled = False
        My.Forms.UbytovaciKnihaNastaveni.ButtonKontrolaBudova.Visible = False
        My.Forms.UbytovaciKnihaNastaveni.ButtonSeznamHostu.Visible = False
        My.Forms.UbytovaciKnihaNastaveni.ButtonTiskPO.Visible = False
        My.Forms.UbytovaciKnihaNastaveni.ButtonKonec.Enabled = False
        My.Forms.UbytovaciKnihaNastaveni.ButtonVyberObjednavek.Visible = False

        My.Forms.UbytovaciKnihaNastaveni.DateTimePickerOd.Enabled = True
        My.Forms.UbytovaciKnihaNastaveni.DateTimePickerDo.Enabled = True
        My.Forms.UbytovaciKnihaNastaveni.CheckedListBoxProvozovna.Enabled = True
        'My.Forms.UbytovaciKnihaNastaveni.CheckedListBoxVyber.Enabled = True
        My.Forms.UbytovaciKnihaNastaveni.ButtonUbytovaciKniha.Enabled = True
        My.Forms.UbytovaciKnihaNastaveni.ButtonKontrolaBudova.Visible = True
        'My.Forms.UbytovaciKnihaNastaveni.ButtonSeznamHostu.Visible = True
        My.Forms.UbytovaciKnihaNastaveni.ButtonTiskPO.Visible = True
        My.Forms.UbytovaciKnihaNastaveni.ButtonKonec.Enabled = True


        ' Přístupová práva
        Call UbytovaciKnihaNastaveniRights()

        If strVyberUK_AltF12 = True Then
            Me.ButtonVyberObjednavek.Visible = False
            Me.ButtonSeznamHostu.Visible = False
        Else
            Me.ButtonVyberObjednavek.Visible = True
            Me.ButtonSeznamHostu.Visible = True
        End If

        Cursor = Cursors.Default

        Me.ButtonKonec.Select()

    End Sub

    Private Sub DateTimePickerDo_Validating(sender As Object, e As CancelEventArgs) Handles DateTimePickerDo.Validating

        ' Kontrola, zda datum Do není menší než datum Od
        If DateTime.Compare(datUbytKnihaDo, datUbytKnihaOd) < 0 Then
            DateTimePickerDo.Value = DateTimePickerOd.Value
        End If

    End Sub

    Private Sub UbytovaciKnihaNastaveni_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged

        If Me.Visible = True Then
            ' Objednavka se otvírá
            Cursor = Cursors.Default
            Me.ButtonKonec.Select()

        Else
            ' Objednavka se zavírá


        End If

    End Sub

    Private Sub DateTimePickerOd_Validating(sender As Object, e As CancelEventArgs) Handles DateTimePickerOd.Validating

        ' Kontrola, zda datum Do není menší než datum Od
        If DateTime.Compare(datUbytKnihaDo, datUbytKnihaOd) < 0 Then
            DateTimePickerDo.Value = DateTimePickerOd.Value
        End If

    End Sub


    Private Sub subKontrolaZaznamuObsazenost(ByVal IDObjed As String, ByVal strDateOd As String, ByVal strDateDo As String)

        Try
            Cursor = Cursors.WaitCursor

            Dim cn As New ADODB.Connection
            Dim rsObj As New ADODB.Recordset
            Dim rsObs As New ADODB.Recordset
            Dim rsZak As New ADODB.Recordset

            cn.Open(con)
            rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsObs.Open("qryObsazenostProVyberUbytKniha", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            Dim strFilter As String = "(" & "DatumOd>=#" & strDateOd & "# And " & "DatumOd<=#" & strDateDo & "# And " & "Zruseno=False And Ubytovani=True" & ")" _
                        & " Or " _
                        & "(" & "DatumDo>=#" & strDateOd & "# And " & "DatumDo<=#" & strDateDo & "# And " & "Zruseno=False And Ubytovani=True" & ")" _
                        & " Or " _
                        & "(" & "DatumOd<=#" & strDateOd & "# And " & "DatumDo>=#" & strDateDo & "# And  " & "Zruseno=False And Ubytovani=True" & ")" _
                        & " Or " _
                        & "(" & "DatumOd>=#" & strDateOd & "# And " & "DatumDo<=#" & strDateDo & "# And " & "Zruseno=False And Ubytovani=True" & ")"

            rsObj.Filter = strFilter

            For i = 0 To rsObj.RecordCount - 1

                strFilter = "ID_Objednavka=" & rsObj.Fields("ID").Value
                rsObs.Filter = strFilter

                If rsObs.RecordCount = 0 Then
                    Dim strFilterZakaznik As String = "ID=" & rsObj.Fields("ID_Zakaznik").Value
                    rsZak.Filter = strFilterZakaznik

                    MsgBox("Záznam s ID=" & rsObj.Fields("ID").Value & " " & rsZak.Fields("Prijmeni").Value & " " _
                           & rsZak.Fields("Jmeno").Value & " nebyl nalezen v obsazení pokojů." & vbCrLf _
                           & "Aby se záznam zobrazil v Ubytovací knize je nutno" & vbCrLf _
                           & "doplnit obsazení pokojů pro tuto objednávku. ", MsgBoxStyle.Exclamation, "Kontrola záznamů")
                End If

                rsObj.MoveNext()

            Next i

            Cursor = Cursors.Default

            rsObs.Close()
            rsObj.Close()
            rsZak.Close()
            cn.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "subKontrolaZaznamuObsazenost")
        End Try

    End Sub


End Class