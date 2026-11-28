<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ProtokolZmen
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ProtokolZmen))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.DataPenzionDataSet = New WindowsApplication1.DataPenzionDataSet()
        Me.TblProtokolZmenBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TblProtokolZmenTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblProtokolZmenTableAdapter()
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
        Me.TblProtokolZmenBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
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
        Me.TblProtokolZmenBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.TblProtokolZmenDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.VerzeProduktu = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.VerzeSestaveni = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblProtokolZmenBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblProtokolZmenBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblProtokolZmenBindingNavigator.SuspendLayout()
        CType(Me.TblProtokolZmenDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataPenzionDataSet
        '
        Me.DataPenzionDataSet.DataSetName = "DataPenzionDataSet"
        Me.DataPenzionDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'TblProtokolZmenBindingSource
        '
        Me.TblProtokolZmenBindingSource.DataMember = "tblProtokolZmen"
        Me.TblProtokolZmenBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'TblProtokolZmenTableAdapter
        '
        Me.TblProtokolZmenTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.tblProtokolZmenTableAdapter = Me.TblProtokolZmenTableAdapter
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
        'TblProtokolZmenBindingNavigator
        '
        Me.TblProtokolZmenBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.TblProtokolZmenBindingNavigator.BindingSource = Me.TblProtokolZmenBindingSource
        Me.TblProtokolZmenBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TblProtokolZmenBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.TblProtokolZmenBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.TblProtokolZmenBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.TblProtokolZmenBindingNavigatorSaveItem})
        Me.TblProtokolZmenBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TblProtokolZmenBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TblProtokolZmenBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TblProtokolZmenBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TblProtokolZmenBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TblProtokolZmenBindingNavigator.Name = "TblProtokolZmenBindingNavigator"
        Me.TblProtokolZmenBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.TblProtokolZmenBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TblProtokolZmenBindingNavigator.Size = New System.Drawing.Size(1318, 40)
        Me.TblProtokolZmenBindingNavigator.TabIndex = 0
        Me.TblProtokolZmenBindingNavigator.Text = "BindingNavigator1"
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
        'TblProtokolZmenBindingNavigatorSaveItem
        '
        Me.TblProtokolZmenBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TblProtokolZmenBindingNavigatorSaveItem.Image = CType(resources.GetObject("TblProtokolZmenBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TblProtokolZmenBindingNavigatorSaveItem.Name = "TblProtokolZmenBindingNavigatorSaveItem"
        Me.TblProtokolZmenBindingNavigatorSaveItem.Size = New System.Drawing.Size(34, 35)
        Me.TblProtokolZmenBindingNavigatorSaveItem.Text = "Uložit data"
        '
        'TblProtokolZmenDataGridView
        '
        Me.TblProtokolZmenDataGridView.AllowUserToAddRows = False
        Me.TblProtokolZmenDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.TblProtokolZmenDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.TblProtokolZmenDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.TblProtokolZmenDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.VerzeProduktu, Me.VerzeSestaveni, Me.DataGridViewTextBoxColumn5})
        Me.TblProtokolZmenDataGridView.DataSource = Me.TblProtokolZmenBindingSource
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.TblProtokolZmenDataGridView.DefaultCellStyle = DataGridViewCellStyle4
        Me.TblProtokolZmenDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TblProtokolZmenDataGridView.Location = New System.Drawing.Point(0, 40)
        Me.TblProtokolZmenDataGridView.Name = "TblProtokolZmenDataGridView"
        Me.TblProtokolZmenDataGridView.RowHeadersWidth = 40
        Me.TblProtokolZmenDataGridView.RowTemplate.Height = 28
        Me.TblProtokolZmenDataGridView.Size = New System.Drawing.Size(1318, 682)
        Me.TblProtokolZmenDataGridView.TabIndex = 1
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "ID"
        Me.DataGridViewTextBoxColumn1.HeaderText = "ID"
        Me.DataGridViewTextBoxColumn1.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.Visible = False
        Me.DataGridViewTextBoxColumn1.Width = 80
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "Datum"
        DataGridViewCellStyle2.Format = "d"
        DataGridViewCellStyle2.NullValue = Nothing
        Me.DataGridViewTextBoxColumn2.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridViewTextBoxColumn2.HeaderText = "Datum"
        Me.DataGridViewTextBoxColumn2.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        Me.DataGridViewTextBoxColumn2.Width = 130
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "Cas"
        DataGridViewCellStyle3.Format = "t"
        DataGridViewCellStyle3.NullValue = Nothing
        Me.DataGridViewTextBoxColumn3.DefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridViewTextBoxColumn3.HeaderText = "Čas"
        Me.DataGridViewTextBoxColumn3.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        Me.DataGridViewTextBoxColumn3.Width = 130
        '
        'VerzeProduktu
        '
        Me.VerzeProduktu.DataPropertyName = "VerzeProduktu"
        Me.VerzeProduktu.HeaderText = "Verze produktu"
        Me.VerzeProduktu.MinimumWidth = 8
        Me.VerzeProduktu.Name = "VerzeProduktu"
        Me.VerzeProduktu.ReadOnly = True
        Me.VerzeProduktu.Width = 150
        '
        'VerzeSestaveni
        '
        Me.VerzeSestaveni.DataPropertyName = "VerzeSestaveni"
        Me.VerzeSestaveni.HeaderText = "Verze sestavení"
        Me.VerzeSestaveni.MinimumWidth = 8
        Me.VerzeSestaveni.Name = "VerzeSestaveni"
        Me.VerzeSestaveni.ReadOnly = True
        Me.VerzeSestaveni.Width = 150
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "PopisZmen"
        Me.DataGridViewTextBoxColumn5.HeaderText = "Popis změn"
        Me.DataGridViewTextBoxColumn5.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        '
        'ProtokolZmen
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1318, 722)
        Me.Controls.Add(Me.TblProtokolZmenDataGridView)
        Me.Controls.Add(Me.TblProtokolZmenBindingNavigator)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Name = "ProtokolZmen"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Protokol změn"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblProtokolZmenBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblProtokolZmenBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblProtokolZmenBindingNavigator.ResumeLayout(False)
        Me.TblProtokolZmenBindingNavigator.PerformLayout()
        CType(Me.TblProtokolZmenDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataPenzionDataSet As DataPenzionDataSet
    Friend WithEvents TblProtokolZmenBindingSource As BindingSource
    Friend WithEvents TblProtokolZmenTableAdapter As DataPenzionDataSetTableAdapters.tblProtokolZmenTableAdapter
    Friend WithEvents TableAdapterManager As DataPenzionDataSetTableAdapters.TableAdapterManager
    Friend WithEvents TblProtokolZmenBindingNavigator As BindingNavigator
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
    Friend WithEvents TblProtokolZmenBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents TblProtokolZmenDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents VerzeProduktu As DataGridViewTextBoxColumn
    Friend WithEvents VerzeSestaveni As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
End Class
