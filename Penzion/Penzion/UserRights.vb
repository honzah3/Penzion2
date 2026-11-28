Public Class UsersRights

    Private Sub UsersRights_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        'Call subCopyToDiskGoogle()
        My.Forms.Sluzby.Show()

    End Sub

    Private Sub UsersRights_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If strPismo > 0 Then
            ZmenLabel(Me, strPismo)
            MakeExcludedControlsExplicit(Me)
            Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
            ApplyFontToForm(Me, appFont)
        End If


        'Call subCopyFromDiskGoogle()
        'TODO: Tento řádek načte data do tabulky 'DataPenzionDataSet.regPrava'. Můžete jej přesunout nebo jej odstranit podle potřeby.
        Me.RegPravaTableAdapter.Fill(Me.DataPenzionDataSet.regPrava)
        'TODO: This line of code loads data into the 'DataPenzionDataSet.tblAdmin' table. You can move, or remove it, as needed.
        Me.TblAdminTableAdapter.Fill(Me.DataPenzionDataSet.tblAdmin)

        ' Vypsání textu podle nastavených práv (viz Function)
        Me.TextBoxLogin.Text = strLogin
        Me.TextBoxAdministrator.Text = subUserRightsAdmin(admAdministrace)
        Me.TextBoxLite.Text = subLite(admLite)


        Me.TextBoxZakaznik.Text = subUserRights(admZakaznik)
        Select Case admZakaznik
            Case 1
                TextBoxZakaznik.BackColor = Color.LimeGreen
            Case 2
                TextBoxZakaznik.BackColor = Color.LightPink
            Case 3
                TextBoxZakaznik.BackColor = Color.Coral
            Case 4
                TextBoxZakaznik.BackColor = Color.LimeGreen
            Case 5
                TextBoxZakaznik.BackColor = Color.Coral
        End Select

        Me.TextBoxObjednavka.Text = subUserRights(admObjednavka)
        Select Case admObjednavka
            Case 1
                TextBoxObjednavka.BackColor = Color.LimeGreen
            Case 2
                TextBoxObjednavka.BackColor = Color.LightPink
            Case 3
                TextBoxObjednavka.BackColor = Color.Coral
            Case 4
                TextBoxObjednavka.BackColor = Color.LimeGreen
            Case 5
                TextBoxObjednavka.BackColor = Color.Coral
        End Select

        Me.TextBoxSluzby.Text = subUserRights(admSluzby)
        Select Case admSluzby
            Case 1
                TextBoxSluzby.BackColor = Color.LimeGreen
            Case 2
                TextBoxSluzby.BackColor = Color.LightPink
            Case 3
                TextBoxSluzby.BackColor = Color.Coral
            Case 4
                TextBoxSluzby.BackColor = Color.LimeGreen
            Case 5
                TextBoxSluzby.BackColor = Color.Coral
        End Select

        Me.TextBoxCiselniky.Text = subUserRights(admCiselniky)
        Select Case admCiselniky
            Case 1
                TextBoxCiselniky.BackColor = Color.LimeGreen
            Case 2
                TextBoxCiselniky.BackColor = Color.LightPink
            Case 3
                TextBoxCiselniky.BackColor = Color.Coral
            Case 4
                TextBoxCiselniky.BackColor = Color.LimeGreen
            Case 5
                TextBoxCiselniky.BackColor = Color.Coral
        End Select

        Me.TextBoxIdentifikace.Text = subUserRights(admIdentifikace)
        Select Case admIdentifikace
            Case 1
                TextBoxIdentifikace.BackColor = Color.LimeGreen
            Case 2
                TextBoxIdentifikace.BackColor = Color.LightPink
            Case 3
                TextBoxIdentifikace.BackColor = Color.Coral
            Case 4
                TextBoxIdentifikace.BackColor = Color.LimeGreen
            Case 5
                TextBoxIdentifikace.BackColor = Color.Coral
        End Select

        Me.TextBoxCeniky.Text = subUserRights(admCeniky)
        Select Case admCeniky
            Case 1
                TextBoxCeniky.BackColor = Color.LimeGreen
            Case 2
                TextBoxCeniky.BackColor = Color.LightPink
            Case 3
                TextBoxCeniky.BackColor = Color.Coral
            Case 4
                TextBoxCeniky.BackColor = Color.LimeGreen
            Case 5
                TextBoxCeniky.BackColor = Color.Coral
        End Select

        Me.TextBoxZalohovani.Text = subUserRights(admZalohovani)
        Select Case admZalohovani
            Case 1
                TextBoxZalohovani.BackColor = Color.LimeGreen
            Case 2
                TextBoxZalohovani.BackColor = Color.LightPink
            Case 3
                TextBoxZalohovani.BackColor = Color.Coral
            Case 4
                TextBoxZalohovani.BackColor = Color.LimeGreen
            Case 5
                TextBoxZalohovani.BackColor = Color.Coral
        End Select

        Me.TextBoxPrepinace.Text = subUserRights(admPrepinace)
        Select Case admPrepinace
            Case 1
                TextBoxPrepinace.BackColor = Color.LimeGreen
            Case 2
                TextBoxPrepinace.BackColor = Color.LightPink
            Case 3
                TextBoxPrepinace.BackColor = Color.Coral
            Case 4
                TextBoxPrepinace.BackColor = Color.LimeGreen
            Case 5
                TextBoxPrepinace.BackColor = Color.Coral
        End Select

        Me.TextBoxUK.Text = subUserRights(admKontrolaDatProUbytKnihu)
        Select Case admKontrolaDatProUbytKnihu
            Case 1
                TextBoxUK.BackColor = Color.LimeGreen
            Case 2
                TextBoxUK.BackColor = Color.LightPink
            Case 3
                TextBoxUK.BackColor = Color.Coral
            Case 4
                TextBoxUK.BackColor = Color.LimeGreen
            Case 5
                TextBoxUK.BackColor = Color.Coral
        End Select

        Me.TextBoxSV.Text = subUserRights(admVyberProStatVykaz)
        Select Case admVyberProStatVykaz
            Case 1
                TextBoxSV.BackColor = Color.LimeGreen
            Case 2
                TextBoxSV.BackColor = Color.LightPink
            Case 3
                TextBoxSV.BackColor = Color.Coral
            Case 4
                TextBoxSV.BackColor = Color.LimeGreen
            Case 5
                TextBoxSV.BackColor = Color.Coral
        End Select

        Me.TextBoxTrzby.Text = subUserRights(admTrzby)
        Select Case admTrzby
            Case 1
                TextBoxTrzby.BackColor = Color.LimeGreen
            Case 2
                TextBoxTrzby.BackColor = Color.LightPink
            Case 3
                TextBoxTrzby.BackColor = Color.Coral
            Case 4
                TextBoxTrzby.BackColor = Color.LimeGreen
            Case 5
                TextBoxTrzby.BackColor = Color.Coral
        End Select

        Me.TextBoxLogy.Text = subUserRights(admLogy)
        Select Case admLogy
            Case 1
                TextBoxLogy.BackColor = Color.LimeGreen
            Case 2
                TextBoxLogy.BackColor = Color.LightPink
            Case 3
                TextBoxLogy.BackColor = Color.Coral
            Case 4
                TextBoxLogy.BackColor = Color.LimeGreen
            Case 5
                TextBoxLogy.BackColor = Color.Coral
        End Select

        Me.TextBoxKontrolaDatCelkova.Text = subUserRights(admKontrolaDatCelkova)
        Select Case admKontrolaDatCelkova
            Case 1
                TextBoxKontrolaDatCelkova.BackColor = Color.LimeGreen
            Case 2
                TextBoxKontrolaDatCelkova.BackColor = Color.LightPink
            Case 3
                TextBoxKontrolaDatCelkova.BackColor = Color.Coral
            Case 4
                TextBoxKontrolaDatCelkova.BackColor = Color.LimeGreen
            Case 5
                TextBoxKontrolaDatCelkova.BackColor = Color.Coral
        End Select

    End Sub

    Function subUserRights(ByVal strRights As Integer) As String

        ' Vypsání textu podle nastavených práv
        Dim cn As New ADODB.Connection
        Dim rsPrava As New ADODB.Recordset

        Dim strFilter As String
        cn.Open(con)
        rsPrava.Open("regPrava", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

        Select Case strRights
            Case 1
                strFilter = "ID=1"
                rsPrava.Filter = strFilter
                Return rsPrava.Fields("Pravo").Value
            Case 2
                strFilter = "ID=2"
                rsPrava.Filter = strFilter
                Return rsPrava.Fields("Pravo").Value
            Case 3
                strFilter = "ID=3"
                rsPrava.Filter = strFilter
                Return rsPrava.Fields("Pravo").Value
            Case 4
                strFilter = "ID=4"
                rsPrava.Filter = strFilter
                Return rsPrava.Fields("Pravo").Value
            Case 5
                strFilter = "ID=5"
                rsPrava.Filter = strFilter
                Return rsPrava.Fields("Pravo").Value
            Case Else
                MsgBox("Tato úroveň přístupových práv není nastavena ve formuláři UserRights." & vbCrLf & "Kontaktujte administrátora.", MsgBoxStyle.Exclamation, "Systémová zpráva")
        End Select


        rsPrava.Close()
        cn.Close()

    End Function

    Private Sub TblAdminBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblAdminBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.TblAdminBindingSource.EndEdit()
        Call subSaveData(Me.DataPenzionDataSet, Me.TableAdapterManager)

        If SaveTrue = True Then MsgBox("Záznam byl uložen.", MsgBoxStyle.Information, "Systémová zpráva")

    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click
        Me.Close()

    End Sub

    Function subUserRightsAdmin(ByVal strAdmin As Boolean)

        ' Vypsání textu podle nastavených práv
        If strAdmin Then
            Return "ANO"
        Else
            Return "NE"
        End If

    End Function

    Function subLite(ByVal strLite As Boolean)

        ' Vypsání textu podle nastavených práv
        If strLite Then
            Return "ANO"
        Else
            Return "NE"
        End If

    End Function

    Private Sub UsersRights_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Cursor = Cursors.WaitCursor
    End Sub


    Private Sub UsersRights_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub UsersRights_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Me.Visible = True Then
            ' Objednavka se otvírá

        Else
            ' Objednavka se zavírá
        End If

    End Sub


End Class