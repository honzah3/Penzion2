Public Class MailVyber
    Private Sub ButtonMail2_Click(sender As Object, e As EventArgs) Handles ButtonMail2.Click

        strID_Mailu = 2
        Call SubNastaveniSMTP()
        My.Forms.Mail.Show()
        Me.Hide()
    End Sub

    Private Sub ButtonMail1_Click(sender As Object, e As EventArgs) Handles ButtonMail1.Click

        strID_Mailu = 1
        Call SubNastaveniSMTP()
        My.Forms.Mail.Show()
        Me.Hide()

    End Sub

    Private Sub ButtonMail3_Click(sender As Object, e As EventArgs) Handles ButtonMail3.Click

        strID_Mailu = 3

        strNovaObjednavka = False
        strNovaObsazenost = False

        Call SubNastaveniSMTP()
        My.Forms.Mail.Show()
        Me.Hide()

    End Sub

    Private Sub ButtonMail4_Click(sender As Object, e As EventArgs) Handles ButtonMail4.Click

        strID_Mailu = 4
        Call SubNastaveniSMTP()
        My.Forms.Mail.Show()
        Me.Hide()
    End Sub

    Private Sub ButtonMail5_Click(sender As Object, e As EventArgs) Handles ButtonMail5.Click

        strID_Mailu = 5
        Call SubNastaveniSMTP()
        My.Forms.Mail.Show()
        Me.Hide()

    End Sub

    Private Sub MailVyber_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        My.Forms.Objednavka.Show()
    End Sub

    Public Sub SubNastaveniSMTP()

        Dim cn As New ADODB.Connection
        Dim rsMail As New ADODB.Recordset

        Dim strFilter As String = ""

        cn.Open(con)
        rsMail.Open("tblMail", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

        strFilter = "ID=" & strID_Mailu
        rsMail.Filter = strFilter

        If IsDBNull(rsMail.Fields("SMTP").Value) Then
            MsgBox("Není nastaven SMTP server." & vbCrLf & "Mail nelze odeslat.", MsgBoxStyle.Critical, "Systémová zpráva")
        Else
            strSMTP = rsMail.Fields("SMTP").Value
        End If

        If IsDBNull(rsMail.Fields("Port").Value) Then
            MsgBox("Není nastaven SMTP Port." & vbCrLf & "Mail nelze odeslat.", MsgBoxStyle.Critical, "Systémová zpráva")
        Else
            strPort = rsMail.Fields("Port").Value
        End If

        If IsDBNull(rsMail.Fields("DomenaLogin").Value) Then
            MsgBox("Není nastaven login domény." & vbCrLf & "Mail nelze odeslat.", MsgBoxStyle.Critical, "Systémová zpráva")
        Else
            strMailLogin = rsMail.Fields("DomenaLogin").Value
        End If

        If IsDBNull(rsMail.Fields("DomenaPassword").Value) Then
            MsgBox("Není nastaveno heslo domény." & vbCrLf & "Mail nelze odeslat.", MsgBoxStyle.Critical, "Systémová zpráva")
        Else
            strMailPassword = rsMail.Fields("DomenaPassword").Value
        End If

        rsMail.Close()
        cn.Close()

    End Sub

    Private Sub MailVyber_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default

    End Sub

    Private Sub MailVyber_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged

        If Me.Visible = True Then
            ' Okno se otvírá

        Else
            ' Okno se zavírá


        End If


    End Sub

    Private Sub MailVyber_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        'Call subCopyToDiskGoogle()
    End Sub

    Private Sub MailVyber_Load(sender As Object, e As EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

    End Sub


End Class
