Public Class CenikyUbytovani

    Private Sub RegCenikyUbytovaniBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles RegCenikyUbytovaniBindingNavigatorSaveItem.Click

        Try
            If strCenySDPH = True Then
                Me.Validate()
                Me.RegCenikyUbytovaniBindingSource.EndEdit()
                Call subSaveData(Me.DatapenzionDataSet, Me.TableAdapterManager)

                If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

            Else

                MsgBox("Data nebyla uložena." & vbCrLf & "V režimu ceny bez DPH nelze ukládat data.", MsgBoxStyle.Exclamation, "Systémová zpráva")

            End If

        Catch ex As Exception
            MsgBox("Data nebyla uložena." & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CenikyUbytovani_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try

            If strPismo > 0 Then
                ZmenLabel(Me, strPismo)
                MakeExcludedControlsExplicit(Me)
                Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
                ApplyFontToForm(Me, appFont)
            End If


            'Call subCopyFromDiskGoogle()
            'TODO: Tento řádek načte data do tabulky 'DatapenzionDataSet.regCenikyUbytovani'. Můžete jej přesunout nebo jej odstranit podle potřeby.
            Me.RegCenikyUbytovaniTableAdapter.Fill(Me.DatapenzionDataSet.regCenikyUbytovani)

            ' Proměnná určuje, že se zobrazují ceny s DPH
            strCenySDPH = True

            'Otevření ceníku
            Select Case strOtevreniCeniku
                Case "Vse"
                    Me.RegCenikyUbytovaniDataGridView.Columns("Zobrazit").Visible = True

                Case "VybranyCenik"
                    Dim strFilterCenik As String = "Zobrazit = True"
                    Me.RegCenikyUbytovaniBindingSource.Filter = strFilterCenik
                    Me.RegCenikyUbytovaniDataGridView.Columns("Zobrazit").Visible = False
                    Me.RegCenikyUbytovaniDataGridView.ClearSelection()

                Case "VseBezSloupceVyber"
                    Me.RegCenikyUbytovaniDataGridView.Columns("Zobrazit").Visible = False

            End Select

            ' zapnutí zalamování pro všechny hlavičky
            Me.RegCenikyUbytovaniDataGridView.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True
            ' přidat odsazení, aby text nebyl u okrajů
            Me.RegCenikyUbytovaniDataGridView.ColumnHeadersDefaultCellStyle.Padding = New Padding(3)

            ' Přístupová práva
            Call CenikyRights()

            Me.RegCenikyUbytovaniDataGridView.ClearSelection()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " &  System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CenikyUbytovani_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        Try

            Call subCopyToDiskGoogle()

            If strOtevreniCeniku = "Vse" Then
                My.Forms.Sluzby.Show()
            Else
                'strOtevreniFormPlatby = False
            End If


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " &  System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub CenikyUbytovani_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Try

            Dim Radky As Integer = Me.RegCenikyUbytovaniDataGridView.Rows.Count

            ' Kontrola hodnoty NULL
            For j As Integer = 0 To Radky - 1
                For i As Integer = 2 To 12
                    If IsDBNull(Me.RegCenikyUbytovaniDataGridView(i, j).Value) Then Me.RegCenikyUbytovaniDataGridView(i, j).Value = 0
                Next i
            Next j

            If strCenySDPH = True Then
                Me.Validate()
                Me.RegCenikyUbytovaniBindingSource.EndEdit()
                Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
            Else
                MsgBox("Data nebyla uložena, protože jsou zobrazeny ceny bez DPH." & vbCrLf & "Pro uložení dat přepněte zobrazení cen na ceny s DPH.", MsgBoxStyle.Exclamation, "Systémová zpráva")
                e.Cancel = True
            End If

            Me.RegCenikyUbytovaniDataGridView.Columns("Zobrazit").Visible = True

            Cursor = Cursors.WaitCursor

        Catch ex As Exception
            MsgBox("Data nebyla uložena." & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " &  System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click
        Try
            Me.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonCenyBezDPH_Click(sender As Object, e As EventArgs) Handles ButtonCenyBezDPH.Click
        Try

            ' Přepínání cen s DPH a bez DPH
            If strCenySDPH = True Then
                strCenySDPH = False
            Else
                strCenySDPH = True
            End If

            ' Přepočet cen
            Call SubCenyBezDPH()

            ' Přístupová práva
            Call CenikyRights()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " &  System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub SubCenyBezDPH()

        Try
            ' Přepočet cen
            If strCenySDPH = False Then

                ' Výpočet cen bez DPH
                Dim strPocetRadku As Integer = Me.RegCenikyUbytovaniDataGridView.Rows.Count
                If strPocetRadku = 0 Then Exit Sub

                For i As Integer = 0 To strPocetRadku - 1

                    If IsDBNull(RegCenikyUbytovaniDataGridView(12, i).Value) Then
                        MsgBox("Není zadáno DPH.", MsgBoxStyle.Critical, "Systémová zpráva")
                        Exit Sub
                    End If

                    Dim strKoeficient = RegCenikyUbytovaniDataGridView(12, i).Value / (100 + RegCenikyUbytovaniDataGridView(12, i).Value)

                    For j As Integer = 2 To 11
                        If IsDBNull(RegCenikyUbytovaniDataGridView(j, i).Value) Then RegCenikyUbytovaniDataGridView(j, i).Value = 0
                        Me.RegCenikyUbytovaniDataGridView(j, i).Value = RegCenikyUbytovaniDataGridView(j, i).Value - RegCenikyUbytovaniDataGridView(j, i).Value * strKoeficient
                    Next j

                    Me.ButtonCenyBezDPH.Text = "Zobrazit ceny s DPH"

                Next i

            Else
                ' Načtení cen s DPH

                'Call subCopyFromDiskGoogle()
                'TODO: Tento řádek načte data do tabulky 'DatapenzionDataSet.regCenikyUbytovani'. Můžete jej přesunout nebo jej odstranit podle potřeby.
                Me.RegCenikyUbytovaniTableAdapter.Fill(Me.DatapenzionDataSet.regCenikyUbytovani)

                Me.ButtonCenyBezDPH.Text = "Zobrazit ceny bez DPH"

            End If

            Call CenikyRights()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " &  System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub


    Private Sub RegCenikyUbytovaniDataGridView_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles RegCenikyUbytovaniDataGridView.DataError
        Try

        Catch ex As Exception

        End Try

    End Sub

    Private Sub RegCenikyUbytovaniDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles RegCenikyUbytovaniDataGridView.CellEnter

        strRadekCenik = Me.RegCenikyUbytovaniDataGridView.CurrentCell.RowIndex
        strSloupecCenik = Me.RegCenikyUbytovaniDataGridView.CurrentCell.ColumnIndex

    End Sub

    Private Sub CenikyUbytovani_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        ButtonKonec.Select()

    End Sub
End Class