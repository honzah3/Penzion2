Public Class OProgramu

    Private Sub TblVerzeDatBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblVerzeDatBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.TblVerzeDatBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

    End Sub

    Private Sub OProgramu_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

        Me.TextBoxTitle.Text = My.Application.Info.Title
        Me.TextBoxDescription.Text = My.Application.Info.Description
        Me.TextBoxCompany.Text = My.Application.Info.CompanyName
        Me.TextBoxProduct.Text = My.Application.Info.ProductName
        Me.TextBoxCopyright.Text = My.Application.Info.Copyright

        If System.Deployment.Application.ApplicationDeployment.IsNetworkDeployed Then
            Me.TextBoxVerzePublikovani.Text = System.Deployment.Application.ApplicationDeployment.CurrentDeployment.CurrentVersion.ToString()
        Else
            Me.TextBoxVerzePublikovani.Text = Application.ProductVersion
        End If

        ' Assembly version
        Me.TextBoxAssemblyVersion.Text = My.Application.Info.Version.ToString

        ' File version
        Me.TextBoxFileVersion.Text = Application.ProductVersion.ToString

        Me.TextBoxCestaKDatum.Text = HlavniAdresar

        ' Pracovní oblast
        Me.TextBoxPracovniOblast.Text = Screen.PrimaryScreen.WorkingArea.Width & " x " & Screen.PrimaryScreen.WorkingArea.Height

    End Sub

    Private Sub OProgramu_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        My.Forms.Sluzby.Show()

    End Sub

    Private Sub OProgramu_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        'Call subCopyFromDiskGoogle()
        'TODO: This line of code loads data into the 'DataPenzionDataSet.tblVerzeDat' table. You can move, or remove it, as needed.
        Me.TblVerzeDatTableAdapter.Fill(Me.DataPenzionDataSet.tblVerzeDat)

    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub


    Private Sub OProgramu_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Cursor = Cursors.WaitCursor
    End Sub


End Class