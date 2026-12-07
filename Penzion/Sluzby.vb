Imports System.ComponentModel

Public Class Sluzby

    Private Sub ButtonLog_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonLog.Click

        Cursor = Cursors.WaitCursor
        My.Forms.Logy.Show()

        Me.Hide()

    End Sub
    Private Sub Sluzby_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        Call subCopyToDiskGoogle()
        Cursor = Cursors.WaitCursor
        My.Forms.PrehledObjednavek.Show()

    End Sub

    Private Sub ButtonUserRights_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonUserRights.Click

        Cursor = Cursors.WaitCursor
        My.Forms.UsersRights.Show()

        Me.Hide()

    End Sub

    Private Sub ButtonZmenaHesla_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonZmenaHesla.Click

        Cursor = Cursors.WaitCursor
        My.Forms.ChangePassword.Show()

        Me.Hide()

    End Sub

    Private Sub ButtonZaloha_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonZaloha.Click

        ' oprava 205
        Cursor = Cursors.WaitCursor
        If admZalohovani = 2 Or admZalohovani = 3 Or admZalohovani = 5 Then
            MsgBox("Přístup není povolen.", 48, "Systémová zpráva")
            Exit Sub
        End If

        My.Forms.ZalohaObnova.Show()
        Me.Hide()

    End Sub

    Private Sub ButtonKonec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonKonec.Click

        Me.Close()

    End Sub

    Private Sub ButtonAdministrace_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonAdministrace.Click

        If admAdministrace > 2 Then
            MsgBox("Přístup není povolen.", 48, "Systémová zpráva")
            Exit Sub
        End If

        Cursor = Cursors.WaitCursor
        My.Forms.Administrace1.Show()

        Me.Hide()

    End Sub

    Private Sub ButtonCiselniky_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonCiselniky.Click

        If admCiselniky > 2 Then
            MsgBox("Přístup není povolen.", 48, "Systémová zpráva")
            Exit Sub
        End If

        Cursor = Cursors.WaitCursor
        My.Forms.Ciselniky.Show()

        Me.Hide()

    End Sub

    Private Sub ButtonPrepinace_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonPrepinace.Click

        Cursor = Cursors.WaitCursor
        My.Forms.Prepinace.Show()

        Me.Hide()

    End Sub

    Private Sub ButtonOProgramu_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonOProgramu.Click

        Cursor = Cursors.WaitCursor
        My.Forms.OProgramu.Show()

        Me.Hide()

    End Sub

    Private Sub ButtonCenikUbytovani_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonCenikUbytovani.Click

        Cursor = Cursors.WaitCursor
        strCenySDPH = True
        strOtevreniCeniku = "Vse"

        My.Forms.CenikyUbytovani.Show()

        Me.Hide()

    End Sub

    Private Sub ButtonCenikStravovani_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonCenikStravovani.Click

        Cursor = Cursors.WaitCursor
        My.Forms.CenikStravovani.Show()

        Me.Hide()

    End Sub

    Private Sub ButtonIdentifikace_Click(sender As System.Object, e As System.EventArgs) Handles ButtonIdentifikace.Click

        Cursor = Cursors.WaitCursor
        My.Forms.KontaktniUdaje.Show()

        Me.Hide()

    End Sub

    Private Sub ButtonPrehledPokoju_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonPrehledPokoju.Click

        Cursor = Cursors.WaitCursor
        strPokojeClosed = "sluzby"

        My.Forms.Pokoje.Show()

        My.Forms.Pokoje.RegPokojeDataGridView.CurrentCell = Nothing
        My.Forms.Pokoje.RegPokojeBindingNavigator.Visible = False
        'My.Forms.Pokoje.RegPokojeDataGridView.ReadOnly = True
        My.Forms.Pokoje.RegPokojeDataGridView.Enabled = False
        My.Forms.Pokoje.Text = "Přehled pokojů a jejich vybavení   (jen pro čtení)"

        Me.Hide()

    End Sub

    Private Sub ButtonStatistika_Click(sender As System.Object, e As System.EventArgs) Handles ButtonStatistika.Click

        Cursor = Cursors.WaitCursor
        My.Forms.Statistika.Show()

        Me.Hide()

    End Sub

    Private Sub ButtonTrzby_Click(sender As System.Object, e As System.EventArgs) Handles ButtonTrzby.Click

        Cursor = Cursors.WaitCursor
        My.Forms.Trzby.Show()

        Me.Hide()

    End Sub

    Private Sub ButtonKontrola_Click(sender As System.Object, e As System.EventArgs) Handles ButtonKontrola.Click

        Cursor = Cursors.WaitCursor
        'Nastavení proměnné určuje odkud se spouští ModuleKontrola.vb
        strKontrolaObsazenostiPokoju = False

        'Nastavení proměnné, která určuje zda již byl proveden výpočet kontroly dat
        strKontrolaDatProvedena = False

        My.Forms.KontrolaDat.Show()

        Me.Hide()

    End Sub

    Private Sub ButtonCalendar_Click(sender As System.Object, e As System.EventArgs) Handles ButtonCalendar.Click

        Cursor = Cursors.WaitCursor
        strCalendarAutoOrMan = False
        Call myCalendar()

    End Sub

    Private Sub Sluzby_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        Try

            If strPismo > 0 Then
                ZmenLabel(Me, strPismo)
                MakeExcludedControlsExplicit(Me)
                Dim appFont As New System.Drawing.Font(TypPisma, strPismo) ' upravte podle potřeby
                ApplyFontToForm(Me, appFont)
            End If


            Dim cn As New ADODB.Connection
            Dim rsPrep As New ADODB.Recordset

            Dim strPrirustkovyCalendar As Boolean
            Dim strSouhrnnyCalendar As Boolean

            ''''''''''''''''''''''''''''''''''''''''''''''
            ' Otestování přepínačů pro výběr kalendář
            ''''''''''''''''''''''''''''''''''''''''''''''
            cn.Open(con)
            rsPrep.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            strPrirustkovyCalendar = rsPrep.Fields("CalendarPrirustkovy").Value
            strSouhrnnyCalendar = rsPrep.Fields("CalendarSouhrnny").Value

            rsPrep.Close()
            cn.Close()


            If strSouhrnnyCalendar = True Or strPrirustkovyCalendar = True Then
                Me.ButtonCalendar.Visible = True
            Else
                Me.ButtonCalendar.Visible = False
            End If



            ' Přístupová práva

            If admLite = False Then

                Select Case admSluzby
                    Case 1, 4
                        'If admAdministrace = True Then
                        '    Me.ButtonServis.Visible = True
                        '    Me.ButtonAdministrace.Visible = True
                        '    Me.ButtonLog.Visible = True
                        '    Me.ButtonPrepinace.Visible = True
                        '    Me.ButtonCiselniky.Visible = True
                        'Else
                        '    Me.ButtonServis.Visible = False
                        '    Me.ButtonAdministrace.Visible = False
                        '    Me.ButtonLog.Visible = False
                        '    Me.ButtonPrepinace.Visible = False
                        '    Me.ButtonCiselniky.Visible = False
                        'End If

                        If admKontrolaDatCelkova = 1 Or admKontrolaDatCelkova = 4 Then
                            Me.ButtonKontrola.Visible = True
                            'Me.ButtonKontrolniSestavy.Visible = True
                        Else
                            Me.ButtonKontrola.Visible = False
                            'Me.ButtonKontrolniSestavy.Visible = False
                        End If

                        If admIdentifikace = 1 Or admIdentifikace = 2 Or admIdentifikace = 4 Then
                            Me.ButtonIdentifikace.Visible = True
                        Else
                            Me.ButtonIdentifikace.Visible = False
                        End If

                        If admCiselniky = 1 Or admCiselniky = 2 Or admCiselniky = 4 Then
                            Me.ButtonCiselniky.Visible = True
                        Else
                            Me.ButtonCiselniky.Visible = False
                        End If

                        If admZalohovani = 1 Or admZalohovani = 4 Then
                            Me.ButtonZaloha.Visible = True
                        Else
                            Me.ButtonZaloha.Visible = False
                        End If

                        If admPrepinace = 1 Or admPrepinace = 2 Or admPrepinace = 4 Then
                            Me.ButtonPrepinace.Visible = True
                        Else
                            Me.ButtonPrepinace.Visible = False
                        End If

                        If admLogy = 1 Or admLogy = 4 Then
                            Me.ButtonLog.Visible = True
                        Else
                            Me.ButtonLog.Visible = False
                        End If

                        If admTrzby = 1 Or admTrzby = 2 Or admTrzby = 4 Then
                            Me.ButtonTrzby.Visible = True
                        Else
                            Me.ButtonTrzby.Visible = False
                        End If

                        If admCeniky = 1 Or admCeniky = 2 Or admCeniky = 4 Then
                            Me.ButtonCenikUbytovani.Visible = True
                            Me.ButtonCenikStravovani.Visible = True
                            Me.ButtonCelaBudova.Visible = True
                            Me.ButtonCenikSluzeb.Visible = True
                        Else
                            Me.ButtonCenikUbytovani.Visible = False
                            Me.ButtonCenikStravovani.Visible = False
                            Me.ButtonCelaBudova.Visible = False
                            Me.ButtonCenikSluzeb.Visible = False
                        End If

                        If admKontrolaDatProUbytKnihu = 1 Or admKontrolaDatProUbytKnihu = 2 Or admKontrolaDatProUbytKnihu = 4 Then
                            Me.ButtonUbytovaciKniha.Visible = True
                        Else
                            Me.ButtonUbytovaciKniha.Visible = False
                        End If

                        If admVyberProStatVykaz = 1 Or admVyberProStatVykaz = 2 Or admVyberProStatVykaz = 4 Then
                            Me.ButtonStatistika.Visible = True
                        Else
                            Me.ButtonStatistika.Visible = False
                        End If

                    Case Else
                        Me.ButtonAdministrace.Visible = False
                        Me.ButtonServis.Visible = False

                        Me.ButtonZaloha.Visible = False
                        Me.ButtonPrepinace.Visible = False
                        Me.ButtonCiselniky.Visible = False
                        Me.ButtonLog.Visible = False
                        Me.ButtonUbytovaciKniha.Visible = False
                        Me.ButtonStatistika.Visible = False
                        Me.ButtonTrzby.Visible = False
                        Me.ButtonKontrola.Visible = False
                        'Me.ButtonKontrolniSestavy.Visible = False

                End Select

                'If admAdministrace = True Then
                '    Me.ButtonServis.Visible = True
                '    Me.ButtonAdministrace.Visible = True
                '    Me.ButtonLog.Visible = True
                '    Me.ButtonPrepinace.Visible = True
                '    Me.ButtonCiselniky.Visible = True
                'Else
                '    Me.ButtonServis.Visible = False
                '    Me.ButtonAdministrace.Visible = False
                '    Me.ButtonLog.Visible = False
                '    Me.ButtonPrepinace.Visible = False
                '    Me.ButtonCiselniky.Visible = False
                'End If

            Else

                Me.ButtonAdministrace.Visible = False
                Me.ButtonServis.Visible = False
                Me.ButtonPrepinace.Visible = False
                Me.ButtonCiselniky.Visible = False
                Me.ButtonLog.Visible = False
                Me.ButtonStatistika.Visible = False
                Me.ButtonKontrola.Visible = False
                'Me.ButtonKontrolniSestavy.Visible = False
                Me.ButtonDoUloziste.Visible = False
                Me.ButtonZUloziste.Visible = False

                If admZalohovani = 1 Or admZalohovani = 4 Then
                    Me.ButtonZaloha.Visible = True
                Else
                    Me.ButtonZaloha.Visible = False
                End If

                If admTrzby = 1 Or admTrzby = 2 Or admTrzby = 4 Then
                    Me.ButtonTrzby.Visible = True
                Else
                    Me.ButtonTrzby.Visible = False
                End If

                If admKontrolaDatProUbytKnihu = 1 Or admKontrolaDatProUbytKnihu = 2 Or admKontrolaDatProUbytKnihu = 4 Then
                    Me.ButtonUbytovaciKniha.Visible = True
                Else
                    Me.ButtonUbytovaciKniha.Visible = False
                End If

                If admVyberProStatVykaz = 1 Or admVyberProStatVykaz = 2 Or admVyberProStatVykaz = 4 Then
                    Me.ButtonStatistika.Visible = True
                Else
                    Me.ButtonStatistika.Visible = False
                End If

            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonServis_Click(sender As Object, e As EventArgs) Handles ButtonServis.Click

        Cursor = Cursors.WaitCursor
        My.Forms.Servis.Show()

        Me.Hide()

    End Sub

    Private Sub ButtonUbytovaciKapacita_Click(sender As Object, e As EventArgs) Handles ButtonUbytovaciKapacita.Click

        strUbytovaciKapacita = True

        Cursor = Cursors.WaitCursor
        My.Forms.Budovy.Show()

        'My.Forms.Budovy.RegBudovyDataGridView.ReadOnly = True
        My.Forms.Budovy.RegBudovyDataGridView.CurrentCell = Nothing
        My.Forms.Budovy.RegBudovyDataGridView.Enabled = False
        My.Forms.Budovy.RegBudovyBindingNavigator.Visible = False

        My.Forms.Budovy.Text = "Ubytovací kapacita (jen pro čtení)"

        Me.Hide()

    End Sub

    Private Sub ButtonUbytovaciKniha_Click(sender As Object, e As EventArgs) Handles ButtonUbytovaciKniha.Click

        Cursor = Cursors.WaitCursor
        My.Forms.UbytovaciKnihaNastaveni.Show()

        Me.Hide()

    End Sub

    Private Sub Sluzby_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Cursor = Cursors.WaitCursor
    End Sub

    Private Sub ButtonCenikSluzeb_Click(sender As Object, e As EventArgs) Handles ButtonCenikSluzeb.Click

        Cursor = Cursors.WaitCursor
        My.Forms.CenikSluzeb.Show()
        Me.Hide()

    End Sub

    Private Sub ButtonKontrolniSestavy_Click(sender As Object, e As EventArgs) Handles ButtonKontrolniSestavy.Click

        My.Forms.KontrolniSestavy.Show()
        Me.Hide()

    End Sub

    Private Sub ButtonCelaBudova_Click(sender As Object, e As EventArgs) Handles ButtonCelaBudova.Click

        Cursor = Cursors.WaitCursor
        strCenySDPH = True
        strOtevreniCeniku = "Vse"

        My.Forms.CenikCelaBudova.Show()

        Me.Hide()

    End Sub

    Private Sub Sluzby_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        ' Vynucený Konec programu
        If Control.ModifierKeys = 131072 And e.KeyCode = Keys.Delete Then
            Call SubExit()
        End If

    End Sub

    Private Sub Sluzby_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default
        Me.ButtonKonec.Select()

    End Sub

    Private Sub Sluzby_MouseClick(sender As Object, e As MouseEventArgs) Handles Me.MouseClick

        If Me.Visible = True Then
            ' Objednavka se otvírá

        Else
            ' Objednavka se zavírá


        End If

    End Sub

    Private Sub ButtonZUloziste_Click(sender As Object, e As EventArgs) Handles ButtonZUloziste.Click

        ' Načtení dat z úložiště Disk Google G do adresáře ProgramData

        Try
            Call subConnectData()

            If CopyFromDiskG = True Then
                Call subLog("Data byla úspěšně načtena z úložiště Disk Google G.", "", "")
                Call subCopyToDiskGoogle()
                MsgBox("Data byla úspěšně načtena z úložiště Disk Google G.", 64, "Systémová zpráva")
            Else
                Call subLog("Data nebyla načtena z úložiště Disk Google G.", "", "")
                Call subCopyToDiskGoogle()
                MsgBox("Data nebyla načtena z úložiště Disk Google G.", 48, "Systémová zpráva")
            End If

        Catch ex As Exception
            MsgBox("Data nebyla načtena z úložiště Disk Google G." & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ButtonDoUloziste_Click(sender As Object, e As EventArgs) Handles ButtonDoUloziste.Click

        ' Zapsání  dat do úložiště Disk Google G z adresáře ProgramData

        Try
            Call subCopyToDiskGoogle()

            If CopyToDiskG = True Then
                Call subLog("Data byla úspěšně zapsána do úložiště Disk Google G.", "", "")
                Call subCopyToDiskGoogle()
                MsgBox("Data byla úspěšně zapsána do úložiště Disk Google G.", 64, "Systémová zpráva")
            Else
                Call subLog("Data nebyla zapsána do úložiště Disk Google G.", "", "")
                Call subCopyToDiskGoogle()
                MsgBox("Data nebyla zapsána do úložiště Disk Google G.", 48, "Systémová zpráva")
            End If

        Catch ex As Exception
            MsgBox("Data nebyla zapsána do úložiště Disk Google G." & vbCrLf & ex.Message, MsgBoxStyle.Critical, Me.Name & " - " & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try


    End Sub



End Class