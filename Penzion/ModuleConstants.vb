Module ModuleConstants
    Private strAdresarRoaming As String
    Private strRoamingDataPenzion As String

    ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
    ' Úprava   DataPenzionDataSet.Designer.vb
    ''''''''''''''''''''''''''''''''''''''''''
    ' Me._connection.ConnectionString = con
    ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

    Public Sub subVypocetAdresare()

        Try

            strAdresarRoaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)
            strRoamingDataPenzion = System.IO.Path.Combine(strAdresarRoaming, "Penzion")

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub subToConfigTxt()

        Try
            ''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' Zapsání dat do souboru strSettings.txt
            ''''''''''''''''''''''''''''''''''''''''''''''''''''
            Call subVypocetAdresare()   ' strRoamingDataPenzion a prgAdresarZaloha 

            If Not System.IO.Directory.Exists(strRoamingDataPenzion) Then
                System.IO.Directory.CreateDirectory(strRoamingDataPenzion)
            End If

            ' Uložení dat do textového souboru
            Dim textwriter As New IO.StreamWriter(strRoamingDataPenzion & "\" & strSettings, False, System.Text.Encoding.UTF8)

            textwriter.WriteLine("")
            'textwriter.WriteLine("LBF " & prgLastBackupFile)        ' jméno souboru poslední zálohy
            'textwriter.WriteLine("LBD " & prgLastBackupDate)        ' datum pořízení poslední zálohy
            textwriter.WriteLine("MDB " & mdbCesta)                  ' cesta k databázovému souboru v pracovním adresáři
            textwriter.WriteLine("HAD " & HlavniAdresar)                  ' cesta k hlavnímu adresáři
            'textwriter.WriteLine("CON " & con)                       ' řetězec connection

            textwriter.WriteLine("PIS " & strPismo)                 ' velikost písma
            textwriter.WriteLine("TYP " & TypPisma)                 ' typ písma

            ' Záloha datumů
            datVybObjedOd = Format(datVybObjedOd, "d")
            datVybObjedDo = Format(datVybObjedDo, "d")

            datObsPokOd = Format(datObsPokOd, "d")
            datObsPokDo = Format(datObsPokDo, "d")

            datKontrDatOd = Format(datKontrDatOd, "d")
            datKontrDatDo = Format(datKontrDatDo, "d")

            datTrzbyOd = Format(datTrzbyOd, "d")
            datTrzbyDo = Format(datTrzbyDo, "d")

            datUbytKnihaOd = Format(datUbytKnihaOd, "d")
            datUbytKnihaDo = Format(datUbytKnihaDo, "d")

            datZdrojObjOd = Format(datZdrojObjOd, "d")
            datZdrojObjDo = Format(datZdrojObjDo, "d")

            textwriter.WriteLine("VOD " & datVybObjedOd)           ' datum Od pro výběr objednávek
            textwriter.WriteLine("VDO " & datVybObjedDo)           ' datum Do pro výběr objednávek
            textwriter.WriteLine("OOD " & datObsPokOd)             ' datum Od pro kontrolu obsazení pokojů
            textwriter.WriteLine("ODO " & datObsPokDo)             ' datum Do pro kontrolu obsazení pokojů
            textwriter.WriteLine("KOD " & datKontrDatOd)           ' datum Od pro kontrolu dat
            textwriter.WriteLine("KDO " & datKontrDatDo)           ' datum Do pro kontrolu dat
            textwriter.WriteLine("TOD " & datTrzbyOd)              ' datum Od pro výpočet tržeb
            textwriter.WriteLine("TDO " & datTrzbyDo)              ' datum Do pro výpočet tržeb
            textwriter.WriteLine("UOD " & datUbytKnihaOd)          ' datum Od pro tisk Ubytovací knihy
            textwriter.WriteLine("UDO " & datUbytKnihaDo)          ' datum Do pro tisk Ubytovací knihy
            textwriter.WriteLine("ZOD " & datZdrojObjOd)           ' datum Od pro statistiku zdroje objednávek
            textwriter.WriteLine("ZDO " & datZdrojObjDo)           ' datum Do pro statistiku zdroje objednávek

            textwriter.WriteLine("STA " & datStatVykazOdeslani)    ' datum odeslání posledního Statistického výkazu

            textwriter.WriteLine("PSO " & strProjectSource)         ' adresář uložení projektu
            textwriter.WriteLine("PDE " & strProjectDestination)    ' adresář pro zálohování celého projektu

            textwriter.WriteLine("PSL " & strProjednanoSLiborem)    ' proměná Projednáno s Liborem

            textwriter.WriteLine("KPZ " & strZobrazeniKontrolaPozadavkuZavazne)     ' kontrola požadavku na Závazné potvrzení objednávky

            textwriter.WriteLine("KDS " & KontrolaDuplicitySpusteni)     ' zobrazení zprávy o kontrole budovy v UK

            textwriter.WriteLine("NKO " & strNavratovyKod)          ' zobrazení návratového kódu

            textwriter.WriteLine("PNK " & strProtokolNK)          ' vytvoření protokolu návratového kódu

            textwriter.WriteLine("MOP " & strMessageObsazeniPokoju)  ' zobrazení zprávy o obsazení pokojů

            textwriter.WriteLine("CZD " & strCenaZaDumBarva)         ' podbarvit v Přehled objednávek záznamy s Cena Za Dům

            textwriter.WriteLine("AMK " & strAdresyMailKopie)       ' zobrazit adresy pro odeslání kopie mailů

            textwriter.WriteLine("BBB " & prg2)                     ' nevyužité položky v Settings.txt pro tblAdmin
            textwriter.WriteLine("CCC " & prg3)
            textwriter.WriteLine("DDD " & prg4)

            textwriter.WriteLine("VER " & VerzeAkt)

            'textwriter.WriteLine("APL " & OpakAPP)                  ' počet opakovaných spuštění aplikace

            textwriter.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub subFromConfigTxt()

        Try

            ''''''''''''''''''''''''''''''''''''''''''''''''''''
            ' Načtení dat ze souboru strSettings.txt
            ''''''''''''''''''''''''''''''''''''''''''''''''''''
            Call subVypocetAdresare()   ' strRoamingDataPenzion

            ' Ověření existence souboru Settings.txt
            If Not IO.File.Exists(strRoamingDataPenzion & "\" & strSettings) Then
                MsgBox("Soubor " & strSettings & " nebyl nelezen.", MsgBoxStyle.Critical, "Systémová zpráva")
                'Call subLog("SYSTEM - soubor " & strSettings & " nebyl nalezen", "","")
                Call subToConfigTxt()
                Exit Sub
            End If

            'Načtení dat ze souboru Settings.txt
            Dim strTextConf As String = ""

            Using reader As New IO.StreamReader(strRoamingDataPenzion & "\" & strSettings, System.Text.Encoding.UTF8)

                While Not reader.EndOfStream

                    With reader
                        strTextConf = .ReadLine()

                        Select Case Left(strTextConf, 3)
                            'Case "LBF"
                            '    prgLastBackupFile = Mid(strTextConf, 4)     ' jméno souboru poslední zálohy
                            '    prgLastBackupFile = LTrim(prgLastBackupFile)
                            'Case "LBD"
                            '    prgLastBackupDate = Mid(strTextConf, 4)     ' datum pořízení poslední zálohy
                            '    prgLastBackupDate = LTrim(prgLastBackupDate)
                            Case "MDB"
                                mdbCesta = Mid(strTextConf, 4)              ' cesta k datovému souboru v pracovním adresáři
                                mdbCesta = LTrim(mdbCesta)
                            Case "HAD"
                                HlavniAdresar = Mid(strTextConf, 4)        ' cesta k hlavnímu adresáři
                                HlavniAdresar = LTrim(HlavniAdresar)

                            Case "PIS"
                                strPismo = Mid(strTextConf, 4)           ' velikost písma
                                strPismo = LTrim(strPismo)

                            Case "TYP"
                                TypPisma = Mid(strTextConf, 4)           ' typ písma
                                TypPisma = LTrim(TypPisma)

                            Case "VOD"                                     ' datum Od pro výběr objednávek
                                datVybObjedOd = Mid(strTextConf, 4)
                                datVybObjedOd = LTrim(datVybObjedOd)

                            Case "VDO"                                     ' datum Do pro výběr objednávek
                                datVybObjedDo = Mid(strTextConf, 4)
                                datVybObjedDo = LTrim(datVybObjedDo)

                            Case "OOD"                                     ' datum Od pro kontrolu obsazení pokojů
                                datObsPokOd = Mid(strTextConf, 4)
                                datObsPokOd = LTrim(datObsPokOd)

                            Case "ODO"                                     ' datum Do pro kontrolu obsazení pokojů
                                datObsPokDo = Mid(strTextConf, 4)
                                datObsPokDo = LTrim(datObsPokDo)

                            Case "KOD"                                     ' datum Od pro kontrolu dat
                                datKontrDatOd = Mid(strTextConf, 4)
                                datKontrDatOd = LTrim(datKontrDatOd)

                            Case "KDO"                                     ' datum Do pro kontrolu dat
                                datKontrDatDo = Mid(strTextConf, 4)
                                datKontrDatDo = LTrim(datKontrDatDo)

                            Case "TOD"                                     ' datum Od pro výpočet tržeb
                                datTrzbyOd = Mid(strTextConf, 4)
                                datTrzbyOd = LTrim(datTrzbyOd)

                            Case "TDO"                                     ' datum Do pro výpočet tržeb
                                datTrzbyDo = Mid(strTextConf, 4)
                                datTrzbyDo = LTrim(datTrzbyDo)

                            Case "UOD"                                     ' datum Od pro tisk Ubytovací knihy
                                datUbytKnihaOd = Mid(strTextConf, 4)
                                datUbytKnihaOd = LTrim(datUbytKnihaOd)

                            Case "UDO"                                     ' datum Do pro tisk Ubytovací knihy
                                datUbytKnihaDo = Mid(strTextConf, 4)
                                datUbytKnihaDo = LTrim(datUbytKnihaDo)

                            Case "ZOD"                                     ' datum Do pro statistiku zdroje objednávek
                                datZdrojObjOd = Mid(strTextConf, 4)
                                datZdrojObjOd = LTrim(datZdrojObjOd)

                            Case "ZDO"                                     ' datum Do pro statistiku zdroje objednávek
                                datZdrojObjDo = Mid(strTextConf, 4)
                                datZdrojObjDo = LTrim(datZdrojObjDo)

                            Case "STA"                                     ' datum odeslání posledního Statistického výkazu
                                datStatVykazOdeslani = Mid(strTextConf, 4)
                                datStatVykazOdeslani = LTrim(datStatVykazOdeslani)

                            Case "PSO"                                      ' adresář uložení projektu
                                strProjectSource = Mid(strTextConf, 4)
                                strProjectSource = LTrim(strProjectSource)

                            Case "PDE"                                      ' adresář pro zálohování celého projektu
                                strProjectDestination = Mid(strTextConf, 4)
                                strProjectDestination = LTrim(strProjectDestination)

                            Case "PSL"
                                strProjednanoSLiborem = Mid(strTextConf, 4)
                                strProjednanoSLiborem = LTrim(strProjednanoSLiborem)

                            Case "KPZ"
                                strZobrazeniKontrolaPozadavkuZavazne = Mid(strTextConf, 4)           ' kontrola požadavku na Závazné potvrzení objednávky
                                strZobrazeniKontrolaPozadavkuZavazne = LTrim(strZobrazeniKontrolaPozadavkuZavazne)

                            Case "KDS"
                                KontrolaDuplicitySpusteni = Mid(strTextConf, 4)
                                KontrolaDuplicitySpusteni = LTrim(KontrolaDuplicitySpusteni)

                            Case "NKO"
                                strNavratovyKod = Mid(strTextConf, 4)
                                strNavratovyKod = LTrim(strNavratovyKod)

                            Case "PNK"
                                strProtokolNK = Mid(strTextConf, 4)
                                strProtokolNK = LTrim(strProtokolNK)

                            Case "MOP"
                                strMessageObsazeniPokoju = Mid(strTextConf, 4)
                                strMessageObsazeniPokoju = LTrim(strMessageObsazeniPokoju)

                            Case "CZD"
                                strCenaZaDumBarva = Mid(strTextConf, 4)
                                strCenaZaDumBarva = LTrim(strCenaZaDumBarva)

                            Case "AMK"
                                strAdresyMailKopie = Mid(strTextConf, 4)
                                strAdresyMailKopie = LTrim(strAdresyMailKopie)

                            Case "BBB"
                                prg2 = Mid(strTextConf, 4)                  ' nevyužité položky v Settings.txt pro tblAdmin
                                prg2 = LTrim(prg2)

                            Case "CCC"
                                prg3 = Mid(strTextConf, 4)
                                prg3 = LTrim(prg3)

                            Case "DDD"
                                prg4 = Mid(strTextConf, 4)
                                prg4 = LTrim(prg4)

                            Case "VER"
                                VerzeOld = Mid(strTextConf, 4)
                                VerzeOld = LTrim(VerzeOld)

                                'Case "APL"
                                '    OpakAPP = Mid(strTextConf, 4)
                                '    OpakAPP = LTrim(OpakAPP)

                        End Select

                    End With
                End While
            End Using

            PracovniDatabaze = mdbCesta

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub subNacteniNazvuADatumuZalohy()

        Try
            ' Načtení názvu a datumu zálohy z tblPrepinace

            Dim bsPrepinace As New BindingSource
            Call NaplnBS("tblPrepinace", bsPrepinace)

            If Not IsDBNull(bsPrepinace.Current("DatumZalohy")) Then
                prgLastBackupDate = bsPrepinace.Current("DatumZalohy")         ' datum souboru poslední zálohy
            End If

            If Not IsDBNull(bsPrepinace.Current("JmenoZalohy")) Then
                prgLastBackupFile = bsPrepinace.Current("JmenoZalohy")        ' jméno souboru poslední zálohy
            End If

            bsPrepinace.EndEdit()

            Call UlozZmenyBS("tblPrepinace", bsPrepinace)



        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub subZapsaniZalohy()

        Try
            ' Zapsání zálohy do tblPrepinace
            Dim cn As New ADODB.Connection
            Dim rsPrepinace As New ADODB.Recordset
            cn.Open(con)
            rsPrepinace.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)

            rsPrepinace.Fields("DatumZalohy").Value = prgLastBackupDate        ' datum souboru poslední zálohy

            rsPrepinace.Fields("JmenoZalohy").Value = prgLastBackupFile        ' jméno souboru poslední zálohy

            rsPrepinace.Update()

            rsPrepinace.Close()
            cn.Close()
           

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub


    Public Sub subPrihlasenyUzivatel(ByVal strEvent As String)

        Try
            ' Zapsání prihlášeného uživatele do tblPrepinace
            Dim bsPrepinace As New BindingSource
            Call NaplnBS("tblPrepinace", bsPrepinace)

            If strEvent = "START" And strLogin <> "admin" Then
                bsPrepinace.Current("PrihlasenyUzivatel") = strLogin        ' přihlášený uživatel
            End If

            If strEvent = "KONEC" And strLogin <> "admin" Then
                bsPrepinace.Current("PrihlasenyUzivatel") = ""
            End If

            'Dim drv As DataRowView = TryCast(bsPrepinace.Current, DataRowView)
            'If drv IsNot Nothing Then
            '    drv.BeginEdit()
            '    If strEvent = "START PROGRAMU" AndAlso strLogin <> "admin" Then
            '        drv("PrihlasenyUzivatel") = strLogin
            '    ElseIf strEvent = "KONEC PROGRAMU" AndAlso strLogin <> "admin" Then
            '        drv("PrihlasenyUzivatel") = ""
            '    End If
            '    drv.EndEdit()
            'Else
            '    ' Debug: žádný aktuální řádek
            'End If


            bsPrepinace.EndEdit()
            Call UlozZmenyBS("tblPrepinace", bsPrepinace)

            Threading.Thread.Sleep(200)
            Call subCopyToDiskGoogle()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

End Module
