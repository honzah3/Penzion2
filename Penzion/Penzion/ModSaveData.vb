Imports System.Data.OleDb
Imports Microsoft.SqlServer.Server

Module ModSaveData


    ''' <param name="dataSet">Instance vašeho DataSetu</param>
    ''' <param name="manager">Instance TableAdapterManageru z formuláře</param>
    Public Sub subSaveData(ByVal dataSet As DataPenzionDataSet, ByVal manager As DataPenzionDataSetTableAdapters.TableAdapterManager)

        Try
            ' Kontrola, zda jsou v datech změny
            If dataSet.HasChanges() Then

                ' Provede uložení všech tabulek v DataSetu v korektním pořadí
                ' (Poznámka: EndEdit a Validate musí proběhnout na formuláři před voláním této procedury)

                ' Opraví v UbytovaciKniha nastavení TableAdapterManager
                manager.Connection = UbytovaciKniha.QryUbytovaciKnihaTableAdapter.Connection

                manager.UpdateAll(dataSet)


                'MessageBox.Show("Data byla úspěšně uložena do databáze.", "Uložení", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Call subCopyToDiskGoogle()

                SaveTrue = True
            End If

        Catch ex As OleDbException

            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
            SaveTrue = False

        End Try

    End Sub




End Module
