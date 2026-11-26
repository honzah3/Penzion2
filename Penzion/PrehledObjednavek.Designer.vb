<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class PrehledObjednavek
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
        Dim RevizeDatLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PrehledObjednavek))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle22 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle23 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle24 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle13 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle14 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle15 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle16 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle17 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle18 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle19 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle20 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle21 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.QryObjednavkaBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.QryObjednavkaBindingSource = New System.Windows.Forms.BindingSource(Me.components)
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
        Me.QryObjednavkaBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.QryObjednavkaDataGridView = New System.Windows.Forms.DataGridView()
        Me.ID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ZakaznikJmeno = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DatumOd = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DenOd = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DatumDo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DenDo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PocetNoci = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Ubytovani = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.UbytovaniCelkem = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Dospeli = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Deti_6_15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Deti_2_6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Deti_0_2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AkceRestaurace = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.PocetOsobAkce = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Svatba = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.SvatbaVMiste = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.Najem = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.Oslava = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.Poznamka = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Zruseno = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.ID_Zakaznik = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Zaplaceno = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.Calendar = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.ZrusenoDne = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.VyberBudovy = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.RevizeDatTextBox = New System.Windows.Forms.TextBox()
        Me.TblVerzeDatBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ButtonNovaObjednavka = New System.Windows.Forms.Button()
        Me.ButtonZakaznik = New System.Windows.Forms.Button()
        Me.ButtonSluzby = New System.Windows.Forms.Button()
        Me.ButtonNezrusene = New System.Windows.Forms.Button()
        Me.ButtonVsechny = New System.Windows.Forms.Button()
        Me.ButtonAktualni = New System.Windows.Forms.Button()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.ButtonObsazeniPokoju = New System.Windows.Forms.Button()
        Me.ButtonNezaplacene = New System.Windows.Forms.Button()
        Me.ButtonPlatby = New System.Windows.Forms.Button()
        Me.ButtonObjednavky = New System.Windows.Forms.Button()
        Me.ButtonFiltrDatum = New System.Windows.Forms.Button()
        Me.ButtonKontrolaObsazeniPokoju = New System.Windows.Forms.Button()
        Me.ButtonPrint = New System.Windows.Forms.Button()
        Me.ButtonUbytovaciKniha = New System.Windows.Forms.Button()
        Me.ButtonGraf = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TblVerzeDatTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblVerzeDatTableAdapter()
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
        Me.QryObjednavkaTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.qryObjednavkaTableAdapter()
        RevizeDatLabel = New System.Windows.Forms.Label()
        CType(Me.QryObjednavkaBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.QryObjednavkaBindingNavigator.SuspendLayout()
        CType(Me.QryObjednavkaBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.QryObjednavkaDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblVerzeDatBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RevizeDatLabel
        '
        RevizeDatLabel.Anchor = System.Windows.Forms.AnchorStyles.Top
        RevizeDatLabel.AutoSize = True
        RevizeDatLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        RevizeDatLabel.Location = New System.Drawing.Point(1053, 16)
        RevizeDatLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        RevizeDatLabel.Name = "RevizeDatLabel"
        RevizeDatLabel.Size = New System.Drawing.Size(109, 25)
        RevizeDatLabel.TabIndex = 2
        RevizeDatLabel.Text = "Revize dat:"
        '
        'QryObjednavkaBindingNavigator
        '
        Me.QryObjednavkaBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.QryObjednavkaBindingNavigator.BindingSource = Me.QryObjednavkaBindingSource
        Me.QryObjednavkaBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.QryObjednavkaBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.QryObjednavkaBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.QryObjednavkaBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.QryObjednavkaBindingNavigatorSaveItem})
        Me.QryObjednavkaBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.QryObjednavkaBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.QryObjednavkaBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.QryObjednavkaBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.QryObjednavkaBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.QryObjednavkaBindingNavigator.Name = "QryObjednavkaBindingNavigator"
        Me.QryObjednavkaBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.QryObjednavkaBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.QryObjednavkaBindingNavigator.Size = New System.Drawing.Size(1791, 40)
        Me.QryObjednavkaBindingNavigator.TabIndex = 0
        Me.QryObjednavkaBindingNavigator.Text = "BindingNavigator1"
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(34, 35)
        Me.BindingNavigatorAddNewItem.Text = "Add new"
        Me.BindingNavigatorAddNewItem.Visible = False
        '
        'QryObjednavkaBindingSource
        '
        Me.QryObjednavkaBindingSource.DataMember = "qryObjednavka"
        Me.QryObjednavkaBindingSource.DataSource = Me.DataPenzionDataSet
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
        Me.BindingNavigatorCountItem.ToolTipText = "Total number of items"
        '
        'BindingNavigatorDeleteItem
        '
        Me.BindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorDeleteItem.Image = CType(resources.GetObject("BindingNavigatorDeleteItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorDeleteItem.Name = "BindingNavigatorDeleteItem"
        Me.BindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorDeleteItem.Size = New System.Drawing.Size(34, 35)
        Me.BindingNavigatorDeleteItem.Text = "Delete"
        Me.BindingNavigatorDeleteItem.Visible = False
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(34, 35)
        Me.BindingNavigatorMoveFirstItem.Text = "Move first"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(34, 35)
        Me.BindingNavigatorMovePreviousItem.Text = "Move previous"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 40)
        '
        'BindingNavigatorPositionItem
        '
        Me.BindingNavigatorPositionItem.AccessibleName = "Position"
        Me.BindingNavigatorPositionItem.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(73, 40)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.TextBoxTextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.BindingNavigatorPositionItem.ToolTipText = "Current position"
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
        Me.BindingNavigatorMoveNextItem.Text = "Move next"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(34, 35)
        Me.BindingNavigatorMoveLastItem.Text = "Move last"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 40)
        '
        'QryObjednavkaBindingNavigatorSaveItem
        '
        Me.QryObjednavkaBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.QryObjednavkaBindingNavigatorSaveItem.Enabled = False
        Me.QryObjednavkaBindingNavigatorSaveItem.Image = CType(resources.GetObject("QryObjednavkaBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.QryObjednavkaBindingNavigatorSaveItem.Name = "QryObjednavkaBindingNavigatorSaveItem"
        Me.QryObjednavkaBindingNavigatorSaveItem.Size = New System.Drawing.Size(34, 35)
        Me.QryObjednavkaBindingNavigatorSaveItem.Text = "Save Data"
        Me.QryObjednavkaBindingNavigatorSaveItem.Visible = False
        '
        'QryObjednavkaDataGridView
        '
        Me.QryObjednavkaDataGridView.AllowUserToAddRows = False
        Me.QryObjednavkaDataGridView.AllowUserToDeleteRows = False
        Me.QryObjednavkaDataGridView.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.QryObjednavkaDataGridView.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.QryObjednavkaDataGridView.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.QryObjednavkaDataGridView.AutoGenerateColumns = False
        Me.QryObjednavkaDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.Moccasin
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.QryObjednavkaDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.QryObjednavkaDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.QryObjednavkaDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ID, Me.ZakaznikJmeno, Me.DatumOd, Me.DenOd, Me.DatumDo, Me.DenDo, Me.PocetNoci, Me.Ubytovani, Me.UbytovaniCelkem, Me.Dospeli, Me.Deti_6_15, Me.Deti_2_6, Me.Deti_0_2, Me.AkceRestaurace, Me.PocetOsobAkce, Me.Svatba, Me.SvatbaVMiste, Me.Najem, Me.Oslava, Me.Poznamka, Me.Zruseno, Me.ID_Zakaznik, Me.Zaplaceno, Me.Calendar, Me.ZrusenoDne, Me.VyberBudovy})
        Me.QryObjednavkaDataGridView.DataSource = Me.QryObjednavkaBindingSource
        DataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle22.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle22.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle22.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle22.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle22.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle22.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.QryObjednavkaDataGridView.DefaultCellStyle = DataGridViewCellStyle22
        Me.QryObjednavkaDataGridView.EnableHeadersVisualStyles = False
        Me.QryObjednavkaDataGridView.Location = New System.Drawing.Point(0, 51)
        Me.QryObjednavkaDataGridView.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.QryObjednavkaDataGridView.Name = "QryObjednavkaDataGridView"
        Me.QryObjednavkaDataGridView.ReadOnly = True
        DataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle23.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle23.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle23.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle23.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle23.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle23.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.QryObjednavkaDataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle23
        Me.QryObjednavkaDataGridView.RowHeadersWidth = 30
        DataGridViewCellStyle24.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.QryObjednavkaDataGridView.RowsDefaultCellStyle = DataGridViewCellStyle24
        Me.QryObjednavkaDataGridView.Size = New System.Drawing.Size(1354, 1248)
        Me.QryObjednavkaDataGridView.TabIndex = 1
        Me.QryObjednavkaDataGridView.VirtualMode = True
        '
        'ID
        '
        Me.ID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.ID.DataPropertyName = "ID"
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ID.DefaultCellStyle = DataGridViewCellStyle3
        Me.ID.FillWeight = 140.0!
        Me.ID.HeaderText = "ID"
        Me.ID.MinimumWidth = 8
        Me.ID.Name = "ID"
        Me.ID.ReadOnly = True
        '
        'ZakaznikJmeno
        '
        Me.ZakaznikJmeno.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.ZakaznikJmeno.DataPropertyName = "ZakaznikJmeno"
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.Maroon
        Me.ZakaznikJmeno.DefaultCellStyle = DataGridViewCellStyle4
        Me.ZakaznikJmeno.FillWeight = 443.3333!
        Me.ZakaznikJmeno.HeaderText = "Zákazník"
        Me.ZakaznikJmeno.MinimumWidth = 8
        Me.ZakaznikJmeno.Name = "ZakaznikJmeno"
        Me.ZakaznikJmeno.ReadOnly = True
        '
        'DatumOd
        '
        Me.DatumOd.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DatumOd.DataPropertyName = "DatumOd"
        Me.DatumOd.FillWeight = 250.0!
        Me.DatumOd.HeaderText = "Datum Od"
        Me.DatumOd.MinimumWidth = 8
        Me.DatumOd.Name = "DatumOd"
        Me.DatumOd.ReadOnly = True
        '
        'DenOd
        '
        Me.DenOd.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DenOd.DataPropertyName = "DatumOd"
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle5.Format = "ddd"
        Me.DenOd.DefaultCellStyle = DataGridViewCellStyle5
        Me.DenOd.FillWeight = 133.0!
        Me.DenOd.HeaderText = "Den Od"
        Me.DenOd.MinimumWidth = 8
        Me.DenOd.Name = "DenOd"
        Me.DenOd.ReadOnly = True
        '
        'DatumDo
        '
        Me.DatumDo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DatumDo.DataPropertyName = "DatumDo"
        Me.DatumDo.FillWeight = 250.0!
        Me.DatumDo.HeaderText = "Datum Do"
        Me.DatumDo.MinimumWidth = 8
        Me.DatumDo.Name = "DatumDo"
        Me.DatumDo.ReadOnly = True
        '
        'DenDo
        '
        Me.DenDo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DenDo.DataPropertyName = "DatumDo"
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle6.Format = "ddd"
        Me.DenDo.DefaultCellStyle = DataGridViewCellStyle6
        Me.DenDo.FillWeight = 133.0!
        Me.DenDo.HeaderText = "Den Do"
        Me.DenDo.MinimumWidth = 8
        Me.DenDo.Name = "DenDo"
        Me.DenDo.ReadOnly = True
        '
        'PocetNoci
        '
        Me.PocetNoci.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.PocetNoci.DataPropertyName = "PocetNoci"
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.PocetNoci.DefaultCellStyle = DataGridViewCellStyle7
        Me.PocetNoci.FillWeight = 133.0!
        Me.PocetNoci.HeaderText = "Počet nocí"
        Me.PocetNoci.MinimumWidth = 8
        Me.PocetNoci.Name = "PocetNoci"
        Me.PocetNoci.ReadOnly = True
        '
        'Ubytovani
        '
        Me.Ubytovani.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Ubytovani.DataPropertyName = "Ubytovani"
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(128, Byte), Integer))
        DataGridViewCellStyle8.NullValue = False
        Me.Ubytovani.DefaultCellStyle = DataGridViewCellStyle8
        Me.Ubytovani.FillWeight = 133.0!
        Me.Ubytovani.HeaderText = "Ubyt."
        Me.Ubytovani.MinimumWidth = 8
        Me.Ubytovani.Name = "Ubytovani"
        Me.Ubytovani.ReadOnly = True
        '
        'UbytovaniCelkem
        '
        Me.UbytovaniCelkem.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.UbytovaniCelkem.DataPropertyName = "UbytovaniCelkem"
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(128, Byte), Integer))
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.UbytovaniCelkem.DefaultCellStyle = DataGridViewCellStyle9
        Me.UbytovaniCelkem.FillWeight = 133.0!
        Me.UbytovaniCelkem.HeaderText = "Celk."
        Me.UbytovaniCelkem.MinimumWidth = 8
        Me.UbytovaniCelkem.Name = "UbytovaniCelkem"
        Me.UbytovaniCelkem.ReadOnly = True
        '
        'Dospeli
        '
        Me.Dospeli.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Dospeli.DataPropertyName = "Dospeli"
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Dospeli.DefaultCellStyle = DataGridViewCellStyle10
        Me.Dospeli.FillWeight = 133.0!
        Me.Dospeli.HeaderText = "Dosp."
        Me.Dospeli.MinimumWidth = 8
        Me.Dospeli.Name = "Dospeli"
        Me.Dospeli.ReadOnly = True
        '
        'Deti_6_15
        '
        Me.Deti_6_15.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Deti_6_15.DataPropertyName = "Deti_6_15"
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Deti_6_15.DefaultCellStyle = DataGridViewCellStyle11
        Me.Deti_6_15.FillWeight = 133.0!
        Me.Deti_6_15.HeaderText = "Děti 6-15"
        Me.Deti_6_15.MinimumWidth = 8
        Me.Deti_6_15.Name = "Deti_6_15"
        Me.Deti_6_15.ReadOnly = True
        '
        'Deti_2_6
        '
        Me.Deti_2_6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Deti_2_6.DataPropertyName = "Deti_2_6"
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle12.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Deti_2_6.DefaultCellStyle = DataGridViewCellStyle12
        Me.Deti_2_6.FillWeight = 133.0!
        Me.Deti_2_6.HeaderText = "Děti 2-6"
        Me.Deti_2_6.MinimumWidth = 8
        Me.Deti_2_6.Name = "Deti_2_6"
        Me.Deti_2_6.ReadOnly = True
        '
        'Deti_0_2
        '
        Me.Deti_0_2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Deti_0_2.DataPropertyName = "Deti_0_2"
        DataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle13.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Deti_0_2.DefaultCellStyle = DataGridViewCellStyle13
        Me.Deti_0_2.FillWeight = 133.0!
        Me.Deti_0_2.HeaderText = "Děti 0-2"
        Me.Deti_0_2.MinimumWidth = 8
        Me.Deti_0_2.Name = "Deti_0_2"
        Me.Deti_0_2.ReadOnly = True
        '
        'AkceRestaurace
        '
        Me.AkceRestaurace.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.AkceRestaurace.DataPropertyName = "AkceRestaurace"
        DataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle14.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle14.NullValue = False
        Me.AkceRestaurace.DefaultCellStyle = DataGridViewCellStyle14
        Me.AkceRestaurace.FillWeight = 133.0!
        Me.AkceRestaurace.HeaderText = "Akce v rest."
        Me.AkceRestaurace.MinimumWidth = 8
        Me.AkceRestaurace.Name = "AkceRestaurace"
        Me.AkceRestaurace.ReadOnly = True
        '
        'PocetOsobAkce
        '
        Me.PocetOsobAkce.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.PocetOsobAkce.DataPropertyName = "PocetOsobAkce"
        DataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle15.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.PocetOsobAkce.DefaultCellStyle = DataGridViewCellStyle15
        Me.PocetOsobAkce.FillWeight = 133.0!
        Me.PocetOsobAkce.HeaderText = "Počet osob"
        Me.PocetOsobAkce.MinimumWidth = 8
        Me.PocetOsobAkce.Name = "PocetOsobAkce"
        Me.PocetOsobAkce.ReadOnly = True
        '
        'Svatba
        '
        Me.Svatba.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Svatba.DataPropertyName = "Svatba"
        DataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle16.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle16.NullValue = False
        Me.Svatba.DefaultCellStyle = DataGridViewCellStyle16
        Me.Svatba.FillWeight = 133.0!
        Me.Svatba.HeaderText = "Svatba"
        Me.Svatba.MinimumWidth = 8
        Me.Svatba.Name = "Svatba"
        Me.Svatba.ReadOnly = True
        Me.Svatba.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Svatba.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'SvatbaVMiste
        '
        Me.SvatbaVMiste.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.SvatbaVMiste.DataPropertyName = "SvatbaVMiste"
        DataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle17.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle17.NullValue = False
        Me.SvatbaVMiste.DefaultCellStyle = DataGridViewCellStyle17
        Me.SvatbaVMiste.FillWeight = 133.0!
        Me.SvatbaVMiste.HeaderText = "Svatba v místě"
        Me.SvatbaVMiste.MinimumWidth = 8
        Me.SvatbaVMiste.Name = "SvatbaVMiste"
        Me.SvatbaVMiste.ReadOnly = True
        Me.SvatbaVMiste.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.SvatbaVMiste.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'Najem
        '
        Me.Najem.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Najem.DataPropertyName = "Najem"
        DataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle18.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle18.NullValue = False
        Me.Najem.DefaultCellStyle = DataGridViewCellStyle18
        Me.Najem.FillWeight = 133.0!
        Me.Najem.HeaderText = "Nájem"
        Me.Najem.MinimumWidth = 8
        Me.Najem.Name = "Najem"
        Me.Najem.ReadOnly = True
        Me.Najem.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Najem.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'Oslava
        '
        Me.Oslava.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Oslava.DataPropertyName = "Oslava"
        DataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle19.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle19.NullValue = False
        Me.Oslava.DefaultCellStyle = DataGridViewCellStyle19
        Me.Oslava.FillWeight = 133.0!
        Me.Oslava.HeaderText = "Oslava"
        Me.Oslava.MinimumWidth = 8
        Me.Oslava.Name = "Oslava"
        Me.Oslava.ReadOnly = True
        Me.Oslava.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Oslava.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'Poznamka
        '
        Me.Poznamka.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Poznamka.DataPropertyName = "Poznamka"
        Me.Poznamka.FillWeight = 250.0!
        Me.Poznamka.HeaderText = "Další informace"
        Me.Poznamka.MinimumWidth = 8
        Me.Poznamka.Name = "Poznamka"
        Me.Poznamka.ReadOnly = True
        '
        'Zruseno
        '
        Me.Zruseno.DataPropertyName = "Zruseno"
        Me.Zruseno.HeaderText = "Zrušeno"
        Me.Zruseno.MinimumWidth = 8
        Me.Zruseno.Name = "Zruseno"
        Me.Zruseno.ReadOnly = True
        Me.Zruseno.Visible = False
        '
        'ID_Zakaznik
        '
        Me.ID_Zakaznik.DataPropertyName = "ID_Zakaznik"
        DataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.ID_Zakaznik.DefaultCellStyle = DataGridViewCellStyle20
        Me.ID_Zakaznik.HeaderText = "ID_Zakaznik"
        Me.ID_Zakaznik.MinimumWidth = 8
        Me.ID_Zakaznik.Name = "ID_Zakaznik"
        Me.ID_Zakaznik.ReadOnly = True
        Me.ID_Zakaznik.Visible = False
        '
        'Zaplaceno
        '
        Me.Zaplaceno.DataPropertyName = "Zaplaceno"
        Me.Zaplaceno.HeaderText = "Zaplaceno"
        Me.Zaplaceno.MinimumWidth = 8
        Me.Zaplaceno.Name = "Zaplaceno"
        Me.Zaplaceno.ReadOnly = True
        Me.Zaplaceno.Visible = False
        '
        'Calendar
        '
        Me.Calendar.DataPropertyName = "Calendar"
        Me.Calendar.HeaderText = "Calendar"
        Me.Calendar.MinimumWidth = 8
        Me.Calendar.Name = "Calendar"
        Me.Calendar.ReadOnly = True
        Me.Calendar.Visible = False
        '
        'ZrusenoDne
        '
        Me.ZrusenoDne.DataPropertyName = "ZrusenoDne"
        DataGridViewCellStyle21.Format = "d"
        DataGridViewCellStyle21.NullValue = Nothing
        Me.ZrusenoDne.DefaultCellStyle = DataGridViewCellStyle21
        Me.ZrusenoDne.HeaderText = "Zrušeno dne"
        Me.ZrusenoDne.MinimumWidth = 8
        Me.ZrusenoDne.Name = "ZrusenoDne"
        Me.ZrusenoDne.ReadOnly = True
        Me.ZrusenoDne.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.ZrusenoDne.Visible = False
        '
        'VyberBudovy
        '
        Me.VyberBudovy.DataPropertyName = "VyberBudovy"
        Me.VyberBudovy.HeaderText = "Výběr budovy"
        Me.VyberBudovy.MinimumWidth = 8
        Me.VyberBudovy.Name = "VyberBudovy"
        Me.VyberBudovy.ReadOnly = True
        Me.VyberBudovy.Visible = False
        '
        'RevizeDatTextBox
        '
        Me.RevizeDatTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.RevizeDatTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblVerzeDatBindingSource, "RevizeDat", True))
        Me.RevizeDatTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.RevizeDatTextBox.Location = New System.Drawing.Point(1180, 12)
        Me.RevizeDatTextBox.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.RevizeDatTextBox.Name = "RevizeDatTextBox"
        Me.RevizeDatTextBox.ReadOnly = True
        Me.RevizeDatTextBox.Size = New System.Drawing.Size(172, 30)
        Me.RevizeDatTextBox.TabIndex = 3
        '
        'TblVerzeDatBindingSource
        '
        Me.TblVerzeDatBindingSource.DataMember = "tblVerzeDat"
        Me.TblVerzeDatBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'ButtonNovaObjednavka
        '
        Me.ButtonNovaObjednavka.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonNovaObjednavka.BackColor = System.Drawing.Color.LightGreen
        Me.ButtonNovaObjednavka.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonNovaObjednavka.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonNovaObjednavka.Location = New System.Drawing.Point(1594, 51)
        Me.ButtonNovaObjednavka.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ButtonNovaObjednavka.Name = "ButtonNovaObjednavka"
        Me.ButtonNovaObjednavka.Size = New System.Drawing.Size(172, 90)
        Me.ButtonNovaObjednavka.TabIndex = 4
        Me.ButtonNovaObjednavka.Text = "Nová objednávka (Insert)"
        Me.ButtonNovaObjednavka.UseVisualStyleBackColor = False
        '
        'ButtonZakaznik
        '
        Me.ButtonZakaznik.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonZakaznik.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonZakaznik.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonZakaznik.Location = New System.Drawing.Point(1592, 348)
        Me.ButtonZakaznik.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ButtonZakaznik.Name = "ButtonZakaznik"
        Me.ButtonZakaznik.Size = New System.Drawing.Size(172, 90)
        Me.ButtonZakaznik.TabIndex = 5
        Me.ButtonZakaznik.Text = "Zákazníci (F2)"
        Me.ButtonZakaznik.UseVisualStyleBackColor = False
        '
        'ButtonSluzby
        '
        Me.ButtonSluzby.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonSluzby.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonSluzby.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonSluzby.Location = New System.Drawing.Point(1386, 944)
        Me.ButtonSluzby.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ButtonSluzby.Name = "ButtonSluzby"
        Me.ButtonSluzby.Size = New System.Drawing.Size(172, 90)
        Me.ButtonSluzby.TabIndex = 18
        Me.ButtonSluzby.Text = "&Služby"
        Me.ButtonSluzby.UseVisualStyleBackColor = False
        '
        'ButtonNezrusene
        '
        Me.ButtonNezrusene.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonNezrusene.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonNezrusene.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonNezrusene.Location = New System.Drawing.Point(1386, 150)
        Me.ButtonNezrusene.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ButtonNezrusene.Name = "ButtonNezrusene"
        Me.ButtonNezrusene.Size = New System.Drawing.Size(172, 90)
        Me.ButtonNezrusene.TabIndex = 9
        Me.ButtonNezrusene.Text = "Všechny nezrušené (F7)"
        Me.ButtonNezrusene.UseVisualStyleBackColor = False
        '
        'ButtonVsechny
        '
        Me.ButtonVsechny.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonVsechny.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonVsechny.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonVsechny.Location = New System.Drawing.Point(1386, 249)
        Me.ButtonVsechny.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ButtonVsechny.Name = "ButtonVsechny"
        Me.ButtonVsechny.Size = New System.Drawing.Size(172, 90)
        Me.ButtonVsechny.TabIndex = 11
        Me.ButtonVsechny.Text = "Všechny včetně zrušených (F8)"
        Me.ButtonVsechny.UseVisualStyleBackColor = False
        '
        'ButtonAktualni
        '
        Me.ButtonAktualni.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonAktualni.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonAktualni.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonAktualni.Location = New System.Drawing.Point(1386, 51)
        Me.ButtonAktualni.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ButtonAktualni.Name = "ButtonAktualni"
        Me.ButtonAktualni.Size = New System.Drawing.Size(172, 90)
        Me.ButtonAktualni.TabIndex = 7
        Me.ButtonAktualni.Text = "Aktuálně platné objednávky (F6)"
        Me.ButtonAktualni.UseVisualStyleBackColor = False
        '
        'ButtonKonec
        '
        Me.ButtonKonec.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonKonec.Location = New System.Drawing.Point(1592, 944)
        Me.ButtonKonec.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(172, 90)
        Me.ButtonKonec.TabIndex = 19
        Me.ButtonKonec.Text = "Konec programu (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'ButtonObsazeniPokoju
        '
        Me.ButtonObsazeniPokoju.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonObsazeniPokoju.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonObsazeniPokoju.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonObsazeniPokoju.Location = New System.Drawing.Point(1592, 546)
        Me.ButtonObsazeniPokoju.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ButtonObsazeniPokoju.Name = "ButtonObsazeniPokoju"
        Me.ButtonObsazeniPokoju.Size = New System.Drawing.Size(172, 90)
        Me.ButtonObsazeniPokoju.TabIndex = 8
        Me.ButtonObsazeniPokoju.Text = "Obsazení pokojů (F4)"
        Me.ButtonObsazeniPokoju.UseVisualStyleBackColor = False
        '
        'ButtonNezaplacene
        '
        Me.ButtonNezaplacene.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonNezaplacene.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonNezaplacene.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonNezaplacene.Location = New System.Drawing.Point(1386, 447)
        Me.ButtonNezaplacene.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ButtonNezaplacene.Name = "ButtonNezaplacene"
        Me.ButtonNezaplacene.Size = New System.Drawing.Size(172, 90)
        Me.ButtonNezaplacene.TabIndex = 14
        Me.ButtonNezaplacene.Text = "&Nezaplacené objednávky (F10)"
        Me.ButtonNezaplacene.UseVisualStyleBackColor = False
        '
        'ButtonPlatby
        '
        Me.ButtonPlatby.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonPlatby.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonPlatby.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPlatby.Location = New System.Drawing.Point(1592, 645)
        Me.ButtonPlatby.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ButtonPlatby.Name = "ButtonPlatby"
        Me.ButtonPlatby.Size = New System.Drawing.Size(172, 90)
        Me.ButtonPlatby.TabIndex = 10
        Me.ButtonPlatby.Text = "Platba (F5)"
        Me.ButtonPlatby.UseVisualStyleBackColor = False
        '
        'ButtonObjednavky
        '
        Me.ButtonObjednavky.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonObjednavky.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonObjednavky.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonObjednavky.Location = New System.Drawing.Point(1592, 447)
        Me.ButtonObjednavky.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ButtonObjednavky.Name = "ButtonObjednavky"
        Me.ButtonObjednavky.Size = New System.Drawing.Size(172, 90)
        Me.ButtonObjednavky.TabIndex = 6
        Me.ButtonObjednavky.Text = "Objednávky (F3)"
        Me.ButtonObjednavky.UseVisualStyleBackColor = False
        '
        'ButtonFiltrDatum
        '
        Me.ButtonFiltrDatum.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonFiltrDatum.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonFiltrDatum.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonFiltrDatum.Location = New System.Drawing.Point(1386, 348)
        Me.ButtonFiltrDatum.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ButtonFiltrDatum.Name = "ButtonFiltrDatum"
        Me.ButtonFiltrDatum.Size = New System.Drawing.Size(172, 90)
        Me.ButtonFiltrDatum.TabIndex = 15
        Me.ButtonFiltrDatum.Text = "&Výběr objednávek (F9)"
        Me.ButtonFiltrDatum.UseVisualStyleBackColor = False
        '
        'ButtonKontrolaObsazeniPokoju
        '
        Me.ButtonKontrolaObsazeniPokoju.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonKontrolaObsazeniPokoju.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonKontrolaObsazeniPokoju.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKontrolaObsazeniPokoju.Location = New System.Drawing.Point(1386, 746)
        Me.ButtonKontrolaObsazeniPokoju.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ButtonKontrolaObsazeniPokoju.Name = "ButtonKontrolaObsazeniPokoju"
        Me.ButtonKontrolaObsazeniPokoju.Size = New System.Drawing.Size(172, 90)
        Me.ButtonKontrolaObsazeniPokoju.TabIndex = 16
        Me.ButtonKontrolaObsazeniPokoju.Text = "Kontrola &obsazení pokojů a úklid"
        Me.ButtonKontrolaObsazeniPokoju.UseVisualStyleBackColor = False
        '
        'ButtonPrint
        '
        Me.ButtonPrint.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonPrint.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonPrint.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPrint.Location = New System.Drawing.Point(1386, 844)
        Me.ButtonPrint.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ButtonPrint.Name = "ButtonPrint"
        Me.ButtonPrint.Size = New System.Drawing.Size(172, 90)
        Me.ButtonPrint.TabIndex = 17
        Me.ButtonPrint.Text = "&Tisk přehledu objednávek "
        Me.ButtonPrint.UseVisualStyleBackColor = False
        '
        'ButtonUbytovaciKniha
        '
        Me.ButtonUbytovaciKniha.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonUbytovaciKniha.BackColor = System.Drawing.Color.Khaki
        Me.ButtonUbytovaciKniha.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonUbytovaciKniha.Location = New System.Drawing.Point(1386, 548)
        Me.ButtonUbytovaciKniha.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ButtonUbytovaciKniha.Name = "ButtonUbytovaciKniha"
        Me.ButtonUbytovaciKniha.Size = New System.Drawing.Size(172, 90)
        Me.ButtonUbytovaciKniha.TabIndex = 12
        Me.ButtonUbytovaciKniha.Text = "Zápis do &ubytovací knihy (F11)"
        Me.ButtonUbytovaciKniha.UseVisualStyleBackColor = False
        '
        'ButtonGraf
        '
        Me.ButtonGraf.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonGraf.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonGraf.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonGraf.Location = New System.Drawing.Point(1386, 645)
        Me.ButtonGraf.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ButtonGraf.Name = "ButtonGraf"
        Me.ButtonGraf.Size = New System.Drawing.Size(172, 90)
        Me.ButtonGraf.TabIndex = 13
        Me.ButtonGraf.Text = "&Graf obsazených pokojů"
        Me.ButtonGraf.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.LightGreen
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label1.Location = New System.Drawing.Point(1386, 1048)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(64, 27)
        Me.Label1.TabIndex = 20
        Me.Label1.Text = "          "
        Me.Label1.Visible = False
        '
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label2.Location = New System.Drawing.Point(1472, 1048)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(295, 50)
        Me.Label2.TabIndex = 21
        Me.Label2.Tag = "NoScale"
        Me.Label2.Text = "objednávka je v režimu Cena za " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "celý dům"
        Me.Label2.Visible = False
        '
        'TblVerzeDatTableAdapter
        '
        Me.TblVerzeDatTableAdapter.ClearBeforeFill = True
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
        'QryObjednavkaTableAdapter
        '
        Me.QryObjednavkaTableAdapter.ClearBeforeFill = True
        '
        'PrehledObjednavek
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(144.0!, 144.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(1791, 1143)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ButtonGraf)
        Me.Controls.Add(Me.ButtonUbytovaciKniha)
        Me.Controls.Add(Me.ButtonPrint)
        Me.Controls.Add(Me.ButtonKontrolaObsazeniPokoju)
        Me.Controls.Add(Me.ButtonFiltrDatum)
        Me.Controls.Add(Me.ButtonObjednavky)
        Me.Controls.Add(Me.ButtonPlatby)
        Me.Controls.Add(Me.ButtonNezaplacene)
        Me.Controls.Add(Me.ButtonObsazeniPokoju)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(Me.ButtonAktualni)
        Me.Controls.Add(Me.ButtonVsechny)
        Me.Controls.Add(Me.ButtonNezrusene)
        Me.Controls.Add(Me.ButtonSluzby)
        Me.Controls.Add(Me.ButtonZakaznik)
        Me.Controls.Add(Me.ButtonNovaObjednavka)
        Me.Controls.Add(RevizeDatLabel)
        Me.Controls.Add(Me.RevizeDatTextBox)
        Me.Controls.Add(Me.QryObjednavkaDataGridView)
        Me.Controls.Add(Me.QryObjednavkaBindingNavigator)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Name = "PrehledObjednavek"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Přehled objednávek"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.QryObjednavkaBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.QryObjednavkaBindingNavigator.ResumeLayout(False)
        Me.QryObjednavkaBindingNavigator.PerformLayout()
        CType(Me.QryObjednavkaBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.QryObjednavkaDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblVerzeDatBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataPenzionDataSet As WindowsApplication1.DataPenzionDataSet
    Friend WithEvents QryObjednavkaBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents QryObjednavkaTableAdapter As WindowsApplication1.DataPenzionDataSetTableAdapters.qryObjednavkaTableAdapter
    Friend WithEvents TableAdapterManager As WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager
    Friend WithEvents QryObjednavkaBindingNavigator As System.Windows.Forms.BindingNavigator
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
    Friend WithEvents QryObjednavkaBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents QryObjednavkaDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents TblVerzeDatTableAdapter As WindowsApplication1.DataPenzionDataSetTableAdapters.tblVerzeDatTableAdapter
    Friend WithEvents TblVerzeDatBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents RevizeDatTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ButtonNovaObjednavka As System.Windows.Forms.Button
    Friend WithEvents ButtonZakaznik As System.Windows.Forms.Button
    Friend WithEvents ButtonSluzby As System.Windows.Forms.Button
    Friend WithEvents ButtonNezrusene As System.Windows.Forms.Button
    Friend WithEvents ButtonVsechny As System.Windows.Forms.Button
    Friend WithEvents ButtonAktualni As System.Windows.Forms.Button
    Friend WithEvents ButtonKonec As System.Windows.Forms.Button
    Friend WithEvents ButtonObsazeniPokoju As System.Windows.Forms.Button
    Friend WithEvents ButtonNezaplacene As System.Windows.Forms.Button
    Friend WithEvents ButtonPlatby As System.Windows.Forms.Button
    Friend WithEvents ButtonObjednavky As System.Windows.Forms.Button
    Friend WithEvents ButtonFiltrDatum As System.Windows.Forms.Button
    Friend WithEvents ButtonKontrolaObsazeniPokoju As System.Windows.Forms.Button
    Friend WithEvents ButtonPrint As System.Windows.Forms.Button
    Friend WithEvents ButtonUbytovaciKniha As Button
    Friend WithEvents ButtonGraf As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents ID As DataGridViewTextBoxColumn
    Friend WithEvents ZakaznikJmeno As DataGridViewTextBoxColumn
    Friend WithEvents DatumOd As DataGridViewTextBoxColumn
    Friend WithEvents DenOd As DataGridViewTextBoxColumn
    Friend WithEvents DatumDo As DataGridViewTextBoxColumn
    Friend WithEvents DenDo As DataGridViewTextBoxColumn
    Friend WithEvents PocetNoci As DataGridViewTextBoxColumn
    Friend WithEvents Ubytovani As DataGridViewCheckBoxColumn
    Friend WithEvents UbytovaniCelkem As DataGridViewTextBoxColumn
    Friend WithEvents Dospeli As DataGridViewTextBoxColumn
    Friend WithEvents Deti_6_15 As DataGridViewTextBoxColumn
    Friend WithEvents Deti_2_6 As DataGridViewTextBoxColumn
    Friend WithEvents Deti_0_2 As DataGridViewTextBoxColumn
    Friend WithEvents AkceRestaurace As DataGridViewCheckBoxColumn
    Friend WithEvents PocetOsobAkce As DataGridViewTextBoxColumn
    Friend WithEvents Svatba As DataGridViewCheckBoxColumn
    Friend WithEvents SvatbaVMiste As DataGridViewCheckBoxColumn
    Friend WithEvents Najem As DataGridViewCheckBoxColumn
    Friend WithEvents Oslava As DataGridViewCheckBoxColumn
    Friend WithEvents Poznamka As DataGridViewTextBoxColumn
    Friend WithEvents Zruseno As DataGridViewCheckBoxColumn
    Friend WithEvents ID_Zakaznik As DataGridViewTextBoxColumn
    Friend WithEvents Zaplaceno As DataGridViewCheckBoxColumn
    Friend WithEvents Calendar As DataGridViewCheckBoxColumn
    Friend WithEvents ZrusenoDne As DataGridViewTextBoxColumn
    Friend WithEvents VyberBudovy As DataGridViewCheckBoxColumn
End Class
