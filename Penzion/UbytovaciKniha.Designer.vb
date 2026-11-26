<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UbytovaciKniha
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UbytovaciKniha))
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.QryUbytovaciKnihaBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.QryUbytovaciKnihaBindingSource = New System.Windows.Forms.BindingSource(Me.components)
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
        Me.QryUbytovaciKnihaBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.QryUbytovaciKnihaDataGridView = New System.Windows.Forms.DataGridView()
        Me.Prijmeni = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Jmeno = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DatumOd = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DatumDo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DatumNarozeniDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CisloOPDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ZemeDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UliceDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PSCDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MestoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ID_Budova = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.RegBudovyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Pokoje1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.VyberProUbytKnihu = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.ButtonPoplatek = New System.Windows.Forms.Button()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.ButtonTisk = New System.Windows.Forms.Button()
        Me.ButtonTiskPoplatek = New System.Windows.Forms.Button()
        Me.QryUbytovaciKnihaTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.qryUbytovaciKnihaTableAdapter()
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
        Me.RegBudovyTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.regBudovyTableAdapter()
        CType(Me.QryUbytovaciKnihaBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.QryUbytovaciKnihaBindingNavigator.SuspendLayout()
        CType(Me.QryUbytovaciKnihaBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.QryUbytovaciKnihaDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegBudovyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'QryUbytovaciKnihaBindingNavigator
        '
        Me.QryUbytovaciKnihaBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.QryUbytovaciKnihaBindingNavigator.BindingSource = Me.QryUbytovaciKnihaBindingSource
        Me.QryUbytovaciKnihaBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.QryUbytovaciKnihaBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.QryUbytovaciKnihaBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.QryUbytovaciKnihaBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.QryUbytovaciKnihaBindingNavigatorSaveItem})
        Me.QryUbytovaciKnihaBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.QryUbytovaciKnihaBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.QryUbytovaciKnihaBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.QryUbytovaciKnihaBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.QryUbytovaciKnihaBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.QryUbytovaciKnihaBindingNavigator.Name = "QryUbytovaciKnihaBindingNavigator"
        Me.QryUbytovaciKnihaBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.QryUbytovaciKnihaBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.QryUbytovaciKnihaBindingNavigator.Size = New System.Drawing.Size(1149, 40)
        Me.QryUbytovaciKnihaBindingNavigator.TabIndex = 0
        Me.QryUbytovaciKnihaBindingNavigator.Text = "BindingNavigator1"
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
        'QryUbytovaciKnihaBindingSource
        '
        Me.QryUbytovaciKnihaBindingSource.DataMember = "qryUbytovaciKniha"
        Me.QryUbytovaciKnihaBindingSource.DataSource = Me.DataPenzionDataSet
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
        'QryUbytovaciKnihaBindingNavigatorSaveItem
        '
        Me.QryUbytovaciKnihaBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.QryUbytovaciKnihaBindingNavigatorSaveItem.Enabled = False
        Me.QryUbytovaciKnihaBindingNavigatorSaveItem.Image = CType(resources.GetObject("QryUbytovaciKnihaBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.QryUbytovaciKnihaBindingNavigatorSaveItem.Name = "QryUbytovaciKnihaBindingNavigatorSaveItem"
        Me.QryUbytovaciKnihaBindingNavigatorSaveItem.Size = New System.Drawing.Size(34, 35)
        Me.QryUbytovaciKnihaBindingNavigatorSaveItem.Text = "Uložit data"
        '
        'QryUbytovaciKnihaDataGridView
        '
        Me.QryUbytovaciKnihaDataGridView.AllowUserToAddRows = False
        Me.QryUbytovaciKnihaDataGridView.AllowUserToDeleteRows = False
        Me.QryUbytovaciKnihaDataGridView.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.QryUbytovaciKnihaDataGridView.AutoGenerateColumns = False
        Me.QryUbytovaciKnihaDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.QryUbytovaciKnihaDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.QryUbytovaciKnihaDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.QryUbytovaciKnihaDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Prijmeni, Me.Jmeno, Me.DatumOd, Me.DatumDo, Me.DatumNarozeniDataGridViewTextBoxColumn, Me.CisloOPDataGridViewTextBoxColumn, Me.ZemeDataGridViewTextBoxColumn, Me.UliceDataGridViewTextBoxColumn, Me.PSCDataGridViewTextBoxColumn, Me.MestoDataGridViewTextBoxColumn, Me.ID_Budova, Me.Pokoje1, Me.VyberProUbytKnihu})
        Me.QryUbytovaciKnihaDataGridView.DataSource = Me.QryUbytovaciKnihaBindingSource
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.QryUbytovaciKnihaDataGridView.DefaultCellStyle = DataGridViewCellStyle4
        Me.QryUbytovaciKnihaDataGridView.Location = New System.Drawing.Point(0, 51)
        Me.QryUbytovaciKnihaDataGridView.Name = "QryUbytovaciKnihaDataGridView"
        Me.QryUbytovaciKnihaDataGridView.ReadOnly = True
        Me.QryUbytovaciKnihaDataGridView.RowHeadersWidth = 40
        Me.QryUbytovaciKnihaDataGridView.RowTemplate.Height = 28
        Me.QryUbytovaciKnihaDataGridView.Size = New System.Drawing.Size(885, 637)
        Me.QryUbytovaciKnihaDataGridView.TabIndex = 1
        '
        'Prijmeni
        '
        Me.Prijmeni.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Prijmeni.DataPropertyName = "Prijmeni"
        Me.Prijmeni.FillWeight = 80.0!
        Me.Prijmeni.HeaderText = "Příjmení"
        Me.Prijmeni.MinimumWidth = 8
        Me.Prijmeni.Name = "Prijmeni"
        Me.Prijmeni.ReadOnly = True
        '
        'Jmeno
        '
        Me.Jmeno.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Jmeno.DataPropertyName = "Jmeno"
        Me.Jmeno.FillWeight = 80.0!
        Me.Jmeno.HeaderText = "Jméno"
        Me.Jmeno.MinimumWidth = 8
        Me.Jmeno.Name = "Jmeno"
        Me.Jmeno.ReadOnly = True
        '
        'DatumOd
        '
        Me.DatumOd.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DatumOd.DataPropertyName = "DatumOd"
        Me.DatumOd.FillWeight = 80.0!
        Me.DatumOd.HeaderText = "Datum Od"
        Me.DatumOd.MinimumWidth = 8
        Me.DatumOd.Name = "DatumOd"
        Me.DatumOd.ReadOnly = True
        '
        'DatumDo
        '
        Me.DatumDo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DatumDo.DataPropertyName = "DatumDo"
        Me.DatumDo.FillWeight = 80.0!
        Me.DatumDo.HeaderText = "Datum Do"
        Me.DatumDo.MinimumWidth = 8
        Me.DatumDo.Name = "DatumDo"
        Me.DatumDo.ReadOnly = True
        '
        'DatumNarozeniDataGridViewTextBoxColumn
        '
        Me.DatumNarozeniDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DatumNarozeniDataGridViewTextBoxColumn.DataPropertyName = "DatumNarozeni"
        Me.DatumNarozeniDataGridViewTextBoxColumn.FillWeight = 80.0!
        Me.DatumNarozeniDataGridViewTextBoxColumn.HeaderText = "Datum narození"
        Me.DatumNarozeniDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.DatumNarozeniDataGridViewTextBoxColumn.Name = "DatumNarozeniDataGridViewTextBoxColumn"
        Me.DatumNarozeniDataGridViewTextBoxColumn.ReadOnly = True
        '
        'CisloOPDataGridViewTextBoxColumn
        '
        Me.CisloOPDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.CisloOPDataGridViewTextBoxColumn.DataPropertyName = "CisloOP"
        Me.CisloOPDataGridViewTextBoxColumn.FillWeight = 80.0!
        Me.CisloOPDataGridViewTextBoxColumn.HeaderText = "Číslo OP"
        Me.CisloOPDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.CisloOPDataGridViewTextBoxColumn.Name = "CisloOPDataGridViewTextBoxColumn"
        Me.CisloOPDataGridViewTextBoxColumn.ReadOnly = True
        '
        'ZemeDataGridViewTextBoxColumn
        '
        Me.ZemeDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.ZemeDataGridViewTextBoxColumn.DataPropertyName = "Zeme"
        Me.ZemeDataGridViewTextBoxColumn.HeaderText = "Země"
        Me.ZemeDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.ZemeDataGridViewTextBoxColumn.Name = "ZemeDataGridViewTextBoxColumn"
        Me.ZemeDataGridViewTextBoxColumn.ReadOnly = True
        '
        'UliceDataGridViewTextBoxColumn
        '
        Me.UliceDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.UliceDataGridViewTextBoxColumn.DataPropertyName = "Ulice"
        Me.UliceDataGridViewTextBoxColumn.HeaderText = "Ulice"
        Me.UliceDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.UliceDataGridViewTextBoxColumn.Name = "UliceDataGridViewTextBoxColumn"
        Me.UliceDataGridViewTextBoxColumn.ReadOnly = True
        '
        'PSCDataGridViewTextBoxColumn
        '
        Me.PSCDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.PSCDataGridViewTextBoxColumn.DataPropertyName = "PSC"
        Me.PSCDataGridViewTextBoxColumn.FillWeight = 60.0!
        Me.PSCDataGridViewTextBoxColumn.HeaderText = "PSČ"
        Me.PSCDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.PSCDataGridViewTextBoxColumn.Name = "PSCDataGridViewTextBoxColumn"
        Me.PSCDataGridViewTextBoxColumn.ReadOnly = True
        '
        'MestoDataGridViewTextBoxColumn
        '
        Me.MestoDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.MestoDataGridViewTextBoxColumn.DataPropertyName = "Mesto"
        Me.MestoDataGridViewTextBoxColumn.HeaderText = "Město"
        Me.MestoDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.MestoDataGridViewTextBoxColumn.Name = "MestoDataGridViewTextBoxColumn"
        Me.MestoDataGridViewTextBoxColumn.ReadOnly = True
        '
        'ID_Budova
        '
        Me.ID_Budova.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.ID_Budova.DataPropertyName = "ID_Budova"
        Me.ID_Budova.DataSource = Me.RegBudovyBindingSource
        Me.ID_Budova.DisplayMember = "Budova"
        Me.ID_Budova.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.ID_Budova.FillWeight = 80.0!
        Me.ID_Budova.HeaderText = "Budova"
        Me.ID_Budova.MinimumWidth = 8
        Me.ID_Budova.Name = "ID_Budova"
        Me.ID_Budova.ReadOnly = True
        Me.ID_Budova.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ID_Budova.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.ID_Budova.ValueMember = "ID"
        '
        'RegBudovyBindingSource
        '
        Me.RegBudovyBindingSource.DataMember = "regBudovy"
        Me.RegBudovyBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'Pokoje1
        '
        Me.Pokoje1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Pokoje1.DataPropertyName = "Pokoje1"
        Me.Pokoje1.FillWeight = 50.0!
        Me.Pokoje1.HeaderText = "Pokoj"
        Me.Pokoje1.MinimumWidth = 8
        Me.Pokoje1.Name = "Pokoje1"
        Me.Pokoje1.ReadOnly = True
        '
        'VyberProUbytKnihu
        '
        Me.VyberProUbytKnihu.DataPropertyName = "VyberProUbytKnihu"
        Me.VyberProUbytKnihu.FillWeight = 80.0!
        Me.VyberProUbytKnihu.HeaderText = "VyberProUbytKnihu"
        Me.VyberProUbytKnihu.MinimumWidth = 8
        Me.VyberProUbytKnihu.Name = "VyberProUbytKnihu"
        Me.VyberProUbytKnihu.ReadOnly = True
        Me.VyberProUbytKnihu.Visible = False
        '
        'ButtonPoplatek
        '
        Me.ButtonPoplatek.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonPoplatek.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonPoplatek.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPoplatek.Location = New System.Drawing.Point(933, 78)
        Me.ButtonPoplatek.Name = "ButtonPoplatek"
        Me.ButtonPoplatek.Size = New System.Drawing.Size(172, 82)
        Me.ButtonPoplatek.TabIndex = 4
        Me.ButtonPoplatek.Text = "Poplatek za pobyt"
        Me.ButtonPoplatek.UseVisualStyleBackColor = False
        '
        'ButtonKonec
        '
        Me.ButtonKonec.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(933, 546)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(172, 82)
        Me.ButtonKonec.TabIndex = 5
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'ButtonTisk
        '
        Me.ButtonTisk.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonTisk.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonTisk.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonTisk.Location = New System.Drawing.Point(933, 205)
        Me.ButtonTisk.Name = "ButtonTisk"
        Me.ButtonTisk.Size = New System.Drawing.Size(172, 82)
        Me.ButtonTisk.TabIndex = 6
        Me.ButtonTisk.Text = "Tisk Ubytovací knihy (F11)"
        Me.ButtonTisk.UseVisualStyleBackColor = False
        '
        'ButtonTiskPoplatek
        '
        Me.ButtonTiskPoplatek.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonTiskPoplatek.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonTiskPoplatek.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonTiskPoplatek.Location = New System.Drawing.Point(933, 314)
        Me.ButtonTiskPoplatek.Name = "ButtonTiskPoplatek"
        Me.ButtonTiskPoplatek.Size = New System.Drawing.Size(172, 82)
        Me.ButtonTiskPoplatek.TabIndex = 7
        Me.ButtonTiskPoplatek.Text = "Tisk Poplatku z pobytu (F12)"
        Me.ButtonTiskPoplatek.UseVisualStyleBackColor = False
        '
        'QryUbytovaciKnihaTableAdapter
        '
        Me.QryUbytovaciKnihaTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.Connection = Nothing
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
        Me.TableAdapterManager.tblZakaznikTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'RegBudovyTableAdapter
        '
        Me.RegBudovyTableAdapter.ClearBeforeFill = True
        '
        'UbytovaciKniha
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(1149, 689)
        Me.Controls.Add(Me.ButtonTiskPoplatek)
        Me.Controls.Add(Me.ButtonTisk)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(Me.ButtonPoplatek)
        Me.Controls.Add(Me.QryUbytovaciKnihaDataGridView)
        Me.Controls.Add(Me.QryUbytovaciKnihaBindingNavigator)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Name = "UbytovaciKniha"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Ubytovací kniha"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.QryUbytovaciKnihaBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.QryUbytovaciKnihaBindingNavigator.ResumeLayout(False)
        Me.QryUbytovaciKnihaBindingNavigator.PerformLayout()
        CType(Me.QryUbytovaciKnihaBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.QryUbytovaciKnihaDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegBudovyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataPenzionDataSet As DataPenzionDataSet
    Friend WithEvents QryUbytovaciKnihaBindingSource As BindingSource
    Friend WithEvents QryUbytovaciKnihaTableAdapter As DataPenzionDataSetTableAdapters.qryUbytovaciKnihaTableAdapter
    Friend WithEvents TableAdapterManager As DataPenzionDataSetTableAdapters.TableAdapterManager
    Friend WithEvents QryUbytovaciKnihaBindingNavigator As BindingNavigator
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
    Friend WithEvents QryUbytovaciKnihaBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents QryUbytovaciKnihaDataGridView As DataGridView
    Friend WithEvents ButtonPoplatek As Button
    Friend WithEvents ButtonKonec As Button
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn16 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn2 As DataGridViewCheckBoxColumn
    Friend WithEvents Pokoje1DataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ButtonTisk As Button
    Friend WithEvents RegBudovyBindingSource As BindingSource
    Friend WithEvents RegBudovyTableAdapter As DataPenzionDataSetTableAdapters.regBudovyTableAdapter
    Friend WithEvents ButtonTiskPoplatek As Button
    Friend WithEvents Prijmeni As DataGridViewTextBoxColumn
    Friend WithEvents Jmeno As DataGridViewTextBoxColumn
    Friend WithEvents DatumOd As DataGridViewTextBoxColumn
    Friend WithEvents DatumDo As DataGridViewTextBoxColumn
    Friend WithEvents DatumNarozeniDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents CisloOPDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ZemeDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents UliceDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents PSCDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents MestoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ID_Budova As DataGridViewComboBoxColumn
    Friend WithEvents Pokoje1 As DataGridViewTextBoxColumn
    Friend WithEvents VyberProUbytKnihu As DataGridViewCheckBoxColumn
End Class
