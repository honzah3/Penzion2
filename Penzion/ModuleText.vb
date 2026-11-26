Module ModuleText

    Public Function RemoveDiacritic(ByVal strText As String) As String

        'Try
        ' Převod textu na malá písmena a na text bez diakritiky

        If IsNothing(strText) Then Exit Function

        strText = strText.ToLower()

        Dim stringFormD = strText.Normalize(System.Text.NormalizationForm.FormD)

        Dim retVal As New System.Text.StringBuilder()

        For index As Integer = 0 To stringFormD.Length - 1

            If (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(stringFormD(index)) <> Globalization.UnicodeCategory.NonSpacingMark) Then
                retVal.Append(stringFormD(index))
            End If
        Next

        Return retVal.ToString().Normalize(System.Text.NormalizationForm.FormC)

        'Catch ex As Exception

        '    Dim strMessageError As String = “Chyba v modulu RemoveDiacritic." & vbCrLf & ex.Message
        '    Dim strCaption As String = "Systémová zpráva"
        '    MessageBox.Show(strMessageError, strCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)

        'End Try

    End Function

    Public Sub SubVypocetPrijmeniNoDia()

        Try
            Dim cn As New ADODB.Connection
            Dim rs As New ADODB.Recordset

            cn.Open(con)
            rs.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rs.MoveFirst()

            Do While Not rs.EOF

                rs.Fields("PrijmeniNoDia").Value = RemoveDiacritic(rs.Fields("Prijmeni").Value)
                rs.Update()

                rs.MoveNext()
            Loop

            MsgBox("Přepočet ukončen")

            rs.Close()
            cn.Close()


        Catch ex As Exception

            Dim strMessageError As String = “Chyba v modulu subVypocetPrijmeniNoDia." & vbCrLf & ex.Message
            Dim strCaption As String = "Systémová zpráva"
            MessageBox.Show(strMessageError, strCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try


    End Sub

End Module
