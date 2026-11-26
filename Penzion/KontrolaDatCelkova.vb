Public Class KontrolaDatCelkova
    Private Sub TblKontrolaDatBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblKontrolaDatBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.TblKontrolaDatBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

    End Sub

    Private Sub KontrolaDatCelkova_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try

            If strPismo > 0 Then
                ZmenLabel(Me, strPismo)
                MakeExcludedControlsExplicit(Me)
                Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
                ApplyFontToForm(Me, appFont)
            End If

            ' VYPNUTO OPAKOVÁNÍ KONTROLY DAT PO KAŽDÉM ŘÁDKU, OPRAVOVANÝ ŘÁDEK JE VYMAZÁN Z DGV
            'If strRezimOpravyChybKontrolyDat = True Then
            '    'strOpakovaniKontrolyDat = False

            '    Me.Cursor = Cursors.WaitCursor
            '    My.Forms.ProgressBar.Show()
            '    Call subKontrola()
            '    My.Forms.ProgressBar.Close()

            'End If

            'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.tblKontrolaDat'. Můžete jej přesunout nebo jej odstranit podle potřeby.
            Me.TblKontrolaDatTableAdapter.Fill(Me.DataPenzionDataSet.tblKontrolaDat)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "KontrolaDatCelkova_Load")
        End Try

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click

        ' Režim opravy kontrolovaných dat vypnut
        strRezimOpravyChybKontrolyDat = False
        Me.Close()

    End Sub

    Private Sub KontrolaDatCelkova_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        'Nápověda
        If e.KeyCode = Keys.F1 Then
            My.Forms.HelpKontrolaDat.ShowDialog()
        End If

        If e.KeyCode = Keys.F4 Then
            Dim cn As New ADODB.Connection
            Dim rsKontrola As New ADODB.Recordset
            cn.Open(con)
            rsKontrola.Open("tblKontrolaDat", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            If rsKontrola.RecordCount > 0 Then
                strRadekKontrolaDat = Me.TblKontrolaDatDataGridView.CurrentCell.RowIndex

                If strRadekKontrolaDat > -1 Then
                    strID_Objednavka = Me.TblKontrolaDatDataGridView(1, strRadekKontrolaDat).Value
                    strID_Zakaznik = Me.TblKontrolaDatDataGridView(6, strRadekKontrolaDat).Value

                    ' Režim opravy kontrolovaných dat zapnut
                    strRezimOpravyChybKontrolyDat = True

                    If strID_Objednavka = 0 Then
                        SmazatAktualniRadek()
                        My.Forms.Zakaznik.Show()
                    Else
                        SmazatAktualniRadek()
                        Call OpenObjednavka(strID_Objednavka, strID_Zakaznik)
                    End If
                    Me.Close()
                End If

            End If

            rsKontrola.Close()
            cn.Close()

        End If

    End Sub

    Private Sub ButtonTisk_Click(sender As Object, e As EventArgs) Handles ButtonTisk.Click

        My.Forms.PrintKontrolaDat.ShowDialog()

    End Sub

    Private Sub TblKontrolaDatDataGridView_CellMouseDoubleClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles TblKontrolaDatDataGridView.CellMouseDoubleClick

        strRadekKontrolaDat = e.RowIndex

        If strRadekKontrolaDat > -1 Then
            strID_Objednavka = Me.TblKontrolaDatDataGridView(1, strRadekKontrolaDat).Value
            strID_Zakaznik = Me.TblKontrolaDatDataGridView(6, strRadekKontrolaDat).Value

            ' Režim opravy kontrolovaných dat zapnut
            strRezimOpravyChybKontrolyDat = True

            If strID_Objednavka = 0 Then
                SmazatAktualniRadek()
                My.Forms.Zakaznik.Show()
            Else
                SmazatAktualniRadek()
                Call OpenObjednavka(strID_Objednavka, strID_Zakaznik)
            End If
            Me.Close()
        End If

    End Sub

    Private Sub OpenObjednavka(ByVal strID_Objednavka As Integer, ByVal strID_Zakaznik As Integer)

        If admObjednavka = 3 Then
            MsgBox("Přístup není povolen.", 48, "Systémová zpráva")
        Else

            strNovaObjednavka = "False"

            ' Zjištění ID Objednávky a ID Zakaznika
            'strID_Objednavka = Me.TblKontrolaDatDataGridView(1, strRadekKontrolaDat).Value
            strID_Zakaznik = Me.TblKontrolaDatDataGridView(6, strRadekKontrolaDat).Value

            'Cursor = Cursors.WaitCursor
            My.Forms.Objednavka.Show()

            'Me.Close()

        End If

    End Sub

    Private Sub ButtonObjednavka_Click(sender As Object, e As EventArgs) Handles ButtonObjednavka.Click

        strRadekKontrolaDat = Me.TblKontrolaDatDataGridView.CurrentCell.RowIndex

        Cursor = Cursors.WaitCursor

        If strRadekKontrolaDat > -1 Then
            strID_Objednavka = Me.TblKontrolaDatDataGridView(1, strRadekKontrolaDat).Value
            strID_Zakaznik = Me.TblKontrolaDatDataGridView(6, strRadekKontrolaDat).Value

            ' Režim opravy kontrolovaných dat zapnut
            strRezimOpravyChybKontrolyDat = True

            If strID_Objednavka = 0 Then
                SmazatAktualniRadek()
                My.Forms.Zakaznik.Show()
            Else
                SmazatAktualniRadek()
                Call OpenObjednavka(strID_Objednavka, strID_Zakaznik)
            End If
        End If

    End Sub

    Private Sub KontrolaDatCelkova_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        'Call subCopyToDiskGoogle()
        If strRezimOpravyChybKontrolyDat = False Then
            My.Forms.KontrolaDat.Show()
            My.Forms.KontrolaDat.ButtonKonec.Select()
        End If

    End Sub

    Private Sub KontrolaDatCelkova_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

        ' Tlačítko
        Dim cn As New ADODB.Connection
        Dim rsKontrola As New ADODB.Recordset
        cn.Open(con)
        rsKontrola.Open("tblKontrolaDat", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
        If rsKontrola.RecordCount = 0 Then
            Me.ButtonObjednavka.Enabled = False
        Else
            Me.ButtonObjednavka.Enabled = True
        End If
        rsKontrola.Close()
        cn.Close()

    End Sub

    Private Sub KontrolaDatCelkova_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Cursor = Cursors.WaitCursor
    End Sub

    Private Sub KontrolaDatCelkova_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged

        If Me.Visible = True Then
            ' Okno se otvírá

        Else
            ' Okno se zavírá

        End If

    End Sub

    Private Sub SmazatAktualniRadek()

        Try
            Me.Validate()

            Dim aktualniRadek As DataRowView =
                TryCast(Me.TblKontrolaDatBindingSource.Current, DataRowView)

            If aktualniRadek Is Nothing Then
                MessageBox.Show("Není vybrán žádný řádek.")
                Return
            End If

            'Přímé označení řádku jako odstraněného
            aktualniRadek.Delete()

            'Aktualizace vazby na DGV
            Me.TblKontrolaDatBindingSource.EndEdit()
            Me.TblKontrolaDatBindingSource.ResetBindings(False)

            'Uložení odstranění do databáze
            If Me.DataPenzionDataSet.HasChanges() Then
                Call subSaveData(
                    Me.DataPenzionDataSet,
                    Me.TableAdapterManager)
            Else
                MessageBox.Show("DataSet neobsahuje žádné změny.")
            End If

        Catch ex As Exception
            MessageBox.Show(
                ex.Message,
                "Chyba při odstraňování řádku",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
        End Try

    End Sub
End Class