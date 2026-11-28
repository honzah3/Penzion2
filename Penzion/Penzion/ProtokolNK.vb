Public Class ProtokolNK
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        If MsgBox("Chceš opravdu vymazat tabulku NK?", MsgBoxStyle.Question & MsgBoxStyle.YesNo, "Vymazání tabulky NK") = vbNo Then
            Exit Sub
        End If

        Dim cn As New ADODB.Connection
        Dim rsPNK As New ADODB.Recordset

        cn.Open(con)
        rsPNK.Open("tblProtokolNK", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        Do While Not rsPNK.BOF And Not rsPNK.EOF
            rsPNK.Delete()
            rsPNK.MoveNext()
        Loop

        rsPNK.Close()
        cn.Close()


        MsgBox("Tabulka tblProtokolNK byla vymazána.", MsgBoxStyle.Information, "Systémová zpráva")

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        My.Forms.PrintProtokolNK.ShowDialog()

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub ProtokolNK_Load(sender As Object, e As EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        Dim cn As New ADODB.Connection
        Dim rs As New ADODB.Recordset

        cn.Open(con)
        rs.Open("tblProtokolNK", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        If rs.RecordCount > 0 Then
            Me.Button1.Enabled = True
        Else
            Me.Button1.Enabled = False
        End If

        rs.Close()
        cn.Close()


    End Sub

    Private Sub ProtokolNK_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

End Class