Imports System.ComponentModel

Public Class KontrolaDat
    Private strLoad As Boolean = True
    Private Sub KontrolaDat_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        'Call subCopyToDiskGoogle()
        My.Forms.Sluzby.Show()

    End Sub

    Private Sub ButtonKonec_Click(sender As System.Object, e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub KontrolaDat_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        'Nápověda
        If e.KeyCode = Keys.F1 Then
            My.Forms.HelpKontrolaDat.ShowDialog()
        End If

    End Sub

    Private Sub KontrolaDat_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

        If datKontrDatOd = #12:00:00 AM# Or datKontrDatDo = #12:00:00 AM# Then
            Me.ButtonKontrolaDat.Enabled = False

            Me.DateTimePickerOd.Value = Date.Now
            Me.DateTimePickerDo.Value = Date.Now

            DOd = Me.DateTimePickerOd.Value
            DDo = Me.DateTimePickerDo.Value

            datKontrDatOd = DOd
            datKontrDatDo = DDo
        Else
            DOd = datKontrDatOd
            DDo = datKontrDatDo

            Me.DateTimePickerOd.Value = DOd
            Me.DateTimePickerDo.Value = DDo
            Me.ButtonKontrolaDat.Enabled = True

        End If

        ' Neprobíhá režim opravy chyb
        strRezimOpravyChybKontrolyDat = False

        strLoad = False

    End Sub

    Private Sub ButtonKontrolaDat_Click(sender As System.Object, e As System.EventArgs) Handles ButtonKontrolaDat.Click

        Me.ButtonVysledekKontroly.Visible = False

        If DateTime.Compare(DateTimePickerDo.Value, DateTimePickerOd.Value) < 0 Then
            MsgBox("Datum Do musí být větší než Datum Od", MsgBoxStyle.Critical, "Systémová zpráva")
            Me.DateTimePickerDo.Select()
            Me.ButtonKontrolaDat.Enabled = False
            Exit Sub
        End If

        DOd = datKontrDatOd
        DDo = datKontrDatDo

        Cursor = Cursors.WaitCursor

        Call subKontrola()

        Cursor = Cursors.Default

        Me.ButtonKonec.Select()

        'Nastavení proměnné, která určuje zda již byl proveden výpočet kontroly dat
        'strKontrolaDatProvedena = True
        'Me.ButtonKontrolaDat.Visible = False
        'Me.ButtonVysledekKontroly.Visible = True


        'If strVysledekKontrolyDat = True Then
        '    ButtonVysledekKontroly.Enabled = False
        'Else
        '    strOpakovaniKontrolyDat = False
        '    My.Forms.KontrolaDatCelkova.Show()
        '    Me.Hide()
        'End If

    End Sub

    Private Sub ButtonVysledekKontroly_Click(sender As Object, e As EventArgs) Handles ButtonVysledekKontroly.Click

        ' Výsledek kontroly
        Dim cn As New ADODB.Connection
        Dim rsKontrola As New ADODB.Recordset
        cn.Open(con)
        rsKontrola.Open("tblKontrolaDat", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        If rsKontrola.RecordCount = 0 Then
            MsgBox("Kontrola dat bez závad.", MsgBoxStyle.Information, "Systémová zpráva")
            Me.ButtonKontrolaDat.Visible = True
            Me.ButtonVysledekKontroly.Visible = False
        Else
            My.Forms.KontrolaDatCelkova.Show()
            Me.Hide()
        End If

        rsKontrola.Close()
        cn.Close()

    End Sub

    Private Sub DateTimePickerOd_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerOd.ValueChanged

        Me.ButtonKontrolaDat.Enabled = True
        datKontrDatOd = Me.DateTimePickerOd.Value.Date
        DOd = datKontrDatOd
        Me.Validate()

    End Sub

    Private Sub DateTimePickerDo_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerDo.ValueChanged

        Me.ButtonKontrolaDat.Enabled = True
        datKontrDatDo = Me.DateTimePickerDo.Value.Date
        DDo = datKontrDatDo
        Me.Validate()

    End Sub

    Private Sub KontrolaDat_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Cursor = Cursors.WaitCursor

    End Sub

    Private Sub DateTimePickerDo_Validating(sender As Object, e As CancelEventArgs) Handles DateTimePickerDo.Validating

        ' Kontrola, zda datum Do není menší než datum Od
        If DateTime.Compare(datKontrDatDo, datKontrDatOd) < 0 Then
            DateTimePickerDo.Value = DateTimePickerOd.Value
        End If


    End Sub

    Private Sub KontrolaDat_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Me.Visible = True Then
            ' Okno se otvírá
            Cursor = Cursors.Default
            Me.ButtonKonec.Select()
        Else
            ' Okno se zavírá

        End If

    End Sub

    Private Sub DateTimePickerOd_Validating(sender As Object, e As CancelEventArgs) Handles DateTimePickerOd.Validating

        ' Kontrola, zda datum Do není menší než datum Od
        If DateTime.Compare(datKontrDatDo, datKontrDatOd) < 0 Then
            DateTimePickerDo.Value = DateTimePickerOd.Value
        End If

    End Sub


End Class