Public Class Pokoje

    Private Sub RegPokojeBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RegPokojeBindingNavigatorSaveItem.Click

        Try
            Me.Validate()
            Me.RegPokojeBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As Exception
            MsgBox("Záznam nebyl uložen!!!" & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Systémová zpráva")
        End Try

    End Sub

    Private Sub Pokoje_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        Call subCopyToDiskGoogle()
        If strPokojeClosed = "ciselniky" Then
            My.Forms.Ciselniky.Show()
        Else
            My.Forms.Sluzby.Show()
        End If

    End Sub

    Private Sub Pokoje_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Me.Validate()
        Me.RegPokojeBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
        Cursor = Cursors.WaitCursor
        Call ZapisDoBudovy()
    End Sub

    Private Sub Pokoje_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        'Call subCopyFromDiskGoogle()
        'TODO: This line of code loads data into the 'DataPenzionDataSet.regTypPokoje' table. You can move, or remove it, as needed.
        Me.RegTypPokojeTableAdapter.Fill(Me.DataPenzionDataSet.regTypPokoje)
        'TODO: This line of code loads data into the 'DataPenzionDataSet.regBudovy' table. You can move, or remove it, as needed.
        Me.RegBudovyTableAdapter.Fill(Me.DataPenzionDataSet.regBudovy)
        'TODO: This line of code loads data into the 'DataPenzionDataSet.regPokoje' table. You can move, or remove it, as needed.
        Me.RegPokojeTableAdapter.Fill(Me.DataPenzionDataSet.regPokoje)

        Dim cn As New ADODB.Connection
        Dim rsBud As New ADODB.Recordset
        Dim rsPok As New ADODB.Recordset

        Dim strPocetPokoju As Integer = 0
        Dim strPocetLuzek As Integer = 0
        Dim strPocetPristylek As Integer = 0
        Dim strCisloPokojeOd As Integer = 0
        Dim strCisloPokojeDo As Integer = 0

        cn.Open(con)
        rsBud.Open("regBudovy", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

        If Not rsBud.EOF And Not rsBud.BOF Then

            Me.TextBoxBudova1.Text = rsBud.Fields("Budova").Value
            Me.TextBoxLuzka1.Text = rsBud.Fields("PocetLuzek").Value
            Me.TextBoxPristylka1.Text = rsBud.Fields("PocetPristylek").Value
            rsBud.MoveNext()

            Me.TextBoxBudova2.Text = rsBud.Fields("Budova").Value
            Me.TextBoxLuzka2.Text = rsBud.Fields("PocetLuzek").Value
            Me.TextBoxPristylka2.Text = rsBud.Fields("PocetPristylek").Value
            rsBud.MoveNext()

            Me.TextBoxBudova3.Text = rsBud.Fields("Budova").Value
            Me.TextBoxLuzka3.Text = rsBud.Fields("PocetLuzek").Value
            Me.TextBoxPristylka3.Text = rsBud.Fields("PocetPristylek").Value

        End If

        rsBud.Close()
        cn.Close()


    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub ZapisDoBudovy()

        Dim cn As New ADODB.Connection
        Dim rsBud As New ADODB.Recordset
        Dim rsPok As New ADODB.Recordset

        Dim strFilter As String
        Dim strPocetPokoju As Integer = 0
        Dim strPocetLuzek As Integer = 0
        Dim strPocetPristylek As Integer = 0
        Dim strCisloPokojeOd As Integer = 0
        Dim strCisloPokojeDo As Integer = 0

        cn.Open(con)
        rsBud.Open("regBudovy", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
        rsPok.Open("regPokoje", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

        Do While Not rsBud.EOF

            strFilter = "ID_Budova=" & rsBud.Fields("ID").Value
            rsPok.Filter = strFilter

            If Not rsPok.EOF Then
                rsPok.MoveFirst()
                strCisloPokojeOd = rsPok.Fields("CisloPokoje").Value
                rsPok.MoveLast()
                strCisloPokojeDo = rsPok.Fields("CisloPokoje").Value
                rsPok.MoveFirst()

                Do While Not rsPok.EOF
                    strPocetPokoju = strPocetPokoju + 1
                    strPocetLuzek = strPocetLuzek + rsPok.Fields("PocetLuzek").Value

                    If Not IsDBNull(rsPok.Fields("PocetPristylek").Value) Then
                        strPocetPristylek = strPocetPristylek + rsPok.Fields("PocetPristylek").Value
                    End If

                    If strCisloPokojeOd > rsPok.Fields("CisloPokoje").Value Then
                        strCisloPokojeOd = rsPok.Fields("CisloPokoje").Value
                    End If

                    If strCisloPokojeDo < rsPok.Fields("CisloPokoje").Value Then
                        strCisloPokojeDo = rsPok.Fields("CisloPokoje").Value
                    End If

                    rsPok.MoveNext()
                Loop
            End If


            rsBud.Fields("PocetPokoju").Value = strPocetPokoju
            rsBud.Fields("PocetLuzek").Value = strPocetLuzek
            rsBud.Fields("PocetPristylek").Value = strPocetPristylek
            rsBud.Fields("CisloPokojeOd").Value = strCisloPokojeOd
            rsBud.Fields("CisloPokojeDo").Value = strCisloPokojeDo
            rsBud.Update()

            strPocetPokoju = 0
            strPocetLuzek = 0
            strPocetPristylek = 0
            strCisloPokojeOd = 0
            strCisloPokojeDo = 0

            rsBud.MoveNext()
        Loop

        rsBud.Close()
        rsPok.Close()
        cn.Close()


    End Sub

    Private Sub Pokoje_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

    Private Sub Pokoje_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Me.Visible = True Then
            ' Okno se otvírá

        Else
            ' Okno se zavírá


        End If

    End Sub
End Class