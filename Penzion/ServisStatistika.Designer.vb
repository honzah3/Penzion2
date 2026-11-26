<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ServisStatistika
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ServisStatistika))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.DataPenzionDataSet = New WindowsApplication1.DataPenzionDataSet()
        Me.TblStatistikaBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TblStatistikaTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblStatistikaTableAdapter()
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
        Me.TblStatistikaBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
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
        Me.TblStatistikaBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.TblStatistikaDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn16 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewCheckBoxColumn1 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn17 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn18 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblStatistikaBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblStatistikaBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblStatistikaBindingNavigator.SuspendLayout()
        CType(Me.TblStatistikaDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataPenzionDataSet
        '
        Me.DataPenzionDataSet.DataSetName = "DataPenzionDataSet"
        Me.DataPenzionDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'TblStatistikaBindingSource
        '
        Me.TblStatistikaBindingSource.DataMember = "tblStatistika"
        Me.TblStatistikaBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'TblStatistikaTableAdapter
        '
        Me.TblStatistikaTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.tblStatistikaTableAdapter = Me.TblStatistikaTableAdapter
        Me.TableAdapterManager.tblTrzbyPrehledTableAdapter = Nothing
        Me.TableAdapterManager.tblUbytovaciKapacitaTableAdapter = Nothing
        Me.TableAdapterManager.tblUbytovaciKnihaKontrolaTableAdapter = Nothing
        Me.TableAdapterManager.tblUbytovaciKnihaTableAdapter = Nothing
        Me.TableAdapterManager.tblVerzeDatTableAdapter = Nothing
        Me.TableAdapterManager.tblZakaznikTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'TblStatistikaBindingNavigator
        '
        Me.TblStatistikaBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.TblStatistikaBindingNavigator.BindingSource = Me.TblStatistikaBindingSource
        Me.TblStatistikaBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TblStatistikaBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.TblStatistikaBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.TblStatistikaBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.TblStatistikaBindingNavigatorSaveItem})
        Me.TblStatistikaBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TblStatistikaBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TblStatistikaBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TblStatistikaBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TblStatistikaBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TblStatistikaBindingNavigator.Name = "TblStatistikaBindingNavigator"
        Me.TblStatistikaBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.TblStatistikaBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TblStatistikaBindingNavigator.Size = New System.Drawing.Size(1330, 40)
        Me.TblStatistikaBindingNavigator.TabIndex = 0
        Me.TblStatistikaBindingNavigator.Text = "BindingNavigator1"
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
        'TblStatistikaBindingNavigatorSaveItem
        '
        Me.TblStatistikaBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TblStatistikaBindingNavigatorSaveItem.Image = CType(resources.GetObject("TblStatistikaBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TblStatistikaBindingNavigatorSaveItem.Name = "TblStatistikaBindingNavigatorSaveItem"
        Me.TblStatistikaBindingNavigatorSaveItem.Size = New System.Drawing.Size(34, 35)
        Me.TblStatistikaBindingNavigatorSaveItem.Text = "Uložit data"
        '
        'TblStatistikaDataGridView
        '
        Me.TblStatistikaDataGridView.AllowUserToAddRows = False
        Me.TblStatistikaDataGridView.AutoGenerateColumns = False
        Me.TblStatistikaDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.TblStatistikaDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.TblStatistikaDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.TblStatistikaDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn14, Me.DataGridViewTextBoxColumn15, Me.DataGridViewTextBoxColumn16, Me.DataGridViewCheckBoxColumn1, Me.DataGridViewTextBoxColumn17, Me.DataGridViewTextBoxColumn18})
        Me.TblStatistikaDataGridView.DataSource = Me.TblStatistikaBindingSource
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.TblStatistikaDataGridView.DefaultCellStyle = DataGridViewCellStyle2
        Me.TblStatistikaDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TblStatistikaDataGridView.Location = New System.Drawing.Point(0, 40)
        Me.TblStatistikaDataGridView.Name = "TblStatistikaDataGridView"
        Me.TblStatistikaDataGridView.RowHeadersWidth = 40
        Me.TblStatistikaDataGridView.RowTemplate.Height = 28
        Me.TblStatistikaDataGridView.Size = New System.Drawing.Size(1330, 675)
        Me.TblStatistikaDataGridView.TabIndex = 1
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "ID"
        Me.DataGridViewTextBoxColumn1.HeaderText = "ID"
        Me.DataGridViewTextBoxColumn1.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.Width = 67
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "ID_Objednavka"
        Me.DataGridViewTextBoxColumn2.HeaderText = "ID_Obj"
        Me.DataGridViewTextBoxColumn2.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.Width = 109
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "ID_Pokoj"
        Me.DataGridViewTextBoxColumn3.HeaderText = "ID_Pok"
        Me.DataGridViewTextBoxColumn3.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.Width = 112
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "ID_Budova"
        Me.DataGridViewTextBoxColumn4.HeaderText = "ID_Bud"
        Me.DataGridViewTextBoxColumn4.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.Width = 113
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "ID_Mesic"
        Me.DataGridViewTextBoxColumn5.HeaderText = "ID_Mesic"
        Me.DataGridViewTextBoxColumn5.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.Width = 130
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "ID_Zeme"
        Me.DataGridViewTextBoxColumn6.HeaderText = "ID_Zeme"
        Me.DataGridViewTextBoxColumn6.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.Width = 128
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "DatumOd"
        Me.DataGridViewTextBoxColumn7.HeaderText = "Datum Od"
        Me.DataGridViewTextBoxColumn7.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.Width = 126
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "DatumDo"
        Me.DataGridViewTextBoxColumn8.HeaderText = "Datum Do"
        Me.DataGridViewTextBoxColumn8.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.Width = 125
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "PocetHostu"
        Me.DataGridViewTextBoxColumn9.HeaderText = "Počet hostů"
        Me.DataGridViewTextBoxColumn9.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.Width = 139
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "PocetPrenocovani"
        Me.DataGridViewTextBoxColumn10.HeaderText = "Počet přenocování"
        Me.DataGridViewTextBoxColumn10.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.Width = 192
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "PocetPokoju"
        Me.DataGridViewTextBoxColumn11.HeaderText = "Počet pokojů"
        Me.DataGridViewTextBoxColumn11.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.Width = 148
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "PocetLuzek"
        Me.DataGridViewTextBoxColumn12.HeaderText = "Počet lůžek"
        Me.DataGridViewTextBoxColumn12.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.Width = 137
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "PocetDnuProvozu"
        Me.DataGridViewTextBoxColumn13.HeaderText = "Počet dnů provozu"
        Me.DataGridViewTextBoxColumn13.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.Width = 193
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "PocetObsazeniPokoju"
        Me.DataGridViewTextBoxColumn14.HeaderText = "Počet obsazení pokojů"
        Me.DataGridViewTextBoxColumn14.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        Me.DataGridViewTextBoxColumn14.Width = 224
        '
        'DataGridViewTextBoxColumn15
        '
        Me.DataGridViewTextBoxColumn15.DataPropertyName = "PocetMistProStanyKaravany"
        Me.DataGridViewTextBoxColumn15.HeaderText = "Počet míst pro stany karavany"
        Me.DataGridViewTextBoxColumn15.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        Me.DataGridViewTextBoxColumn15.Width = 208
        '
        'DataGridViewTextBoxColumn16
        '
        Me.DataGridViewTextBoxColumn16.DataPropertyName = "PocetPokojuProInvalidy"
        Me.DataGridViewTextBoxColumn16.HeaderText = "Počet pokojů pro invalidy"
        Me.DataGridViewTextBoxColumn16.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16"
        Me.DataGridViewTextBoxColumn16.Width = 182
        '
        'DataGridViewCheckBoxColumn1
        '
        Me.DataGridViewCheckBoxColumn1.DataPropertyName = "StatistickyVykaz"
        Me.DataGridViewCheckBoxColumn1.HeaderText = "Statistický výkaz"
        Me.DataGridViewCheckBoxColumn1.MinimumWidth = 8
        Me.DataGridViewCheckBoxColumn1.Name = "DataGridViewCheckBoxColumn1"
        Me.DataGridViewCheckBoxColumn1.Width = 146
        '
        'DataGridViewTextBoxColumn17
        '
        Me.DataGridViewTextBoxColumn17.DataPropertyName = "Zakaznik"
        Me.DataGridViewTextBoxColumn17.HeaderText = "Zákaznik"
        Me.DataGridViewTextBoxColumn17.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17"
        Me.DataGridViewTextBoxColumn17.Width = 127
        '
        'DataGridViewTextBoxColumn18
        '
        Me.DataGridViewTextBoxColumn18.DataPropertyName = "ID_Obsazenost"
        Me.DataGridViewTextBoxColumn18.HeaderText = "ID_Obs"
        Me.DataGridViewTextBoxColumn18.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18"
        Me.DataGridViewTextBoxColumn18.Width = 115
        '
        'ServisStatistika
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1330, 715)
        Me.Controls.Add(Me.TblStatistikaDataGridView)
        Me.Controls.Add(Me.TblStatistikaBindingNavigator)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "ServisStatistika"
        Me.Text = "Servis Statistika"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblStatistikaBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblStatistikaBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblStatistikaBindingNavigator.ResumeLayout(False)
        Me.TblStatistikaBindingNavigator.PerformLayout()
        CType(Me.TblStatistikaDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataPenzionDataSet As DataPenzionDataSet
    Friend WithEvents TblStatistikaBindingSource As BindingSource
    Friend WithEvents TblStatistikaTableAdapter As DataPenzionDataSetTableAdapters.tblStatistikaTableAdapter
    Friend WithEvents TableAdapterManager As DataPenzionDataSetTableAdapters.TableAdapterManager
    Friend WithEvents TblStatistikaBindingNavigator As BindingNavigator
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
    Friend WithEvents TblStatistikaBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents TblStatistikaDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn16 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn1 As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn17 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As DataGridViewTextBoxColumn
End Class
