Public Class Ciselniky

    Private Sub ButtonPokoje_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonPokoje.Click

        Cursor = Cursors.WaitCursor
        strPokojeClosed = "ciselniky"

        My.Forms.Pokoje.Show()

        ' Přístupová práva
        Call PokojeRights()

        Me.Hide()

    End Sub

    Private Sub Ciselniky_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        Call subCopyToDiskGoogle()
        Cursor = Cursors.WaitCursor
        My.Forms.Sluzby.Show()

    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub ButtonBudovy_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonBudovy.Click

        strUbytovaciKapacita = False

        Cursor = Cursors.WaitCursor
        My.Forms.Budovy.Show()

        ' Přístupová práva
        Call BudovyRights()

        Me.Hide()

    End Sub

    Private Sub ButtonTypPokoje_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonTypPokoje.Click

        Cursor = Cursors.WaitCursor
        My.Forms.TypPokoje.Show()

        Me.Hide()

    End Sub

    Private Sub ButtonKomunikace_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKomunikace.Click

        Cursor = Cursors.WaitCursor
        My.Forms.Komunikace.Show()

        Me.Hide()

    End Sub

    Private Sub ButtonPlacenoKomu_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonPlacenoKomu.Click

        Cursor = Cursors.WaitCursor
        My.Forms.PlacenoKomu.Show()

        Me.Hide()

    End Sub

    Private Sub ButtonZakaznikKategorie_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonZakaznikKategorie.Click

        Cursor = Cursors.WaitCursor
        My.Forms.ZakaznikKategorie.Show()

        Me.Hide()

    End Sub

    Private Sub ButtonZpusobUhraby_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonZpusobUhraby.Click

        Cursor = Cursors.WaitCursor
        My.Forms.ZpusobUhrady.Show()

        Me.Hide()

    End Sub

    Private Sub ButtonPrava_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonPrava.Click

        Cursor = Cursors.WaitCursor
        My.Forms.Prava.Show()

        Me.Hide()

    End Sub

    Private Sub ButtonZeme_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonZeme.Click

        Cursor = Cursors.WaitCursor
        My.Forms.Zeme.Show()

        Me.Hide()

    End Sub

    Private Sub ButtonPSC_Click(sender As Object, e As EventArgs) Handles ButtonPSC.Click

        Cursor = Cursors.WaitCursor
        My.Forms.PSC.Show()

        Me.Hide()

    End Sub

    Private Sub Ciselniky_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Cursor = Cursors.WaitCursor
    End Sub

    Private Sub ButtonMail_Click(sender As Object, e As EventArgs) Handles ButtonMail.Click

        Select Case admCiselniky

            Case 1, 4
                My.Forms.MailNastaveniPolozek.Show()
                Me.Hide()

            Case Else

                MsgBox("Přístup odepřen", MsgBoxStyle.Information, "Systémová zpráva")
        End Select

    End Sub

    Private Sub ButtonSMTP_Click(sender As Object, e As EventArgs) Handles ButtonSMTP.Click

        Select Case admCiselniky

            Case 1, 4
                My.Forms.MailSMTP.Show()
                Me.Hide()

            Case Else

                MsgBox("Přístup odepřen", MsgBoxStyle.Information, "Systémová zpráva")
        End Select

    End Sub


    Private Sub Ciselniky_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

    Private Sub Ciselniky_Load(sender As Object, e As EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

    End Sub



End Class