<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ObjednavkaZdrojePocet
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ObjednavkaZdrojePocet))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.TblObjednavkyZdrojePocetBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.TblObjednavkyZdrojePocetBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DatapenzionDataSet = New WindowsApplication1.DataPenzionDataSet()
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
        Me.TblObjednavkyZdrojePocetBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.TblObjednavkyZdrojePocetDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.IDZdroje = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NazevZdroje = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PocetObjednavekRealizovanych = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PocetObjednavekVsech = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TblObjednavkyZdrojePocetTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblObjednavkyZdrojePocetTableAdapter()
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
        CType(Me.TblObjednavkyZdrojePocetBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblObjednavkyZdrojePocetBindingNavigator.SuspendLayout()
        CType(Me.TblObjednavkyZdrojePocetBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatapenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblObjednavkyZdrojePocetDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TblObjednavkyZdrojePocetBindingNavigator
        '
        Me.TblObjednavkyZdrojePocetBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.TblObjednavkyZdrojePocetBindingNavigator.BindingSource = Me.TblObjednavkyZdrojePocetBindingSource
        Me.TblObjednavkyZdrojePocetBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TblObjednavkyZdrojePocetBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.TblObjednavkyZdrojePocetBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.TblObjednavkyZdrojePocetBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.TblObjednavkyZdrojePocetBindingNavigatorSaveItem})
        Me.TblObjednavkyZdrojePocetBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TblObjednavkyZdrojePocetBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TblObjednavkyZdrojePocetBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TblObjednavkyZdrojePocetBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TblObjednavkyZdrojePocetBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TblObjednavkyZdrojePocetBindingNavigator.Name = "TblObjednavkyZdrojePocetBindingNavigator"
        Me.TblObjednavkyZdrojePocetBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.TblObjednavkyZdrojePocetBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TblObjednavkyZdrojePocetBindingNavigator.Size = New System.Drawing.Size(800, 32)
        Me.TblObjednavkyZdrojePocetBindingNavigator.TabIndex = 0
        Me.TblObjednavkyZdrojePocetBindingNavigator.Text = "BindingNavigator1"
        Me.TblObjednavkyZdrojePocetBindingNavigator.Visible = False
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(34, 27)
        Me.BindingNavigatorAddNewItem.Text = "Přidat nový"
        '
        'TblObjednavkyZdrojePocetBindingSource
        '
        Me.TblObjednavkyZdrojePocetBindingSource.DataMember = "tblObjednavkyZdrojePocet"
        Me.TblObjednavkyZdrojePocetBindingSource.DataSource = Me.DatapenzionDataSet
        '
        'DatapenzionDataSet
        '
        Me.DatapenzionDataSet.DataSetName = "datapenzionDataSet"
        Me.DatapenzionDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(67, 27)
        Me.BindingNavigatorCountItem.Text = "z {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Celkový počet položek"
        '
        'BindingNavigatorDeleteItem
        '
        Me.BindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorDeleteItem.Image = CType(resources.GetObject("BindingNavigatorDeleteItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorDeleteItem.Name = "BindingNavigatorDeleteItem"
        Me.BindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorDeleteItem.Size = New System.Drawing.Size(34, 27)
        Me.BindingNavigatorDeleteItem.Text = "Odstranit"
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(34, 27)
        Me.BindingNavigatorMoveFirstItem.Text = "Přesunout na první"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(34, 27)
        Me.BindingNavigatorMovePreviousItem.Text = "Přesunout na předchozí"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 32)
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
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 32)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(34, 27)
        Me.BindingNavigatorMoveNextItem.Text = "Přesunout na další"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(34, 27)
        Me.BindingNavigatorMoveLastItem.Text = "Přesunout na poslední"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 32)
        '
        'TblObjednavkyZdrojePocetBindingNavigatorSaveItem
        '
        Me.TblObjednavkyZdrojePocetBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TblObjednavkyZdrojePocetBindingNavigatorSaveItem.Image = CType(resources.GetObject("TblObjednavkyZdrojePocetBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TblObjednavkyZdrojePocetBindingNavigatorSaveItem.Name = "TblObjednavkyZdrojePocetBindingNavigatorSaveItem"
        Me.TblObjednavkyZdrojePocetBindingNavigatorSaveItem.Size = New System.Drawing.Size(34, 27)
        Me.TblObjednavkyZdrojePocetBindingNavigatorSaveItem.Text = "Uložit data"
        '
        'TblObjednavkyZdrojePocetDataGridView
        '
        Me.TblObjednavkyZdrojePocetDataGridView.AllowUserToAddRows = False
        Me.TblObjednavkyZdrojePocetDataGridView.AutoGenerateColumns = False
        Me.TblObjednavkyZdrojePocetDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.TblObjednavkyZdrojePocetDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.TblObjednavkyZdrojePocetDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.TblObjednavkyZdrojePocetDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.IDZdroje, Me.NazevZdroje, Me.PocetObjednavekRealizovanych, Me.PocetObjednavekVsech})
        Me.TblObjednavkyZdrojePocetDataGridView.Cursor = System.Windows.Forms.Cursors.Default
        Me.TblObjednavkyZdrojePocetDataGridView.DataSource = Me.TblObjednavkyZdrojePocetBindingSource
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.TblObjednavkyZdrojePocetDataGridView.DefaultCellStyle = DataGridViewCellStyle2
        Me.TblObjednavkyZdrojePocetDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TblObjednavkyZdrojePocetDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.TblObjednavkyZdrojePocetDataGridView.Name = "TblObjednavkyZdrojePocetDataGridView"
        Me.TblObjednavkyZdrojePocetDataGridView.ReadOnly = True
        Me.TblObjednavkyZdrojePocetDataGridView.RowHeadersVisible = False
        Me.TblObjednavkyZdrojePocetDataGridView.RowHeadersWidth = 62
        Me.TblObjednavkyZdrojePocetDataGridView.RowTemplate.Height = 28
        Me.TblObjednavkyZdrojePocetDataGridView.Size = New System.Drawing.Size(980, 692)
        Me.TblObjednavkyZdrojePocetDataGridView.TabIndex = 1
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
        'IDZdroje
        '
        Me.IDZdroje.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.IDZdroje.DataPropertyName = "IDZdroje"
        Me.IDZdroje.HeaderText = "ID zdroje"
        Me.IDZdroje.MinimumWidth = 8
        Me.IDZdroje.Name = "IDZdroje"
        Me.IDZdroje.ReadOnly = True
        Me.IDZdroje.Visible = False
        Me.IDZdroje.Width = 80
        '
        'NazevZdroje
        '
        Me.NazevZdroje.DataPropertyName = "NazevZdroje"
        Me.NazevZdroje.HeaderText = "Název zdroje"
        Me.NazevZdroje.MinimumWidth = 8
        Me.NazevZdroje.Name = "NazevZdroje"
        Me.NazevZdroje.ReadOnly = True
        '
        'PocetObjednavekRealizovanych
        '
        Me.PocetObjednavekRealizovanych.DataPropertyName = "PocetObjednavekRealizovanych"
        Me.PocetObjednavekRealizovanych.HeaderText = "Počet realizovaných objednavek"
        Me.PocetObjednavekRealizovanych.MinimumWidth = 8
        Me.PocetObjednavekRealizovanych.Name = "PocetObjednavekRealizovanych"
        Me.PocetObjednavekRealizovanych.ReadOnly = True
        '
        'PocetObjednavekVsech
        '
        Me.PocetObjednavekVsech.DataPropertyName = "PocetObjednavekVsech"
        Me.PocetObjednavekVsech.HeaderText = "Pocet všech objednavek (včetně zrušených)"
        Me.PocetObjednavekVsech.MinimumWidth = 8
        Me.PocetObjednavekVsech.Name = "PocetObjednavekVsech"
        Me.PocetObjednavekVsech.ReadOnly = True
        '
        'TblObjednavkyZdrojePocetTableAdapter
        '
        Me.TblObjednavkyZdrojePocetTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.tblObjednavkyZdrojePocetTableAdapter = Me.TblObjednavkyZdrojePocetTableAdapter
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
        'ObjednavkaZdrojePocet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(980, 692)
        Me.Controls.Add(Me.TblObjednavkyZdrojePocetDataGridView)
        Me.Controls.Add(Me.TblObjednavkyZdrojePocetBindingNavigator)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "ObjednavkaZdrojePocet"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Zdroje objednávek"
        CType(Me.TblObjednavkyZdrojePocetBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblObjednavkyZdrojePocetBindingNavigator.ResumeLayout(False)
        Me.TblObjednavkyZdrojePocetBindingNavigator.PerformLayout()
        CType(Me.TblObjednavkyZdrojePocetBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatapenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblObjednavkyZdrojePocetDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DatapenzionDataSet As datapenzionDataSet
    Friend WithEvents TblObjednavkyZdrojePocetBindingSource As BindingSource
    Friend WithEvents TblObjednavkyZdrojePocetTableAdapter As datapenzionDataSetTableAdapters.tblObjednavkyZdrojePocetTableAdapter
    Friend WithEvents TableAdapterManager As datapenzionDataSetTableAdapters.TableAdapterManager
    Friend WithEvents TblObjednavkyZdrojePocetBindingNavigator As BindingNavigator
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
    Friend WithEvents TblObjednavkyZdrojePocetBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents TblObjednavkyZdrojePocetDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents IDZdroje As DataGridViewTextBoxColumn
    Friend WithEvents NazevZdroje As DataGridViewTextBoxColumn
    Friend WithEvents PocetObjednavekRealizovanych As DataGridViewTextBoxColumn
    Friend WithEvents PocetObjednavekVsech As DataGridViewTextBoxColumn
End Class
