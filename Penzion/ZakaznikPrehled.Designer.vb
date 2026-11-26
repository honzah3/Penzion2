<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ZakaznikPrehled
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
        Dim ID_ZakaznikLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ZakaznikPrehled))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.TblZakaznikBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.TblZakaznikBindingSource = New System.Windows.Forms.BindingSource(Me.components)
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
        Me.TblZakaznikBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.TblZakaznikDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Telefon1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Telefon2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Poznamka = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Varovani = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.ID_ZakaznikTextBox = New System.Windows.Forms.TextBox()
        Me.TblObjednavkaBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.ButtonHledani = New System.Windows.Forms.Button()
        Me.TblZakaznikTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblZakaznikTableAdapter()
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
        Me.TblObjednavkaTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblObjednavkaTableAdapter()
        ID_ZakaznikLabel = New System.Windows.Forms.Label()
        CType(Me.TblZakaznikBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblZakaznikBindingNavigator.SuspendLayout()
        CType(Me.TblZakaznikBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblZakaznikDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblObjednavkaBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ID_ZakaznikLabel
        '
        ID_ZakaznikLabel.AutoSize = True
        ID_ZakaznikLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ID_ZakaznikLabel.Location = New System.Drawing.Point(733, 8)
        ID_ZakaznikLabel.Name = "ID_ZakaznikLabel"
        ID_ZakaznikLabel.Size = New System.Drawing.Size(80, 16)
        ID_ZakaznikLabel.TabIndex = 3
        ID_ZakaznikLabel.Text = "ID Zakaznik:"
        ID_ZakaznikLabel.Visible = False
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
        Me.TblZakaznikBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 2, 0)
        Me.TblZakaznikBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TblZakaznikBindingNavigator.Size = New System.Drawing.Size(941, 31)
        Me.TblZakaznikBindingNavigator.TabIndex = 0
        Me.TblZakaznikBindingNavigator.Text = "BindingNavigator1"
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorAddNewItem.Text = "Add new"
        Me.BindingNavigatorAddNewItem.Visible = False
        '
        'TblZakaznikBindingSource
        '
        Me.TblZakaznikBindingSource.DataMember = "tblZakaznik"
        Me.TblZakaznikBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'DataPenzionDataSet
        '
        Me.DataPenzionDataSet.DataSetName = "DataPenzionDataSet"
        Me.DataPenzionDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(40, 28)
        Me.BindingNavigatorCountItem.Text = "z {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Total number of items"
        '
        'BindingNavigatorDeleteItem
        '
        Me.BindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorDeleteItem.Image = CType(resources.GetObject("BindingNavigatorDeleteItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorDeleteItem.Name = "BindingNavigatorDeleteItem"
        Me.BindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorDeleteItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorDeleteItem.Text = "Delete"
        Me.BindingNavigatorDeleteItem.Visible = False
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMoveFirstItem.Text = "Move first"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMovePreviousItem.Text = "Move previous"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 31)
        '
        'BindingNavigatorPositionItem
        '
        Me.BindingNavigatorPositionItem.AccessibleName = "Position"
        Me.BindingNavigatorPositionItem.AutoSize = False
        Me.BindingNavigatorPositionItem.Font = New System.Drawing.Font("Segoe UI", 12.5!)
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(50, 30)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.ToolTipText = "Current position"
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
        Me.BindingNavigatorMoveNextItem.Text = "Move next"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorMoveLastItem.Text = "Move last"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 31)
        '
        'TblZakaznikBindingNavigatorSaveItem
        '
        Me.TblZakaznikBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TblZakaznikBindingNavigatorSaveItem.Image = CType(resources.GetObject("TblZakaznikBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TblZakaznikBindingNavigatorSaveItem.Name = "TblZakaznikBindingNavigatorSaveItem"
        Me.TblZakaznikBindingNavigatorSaveItem.Size = New System.Drawing.Size(28, 28)
        Me.TblZakaznikBindingNavigatorSaveItem.Text = "Save Data"
        Me.TblZakaznikBindingNavigatorSaveItem.Visible = False
        '
        'TblZakaznikDataGridView
        '
        Me.TblZakaznikDataGridView.AllowUserToAddRows = False
        Me.TblZakaznikDataGridView.AllowUserToResizeColumns = False
        Me.TblZakaznikDataGridView.AllowUserToResizeRows = False
        Me.TblZakaznikDataGridView.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TblZakaznikDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.TblZakaznikDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.TblZakaznikDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.TblZakaznikDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.Telefon1, Me.Telefon2, Me.DataGridViewTextBoxColumn13, Me.Poznamka, Me.Varovani})
        Me.TblZakaznikDataGridView.DataSource = Me.TblZakaznikBindingSource
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.TblZakaznikDataGridView.DefaultCellStyle = DataGridViewCellStyle4
        Me.TblZakaznikDataGridView.Location = New System.Drawing.Point(0, 31)
        Me.TblZakaznikDataGridView.Name = "TblZakaznikDataGridView"
        Me.TblZakaznikDataGridView.ReadOnly = True
        Me.TblZakaznikDataGridView.RowHeadersVisible = False
        Me.TblZakaznikDataGridView.RowHeadersWidth = 62
        Me.TblZakaznikDataGridView.Size = New System.Drawing.Size(750, 406)
        Me.TblZakaznikDataGridView.TabIndex = 1
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "ID"
        Me.DataGridViewTextBoxColumn1.FillWeight = 80.0!
        Me.DataGridViewTextBoxColumn1.HeaderText = "ID"
        Me.DataGridViewTextBoxColumn1.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "Prijmeni"
        Me.DataGridViewTextBoxColumn2.FillWeight = 150.0!
        Me.DataGridViewTextBoxColumn2.HeaderText = "Příjmení"
        Me.DataGridViewTextBoxColumn2.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "Jmeno"
        Me.DataGridViewTextBoxColumn3.FillWeight = 150.0!
        Me.DataGridViewTextBoxColumn3.HeaderText = "Jméno"
        Me.DataGridViewTextBoxColumn3.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'Telefon1
        '
        Me.Telefon1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Telefon1.DataPropertyName = "Telefon1"
        DataGridViewCellStyle2.Format = "### ### ###"
        DataGridViewCellStyle2.NullValue = Nothing
        Me.Telefon1.DefaultCellStyle = DataGridViewCellStyle2
        Me.Telefon1.FillWeight = 130.0!
        Me.Telefon1.HeaderText = "Telefon1"
        Me.Telefon1.MinimumWidth = 8
        Me.Telefon1.Name = "Telefon1"
        Me.Telefon1.ReadOnly = True
        '
        'Telefon2
        '
        Me.Telefon2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Telefon2.DataPropertyName = "Telefon2"
        DataGridViewCellStyle3.Format = "### ### ###"
        DataGridViewCellStyle3.NullValue = Nothing
        Me.Telefon2.DefaultCellStyle = DataGridViewCellStyle3
        Me.Telefon2.FillWeight = 130.0!
        Me.Telefon2.HeaderText = "Telefon2"
        Me.Telefon2.MinimumWidth = 8
        Me.Telefon2.Name = "Telefon2"
        Me.Telefon2.ReadOnly = True
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "E-mail"
        Me.DataGridViewTextBoxColumn13.FillWeight = 200.0!
        Me.DataGridViewTextBoxColumn13.HeaderText = "E-mail"
        Me.DataGridViewTextBoxColumn13.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.ReadOnly = True
        '
        'Poznamka
        '
        Me.Poznamka.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Poznamka.DataPropertyName = "Poznamka"
        Me.Poznamka.FillWeight = 600.0!
        Me.Poznamka.HeaderText = "Poznámka"
        Me.Poznamka.MinimumWidth = 8
        Me.Poznamka.Name = "Poznamka"
        Me.Poznamka.ReadOnly = True
        '
        'Varovani
        '
        Me.Varovani.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Varovani.DataPropertyName = "Varovani"
        Me.Varovani.FillWeight = 80.0!
        Me.Varovani.HeaderText = "Varování"
        Me.Varovani.MinimumWidth = 8
        Me.Varovani.Name = "Varovani"
        Me.Varovani.ReadOnly = True
        '
        'ID_ZakaznikTextBox
        '
        Me.ID_ZakaznikTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "ID_Zakaznik", True))
        Me.ID_ZakaznikTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ID_ZakaznikTextBox.Location = New System.Drawing.Point(819, 5)
        Me.ID_ZakaznikTextBox.Name = "ID_ZakaznikTextBox"
        Me.ID_ZakaznikTextBox.Size = New System.Drawing.Size(81, 22)
        Me.ID_ZakaznikTextBox.TabIndex = 4
        Me.ID_ZakaznikTextBox.Visible = False
        '
        'TblObjednavkaBindingSource
        '
        Me.TblObjednavkaBindingSource.DataMember = "tblObjednavka"
        Me.TblObjednavkaBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'ButtonKonec
        '
        Me.ButtonKonec.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Location = New System.Drawing.Point(793, 324)
        Me.ButtonKonec.Margin = New System.Windows.Forms.Padding(2)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(120, 60)
        Me.ButtonKonec.TabIndex = 5
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'ButtonHledani
        '
        Me.ButtonHledani.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonHledani.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonHledani.Location = New System.Drawing.Point(793, 92)
        Me.ButtonHledani.Name = "ButtonHledani"
        Me.ButtonHledani.Size = New System.Drawing.Size(120, 60)
        Me.ButtonHledani.TabIndex = 6
        Me.ButtonHledani.Text = "Hledání zákazníka (F6)"
        Me.ButtonHledani.UseVisualStyleBackColor = False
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
        'TblObjednavkaTableAdapter
        '
        Me.TblObjednavkaTableAdapter.ClearBeforeFill = True
        '
        'ZakaznikPrehled
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(941, 469)
        Me.Controls.Add(Me.ButtonHledani)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(ID_ZakaznikLabel)
        Me.Controls.Add(Me.ID_ZakaznikTextBox)
        Me.Controls.Add(Me.TblZakaznikDataGridView)
        Me.Controls.Add(Me.TblZakaznikBindingNavigator)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Name = "ZakaznikPrehled"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Přehled zákazníků"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.TblZakaznikBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblZakaznikBindingNavigator.ResumeLayout(False)
        Me.TblZakaznikBindingNavigator.PerformLayout()
        CType(Me.TblZakaznikBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblZakaznikDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblObjednavkaBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents TblZakaznikDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents TblObjednavkaBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TblObjednavkaTableAdapter As WindowsApplication1.DataPenzionDataSetTableAdapters.tblObjednavkaTableAdapter
    Friend WithEvents ID_ZakaznikTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ButtonKonec As Button
    Friend WithEvents ButtonHledani As Button
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents Telefon1 As DataGridViewTextBoxColumn
    Friend WithEvents Telefon2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents Poznamka As DataGridViewTextBoxColumn
    Friend WithEvents Varovani As DataGridViewCheckBoxColumn
End Class
