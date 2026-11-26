Imports System.ComponentModel

Public Class ZakaznikPrehled

    Private Sub TblZakaznikBindingNavigatorSaveItem_Click(sender As System.Object, e As System.EventArgs) Handles TblZakaznikBindingNavigatorSaveItem.Click
        Try
            Me.Validate()
            Me.TblZakaznikBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As Exception

            MessageBox.Show("Chyba při ukládání dat: " & ex.Message, "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Sub

    Private Sub ZakaznikPrehled_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        Cursor = Cursors.WaitCursor

        Dim strRadek As Integer

        strRadek = Me.TblZakaznikDataGridView.CurrentCell.RowIndex
        strID_Zakaznik = Me.TblZakaznikDataGridView(0, strRadek).Value

        strNovyZakaznik = "False"

        My.Forms.Zakaznik.Show()
        My.Forms.Zakaznik.TblZakaznikBindingSource.Position = My.Forms.Zakaznik.TblZakaznikBindingSource.Find("ID", strID_Zakaznik)

        If strID_Zakaznik <> strID_ZakaznikOld Then
            My.Forms.Zakaznik.ButtonObjednavky.Enabled = False
            My.Forms.Zakaznik.ButtonObsazenost.Enabled = False
            My.Forms.Zakaznik.ButtonPlatby.Enabled = False
        Else
            My.Forms.Zakaznik.ButtonObjednavky.Enabled = True
            My.Forms.Zakaznik.ButtonObsazenost.Enabled = True
            My.Forms.Zakaznik.ButtonPlatby.Enabled = True
        End If


        strVarovani = My.Forms.Zakaznik.VarovaniCheckBox.Checked

        If strVarovani = True Then
            My.Forms.Zakaznik.PrijmeniTextBox.BackColor = Color.Tomato
            My.Forms.Zakaznik.PrijmeniTextBox.ForeColor = Color.Yellow
            My.Forms.Zakaznik.JmenoTextBox.BackColor = Color.Tomato
            My.Forms.Zakaznik.JmenoTextBox.ForeColor = Color.Yellow
            MessageBox.Show("POZOR!" & vbCrLf & "Problémový zákazník.", "Varování", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Else
            My.Forms.Zakaznik.PrijmeniTextBox.BackColor = Color.FromArgb(255, 255, 255, 128)
            My.Forms.Zakaznik.PrijmeniTextBox.ForeColor = Color.Maroon
            My.Forms.Zakaznik.JmenoTextBox.BackColor = Color.FromArgb(255, 255, 255, 128)
            My.Forms.Zakaznik.JmenoTextBox.ForeColor = Color.Maroon
        End If
    End Sub

    Private Sub ZakaznikPrehled_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        ' Vynucený Konec programu
        If e.Control AndAlso e.KeyCode.Delete Then
            Call SubExit()
        End If

        ' Hledání záznamu
        If e.KeyCode = Keys.F6 Then

            Dim strHledat As String = InputBox("Zadej příjmení zákazníka:", "Hledání zákazníka")

            If strHledat = vbNullString Then
                MsgBox("Nebylo zadáno příjmení nebo bylo stisknuto Storno." & vbCrLf & "Hledání je přerušeno.", , "Systémová zpráva")
                Exit Sub
            End If

            ' Vyhledání příjmení v recordsetu
            Dim cn As New ADODB.Connection
            Dim rs As New ADODB.Recordset
            Dim strFilter As String


            cn.Open(con)
            rs.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            ' Hledání přesného Příjmení
            strFilter = "Prijmeni Like " & "'" & strHledat & "'"
            rs.Find(strFilter)

            ' Hledání přibližného Příjmení
            If rs.EOF Then
                rs.Close()
                rs.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
                strFilter = "Prijmeni Like " & "'" & strHledat & "*" & "'"
                rs.Find(strFilter)
            End If


            If Not rs.EOF Then
                strHledat = rs.Fields("Prijmeni").Value
            End If

            rs.Close()
            cn.Close()


            Dim foundindex As Integer = Me.TblZakaznikBindingSource.Find("Prijmeni", strHledat)
            If foundindex > -1 Then Me.TblZakaznikBindingSource.Position = foundindex

            '' Posun DGV, aby vybraný řádek nebyl skrytý
            'Dim strPocetRadku As String = Me.TblZakaznikDataGridView.Rows.Count
            'Dim strPosun As Integer = 0

            'If Me.TblZakaznikBindingSource.Position < strPocetRadku - 11 Then
            '    Me.TblZakaznikBindingSource.Position = Me.TblZakaznikBindingSource.Position + 10
            '    Me.TblZakaznikBindingSource.Position = Me.TblZakaznikBindingSource.Position - 10
            'Else
            '    strPosun = (strPocetRadku - 1) - Me.TblZakaznikBindingSource.Position
            '    Me.TblZakaznikBindingSource.Position = Me.TblZakaznikBindingSource.Position + strPosun
            '    Me.TblZakaznikBindingSource.Position = Me.TblZakaznikBindingSource.Position - strPosun
            'End If

        End If

    End Sub

    Private Sub ZakaznikPrehled_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If

        'TODO: This line of code loads data into the 'DataPenzionDataSet.tblObjednavka' table. You can move, or remove it, as needed.
        Me.TblObjednavkaTableAdapter.Fill(Me.DataPenzionDataSet.tblObjednavka)
        'TODO: This line of code loads data into the 'DataPenzionDataSet.tblZakaznik' table. You can move, or remove it, as needed.
        Me.TblZakaznikTableAdapter.FillBy(Me.DataPenzionDataSet.tblZakaznik)

        ' Zobrazení Delete pro Administrátora 
        If admAdministrace = True Then
            Me.BindingNavigatorDeleteItem.Visible = True
            Me.TblZakaznikBindingNavigatorSaveItem.Visible = True
        End If

        ''''''''''''''''''''''''''''''''''''
        ' NASTAVENÍ VELIKOSTI FORMULÁŘE 
        ''''''''''''''''''''''''''''''''''''
        'Dim strObrazovka As String = Windows.Forms.Screen.FromControl(Me).ToString
        'MsgBox(strObrazovka)

        'Dim strSirka As Integer = Windows.Forms.Screen.GetWorkingArea(Me).Width
        'Dim strVyska As Integer = Windows.Forms.Screen.GetWorkingArea(Me).Height

        'Dim strMeritkoSirka As Double = strSirka / 1366
        'Dim strMeritkoVyska As Double = strVyska / 728

        '' Úprava velikosti okna
        'If strMeritkoSirka >= strMeritkoVyska Then
        '    Me.Scale(New SizeF(strMeritkoVyska, strMeritkoVyska))
        'Else
        '    Me.Scale(New SizeF(strMeritkoSirka, strMeritkoSirka))
        'End If

        'Me.ClientSize = New Size(Me.Width + 10, Me.Height)

    End Sub

    Private Sub TblZakaznikDataGridView_CellMouseDoubleClick(sender As Object, e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles TblZakaznikDataGridView.CellMouseDoubleClick

        My.Forms.Zakaznik.Show()

    End Sub

    Private Sub ZakaznikPrehled_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Try
            Me.Validate()
            Me.TblZakaznikBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        Catch ex As Exception

            MessageBox.Show("Chyba při ukládání dat: " & ex.Message, "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub TblZakaznikDataGridView_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles TblZakaznikDataGridView.CellClick

        If e.RowIndex > -1 Then
            strID_Zakaznik = Me.TblZakaznikDataGridView(0, e.RowIndex).Value
        End If

    End Sub

    Private Sub TblZakaznikDataGridView_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles TblZakaznikDataGridView.DataError
        Try

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Systémová zpráva")
        End Try
    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub ButtonHledani_Click(sender As Object, e As EventArgs) Handles ButtonHledani.Click
        Try
            Dim strHledat As String = InputBox("Zadej příjmení zákazníka:", "Hledání zákazníka")

            If strHledat = vbNullString Then
                MsgBox("Nebylo zadáno příjmení nebo bylo stisknuto Storno." & vbCrLf & "Hledání je přerušeno.", , "Systémová zpráva")
                Exit Sub
            End If


            ' Vyhledání příjmení v recordsetu
            Dim cn As New ADODB.Connection
            Dim rs As New ADODB.Recordset
            Dim strFilter As String


            cn.Open(con)
            rs.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            ' Hledání přesného Příjmení
            strFilter = "Prijmeni Like " & "'" & strHledat & "'"
            rs.Find(strFilter)

            ' Hledání přibližného Příjmení
            If rs.EOF Then
                rs.Close()
                rs.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
                strFilter = "Prijmeni Like " & "'" & strHledat & "*" & "'"
                rs.Find(strFilter)
            End If


            If Not rs.EOF Then
                strHledat = rs.Fields("Prijmeni").Value
            End If

            rs.Close()
            cn.Close()



            Dim foundindex As Integer = Me.TblZakaznikBindingSource.Find("Prijmeni", strHledat)
            If foundindex > -1 Then Me.TblZakaznikBindingSource.Position = foundindex

            '' Posun DGV, aby vybraný řádek nebyl skrytý
            'Dim strPocetRadku As String = Me.TblZakaznikDataGridView.Rows.Count
            'Dim strPosun As Integer = 0

            'If Me.TblZakaznikBindingSource.Position < strPocetRadku - 11 Then
            '    Me.TblZakaznikBindingSource.Position = Me.TblZakaznikBindingSource.Position + 10
            '    'Me.TblZakaznikBindingSource.Position = Me.TblZakaznikBindingSource.Position - 10
            'Else
            '    strPosun = (strPocetRadku - 2) - Me.TblZakaznikBindingSource.Position
            '    Me.TblZakaznikBindingSource.Position = Me.TblZakaznikBindingSource.Position + strPosun
            '    'Me.TblZakaznikBindingSource.Position = Me.TblZakaznikBindingSource.Position - strPosun
            'End If



        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "ZakaznikPrehled_ButtonHledani")

        End Try
    End Sub

    Private Sub TblZakaznikDataGridView_RowPrePaint(sender As Object, e As DataGridViewRowPrePaintEventArgs) Handles TblZakaznikDataGridView.RowPrePaint

        Dim row As DataGridViewRow = Me.TblZakaznikDataGridView.Rows(e.RowIndex)

        With row
            If (.Cells(7).Value = True) Then
                .DefaultCellStyle.BackColor = Color.Tomato
                .DefaultCellStyle.ForeColor = Color.Yellow
            Else
                .DefaultCellStyle.BackColor = Color.White
                .DefaultCellStyle.ForeColor = Color.Black
            End If

        End With

    End Sub

    Private Sub ZakaznikPrehled_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub


End Class
