Imports System.ComponentModel

Public Class Servis

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click
        Me.Close()
    End Sub

    Private Sub ButtonZakaznici_Click(sender As Object, e As EventArgs) Handles ButtonZakaznici.Click

        Cursor = Cursors.WaitCursor
        Me.Hide()
        My.Forms.ServisZakaznik.Show()

    End Sub

    Private Sub ButtonObjednavky_Click(sender As Object, e As EventArgs) Handles ButtonObjednavky.Click

        Cursor = Cursors.WaitCursor
        Me.Hide()
        My.Forms.ServisObjednavka.Show()

    End Sub

    Private Sub ButtonObsazenost_Click(sender As Object, e As EventArgs) Handles ButtonObsazenost.Click

        Cursor = Cursors.WaitCursor
        Me.Hide()
        My.Forms.ServisObsazenost.Show()

    End Sub

    Private Sub ButtonPaltbyPoPokojich_Click(sender As Object, e As EventArgs) Handles ButtonPaltbyPoPokojich.Click

        Cursor = Cursors.WaitCursor
        Me.Hide()
        My.Forms.ServisPlatbyPoPokojich.Show()

    End Sub

    Private Sub ButtonPlatbySouhrn_Click(sender As Object, e As EventArgs) Handles ButtonPlatbySouhrn.Click

        Cursor = Cursors.WaitCursor
        Me.Hide()
        My.Forms.ServisPlatbySouhrn.Show()

    End Sub

    Private Sub ButtonKonstanty_Click(sender As Object, e As EventArgs) Handles ButtonKonstanty.Click

        Cursor = Cursors.WaitCursor
        My.Forms.Konstanty.Show()
        Me.Hide()

    End Sub

    Private Sub ButtonUbytovaciKniha_Click(sender As Object, e As EventArgs) Handles ButtonUbytovaciKniha.Click

        Cursor = Cursors.WaitCursor
        My.Forms.ServisUbytovaciKniha.Show()
        Me.Hide()

    End Sub

    Private Sub Servis_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        Call subCopyToDiskGoogle()
        My.Forms.Sluzby.Show()

    End Sub

    Private Sub Servis_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Cursor = Cursors.WaitCursor

    End Sub

    Private Sub ButtonStatistika_Click(sender As Object, e As EventArgs) Handles ButtonStatistika.Click
        Cursor = Cursors.WaitCursor
        My.Forms.ServisStatistika.Show()
        Me.Hide()

    End Sub

    Private Sub ButtonVycisteniUbytKniha_Click(sender As Object, e As EventArgs) Handles ButtonVycisteniUbytKniha.Click

        If MsgBox("Budou porovnány záznamy v evidenci Objednávek a v Ubytovací knize." & vbCrLf _
                      & "Pokud neexistuje záznam v evidenci Objednávek bude odstraněn i z Ubytovací knihy." & vbCrLf _
                      & "Opravdu chceš spustit opravu tabulky Ubytovací kniha?", 292, "Systémová zpráva") = vbNo Then Exit Sub

        Cursor = Cursors.WaitCursor

        DOd = #01/01/0001#
        DDo = #01/01/0001#

        Call SubVycisteniUbytovaciKniha(True)

        Cursor = Cursors.Default

        If strPocetSmazanychZaznamu = 0 Then
            MsgBox("Vyčištění Ubytovaci knihy bez závad", MsgBoxStyle.Information, "Systémová zpráva")
        End If

    End Sub

    Private Sub ButtonZalohaProjektu_Click(sender As Object, e As EventArgs) Handles ButtonZalohaProjektu.Click

        Cursor = Cursors.WaitCursor

        Dim cn As New ADODB.Connection
        Dim rsKonst As New ADODB.Recordset

        cn.Open(con)
        rsKonst.Open("tblKonstanty", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        If rsKonst.BOF And rsKonst.EOF Then rsKonst.AddNew()
        rsKonst.Fields("CestaProjectSource").Value = strProjectSource
        rsKonst.Fields("CestaProjectDestination").Value = strProjectDestination
        rsKonst.Update()

        rsKonst.Close()
        cn.Close()


        My.Forms.ZalohaKoduProjektu.Show()
        Me.Hide()

    End Sub

    Private Sub ButtonPomocna_Click(sender As Object, e As EventArgs) Handles ButtonPomocna.Click
        My.Forms.Pomocny.Show()
        My.Forms.Pomocny.WindowState = FormWindowState.Maximized
        Me.Hide()
    End Sub

    Private Sub Servis_Load(sender As Object, e As EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

    End Sub

    Private Sub Servis_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        ' Vynucený Konec programu
        If e.Control AndAlso e.KeyCode.Delete Then
            Call SubExit()
        End If
    End Sub

    Private Sub ButtonPorovnani_Click(sender As Object, e As EventArgs) Handles ButtonPorovnani.Click

        If MsgBox("Budou porovnány záznamy v evidenci Zákazníků a v Ubytovací knize." & vbCrLf _
                    & "Pokud neexistuje záznam v evidenci Zákazníků bude odstraněn i z Ubytovací knihy." & vbCrLf _
                    & "Opravdu chceš spustit opravu tabulky Ubytovací kniha?", 292, "Systémová zpráva") = vbNo Then Exit Sub

        Cursor = Cursors.WaitCursor

        DOd = #01/01/0001#
        DDo = #01/01/0001#

        Call subPorovnaniUkZak(True)
        Call SubDoplneniIDZakaznika()

        My.Forms.Porovnani.Show()

        'Me.Hide()

    End Sub

    Private Sub Servis_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

    Private Sub Servis_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged

        If Me.Visible = True Then
            ' Okno se otvírá

        Else
            ' Okno se zavírá


        End If

    End Sub

    Private Sub ButtonLogy_Click(sender As Object, e As EventArgs) Handles ButtonLogy.Click

        Cursor = Cursors.WaitCursor
        My.Forms.ServisLogQry.Show()
        Me.Hide()

    End Sub



End Class