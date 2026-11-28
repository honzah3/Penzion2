Public Class UbytovaciKniha
    Private Sub UbytovaciKniha1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        'Call subCopyFromDiskGoogle()
        'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.regBudovy'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.RegBudovyTableAdapter.Fill(Me.DataPenzionDataSet.regBudovy)

        Try

            'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.qryUbytovaciKniha'. Můžete jej přesunout nebo jej odstranit podle potřeby.
            Me.QryUbytovaciKnihaTableAdapter.Fill(Me.DataPenzionDataSet.qryUbytovaciKniha)

            Select Case strProvozovna
                Case 0
                    Me.Text = "Ubytovací kniha - Penzion a restaurace 35-36, období " & DOd & " - " & DDo
                Case 1
                    Text = "Ubytovací kniha - Penzion 37, období " & DOd & " - " & DDo
            End Select


            Dim strDateOd As String = Format(DOd, "M/d/yyyy")
            Dim strDateDo As String = Format(DDo, "M/d/yyyy")

            Dim strFilter As String = "((" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumOd<=#" & strDateDo & "# AND " & "DatumDo>=#" & strDateDo & "#)" _
                    & " OR " _
                    & "(" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateDo & "#))"

            'Dim strFilter As String = "((" & "DatumOd<=#" & DOd & "# AND " & "DatumDo>=#" & DOd & "# AND " & "DatumDo<=#" & DDo & "#)" _
            '        & " OR " _
            '        & "(" & "DatumOd>=#" & DOd & "# AND " & "DatumDo<=#" & DDo & "#)" _
            '        & " OR " _
            '        & "(" & "DatumOd>=#" & DOd & "# AND " & "DatumOd<=#" & DDo & "# AND " & "DatumDo>=#" & DDo & "#)" _
            '        & " OR " _
            '        & "(" & "DatumOd<=#" & DOd & "# AND " & "DatumDo>=#" & DDo & "#))"

            If strVyber = 0 Then
                Select Case strProvozovna
                    Case 0
                        strFilter = strFilter & " AND ID_Budova<3" & " AND VyberProUbytKnihu=True"
                    Case 1
                        strFilter = strFilter & " AND ID_Budova=3" & " AND VyberProUbytKnihu=True"
                End Select
            End If


            Dim source1 As New BindingSource
            source1.DataSource = Me.QryUbytovaciKnihaBindingSource
            Me.QryUbytovaciKnihaDataGridView.DataSource = source1
            Me.QryUbytovaciKnihaBindingNavigator.BindingSource = source1
            source1.Filter = strFilter

            If admSluzby = 2 Then
                Me.QryUbytovaciKnihaDataGridView.ReadOnly = True
                Me.QryUbytovaciKnihaDataGridView.Enabled = False
                Me.Text = Me.Text & "  (jen pro čtení)"
            End If

            Me.TableAdapterManager.Connection = Me.QryUbytovaciKnihaTableAdapter.Connection

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "UbytovaciKniha_Load")
        End Try

    End Sub

    Private Sub UbytovaciKniha1_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        My.Forms.UbytovaciKnihaNastaveni.Show()

    End Sub


    Private Sub UbytovaciKniha1_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.F11 Then
            My.Forms.PrintUbytovaciKniha.Show()
            Me.Hide()
        End If

        If e.KeyCode = Keys.F12 Then
            PrintPoplatek = 1
            My.Forms.PrintUbytovaciKnihaKontrola.Show()
            Me.Hide()
        End If

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click
        Me.Close()
    End Sub

    Private Sub ButtonPoplatek_Click(sender As Object, e As EventArgs) Handles ButtonPoplatek.Click

        ' Naplnění tabulky tblUbytovaciKnihaKontrola podle vybrané budovy a položky Výběr pro Ubytovací knihu  
        Call SubUbytovaciKnihaKontrolniSestava()

        ' Výpočet poplatku za pobyt podle tabulky tblUbytovaciKnihaKontrola  
        Call subPoplatekZPobytu()

        MsgBox("Poplatek za pobyt celkem:   " & strPoplatekCelkem & " Kč", MsgBoxStyle.Information, "Poplatek za pobyt")

    End Sub

    Private Sub QryUbytovaciKnihaDataGridView_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles QryUbytovaciKnihaDataGridView.DataError
        Try

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "UbytovaciKniha_DataError")
        End Try
    End Sub

    Private Sub UbytovaciKniha1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Try
            Me.Validate()
            Me.QryUbytovaciKnihaBindingSource.EndEdit()
            Me.TableAdapterManager.Connection = Me.QryUbytovaciKnihaTableAdapter.Connection
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
            'MsgBox("Data byla uložena.", MsgBoxStyle.Information, "Systémová zpráva")
        Catch ex As Exception
            MsgBox("Data nebyla uložena." & vbCrLf & ex.Message, MsgBoxStyle.Critical, "UbytovaciKniha_FormClosing")
        End Try

    End Sub

    Private Sub ButtonTisk_Click(sender As Object, e As EventArgs) Handles ButtonTisk.Click

        'datUbytKnihaOd = Me.DateTimePickerOd.Value.Date
        'datUbytKnihaDo = Me.DateTimePickerDo.Value.Date

        'DOd = datUbytKnihaOd
        'DDo = datUbytKnihaDo

        'If Me.CheckedListBoxProvozovna.CheckedItems.Item(0) = "Penzion 37" Then
        '    ' Penzion 37
        '    strProvozovna = "1"
        'Else
        '    ' Penzion 35-36
        '    strProvozovna = "2"
        'End If

        My.Forms.PrintUbytovaciKniha.Show()
        Me.Hide()

    End Sub


    Private Sub ButtonTiskPoplatek_Click(sender As Object, e As EventArgs) Handles ButtonTiskPoplatek.Click

        PrintPoplatek = 1
        My.Forms.PrintUbytovaciKnihaKontrola.Show()
        Me.Hide()

    End Sub


    Private Sub UbytovaciKniha_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub


End Class