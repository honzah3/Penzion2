Public Class SeznamUbytovanych

    Private strDateOd As String = Format(DOd, "M/d/yyyy")
    Private strDateDo As String = Format(DDo, "M/d/yyyy")
    'Dim strFilter As String = ""

    Private Sub TblUbytovaciKnihaBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblUbytovaciKnihaBindingNavigatorSaveItem.Click
        Try
            Me.Validate()
            Me.TblUbytovaciKnihaBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As Exception
            MsgBox("Data nebyla uložena." & vbCrLf & ex.Message, MsgBoxStyle.Exclamation, "Systémová zpráva")
        End Try

    End Sub

    Private Sub SeznamUbytovanych_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try

            If strPismo > 0 Then
                ZmenLabel(Me, strPismo)
                MakeExcludedControlsExplicit(Me)
                Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
                ApplyFontToForm(Me, appFont)
            End If


            'Call subCopyFromDiskGoogle()
            'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.regZeme'. Můžete jej přesunout nebo jej odstranit podle potřeby.
            Me.RegZemeTableAdapter.Fill(Me.DataPenzionDataSet.regZeme)

            'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.regBudovy'. Můžete jej přesunout nebo jej odstranit podle potřeby.
            Me.RegBudovyTableAdapter.Fill(Me.DataPenzionDataSet.regBudovy)

            'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.tblUbytovaciKniha'. Můžete jej přesunout nebo jej odstranit podle potřeby.
            Me.TblUbytovaciKnihaTableAdapter.Fill(Me.DataPenzionDataSet.tblUbytovaciKniha)

            'Dim strDateOd As String = Format(DOd, "M/d/yyyy")
            'Dim strDateDo As String = Format(DDo, "M/d/yyyy")

            Dim strFilter As String = "(" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                        & " OR " _
                        & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                        & " OR " _
                        & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumOd<=#" & strDateDo & "# AND " & "DatumDo>=#" & strDateDo & "#)" _
                        & " OR " _
                        & "(" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateDo & "#)"

            TblUbytovaciKnihaBindingSource.Filter = strFilter

            'Dim source1 As New BindingSource
            'source1.DataSource = Me.TblUbytovaciKnihaBindingSource
            'Me.TblUbytovaciKnihaDataGridView.DataSource = source1
            'Me.TblUbytovaciKnihaBindingNavigator.BindingSource = source1
            'source1.Filter = strFilter



            If admSluzby = 2 Then
                Me.TblUbytovaciKnihaDataGridView.ReadOnly = True
                Me.TblUbytovaciKnihaDataGridView.Enabled = False
                Me.Text = Me.Text & "  (jen pro čtení)"
            End If

            Me.Text = "Celkový seznam ubytovaných hostů v odbobí " & DOd & " - " & DDo

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "SeznamUbytovanych_Load")
        End Try

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub SeznamUbytovanych_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        'Call subCopyToDiskGoogle()
        My.Forms.UbytovaciKnihaNastaveni.Show()

    End Sub

    Private Sub SeznamUbytovanych_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Try

            Me.Validate()
            Me.TblUbytovaciKnihaBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
            Cursor = Cursors.WaitCursor

        Catch ex As Exception
            MsgBox("Data nebyla uložena." & vbCrLf & ex.Message, MsgBoxStyle.Exclamation, "Systémová zpráva")
        End Try

    End Sub

    Private Sub ButtonHledat_Click(sender As Object, e As EventArgs) Handles ButtonHledat.Click

        Dim strHledat As String

        strHledat = InputBox("Zadej příjmení zákazníka:", "Hledání zákazníka")

        If strHledat = vbNullString Then                    ' kontrola zadání hledaného příjmení
            MsgBox("Nebylo zadáno příjmení nebo bylo stisknuto Storno." & vbCrLf & "Hledání je přerušeno.", , "Systémová zpráva")
            Exit Sub
        End If

        ' Vyhledání příjmení
        Dim foundindex As Integer = Me.TblUbytovaciKnihaBindingSource.Find("Prijmeni", strHledat)
        'foundindex = Me.TblUbytovaciKnihaBindingSource.Find("Prijmeni", strHledat)

        If foundindex > -1 Then

            Me.TblUbytovaciKnihaBindingSource.Position = foundindex
            Me.TblUbytovaciKnihaDataGridView.CurrentCell = Me.TblUbytovaciKnihaDataGridView(5, foundindex)
            Me.ButtonKonec.Select()

        Else
            MsgBox("Zákazník nebyl nalezen", MsgBoxStyle.Exclamation, "Systémová zpráva")
        End If

    End Sub

    Private Sub SeznamUbytovanych_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.Escape Then Me.Close()

        If e.KeyCode = Keys.F3 Then
            Dim strHledat As String

            strHledat = InputBox("Zadej příjmení zákazníka:", "Hledání zákazníka")

            If strHledat = vbNullString Then                    ' kontrola zadání hledaného příjmení
                MsgBox("Nebylo zadáno příjmení nebo bylo stisknuto Storno." & vbCrLf & "Hledání je přerušeno.", , "Systémová zpráva")
                Exit Sub
            End If

            ' Vyhledání příjmení v recordsetu
            Dim cn As New ADODB.Connection
            Dim rs As New ADODB.Recordset
            Dim strFilter As String

            strFilter = "Prijmeni Like " & "'" & strHledat & "*" & "'"

            cn.Open(con)
            rs.Open("tblUbytovaciKniha", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rs.Find(strFilter)

            If Not rs.EOF Then
                strID_Zakaznik = rs.Fields("ID").Value
            Else
                strID_Zakaznik = 0
            End If

            rs.Close()
            cn.Close()


            ' Vyhledání příjmení
            Dim foundindex As Integer
            If strID_Zakaznik > 0 Then
                foundindex = Me.TblUbytovaciKnihaBindingSource.Find("ID", strID_Zakaznik)
            Else
                foundindex = -1
            End If

            If foundindex > -1 Then
                Me.TblUbytovaciKnihaBindingSource.Position = foundindex

                'Me.TblUbytovaciKnihaBindingSource.Position = Me.TblUbytovaciKnihaBindingSource.Find("ID", strID_Zakaznik)
                Me.ButtonKonec.Select()

            Else
                MessageBox.Show("Zákazník nebyl nalezen")
            End If

        End If

        If e.KeyCode = Keys.F11 Then

            'Call subWriteBackKod("U")
            My.Forms.PrintPodrobnyPrehledObjednavek.ShowDialog()

            'Me.Close()
        End If

        If e.KeyCode = Keys.F12 Then

            'Call subWriteBackKod("U")
            My.Forms.PrintUbytovaciKniha.ShowDialog()

            'Me.Close()
        End If

    End Sub

    Private Sub SeznamUbytovanych_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

        ' Přístupová práva
        Select Case admSluzby
            Case 1
                Me.TblUbytovaciKnihaDataGridView.ReadOnly = False
                Me.Text = "Celkový seznam ubytovaných hostů"
            Case 2
                Me.TblUbytovaciKnihaDataGridView.ReadOnly = True
                Me.Text = "Celkový seznam ubytovaných hostů  (jen pro čtení)"
            Case 3
                Me.Close()
                MsgBox("Přístup odepřen", MsgBoxStyle.Information, "Systémová zpráva")
        End Select

    End Sub

    Private Sub TblUbytovaciKnihaDataGridView_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles TblUbytovaciKnihaDataGridView.DataError
        Try

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "SeznamUbytovanych_DataError")
        End Try
    End Sub

    Private Sub ButtonBudova1_Click(sender As Object, e As EventArgs) Handles ButtonBudova1.Click

        Dim strFilter As String = "((" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                     & " OR " _
                     & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                     & " OR " _
                     & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumOd<=#" & strDateDo & "# AND " & "DatumDo>=#" & strDateDo & "#)" _
                     & " OR " _
                     & "(" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateDo & "#))"

        strFilter = strFilter & " AND " & "ID_Budova = 1"

        TblUbytovaciKnihaBindingSource.Filter = strFilter

    End Sub

    Private Sub ButtonVse_Click(sender As Object, e As EventArgs) Handles ButtonVse.Click

        Dim strFilter As String = "(" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                     & " OR " _
                     & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                     & " OR " _
                     & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumOd<=#" & strDateDo & "# AND " & "DatumDo>=#" & strDateDo & "#)" _
                     & " OR " _
                     & "(" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateDo & "#)"

        TblUbytovaciKnihaBindingSource.Filter = strFilter

    End Sub

    Private Sub ButtonBudova2_Click(sender As Object, e As EventArgs) Handles ButtonBudova2.Click
        Dim strFilter As String = "((" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                     & " OR " _
                     & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                     & " OR " _
                     & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumOd<=#" & strDateDo & "# AND " & "DatumDo>=#" & strDateDo & "#)" _
                     & " OR " _
                     & "(" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateDo & "#))"

        strFilter = strFilter & " AND " & "ID_Budova = 2"

        TblUbytovaciKnihaBindingSource.Filter = strFilter

    End Sub

    Private Sub ButtonBudova3_Click(sender As Object, e As EventArgs) Handles ButtonBudova3.Click

        Dim strFilter As String = "((" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                     & " OR " _
                     & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumDo<=#" & strDateDo & "#)" _
                     & " OR " _
                     & "(" & "DatumOd>=#" & strDateOd & "# AND " & "DatumOd<=#" & strDateDo & "# AND " & "DatumDo>=#" & strDateDo & "#)" _
                     & " OR " _
                     & "(" & "DatumOd<=#" & strDateOd & "# AND " & "DatumDo>=#" & strDateDo & "#))"

        strFilter = strFilter & " AND " & "ID_Budova = 3"

        TblUbytovaciKnihaBindingSource.Filter = strFilter

    End Sub

    Private Sub SeznamUbytovanych_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged

        If Me.Visible = True Then
            ' Objednavka se otvírá

        Else
            ' Objednavka se zavírá


        End If

    End Sub

End Class