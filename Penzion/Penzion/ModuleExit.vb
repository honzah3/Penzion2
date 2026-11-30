Module ModuleExit

    Sub SubExit()

        Try

            If MsgBox("Chceš opravdu ukončit program?", 33, "Konec programu") = MsgBoxResult.Cancel Then Exit Sub

            Call subToConfigTxt()
            Call subZapsaniZalohy()

            strCalendarAutoOrMan = True
            Call endCalendar()

            Call subLog("KONEC PROGRAMU - vynucený konec programu CTRL+DEL", "", "")
            Call subCopyToDiskGoogle()

            Application.ExitThread()
            Application.Exit()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

End Module
