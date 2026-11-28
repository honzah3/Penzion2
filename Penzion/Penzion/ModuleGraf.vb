Module ModuleGraf

    'Private strDatumObs As String
    'Private strDateOd As String
    'Private strDateDo As String
    Private strDatumObs As Date
    Private strDateOd As Date
    Private strDateDo As Date
    Private strAM As String
    Private strPM As String
    'Private strAMButton As New Button
    'Private strPMButton As New Button


    Public Sub SubGrafLoad()

        Dim strColor As Color = Color.GreenYellow

        For i As Integer = 1 To 7

            For j As Integer = 10 To 16
                strAM = "Button" & j & i & "AM"
                strPM = "Button" & j & i & "PM"
                My.Forms.ObsazenostGraf.Panel1.Controls(strAM).BackColor = strColor
                My.Forms.ObsazenostGraf.Panel1.Controls(strPM).BackColor = strColor
                My.Forms.ObsazenostGraf.Panel1.Controls(strAM).Text = "AM"
                My.Forms.ObsazenostGraf.Panel1.Controls(strPM).Text = "PM"
            Next j

            For j As Integer = 21 To 22
                strAM = "Button" & j & i & "AM"
                strPM = "Button" & j & i & "PM"
                My.Forms.ObsazenostGraf.Panel1.Controls(strAM).BackColor = strColor
                My.Forms.ObsazenostGraf.Panel1.Controls(strPM).BackColor = strColor
                My.Forms.ObsazenostGraf.Panel1.Controls(strAM).Text = "AM"
                My.Forms.ObsazenostGraf.Panel1.Controls(strPM).Text = "PM"
            Next j

            For j As Integer = 31 To 35
                strAM = "Button" & j & i & "AM"
                strPM = "Button" & j & i & "PM"
                My.Forms.ObsazenostGraf.Panel1.Controls(strAM).BackColor = strColor
                My.Forms.ObsazenostGraf.Panel1.Controls(strPM).BackColor = strColor
                My.Forms.ObsazenostGraf.Panel1.Controls(strAM).Text = "AM"
                My.Forms.ObsazenostGraf.Panel1.Controls(strPM).Text = "PM"
            Next j
        Next i

        Call subObsazenostGraf()

    End Sub

    Public Sub SubObsazenostGraf()

        Dim cn As New ADODB.Connection
        Dim rsObsGraf As New ADODB.Recordset
        Dim strFilter As String

        Dim j As Integer

        cn.Open(con)
        rsObsGraf.Open("qryObsazenostGraf", cn, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic)


        For i As Integer = 0 To 6

            Select Case i
                Case 0
                    strDatumObs = DOd
                Case Else
                    strDatumObs = DOd.AddDays(i)
            End Select
            'strDatumObs = Format(strDatumObs, "d/MM/yyyy")

            strFilter = "DatumOd<=#" & strDatumObs & "# And " & "DatumDo>=#" & strDatumObs & "#"
            rsObsGraf.Filter = strFilter

            Do While Not rsObsGraf.BOF And Not rsObsGraf.EOF

                j = rsObsGraf.Fields("CisloPokoje").Value
                strDateOd = rsObsGraf.Fields("DatumOd").Value
                strDateDo = rsObsGraf.Fields("DatumDo").Value

                Select Case j

                    Case 10 To 16

                        strAM = "Button" & j & i + 1 & "AM"
                        strPM = "Button" & j & i + 1 & "PM"

                        If strDateOd = strDatumObs Then
                            'MsgBox("1 - Od=Obs")
                            'My.Forms.ObsazenostGraf.Panel1.Controls(strAM).BackColor = Color.GreenYellow
                            My.Forms.ObsazenostGraf.Panel1.Controls(strPM).BackColor = Color.Salmon
                        Else
                            If strDateDo = strDatumObs Then
                                'MsgBox("1 - Do=Obs")
                                My.Forms.ObsazenostGraf.Panel1.Controls(strAM).BackColor = Color.Salmon
                                'My.Forms.ObsazenostGraf.Panel1.Controls(strPM).BackColor = Color.GreenYellow
                            Else
                                'MsgBox("1")
                                My.Forms.ObsazenostGraf.Panel1.Controls(strAM).BackColor = Color.Salmon
                                My.Forms.ObsazenostGraf.Panel1.Controls(strPM).BackColor = Color.Salmon
                            End If
                        End If

                    Case 21 To 22

                        strAM = "Button" & j & i + 1 & "AM"
                        strPM = "Button" & j & i + 1 & "PM"

                        If strDateOd = strDatumObs Then
                            'My.Forms.ObsazenostGraf.Panel1.Controls(strAM).BackColor = Color.GreenYellow
                            My.Forms.ObsazenostGraf.Panel1.Controls(strPM).BackColor = Color.Salmon
                        Else
                            If strDateDo = strDatumObs Then
                                My.Forms.ObsazenostGraf.Panel1.Controls(strAM).BackColor = Color.Salmon
                                'My.Forms.ObsazenostGraf.Panel1.Controls(strPM).BackColor = Color.GreenYellow
                            Else
                                My.Forms.ObsazenostGraf.Panel1.Controls(strAM).BackColor = Color.Salmon
                                My.Forms.ObsazenostGraf.Panel1.Controls(strPM).BackColor = Color.Salmon
                            End If
                        End If


                    Case 31 To 35

                        strAM = "Button" & j & i + 1 & "AM"
                        strPM = "Button" & j & i + 1 & "PM"


                        If strDateOd = strDatumObs Then
                            'MsgBox("3 - Od=Obs")
                            'My.Forms.ObsazenostGraf.Panel1.Controls(strAM).BackColor = Color.GreenYellow
                            My.Forms.ObsazenostGraf.Panel1.Controls(strPM).BackColor = Color.Salmon
                        Else

                            If strDateDo = strDatumObs Then
                                'MsgBox("3 - Do=Obs")
                                My.Forms.ObsazenostGraf.Panel1.Controls(strAM).BackColor = Color.Salmon
                                'My.Forms.ObsazenostGraf.Panel1.Controls(strPM).BackColor = Color.GreenYellow
                            Else
                                'MsgBox("3")
                                My.Forms.ObsazenostGraf.Panel1.Controls(strAM).BackColor = Color.Salmon
                                My.Forms.ObsazenostGraf.Panel1.Controls(strPM).BackColor = Color.Salmon
                            End If
                        End If

                End Select


                rsObsGraf.MoveNext()
            Loop

        Next i

        rsObsGraf.Close()
        cn.Close()


    End Sub

    Public Sub SubControls()

        Dim X As Integer = 0
        Dim Y As Integer = 0
        Dim XProPokoj As Integer = 0
        Dim strLabel As String = ""
        Dim strPokoj As String = ""
        Dim i As Integer = 0        ' čísla pokojů
        Dim j As Integer = 0        ' čísla dnů v týdnu

        Dim SirkaPanelu As Integer = My.Forms.ObsazenostGraf.Panel1.Width
        Dim VyskaPanelu As Integer = My.Forms.ObsazenostGraf.Panel1.Height
        Dim PomerSirky As Single = 0
        Dim PomerSirkyProPokoj As Single = 0
        Dim PomerVysky As Single = 0
        Dim RadkovaniSvisle As Single = 0
        Dim MezeraSvisle As Single = 0
        Dim MezeraVodorovne As Single = 0
        Dim MezeraAMPM As Single = 0

        ' Čísla pokojů a Vybavení pokojů
        PomerSirky = 14
        PomerVysky = 5.029
        PomerSirkyProPokoj = 1.21
        RadkovaniSvisle = 0.05
        MezeraSvisle = 0.06

        X = SirkaPanelu / PomerSirky
        XProPokoj = SirkaPanelu / PomerSirkyProPokoj
        Y = (VyskaPanelu / PomerVysky) - (VyskaPanelu * RadkovaniSvisle)
        For i = 10 To 16
            Y = Y + (VyskaPanelu * RadkovaniSvisle)
            strLabel = "Label" & i
            strPokoj = "Pokoj" & i
            My.Forms.ObsazenostGraf.Panel1.Controls(strLabel).Location = New Point(X, Y)
            My.Forms.ObsazenostGraf.Panel1.Controls(strPokoj).Location = New Point(XProPokoj, Y)
        Next i

        X = SirkaPanelu / PomerSirky
        Y = Y + (VyskaPanelu * MezeraSvisle) - (VyskaPanelu * RadkovaniSvisle)
        For i = 21 To 22
            Y = Y + (VyskaPanelu * RadkovaniSvisle)
            strLabel = "Label" & i
            My.Forms.ObsazenostGraf.Panel1.Controls(strLabel).Location = New Point(X, Y)
            My.Forms.ObsazenostGraf.Panel1.Controls(strPokoj).Location = New Point(XProPokoj, Y)
        Next i

        X = SirkaPanelu / PomerSirky
        Y = Y + (VyskaPanelu * MezeraSvisle) - (VyskaPanelu * RadkovaniSvisle)
        For i = 31 To 35
            Y = Y + (VyskaPanelu * RadkovaniSvisle)
            strLabel = "Label" & i
            My.Forms.ObsazenostGraf.Panel1.Controls(strLabel).Location = New Point(X, Y)
            My.Forms.ObsazenostGraf.Panel1.Controls(strPokoj).Location = New Point(XProPokoj, Y)
        Next i

        ' Buttons
        PomerSirky = 9.206
        PomerVysky = 5.176
        MezeraAMPM = 0.036
        MezeraVodorovne = 0.031
        RadkovaniSvisle = 0.05
        MezeraSvisle = 0.01

        X = (SirkaPanelu / PomerSirky) - (SirkaPanelu * MezeraAMPM)
        Y = (VyskaPanelu / PomerVysky)

        For i = 10 To 16
            For j = 1 To 7
                X = X + (SirkaPanelu * MezeraAMPM)
                strLabel = "Button" & i & j & "AM"
                My.Forms.ObsazenostGraf.Panel1.Controls(strLabel).Location = New Point(X, Y)
                X = X + (SirkaPanelu * MezeraAMPM)
                strLabel = "Button" & i & j & "PM"
                My.Forms.ObsazenostGraf.Panel1.Controls(strLabel).Location = New Point(X, Y)

                X = X + (SirkaPanelu * MezeraVodorovne)

            Next j
            X = (SirkaPanelu / PomerSirky) - (SirkaPanelu * MezeraAMPM)
            Y = Y + (VyskaPanelu * RadkovaniSvisle)
        Next i

        X = (SirkaPanelu / PomerSirky) - (SirkaPanelu * MezeraAMPM)
        Y = Y + (VyskaPanelu * MezeraSvisle)

        For i = 21 To 22
            For j = 1 To 7
                X = X + (SirkaPanelu * MezeraAMPM)
                strLabel = "Button" & i & j & "AM"
                My.Forms.ObsazenostGraf.Panel1.Controls(strLabel).Location = New Point(X, Y)
                X = X + (SirkaPanelu * MezeraAMPM)
                strLabel = "Button" & i & j & "PM"
                My.Forms.ObsazenostGraf.Panel1.Controls(strLabel).Location = New Point(X, Y)

                X = X + (SirkaPanelu * MezeraVodorovne)

            Next j
            X = (SirkaPanelu / PomerSirky) - (SirkaPanelu * MezeraAMPM)
            Y = Y + (VyskaPanelu * RadkovaniSvisle)
        Next i

        X = (SirkaPanelu / PomerSirky) - (SirkaPanelu * MezeraAMPM)
        Y = Y + (VyskaPanelu * MezeraSvisle)

        For i = 31 To 35
            For j = 1 To 7
                X = X + (SirkaPanelu * MezeraAMPM)
                strLabel = "Button" & i & j & "AM"
                My.Forms.ObsazenostGraf.Panel1.Controls(strLabel).Location = New Point(X, Y)
                X = X + (SirkaPanelu * MezeraAMPM)
                strLabel = "Button" & i & j & "PM"
                My.Forms.ObsazenostGraf.Panel1.Controls(strLabel).Location = New Point(X, Y)

                X = X + (SirkaPanelu * MezeraVodorovne)

            Next j
            X = (SirkaPanelu / PomerSirky) - (SirkaPanelu * MezeraAMPM)
            Y = Y + (VyskaPanelu * RadkovaniSvisle)
        Next i




    End Sub

End Module
