Public Class Obnova

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub


    Private Sub Obnova_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        'My.Forms.SystemovaZprava2.ShowDialog()
        'Call subCopyToDiskGoogle()
        'My.Forms.ZalohaObnova.Show()

    End Sub

    Private Sub ButtonObnova_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonObnova.Click

        Cursor = Cursors.WaitCursor

        Dim strCestaZaloha As String = ""
        Dim strSouborZaloha As String = ""

        If Me.RadioButtonPosledni.Checked = True Then
            strCestaZaloha = HlavniAdresar & "Zaloha"
            'strCestaZaloha = VratCestuSlozkyZaloha()
            strSouborZaloha = prgLastBackupFile
        End If

        If Me.RadioButtonVybrat.Checked = True Then

            Dim strPrvniZnak As Long
            strPrvniZnak = InStr(1, Me.TextBoxCesta.Text, "Zaloha_")

            ' Soubor nebyl nalezen
            If strPrvniZnak = 0 Then
                MsgBox("Obnova nebyla provedena", 16, "Systémová zpráva")
                Me.Close()
                My.Forms.ZalohaObnova.Show()
                Exit Sub
            End If

            strCestaZaloha = Mid(Me.TextBoxCesta.Text, 1, strPrvniZnak - 1)
            strSouborZaloha = Mid(Me.TextBoxCesta.Text, strPrvniZnak)

        End If

        Call subObnova(strCestaZaloha, strSouborZaloha)

        Me.Hide()

        My.Forms.SystemovaZprava2.ShowDialog()

        Me.Close()

    End Sub

    Private Sub ButtonVybratSoubor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonVybratSoubor.Click

        Dim ofd As New OpenFileDialog

        ' Titulek dialogu
        ofd.Title = "Výběr souboru zálohy"

        ' Soubor a cesta musí existovat
        ofd.CheckFileExists = True
        ofd.CheckPathExists = True

        ' Adresář zobrazený při otevření
        'ofd.InitialDirectory = VratCestuSlozkyZaloha()
        ofd.InitialDirectory = HlavniAdresar & "Zaloha"

        ' Je možno vybrat více souborů?
        ofd.Multiselect = False

        ' Jméno souboru musí odpovídat standardu Windows
        ofd.ValidateNames = True

        ' Zobrazí dialog
        If ofd.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            Array.ForEach(ofd.FileNames, AddressOf Debug.WriteLine)
        End If

        ' Vybere soubor
        Me.TextBoxCesta.Text = ofd.FileName

    End Sub

    Private Sub RadioButtonPosledni_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButtonPosledni.CheckedChanged

        If Me.RadioButtonPosledni.Checked Then
            Me.RadioButtonVybrat.Checked = False
            Me.TextBoxCesta.Enabled = False
            Me.ButtonVybratSoubor.Enabled = False
            Me.TextBoxNazevPosledniZalohy.Enabled = True
            Me.TextBoxNazevPosledniZalohy.ReadOnly = True
        Else
            Me.RadioButtonVybrat.Checked = True
            Me.TextBoxCesta.Enabled = True
            Me.ButtonVybratSoubor.Enabled = True
            Me.TextBoxNazevPosledniZalohy.Enabled = False
        End If

    End Sub

    Private Sub RadioButtonVybrat_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButtonVybrat.CheckedChanged

        If Me.RadioButtonVybrat.Checked Then
            Me.RadioButtonPosledni.Checked = False
            Me.TextBoxCesta.Enabled = True
            Me.ButtonVybratSoubor.Enabled = True
            Me.TextBoxNazevPosledniZalohy.Enabled = False
        Else
            Me.RadioButtonPosledni.Checked = True
            Me.TextBoxCesta.Enabled = False
            Me.ButtonVybratSoubor.Enabled = False
            Me.TextBoxNazevPosledniZalohy.Enabled = True
            Me.TextBoxNazevPosledniZalohy.ReadOnly = True
        End If

    End Sub

    Private Sub Obnova_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        My.Forms.ZalohaObnova.Show()
        Cursor = Cursors.WaitCursor

    End Sub

    Private Sub Obnova_Load(sender As Object, e As EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

        Me.TextBoxNazevPosledniZalohy.Text = prgLastBackupFile

    End Sub

    Private Sub Obnova_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub


End Class