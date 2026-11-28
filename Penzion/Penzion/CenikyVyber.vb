Public Class CenikyVyber

    Private strRadekCenik As Integer = 0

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
            MsgBox("Data nebyla uložena!!!" & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try


    End Sub

    Private Sub CenikyVyber_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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

            ' Výběr ceníku podle nastavení CenikyVyber
            ' (FALSE - nový záznam, TRUE - po tlačítku Výběr ceníku)
            If strCenikyVyber = False Then
                Dim strFilterCenik As String = "Zobrazit = True"
                Me.RegCenikyUbytovaniBindingSource.Filter = strFilterCenik
            Else
                ''Me.RegCenikyUbytovaniBindingSource.Filter = Nothing
                'Me.RegCenikyUbytovaniBindingSource.Filter = strFilterCenik
            End If

            ' Odstranění modrého podbarvení vybrané buňky 
            RegCenikyUbytovaniDataGridView.ClearSelection()

            ' Podbarvení žlutou
            If Me.RegCenikyUbytovaniBindingSource.Count > 0 Then
                'If Me.RegCenikyUbytovaniDataGridView.Rows.Count > 0 Then

                If strID_Ceniku <> 0 Then

                    Me.RegCenikyUbytovaniBindingSource.Position = Me.RegCenikyUbytovaniBindingSource.Find("ID", strID_Ceniku)
                    Me.RegCenikyUbytovaniDataGridView.CurrentRow.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 192)

                Else

                    Me.RegCenikyUbytovaniDataGridView.CurrentCell = Me.RegCenikyUbytovaniDataGridView(5, 0)
                    Me.RegCenikyUbytovaniDataGridView.CurrentRow.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 192)

                End If

                strRadekCenik = Me.RegCenikyUbytovaniDataGridView.CurrentCell.RowIndex

            Else

                MsgBox("Nejsou nastaveny žádné ceníky.", MsgBoxStyle.Exclamation, "Systémová zpráva")

            End If


            ' Vyhledání jména zákazníka
            Dim cn As New ADODB.Connection
            Dim rsZak As New ADODB.Recordset

            cn.Open(con)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            Dim strFilter As String = "ID=" & strID_Zakaznik
            rsZak.Filter = strFilter

            If Not rsZak.BOF And Not rsZak.EOF Then
                strZakaznik = rsZak.Fields("Prijmeni").Value & " " & rsZak.Fields("Jmeno").Value
            Else
                strZakaznik = Nothing
            End If

            rsZak.Close()
            cn.Close()

            ' Název formuláře
            If strID_Objednavka > 0 And Not IsDBNull(strID_Objednavka) Then
                If Not IsDBNull(strZakaznik) Then
                    Me.Text = "Výběr ceníku   (obj. " & strID_Objednavka & " - " & strZakaznik & ")"
                Else
                    Me.Text = "Výběr ceníku   (obj. " & strID_Objednavka & ")"
                End If
            Else
                Me.Text = "Výběr ceníku"
            End If



        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub RegCenikyUbytovaniDataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles RegCenikyUbytovaniDataGridView.CellContentClick

        Try

            strRadekCenik = e.RowIndex

            ' VÝBĚR CENÍKU
            If e.ColumnIndex = 5 Then

                ' Nastavení strID_Ceniku
                strID_Ceniku = Me.RegCenikyUbytovaniDataGridView(0, e.RowIndex).Value

                ' Odstranění podbarvení řádků
                Dim PocetRadku As Integer = Me.RegCenikyUbytovaniDataGridView.Rows.Count
                For i As Integer = 1 To PocetRadku

                    Me.RegCenikyUbytovaniDataGridView.CurrentCell = Me.RegCenikyUbytovaniDataGridView(5, i - 1)
                    Me.RegCenikyUbytovaniDataGridView.CurrentRow.DefaultCellStyle.BackColor = Color.White

                Next i

                ' Podbarvení vybraného řádku
                Me.RegCenikyUbytovaniDataGridView.CurrentCell = Me.RegCenikyUbytovaniDataGridView(5, e.RowIndex)
                RegCenikyUbytovaniDataGridView.ClearSelection()
                RegCenikyUbytovaniDataGridView.CurrentRow.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 192)


            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub


    Private Sub CenikyVyber_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        If Me.RegCenikyUbytovaniDataGridView.Rows.Count > 0 Then

            If strID_Ceniku = 0 Or IsDBNull(strID_Ceniku) Then
                strID_Ceniku = Me.RegCenikyUbytovaniDataGridView(0, 0).Value
            Else
                strID_Ceniku = Me.RegCenikyUbytovaniDataGridView(0, strRadekCenik).Value
            End If

        End If

    End Sub

    Private Sub CenikyVyber_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged

        If Me.Visible = True Then

            ' Okno se otvírá

            'Me.RegCenikyUbytovaniDataGridView.Columns(0).Visible = False
            Me.RegCenikyUbytovaniDataGridView.ClearSelection()

            If strID_Ceniku <> 0 Then

                Me.RegCenikyUbytovaniBindingSource.Position = Me.RegCenikyUbytovaniBindingSource.Find("ID", strID_Ceniku)
                Me.RegCenikyUbytovaniDataGridView.CurrentRow.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 192)

            Else

                Me.RegCenikyUbytovaniDataGridView.CurrentCell = Me.RegCenikyUbytovaniDataGridView(5, 0)
                Me.RegCenikyUbytovaniDataGridView.CurrentRow.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 192)

            End If


        Else
            ' Okno se zavírá


        End If

    End Sub

    Private Sub CenikyVyber_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub


End Class