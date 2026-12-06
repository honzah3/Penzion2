Public Class FormExit
    Private strTextKonec As String = ""

    Private Sub ButtonAno_Click(sender As System.Object, e As System.EventArgs) Handles ButtonAno.Click

        Cursor = Cursors.WaitCursor

        Call subPrihlasenyUzivatel("KONEC")

        strTextKonec = "KONEC PROGRAMU"

        Call subKonecAplikace()

    End Sub

    Private Sub FormExit_Activated(sender As Object, e As System.EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonAno.Focus()

    End Sub

    Private Sub ButtonNe_Click(sender As System.Object, e As System.EventArgs) Handles ButtonNe.Click

        ' Návratový kód
        strFilterObjednavek = "Aktualni"

        My.Forms.PrehledObjednavek.Show()
        Me.Close()

    End Sub

    Private Sub FormExit_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        Me.AutoScaleMode = AutoScaleMode.Dpi

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        ''''''''''''''''''''''''''''''''''''''''''''''
        ' Otestování přepínačů pro výběr kalendář
        ''''''''''''''''''''''''''''''''''''''''''''''

        Dim cn As New ADODB.Connection
        Dim rsPrep As New ADODB.Recordset
        Dim strCalendarAuto As Boolean

        cn.Open(con)
        rsPrep.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

        strCalendarAuto = rsPrep.Fields("CalendarAuto").Value

        rsPrep.Close()
        cn.Close()

        If strCalendarAuto = True And strZmenaDat = True Then
            Me.LabelCalendar.Visible = True
        Else
            Me.LabelCalendar.Visible = False
        End If

        'Call ZalohovaniRights()


        '' Velikost okna
        'Me.Size = New Size(450, 220)

        ''' Nastavení umístění tlačítek
        'Select Case admZalohovani

        '' vycentrování umístění položky
        ''Dim strPolozkaSirka As Integer = Me.LabelZavazneObjednano.Size.Width
        ''Dim strX As Integer = strFormSirka / 2 - strPolozkaSirka / 2
        ''Dim strY As Integer = Me.LabelZavazneObjednano.Location.Y
        ''Me.LabelZavazneObjednano.Location = New Point(strX, strY)

        '    Case 1, 4
        'Me.ButtonZaloha.Visible = True

        '        '        Me.ButtonAno.Location = New Point(25, 74)
        '        '        Me.ButtonNe.Location = New Point(160, 74)
        '        '        Me.ButtonZaloha.Location = New Point(295, 74)

        '    Case Else
        '        Me.ButtonZaloha.Visible = False

        '        Dim strFormSirka As Integer = Me.Width
        '        Dim strPolozkaSirka As Integer = Me.ButtonAno.Size.Width
        '        Dim strX As Integer = strFormSirka / 2 - 175
        '        Dim strY As Integer = Me.ButtonAno.Location.Y
        '        Me.ButtonAno.Location = New Point(strX, strY)

        '        strX = strFormSirka / 2 + 25
        '        strY = Me.ButtonNe.Location.Y
        '        Me.ButtonNe.Location = New Point(strX, strY)

        'End Select

        Me.Label2.Text = My.Application.Info.Copyright


        Call subToConfigTxt()

               Me.ButtonAno.Select()

    End Sub

    Private Sub FormExit_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        ' F3 - Zálohovat a ukončit
        If e.KeyCode = Keys.F3 Then
            Select Case admZalohovani
                Case 1, 4
                    Cursor = Cursors.WaitCursor
                    'Me.Hide()

                    Call subPrihlasenyUzivatel("KONEC")

                    Call subZaloha()
                    strTextKonec = "KONEC PROGRAMU (se zálohováním dat do " & prgLastBackupFile & ")"

                    Call subKonecAplikace()
            End Select

        End If

        ' ENTER - Ukončit program
        If e.KeyCode = Keys.Enter Then
            Cursor = Cursors.WaitCursor

            Call subPrihlasenyUzivatel("KONEC")

            strTextKonec = "KONEC PROGRAMU"

            Call subKonecAplikace()
        End If

    End Sub

    Private Sub ButtonZaloha_Click(sender As Object, e As EventArgs) Handles ButtonZaloha.Click

        Try

            Cursor = Cursors.WaitCursor
            'Me.Hide()

            Call subPrihlasenyUzivatel("KONEC")

            Call subZaloha()
            strTextKonec = "KONEC PROGRAMU (se zálohováním dat do " & prgLastBackupFile & ")"

            Call subKonecAplikace()

        Catch ex As System.Exception

            Application.Exit()

        End Try

    End Sub

    Private Sub subKonecAplikace()

        Try

            Cursor = Cursors.WaitCursor

            SystemovaZprava4.Show()
            SystemovaZprava4.Refresh()

            Application.DoEvents() ' vynutí překreslení formuláře/labelu

            Call subToConfigTxt()
            Call subZapsaniZalohy()

            ' Zápis do kalendáře (TRUE generováno automaticky, FALSE generováno manuálně)
            strCalendarAutoOrMan = True
            Call endCalendar()

            Call subLog(strTextKonec, "", "")
            Call subCopyToDiskGoogle()

            ' Vymaže přihlášeného uživatele z tabulky tblPrepinace
            Call subPrihlasenyUzivatel("KONEC")

            Application.ExitThread()

        Catch ex As System.Exception

            'Application.ExitThread()
            Application.Exit()

        End Try

    End Sub

End Class