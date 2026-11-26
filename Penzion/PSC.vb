Public Class PSC

    Private Sub TblPSCBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TblPSCBindingNavigatorSaveItem.Click

        Me.Validate()
        Me.TblPSCBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

    End Sub

    Private Sub PSC_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        'Call subCopyFromDiskGoogle()
        'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.tblPSC'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.TblPSCTableAdapter.Fill(Me.DataPenzionDataSet.tblPSC)

        ' Nastavení přístupových práv
        Select Case admCiselniky
            Case 1
                Me.TblPSCDataGridView.ReadOnly = False
                Me.Text = "Země"
            Case 2
                Me.TblPSCDataGridView.ReadOnly = True
                Me.TblPSCBindingNavigator.Visible = False
                Me.Text = "Země  (jen pro čtení)"
            Case Else
                MsgBox("Přístup odepřen", MsgBoxStyle.Information, "Systémová zpráva")
                Me.Close()
        End Select

    End Sub

    Private Sub PSC_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Me.Validate()
        Me.TblPSCBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)
        Cursor = Cursors.WaitCursor
    End Sub

    Private Sub PSC_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        Call subCopyToDiskGoogle()
        My.Forms.Ciselniky.Show()

    End Sub

    Private Sub ButtonKonec_Click(sender As Object, e As EventArgs) Handles ButtonKonec.Click
        Me.Close()
    End Sub

    Private Sub ButtonPSC_Click(sender As Object, e As EventArgs) Handles ButtonPSC.Click
        Try
            Dim strHledat As String
            strHledat = InputBox("Zadej PSČ:", "Hledání dle PSČ")
            If strHledat.IndexOf(" ") = -1 Then
                strHledat = strHledat.Substring(0, 3) & " " & strHledat.Substring(3, 2)
            End If
            Me.TblPSCBindingSource.Position = TblPSCBindingSource.Find("PSC", strHledat)
        Catch ex As Exception
            MsgBox("Chyba hledání dle PSČ" & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Systémová zpráva")
        End Try

    End Sub

    Private Sub ButtonObec_Click(sender As Object, e As EventArgs) Handles ButtonObec.Click
        Try
            Dim strHledat As String
            strHledat = InputBox("Zadej obec:", "Hledání dle jména obce")
            Me.TblPSCBindingSource.Position = TblPSCBindingSource.Find("ID", HledatObec(strHledat))
        Catch ex As Exception
            MsgBox("Chyba hledání dle obce" & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Systémová zpráva")
        End Try

    End Sub

    Private Sub ButtonPosta_Click(sender As Object, e As EventArgs) Handles ButtonPosta.Click
        Try
            Dim strHledat As String
            strHledat = InputBox("Zadej poštu:", "Hledání dle pošty")
            Me.TblPSCBindingSource.Position = TblPSCBindingSource.Find("ID", HledatPostu(strHledat))
        Catch ex As Exception
            MsgBox("Chyba hledání dle pošty" & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Systémová zpráva")
        End Try

    End Sub

    Private Sub PSC_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub
End Class