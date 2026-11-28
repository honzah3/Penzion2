<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Administrace2
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Administrace2))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.TblAdminBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.TblAdminBindingSource = New System.Windows.Forms.BindingSource(Me.components)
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
        Me.TblAdminBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.TblAdminDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PravoAdmina = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.Lite = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.RegPravaBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.RegPravaBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Sluzby = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.Ceniky = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.Zalohovani = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.Prepinace = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.KontrolaDatProUK = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.VyberProStatVykaz = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.Trzby = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.BBB = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.Logy = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ButtonPlnyPristup = New System.Windows.Forms.Button()
        Me.ButtonJenProCteni = New System.Windows.Forms.Button()
        Me.ButtonZadnyPristup = New System.Windows.Forms.Button()
        Me.ButtonAdministrace1 = New System.Windows.Forms.Button()
        Me.RegPravaDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TblAdminTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblAdminTableAdapter()
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
        Me.RegPravaTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.regPravaTableAdapter()
        CType(Me.TblAdminBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblAdminBindingNavigator.SuspendLayout()
        CType(Me.TblAdminBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblAdminDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegPravaBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegPravaBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegPravaDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TblAdminBindingNavigator
        '
        Me.TblAdminBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.TblAdminBindingNavigator.BindingSource = Me.TblAdminBindingSource
        Me.TblAdminBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TblAdminBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.TblAdminBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.TblAdminBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.TblAdminBindingNavigatorSaveItem})
        Me.TblAdminBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TblAdminBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TblAdminBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TblAdminBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TblAdminBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TblAdminBindingNavigator.Name = "TblAdminBindingNavigator"
        Me.TblAdminBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 2, 0)
        Me.TblAdminBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TblAdminBindingNavigator.Size = New System.Drawing.Size(1092, 21)
        Me.TblAdminBindingNavigator.TabIndex = 0
        Me.TblAdminBindingNavigator.Text = "BindingNavigator1"
        Me.TblAdminBindingNavigator.Visible = False
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(28, 18)
        Me.BindingNavigatorAddNewItem.Text = "Add new"
        '
        'TblAdminBindingSource
        '
        Me.TblAdminBindingSource.DataMember = "tblAdmin"
        Me.TblAdminBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'DataPenzionDataSet
        '
        Me.DataPenzionDataSet.DataSetName = "DataPenzionDataSet"
        Me.DataPenzionDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(29, 18)
        Me.BindingNavigatorCountItem.Text = "z {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Total number of items"
        '
        'BindingNavigatorDeleteItem
        '
        Me.BindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorDeleteItem.Image = CType(resources.GetObject("BindingNavigatorDeleteItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorDeleteItem.Name = "BindingNavigatorDeleteItem"
        Me.BindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorDeleteItem.Size = New System.Drawing.Size(28, 18)
        Me.BindingNavigatorDeleteItem.Text = "Delete"
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(28, 18)
        Me.BindingNavigatorMoveFirstItem.Text = "Move first"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(28, 18)
        Me.BindingNavigatorMovePreviousItem.Text = "Move previous"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 21)
        '
        'BindingNavigatorPositionItem
        '
        Me.BindingNavigatorPositionItem.AccessibleName = "Position"
        Me.BindingNavigatorPositionItem.AutoSize = False
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(50, 23)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.ToolTipText = "Current position"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator1"
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 21)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(28, 18)
        Me.BindingNavigatorMoveNextItem.Text = "Move next"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(28, 18)
        Me.BindingNavigatorMoveLastItem.Text = "Move last"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 21)
        '
        'TblAdminBindingNavigatorSaveItem
        '
        Me.TblAdminBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TblAdminBindingNavigatorSaveItem.Image = CType(resources.GetObject("TblAdminBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TblAdminBindingNavigatorSaveItem.Name = "TblAdminBindingNavigatorSaveItem"
        Me.TblAdminBindingNavigatorSaveItem.Size = New System.Drawing.Size(28, 18)
        Me.TblAdminBindingNavigatorSaveItem.Text = "Save Data"
        '
        'TblAdminDataGridView
        '
        Me.TblAdminDataGridView.AllowUserToAddRows = False
        Me.TblAdminDataGridView.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TblAdminDataGridView.AutoGenerateColumns = False
        Me.TblAdminDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.TblAdminDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.TblAdminDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.TblAdminDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.PravoAdmina, Me.Lite, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.Sluzby, Me.Ceniky, Me.DataGridViewTextBoxColumn12, Me.Zalohovani, Me.DataGridViewTextBoxColumn10, Me.Prepinace, Me.KontrolaDatProUK, Me.VyberProStatVykaz, Me.Trzby, Me.BBB, Me.Logy})
        Me.TblAdminDataGridView.DataSource = Me.TblAdminBindingSource
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.TblAdminDataGridView.DefaultCellStyle = DataGridViewCellStyle2
        Me.TblAdminDataGridView.Enabled = False
        Me.TblAdminDataGridView.Location = New System.Drawing.Point(0, -2)
        Me.TblAdminDataGridView.Name = "TblAdminDataGridView"
        Me.TblAdminDataGridView.ReadOnly = True
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.TblAdminDataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.TblAdminDataGridView.RowHeadersVisible = False
        Me.TblAdminDataGridView.RowHeadersWidth = 62
        Me.TblAdminDataGridView.Size = New System.Drawing.Size(909, 713)
        Me.TblAdminDataGridView.TabIndex = 1
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "ID"
        Me.DataGridViewTextBoxColumn1.HeaderText = "ID"
        Me.DataGridViewTextBoxColumn1.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.Visible = False
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "Prijmeni"
        Me.DataGridViewTextBoxColumn2.HeaderText = "Příjmení"
        Me.DataGridViewTextBoxColumn2.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "Jmeno"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Jméno"
        Me.DataGridViewTextBoxColumn3.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "Login"
        Me.DataGridViewTextBoxColumn5.HeaderText = "Login"
        Me.DataGridViewTextBoxColumn5.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "Heslo"
        Me.DataGridViewTextBoxColumn6.HeaderText = "Heslo"
        Me.DataGridViewTextBoxColumn6.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'PravoAdmina
        '
        Me.PravoAdmina.DataPropertyName = "PravoAdmina"
        Me.PravoAdmina.HeaderText = "Právo administrace"
        Me.PravoAdmina.MinimumWidth = 8
        Me.PravoAdmina.Name = "PravoAdmina"
        Me.PravoAdmina.ReadOnly = True
        '
        'Lite
        '
        Me.Lite.DataPropertyName = "Lite"
        Me.Lite.HeaderText = "Verze Lite"
        Me.Lite.MinimumWidth = 8
        Me.Lite.Name = "Lite"
        Me.Lite.ReadOnly = True
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "Zakaznik"
        Me.DataGridViewTextBoxColumn8.DataSource = Me.RegPravaBindingSource1
        Me.DataGridViewTextBoxColumn8.DisplayMember = "Pravo"
        Me.DataGridViewTextBoxColumn8.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox
        Me.DataGridViewTextBoxColumn8.DisplayStyleForCurrentCellOnly = True
        Me.DataGridViewTextBoxColumn8.HeaderText = "Zákazník"
        Me.DataGridViewTextBoxColumn8.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        Me.DataGridViewTextBoxColumn8.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn8.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DataGridViewTextBoxColumn8.ValueMember = "ID"
        '
        'RegPravaBindingSource1
        '
        Me.RegPravaBindingSource1.DataMember = "regPrava"
        Me.RegPravaBindingSource1.DataSource = Me.DataPenzionDataSet
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "Objednavky"
        Me.DataGridViewTextBoxColumn9.DataSource = Me.RegPravaBindingSource
        Me.DataGridViewTextBoxColumn9.DisplayMember = "Pravo"
        Me.DataGridViewTextBoxColumn9.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox
        Me.DataGridViewTextBoxColumn9.DisplayStyleForCurrentCellOnly = True
        Me.DataGridViewTextBoxColumn9.HeaderText = "Objednávky"
        Me.DataGridViewTextBoxColumn9.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.ReadOnly = True
        Me.DataGridViewTextBoxColumn9.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn9.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DataGridViewTextBoxColumn9.ToolTipText = "Objednávky, obsazenost, platby"
        Me.DataGridViewTextBoxColumn9.ValueMember = "ID"
        '
        'RegPravaBindingSource
        '
        Me.RegPravaBindingSource.DataMember = "regPrava"
        Me.RegPravaBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'Sluzby
        '
        Me.Sluzby.DataPropertyName = "Sluzby"
        Me.Sluzby.DataSource = Me.RegPravaBindingSource
        Me.Sluzby.DisplayMember = "Pravo"
        Me.Sluzby.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox
        Me.Sluzby.DisplayStyleForCurrentCellOnly = True
        Me.Sluzby.HeaderText = "Služby"
        Me.Sluzby.MinimumWidth = 8
        Me.Sluzby.Name = "Sluzby"
        Me.Sluzby.ReadOnly = True
        Me.Sluzby.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Sluzby.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.Sluzby.ValueMember = "ID"
        '
        'Ceniky
        '
        Me.Ceniky.DataPropertyName = "Ceniky"
        Me.Ceniky.DataSource = Me.RegPravaBindingSource
        Me.Ceniky.DisplayMember = "Pravo"
        Me.Ceniky.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox
        Me.Ceniky.DisplayStyleForCurrentCellOnly = True
        Me.Ceniky.HeaderText = "Ceníky"
        Me.Ceniky.MinimumWidth = 8
        Me.Ceniky.Name = "Ceniky"
        Me.Ceniky.ReadOnly = True
        Me.Ceniky.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Ceniky.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.Ceniky.ValueMember = "ID"
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "Identifikace"
        Me.DataGridViewTextBoxColumn12.DataSource = Me.RegPravaBindingSource
        Me.DataGridViewTextBoxColumn12.DisplayMember = "Pravo"
        Me.DataGridViewTextBoxColumn12.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox
        Me.DataGridViewTextBoxColumn12.DisplayStyleForCurrentCellOnly = True
        Me.DataGridViewTextBoxColumn12.HeaderText = "Identifikace"
        Me.DataGridViewTextBoxColumn12.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.ReadOnly = True
        Me.DataGridViewTextBoxColumn12.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn12.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DataGridViewTextBoxColumn12.ValueMember = "ID"
        '
        'Zalohovani
        '
        Me.Zalohovani.DataPropertyName = "Zalohovani"
        Me.Zalohovani.DataSource = Me.RegPravaBindingSource
        Me.Zalohovani.DisplayMember = "Pravo"
        Me.Zalohovani.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox
        Me.Zalohovani.DisplayStyleForCurrentCellOnly = True
        Me.Zalohovani.HeaderText = "Zálohovaní"
        Me.Zalohovani.MinimumWidth = 8
        Me.Zalohovani.Name = "Zalohovani"
        Me.Zalohovani.ReadOnly = True
        Me.Zalohovani.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Zalohovani.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.Zalohovani.ValueMember = "ID"
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "Ciselniky"
        Me.DataGridViewTextBoxColumn10.DataSource = Me.RegPravaBindingSource
        Me.DataGridViewTextBoxColumn10.DisplayMember = "Pravo"
        Me.DataGridViewTextBoxColumn10.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox
        Me.DataGridViewTextBoxColumn10.DisplayStyleForCurrentCellOnly = True
        Me.DataGridViewTextBoxColumn10.HeaderText = "Číselníky"
        Me.DataGridViewTextBoxColumn10.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        Me.DataGridViewTextBoxColumn10.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn10.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DataGridViewTextBoxColumn10.ValueMember = "ID"
        '
        'Prepinace
        '
        Me.Prepinace.DataPropertyName = "Prepinace"
        Me.Prepinace.DataSource = Me.RegPravaBindingSource
        Me.Prepinace.DisplayMember = "Pravo"
        Me.Prepinace.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox
        Me.Prepinace.DisplayStyleForCurrentCellOnly = True
        Me.Prepinace.HeaderText = "Přepínače"
        Me.Prepinace.MinimumWidth = 8
        Me.Prepinace.Name = "Prepinace"
        Me.Prepinace.ReadOnly = True
        Me.Prepinace.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Prepinace.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.Prepinace.ValueMember = "ID"
        '
        'KontrolaDatProUK
        '
        Me.KontrolaDatProUK.DataPropertyName = "KontrolaDatProUK"
        Me.KontrolaDatProUK.DataSource = Me.RegPravaBindingSource
        Me.KontrolaDatProUK.DisplayMember = "Pravo"
        Me.KontrolaDatProUK.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox
        Me.KontrolaDatProUK.DisplayStyleForCurrentCellOnly = True
        Me.KontrolaDatProUK.HeaderText = "Ubytovací kniha"
        Me.KontrolaDatProUK.MinimumWidth = 8
        Me.KontrolaDatProUK.Name = "KontrolaDatProUK"
        Me.KontrolaDatProUK.ReadOnly = True
        Me.KontrolaDatProUK.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.KontrolaDatProUK.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.KontrolaDatProUK.ToolTipText = "Kontrola dat pro Ubytovací knihu"
        Me.KontrolaDatProUK.ValueMember = "ID"
        '
        'VyberProStatVykaz
        '
        Me.VyberProStatVykaz.DataPropertyName = "VyberProStatVykaz"
        Me.VyberProStatVykaz.DataSource = Me.RegPravaBindingSource
        Me.VyberProStatVykaz.DisplayMember = "Pravo"
        Me.VyberProStatVykaz.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox
        Me.VyberProStatVykaz.DisplayStyleForCurrentCellOnly = True
        Me.VyberProStatVykaz.HeaderText = "Statistický výkaz"
        Me.VyberProStatVykaz.MinimumWidth = 8
        Me.VyberProStatVykaz.Name = "VyberProStatVykaz"
        Me.VyberProStatVykaz.ReadOnly = True
        Me.VyberProStatVykaz.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.VyberProStatVykaz.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.VyberProStatVykaz.ToolTipText = "Výběr dat pro Statistický výkaz"
        Me.VyberProStatVykaz.ValueMember = "ID"
        '
        'Trzby
        '
        Me.Trzby.DataPropertyName = "Trzby"
        Me.Trzby.DataSource = Me.RegPravaBindingSource
        Me.Trzby.DisplayMember = "Pravo"
        Me.Trzby.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox
        Me.Trzby.DisplayStyleForCurrentCellOnly = True
        Me.Trzby.HeaderText = "Tržby"
        Me.Trzby.MinimumWidth = 8
        Me.Trzby.Name = "Trzby"
        Me.Trzby.ReadOnly = True
        Me.Trzby.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Trzby.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.Trzby.ValueMember = "ID"
        '
        'BBB
        '
        Me.BBB.DataPropertyName = "BBB"
        Me.BBB.DataSource = Me.RegPravaBindingSource
        Me.BBB.DisplayMember = "Pravo"
        Me.BBB.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox
        Me.BBB.DisplayStyleForCurrentCellOnly = True
        Me.BBB.HeaderText = "Celková kontrola dat"
        Me.BBB.MinimumWidth = 8
        Me.BBB.Name = "BBB"
        Me.BBB.ReadOnly = True
        Me.BBB.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.BBB.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.BBB.ValueMember = "ID"
        '
        'Logy
        '
        Me.Logy.DataPropertyName = "Logy"
        Me.Logy.DataSource = Me.RegPravaBindingSource
        Me.Logy.DisplayMember = "Pravo"
        Me.Logy.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox
        Me.Logy.DisplayStyleForCurrentCellOnly = True
        Me.Logy.HeaderText = "Logy"
        Me.Logy.MinimumWidth = 8
        Me.Logy.Name = "Logy"
        Me.Logy.ReadOnly = True
        Me.Logy.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Logy.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.Logy.ValueMember = "ID"
        '
        'ButtonKonec
        '
        Me.ButtonKonec.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(946, 580)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(115, 60)
        Me.ButtonKonec.TabIndex = 2
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label1.Location = New System.Drawing.Point(943, 40)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(130, 16)
        Me.Label1.TabIndex = 7
        Me.Label1.Tag = "NoScale"
        Me.Label1.Text = "Rychlé nastavení:"
        '
        'ButtonPlnyPristup
        '
        Me.ButtonPlnyPristup.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonPlnyPristup.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPlnyPristup.Location = New System.Drawing.Point(946, 61)
        Me.ButtonPlnyPristup.Name = "ButtonPlnyPristup"
        Me.ButtonPlnyPristup.Size = New System.Drawing.Size(115, 60)
        Me.ButtonPlnyPristup.TabIndex = 8
        Me.ButtonPlnyPristup.Text = "Plný přístup"
        Me.ButtonPlnyPristup.UseVisualStyleBackColor = True
        '
        'ButtonJenProCteni
        '
        Me.ButtonJenProCteni.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonJenProCteni.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonJenProCteni.Location = New System.Drawing.Point(946, 127)
        Me.ButtonJenProCteni.Name = "ButtonJenProCteni"
        Me.ButtonJenProCteni.Size = New System.Drawing.Size(115, 60)
        Me.ButtonJenProCteni.TabIndex = 9
        Me.ButtonJenProCteni.Text = "Jen pro čtení"
        Me.ButtonJenProCteni.UseVisualStyleBackColor = True
        '
        'ButtonZadnyPristup
        '
        Me.ButtonZadnyPristup.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonZadnyPristup.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonZadnyPristup.Location = New System.Drawing.Point(946, 193)
        Me.ButtonZadnyPristup.Name = "ButtonZadnyPristup"
        Me.ButtonZadnyPristup.Size = New System.Drawing.Size(115, 60)
        Me.ButtonZadnyPristup.TabIndex = 10
        Me.ButtonZadnyPristup.Text = "Žádný přístup"
        Me.ButtonZadnyPristup.UseVisualStyleBackColor = True
        '
        'ButtonAdministrace1
        '
        Me.ButtonAdministrace1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonAdministrace1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonAdministrace1.Location = New System.Drawing.Point(946, 502)
        Me.ButtonAdministrace1.Name = "ButtonAdministrace1"
        Me.ButtonAdministrace1.Size = New System.Drawing.Size(115, 60)
        Me.ButtonAdministrace1.TabIndex = 11
        Me.ButtonAdministrace1.Text = "Administrace uživatelů"
        Me.ButtonAdministrace1.UseVisualStyleBackColor = False
        '
        'RegPravaDataGridView
        '
        Me.RegPravaDataGridView.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.RegPravaDataGridView.AutoGenerateColumns = False
        Me.RegPravaDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.RegPravaDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn14})
        Me.RegPravaDataGridView.DataSource = Me.RegPravaBindingSource
        Me.RegPravaDataGridView.Enabled = False
        Me.RegPravaDataGridView.Location = New System.Drawing.Point(946, 298)
        Me.RegPravaDataGridView.Margin = New System.Windows.Forms.Padding(2)
        Me.RegPravaDataGridView.Name = "RegPravaDataGridView"
        Me.RegPravaDataGridView.ReadOnly = True
        Me.RegPravaDataGridView.RowHeadersVisible = False
        Me.RegPravaDataGridView.RowHeadersWidth = 62
        Me.RegPravaDataGridView.RowTemplate.Height = 28
        Me.RegPravaDataGridView.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.RegPravaDataGridView.Size = New System.Drawing.Size(135, 182)
        Me.RegPravaDataGridView.TabIndex = 11
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "ID"
        Me.DataGridViewTextBoxColumn4.HeaderText = "ID"
        Me.DataGridViewTextBoxColumn4.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        Me.DataGridViewTextBoxColumn4.Width = 30
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "Pravo"
        Me.DataGridViewTextBoxColumn7.HeaderText = "Právo"
        Me.DataGridViewTextBoxColumn7.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "Filter"
        Me.DataGridViewTextBoxColumn13.HeaderText = "Filter"
        Me.DataGridViewTextBoxColumn13.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.ReadOnly = True
        Me.DataGridViewTextBoxColumn13.Visible = False
        Me.DataGridViewTextBoxColumn13.Width = 150
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "Razeni"
        Me.DataGridViewTextBoxColumn14.HeaderText = "Razeni"
        Me.DataGridViewTextBoxColumn14.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        Me.DataGridViewTextBoxColumn14.ReadOnly = True
        Me.DataGridViewTextBoxColumn14.Visible = False
        Me.DataGridViewTextBoxColumn14.Width = 150
        '
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label2.Location = New System.Drawing.Point(943, 274)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(72, 16)
        Me.Label2.TabIndex = 12
        Me.Label2.Tag = "NoScale"
        Me.Label2.Text = "Legenda:"
        '
        'TblAdminTableAdapter
        '
        Me.TblAdminTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.regPravaTableAdapter = Me.RegPravaTableAdapter
        Me.TableAdapterManager.regPredvolbyTableAdapter = Nothing
        Me.TableAdapterManager.regTypPokojeTableAdapter = Nothing
        Me.TableAdapterManager.regZakaznikKategorieTableAdapter = Nothing
        Me.TableAdapterManager.regZemeTableAdapter = Nothing
        Me.TableAdapterManager.regZpusobUhradyTableAdapter = Nothing
        Me.TableAdapterManager.tblAdminTableAdapter = Me.TblAdminTableAdapter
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
        Me.TableAdapterManager.tblZakaznikTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'RegPravaTableAdapter
        '
        Me.RegPravaTableAdapter.ClearBeforeFill = True
        '
        'Administrace2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.AutoSize = True
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(1092, 711)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.RegPravaDataGridView)
        Me.Controls.Add(Me.ButtonAdministrace1)
        Me.Controls.Add(Me.ButtonZadnyPristup)
        Me.Controls.Add(Me.ButtonJenProCteni)
        Me.Controls.Add(Me.ButtonPlnyPristup)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(Me.TblAdminDataGridView)
        Me.Controls.Add(Me.TblAdminBindingNavigator)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Name = "Administrace2"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Přehled administrace uživatelů (jen pro čtení)"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.TblAdminBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblAdminBindingNavigator.ResumeLayout(False)
        Me.TblAdminBindingNavigator.PerformLayout()
        CType(Me.TblAdminBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblAdminDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegPravaBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegPravaBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegPravaDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataPenzionDataSet As WindowsApplication1.DataPenzionDataSet
    Friend WithEvents TblAdminBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TblAdminTableAdapter As WindowsApplication1.DataPenzionDataSetTableAdapters.tblAdminTableAdapter
    Friend WithEvents TableAdapterManager As WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager
    Friend WithEvents TblAdminBindingNavigator As System.Windows.Forms.BindingNavigator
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
    Friend WithEvents TblAdminBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents TblAdminDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents ButtonKonec As System.Windows.Forms.Button
    Friend WithEvents RegPravaTableAdapter As WindowsApplication1.DataPenzionDataSetTableAdapters.regPravaTableAdapter
    Friend WithEvents RegPravaBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents ButtonPlnyPristup As System.Windows.Forms.Button
    Friend WithEvents ButtonJenProCteni As System.Windows.Forms.Button
    Friend WithEvents ButtonZadnyPristup As System.Windows.Forms.Button
    Friend WithEvents DataGridViewTextBoxColumn11 As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents ButtonAdministrace1 As System.Windows.Forms.Button
    Friend WithEvents RegPravaDataGridView As DataGridView
    Friend WithEvents RegPravaBindingSource1 As BindingSource
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As DataGridViewTextBoxColumn
    Friend WithEvents Label2 As Label
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents PravoAdmina As DataGridViewCheckBoxColumn
    Friend WithEvents Lite As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewComboBoxColumn
    Friend WithEvents Sluzby As DataGridViewComboBoxColumn
    Friend WithEvents Ceniky As DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewComboBoxColumn
    Friend WithEvents Zalohovani As DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewComboBoxColumn
    Friend WithEvents Prepinace As DataGridViewComboBoxColumn
    Friend WithEvents KontrolaDatProUK As DataGridViewComboBoxColumn
    Friend WithEvents VyberProStatVykaz As DataGridViewComboBoxColumn
    Friend WithEvents Trzby As DataGridViewComboBoxColumn
    Friend WithEvents BBB As DataGridViewComboBoxColumn
    Friend WithEvents Logy As DataGridViewComboBoxColumn
End Class
