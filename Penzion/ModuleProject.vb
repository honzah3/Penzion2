Module ModuleProject

    Public Sub SubCopyDirectory()

        'Dim strProjectDestinationVerze As String = strProjectDestination & "\Penzion " & My.Application.Info.Version.ToString
        Dim strProjectDestinationVerze As String = strProjectDestination & "\Penzion " & Application.ProductVersion.ToString & "-" & My.Application.Info.Version.Revision.ToString()

        If MsgBox("Opravdu chceš zálohovat projekt?", 33, "Zálohování projektu") = MsgBoxResult.Ok Then

            ' Smazání předchozí zálohy se stejným číslem verze
            If System.IO.Directory.Exists(strProjectDestinationVerze) Then
                'IO.Directory.Delete(strProjectDestinationVerze, True)
                'FileIO.FileSystem.DeleteDirectory(strProjectDestinationVerze)
                My.Computer.FileSystem.DeleteDirectory(strProjectDestinationVerze, FileIO.UIOption.AllDialogs, FileIO.RecycleOption.DeletePermanently, FileIO.UICancelOption.DoNothing)
            End If

            ' Vytvoření nového adresáře zálohy s uvedením verze projektu
            If Not IO.Directory.Exists(strProjectDestinationVerze) Then
                IO.Directory.CreateDirectory(strProjectDestinationVerze)
            End If

            ' Kontrola zdrojové a cílové složky
            If strProjectSource = strProjectDestinationVerze Then
                MsgBox("Nelze zálohovat projekt do stejné složky." & vbCrLf & "Záloha nebyla provedena.", MsgBoxStyle.Critical, "Chyba zálohy projektu")
                Exit Sub
            End If

            ' Zálohování projektu
            FileIO.FileSystem.CopyDirectory(strProjectSource, strProjectDestinationVerze, FileIO.UIOption.AllDialogs)

            MsgBox("Zálohování projektu bylo úspěšně dokončeno.", MsgBoxStyle.Information, "Zálohování projektu")

        Else
            MsgBox("Záloha projektu zrušena uživatelem.", MsgBoxStyle.Exclamation, "Zálohování projektu")
            My.Forms.ZalohaKoduProjektu.ButtonKonec.Select()
        End If

    End Sub


End Module
