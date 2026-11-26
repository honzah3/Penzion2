Module ModuleObjednavkaPristup

    Public Sub SubObjednavkaPristup()


        ' Přístup k položkám UBYTOVÁNÍ
        If My.Forms.Objednavka.CheckBoxUbytovani.Checked = True Then
            My.Forms.Objednavka.TextBoxDospeli.Enabled = True
            My.Forms.Objednavka.TextBoxDeti_6_15.Enabled = True
            My.Forms.Objednavka.TextBoxDeti_2_6.Enabled = True
            My.Forms.Objednavka.TextBoxDeti_0_2.Enabled = True
            My.Forms.Objednavka.TextBoxPes.Enabled = True
            My.Forms.Objednavka.ButtonObsazeniPokoju.Enabled = True
            My.Forms.Objednavka.ButtonPlatby.Enabled = True
            My.Forms.Objednavka.CheckBoxStravovani.Enabled = True
        Else
            My.Forms.Objednavka.TextBoxDospeli.Enabled = False
            My.Forms.Objednavka.TextBoxDeti_6_15.Enabled = False
            My.Forms.Objednavka.TextBoxDeti_2_6.Enabled = False
            My.Forms.Objednavka.TextBoxDeti_0_2.Enabled = False
            My.Forms.Objednavka.TextBoxPes.Enabled = False
            My.Forms.Objednavka.ButtonObsazeniPokoju.Enabled = False
            My.Forms.Objednavka.ButtonPlatby.Enabled = False
            My.Forms.Objednavka.CheckBoxStravovani.Enabled = False
        End If

        ' Přístup k položkám STRAVOVÁNÍ
        If My.Forms.Objednavka.CheckBoxStravovani.Checked = True Then
            My.Forms.Objednavka.TextBoxSnidanePocet.Enabled = True
            My.Forms.Objednavka.TextBoxObedPocet.Enabled = True
            My.Forms.Objednavka.TextBoxVecerePocet.Enabled = True
            My.Forms.Objednavka.TextBoxPolopenzePocet.Enabled = True
            My.Forms.Objednavka.TextBoxPlnaPenzePocet.Enabled = True
            My.Forms.Objednavka.SnidaneCheckBox.Enabled = True
            My.Forms.Objednavka.ObedCheckBox.Enabled = True
            My.Forms.Objednavka.VecereCheckBox.Enabled = True
            My.Forms.Objednavka.PolopenzeCheckBox.Enabled = True
            My.Forms.Objednavka.PlnaPenzeCheckBox.Enabled = True
        Else
            My.Forms.Objednavka.TextBoxSnidanePocet.Enabled = False
            My.Forms.Objednavka.TextBoxObedPocet.Enabled = False
            My.Forms.Objednavka.TextBoxVecerePocet.Enabled = False
            My.Forms.Objednavka.TextBoxPolopenzePocet.Enabled = False
            My.Forms.Objednavka.TextBoxPlnaPenzePocet.Enabled = False
            My.Forms.Objednavka.SnidaneCheckBox.Enabled = False
            My.Forms.Objednavka.ObedCheckBox.Enabled = False
            My.Forms.Objednavka.VecereCheckBox.Enabled = False
            My.Forms.Objednavka.PolopenzeCheckBox.Enabled = False
            My.Forms.Objednavka.PlnaPenzeCheckBox.Enabled = False
        End If

        ' Přístup k položkám AKCE V RESTAURACI
        If My.Forms.Objednavka.CheckBoxAkceRestaurace.Checked = True Then
            My.Forms.Objednavka.PocetOsobAkceTextBox.Enabled = True
            My.Forms.Objednavka.CheckBoxSvatba.Enabled = True
            My.Forms.Objednavka.CheckBoxSvatbaVMiste.Enabled = True
            My.Forms.Objednavka.CheckBoxNajem.Enabled = True
            My.Forms.Objednavka.CheckBoxOslava.Enabled = True
        Else
            My.Forms.Objednavka.PocetOsobAkceTextBox.Enabled = False
            My.Forms.Objednavka.CheckBoxSvatba.Enabled = False
            My.Forms.Objednavka.CheckBoxSvatbaVMiste.Enabled = False
            My.Forms.Objednavka.CheckBoxNajem.Enabled = False
            My.Forms.Objednavka.CheckBoxOslava.Enabled = False
        End If

    End Sub



End Module
