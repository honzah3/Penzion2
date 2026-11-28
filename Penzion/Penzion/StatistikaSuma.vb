Public Class StatistikaSuma

    Private strCloseToPrehled As Boolean = True
    Private Sub TblStatistikaSumaBindingNavigatorSaveItem_Click(sender As System.Object, e As System.EventArgs) Handles TblStatistikaSumaBindingNavigatorSaveItem.Click
        'Me.Validate()
        'Me.qryStatistikaSumaBindingSource.EndEdit()
        'Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
        'If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

    End Sub

    Private Sub StatistikaSuma_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Cursor = Cursors.WaitCursor

    End Sub

    Private Sub StatistikaSuma_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        ' Tisk
        If e.KeyCode = Keys.F11 Then
            My.Forms.PrintStatistika.ShowDialog()
        End If

    End Sub

    Private Sub StatistikaSuma_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

        'TODO: This line of code loads data into the 'DataPenzionDataSet.qryStatistikaSuma' table. You can move, or remove it, as needed.
        Me.QryStatistikaSumaTableAdapter.Fill(Me.DataPenzionDataSet.qryStatistikaSuma)

        My.Forms.StatistikaSuma327.Show()
        My.Forms.StatistikaSuma327.Hide()

        strCloseToPrehled = True

        strRok = My.Forms.Statistika.ComboBoxRok.Text

        Me.TextBoxPagina.Text = VratPagina(intVyberBudovu)

        If strRok <= 2025 Then
            'Me.TextBoxNadpis.Text = strBudova & "  -  " & vratCtvrtleti()
            Me.TextBoxNadpis.Text = vratCtvrtleti()
        Else
            'Me.TextBoxNadpis.Text = strBudova & "  -  " & vratMesic()
            Me.TextBoxNadpis.Text = vratMesic()
        End If

        Me.TextBoxICO.Text = VratICO(intVyberBudovu)

            If strLogin = "admin" Then
            Me.ButtonTabulka327.Visible = True
        Else
            Me.ButtonTabulka327.Visible = False
        End If

        If QryStatistikaSumaDataGridView.DisplayedRowCount(False) > 0 Then

            Select Case intVyberBudovu
                Case 3
                    Me.QryStatistikaSumaDataGridView(0, 0).Value = "Budova 3"
                Case 12
                    Me.QryStatistikaSumaDataGridView(0, 0).Value = "Budovy 1 a 2"
            End Select

        End If

    End Sub

    Private Sub ButtonKonec_Click(sender As System.Object, e As System.EventArgs) Handles ButtonKonec.Click

        strCloseToPrehled = True
        Me.Close()

    End Sub

    Private Sub ButtonPrint_Click(sender As System.Object, e As System.EventArgs) Handles ButtonPrint.Click

        Cursor = Cursors.WaitCursor
        My.Forms.PrintStatistika.ShowDialog()

    End Sub

    Private Sub ButtonTabulka327_Click(sender As Object, e As EventArgs) Handles ButtonTabulka327.Click

        Cursor = Cursors.WaitCursor
        My.Forms.StatistikaSuma327.Show()
        strCloseToPrehled = False
        Me.Close()

    End Sub

    Private Sub StatistikaSuma_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        If strCloseToPrehled = True Then
            My.Forms.Statistika.Show()
            My.Forms.StatistikaSuma327.Close()
        End If

    End Sub

    Private Sub StatistikaSuma_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub



End Class