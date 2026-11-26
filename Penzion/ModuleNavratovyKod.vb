Module ModuleNavratovyKod

    Public Sub SubNavratovyKod(ByVal strNadpis As String)
        Try
            ' Zobrazení návratového kódu
            If strNavratovyKod = "ANO" Then
                MsgBox("Návratový kód = " & strFilterObjednavek & vbCrLf & "Návratový kód old = " & strFilterObjednavekOld & vbCrLf & vbCrLf & "ID objednávky: " & strID_Objednavka & vbCrLf & "ID zákazníka: " & strID_Zakaznik, MsgBoxStyle.Information, strNadpis)
            End If

            If strProtokolNK = "ANO" Then
                Dim cn As New ADODB.Connection
                Dim rsPNK As New ADODB.Recordset

                cn.Open(con)
                rsPNK.Open("tblProtokolNK", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

                rsPNK.AddNew()
                rsPNK.Fields("Udalost").Value = strNadpis
                rsPNK.Fields("NavratovyKod").Value = strFilterObjednavek
                rsPNK.Fields("NavratovyKodOld").Value = strFilterObjednavekOld
                rsPNK.Fields("ID_Objednavka").Value = strID_Objednavka
                rsPNK.Fields("ID_Zakaznik").Value = strID_Zakaznik
                rsPNK.Update()

                rsPNK.Close()
                cn.Close()


            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

End Module
