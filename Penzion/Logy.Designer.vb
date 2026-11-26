<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Logy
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Logy))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.TblLogyBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.TblLogyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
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
        Me.TblLogBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.TblLogyDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ButtonNeStartKonec = New System.Windows.Forms.Button()
        Me.ButtonZmenyUbytovaciKniha = New System.Windows.Forms.Button()
        Me.ButtonPouzePlatby = New System.Windows.Forms.Button()
        Me.ButtonPouzeObsazenost = New System.Windows.Forms.Button()
        Me.ButtonPouzeObjednavka = New System.Windows.Forms.Button()
        Me.ButtonPouzeZakaznik = New System.Windows.Forms.Button()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.ButtonIDObjednavky = New System.Windows.Forms.Button()
        Me.ButtonIDZakaznika = New System.Windows.Forms.Button()
        Me.ButtonVsechnyZaznamy = New System.Windows.Forms.Button()
        Me.TblLogBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
        Me.TblLogyTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblLogyTableAdapter()
        Me.ButtonLibor = New System.Windows.Forms.Button()
        CType(Me.TblLogyBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblLogyBindingNavigator.SuspendLayout()
        CType(Me.TblLogyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblLogyDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblLogBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TblLogyBindingNavigator
        '
        Me.TblLogyBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.TblLogyBindingNavigator.BindingSource = Me.TblLogyBindingSource
        Me.TblLogyBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TblLogyBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.TblLogyBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.TblLogyBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.TblLogBindingNavigatorSaveItem})
        Me.TblLogyBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TblLogyBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TblLogyBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TblLogyBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TblLogyBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TblLogyBindingNavigator.Name = "TblLogyBindingNavigator"
        Me.TblLogyBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.TblLogyBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TblLogyBindingNavigator.Size = New System.Drawing.Size(1406, 40)
        Me.TblLogyBindingNavigator.TabIndex = 0
        Me.TblLogyBindingNavigator.Text = "BindingNavigator1"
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
        'TblLogyBindingSource
        '
        Me.TblLogyBindingSource.DataMember = "tblLogy"
        Me.TblLogyBindingSource.DataSource = Me.DataPenzionDataSet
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
        'TblLogBindingNavigatorSaveItem
        '
        Me.TblLogBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TblLogBindingNavigatorSaveItem.Image = CType(resources.GetObject("TblLogBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TblLogBindingNavigatorSaveItem.Name = "TblLogBindingNavigatorSaveItem"
        Me.TblLogBindingNavigatorSaveItem.Size = New System.Drawing.Size(34, 35)
        Me.TblLogBindingNavigatorSaveItem.Text = "Uložit data"
        Me.TblLogBindingNavigatorSaveItem.Visible = False
        '
        'TblLogyDataGridView
        '
        Me.TblLogyDataGridView.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TblLogyDataGridView.AutoGenerateColumns = False
        Me.TblLogyDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.TblLogyDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.TblLogyDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.TblLogyDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn1})
        Me.TblLogyDataGridView.DataSource = Me.TblLogyBindingSource
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.TblLogyDataGridView.DefaultCellStyle = DataGridViewCellStyle2
        Me.TblLogyDataGridView.Location = New System.Drawing.Point(12, 42)
        Me.TblLogyDataGridView.Name = "TblLogyDataGridView"
        Me.TblLogyDataGridView.RowHeadersWidth = 62
        Me.TblLogyDataGridView.RowTemplate.Height = 28
        Me.TblLogyDataGridView.Size = New System.Drawing.Size(1108, 1092)
        Me.TblLogyDataGridView.TabIndex = 1
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "Datum"
        Me.DataGridViewTextBoxColumn2.FillWeight = 200.0!
        Me.DataGridViewTextBoxColumn2.HeaderText = "Datum"
        Me.DataGridViewTextBoxColumn2.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "logObjed"
        Me.DataGridViewTextBoxColumn3.HeaderText = "ID obj"
        Me.DataGridViewTextBoxColumn3.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "logZakaz"
        Me.DataGridViewTextBoxColumn4.HeaderText = "ID zak"
        Me.DataGridViewTextBoxColumn4.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "LogText"
        Me.DataGridViewTextBoxColumn5.FillWeight = 1000.0!
        Me.DataGridViewTextBoxColumn5.HeaderText = "Text"
        Me.DataGridViewTextBoxColumn5.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "Login"
        Me.DataGridViewTextBoxColumn6.FillWeight = 400.0!
        Me.DataGridViewTextBoxColumn6.HeaderText = "Login"
        Me.DataGridViewTextBoxColumn6.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "ID"
        Me.DataGridViewTextBoxColumn1.HeaderText = "ID"
        Me.DataGridViewTextBoxColumn1.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.Visible = False
        '
        'ButtonNeStartKonec
        '
        Me.ButtonNeStartKonec.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonNeStartKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonNeStartKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonNeStartKonec.Location = New System.Drawing.Point(1179, 42)
        Me.ButtonNeStartKonec.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonNeStartKonec.Name = "ButtonNeStartKonec"
        Me.ButtonNeStartKonec.Size = New System.Drawing.Size(172, 92)
        Me.ButtonNeStartKonec.TabIndex = 5
        Me.ButtonNeStartKonec.Text = "Nezobrazovat Start a Konec programu"
        Me.ButtonNeStartKonec.UseVisualStyleBackColor = False
        '
        'ButtonZmenyUbytovaciKniha
        '
        Me.ButtonZmenyUbytovaciKniha.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonZmenyUbytovaciKniha.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonZmenyUbytovaciKniha.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonZmenyUbytovaciKniha.Location = New System.Drawing.Point(1179, 548)
        Me.ButtonZmenyUbytovaciKniha.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonZmenyUbytovaciKniha.Name = "ButtonZmenyUbytovaciKniha"
        Me.ButtonZmenyUbytovaciKniha.Size = New System.Drawing.Size(172, 92)
        Me.ButtonZmenyUbytovaciKniha.TabIndex = 18
        Me.ButtonZmenyUbytovaciKniha.Text = "  Pouze změny v Ubytovací knize"
        Me.ButtonZmenyUbytovaciKniha.UseVisualStyleBackColor = False
        '
        'ButtonPouzePlatby
        '
        Me.ButtonPouzePlatby.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonPouzePlatby.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonPouzePlatby.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPouzePlatby.Location = New System.Drawing.Point(1179, 448)
        Me.ButtonPouzePlatby.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonPouzePlatby.Name = "ButtonPouzePlatby"
        Me.ButtonPouzePlatby.Size = New System.Drawing.Size(172, 92)
        Me.ButtonPouzePlatby.TabIndex = 17
        Me.ButtonPouzePlatby.Text = "  Pouze změny   Plateb"
        Me.ButtonPouzePlatby.UseVisualStyleBackColor = False
        '
        'ButtonPouzeObsazenost
        '
        Me.ButtonPouzeObsazenost.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonPouzeObsazenost.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonPouzeObsazenost.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPouzeObsazenost.Location = New System.Drawing.Point(1179, 348)
        Me.ButtonPouzeObsazenost.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonPouzeObsazenost.Name = "ButtonPouzeObsazenost"
        Me.ButtonPouzeObsazenost.Size = New System.Drawing.Size(172, 92)
        Me.ButtonPouzeObsazenost.TabIndex = 16
        Me.ButtonPouzeObsazenost.Text = "Pouze změny Obsazenosti"
        Me.ButtonPouzeObsazenost.UseVisualStyleBackColor = False
        '
        'ButtonPouzeObjednavka
        '
        Me.ButtonPouzeObjednavka.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonPouzeObjednavka.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonPouzeObjednavka.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPouzeObjednavka.Location = New System.Drawing.Point(1179, 245)
        Me.ButtonPouzeObjednavka.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonPouzeObjednavka.Name = "ButtonPouzeObjednavka"
        Me.ButtonPouzeObjednavka.Size = New System.Drawing.Size(172, 92)
        Me.ButtonPouzeObjednavka.TabIndex = 15
        Me.ButtonPouzeObjednavka.Text = "Pouze změny Objednávek"
        Me.ButtonPouzeObjednavka.UseVisualStyleBackColor = False
        '
        'ButtonPouzeZakaznik
        '
        Me.ButtonPouzeZakaznik.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonPouzeZakaznik.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonPouzeZakaznik.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPouzeZakaznik.Location = New System.Drawing.Point(1179, 145)
        Me.ButtonPouzeZakaznik.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonPouzeZakaznik.Name = "ButtonPouzeZakaznik"
        Me.ButtonPouzeZakaznik.Size = New System.Drawing.Size(172, 92)
        Me.ButtonPouzeZakaznik.TabIndex = 14
        Me.ButtonPouzeZakaznik.Text = "Pouze změny Zákazníků"
        Me.ButtonPouzeZakaznik.UseVisualStyleBackColor = False
        '
        'ButtonKonec
        '
        Me.ButtonKonec.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(1179, 1074)
        Me.ButtonKonec.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(172, 92)
        Me.ButtonKonec.TabIndex = 22
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'ButtonIDObjednavky
        '
        Me.ButtonIDObjednavky.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonIDObjednavky.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonIDObjednavky.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonIDObjednavky.Location = New System.Drawing.Point(1179, 858)
        Me.ButtonIDObjednavky.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonIDObjednavky.Name = "ButtonIDObjednavky"
        Me.ButtonIDObjednavky.Size = New System.Drawing.Size(172, 92)
        Me.ButtonIDObjednavky.TabIndex = 21
        Me.ButtonIDObjednavky.Text = "Vyhledání dle ID objednávky"
        Me.ButtonIDObjednavky.UseVisualStyleBackColor = False
        '
        'ButtonIDZakaznika
        '
        Me.ButtonIDZakaznika.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonIDZakaznika.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonIDZakaznika.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonIDZakaznika.Location = New System.Drawing.Point(1179, 757)
        Me.ButtonIDZakaznika.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonIDZakaznika.Name = "ButtonIDZakaznika"
        Me.ButtonIDZakaznika.Size = New System.Drawing.Size(172, 92)
        Me.ButtonIDZakaznika.TabIndex = 20
        Me.ButtonIDZakaznika.Text = "Vyhledání dle ID zákazníka"
        Me.ButtonIDZakaznika.UseVisualStyleBackColor = False
        '
        'ButtonVsechnyZaznamy
        '
        Me.ButtonVsechnyZaznamy.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonVsechnyZaznamy.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonVsechnyZaznamy.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonVsechnyZaznamy.Location = New System.Drawing.Point(1179, 962)
        Me.ButtonVsechnyZaznamy.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonVsechnyZaznamy.Name = "ButtonVsechnyZaznamy"
        Me.ButtonVsechnyZaznamy.Size = New System.Drawing.Size(172, 92)
        Me.ButtonVsechnyZaznamy.TabIndex = 19
        Me.ButtonVsechnyZaznamy.Text = "Všechny záznamy"
        Me.ButtonVsechnyZaznamy.UseVisualStyleBackColor = False
        '
        'TblLogBindingSource
        '
        Me.TblLogBindingSource.DataMember = "tblLogy"
        Me.TblLogBindingSource.DataSource = Me.DataPenzionDataSet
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
        'TblLogyTableAdapter
        '
        Me.TblLogyTableAdapter.ClearBeforeFill = True
        '
        'ButtonLibor
        '
        Me.ButtonLibor.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonLibor.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonLibor.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonLibor.Location = New System.Drawing.Point(1179, 655)
        Me.ButtonLibor.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonLibor.Name = "ButtonLibor"
        Me.ButtonLibor.Size = New System.Drawing.Size(172, 92)
        Me.ButtonLibor.TabIndex = 23
        Me.ButtonLibor.Text = "Pouze záznamy z Liborova počítače"
        Me.ButtonLibor.UseVisualStyleBackColor = False
        '
        'Logy
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(1406, 1062)
        Me.Controls.Add(Me.ButtonLibor)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(Me.ButtonIDObjednavky)
        Me.Controls.Add(Me.ButtonIDZakaznika)
        Me.Controls.Add(Me.ButtonVsechnyZaznamy)
        Me.Controls.Add(Me.ButtonZmenyUbytovaciKniha)
        Me.Controls.Add(Me.ButtonPouzePlatby)
        Me.Controls.Add(Me.ButtonPouzeObsazenost)
        Me.Controls.Add(Me.ButtonPouzeObjednavka)
        Me.Controls.Add(Me.ButtonPouzeZakaznik)
        Me.Controls.Add(Me.ButtonNeStartKonec)
        Me.Controls.Add(Me.TblLogyDataGridView)
        Me.Controls.Add(Me.TblLogyBindingNavigator)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Name = "Logy"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Záznam logů"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.TblLogyBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblLogyBindingNavigator.ResumeLayout(False)
        Me.TblLogyBindingNavigator.PerformLayout()
        CType(Me.TblLogyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblLogyDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblLogBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataPenzionDataSet As DataPenzionDataSet
    Friend WithEvents TblLogBindingSource As BindingSource
    Friend WithEvents TableAdapterManager As datapenzionDataSetTableAdapters.TableAdapterManager
    Friend WithEvents TblLogyBindingNavigator As BindingNavigator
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
    Friend WithEvents TblLogBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents TblLogyBindingSource As BindingSource
    Friend WithEvents TblLogyTableAdapter As DataPenzionDataSetTableAdapters.tblLogyTableAdapter
    Friend WithEvents TblLogyDataGridView As DataGridView
    Friend WithEvents ButtonNeStartKonec As Button
    Friend WithEvents ButtonZmenyUbytovaciKniha As Button
    Friend WithEvents ButtonPouzePlatby As Button
    Friend WithEvents ButtonPouzeObsazenost As Button
    Friend WithEvents ButtonPouzeObjednavka As Button
    Friend WithEvents ButtonPouzeZakaznik As Button
    Friend WithEvents ButtonKonec As Button
    Friend WithEvents ButtonIDObjednavky As Button
    Friend WithEvents ButtonIDZakaznika As Button
    Friend WithEvents ButtonVsechnyZaznamy As Button
    Friend WithEvents ButtonLibor As Button
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
End Class
