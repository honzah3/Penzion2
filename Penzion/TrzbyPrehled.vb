Public Class TrzbyPrehled

    Private Sub TblTrzbyPrehledBindingNavigatorSaveItem_Click(sender As System.Object, e As System.EventArgs) Handles TblTrzbyPrehledBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.TblTrzbyPrehledBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

    End Sub

    Private Sub TrzbyPrehled_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        'Call subCopyToDiskGoogle()
        My.Forms.Trzby.Show()

    End Sub

    Private Sub TrzbyPrehled_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        ' F2 - Zavření okna
        If e.KeyCode = Keys.F2 Then
            Me.Close()
        End If

        ' F11 - Tisk
        If e.KeyCode = Keys.F11 Then
            My.Forms.PrintPrehledTrzeb.ShowDialog()
        End If

        ' Alt + T
        ' Vytvoření dokumentu pro tisk PrehleObjednavek.txt
        If e.Alt And e.KeyCode = Keys.T Then
            If admObjednavka > 2 Then
                MsgBox("Přístup není povolen.", 48, "Systémová zpráva")
                Exit Sub
            End If
            Call subTiskPrehledTrzeb()
        End If

    End Sub

    Private Sub TrzbyPrehled_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        'Call subCopyFromDiskGoogle()
        'TODO: This line of code loads data into the 'DataPenzionDataSet.tblTrzbyPrehled' table. You can move, or remove it, as needed.
        Me.TblTrzbyPrehledTableAdapter.Fill(Me.DataPenzionDataSet.tblTrzbyPrehled)

        'Me.TblTrzbyPrehledDataGridView.Columns(9).DefaultCellStyle.Format = "C2"
        'Me.TblTrzbyPrehledDataGridView.Columns(10).DefaultCellStyle.Format = "C2"
        'Me.TblTrzbyPrehledDataGridView.Columns(11).DefaultCellStyle.Format = "C2"

        'Me.DataGridViewTextBoxColumn8.DefaultCellStyle.Format = "C2"
        'Me.DataGridViewTextBoxColumn10.DefaultCellStyle.Format = "C2"
        'Me.DataGridViewTextBoxColumn12.DefaultCellStyle.Format = "C2"

        Dim strTrzbaSDPH As Double = 0
        Dim strTrzbaBezDPH As Double = 0
        Dim strTrzbaDPH As Double = 0

        Dim cn As New ADODB.Connection
        Dim rsTrzPreh As New ADODB.Recordset

        cn.Open(con)
        rsTrzPreh.Open("tblTrzbyPrehled", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

        Do While Not rsTrzPreh.EOF
            strTrzbaSDPH = strTrzbaSDPH + rsTrzPreh.Fields("PlatbaSDPH").Value
            strTrzbaDPH = strTrzbaDPH + rsTrzPreh.Fields("DPH").Value
            strTrzbaBezDPH = strTrzbaBezDPH + rsTrzPreh.Fields("PlatbaBezDPH").Value

            rsTrzPreh.MoveNext()
        Loop

        Me.TextBoxCelkemSDPH.Text = strTrzbaSDPH
        Me.TextBoxCelkemDPH.Text = strTrzbaDPH
        Me.TextBoxCelkemBezDPH.Text = strTrzbaBezDPH

        Me.TextBoxCelkemSDPH.Text = FormatCurrency(Me.TextBoxCelkemSDPH.Text)
        Me.TextBoxCelkemDPH.Text = FormatCurrency(Me.TextBoxCelkemDPH.Text)
        Me.TextBoxCelkemBezDPH.Text = FormatCurrency(Me.TextBoxCelkemBezDPH.Text)


        rsTrzPreh.Close()
        cn.Close()


    End Sub

    Private Sub ButtonKonec_Click(sender As System.Object, e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub ButtonTisk_Click(sender As System.Object, e As System.EventArgs) Handles ButtonTisk.Click

        My.Forms.PrintPrehledTrzeb.ShowDialog()

    End Sub

    Private Sub TrzbyPrehled_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Cursor = Cursors.WaitCursor
    End Sub

    Private Sub TrzbyPrehled_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

    Private Sub TrzbyPrehled_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Me.Visible = True Then
            ' Objednavka se otvírá

        Else
            ' Objednavka se zavírá


        End If

    End Sub


End Class