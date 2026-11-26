<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UbytovaciKnihaVyber
    Inherits System.Windows.Forms.Form

    'Formulář přepisuje metodu Dispose, aby vyčistil seznam součástí.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Vyžadováno Návrhářem Windows Form
    Private components As System.ComponentModel.IContainer

    'POZNÁMKA: Následující procedura je vyžadována Návrhářem Windows Form
    'Může být upraveno pomocí Návrháře Windows Form.  
    'Neupravovat pomocí editoru kódu
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim PrijmeniLabel As System.Windows.Forms.Label
        Dim JmenoLabel As System.Windows.Forms.Label
        Dim CisloOPLabel As System.Windows.Forms.Label
        Dim UliceLabel As System.Windows.Forms.Label
        Dim PSCLabel As System.Windows.Forms.Label
        Dim ID_ZemeLabel As System.Windows.Forms.Label
        Dim DatumNarozeniLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UbytovaciKnihaVyber))
        Dim ID_ZakaznikLabel As System.Windows.Forms.Label
        Me.TblUbytovaciKnihaBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.TblUbytovaciKnihaBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataPenzionDataSet = New WindowsApplication1.DataPenzionDataSet()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorDeleteItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.TblUbytovaciKnihaBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.PrijmeniTextBox = New System.Windows.Forms.TextBox()
        Me.JmenoTextBox = New System.Windows.Forms.TextBox()
        Me.CisloOPTextBox = New System.Windows.Forms.TextBox()
        Me.UliceTextBox = New System.Windows.Forms.TextBox()
        Me.PSCTextBox = New System.Windows.Forms.TextBox()
        Me.MestoTextBox = New System.Windows.Forms.TextBox()
        Me.ButtonOK = New System.Windows.Forms.Button()
        Me.ButtonZrus = New System.Windows.Forms.Button()
        Me.ID_ZemeTextBox = New System.Windows.Forms.TextBox()
        Me.TblUbytovaciKnihaTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblUbytovaciKnihaTableAdapter()
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
        Me.DatumNarozeniTextBox = New System.Windows.Forms.TextBox()
        Me.ID_ZakaznikTextBox = New System.Windows.Forms.TextBox()
        PrijmeniLabel = New System.Windows.Forms.Label()
        JmenoLabel = New System.Windows.Forms.Label()
        CisloOPLabel = New System.Windows.Forms.Label()
        UliceLabel = New System.Windows.Forms.Label()
        PSCLabel = New System.Windows.Forms.Label()
        ID_ZemeLabel = New System.Windows.Forms.Label()
        DatumNarozeniLabel = New System.Windows.Forms.Label()
        ID_ZakaznikLabel = New System.Windows.Forms.Label()
        CType(Me.TblUbytovaciKnihaBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblUbytovaciKnihaBindingNavigator.SuspendLayout()
        CType(Me.TblUbytovaciKnihaBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PrijmeniLabel
        '
        PrijmeniLabel.AutoSize = True
        PrijmeniLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        PrijmeniLabel.Location = New System.Drawing.Point(89, 101)
        PrijmeniLabel.Name = "PrijmeniLabel"
        PrijmeniLabel.Size = New System.Drawing.Size(87, 25)
        PrijmeniLabel.TabIndex = 1
        PrijmeniLabel.Text = "Příjmení:"
        '
        'JmenoLabel
        '
        JmenoLabel.AutoSize = True
        JmenoLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        JmenoLabel.Location = New System.Drawing.Point(435, 99)
        JmenoLabel.Name = "JmenoLabel"
        JmenoLabel.Size = New System.Drawing.Size(78, 25)
        JmenoLabel.TabIndex = 3
        JmenoLabel.Text = "Jméno:"
        '
        'CisloOPLabel
        '
        CisloOPLabel.AutoSize = True
        CisloOPLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        CisloOPLabel.Location = New System.Drawing.Point(83, 145)
        CisloOPLabel.Name = "CisloOPLabel"
        CisloOPLabel.Size = New System.Drawing.Size(96, 25)
        CisloOPLabel.TabIndex = 5
        CisloOPLabel.Text = "Číslo OP:"
        '
        'UliceLabel
        '
        UliceLabel.AutoSize = True
        UliceLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        UliceLabel.Location = New System.Drawing.Point(114, 225)
        UliceLabel.Name = "UliceLabel"
        UliceLabel.Size = New System.Drawing.Size(61, 25)
        UliceLabel.TabIndex = 7
        UliceLabel.Text = "Ulice:"
        '
        'PSCLabel
        '
        PSCLabel.AutoSize = True
        PSCLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        PSCLabel.Location = New System.Drawing.Point(55, 267)
        PSCLabel.Name = "PSCLabel"
        PSCLabel.Size = New System.Drawing.Size(123, 25)
        PSCLabel.TabIndex = 9
        PSCLabel.Text = "PSČ, město:"
        '
        'ID_ZemeLabel
        '
        ID_ZemeLabel.AutoSize = True
        ID_ZemeLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ID_ZemeLabel.Location = New System.Drawing.Point(84, 308)
        ID_ZemeLabel.Name = "ID_ZemeLabel"
        ID_ZemeLabel.Size = New System.Drawing.Size(92, 25)
        ID_ZemeLabel.TabIndex = 14
        ID_ZemeLabel.Text = "ID Země:"
        '
        'DatumNarozeniLabel
        '
        DatumNarozeniLabel.AutoSize = True
        DatumNarozeniLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DatumNarozeniLabel.Location = New System.Drawing.Point(21, 187)
        DatumNarozeniLabel.Name = "DatumNarozeniLabel"
        DatumNarozeniLabel.Size = New System.Drawing.Size(155, 25)
        DatumNarozeniLabel.TabIndex = 16
        DatumNarozeniLabel.Text = "Datum narození:"
        '
        'TblUbytovaciKnihaBindingNavigator
        '
        Me.TblUbytovaciKnihaBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.TblUbytovaciKnihaBindingNavigator.BindingSource = Me.TblUbytovaciKnihaBindingSource
        Me.TblUbytovaciKnihaBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TblUbytovaciKnihaBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.TblUbytovaciKnihaBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.TblUbytovaciKnihaBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.TblUbytovaciKnihaBindingNavigatorSaveItem})
        Me.TblUbytovaciKnihaBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TblUbytovaciKnihaBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TblUbytovaciKnihaBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TblUbytovaciKnihaBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TblUbytovaciKnihaBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TblUbytovaciKnihaBindingNavigator.Name = "TblUbytovaciKnihaBindingNavigator"
        Me.TblUbytovaciKnihaBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.TblUbytovaciKnihaBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TblUbytovaciKnihaBindingNavigator.Size = New System.Drawing.Size(796, 40)
        Me.TblUbytovaciKnihaBindingNavigator.TabIndex = 0
        Me.TblUbytovaciKnihaBindingNavigator.Text = "BindingNavigator1"
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(34, 35)
        Me.BindingNavigatorAddNewItem.Text = "Přidat nový"
        Me.BindingNavigatorAddNewItem.Visible = False
        '
        'TblUbytovaciKnihaBindingSource
        '
        Me.TblUbytovaciKnihaBindingSource.DataMember = "tblUbytovaciKniha"
        Me.TblUbytovaciKnihaBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'DataPenzionDataSet
        '
        Me.DataPenzionDataSet.DataSetName = "DataPenzionDataSet"
        Me.DataPenzionDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(62, 35)
        Me.BindingNavigatorCountItem.Text = "z {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Celkový počet položek"
        '
        'BindingNavigatorDeleteItem
        '
        Me.BindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorDeleteItem.Image = CType(resources.GetObject("BindingNavigatorDeleteItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorDeleteItem.Name = "BindingNavigatorDeleteItem"
        Me.BindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorDeleteItem.Size = New System.Drawing.Size(34, 35)
        Me.BindingNavigatorDeleteItem.Text = "Odstranit"
        Me.BindingNavigatorDeleteItem.Visible = False
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(34, 35)
        Me.BindingNavigatorMoveFirstItem.Text = "Přesunout na první"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(34, 35)
        Me.BindingNavigatorMovePreviousItem.Text = "Přesunout na předchozí"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 40)
        '
        'BindingNavigatorPositionItem
        '
        Me.BindingNavigatorPositionItem.AccessibleName = "Umístění"
        Me.BindingNavigatorPositionItem.AutoSize = False
        Me.BindingNavigatorPositionItem.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(50, 31)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.ToolTipText = "Aktuální pozice"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator1"
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 40)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(34, 35)
        Me.BindingNavigatorMoveNextItem.Text = "Přesunout na další"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(34, 35)
        Me.BindingNavigatorMoveLastItem.Text = "Přesunout na poslední"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 40)
        '
        'TblUbytovaciKnihaBindingNavigatorSaveItem
        '
        Me.TblUbytovaciKnihaBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TblUbytovaciKnihaBindingNavigatorSaveItem.Image = CType(resources.GetObject("TblUbytovaciKnihaBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TblUbytovaciKnihaBindingNavigatorSaveItem.Name = "TblUbytovaciKnihaBindingNavigatorSaveItem"
        Me.TblUbytovaciKnihaBindingNavigatorSaveItem.Size = New System.Drawing.Size(34, 35)
        Me.TblUbytovaciKnihaBindingNavigatorSaveItem.Text = "Uložit data"
        Me.TblUbytovaciKnihaBindingNavigatorSaveItem.Visible = False
        '
        'PrijmeniTextBox
        '
        Me.PrijmeniTextBox.BackColor = System.Drawing.Color.White
        Me.PrijmeniTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblUbytovaciKnihaBindingSource, "Prijmeni", True))
        Me.PrijmeniTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.PrijmeniTextBox.Location = New System.Drawing.Point(183, 96)
        Me.PrijmeniTextBox.Name = "PrijmeniTextBox"
        Me.PrijmeniTextBox.ReadOnly = True
        Me.PrijmeniTextBox.Size = New System.Drawing.Size(230, 30)
        Me.PrijmeniTextBox.TabIndex = 2
        '
        'JmenoTextBox
        '
        Me.JmenoTextBox.BackColor = System.Drawing.Color.White
        Me.JmenoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblUbytovaciKnihaBindingSource, "Jmeno", True))
        Me.JmenoTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.JmenoTextBox.Location = New System.Drawing.Point(517, 96)
        Me.JmenoTextBox.Name = "JmenoTextBox"
        Me.JmenoTextBox.ReadOnly = True
        Me.JmenoTextBox.Size = New System.Drawing.Size(230, 30)
        Me.JmenoTextBox.TabIndex = 4
        '
        'CisloOPTextBox
        '
        Me.CisloOPTextBox.BackColor = System.Drawing.Color.White
        Me.CisloOPTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblUbytovaciKnihaBindingSource, "CisloOP", True))
        Me.CisloOPTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CisloOPTextBox.Location = New System.Drawing.Point(183, 141)
        Me.CisloOPTextBox.Name = "CisloOPTextBox"
        Me.CisloOPTextBox.ReadOnly = True
        Me.CisloOPTextBox.Size = New System.Drawing.Size(230, 30)
        Me.CisloOPTextBox.TabIndex = 6
        '
        'UliceTextBox
        '
        Me.UliceTextBox.BackColor = System.Drawing.Color.White
        Me.UliceTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblUbytovaciKnihaBindingSource, "Ulice", True))
        Me.UliceTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.UliceTextBox.Location = New System.Drawing.Point(183, 221)
        Me.UliceTextBox.Name = "UliceTextBox"
        Me.UliceTextBox.ReadOnly = True
        Me.UliceTextBox.Size = New System.Drawing.Size(230, 30)
        Me.UliceTextBox.TabIndex = 8
        '
        'PSCTextBox
        '
        Me.PSCTextBox.BackColor = System.Drawing.Color.White
        Me.PSCTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblUbytovaciKnihaBindingSource, "PSC", True))
        Me.PSCTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.PSCTextBox.Location = New System.Drawing.Point(183, 262)
        Me.PSCTextBox.Name = "PSCTextBox"
        Me.PSCTextBox.ReadOnly = True
        Me.PSCTextBox.Size = New System.Drawing.Size(68, 30)
        Me.PSCTextBox.TabIndex = 10
        '
        'MestoTextBox
        '
        Me.MestoTextBox.BackColor = System.Drawing.Color.White
        Me.MestoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblUbytovaciKnihaBindingSource, "Mesto", True))
        Me.MestoTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.MestoTextBox.Location = New System.Drawing.Point(258, 262)
        Me.MestoTextBox.Name = "MestoTextBox"
        Me.MestoTextBox.ReadOnly = True
        Me.MestoTextBox.Size = New System.Drawing.Size(474, 30)
        Me.MestoTextBox.TabIndex = 12
        '
        'ButtonOK
        '
        Me.ButtonOK.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonOK.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonOK.Location = New System.Drawing.Point(195, 355)
        Me.ButtonOK.Name = "ButtonOK"
        Me.ButtonOK.Size = New System.Drawing.Size(165, 92)
        Me.ButtonOK.TabIndex = 13
        Me.ButtonOK.Text = "OK (F2)"
        Me.ButtonOK.UseVisualStyleBackColor = False
        '
        'ButtonZrus
        '
        Me.ButtonZrus.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonZrus.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonZrus.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonZrus.Location = New System.Drawing.Point(436, 355)
        Me.ButtonZrus.Name = "ButtonZrus"
        Me.ButtonZrus.Size = New System.Drawing.Size(165, 92)
        Me.ButtonZrus.TabIndex = 14
        Me.ButtonZrus.Text = "Zrušit (ESC)"
        Me.ButtonZrus.UseVisualStyleBackColor = False
        '
        'ID_ZemeTextBox
        '
        Me.ID_ZemeTextBox.BackColor = System.Drawing.Color.White
        Me.ID_ZemeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblUbytovaciKnihaBindingSource, "ID_Zeme", True))
        Me.ID_ZemeTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ID_ZemeTextBox.Location = New System.Drawing.Point(183, 304)
        Me.ID_ZemeTextBox.Name = "ID_ZemeTextBox"
        Me.ID_ZemeTextBox.ReadOnly = True
        Me.ID_ZemeTextBox.Size = New System.Drawing.Size(100, 30)
        Me.ID_ZemeTextBox.TabIndex = 15
        '
        'TblUbytovaciKnihaTableAdapter
        '
        Me.TblUbytovaciKnihaTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.MSysCompactErrorTableAdapter = Nothing
        Me.TableAdapterManager.regBudovyTableAdapter = Nothing
        Me.TableAdapterManager.regCenikSluzbyTableAdapter = Nothing
        Me.TableAdapterManager.regCenikStravovaniTableAdapter = Nothing
        Me.TableAdapterManager.regCenikUbytovaniCelaBudovaTableAdapter = Nothing
        Me.TableAdapterManager.regCenikyJednotnaCenaTableAdapter = Nothing
        Me.TableAdapterManager.regCenikyUbytovaniTableAdapter = Nothing
        Me.TableAdapterManager.regKomunikaceTableAdapter = Nothing
        Me.TableAdapterManager.regPlacenoKomuTableAdapter = Nothing
        Me.TableAdapterManager.regPokojeTableAdapter = Nothing
        Me.TableAdapterManager.regPravaTableAdapter = Nothing
        Me.TableAdapterManager.regPredvolbyTableAdapter = Nothing
        Me.TableAdapterManager.regTypPokojeTableAdapter = Nothing
        Me.TableAdapterManager.regZakaznikKategorieTableAdapter = Nothing
        Me.TableAdapterManager.regZemeTableAdapter = Nothing
        Me.TableAdapterManager.regZpusobUhradyTableAdapter = Nothing
        Me.TableAdapterManager.tblAdminTableAdapter = Nothing
        Me.TableAdapterManager.tblIdentifikaceTableAdapter = Nothing
        Me.TableAdapterManager.tblKonstantyTableAdapter = Nothing
        Me.TableAdapterManager.tblKontrolaDatTableAdapter = Nothing
        Me.TableAdapterManager.tblKontrolaPokojuTableAdapter = Nothing
        Me.TableAdapterManager.tblLogyTableAdapter = Nothing
        Me.TableAdapterManager.tblMailSMTPTableAdapter = Nothing
        Me.TableAdapterManager.tblMailTableAdapter = Nothing
        Me.TableAdapterManager.tblObjednavkaTableAdapter = Nothing
        Me.TableAdapterManager.tblObjednavkyZdrojePocetTableAdapter = Nothing
        Me.TableAdapterManager.tblObsazenostTableAdapter = Nothing
        Me.TableAdapterManager.tblPlatbyPokojeTableAdapter = Nothing
        Me.TableAdapterManager.tblPlatbyTableAdapter = Nothing
        Me.TableAdapterManager.tblPlatbyZaUbytovaniSouhrnTableAdapter = Nothing
        Me.TableAdapterManager.tblPlatbyZaUbytovaniTableAdapter = Nothing
        Me.TableAdapterManager.tblPomocnaTableAdapter = Nothing
        Me.TableAdapterManager.tblPorovnaniTableAdapter = Nothing
        Me.TableAdapterManager.tblPrehledObjednavekPodrobneTableAdapter = Nothing
        Me.TableAdapterManager.tblPrepinaceTableAdapter = Nothing
        Me.TableAdapterManager.tblProtokolNKTableAdapter = Nothing
        Me.TableAdapterManager.tblProtokolZmenTableAdapter = Nothing
        Me.TableAdapterManager.tblPSCTableAdapter = Nothing
        Me.TableAdapterManager.tblStatistikaSumaTableAdapter = Nothing
        Me.TableAdapterManager.tblStatistikaTableAdapter = Nothing
        Me.TableAdapterManager.tblTrzbyPrehledTableAdapter = Nothing
        Me.TableAdapterManager.tblUbytovaciKapacitaTableAdapter = Nothing
        Me.TableAdapterManager.tblUbytovaciKnihaKontrolaTableAdapter = Nothing
        Me.TableAdapterManager.tblUbytovaciKnihaTableAdapter = Me.TblUbytovaciKnihaTableAdapter
        Me.TableAdapterManager.tblVerzeDatTableAdapter = Nothing
        Me.TableAdapterManager.tblZakaznikTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'DatumNarozeniTextBox
        '
        Me.DatumNarozeniTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblUbytovaciKnihaBindingSource, "DatumNarozeni", True))
        Me.DatumNarozeniTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DatumNarozeniTextBox.Location = New System.Drawing.Point(183, 182)
        Me.DatumNarozeniTextBox.Name = "DatumNarozeniTextBox"
        Me.DatumNarozeniTextBox.Size = New System.Drawing.Size(230, 30)
        Me.DatumNarozeniTextBox.TabIndex = 17
        '
        'ID_ZakaznikLabel
        '
        ID_ZakaznikLabel.AutoSize = True
        ID_ZakaznikLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ID_ZakaznikLabel.ForeColor = System.Drawing.SystemColors.ControlDarkDark
        ID_ZakaznikLabel.Location = New System.Drawing.Point(56, 57)
        ID_ZakaznikLabel.Name = "ID_ZakaznikLabel"
        ID_ZakaznikLabel.Size = New System.Drawing.Size(121, 25)
        ID_ZakaznikLabel.TabIndex = 18
        ID_ZakaznikLabel.Text = "ID Zakaznik:"
        '
        'ID_ZakaznikTextBox
        '
        Me.ID_ZakaznikTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblUbytovaciKnihaBindingSource, "ID_Zakaznik", True))
        Me.ID_ZakaznikTextBox.Enabled = False
        Me.ID_ZakaznikTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ID_ZakaznikTextBox.Location = New System.Drawing.Point(183, 54)
        Me.ID_ZakaznikTextBox.Name = "ID_ZakaznikTextBox"
        Me.ID_ZakaznikTextBox.ReadOnly = True
        Me.ID_ZakaznikTextBox.Size = New System.Drawing.Size(100, 30)
        Me.ID_ZakaznikTextBox.TabIndex = 19
        '
        'UbytovaciKnihaVyber
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonZrus
        Me.ClientSize = New System.Drawing.Size(796, 467)
        Me.Controls.Add(ID_ZakaznikLabel)
        Me.Controls.Add(Me.ID_ZakaznikTextBox)
        Me.Controls.Add(DatumNarozeniLabel)
        Me.Controls.Add(Me.DatumNarozeniTextBox)
        Me.Controls.Add(ID_ZemeLabel)
        Me.Controls.Add(Me.ID_ZemeTextBox)
        Me.Controls.Add(Me.ButtonZrus)
        Me.Controls.Add(Me.ButtonOK)
        Me.Controls.Add(Me.MestoTextBox)
        Me.Controls.Add(PSCLabel)
        Me.Controls.Add(Me.PSCTextBox)
        Me.Controls.Add(UliceLabel)
        Me.Controls.Add(Me.UliceTextBox)
        Me.Controls.Add(CisloOPLabel)
        Me.Controls.Add(Me.CisloOPTextBox)
        Me.Controls.Add(JmenoLabel)
        Me.Controls.Add(Me.JmenoTextBox)
        Me.Controls.Add(PrijmeniLabel)
        Me.Controls.Add(Me.PrijmeniTextBox)
        Me.Controls.Add(Me.TblUbytovaciKnihaBindingNavigator)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "UbytovaciKnihaVyber"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Výběr záznamu"
        CType(Me.TblUbytovaciKnihaBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblUbytovaciKnihaBindingNavigator.ResumeLayout(False)
        Me.TblUbytovaciKnihaBindingNavigator.PerformLayout()
        CType(Me.TblUbytovaciKnihaBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataPenzionDataSet As DataPenzionDataSet
    Friend WithEvents TblUbytovaciKnihaBindingSource As BindingSource
    Friend WithEvents TblUbytovaciKnihaTableAdapter As DataPenzionDataSetTableAdapters.tblUbytovaciKnihaTableAdapter
    Friend WithEvents TableAdapterManager As DataPenzionDataSetTableAdapters.TableAdapterManager
    Friend WithEvents TblUbytovaciKnihaBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorAddNewItem As ToolStripButton
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorDeleteItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents TblUbytovaciKnihaBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents PrijmeniTextBox As TextBox
    Friend WithEvents JmenoTextBox As TextBox
    Friend WithEvents CisloOPTextBox As TextBox
    Friend WithEvents UliceTextBox As TextBox
    Friend WithEvents PSCTextBox As TextBox
    Friend WithEvents MestoTextBox As TextBox
    Friend WithEvents ButtonOK As Button
    Friend WithEvents ButtonZrus As Button
    Friend WithEvents ID_ZemeTextBox As TextBox
    Friend WithEvents DatumNarozeniTextBox As TextBox
    Friend WithEvents ID_ZakaznikTextBox As TextBox
End Class
