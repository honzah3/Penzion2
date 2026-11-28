<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Platby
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
        Dim IDLabel As System.Windows.Forms.Label
        Dim ID_ObjLabel As System.Windows.Forms.Label
        Dim ID_ZakLabel As System.Windows.Forms.Label
        Dim Platba_CelkemLabel As System.Windows.Forms.Label
        Dim SlevaKčLabel As System.Windows.Forms.Label
        Dim Sleva_Label As System.Windows.Forms.Label
        Dim ZbyvaDoplatitLabel As System.Windows.Forms.Label
        Dim SazbaDPH_Label As System.Windows.Forms.Label
        Dim CenaCelkemBezDPHLabel As System.Windows.Forms.Label
        Dim DPHLabel As System.Windows.Forms.Label
        Dim CenaCelkemSDPHLabel As System.Windows.Forms.Label
        Dim CelkemBezDPHPoSleveLabel As System.Windows.Forms.Label
        Dim DPHPoSleveLabel As System.Windows.Forms.Label
        Dim CelkemSDPHPoSleveLabel As System.Windows.Forms.Label
        Dim ZalohaZaplacenaLabel As System.Windows.Forms.Label
        Dim ID_ZpusobUhradyLabel As System.Windows.Forms.Label
        Dim CisloFakturyLabel As System.Windows.Forms.Label
        Dim DatumVystaveniLabel As System.Windows.Forms.Label
        Dim DatumSplatnostiLabel As System.Windows.Forms.Label
        Dim DatumZaplaceniLabel As System.Windows.Forms.Label
        Dim ID_PlacenoKomuLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Platby))
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.TblPlatbyZaUbytovaniSouhrnBindingSource = New System.Windows.Forms.BindingSource(Me.components)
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
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.IDTextBox = New System.Windows.Forms.TextBox()
        Me.ID_ObjTextBox = New System.Windows.Forms.TextBox()
        Me.ID_ZakTextBox = New System.Windows.Forms.TextBox()
        Me.Platba_CelkemTextBox = New System.Windows.Forms.TextBox()
        Me.SlevaKčTextBox = New System.Windows.Forms.TextBox()
        Me.Sleva_TextBox = New System.Windows.Forms.TextBox()
        Me.ZbyvaDoplatitTextBox = New System.Windows.Forms.TextBox()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.TblPlatbyZaUbytovaniSouhrnTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblPlatbyZaUbytovaniSouhrnTableAdapter()
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
        Me.SazbaDPH_TextBox = New System.Windows.Forms.TextBox()
        Me.CenaCelkemBezDPHTextBox = New System.Windows.Forms.TextBox()
        Me.DPHTextBox = New System.Windows.Forms.TextBox()
        Me.CenaCelkemSDPHTextBox = New System.Windows.Forms.TextBox()
        Me.CelkemBezDPHPoSleveTextBox = New System.Windows.Forms.TextBox()
        Me.DPHPoSleveTextBox = New System.Windows.Forms.TextBox()
        Me.CelkemSDPHPoSleveTextBox = New System.Windows.Forms.TextBox()
        Me.ZalohaZaplacenaTextBox = New System.Windows.Forms.TextBox()
        Me.ID_ZpusobUhradyComboBox = New System.Windows.Forms.ComboBox()
        Me.RegZpusobUhradyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CisloFakturyTextBox = New System.Windows.Forms.TextBox()
        Me.DatumVystaveniTextBox = New System.Windows.Forms.TextBox()
        Me.DatumSplatnostiTextBox = New System.Windows.Forms.TextBox()
        Me.DatumZaplaceniTextBox = New System.Windows.Forms.TextBox()
        Me.ID_PlacenoKomuComboBox = New System.Windows.Forms.ComboBox()
        Me.RegPlacenoKomuBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.RegZpusobUhradyTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.regZpusobUhradyTableAdapter()
        Me.RegPlacenoKomuTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.regPlacenoKomuTableAdapter()
        Me.ButtonPlatbyPoPokojich = New System.Windows.Forms.Button()
        Me.ButtonJednotnaCena = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TextBoxZakaznik = New System.Windows.Forms.TextBox()
        Me.ButtonCenaZaDum = New System.Windows.Forms.Button()
        Me.ButtonCenaDleCeniku = New System.Windows.Forms.Button()
        Me.ZaplacenoCheckBox = New System.Windows.Forms.CheckBox()
        Me.CenaZaDumCheckBox = New System.Windows.Forms.CheckBox()
        Me.JednotnaCenaCheckBox = New System.Windows.Forms.CheckBox()
        Me.PlatneCenikyCheckBox = New System.Windows.Forms.CheckBox()
        Me.RegBudovyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.RegBudovyTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.regBudovyTableAdapter()
        Me.IDComboBoxBudova = New System.Windows.Forms.ComboBox()
        Me.DataPenzionDataSetBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LabelBudova = New System.Windows.Forms.Label()
        Me.ButtonTisk = New System.Windows.Forms.Button()
        Me.TextBoxPocetNoci = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.TextBoxDospeli = New System.Windows.Forms.TextBox()
        Me.TextBoxDeti_6_15 = New System.Windows.Forms.TextBox()
        Me.TextBoxDeti_2_6 = New System.Windows.Forms.TextBox()
        Me.TextBoxDeti_0_2 = New System.Windows.Forms.TextBox()
        Me.TextBoxPes = New System.Windows.Forms.TextBox()
        Me.ButtonCenik = New System.Windows.Forms.Button()
        Me.ButtonZakaznik = New System.Windows.Forms.Button()
        Me.ButtonObjednavka = New System.Windows.Forms.Button()
        Me.ButtonObsazenost = New System.Windows.Forms.Button()
        Me.LabelZaplaceno = New System.Windows.Forms.Label()
        Me.TextBoxMetodaVypoctu = New System.Windows.Forms.TextBox()
        Me.ID_BudTextBox = New System.Windows.Forms.TextBox()
        Me.ButtonZaplaceno = New System.Windows.Forms.Button()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.ButtonZmenaCeniku = New System.Windows.Forms.Button()
        Me.RegCenikyUbytovaniBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.RegCenikyUbytovaniTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.regCenikyUbytovaniTableAdapter()
        Me.TextBoxCenik = New System.Windows.Forms.TextBox()
        Me.ButtonCelaBudova = New System.Windows.Forms.Button()
        IDLabel = New System.Windows.Forms.Label()
        ID_ObjLabel = New System.Windows.Forms.Label()
        ID_ZakLabel = New System.Windows.Forms.Label()
        Platba_CelkemLabel = New System.Windows.Forms.Label()
        SlevaKčLabel = New System.Windows.Forms.Label()
        Sleva_Label = New System.Windows.Forms.Label()
        ZbyvaDoplatitLabel = New System.Windows.Forms.Label()
        SazbaDPH_Label = New System.Windows.Forms.Label()
        CenaCelkemBezDPHLabel = New System.Windows.Forms.Label()
        DPHLabel = New System.Windows.Forms.Label()
        CenaCelkemSDPHLabel = New System.Windows.Forms.Label()
        CelkemBezDPHPoSleveLabel = New System.Windows.Forms.Label()
        DPHPoSleveLabel = New System.Windows.Forms.Label()
        CelkemSDPHPoSleveLabel = New System.Windows.Forms.Label()
        ZalohaZaplacenaLabel = New System.Windows.Forms.Label()
        ID_ZpusobUhradyLabel = New System.Windows.Forms.Label()
        CisloFakturyLabel = New System.Windows.Forms.Label()
        DatumVystaveniLabel = New System.Windows.Forms.Label()
        DatumSplatnostiLabel = New System.Windows.Forms.Label()
        DatumZaplaceniLabel = New System.Windows.Forms.Label()
        ID_PlacenoKomuLabel = New System.Windows.Forms.Label()
        CType(Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator.SuspendLayout()
        CType(Me.TblPlatbyZaUbytovaniSouhrnBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegZpusobUhradyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegPlacenoKomuBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegBudovyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataPenzionDataSetBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegCenikyUbytovaniBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'IDLabel
        '
        IDLabel.AutoSize = True
        IDLabel.Enabled = False
        IDLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        IDLabel.Location = New System.Drawing.Point(56, 30)
        IDLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        IDLabel.Name = "IDLabel"
        IDLabel.Size = New System.Drawing.Size(37, 25)
        IDLabel.TabIndex = 1
        IDLabel.Text = "ID:"
        '
        'ID_ObjLabel
        '
        ID_ObjLabel.AutoSize = True
        ID_ObjLabel.Enabled = False
        ID_ObjLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ID_ObjLabel.Location = New System.Drawing.Point(232, 30)
        ID_ObjLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        ID_ObjLabel.Name = "ID_ObjLabel"
        ID_ObjLabel.Size = New System.Drawing.Size(73, 25)
        ID_ObjLabel.TabIndex = 3
        ID_ObjLabel.Text = "ID Obj:"
        '
        'ID_ZakLabel
        '
        ID_ZakLabel.AutoSize = True
        ID_ZakLabel.Enabled = False
        ID_ZakLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ID_ZakLabel.Location = New System.Drawing.Point(418, 30)
        ID_ZakLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        ID_ZakLabel.Name = "ID_ZakLabel"
        ID_ZakLabel.Size = New System.Drawing.Size(75, 25)
        ID_ZakLabel.TabIndex = 5
        ID_ZakLabel.Text = "ID Zak:"
        '
        'Platba_CelkemLabel
        '
        Platba_CelkemLabel.AutoSize = True
        Platba_CelkemLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Platba_CelkemLabel.Location = New System.Drawing.Point(106, 368)
        Platba_CelkemLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Platba_CelkemLabel.Name = "Platba_CelkemLabel"
        Platba_CelkemLabel.Size = New System.Drawing.Size(185, 29)
        Platba_CelkemLabel.TabIndex = 11
        Platba_CelkemLabel.Tag = "NoScale"
        Platba_CelkemLabel.Text = "Platba celkem:"
        '
        'SlevaKčLabel
        '
        SlevaKčLabel.AutoSize = True
        SlevaKčLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        SlevaKčLabel.Location = New System.Drawing.Point(702, 364)
        SlevaKčLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        SlevaKčLabel.Name = "SlevaKčLabel"
        SlevaKčLabel.Size = New System.Drawing.Size(97, 25)
        SlevaKčLabel.TabIndex = 21
        SlevaKčLabel.Text = "Sleva Kč:"
        '
        'Sleva_Label
        '
        Sleva_Label.AutoSize = True
        Sleva_Label.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Sleva_Label.Location = New System.Drawing.Point(708, 404)
        Sleva_Label.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Sleva_Label.Name = "Sleva_Label"
        Sleva_Label.Size = New System.Drawing.Size(91, 25)
        Sleva_Label.TabIndex = 23
        Sleva_Label.Text = "Sleva %:"
        '
        'ZbyvaDoplatitLabel
        '
        ZbyvaDoplatitLabel.AutoSize = True
        ZbyvaDoplatitLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ZbyvaDoplatitLabel.Location = New System.Drawing.Point(592, 802)
        ZbyvaDoplatitLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        ZbyvaDoplatitLabel.Name = "ZbyvaDoplatitLabel"
        ZbyvaDoplatitLabel.Size = New System.Drawing.Size(215, 32)
        ZbyvaDoplatitLabel.TabIndex = 33
        ZbyvaDoplatitLabel.Tag = "NoScale"
        ZbyvaDoplatitLabel.Text = "Zbývá doplatit:"
        '
        'SazbaDPH_Label
        '
        SazbaDPH_Label.AutoSize = True
        SazbaDPH_Label.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        SazbaDPH_Label.Location = New System.Drawing.Point(146, 412)
        SazbaDPH_Label.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        SazbaDPH_Label.Name = "SazbaDPH_Label"
        SazbaDPH_Label.Size = New System.Drawing.Size(144, 25)
        SazbaDPH_Label.TabIndex = 13
        SazbaDPH_Label.Text = "Sazba DPH %:"
        '
        'CenaCelkemBezDPHLabel
        '
        CenaCelkemBezDPHLabel.AutoSize = True
        CenaCelkemBezDPHLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        CenaCelkemBezDPHLabel.Location = New System.Drawing.Point(74, 546)
        CenaCelkemBezDPHLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        CenaCelkemBezDPHLabel.Name = "CenaCelkemBezDPHLabel"
        CenaCelkemBezDPHLabel.Size = New System.Drawing.Size(216, 25)
        CenaCelkemBezDPHLabel.TabIndex = 15
        CenaCelkemBezDPHLabel.Text = "Cena celkem bez DPH:"
        '
        'DPHLabel
        '
        DPHLabel.AutoSize = True
        DPHLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DPHLabel.Location = New System.Drawing.Point(231, 582)
        DPHLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        DPHLabel.Name = "DPHLabel"
        DPHLabel.Size = New System.Drawing.Size(59, 25)
        DPHLabel.TabIndex = 17
        DPHLabel.Text = "DPH:"
        '
        'CenaCelkemSDPHLabel
        '
        CenaCelkemSDPHLabel.AutoSize = True
        CenaCelkemSDPHLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        CenaCelkemSDPHLabel.Location = New System.Drawing.Point(48, 624)
        CenaCelkemSDPHLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        CenaCelkemSDPHLabel.Name = "CenaCelkemSDPHLabel"
        CenaCelkemSDPHLabel.Size = New System.Drawing.Size(242, 25)
        CenaCelkemSDPHLabel.TabIndex = 19
        CenaCelkemSDPHLabel.Text = "Cena celkem včetně DPH:"
        '
        'CelkemBezDPHPoSleveLabel
        '
        CelkemBezDPHPoSleveLabel.AutoSize = True
        CelkemBezDPHPoSleveLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        CelkemBezDPHPoSleveLabel.Location = New System.Drawing.Point(554, 548)
        CelkemBezDPHPoSleveLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        CelkemBezDPHPoSleveLabel.Name = "CelkemBezDPHPoSleveLabel"
        CelkemBezDPHPoSleveLabel.Size = New System.Drawing.Size(246, 25)
        CelkemBezDPHPoSleveLabel.TabIndex = 25
        CelkemBezDPHPoSleveLabel.Text = "Celkem bez DPH po slevě:"
        '
        'DPHPoSleveLabel
        '
        DPHPoSleveLabel.AutoSize = True
        DPHPoSleveLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DPHPoSleveLabel.Location = New System.Drawing.Point(664, 582)
        DPHPoSleveLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        DPHPoSleveLabel.Name = "DPHPoSleveLabel"
        DPHPoSleveLabel.Size = New System.Drawing.Size(137, 25)
        DPHPoSleveLabel.TabIndex = 27
        DPHPoSleveLabel.Text = "DPH po slevě:"
        '
        'CelkemSDPHPoSleveLabel
        '
        CelkemSDPHPoSleveLabel.AutoSize = True
        CelkemSDPHPoSleveLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        CelkemSDPHPoSleveLabel.Location = New System.Drawing.Point(522, 626)
        CelkemSDPHPoSleveLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        CelkemSDPHPoSleveLabel.Name = "CelkemSDPHPoSleveLabel"
        CelkemSDPHPoSleveLabel.Size = New System.Drawing.Size(272, 25)
        CelkemSDPHPoSleveLabel.TabIndex = 29
        CelkemSDPHPoSleveLabel.Text = "Celkem včetně DPH po slevě:"
        '
        'ZalohaZaplacenaLabel
        '
        ZalohaZaplacenaLabel.AutoSize = True
        ZalohaZaplacenaLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ZalohaZaplacenaLabel.Location = New System.Drawing.Point(628, 741)
        ZalohaZaplacenaLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        ZalohaZaplacenaLabel.Name = "ZalohaZaplacenaLabel"
        ZalohaZaplacenaLabel.Size = New System.Drawing.Size(173, 25)
        ZalohaZaplacenaLabel.TabIndex = 31
        ZalohaZaplacenaLabel.Text = "Zaplacená záloha:"
        '
        'ID_ZpusobUhradyLabel
        '
        ID_ZpusobUhradyLabel.AutoSize = True
        ID_ZpusobUhradyLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ID_ZpusobUhradyLabel.Location = New System.Drawing.Point(1054, 362)
        ID_ZpusobUhradyLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        ID_ZpusobUhradyLabel.Name = "ID_ZpusobUhradyLabel"
        ID_ZpusobUhradyLabel.Size = New System.Drawing.Size(149, 25)
        ID_ZpusobUhradyLabel.TabIndex = 35
        ID_ZpusobUhradyLabel.Text = "Způsob úhrady:"
        '
        'CisloFakturyLabel
        '
        CisloFakturyLabel.AutoSize = True
        CisloFakturyLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        CisloFakturyLabel.Location = New System.Drawing.Point(1078, 414)
        CisloFakturyLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        CisloFakturyLabel.Name = "CisloFakturyLabel"
        CisloFakturyLabel.Size = New System.Drawing.Size(125, 25)
        CisloFakturyLabel.TabIndex = 37
        CisloFakturyLabel.Text = "Číslo faktury:"
        '
        'DatumVystaveniLabel
        '
        DatumVystaveniLabel.AutoSize = True
        DatumVystaveniLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DatumVystaveniLabel.Location = New System.Drawing.Point(1041, 474)
        DatumVystaveniLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        DatumVystaveniLabel.Name = "DatumVystaveniLabel"
        DatumVystaveniLabel.Size = New System.Drawing.Size(162, 25)
        DatumVystaveniLabel.TabIndex = 39
        DatumVystaveniLabel.Text = "Datum vystavení:"
        '
        'DatumSplatnostiLabel
        '
        DatumSplatnostiLabel.AutoSize = True
        DatumSplatnostiLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DatumSplatnostiLabel.Location = New System.Drawing.Point(1041, 519)
        DatumSplatnostiLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        DatumSplatnostiLabel.Name = "DatumSplatnostiLabel"
        DatumSplatnostiLabel.Size = New System.Drawing.Size(162, 25)
        DatumSplatnostiLabel.TabIndex = 41
        DatumSplatnostiLabel.Text = "Datum splatnosti:"
        '
        'DatumZaplaceniLabel
        '
        DatumZaplaceniLabel.AutoSize = True
        DatumZaplaceniLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DatumZaplaceniLabel.Location = New System.Drawing.Point(1040, 573)
        DatumZaplaceniLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        DatumZaplaceniLabel.Name = "DatumZaplaceniLabel"
        DatumZaplaceniLabel.Size = New System.Drawing.Size(163, 25)
        DatumZaplaceniLabel.TabIndex = 43
        DatumZaplaceniLabel.Text = "Datum zaplacení:"
        '
        'ID_PlacenoKomuLabel
        '
        ID_PlacenoKomuLabel.AutoSize = True
        ID_PlacenoKomuLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ID_PlacenoKomuLabel.Location = New System.Drawing.Point(1060, 626)
        ID_PlacenoKomuLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        ID_PlacenoKomuLabel.Name = "ID_PlacenoKomuLabel"
        ID_PlacenoKomuLabel.Size = New System.Drawing.Size(142, 25)
        ID_PlacenoKomuLabel.TabIndex = 45
        ID_PlacenoKomuLabel.Text = "Placeno komu:"
        '
        'TblPlatbyZaUbytovaniSouhrnBindingNavigator
        '
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator.BindingSource = Me.TblPlatbyZaUbytovaniSouhrnBindingSource
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.TblPlatbyZaUbytovaniSouhrnBindingNavigatorSaveItem})
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator.Name = "TblPlatbyZaUbytovaniSouhrnBindingNavigator"
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator.Size = New System.Drawing.Size(1940, 32)
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator.TabIndex = 0
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator.Text = "BindingNavigator1"
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator.Visible = False
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(34, 27)
        Me.BindingNavigatorAddNewItem.Text = "Add new"
        '
        'TblPlatbyZaUbytovaniSouhrnBindingSource
        '
        Me.TblPlatbyZaUbytovaniSouhrnBindingSource.DataMember = "tblPlatbyZaUbytovaniSouhrn"
        Me.TblPlatbyZaUbytovaniSouhrnBindingSource.DataSource = Me.DataPenzionDataSet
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
        Me.BindingNavigatorCountItem.ToolTipText = "Total number of items"
        '
        'BindingNavigatorDeleteItem
        '
        Me.BindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorDeleteItem.Image = CType(resources.GetObject("BindingNavigatorDeleteItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorDeleteItem.Name = "BindingNavigatorDeleteItem"
        Me.BindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorDeleteItem.Size = New System.Drawing.Size(34, 27)
        Me.BindingNavigatorDeleteItem.Text = "Delete"
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(34, 27)
        Me.BindingNavigatorMoveFirstItem.Text = "Move first"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(34, 27)
        Me.BindingNavigatorMovePreviousItem.Text = "Move previous"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 32)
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
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 32)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(34, 27)
        Me.BindingNavigatorMoveNextItem.Text = "Move next"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(34, 27)
        Me.BindingNavigatorMoveLastItem.Text = "Move last"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 32)
        '
        'TblPlatbyZaUbytovaniSouhrnBindingNavigatorSaveItem
        '
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigatorSaveItem.Image = CType(resources.GetObject("TblPlatbyZaUbytovaniSouhrnBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigatorSaveItem.Name = "TblPlatbyZaUbytovaniSouhrnBindingNavigatorSaveItem"
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigatorSaveItem.Size = New System.Drawing.Size(34, 27)
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigatorSaveItem.Text = "Save Data"
        '
        'IDTextBox
        '
        Me.IDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "ID", True))
        Me.IDTextBox.Enabled = False
        Me.IDTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.IDTextBox.Location = New System.Drawing.Point(104, 27)
        Me.IDTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.IDTextBox.Name = "IDTextBox"
        Me.IDTextBox.ReadOnly = True
        Me.IDTextBox.Size = New System.Drawing.Size(78, 30)
        Me.IDTextBox.TabIndex = 2
        '
        'ID_ObjTextBox
        '
        Me.ID_ObjTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "ID_Obj", True))
        Me.ID_ObjTextBox.Enabled = False
        Me.ID_ObjTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ID_ObjTextBox.Location = New System.Drawing.Point(312, 26)
        Me.ID_ObjTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.ID_ObjTextBox.Name = "ID_ObjTextBox"
        Me.ID_ObjTextBox.ReadOnly = True
        Me.ID_ObjTextBox.Size = New System.Drawing.Size(74, 30)
        Me.ID_ObjTextBox.TabIndex = 4
        '
        'ID_ZakTextBox
        '
        Me.ID_ZakTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "ID_Zak", True))
        Me.ID_ZakTextBox.Enabled = False
        Me.ID_ZakTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ID_ZakTextBox.Location = New System.Drawing.Point(501, 27)
        Me.ID_ZakTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.ID_ZakTextBox.Name = "ID_ZakTextBox"
        Me.ID_ZakTextBox.ReadOnly = True
        Me.ID_ZakTextBox.Size = New System.Drawing.Size(82, 30)
        Me.ID_ZakTextBox.TabIndex = 6
        '
        'Platba_CelkemTextBox
        '
        Me.Platba_CelkemTextBox.BackColor = System.Drawing.SystemColors.Control
        Me.Platba_CelkemTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "Platba_Celkem", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, "0", "N2"))
        Me.Platba_CelkemTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Platba_CelkemTextBox.ForeColor = System.Drawing.Color.Black
        Me.Platba_CelkemTextBox.Location = New System.Drawing.Point(309, 362)
        Me.Platba_CelkemTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.Platba_CelkemTextBox.Name = "Platba_CelkemTextBox"
        Me.Platba_CelkemTextBox.ReadOnly = True
        Me.Platba_CelkemTextBox.Size = New System.Drawing.Size(216, 35)
        Me.Platba_CelkemTextBox.TabIndex = 12
        Me.Platba_CelkemTextBox.TabStop = False
        '
        'SlevaKčTextBox
        '
        Me.SlevaKčTextBox.BackColor = System.Drawing.Color.LightGreen
        Me.SlevaKčTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "SlevaKč", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, "0", "N2"))
        Me.SlevaKčTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.SlevaKčTextBox.Location = New System.Drawing.Point(818, 362)
        Me.SlevaKčTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.SlevaKčTextBox.Name = "SlevaKčTextBox"
        Me.SlevaKčTextBox.Size = New System.Drawing.Size(148, 30)
        Me.SlevaKčTextBox.TabIndex = 22
        '
        'Sleva_TextBox
        '
        Me.Sleva_TextBox.BackColor = System.Drawing.Color.LightGreen
        Me.Sleva_TextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "Sleva%", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, "0", "N2"))
        Me.Sleva_TextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Sleva_TextBox.Location = New System.Drawing.Point(818, 400)
        Me.Sleva_TextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.Sleva_TextBox.Name = "Sleva_TextBox"
        Me.Sleva_TextBox.Size = New System.Drawing.Size(148, 30)
        Me.Sleva_TextBox.TabIndex = 24
        '
        'ZbyvaDoplatitTextBox
        '
        Me.ZbyvaDoplatitTextBox.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ZbyvaDoplatitTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "ZbyvaDoplatit", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, Nothing, "N2"))
        Me.ZbyvaDoplatitTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ZbyvaDoplatitTextBox.ForeColor = System.Drawing.Color.Maroon
        Me.ZbyvaDoplatitTextBox.Location = New System.Drawing.Point(818, 796)
        Me.ZbyvaDoplatitTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.ZbyvaDoplatitTextBox.Name = "ZbyvaDoplatitTextBox"
        Me.ZbyvaDoplatitTextBox.ReadOnly = True
        Me.ZbyvaDoplatitTextBox.Size = New System.Drawing.Size(280, 43)
        Me.ZbyvaDoplatitTextBox.TabIndex = 34
        Me.ZbyvaDoplatitTextBox.TabStop = False
        Me.ZbyvaDoplatitTextBox.Tag = "NoScalr"
        '
        'ButtonKonec
        '
        Me.ButtonKonec.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonKonec.Location = New System.Drawing.Point(1706, 818)
        Me.ButtonKonec.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(180, 90)
        Me.ButtonKonec.TabIndex = 53
        Me.ButtonKonec.Text = "Přehled objednávek (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'TblPlatbyZaUbytovaniSouhrnTableAdapter
        '
        Me.TblPlatbyZaUbytovaniSouhrnTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.tblPlatbyZaUbytovaniSouhrnTableAdapter = Me.TblPlatbyZaUbytovaniSouhrnTableAdapter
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
        'SazbaDPH_TextBox
        '
        Me.SazbaDPH_TextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "SazbaDPH%", True))
        Me.SazbaDPH_TextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.SazbaDPH_TextBox.ForeColor = System.Drawing.Color.Black
        Me.SazbaDPH_TextBox.Location = New System.Drawing.Point(309, 410)
        Me.SazbaDPH_TextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.SazbaDPH_TextBox.Name = "SazbaDPH_TextBox"
        Me.SazbaDPH_TextBox.ReadOnly = True
        Me.SazbaDPH_TextBox.Size = New System.Drawing.Size(43, 30)
        Me.SazbaDPH_TextBox.TabIndex = 14
        Me.SazbaDPH_TextBox.TabStop = False
        '
        'CenaCelkemBezDPHTextBox
        '
        Me.CenaCelkemBezDPHTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "CenaCelkemBezDPH", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, Nothing, "N2"))
        Me.CenaCelkemBezDPHTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CenaCelkemBezDPHTextBox.Location = New System.Drawing.Point(309, 543)
        Me.CenaCelkemBezDPHTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.CenaCelkemBezDPHTextBox.Name = "CenaCelkemBezDPHTextBox"
        Me.CenaCelkemBezDPHTextBox.ReadOnly = True
        Me.CenaCelkemBezDPHTextBox.Size = New System.Drawing.Size(148, 30)
        Me.CenaCelkemBezDPHTextBox.TabIndex = 16
        Me.CenaCelkemBezDPHTextBox.TabStop = False
        '
        'DPHTextBox
        '
        Me.DPHTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "DPH", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, Nothing, "N2"))
        Me.DPHTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DPHTextBox.Location = New System.Drawing.Point(309, 582)
        Me.DPHTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.DPHTextBox.Name = "DPHTextBox"
        Me.DPHTextBox.ReadOnly = True
        Me.DPHTextBox.Size = New System.Drawing.Size(148, 30)
        Me.DPHTextBox.TabIndex = 18
        Me.DPHTextBox.TabStop = False
        '
        'CenaCelkemSDPHTextBox
        '
        Me.CenaCelkemSDPHTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "CenaCelkemSDPH", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, Nothing, "N2"))
        Me.CenaCelkemSDPHTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CenaCelkemSDPHTextBox.Location = New System.Drawing.Point(309, 621)
        Me.CenaCelkemSDPHTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.CenaCelkemSDPHTextBox.Name = "CenaCelkemSDPHTextBox"
        Me.CenaCelkemSDPHTextBox.ReadOnly = True
        Me.CenaCelkemSDPHTextBox.Size = New System.Drawing.Size(148, 30)
        Me.CenaCelkemSDPHTextBox.TabIndex = 20
        Me.CenaCelkemSDPHTextBox.TabStop = False
        '
        'CelkemBezDPHPoSleveTextBox
        '
        Me.CelkemBezDPHPoSleveTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "CelkemBezDPHPoSleve", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, Nothing, "N2"))
        Me.CelkemBezDPHPoSleveTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CelkemBezDPHPoSleveTextBox.Location = New System.Drawing.Point(818, 543)
        Me.CelkemBezDPHPoSleveTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.CelkemBezDPHPoSleveTextBox.Name = "CelkemBezDPHPoSleveTextBox"
        Me.CelkemBezDPHPoSleveTextBox.ReadOnly = True
        Me.CelkemBezDPHPoSleveTextBox.Size = New System.Drawing.Size(148, 30)
        Me.CelkemBezDPHPoSleveTextBox.TabIndex = 26
        Me.CelkemBezDPHPoSleveTextBox.TabStop = False
        '
        'DPHPoSleveTextBox
        '
        Me.DPHPoSleveTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "DPHPoSleve", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, Nothing, "N2"))
        Me.DPHPoSleveTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DPHPoSleveTextBox.Location = New System.Drawing.Point(818, 582)
        Me.DPHPoSleveTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.DPHPoSleveTextBox.Name = "DPHPoSleveTextBox"
        Me.DPHPoSleveTextBox.ReadOnly = True
        Me.DPHPoSleveTextBox.Size = New System.Drawing.Size(148, 30)
        Me.DPHPoSleveTextBox.TabIndex = 28
        Me.DPHPoSleveTextBox.TabStop = False
        '
        'CelkemSDPHPoSleveTextBox
        '
        Me.CelkemSDPHPoSleveTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "CelkemSDPHPoSleve", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, Nothing, "N2"))
        Me.CelkemSDPHPoSleveTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CelkemSDPHPoSleveTextBox.Location = New System.Drawing.Point(818, 621)
        Me.CelkemSDPHPoSleveTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.CelkemSDPHPoSleveTextBox.Name = "CelkemSDPHPoSleveTextBox"
        Me.CelkemSDPHPoSleveTextBox.ReadOnly = True
        Me.CelkemSDPHPoSleveTextBox.Size = New System.Drawing.Size(148, 30)
        Me.CelkemSDPHPoSleveTextBox.TabIndex = 30
        Me.CelkemSDPHPoSleveTextBox.TabStop = False
        '
        'ZalohaZaplacenaTextBox
        '
        Me.ZalohaZaplacenaTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "ZalohaZaplacena", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, Nothing, "N2"))
        Me.ZalohaZaplacenaTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ZalohaZaplacenaTextBox.Location = New System.Drawing.Point(819, 736)
        Me.ZalohaZaplacenaTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.ZalohaZaplacenaTextBox.Name = "ZalohaZaplacenaTextBox"
        Me.ZalohaZaplacenaTextBox.ReadOnly = True
        Me.ZalohaZaplacenaTextBox.Size = New System.Drawing.Size(148, 30)
        Me.ZalohaZaplacenaTextBox.TabIndex = 32
        Me.ZalohaZaplacenaTextBox.TabStop = False
        '
        'ID_ZpusobUhradyComboBox
        '
        Me.ID_ZpusobUhradyComboBox.BackColor = System.Drawing.Color.LightGreen
        Me.ID_ZpusobUhradyComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "ID_ZpusobUhrady", True))
        Me.ID_ZpusobUhradyComboBox.DataSource = Me.RegZpusobUhradyBindingSource
        Me.ID_ZpusobUhradyComboBox.DisplayMember = "ZpusobUhrady"
        Me.ID_ZpusobUhradyComboBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ID_ZpusobUhradyComboBox.FormattingEnabled = True
        Me.ID_ZpusobUhradyComboBox.Location = New System.Drawing.Point(1222, 358)
        Me.ID_ZpusobUhradyComboBox.Margin = New System.Windows.Forms.Padding(4)
        Me.ID_ZpusobUhradyComboBox.Name = "ID_ZpusobUhradyComboBox"
        Me.ID_ZpusobUhradyComboBox.Size = New System.Drawing.Size(232, 33)
        Me.ID_ZpusobUhradyComboBox.TabIndex = 36
        Me.ID_ZpusobUhradyComboBox.ValueMember = "ID"
        '
        'RegZpusobUhradyBindingSource
        '
        Me.RegZpusobUhradyBindingSource.DataMember = "regZpusobUhrady"
        Me.RegZpusobUhradyBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'CisloFakturyTextBox
        '
        Me.CisloFakturyTextBox.BackColor = System.Drawing.Color.LightGreen
        Me.CisloFakturyTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "CisloFaktury", True))
        Me.CisloFakturyTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CisloFakturyTextBox.Location = New System.Drawing.Point(1222, 411)
        Me.CisloFakturyTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.CisloFakturyTextBox.Name = "CisloFakturyTextBox"
        Me.CisloFakturyTextBox.Size = New System.Drawing.Size(148, 30)
        Me.CisloFakturyTextBox.TabIndex = 38
        '
        'DatumVystaveniTextBox
        '
        Me.DatumVystaveniTextBox.BackColor = System.Drawing.Color.LightGreen
        Me.DatumVystaveniTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "DatumVystaveni", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, "?", "d"))
        Me.DatumVystaveniTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DatumVystaveniTextBox.Location = New System.Drawing.Point(1222, 464)
        Me.DatumVystaveniTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.DatumVystaveniTextBox.Name = "DatumVystaveniTextBox"
        Me.DatumVystaveniTextBox.Size = New System.Drawing.Size(148, 30)
        Me.DatumVystaveniTextBox.TabIndex = 40
        '
        'DatumSplatnostiTextBox
        '
        Me.DatumSplatnostiTextBox.BackColor = System.Drawing.Color.LightGreen
        Me.DatumSplatnostiTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "DatumSplatnosti", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, "?", "d"))
        Me.DatumSplatnostiTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DatumSplatnostiTextBox.Location = New System.Drawing.Point(1222, 519)
        Me.DatumSplatnostiTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.DatumSplatnostiTextBox.Name = "DatumSplatnostiTextBox"
        Me.DatumSplatnostiTextBox.Size = New System.Drawing.Size(148, 30)
        Me.DatumSplatnostiTextBox.TabIndex = 42
        '
        'DatumZaplaceniTextBox
        '
        Me.DatumZaplaceniTextBox.BackColor = System.Drawing.Color.LightGreen
        Me.DatumZaplaceniTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "DatumZaplaceni", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, "?", "d"))
        Me.DatumZaplaceniTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DatumZaplaceniTextBox.Location = New System.Drawing.Point(1222, 570)
        Me.DatumZaplaceniTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.DatumZaplaceniTextBox.Name = "DatumZaplaceniTextBox"
        Me.DatumZaplaceniTextBox.Size = New System.Drawing.Size(148, 30)
        Me.DatumZaplaceniTextBox.TabIndex = 44
        '
        'ID_PlacenoKomuComboBox
        '
        Me.ID_PlacenoKomuComboBox.BackColor = System.Drawing.Color.LightGreen
        Me.ID_PlacenoKomuComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "ID_PlacenoKomu", True))
        Me.ID_PlacenoKomuComboBox.DataSource = Me.RegPlacenoKomuBindingSource
        Me.ID_PlacenoKomuComboBox.DisplayMember = "PlacenoKomu"
        Me.ID_PlacenoKomuComboBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ID_PlacenoKomuComboBox.FormattingEnabled = True
        Me.ID_PlacenoKomuComboBox.Location = New System.Drawing.Point(1222, 620)
        Me.ID_PlacenoKomuComboBox.Margin = New System.Windows.Forms.Padding(4)
        Me.ID_PlacenoKomuComboBox.Name = "ID_PlacenoKomuComboBox"
        Me.ID_PlacenoKomuComboBox.Size = New System.Drawing.Size(180, 33)
        Me.ID_PlacenoKomuComboBox.TabIndex = 46
        Me.ID_PlacenoKomuComboBox.ValueMember = "ID"
        '
        'RegPlacenoKomuBindingSource
        '
        Me.RegPlacenoKomuBindingSource.DataMember = "regPlacenoKomu"
        Me.RegPlacenoKomuBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'RegZpusobUhradyTableAdapter
        '
        Me.RegZpusobUhradyTableAdapter.ClearBeforeFill = True
        '
        'RegPlacenoKomuTableAdapter
        '
        Me.RegPlacenoKomuTableAdapter.ClearBeforeFill = True
        '
        'ButtonPlatbyPoPokojich
        '
        Me.ButtonPlatbyPoPokojich.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonPlatbyPoPokojich.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonPlatbyPoPokojich.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPlatbyPoPokojich.Location = New System.Drawing.Point(1706, 194)
        Me.ButtonPlatbyPoPokojich.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonPlatbyPoPokojich.Name = "ButtonPlatbyPoPokojich"
        Me.ButtonPlatbyPoPokojich.Size = New System.Drawing.Size(180, 90)
        Me.ButtonPlatbyPoPokojich.TabIndex = 52
        Me.ButtonPlatbyPoPokojich.TabStop = False
        Me.ButtonPlatbyPoPokojich.Text = "Platby po pokojích"
        Me.ButtonPlatbyPoPokojich.UseVisualStyleBackColor = False
        '
        'ButtonJednotnaCena
        '
        Me.ButtonJednotnaCena.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonJednotnaCena.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonJednotnaCena.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonJednotnaCena.Location = New System.Drawing.Point(1466, 194)
        Me.ButtonJednotnaCena.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonJednotnaCena.Name = "ButtonJednotnaCena"
        Me.ButtonJednotnaCena.Size = New System.Drawing.Size(180, 90)
        Me.ButtonJednotnaCena.TabIndex = 51
        Me.ButtonJednotnaCena.TabStop = False
        Me.ButtonJednotnaCena.Text = "Jednotná cena"
        Me.ButtonJednotnaCena.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label1.Location = New System.Drawing.Point(146, 140)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(97, 25)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "Zákazník:"
        '
        'TextBoxZakaznik
        '
        Me.TextBoxZakaznik.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.TextBoxZakaznik.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxZakaznik.ForeColor = System.Drawing.Color.Maroon
        Me.TextBoxZakaznik.Location = New System.Drawing.Point(256, 128)
        Me.TextBoxZakaznik.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBoxZakaznik.Name = "TextBoxZakaznik"
        Me.TextBoxZakaznik.ReadOnly = True
        Me.TextBoxZakaznik.Size = New System.Drawing.Size(590, 48)
        Me.TextBoxZakaznik.TabIndex = 10
        Me.TextBoxZakaznik.Tag = "NoScale"
        '
        'ButtonCenaZaDum
        '
        Me.ButtonCenaZaDum.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonCenaZaDum.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonCenaZaDum.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonCenaZaDum.Location = New System.Drawing.Point(1466, 310)
        Me.ButtonCenaZaDum.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonCenaZaDum.Name = "ButtonCenaZaDum"
        Me.ButtonCenaZaDum.Size = New System.Drawing.Size(180, 90)
        Me.ButtonCenaZaDum.TabIndex = 62
        Me.ButtonCenaZaDum.TabStop = False
        Me.ButtonCenaZaDum.Text = "Cena za celý dům"
        Me.ButtonCenaZaDum.UseVisualStyleBackColor = False
        '
        'ButtonCenaDleCeniku
        '
        Me.ButtonCenaDleCeniku.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonCenaDleCeniku.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonCenaDleCeniku.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonCenaDleCeniku.Location = New System.Drawing.Point(1466, 76)
        Me.ButtonCenaDleCeniku.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonCenaDleCeniku.Name = "ButtonCenaDleCeniku"
        Me.ButtonCenaDleCeniku.Size = New System.Drawing.Size(180, 90)
        Me.ButtonCenaDleCeniku.TabIndex = 66
        Me.ButtonCenaDleCeniku.TabStop = False
        Me.ButtonCenaDleCeniku.Text = "Cena dle ceníku"
        Me.ButtonCenaDleCeniku.UseVisualStyleBackColor = False
        '
        'ZaplacenoCheckBox
        '
        Me.ZaplacenoCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "Zaplaceno", True))
        Me.ZaplacenoCheckBox.Location = New System.Drawing.Point(1342, 808)
        Me.ZaplacenoCheckBox.Margin = New System.Windows.Forms.Padding(4)
        Me.ZaplacenoCheckBox.Name = "ZaplacenoCheckBox"
        Me.ZaplacenoCheckBox.Size = New System.Drawing.Size(28, 36)
        Me.ZaplacenoCheckBox.TabIndex = 67
        Me.ZaplacenoCheckBox.UseVisualStyleBackColor = True
        '
        'CenaZaDumCheckBox
        '
        Me.CenaZaDumCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "CenaZaDum", True))
        Me.CenaZaDumCheckBox.Location = New System.Drawing.Point(1342, 762)
        Me.CenaZaDumCheckBox.Margin = New System.Windows.Forms.Padding(4)
        Me.CenaZaDumCheckBox.Name = "CenaZaDumCheckBox"
        Me.CenaZaDumCheckBox.Size = New System.Drawing.Size(28, 36)
        Me.CenaZaDumCheckBox.TabIndex = 68
        Me.CenaZaDumCheckBox.UseVisualStyleBackColor = True
        '
        'JednotnaCenaCheckBox
        '
        Me.JednotnaCenaCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "JednotnaCena", True))
        Me.JednotnaCenaCheckBox.Location = New System.Drawing.Point(1342, 722)
        Me.JednotnaCenaCheckBox.Margin = New System.Windows.Forms.Padding(4)
        Me.JednotnaCenaCheckBox.Name = "JednotnaCenaCheckBox"
        Me.JednotnaCenaCheckBox.Size = New System.Drawing.Size(28, 36)
        Me.JednotnaCenaCheckBox.TabIndex = 69
        Me.JednotnaCenaCheckBox.UseVisualStyleBackColor = True
        '
        'PlatneCenikyCheckBox
        '
        Me.PlatneCenikyCheckBox.BackColor = System.Drawing.SystemColors.Control
        Me.PlatneCenikyCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "PlatneCeniky", True))
        Me.PlatneCenikyCheckBox.ForeColor = System.Drawing.SystemColors.Control
        Me.PlatneCenikyCheckBox.Location = New System.Drawing.Point(1342, 675)
        Me.PlatneCenikyCheckBox.Margin = New System.Windows.Forms.Padding(4)
        Me.PlatneCenikyCheckBox.Name = "PlatneCenikyCheckBox"
        Me.PlatneCenikyCheckBox.Size = New System.Drawing.Size(28, 36)
        Me.PlatneCenikyCheckBox.TabIndex = 70
        Me.PlatneCenikyCheckBox.UseVisualStyleBackColor = False
        '
        'RegBudovyBindingSource
        '
        Me.RegBudovyBindingSource.DataMember = "regBudovy"
        Me.RegBudovyBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'RegBudovyTableAdapter
        '
        Me.RegBudovyTableAdapter.ClearBeforeFill = True
        '
        'IDComboBoxBudova
        '
        Me.IDComboBoxBudova.BackColor = System.Drawing.SystemColors.Menu
        Me.IDComboBoxBudova.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.RegBudovyBindingSource, "ID", True))
        Me.IDComboBoxBudova.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "ID_Bud", True))
        Me.IDComboBoxBudova.DataSource = Me.RegBudovyBindingSource
        Me.IDComboBoxBudova.DisplayMember = "Budova"
        Me.IDComboBoxBudova.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.IDComboBoxBudova.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.IDComboBoxBudova.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.IDComboBoxBudova.FormattingEnabled = True
        Me.IDComboBoxBudova.Location = New System.Drawing.Point(309, 726)
        Me.IDComboBoxBudova.Margin = New System.Windows.Forms.Padding(4)
        Me.IDComboBoxBudova.Name = "IDComboBoxBudova"
        Me.IDComboBoxBudova.Size = New System.Drawing.Size(181, 33)
        Me.IDComboBoxBudova.TabIndex = 71
        Me.IDComboBoxBudova.ValueMember = "ID"
        Me.IDComboBoxBudova.Visible = False
        '
        'DataPenzionDataSetBindingSource
        '
        Me.DataPenzionDataSetBindingSource.DataSource = Me.DataPenzionDataSet
        Me.DataPenzionDataSetBindingSource.Position = 0
        '
        'LabelBudova
        '
        Me.LabelBudova.AutoSize = True
        Me.LabelBudova.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelBudova.Location = New System.Drawing.Point(207, 729)
        Me.LabelBudova.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LabelBudova.Name = "LabelBudova"
        Me.LabelBudova.Size = New System.Drawing.Size(85, 25)
        Me.LabelBudova.TabIndex = 72
        Me.LabelBudova.Text = "Budova:"
        '
        'ButtonTisk
        '
        Me.ButtonTisk.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonTisk.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonTisk.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonTisk.Location = New System.Drawing.Point(1466, 466)
        Me.ButtonTisk.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonTisk.Name = "ButtonTisk"
        Me.ButtonTisk.Size = New System.Drawing.Size(180, 90)
        Me.ButtonTisk.TabIndex = 74
        Me.ButtonTisk.Text = "Tisk účtu (F11)"
        Me.ButtonTisk.UseVisualStyleBackColor = False
        '
        'TextBoxPocetNoci
        '
        Me.TextBoxPocetNoci.BackColor = System.Drawing.Color.White
        Me.TextBoxPocetNoci.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxPocetNoci.Location = New System.Drawing.Point(256, 224)
        Me.TextBoxPocetNoci.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBoxPocetNoci.Name = "TextBoxPocetNoci"
        Me.TextBoxPocetNoci.ReadOnly = True
        Me.TextBoxPocetNoci.Size = New System.Drawing.Size(44, 30)
        Me.TextBoxPocetNoci.TabIndex = 75
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(134, 228)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(109, 25)
        Me.Label2.TabIndex = 76
        Me.Label2.Text = "Počet nocí:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(374, 225)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(178, 25)
        Me.Label3.TabIndex = 77
        Me.Label3.Text = "Počet ubytovaných"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(560, 225)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(83, 25)
        Me.Label4.TabIndex = 78
        Me.Label4.Text = "Dospělí:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(546, 264)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(97, 25)
        Me.Label5.TabIndex = 79
        Me.Label5.Text = "Děti 6-15:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(722, 226)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(86, 25)
        Me.Label6.TabIndex = 80
        Me.Label6.Text = "Děti 2-6:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.Black
        Me.Label7.Location = New System.Drawing.Point(722, 266)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(86, 25)
        Me.Label7.TabIndex = 81
        Me.Label7.Text = "Děti 0-2:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(908, 226)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(52, 25)
        Me.Label8.TabIndex = 82
        Me.Label8.Text = "Pes:"
        '
        'TextBoxDospeli
        '
        Me.TextBoxDospeli.BackColor = System.Drawing.Color.White
        Me.TextBoxDospeli.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxDospeli.Location = New System.Drawing.Point(651, 222)
        Me.TextBoxDospeli.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBoxDospeli.Name = "TextBoxDospeli"
        Me.TextBoxDospeli.ReadOnly = True
        Me.TextBoxDospeli.Size = New System.Drawing.Size(44, 30)
        Me.TextBoxDospeli.TabIndex = 84
        '
        'TextBoxDeti_6_15
        '
        Me.TextBoxDeti_6_15.BackColor = System.Drawing.Color.White
        Me.TextBoxDeti_6_15.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxDeti_6_15.Location = New System.Drawing.Point(651, 261)
        Me.TextBoxDeti_6_15.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBoxDeti_6_15.Name = "TextBoxDeti_6_15"
        Me.TextBoxDeti_6_15.ReadOnly = True
        Me.TextBoxDeti_6_15.Size = New System.Drawing.Size(44, 30)
        Me.TextBoxDeti_6_15.TabIndex = 85
        '
        'TextBoxDeti_2_6
        '
        Me.TextBoxDeti_2_6.BackColor = System.Drawing.Color.White
        Me.TextBoxDeti_2_6.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxDeti_2_6.Location = New System.Drawing.Point(816, 222)
        Me.TextBoxDeti_2_6.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBoxDeti_2_6.Name = "TextBoxDeti_2_6"
        Me.TextBoxDeti_2_6.ReadOnly = True
        Me.TextBoxDeti_2_6.Size = New System.Drawing.Size(44, 30)
        Me.TextBoxDeti_2_6.TabIndex = 86
        '
        'TextBoxDeti_0_2
        '
        Me.TextBoxDeti_0_2.BackColor = System.Drawing.Color.White
        Me.TextBoxDeti_0_2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxDeti_0_2.Location = New System.Drawing.Point(816, 261)
        Me.TextBoxDeti_0_2.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBoxDeti_0_2.Name = "TextBoxDeti_0_2"
        Me.TextBoxDeti_0_2.ReadOnly = True
        Me.TextBoxDeti_0_2.Size = New System.Drawing.Size(44, 30)
        Me.TextBoxDeti_0_2.TabIndex = 87
        '
        'TextBoxPes
        '
        Me.TextBoxPes.BackColor = System.Drawing.Color.White
        Me.TextBoxPes.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxPes.Location = New System.Drawing.Point(968, 222)
        Me.TextBoxPes.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBoxPes.Name = "TextBoxPes"
        Me.TextBoxPes.ReadOnly = True
        Me.TextBoxPes.Size = New System.Drawing.Size(44, 30)
        Me.TextBoxPes.TabIndex = 88
        '
        'ButtonCenik
        '
        Me.ButtonCenik.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonCenik.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonCenik.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonCenik.Location = New System.Drawing.Point(1466, 584)
        Me.ButtonCenik.Name = "ButtonCenik"
        Me.ButtonCenik.Size = New System.Drawing.Size(180, 90)
        Me.ButtonCenik.TabIndex = 89
        Me.ButtonCenik.Text = "Ceníky ubytování po  pokojích"
        Me.ButtonCenik.UseVisualStyleBackColor = False
        '
        'ButtonZakaznik
        '
        Me.ButtonZakaznik.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonZakaznik.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonZakaznik.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonZakaznik.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonZakaznik.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonZakaznik.Location = New System.Drawing.Point(1706, 466)
        Me.ButtonZakaznik.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonZakaznik.Name = "ButtonZakaznik"
        Me.ButtonZakaznik.Size = New System.Drawing.Size(180, 90)
        Me.ButtonZakaznik.TabIndex = 90
        Me.ButtonZakaznik.Text = "Zákazník (F2)"
        Me.ButtonZakaznik.UseVisualStyleBackColor = False
        '
        'ButtonObjednavka
        '
        Me.ButtonObjednavka.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonObjednavka.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonObjednavka.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonObjednavka.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonObjednavka.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonObjednavka.Location = New System.Drawing.Point(1706, 584)
        Me.ButtonObjednavka.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonObjednavka.Name = "ButtonObjednavka"
        Me.ButtonObjednavka.Size = New System.Drawing.Size(180, 90)
        Me.ButtonObjednavka.TabIndex = 91
        Me.ButtonObjednavka.Text = "Objednávka (F3)"
        Me.ButtonObjednavka.UseVisualStyleBackColor = False
        '
        'ButtonObsazenost
        '
        Me.ButtonObsazenost.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonObsazenost.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonObsazenost.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonObsazenost.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonObsazenost.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ButtonObsazenost.Location = New System.Drawing.Point(1706, 700)
        Me.ButtonObsazenost.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonObsazenost.Name = "ButtonObsazenost"
        Me.ButtonObsazenost.Size = New System.Drawing.Size(180, 90)
        Me.ButtonObsazenost.TabIndex = 92
        Me.ButtonObsazenost.Text = "Obsazení pokojů (F4)"
        Me.ButtonObsazenost.UseVisualStyleBackColor = False
        '
        'LabelZaplaceno
        '
        Me.LabelZaplaceno.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LabelZaplaceno.AutoSize = True
        Me.LabelZaplaceno.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.LabelZaplaceno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LabelZaplaceno.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelZaplaceno.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelZaplaceno.Location = New System.Drawing.Point(790, 46)
        Me.LabelZaplaceno.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LabelZaplaceno.Name = "LabelZaplaceno"
        Me.LabelZaplaceno.Size = New System.Drawing.Size(274, 48)
        Me.LabelZaplaceno.TabIndex = 96
        Me.LabelZaplaceno.Tag = "NoScale"
        Me.LabelZaplaceno.Text = "ZAPLACENO"
        Me.LabelZaplaceno.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.LabelZaplaceno.Visible = False
        '
        'TextBoxMetodaVypoctu
        '
        Me.TextBoxMetodaVypoctu.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextBoxMetodaVypoctu.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxMetodaVypoctu.ForeColor = System.Drawing.Color.Maroon
        Me.TextBoxMetodaVypoctu.Location = New System.Drawing.Point(64, 892)
        Me.TextBoxMetodaVypoctu.Name = "TextBoxMetodaVypoctu"
        Me.TextBoxMetodaVypoctu.Size = New System.Drawing.Size(592, 23)
        Me.TextBoxMetodaVypoctu.TabIndex = 97
        '
        'ID_BudTextBox
        '
        Me.ID_BudTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblPlatbyZaUbytovaniSouhrnBindingSource, "ID_Bud", True))
        Me.ID_BudTextBox.Enabled = False
        Me.ID_BudTextBox.Location = New System.Drawing.Point(1342, 854)
        Me.ID_BudTextBox.Margin = New System.Windows.Forms.Padding(4)
        Me.ID_BudTextBox.Name = "ID_BudTextBox"
        Me.ID_BudTextBox.ReadOnly = True
        Me.ID_BudTextBox.Size = New System.Drawing.Size(28, 26)
        Me.ID_BudTextBox.TabIndex = 73
        Me.ID_BudTextBox.Visible = False
        '
        'ButtonZaplaceno
        '
        Me.ButtonZaplaceno.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonZaplaceno.BackColor = System.Drawing.Color.PaleTurquoise
        Me.ButtonZaplaceno.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonZaplaceno.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ButtonZaplaceno.Location = New System.Drawing.Point(1466, 818)
        Me.ButtonZaplaceno.Name = "ButtonZaplaceno"
        Me.ButtonZaplaceno.Size = New System.Drawing.Size(180, 90)
        Me.ButtonZaplaceno.TabIndex = 98
        Me.ButtonZaplaceno.Text = "Nastavit ZAPLACENO (F5)"
        Me.ButtonZaplaceno.UseVisualStyleBackColor = False
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label9.Location = New System.Drawing.Point(72, 950)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(69, 25)
        Me.Label9.TabIndex = 100
        Me.Label9.Text = "Ceník:"
        Me.Label9.Visible = False
        '
        'ButtonZmenaCeniku
        '
        Me.ButtonZmenaCeniku.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonZmenaCeniku.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonZmenaCeniku.Location = New System.Drawing.Point(492, 927)
        Me.ButtonZmenaCeniku.Name = "ButtonZmenaCeniku"
        Me.ButtonZmenaCeniku.Size = New System.Drawing.Size(164, 76)
        Me.ButtonZmenaCeniku.TabIndex = 101
        Me.ButtonZmenaCeniku.Text = "Změna ceníku"
        Me.ButtonZmenaCeniku.UseVisualStyleBackColor = False
        Me.ButtonZmenaCeniku.Visible = False
        '
        'RegCenikyUbytovaniBindingSource
        '
        Me.RegCenikyUbytovaniBindingSource.DataMember = "regCenikyUbytovani"
        Me.RegCenikyUbytovaniBindingSource.DataSource = Me.DataPenzionDataSetBindingSource
        '
        'RegCenikyUbytovaniTableAdapter
        '
        Me.RegCenikyUbytovaniTableAdapter.ClearBeforeFill = True
        '
        'TextBoxCenik
        '
        Me.TextBoxCenik.BackColor = System.Drawing.Color.White
        Me.TextBoxCenik.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxCenik.Location = New System.Drawing.Point(138, 945)
        Me.TextBoxCenik.Name = "TextBoxCenik"
        Me.TextBoxCenik.ReadOnly = True
        Me.TextBoxCenik.Size = New System.Drawing.Size(313, 30)
        Me.TextBoxCenik.TabIndex = 102
        Me.TextBoxCenik.Visible = False
        '
        'ButtonCelaBudova
        '
        Me.ButtonCelaBudova.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonCelaBudova.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonCelaBudova.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonCelaBudova.Location = New System.Drawing.Point(1466, 700)
        Me.ButtonCelaBudova.Name = "ButtonCelaBudova"
        Me.ButtonCelaBudova.Size = New System.Drawing.Size(180, 90)
        Me.ButtonCelaBudova.TabIndex = 103
        Me.ButtonCelaBudova.Text = "Ceník za pronájem celé budovy"
        Me.ButtonCelaBudova.UseVisualStyleBackColor = False
        '
        'Platby
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(144.0!, 144.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(1920, 1006)
        Me.Controls.Add(Me.ButtonCelaBudova)
        Me.Controls.Add(Me.TextBoxCenik)
        Me.Controls.Add(Me.ButtonZmenaCeniku)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.ButtonZaplaceno)
        Me.Controls.Add(Me.TextBoxMetodaVypoctu)
        Me.Controls.Add(Me.LabelZaplaceno)
        Me.Controls.Add(Me.ButtonObsazenost)
        Me.Controls.Add(Me.ButtonObjednavka)
        Me.Controls.Add(Me.ButtonZakaznik)
        Me.Controls.Add(Me.ButtonCenik)
        Me.Controls.Add(Me.TextBoxPes)
        Me.Controls.Add(Me.TextBoxDeti_0_2)
        Me.Controls.Add(Me.TextBoxDeti_2_6)
        Me.Controls.Add(Me.TextBoxDeti_6_15)
        Me.Controls.Add(Me.TextBoxDospeli)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.TextBoxPocetNoci)
        Me.Controls.Add(Me.ButtonTisk)
        Me.Controls.Add(Me.ID_BudTextBox)
        Me.Controls.Add(Me.LabelBudova)
        Me.Controls.Add(Me.IDComboBoxBudova)
        Me.Controls.Add(Me.PlatneCenikyCheckBox)
        Me.Controls.Add(Me.JednotnaCenaCheckBox)
        Me.Controls.Add(Me.CenaZaDumCheckBox)
        Me.Controls.Add(Me.ZaplacenoCheckBox)
        Me.Controls.Add(Me.ButtonCenaDleCeniku)
        Me.Controls.Add(Me.ButtonCenaZaDum)
        Me.Controls.Add(Me.TextBoxZakaznik)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ButtonJednotnaCena)
        Me.Controls.Add(Me.ButtonPlatbyPoPokojich)
        Me.Controls.Add(ID_PlacenoKomuLabel)
        Me.Controls.Add(Me.ID_PlacenoKomuComboBox)
        Me.Controls.Add(DatumZaplaceniLabel)
        Me.Controls.Add(Me.DatumZaplaceniTextBox)
        Me.Controls.Add(DatumSplatnostiLabel)
        Me.Controls.Add(Me.DatumSplatnostiTextBox)
        Me.Controls.Add(DatumVystaveniLabel)
        Me.Controls.Add(Me.DatumVystaveniTextBox)
        Me.Controls.Add(CisloFakturyLabel)
        Me.Controls.Add(Me.CisloFakturyTextBox)
        Me.Controls.Add(ID_ZpusobUhradyLabel)
        Me.Controls.Add(Me.ID_ZpusobUhradyComboBox)
        Me.Controls.Add(ZalohaZaplacenaLabel)
        Me.Controls.Add(Me.ZalohaZaplacenaTextBox)
        Me.Controls.Add(CelkemSDPHPoSleveLabel)
        Me.Controls.Add(Me.CelkemSDPHPoSleveTextBox)
        Me.Controls.Add(DPHPoSleveLabel)
        Me.Controls.Add(Me.DPHPoSleveTextBox)
        Me.Controls.Add(CelkemBezDPHPoSleveLabel)
        Me.Controls.Add(Me.CelkemBezDPHPoSleveTextBox)
        Me.Controls.Add(CenaCelkemSDPHLabel)
        Me.Controls.Add(Me.CenaCelkemSDPHTextBox)
        Me.Controls.Add(DPHLabel)
        Me.Controls.Add(Me.DPHTextBox)
        Me.Controls.Add(CenaCelkemBezDPHLabel)
        Me.Controls.Add(Me.CenaCelkemBezDPHTextBox)
        Me.Controls.Add(SazbaDPH_Label)
        Me.Controls.Add(Me.SazbaDPH_TextBox)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(ZbyvaDoplatitLabel)
        Me.Controls.Add(Me.ZbyvaDoplatitTextBox)
        Me.Controls.Add(Sleva_Label)
        Me.Controls.Add(Me.Sleva_TextBox)
        Me.Controls.Add(SlevaKčLabel)
        Me.Controls.Add(Me.SlevaKčTextBox)
        Me.Controls.Add(Platba_CelkemLabel)
        Me.Controls.Add(Me.Platba_CelkemTextBox)
        Me.Controls.Add(ID_ZakLabel)
        Me.Controls.Add(Me.ID_ZakTextBox)
        Me.Controls.Add(ID_ObjLabel)
        Me.Controls.Add(Me.ID_ObjTextBox)
        Me.Controls.Add(IDLabel)
        Me.Controls.Add(Me.IDTextBox)
        Me.Controls.Add(Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator)
        Me.ForeColor = System.Drawing.Color.Black
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Platby"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Platba za ubytování"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator.ResumeLayout(False)
        Me.TblPlatbyZaUbytovaniSouhrnBindingNavigator.PerformLayout()
        CType(Me.TblPlatbyZaUbytovaniSouhrnBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegZpusobUhradyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegPlacenoKomuBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegBudovyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataPenzionDataSetBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegCenikyUbytovaniBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataPenzionDataSet As WindowsApplication1.DataPenzionDataSet
    Friend WithEvents TblPlatbyZaUbytovaniSouhrnBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TblPlatbyZaUbytovaniSouhrnTableAdapter As WindowsApplication1.DataPenzionDataSetTableAdapters.tblPlatbyZaUbytovaniSouhrnTableAdapter
    Friend WithEvents TableAdapterManager As WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager
    Friend WithEvents TblPlatbyZaUbytovaniSouhrnBindingNavigator As System.Windows.Forms.BindingNavigator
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
    Friend WithEvents TblPlatbyZaUbytovaniSouhrnBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents IDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ID_ObjTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ID_ZakTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Platba_CelkemTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SlevaKčTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Sleva_TextBox As System.Windows.Forms.TextBox
    Friend WithEvents ZbyvaDoplatitTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ButtonKonec As System.Windows.Forms.Button
    Friend WithEvents SazbaDPH_TextBox As System.Windows.Forms.TextBox
    Friend WithEvents CenaCelkemBezDPHTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DPHTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CenaCelkemSDPHTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CelkemBezDPHPoSleveTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DPHPoSleveTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CelkemSDPHPoSleveTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ZalohaZaplacenaTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ID_ZpusobUhradyComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents CisloFakturyTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DatumVystaveniTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DatumSplatnostiTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DatumZaplaceniTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ID_PlacenoKomuComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents RegZpusobUhradyBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents RegZpusobUhradyTableAdapter As WindowsApplication1.DataPenzionDataSetTableAdapters.regZpusobUhradyTableAdapter
    Friend WithEvents RegPlacenoKomuBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents RegPlacenoKomuTableAdapter As WindowsApplication1.DataPenzionDataSetTableAdapters.regPlacenoKomuTableAdapter
    Friend WithEvents ButtonPlatbyPoPokojich As System.Windows.Forms.Button
    Friend WithEvents ButtonJednotnaCena As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents TextBoxZakaznik As System.Windows.Forms.TextBox
    Friend WithEvents ButtonCenaZaDum As System.Windows.Forms.Button
    Friend WithEvents ButtonCenaDleCeniku As System.Windows.Forms.Button
    Friend WithEvents ZaplacenoCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents CenaZaDumCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents JednotnaCenaCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents PlatneCenikyCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents RegBudovyBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents RegBudovyTableAdapter As WindowsApplication1.DataPenzionDataSetTableAdapters.regBudovyTableAdapter
    Friend WithEvents IDComboBoxBudova As System.Windows.Forms.ComboBox
    Friend WithEvents DataPenzionDataSetBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LabelBudova As System.Windows.Forms.Label
    Friend WithEvents ButtonTisk As System.Windows.Forms.Button
    Friend WithEvents TextBoxPocetNoci As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents TextBoxDospeli As TextBox
    Friend WithEvents TextBoxDeti_6_15 As TextBox
    Friend WithEvents TextBoxDeti_2_6 As TextBox
    Friend WithEvents TextBoxDeti_0_2 As TextBox
    Friend WithEvents TextBoxPes As TextBox
    Friend WithEvents ButtonCenik As Button
    Friend WithEvents ButtonZakaznik As Button
    Friend WithEvents ButtonObjednavka As Button
    Friend WithEvents ButtonObsazenost As Button
    Friend WithEvents LabelZaplaceno As Label
    Friend WithEvents TextBoxMetodaVypoctu As TextBox
    Friend WithEvents ID_BudTextBox As TextBox
    Friend WithEvents ButtonZaplaceno As Button
    Friend WithEvents Label9 As Label
    Friend WithEvents ButtonZmenaCeniku As Button
    Friend WithEvents RegCenikyUbytovaniBindingSource As BindingSource
    Friend WithEvents RegCenikyUbytovaniTableAdapter As datapenzionDataSetTableAdapters.regCenikyUbytovaniTableAdapter
    Friend WithEvents TextBoxCenik As TextBox
    Friend WithEvents ButtonCelaBudova As Button
End Class
