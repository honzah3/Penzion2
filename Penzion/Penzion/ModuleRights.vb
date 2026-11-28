Module ModuleRights

    ' 1 - plný přístup
    ' 2 - jen pro čtení
    ' 3 - žádný přístup
    ' 4 - povoleno
    ' 5 - zakázáno




    ' Přístup do tabulky tblZakaznik a do volby Nová objednávka

    Sub ZakaznikRights()
        Select Case admZakaznik
            Case 1, 4
                My.Forms.Zakaznik.IDTextBox.ReadOnly = True
                My.Forms.Zakaznik.PrijmeniTextBox.ReadOnly = False
                My.Forms.Zakaznik.JmenoTextBox.ReadOnly = False
                My.Forms.Zakaznik.TitulTextBox.ReadOnly = False
                My.Forms.Zakaznik.Telefon1TextBox.ReadOnly = False
                My.Forms.Zakaznik.Telefon2TextBox.ReadOnly = False
                My.Forms.Zakaznik.PSC_MaskedTextBox.ReadOnly = False
                My.Forms.Zakaznik.DatumNarozeniTextBox.ReadOnly = False
                My.Forms.Zakaznik.E_mailTextBox.ReadOnly = False
                My.Forms.Zakaznik.CisloOPTextBox.ReadOnly = False
                My.Forms.Zakaznik.UliceTextBox.ReadOnly = False
                My.Forms.Zakaznik.MestoTextBox.ReadOnly = False
                My.Forms.Zakaznik.Zeme_ComboBox.Enabled = True
                My.Forms.Zakaznik.PoznamkaTextBox.ReadOnly = False
                My.Forms.Zakaznik.VarovaniCheckBox.Enabled = True

                If admObjednavka = 1 Then
                    My.Forms.Zakaznik.ButtonNovaObjednavka.Enabled = True
                Else
                    My.Forms.Zakaznik.ButtonNovaObjednavka.Enabled = False
                End If


                My.Forms.Zakaznik.BindingNavigatorAddNewItem.Visible = True
                My.Forms.Zakaznik.BindingNavigatorDeleteItem.Visible = False

            Case 2
                My.Forms.Zakaznik.IDTextBox.ReadOnly = True
                My.Forms.Zakaznik.PrijmeniTextBox.ReadOnly = True
                My.Forms.Zakaznik.JmenoTextBox.ReadOnly = True
                My.Forms.Zakaznik.TitulTextBox.ReadOnly = True
                My.Forms.Zakaznik.Telefon1TextBox.ReadOnly = True
                My.Forms.Zakaznik.Telefon2TextBox.ReadOnly = True
                My.Forms.Zakaznik.PSC_MaskedTextBox.ReadOnly = True
                My.Forms.Zakaznik.DatumNarozeniTextBox.ReadOnly = True
                My.Forms.Zakaznik.E_mailTextBox.ReadOnly = True
                My.Forms.Zakaznik.CisloOPTextBox.ReadOnly = True
                My.Forms.Zakaznik.UliceTextBox.ReadOnly = True
                My.Forms.Zakaznik.MestoTextBox.ReadOnly = True
                My.Forms.Zakaznik.Zeme_ComboBox.Enabled = False
                My.Forms.Zakaznik.PoznamkaTextBox.ReadOnly = True
                My.Forms.Zakaznik.ButtonNovaObjednavka.Enabled = False
                My.Forms.Zakaznik.VarovaniCheckBox.Enabled = False

                My.Forms.Zakaznik.BindingNavigatorAddNewItem.Visible = False
                My.Forms.Zakaznik.BindingNavigatorDeleteItem.Visible = False

                My.Forms.Zakaznik.Text = My.Forms.Zakaznik.Text & "  (jen pro čtení)"

            Case Else
                My.Forms.Zakaznik.Close()
                MsgBox("Přístup odepřen", MsgBoxStyle.Exclamation, "Systémová zpráva")

        End Select

    End Sub

    Sub PoznamkaRights()

        Select Case admObjednavka

            Case 1, 4
                My.Forms.Poznamka.PoznamkaTextBox.ReadOnly = False

            Case 2
                My.Forms.Poznamka.PoznamkaTextBox.ReadOnly = True
                My.Forms.Poznamka.Text = My.Forms.Poznamka.Text & "  (jen pro čtení)"

            Case Else
                'My.Forms.Poznamka.PoznamkaTextBox.ReadOnly = True
                My.Forms.Poznamka.Close()
                MsgBox("Přístup odepřen", MsgBoxStyle.Exclamation, "Systémová zpráva")

        End Select

    End Sub

    Sub ObjednavkaRights()

        Select Case admObjednavka
            Case 1, 4
                If strZaplaceno = True Then
                    'My.Forms.Objednavka.ButtonPrehledObjednavek.Enabled = True
                    'My.Forms.Objednavka.ButtonObsazeniPokoju.Enabled = True
                    My.Forms.Objednavka.ButtonZakaznik.Enabled = True

                    My.Forms.Objednavka.ButtonZruseniObjednavky.Visible = False
                    My.Forms.Objednavka.ButtonMail.Enabled = False

                    My.Forms.Objednavka.CheckBoxUbytovani.Enabled = False
                    My.Forms.Objednavka.TextBoxDospeli.Enabled = False
                    My.Forms.Objednavka.TextBoxDeti_0_2.Enabled = False
                    My.Forms.Objednavka.TextBoxDeti_2_6.Enabled = False
                    My.Forms.Objednavka.TextBoxDeti_6_15.Enabled = False
                    My.Forms.Objednavka.TextBoxPes.Enabled = False

                    My.Forms.Objednavka.CheckBoxStravovani.Enabled = False
                    My.Forms.Objednavka.TextBoxSnidanePocet.Enabled = False
                    My.Forms.Objednavka.TextBoxObedPocet.Enabled = False
                    My.Forms.Objednavka.TextBoxVecerePocet.Enabled = False
                    My.Forms.Objednavka.TextBoxPlnaPenzePocet.Enabled = False
                    My.Forms.Objednavka.TextBoxPolopenzePocet.Enabled = False

                    My.Forms.Objednavka.SnidaneCheckBox.Enabled = False
                    My.Forms.Objednavka.ObedCheckBox.Enabled = False
                    My.Forms.Objednavka.VecereCheckBox.Enabled = False
                    My.Forms.Objednavka.PolopenzeCheckBox.Enabled = False
                    My.Forms.Objednavka.PlnaPenzeCheckBox.Enabled = False

                    My.Forms.Objednavka.CheckBoxAkceRestaurace.Enabled = False
                    My.Forms.Objednavka.PocetOsobAkceTextBox.Enabled = False
                    My.Forms.Objednavka.CheckBoxSvatba.Enabled = False
                    My.Forms.Objednavka.CheckBoxSvatbaVMiste.Enabled = False
                    My.Forms.Objednavka.CheckBoxNajem.Enabled = False
                    My.Forms.Objednavka.CheckBoxOslava.Enabled = False

                    My.Forms.Objednavka.CheckBoxDetskaPostylka.Enabled = False
                    My.Forms.Objednavka.CheckBoxKola.Enabled = False
                    My.Forms.Objednavka.CheckBoxSal.Enabled = False
                    My.Forms.Objednavka.CheckBoxTubus.Enabled = False

                    My.Forms.Objednavka.TextBoxZalohaVyzadana.Enabled = False
                    My.Forms.Objednavka.TextBoxZalohaZaplacena.Enabled = False
                    My.Forms.Objednavka.ZalohaZaplacenaDneTextBox.Enabled = False
                    My.Forms.Objednavka.TextBoxZavazneDatum.Enabled = False
                    My.Forms.Objednavka.DatumLiborTextBox.Enabled = False
                    My.Forms.Objednavka.ZrusenoDneTextBox.Enabled = False
                    My.Forms.Objednavka.PoznamkaTextBox.Enabled = False
                    My.Forms.Objednavka.DatumDoDateTimePicker.Enabled = False
                    My.Forms.Objednavka.DatumOdDateTimePicker.Enabled = False
                    My.Forms.Objednavka.OdpovedOdeslanaDatumTextBox.Enabled = False
                    My.Forms.Objednavka.ObjPrijataTextBox.Enabled = False

                    My.Forms.Objednavka.ComboBoxObjednavkaForma.Enabled = False
                    My.Forms.Objednavka.ComboBoxOdpovedOdeslanaForma.Enabled = False
                    My.Forms.Objednavka.ComboBoxZavazneForma.Enabled = False
                    My.Forms.Objednavka.ZavaznePozadavekCheckBox.Enabled = False
                    My.Forms.Objednavka.ZavaznePozadavekDatumTextBox.Enabled = False

                Else
                    'My.Forms.Objednavka.ButtonPrehledObjednavek.Enabled = True
                    'My.Forms.Objednavka.ButtonObsazeniPokoju.Enabled = True
                    My.Forms.Objednavka.ButtonZakaznik.Enabled = True

                    My.Forms.Objednavka.ButtonZruseniObjednavky.Visible = True
                    My.Forms.Objednavka.ButtonMail.Enabled = True

                    My.Forms.Objednavka.CheckBoxUbytovani.Enabled = True
                    My.Forms.Objednavka.CheckBoxStravovani.Enabled = True
                    My.Forms.Objednavka.CheckBoxAkceRestaurace.Enabled = True

                    ' Přístup k jednotlivým položkám
                    Call SubObjednavkaPristup()

                    My.Forms.Objednavka.CheckBoxDetskaPostylka.Enabled = True
                    My.Forms.Objednavka.CheckBoxKola.Enabled = True
                    My.Forms.Objednavka.CheckBoxSal.Enabled = True
                    My.Forms.Objednavka.CheckBoxTubus.Enabled = True

                    My.Forms.Objednavka.TextBoxZalohaVyzadana.Enabled = True
                    My.Forms.Objednavka.TextBoxZalohaZaplacena.Enabled = True
                    My.Forms.Objednavka.ZalohaZaplacenaDneTextBox.Enabled = True
                    My.Forms.Objednavka.TextBoxZavazneDatum.Enabled = True
                    My.Forms.Objednavka.DatumLiborTextBox.Enabled = True
                    My.Forms.Objednavka.ZrusenoDneTextBox.Enabled = True
                    My.Forms.Objednavka.PoznamkaTextBox.Enabled = True
                    My.Forms.Objednavka.DatumDoDateTimePicker.Enabled = True
                    My.Forms.Objednavka.DatumOdDateTimePicker.Enabled = True
                    My.Forms.Objednavka.ObjPrijataTextBox.Enabled = True
                    My.Forms.Objednavka.OdpovedOdeslanaDatumTextBox.Enabled = True

                    My.Forms.Objednavka.ComboBoxObjednavkaForma.Enabled = True
                    My.Forms.Objednavka.ComboBoxOdpovedOdeslanaForma.Enabled = True
                    My.Forms.Objednavka.ComboBoxZavazneForma.Enabled = True
                    My.Forms.Objednavka.ZavaznePozadavekCheckBox.Enabled = True
                    My.Forms.Objednavka.ZavaznePozadavekDatumTextBox.Enabled = True
                End If

            Case 2
                My.Forms.Objednavka.ButtonKonec.Enabled = True

                If My.Forms.Objednavka.CheckBoxUbytovani.Checked = True Then
                    My.Forms.Objednavka.ButtonObsazeniPokoju.Enabled = True
                Else
                    My.Forms.Objednavka.ButtonObsazeniPokoju.Enabled = False
                End If

                My.Forms.Objednavka.ButtonZakaznik.Enabled = True

                My.Forms.Objednavka.ButtonZruseniObjednavky.Visible = False
                My.Forms.Objednavka.ButtonMail.Enabled = False

                My.Forms.Objednavka.CheckBoxUbytovani.Enabled = False
                My.Forms.Objednavka.TextBoxDospeli.Enabled = False
                My.Forms.Objednavka.TextBoxDeti_0_2.Enabled = False
                My.Forms.Objednavka.TextBoxDeti_2_6.Enabled = False
                My.Forms.Objednavka.TextBoxDeti_6_15.Enabled = False
                My.Forms.Objednavka.TextBoxPes.Enabled = False

                My.Forms.Objednavka.CheckBoxStravovani.Enabled = False
                My.Forms.Objednavka.TextBoxObedPocet.Enabled = False
                My.Forms.Objednavka.TextBoxPlnaPenzePocet.Enabled = False
                My.Forms.Objednavka.TextBoxPolopenzePocet.Enabled = False
                My.Forms.Objednavka.TextBoxSnidanePocet.Enabled = False
                My.Forms.Objednavka.TextBoxVecerePocet.Enabled = False

                My.Forms.Objednavka.SnidaneCheckBox.Enabled = False
                My.Forms.Objednavka.ObedCheckBox.Enabled = False
                My.Forms.Objednavka.VecereCheckBox.Enabled = False
                My.Forms.Objednavka.PolopenzeCheckBox.Enabled = False
                My.Forms.Objednavka.PlnaPenzeCheckBox.Enabled = False

                My.Forms.Objednavka.CheckBoxAkceRestaurace.Enabled = False
                My.Forms.Objednavka.PocetOsobAkceTextBox.Enabled = False
                My.Forms.Objednavka.CheckBoxSvatba.Enabled = False
                My.Forms.Objednavka.CheckBoxSvatbaVMiste.Enabled = False
                My.Forms.Objednavka.CheckBoxNajem.Enabled = False
                My.Forms.Objednavka.CheckBoxOslava.Enabled = False

                My.Forms.Objednavka.CheckBoxDetskaPostylka.Enabled = False
                My.Forms.Objednavka.CheckBoxKola.Enabled = False
                My.Forms.Objednavka.CheckBoxSal.Enabled = False
                My.Forms.Objednavka.CheckBoxTubus.Enabled = False

                My.Forms.Objednavka.TextBoxZalohaVyzadana.Enabled = False
                My.Forms.Objednavka.TextBoxZalohaZaplacena.Enabled = False
                My.Forms.Objednavka.ZalohaZaplacenaDneTextBox.Enabled = False
                My.Forms.Objednavka.TextBoxZavazneDatum.Enabled = False
                My.Forms.Objednavka.DatumLiborTextBox.Enabled = False
                My.Forms.Objednavka.ZrusenoDneTextBox.Enabled = False
                My.Forms.Objednavka.PoznamkaTextBox.Enabled = False
                My.Forms.Objednavka.DatumDoDateTimePicker.Enabled = False
                My.Forms.Objednavka.DatumOdDateTimePicker.Enabled = False
                My.Forms.Objednavka.ObjPrijataTextBox.Enabled = False
                My.Forms.Objednavka.OdpovedOdeslanaDatumTextBox.Enabled = False

                My.Forms.Objednavka.ComboBoxObjednavkaForma.Enabled = False
                My.Forms.Objednavka.ComboBoxOdpovedOdeslanaForma.Enabled = False
                My.Forms.Objednavka.ComboBoxZavazneForma.Enabled = False
                My.Forms.Objednavka.ZavaznePozadavekCheckBox.Enabled = False
                My.Forms.Objednavka.ZavaznePozadavekDatumTextBox.Enabled = False

                My.Forms.Objednavka.Text = My.Forms.Objednavka.Text & "  (jen pro čtení)"

            Case Else
                My.Forms.Objednavka.Close()
                MsgBox("Přístup odepřen", MsgBoxStyle.Exclamation, "Systémová zpráva")

        End Select

    End Sub

    Sub PlatbyRights()

        Select Case admObjednavka
            Case 1, 4


            Case 2
                My.Forms.Platby.Platba_CelkemTextBox.ReadOnly = True
                My.Forms.Platby.Platba_CelkemTextBox.Enabled = False
                My.Forms.Platby.SlevaKčTextBox.ReadOnly = True
                My.Forms.Platby.SlevaKčTextBox.Enabled = False
                My.Forms.Platby.Sleva_TextBox.ReadOnly = True
                My.Forms.Platby.Sleva_TextBox.Enabled = False

                My.Forms.Platby.ID_ZpusobUhradyComboBox.Enabled = False
                My.Forms.Platby.CisloFakturyTextBox.ReadOnly = True
                My.Forms.Platby.CisloFakturyTextBox.Enabled = False
                My.Forms.Platby.DatumSplatnostiTextBox.ReadOnly = True
                My.Forms.Platby.DatumSplatnostiTextBox.Enabled = False
                My.Forms.Platby.DatumVystaveniTextBox.ReadOnly = True
                My.Forms.Platby.DatumVystaveniTextBox.Enabled = False
                My.Forms.Platby.DatumZaplaceniTextBox.ReadOnly = True
                My.Forms.Platby.DatumZaplaceniTextBox.Enabled = False

                My.Forms.Platby.ID_PlacenoKomuComboBox.Enabled = False

                My.Forms.Platby.ButtonCenaDleCeniku.Enabled = False
                My.Forms.Platby.ButtonCenaZaDum.Enabled = False
                My.Forms.Platby.ButtonJednotnaCena.Enabled = False

                My.Forms.Platby.ButtonZaplaceno.Enabled = False

                My.Forms.Platby.IDComboBoxBudova.Enabled = False

                My.Forms.Platby.Text = My.Forms.Platby.Text & "  (jen pro čtení)"

            Case Else
                My.Forms.Platby.Close()
                MsgBox("Přístup odepřen", MsgBoxStyle.Exclamation, "Systémová zpráva")

        End Select

    End Sub

    Sub JednotnaCenaRights()

        Select Case admObjednavka

            Case 1, 4
                ' Uzamčení záznamu když ZAPLACENO
                If strZaplaceno Then
                    My.Forms.JednotnaCenaUbytovani.Dospeli_bezK_sDPHTextBox.ReadOnly = True
                    My.Forms.JednotnaCenaUbytovani.Dite_6_15_bezKTextBox.ReadOnly = True
                    My.Forms.JednotnaCenaUbytovani.Dite_2_6_bezKTextBox.ReadOnly = True
                    My.Forms.JednotnaCenaUbytovani.Dite_0_2_bezKTextBox.ReadOnly = True
                    My.Forms.JednotnaCenaUbytovani.Dospeli_sK_sDPHTextBox.ReadOnly = True
                    My.Forms.JednotnaCenaUbytovani.Dite_6_15_sKTextBox.ReadOnly = True
                    My.Forms.JednotnaCenaUbytovani.Dite_2_6_sKTextBox.ReadOnly = True
                    My.Forms.JednotnaCenaUbytovani.Dite_0_2_sKTextBox.ReadOnly = True
                    My.Forms.JednotnaCenaUbytovani.PesTextBox.ReadOnly = True
                    My.Forms.JednotnaCenaUbytovani.PristylkaTextBox.ReadOnly = True
                    My.Forms.JednotnaCenaUbytovani.ButtonVymazat.Visible = True
                    My.Forms.JednotnaCenaUbytovani.ButtonVymazat.Enabled = False
                Else
                    My.Forms.JednotnaCenaUbytovani.Dospeli_bezK_sDPHTextBox.ReadOnly = False
                    My.Forms.JednotnaCenaUbytovani.Dite_6_15_bezKTextBox.ReadOnly = False
                    My.Forms.JednotnaCenaUbytovani.Dite_2_6_bezKTextBox.ReadOnly = False
                    My.Forms.JednotnaCenaUbytovani.Dite_0_2_bezKTextBox.ReadOnly = False
                    My.Forms.JednotnaCenaUbytovani.Dospeli_sK_sDPHTextBox.ReadOnly = False
                    My.Forms.JednotnaCenaUbytovani.Dite_6_15_sKTextBox.ReadOnly = False
                    My.Forms.JednotnaCenaUbytovani.Dite_2_6_sKTextBox.ReadOnly = False
                    My.Forms.JednotnaCenaUbytovani.Dite_0_2_sKTextBox.ReadOnly = False
                    My.Forms.JednotnaCenaUbytovani.PesTextBox.ReadOnly = False
                    My.Forms.JednotnaCenaUbytovani.PristylkaTextBox.ReadOnly = False
                    My.Forms.JednotnaCenaUbytovani.ButtonVymazat.Visible = True
                    My.Forms.JednotnaCenaUbytovani.ButtonVymazat.Enabled = True
                End If

            Case 2
                My.Forms.JednotnaCenaUbytovani.Dospeli_bezK_sDPHTextBox.ReadOnly = True
                My.Forms.JednotnaCenaUbytovani.Dite_6_15_bezKTextBox.ReadOnly = True
                My.Forms.JednotnaCenaUbytovani.Dite_2_6_bezKTextBox.ReadOnly = True
                My.Forms.JednotnaCenaUbytovani.Dite_0_2_bezKTextBox.ReadOnly = True
                My.Forms.JednotnaCenaUbytovani.Dospeli_sK_sDPHTextBox.ReadOnly = True
                My.Forms.JednotnaCenaUbytovani.Dite_6_15_sKTextBox.ReadOnly = True
                My.Forms.JednotnaCenaUbytovani.Dite_2_6_sKTextBox.ReadOnly = True
                My.Forms.JednotnaCenaUbytovani.Dite_0_2_sKTextBox.ReadOnly = True
                My.Forms.JednotnaCenaUbytovani.PesTextBox.ReadOnly = True
                My.Forms.JednotnaCenaUbytovani.PristylkaTextBox.ReadOnly = True
                My.Forms.JednotnaCenaUbytovani.ButtonVymazat.Visible = False
                My.Forms.JednotnaCenaUbytovani.Text = My.Forms.JednotnaCenaUbytovani.Text & "  (jen pro čtení)"

            Case Else
                My.Forms.JednotnaCenaUbytovani.Close()
                MsgBox("Přístup odepřen", MsgBoxStyle.Exclamation, "Systémová zpráva")

        End Select

    End Sub

    Sub ObsazenostRights()

        Select Case admObjednavka

            Case 1, 4
                If strZaplaceno = True Then
                    My.Forms.Obsazenost.TblObsazenostDataGridView.Enabled = False
                Else
                    My.Forms.Obsazenost.TblObsazenostDataGridView.Enabled = True
                End If

                ' Úprava nadpisu okna podle položky ZAPLACENO 
                If strZaplaceno = True Then
                    My.Forms.Obsazenost.Text = My.Forms.Obsazenost.Text & "  (záznam uzamčen)"
                End If

            Case 2
                My.Forms.Obsazenost.TblObsazenostDataGridView.Enabled = False
                My.Forms.Obsazenost.ButtonBudova1.Enabled = False
                My.Forms.Obsazenost.ButtonBudova2.Enabled = False
                My.Forms.Obsazenost.ButtonBudova3.Enabled = False
                My.Forms.Obsazenost.ButtonVymazatVse.Enabled = False


                ' Úprava nadpisu okna podle položky ZAPLACENO 
                If strZaplaceno = True Then
                    My.Forms.Obsazenost.Text = My.Forms.Obsazenost.Text & "  (záznam uzamčen - jen pro čtení)"
                Else
                    My.Forms.Obsazenost.Text = My.Forms.Obsazenost.Text & "  (jen pro čtení)"
                End If

            Case Else
                My.Forms.Obsazenost.Close()
                MsgBox("Přístup odepřen", MsgBoxStyle.Exclamation, "Systémová zpráva")

        End Select

    End Sub

    Sub ZalohovaniRights()

        ' Velikost okna
        My.Forms.FormExit.Size = New Size(450, 220)

        ' Nastavení umístění tlačítek
        Select Case admZalohovani

            Case 1, 4
                My.Forms.FormExit.ButtonZaloha.Visible = True

                'My.Forms.FormExit.ButtonAno.Location = New Point(25, 74)
                'My.Forms.FormExit.ButtonNe.Location = New Point(160, 74)
                'My.Forms.FormExit.ButtonZaloha.Location = New Point(295, 74)

            Case Else
                My.Forms.FormExit.ButtonZaloha.Visible = False

                'My.Forms.FormExit.ButtonAno.Location = New Point(80, 74)
                'My.Forms.FormExit.ButtonNe.Location = New Point(245, 74)

        End Select

    End Sub

    Sub CenikyRights()

        Select Case admCeniky

            Case 1, 4

                If strOtevreniCeniku = "Vse" Then

                    If strCenySDPH = True Then

                        My.Forms.CenikyUbytovani.RegCenikyUbytovaniDataGridView.Enabled = True
                        My.Forms.CenikyUbytovani.RegCenikyUbytovaniBindingNavigator.Visible = True

                        My.Forms.CenikCelaBudova.RegCenikUbytovaniCelaBudovaDataGridView.Enabled = True
                        My.Forms.CenikCelaBudova.RegCenikUbytovaniCelaBudovaBindingNavigator.Visible = True

                        My.Forms.CenikStravovani.RegCenikStravovaniDataGridView.Enabled = True
                        My.Forms.CenikStravovani.RegCenikStravovaniBindingNavigator.Visible = True

                        My.Forms.CenikSluzeb.RegCenikSluzbyDataGridView.Enabled = True
                        My.Forms.CenikSluzeb.RegCenikSluzbyBindingNavigator.Visible = True

                        My.Forms.CenikStravovani.Text = "Ceník stravování včetně DPH"
                        My.Forms.CenikyUbytovani.Text = "Ceník ubytování včetně DPH"
                        My.Forms.CenikCelaBudova.Text = "Ceník za pronájem celé budovy včetně DPH"
                        My.Forms.CenikSluzeb.Text = "Ceník služeb včetně DPH"

                    Else
                        My.Forms.CenikyUbytovani.RegCenikyUbytovaniDataGridView.Enabled = False
                        My.Forms.CenikyUbytovani.RegCenikyUbytovaniBindingNavigator.Visible = False

                        My.Forms.CenikCelaBudova.RegCenikUbytovaniCelaBudovaDataGridView.Enabled = False
                        My.Forms.CenikCelaBudova.RegCenikUbytovaniCelaBudovaBindingNavigator.Visible = False

                        My.Forms.CenikStravovani.RegCenikStravovaniDataGridView.Enabled = False
                        My.Forms.CenikStravovani.RegCenikStravovaniBindingNavigator.Visible = False

                        My.Forms.CenikSluzeb.RegCenikSluzbyDataGridView.Enabled = False
                        My.Forms.CenikSluzeb.RegCenikSluzbyBindingNavigator.Visible = False

                        My.Forms.CenikStravovani.Text = "Ceník stravování bez DPH"
                        My.Forms.CenikyUbytovani.Text = "Ceník ubytování bez DPH"
                        My.Forms.CenikCelaBudova.Text = "Ceník za pronájem celé budovy bez DPH"
                        My.Forms.CenikSluzeb.Text = "Ceník služeb bez DPH"

                        My.Forms.CenikStravovani.ButtonKonec.Focus()
                        My.Forms.CenikyUbytovani.ButtonKonec.Focus()
                        My.Forms.CenikCelaBudova.ButtonKonec.Focus()
                        My.Forms.CenikSluzeb.ButtonKonec.Focus()

                    End If

                Else
                    My.Forms.CenikyUbytovani.RegCenikyUbytovaniDataGridView.Enabled = False
                    My.Forms.CenikyUbytovani.RegCenikyUbytovaniBindingNavigator.Visible = False

                    My.Forms.CenikCelaBudova.RegCenikUbytovaniCelaBudovaDataGridView.Enabled = False
                    My.Forms.CenikCelaBudova.RegCenikUbytovaniCelaBudovaBindingNavigator.Visible = False
                    My.Forms.CenikCelaBudova.ButtonPoradi.Visible = False

                    My.Forms.CenikStravovani.RegCenikStravovaniDataGridView.Enabled = False
                    My.Forms.CenikStravovani.RegCenikStravovaniBindingNavigator.Visible = False

                    My.Forms.CenikSluzeb.RegCenikSluzbyDataGridView.Enabled = False
                    My.Forms.CenikSluzeb.RegCenikSluzbyBindingNavigator.Visible = False

                    If strCenySDPH = True Then

                        My.Forms.CenikStravovani.Text = "Ceník stravování včetně DPH" & "  (jen pro čtení)"
                        My.Forms.CenikyUbytovani.Text = "Ceník ubytování včetně DPH" & "  (jen pro čtení)"
                        My.Forms.CenikCelaBudova.Text = "Ceník za pronájem celé budovy včetně DPH" & "  (jen pro čtení)"
                        My.Forms.CenikSluzeb.Text = "Ceník služeb včetně DPH" & "  (jen pro čtení)"

                        My.Forms.CenikStravovani.ButtonKonec.Focus()
                        My.Forms.CenikyUbytovani.ButtonKonec.Focus()
                        My.Forms.CenikCelaBudova.ButtonKonec.Focus()
                        My.Forms.CenikSluzeb.ButtonKonec.Focus()

                    Else
                        My.Forms.CenikStravovani.Text = "Ceník stravování bez DPH" & "  (jen pro čtení)"
                        My.Forms.CenikyUbytovani.Text = "Ceník ubytování bez DPH" & "  (jen pro čtení)"
                        My.Forms.CenikCelaBudova.Text = "Ceník za pronájem celé budovy bez DPH" & "  (jen pro čtení)"
                        My.Forms.CenikSluzeb.Text = "Ceník služeb bez DPH" & "  (jen pro čtení)"

                        My.Forms.CenikStravovani.ButtonKonec.Focus()
                        My.Forms.CenikyUbytovani.ButtonKonec.Focus()
                        My.Forms.CenikCelaBudova.ButtonKonec.Focus()
                        My.Forms.CenikSluzeb.ButtonKonec.Focus()

                    End If
                End If

            Case 2

                My.Forms.CenikyUbytovani.RegCenikyUbytovaniDataGridView.Enabled = False
                My.Forms.CenikyUbytovani.RegCenikyUbytovaniDataGridView.ClearSelection()
                My.Forms.CenikyUbytovani.RegCenikyUbytovaniBindingNavigator.Visible = False

                My.Forms.CenikCelaBudova.RegCenikUbytovaniCelaBudovaDataGridView.Enabled = False
                My.Forms.CenikCelaBudova.RegCenikUbytovaniCelaBudovaDataGridView.ClearSelection()
                My.Forms.CenikCelaBudova.RegCenikUbytovaniCelaBudovaBindingNavigator.Visible = False

                My.Forms.CenikStravovani.RegCenikStravovaniDataGridView.Enabled = False
                My.Forms.CenikStravovani.RegCenikStravovaniDataGridView.ClearSelection()
                My.Forms.CenikStravovani.RegCenikStravovaniBindingNavigator.Visible = False

                My.Forms.CenikSluzeb.RegCenikSluzbyDataGridView.Enabled = False
                My.Forms.CenikSluzeb.RegCenikSluzbyDataGridView.ClearSelection()
                My.Forms.CenikSluzeb.RegCenikSluzbyBindingNavigator.Visible = False

                My.Forms.CenikStravovani.ButtonKonec.Focus()
                My.Forms.CenikyUbytovani.ButtonKonec.Focus()
                My.Forms.CenikCelaBudova.ButtonKonec.Focus()
                My.Forms.CenikSluzeb.ButtonKonec.Focus()

                If strCenySDPH = True Then

                    My.Forms.CenikStravovani.Text = "Ceník stravování včetně DPH" & "  (jen pro čtení)"
                    My.Forms.CenikyUbytovani.Text = "Ceník ubytování včetně DPH" & "  (jen pro čtení)"
                    My.Forms.CenikCelaBudova.Text = "Ceník za pronájem celé budovy včetně DPH" & "  (jen pro čtení)"
                    My.Forms.CenikSluzeb.Text = "Ceník služeb včetně DPH" & "  (jen pro čtení)"

                Else

                    My.Forms.CenikStravovani.Text = "Ceník stravování bez DPH" & "  (jen pro čtení)"
                    My.Forms.CenikyUbytovani.Text = "Ceník ubytování bez DPH" & "  (jen pro čtení)"
                    My.Forms.CenikCelaBudova.Text = "Ceník za pronájem celé budovy bez DPH" & "  (jen pro čtení)"
                    My.Forms.CenikSluzeb.Text = "Ceník služeb bez DPH" & "  (jen pro čtení)"

                End If

            Case Else

                My.Forms.CenikStravovani.Close()
                My.Forms.CenikyUbytovani.Close()
                My.Forms.CenikCelaBudova.Close()
                My.Forms.CenikSluzeb.Close()
                MsgBox("Přístup odepřen", MsgBoxStyle.Exclamation, "Systémová zpráva")

        End Select

    End Sub

    Sub IdentifikaceRights()

        Select Case admIdentifikace
            Case 1, 4
                My.Forms.KontaktniUdaje.CisloUctu1TextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.CisloUctu2TextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.CisloUctu3TextBox.ReadOnly = False

                My.Forms.KontaktniUdaje.ICO1TextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.ICO2TextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.ICO3TextBox.ReadOnly = False

                My.Forms.KontaktniUdaje.NazevTextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.Nazev2TextBox.ReadOnly = False

                My.Forms.KontaktniUdaje.PAGINA1TextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.PAGINA2TextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.PAGINA3TextBox.ReadOnly = False

                My.Forms.KontaktniUdaje.MaskedTextBoxPSC.ReadOnly = False

                My.Forms.KontaktniUdaje.Telefon1TextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.Telefon2TextBox.ReadOnly = False

                My.Forms.KontaktniUdaje.UliceTextBox.ReadOnly = False

                My.Forms.KontaktniUdaje.Majitel1TextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.Majitel2TextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.Majitel3TextBox.ReadOnly = False

                My.Forms.KontaktniUdaje.WWWTextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.OdpovednyPracovnikTextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.MestoTextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.EmailTextBox.ReadOnly = False

                My.Forms.KontaktniUdaje.DIČ1TextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.DIČ2TextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.DIČ3TextBox.ReadOnly = False

                My.Forms.KontaktniUdaje.Ulice1TextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.Ulice2TextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.Ulice3TextBox.ReadOnly = False

                My.Forms.KontaktniUdaje.MaskedTextBoxPSC1.ReadOnly = False
                My.Forms.KontaktniUdaje.MaskedTextBoxPSC2.ReadOnly = False
                My.Forms.KontaktniUdaje.MaskedTextBoxPSC3.ReadOnly = False

                My.Forms.KontaktniUdaje.Mesto1TextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.Mesto2TextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.Mesto3TextBox.ReadOnly = False

                My.Forms.KontaktniUdaje.DatovaSchranka1TextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.DatovaSchranka2TextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.DatovaSchranka3TextBox.ReadOnly = False

                My.Forms.KontaktniUdaje.Obec_AdresaTextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.Obec_DatovaSchrankaTextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.Obec_IČOTextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.Obec_MailTextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.Obec_NazevTextBox.ReadOnly = False

                My.Forms.KontaktniUdaje.FinancniUrad1TextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.FinancniUrad1_AdresaTextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.FinancniUrad1_DatovaSchrankaTextBox.ReadOnly = False

                My.Forms.KontaktniUdaje.FinancniUrad2TextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.FinancniUrad2_AdresaTextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.FinancniUrad2_DatovaSchrankaTextBox.ReadOnly = False

                My.Forms.KontaktniUdaje.FinancniUrad3TextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.FinancniUrad3_AdresaTextBox.ReadOnly = False
                My.Forms.KontaktniUdaje.FinancniUrad3_DatovaSchrankaTextBox.ReadOnly = False

            Case 2
                My.Forms.KontaktniUdaje.CisloUctu1TextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.CisloUctu2TextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.CisloUctu3TextBox.ReadOnly = True

                My.Forms.KontaktniUdaje.ICO1TextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.ICO2TextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.ICO3TextBox.ReadOnly = True

                My.Forms.KontaktniUdaje.NazevTextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.Nazev2TextBox.ReadOnly = True

                My.Forms.KontaktniUdaje.PAGINA1TextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.PAGINA2TextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.PAGINA3TextBox.ReadOnly = True

                My.Forms.KontaktniUdaje.MaskedTextBoxPSC.ReadOnly = True

                My.Forms.KontaktniUdaje.Telefon1TextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.Telefon2TextBox.ReadOnly = True

                My.Forms.KontaktniUdaje.UliceTextBox.ReadOnly = True

                My.Forms.KontaktniUdaje.Majitel1TextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.Majitel2TextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.Majitel3TextBox.ReadOnly = True

                My.Forms.KontaktniUdaje.WWWTextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.OdpovednyPracovnikTextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.MestoTextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.EmailTextBox.ReadOnly = True

                My.Forms.KontaktniUdaje.DIČ1TextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.DIČ2TextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.DIČ3TextBox.ReadOnly = True

                My.Forms.KontaktniUdaje.Ulice1TextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.Ulice2TextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.Ulice3TextBox.ReadOnly = True

                My.Forms.KontaktniUdaje.MaskedTextBoxPSC1.ReadOnly = True
                My.Forms.KontaktniUdaje.MaskedTextBoxPSC2.ReadOnly = True
                My.Forms.KontaktniUdaje.MaskedTextBoxPSC3.ReadOnly = True

                My.Forms.KontaktniUdaje.Mesto1TextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.Mesto2TextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.Mesto3TextBox.ReadOnly = True

                My.Forms.KontaktniUdaje.DatovaSchranka1TextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.DatovaSchranka2TextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.DatovaSchranka3TextBox.ReadOnly = True

                My.Forms.KontaktniUdaje.Obec_AdresaTextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.Obec_DatovaSchrankaTextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.Obec_IČOTextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.Obec_MailTextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.Obec_NazevTextBox.ReadOnly = True

                My.Forms.KontaktniUdaje.FinancniUrad1TextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.FinancniUrad1_AdresaTextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.FinancniUrad1_DatovaSchrankaTextBox.ReadOnly = True

                My.Forms.KontaktniUdaje.FinancniUrad2TextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.FinancniUrad2_AdresaTextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.FinancniUrad2_DatovaSchrankaTextBox.ReadOnly = True

                My.Forms.KontaktniUdaje.FinancniUrad3TextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.FinancniUrad3_AdresaTextBox.ReadOnly = True
                My.Forms.KontaktniUdaje.FinancniUrad3_DatovaSchrankaTextBox.ReadOnly = True

                My.Forms.KontaktniUdaje.Text = My.Forms.KontaktniUdaje.Text & "  (jen pro čtení)"

            Case Else
                My.Forms.KontaktniUdaje.Close()
                MsgBox("Přístup odepřen", MsgBoxStyle.Exclamation, "Systémová zpráva")

        End Select

    End Sub

    Sub SluzbyRights()

        Select Case admSluzby
            Case 1, 4
                My.Forms.Sluzby.ButtonLog.Enabled = True
                My.Forms.Sluzby.ButtonStatistika.Enabled = True
                My.Forms.Sluzby.ButtonTrzby.Enabled = True
                My.Forms.Sluzby.ButtonUbytovaciKniha.Enabled = True
                My.Forms.Sluzby.ButtonKontrolniSestavy.Enabled = True
            Case 2
                My.Forms.Sluzby.ButtonLog.Enabled = True
                My.Forms.Sluzby.ButtonStatistika.Enabled = False
                My.Forms.Sluzby.ButtonTrzby.Enabled = True
                My.Forms.Sluzby.ButtonUbytovaciKniha.Enabled = True
                My.Forms.Sluzby.ButtonKontrolniSestavy.Enabled = False
            Case Else
                My.Forms.Sluzby.ButtonLog.Enabled = False
                My.Forms.Sluzby.ButtonStatistika.Enabled = False
                My.Forms.Sluzby.ButtonTrzby.Enabled = False
                My.Forms.Sluzby.ButtonUbytovaciKniha.Enabled = False
                My.Forms.Sluzby.ButtonKontrolniSestavy.Enabled = False
        End Select

        Select Case admObjednavka
            Case 1, 4
                My.Forms.Sluzby.ButtonKontrola.Enabled = True
            Case Else
                My.Forms.Sluzby.ButtonKontrola.Enabled = False
        End Select

        Select Case admIdentifikace
            Case 1, 2, 4
                My.Forms.Sluzby.ButtonIdentifikace.Enabled = True
            Case Else
                My.Forms.Sluzby.ButtonIdentifikace.Enabled = False
        End Select

        Select Case admCeniky
            Case 1, 2, 4
                My.Forms.Sluzby.ButtonCenikUbytovani.Enabled = True
                My.Forms.Sluzby.ButtonCenikStravovani.Enabled = True
            Case Else
                My.Forms.Sluzby.ButtonCenikUbytovani.Enabled = False
                My.Forms.Sluzby.ButtonCenikStravovani.Enabled = False
        End Select

        Select Case admCiselniky
            Case 1, 2, 4
                My.Forms.Sluzby.ButtonCiselniky.Enabled = True
                My.Forms.Sluzby.ButtonPrepinace.Enabled = True
            Case Else
                My.Forms.Sluzby.ButtonCiselniky.Enabled = False
                My.Forms.Sluzby.ButtonPrepinace.Enabled = False
        End Select

        If admAdministrace = True Then
            My.Forms.Sluzby.ButtonAdministrace.Enabled = True
            My.Forms.Sluzby.ButtonServis.Visible = True
        Else
            My.Forms.Sluzby.ButtonAdministrace.Enabled = False
            My.Forms.Sluzby.ButtonServis.Visible = False
        End If

        Select Case admZalohovani
            Case 1, 4
                My.Forms.Sluzby.ButtonZaloha.Enabled = True
            Case Else
                My.Forms.Sluzby.ButtonZaloha.Enabled = False
        End Select

    End Sub

    Public Sub CiselnikyRights()

        Select Case admCiselniky

            Case 1, 4
                My.Forms.Prepinace.CalendarAutoCheckBox.Enabled = True
                My.Forms.Prepinace.AkceRestauraceCheckBox.Enabled = True
                My.Forms.Prepinace.CalendarSouhrnnyCheckBox.Enabled = True
                My.Forms.Prepinace.LogZaznamTextBox.ReadOnly = False
                My.Forms.Prepinace.PocetMistStanyKaravanyTextBox.ReadOnly = False
                My.Forms.Prepinace.PocetPokojuProInvalidy1TextBox.ReadOnly = False
                My.Forms.Prepinace.PocetPokojuProInvalidy2TextBox.ReadOnly = False
                My.Forms.Prepinace.PocetPokojuProInvalidy3TextBox.ReadOnly = False
                My.Forms.Prepinace.MessageObsazeniPokojuCheckBox.Enabled = True
                My.Forms.Prepinace.CheckBoxNavratovyKod.Enabled = True
                My.Forms.Prepinace.CheckBoxProjednanoSLiborem.Enabled = True
                'My.Forms.Prepinace.UKprepinacAltF12CheckBox.Enabled = True
                'My.Forms.Prepinace.RokHistorieTextBox.ReadOnly = False
            Case 2
                My.Forms.Prepinace.CalendarAutoCheckBox.Enabled = False
                My.Forms.Prepinace.AkceRestauraceCheckBox.Enabled = False
                My.Forms.Prepinace.CalendarSouhrnnyCheckBox.Enabled = False
                My.Forms.Prepinace.LogZaznamTextBox.ReadOnly = True
                My.Forms.Prepinace.PocetMistStanyKaravanyTextBox.ReadOnly = True
                My.Forms.Prepinace.PocetPokojuProInvalidy1TextBox.ReadOnly = True
                My.Forms.Prepinace.PocetPokojuProInvalidy2TextBox.ReadOnly = True
                My.Forms.Prepinace.PocetPokojuProInvalidy3TextBox.ReadOnly = True
                My.Forms.Prepinace.MessageObsazeniPokojuCheckBox.Enabled = False
                My.Forms.Prepinace.CheckBoxNavratovyKod.Enabled = False
                My.Forms.Prepinace.CheckBoxProjednanoSLiborem.Enabled = False
                'My.Forms.Prepinace.UKprepinacAltF12CheckBox.Enabled = False
                'My.Forms.Prepinace.RokHistorieTextBox.ReadOnly = True
                My.Forms.Prepinace.Text = My.Forms.Prepinace.Text & "  (jen pro čtení)"

            Case Else
                My.Forms.Prepinace.Close()
                MsgBox("Přístup odepřen", MsgBoxStyle.Exclamation, "Systémová zpráva")

        End Select

    End Sub

    Public Sub BudovyRights()

        Select Case admCiselniky

            Case 1, 4
                My.Forms.Budovy.RegBudovyDataGridView.ReadOnly = False

            Case 2
                My.Forms.Budovy.RegBudovyDataGridView.ReadOnly = True
                My.Forms.Budovy.RegBudovyBindingNavigator.Visible = False
                My.Forms.Budovy.Text = My.Forms.Budovy.Text & "  (jen pro čtení)"

            Case Else
                MsgBox("Přístup odepřen", MsgBoxStyle.Information, "Systémová zpráva")
                My.Forms.Budovy.Close()

        End Select

    End Sub

    Public Sub PokojeRights()

        Select Case admCiselniky

            Case 1, 4
                My.Forms.Pokoje.RegPokojeDataGridView.ReadOnly = False
                My.Forms.Pokoje.RegPokojeBindingNavigator.Visible = True

            Case 2
                My.Forms.Pokoje.RegPokojeDataGridView.ReadOnly = True
                My.Forms.Pokoje.RegPokojeBindingNavigator.Visible = False
                My.Forms.Pokoje.Text = My.Forms.Pokoje.Text & "  (jen pro čtení)"

            Case Else
                MsgBox("Přístup odepřen", MsgBoxStyle.Exclamation, "Systémová zpráva")
                My.Forms.Pokoje.Close()

        End Select

    End Sub

    Public Sub PrepinaceRights()

        Select Case admPrepinace

            Case 1, 4
                My.Forms.Prepinace.AkceRestauraceCheckBox.Enabled = True
                My.Forms.Prepinace.MessageObsazeniPokojuCheckBox.Enabled = True
                My.Forms.Prepinace.CheckBoxNavratovyKod.Enabled = True
                My.Forms.Prepinace.CheckBoxProjednanoSLiborem.Enabled = True
                My.Forms.Prepinace.ZobrazeniKontrolaPozadavkuZavazneCheckBox.Enabled = True
                'My.Forms.Prepinace.KontrolaDuplicitySpusteniCheckBox.Enabled = True
                'My.Forms.Prepinace.CalendarPrirustkovyCheckBox.Enabled = True
                'My.Forms.Prepinace.CalendarSouhrnnyCheckBox.Enabled = True
                'My.Forms.Prepinace.CalendarAutoCheckBox.Enabled = True
                My.Forms.Prepinace.CheckBoxCenaZaDumBarva.Enabled = True
                My.Forms.Prepinace.CheckBoxAdresyMailKopie.Enabled = True

                My.Forms.Prepinace.LogZaznamTextBox.ReadOnly = False
                My.Forms.Prepinace.PocetMistStanyKaravanyTextBox.ReadOnly = False
                My.Forms.Prepinace.PocetPokojuProInvalidy1TextBox.ReadOnly = False
                My.Forms.Prepinace.PocetPokojuProInvalidy2TextBox.ReadOnly = False
                My.Forms.Prepinace.PocetPokojuProInvalidy3TextBox.ReadOnly = False
                My.Forms.Prepinace.SlozkaKalendareTextBox.ReadOnly = False
                My.Forms.Prepinace.JmenoZalohyTextBox.ReadOnly = True
                My.Forms.Prepinace.DatumZalohyTextBox.ReadOnly = True
                My.Forms.Prepinace.Pxx4TextBox.ReadOnly = True
                My.Forms.Prepinace.SplatnostFakturyTextBox.ReadOnly = False
                My.Forms.Prepinace.Pxx3TextBox.ReadOnly = False

                My.Forms.Prepinace.UKprepinacAltF12CheckBox.Enabled = True
                My.Forms.Prepinace.RokHistorieTextBox.ReadOnly = False

            Case 2
                My.Forms.Prepinace.Text = My.Forms.Prepinace.Text & "  (jen pro čtení)"
                My.Forms.Prepinace.AkceRestauraceCheckBox.Enabled = False
                My.Forms.Prepinace.MessageObsazeniPokojuCheckBox.Enabled = False
                My.Forms.Prepinace.CheckBoxNavratovyKod.Enabled = False
                My.Forms.Prepinace.CheckBoxProjednanoSLiborem.Enabled = False
                My.Forms.Prepinace.ZobrazeniKontrolaPozadavkuZavazneCheckBox.Enabled = False
                'My.Forms.Prepinace.KontrolaDuplicitySpusteniCheckBox.Enabled = False
                'My.Forms.Prepinace.CalendarPrirustkovyCheckBox.Enabled = False    
                'My.Forms.Prepinace.CalendarSouhrnnyCheckBox.Enabled = False
                'My.Forms.Prepinace.CalendarAutoCheckBox.Enabled = False
                My.Forms.Prepinace.CheckBoxCenaZaDumBarva.Enabled = False
                My.Forms.Prepinace.CheckBoxAdresyMailKopie.Enabled = False

                My.Forms.Prepinace.LogZaznamTextBox.ReadOnly = True
                My.Forms.Prepinace.PocetMistStanyKaravanyTextBox.ReadOnly = True
                My.Forms.Prepinace.PocetPokojuProInvalidy1TextBox.ReadOnly = True
                My.Forms.Prepinace.PocetPokojuProInvalidy2TextBox.ReadOnly = True
                My.Forms.Prepinace.PocetPokojuProInvalidy3TextBox.ReadOnly = True
                My.Forms.Prepinace.SlozkaKalendareTextBox.ReadOnly = True
                My.Forms.Prepinace.JmenoZalohyTextBox.ReadOnly = True
                My.Forms.Prepinace.DatumZalohyTextBox.ReadOnly = True
                My.Forms.Prepinace.Pxx4TextBox.ReadOnly = True
                My.Forms.Prepinace.SplatnostFakturyTextBox.ReadOnly = True
                My.Forms.Prepinace.Pxx3TextBox.ReadOnly = True
                My.Forms.Prepinace.UKprepinacAltF12CheckBox.Enabled = False
                My.Forms.Prepinace.RokHistorieTextBox.ReadOnly = True

            Case Else
                MsgBox("Přístup odepřen", MsgBoxStyle.Exclamation, "Systémová zpráva")
                My.Forms.Prepinace.Close()

        End Select

    End Sub


    Public Sub UbytovaciKnihaNastaveniRights()

        If admKontrolaDatProUbytKnihu = 1 Then
            My.Forms.UbytovaciKnihaNastaveni.ButtonSeznamHostu.Visible = True
            My.Forms.UbytovaciKnihaNastaveni.ButtonKontrolaBudova.Visible = True
            'My.Forms.UbytovaciKnihaNastaveni.ButtonVyberObjednavek.Visible = True
            My.Forms.UbytovaciKnihaNastaveni.ButtonTiskPO.Visible = True
            'My.Forms.UbytovaciKnihaNastaveni.CheckedListBoxVyber.Visible = True
        Else
            My.Forms.UbytovaciKnihaNastaveni.ButtonSeznamHostu.Visible = False
            My.Forms.UbytovaciKnihaNastaveni.ButtonKontrolaBudova.Visible = False
            'My.Forms.UbytovaciKnihaNastaveni.ButtonVyberObjednavek.Visible = False
            My.Forms.UbytovaciKnihaNastaveni.ButtonTiskPO.Visible = False
            'My.Forms.UbytovaciKnihaNastaveni.CheckedListBoxVyber.Visible = False
        End If

    End Sub



End Module
