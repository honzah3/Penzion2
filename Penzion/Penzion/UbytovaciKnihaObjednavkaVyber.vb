Public Class UbytovaciKnihaObjednavkaVyber
    Private Sub UbytovaciKnihaObjednavkaVyber_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        'Call subCopyFromDiskGoogle()
        'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.qryObjednavkaVyberUbytKniha'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.QryObjednavkaVyberUbytKnihaTableAdapter.Fill(Me.DataPenzionDataSet.qryObjednavkaVyberUbytKniha)


        Dim strDateOd As String = Format(DOd, "M/d/yyyy")
        Dim strDateDo As String = Format(DDo, "M/d/yyyy")

        Dim strFilter As String = "((" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumOd<=#" & strDateDo & "# AND " & "DatumDo>=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateDo & "#))"

        If strVyber = 0 Then
            If strProvozovna = "1" Then
                strFilter = strFilter & " AND ID_Budova=3"
            Else
                strFilter = strFilter & " AND ID_Budova<3"
            End If
        End If

        strFilter = strFilter & " AND Zruseno=False AND Ubytovani=True"


        Dim source1 As New BindingSource
        source1.DataSource = Me.QryObjednavkaVyberUbytKnihaBindingSource
        Me.QryObjednavkaVyberUbytKnihaDataGridView.DataSource = source1
        Me.QryObjednavkaVyberUbytKnihaBindingNavigator.BindingSource = source1
        source1.Filter = strFilter




        If strProvozovna = "1" Then
            Text = "Výběr pro Ubytovací knihu - Penzion 37, období " & DOd & " - " & DDo
        Else
            Me.Text = "Výběr pro Ubytovací knihu - Penzion a restaurace 35-36, období " & DOd & " - " & DDo
        End If

    End Sub

    Private Sub UbytovaciKnihaObjednavkaVyber_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Try
            'Me.Validate()
            'Me.QryObjednavkaVyberUbytKnihaBindingSource.EndEdit()
            'Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        Catch ex As Exception
            MsgBox("Data nebyla uložena." & vbCrLf & ex.Message, MsgBoxStyle.Critical, "UbytovaciKniha_FormClosing")
        End Try

    End Sub

    Private Sub UbytovaciKnihaObjednavkaVyber_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        My.Forms.UbytovaciKnihaNastaveni.Show()
    End Sub

    Private Sub UbytovaciKnihaObjednavkaVyber_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.Escape Then Me.Close()
    End Sub

    Private Sub QryObjednavkaVyberUbytKnihaDataGridView_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles QryObjednavkaVyberUbytKnihaDataGridView.CellValueChanged

        Try
            If e.ColumnIndex = 8 And e.RowIndex >= 0 Then

                strID_Objednavka = Me.QryObjednavkaVyberUbytKnihaDataGridView(0, e.RowIndex).Value
                Dim boolVyber As Boolean = Me.QryObjednavkaVyberUbytKnihaDataGridView(8, e.RowIndex).Value

                Dim cn As New ADODB.Connection
                Dim rsObj As New ADODB.Recordset

                Dim strRecordCount As Integer = 0

                cn.Open(con)
                rsObj.Open("tblObjednavka", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

                Dim strFilter As String = "ID=" & strID_Objednavka
                rsObj.Filter = strFilter
                rsObj.Fields("VyberProUbytKnihu").Value = boolVyber
                rsObj.Update()

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "UbytovaciKnihaObjednavkaVyber_CellValueChanged")

        End Try

    End Sub

    Private Sub QryObjednavkaVyberUbytKnihaDataGridView_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles QryObjednavkaVyberUbytKnihaDataGridView.CellFormatting



        ' OBARVENÍ BUŇKY S ROZDÍLNÝM POČTEM NOCÍ

        ' Výpočet počtu nocí
        Dim strPocetNociProColor As Integer = 0
        Dim ts As TimeSpan
        Dim dt1 As DateTime
        Dim dt2 As DateTime

        If Me.QryObjednavkaVyberUbytKnihaDataGridView(1, e.RowIndex).Value < datUbytKnihaOd Then
            dt1 = Me.QryObjednavkaVyberUbytKnihaDataGridView(2, e.RowIndex).Value
            dt2 = datUbytKnihaOd
        End If

        If Me.QryObjednavkaVyberUbytKnihaDataGridView(2, e.RowIndex).Value > datUbytKnihaDo Then
            dt1 = datUbytKnihaDo
            dt2 = Me.QryObjednavkaVyberUbytKnihaDataGridView(1, e.RowIndex).Value
        End If

        If dt1 <> #12:00:00# And dt2 > #12:00:00# Then
            ts = (dt1 - dt2)
            strPocetNociProColor = ts.TotalDays + 1
        Else
            strPocetNociProColor = 0
        End If

        ' Obarvení řádku
        Dim row As DataGridViewRow = Me.QryObjednavkaVyberUbytKnihaDataGridView.Rows(e.RowIndex)
        With row
            'If strPocetNociProColor > 0 Then
            '    If .Cells(6).Value <> strPocetNociProColor Then
            '        .DefaultCellStyle.BackColor = Color.LightSalmon
            '    End If
            'End If

            If e.ColumnIndex = 6 Then
                If strPocetNociProColor > 0 Then
                    e.CellStyle.BackColor = Color.Pink
                End If
            End If

        End With


    End Sub


    Private Sub UbytovaciKnihaObjednavkaVyber_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default


    End Sub
End Class