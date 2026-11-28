<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ZalohaKoduProjektu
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
        Dim ProjectSourceLabel As System.Windows.Forms.Label
        Dim ProjectDestinationLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ZalohaKoduProjektu))
        Me.TblKonstantyBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.TblKonstantyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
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
        Me.TblKonstantyBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.ButtonSource = New System.Windows.Forms.Button()
        Me.ButtonDestination = New System.Windows.Forms.Button()
        Me.ButtonProtokolZmen = New System.Windows.Forms.Button()
        Me.ButtonZalohaProjektu = New System.Windows.Forms.Button()
        Me.ProjektZdrojKoduTextBox = New System.Windows.Forms.TextBox()
        Me.ProjektZalohaKoduTextBox = New System.Windows.Forms.TextBox()
        Me.TblKonstantyTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblKonstantyTableAdapter()
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
        ProjectSourceLabel = New System.Windows.Forms.Label()
        ProjectDestinationLabel = New System.Windows.Forms.Label()
        CType(Me.TblKonstantyBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblKonstantyBindingNavigator.SuspendLayout()
        CType(Me.TblKonstantyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ProjectSourceLabel
        '
        ProjectSourceLabel.AutoSize = True
        ProjectSourceLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ProjectSourceLabel.Location = New System.Drawing.Point(58, 43)
        ProjectSourceLabel.Name = "ProjectSourceLabel"
        ProjectSourceLabel.Size = New System.Drawing.Size(324, 25)
        ProjectSourceLabel.TabIndex = 6
        ProjectSourceLabel.Tag = "NoScale"
        ProjectSourceLabel.Text = "Cesta ke zdrojovému kódu projektu:"
        '
        'ProjectDestinationLabel
        '
        ProjectDestinationLabel.AutoSize = True
        ProjectDestinationLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ProjectDestinationLabel.Location = New System.Drawing.Point(58, 142)
        ProjectDestinationLabel.Name = "ProjectDestinationLabel"
        ProjectDestinationLabel.Size = New System.Drawing.Size(387, 25)
        ProjectDestinationLabel.TabIndex = 8
        ProjectDestinationLabel.Tag = "NoScale"
        ProjectDestinationLabel.Text = "Cesta k zálohám zdrojového kódu projektu:"
        '
        'TblKonstantyBindingNavigator
        '
        Me.TblKonstantyBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.TblKonstantyBindingNavigator.BindingSource = Me.TblKonstantyBindingSource
        Me.TblKonstantyBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TblKonstantyBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.TblKonstantyBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.TblKonstantyBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.TblKonstantyBindingNavigatorSaveItem})
        Me.TblKonstantyBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TblKonstantyBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TblKonstantyBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TblKonstantyBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TblKonstantyBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TblKonstantyBindingNavigator.Name = "TblKonstantyBindingNavigator"
        Me.TblKonstantyBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.TblKonstantyBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TblKonstantyBindingNavigator.Size = New System.Drawing.Size(1078, 32)
        Me.TblKonstantyBindingNavigator.TabIndex = 0
        Me.TblKonstantyBindingNavigator.Text = "BindingNavigator1"
        Me.TblKonstantyBindingNavigator.Visible = False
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
        'TblKonstantyBindingSource
        '
        Me.TblKonstantyBindingSource.DataMember = "tblKonstanty"
        Me.TblKonstantyBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'DataPenzionDataSet
        '
        Me.DataPenzionDataSet.DataSetName = "DataPenzionDataSet"
        Me.DataPenzionDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(62, 27)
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
        Me.BindingNavigatorPositionItem.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(50, 39)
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
        'TblKonstantyBindingNavigatorSaveItem
        '
        Me.TblKonstantyBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TblKonstantyBindingNavigatorSaveItem.Image = CType(resources.GetObject("TblKonstantyBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TblKonstantyBindingNavigatorSaveItem.Name = "TblKonstantyBindingNavigatorSaveItem"
        Me.TblKonstantyBindingNavigatorSaveItem.Size = New System.Drawing.Size(34, 27)
        Me.TblKonstantyBindingNavigatorSaveItem.Text = "Uložit data"
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(446, 463)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(180, 92)
        Me.ButtonKonec.TabIndex = 1
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'ButtonSource
        '
        Me.ButtonSource.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonSource.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonSource.Location = New System.Drawing.Point(888, 50)
        Me.ButtonSource.Name = "ButtonSource"
        Me.ButtonSource.Size = New System.Drawing.Size(130, 70)
        Me.ButtonSource.TabIndex = 4
        Me.ButtonSource.Text = "Nastavení"
        Me.ButtonSource.UseVisualStyleBackColor = False
        '
        'ButtonDestination
        '
        Me.ButtonDestination.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonDestination.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonDestination.Location = New System.Drawing.Point(888, 148)
        Me.ButtonDestination.Name = "ButtonDestination"
        Me.ButtonDestination.Size = New System.Drawing.Size(130, 70)
        Me.ButtonDestination.TabIndex = 5
        Me.ButtonDestination.Text = "Nastavení"
        Me.ButtonDestination.UseVisualStyleBackColor = False
        '
        'ButtonProtokolZmen
        '
        Me.ButtonProtokolZmen.FlatAppearance.BorderColor = System.Drawing.Color.Maroon
        Me.ButtonProtokolZmen.FlatAppearance.BorderSize = 2
        Me.ButtonProtokolZmen.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ButtonProtokolZmen.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonProtokolZmen.Location = New System.Drawing.Point(62, 289)
        Me.ButtonProtokolZmen.Name = "ButtonProtokolZmen"
        Me.ButtonProtokolZmen.Size = New System.Drawing.Size(200, 91)
        Me.ButtonProtokolZmen.TabIndex = 3
        Me.ButtonProtokolZmen.Tag = "NoScale"
        Me.ButtonProtokolZmen.Text = "Protokol změn" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "(F5)"
        Me.ButtonProtokolZmen.UseVisualStyleBackColor = True
        '
        'ButtonZalohaProjektu
        '
        Me.ButtonZalohaProjektu.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonZalohaProjektu.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.ButtonZalohaProjektu.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ButtonZalohaProjektu.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonZalohaProjektu.ForeColor = System.Drawing.Color.Maroon
        Me.ButtonZalohaProjektu.Location = New System.Drawing.Point(386, 266)
        Me.ButtonZalohaProjektu.Name = "ButtonZalohaProjektu"
        Me.ButtonZalohaProjektu.Size = New System.Drawing.Size(309, 135)
        Me.ButtonZalohaProjektu.TabIndex = 2
        Me.ButtonZalohaProjektu.Tag = "NoScale"
        Me.ButtonZalohaProjektu.Text = "Zálohování projektu" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "(F6)"
        Me.ButtonZalohaProjektu.UseVisualStyleBackColor = False
        '
        'ProjektZdrojKoduTextBox
        '
        Me.ProjektZdrojKoduTextBox.AcceptsTab = True
        Me.ProjektZdrojKoduTextBox.BackColor = System.Drawing.SystemColors.Control
        Me.ProjektZdrojKoduTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblKonstantyBindingSource, "CestaProjectSource", True))
        Me.ProjektZdrojKoduTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ProjektZdrojKoduTextBox.Location = New System.Drawing.Point(62, 73)
        Me.ProjektZdrojKoduTextBox.Name = "ProjektZdrojKoduTextBox"
        Me.ProjektZdrojKoduTextBox.ReadOnly = True
        Me.ProjektZdrojKoduTextBox.Size = New System.Drawing.Size(772, 30)
        Me.ProjektZdrojKoduTextBox.TabIndex = 7
        '
        'ProjektZalohaKoduTextBox
        '
        Me.ProjektZalohaKoduTextBox.BackColor = System.Drawing.SystemColors.Control
        Me.ProjektZalohaKoduTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblKonstantyBindingSource, "CestaProjectDestination", True))
        Me.ProjektZalohaKoduTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ProjektZalohaKoduTextBox.Location = New System.Drawing.Point(62, 171)
        Me.ProjektZalohaKoduTextBox.Name = "ProjektZalohaKoduTextBox"
        Me.ProjektZalohaKoduTextBox.ReadOnly = True
        Me.ProjektZalohaKoduTextBox.Size = New System.Drawing.Size(772, 30)
        Me.ProjektZalohaKoduTextBox.TabIndex = 9
        '
        'TblKonstantyTableAdapter
        '
        Me.TblKonstantyTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.tblKonstantyTableAdapter = Me.TblKonstantyTableAdapter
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
        'ZalohaKoduProjektu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(1078, 594)
        Me.Controls.Add(Me.ProjektZalohaKoduTextBox)
        Me.Controls.Add(Me.ProjektZdrojKoduTextBox)
        Me.Controls.Add(Me.ButtonZalohaProjektu)
        Me.Controls.Add(Me.ButtonProtokolZmen)
        Me.Controls.Add(Me.ButtonDestination)
        Me.Controls.Add(Me.ButtonSource)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(ProjectDestinationLabel)
        Me.Controls.Add(ProjectSourceLabel)
        Me.Controls.Add(Me.TblKonstantyBindingNavigator)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "ZalohaKoduProjektu"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Zálohování projektu"
        CType(Me.TblKonstantyBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblKonstantyBindingNavigator.ResumeLayout(False)
        Me.TblKonstantyBindingNavigator.PerformLayout()
        CType(Me.TblKonstantyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataPenzionDataSet As DataPenzionDataSet
    Friend WithEvents TblKonstantyBindingSource As BindingSource
    Friend WithEvents TblKonstantyTableAdapter As DataPenzionDataSetTableAdapters.tblKonstantyTableAdapter
    Friend WithEvents TableAdapterManager As DataPenzionDataSetTableAdapters.TableAdapterManager
    Friend WithEvents TblKonstantyBindingNavigator As BindingNavigator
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
    Friend WithEvents TblKonstantyBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents ButtonKonec As Button
    Friend WithEvents ButtonSource As Button
    Friend WithEvents ButtonDestination As Button
    Friend WithEvents ButtonProtokolZmen As Button
    Friend WithEvents ButtonZalohaProjektu As Button
    Friend WithEvents ProjektZdrojKoduTextBox As TextBox
    Friend WithEvents ProjektZalohaKoduTextBox As TextBox
End Class
