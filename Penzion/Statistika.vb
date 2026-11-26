Public Class Statistika
    Private strLoad As Boolean
    Private VybranaBudova As Integer
    Private test As String
    Private strBudova_1 As Boolean
    Private strBudova_2 As Boolean
    Private strBudova_3 As Boolean

    Private Sub Statistika_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        Call subCopyToDiskGoogle()
        My.Forms.Sluzby.Show()

    End Sub

    Private Sub Statistika_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        strLoad = True

        ' Počítané čtvrtletí dle aktuálního data
        Me.ComboBoxCtvrtleti.Text = Ctvrtleti()

        If Date.Now.Year < 2026 Then

            ComboBoxCtvrtleti.Visible = True
            LabelCtvrtleti.Visible = True

            ComboBoxMesic.Visible = False
            Labelmesic.Visible = False

            ' Počítané čtvrtletí dle aktuálního data
            If Ctvrtleti() = 4 Then
                Me.ComboBoxRok.Text = Year(Now) - 1
            Else
                Me.ComboBoxRok.Text = Year(Now)
            End If

        Else

            If Date.Now.Month = 1 And Date.Now.Year = 2026 Then

                ComboBoxCtvrtleti.Visible = True
                LabelCtvrtleti.Visible = True

                ComboBoxMesic.Visible = False
                Labelmesic.Visible = False

                ' Počítané čtvrtletí dle aktuálního data
                If Ctvrtleti() = 4 Then
                    Me.ComboBoxRok.Text = Year(Now) - 1
                Else
                    Me.ComboBoxRok.Text = Year(Now)
                End If

            Else

                'Výměna položky Čtvrtletí za položku Měsíc
                ComboBoxCtvrtleti.Visible = False
                LabelCtvrtleti.Visible = False

                ComboBoxCtvrtleti.Location = New Point(196, 134)
                LabelCtvrtleti.Location = New Point(145, 137)


                ComboBoxMesic.Visible = True
                Labelmesic.Visible = True

                ComboBoxMesic.Location = New Point(196, 105)
                Labelmesic.Location = New Point(145, 108)


                ' Počítaný měsíc dle aktuálního data
                Me.ComboBoxMesic.Text = Date.Now.Month - 1
                Me.ComboBoxRok.Text = Year(Now)

            End If

        End If




        ' Přístupová práva
        If admVyberProStatVykaz = 1 Then
            Me.ButtonStatistickyVykazVyber.Enabled = True
            Me.ComboBoxRok.Enabled = True
            Me.ComboBoxCtvrtleti.Enabled = True
            Me.ComboBoxMesic.Enabled = True
        Else
            Me.ButtonStatistickyVykazVyber.Enabled = False
            Me.ComboBoxRok.Enabled = False
            Me.ComboBoxCtvrtleti.Enabled = False
            Me.ComboBoxMesic.Enabled = False
        End If

        Me.ProgressBar1.Visible = False

    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub ButtonVypocet_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonVypocet.Click

        Cursor = Cursors.WaitCursor

        'Me.ProgressBar1.Visible = True

        'If strBudova_1 = True And strBudova_2 = True And strBudova_3 = True Then
        '    intVyberBudovu = 7
        'End If

        If strBudova_1 = True And strBudova_2 = True And strBudova_3 = False Then
            intVyberBudovu = 12
        End If

        If strBudova_1 = False And strBudova_2 = False And strBudova_3 = True Then
            intVyberBudovu = 3
        End If

        Call subStatistikaVypis(ComboBoxMesic.Text, ComboBoxRok.Text, intVyberBudovu)

        My.Forms.StatistikaSuma327.QryStatistikaSuma327TableAdapter.Fill(My.Forms.StatistikaSuma327.DataPenzionDataSet.qryStatistikaSuma327)

        My.Forms.StatistikaSuma.Show()
        Me.Hide()

    End Sub

    Private Function Ctvrtleti()

        Dim Dnes As Date
        Dim strCtvrtleti As Integer

        Dnes = Now

        Select Case Month(Dnes)
            Case 1 To 3
                strCtvrtleti = 4
            Case 4 To 6
                strCtvrtleti = 1
            Case 7 To 9
                strCtvrtleti = 2
            Case 10 To 12
                strCtvrtleti = 3
        End Select
        Return strCtvrtleti

    End Function

    Public Function fncVratID_Budovy(ByVal intCisloBudovy As Integer)
        Dim cn As New ADODB.Connection
        Dim rsBud As New ADODB.Recordset

        Dim strFilter As String = ""
        Dim strNazevBudovy As String = ""
        Dim intID_Budovy As Integer = 0

        cn.Open(con)
        rsBud.Open("regBudovy", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)

        strFilter = "CisloBudovy=" & intCisloBudovy
        rsBud.Filter = strFilter
        intID_Budovy = rsBud.Fields("ID").Value

        rsBud.Close()
        cn.Close()
        '

        Return intID_Budovy

    End Function

    Private Sub RadioButtonBudova3_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButtonBudova3.CheckedChanged
        If RadioButtonBudova3.Checked Then
            strBudova_1 = False
            strBudova_2 = False
            strBudova_3 = True
        End If
    End Sub

    Private Sub RadioButtonBudova1a2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButtonBudova1a2.CheckedChanged
        If RadioButtonBudova1a2.Checked Then
            strBudova_1 = True
            strBudova_2 = True
            strBudova_3 = False
        End If
    End Sub

    Private Sub Statistika_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Cursor = Cursors.WaitCursor
    End Sub

    Private Sub ButtonStatistickyVykazVyber_Click(sender As Object, e As EventArgs) Handles ButtonStatistickyVykazVyber.Click

        If MsgBox("Máš nastaven výběr pro Ubytovací knihu?", 36, "Upozornění") = MsgBoxResult.No Then
            Dim strPom As String
            ' Datum pro rok 2026 a další
            Dim strDatumOd As Date
            Dim strDatumDo As Date

            strRok = Year(Now)

            ' Určení datumů v jednotlivých měsících
            Select Case ComboBoxMesic.Text
                Case 1
                    strPom = "1.1." & strRok
                    strDatumOd = CDate(strPom)
                    strPom = "31.1." & strRok
                    strDatumDo = CDate(strPom)
                    strMonth = 1
                Case 2
                    strPom = "1.2." & strRok
                    strDatumOd = CDate(strPom)
                    If JePrestupny(strRok) Then
                        strPom = "29.2." & strRok
                    Else
                        strPom = "28.2." & strRok
                    End If
                    strDatumDo = CDate(strPom)
                    strMonth = 2
                Case 3
                    strPom = "1.3." & strRok
                    strDatumOd = CDate(strPom)
                    strPom = "31.3." & strRok
                    strDatumDo = CDate(strPom)
                    strMonth = 3
                Case 4
                    strPom = "1.4." & strRok
                    strDatumOd = CDate(strPom)
                    strPom = "30.4." & strRok
                    strDatumDo = CDate(strPom)
                    strMonth = 4
                Case 5
                    strPom = "1.5." & strRok
                    strDatumOd = CDate(strPom)
                    strPom = "31.5." & strRok
                    strDatumDo = CDate(strPom)
                    strMonth = 5
                Case 6
                    strPom = "1.6." & strRok
                    strDatumOd = CDate(strPom)
                    strPom = "30.6." & strRok
                    strDatumDo = CDate(strPom)
                    strMonth = 6
                Case 7
                    strPom = "1.7." & strRok
                    strDatumOd = CDate(strPom)
                    strPom = "31.7." & strRok
                    strDatumDo = CDate(strPom)
                    strMonth = 7
                Case 8
                    strPom = "1.8." & strRok
                    strDatumOd = CDate(strPom)
                    strPom = "31.8." & strRok
                    strDatumDo = CDate(strPom)
                    strMonth = 8
                Case 9
                    strPom = "1.9." & strRok
                    strDatumOd = CDate(strPom)
                    strPom = "30.9." & strRok
                    strDatumDo = CDate(strPom)
                    strMonth = 9
                Case 10
                    strPom = "1.10." & strRok
                    strDatumOd = CDate(strPom)
                    strPom = "31.10." & strRok
                    strDatumDo = CDate(strPom)
                    strMonth = 10
                Case 11
                    strPom = "1.11." & strRok
                    strDatumOd = CDate(strPom)
                    strPom = "30.11." & strRok
                    strDatumDo = CDate(strPom)
                    strMonth = 11
                Case 12
                    ' zpracovává se v lednu následujícího roku, proto se vybírá měsíc předchozího roku
                    strRok = strRok - 1
                    strPom = "1.12." & strRok
                    strDatumOd = CDate(strPom)
                    strPom = "31.12." & strRok
                    strDatumDo = CDate(strPom)
                    strMonth = 12
            End Select

            DOd = strDatumOd
            DDo = strDatumDo

            ' 10 nastaví výběr pro všechny budovy v Ubytovací knize dohromady
            strProvozovna = 10

            My.Forms.UbytovaciKnihaKontrola.Show()

            Me.Hide()
            Exit Sub

        End If


        Me.ProgressBar1.Visible = True

        If Me.ComboBoxRok.Text <= 2025 Then
            Call subVyberStatistika(7, Me.ComboBoxCtvrtleti.Text, Me.ComboBoxRok.Text)
        Else
            Call subVyberStatistika(7, Me.ComboBoxMesic.Text, Me.ComboBoxRok.Text)
        End If

        My.Forms.StatistickyVykaz.Show()
        Me.Hide()

    End Sub

    Private Sub Statistika_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged

        If Me.Visible = True Then
            ' Objednavka se otvírá

            Cursor = Cursors.Default
            Me.ButtonKonec.Select()

        Else
            ' Objednavka se zavírá


        End If

    End Sub


End Class