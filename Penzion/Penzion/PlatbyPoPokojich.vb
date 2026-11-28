Public Class PlatbyPoPokojich

    Private Sub TblPlatbyZaUbytovaniBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblPlatbyZaUbytovaniBindingNavigatorSaveItem.Click

        Try
            Me.Validate()
            Me.TblPlatbyZaUbytovaniSouhrnBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As Exception
            MsgBox("Záznam nebyl uložen!!!" & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Systémová zpráva")
        End Try

    End Sub

    Private Sub PlatbyPoPokojich_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

        Dim source1 As New BindingSource
        Dim strFilter As String

        source1.DataSource = Me.TblPlatbyZaUbytovaniBindingSource
        strFilter = "ID_Obj=" & strID_Objednavka
        source1.Filter = strFilter

        Me.TblPlatbyZaUbytovaniDataGridView.DataSource = source1
        source1.Sort = "Pokoj"
        Me.TblPlatbyZaUbytovaniBindingNavigator.BindingSource = source1

        ''''''''''''''''''''''''''''''''''''''''''''''''''
        ' Výpočet součtů plateb podle budov
        ''''''''''''''''''''''''''''''''''''''''''''''''''
        Dim strPlatbaBudova1 As Integer = 0
        Dim strPlatbaBudova2 As Integer = 0
        Dim strPlatbaBudova3 As Integer = 0


        Dim cn As New ADODB.Connection
        Dim rsPla As New ADODB.Recordset
        Dim rsBud As New ADODB.Recordset

        cn.Open(con)

        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        ' Zjištění, zda je ZAPLACENO a zda je CENA ZA CELÝ DŮM nebo výpočet po pokojích
        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        rsPla.Open("tblPlatbyZaUbytovani", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
        rsBud.Open("regBudovy", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

        ' Platba Budova 1
        strFilter = "ID_Obj=" & strID_Objednavka & " AND " & "ID_Bud=1"
        rsPla.Filter = strFilter
        Do While Not rsPla.EOF
            strPlatbaBudova1 = strPlatbaBudova1 + rsPla.Fields("Platba_Dospeli").Value
            strPlatbaBudova1 = strPlatbaBudova1 + rsPla.Fields("Platba_Deti_6_15").Value
            strPlatbaBudova1 = strPlatbaBudova1 + rsPla.Fields("Platba_Deti_2_6").Value
            strPlatbaBudova1 = strPlatbaBudova1 + rsPla.Fields("Platba_Deti_0_2").Value
            strPlatbaBudova1 = strPlatbaBudova1 + rsPla.Fields("Platba_Pes").Value
            strPlatbaBudova1 = strPlatbaBudova1 + rsPla.Fields("Platba_Pristylka").Value
            rsPla.MoveNext()
        Loop

        ' Platba Budova 2
        strFilter = "ID_Obj=" & strID_Objednavka & " AND " & "ID_Bud=2"
        rsPla.Filter = strFilter
        Do While Not rsPla.EOF
            strPlatbaBudova2 = strPlatbaBudova2 + rsPla.Fields("Platba_Dospeli").Value
            strPlatbaBudova2 = strPlatbaBudova2 + rsPla.Fields("Platba_Deti_6_15").Value
            strPlatbaBudova2 = strPlatbaBudova2 + rsPla.Fields("Platba_Deti_2_6").Value
            strPlatbaBudova2 = strPlatbaBudova2 + rsPla.Fields("Platba_Deti_0_2").Value
            strPlatbaBudova2 = strPlatbaBudova2 + rsPla.Fields("Platba_Pes").Value
            strPlatbaBudova2 = strPlatbaBudova2 + rsPla.Fields("Platba_Pristylka").Value
            rsPla.MoveNext()
        Loop

        ' Platba Budova 3
        strFilter = "ID_Obj=" & strID_Objednavka & " AND " & "ID_Bud=3"
        rsPla.Filter = strFilter
        Do While Not rsPla.EOF
            strPlatbaBudova3 = strPlatbaBudova3 + rsPla.Fields("Platba_Dospeli").Value
            strPlatbaBudova3 = strPlatbaBudova3 + rsPla.Fields("Platba_Deti_6_15").Value
            strPlatbaBudova3 = strPlatbaBudova3 + rsPla.Fields("Platba_Deti_2_6").Value
            strPlatbaBudova3 = strPlatbaBudova3 + rsPla.Fields("Platba_Deti_0_2").Value
            strPlatbaBudova3 = strPlatbaBudova3 + rsPla.Fields("Platba_Pes").Value
            strPlatbaBudova3 = strPlatbaBudova3 + rsPla.Fields("Platba_Pristylka").Value
            rsPla.MoveNext()
        Loop

        rsPla.Close()
        rsBud.Close()
        cn.Close()


        Me.TextBoxBudova1.Text = strPlatbaBudova1
        Me.TextBoxBudova2.Text = strPlatbaBudova2
        Me.TextBoxBudova3.Text = strPlatbaBudova3

        Me.TextBoxBudova1.Text = FormatCurrency(Me.TextBoxBudova1.Text, 0)
        Me.TextBoxBudova2.Text = FormatCurrency(Me.TextBoxBudova2.Text, 0)
        Me.TextBoxBudova3.Text = FormatCurrency(Me.TextBoxBudova3.Text, 0)

        ' Výpočet položky Celkem
        for i as integer = 0 To Me.TblPlatbyZaUbytovaniDataGridView.Rows.Count - 1
            Me.TblPlatbyZaUbytovaniDataGridView(1, i).Value = Me.TblPlatbyZaUbytovaniDataGridView(2, i).Value + Me.TblPlatbyZaUbytovaniDataGridView(3, i).Value + Me.TblPlatbyZaUbytovaniDataGridView(4, i).Value + Me.TblPlatbyZaUbytovaniDataGridView(5, i).Value + Me.TblPlatbyZaUbytovaniDataGridView(6, i).Value + Me.TblPlatbyZaUbytovaniDataGridView(7, i).Value
        Next i

    End Sub


    Private Sub PlatbyPoPokojich_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        'Call subCopyFromDiskGoogle()
        'TODO: This line of code loads data into the 'DataPenzionDataSet.tblPlatbyZaUbytovaniSouhrn' table. You can move, or remove it, as needed.
        Me.TblPlatbyZaUbytovaniSouhrnTableAdapter.Fill(Me.DataPenzionDataSet.tblPlatbyZaUbytovaniSouhrn)
        'TODO: This line of code loads data into the 'DataPenzionDataSet.regPlacenoKomu' table. You can move, or remove it, as needed.
        Me.RegPlacenoKomuTableAdapter.Fill(Me.DataPenzionDataSet.regPlacenoKomu)
        'TODO: This line of code loads data into the 'DataPenzionDataSet.regZpusobUhrady' table. You can move, or remove it, as needed.
        Me.RegZpusobUhradyTableAdapter.Fill(Me.DataPenzionDataSet.regZpusobUhrady)
        'TODO: This line of code loads data into the 'DataPenzionDataSet.tblPlatbyZaUbytovani' table. You can move, or remove it, as needed.
        Me.TblPlatbyZaUbytovaniTableAdapter.Fill(Me.DataPenzionDataSet.tblPlatbyZaUbytovani)

    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub PlatbyPoPokojich_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        My.Forms.Platby.Show()

    End Sub

    Private Sub PlatbyPoPokojich_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Cursor = Cursors.WaitCursor
    End Sub

    Private Sub TblPlatbyZaUbytovaniDataGridView_Sorted(sender As Object, e As EventArgs) Handles TblPlatbyZaUbytovaniDataGridView.Sorted
        ' Výpočet položky Celkem
        for i as integer = 0 To Me.TblPlatbyZaUbytovaniDataGridView.Rows.Count - 1
            Me.TblPlatbyZaUbytovaniDataGridView(1, i).Value = Me.TblPlatbyZaUbytovaniDataGridView(2, i).Value + Me.TblPlatbyZaUbytovaniDataGridView(3, i).Value + Me.TblPlatbyZaUbytovaniDataGridView(4, i).Value + Me.TblPlatbyZaUbytovaniDataGridView(5, i).Value + Me.TblPlatbyZaUbytovaniDataGridView(6, i).Value + Me.TblPlatbyZaUbytovaniDataGridView(7, i).Value
        Next i

    End Sub


End Class