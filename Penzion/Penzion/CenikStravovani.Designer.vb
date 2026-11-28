<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CenikStravovani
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CenikStravovani))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.RegCenikStravovaniBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.RegCenikStravovaniBindingSource = New System.Windows.Forms.BindingSource(Me.components)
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
        Me.RegCenikStravovaniBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.RegCenikStravovaniDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Cena = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DPH = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Poradi = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.ButtonCenyBezDPH = New System.Windows.Forms.Button()
        Me.ButtonPoradi = New System.Windows.Forms.Button()
        Me.RegCenikStravovaniTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.regCenikStravovaniTableAdapter()
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
        CType(Me.RegCenikStravovaniBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RegCenikStravovaniBindingNavigator.SuspendLayout()
        CType(Me.RegCenikStravovaniBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegCenikStravovaniDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RegCenikStravovaniBindingNavigator
        '
        Me.RegCenikStravovaniBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.RegCenikStravovaniBindingNavigator.BindingSource = Me.RegCenikStravovaniBindingSource
        Me.RegCenikStravovaniBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.RegCenikStravovaniBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.RegCenikStravovaniBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.RegCenikStravovaniBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.RegCenikStravovaniBindingNavigatorSaveItem})
        Me.RegCenikStravovaniBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.RegCenikStravovaniBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.RegCenikStravovaniBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.RegCenikStravovaniBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.RegCenikStravovaniBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.RegCenikStravovaniBindingNavigator.Name = "RegCenikStravovaniBindingNavigator"
        Me.RegCenikStravovaniBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.RegCenikStravovaniBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.RegCenikStravovaniBindingNavigator.Size = New System.Drawing.Size(1174, 40)
        Me.RegCenikStravovaniBindingNavigator.TabIndex = 0
        Me.RegCenikStravovaniBindingNavigator.Text = "BindingNavigator1"
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(34, 35)
        Me.BindingNavigatorAddNewItem.Text = "Add new"
        '
        'RegCenikStravovaniBindingSource
        '
        Me.RegCenikStravovaniBindingSource.DataMember = "regCenikStravovani"
        Me.RegCenikStravovaniBindingSource.DataSource = Me.DataPenzionDataSet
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
        Me.BindingNavigatorPositionItem.AutoSize = False
        Me.BindingNavigatorPositionItem.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(73, 31)
        Me.BindingNavigatorPositionItem.Text = "0"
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
        'RegCenikStravovaniBindingNavigatorSaveItem
        '
        Me.RegCenikStravovaniBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.RegCenikStravovaniBindingNavigatorSaveItem.Image = CType(resources.GetObject("RegCenikStravovaniBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.RegCenikStravovaniBindingNavigatorSaveItem.Name = "RegCenikStravovaniBindingNavigatorSaveItem"
        Me.RegCenikStravovaniBindingNavigatorSaveItem.Size = New System.Drawing.Size(34, 35)
        Me.RegCenikStravovaniBindingNavigatorSaveItem.Text = "Save Data"
        '
        'RegCenikStravovaniDataGridView
        '
        Me.RegCenikStravovaniDataGridView.AllowUserToAddRows = False
        Me.RegCenikStravovaniDataGridView.AutoGenerateColumns = False
        Me.RegCenikStravovaniDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.RegCenikStravovaniDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.RegCenikStravovaniDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.RegCenikStravovaniDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn2, Me.Cena, Me.DPH, Me.Poradi})
        Me.RegCenikStravovaniDataGridView.DataSource = Me.RegCenikStravovaniBindingSource
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.RegCenikStravovaniDataGridView.DefaultCellStyle = DataGridViewCellStyle3
        Me.RegCenikStravovaniDataGridView.Location = New System.Drawing.Point(4, 48)
        Me.RegCenikStravovaniDataGridView.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.RegCenikStravovaniDataGridView.Name = "RegCenikStravovaniDataGridView"
        Me.RegCenikStravovaniDataGridView.RowHeadersWidth = 40
        Me.RegCenikStravovaniDataGridView.RowTemplate.Height = 28
        Me.RegCenikStravovaniDataGridView.Size = New System.Drawing.Size(900, 522)
        Me.RegCenikStravovaniDataGridView.TabIndex = 1
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "TypStravy"
        Me.DataGridViewTextBoxColumn2.HeaderText = "Způsob stravování"
        Me.DataGridViewTextBoxColumn2.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        '
        'Cena
        '
        Me.Cena.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.Cena.DataPropertyName = "Cena"
        DataGridViewCellStyle2.Format = "C2"
        DataGridViewCellStyle2.NullValue = "0"
        Me.Cena.DefaultCellStyle = DataGridViewCellStyle2
        Me.Cena.HeaderText = "Cena"
        Me.Cena.MinimumWidth = 8
        Me.Cena.Name = "Cena"
        Me.Cena.Width = 150
        '
        'DPH
        '
        Me.DPH.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.DPH.DataPropertyName = "DPH"
        Me.DPH.HeaderText = "DPH"
        Me.DPH.MinimumWidth = 8
        Me.DPH.Name = "DPH"
        Me.DPH.Width = 150
        '
        'Poradi
        '
        Me.Poradi.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.Poradi.DataPropertyName = "Poradi"
        Me.Poradi.HeaderText = "Pořadí"
        Me.Poradi.MinimumWidth = 8
        Me.Poradi.Name = "Poradi"
        Me.Poradi.Visible = False
        Me.Poradi.Width = 60
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(958, 468)
        Me.ButtonKonec.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(172, 92)
        Me.ButtonKonec.TabIndex = 2
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'ButtonCenyBezDPH
        '
        Me.ButtonCenyBezDPH.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonCenyBezDPH.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonCenyBezDPH.Location = New System.Drawing.Point(958, 65)
        Me.ButtonCenyBezDPH.Name = "ButtonCenyBezDPH"
        Me.ButtonCenyBezDPH.Size = New System.Drawing.Size(172, 92)
        Me.ButtonCenyBezDPH.TabIndex = 5
        Me.ButtonCenyBezDPH.Text = "Zobrazit ceny bez DPH"
        Me.ButtonCenyBezDPH.UseVisualStyleBackColor = False
        '
        'ButtonPoradi
        '
        Me.ButtonPoradi.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonPoradi.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPoradi.Location = New System.Drawing.Point(958, 198)
        Me.ButtonPoradi.Name = "ButtonPoradi"
        Me.ButtonPoradi.Size = New System.Drawing.Size(172, 92)
        Me.ButtonPoradi.TabIndex = 6
        Me.ButtonPoradi.Text = "Zobrazit pořadí"
        Me.ButtonPoradi.UseVisualStyleBackColor = False
        Me.ButtonPoradi.Visible = False
        '
        'RegCenikStravovaniTableAdapter
        '
        Me.RegCenikStravovaniTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.MSysCompactErrorTableAdapter = Nothing
        Me.TableAdapterManager.regBudovyTableAdapter = Nothing
        Me.TableAdapterManager.regCenikSluzbyTableAdapter = Nothing
        Me.TableAdapterManager.regCenikStravovaniTableAdapter = Me.RegCenikStravovaniTableAdapter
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
        'CenikStravovani
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(1174, 598)
        Me.Controls.Add(Me.ButtonPoradi)
        Me.Controls.Add(Me.ButtonCenyBezDPH)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(Me.RegCenikStravovaniDataGridView)
        Me.Controls.Add(Me.RegCenikStravovaniBindingNavigator)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "CenikStravovani"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Ceník stravování"
        CType(Me.RegCenikStravovaniBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RegCenikStravovaniBindingNavigator.ResumeLayout(False)
        Me.RegCenikStravovaniBindingNavigator.PerformLayout()
        CType(Me.RegCenikStravovaniBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegCenikStravovaniDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataPenzionDataSet As WindowsApplication1.DataPenzionDataSet
    Friend WithEvents RegCenikStravovaniBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents RegCenikStravovaniTableAdapter As WindowsApplication1.DataPenzionDataSetTableAdapters.regCenikStravovaniTableAdapter
    Friend WithEvents TableAdapterManager As WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager
    Friend WithEvents RegCenikStravovaniBindingNavigator As System.Windows.Forms.BindingNavigator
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
    Friend WithEvents RegCenikStravovaniBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents RegCenikStravovaniDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents ButtonKonec As System.Windows.Forms.Button
    Friend WithEvents ButtonCenyBezDPH As Button
    Friend WithEvents ButtonPoradi As Button
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents Cena As DataGridViewTextBoxColumn
    Friend WithEvents DPH As DataGridViewTextBoxColumn
    Friend WithEvents Poradi As DataGridViewTextBoxColumn
End Class
