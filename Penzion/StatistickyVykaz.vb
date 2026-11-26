Public Class StatistickyVykaz

    Private Sub TblStatistikaBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblStatistikaBindingNavigatorSaveItem.Click

        Try
            Me.Validate()
            Me.TblStatistikaBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As Exception
            MsgBox("Záznam nebyl uložen!!!" & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Systémová zpráva")
        End Try

    End Sub

    Private Sub StatistickyVykaz_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        'Call subCopyFromDiskGoogle()
        'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.regZeme'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.RegZemeTableAdapter.Fill(Me.DataPenzionDataSet.regZeme)

        Try
            ' Předvyplnění všech položek StatistickyVykaz při prvním otevření na TRUE
            Dim cn As New ADODB.Connection
            Dim rsStat As New ADODB.Recordset
            cn.Open(con)
            rsStat.Open("tblStatistika", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)

            Dim PrvniVyplneni As Boolean = True

            If rsStat.RecordCount > 0 Then rsStat.MoveFirst()

            Do While Not rsStat.EOF
                If rsStat.Fields("StatistickyVykaz").Value = True Then
                    PrvniVyplneni = False
                End If
                rsStat.MoveNext()
            Loop

            If PrvniVyplneni = True Then
                MsgBox("První vyplnění pro nový statistický výkaz.", MsgBoxStyle.Information, "Systémová zpráva")
                If rsStat.RecordCount > 0 Then rsStat.MoveFirst()
                Do While Not rsStat.EOF
                    rsStat.Fields("StatistickyVykaz").Value = True
                    rsStat.Update()
                    rsStat.MoveNext()
                Loop
            Else
                'MsgBox("Další prohlížení")
            End If

            rsStat.Close()
            cn.Close()


            'Call subCopyFromDiskGoogle()
            'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.regBudovy'. Můžete jej přesunout nebo jej odstranit podle potřeby.
            Me.RegBudovyTableAdapter.Fill(Me.DataPenzionDataSet.regBudovy)
            'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.regPokoje'. Můžete jej přesunout nebo jej odstranit podle potřeby.
            Me.RegPokojeTableAdapter.Fill(Me.DataPenzionDataSet.regPokoje)
            'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.tblStatistika'. Můžete jej přesunout nebo jej odstranit podle potřeby.
            Me.TblStatistikaTableAdapter.Fill(Me.DataPenzionDataSet.tblStatistika)

            If Me.TblStatistikaDataGridView.Rows.Count > 0 Then
                Me.TblStatistikaDataGridView.CurrentCell = Me.TblStatistikaDataGridView(12, 0)
            Else
                Me.ButtonKonec.Select()
            End If

        Catch ex As Exception
            MsgBox("Form StatistickyVykaz.Load" & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Systémová zpráva")
        End Try

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click
        Me.Close()
    End Sub

    Private Sub StatistickyVykaz_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.Space Then
            strSloupec = Me.TblStatistikaDataGridView.CurrentCell.ColumnIndex
            strRadekStatistickyVykaz = Me.TblStatistikaDataGridView.CurrentCell.RowIndex

            If Me.TblStatistikaDataGridView(12, strRadekStatistickyVykaz).Value = True Then
                Me.TblStatistikaDataGridView(12, strRadekStatistickyVykaz).Value = False
            Else
                Me.TblStatistikaDataGridView(12, strRadekStatistickyVykaz).Value = True
            End If
        End If

    End Sub

    Private Sub StatistickyVykaz_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        Call subCopyToDiskGoogle()
        My.Forms.Statistika.Show()

    End Sub

    Private Sub TblStatistikaDataGridView_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles TblStatistikaDataGridView.CellEndEdit

        Me.Validate()
        Me.TblStatistikaBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        Dim strFilter As String = ""

        If e.ColumnIndex = 10 Then
            Dim cn As New ADODB.Connection
            Dim rsObs As New ADODB.Recordset

            cn.Open(con)
            rsObs.Open("tblObsazenost", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)
            strFilter = "ID=" & Me.TblStatistikaDataGridView(2, e.RowIndex).Value
            rsObs.Filter = strFilter

            rsObs.Fields("StatistickyVykaz").Value = Me.TblStatistikaDataGridView(12, e.RowIndex).Value
            rsObs.Update()

            rsObs.Close()
            cn.Close()


        End If
    End Sub

    Private Sub ButtonBudova12_Click(sender As Object, e As EventArgs) Handles ButtonBudova12.Click

        Dim source1 As New BindingSource
        Dim strFilter As String

        source1.DataSource = (Me.TblStatistikaBindingSource)

        strFilter = "ID_Budova=1 OR ID_Budova=2"

        source1.Filter = strFilter

        Me.TblStatistikaDataGridView.DataSource = source1
        Me.TblStatistikaBindingNavigator.BindingSource = source1

    End Sub

    Private Sub ButtonBudova3_Click(sender As Object, e As EventArgs) Handles ButtonBudova3.Click

        Dim source1 As New BindingSource
        Dim strFilter As String

        source1.DataSource = (Me.TblStatistikaBindingSource)

        strFilter = "ID_Budova=3"

        source1.Filter = strFilter

        Me.TblStatistikaDataGridView.DataSource = source1
        Me.TblStatistikaBindingNavigator.BindingSource = source1
    End Sub

    Private Sub ButtonVse_Click(sender As Object, e As EventArgs) Handles ButtonVse.Click

        Dim source1 As New BindingSource

        source1.DataSource = (Me.TblStatistikaBindingSource)

        source1.Filter = True

        Me.TblStatistikaDataGridView.DataSource = source1
        Me.TblStatistikaBindingNavigator.BindingSource = source1
    End Sub

    Private Sub StatistickyVykaz_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Try
            Me.Validate()
            Me.TblStatistikaBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            Call subStatistickyVykazVyberUlozeni()

            Cursor = Cursors.WaitCursor

        Catch ex As Exception
            MsgBox("Výběr pro statistický výkaz nebyl uložen." & vbCrLf & ex.Message, MsgBoxStyle.Exclamation, "Systémová zpráva")
        End Try

    End Sub

    Private Sub ButtonAll_Click(sender As Object, e As EventArgs) Handles ButtonAll.Click

        Dim strPocetRadku As Integer = Me.TblStatistikaDataGridView.Rows.Count

        If strPocetRadku > 0 Then

            If MsgBox("Opravdu chcete změnit označení?", MsgBoxStyle.YesNo, "Systémová zpráva") = vbNo Then Exit Sub

            For i as integer = 0 To strPocetRadku - 1
                Me.TblStatistikaDataGridView(13, i).Value = True
            Next i
        End If

    End Sub

    Private Sub ButtonNothing_Click(sender As Object, e As EventArgs) Handles ButtonNothing.Click

        Dim strPocetRadku As Integer = Me.TblStatistikaDataGridView.Rows.Count

        If strPocetRadku > 0 Then
            If MsgBox("Opravdu chcete změnit označení?", MsgBoxStyle.YesNo, "Systémová zpráva") = vbNo Then Exit Sub

            For i As Integer = 0 To strPocetRadku - 1
                Me.TblStatistikaDataGridView(13, i).Value = False
            Next i

        End If

    End Sub

    Private Sub TblStatistikaDataGridView_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles TblStatistikaDataGridView.DataError
        Try

        Catch ex As Exception

        End Try
    End Sub

    Private Sub StatistickyVykaz_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

    Private Sub StatistickyVykaz_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged

        If Me.Visible = True Then
            ' Objednavka se otvírá

        Else
            ' Objednavka se zavírá


        End If
    End Sub

End Class