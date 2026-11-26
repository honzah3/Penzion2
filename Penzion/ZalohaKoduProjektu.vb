Imports System.Diagnostics
Public Class ZalohaKoduProjektu

    Private strDataVstup As String = ""
    Private Sub TblKonstantyBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblKonstantyBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.TblKonstantyBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

    End Sub

    Private Sub ZalohaKoduProjektu_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        'Call subCopyFromDiskGoogle()
        'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.tblKonstanty'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.TblKonstantyTableAdapter.Fill(Me.DataPenzionDataSet.tblKonstanty)

        Me.Text = "Zálohování projektu - " & My.Application.Info.Title & " " & My.Application.Info.Version.ToString

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click
        Me.Close()
    End Sub

    Private Sub ZalohaKoduProjektu_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.F5 Then
            My.Forms.ProtokolZmen.Show()
            Me.Hide()
        End If

        If e.KeyCode = Keys.F6 Then
            Call SubZalohaProjektu()
        End If

    End Sub

    Private Sub ZalohaKoduProjektu_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        Try
            Me.Validate()
            Me.TblKonstantyBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        Catch ex As Exception
            MsgBox("Data nebyla uložena", MsgBoxStyle.Critical, "Záloha projektu")
        End Try

    End Sub

    Private Sub ZalohaKoduProjektu_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        My.Forms.Servis.Show()

    End Sub

    Private Sub ButtonSource_Click(sender As Object, e As EventArgs) Handles ButtonSource.Click

        If MsgBox("Opravdu chceš změnit nastavení cesty?", MsgBoxStyle.Question & MsgBoxStyle.YesNo, "Cesta k projektu") = MsgBoxResult.Yes Then

            Me.ProjektZdrojKoduTextBox.ReadOnly = False

            Dim fbd As New Windows.Forms.FolderBrowserDialog

            If fbd.ShowDialog = Windows.Forms.DialogResult.OK Then

                Me.ProjektZdrojKoduTextBox.Text = fbd.SelectedPath
                strProjectSource = Me.ProjektZdrojKoduTextBox.Text

            End If

            Me.ProjektZdrojKoduTextBox.ReadOnly = True

            Me.Validate()
            Me.TblKonstantyBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        End If

    End Sub

    Private Sub ButtonDestination_Click(sender As Object, e As EventArgs) Handles ButtonDestination.Click

        If MsgBox("Opravdu chceš změnit nastavení cesty?", MsgBoxStyle.Question & MsgBoxStyle.YesNo, "Cesta k zálohám projektu") = MsgBoxResult.Yes Then

            Me.ProjektZalohaKoduTextBox.ReadOnly = False

            Dim fbd As New Windows.Forms.FolderBrowserDialog

            If fbd.ShowDialog = Windows.Forms.DialogResult.OK Then

                Me.ProjektZalohaKoduTextBox.Text = fbd.SelectedPath
                strProjectDestination = Me.ProjektZalohaKoduTextBox.Text

            End If

            Me.ProjektZalohaKoduTextBox.ReadOnly = True

            Me.Validate()
            Me.TblKonstantyBindingSource.EndEdit()
            Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        End If

    End Sub

    Private Sub ButtonProtokolZmen_Click(sender As Object, e As EventArgs) Handles ButtonProtokolZmen.Click

        My.Forms.ProtokolZmen.Show()
        Me.Hide()

    End Sub

    Private Sub ButtonZalohaProjektu_Click(sender As Object, e As EventArgs) Handles ButtonZalohaProjektu.Click

        Call SubZalohaProjektu()

    End Sub

    Private Sub SubZalohaProjektu()

        ' Ověřit cestu k projektu
        If Not System.IO.Directory.Exists(strProjectSource) Then
            MsgBox("Není správně nastavena cesta k projektu." & vbCrLf & "Nastavená cesta:" & vbCrLf & strProjectSource & vbCrLf & "Zálohování projektu bude přerušeno!!!", MsgBoxStyle.Exclamation, "Systémová zpráva")
            Exit Sub
        End If

        If Not System.IO.File.Exists(strProjectSource & "\Penzion.sln") Then
            MsgBox("Není správně nastavena cesta k projektu." & vbCrLf & "Nastavená cesta:" & vbCrLf & strProjectSource & vbCrLf & "Zálohování projektu bude přerušeno!!!", MsgBoxStyle.Exclamation, "Systémová zpráva")
            Exit Sub
        End If

        ' Ověřit cestu k adresáři zálohy projektu, případně jeho vytvoření podle nastavené cesty
        If Not System.IO.Directory.Exists(strProjectDestination) Then

            If MsgBox("Nebyl nalezen adresář zálohy projektu " & vbCrLf & "podle nastavené cesty." & vbCrLf & "Bude vytvořen a zálohování bude pokračovat.", 276, "Systémová zpráva") = MsgBoxResult.No Then

                MsgBox("Zálohování projektu bylo zrušeno uživatelem.", MsgBoxStyle.Exclamation, "Systémová zpráva")
                Exit Sub

            Else
                IO.Directory.CreateDirectory(strProjectDestination)
            End If

        End If

        ' Zálohování projektu
        Call StopDevHub()
        Call SubCopyDirectory()
        Call StartDevHub()

        Me.Refresh()

        Me.ButtonKonec.Select()

    End Sub

    Public Sub StopDevHub()
        Try
            Dim processes As Process() = Process.GetProcessesByName("DevHub")
            For Each proc As Process In processes
                proc.Kill()
                proc.WaitForExit(3000)
            Next
        Catch ex As Exception
            MsgBox("Chyba při zastavení DevHub: " & ex.Message)
        End Try
    End Sub

    Public Sub StartDevHub()
        Try
            ' Cesta pro rok 2026 (zkontrolujte edici Community/Professional/Enterprise)
            Dim cesta As String = "C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\DevHub.exe"
            If System.IO.File.Exists(cesta) Then
                Process.Start(cesta)
            End If
        Catch ex As Exception
            MsgBox("Chyba při spuštění DevHub: " & ex.Message)
        End Try
    End Sub
    Private Sub ProjektZalohaKoduTextBox_Click(sender As Object, e As EventArgs) Handles ProjektZalohaKoduTextBox.Click

        If Me.ProjektZalohaKoduTextBox.ReadOnly = True Then
            If MsgBox("Opravdu chceš změnit nastavení cesty?", MsgBoxStyle.Question & MsgBoxStyle.YesNo, "Cesta k zálohám projektu") = MsgBoxResult.Yes Then
                Me.ProjektZalohaKoduTextBox.ReadOnly = False
                'Me.ProjektZalohaKoduTextBox.Focus()
            Else
                Me.ButtonKonec.Select()
            End If
        End If

    End Sub

    Private Sub ProjektZdrojKoduTextBox_Click(sender As Object, e As EventArgs) Handles ProjektZdrojKoduTextBox.Click

        If Me.ProjektZdrojKoduTextBox.ReadOnly = True Then
            If MsgBox("Opravdu chceš změnit nastavení cesty?", MsgBoxStyle.Question & MsgBoxStyle.YesNo, "Cesta k projektu") = MsgBoxResult.Yes Then
                Me.ProjektZdrojKoduTextBox.ReadOnly = False
                'Me.ProjektZdrojKoduTextBox.Focus()
            Else
                Me.ButtonKonec.Select()
            End If
        End If

    End Sub

    Private Sub ProjektZdrojKoduTextBox_TextChanged(sender As Object, e As EventArgs) Handles ProjektZdrojKoduTextBox.TextChanged
        Try

            strProjectSource = Me.ProjektZdrojKoduTextBox.Text

        Catch ex As Exception
            MsgBox("Data nebyla uložena", MsgBoxStyle.Critical, "Cesta k projektu")
            Me.ProjektZdrojKoduTextBox.ReadOnly = True
        End Try
    End Sub

    Private Sub ProjektZalohaKoduTextBox_TextChanged(sender As Object, e As EventArgs) Handles ProjektZalohaKoduTextBox.TextChanged
        Try

            strProjectDestination = Me.ProjektZalohaKoduTextBox.Text

        Catch ex As Exception
            MsgBox("Data nebyla uložena", MsgBoxStyle.Critical, "Cesta k zálohám projektu")
            Me.ProjektZalohaKoduTextBox.ReadOnly = True
        End Try
    End Sub

    Private Sub ProjektZalohaKoduTextBox_Leave(sender As Object, e As EventArgs) Handles ProjektZalohaKoduTextBox.Leave

        Try
            If strDataVstup <> ProjektZalohaKoduTextBox.Text Then
                Me.Validate()
                Me.TblKonstantyBindingSource.EndEdit()
                Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

                If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

                Me.ProjektZalohaKoduTextBox.ReadOnly = True
            End If

        Catch ex As Exception
            MsgBox("Data nebyla uložena", MsgBoxStyle.Critical, "Cesta k zálohám projektu")
            Me.ProjektZalohaKoduTextBox.ReadOnly = True
        End Try
    End Sub

    Private Sub ProjektZdrojKoduTextBox_Leave(sender As Object, e As EventArgs) Handles ProjektZdrojKoduTextBox.Leave

        Try
            If strDataVstup <> ProjektZdrojKoduTextBox.Text Then
                Me.Validate()
                Me.TblKonstantyBindingSource.EndEdit()
                Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

                If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

                Me.ProjektZdrojKoduTextBox.ReadOnly = True
            End If

        Catch ex As Exception
            MsgBox("Data nebyla uložena", MsgBoxStyle.Critical, "Cesta k projektu")
            Me.ProjektZdrojKoduTextBox.ReadOnly = True
        End Try
    End Sub

    Private Sub ProjektZalohaKoduTextBox_Enter(sender As Object, e As EventArgs) Handles ProjektZalohaKoduTextBox.Enter

        strDataVstup = ProjektZalohaKoduTextBox.Text

    End Sub

    Private Sub ProjektZdrojKoduTextBox_Enter(sender As Object, e As EventArgs) Handles ProjektZdrojKoduTextBox.Enter

        strDataVstup = ProjektZdrojKoduTextBox.Text

    End Sub


    Private Sub ZalohaKoduProjektu_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub
End Class