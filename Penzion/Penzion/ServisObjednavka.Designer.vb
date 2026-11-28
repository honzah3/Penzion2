<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ServisObjednavka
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ServisObjednavka))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.TblObjednavkaBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.TblObjednavkaBindingSource = New System.Windows.Forms.BindingSource(Me.components)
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
        Me.TblObjednavkaBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.TblObjednavkaDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewCheckBoxColumn1 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewCheckBoxColumn2 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewCheckBoxColumn4 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn8 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn9 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewCheckBoxColumn10 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewCheckBoxColumn11 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn16 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewCheckBoxColumn12 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn17 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewCheckBoxColumn13 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn18 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewCheckBoxColumn27 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn32 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewCheckBoxColumn14 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn15 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn28 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn16 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn24 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn6 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn7 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn3 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewCheckBoxColumn5 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn19 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewCheckBoxColumn17 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn18 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn20 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn21 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn22 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn23 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewCheckBoxColumn19 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn24 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn25 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewCheckBoxColumn20 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn21 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn22 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn26 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn27 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn28 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ZavaznePozadavek = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.ZavaznePozadavekDatum = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewCheckBoxColumn23 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn29 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn30 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn31 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewCheckBoxColumn25 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn26 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DatumLibor = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.StatistickyVykaz = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.KontrolaPrekroceniPoctuLuzek = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.Svatba = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.SvatbaVMiste = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.Najem = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.Tubus = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.Oslava = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.VyberProUbytKnihu = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.TblObjednavkaTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblObjednavkaTableAdapter()
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
        CType(Me.TblObjednavkaBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblObjednavkaBindingNavigator.SuspendLayout()
        CType(Me.TblObjednavkaBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblObjednavkaDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TblObjednavkaBindingNavigator
        '
        Me.TblObjednavkaBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.TblObjednavkaBindingNavigator.BindingSource = Me.TblObjednavkaBindingSource
        Me.TblObjednavkaBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TblObjednavkaBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.TblObjednavkaBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.TblObjednavkaBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.TblObjednavkaBindingNavigatorSaveItem})
        Me.TblObjednavkaBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TblObjednavkaBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TblObjednavkaBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TblObjednavkaBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TblObjednavkaBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TblObjednavkaBindingNavigator.Name = "TblObjednavkaBindingNavigator"
        Me.TblObjednavkaBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TblObjednavkaBindingNavigator.Size = New System.Drawing.Size(898, 31)
        Me.TblObjednavkaBindingNavigator.TabIndex = 0
        Me.TblObjednavkaBindingNavigator.Text = "BindingNavigator1"
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorAddNewItem.Text = "Přidat nový"
        '
        'TblObjednavkaBindingSource
        '
        Me.TblObjednavkaBindingSource.DataMember = "tblObjednavka"
        Me.TblObjednavkaBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'DataPenzionDataSet
        '
        Me.DataPenzionDataSet.DataSetName = "DataPenzionDataSet"
        Me.DataPenzionDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(29, 28)
        Me.BindingNavigatorCountItem.Text = "z {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Celkový počet položek"
        '
        'BindingNavigatorDeleteItem
        '
        Me.BindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorDeleteItem.Image = CType(resources.GetObject("BindingNavigatorDeleteItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorDeleteItem.Name = "BindingNavigatorDeleteItem"
        Me.BindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorDeleteItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorDeleteItem.Text = "Odstranit"
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMoveFirstItem.Text = "Přesunout na první"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMovePreviousItem.Text = "Přesunout na předchozí"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 31)
        '
        'BindingNavigatorPositionItem
        '
        Me.BindingNavigatorPositionItem.AccessibleName = "Umístění"
        Me.BindingNavigatorPositionItem.AutoSize = False
        Me.BindingNavigatorPositionItem.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(50, 23)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.ToolTipText = "Aktuální pozice"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator1"
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 31)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMoveNextItem.Text = "Přesunout na další"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMoveLastItem.Text = "Přesunout na poslední"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 31)
        '
        'TblObjednavkaBindingNavigatorSaveItem
        '
        Me.TblObjednavkaBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TblObjednavkaBindingNavigatorSaveItem.Image = CType(resources.GetObject("TblObjednavkaBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TblObjednavkaBindingNavigatorSaveItem.Name = "TblObjednavkaBindingNavigatorSaveItem"
        Me.TblObjednavkaBindingNavigatorSaveItem.Size = New System.Drawing.Size(28, 28)
        Me.TblObjednavkaBindingNavigatorSaveItem.Text = "Uložit data"
        '
        'TblObjednavkaDataGridView
        '
        Me.TblObjednavkaDataGridView.AllowUserToAddRows = False
        Me.TblObjednavkaDataGridView.AllowUserToOrderColumns = True
        Me.TblObjednavkaDataGridView.AutoGenerateColumns = False
        Me.TblObjednavkaDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.TblObjednavkaDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.TblObjednavkaDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.TblObjednavkaDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.DataGridViewCheckBoxColumn1, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11, Me.DataGridViewCheckBoxColumn2, Me.DataGridViewTextBoxColumn12, Me.DataGridViewCheckBoxColumn4, Me.DataGridViewCheckBoxColumn8, Me.DataGridViewCheckBoxColumn9, Me.DataGridViewTextBoxColumn14, Me.DataGridViewCheckBoxColumn10, Me.DataGridViewTextBoxColumn15, Me.DataGridViewCheckBoxColumn11, Me.DataGridViewTextBoxColumn16, Me.DataGridViewCheckBoxColumn12, Me.DataGridViewTextBoxColumn17, Me.DataGridViewCheckBoxColumn13, Me.DataGridViewTextBoxColumn18, Me.DataGridViewCheckBoxColumn27, Me.DataGridViewTextBoxColumn32, Me.DataGridViewCheckBoxColumn14, Me.DataGridViewCheckBoxColumn15, Me.DataGridViewCheckBoxColumn28, Me.DataGridViewCheckBoxColumn16, Me.DataGridViewCheckBoxColumn24, Me.DataGridViewCheckBoxColumn6, Me.DataGridViewCheckBoxColumn7, Me.DataGridViewCheckBoxColumn3, Me.DataGridViewTextBoxColumn13, Me.DataGridViewCheckBoxColumn5, Me.DataGridViewTextBoxColumn19, Me.DataGridViewCheckBoxColumn17, Me.DataGridViewCheckBoxColumn18, Me.DataGridViewTextBoxColumn20, Me.DataGridViewTextBoxColumn21, Me.DataGridViewTextBoxColumn22, Me.DataGridViewTextBoxColumn23, Me.DataGridViewCheckBoxColumn19, Me.DataGridViewTextBoxColumn24, Me.DataGridViewTextBoxColumn25, Me.DataGridViewCheckBoxColumn20, Me.DataGridViewCheckBoxColumn21, Me.DataGridViewCheckBoxColumn22, Me.DataGridViewTextBoxColumn26, Me.DataGridViewTextBoxColumn27, Me.DataGridViewTextBoxColumn28, Me.ZavaznePozadavek, Me.ZavaznePozadavekDatum, Me.DataGridViewCheckBoxColumn23, Me.DataGridViewTextBoxColumn29, Me.DataGridViewTextBoxColumn30, Me.DataGridViewTextBoxColumn31, Me.DataGridViewCheckBoxColumn25, Me.DataGridViewCheckBoxColumn26, Me.DatumLibor, Me.StatistickyVykaz, Me.KontrolaPrekroceniPoctuLuzek, Me.Svatba, Me.SvatbaVMiste, Me.Najem, Me.Tubus, Me.Oslava, Me.VyberProUbytKnihu})
        Me.TblObjednavkaDataGridView.DataSource = Me.TblObjednavkaBindingSource
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.TblObjednavkaDataGridView.DefaultCellStyle = DataGridViewCellStyle2
        Me.TblObjednavkaDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TblObjednavkaDataGridView.Location = New System.Drawing.Point(0, 31)
        Me.TblObjednavkaDataGridView.Name = "TblObjednavkaDataGridView"
        Me.TblObjednavkaDataGridView.RowHeadersWidth = 40
        Me.TblObjednavkaDataGridView.ShowCellErrors = False
        Me.TblObjednavkaDataGridView.Size = New System.Drawing.Size(898, 437)
        Me.TblObjednavkaDataGridView.TabIndex = 1
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "ID"
        Me.DataGridViewTextBoxColumn1.HeaderText = "ID"
        Me.DataGridViewTextBoxColumn1.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.Width = 45
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "ID_Zakaznik"
        Me.DataGridViewTextBoxColumn2.HeaderText = "ID_Zak"
        Me.DataGridViewTextBoxColumn2.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.Width = 75
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "DatumOd"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Datum Od"
        Me.DataGridViewTextBoxColumn3.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.Width = 85
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "HodinaOd"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Hodina Od"
        Me.DataGridViewTextBoxColumn4.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.Width = 89
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "DatumDo"
        Me.DataGridViewTextBoxColumn5.HeaderText = "Datum Do"
        Me.DataGridViewTextBoxColumn5.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.Width = 85
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "HodinaDo"
        Me.DataGridViewTextBoxColumn6.HeaderText = "Hodina Do"
        Me.DataGridViewTextBoxColumn6.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.Width = 89
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "PocetNoci"
        Me.DataGridViewTextBoxColumn7.HeaderText = "Počet nocí"
        Me.DataGridViewTextBoxColumn7.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.Width = 88
        '
        'DataGridViewCheckBoxColumn1
        '
        Me.DataGridViewCheckBoxColumn1.DataPropertyName = "Ubytovani"
        Me.DataGridViewCheckBoxColumn1.HeaderText = "Ubytování"
        Me.DataGridViewCheckBoxColumn1.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn1.Name = "DataGridViewCheckBoxColumn1"
        Me.DataGridViewCheckBoxColumn1.Width = 74
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "Dospeli"
        Me.DataGridViewTextBoxColumn8.HeaderText = "Dospělí"
        Me.DataGridViewTextBoxColumn8.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.Width = 79
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "Deti_6_15"
        Me.DataGridViewTextBoxColumn9.HeaderText = "Děti_6_15"
        Me.DataGridViewTextBoxColumn9.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.Width = 91
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "Deti_2_6"
        Me.DataGridViewTextBoxColumn10.HeaderText = "Děti_2_6"
        Me.DataGridViewTextBoxColumn10.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.Width = 84
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "Deti_0_2"
        Me.DataGridViewTextBoxColumn11.HeaderText = "Děti_0_2"
        Me.DataGridViewTextBoxColumn11.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.Width = 84
        '
        'DataGridViewCheckBoxColumn2
        '
        Me.DataGridViewCheckBoxColumn2.DataPropertyName = "Pes"
        Me.DataGridViewCheckBoxColumn2.HeaderText = "Pes"
        Me.DataGridViewCheckBoxColumn2.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn2.Name = "DataGridViewCheckBoxColumn2"
        Me.DataGridViewCheckBoxColumn2.Width = 37
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "PesPocet"
        Me.DataGridViewTextBoxColumn12.HeaderText = "Pes počet"
        Me.DataGridViewTextBoxColumn12.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.Width = 86
        '
        'DataGridViewCheckBoxColumn4
        '
        Me.DataGridViewCheckBoxColumn4.DataPropertyName = "Pristylka"
        Me.DataGridViewCheckBoxColumn4.HeaderText = "Přistýlka"
        Me.DataGridViewCheckBoxColumn4.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn4.Name = "DataGridViewCheckBoxColumn4"
        Me.DataGridViewCheckBoxColumn4.Width = 64
        '
        'DataGridViewCheckBoxColumn8
        '
        Me.DataGridViewCheckBoxColumn8.DataPropertyName = "Stravovani"
        Me.DataGridViewCheckBoxColumn8.HeaderText = "Stravování"
        Me.DataGridViewCheckBoxColumn8.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn8.Name = "DataGridViewCheckBoxColumn8"
        Me.DataGridViewCheckBoxColumn8.Width = 77
        '
        'DataGridViewCheckBoxColumn9
        '
        Me.DataGridViewCheckBoxColumn9.DataPropertyName = "Snidane"
        Me.DataGridViewCheckBoxColumn9.HeaderText = "Snídaně"
        Me.DataGridViewCheckBoxColumn9.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn9.Name = "DataGridViewCheckBoxColumn9"
        Me.DataGridViewCheckBoxColumn9.Width = 63
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "SnidanePocet"
        Me.DataGridViewTextBoxColumn14.HeaderText = "Snídaně počet"
        Me.DataGridViewTextBoxColumn14.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        Me.DataGridViewTextBoxColumn14.Width = 109
        '
        'DataGridViewCheckBoxColumn10
        '
        Me.DataGridViewCheckBoxColumn10.DataPropertyName = "Obed"
        Me.DataGridViewCheckBoxColumn10.HeaderText = "Oběd"
        Me.DataGridViewCheckBoxColumn10.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn10.Name = "DataGridViewCheckBoxColumn10"
        Me.DataGridViewCheckBoxColumn10.Width = 47
        '
        'DataGridViewTextBoxColumn15
        '
        Me.DataGridViewTextBoxColumn15.DataPropertyName = "ObedPocet"
        Me.DataGridViewTextBoxColumn15.HeaderText = "Oběd počet"
        Me.DataGridViewTextBoxColumn15.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        Me.DataGridViewTextBoxColumn15.Width = 95
        '
        'DataGridViewCheckBoxColumn11
        '
        Me.DataGridViewCheckBoxColumn11.DataPropertyName = "Vecere"
        Me.DataGridViewCheckBoxColumn11.HeaderText = "Večeře"
        Me.DataGridViewCheckBoxColumn11.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn11.Name = "DataGridViewCheckBoxColumn11"
        Me.DataGridViewCheckBoxColumn11.Width = 57
        '
        'DataGridViewTextBoxColumn16
        '
        Me.DataGridViewTextBoxColumn16.DataPropertyName = "VecerePocet"
        Me.DataGridViewTextBoxColumn16.HeaderText = "Večeře počet"
        Me.DataGridViewTextBoxColumn16.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16"
        Me.DataGridViewTextBoxColumn16.Width = 104
        '
        'DataGridViewCheckBoxColumn12
        '
        Me.DataGridViewCheckBoxColumn12.DataPropertyName = "Polopenze"
        Me.DataGridViewCheckBoxColumn12.HeaderText = "Polopenze"
        Me.DataGridViewCheckBoxColumn12.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn12.Name = "DataGridViewCheckBoxColumn12"
        Me.DataGridViewCheckBoxColumn12.Width = 78
        '
        'DataGridViewTextBoxColumn17
        '
        Me.DataGridViewTextBoxColumn17.DataPropertyName = "PolopenzePocet"
        Me.DataGridViewTextBoxColumn17.HeaderText = "Polopenze počet"
        Me.DataGridViewTextBoxColumn17.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17"
        Me.DataGridViewTextBoxColumn17.Width = 123
        '
        'DataGridViewCheckBoxColumn13
        '
        Me.DataGridViewCheckBoxColumn13.DataPropertyName = "PlnaPenze"
        Me.DataGridViewCheckBoxColumn13.HeaderText = "Plná penze"
        Me.DataGridViewCheckBoxColumn13.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn13.Name = "DataGridViewCheckBoxColumn13"
        Me.DataGridViewCheckBoxColumn13.Width = 72
        '
        'DataGridViewTextBoxColumn18
        '
        Me.DataGridViewTextBoxColumn18.DataPropertyName = "PlnaPenzePocet"
        Me.DataGridViewTextBoxColumn18.HeaderText = "Plná penze počet"
        Me.DataGridViewTextBoxColumn18.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18"
        Me.DataGridViewTextBoxColumn18.Width = 124
        '
        'DataGridViewCheckBoxColumn27
        '
        Me.DataGridViewCheckBoxColumn27.DataPropertyName = "AkceRestaurace"
        Me.DataGridViewCheckBoxColumn27.HeaderText = "Akce restaurace"
        Me.DataGridViewCheckBoxColumn27.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn27.Name = "DataGridViewCheckBoxColumn27"
        '
        'DataGridViewTextBoxColumn32
        '
        Me.DataGridViewTextBoxColumn32.DataPropertyName = "PocetOsobAkce"
        Me.DataGridViewTextBoxColumn32.HeaderText = "Počet osob akce"
        Me.DataGridViewTextBoxColumn32.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn32.Name = "DataGridViewTextBoxColumn32"
        Me.DataGridViewTextBoxColumn32.Width = 96
        '
        'DataGridViewCheckBoxColumn14
        '
        Me.DataGridViewCheckBoxColumn14.DataPropertyName = "GrilVelky"
        Me.DataGridViewCheckBoxColumn14.HeaderText = "Gril velký"
        Me.DataGridViewCheckBoxColumn14.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn14.Name = "DataGridViewCheckBoxColumn14"
        Me.DataGridViewCheckBoxColumn14.Width = 61
        '
        'DataGridViewCheckBoxColumn15
        '
        Me.DataGridViewCheckBoxColumn15.DataPropertyName = "GrilLavovy"
        Me.DataGridViewCheckBoxColumn15.HeaderText = "Gril lávový"
        Me.DataGridViewCheckBoxColumn15.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn15.Name = "DataGridViewCheckBoxColumn15"
        Me.DataGridViewCheckBoxColumn15.Width = 69
        '
        'DataGridViewCheckBoxColumn28
        '
        Me.DataGridViewCheckBoxColumn28.DataPropertyName = "Kotel"
        Me.DataGridViewCheckBoxColumn28.HeaderText = "Kotel"
        Me.DataGridViewCheckBoxColumn28.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn28.Name = "DataGridViewCheckBoxColumn28"
        Me.DataGridViewCheckBoxColumn28.Width = 43
        '
        'DataGridViewCheckBoxColumn16
        '
        Me.DataGridViewCheckBoxColumn16.DataPropertyName = "Topeniste"
        Me.DataGridViewCheckBoxColumn16.HeaderText = "Topeniště"
        Me.DataGridViewCheckBoxColumn16.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn16.Name = "DataGridViewCheckBoxColumn16"
        Me.DataGridViewCheckBoxColumn16.Width = 74
        '
        'DataGridViewCheckBoxColumn24
        '
        Me.DataGridViewCheckBoxColumn24.DataPropertyName = "Sal"
        Me.DataGridViewCheckBoxColumn24.HeaderText = "Sál"
        Me.DataGridViewCheckBoxColumn24.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn24.Name = "DataGridViewCheckBoxColumn24"
        Me.DataGridViewCheckBoxColumn24.Width = 33
        '
        'DataGridViewCheckBoxColumn6
        '
        Me.DataGridViewCheckBoxColumn6.DataPropertyName = "Projektor"
        Me.DataGridViewCheckBoxColumn6.HeaderText = "Projektor"
        Me.DataGridViewCheckBoxColumn6.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn6.Name = "DataGridViewCheckBoxColumn6"
        Me.DataGridViewCheckBoxColumn6.Width = 67
        '
        'DataGridViewCheckBoxColumn7
        '
        Me.DataGridViewCheckBoxColumn7.DataPropertyName = "Tabule"
        Me.DataGridViewCheckBoxColumn7.HeaderText = "Tabule"
        Me.DataGridViewCheckBoxColumn7.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn7.Name = "DataGridViewCheckBoxColumn7"
        Me.DataGridViewCheckBoxColumn7.Width = 56
        '
        'DataGridViewCheckBoxColumn3
        '
        Me.DataGridViewCheckBoxColumn3.DataPropertyName = "Kola"
        Me.DataGridViewCheckBoxColumn3.HeaderText = "Kola"
        Me.DataGridViewCheckBoxColumn3.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn3.Name = "DataGridViewCheckBoxColumn3"
        Me.DataGridViewCheckBoxColumn3.Width = 40
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "KolaPocet"
        Me.DataGridViewTextBoxColumn13.HeaderText = "Kola počet"
        Me.DataGridViewTextBoxColumn13.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.Width = 88
        '
        'DataGridViewCheckBoxColumn5
        '
        Me.DataGridViewCheckBoxColumn5.DataPropertyName = "DetskaPostylka"
        Me.DataGridViewCheckBoxColumn5.HeaderText = "Dětská postýlka"
        Me.DataGridViewCheckBoxColumn5.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn5.Name = "DataGridViewCheckBoxColumn5"
        Me.DataGridViewCheckBoxColumn5.Width = 99
        '
        'DataGridViewTextBoxColumn19
        '
        Me.DataGridViewTextBoxColumn19.DataPropertyName = "CenaGrilovani"
        Me.DataGridViewTextBoxColumn19.HeaderText = "Cena grilování"
        Me.DataGridViewTextBoxColumn19.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19"
        Me.DataGridViewTextBoxColumn19.Width = 108
        '
        'DataGridViewCheckBoxColumn17
        '
        Me.DataGridViewCheckBoxColumn17.DataPropertyName = "DalsiPozadavky"
        Me.DataGridViewCheckBoxColumn17.HeaderText = "Další požadavky"
        Me.DataGridViewCheckBoxColumn17.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn17.Name = "DataGridViewCheckBoxColumn17"
        Me.DataGridViewCheckBoxColumn17.Width = 103
        '
        'DataGridViewCheckBoxColumn18
        '
        Me.DataGridViewCheckBoxColumn18.DataPropertyName = "DalsiSluzby"
        Me.DataGridViewCheckBoxColumn18.HeaderText = "Další služby"
        Me.DataGridViewCheckBoxColumn18.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn18.Name = "DataGridViewCheckBoxColumn18"
        Me.DataGridViewCheckBoxColumn18.Width = 77
        '
        'DataGridViewTextBoxColumn20
        '
        Me.DataGridViewTextBoxColumn20.DataPropertyName = "txtDalsiSLuzby"
        Me.DataGridViewTextBoxColumn20.HeaderText = "txtDalsiSLuzby"
        Me.DataGridViewTextBoxColumn20.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn20.Name = "DataGridViewTextBoxColumn20"
        Me.DataGridViewTextBoxColumn20.Width = 119
        '
        'DataGridViewTextBoxColumn21
        '
        Me.DataGridViewTextBoxColumn21.DataPropertyName = "Poznamka"
        Me.DataGridViewTextBoxColumn21.HeaderText = "Poznámka"
        Me.DataGridViewTextBoxColumn21.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn21.Name = "DataGridViewTextBoxColumn21"
        Me.DataGridViewTextBoxColumn21.Width = 96
        '
        'DataGridViewTextBoxColumn22
        '
        Me.DataGridViewTextBoxColumn22.DataPropertyName = "ObjPrijata"
        Me.DataGridViewTextBoxColumn22.HeaderText = "ObjPrijata"
        Me.DataGridViewTextBoxColumn22.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn22.Name = "DataGridViewTextBoxColumn22"
        Me.DataGridViewTextBoxColumn22.Width = 91
        '
        'DataGridViewTextBoxColumn23
        '
        Me.DataGridViewTextBoxColumn23.DataPropertyName = "ID_ObjForma"
        Me.DataGridViewTextBoxColumn23.HeaderText = "ID_ObjForma"
        Me.DataGridViewTextBoxColumn23.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn23.Name = "DataGridViewTextBoxColumn23"
        Me.DataGridViewTextBoxColumn23.Width = 112
        '
        'DataGridViewCheckBoxColumn19
        '
        Me.DataGridViewCheckBoxColumn19.DataPropertyName = "OdpovedOdeslana"
        Me.DataGridViewCheckBoxColumn19.HeaderText = "OdpovedOdeslana"
        Me.DataGridViewCheckBoxColumn19.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn19.Name = "DataGridViewCheckBoxColumn19"
        Me.DataGridViewCheckBoxColumn19.Width = 129
        '
        'DataGridViewTextBoxColumn24
        '
        Me.DataGridViewTextBoxColumn24.DataPropertyName = "OdpovedOdeslanaDatum"
        Me.DataGridViewTextBoxColumn24.HeaderText = "OdpovedOdeslanaDatum"
        Me.DataGridViewTextBoxColumn24.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn24.Name = "DataGridViewTextBoxColumn24"
        Me.DataGridViewTextBoxColumn24.Width = 187
        '
        'DataGridViewTextBoxColumn25
        '
        Me.DataGridViewTextBoxColumn25.DataPropertyName = "ID_OdpovedOdeslanaForma"
        Me.DataGridViewTextBoxColumn25.HeaderText = "ID_OdpovedOdeslanaForma"
        Me.DataGridViewTextBoxColumn25.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn25.Name = "DataGridViewTextBoxColumn25"
        Me.DataGridViewTextBoxColumn25.Width = 207
        '
        'DataGridViewCheckBoxColumn20
        '
        Me.DataGridViewCheckBoxColumn20.DataPropertyName = "TestSluzeb"
        Me.DataGridViewCheckBoxColumn20.HeaderText = "TestSluzeb"
        Me.DataGridViewCheckBoxColumn20.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn20.Name = "DataGridViewCheckBoxColumn20"
        Me.DataGridViewCheckBoxColumn20.Width = 81
        '
        'DataGridViewCheckBoxColumn21
        '
        Me.DataGridViewCheckBoxColumn21.DataPropertyName = "Zobrazit"
        Me.DataGridViewCheckBoxColumn21.HeaderText = "Zobrazit"
        Me.DataGridViewCheckBoxColumn21.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn21.Name = "DataGridViewCheckBoxColumn21"
        Me.DataGridViewCheckBoxColumn21.Width = 61
        '
        'DataGridViewCheckBoxColumn22
        '
        Me.DataGridViewCheckBoxColumn22.DataPropertyName = "Zruseno"
        Me.DataGridViewCheckBoxColumn22.HeaderText = "Zrušeno"
        Me.DataGridViewCheckBoxColumn22.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn22.Name = "DataGridViewCheckBoxColumn22"
        Me.DataGridViewCheckBoxColumn22.Width = 62
        '
        'DataGridViewTextBoxColumn26
        '
        Me.DataGridViewTextBoxColumn26.DataPropertyName = "ZrusenoDne"
        Me.DataGridViewTextBoxColumn26.HeaderText = "ZrusenoDne"
        Me.DataGridViewTextBoxColumn26.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn26.Name = "DataGridViewTextBoxColumn26"
        Me.DataGridViewTextBoxColumn26.Width = 106
        '
        'DataGridViewTextBoxColumn27
        '
        Me.DataGridViewTextBoxColumn27.DataPropertyName = "ZalohaVyzadana"
        Me.DataGridViewTextBoxColumn27.HeaderText = "ZalohaVyzadana"
        Me.DataGridViewTextBoxColumn27.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn27.Name = "DataGridViewTextBoxColumn27"
        Me.DataGridViewTextBoxColumn27.Width = 135
        '
        'DataGridViewTextBoxColumn28
        '
        Me.DataGridViewTextBoxColumn28.DataPropertyName = "ZalohaZaplacena"
        Me.DataGridViewTextBoxColumn28.HeaderText = "ZalohaZaplacena"
        Me.DataGridViewTextBoxColumn28.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn28.Name = "DataGridViewTextBoxColumn28"
        Me.DataGridViewTextBoxColumn28.Width = 139
        '
        'ZavaznePozadavek
        '
        Me.ZavaznePozadavek.DataPropertyName = "ZavaznePozadavek"
        Me.ZavaznePozadavek.HeaderText = "Požadavek na závazné potvrzení"
        Me.ZavaznePozadavek.MinimumWidth = 8
        Me.ZavaznePozadavek.Name = "ZavaznePozadavek"
        Me.ZavaznePozadavek.Width = 141
        '
        'ZavaznePozadavekDatum
        '
        Me.ZavaznePozadavekDatum.DataPropertyName = "ZavaznePozadavekDatum"
        Me.ZavaznePozadavekDatum.HeaderText = "Datum požadavku na závazné potvrzení"
        Me.ZavaznePozadavekDatum.MinimumWidth = 8
        Me.ZavaznePozadavekDatum.Name = "ZavaznePozadavekDatum"
        Me.ZavaznePozadavekDatum.Width = 196
        '
        'DataGridViewCheckBoxColumn23
        '
        Me.DataGridViewCheckBoxColumn23.DataPropertyName = "Zavazne"
        Me.DataGridViewCheckBoxColumn23.HeaderText = "Závazne"
        Me.DataGridViewCheckBoxColumn23.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn23.Name = "DataGridViewCheckBoxColumn23"
        Me.DataGridViewCheckBoxColumn23.Width = 65
        '
        'DataGridViewTextBoxColumn29
        '
        Me.DataGridViewTextBoxColumn29.DataPropertyName = "ZavazneText"
        Me.DataGridViewTextBoxColumn29.HeaderText = "ZavazneText"
        Me.DataGridViewTextBoxColumn29.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn29.Name = "DataGridViewTextBoxColumn29"
        Me.DataGridViewTextBoxColumn29.Width = 110
        '
        'DataGridViewTextBoxColumn30
        '
        Me.DataGridViewTextBoxColumn30.DataPropertyName = "ZavazneDatum"
        Me.DataGridViewTextBoxColumn30.HeaderText = "ZavazneDatum"
        Me.DataGridViewTextBoxColumn30.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn30.Name = "DataGridViewTextBoxColumn30"
        Me.DataGridViewTextBoxColumn30.Width = 123
        '
        'DataGridViewTextBoxColumn31
        '
        Me.DataGridViewTextBoxColumn31.DataPropertyName = "ID_ZavazneForma"
        Me.DataGridViewTextBoxColumn31.HeaderText = "ID_ZavazneForma"
        Me.DataGridViewTextBoxColumn31.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn31.Name = "DataGridViewTextBoxColumn31"
        Me.DataGridViewTextBoxColumn31.Width = 143
        '
        'DataGridViewCheckBoxColumn25
        '
        Me.DataGridViewCheckBoxColumn25.DataPropertyName = "Zaplaceno"
        Me.DataGridViewCheckBoxColumn25.HeaderText = "Zaplaceno"
        Me.DataGridViewCheckBoxColumn25.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn25.Name = "DataGridViewCheckBoxColumn25"
        Me.DataGridViewCheckBoxColumn25.Width = 78
        '
        'DataGridViewCheckBoxColumn26
        '
        Me.DataGridViewCheckBoxColumn26.DataPropertyName = "Calendar"
        Me.DataGridViewCheckBoxColumn26.HeaderText = "Calendar"
        Me.DataGridViewCheckBoxColumn26.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn26.Name = "DataGridViewCheckBoxColumn26"
        Me.DataGridViewCheckBoxColumn26.Width = 68
        '
        'DatumLibor
        '
        Me.DatumLibor.DataPropertyName = "DatumLibor"
        Me.DatumLibor.HeaderText = "Projednáno s Liborem"
        Me.DatumLibor.MinimumWidth = 8
        Me.DatumLibor.Name = "DatumLibor"
        Me.DatumLibor.Width = 106
        '
        'StatistickyVykaz
        '
        Me.StatistickyVykaz.DataPropertyName = "StatistickyVykaz"
        Me.StatistickyVykaz.HeaderText = "Statistický výkaz"
        Me.StatistickyVykaz.MinimumWidth = 8
        Me.StatistickyVykaz.Name = "StatistickyVykaz"
        '
        'KontrolaPrekroceniPoctuLuzek
        '
        Me.KontrolaPrekroceniPoctuLuzek.DataPropertyName = "KontrolaPrekroceniPoctuLuzek"
        Me.KontrolaPrekroceniPoctuLuzek.HeaderText = "Kontrola překročení počtu lůžek"
        Me.KontrolaPrekroceniPoctuLuzek.MinimumWidth = 8
        Me.KontrolaPrekroceniPoctuLuzek.Name = "KontrolaPrekroceniPoctuLuzek"
        Me.KontrolaPrekroceniPoctuLuzek.Width = 151
        '
        'Svatba
        '
        Me.Svatba.DataPropertyName = "Svatba"
        Me.Svatba.HeaderText = "Svatba"
        Me.Svatba.MinimumWidth = 8
        Me.Svatba.Name = "Svatba"
        Me.Svatba.Width = 56
        '
        'SvatbaVMiste
        '
        Me.SvatbaVMiste.DataPropertyName = "SvatbaVMiste"
        Me.SvatbaVMiste.HeaderText = "SvatbaVMiste"
        Me.SvatbaVMiste.MinimumWidth = 8
        Me.SvatbaVMiste.Name = "SvatbaVMiste"
        Me.SvatbaVMiste.Width = 97
        '
        'Najem
        '
        Me.Najem.DataPropertyName = "Najem"
        Me.Najem.HeaderText = "Najem"
        Me.Najem.MinimumWidth = 8
        Me.Najem.Name = "Najem"
        Me.Najem.Width = 53
        '
        'Tubus
        '
        Me.Tubus.DataPropertyName = "Tubus"
        Me.Tubus.HeaderText = "Tubus"
        Me.Tubus.MinimumWidth = 8
        Me.Tubus.Name = "Tubus"
        Me.Tubus.Width = 51
        '
        'Oslava
        '
        Me.Oslava.DataPropertyName = "Oslava"
        Me.Oslava.HeaderText = "Oslava"
        Me.Oslava.MinimumWidth = 8
        Me.Oslava.Name = "Oslava"
        Me.Oslava.Width = 56
        '
        'VyberProUbytKnihu
        '
        Me.VyberProUbytKnihu.DataPropertyName = "VyberProUbytKnihu"
        Me.VyberProUbytKnihu.HeaderText = "VyberProUbytKnihu"
        Me.VyberProUbytKnihu.MinimumWidth = 8
        Me.VyberProUbytKnihu.Name = "VyberProUbytKnihu"
        Me.VyberProUbytKnihu.Width = 130
        '
        'TblObjednavkaTableAdapter
        '
        Me.TblObjednavkaTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.tblObjednavkaTableAdapter = Me.TblObjednavkaTableAdapter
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
        Me.TableAdapterManager.tblZakaznikTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'ServisObjednavka
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(898, 468)
        Me.Controls.Add(Me.TblObjednavkaDataGridView)
        Me.Controls.Add(Me.TblObjednavkaBindingNavigator)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Name = "ServisObjednavka"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Servis - Objednávky"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.TblObjednavkaBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblObjednavkaBindingNavigator.ResumeLayout(False)
        Me.TblObjednavkaBindingNavigator.PerformLayout()
        CType(Me.TblObjednavkaBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblObjednavkaDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataPenzionDataSet As DataPenzionDataSet
    Friend WithEvents TblObjednavkaBindingSource As BindingSource
    Friend WithEvents TblObjednavkaTableAdapter As DataPenzionDataSetTableAdapters.tblObjednavkaTableAdapter
    Friend WithEvents TableAdapterManager As DataPenzionDataSetTableAdapters.TableAdapterManager
    Friend WithEvents TblObjednavkaBindingNavigator As BindingNavigator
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
    Friend WithEvents TblObjednavkaBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents TblObjednavkaDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn1 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn2 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn4 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn8 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn9 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn10 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn11 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn16 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn12 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn17 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn13 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn27 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn32 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn14 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn15 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn28 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn16 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn24 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn6 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn7 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn3 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn5 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn19 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn17 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn18 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn20 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn21 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn22 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn23 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn19 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn24 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn25 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn20 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn21 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn22 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn26 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn27 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn28 As DataGridViewTextBoxColumn
    Friend WithEvents ZavaznePozadavek As DataGridViewCheckBoxColumn
    Friend WithEvents ZavaznePozadavekDatum As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn23 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn29 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn30 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn31 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn25 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn26 As DataGridViewCheckBoxColumn
    Friend WithEvents DatumLibor As DataGridViewTextBoxColumn
    Friend WithEvents StatistickyVykaz As DataGridViewCheckBoxColumn
    Friend WithEvents KontrolaPrekroceniPoctuLuzek As DataGridViewCheckBoxColumn
    Friend WithEvents Svatba As DataGridViewCheckBoxColumn
    Friend WithEvents SvatbaVMiste As DataGridViewCheckBoxColumn
    Friend WithEvents Najem As DataGridViewCheckBoxColumn
    Friend WithEvents Tubus As DataGridViewCheckBoxColumn
    Friend WithEvents Oslava As DataGridViewCheckBoxColumn
    Friend WithEvents VyberProUbytKnihu As DataGridViewCheckBoxColumn
End Class
