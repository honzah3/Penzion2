'Imports System.Security.Cryptography
'Imports WindowsApplication1.DataPenzionDataSetTableAdapters

Module ModuleLog

    Public Sub subLog(ByVal strLog As String, ByVal strObj As String, ByVal strZak As String)

        '   -----------------------------------------------
        '   Zápis do tabulky logů
        '   -----------------------------------------------

        Try

            Dim intPovolenyPocetZaznamu As Integer = 0
            Dim intPocetZaznamu As Integer = 0
            Dim intPocetSmazanych As Integer = 0
            Dim i As Integer = 1


            Dim cn As New ADODB.Connection
            Dim rsLog As New ADODB.Recordset
            Dim rsVerzeDat As New ADODB.Recordset
            Dim rsPrepinace As New ADODB.Recordset

            cn.Open(con)
            rsLog.Open("qryLogyID", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsVerzeDat.Open("tblVerzeDat", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)
            rsPrepinace.Open("tblPrepinace", cn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockOptimistic)

            '   -----------------------------------------------
            '   Výmaz záznamů překračujících povolený limit
            '   -----------------------------------------------

            intPovolenyPocetZaznamu = rsPrepinace.Fields("LogZaznam").Value

            '' Zajistíme, aby počet záznamů nepřesahoval nastavený limit.
            'Dim rsCount As ADODB.Recordset = Nothing
            'Try
            '    rsCount = cn.Execute("SELECT COUNT(*) AS C FROM tblLogy")
            '    intPocetZaznamu = CInt(rsCount.Fields("C").Value)
            'Catch
            '    intPocetZaznamu = rsLog.RecordCount
            'Finally
            '    If rsCount IsNot Nothing Then rsCount.Close()
            'End Try

            'If intPocetZaznamu > intPovolenyPocetZaznamu Then
            '    Dim toDelete As Integer = intPocetZaznamu - intPovolenyPocetZaznamu
            '    ' Získáme seznam nejstarších ID (řazeno podle Datum vzestupně) a smažeme je postupně
            '    Dim rsOld As ADODB.Recordset = Nothing
            '    Try
            '        rsOld = cn.Execute("SELECT ID FROM tblLogy ORDER BY Datum ASC")
            '        For j As Integer = 1 To toDelete
            '            If rsOld.EOF Then Exit For
            '            Dim delId = rsOld.Fields("ID").Value
            '            If Not IsDBNull(delId) Then
            '                Try
            '                    cn.Execute("DELETE FROM tblLogy WHERE ID=" & delId)
            '                Catch ex As Exception
            '                    ' ignorujeme chybu jednotlivého smazání a pokračujeme
            '                End Try
            '            End If
            '            rsOld.MoveNext()
            '        Next
            '    Finally
            '        If rsOld IsNot Nothing Then rsOld.Close()
            '    End Try
            'End If


            If Not rsLog.BOF And Not rsLog.EOF Then

                intPocetZaznamu = rsLog.RecordCount

                rsLog.MoveFirst()
                intPocetSmazanych = intPocetZaznamu - intPovolenyPocetZaznamu

                Do While i <= intPocetSmazanych
                    'MsgBox(rsLog.Fields("ID").Value)
                    rsLog.Delete()
                    rsLog.MoveNext()
                    i = i + 1
                Loop

            End If

            '   -----------------------------------------------
            '   Nový záznam
            '   -----------------------------------------------
            If Len(strLog) > 250 Then
                strLog = Left(strLog, 250)
            End If

            rsLog.AddNew()
            rsLog.Fields("Datum").Value = Now
            rsLog.Fields("logObjed").Value = strObj
            rsLog.Fields("logZakaz").Value = strZak
            rsLog.Fields("LogText").Value = strLog
            Dim nazevPocitace As String = Environment.MachineName
            rsLog.Fields("Login").Value = nazevPocitace & " (Login: " & strLogin & ")"




            ' Pokud tabulka obsahuje sloupec IDGuid, nastavíme GUID aby PK nebylo NULL a bylo unikátní
            Try
                Dim fldExists As Boolean = False
                For Each f As ADODB.Field In rsLog.Fields
                    If String.Equals(f.Name, "IDGuid", StringComparison.OrdinalIgnoreCase) Then
                        fldExists = True
                        Exit For
                    End If
                Next

                If fldExists Then
                    rsLog.Fields("IDGuid").Value = Guid.NewGuid().ToString()
                End If
            Catch
                ' ignorovat pokud kontrola selže
            End Try


            rsLog.Update()

            'Call subCopyToDiskGoogle()
            '   ----------------------------------------------------------------------------------------
            '   Zápis do tabulky tblVerzeDat, nastavení položky RevizeDat+1, nastavení položky strZmenaDat
            '   ----------------------------------------------------------------------------------------

            ' Když strObj="", jedná se o zálohování a nebude zvýšena revize dat o 1
            ' Když došlo ke změně dat, pak strZmenaDat=TRUE a pak se při ukončení provede export do kalendáře

            If Not IsDBNull(strObj) Then
                rsLog.MoveLast()
                strLog = rsLog.Fields("LogText").Value

                If Left(strLog, 5) <> "START" And Left(strLog, 5) <> "KONEC" And Left(strLog, 10) <> "Zálohování" And Left(strLog, 18) <> "AUTOMATICKÝ EXPORT" And Left(strLog, 10) <> "ZALOHA DAT" Then
                    rsVerzeDat.Fields("RevizeDat").Value = rsVerzeDat.Fields("RevizeDat").Value + 1
                    rsVerzeDat.Update()
                    strZmenaDat = True
                End If
            End If

            rsLog.Update()

            Call subCopyToDiskGoogle()

            rsLog.Close()
            rsVerzeDat.Close()
            rsPrepinace.Close()
            cn.Close()

        Catch ex As System.Exception

            MsgBox(“Zápis do tabulky logů nebyl proveden." & vbCrLf & ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    Sub subPrepocet()

        Try
            Dim cn As New ADODB.Connection
            Dim rsLog As New ADODB.Recordset
            Dim rsLogy As New ADODB.Recordset

            cn.Open(con)
            rsLog.Open("tblLog", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            rsLogy.Open("tblLogy", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)

            Dim strObjed As String = ""
            Dim strZakaz As String = ""

            Do While Not rsLog.EOF
                rsLogy.AddNew()
                rsLogy.Fields("ID").Value = rsLog.Fields("ID").Value
                rsLogy.Fields("Datum").Value = rsLog.Fields("Date").Value
                rsLogy.Fields("logObjed").Value = rsLog.Fields("logObjed").Value
                rsLogy.Fields("logZakaz").Value = rsLog.Fields("logZakaz").Value
                rsLogy.Fields("LogText").Value = rsLog.Fields("Log").Value
                rsLogy.Fields("Login").Value = rsLog.Fields("Login").Value
                rsLogy.Update()

                rsLog.MoveNext()
            Loop

            rsLog.Close()
            rsLogy.Close()
            cn.Close()

            MsgBox("Hotovo")

        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub


    Sub subNameLog(ByVal strZak As String)

        Try

            Dim strFilter As String = ""
            Dim cn As New ADODB.Connection
            Dim rsZak As New ADODB.Recordset

            If strZak = "" Or IsDBNull(strZak) Then Exit Sub

            cn.Open(con)
            rsZak.Open("tblZakaznik", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            strFilter = "ID =" & strZak
            rsZak.Filter = strFilter

            ' Příjmení
            strJmenoLog = rsZak.Fields("Prijmeni").Value
            '' První písmeno velké
            'strJmenoLog = strJmenoLog.Substring(0, 1).ToUpper() & strJmenoLog.Substring(1)

            'Jméno
            If IsDBNull(rsZak.Fields("Jmeno").Value) Then
                rsZak.Fields("Jmeno").Value = ""
                rsZak.Update()
            End If

            '' První písmeno velké
            'Dim strJmeno As String = rsZak.Fields("Jmeno").Value
            'strJmeno = strJmeno.Substring(0, 1).ToUpper() & strJmeno.Substring(1)

            'Příjmení a jméno
            If rsZak.Fields("Jmeno").Value <> "" Then
                strJmenoLog = strJmenoLog & " " & rsZak.Fields("Jmeno").Value
            End If

            rsZak.Close()
            cn.Close()

        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

        End Try

    End Sub

    'Public Sub subLog(ByVal strLog As String, ByVal strObj As String, ByVal strZak As String)

    '    '   -----------------------------------------------
    '    '   Zápis do tabulky logů
    '    '   -----------------------------------------------

    '    Try
    '        Dim bsPrepinace As New BindingSource
    '        Dim bsLogy As New BindingSource
    '        Dim bsVerzeDat As New BindingSource

    '        Dim intPovolenyPocetZaznamu As Integer = 0
    '        Dim intPocetZaznamu As Integer = 0
    '        Dim intPocetSmazanych As Integer = 0
    '        Dim i As Integer = 0


    '        ' Naplnění BindingSource pro jednotlivé tabulky
    '        NaplnBS("tblPrepinace", bsPrepinace)
    '        NaplnBS("tblVerzeDat", bsVerzeDat)
    '        NaplnBS("tblLogy", bsLogy)

    '        '   -----------------------------------------------
    '        '   Výmaz záznamů překračujících povolený limit
    '        '   -----------------------------------------------

    '        'intPovolenyPocetZaznamu = bsPrepinace.Current("LogZaznam")
    '        'If bsLogy.Count > 0 Then
    '        '    intPocetZaznamu = bsLogy.Count
    '        '    bsLogy.MoveFirst()
    '        '    intPocetSmazanych = intPocetZaznamu - intPovolenyPocetZaznamu

    '        '    Do While i < intPocetSmazanych
    '        '        bsLogy.RemoveCurrent()
    '        '        bsLogy.MoveNext()
    '        '        i = i + 1
    '        '    Loop
    '        '    bsLogy.EndEdit()
    '        'End If

    '        Dim povoleno = CInt(If(IsNumeric(bsPrepinace.Current("LogZaznam")), bsPrepinace.Current("LogZaznam"), 0))

    '        If bsLogy.Count > povoleno Then
    '            For idx = bsLogy.Count - 1 To povoleno Step -1
    '                bsLogy.Position = idx
    '                bsLogy.RemoveCurrent()
    '            Next
    '            bsLogy.EndEdit()

    '        End If

    '        '   -----------------------------------------------
    '        '   Nový záznam
    '        '   -----------------------------------------------

    '        ' Délka záznamu v logu je omezena na 250 znaků, aby nedošlo k přetečení pole LogText v tabulce tblLogy
    '        'If Len(strLog) > 250 Then
    '        '    strLog = Left(strLog, 250)
    '        'End If

    '        'bsLogy.AddNew()
    '        'bsLogy.Current("Datum") = Now
    '        'bsLogy.Current("logObjed") = strObj
    '        'bsLogy.Current("logZakaz") = strZak
    '        'bsLogy.Current("LogText") = strLog
    '        'bsLogy.Current("Login") = Environment.MachineName & " (Login: " & strLogin & ")"

    '        'bsLogy.EndEdit()



    '        Dim drv As DataRowView = DirectCast(bsLogy.AddNew(), DataRowView)
    '        drv("Datum") = Now
    '        drv("logObjed") = strObj
    '        drv("logZakaz") = strZak
    '        drv("LogText") = If(strLog.Length > 250, strLog.Substring(0, 250), strLog)
    '        drv("Login") = Environment.MachineName & " (Login: " & strLogin & ")"
    '        drv.EndEdit()


    '        '   ----------------------------------------------------------------------------------------
    '        '   Zápis do tabulky tblVerzeDat, nastavení položky RevizeDat+1, nastavení položky strZmenaDat
    '        '   ----------------------------------------------------------------------------------------

    '        ' Když strObj="", jedná se o zálohování a nebude zvýšena revize dat o 1
    '        ' Když došlo ke změně dat, pak strZmenaDat=TRUE a pak se při ukončení provede export do kalendáře

    '        If IsDBNull(strObj) Then strObj = ""

    '        bsLogy.MoveLast()

    '        strLog = bsLogy.Current("LogText")

    '        If Left(strLog, 5) <> "START" And Left(strLog, 5) <> "KONEC" And Left(strLog, 10) <> "Zálohování" And Left(strLog, 18) <> "AUTOMATICKÝ EXPORT" Then

    '            'Dim strRevizeDat As Integer = bsVerzeDat.Current("RevizeDat")
    '            'strRevizeDat = strRevizeDat + 1
    '            'bsVerzeDat.Current("RevizeDat") = strRevizeDat

    '            'bsVerzeDat.EndEdit()
    '            'strZmenaDat = True

    '            If bsVerzeDat.Current IsNot Nothing AndAlso Not IsDBNull(bsVerzeDat.Current("RevizeDat")) Then
    '                Dim rev As Integer = CInt(bsVerzeDat.Current("RevizeDat"))
    '                rev += 1
    '                bsVerzeDat.Current("RevizeDat") = rev
    '                bsVerzeDat.EndEdit()
    '            End If

    '        End If




    '        Call UlozZmenyBS("tblLogy", bsLogy)
    '        Call UlozZmenyBS("tblVerzeDat", bsVerzeDat)

    '        Threading.Thread.Sleep(300)

    '        Call subCopyToDiskGoogle()

    '    Catch ex As System.Exception

    '        MsgBox(“Zápis do tabulky logů nebyl proveden." & vbCrLf & ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)

    '    End Try

    'End Sub

    Public Function fncJmenoZakaznika(ByVal strZak As String)

        Try

            Dim strFilter As String = ""
            Dim bsZakaznik As New BindingSource

            NaplnBS("tblZakaznik", bsZakaznik)

            If String.IsNullOrEmpty(strZak) OrElse strZak = "0" Then Return String.Empty

            bsZakaznik.Filter = "ID =" & strZak

            If bsZakaznik.Count = 0 OrElse bsZakaznik.Current Is Nothing Then
                Return String.Empty
            End If

            Dim drv As DataRowView = TryCast(bsZakaznik.Current, DataRowView)
            If drv Is Nothing Then Return String.Empty

            If Not IsDBNull(drv("Prijmeni")) Then
                Dim strJmenoZakaznika As String = CStr(drv("Prijmeni"))
                If strJmenoZakaznika.Length > 0 Then
                    strJmenoZakaznika = Char.ToUpper(strJmenoZakaznika(0)) & strJmenoZakaznika.Substring(1)
                End If

                Dim strJmeno As String = If(IsDBNull(drv("Jmeno")), String.Empty, CStr(drv("Jmeno")))
                If strJmeno.Length > 0 Then
                    strJmeno = Char.ToUpper(strJmeno(0)) & strJmeno.Substring(1)
                    strJmenoZakaznika = strJmenoZakaznika & " " & strJmeno
                End If

                Return strJmenoZakaznika
            End If

            Return String.Empty

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
            Return String.Empty
        End Try

    End Function

    Public Sub SubNaplneniIDGuid()
        Try
            Dim cn As New ADODB.Connection
            Dim rsLog As New ADODB.Recordset
            cn.Open(con)
            rsLog.Open("tblLogy", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)
            Do While Not rsLog.EOF
                If IsDBNull(rsLog.Fields("IDGuid").Value) Then
                    rsLog.Fields("IDGuid").Value = Guid.NewGuid().ToString()
                    rsLog.Update()
                End If
                rsLog.MoveNext()
            Loop
            rsLog.Close()
            cn.Close()
            MsgBox("Hotovo")
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, System.Reflection.MethodBase.GetCurrentMethod.ReflectedType.Name & "_" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

End Module
