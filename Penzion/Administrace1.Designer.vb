<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Administrace1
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
        Dim PrijmeniLabel As System.Windows.Forms.Label
        Dim JmenoLabel As System.Windows.Forms.Label
        Dim LoginLabel As System.Windows.Forms.Label
        Dim HesloLabel As System.Windows.Forms.Label
        Dim PravoAdminaLabel As System.Windows.Forms.Label
        Dim ZakaznikLabel As System.Windows.Forms.Label
        Dim ObjednavkyLabel As System.Windows.Forms.Label
        Dim CiselnikyLabel As System.Windows.Forms.Label
        Dim CenikyLabel As System.Windows.Forms.Label
        Dim IdentifikaceLabel As System.Windows.Forms.Label
        Dim ZalohovaniLabel As System.Windows.Forms.Label
        Dim SluzbyLabel1 As System.Windows.Forms.Label
        Dim Label2 As System.Windows.Forms.Label
        Dim Label3 As System.Windows.Forms.Label
        Dim Label4 As System.Windows.Forms.Label
        Dim Label5 As System.Windows.Forms.Label
        Dim Label1 As System.Windows.Forms.Label
        Dim KontrolaDatCelkovaLabel As System.Windows.Forms.Label
        Dim LiteLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Administrace1))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.DataPenzionDataSet = New WindowsApplication1.DataPenzionDataSet()
        Me.TblAdminBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TblAdminTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblAdminTableAdapter()
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
        Me.RegPravaTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.regPravaTableAdapter()
        Me.TblAdminBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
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
        Me.TblAdminBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.PrijmeniTextBox = New System.Windows.Forms.TextBox()
        Me.JmenoTextBox = New System.Windows.Forms.TextBox()
        Me.LoginTextBox = New System.Windows.Forms.TextBox()
        Me.HesloTextBox = New System.Windows.Forms.TextBox()
        Me.PravoAdminaCheckBox = New System.Windows.Forms.CheckBox()
        Me.ZakaznikComboBox = New System.Windows.Forms.ComboBox()
        Me.RegPravaBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ObjednavkyComboBox = New System.Windows.Forms.ComboBox()
        Me.RegPravaBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.CiselnikyComboBox = New System.Windows.Forms.ComboBox()
        Me.RegPravaBindingSource5 = New System.Windows.Forms.BindingSource(Me.components)
        Me.RegPravaBindingSource2 = New System.Windows.Forms.BindingSource(Me.components)
        Me.CenikyComboBox = New System.Windows.Forms.ComboBox()
        Me.RegPravaBindingSource3 = New System.Windows.Forms.BindingSource(Me.components)
        Me.IdentifikaceComboBox = New System.Windows.Forms.ComboBox()
        Me.RegPravaBindingSource4 = New System.Windows.Forms.BindingSource(Me.components)
        Me.ZalohovaniComboBox = New System.Windows.Forms.ComboBox()
        Me.TblAdminDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.ButtonAdministrace2 = New System.Windows.Forms.Button()
        Me.SluzbyComboBox = New System.Windows.Forms.ComboBox()
        Me.RegPravaBindingSource6 = New System.Windows.Forms.BindingSource(Me.components)
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.ComboBoxLogy = New System.Windows.Forms.ComboBox()
        Me.RegPravaBindingSource8 = New System.Windows.Forms.BindingSource(Me.components)
        Me.ComboBoxKontrolaDatProUK = New System.Windows.Forms.ComboBox()
        Me.RegPravaBindingSource9 = New System.Windows.Forms.BindingSource(Me.components)
        Me.ComboBoxVyberProSV = New System.Windows.Forms.ComboBox()
        Me.RegPravaBindingSource10 = New System.Windows.Forms.BindingSource(Me.components)
        Me.ComboBoxTrzby = New System.Windows.Forms.ComboBox()
        Me.RegPravaBindingSource11 = New System.Windows.Forms.BindingSource(Me.components)
        Me.ComboBoxPrepinace = New System.Windows.Forms.ComboBox()
        Me.RegPravaBindingSource7 = New System.Windows.Forms.BindingSource(Me.components)
        Me.CelkovaKontrolaDatComboBox = New System.Windows.Forms.ComboBox()
        Me.RegPravaBindingSource12 = New System.Windows.Forms.BindingSource(Me.components)
        Me.Label6 = New System.Windows.Forms.Label()
        Me.LiteCheckBox = New System.Windows.Forms.CheckBox()
        Me.Label7 = New System.Windows.Forms.Label()
        PrijmeniLabel = New System.Windows.Forms.Label()
        JmenoLabel = New System.Windows.Forms.Label()
        LoginLabel = New System.Windows.Forms.Label()
        HesloLabel = New System.Windows.Forms.Label()
        PravoAdminaLabel = New System.Windows.Forms.Label()
        ZakaznikLabel = New System.Windows.Forms.Label()
        ObjednavkyLabel = New System.Windows.Forms.Label()
        CiselnikyLabel = New System.Windows.Forms.Label()
        CenikyLabel = New System.Windows.Forms.Label()
        IdentifikaceLabel = New System.Windows.Forms.Label()
        ZalohovaniLabel = New System.Windows.Forms.Label()
        SluzbyLabel1 = New System.Windows.Forms.Label()
        Label2 = New System.Windows.Forms.Label()
        Label3 = New System.Windows.Forms.Label()
        Label4 = New System.Windows.Forms.Label()
        Label5 = New System.Windows.Forms.Label()
        Label1 = New System.Windows.Forms.Label()
        KontrolaDatCelkovaLabel = New System.Windows.Forms.Label()
        LiteLabel = New System.Windows.Forms.Label()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblAdminBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblAdminBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblAdminBindingNavigator.SuspendLayout()
        CType(Me.RegPravaBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegPravaBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegPravaBindingSource5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegPravaBindingSource2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegPravaBindingSource3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegPravaBindingSource4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblAdminDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegPravaBindingSource6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegPravaBindingSource8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegPravaBindingSource9, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegPravaBindingSource10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegPravaBindingSource11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegPravaBindingSource7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegPravaBindingSource12, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PrijmeniLabel
        '
        PrijmeniLabel.AutoSize = True
        PrijmeniLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        PrijmeniLabel.Location = New System.Drawing.Point(664, 100)
        PrijmeniLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        PrijmeniLabel.Name = "PrijmeniLabel"
        PrijmeniLabel.Size = New System.Drawing.Size(87, 25)
        PrijmeniLabel.TabIndex = 1
        PrijmeniLabel.Text = "Příjmení:"
        '
        'JmenoLabel
        '
        JmenoLabel.AutoSize = True
        JmenoLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        JmenoLabel.Location = New System.Drawing.Point(1017, 99)
        JmenoLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        JmenoLabel.Name = "JmenoLabel"
        JmenoLabel.Size = New System.Drawing.Size(78, 25)
        JmenoLabel.TabIndex = 3
        JmenoLabel.Text = "Jméno:"
        '
        'LoginLabel
        '
        LoginLabel.AutoSize = True
        LoginLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        LoginLabel.Location = New System.Drawing.Point(687, 152)
        LoginLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        LoginLabel.Name = "LoginLabel"
        LoginLabel.Size = New System.Drawing.Size(66, 25)
        LoginLabel.TabIndex = 5
        LoginLabel.Text = "Login:"
        '
        'HesloLabel
        '
        HesloLabel.AutoSize = True
        HesloLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        HesloLabel.Location = New System.Drawing.Point(1023, 152)
        HesloLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        HesloLabel.Name = "HesloLabel"
        HesloLabel.Size = New System.Drawing.Size(68, 25)
        HesloLabel.TabIndex = 7
        HesloLabel.Text = "Heslo:"
        '
        'PravoAdminaLabel
        '
        PravoAdminaLabel.AutoSize = True
        PravoAdminaLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        PravoAdminaLabel.Location = New System.Drawing.Point(774, 246)
        PravoAdminaLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        PravoAdminaLabel.Name = "PravoAdminaLabel"
        PravoAdminaLabel.Size = New System.Drawing.Size(196, 25)
        PravoAdminaLabel.TabIndex = 9
        PravoAdminaLabel.Text = "Právo administrátora:"
        '
        'ZakaznikLabel
        '
        ZakaznikLabel.AutoSize = True
        ZakaznikLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ZakaznikLabel.Location = New System.Drawing.Point(874, 342)
        ZakaznikLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        ZakaznikLabel.Name = "ZakaznikLabel"
        ZakaznikLabel.Size = New System.Drawing.Size(101, 25)
        ZakaznikLabel.TabIndex = 11
        ZakaznikLabel.Text = "Zákazníci:"
        '
        'ObjednavkyLabel
        '
        ObjednavkyLabel.AutoSize = True
        ObjednavkyLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ObjednavkyLabel.Location = New System.Drawing.Point(628, 382)
        ObjednavkyLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        ObjednavkyLabel.Name = "ObjednavkyLabel"
        ObjednavkyLabel.Size = New System.Drawing.Size(337, 25)
        ObjednavkyLabel.TabIndex = 13
        ObjednavkyLabel.Text = "Objednávky, obsazení pokojů, platby:"
        '
        'CiselnikyLabel
        '
        CiselnikyLabel.AutoSize = True
        CiselnikyLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        CiselnikyLabel.Location = New System.Drawing.Point(580, 680)
        CiselnikyLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        CiselnikyLabel.Name = "CiselnikyLabel"
        CiselnikyLabel.Size = New System.Drawing.Size(97, 25)
        CiselnikyLabel.TabIndex = 21
        CiselnikyLabel.Text = "Číselníky:"
        '
        'CenikyLabel
        '
        CenikyLabel.AutoSize = True
        CenikyLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        CenikyLabel.Location = New System.Drawing.Point(600, 544)
        CenikyLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        CenikyLabel.Name = "CenikyLabel"
        CenikyLabel.Size = New System.Drawing.Size(79, 25)
        CenikyLabel.TabIndex = 15
        CenikyLabel.Text = "Ceníky:"
        '
        'IdentifikaceLabel
        '
        IdentifikaceLabel.AutoSize = True
        IdentifikaceLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        IdentifikaceLabel.Location = New System.Drawing.Point(562, 590)
        IdentifikaceLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        IdentifikaceLabel.Name = "IdentifikaceLabel"
        IdentifikaceLabel.Size = New System.Drawing.Size(116, 25)
        IdentifikaceLabel.TabIndex = 17
        IdentifikaceLabel.Text = "Identifikace:"
        '
        'ZalohovaniLabel
        '
        ZalohovaniLabel.AutoSize = True
        ZalohovaniLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ZalohovaniLabel.Location = New System.Drawing.Point(567, 634)
        ZalohovaniLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        ZalohovaniLabel.Name = "ZalohovaniLabel"
        ZalohovaniLabel.Size = New System.Drawing.Size(114, 25)
        ZalohovaniLabel.TabIndex = 19
        ZalohovaniLabel.Text = "Zálohování:"
        '
        'SluzbyLabel1
        '
        SluzbyLabel1.AutoSize = True
        SluzbyLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        SluzbyLabel1.Location = New System.Drawing.Point(498, 460)
        SluzbyLabel1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        SluzbyLabel1.Name = "SluzbyLabel1"
        SluzbyLabel1.Size = New System.Drawing.Size(186, 25)
        SluzbyLabel1.TabIndex = 23
        SluzbyLabel1.Text = "Přístup ke Službám:"
        '
        'Label2
        '
        Label2.AutoSize = True
        Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Label2.Location = New System.Drawing.Point(572, 724)
        Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(106, 25)
        Label2.TabIndex = 25
        Label2.Text = "Přepínače:"
        '
        'Label3
        '
        Label3.AutoSize = True
        Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Label3.Location = New System.Drawing.Point(1056, 680)
        Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New System.Drawing.Size(131, 25)
        Label3.TabIndex = 27
        Label3.Text = "Záznam logů:"
        '
        'Label4
        '
        Label4.AutoSize = True
        Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Label4.Location = New System.Drawing.Point(1028, 544)
        Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label4.Name = "Label4"
        Label4.Size = New System.Drawing.Size(156, 25)
        Label4.TabIndex = 29
        Label4.Text = "Ubytovací kniha:"
        '
        'Label5
        '
        Label5.AutoSize = True
        Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Label5.Location = New System.Drawing.Point(1028, 590)
        Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label5.Name = "Label5"
        Label5.Size = New System.Drawing.Size(162, 25)
        Label5.TabIndex = 31
        Label5.Text = "Statistický výkaz:"
        '
        'Label1
        '
        Label1.AutoSize = True
        Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Label1.Location = New System.Drawing.Point(1120, 634)
        Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(68, 25)
        Label1.TabIndex = 33
        Label1.Text = "Tržby:"
        '
        'KontrolaDatCelkovaLabel
        '
        KontrolaDatCelkovaLabel.AutoSize = True
        KontrolaDatCelkovaLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        KontrolaDatCelkovaLabel.Location = New System.Drawing.Point(981, 724)
        KontrolaDatCelkovaLabel.Name = "KontrolaDatCelkovaLabel"
        KontrolaDatCelkovaLabel.Size = New System.Drawing.Size(196, 25)
        KontrolaDatCelkovaLabel.TabIndex = 38
        KontrolaDatCelkovaLabel.Text = "Celková kontrola dat:"
        '
        'LiteLabel
        '
        LiteLabel.AutoSize = True
        LiteLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        LiteLabel.Location = New System.Drawing.Point(716, 285)
        LiteLabel.Name = "LiteLabel"
        LiteLabel.Size = New System.Drawing.Size(255, 25)
        LiteLabel.TabIndex = 41
        LiteLabel.Text = "Odlehčená verze programu:"
        '
        'DataPenzionDataSet
        '
        Me.DataPenzionDataSet.DataSetName = "DataPenzionDataSet"
        Me.DataPenzionDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'TblAdminBindingSource
        '
        Me.TblAdminBindingSource.DataMember = "tblAdmin"
        Me.TblAdminBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'TblAdminTableAdapter
        '
        Me.TblAdminTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.regPravaTableAdapter = Me.RegPravaTableAdapter
        Me.TableAdapterManager.regPredvolbyTableAdapter = Nothing
        Me.TableAdapterManager.regTypPokojeTableAdapter = Nothing
        Me.TableAdapterManager.regZakaznikKategorieTableAdapter = Nothing
        Me.TableAdapterManager.regZemeTableAdapter = Nothing
        Me.TableAdapterManager.regZpusobUhradyTableAdapter = Nothing
        Me.TableAdapterManager.tblAdminTableAdapter = Me.TblAdminTableAdapter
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
        'RegPravaTableAdapter
        '
        Me.RegPravaTableAdapter.ClearBeforeFill = True
        '
        'TblAdminBindingNavigator
        '
        Me.TblAdminBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.TblAdminBindingNavigator.BindingSource = Me.TblAdminBindingSource
        Me.TblAdminBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TblAdminBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.TblAdminBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.TblAdminBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.TblAdminBindingNavigatorSaveItem})
        Me.TblAdminBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TblAdminBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TblAdminBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TblAdminBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TblAdminBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TblAdminBindingNavigator.Name = "TblAdminBindingNavigator"
        Me.TblAdminBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.TblAdminBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TblAdminBindingNavigator.Size = New System.Drawing.Size(1701, 40)
        Me.TblAdminBindingNavigator.TabIndex = 0
        Me.TblAdminBindingNavigator.Text = "BindingNavigator1"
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
        'TblAdminBindingNavigatorSaveItem
        '
        Me.TblAdminBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TblAdminBindingNavigatorSaveItem.Image = CType(resources.GetObject("TblAdminBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TblAdminBindingNavigatorSaveItem.Name = "TblAdminBindingNavigatorSaveItem"
        Me.TblAdminBindingNavigatorSaveItem.Size = New System.Drawing.Size(34, 35)
        Me.TblAdminBindingNavigatorSaveItem.Text = "Save Data"
        '
        'PrijmeniTextBox
        '
        Me.PrijmeniTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblAdminBindingSource, "Prijmeni", True))
        Me.PrijmeniTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.PrijmeniTextBox.Location = New System.Drawing.Point(760, 96)
        Me.PrijmeniTextBox.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.PrijmeniTextBox.Name = "PrijmeniTextBox"
        Me.PrijmeniTextBox.Size = New System.Drawing.Size(235, 30)
        Me.PrijmeniTextBox.TabIndex = 2
        '
        'JmenoTextBox
        '
        Me.JmenoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblAdminBindingSource, "Jmeno", True))
        Me.JmenoTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.JmenoTextBox.Location = New System.Drawing.Point(1102, 96)
        Me.JmenoTextBox.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.JmenoTextBox.Name = "JmenoTextBox"
        Me.JmenoTextBox.Size = New System.Drawing.Size(148, 30)
        Me.JmenoTextBox.TabIndex = 4
        '
        'LoginTextBox
        '
        Me.LoginTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblAdminBindingSource, "Login", True))
        Me.LoginTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LoginTextBox.Location = New System.Drawing.Point(760, 146)
        Me.LoginTextBox.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.LoginTextBox.Name = "LoginTextBox"
        Me.LoginTextBox.Size = New System.Drawing.Size(235, 30)
        Me.LoginTextBox.TabIndex = 6
        '
        'HesloTextBox
        '
        Me.HesloTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblAdminBindingSource, "Heslo", True))
        Me.HesloTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.HesloTextBox.Location = New System.Drawing.Point(1101, 146)
        Me.HesloTextBox.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.HesloTextBox.Name = "HesloTextBox"
        Me.HesloTextBox.Size = New System.Drawing.Size(148, 30)
        Me.HesloTextBox.TabIndex = 8
        '
        'PravoAdminaCheckBox
        '
        Me.PravoAdminaCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblAdminBindingSource, "PravoAdmina", True))
        Me.PravoAdminaCheckBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.PravoAdminaCheckBox.Location = New System.Drawing.Point(986, 242)
        Me.PravoAdminaCheckBox.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.PravoAdminaCheckBox.Name = "PravoAdminaCheckBox"
        Me.PravoAdminaCheckBox.Size = New System.Drawing.Size(56, 36)
        Me.PravoAdminaCheckBox.TabIndex = 10
        Me.PravoAdminaCheckBox.UseVisualStyleBackColor = True
        '
        'ZakaznikComboBox
        '
        Me.ZakaznikComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.TblAdminBindingSource, "Zakaznik", True))
        Me.ZakaznikComboBox.DataSource = Me.RegPravaBindingSource
        Me.ZakaznikComboBox.DisplayMember = "Pravo"
        Me.ZakaznikComboBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ZakaznikComboBox.FormattingEnabled = True
        Me.ZakaznikComboBox.Location = New System.Drawing.Point(986, 338)
        Me.ZakaznikComboBox.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ZakaznikComboBox.Name = "ZakaznikComboBox"
        Me.ZakaznikComboBox.Size = New System.Drawing.Size(238, 33)
        Me.ZakaznikComboBox.TabIndex = 12
        Me.ToolTip1.SetToolTip(Me.ZakaznikComboBox, "Zahrnuje: " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "- zákazníci, " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "- přehled zákazníků")
        Me.ZakaznikComboBox.ValueMember = "ID"
        '
        'RegPravaBindingSource
        '
        Me.RegPravaBindingSource.DataMember = "regPrava"
        Me.RegPravaBindingSource.DataSource = Me.DataPenzionDataSet
        Me.RegPravaBindingSource.Filter = "Filter=1"
        '
        'ObjednavkyComboBox
        '
        Me.ObjednavkyComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.TblAdminBindingSource, "Objednavky", True))
        Me.ObjednavkyComboBox.DataSource = Me.RegPravaBindingSource1
        Me.ObjednavkyComboBox.DisplayMember = "Pravo"
        Me.ObjednavkyComboBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ObjednavkyComboBox.FormattingEnabled = True
        Me.ObjednavkyComboBox.Location = New System.Drawing.Point(986, 378)
        Me.ObjednavkyComboBox.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ObjednavkyComboBox.Name = "ObjednavkyComboBox"
        Me.ObjednavkyComboBox.Size = New System.Drawing.Size(238, 33)
        Me.ObjednavkyComboBox.TabIndex = 14
        Me.ToolTip1.SetToolTip(Me.ObjednavkyComboBox, "Zahrnuje:" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "- přehled objednávek, " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "- obsazenost, " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "- platby")
        Me.ObjednavkyComboBox.ValueMember = "ID"
        '
        'RegPravaBindingSource1
        '
        Me.RegPravaBindingSource1.DataMember = "regPrava"
        Me.RegPravaBindingSource1.DataSource = Me.DataPenzionDataSet
        Me.RegPravaBindingSource1.Filter = "Filter=1"
        '
        'CiselnikyComboBox
        '
        Me.CiselnikyComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.TblAdminBindingSource, "Ciselniky", True))
        Me.CiselnikyComboBox.DataSource = Me.RegPravaBindingSource5
        Me.CiselnikyComboBox.DisplayMember = "Pravo"
        Me.CiselnikyComboBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CiselnikyComboBox.FormattingEnabled = True
        Me.CiselnikyComboBox.Location = New System.Drawing.Point(690, 675)
        Me.CiselnikyComboBox.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.CiselnikyComboBox.Name = "CiselnikyComboBox"
        Me.CiselnikyComboBox.Size = New System.Drawing.Size(238, 33)
        Me.CiselnikyComboBox.TabIndex = 22
        Me.CiselnikyComboBox.ValueMember = "ID"
        '
        'RegPravaBindingSource5
        '
        Me.RegPravaBindingSource5.DataMember = "regPrava"
        Me.RegPravaBindingSource5.DataSource = Me.DataPenzionDataSet
        Me.RegPravaBindingSource5.Filter = "Filter=1"
        '
        'RegPravaBindingSource2
        '
        Me.RegPravaBindingSource2.DataMember = "regPrava"
        Me.RegPravaBindingSource2.DataSource = Me.DataPenzionDataSet
        Me.RegPravaBindingSource2.Filter = "Filter=1"
        '
        'CenikyComboBox
        '
        Me.CenikyComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.TblAdminBindingSource, "Ceniky", True))
        Me.CenikyComboBox.DataSource = Me.RegPravaBindingSource2
        Me.CenikyComboBox.DisplayMember = "Pravo"
        Me.CenikyComboBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CenikyComboBox.FormattingEnabled = True
        Me.CenikyComboBox.Location = New System.Drawing.Point(690, 540)
        Me.CenikyComboBox.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.CenikyComboBox.Name = "CenikyComboBox"
        Me.CenikyComboBox.Size = New System.Drawing.Size(238, 33)
        Me.CenikyComboBox.TabIndex = 16
        Me.CenikyComboBox.ValueMember = "ID"
        '
        'RegPravaBindingSource3
        '
        Me.RegPravaBindingSource3.DataMember = "regPrava"
        Me.RegPravaBindingSource3.DataSource = Me.DataPenzionDataSet
        Me.RegPravaBindingSource3.Filter = "Filter=1"
        '
        'IdentifikaceComboBox
        '
        Me.IdentifikaceComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.TblAdminBindingSource, "Identifikace", True))
        Me.IdentifikaceComboBox.DataSource = Me.RegPravaBindingSource3
        Me.IdentifikaceComboBox.DisplayMember = "Pravo"
        Me.IdentifikaceComboBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.IdentifikaceComboBox.FormattingEnabled = True
        Me.IdentifikaceComboBox.Location = New System.Drawing.Point(690, 585)
        Me.IdentifikaceComboBox.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.IdentifikaceComboBox.Name = "IdentifikaceComboBox"
        Me.IdentifikaceComboBox.Size = New System.Drawing.Size(238, 33)
        Me.IdentifikaceComboBox.TabIndex = 18
        Me.IdentifikaceComboBox.ValueMember = "ID"
        '
        'RegPravaBindingSource4
        '
        Me.RegPravaBindingSource4.DataMember = "regPrava"
        Me.RegPravaBindingSource4.DataSource = Me.DataPenzionDataSet
        Me.RegPravaBindingSource4.Filter = "Filter=2"
        '
        'ZalohovaniComboBox
        '
        Me.ZalohovaniComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.TblAdminBindingSource, "Zalohovani", True))
        Me.ZalohovaniComboBox.DataSource = Me.RegPravaBindingSource4
        Me.ZalohovaniComboBox.DisplayMember = "Pravo"
        Me.ZalohovaniComboBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ZalohovaniComboBox.FormattingEnabled = True
        Me.ZalohovaniComboBox.Location = New System.Drawing.Point(690, 630)
        Me.ZalohovaniComboBox.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ZalohovaniComboBox.Name = "ZalohovaniComboBox"
        Me.ZalohovaniComboBox.Size = New System.Drawing.Size(238, 33)
        Me.ZalohovaniComboBox.TabIndex = 20
        Me.ZalohovaniComboBox.ValueMember = "ID"
        '
        'TblAdminDataGridView
        '
        Me.TblAdminDataGridView.AllowUserToAddRows = False
        Me.TblAdminDataGridView.AllowUserToDeleteRows = False
        Me.TblAdminDataGridView.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TblAdminDataGridView.AutoGenerateColumns = False
        Me.TblAdminDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.TblAdminDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.TblAdminDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.TblAdminDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3})
        Me.TblAdminDataGridView.DataSource = Me.TblAdminBindingSource
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.TblAdminDataGridView.DefaultCellStyle = DataGridViewCellStyle2
        Me.TblAdminDataGridView.Location = New System.Drawing.Point(0, 50)
        Me.TblAdminDataGridView.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.TblAdminDataGridView.Name = "TblAdminDataGridView"
        Me.TblAdminDataGridView.ReadOnly = True
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.TblAdminDataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.TblAdminDataGridView.RowHeadersWidth = 40
        Me.TblAdminDataGridView.Size = New System.Drawing.Size(441, 854)
        Me.TblAdminDataGridView.TabIndex = 37
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "Prijmeni"
        Me.DataGridViewTextBoxColumn2.FillWeight = 132.9545!
        Me.DataGridViewTextBoxColumn2.HeaderText = "Příjmení"
        Me.DataGridViewTextBoxColumn2.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "Jmeno"
        Me.DataGridViewTextBoxColumn3.FillWeight = 132.9545!
        Me.DataGridViewTextBoxColumn3.HeaderText = "Jméno"
        Me.DataGridViewTextBoxColumn3.MinimumWidth = 8
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'ButtonKonec
        '
        Me.ButtonKonec.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(1482, 760)
        Me.ButtonKonec.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(172, 90)
        Me.ButtonKonec.TabIndex = 36
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'ButtonAdministrace2
        '
        Me.ButtonAdministrace2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonAdministrace2.AutoEllipsis = True
        Me.ButtonAdministrace2.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonAdministrace2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonAdministrace2.Location = New System.Drawing.Point(1482, 180)
        Me.ButtonAdministrace2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ButtonAdministrace2.Name = "ButtonAdministrace2"
        Me.ButtonAdministrace2.Size = New System.Drawing.Size(172, 90)
        Me.ButtonAdministrace2.TabIndex = 35
        Me.ButtonAdministrace2.Text = "Celkový přehled administrace"
        Me.ButtonAdministrace2.UseVisualStyleBackColor = False
        '
        'SluzbyComboBox
        '
        Me.SluzbyComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.TblAdminBindingSource, "Sluzby", True))
        Me.SluzbyComboBox.DataSource = Me.RegPravaBindingSource6
        Me.SluzbyComboBox.DisplayMember = "Pravo"
        Me.SluzbyComboBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.SluzbyComboBox.FormattingEnabled = True
        Me.SluzbyComboBox.Location = New System.Drawing.Point(693, 456)
        Me.SluzbyComboBox.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.SluzbyComboBox.Name = "SluzbyComboBox"
        Me.SluzbyComboBox.Size = New System.Drawing.Size(238, 33)
        Me.SluzbyComboBox.TabIndex = 24
        Me.ToolTip1.SetToolTip(Me.SluzbyComboBox, "Povoluje nebo zakazuje celkový přístup ke službám.")
        Me.SluzbyComboBox.ValueMember = "ID"
        '
        'RegPravaBindingSource6
        '
        Me.RegPravaBindingSource6.DataMember = "regPrava"
        Me.RegPravaBindingSource6.DataSource = Me.DataPenzionDataSet
        Me.RegPravaBindingSource6.Filter = "Filter=2"
        '
        'ComboBoxLogy
        '
        Me.ComboBoxLogy.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.TblAdminBindingSource, "Logy", True))
        Me.ComboBoxLogy.DataSource = Me.RegPravaBindingSource8
        Me.ComboBoxLogy.DisplayMember = "Pravo"
        Me.ComboBoxLogy.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ComboBoxLogy.FormattingEnabled = True
        Me.ComboBoxLogy.Location = New System.Drawing.Point(1196, 675)
        Me.ComboBoxLogy.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ComboBoxLogy.Name = "ComboBoxLogy"
        Me.ComboBoxLogy.Size = New System.Drawing.Size(238, 33)
        Me.ComboBoxLogy.TabIndex = 28
        Me.ToolTip1.SetToolTip(Me.ComboBoxLogy, "Plný přístup:  plný přístup do záznamu logů" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Jen pro čtení: jen pro čtení záznamů" &
        " logů" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Zakázáno:  žádný přístup do záznamu logů" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10))
        Me.ComboBoxLogy.ValueMember = "ID"
        '
        'RegPravaBindingSource8
        '
        Me.RegPravaBindingSource8.DataMember = "regPrava"
        Me.RegPravaBindingSource8.DataSource = Me.DataPenzionDataSet
        Me.RegPravaBindingSource8.Filter = "Filter=2"
        '
        'ComboBoxKontrolaDatProUK
        '
        Me.ComboBoxKontrolaDatProUK.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.TblAdminBindingSource, "KontrolaDatProUK", True))
        Me.ComboBoxKontrolaDatProUK.DataSource = Me.RegPravaBindingSource9
        Me.ComboBoxKontrolaDatProUK.DisplayMember = "Pravo"
        Me.ComboBoxKontrolaDatProUK.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ComboBoxKontrolaDatProUK.FormattingEnabled = True
        Me.ComboBoxKontrolaDatProUK.Location = New System.Drawing.Point(1196, 540)
        Me.ComboBoxKontrolaDatProUK.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ComboBoxKontrolaDatProUK.Name = "ComboBoxKontrolaDatProUK"
        Me.ComboBoxKontrolaDatProUK.Size = New System.Drawing.Size(238, 33)
        Me.ComboBoxKontrolaDatProUK.TabIndex = 30
        Me.ToolTip1.SetToolTip(Me.ComboBoxKontrolaDatProUK, "Plný přístup:  plný přístup do Ubytovací knihy" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Jen pro čtení: zakazuje přístup d" &
        "o Kontrola dat pro Ubytovací knihu" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Zakázáno:  žádný přístup do Ubytovací knihy" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10))
        Me.ComboBoxKontrolaDatProUK.ValueMember = "ID"
        '
        'RegPravaBindingSource9
        '
        Me.RegPravaBindingSource9.DataMember = "regPrava"
        Me.RegPravaBindingSource9.DataSource = Me.DataPenzionDataSet
        Me.RegPravaBindingSource9.Filter = "Filter=1"
        '
        'ComboBoxVyberProSV
        '
        Me.ComboBoxVyberProSV.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.TblAdminBindingSource, "VyberProStatVykaz", True))
        Me.ComboBoxVyberProSV.DataSource = Me.RegPravaBindingSource10
        Me.ComboBoxVyberProSV.DisplayMember = "Pravo"
        Me.ComboBoxVyberProSV.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ComboBoxVyberProSV.FormattingEnabled = True
        Me.ComboBoxVyberProSV.Location = New System.Drawing.Point(1196, 585)
        Me.ComboBoxVyberProSV.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ComboBoxVyberProSV.Name = "ComboBoxVyberProSV"
        Me.ComboBoxVyberProSV.Size = New System.Drawing.Size(238, 33)
        Me.ComboBoxVyberProSV.TabIndex = 32
        Me.ToolTip1.SetToolTip(Me.ComboBoxVyberProSV, "Plný přístup:  plný přístup do Statistického výkazu" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Jen pro čtení: zakazuje přís" &
        "tup do Výběr pro Statistický výkaz" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Zakázáno:  žádný přístup do Statistického vý" &
        "kezu" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10))
        Me.ComboBoxVyberProSV.ValueMember = "ID"
        '
        'RegPravaBindingSource10
        '
        Me.RegPravaBindingSource10.DataMember = "regPrava"
        Me.RegPravaBindingSource10.DataSource = Me.DataPenzionDataSet
        Me.RegPravaBindingSource10.Filter = "Filter=1"
        '
        'ComboBoxTrzby
        '
        Me.ComboBoxTrzby.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.TblAdminBindingSource, "Trzby", True))
        Me.ComboBoxTrzby.DataSource = Me.RegPravaBindingSource11
        Me.ComboBoxTrzby.DisplayMember = "Pravo"
        Me.ComboBoxTrzby.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ComboBoxTrzby.FormattingEnabled = True
        Me.ComboBoxTrzby.Location = New System.Drawing.Point(1196, 630)
        Me.ComboBoxTrzby.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ComboBoxTrzby.Name = "ComboBoxTrzby"
        Me.ComboBoxTrzby.Size = New System.Drawing.Size(238, 33)
        Me.ComboBoxTrzby.TabIndex = 34
        Me.ToolTip1.SetToolTip(Me.ComboBoxTrzby, "Plný přístup:  plný přístup do Tržby" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Jen pro čtení: jen pro čtení Tržby" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Zakázán" &
        "o:  žádný přístup do Tržby" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10))
        Me.ComboBoxTrzby.ValueMember = "ID"
        '
        'RegPravaBindingSource11
        '
        Me.RegPravaBindingSource11.DataMember = "regPrava"
        Me.RegPravaBindingSource11.DataSource = Me.DataPenzionDataSet
        Me.RegPravaBindingSource11.Filter = "Filter=1"
        '
        'ComboBoxPrepinace
        '
        Me.ComboBoxPrepinace.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.TblAdminBindingSource, "Prepinace", True))
        Me.ComboBoxPrepinace.DataSource = Me.RegPravaBindingSource7
        Me.ComboBoxPrepinace.DisplayMember = "Pravo"
        Me.ComboBoxPrepinace.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ComboBoxPrepinace.FormattingEnabled = True
        Me.ComboBoxPrepinace.Location = New System.Drawing.Point(690, 720)
        Me.ComboBoxPrepinace.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ComboBoxPrepinace.Name = "ComboBoxPrepinace"
        Me.ComboBoxPrepinace.Size = New System.Drawing.Size(238, 33)
        Me.ComboBoxPrepinace.TabIndex = 26
        Me.ComboBoxPrepinace.ValueMember = "ID"
        '
        'RegPravaBindingSource7
        '
        Me.RegPravaBindingSource7.DataMember = "regPrava"
        Me.RegPravaBindingSource7.DataSource = Me.DataPenzionDataSet
        Me.RegPravaBindingSource7.Filter = "Filter=1"
        '
        'CelkovaKontrolaDatComboBox
        '
        Me.CelkovaKontrolaDatComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.TblAdminBindingSource, "BBB", True))
        Me.CelkovaKontrolaDatComboBox.DataSource = Me.RegPravaBindingSource12
        Me.CelkovaKontrolaDatComboBox.DisplayMember = "Pravo"
        Me.CelkovaKontrolaDatComboBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CelkovaKontrolaDatComboBox.FormattingEnabled = True
        Me.CelkovaKontrolaDatComboBox.Location = New System.Drawing.Point(1196, 720)
        Me.CelkovaKontrolaDatComboBox.Name = "CelkovaKontrolaDatComboBox"
        Me.CelkovaKontrolaDatComboBox.Size = New System.Drawing.Size(238, 33)
        Me.CelkovaKontrolaDatComboBox.TabIndex = 39
        Me.CelkovaKontrolaDatComboBox.ValueMember = "ID"
        '
        'RegPravaBindingSource12
        '
        Me.RegPravaBindingSource12.DataMember = "regPrava"
        Me.RegPravaBindingSource12.DataSource = Me.DataPenzionDataSet
        Me.RegPravaBindingSource12.Filter = "Filter=2"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label6.Location = New System.Drawing.Point(498, 506)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(102, 25)
        Me.Label6.TabIndex = 40
        Me.Label6.Tag = "NoScale"
        Me.Label6.Text = "SLUŽBY:"
        '
        'LiteCheckBox
        '
        Me.LiteCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblAdminBindingSource, "Lite", True))
        Me.LiteCheckBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LiteCheckBox.Location = New System.Drawing.Point(986, 285)
        Me.LiteCheckBox.Name = "LiteCheckBox"
        Me.LiteCheckBox.Size = New System.Drawing.Size(104, 24)
        Me.LiteCheckBox.TabIndex = 42
        Me.LiteCheckBox.UseVisualStyleBackColor = True
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label7.Location = New System.Drawing.Point(1023, 285)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(244, 25)
        Me.Label7.TabIndex = 43
        Me.Label7.Text = "(bez Obsazenost a Platby)"
        '
        'Administrace1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(144.0!, 144.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.AutoSize = True
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(1701, 921)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(LiteLabel)
        Me.Controls.Add(Me.LiteCheckBox)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(KontrolaDatCelkovaLabel)
        Me.Controls.Add(Me.CelkovaKontrolaDatComboBox)
        Me.Controls.Add(Label1)
        Me.Controls.Add(Me.ComboBoxTrzby)
        Me.Controls.Add(Label5)
        Me.Controls.Add(Me.ComboBoxVyberProSV)
        Me.Controls.Add(Label4)
        Me.Controls.Add(Me.ComboBoxKontrolaDatProUK)
        Me.Controls.Add(Label3)
        Me.Controls.Add(Me.ComboBoxLogy)
        Me.Controls.Add(Label2)
        Me.Controls.Add(Me.ComboBoxPrepinace)
        Me.Controls.Add(SluzbyLabel1)
        Me.Controls.Add(Me.SluzbyComboBox)
        Me.Controls.Add(Me.ButtonAdministrace2)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(Me.TblAdminDataGridView)
        Me.Controls.Add(ZalohovaniLabel)
        Me.Controls.Add(Me.ZalohovaniComboBox)
        Me.Controls.Add(IdentifikaceLabel)
        Me.Controls.Add(Me.IdentifikaceComboBox)
        Me.Controls.Add(CenikyLabel)
        Me.Controls.Add(Me.CenikyComboBox)
        Me.Controls.Add(CiselnikyLabel)
        Me.Controls.Add(Me.CiselnikyComboBox)
        Me.Controls.Add(ObjednavkyLabel)
        Me.Controls.Add(Me.ObjednavkyComboBox)
        Me.Controls.Add(ZakaznikLabel)
        Me.Controls.Add(Me.ZakaznikComboBox)
        Me.Controls.Add(PravoAdminaLabel)
        Me.Controls.Add(Me.PravoAdminaCheckBox)
        Me.Controls.Add(HesloLabel)
        Me.Controls.Add(Me.HesloTextBox)
        Me.Controls.Add(LoginLabel)
        Me.Controls.Add(Me.LoginTextBox)
        Me.Controls.Add(JmenoLabel)
        Me.Controls.Add(Me.JmenoTextBox)
        Me.Controls.Add(PrijmeniLabel)
        Me.Controls.Add(Me.PrijmeniTextBox)
        Me.Controls.Add(Me.TblAdminBindingNavigator)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Name = "Administrace1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Administrace uživatelů"
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblAdminBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblAdminBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblAdminBindingNavigator.ResumeLayout(False)
        Me.TblAdminBindingNavigator.PerformLayout()
        CType(Me.RegPravaBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegPravaBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegPravaBindingSource5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegPravaBindingSource2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegPravaBindingSource3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegPravaBindingSource4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblAdminDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegPravaBindingSource6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegPravaBindingSource8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegPravaBindingSource9, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegPravaBindingSource10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegPravaBindingSource11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegPravaBindingSource7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegPravaBindingSource12, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataPenzionDataSet As WindowsApplication1.DataPenzionDataSet
    Friend WithEvents TblAdminBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TblAdminTableAdapter As WindowsApplication1.DataPenzionDataSetTableAdapters.tblAdminTableAdapter
    Friend WithEvents TableAdapterManager As WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager
    Friend WithEvents TblAdminBindingNavigator As System.Windows.Forms.BindingNavigator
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
    Friend WithEvents TblAdminBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents PrijmeniTextBox As System.Windows.Forms.TextBox
    Friend WithEvents JmenoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LoginTextBox As System.Windows.Forms.TextBox
    Friend WithEvents HesloTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PravoAdminaCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents ZakaznikComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents ObjednavkyComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents CiselnikyComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents CenikyComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents IdentifikaceComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents ZalohovaniComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents TblAdminDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents ButtonKonec As System.Windows.Forms.Button
    Friend WithEvents ButtonAdministrace2 As System.Windows.Forms.Button
    Friend WithEvents RegPravaBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents RegPravaTableAdapter As WindowsApplication1.DataPenzionDataSetTableAdapters.regPravaTableAdapter
    Friend WithEvents RegPravaBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents RegPravaBindingSource2 As System.Windows.Forms.BindingSource
    Friend WithEvents RegPravaBindingSource3 As System.Windows.Forms.BindingSource
    Friend WithEvents RegPravaBindingSource4 As System.Windows.Forms.BindingSource
    Friend WithEvents RegPravaBindingSource5 As System.Windows.Forms.BindingSource
    Friend WithEvents SluzbyComboBox As ComboBox
    Friend WithEvents RegPravaBindingSource6 As BindingSource
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents ComboBoxPrepinace As ComboBox
    Friend WithEvents RegPravaBindingSource7 As BindingSource
    Friend WithEvents ComboBoxLogy As ComboBox
    Friend WithEvents RegPravaBindingSource8 As BindingSource
    Friend WithEvents ComboBoxKontrolaDatProUK As ComboBox
    Friend WithEvents RegPravaBindingSource9 As BindingSource
    Friend WithEvents ComboBoxVyberProSV As ComboBox
    Friend WithEvents RegPravaBindingSource10 As BindingSource
    Friend WithEvents ComboBoxTrzby As ComboBox
    Friend WithEvents RegPravaBindingSource11 As BindingSource
    Friend WithEvents CelkovaKontrolaDatComboBox As ComboBox
    Friend WithEvents RegPravaBindingSource12 As BindingSource
    Friend WithEvents Label6 As Label
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents LiteCheckBox As CheckBox
    Friend WithEvents Label7 As Label
End Class
