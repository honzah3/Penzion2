Imports System.Windows.Forms
Imports System.Drawing

Module ModFont

    ' Pokud True, vynechaný prvek i jeho potomci NEBUDETĚ změněni.
    Private skipSubtree As Boolean = True
    Public ff As FontFamily

    ' Zavolat před ApplyFontToForm(frm, newFont)
    Public Sub MakeExcludedControlsExplicit(root As Control)

        ' Vynechání když je Tag = NoScale

        If root Is Nothing Then Return

        If root.Tag IsNot Nothing AndAlso root.Tag.ToString() = "NoScale" Then
            ' vytvoříme nový Font (stejný), aby už kontrola dědičně nereagovala na změnu rodiče
            root.Font = New Font(root.Font.FontFamily, root.Font.Size, root.Font.Style)
        End If

        For Each c As Control In root.Controls
            MakeExcludedControlsExplicit(c)
        Next
    End Sub

    Private Function IsExcluded(ctrl As Control) As Boolean
        If ctrl Is Nothing Then Return False
        If ctrl.Tag IsNot Nothing AndAlso ctrl.Tag.ToString() = "NoScale" Then Return True
        'If ctrl.Name Like "*LabelZavazneObjednano*" Or ctrl.Name Like "*LabelZruseno*" Or ctrl.Name Like "*Labelzaplaceno*" Then
        '    Return True
        'End If
        Return False
    End Function

    Public Sub ApplyFontToControl(ctrl As Control, f As Font)
        If ctrl Is Nothing Then Return

        ' Pokud je kontrola vynechaná -> nepřepisovat její Font.
        Dim excluded As Boolean = IsExcluded(ctrl)
        If Not excluded Then
            ctrl.Font = f
        End If

        ' Specifická ošetření pro DataGridView
        Dim dgv As DataGridView = TryCast(ctrl, DataGridView)
        If dgv IsNot Nothing Then
            dgv.DefaultCellStyle.Font = f
            dgv.ColumnHeadersDefaultCellStyle.Font = f
            dgv.RowHeadersDefaultCellStyle.Font = f
            dgv.AlternatingRowsDefaultCellStyle.Font = f

            For Each col As DataGridViewColumn In dgv.Columns
                If col IsNot Nothing Then
                    If col.DefaultCellStyle Is Nothing Then col.DefaultCellStyle = New DataGridViewCellStyle()
                    col.DefaultCellStyle.Font = f
                End If
            Next
        End If

        ' ToolStrip / MenuStrip / StatusStrip (a jejich položky)
        Dim ts As ToolStrip = TryCast(ctrl, ToolStrip)
        If ts IsNot Nothing Then
            If Not excluded Then ts.Font = f
            For Each item As ToolStripItem In ts.Items
                item.Font = f
                Dim menuItem As ToolStripMenuItem = TryCast(item, ToolStripMenuItem)
                If menuItem IsNot Nothing Then SetMenuItemFontRecursive(menuItem, f)
            Next
        End If

        ' ContextMenuStrip
        Dim cms As ContextMenuStrip = TryCast(ctrl, ContextMenuStrip)
        If cms IsNot Nothing Then
            If Not excluded Then cms.Font = f
            For Each item As ToolStripItem In cms.Items
                item.Font = f
                Dim menuItem As ToolStripMenuItem = TryCast(item, ToolStripMenuItem)
                If menuItem IsNot Nothing Then SetMenuItemFontRecursive(menuItem, f)
            Next
        End If

        ' Rekurzivně na podřízené kontrolky
        For Each c As Control In ctrl.Controls
            If excluded AndAlso skipSubtree Then
                ' přeskočíme i potomky
                Continue For
            End If
            ' pokud je rodič vynechaný, ale skipSubtree = False, potomky stále zpracujeme
            ApplyFontToControl(c, f)
        Next
    End Sub

    Private Sub SetMenuItemFontRecursive(menuItem As ToolStripMenuItem, f As Font)
        menuItem.Font = f
        For Each subItem As ToolStripItem In menuItem.DropDownItems
            subItem.Font = f
            Dim subMenu As ToolStripMenuItem = TryCast(subItem, ToolStripMenuItem)
            If subMenu IsNot Nothing Then SetMenuItemFontRecursive(subMenu, f)
        Next
    End Sub

    Public Sub ApplyFontToForm(frm As Form, f As Font, Optional preserveFormState As Boolean = True)

        ' Změna velikosti písma

        If frm Is Nothing Then Return

        Dim origWindowState As FormWindowState = frm.WindowState
        Dim origStartPos As FormStartPosition = frm.StartPosition
        Dim origLocation As Point = frm.Location
        Dim origSize As Size = frm.Size
        Dim origAutoScale As AutoScaleMode = frm.AutoScaleMode

        Try
            frm.SuspendLayout()

            If preserveFormState Then
                If origWindowState <> FormWindowState.Normal Then frm.WindowState = FormWindowState.Normal
                frm.StartPosition = FormStartPosition.Manual
                frm.AutoScaleMode = AutoScaleMode.None
            End If

            ' NEMĚŇTE frm.Font: místo toho explicitně nastavíme fonty jen na kontrolách, které nejsou vynechané.
            For Each c As Control In frm.Controls
                ApplyFontToControl(c, f)
            Next

            frm.PerformLayout()
            frm.Invalidate()

        Finally
            If preserveFormState Then
                frm.AutoScaleMode = origAutoScale
                frm.StartPosition = origStartPos
                frm.Location = origLocation
                frm.Size = origSize
                frm.WindowState = origWindowState
            End If
            frm.ResumeLayout()
        End Try
    End Sub

    Public Sub ApplyFontToOpenForms(f As Font)
        For Each frm As Form In Application.OpenForms
            ApplyFontToForm(frm, f)
        Next
    End Sub


    Public Sub ZmenLabel(form As Form, newSize As Single)

        ' Kontrola pravého okraje Labelu a jeho stabilizace

        For Each ctrl As Control In form.Controls
            Dim lbl As Label
            If ctrl.Tag IsNot Nothing AndAlso ctrl.Tag.ToString() = "NoScale" Then

                ' nic

            Else

                If TypeOf ctrl Is Label Then

                    lbl = DirectCast(ctrl, Label)
                    Dim pravyOkraj As Integer = lbl.Right

                    lbl.Font = New Font(lbl.Font.FontFamily, newSize, lbl.Font.Style)
                    lbl.AutoSize = True

                    lbl.Left = pravyOkraj - lbl.Width
                End If
            End If
        Next

    End Sub


    'Public Sub ZmenFontyRekurzivne(parent As Control, newSize As Single)

    '    For Each ctrl As Control In parent.Controls

    '        If TypeOf ctrl Is Label Then

    '            Dim lbl As Label = DirectCast(ctrl, Label)

    '            ' Zapamatuj pravý okraj
    '            Dim pravyOkraj As Integer = lbl.Left + lbl.Width

    '            ' Změň font
    '            lbl.AutoSize = False
    '            lbl.Font = New Font(lbl.Font.FontFamily, newSize, lbl.Font.Style)

    '            ' Přepočítej velikost
    '            Dim newSizeLabel As Size = lbl.PreferredSize
    '            lbl.Size = newSizeLabel

    '            ' Posuň doleva tak, aby pravý okraj zůstal stejný
    '            lbl.Left = pravyOkraj - lbl.Width

    '            lbl.AutoSize = True

    '        End If

    '        If ctrl.HasChildren Then
    '            ZmenFontyRekurzivne(ctrl, newSize)
    '        End If

    '    Next

    'End Sub

    Public Function CreateFontSafely(familyName As String, size As Single, Optional style As FontStyle = FontStyle.Regular) As Font

        ' Kontrola zda existuje vybraný typ písma

        ' Ošetření když strPismo=0
        If size = 0 Then size = 8

        If String.IsNullOrWhiteSpace(familyName) Then
            Return New Font(SystemFonts.DefaultFont.FontFamily, size, style)
        End If

        Try

            'Dim ff As New FontFamily(familyName)
            ff = New FontFamily(familyName)

            ' Zkontrolujeme, zda je dostupný požadovaný styl
            If ff.IsStyleAvailable(style) Then
                Return New Font(ff, size, style)
                My.Forms.Prepinace.TextBoxTypPisma.Text = ff.ToString
            End If

            ' Pokud požadovaný styl není dostupný, použijeme Regular
            If ff.IsStyleAvailable(FontStyle.Regular) Then
                Return New Font(ff, size, FontStyle.Regular)
            End If

        Catch ex As Exception
            ' pokud FontFamily selže (nenalezen), přejdeme na fallback níže
            ' fallback na systémový font
            MsgBox("Font " & familyName & " není k dispozici", MsgBoxStyle.Critical, "Systémová zpráva")
            My.Forms.Prepinace.TextBoxTypPisma.Text = SystemFonts.DefaultFont.FontFamily.Name
            Return New Font(SystemFonts.DefaultFont.FontFamily, size, style)

        End Try

        '' fallback na systémový font
        'Return New Font(SystemFonts.DefaultFont.FontFamily, size, style)

    End Function

    'Public Sub ListInstalledFontNames()
    '    Dim col As New InstalledFontCollection()
    '    For Each ff As FontFamily In col.Families
    '        Debug.WriteLine(ff.Name)
    '    Next
    'End Sub




End Module
