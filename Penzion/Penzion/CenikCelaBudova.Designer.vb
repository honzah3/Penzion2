<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CenikCelaBudova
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CenikCelaBudova))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.RegCenikUbytovaniCelaBudovaBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.RegCenikUbytovaniCelaBudovaBindingSource = New System.Windows.Forms.BindingSource(Me.components)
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
        Me.RegCenikUbytovaniCelaBudovaBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.RegCenikUbytovaniCelaBudovaDataGridView = New System.Windows.Forms.DataGridView()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.ButtonCenyBezDPH = New System.Windows.Forms.Button()
        Me.ButtonPoradi = New System.Windows.Forms.Button()
        Me.RegCenikUbytovaniCelaBudovaTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.regCenikUbytovaniCelaBudovaTableAdapter()
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DPH = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Poradi = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.RegCenikUbytovaniCelaBudovaBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RegCenikUbytovaniCelaBudovaBindingNavigator.SuspendLayout()
        CType(Me.RegCenikUbytovaniCelaBudovaBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatapenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegCenikUbytovaniCelaBudovaDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RegCenikUbytovaniCelaBudovaBindingNavigator
        '
        Me.RegCenikUbytovaniCelaBudovaBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.RegCenikUbytovaniCelaBudovaBindingNavigator.BindingSource = Me.RegCenikUbytovaniCelaBudovaBindingSource
        Me.RegCenikUbytovaniCelaBudovaBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.RegCenikUbytovaniCelaBudovaBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.RegCenikUbytovaniCelaBudovaBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.RegCenikUbytovaniCelaBudovaBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.RegCenikUbytovaniCelaBudovaBindingNavigatorSaveItem})
        Me.RegCenikUbytovaniCelaBudovaBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.RegCenikUbytovaniCelaBudovaBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.RegCenikUbytovaniCelaBudovaBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.RegCenikUbytovaniCelaBudovaBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.RegCenikUbytovaniCelaBudovaBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.RegCenikUbytovaniCelaBudovaBindingNavigator.Name = "RegCenikUbytovaniCelaBudovaBindingNavigator"
        Me.RegCenikUbytovaniCelaBudovaBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.RegCenikUbytovaniCelaBudovaBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.RegCenikUbytovaniCelaBudovaBindingNavigator.Size = New System.Drawing.Size(1178, 40)
        Me.RegCenikUbytovaniCelaBudovaBindingNavigator.TabIndex = 0
        Me.RegCenikUbytovaniCelaBudovaBindingNavigator.Text = "BindingNavigator1"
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
        'RegCenikUbytovaniCelaBudovaBindingSource
        '
        Me.RegCenikUbytovaniCelaBudovaBindingSource.DataMember = "regCenikUbytovaniCelaBudova"
        Me.RegCenikUbytovaniCelaBudovaBindingSource.DataSource = Me.DatapenzionDataSet
        '
        'DatapenzionDataSet
        '
        Me.DatapenzionDataSet.DataSetName = "datapenzionDataSet"
        Me.DatapenzionDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        'RegCenikUbytovaniCelaBudovaBindingNavigatorSaveItem
        '
        Me.RegCenikUbytovaniCelaBudovaBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.RegCenikUbytovaniCelaBudovaBindingNavigatorSaveItem.Image = CType(resources.GetObject("RegCenikUbytovaniCelaBudovaBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.RegCenikUbytovaniCelaBudovaBindingNavigatorSaveItem.Name = "RegCenikUbytovaniCelaBudovaBindingNavigatorSaveItem"
        Me.RegCenikUbytovaniCelaBudovaBindingNavigatorSaveItem.Size = New System.Drawing.Size(34, 35)
        Me.RegCenikUbytovaniCelaBudovaBindingNavigatorSaveItem.Text = "Uložit data"
        '
        'RegCenikUbytovaniCelaBudovaDataGridView
        '
        Me.RegCenikUbytovaniCelaBudovaDataGridView.AllowUserToAddRows = False
        Me.RegCenikUbytovaniCelaBudovaDataGridView.AutoGenerateColumns = False
        Me.RegCenikUbytovaniCelaBudovaDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.RegCenikUbytovaniCelaBudovaDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.RegCenikUbytovaniCelaBudovaDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.RegCenikUbytovaniCelaBudovaDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DPH, Me.Poradi})
        Me.RegCenikUbytovaniCelaBudovaDataGridView.DataSource = Me.RegCenikUbytovaniCelaBudovaBindingSource
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.RegCenikUbytovaniCelaBudovaDataGridView.DefaultCellStyle = DataGridViewCellStyle2
        Me.RegCenikUbytovaniCelaBudovaDataGridView.Location = New System.Drawing.Point(0, 48)
        Me.RegCenikUbytovaniCelaBudovaDataGridView.Name = "RegCenikUbytovaniCelaBudovaDataGridView"
        Me.RegCenikUbytovaniCelaBudovaDataGridView.RowHeadersWidth = 62
        Me.RegCenikUbytovaniCelaBudovaDataGridView.RowTemplate.Height = 28
        Me.RegCenikUbytovaniCelaBudovaDataGridView.Size = New System.Drawing.Size(892, 597)
        Me.RegCenikUbytovaniCelaBudovaDataGridView.TabIndex = 1
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(924, 551)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(189, 94)
        Me.ButtonKonec.TabIndex = 2
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'ButtonCenyBezDPH
        '
        Me.ButtonCenyBezDPH.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonCenyBezDPH.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonCenyBezDPH.Location = New System.Drawing.Point(924, 48)
        Me.ButtonCenyBezDPH.Name = "ButtonCenyBezDPH"
        Me.ButtonCenyBezDPH.Size = New System.Drawing.Size(189, 92)
        Me.ButtonCenyBezDPH.TabIndex = 7
        Me.ButtonCenyBezDPH.Text = "Zobrazit ceny bez DPH"
        Me.ButtonCenyBezDPH.UseVisualStyleBackColor = False
        '
        'ButtonPoradi
        '
        Me.ButtonPoradi.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonPoradi.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPoradi.Location = New System.Drawing.Point(924, 198)
        Me.ButtonPoradi.Name = "ButtonPoradi"
        Me.ButtonPoradi.Size = New System.Drawing.Size(189, 92)
        Me.ButtonPoradi.TabIndex = 8
        Me.ButtonPoradi.Text = "Zobrazit pořadí"
        Me.ButtonPoradi.UseVisualStyleBackColor = False
        '
        'RegCenikUbytovaniCelaBudovaTableAdapter
        '
        Me.RegCenikUbytovaniCelaBudovaTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.MSysCompactErrorTableAdapter = Nothing
        Me.TableAdapterManager.regBudovyTableAdapter = Nothing
        Me.TableAdapterManager.regCenikSluzbyTableAdapter = Nothing
        Me.TableAdapterManager.regCenikStravovaniTableAdapter = Nothing
        Me.TableAdapterManager.regCenikUbytovaniCelaBudovaTableAdapter = Me.RegCenikUbytovaniCelaBudovaTableAdapter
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
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "TypUbytovani"
        Me.DataGridViewTextBoxColumn2.HeaderText = "Typ ubytování"
        Me.DataGridViewTextBoxColumn2.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "Cena"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Cena"
        Me.DataGridViewTextBoxColumn3.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.Width = 150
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
        'CenikCelaBudova
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(1178, 665)
        Me.Controls.Add(Me.ButtonPoradi)
        Me.Controls.Add(Me.ButtonCenyBezDPH)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(Me.RegCenikUbytovaniCelaBudovaDataGridView)
        Me.Controls.Add(Me.RegCenikUbytovaniCelaBudovaBindingNavigator)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "CenikCelaBudova"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Ceník ubytování celá budova (jen pro čtení)"
        CType(Me.RegCenikUbytovaniCelaBudovaBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RegCenikUbytovaniCelaBudovaBindingNavigator.ResumeLayout(False)
        Me.RegCenikUbytovaniCelaBudovaBindingNavigator.PerformLayout()
        CType(Me.RegCenikUbytovaniCelaBudovaBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatapenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegCenikUbytovaniCelaBudovaDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DatapenzionDataSet As datapenzionDataSet
    Friend WithEvents RegCenikUbytovaniCelaBudovaBindingSource As BindingSource
    Friend WithEvents RegCenikUbytovaniCelaBudovaTableAdapter As datapenzionDataSetTableAdapters.regCenikUbytovaniCelaBudovaTableAdapter
    Friend WithEvents TableAdapterManager As datapenzionDataSetTableAdapters.TableAdapterManager
    Friend WithEvents RegCenikUbytovaniCelaBudovaBindingNavigator As BindingNavigator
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
    Friend WithEvents RegCenikUbytovaniCelaBudovaBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents RegCenikUbytovaniCelaBudovaDataGridView As DataGridView
    Friend WithEvents ButtonKonec As Button
    Friend WithEvents ButtonCenyBezDPH As Button
    Friend WithEvents ButtonPoradi As Button
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DPH As DataGridViewTextBoxColumn
    Friend WithEvents Poradi As DataGridViewTextBoxColumn
End Class
