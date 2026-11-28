<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UbytovaciKnihaZapis
    Inherits System.Windows.Forms.Form

    'Formulář přepisuje metodu Dispose, aby vyčistil seznam součástí.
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

    'Vyžadováno Návrhářem Windows Form
    Private components As System.ComponentModel.IContainer

    'POZNÁMKA: Následující procedura je vyžadována Návrhářem Windows Form
    'Může být upraveno pomocí Návrháře Windows Form.  
    'Neupravovat pomocí editoru kódu
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UbytovaciKnihaZapis))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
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
        Me.UložitToolStripButton = New System.Windows.Forms.ToolStripButton()
        Me.TblUbytovaciKnihaBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.TblUbytovaciKnihaDataGridView = New System.Windows.Forms.DataGridView()
        Me.Prijmeni = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Jmeno = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OP = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DatumNarozeni = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Ulice = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PSC = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Mesto = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Zeme = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.RegZemeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DatumOd = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DatumDo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Budova = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.RegBudovyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Pokoj = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.IDZakaznik = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.IDObjednavka = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CisloPokoje = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PocetOsob = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Vyber = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.LabelPredvyplneni = New System.Windows.Forms.Label()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.RegZemeBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.TblUbytovaciKnihaTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblUbytovaciKnihaTableAdapter()
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
        Me.RegZemeTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.regZemeTableAdapter()
        Me.RegBudovyTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.regBudovyTableAdapter()
        CType(Me.TblUbytovaciKnihaBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblUbytovaciKnihaBindingNavigator.SuspendLayout()
        CType(Me.TblUbytovaciKnihaBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblUbytovaciKnihaDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegZemeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegBudovyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.RegZemeBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TblUbytovaciKnihaBindingNavigator
        '
        Me.TblUbytovaciKnihaBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.TblUbytovaciKnihaBindingNavigator.BindingSource = Me.TblUbytovaciKnihaBindingSource
        Me.TblUbytovaciKnihaBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TblUbytovaciKnihaBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.TblUbytovaciKnihaBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.TblUbytovaciKnihaBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.UložitToolStripButton, Me.TblUbytovaciKnihaBindingNavigatorSaveItem})
        Me.TblUbytovaciKnihaBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TblUbytovaciKnihaBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TblUbytovaciKnihaBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TblUbytovaciKnihaBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TblUbytovaciKnihaBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TblUbytovaciKnihaBindingNavigator.Name = "TblUbytovaciKnihaBindingNavigator"
        Me.TblUbytovaciKnihaBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.TblUbytovaciKnihaBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TblUbytovaciKnihaBindingNavigator.Size = New System.Drawing.Size(1574, 40)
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
        'UložitToolStripButton
        '
        Me.UložitToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.UložitToolStripButton.Image = CType(resources.GetObject("UložitToolStripButton.Image"), System.Drawing.Image)
        Me.UložitToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.UložitToolStripButton.Name = "UložitToolStripButton"
        Me.UložitToolStripButton.Size = New System.Drawing.Size(34, 35)
        Me.UložitToolStripButton.Text = "&Uložit"
        '
        'TblUbytovaciKnihaBindingNavigatorSaveItem
        '
        Me.TblUbytovaciKnihaBindingNavigatorSaveItem.CheckOnClick = True
        Me.TblUbytovaciKnihaBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TblUbytovaciKnihaBindingNavigatorSaveItem.DoubleClickEnabled = True
        Me.TblUbytovaciKnihaBindingNavigatorSaveItem.Name = "TblUbytovaciKnihaBindingNavigatorSaveItem"
        Me.TblUbytovaciKnihaBindingNavigatorSaveItem.Size = New System.Drawing.Size(34, 35)
        Me.TblUbytovaciKnihaBindingNavigatorSaveItem.Text = "Uložit data"
        '
        'TblUbytovaciKnihaDataGridView
        '
        Me.TblUbytovaciKnihaDataGridView.AutoGenerateColumns = False
        Me.TblUbytovaciKnihaDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.TblUbytovaciKnihaDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.TblUbytovaciKnihaDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.TblUbytovaciKnihaDataGridView.ColumnHeadersHeight = 60
        Me.TblUbytovaciKnihaDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Prijmeni, Me.Jmeno, Me.OP, Me.DatumNarozeni, Me.Ulice, Me.PSC, Me.Mesto, Me.Zeme, Me.DatumOd, Me.DatumDo, Me.Budova, Me.Pokoj, Me.IDZakaznik, Me.IDObjednavka, Me.CisloPokoje, Me.PocetOsob, Me.ID, Me.Vyber})
        Me.TblUbytovaciKnihaDataGridView.DataSource = Me.TblUbytovaciKnihaBindingSource
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.TblUbytovaciKnihaDataGridView.DefaultCellStyle = DataGridViewCellStyle4
        Me.TblUbytovaciKnihaDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TblUbytovaciKnihaDataGridView.EnableHeadersVisualStyles = False
        Me.TblUbytovaciKnihaDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.TblUbytovaciKnihaDataGridView.Name = "TblUbytovaciKnihaDataGridView"
        Me.TblUbytovaciKnihaDataGridView.RowHeadersWidth = 40
        Me.TblUbytovaciKnihaDataGridView.RowTemplate.Height = 28
        Me.TblUbytovaciKnihaDataGridView.Size = New System.Drawing.Size(1411, 743)
        Me.TblUbytovaciKnihaDataGridView.TabIndex = 1
        '
        'Prijmeni
        '
        Me.Prijmeni.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Prijmeni.DataPropertyName = "Prijmeni"
        Me.Prijmeni.HeaderText = "Příjmení"
        Me.Prijmeni.MinimumWidth = 8
        Me.Prijmeni.Name = "Prijmeni"
        '
        'Jmeno
        '
        Me.Jmeno.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Jmeno.DataPropertyName = "Jmeno"
        Me.Jmeno.HeaderText = "Jméno"
        Me.Jmeno.MinimumWidth = 8
        Me.Jmeno.Name = "Jmeno"
        '
        'OP
        '
        Me.OP.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.OP.DataPropertyName = "CisloOP"
        Me.OP.FillWeight = 80.0!
        Me.OP.HeaderText = "Číslo OP"
        Me.OP.MinimumWidth = 8
        Me.OP.Name = "OP"
        '
        'DatumNarozeni
        '
        Me.DatumNarozeni.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DatumNarozeni.DataPropertyName = "DatumNarozeni"
        Me.DatumNarozeni.FillWeight = 80.0!
        Me.DatumNarozeni.HeaderText = "Datum narození"
        Me.DatumNarozeni.MinimumWidth = 8
        Me.DatumNarozeni.Name = "DatumNarozeni"
        '
        'Ulice
        '
        Me.Ulice.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Ulice.DataPropertyName = "Ulice"
        DataGridViewCellStyle2.NullValue = " "
        Me.Ulice.DefaultCellStyle = DataGridViewCellStyle2
        Me.Ulice.HeaderText = "Ulice"
        Me.Ulice.MinimumWidth = 8
        Me.Ulice.Name = "Ulice"
        '
        'PSC
        '
        Me.PSC.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.PSC.DataPropertyName = "PSC"
        Me.PSC.FillWeight = 60.0!
        Me.PSC.HeaderText = "PSČ"
        Me.PSC.MinimumWidth = 8
        Me.PSC.Name = "PSC"
        '
        'Mesto
        '
        Me.Mesto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Mesto.DataPropertyName = "Mesto"
        Me.Mesto.HeaderText = "Město"
        Me.Mesto.MinimumWidth = 8
        Me.Mesto.Name = "Mesto"
        '
        'Zeme
        '
        Me.Zeme.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Zeme.DataPropertyName = "ID_Zeme"
        Me.Zeme.DataSource = Me.RegZemeBindingSource
        Me.Zeme.DisplayMember = "Zeme"
        Me.Zeme.HeaderText = "Země"
        Me.Zeme.MinimumWidth = 8
        Me.Zeme.Name = "Zeme"
        Me.Zeme.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Zeme.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.Zeme.ValueMember = "ID"
        '
        'RegZemeBindingSource
        '
        Me.RegZemeBindingSource.DataMember = "regZeme"
        Me.RegZemeBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'DatumOd
        '
        Me.DatumOd.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DatumOd.DataPropertyName = "DatumOd"
        Me.DatumOd.FillWeight = 80.0!
        Me.DatumOd.HeaderText = "Datum Od"
        Me.DatumOd.MinimumWidth = 8
        Me.DatumOd.Name = "DatumOd"
        '
        'DatumDo
        '
        Me.DatumDo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DatumDo.DataPropertyName = "DatumDo"
        Me.DatumDo.FillWeight = 80.0!
        Me.DatumDo.HeaderText = "Datum Do"
        Me.DatumDo.MinimumWidth = 8
        Me.DatumDo.Name = "DatumDo"
        '
        'Budova
        '
        Me.Budova.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Budova.DataPropertyName = "ID_Budova"
        Me.Budova.DataSource = Me.RegBudovyBindingSource
        DataGridViewCellStyle3.NullValue = Nothing
        Me.Budova.DefaultCellStyle = DataGridViewCellStyle3
        Me.Budova.DisplayMember = "Budova"
        Me.Budova.HeaderText = "Budova"
        Me.Budova.MinimumWidth = 8
        Me.Budova.Name = "Budova"
        Me.Budova.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Budova.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.Budova.ValueMember = "ID"
        '
        'RegBudovyBindingSource
        '
        Me.RegBudovyBindingSource.DataMember = "regBudovy"
        Me.RegBudovyBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'Pokoj
        '
        Me.Pokoj.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Pokoj.DataPropertyName = "Pokoje1"
        Me.Pokoj.FillWeight = 60.0!
        Me.Pokoj.HeaderText = "Pokoj"
        Me.Pokoj.MinimumWidth = 8
        Me.Pokoj.Name = "Pokoj"
        '
        'IDZakaznik
        '
        Me.IDZakaznik.DataPropertyName = "ID_Zakaznik"
        Me.IDZakaznik.HeaderText = "ID Zákazník"
        Me.IDZakaznik.MinimumWidth = 2
        Me.IDZakaznik.Name = "IDZakaznik"
        Me.IDZakaznik.ReadOnly = True
        Me.IDZakaznik.Visible = False
        '
        'IDObjednavka
        '
        Me.IDObjednavka.DataPropertyName = "ID_Objednavka"
        Me.IDObjednavka.HeaderText = "ID Objednávka"
        Me.IDObjednavka.MinimumWidth = 8
        Me.IDObjednavka.Name = "IDObjednavka"
        Me.IDObjednavka.ReadOnly = True
        Me.IDObjednavka.Visible = False
        '
        'CisloPokoje
        '
        Me.CisloPokoje.DataPropertyName = "Pokoje1"
        Me.CisloPokoje.HeaderText = "Číslo pokoje"
        Me.CisloPokoje.MinimumWidth = 8
        Me.CisloPokoje.Name = "CisloPokoje"
        Me.CisloPokoje.Visible = False
        '
        'PocetOsob
        '
        Me.PocetOsob.DataPropertyName = "PocetOsob"
        Me.PocetOsob.HeaderText = "Počet osob"
        Me.PocetOsob.MinimumWidth = 8
        Me.PocetOsob.Name = "PocetOsob"
        Me.PocetOsob.Visible = False
        '
        'ID
        '
        Me.ID.DataPropertyName = "ID"
        Me.ID.HeaderText = "ID"
        Me.ID.MinimumWidth = 8
        Me.ID.Name = "ID"
        Me.ID.ReadOnly = True
        Me.ID.Visible = False
        '
        'Vyber
        '
        Me.Vyber.DataPropertyName = "Vyber"
        Me.Vyber.HeaderText = "Výběr"
        Me.Vyber.MinimumWidth = 8
        Me.Vyber.Name = "Vyber"
        Me.Vyber.Visible = False
        '
        'ButtonKonec
        '
        Me.ButtonKonec.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(32, 606)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(180, 92)
        Me.ButtonKonec.TabIndex = 3
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'LabelPredvyplneni
        '
        Me.LabelPredvyplneni.AutoSize = True
        Me.LabelPredvyplneni.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelPredvyplneni.Location = New System.Drawing.Point(20, 177)
        Me.LabelPredvyplneni.Name = "LabelPredvyplneni"
        Me.LabelPredvyplneni.Size = New System.Drawing.Size(188, 25)
        Me.LabelPredvyplneni.TabIndex = 5
        Me.LabelPredvyplneni.Text = "F6 - vyplnění adresy"
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer1.IsSplitterFixed = True
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 40)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.TblUbytovaciKnihaDataGridView)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.Label1)
        Me.SplitContainer1.Panel2.Controls.Add(Me.LabelPredvyplneni)
        Me.SplitContainer1.Panel2.Controls.Add(Me.ButtonKonec)
        Me.SplitContainer1.Panel2.Padding = New System.Windows.Forms.Padding(0, 0, 0, 40)
        Me.SplitContainer1.Size = New System.Drawing.Size(1574, 743)
        Me.SplitContainer1.SplitterDistance = 1411
        Me.SplitContainer1.TabIndex = 6
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label1.Location = New System.Drawing.Point(18, 208)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(204, 25)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "dle předchozího řádku"
        '
        'RegZemeBindingSource1
        '
        Me.RegZemeBindingSource1.DataMember = "regZeme"
        Me.RegZemeBindingSource1.DataSource = Me.DataPenzionDataSet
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
        'RegZemeTableAdapter
        '
        Me.RegZemeTableAdapter.ClearBeforeFill = True
        '
        'RegBudovyTableAdapter
        '
        Me.RegBudovyTableAdapter.ClearBeforeFill = True
        '
        'UbytovaciKnihaZapis
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(1574, 783)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Controls.Add(Me.TblUbytovaciKnihaBindingNavigator)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Name = "UbytovaciKnihaZapis"
        Me.Text = "Ubytovací kniha"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.TblUbytovaciKnihaBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblUbytovaciKnihaBindingNavigator.ResumeLayout(False)
        Me.TblUbytovaciKnihaBindingNavigator.PerformLayout()
        CType(Me.TblUbytovaciKnihaBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblUbytovaciKnihaDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegZemeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegBudovyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.Panel2.PerformLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.RegZemeBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents TblUbytovaciKnihaDataGridView As DataGridView
    Friend WithEvents RegZemeTableAdapter As DataPenzionDataSetTableAdapters.regZemeTableAdapter
    Friend WithEvents RegZemeBindingSource As BindingSource
    Friend WithEvents RegZemeBindingSource1 As BindingSource
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewComboBoxColumn
    Friend WithEvents ButtonKonec As Button
    Friend WithEvents LabelPredvyplneni As Label
    Friend WithEvents SplitContainer1 As SplitContainer
    Friend WithEvents Label1 As Label
    Friend WithEvents UložitToolStripButton As ToolStripButton
    Friend WithEvents RegBudovyBindingSource As BindingSource
    Friend WithEvents RegBudovyTableAdapter As DataPenzionDataSetTableAdapters.regBudovyTableAdapter
    Friend WithEvents Prijmeni As DataGridViewTextBoxColumn
    Friend WithEvents Jmeno As DataGridViewTextBoxColumn
    Friend WithEvents OP As DataGridViewTextBoxColumn
    Friend WithEvents DatumNarozeni As DataGridViewTextBoxColumn
    Friend WithEvents Ulice As DataGridViewTextBoxColumn
    Friend WithEvents PSC As DataGridViewTextBoxColumn
    Friend WithEvents Mesto As DataGridViewTextBoxColumn
    Friend WithEvents Zeme As DataGridViewComboBoxColumn
    Friend WithEvents DatumOd As DataGridViewTextBoxColumn
    Friend WithEvents DatumDo As DataGridViewTextBoxColumn
    Friend WithEvents Budova As DataGridViewComboBoxColumn
    Friend WithEvents Pokoj As DataGridViewTextBoxColumn
    Friend WithEvents IDZakaznik As DataGridViewTextBoxColumn
    Friend WithEvents IDObjednavka As DataGridViewTextBoxColumn
    Friend WithEvents CisloPokoje As DataGridViewTextBoxColumn
    Friend WithEvents PocetOsob As DataGridViewTextBoxColumn
    Friend WithEvents ID As DataGridViewTextBoxColumn
    Friend WithEvents Vyber As DataGridViewCheckBoxColumn
End Class
