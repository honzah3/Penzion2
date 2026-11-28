Public Class Budovy

    Private Sub RegBudovyBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RegBudovyBindingNavigatorSaveItem.Click
        Dim strCapture As String = "Click"

        Try
            Me.Validate()
            Me.RegBudovyBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

            If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, sender.name & "_" & strCapture)
        End Try

    End Sub

    Private Sub Budovy_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        Call subCopyToDiskGoogle()
        If strUbytovaciKapacita = False Then
            My.Forms.Ciselniky.Show()
        Else
            My.Forms.Sluzby.Show()
        End If

    End Sub

    Private Sub Budovy_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Me.Validate()
        Me.RegBudovyBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
        Cursor = Cursors.WaitCursor
    End Sub

    Private Sub Budovy_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        'Call subCopyFromDiskGoogle()
        'TODO: This line of code loads data into the 'DataPenzionDataSet.regBudovy' table. You can move, or remove it, as needed.
        Me.RegBudovyTableAdapter.Fill(Me.DataPenzionDataSet.regBudovy)

        ' Výpočet celkového počtu pokojů, celkového počtu lůžek a přistýlek

        Dim cn As New ADODB.Connection
        Dim rsBud As New ADODB.Recordset

        Dim strPocetPokoju As Integer = 0
        Dim strPocetLuzek As Integer = 0
        Dim strPocetPristylek As Integer = 0

        cn.Open(con)
        rsBud.Open("regBudovy", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

        Do While Not rsBud.EOF

            If Not IsDBNull(rsBud.Fields("PocetPokoju").Value) Then
                strPocetPokoju = strPocetPokoju + rsBud.Fields("PocetPokoju").Value
            End If

            If Not IsDBNull(rsBud.Fields("PocetLuzek").Value) Then
                strPocetLuzek = strPocetLuzek + rsBud.Fields("PocetLuzek").Value
            End If

            If Not IsDBNull(rsBud.Fields("PocetPristylek").Value) Then
                strPocetPristylek = strPocetPristylek + rsBud.Fields("PocetPristylek").Value
            End If

            rsBud.MoveNext()
        Loop

        Me.TextBoxPocetPokoju.Text = strPocetPokoju
        Me.TextBoxPocetLuzek.Text = strPocetLuzek
        Me.TextBoxPocetPristylek.Text = strPocetPristylek

    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub


    Private Sub Budovy_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        ButtonKonec.Select()

    End Sub
End Class