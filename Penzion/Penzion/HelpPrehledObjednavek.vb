Public Class HelpPrehledObjednavek

    Private Sub HelpPrehledObjednavek_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        Try

            If strPismo > 0 Then
                ZmenLabel(Me, strPismo)
                MakeExcludedControlsExplicit(Me)
                Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
                ApplyFontToForm(Me, appFont)
            End If


            Dim strAdresarHelp As String
            Dim strSouborHelp As String
            'strAdresarHelp = VratCestuSlozkyHelp()
            strAdresarHelp = PracovniAdresarHelp
            strSouborHelp = strAdresarHelp & "/Prehled objednavek.rtf"

            RichTextBox1.LoadFile(strSouborHelp)

        Catch ex As System.Exception

            Dim strMessageError As String = “Soubor nápovědy HelpPrehledObjednavek nebyl nalezen." & vbCrLf & ex.Message
            Dim strCaption As String = "Systémová zpráva"
            System.Windows.Forms.MessageBox.Show(strMessageError, strCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Sub

    Private Sub HelpPrehledObjednavek_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.Escape Then Me.Close()

    End Sub

    Private Sub HelpPrehledObjednavek_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        Cursor = Cursors.Default
    End Sub
End Class