Module ModuleZaloha

    Private strJmenoZaloha As String

    Public Sub subZaloha()

        ''''''''''''''''''''''''''''''''''''''''
        ' Zálohování dat
        ''''''''''''''''''''''''''''''''''''''''
        Try

            Call subCopyToDiskGoogle()

            ' Nalezení cesty k adresáři s daty

            Dim strRevizeDat As String

            ' Vytvoření jména zálohovaného souboru
            Dim cn As New ADODB.Connection
            Dim rsVer As New ADODB.Recordset

            cn.Open(con)
            rsVer.Open("tblVerzeDat", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            strRevizeDat = rsVer.Fields("RevizeDat").Value.ToString
            strJmenoZaloha = "Zaloha_" & CStr(Now.Date) & "_" & strRevizeDat & ".accdb"



            '' Ověření existence souboru a jeho smazání
            'If IO.File.Exists(AdresarZaloha & strJmenoZaloha) Then
            '    IO.File.Delete(AdresarZaloha & strJmenoZaloha)
            'End If

            ' Kopírování datového souboru do adresáře Zaloha
            IO.File.Copy(HlavniDatabaze, AdresarZaloha & strJmenoZaloha, True)

            ' Uložení názvu souboru se zálohou do programové konstanty
            prgLastBackupFile = strJmenoZaloha
            prgLastBackupDate = CStr(Now.Date)

            My.Forms.ZalohaObnova.TextBoxDatumPoslednihoZalohovani.Text = prgLastBackupDate

            ' Zapsání zálohy do tblPrepinace
            Call subZapsaniZalohy()



            'Dim rsPrepinace As New ADODB.Recordset
            'rsPrepinace.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)
            'rsPrepinace.Fields("DatumZalohy").Value = prgLastBackupDate        ' datum souboru poslední zálohy
            'rsPrepinace.Fields("JmenoZalohy").Value = prgLastBackupFile        ' jméno souboru poslední zálohy
            'rsPrepinace.Update()
            'rsPrepinace.Close()

            rsVer.Close()
            cn.Close()


            ' Položka -1 znamená, že se při logování nezvýší číslo revize dat
            Call subLog("ZALOHA DAT - úspěšně zálohováno do souboru " & prgLastBackupFile, "", "")
            Call subCopyToDiskGoogle()

            My.Forms.SystemovaZprava1.ShowDialog()

        Catch ex As System.Exception

            MsgBox("Zálohování dat se nezdařilo!!!" & vbCrLf & ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Public Sub subObnova(ByVal strCestaZaloha As String, ByVal strSouborZaloha As String)

        ''''''''''''''''''''''''''''''''''''''''
        ' Obnova dat
        ''''''''''''''''''''''''''''''''''''''''
        Try

            ' Nalezení cesty k adresáři s daty
            Dim PracovniAdresar As String

            PracovniAdresar = System.IO.Path.GetDirectoryName(mdbCesta)
            AdresarZaloha = strCestaZaloha

            ' Ověření existence adresáře Zaloha
            If Not IO.Directory.Exists(AdresarZaloha) Then
                MsgBox("Adresář se zálohovanými daty nebyl nelezen.", MsgBoxStyle.Critical, "Systémová zpráva")
                Call subLog("OBNOVA - obnova dat nebyla úspěšně provedena", "", "")
                Call subCopyToDiskGoogle()

                Exit Sub
            End If


            ' Načtení jména zálohovaného souboru z Settings.txt
            'strJmenoZaloha = prgLastBackupFile
            strJmenoZaloha = strSouborZaloha

            ' Ověření existence pomocného datového souboru a jeho smazání
            If IO.File.Exists(PracovniAdresar & "\" & "DataPenzion_Obnova.accdb") Then
                IO.File.Delete(PracovniAdresar & "\" & "DataPenzion_Obnova.accdb")
            End If

            ' Kopírování pomocného datového souboru z adresáře Zaloha
            IO.File.Copy(AdresarZaloha & "\" & strJmenoZaloha, PracovniAdresar & "\DataPenzion_Obnova.accdb", True)

            ' Kopírování pomocného datového souboru do ostrého datového souboru
            IO.File.Copy(PracovniAdresar & "\DataPenzion_Obnova.accdb", PracovniAdresar & "\DataPenzion.accdb", True)

            ' Kopírování datového souboru do Disk Google G
            Call subCopyToDiskGoogle()

            Call subLog("OBNOVA DAT - úspěšně obnoveno ze souboru " & strJmenoZaloha, "", "")
            Call subCopyToDiskGoogle()

            ' Smazání pomocného datového soubru
            If IO.File.Exists(PracovniAdresar & "\" & "DataPenzion_Obnova.accdb") Then
                IO.File.Delete(PracovniAdresar & "\" & "DataPenzion_Obnova.accdb")
            End If


            ' Zachování položek JmenoZalohy a DatumZalohy v tblPrepinace
            Dim cn As New ADODB.Connection
            Dim rsPrepinace As New ADODB.Recordset

            cn.Open(con)
            rsPrepinace.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsPrepinace.Fields("JmenoZalohy").Value = prgLastBackupFile
            rsPrepinace.Fields("DatumZalohy").Value = prgLastBackupDate
            rsPrepinace.Update()

            rsPrepinace.Close()
            cn.Close()

            Call subCopyToDiskGoogle()

            'My.Forms.SystemovaZprava2.ShowDialog()

        Catch ex As System.Exception

            Dim strMessageError As String = “Chyba v modulu subObnova." & vbCrLf & ex.Message
            Dim strCaption As String = "Systémová zpráva"
            System.Windows.Forms.MessageBox.Show(strMessageError, strCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Sub

    Public Sub subOpenForm()

        Try

            Dim OpenForm() As String
            Dim i As Integer = 0
            Dim strNazev As String

            For Each f As Form In Application.OpenForms
                i = i + 1
            Next

            ReDim OpenForm(i)

            For Each f As Form In Application.OpenForms
                strNazev = f.Name
                OpenForm(i) = strNazev
            Next

        Catch ex As System.Exception

            Dim strMessageError As String = “Chyba v modulu subOpenForm." & vbCrLf & ex.Message
            Dim strCaption As String = "Systémová zpráva"
            System.Windows.Forms.MessageBox.Show(strMessageError, strCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Sub



End Module
