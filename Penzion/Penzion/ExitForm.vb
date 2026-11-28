Public Class ExitForm


    Private strTextKonec As String = ""

    Private Sub ButtonAno_Click(sender As System.Object, e As System.EventArgs) Handles ButtonAno.Click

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
        Call subCopyToDropbox()

        If strCalendarAuto = True And strZmenaDat = True Then
            Me.LabelCalendar.Visible = True
        Else
            Me.LabelCalendar.Visible = False
        End If

        Call ZalohovaniRights()


        '' Velikost okna
        'Me.Size = New Size(450, 220)

        '' Nastavení umístění tlačítek
        'Select Case admZalohovani

        '    Case 1, 4
        '        Me.ButtonZaloha.Visible = True

        '        Me.ButtonAno.Location = New Point(25, 74)
        '        Me.ButtonNe.Location = New Point(160, 74)
        '        Me.ButtonZaloha.Location = New Point(295, 74)

        '    Case Else
        '        Me.ButtonZaloha.Visible = False

        '        Me.ButtonAno.Location = New Point(80, 74)
        '        Me.ButtonNe.Location = New Point(245, 74)

        'End Select

        Call subToConfigTxt()
        'Call subZapsaniZalohy()

        Me.ButtonAno.Select()

    End Sub

    Private Sub FormExit_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        '' F2 - Zrušit ukončení
        'If e.KeyCode = Keys.F2 Then
        '    Cursor = Cursors.WaitCursor
        '    ' Návratový kód
        '    strFilterObjednavek = "Aktualni"
        '    My.Forms.PrehledObjednavek.Show()
        '    Me.Close()
        'End If

        ' F3 - Zálohovat a ukončit
        If e.KeyCode = Keys.F3 Then
            Select Case admZalohovani
                Case 1, 4
                    Me.Hide()
                    Call subZaloha()
                    'strTextKonec = "KONEC PROGRAMU (se zálohováním dat)"
                    strTextKonec = "KONEC PROGRAMU (se zálohováním dat do " & prgLastBackupFile & ")"
                    Call subKonecAplikace()
            End Select

        End If

        ' ENTER - Ukončit program
        If e.KeyCode = Keys.Enter Then
            strTextKonec = "KONEC PROGRAMU"
            Call subKonecAplikace()
        End If

    End Sub

    Private Sub ButtonZaloha_Click(sender As Object, e As EventArgs) Handles ButtonZaloha.Click

        Try

            Me.Hide()
            Call subZaloha()
            strTextKonec = "KONEC PROGRAMU (se zálohováním dat do " & prgLastBackupFile & ")"
            Call subKonecAplikace()

        Catch ex As System.Exception

            Application.Exit()

        End Try

    End Sub

    Private Sub subKonecAplikace()

        Try

            'Call subToConfigTxt()
            'Call subZapsaniZalohy()

            ' -----  VYPNUTÝ KALENDÁŘ  -----
            ''''''strCalendarAutoOrMan = True
            ''''''Call endCalendar()

            Call subLog(strTextKonec, "", "")

            Call subCopyToDropbox()

            Application.ExitThread()

        Catch ex As System.Exception

            'Application.ExitThread()
            Application.Exit()

        End Try

    End Sub



End Class