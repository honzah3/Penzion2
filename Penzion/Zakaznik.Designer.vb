<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Zakaznik
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim IDLabel As System.Windows.Forms.Label
        Dim PrijmeniLabel As System.Windows.Forms.Label
        Dim JmenoLabel As System.Windows.Forms.Label
        Dim TitulLabel As System.Windows.Forms.Label
        Dim E_mailLabel As System.Windows.Forms.Label
        Dim CisloOPLabel As System.Windows.Forms.Label
        Dim DatumNarozeniLabel As System.Windows.Forms.Label
        Dim UliceLabel As System.Windows.Forms.Label
        Dim MestoLabel As System.Windows.Forms.Label
        Dim ID_ZemeLabel As System.Windows.Forms.Label
        Dim PoznamkaLabel As System.Windows.Forms.Label
        Dim VarovaniLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Zakaznik))
        Me.DataPenzionDataSet = New WindowsApplication1.DataPenzionDataSet()
        Me.TblZakaznikBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TblZakaznikTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblZakaznikTableAdapter()
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
        Me.TblZakaznikBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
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
        Me.TblZakaznikBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.IDTextBox = New System.Windows.Forms.TextBox()
        Me.PrijmeniTextBox = New System.Windows.Forms.TextBox()
        Me.JmenoTextBox = New System.Windows.Forms.TextBox()
        Me.TitulTextBox = New System.Windows.Forms.TextBox()
        Me.E_mailTextBox = New System.Windows.Forms.TextBox()
        Me.CisloOPTextBox = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.UliceTextBox = New System.Windows.Forms.TextBox()
        Me.PSC_MaskedTextBox = New System.Windows.Forms.MaskedTextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.MestoTextBox = New System.Windows.Forms.TextBox()
        Me.PoznamkaTextBox = New System.Windows.Forms.TextBox()
        Me.ButtonNovaObjednavka = New System.Windows.Forms.Button()
        Me.ButtonHledatZakaznika = New System.Windows.Forms.Button()
        Me.ButtonObjednavkyTohotoZakaznika = New System.Windows.Forms.Button()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.FillByToolStrip = New System.Windows.Forms.ToolStrip()
        Me.FillByToolStripButton = New System.Windows.Forms.ToolStripButton()
        Me.Zeme_ComboBox = New System.Windows.Forms.ComboBox()
        Me.RegZemeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.RegZemeTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.regZemeTableAdapter()
        Me.FillByZemeToolStrip = New System.Windows.Forms.ToolStrip()
        Me.FillByZemeToolStripButton = New System.Windows.Forms.ToolStripButton()
        Me.DatumNarozeniTextBox = New System.Windows.Forms.TextBox()
        Me.ButtonPrehled = New System.Windows.Forms.Button()
        Me.PrijmeniNoDiaTextBox = New System.Windows.Forms.TextBox()
        Me.VarovaniCheckBox = New System.Windows.Forms.CheckBox()
        Me.ButtonObjednavky = New System.Windows.Forms.Button()
        Me.ButtonObsazenost = New System.Windows.Forms.Button()
        Me.ButtonPlatby = New System.Windows.Forms.Button()
        Me.Telefon1TextBox = New System.Windows.Forms.TextBox()
        Me.Telefon2TextBox = New System.Windows.Forms.TextBox()
        IDLabel = New System.Windows.Forms.Label()
        PrijmeniLabel = New System.Windows.Forms.Label()
        JmenoLabel = New System.Windows.Forms.Label()
        TitulLabel = New System.Windows.Forms.Label()
        E_mailLabel = New System.Windows.Forms.Label()
        CisloOPLabel = New System.Windows.Forms.Label()
        DatumNarozeniLabel = New System.Windows.Forms.Label()
        UliceLabel = New System.Windows.Forms.Label()
        MestoLabel = New System.Windows.Forms.Label()
        ID_ZemeLabel = New System.Windows.Forms.Label()
        PoznamkaLabel = New System.Windows.Forms.Label()
        VarovaniLabel = New System.Windows.Forms.Label()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblZakaznikBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblZakaznikBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblZakaznikBindingNavigator.SuspendLayout()
        Me.FillByToolStrip.SuspendLayout()
        CType(Me.RegZemeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FillByZemeToolStrip.SuspendLayout()
        Me.SuspendLayout()
        '
        'IDLabel
        '
        IDLabel.AutoSize = True
        IDLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        IDLabel.Location = New System.Drawing.Point(213, 68)
        IDLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        IDLabel.Name = "IDLabel"
        IDLabel.Size = New System.Drawing.Size(37, 25)
        IDLabel.TabIndex = 1
        IDLabel.Text = "ID:"
        '
        'PrijmeniLabel
        '
        PrijmeniLabel.AutoSize = True
        PrijmeniLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        PrijmeniLabel.Location = New System.Drawing.Point(168, 154)
        PrijmeniLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        PrijmeniLabel.Name = "PrijmeniLabel"
        PrijmeniLabel.Size = New System.Drawing.Size(87, 25)
        PrijmeniLabel.TabIndex = 3
        PrijmeniLabel.Text = "Příjmení:"
        '
        'JmenoLabel
        '
        JmenoLabel.AutoSize = True
        JmenoLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        JmenoLabel.Location = New System.Drawing.Point(824, 154)
        JmenoLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        JmenoLabel.Name = "JmenoLabel"
        JmenoLabel.Size = New System.Drawing.Size(78, 25)
        JmenoLabel.TabIndex = 5
        JmenoLabel.Text = "Jméno:"
        '
        'TitulLabel
        '
        TitulLabel.AutoSize = True
        TitulLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        TitulLabel.Location = New System.Drawing.Point(200, 232)
        TitulLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        TitulLabel.Name = "TitulLabel"
        TitulLabel.Size = New System.Drawing.Size(55, 25)
        TitulLabel.TabIndex = 7
        TitulLabel.Text = "Titul:"
        '
        'E_mailLabel
        '
        E_mailLabel.AutoSize = True
        E_mailLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        E_mailLabel.Location = New System.Drawing.Point(177, 382)
        E_mailLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        E_mailLabel.Name = "E_mailLabel"
        E_mailLabel.Size = New System.Drawing.Size(73, 25)
        E_mailLabel.TabIndex = 13
        E_mailLabel.Text = "E-mail:"
        '
        'CisloOPLabel
        '
        CisloOPLabel.AutoSize = True
        CisloOPLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        CisloOPLabel.Location = New System.Drawing.Point(154, 428)
        CisloOPLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        CisloOPLabel.Name = "CisloOPLabel"
        CisloOPLabel.Size = New System.Drawing.Size(96, 25)
        CisloOPLabel.TabIndex = 15
        CisloOPLabel.Text = "Číslo OP:"
        '
        'DatumNarozeniLabel
        '
        DatumNarozeniLabel.AutoSize = True
        DatumNarozeniLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DatumNarozeniLabel.Location = New System.Drawing.Point(94, 472)
        DatumNarozeniLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        DatumNarozeniLabel.Name = "DatumNarozeniLabel"
        DatumNarozeniLabel.Size = New System.Drawing.Size(155, 25)
        DatumNarozeniLabel.TabIndex = 17
        DatumNarozeniLabel.Text = "Datum narození:"
        '
        'UliceLabel
        '
        UliceLabel.AutoSize = True
        UliceLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        UliceLabel.Location = New System.Drawing.Point(189, 585)
        UliceLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        UliceLabel.Name = "UliceLabel"
        UliceLabel.Size = New System.Drawing.Size(61, 25)
        UliceLabel.TabIndex = 20
        UliceLabel.Text = "Ulice:"
        '
        'MestoLabel
        '
        MestoLabel.AutoSize = True
        MestoLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        MestoLabel.Location = New System.Drawing.Point(456, 626)
        MestoLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        MestoLabel.Name = "MestoLabel"
        MestoLabel.Size = New System.Drawing.Size(72, 25)
        MestoLabel.TabIndex = 24
        MestoLabel.Text = "Město:"
        '
        'ID_ZemeLabel
        '
        ID_ZemeLabel.AutoSize = True
        ID_ZemeLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ID_ZemeLabel.Location = New System.Drawing.Point(182, 669)
        ID_ZemeLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        ID_ZemeLabel.Name = "ID_ZemeLabel"
        ID_ZemeLabel.Size = New System.Drawing.Size(68, 25)
        ID_ZemeLabel.TabIndex = 26
        ID_ZemeLabel.Text = "Země:"
        '
        'PoznamkaLabel
        '
        PoznamkaLabel.AutoSize = True
        PoznamkaLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        PoznamkaLabel.Location = New System.Drawing.Point(94, 752)
        PoznamkaLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        PoznamkaLabel.Name = "PoznamkaLabel"
        PoznamkaLabel.Size = New System.Drawing.Size(111, 25)
        PoznamkaLabel.TabIndex = 28
        PoznamkaLabel.Text = "Poznámka:"
        '
        'VarovaniLabel
        '
        VarovaniLabel.AutoSize = True
        VarovaniLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        VarovaniLabel.Location = New System.Drawing.Point(1333, 766)
        VarovaniLabel.Name = "VarovaniLabel"
        VarovaniLabel.Size = New System.Drawing.Size(209, 50)
        VarovaniLabel.TabIndex = 37
        VarovaniLabel.Text = "Černá listina " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "(problémový zákazník)"
        '
        'DataPenzionDataSet
        '
        Me.DataPenzionDataSet.DataSetName = "DataPenzionDataSet"
        Me.DataPenzionDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'TblZakaznikBindingSource
        '
        Me.TblZakaznikBindingSource.DataMember = "tblZakaznik"
        Me.TblZakaznikBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'TblZakaznikTableAdapter
        '
        Me.TblZakaznikTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.tblUbytovaciKnihaTableAdapter = Nothing
        Me.TableAdapterManager.tblVerzeDatTableAdapter = Nothing
        Me.TableAdapterManager.tblZakaznikTableAdapter = Me.TblZakaznikTableAdapter
        Me.TableAdapterManager.UpdateOrder = WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'TblZakaznikBindingNavigator
        '
        Me.TblZakaznikBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.TblZakaznikBindingNavigator.BindingSource = Me.TblZakaznikBindingSource
        Me.TblZakaznikBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TblZakaznikBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.TblZakaznikBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.TblZakaznikBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.TblZakaznikBindingNavigatorSaveItem})
        Me.TblZakaznikBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TblZakaznikBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TblZakaznikBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TblZakaznikBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TblZakaznikBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TblZakaznikBindingNavigator.Name = "TblZakaznikBindingNavigator"
        Me.TblZakaznikBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.TblZakaznikBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TblZakaznikBindingNavigator.Size = New System.Drawing.Size(1912, 41)
        Me.TblZakaznikBindingNavigator.TabIndex = 0
        Me.TblZakaznikBindingNavigator.Text = "BindingNavigator1"
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(34, 36)
        Me.BindingNavigatorAddNewItem.Text = "Add new"
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(62, 36)
        Me.BindingNavigatorCountItem.Text = "z {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Total number of items"
        '
        'BindingNavigatorDeleteItem
        '
        Me.BindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorDeleteItem.Image = CType(resources.GetObject("BindingNavigatorDeleteItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorDeleteItem.Name = "BindingNavigatorDeleteItem"
        Me.BindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorDeleteItem.Size = New System.Drawing.Size(34, 36)
        Me.BindingNavigatorDeleteItem.Text = "Delete"
        Me.BindingNavigatorDeleteItem.Visible = False
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(34, 36)
        Me.BindingNavigatorMoveFirstItem.Text = "Move first"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(34, 36)
        Me.BindingNavigatorMovePreviousItem.Text = "Move previous"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 41)
        '
        'BindingNavigatorPositionItem
        '
        Me.BindingNavigatorPositionItem.AccessibleName = "Position"
        Me.BindingNavigatorPositionItem.AutoSize = False
        Me.BindingNavigatorPositionItem.Font = New System.Drawing.Font("Segoe UI", 12.5!)
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(73, 41)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.ToolTipText = "Current position"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator1"
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 41)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(34, 36)
        Me.BindingNavigatorMoveNextItem.Text = "Move next"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(34, 36)
        Me.BindingNavigatorMoveLastItem.Text = "Move last"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 41)
        '
        'TblZakaznikBindingNavigatorSaveItem
        '
        Me.TblZakaznikBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TblZakaznikBindingNavigatorSaveItem.Image = CType(resources.GetObject("TblZakaznikBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TblZakaznikBindingNavigatorSaveItem.Name = "TblZakaznikBindingNavigatorSaveItem"
        Me.TblZakaznikBindingNavigatorSaveItem.Size = New System.Drawing.Size(34, 36)
        Me.TblZakaznikBindingNavigatorSaveItem.Text = "Save Data"
        '
        'IDTextBox
        '
        Me.IDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblZakaznikBindingSource, "ID", True))
        Me.IDTextBox.Enabled = False
        Me.IDTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.IDTextBox.Location = New System.Drawing.Point(268, 64)
        Me.IDTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.IDTextBox.Name = "IDTextBox"
        Me.IDTextBox.ReadOnly = True
        Me.IDTextBox.Size = New System.Drawing.Size(148, 30)
        Me.IDTextBox.TabIndex = 2
        '
        'PrijmeniTextBox
        '
        Me.PrijmeniTextBox.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.PrijmeniTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblZakaznikBindingSource, "Prijmeni", True))
        Me.PrijmeniTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.PrijmeniTextBox.ForeColor = System.Drawing.Color.Maroon
        Me.PrijmeniTextBox.Location = New System.Drawing.Point(268, 152)
        Me.PrijmeniTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.PrijmeniTextBox.Name = "PrijmeniTextBox"
        Me.PrijmeniTextBox.Size = New System.Drawing.Size(516, 35)
        Me.PrijmeniTextBox.TabIndex = 4
        Me.PrijmeniTextBox.Tag = "NoScale"
        '
        'JmenoTextBox
        '
        Me.JmenoTextBox.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.JmenoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblZakaznikBindingSource, "Jmeno", True))
        Me.JmenoTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.JmenoTextBox.ForeColor = System.Drawing.Color.Maroon
        Me.JmenoTextBox.Location = New System.Drawing.Point(920, 152)
        Me.JmenoTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.JmenoTextBox.Name = "JmenoTextBox"
        Me.JmenoTextBox.Size = New System.Drawing.Size(300, 35)
        Me.JmenoTextBox.TabIndex = 6
        Me.JmenoTextBox.Tag = "NoScale"
        '
        'TitulTextBox
        '
        Me.TitulTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblZakaznikBindingSource, "Titul", True))
        Me.TitulTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TitulTextBox.Location = New System.Drawing.Point(268, 230)
        Me.TitulTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.TitulTextBox.Name = "TitulTextBox"
        Me.TitulTextBox.Size = New System.Drawing.Size(372, 30)
        Me.TitulTextBox.TabIndex = 8
        '
        'E_mailTextBox
        '
        Me.E_mailTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblZakaznikBindingSource, "E-mail", True))
        Me.E_mailTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.E_mailTextBox.Location = New System.Drawing.Point(268, 380)
        Me.E_mailTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.E_mailTextBox.Name = "E_mailTextBox"
        Me.E_mailTextBox.Size = New System.Drawing.Size(516, 30)
        Me.E_mailTextBox.TabIndex = 14
        '
        'CisloOPTextBox
        '
        Me.CisloOPTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblZakaznikBindingSource, "CisloOP", True))
        Me.CisloOPTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CisloOPTextBox.Location = New System.Drawing.Point(268, 424)
        Me.CisloOPTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.CisloOPTextBox.Name = "CisloOPTextBox"
        Me.CisloOPTextBox.Size = New System.Drawing.Size(516, 30)
        Me.CisloOPTextBox.TabIndex = 16
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label1.Location = New System.Drawing.Point(154, 300)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(100, 25)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "Telefon 1:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label2.Location = New System.Drawing.Point(150, 339)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(100, 25)
        Me.Label2.TabIndex = 11
        Me.Label2.Text = "Telefon 2:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label3.Location = New System.Drawing.Point(94, 543)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(123, 25)
        Me.Label3.TabIndex = 19
        Me.Label3.Tag = "NoScale"
        Me.Label3.Text = "BYDLIŠTĚ:"
        '
        'UliceTextBox
        '
        Me.UliceTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblZakaznikBindingSource, "Ulice", True))
        Me.UliceTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.UliceTextBox.Location = New System.Drawing.Point(268, 582)
        Me.UliceTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.UliceTextBox.Name = "UliceTextBox"
        Me.UliceTextBox.Size = New System.Drawing.Size(974, 30)
        Me.UliceTextBox.TabIndex = 21
        '
        'PSC_MaskedTextBox
        '
        Me.PSC_MaskedTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblZakaznikBindingSource, "PSC", True))
        Me.PSC_MaskedTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.PSC_MaskedTextBox.Location = New System.Drawing.Point(268, 622)
        Me.PSC_MaskedTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.PSC_MaskedTextBox.Mask = "000 00"
        Me.PSC_MaskedTextBox.Name = "PSC_MaskedTextBox"
        Me.PSC_MaskedTextBox.Size = New System.Drawing.Size(148, 30)
        Me.PSC_MaskedTextBox.TabIndex = 23
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label4.Location = New System.Drawing.Point(190, 626)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(60, 25)
        Me.Label4.TabIndex = 22
        Me.Label4.Text = "PSČ:"
        '
        'MestoTextBox
        '
        Me.MestoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblZakaznikBindingSource, "Mesto", True))
        Me.MestoTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.MestoTextBox.Location = New System.Drawing.Point(549, 622)
        Me.MestoTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.MestoTextBox.Name = "MestoTextBox"
        Me.MestoTextBox.Size = New System.Drawing.Size(696, 30)
        Me.MestoTextBox.TabIndex = 25
        '
        'PoznamkaTextBox
        '
        Me.PoznamkaTextBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.PoznamkaTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblZakaznikBindingSource, "Poznamka", True))
        Me.PoznamkaTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.PoznamkaTextBox.Location = New System.Drawing.Point(94, 784)
        Me.PoznamkaTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.PoznamkaTextBox.Multiline = True
        Me.PoznamkaTextBox.Name = "PoznamkaTextBox"
        Me.PoznamkaTextBox.Size = New System.Drawing.Size(1148, 205)
        Me.PoznamkaTextBox.TabIndex = 29
        '
        'ButtonNovaObjednavka
        '
        Me.ButtonNovaObjednavka.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonNovaObjednavka.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonNovaObjednavka.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonNovaObjednavka.Location = New System.Drawing.Point(1646, 48)
        Me.ButtonNovaObjednavka.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonNovaObjednavka.Name = "ButtonNovaObjednavka"
        Me.ButtonNovaObjednavka.Size = New System.Drawing.Size(200, 98)
        Me.ButtonNovaObjednavka.TabIndex = 30
        Me.ButtonNovaObjednavka.Text = "Nová objednávka (Insert)"
        Me.ButtonNovaObjednavka.UseVisualStyleBackColor = False
        '
        'ButtonHledatZakaznika
        '
        Me.ButtonHledatZakaznika.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonHledatZakaznika.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonHledatZakaznika.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonHledatZakaznika.Location = New System.Drawing.Point(1646, 165)
        Me.ButtonHledatZakaznika.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonHledatZakaznika.Name = "ButtonHledatZakaznika"
        Me.ButtonHledatZakaznika.Size = New System.Drawing.Size(200, 98)
        Me.ButtonHledatZakaznika.TabIndex = 31
        Me.ButtonHledatZakaznika.Text = "Hledat zákazníka (F6)"
        Me.ButtonHledatZakaznika.UseVisualStyleBackColor = False
        '
        'ButtonObjednavkyTohotoZakaznika
        '
        Me.ButtonObjednavkyTohotoZakaznika.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonObjednavkyTohotoZakaznika.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonObjednavkyTohotoZakaznika.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonObjednavkyTohotoZakaznika.Location = New System.Drawing.Point(1646, 399)
        Me.ButtonObjednavkyTohotoZakaznika.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonObjednavkyTohotoZakaznika.Name = "ButtonObjednavkyTohotoZakaznika"
        Me.ButtonObjednavkyTohotoZakaznika.Size = New System.Drawing.Size(200, 98)
        Me.ButtonObjednavkyTohotoZakaznika.TabIndex = 33
        Me.ButtonObjednavkyTohotoZakaznika.Text = "Všechny objednávky tohoto zákazníka (F8)"
        Me.ButtonObjednavkyTohotoZakaznika.UseVisualStyleBackColor = False
        '
        'ButtonKonec
        '
        Me.ButtonKonec.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(1646, 902)
        Me.ButtonKonec.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(200, 98)
        Me.ButtonKonec.TabIndex = 39
        Me.ButtonKonec.Text = "Přehled objednávek " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "(ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'FillByToolStrip
        '
        Me.FillByToolStrip.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.FillByToolStrip.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FillByToolStripButton})
        Me.FillByToolStrip.Location = New System.Drawing.Point(0, 32)
        Me.FillByToolStrip.Name = "FillByToolStrip"
        Me.FillByToolStrip.Padding = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.FillByToolStrip.Size = New System.Drawing.Size(1912, 33)
        Me.FillByToolStrip.TabIndex = 34
        Me.FillByToolStrip.Text = "FillByToolStrip"
        Me.FillByToolStrip.Visible = False
        '
        'FillByToolStripButton
        '
        Me.FillByToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.FillByToolStripButton.Name = "FillByToolStripButton"
        Me.FillByToolStripButton.Size = New System.Drawing.Size(75, 28)
        Me.FillByToolStripButton.Text = "FillBy"
        '
        'Zeme_ComboBox
        '
        Me.Zeme_ComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.TblZakaznikBindingSource, "ID_Zeme", True))
        Me.Zeme_ComboBox.DataSource = Me.RegZemeBindingSource
        Me.Zeme_ComboBox.DisplayMember = "Zeme"
        Me.Zeme_ComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Zeme_ComboBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Zeme_ComboBox.FormattingEnabled = True
        Me.Zeme_ComboBox.Location = New System.Drawing.Point(268, 666)
        Me.Zeme_ComboBox.Margin = New System.Windows.Forms.Padding(4)
        Me.Zeme_ComboBox.Name = "Zeme_ComboBox"
        Me.Zeme_ComboBox.Size = New System.Drawing.Size(978, 33)
        Me.Zeme_ComboBox.TabIndex = 27
        Me.Zeme_ComboBox.ValueMember = "ID"
        '
        'RegZemeBindingSource
        '
        Me.RegZemeBindingSource.DataMember = "regZeme"
        Me.RegZemeBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'RegZemeTableAdapter
        '
        Me.RegZemeTableAdapter.ClearBeforeFill = True
        '
        'FillByZemeToolStrip
        '
        Me.FillByZemeToolStrip.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.FillByZemeToolStrip.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FillByZemeToolStripButton})
        Me.FillByZemeToolStrip.Location = New System.Drawing.Point(0, 32)
        Me.FillByZemeToolStrip.Name = "FillByZemeToolStrip"
        Me.FillByZemeToolStrip.Padding = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.FillByZemeToolStrip.Size = New System.Drawing.Size(1912, 33)
        Me.FillByZemeToolStrip.TabIndex = 35
        Me.FillByZemeToolStrip.Text = "FillByZemeToolStrip"
        Me.FillByZemeToolStrip.Visible = False
        '
        'FillByZemeToolStripButton
        '
        Me.FillByZemeToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.FillByZemeToolStripButton.Name = "FillByZemeToolStripButton"
        Me.FillByZemeToolStripButton.Size = New System.Drawing.Size(137, 28)
        Me.FillByZemeToolStripButton.Text = "FillByZeme"
        '
        'DatumNarozeniTextBox
        '
        Me.DatumNarozeniTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblZakaznikBindingSource, "DatumNarozeni", True))
        Me.DatumNarozeniTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DatumNarozeniTextBox.Location = New System.Drawing.Point(268, 470)
        Me.DatumNarozeniTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.DatumNarozeniTextBox.Name = "DatumNarozeniTextBox"
        Me.DatumNarozeniTextBox.Size = New System.Drawing.Size(516, 30)
        Me.DatumNarozeniTextBox.TabIndex = 18
        '
        'ButtonPrehled
        '
        Me.ButtonPrehled.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonPrehled.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonPrehled.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPrehled.Location = New System.Drawing.Point(1646, 282)
        Me.ButtonPrehled.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonPrehled.Name = "ButtonPrehled"
        Me.ButtonPrehled.Size = New System.Drawing.Size(200, 98)
        Me.ButtonPrehled.TabIndex = 32
        Me.ButtonPrehled.Text = "Přehled zákazníků (F7)"
        Me.ButtonPrehled.UseVisualStyleBackColor = False
        '
        'PrijmeniNoDiaTextBox
        '
        Me.PrijmeniNoDiaTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblZakaznikBindingSource, "PrijmeniNoDia", True))
        Me.PrijmeniNoDiaTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.PrijmeniNoDiaTextBox.Location = New System.Drawing.Point(1338, 660)
        Me.PrijmeniNoDiaTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.PrijmeniNoDiaTextBox.Name = "PrijmeniNoDiaTextBox"
        Me.PrijmeniNoDiaTextBox.Size = New System.Drawing.Size(0, 30)
        Me.PrijmeniNoDiaTextBox.TabIndex = 38
        '
        'VarovaniCheckBox
        '
        Me.VarovaniCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblZakaznikBindingSource, "Varovani", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, "False"))
        Me.VarovaniCheckBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.VarovaniCheckBox.Location = New System.Drawing.Point(1338, 819)
        Me.VarovaniCheckBox.Name = "VarovaniCheckBox"
        Me.VarovaniCheckBox.Size = New System.Drawing.Size(159, 42)
        Me.VarovaniCheckBox.TabIndex = 38
        Me.VarovaniCheckBox.Text = "(ano/ne)"
        Me.VarovaniCheckBox.UseVisualStyleBackColor = True
        '
        'ButtonObjednavky
        '
        Me.ButtonObjednavky.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonObjednavky.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonObjednavky.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonObjednavky.Location = New System.Drawing.Point(1646, 550)
        Me.ButtonObjednavky.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonObjednavky.Name = "ButtonObjednavky"
        Me.ButtonObjednavky.Size = New System.Drawing.Size(200, 98)
        Me.ButtonObjednavky.TabIndex = 34
        Me.ButtonObjednavky.Text = "Objednávky (F3)"
        Me.ButtonObjednavky.UseVisualStyleBackColor = False
        '
        'ButtonObsazenost
        '
        Me.ButtonObsazenost.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonObsazenost.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonObsazenost.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonObsazenost.Location = New System.Drawing.Point(1646, 668)
        Me.ButtonObsazenost.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonObsazenost.Name = "ButtonObsazenost"
        Me.ButtonObsazenost.Size = New System.Drawing.Size(200, 98)
        Me.ButtonObsazenost.TabIndex = 35
        Me.ButtonObsazenost.Text = "Obsazení pokojů (F4)"
        Me.ButtonObsazenost.UseVisualStyleBackColor = False
        '
        'ButtonPlatby
        '
        Me.ButtonPlatby.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonPlatby.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonPlatby.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPlatby.Location = New System.Drawing.Point(1646, 784)
        Me.ButtonPlatby.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonPlatby.Name = "ButtonPlatby"
        Me.ButtonPlatby.Size = New System.Drawing.Size(200, 98)
        Me.ButtonPlatby.TabIndex = 36
        Me.ButtonPlatby.Text = "Platby (F5)"
        Me.ButtonPlatby.UseVisualStyleBackColor = False
        '
        'Telefon1TextBox
        '
        Me.Telefon1TextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblZakaznikBindingSource, "Telefon1", True))
        Me.Telefon1TextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Telefon1TextBox.Location = New System.Drawing.Point(268, 297)
        Me.Telefon1TextBox.Name = "Telefon1TextBox"
        Me.Telefon1TextBox.Size = New System.Drawing.Size(325, 30)
        Me.Telefon1TextBox.TabIndex = 10
        '
        'Telefon2TextBox
        '
        Me.Telefon2TextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblZakaznikBindingSource, "Telefon2", True))
        Me.Telefon2TextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Telefon2TextBox.Location = New System.Drawing.Point(268, 336)
        Me.Telefon2TextBox.Name = "Telefon2TextBox"
        Me.Telefon2TextBox.Size = New System.Drawing.Size(324, 30)
        Me.Telefon2TextBox.TabIndex = 12
        '
        'Zakaznik
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(144.0!, 144.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(1912, 1030)
        Me.Controls.Add(Me.Telefon2TextBox)
        Me.Controls.Add(Me.Telefon1TextBox)
        Me.Controls.Add(Me.ButtonPlatby)
        Me.Controls.Add(Me.ButtonObsazenost)
        Me.Controls.Add(Me.ButtonObjednavky)
        Me.Controls.Add(VarovaniLabel)
        Me.Controls.Add(Me.VarovaniCheckBox)
        Me.Controls.Add(Me.PrijmeniNoDiaTextBox)
        Me.Controls.Add(Me.ButtonPrehled)
        Me.Controls.Add(Me.DatumNarozeniTextBox)
        Me.Controls.Add(Me.Zeme_ComboBox)
        Me.Controls.Add(Me.FillByZemeToolStrip)
        Me.Controls.Add(Me.FillByToolStrip)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(Me.ButtonObjednavkyTohotoZakaznika)
        Me.Controls.Add(Me.ButtonHledatZakaznika)
        Me.Controls.Add(Me.ButtonNovaObjednavka)
        Me.Controls.Add(PoznamkaLabel)
        Me.Controls.Add(Me.PoznamkaTextBox)
        Me.Controls.Add(ID_ZemeLabel)
        Me.Controls.Add(MestoLabel)
        Me.Controls.Add(Me.MestoTextBox)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.PSC_MaskedTextBox)
        Me.Controls.Add(UliceLabel)
        Me.Controls.Add(Me.UliceTextBox)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(DatumNarozeniLabel)
        Me.Controls.Add(CisloOPLabel)
        Me.Controls.Add(Me.CisloOPTextBox)
        Me.Controls.Add(E_mailLabel)
        Me.Controls.Add(Me.E_mailTextBox)
        Me.Controls.Add(TitulLabel)
        Me.Controls.Add(Me.TitulTextBox)
        Me.Controls.Add(JmenoLabel)
        Me.Controls.Add(Me.JmenoTextBox)
        Me.Controls.Add(PrijmeniLabel)
        Me.Controls.Add(Me.PrijmeniTextBox)
        Me.Controls.Add(IDLabel)
        Me.Controls.Add(Me.IDTextBox)
        Me.Controls.Add(Me.TblZakaznikBindingNavigator)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Zakaznik"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Evidence zákazníků"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblZakaznikBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblZakaznikBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblZakaznikBindingNavigator.ResumeLayout(False)
        Me.TblZakaznikBindingNavigator.PerformLayout()
        Me.FillByToolStrip.ResumeLayout(False)
        Me.FillByToolStrip.PerformLayout()
        CType(Me.RegZemeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FillByZemeToolStrip.ResumeLayout(False)
        Me.FillByZemeToolStrip.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataPenzionDataSet As WindowsApplication1.DataPenzionDataSet
    Friend WithEvents TblZakaznikBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TblZakaznikTableAdapter As WindowsApplication1.DataPenzionDataSetTableAdapters.tblZakaznikTableAdapter
    Friend WithEvents TableAdapterManager As WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager
    Friend WithEvents TblZakaznikBindingNavigator As System.Windows.Forms.BindingNavigator
    Friend WithEvents BindingNavigatorAddNewItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorDeleteItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents TblZakaznikBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents IDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PrijmeniTextBox As System.Windows.Forms.TextBox
    Friend WithEvents JmenoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TitulTextBox As System.Windows.Forms.TextBox
    Friend WithEvents E_mailTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CisloOPTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents UliceTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PSC_MaskedTextBox As System.Windows.Forms.MaskedTextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents MestoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PoznamkaTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ButtonNovaObjednavka As System.Windows.Forms.Button
    Friend WithEvents ButtonHledatZakaznika As System.Windows.Forms.Button
    Friend WithEvents ButtonObjednavkyTohotoZakaznika As System.Windows.Forms.Button
    Friend WithEvents ButtonKonec As System.Windows.Forms.Button
    Friend WithEvents FillByToolStrip As System.Windows.Forms.ToolStrip
    Friend WithEvents FillByToolStripButton As System.Windows.Forms.ToolStripButton
    Friend WithEvents Zeme_ComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents RegZemeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents RegZemeTableAdapter As WindowsApplication1.DataPenzionDataSetTableAdapters.regZemeTableAdapter
    Friend WithEvents FillByZemeToolStrip As System.Windows.Forms.ToolStrip
    Friend WithEvents FillByZemeToolStripButton As System.Windows.Forms.ToolStripButton
    Friend WithEvents DatumNarozeniTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ButtonPrehled As System.Windows.Forms.Button
    Friend WithEvents PrijmeniNoDiaTextBox As TextBox
    Friend WithEvents VarovaniCheckBox As CheckBox
    Friend WithEvents ButtonObjednavky As Button
    Friend WithEvents ButtonObsazenost As Button
    Friend WithEvents ButtonPlatby As Button
    Friend WithEvents Telefon1TextBox As TextBox
    Friend WithEvents Telefon2TextBox As TextBox
End Class
