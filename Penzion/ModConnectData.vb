Imports System.Data.OleDb
Imports System.Security.Cryptography.X509Certificates
Imports System.IO

Module ModConnectData

    'Private NazevProgramu As String = "Penzion"
    'Private NazevDatabaze As String = "DataPenzion.accdb"


    'Private HlavniAdresar As String ' cesta k adresáři s daty programu v Dropbox

    'PrivateHlavniAdresarHelp As String
    'Private PracovniAdresarHelp As String

    Public Sub subConnectData()

        Try

            Call SubCestaKDatovemuSouboru()
            Call subCopyFromDiskGoogle()
            Call subCopyHelpFromDropbox()

            'Using con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\ProgramData\Penzion\DataPenzion.accdb")

            '    con.Open()

            '    '' ... zde máte svůj kód pro adapter.Update(ds, "Tabulka") ...
            '    'adapter.Update(ds, "Tabulka")

            '    ' POZOR: Před kopírováním je dobré spojení v paměti úplně uvolnit
            '    'conn.Close()
            'End Using

            ' Zápis do config.txt pro případ, že by se nějaké hodnoty změnily
            Call subToConfigTxt()

        Catch ex As OleDbException
            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try


    End Sub


    'Private ReadOnly Property GetConnectionString() As String
    '    Get
    '        ' Cesta k ProgramData\VaseSlozka (vytvořte si vlastní podsložku pro přístupová práva)
    '        Dim cestaProgramData As String = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData)
    '        Dim plnaCesta As String = System.IO.Path.Combine(cestaProgramData, "VaseAplikace", "mojedatabaze.accdb")

    '        Return $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={plnaCesta}"
    '    End Get
    'End Property


    Public Sub SubCestaKDatovemuSouboru()
        Try

            '''C:\Users\Jan
            'MsgBox(IO.Directory.GetParent(IO.Directory.GetParent(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)).FullName).FullName)

            ''C:\Users\Jan\AppData\Roaming
            'MsgBox(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData))

            ''C:\ProgramData
            'MsgBox(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData))

            ' Ověření cesty k hlavnímu adresáři s daty
            'HlavniAdresar = IO.Directory.GetParent(IO.Directory.GetParent(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)).FullName).FullName & "\Dropbox\" & NazevProgramu
            'HlavniAdresar = IO.Directory.GetParent(IO.Directory.GetParent(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)).FullName).FullName & "\Dropbox\Penzion Team Folder\"

            If HlavniAdresar = "" Then
                HlavniAdresar = IO.Directory.GetParent(IO.Directory.GetParent(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)).FullName).FullName & "\" & NazevProgramu & "\"
            End If

            ' Ověření cesty k hlavnímu adresáři
            If Not System.IO.Directory.Exists(HlavniAdresar) Then
                IO.Directory.CreateDirectory(HlavniAdresar)
            End If

            ' Nastavení celé cesty k databázi v hlavním adresáři
            HlavniDatabaze = HlavniAdresar & NazevDatabaze

            ' Cesta k hlavnímu adresáři s daty
            If Not IO.File.Exists(HlavniDatabaze) Or HlavniDatabaze = "" Then
                ' Otevření dialogu pro nalezení souboru dat
                Dim ofd As New OpenFileDialog()
                ofd.Title = "Vybrat databázový soubor " & NazevDatabaze
                ofd.FileName = NazevDatabaze
                ofd.Filter = "Databázový soubor ACCDB|*.accdb"
                ofd.InitialDirectory = IO.Directory.GetParent(IO.Directory.GetParent(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)).FullName).FullName & "\Dropbox\"
                ofd.CheckFileExists = True

                If ofd.ShowDialog = DialogResult.OK Then
                    HlavniDatabaze = ofd.FileName
                    HlavniAdresar = Path.GetDirectoryName(HlavniDatabaze) & "\"
                    Call subToConfigTxt()
                End If
            End If

            ' Cesta k pracovnímu adresáři s daty v C:\ProgramData\
            PracovniAdresar = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) & "\" & NazevProgramu & "\"
            '   nebo do Dokumenty\OneDrive
            'PracovniAdresar = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) & "\" & NazevProgramu & "\"
            If Not System.IO.Directory.Exists(PracovniAdresar) Then
                IO.Directory.CreateDirectory(PracovniAdresar)
            End If

            PracovniDatabaze = PracovniAdresar & NazevDatabaze
            mdbCesta = PracovniDatabaze


            ' ConnectionString k souboru DataPenzion.accdb
            con = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=""{0}"";Persist Security Info=True"
            'con = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=""{0}"";OLE DB Services=-4;"
            con = String.Format(con, mdbCesta)


            ' Cesta k adresáři help v C:\ProgramData\, případně jeho vytvoření
            PracovniAdresarHelp = PracovniAdresar & "Help" & "\"
            If Not System.IO.Directory.Exists(PracovniAdresarHelp) Then
                IO.Directory.CreateDirectory(PracovniAdresarHelp)
            End If

            ' Ověření existence adresáře Zaloha a jeho vytvoření
            AdresarZaloha = HlavniAdresar & "Zaloha\"

            If Not IO.Directory.Exists(AdresarZaloha) Then
                IO.Directory.CreateDirectory(AdresarZaloha)
            End If




        Catch ex As OleDbException
            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub subCopyFromDiskGoogle()

        Try

            ' Kopírování datového souboru z adresáře Dropbox do C:\ProgramData\
            'PracovniDatabaze = PracovniAdresar & NazevDatabaze
            IO.File.Copy(HlavniDatabaze, PracovniDatabaze, True)

            'MsgBox("DO PRACOVNÍHO ADRESÁŘE")

        Catch ex As OleDbException
            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub subCopyHelpFromDropbox()

        Try
            ' Kopírování souboru Help.rtf
            HlavniAdresarHelp = HlavniAdresar & "Help" & "\"
            'PracovniAdresarHelp = PracovniAdresar & "Help" & "\"  vytvořeno v modConnectData_subCestaKDatovemuSouboru

            IO.File.Copy(HlavniAdresarHelp & "Zakaznici.rtf", PracovniAdresarHelp & "Zakaznici.rtf", True)
            IO.File.Copy(HlavniAdresarHelp & "Prehled objednavek.rtf", PracovniAdresarHelp & "Prehled objednavek.rtf", True)
            IO.File.Copy(HlavniAdresarHelp & "Platby.rtf", PracovniAdresarHelp & "Platby.rtf", True)
            IO.File.Copy(HlavniAdresarHelp & "Obsazeni pokoju.rtf", PracovniAdresarHelp & "Obsazeni pokoju.rtf", True)
            IO.File.Copy(HlavniAdresarHelp & "Objednavka.rtf", PracovniAdresarHelp & "Objednavka.rtf", True)
            IO.File.Copy(HlavniAdresarHelp & "Kontrola dat.rtf", PracovniAdresarHelp & "Kontrola dat.rtf", True)


        Catch ex As OleDbException
            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try



    End Sub

    Public Sub subCopyToDiskGoogle()

        ' Kopírování datového souboru z adresáře C:\ProgramData do adresáře Dropbox
        Try

            'PracovniAdresar = PrKCacovniAdresar & NazevDatabaze


            'Using con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\ProgramData\Penzion\DataPenzion.accdb")

            '    con.Open()

            '    '' ... zde máte svůj kód pro adapter.Update(ds, "Tabulka") ...
            '    'adapter.Update(ds, "Tabulka")

            '    ' POZOR: Před kopírováním je dobré spojení v paměti úplně uvolnit
            '    con.Close()
            'End Using

            '' DŮLEŽITÉ: Počkáme zlomek sekundy, než Windows uvolní zámek souboru
            'System.Threading.Thread.Sleep(500)

            ''' 3. SAMOTNÉ KOPÍROVÁNÍ
            ''' Parametr True zajistí přepsání starého souboru v Dropboxu
            ''IO.File.Copy(zdrojDb, cilDropbox, True)



            Threading.Thread.Sleep(200)

            Dim cesta As String = HlavniAdresar

            ' Vymazání duplikovaných souborů dat z OneDrive
            If Directory.Exists(cesta) Then
                For Each soubor In Directory.GetFiles(cesta)
                    Try
                        If Path.GetFileName(soubor).Contains("-") Then
                            File.Delete(soubor)
                        End If
                    Catch ex As Exception
                        MessageBox.Show("Nelze smazat: " & soubor & vbCrLf & ex.Message)
                    End Try
                Next
            End If

            ' Kopítrování dat z pracovního do hlavního adresáře
            IO.File.Copy(PracovniDatabaze, HlavniDatabaze, True)

            'MsgBox("Kopírováno do hlavního adresáře")


        Catch ex As OleDbException
            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub


    Public Sub subCopyToDiskGoogle33333()

        Try
            'Dim zdroj As String = IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Penzion", "DataPenzion.accdb")
            'Dim cil As String = IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Dropbox\Penzion Team Folder", "DataPenzion.accdb")

            Dim zdroj As String = PracovniDatabaze
            Dim cil As String = HlavniDatabaze

            Threading.Thread.Sleep(200)

            ' KROK A: Existuje vůbec zdroj?
            If Not IO.File.Exists(zdroj) Then
                MsgBox("CHYBA: Zdrojový soubor v ProgramData neexistuje! Cesta: " & zdroj)
                Return
            End If

            ' KROK B: Smazání cíle (test zámku a cesty)
            If IO.File.Exists(cil) Then
                IO.File.Delete(cil) ' Pokud tohle selže, vyhodí to chybu (Access Denied)
            End If

            ' KROK C: Samotné kopírování
            IO.File.Copy(zdroj, cil, True)

            ' KROK D: Ověření, že tam soubor opravdu je
            If IO.File.Exists(cil) Then
                Dim info As New IO.FileInfo(cil)
                MsgBox("ÚSPĚCH! Soubor v Dropboxu je nový. Čas zápisu: " & info.LastWriteTime.ToString())
            Else
                MsgBox("ZÁHADA: Kopírování proběhlo, ale soubor v cíli není!")
            End If

        Catch ex As Exception
            MsgBox("DEFINITIVNÍ CHYBA: " & ex.Message)
        End Try

    End Sub



End Module
