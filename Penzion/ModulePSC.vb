Module ModulePSC
    Private strFilter As String
    Private strMesto As String
    Private strPSC As String

    Public Function FncPSC(ByVal strPSC As String)

        Try
            Dim cn As New ADODB.Connection
            Dim rs As New ADODB.Recordset

            cn.Open(con)
            rs.Open("tblPSC", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            ' Doplnění mezery do PSČ
            Dim strDelka As Integer = strPSC.Length
            If strDelka = 5 Then
                strPSC = strPSC.Substring(0, 3) & " " & strPSC.Substring(3, 2)
            End If

            ' Ukončení když PSČ není zadáno
            If Trim(strPSC) = "" Then
                'strMesto = ""
                'Return strMesto
                Exit Function
            End If

            ' Vyhledání Města
            strFilter = "PSC=" & "'" & strPSC & "'"
            rs.Filter = strFilter

            If Not rs.BOF And Not rs.EOF Then
                strMesto = rs.Fields("Posta").Value
                'strNastavFilter = "Posta"
            Else
                strMesto = ""
                MsgBox("Toto PSČ neexistuje.", MsgBoxStyle.Exclamation, "Systémová zpráva")
            End If

            rs.Close()
            cn.Close()


            Return strMesto

        Catch ex As Exception
            MsgBox("Chyba ve funkci fncPSC." & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Systémová zpráva")
            strMesto = ""
            Return strMesto
        End Try

    End Function

    Public Function FncMesto(strMesto As String) As String

        Try
            Dim cn As New ADODB.Connection
            Dim rs As New ADODB.Recordset

            cn.Open(con)
            rs.Open("tblPSC", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            If strMesto = "" Then
                'strPSC = ""
                'Return strPSC
                Exit Function
            End If

            '' Na konci bez hvězdičky
            'strFilter = "Posta Like " & "'" & strMesto & "'"

            ' Vyhledání PSČ (filtr Na konci hvězdička)
            strFilter = "Posta Like " & "'" & strMesto & "*'"
            rs.Filter = strFilter

            If rs.BOF Or rs.EOF Then
                'strFilter = "Obec Like " & "'" & strMesto & "'"
                strFilter = "Obec Like " & "'" & strMesto & "*'"
                rs.Filter = strFilter
            End If

            If Not rs.BOF And Not rs.EOF Then
                strPSC = rs.Fields("PSC").Value
            Else
                MsgBox("Tato obec v seznamu PSČ neexistuje.", MsgBoxStyle.Exclamation, "Systémová zpráva")
                strPSC = ""
            End If

            rs.Close()
            cn.Close()


            Return strPSC

        Catch ex As Exception
            MsgBox("Chyba ve funkci fncMesto." & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Systémová zpráva")
            strPSC = ""
            Return strPSC

        End Try

    End Function

    Public Function HledatObec(ByVal strObec As String) As Integer

        Try
            Dim strID As Integer

            Dim cn As New ADODB.Connection
            Dim rs As New ADODB.Recordset
            Dim strFilter As String = ""

            'strObec = strObec.ToLower

            cn.Open(con)
            rs.Open("tblPSC", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "Obec Like " & "'" & strObec & "*" & "'"
            rs.Filter = strFilter

            If Not rs.BOF And Not rs.EOF Then
                strID = rs.Fields("ID").Value
            Else
                strID = ""
            End If

            rs.Close()
            cn.Close()


            Return strID

        Catch ex As Exception
            MsgBox("Chyba ve funkci HledatObec" & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Systémová zpráva")
        End Try

    End Function

    Public Function HledatPostu(ByVal strPosta As String) As Integer
        Try
            Dim strID As Integer

            Dim cn As New ADODB.Connection
            Dim rs As New ADODB.Recordset
            Dim strFilter As String = ""

            'strPosta = strPosta.ToLower

            cn.Open(con)
            rs.Open("tblPSC", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            strFilter = "Posta Like " & "'" & strPosta & "*" & "'"
            rs.Filter = strFilter

            If Not rs.BOF And Not rs.EOF Then
                strID = rs.Fields("ID").Value
            Else
                strID = ""
            End If

            rs.Close()
            cn.Close()


            Return strID

        Catch ex As Exception
            MsgBox("Chyba ve funkci HledatPostu" & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Systémová zpráva")
        End Try

    End Function

End Module
