Imports System.Data
Imports System.Data.OleDb

Module ModBindingSource

    Public GlobalBS As New BindingSource()
    Public adapter As OleDbDataAdapter
    Public GlobalAdapter As OleDbDataAdapter
    Public DataNova As New DataSet

    ' Připojení  k databázi
    'Private connectionString As String = "Provider = Microsoft.ACE.OLEDB.12.0;Data Source=" & PracovniAdresar & "\DataPenzion.accdb;OLE db Services=-4;"
    Private connectionString As String = con



    Public Sub NaplnBS(nazevTabulky As String, bs As BindingSource)

        '' VOLÁNÍ BINDINGSOURCE Z FORM - definovat BSNěco, pak volat Název Tabulky a BSNěco
        'Dim bsPrepinace As New BindingSource
        'Call NaplnBS("tblPrepinace", bsPrepinace)

        ' ----------------------------------------------------------------------------------------


        Try
            Dim dt As New DataTable()
            ' Dim bs As New BindingSource - je již předán jako parametr, takže ho nevytváříme znovu

            '  Vytvoří se DataAdapter pro načtení dat z dané tabulky.
            Dim da As New OleDbDataAdapter($"SELECT * FROM [{nazevTabulky}]", connectionString)

            ' Důležité: CommandBuilder vygeneruje SQL příkazy pro uložení
            Dim cb As New OleDbCommandBuilder(da)

            ' 1) Načtení dat
            da.Fill(dt)

            ' 2) Napojení na BindingSource
            bs.DataSource = dt

            ''  3) Napojení na DatagridView
            'DataGridView1.DataSource = bs

            '' 4) Uložení adapteru do globální proměnné pro pozdější použití při ukládání změn
            ' Schováme si adaptér do vlastnosti Tag (pokud je BS vázán na control) nebo ho budeme inicializovat při ukládání. 
            ' Pro jednoduchost v modulu vytvoříme Update metodu znovu.


        Catch ex As Exception
            MsgBox("Chyba při načítání: " & ex.Message, MsgBoxStyle.Critical, "ModDataModule_NaplnBS")
        End Try

    End Sub


    Public Sub UlozZmenyBS(nazevTabulky As String, bs As BindingSource)

        ''  ULOŽENÍ ZMĚN VE FORM - z BindingSource do tabulky v databázi
        'Call UlozZmenyBS("tblLogy", bsLogy)

        ' ----------------------------------------------------------------------------------------

        Try

            ' Ukončit editaci v GUI
            bs.EndEdit()

            Dim dt As DataTable = DirectCast(bs.DataSource, DataTable)
            Using da As New OleDbDataAdapter($"SELECT * FROM [{nazevTabulky}]", connectionString)
                Dim cb As New OleDbCommandBuilder(da)

                ' Nastavení pro korektní generování SQL
                cb.QuotePrefix = "["
                cb.QuoteSuffix = "]"

                da.Update(dt)

                ' Krátká pauza a pak kopírování databáze do hlavního úložiště dat
                Threading.Thread.Sleep(200)
                Call subCopyToDiskGoogle()

                ''  To je pro informaci, kolik řádků bylo aktualizováno, ale není to nutné pro funkci ukládání
                'Dim rowsAffected As Integer = da.Update(dt)
                'If rowsAffected > 0 Then
                '    MsgBox($"Úspěšně uloženo {rowsAffected} změn.")
                'Else
                '    MsgBox("Žádné změny k uložení nebyly nalezeny.")
                'End If

                '' Informace pro uživatele, že změny byly uloženy, i když nebyly žádné změny k uložení.
                'MsgBox("Změny v tabulce " & nazevTabulky & " byly uloženy.")

            End Using

        Catch ex As Exception
            MsgBox("Chyba při ukládání: " & ex.Message, MsgBoxStyle.Critical, "ModDataModule_UlozZmenyBS")
        End Try

    End Sub



End Module
