Public Class ZalohaObnova

    Private Sub ZalohaObnova_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        My.Forms.Sluzby.Show()

    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub ButtonZaloha_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonZaloha.Click

        Cursor = Cursors.WaitCursor
        Call subZaloha()

    End Sub

    Private Sub ButtonObnova_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonObnova.Click

        Me.Hide()
        My.Forms.Obnova.Show()

    End Sub

    Private Sub ZalohaObnova_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        ' Načtení zálohy z tblPrepinace
        Call subNacteniNazvuADatumuZalohy()

        'Dim cn As New ADODB.Connection
        'Dim rsPrepinace As New ADODB.Recordset
        'cn.Open(con)
        'rsPrepinace.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)
        'If Not IsDBNull(rsPrepinace.Fields("DatumZalohy").Value) Then prgLastBackupDate = rsPrepinace.Fields("DatumZalohy").Value         ' datum souboru poslední zálohy
        'If Not IsDBNull(rsPrepinace.Fields("JmenoZalohy").Value) Then prgLastBackupFile = rsPrepinace.Fields("JmenoZalohy").Value        ' jméno souboru poslední zálohy

        'rsPrepinace.Close()
        'cn.Close()

        ''Me.TextBoxDatumPoslednihoZalohovani.Text = prgLastBackupDate

        'Me.TextBoxDatumPoslednihoZalohovani.Text = prgLastBackupDate
        'Me.TextBoxDatumPoslednihoZalohovani.TextAlign = HorizontalAlignment.Left


        ' Přístupová práva
        If admZalohovani = 1 Or admZalohovani = 4 Then
            Me.ButtonZaloha.Enabled = True
            Me.ButtonObnova.Enabled = True
        Else
            Me.ButtonZaloha.Enabled = False
            Me.ButtonObnova.Enabled = False
        End If

    End Sub

    Private Sub ZalohaObnova_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Cursor = Cursors.WaitCursor

    End Sub

    Private Sub ZalohaObnova_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged

        If Me.Visible = True Then
            ' Objednavka se otvírá

            Call subNacteniNazvuADatumuZalohy()
            Me.TextBoxDatumPoslednihoZalohovani.Text = prgLastBackupDate
            Me.TextBoxDatumPoslednihoZalohovani.TextAlign = HorizontalAlignment.Left

        Else
            ' Objednavka se zavírá

        End If

    End Sub

    Private Sub ZalohaObnova_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub
End Class