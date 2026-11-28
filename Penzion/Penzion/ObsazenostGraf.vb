Imports System.ComponentModel

Public Class ObsazenostGraf

    Private DOdPom As Date

    Private Sub ObsazenostGraf_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        'If e.KeyCode = Keys.Left Then

        '    Me.Panel1.Select()
        '    Me.DateTimePickerOd.Select()
        '    'Me.ButtonLeft.PerformClick()
        '    DOd = DOd.AddDays(-1)
        '    Me.DateTimePickerOd.Value = DOd
        '    Call SubGraf()
        '    'Me.Panel1.Select()
        'End If

        'If e.KeyCode = Keys.Right Then

        '    Me.Panel1.Select()
        '    Me.DateTimePickerOd.Select()
        '    'Me.ButtonRight.PerformClick()
        '    DOd = DOd.AddDays(1)
        '    Me.DateTimePickerOd.Value = DOd
        '    Call SubGraf()
        '    Me.Panel1.Select()
        'End If

    End Sub

    Private Sub ObsazenostGraf_Load(sender As Object, e As EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

        ' Výpočet datumů na jednotlivé dny v týdnu

        If DOd = #12:00:00 AM# Then
            DOd = Date.Now
        Else
            DOd = Date.Now
        End If

        Me.DateTimePickerOd.Value = DOd


        Call SubVybaveniPokoju()
        Call SubGraf()
        Call SubControls()

        'ButtonRight.Select()
        Me.Panel1.Select()

    End Sub

    Private Sub DateTimePickerOd_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerOd.ValueChanged

        DOd = Me.DateTimePickerOd.Value.Date

        Call SubGraf()

    End Sub

    Private Sub ButtonRight_Click(sender As Object, e As EventArgs) Handles ButtonRight.Click

        Me.Panel1.Select()
        Me.DateTimePickerOd.Select()
        DOd = DOd.AddDays(1)
        Me.DateTimePickerOd.Value = DOd
        Call SubGraf()
        Me.Panel1.Select()

    End Sub

    Private Sub ButtonLeft_Click(sender As Object, e As EventArgs) Handles ButtonLeft.Click

        Me.Panel1.Select()
        Me.DateTimePickerOd.Select()
        DOd = DOd.AddDays(-1)
        Me.DateTimePickerOd.Value = DOd
        Call SubGraf()
        Me.Panel1.Select()

    End Sub

    Private Sub ButtonDnes_Click(sender As Object, e As EventArgs) Handles ButtonDnes.Click

        DOd = Date.Today
        DDo = DOd
        Me.DateTimePickerOd.Value = DOd

    End Sub

    Sub SubGraf()

        Me.Label1.Text = DOd & " (" & DOd.ToString("ddd") & ")"

        DOdPom = DOd.AddDays(1)
        Me.Label2.Text = DOdPom & " (" & DOdPom.ToString("ddd") & ")"

        DOdPom = DOd.AddDays(2)
        Me.Label3.Text = DOdPom & " (" & DOdPom.ToString("ddd") & ")"

        DOdPom = DOd.AddDays(3)
        Me.Label4.Text = DOdPom & " (" & DOdPom.ToString("ddd") & ")"

        DOdPom = DOd.AddDays(4)
        Me.Label5.Text = DOdPom & " (" & DOdPom.ToString("ddd") & ")"

        DOdPom = DOd.AddDays(5)
        Me.Label6.Text = DOdPom & " (" & DOdPom.ToString("ddd") & ")"

        DOdPom = DOd.AddDays(6)
        Me.Label7.Text = DOdPom & " (" & DOdPom.ToString("ddd") & ")"

        Call subGrafLoad()
    End Sub

    Sub SubVybaveniPokoju()

        ' Popis vybavení pokojů

        Dim cn As New ADODB.Connection
        Dim rsPokoje As New ADODB.Recordset
        Dim strFilter As String = ""

        cn.Open(con)
        rsPokoje.Open("regPokoje", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        For i As Integer = 10 To 16
            strFilter = "CisloPokoje=" & i
            rsPokoje.Filter = strFilter
            Select Case i
                Case 10
                    Me.Pokoj10.Text = rsPokoje.Fields("PocetLuzek").Value
                    If rsPokoje.Fields("PocetPristylek").Value > 0 Then
                        Me.Pokoj10.Text = Me.Pokoj10.Text & " + " & rsPokoje.Fields("PocetPristylek").Value
                    End If
                    If rsPokoje.Fields("Koupelna").Value = True Then
                        Me.Pokoj10.Text = Me.Pokoj10.Text & " + koupelna"
                    End If
                Case 11
                    Me.Pokoj11.Text = rsPokoje.Fields("PocetLuzek").Value
                    If rsPokoje.Fields("PocetPristylek").Value > 0 Then
                        Me.Pokoj11.Text = Me.Pokoj11.Text & " + " & rsPokoje.Fields("PocetPristylek").Value
                    End If
                    If rsPokoje.Fields("Koupelna").Value = True Then
                        Me.Pokoj11.Text = Me.Pokoj11.Text & " + koupelna"
                    End If
                Case 12
                    Me.Pokoj12.Text = rsPokoje.Fields("PocetLuzek").Value
                    If rsPokoje.Fields("PocetPristylek").Value > 0 Then
                        Me.Pokoj12.Text = Me.Pokoj12.Text & " + " & rsPokoje.Fields("PocetPristylek").Value
                    End If
                    If rsPokoje.Fields("Koupelna").Value = True Then
                        Me.Pokoj12.Text = Me.Pokoj12.Text & " + koupelna"
                    End If
                Case 13
                    Me.Pokoj13.Text = rsPokoje.Fields("PocetLuzek").Value
                    If rsPokoje.Fields("PocetPristylek").Value > 0 Then
                        Me.Pokoj13.Text = Me.Pokoj13.Text & " + " & rsPokoje.Fields("PocetPristylek").Value
                    End If
                    If rsPokoje.Fields("Koupelna").Value = True Then
                        Me.Pokoj13.Text = Me.Pokoj13.Text & " + koupelna"
                    End If
                Case 14
                    Me.Pokoj14.Text = rsPokoje.Fields("PocetLuzek").Value
                    If rsPokoje.Fields("PocetPristylek").Value > 0 Then
                        Me.Pokoj14.Text = Me.Pokoj14.Text & " + " & rsPokoje.Fields("PocetPristylek").Value
                    End If
                    If rsPokoje.Fields("Koupelna").Value = True Then
                        Me.Pokoj14.Text = Me.Pokoj14.Text & " + koupelna"
                    End If
                Case 15
                    Me.Pokoj15.Text = rsPokoje.Fields("PocetLuzek").Value
                    If rsPokoje.Fields("PocetPristylek").Value > 0 Then
                        Me.Pokoj15.Text = Me.Pokoj15.Text & " + " & rsPokoje.Fields("PocetPristylek").Value
                    End If
                    If rsPokoje.Fields("Koupelna").Value = True Then
                        Me.Pokoj15.Text = Me.Pokoj15.Text & " + koupelna"
                    End If
                Case 16
                    Me.Pokoj16.Text = rsPokoje.Fields("PocetLuzek").Value
                    If rsPokoje.Fields("PocetPristylek").Value > 0 Then
                        Me.Pokoj16.Text = Me.Pokoj16.Text & " + " & rsPokoje.Fields("PocetPristylek").Value
                    End If
                    If rsPokoje.Fields("Koupelna").Value = True Then
                        Me.Pokoj16.Text = Me.Pokoj16.Text & " + koupelna"
                    End If
            End Select
        Next

        For i As Integer = 21 To 22
            strFilter = "CisloPokoje=" & i
            rsPokoje.Filter = strFilter
            Select Case i
                Case 21
                    Me.Pokoj21.Text = rsPokoje.Fields("PocetLuzek").Value
                    If rsPokoje.Fields("PocetPristylek").Value > 0 Then
                        Me.Pokoj21.Text = Me.Pokoj21.Text & " + " & rsPokoje.Fields("PocetPristylek").Value
                    End If
                    If rsPokoje.Fields("Koupelna").Value = True Then
                        Me.Pokoj21.Text = Me.Pokoj21.Text & " + koupelna"
                    End If
                Case 22
                    Me.Pokoj22.Text = rsPokoje.Fields("PocetLuzek").Value
                    If rsPokoje.Fields("PocetPristylek").Value > 0 Then
                        Me.Pokoj22.Text = Me.Pokoj22.Text & " + " & rsPokoje.Fields("PocetPristylek").Value
                    End If
                    If rsPokoje.Fields("Koupelna").Value = True Then
                        Me.Pokoj22.Text = Me.Pokoj22.Text & " + koupelna"
                    End If
            End Select
        Next

        For i As Integer = 31 To 35
            strFilter = "CisloPokoje=" & i
            rsPokoje.Filter = strFilter
            Select Case i
                Case 31
                    Me.Pokoj31.Text = rsPokoje.Fields("PocetLuzek").Value
                    If rsPokoje.Fields("PocetPristylek").Value > 0 Then
                        Me.Pokoj31.Text = Me.Pokoj31.Text & " + " & rsPokoje.Fields("PocetPristylek").Value
                    End If
                    If rsPokoje.Fields("Koupelna").Value = True Then
                        Me.Pokoj31.Text = Me.Pokoj31.Text & " + koupelna"
                    End If
                Case 32
                    Me.Pokoj32.Text = rsPokoje.Fields("PocetLuzek").Value
                    If rsPokoje.Fields("PocetPristylek").Value > 0 Then
                        Me.Pokoj32.Text = Me.Pokoj32.Text & " + " & rsPokoje.Fields("PocetPristylek").Value
                    End If
                    If rsPokoje.Fields("Koupelna").Value = True Then
                        Me.Pokoj32.Text = Me.Pokoj32.Text & " + koupelna"
                    End If
                Case 33
                    Me.Pokoj33.Text = rsPokoje.Fields("PocetLuzek").Value
                    If rsPokoje.Fields("PocetPristylek").Value > 0 Then
                        Me.Pokoj33.Text = Me.Pokoj33.Text & " + " & rsPokoje.Fields("PocetPristylek").Value
                    End If
                    If rsPokoje.Fields("Koupelna").Value = True Then
                        Me.Pokoj33.Text = Me.Pokoj33.Text & " + koupelna"
                    End If
                Case 34
                    Me.Pokoj34.Text = rsPokoje.Fields("PocetLuzek").Value
                    If rsPokoje.Fields("PocetPristylek").Value > 0 Then
                        Me.Pokoj34.Text = Me.Pokoj34.Text & " + " & rsPokoje.Fields("PocetPristylek").Value
                    End If
                    If rsPokoje.Fields("Koupelna").Value = True Then
                        Me.Pokoj34.Text = Me.Pokoj34.Text & " + koupelna"
                    End If
                Case 35
                    Me.Pokoj35.Text = rsPokoje.Fields("PocetLuzek").Value
                    If rsPokoje.Fields("PocetPristylek").Value > 0 Then
                        Me.Pokoj35.Text = Me.Pokoj35.Text & " + " & rsPokoje.Fields("PocetPristylek").Value
                    End If
                    If rsPokoje.Fields("Koupelna").Value = True Then
                        Me.Pokoj35.Text = Me.Pokoj35.Text & " + koupelna"
                    End If
            End Select
        Next
        rsPokoje.Close()
        cn.Close()


    End Sub

    Private Sub ObsazenostGraf_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Cursor = Cursors.WaitCursor
    End Sub

    Private Sub ObsazenostGraf_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        My.Forms.PrehledObjednavek.Show()
    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click
        Me.Close()
    End Sub

    Private Sub ObsazenostGraf_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default

    End Sub


End Class