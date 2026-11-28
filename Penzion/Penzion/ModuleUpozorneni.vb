Module ModuleUpozorneni

    Public Sub subStatVykazOdeslan()

        ' Načtení datumu odeslání posledního statistického výkazu, případně nastavení prvního datumu

        Dim cn As New ADODB.Connection
        Dim rsPrepinace As New ADODB.Recordset

        cn.Open(con)
        rsPrepinace.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        ' Kontrola datumu odeslání statistického výkazu
        If IsDBNull(rsPrepinace.Fields("pxx4").Value) Or IsNothing(rsPrepinace.Fields("pxx4").Value) Then
            'datStatVykazOdeslani = Format(#1/1/1900#, "d")
            datStatVykazOdeslani = Nothing
        Else
            datStatVykazOdeslani = rsPrepinace.Fields("pxx4").Value
        End If

        rsPrepinace.Close()
        cn.Close()


        'Upozornění na Statistický výkaz

        If datStatVykazOdeslani = #1/1/0001# Then Exit Sub


        Dim intNowMonth As Integer = Date.Now.Month
        Dim intStatVykazMonth As Integer = datStatVykazOdeslani.Month
        Dim intStatVykazRok As Integer = datStatVykazOdeslani.Year

        If intNowMonth <= intStatVykazMonth Then Exit Sub

        If Date.Now.Year <= 2025 Then

            Select Case intNowMonth

                Case 1, 2, 3
                    If intStatVykazMonth > 4 Then
                        MsgBox("Statistický výkaz je vždy nutno odeslat do 6. dne měsíce" & vbCrLf _
                                  & "následujícího po ukončeném čtvrtletí.", MsgBoxStyle.Information, "Systémová zpráva")
                    End If

                Case 4, 5, 6
                    If intStatVykazMonth < 4 Then
                        MsgBox("Statistický výkaz je vždy nutno odeslat do 6. dne měsíce" & vbCrLf _
                                  & "následujícího po ukončeném čtvrtletí.", MsgBoxStyle.Information, "Systémová zpráva")
                    End If

                Case 7, 8, 9
                    If intStatVykazMonth < 7 Then
                        MsgBox("Statistický výkaz je vždy nutno odeslat do 6. dne měsíce" & vbCrLf _
                                  & "následujícího po ukončeném čtvrtletí.", MsgBoxStyle.Information, "Systémová zpráva")
                    End If

                Case 10, 11, 12
                    If intStatVykazMonth < 10 Then
                        MsgBox("Statistický výkaz je vždy nutno odeslat do 6. dne měsíce" & vbCrLf _
                                  & "následujícího po ukončeném čtvrtletí.", MsgBoxStyle.Information, "Systémová zpráva")
                    End If

            End Select

        Else

            If intNowMonth = 1 Then

                Select Case intNowMonth

                    Case 1, 2, 3
                        If intStatVykazMonth > 4 Then
                            MsgBox("Statistický výkaz je vždy nutno odeslat do 6. dne měsíce" & vbCrLf _
                                      & "následujícího po ukončeném čtvrtletí.", MsgBoxStyle.Information, "Systémová zpráva")
                        End If

                    Case 4, 5, 6
                        If intStatVykazMonth < 4 Then
                            MsgBox("Statistický výkaz je vždy nutno odeslat do 6. dne měsíce" & vbCrLf _
                                      & "následujícího po ukončeném čtvrtletí.", MsgBoxStyle.Information, "Systémová zpráva")
                        End If

                    Case 7, 8, 9
                        If intStatVykazMonth < 7 Then
                            MsgBox("Statistický výkaz je vždy nutno odeslat do 6. dne měsíce" & vbCrLf _
                                      & "následujícího po ukončeném čtvrtletí.", MsgBoxStyle.Information, "Systémová zpráva")
                        End If

                    Case 10, 11, 12
                        If intStatVykazMonth < 10 Then
                            MsgBox("Statistický výkaz je vždy nutno odeslat do 6. dne měsíce" & vbCrLf _
                                      & "následujícího po ukončeném čtvrtletí.", MsgBoxStyle.Information, "Systémová zpráva")
                        End If

                End Select

            Else

                MsgBox("Statistický výkaz je vždy nutno odeslat do 6. dne následujícího měsíce", MsgBoxStyle.Information, "Systémová zpráva")

            End If

        End If

    End Sub

End Module
