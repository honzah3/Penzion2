Imports System.Windows.Forms

Public Class ChangePassword

    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click
        'Me.DialogResult = System.Windows.Forms.DialogResult.OK

        Dim cn As New ADODB.Connection
        Dim rs As New ADODB.Recordset

        Dim strTest As Boolean
        Dim strHeslo As String
        Dim strFilter As String

        cn.Open(con)
        rs.Open("tblAdmin", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
        strFilter = "Login='" & strLogin & "'"
        rs.Filter = strFilter

        strHeslo = rs.Fields("Heslo").Value

        If strHeslo = TextBoxPuvodniHeslo.Text Then
            strTest = True
            If Me.TextBoxNoveHeslo1.Text = "" Then
                Me.TextBoxNoveHeslo1.Focus()
            End If
        Else
            strTest = False
            MsgBox("Původní heslo není správně zadáno.", 16, "Systémová zpráva")
            Me.TextBoxPuvodniHeslo.Focus()
            Exit Sub
        End If

        If Me.TextBoxNoveHeslo1.Text = "" Then
            Me.TextBoxNoveHeslo1.Focus()
            strTest = False
            Exit Sub
        End If

        If Me.TextBoxNoveHeslo2.Text = "" Then
            Me.TextBoxNoveHeslo2.Focus()
            strTest = False
            Exit Sub
        Else
            If Me.TextBoxNoveHeslo1.Text = Me.TextBoxNoveHeslo2.Text Then
                strTest = True
            Else
                MsgBox("Nové heslo a opakované heslo se neshodují.", 16, "Systémová zpráva")
                Me.TextBoxNoveHeslo1.Focus()
                strTest = False
                Exit Sub
            End If
        End If

        If strTest Then
            rs.Fields("Heslo").Value = Me.TextBoxNoveHeslo1.Text
            rs.Update()
            MsgBox("Heslo bylo úspěšně změněno", 64, "Systémová zpráva")
            Call subLog("ADMINISTRACE: Změna hesla - heslo bylo úspěšně změněno", "", "")
            Call subCopyToDiskGoogle()
            Cursor = Cursors.WaitCursor
        Else
            MsgBox("Heslo nebylo změněno", 16, "Systémová zpráva")
            Call subLog("ADMINISTRACE: Změna hesla - heslo NEBYLO změněno", "", "")
            Call subCopyToDiskGoogle()
            Cursor = Cursors.WaitCursor
        End If

        rs.Close()
        cn.Close()


        Me.Close()

    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
        MsgBox("Heslo nebylo změněno", 16, "Systémová zpráva")
        Call subLog("ADMINISTRACE: Změna hesla - heslo NEBYLO změněno", "", "")
        Call subCopyToDiskGoogle()

        Cursor = Cursors.WaitCursor

        Me.Close()

    End Sub

    Private Sub TblAdminBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblAdminBindingNavigatorSaveItem.Click
        Dim strCapture As String = "Click"

        Try
            Me.Validate()
            Me.TblAdminBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, sender.name & "_" & strCapture)
        End Try

    End Sub

    Private Sub ChangePassword_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        'Call subCopyFromDiskGoogle()
        'TODO: This line of code loads data into the 'DataPenzionDataSet.tblAdmin' table. You can move, or remove it, as needed.
        Me.TblAdminTableAdapter.Fill(Me.DataPenzionDataSet.tblAdmin)

        Dim strFilter As String
        strFilter = "Login='" & strLogin & "'"

        Me.TblAdminBindingSource.Filter = strFilter

    End Sub

    Private Sub ChangePassword_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Cursor = Cursors.WaitCursor

    End Sub

    Private Sub ChangePassword_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        Call subCopyToDiskGoogle()
        My.Forms.Sluzby.Show()

    End Sub

    Private Sub ChangePassword_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        Cursor = Cursors.Default
    End Sub

    Private Sub ChangePassword_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged

        If Me.Visible = True Then

            ' Okno se otvírá

        Else
            ' Okno se zavírá


        End If

    End Sub


End Class
