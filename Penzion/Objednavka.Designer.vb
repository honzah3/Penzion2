<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Objednavka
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
        Dim PrijmeniLabel As System.Windows.Forms.Label
        Dim JmenoLabel As System.Windows.Forms.Label
        Dim DatumOdLabel As System.Windows.Forms.Label
        Dim DatumDoLabel As System.Windows.Forms.Label
        Dim ID_ZakaznikLabel As System.Windows.Forms.Label
        Dim PocetNociLabel As System.Windows.Forms.Label
        Dim UbytovaniLabel As System.Windows.Forms.Label
        Dim DospeliLabel As System.Windows.Forms.Label
        Dim Deti_6_15Label As System.Windows.Forms.Label
        Dim Deti_2_6Label As System.Windows.Forms.Label
        Dim Deti_0_2Label As System.Windows.Forms.Label
        Dim PesLabel As System.Windows.Forms.Label
        Dim StravovaniLabel As System.Windows.Forms.Label
        Dim SnidaneLabel As System.Windows.Forms.Label
        Dim ObedLabel As System.Windows.Forms.Label
        Dim VecereLabel As System.Windows.Forms.Label
        Dim PolopenzeLabel As System.Windows.Forms.Label
        Dim PlnaPenzeLabel As System.Windows.Forms.Label
        Dim DalsiSluzbyLabel As System.Windows.Forms.Label
        Dim SalLabel As System.Windows.Forms.Label
        Dim KolaLabel As System.Windows.Forms.Label
        Dim DetskaPostylkaLabel As System.Windows.Forms.Label
        Dim PoznamkaLabel As System.Windows.Forms.Label
        Dim ObjPrijataLabel As System.Windows.Forms.Label
        Dim OdpovedOdeslanaDatumLabel As System.Windows.Forms.Label
        Dim ID_OdpovedOdeslanaFormaLabel As System.Windows.Forms.Label
        Dim ZalohaVyzadanaLabel As System.Windows.Forms.Label
        Dim ZalohaZaplacenaLabel As System.Windows.Forms.Label
        Dim ZavazneDatumLabel As System.Windows.Forms.Label
        Dim ID_ZavazneFormaLabel As System.Windows.Forms.Label
        Dim AkceRestauraceLabel As System.Windows.Forms.Label
        Dim PocetOsobAkceLabel As System.Windows.Forms.Label
        Dim SvatbaLabel As System.Windows.Forms.Label
        Dim SvatbaVMisteLabel As System.Windows.Forms.Label
        Dim OslavaLabel As System.Windows.Forms.Label
        Dim NajemLabel As System.Windows.Forms.Label
        Dim TubusLabel As System.Windows.Forms.Label
        Dim ZavaznePozadavekLabel As System.Windows.Forms.Label
        Dim ZavaznePozadavekDatumLabel As System.Windows.Forms.Label
        Dim ZalohaZaplacenaDneLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Objednavka))
        Me.TblObjednavkaBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.TblObjednavkaBindingSource = New System.Windows.Forms.BindingSource(Me.components)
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
        Me.TblObjednavkaBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.IDTextBox = New System.Windows.Forms.TextBox()
        Me.PrijmeniTextBox = New System.Windows.Forms.TextBox()
        Me.TblZakaznikBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.JmenoTextBox = New System.Windows.Forms.TextBox()
        Me.DatumOdDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.DatumDoDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.ID_ZakaznikTextBox = New System.Windows.Forms.TextBox()
        Me.TextBoxPocetNoci = New System.Windows.Forms.TextBox()
        Me.CheckBoxUbytovani = New System.Windows.Forms.CheckBox()
        Me.TextBoxDospeli = New System.Windows.Forms.TextBox()
        Me.TextBoxDeti_6_15 = New System.Windows.Forms.TextBox()
        Me.TextBoxDeti_2_6 = New System.Windows.Forms.TextBox()
        Me.TextBoxDeti_0_2 = New System.Windows.Forms.TextBox()
        Me.CheckBoxStravovani = New System.Windows.Forms.CheckBox()
        Me.TextBoxSnidanePocet = New System.Windows.Forms.TextBox()
        Me.TextBoxObedPocet = New System.Windows.Forms.TextBox()
        Me.TextBoxVecerePocet = New System.Windows.Forms.TextBox()
        Me.TextBoxPolopenzePocet = New System.Windows.Forms.TextBox()
        Me.TextBoxPlnaPenzePocet = New System.Windows.Forms.TextBox()
        Me.CheckBoxSal = New System.Windows.Forms.CheckBox()
        Me.CheckBoxKola = New System.Windows.Forms.CheckBox()
        Me.CheckBoxDetskaPostylka = New System.Windows.Forms.CheckBox()
        Me.PoznamkaTextBox = New System.Windows.Forms.TextBox()
        Me.ButtonZakaznik = New System.Windows.Forms.Button()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.ComboBoxObjednavkaForma = New System.Windows.Forms.ComboBox()
        Me.RegKomunikaceBindingSource2 = New System.Windows.Forms.BindingSource(Me.components)
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ComboBoxOdpovedOdeslanaForma = New System.Windows.Forms.ComboBox()
        Me.RegKomunikaceBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ButtonZruseniObjednavky = New System.Windows.Forms.Button()
        Me.TextBoxZalohaVyzadana = New System.Windows.Forms.TextBox()
        Me.TextBoxZalohaZaplacena = New System.Windows.Forms.TextBox()
        Me.ObjPrijataTextBox = New System.Windows.Forms.TextBox()
        Me.OdpovedOdeslanaDatumTextBox = New System.Windows.Forms.TextBox()
        Me.TextBoxZavazneDatum = New System.Windows.Forms.TextBox()
        Me.ComboBoxZavazneForma = New System.Windows.Forms.ComboBox()
        Me.RegKomunikaceBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.LabelZavazneObjednano = New System.Windows.Forms.Label()
        Me.FillByTextToolStrip = New System.Windows.Forms.ToolStrip()
        Me.FillByTextToolStripButton = New System.Windows.Forms.ToolStripButton()
        Me.FillByTextToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.FillByTextToolStripButton1 = New System.Windows.Forms.ToolStripButton()
        Me.ButtonObsazeniPokoju = New System.Windows.Forms.Button()
        Me.LabelZruseno = New System.Windows.Forms.Label()
        Me.ButtonPlatby = New System.Windows.Forms.Button()
        Me.CheckBoxAkceRestaurace = New System.Windows.Forms.CheckBox()
        Me.PocetOsobAkceTextBox = New System.Windows.Forms.TextBox()
        Me.CheckBoxSvatba = New System.Windows.Forms.CheckBox()
        Me.CheckBoxSvatbaVMiste = New System.Windows.Forms.CheckBox()
        Me.CheckBoxOslava = New System.Windows.Forms.CheckBox()
        Me.CheckBoxNajem = New System.Windows.Forms.CheckBox()
        Me.SnidaneCheckBox = New System.Windows.Forms.CheckBox()
        Me.ObedCheckBox = New System.Windows.Forms.CheckBox()
        Me.VecereCheckBox = New System.Windows.Forms.CheckBox()
        Me.PolopenzeCheckBox = New System.Windows.Forms.CheckBox()
        Me.PlnaPenzeCheckBox = New System.Windows.Forms.CheckBox()
        Me.TextBoxDenOd = New System.Windows.Forms.TextBox()
        Me.TextBoxDenDo = New System.Windows.Forms.TextBox()
        Me.LabelZaplaceno = New System.Windows.Forms.Label()
        Me.TblObjednavkaTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblObjednavkaTableAdapter()
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
        Me.TblZakaznikTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblZakaznikTableAdapter()
        Me.RegKomunikaceTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.regKomunikaceTableAdapter()
        Me.ZrusenoDneTextBox = New System.Windows.Forms.TextBox()
        Me.ZrusenoDneLabel = New System.Windows.Forms.Label()
        Me.TextBoxPes = New System.Windows.Forms.TextBox()
        Me.DatumLiborTextBox = New System.Windows.Forms.TextBox()
        Me.DatumLiborLabel = New System.Windows.Forms.Label()
        Me.CheckBoxTubus = New System.Windows.Forms.CheckBox()
        Me.ButtonMail = New System.Windows.Forms.Button()
        Me.KontrolaPrekroceniPoctuLuzekCheckBox = New System.Windows.Forms.CheckBox()
        Me.KontrolaPrekroceniPoctuLuzekLabel = New System.Windows.Forms.Label()
        Me.ZavaznePozadavekCheckBox = New System.Windows.Forms.CheckBox()
        Me.ZavaznePozadavekDatumTextBox = New System.Windows.Forms.TextBox()
        Me.ZalohaZaplacenaDneTextBox = New System.Windows.Forms.TextBox()
        Me.ButtonPrint = New System.Windows.Forms.Button()
        IDLabel = New System.Windows.Forms.Label()
        PrijmeniLabel = New System.Windows.Forms.Label()
        JmenoLabel = New System.Windows.Forms.Label()
        DatumOdLabel = New System.Windows.Forms.Label()
        DatumDoLabel = New System.Windows.Forms.Label()
        ID_ZakaznikLabel = New System.Windows.Forms.Label()
        PocetNociLabel = New System.Windows.Forms.Label()
        UbytovaniLabel = New System.Windows.Forms.Label()
        DospeliLabel = New System.Windows.Forms.Label()
        Deti_6_15Label = New System.Windows.Forms.Label()
        Deti_2_6Label = New System.Windows.Forms.Label()
        Deti_0_2Label = New System.Windows.Forms.Label()
        PesLabel = New System.Windows.Forms.Label()
        StravovaniLabel = New System.Windows.Forms.Label()
        SnidaneLabel = New System.Windows.Forms.Label()
        ObedLabel = New System.Windows.Forms.Label()
        VecereLabel = New System.Windows.Forms.Label()
        PolopenzeLabel = New System.Windows.Forms.Label()
        PlnaPenzeLabel = New System.Windows.Forms.Label()
        DalsiSluzbyLabel = New System.Windows.Forms.Label()
        SalLabel = New System.Windows.Forms.Label()
        KolaLabel = New System.Windows.Forms.Label()
        DetskaPostylkaLabel = New System.Windows.Forms.Label()
        PoznamkaLabel = New System.Windows.Forms.Label()
        ObjPrijataLabel = New System.Windows.Forms.Label()
        OdpovedOdeslanaDatumLabel = New System.Windows.Forms.Label()
        ID_OdpovedOdeslanaFormaLabel = New System.Windows.Forms.Label()
        ZalohaVyzadanaLabel = New System.Windows.Forms.Label()
        ZalohaZaplacenaLabel = New System.Windows.Forms.Label()
        ZavazneDatumLabel = New System.Windows.Forms.Label()
        ID_ZavazneFormaLabel = New System.Windows.Forms.Label()
        AkceRestauraceLabel = New System.Windows.Forms.Label()
        PocetOsobAkceLabel = New System.Windows.Forms.Label()
        SvatbaLabel = New System.Windows.Forms.Label()
        SvatbaVMisteLabel = New System.Windows.Forms.Label()
        OslavaLabel = New System.Windows.Forms.Label()
        NajemLabel = New System.Windows.Forms.Label()
        TubusLabel = New System.Windows.Forms.Label()
        ZavaznePozadavekLabel = New System.Windows.Forms.Label()
        ZavaznePozadavekDatumLabel = New System.Windows.Forms.Label()
        ZalohaZaplacenaDneLabel = New System.Windows.Forms.Label()
        CType(Me.TblObjednavkaBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblObjednavkaBindingNavigator.SuspendLayout()
        CType(Me.TblObjednavkaBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblZakaznikBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegKomunikaceBindingSource2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegKomunikaceBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegKomunikaceBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FillByTextToolStrip.SuspendLayout()
        Me.FillByTextToolStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'IDLabel
        '
        IDLabel.AutoSize = True
        IDLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        IDLabel.Location = New System.Drawing.Point(19, 23)
        IDLabel.Name = "IDLabel"
        IDLabel.Size = New System.Drawing.Size(104, 17)
        IDLabel.TabIndex = 1
        IDLabel.Text = "ID Objednávky:"
        '
        'PrijmeniLabel
        '
        PrijmeniLabel.AutoSize = True
        PrijmeniLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        PrijmeniLabel.Location = New System.Drawing.Point(89, 75)
        PrijmeniLabel.Name = "PrijmeniLabel"
        PrijmeniLabel.Size = New System.Drawing.Size(62, 17)
        PrijmeniLabel.TabIndex = 5
        PrijmeniLabel.Text = "Příjmení:"
        '
        'JmenoLabel
        '
        JmenoLabel.AutoSize = True
        JmenoLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        JmenoLabel.Location = New System.Drawing.Point(469, 75)
        JmenoLabel.Name = "JmenoLabel"
        JmenoLabel.Size = New System.Drawing.Size(54, 17)
        JmenoLabel.TabIndex = 7
        JmenoLabel.Text = "Jméno:"
        '
        'DatumOdLabel
        '
        DatumOdLabel.AutoSize = True
        DatumOdLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DatumOdLabel.Location = New System.Drawing.Point(124, 128)
        DatumOdLabel.Name = "DatumOdLabel"
        DatumOdLabel.Size = New System.Drawing.Size(76, 17)
        DatumOdLabel.TabIndex = 9
        DatumOdLabel.Text = "Datum Od:"
        '
        'DatumDoLabel
        '
        DatumDoLabel.AutoSize = True
        DatumDoLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DatumDoLabel.Location = New System.Drawing.Point(452, 128)
        DatumDoLabel.Name = "DatumDoLabel"
        DatumDoLabel.Size = New System.Drawing.Size(75, 17)
        DatumDoLabel.TabIndex = 12
        DatumDoLabel.Text = "Datum Do:"
        '
        'ID_ZakaznikLabel
        '
        ID_ZakaznikLabel.AutoSize = True
        ID_ZakaznikLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ID_ZakaznikLabel.Location = New System.Drawing.Point(202, 23)
        ID_ZakaznikLabel.Name = "ID_ZakaznikLabel"
        ID_ZakaznikLabel.Size = New System.Drawing.Size(94, 17)
        ID_ZakaznikLabel.TabIndex = 3
        ID_ZakaznikLabel.Text = "ID Zákazníka:"
        '
        'PocetNociLabel
        '
        PocetNociLabel.AutoSize = True
        PocetNociLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        PocetNociLabel.Location = New System.Drawing.Point(793, 126)
        PocetNociLabel.Name = "PocetNociLabel"
        PocetNociLabel.Size = New System.Drawing.Size(78, 17)
        PocetNociLabel.TabIndex = 15
        PocetNociLabel.Text = "Počet nocí:"
        '
        'UbytovaniLabel
        '
        UbytovaniLabel.AutoSize = True
        UbytovaniLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        UbytovaniLabel.ForeColor = System.Drawing.Color.Maroon
        UbytovaniLabel.Location = New System.Drawing.Point(86, 171)
        UbytovaniLabel.Name = "UbytovaniLabel"
        UbytovaniLabel.Size = New System.Drawing.Size(75, 17)
        UbytovaniLabel.TabIndex = 17
        UbytovaniLabel.Text = "Ubytování:"
        '
        'DospeliLabel
        '
        DospeliLabel.AutoSize = True
        DospeliLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DospeliLabel.Location = New System.Drawing.Point(101, 197)
        DospeliLabel.Name = "DospeliLabel"
        DospeliLabel.Size = New System.Drawing.Size(59, 17)
        DospeliLabel.TabIndex = 19
        DospeliLabel.Text = "Dospělí:"
        '
        'Deti_6_15Label
        '
        Deti_6_15Label.AutoSize = True
        Deti_6_15Label.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Deti_6_15Label.Location = New System.Drawing.Point(93, 224)
        Deti_6_15Label.Name = "Deti_6_15Label"
        Deti_6_15Label.Size = New System.Drawing.Size(70, 17)
        Deti_6_15Label.TabIndex = 21
        Deti_6_15Label.Text = "Děti 6-15:"
        '
        'Deti_2_6Label
        '
        Deti_2_6Label.AutoSize = True
        Deti_2_6Label.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Deti_2_6Label.Location = New System.Drawing.Point(98, 251)
        Deti_2_6Label.Name = "Deti_2_6Label"
        Deti_2_6Label.Size = New System.Drawing.Size(62, 17)
        Deti_2_6Label.TabIndex = 23
        Deti_2_6Label.Text = "Děti 2-6:"
        '
        'Deti_0_2Label
        '
        Deti_0_2Label.AutoSize = True
        Deti_0_2Label.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Deti_0_2Label.Location = New System.Drawing.Point(98, 277)
        Deti_0_2Label.Name = "Deti_0_2Label"
        Deti_0_2Label.Size = New System.Drawing.Size(62, 17)
        Deti_0_2Label.TabIndex = 25
        Deti_0_2Label.Text = "Děti 0-2:"
        '
        'PesLabel
        '
        PesLabel.AutoSize = True
        PesLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        PesLabel.Location = New System.Drawing.Point(85, 304)
        PesLabel.Name = "PesLabel"
        PesLabel.Size = New System.Drawing.Size(75, 17)
        PesLabel.TabIndex = 27
        PesLabel.Text = "Počet psů:"
        '
        'StravovaniLabel
        '
        StravovaniLabel.AutoSize = True
        StravovaniLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        StravovaniLabel.ForeColor = System.Drawing.Color.Maroon
        StravovaniLabel.Location = New System.Drawing.Point(281, 167)
        StravovaniLabel.Name = "StravovaniLabel"
        StravovaniLabel.Size = New System.Drawing.Size(107, 17)
        StravovaniLabel.TabIndex = 29
        StravovaniLabel.Text = "se stravováním:"
        '
        'SnidaneLabel
        '
        SnidaneLabel.AutoSize = True
        SnidaneLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        SnidaneLabel.Location = New System.Drawing.Point(321, 195)
        SnidaneLabel.Name = "SnidaneLabel"
        SnidaneLabel.Size = New System.Drawing.Size(64, 17)
        SnidaneLabel.TabIndex = 31
        SnidaneLabel.Text = "Snídaně:"
        '
        'ObedLabel
        '
        ObedLabel.AutoSize = True
        ObedLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ObedLabel.Location = New System.Drawing.Point(337, 223)
        ObedLabel.Name = "ObedLabel"
        ObedLabel.Size = New System.Drawing.Size(47, 17)
        ObedLabel.TabIndex = 34
        ObedLabel.Text = "Oběd:"
        '
        'VecereLabel
        '
        VecereLabel.AutoSize = True
        VecereLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        VecereLabel.Location = New System.Drawing.Point(326, 248)
        VecereLabel.Name = "VecereLabel"
        VecereLabel.Size = New System.Drawing.Size(57, 17)
        VecereLabel.TabIndex = 37
        VecereLabel.Text = "Večeře:"
        '
        'PolopenzeLabel
        '
        PolopenzeLabel.AutoSize = True
        PolopenzeLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        PolopenzeLabel.Location = New System.Drawing.Point(306, 272)
        PolopenzeLabel.Name = "PolopenzeLabel"
        PolopenzeLabel.Size = New System.Drawing.Size(79, 17)
        PolopenzeLabel.TabIndex = 40
        PolopenzeLabel.Text = "Polopenze:"
        '
        'PlnaPenzeLabel
        '
        PlnaPenzeLabel.AutoSize = True
        PlnaPenzeLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        PlnaPenzeLabel.Location = New System.Drawing.Point(302, 303)
        PlnaPenzeLabel.Name = "PlnaPenzeLabel"
        PlnaPenzeLabel.Size = New System.Drawing.Size(83, 17)
        PlnaPenzeLabel.TabIndex = 43
        PlnaPenzeLabel.Text = "Plná penze:"
        '
        'DalsiSluzbyLabel
        '
        DalsiSluzbyLabel.AutoSize = True
        DalsiSluzbyLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DalsiSluzbyLabel.ForeColor = System.Drawing.Color.Purple
        DalsiSluzbyLabel.Location = New System.Drawing.Point(793, 167)
        DalsiSluzbyLabel.Name = "DalsiSluzbyLabel"
        DalsiSluzbyLabel.Size = New System.Drawing.Size(87, 17)
        DalsiSluzbyLabel.TabIndex = 58
        DalsiSluzbyLabel.Text = "Další služby:"
        '
        'SalLabel
        '
        SalLabel.AutoSize = True
        SalLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        SalLabel.Location = New System.Drawing.Point(850, 193)
        SalLabel.Name = "SalLabel"
        SalLabel.Size = New System.Drawing.Size(32, 17)
        SalLabel.TabIndex = 60
        SalLabel.Text = "Sál:"
        '
        'KolaLabel
        '
        KolaLabel.AutoSize = True
        KolaLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        KolaLabel.Location = New System.Drawing.Point(843, 247)
        KolaLabel.Name = "KolaLabel"
        KolaLabel.Size = New System.Drawing.Size(40, 17)
        KolaLabel.TabIndex = 62
        KolaLabel.Text = "Kola:"
        '
        'DetskaPostylkaLabel
        '
        DetskaPostylkaLabel.AutoSize = True
        DetskaPostylkaLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DetskaPostylkaLabel.Location = New System.Drawing.Point(778, 272)
        DetskaPostylkaLabel.Name = "DetskaPostylkaLabel"
        DetskaPostylkaLabel.Size = New System.Drawing.Size(112, 17)
        DetskaPostylkaLabel.TabIndex = 64
        DetskaPostylkaLabel.Text = "Dětská postýlka:"
        '
        'PoznamkaLabel
        '
        PoznamkaLabel.AutoSize = True
        PoznamkaLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        PoznamkaLabel.Location = New System.Drawing.Point(93, 582)
        PoznamkaLabel.Name = "PoznamkaLabel"
        PoznamkaLabel.Size = New System.Drawing.Size(139, 17)
        PoznamkaLabel.TabIndex = 88
        PoznamkaLabel.Text = "Doplňující informace:"
        '
        'ObjPrijataLabel
        '
        ObjPrijataLabel.AutoSize = True
        ObjPrijataLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ObjPrijataLabel.Location = New System.Drawing.Point(81, 355)
        ObjPrijataLabel.Name = "ObjPrijataLabel"
        ObjPrijataLabel.Size = New System.Drawing.Size(159, 17)
        ObjPrijataLabel.TabIndex = 66
        ObjPrijataLabel.Text = "Objednávka přijata dne:"
        '
        'OdpovedOdeslanaDatumLabel
        '
        OdpovedOdeslanaDatumLabel.AutoSize = True
        OdpovedOdeslanaDatumLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        OdpovedOdeslanaDatumLabel.Location = New System.Drawing.Point(79, 413)
        OdpovedOdeslanaDatumLabel.Name = "OdpovedOdeslanaDatumLabel"
        OdpovedOdeslanaDatumLabel.Size = New System.Drawing.Size(160, 17)
        OdpovedOdeslanaDatumLabel.TabIndex = 70
        OdpovedOdeslanaDatumLabel.Text = "Odpověd odeslána dne:"
        '
        'ID_OdpovedOdeslanaFormaLabel
        '
        ID_OdpovedOdeslanaFormaLabel.AutoSize = True
        ID_OdpovedOdeslanaFormaLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ID_OdpovedOdeslanaFormaLabel.Location = New System.Drawing.Point(119, 440)
        ID_OdpovedOdeslanaFormaLabel.Name = "ID_OdpovedOdeslanaFormaLabel"
        ID_OdpovedOdeslanaFormaLabel.Size = New System.Drawing.Size(117, 17)
        ID_OdpovedOdeslanaFormaLabel.TabIndex = 72
        ID_OdpovedOdeslanaFormaLabel.Text = "Způsob odeslání:"
        '
        'ZalohaVyzadanaLabel
        '
        ZalohaVyzadanaLabel.AutoSize = True
        ZalohaVyzadanaLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ZalohaVyzadanaLabel.Location = New System.Drawing.Point(645, 356)
        ZalohaVyzadanaLabel.Name = "ZalohaVyzadanaLabel"
        ZalohaVyzadanaLabel.Size = New System.Drawing.Size(137, 17)
        ZalohaVyzadanaLabel.TabIndex = 78
        ZalohaVyzadanaLabel.Text = "Požadovaná záloha:"
        '
        'ZalohaZaplacenaLabel
        '
        ZalohaZaplacenaLabel.AutoSize = True
        ZalohaZaplacenaLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ZalohaZaplacenaLabel.Location = New System.Drawing.Point(657, 381)
        ZalohaZaplacenaLabel.Name = "ZalohaZaplacenaLabel"
        ZalohaZaplacenaLabel.Size = New System.Drawing.Size(125, 17)
        ZalohaZaplacenaLabel.TabIndex = 80
        ZalohaZaplacenaLabel.Text = "Zaplacená záloha:"
        '
        'ZavazneDatumLabel
        '
        ZavazneDatumLabel.AutoSize = True
        ZavazneDatumLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ZavazneDatumLabel.Location = New System.Drawing.Point(71, 539)
        ZavazneDatumLabel.Name = "ZavazneDatumLabel"
        ZavazneDatumLabel.Size = New System.Drawing.Size(166, 17)
        ZavazneDatumLabel.TabIndex = 74
        ZavazneDatumLabel.Text = "Závazně objednáno dne:"
        '
        'ID_ZavazneFormaLabel
        '
        ID_ZavazneFormaLabel.AutoSize = True
        ID_ZavazneFormaLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ID_ZavazneFormaLabel.Location = New System.Drawing.Point(436, 554)
        ID_ZavazneFormaLabel.Name = "ID_ZavazneFormaLabel"
        ID_ZavazneFormaLabel.Size = New System.Drawing.Size(126, 17)
        ID_ZavazneFormaLabel.TabIndex = 76
        ID_ZavazneFormaLabel.Text = "Způsob objednání:"
        ID_ZavazneFormaLabel.Visible = False
        '
        'AkceRestauraceLabel
        '
        AkceRestauraceLabel.AutoSize = True
        AkceRestauraceLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        AkceRestauraceLabel.ForeColor = System.Drawing.Color.Green
        AkceRestauraceLabel.Location = New System.Drawing.Point(562, 167)
        AkceRestauraceLabel.Name = "AkceRestauraceLabel"
        AkceRestauraceLabel.Size = New System.Drawing.Size(121, 17)
        AkceRestauraceLabel.TabIndex = 46
        AkceRestauraceLabel.Text = "Akce v restauraci:"
        '
        'PocetOsobAkceLabel
        '
        PocetOsobAkceLabel.AutoSize = True
        PocetOsobAkceLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        PocetOsobAkceLabel.Location = New System.Drawing.Point(598, 195)
        PocetOsobAkceLabel.Name = "PocetOsobAkceLabel"
        PocetOsobAkceLabel.Size = New System.Drawing.Size(83, 17)
        PocetOsobAkceLabel.TabIndex = 48
        PocetOsobAkceLabel.Text = "Počet osob:"
        '
        'SvatbaLabel
        '
        SvatbaLabel.AutoSize = True
        SvatbaLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        SvatbaLabel.Location = New System.Drawing.Point(622, 224)
        SvatbaLabel.Name = "SvatbaLabel"
        SvatbaLabel.Size = New System.Drawing.Size(56, 17)
        SvatbaLabel.TabIndex = 50
        SvatbaLabel.Text = "Svatba:"
        '
        'SvatbaVMisteLabel
        '
        SvatbaVMisteLabel.AutoSize = True
        SvatbaVMisteLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        SvatbaVMisteLabel.Location = New System.Drawing.Point(578, 252)
        SvatbaVMisteLabel.Name = "SvatbaVMisteLabel"
        SvatbaVMisteLabel.Size = New System.Drawing.Size(104, 17)
        SvatbaVMisteLabel.TabIndex = 52
        SvatbaVMisteLabel.Text = "Svatba v místě:"
        '
        'OslavaLabel
        '
        OslavaLabel.AutoSize = True
        OslavaLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        OslavaLabel.Location = New System.Drawing.Point(622, 308)
        OslavaLabel.Name = "OslavaLabel"
        OslavaLabel.Size = New System.Drawing.Size(56, 17)
        OslavaLabel.TabIndex = 56
        OslavaLabel.Text = "Oslava:"
        '
        'NajemLabel
        '
        NajemLabel.AutoSize = True
        NajemLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        NajemLabel.Location = New System.Drawing.Point(538, 280)
        NajemLabel.Name = "NajemLabel"
        NajemLabel.Size = New System.Drawing.Size(148, 17)
        NajemLabel.TabIndex = 54
        NajemLabel.Text = "Nájem celého objektu:"
        '
        'TubusLabel
        '
        TubusLabel.AutoSize = True
        TubusLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        TubusLabel.Location = New System.Drawing.Point(833, 220)
        TubusLabel.Name = "TubusLabel"
        TubusLabel.Size = New System.Drawing.Size(52, 17)
        TubusLabel.TabIndex = 104
        TubusLabel.Text = "Tubus:"
        '
        'ZavaznePozadavekLabel
        '
        ZavaznePozadavekLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ZavaznePozadavekLabel.Location = New System.Drawing.Point(21, 475)
        ZavaznePozadavekLabel.Name = "ZavaznePozadavekLabel"
        ZavaznePozadavekLabel.Size = New System.Drawing.Size(378, 17)
        ZavaznePozadavekLabel.TabIndex = 109
        ZavaznePozadavekLabel.Text = "Zaslán požadavek na závazné potvrzení objednávky:"
        ZavaznePozadavekLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'ZavaznePozadavekDatumLabel
        '
        ZavaznePozadavekDatumLabel.AutoSize = True
        ZavaznePozadavekDatumLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ZavaznePozadavekDatumLabel.Location = New System.Drawing.Point(66, 510)
        ZavaznePozadavekDatumLabel.Name = "ZavaznePozadavekDatumLabel"
        ZavaznePozadavekDatumLabel.Size = New System.Drawing.Size(164, 16)
        ZavaznePozadavekDatumLabel.TabIndex = 110
        ZavaznePozadavekDatumLabel.Text = "Datum zaslání požadavku:"
        '
        'ZalohaZaplacenaDneLabel
        '
        ZalohaZaplacenaDneLabel.AutoSize = True
        ZalohaZaplacenaDneLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ZalohaZaplacenaDneLabel.Location = New System.Drawing.Point(738, 411)
        ZalohaZaplacenaDneLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        ZalohaZaplacenaDneLabel.Name = "ZalohaZaplacenaDneLabel"
        ZalohaZaplacenaDneLabel.Size = New System.Drawing.Size(36, 17)
        ZalohaZaplacenaDneLabel.TabIndex = 112
        ZalohaZaplacenaDneLabel.Text = "dne:"
        '
        'TblObjednavkaBindingNavigator
        '
        Me.TblObjednavkaBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.TblObjednavkaBindingNavigator.BindingSource = Me.TblObjednavkaBindingSource
        Me.TblObjednavkaBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TblObjednavkaBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.TblObjednavkaBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.TblObjednavkaBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.TblObjednavkaBindingNavigatorSaveItem})
        Me.TblObjednavkaBindingNavigator.Location = New System.Drawing.Point(41, 539)
        Me.TblObjednavkaBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TblObjednavkaBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TblObjednavkaBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TblObjednavkaBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TblObjednavkaBindingNavigator.Name = "TblObjednavkaBindingNavigator"
        Me.TblObjednavkaBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 2, 0)
        Me.TblObjednavkaBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TblObjednavkaBindingNavigator.Size = New System.Drawing.Size(1440, 31)
        Me.TblObjednavkaBindingNavigator.TabIndex = 0
        Me.TblObjednavkaBindingNavigator.Text = "BindingNavigator1"
        Me.TblObjednavkaBindingNavigator.Visible = False
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(28, 28)
        Me.BindingNavigatorAddNewItem.Text = "Add new"
        '
        'TblObjednavkaBindingSource
        '
        Me.TblObjednavkaBindingSource.DataMember = "tblObjednavka"
        Me.TblObjednavkaBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'DataPenzionDataSet
        '
        Me.DataPenzionDataSet.DataSetName = "DataPenzionDataSet"
        Me.DataPenzionDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(42, 28)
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
        Me.BindingNavigatorPositionItem.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(50, 23)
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
        'TblObjednavkaBindingNavigatorSaveItem
        '
        Me.TblObjednavkaBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TblObjednavkaBindingNavigatorSaveItem.Image = CType(resources.GetObject("TblObjednavkaBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TblObjednavkaBindingNavigatorSaveItem.Name = "TblObjednavkaBindingNavigatorSaveItem"
        Me.TblObjednavkaBindingNavigatorSaveItem.Size = New System.Drawing.Size(28, 28)
        Me.TblObjednavkaBindingNavigatorSaveItem.Text = "Save Data"
        '
        'IDTextBox
        '
        Me.IDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "ID", True))
        Me.IDTextBox.Enabled = False
        Me.IDTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.IDTextBox.Location = New System.Drawing.Point(123, 21)
        Me.IDTextBox.Name = "IDTextBox"
        Me.IDTextBox.ReadOnly = True
        Me.IDTextBox.Size = New System.Drawing.Size(58, 23)
        Me.IDTextBox.TabIndex = 2
        '
        'PrijmeniTextBox
        '
        Me.PrijmeniTextBox.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.PrijmeniTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblZakaznikBindingSource, "Prijmeni", True))
        Me.PrijmeniTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.PrijmeniTextBox.ForeColor = System.Drawing.Color.Maroon
        Me.PrijmeniTextBox.Location = New System.Drawing.Point(153, 71)
        Me.PrijmeniTextBox.Name = "PrijmeniTextBox"
        Me.PrijmeniTextBox.ReadOnly = True
        Me.PrijmeniTextBox.Size = New System.Drawing.Size(281, 29)
        Me.PrijmeniTextBox.TabIndex = 6
        Me.PrijmeniTextBox.Tag = "NoScale"
        '
        'TblZakaznikBindingSource
        '
        Me.TblZakaznikBindingSource.DataMember = "tblZakaznik"
        Me.TblZakaznikBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'JmenoTextBox
        '
        Me.JmenoTextBox.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.JmenoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblZakaznikBindingSource, "Jmeno", True))
        Me.JmenoTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.JmenoTextBox.ForeColor = System.Drawing.Color.Maroon
        Me.JmenoTextBox.Location = New System.Drawing.Point(525, 71)
        Me.JmenoTextBox.Name = "JmenoTextBox"
        Me.JmenoTextBox.ReadOnly = True
        Me.JmenoTextBox.Size = New System.Drawing.Size(281, 29)
        Me.JmenoTextBox.TabIndex = 8
        Me.JmenoTextBox.Tag = "NoScale"
        '
        'DatumOdDateTimePicker
        '
        Me.DatumOdDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.TblObjednavkaBindingSource, "DatumOd", True))
        Me.DatumOdDateTimePicker.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DatumOdDateTimePicker.Location = New System.Drawing.Point(206, 123)
        Me.DatumOdDateTimePicker.MaxDate = New Date(2040, 12, 31, 0, 0, 0, 0)
        Me.DatumOdDateTimePicker.MinDate = New Date(2011, 1, 1, 0, 0, 0, 0)
        Me.DatumOdDateTimePicker.Name = "DatumOdDateTimePicker"
        Me.DatumOdDateTimePicker.Size = New System.Drawing.Size(175, 23)
        Me.DatumOdDateTimePicker.TabIndex = 10
        Me.DatumOdDateTimePicker.Value = New Date(2014, 5, 11, 0, 0, 0, 0)
        '
        'DatumDoDateTimePicker
        '
        Me.DatumDoDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.TblObjednavkaBindingSource, "DatumDo", True))
        Me.DatumDoDateTimePicker.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DatumDoDateTimePicker.Location = New System.Drawing.Point(533, 123)
        Me.DatumDoDateTimePicker.MaxDate = New Date(2040, 12, 31, 0, 0, 0, 0)
        Me.DatumDoDateTimePicker.MinDate = New Date(2011, 1, 1, 0, 0, 0, 0)
        Me.DatumDoDateTimePicker.Name = "DatumDoDateTimePicker"
        Me.DatumDoDateTimePicker.Size = New System.Drawing.Size(175, 23)
        Me.DatumDoDateTimePicker.TabIndex = 13
        Me.DatumDoDateTimePicker.Value = New Date(2014, 5, 11, 0, 0, 0, 0)
        '
        'ID_ZakaznikTextBox
        '
        Me.ID_ZakaznikTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "ID_Zakaznik", True))
        Me.ID_ZakaznikTextBox.Enabled = False
        Me.ID_ZakaznikTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ID_ZakaznikTextBox.Location = New System.Drawing.Point(302, 20)
        Me.ID_ZakaznikTextBox.Name = "ID_ZakaznikTextBox"
        Me.ID_ZakaznikTextBox.ReadOnly = True
        Me.ID_ZakaznikTextBox.Size = New System.Drawing.Size(65, 23)
        Me.ID_ZakaznikTextBox.TabIndex = 4
        '
        'TextBoxPocetNoci
        '
        Me.TextBoxPocetNoci.BackColor = System.Drawing.Color.White
        Me.TextBoxPocetNoci.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "PocetNoci", True))
        Me.TextBoxPocetNoci.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxPocetNoci.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.TextBoxPocetNoci.Location = New System.Drawing.Point(877, 123)
        Me.TextBoxPocetNoci.Name = "TextBoxPocetNoci"
        Me.TextBoxPocetNoci.ReadOnly = True
        Me.TextBoxPocetNoci.Size = New System.Drawing.Size(35, 23)
        Me.TextBoxPocetNoci.TabIndex = 16
        '
        'CheckBoxUbytovani
        '
        Me.CheckBoxUbytovani.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblObjednavkaBindingSource, "Ubytovani", True))
        Me.CheckBoxUbytovani.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CheckBoxUbytovani.Location = New System.Drawing.Point(169, 167)
        Me.CheckBoxUbytovani.Name = "CheckBoxUbytovani"
        Me.CheckBoxUbytovani.Size = New System.Drawing.Size(19, 25)
        Me.CheckBoxUbytovani.TabIndex = 18
        Me.CheckBoxUbytovani.UseVisualStyleBackColor = True
        '
        'TextBoxDospeli
        '
        Me.TextBoxDospeli.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "Dospeli", True))
        Me.TextBoxDospeli.Enabled = False
        Me.TextBoxDospeli.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxDospeli.Location = New System.Drawing.Point(169, 195)
        Me.TextBoxDospeli.Name = "TextBoxDospeli"
        Me.TextBoxDospeli.Size = New System.Drawing.Size(36, 23)
        Me.TextBoxDospeli.TabIndex = 20
        '
        'TextBoxDeti_6_15
        '
        Me.TextBoxDeti_6_15.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "Deti_6_15", True))
        Me.TextBoxDeti_6_15.Enabled = False
        Me.TextBoxDeti_6_15.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxDeti_6_15.Location = New System.Drawing.Point(169, 220)
        Me.TextBoxDeti_6_15.Name = "TextBoxDeti_6_15"
        Me.TextBoxDeti_6_15.Size = New System.Drawing.Size(36, 23)
        Me.TextBoxDeti_6_15.TabIndex = 22
        '
        'TextBoxDeti_2_6
        '
        Me.TextBoxDeti_2_6.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "Deti_2_6", True))
        Me.TextBoxDeti_2_6.Enabled = False
        Me.TextBoxDeti_2_6.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxDeti_2_6.Location = New System.Drawing.Point(169, 248)
        Me.TextBoxDeti_2_6.Name = "TextBoxDeti_2_6"
        Me.TextBoxDeti_2_6.Size = New System.Drawing.Size(36, 23)
        Me.TextBoxDeti_2_6.TabIndex = 24
        '
        'TextBoxDeti_0_2
        '
        Me.TextBoxDeti_0_2.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "Deti_0_2", True))
        Me.TextBoxDeti_0_2.Enabled = False
        Me.TextBoxDeti_0_2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxDeti_0_2.Location = New System.Drawing.Point(169, 275)
        Me.TextBoxDeti_0_2.Name = "TextBoxDeti_0_2"
        Me.TextBoxDeti_0_2.Size = New System.Drawing.Size(36, 23)
        Me.TextBoxDeti_0_2.TabIndex = 26
        '
        'CheckBoxStravovani
        '
        Me.CheckBoxStravovani.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblObjednavkaBindingSource, "Stravovani", True))
        Me.CheckBoxStravovani.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CheckBoxStravovani.Location = New System.Drawing.Point(397, 163)
        Me.CheckBoxStravovani.Name = "CheckBoxStravovani"
        Me.CheckBoxStravovani.Size = New System.Drawing.Size(20, 25)
        Me.CheckBoxStravovani.TabIndex = 30
        Me.CheckBoxStravovani.UseVisualStyleBackColor = True
        '
        'TextBoxSnidanePocet
        '
        Me.TextBoxSnidanePocet.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "SnidanePocet", True))
        Me.TextBoxSnidanePocet.Enabled = False
        Me.TextBoxSnidanePocet.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxSnidanePocet.Location = New System.Drawing.Point(423, 193)
        Me.TextBoxSnidanePocet.Name = "TextBoxSnidanePocet"
        Me.TextBoxSnidanePocet.Size = New System.Drawing.Size(36, 23)
        Me.TextBoxSnidanePocet.TabIndex = 33
        '
        'TextBoxObedPocet
        '
        Me.TextBoxObedPocet.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "ObedPocet", True))
        Me.TextBoxObedPocet.Enabled = False
        Me.TextBoxObedPocet.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxObedPocet.Location = New System.Drawing.Point(423, 220)
        Me.TextBoxObedPocet.Name = "TextBoxObedPocet"
        Me.TextBoxObedPocet.Size = New System.Drawing.Size(36, 23)
        Me.TextBoxObedPocet.TabIndex = 36
        '
        'TextBoxVecerePocet
        '
        Me.TextBoxVecerePocet.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "VecerePocet", True))
        Me.TextBoxVecerePocet.Enabled = False
        Me.TextBoxVecerePocet.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxVecerePocet.Location = New System.Drawing.Point(423, 247)
        Me.TextBoxVecerePocet.Name = "TextBoxVecerePocet"
        Me.TextBoxVecerePocet.Size = New System.Drawing.Size(36, 23)
        Me.TextBoxVecerePocet.TabIndex = 39
        '
        'TextBoxPolopenzePocet
        '
        Me.TextBoxPolopenzePocet.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "PolopenzePocet", True))
        Me.TextBoxPolopenzePocet.Enabled = False
        Me.TextBoxPolopenzePocet.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxPolopenzePocet.Location = New System.Drawing.Point(423, 273)
        Me.TextBoxPolopenzePocet.Name = "TextBoxPolopenzePocet"
        Me.TextBoxPolopenzePocet.Size = New System.Drawing.Size(36, 23)
        Me.TextBoxPolopenzePocet.TabIndex = 42
        '
        'TextBoxPlnaPenzePocet
        '
        Me.TextBoxPlnaPenzePocet.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "PlnaPenzePocet", True))
        Me.TextBoxPlnaPenzePocet.Enabled = False
        Me.TextBoxPlnaPenzePocet.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxPlnaPenzePocet.Location = New System.Drawing.Point(423, 300)
        Me.TextBoxPlnaPenzePocet.Name = "TextBoxPlnaPenzePocet"
        Me.TextBoxPlnaPenzePocet.Size = New System.Drawing.Size(36, 23)
        Me.TextBoxPlnaPenzePocet.TabIndex = 45
        '
        'CheckBoxSal
        '
        Me.CheckBoxSal.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblObjednavkaBindingSource, "Sal", True))
        Me.CheckBoxSal.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CheckBoxSal.Location = New System.Drawing.Point(895, 191)
        Me.CheckBoxSal.Name = "CheckBoxSal"
        Me.CheckBoxSal.Size = New System.Drawing.Size(22, 25)
        Me.CheckBoxSal.TabIndex = 61
        Me.CheckBoxSal.UseVisualStyleBackColor = True
        '
        'CheckBoxKola
        '
        Me.CheckBoxKola.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblObjednavkaBindingSource, "Kola", True))
        Me.CheckBoxKola.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CheckBoxKola.Location = New System.Drawing.Point(895, 244)
        Me.CheckBoxKola.Name = "CheckBoxKola"
        Me.CheckBoxKola.Size = New System.Drawing.Size(20, 25)
        Me.CheckBoxKola.TabIndex = 63
        Me.CheckBoxKola.UseVisualStyleBackColor = True
        '
        'CheckBoxDetskaPostylka
        '
        Me.CheckBoxDetskaPostylka.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblObjednavkaBindingSource, "DetskaPostylka", True))
        Me.CheckBoxDetskaPostylka.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CheckBoxDetskaPostylka.Location = New System.Drawing.Point(895, 271)
        Me.CheckBoxDetskaPostylka.Name = "CheckBoxDetskaPostylka"
        Me.CheckBoxDetskaPostylka.Size = New System.Drawing.Size(20, 25)
        Me.CheckBoxDetskaPostylka.TabIndex = 65
        Me.CheckBoxDetskaPostylka.UseVisualStyleBackColor = True
        '
        'PoznamkaTextBox
        '
        Me.PoznamkaTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "Poznamka", True))
        Me.PoznamkaTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.PoznamkaTextBox.Location = New System.Drawing.Point(237, 582)
        Me.PoznamkaTextBox.Multiline = True
        Me.PoznamkaTextBox.Name = "PoznamkaTextBox"
        Me.PoznamkaTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.PoznamkaTextBox.Size = New System.Drawing.Size(693, 200)
        Me.PoznamkaTextBox.TabIndex = 89
        '
        'ButtonZakaznik
        '
        Me.ButtonZakaznik.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonZakaznik.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonZakaznik.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonZakaznik.Location = New System.Drawing.Point(977, 123)
        Me.ButtonZakaznik.Name = "ButtonZakaznik"
        Me.ButtonZakaznik.Size = New System.Drawing.Size(133, 67)
        Me.ButtonZakaznik.TabIndex = 90
        Me.ButtonZakaznik.Text = "Zákazník (F2)"
        Me.ButtonZakaznik.UseVisualStyleBackColor = False
        '
        'ButtonKonec
        '
        Me.ButtonKonec.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.ForeColor = System.Drawing.SystemColors.ControlText
        Me.ButtonKonec.Location = New System.Drawing.Point(977, 632)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(133, 67)
        Me.ButtonKonec.TabIndex = 98
        Me.ButtonKonec.Text = "Přehled objednávek " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "(ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'ComboBoxObjednavkaForma
        '
        Me.ComboBoxObjednavkaForma.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.TblObjednavkaBindingSource, "ID_ObjForma", True))
        Me.ComboBoxObjednavkaForma.DataSource = Me.RegKomunikaceBindingSource2
        Me.ComboBoxObjednavkaForma.DisplayMember = "ObjForma"
        Me.ComboBoxObjednavkaForma.DropDownHeight = 170
        Me.ComboBoxObjednavkaForma.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ComboBoxObjednavkaForma.FormattingEnabled = True
        Me.ComboBoxObjednavkaForma.IntegralHeight = False
        Me.ComboBoxObjednavkaForma.ItemHeight = 16
        Me.ComboBoxObjednavkaForma.Location = New System.Drawing.Point(237, 379)
        Me.ComboBoxObjednavkaForma.Name = "ComboBoxObjednavkaForma"
        Me.ComboBoxObjednavkaForma.Size = New System.Drawing.Size(183, 24)
        Me.ComboBoxObjednavkaForma.TabIndex = 69
        Me.ComboBoxObjednavkaForma.ValueMember = "ID"
        '
        'RegKomunikaceBindingSource2
        '
        Me.RegKomunikaceBindingSource2.DataMember = "regKomunikace"
        Me.RegKomunikaceBindingSource2.DataSource = Me.DataPenzionDataSet
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label1.Location = New System.Drawing.Point(135, 381)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(98, 17)
        Me.Label1.TabIndex = 68
        Me.Label1.Text = "Způsob přijetí:"
        '
        'ComboBoxOdpovedOdeslanaForma
        '
        Me.ComboBoxOdpovedOdeslanaForma.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.TblObjednavkaBindingSource, "ID_OdpovedOdeslanaForma", True))
        Me.ComboBoxOdpovedOdeslanaForma.DataSource = Me.RegKomunikaceBindingSource
        Me.ComboBoxOdpovedOdeslanaForma.DisplayMember = "ObjForma"
        Me.ComboBoxOdpovedOdeslanaForma.DropDownHeight = 200
        Me.ComboBoxOdpovedOdeslanaForma.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ComboBoxOdpovedOdeslanaForma.FormattingEnabled = True
        Me.ComboBoxOdpovedOdeslanaForma.IntegralHeight = False
        Me.ComboBoxOdpovedOdeslanaForma.ItemHeight = 16
        Me.ComboBoxOdpovedOdeslanaForma.Location = New System.Drawing.Point(237, 438)
        Me.ComboBoxOdpovedOdeslanaForma.Name = "ComboBoxOdpovedOdeslanaForma"
        Me.ComboBoxOdpovedOdeslanaForma.Size = New System.Drawing.Size(183, 24)
        Me.ComboBoxOdpovedOdeslanaForma.TabIndex = 73
        Me.ComboBoxOdpovedOdeslanaForma.ValueMember = "ID"
        '
        'RegKomunikaceBindingSource
        '
        Me.RegKomunikaceBindingSource.DataMember = "regKomunikace"
        Me.RegKomunikaceBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'ButtonZruseniObjednavky
        '
        Me.ButtonZruseniObjednavky.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonZruseniObjednavky.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonZruseniObjednavky.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonZruseniObjednavky.Location = New System.Drawing.Point(977, 504)
        Me.ButtonZruseniObjednavky.Name = "ButtonZruseniObjednavky"
        Me.ButtonZruseniObjednavky.Size = New System.Drawing.Size(133, 67)
        Me.ButtonZruseniObjednavky.TabIndex = 96
        Me.ButtonZruseniObjednavky.Text = "Zrušení objednávky"
        Me.ButtonZruseniObjednavky.UseVisualStyleBackColor = False
        '
        'TextBoxZalohaVyzadana
        '
        Me.TextBoxZalohaVyzadana.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "ZalohaVyzadana", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, "0", "N0"))
        Me.TextBoxZalohaVyzadana.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxZalohaVyzadana.Location = New System.Drawing.Point(795, 351)
        Me.TextBoxZalohaVyzadana.Name = "TextBoxZalohaVyzadana"
        Me.TextBoxZalohaVyzadana.Size = New System.Drawing.Size(135, 23)
        Me.TextBoxZalohaVyzadana.TabIndex = 111
        '
        'TextBoxZalohaZaplacena
        '
        Me.TextBoxZalohaZaplacena.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "ZalohaZaplacena", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, "0", "N0"))
        Me.TextBoxZalohaZaplacena.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxZalohaZaplacena.Location = New System.Drawing.Point(795, 379)
        Me.TextBoxZalohaZaplacena.Name = "TextBoxZalohaZaplacena"
        Me.TextBoxZalohaZaplacena.Size = New System.Drawing.Size(135, 23)
        Me.TextBoxZalohaZaplacena.TabIndex = 112
        '
        'ObjPrijataTextBox
        '
        Me.ObjPrijataTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "ObjPrijata", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, "0", "d"))
        Me.ObjPrijataTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ObjPrijataTextBox.Location = New System.Drawing.Point(237, 353)
        Me.ObjPrijataTextBox.Name = "ObjPrijataTextBox"
        Me.ObjPrijataTextBox.Size = New System.Drawing.Size(183, 23)
        Me.ObjPrijataTextBox.TabIndex = 67
        '
        'OdpovedOdeslanaDatumTextBox
        '
        Me.OdpovedOdeslanaDatumTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "OdpovedOdeslanaDatum", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, "0", "d"))
        Me.OdpovedOdeslanaDatumTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.OdpovedOdeslanaDatumTextBox.Location = New System.Drawing.Point(237, 411)
        Me.OdpovedOdeslanaDatumTextBox.Name = "OdpovedOdeslanaDatumTextBox"
        Me.OdpovedOdeslanaDatumTextBox.Size = New System.Drawing.Size(183, 23)
        Me.OdpovedOdeslanaDatumTextBox.TabIndex = 71
        '
        'TextBoxZavazneDatum
        '
        Me.TextBoxZavazneDatum.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "ZavazneDatum", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, "0", "d"))
        Me.TextBoxZavazneDatum.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxZavazneDatum.Location = New System.Drawing.Point(237, 537)
        Me.TextBoxZavazneDatum.Name = "TextBoxZavazneDatum"
        Me.TextBoxZavazneDatum.Size = New System.Drawing.Size(183, 23)
        Me.TextBoxZavazneDatum.TabIndex = 79
        '
        'ComboBoxZavazneForma
        '
        Me.ComboBoxZavazneForma.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.TblObjednavkaBindingSource, "ID_ZavazneForma", True))
        Me.ComboBoxZavazneForma.DataSource = Me.RegKomunikaceBindingSource1
        Me.ComboBoxZavazneForma.DisplayMember = "ObjForma"
        Me.ComboBoxZavazneForma.DropDownHeight = 190
        Me.ComboBoxZavazneForma.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ComboBoxZavazneForma.FormattingEnabled = True
        Me.ComboBoxZavazneForma.IntegralHeight = False
        Me.ComboBoxZavazneForma.Location = New System.Drawing.Point(565, 552)
        Me.ComboBoxZavazneForma.Name = "ComboBoxZavazneForma"
        Me.ComboBoxZavazneForma.Size = New System.Drawing.Size(183, 24)
        Me.ComboBoxZavazneForma.TabIndex = 81
        Me.ComboBoxZavazneForma.ValueMember = "ID"
        Me.ComboBoxZavazneForma.Visible = False
        '
        'RegKomunikaceBindingSource1
        '
        Me.RegKomunikaceBindingSource1.DataMember = "regKomunikace"
        Me.RegKomunikaceBindingSource1.DataSource = Me.DataPenzionDataSet
        '
        'LabelZavazneObjednano
        '
        Me.LabelZavazneObjednano.AutoSize = True
        Me.LabelZavazneObjednano.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelZavazneObjednano.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LabelZavazneObjednano.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelZavazneObjednano.ForeColor = System.Drawing.Color.Yellow
        Me.LabelZavazneObjednano.Location = New System.Drawing.Point(373, 21)
        Me.LabelZavazneObjednano.Name = "LabelZavazneObjednano"
        Me.LabelZavazneObjednano.Size = New System.Drawing.Size(368, 33)
        Me.LabelZavazneObjednano.TabIndex = 93
        Me.LabelZavazneObjednano.Tag = "NoScale"
        Me.LabelZavazneObjednano.Text = "  ZÁVAZNĚ OBJEDNÁNO  "
        Me.LabelZavazneObjednano.Visible = False
        '
        'FillByTextToolStrip
        '
        Me.FillByTextToolStrip.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.FillByTextToolStrip.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FillByTextToolStripButton})
        Me.FillByTextToolStrip.Location = New System.Drawing.Point(0, 298)
        Me.FillByTextToolStrip.Name = "FillByTextToolStrip"
        Me.FillByTextToolStrip.Padding = New System.Windows.Forms.Padding(0, 0, 2, 0)
        Me.FillByTextToolStrip.Size = New System.Drawing.Size(1183, 23)
        Me.FillByTextToolStrip.TabIndex = 74
        Me.FillByTextToolStrip.Text = "FillByTextToolStrip"
        Me.FillByTextToolStrip.Visible = False
        '
        'FillByTextToolStripButton
        '
        Me.FillByTextToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.FillByTextToolStripButton.Name = "FillByTextToolStripButton"
        Me.FillByTextToolStripButton.Size = New System.Drawing.Size(82, 20)
        Me.FillByTextToolStripButton.Text = "FillByText"
        '
        'FillByTextToolStrip1
        '
        Me.FillByTextToolStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.FillByTextToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FillByTextToolStripButton1})
        Me.FillByTextToolStrip1.Location = New System.Drawing.Point(41, 462)
        Me.FillByTextToolStrip1.Name = "FillByTextToolStrip1"
        Me.FillByTextToolStrip1.Padding = New System.Windows.Forms.Padding(0, 0, 2, 0)
        Me.FillByTextToolStrip1.Size = New System.Drawing.Size(1440, 25)
        Me.FillByTextToolStrip1.TabIndex = 75
        Me.FillByTextToolStrip1.Text = "FillByTextToolStrip1"
        Me.FillByTextToolStrip1.Visible = False
        '
        'FillByTextToolStripButton1
        '
        Me.FillByTextToolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.FillByTextToolStripButton1.Name = "FillByTextToolStripButton1"
        Me.FillByTextToolStripButton1.Size = New System.Drawing.Size(82, 22)
        Me.FillByTextToolStripButton1.Text = "FillByText"
        '
        'ButtonObsazeniPokoju
        '
        Me.ButtonObsazeniPokoju.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonObsazeniPokoju.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonObsazeniPokoju.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonObsazeniPokoju.Location = New System.Drawing.Point(977, 209)
        Me.ButtonObsazeniPokoju.Name = "ButtonObsazeniPokoju"
        Me.ButtonObsazeniPokoju.Size = New System.Drawing.Size(133, 67)
        Me.ButtonObsazeniPokoju.TabIndex = 91
        Me.ButtonObsazeniPokoju.Text = "Obsazení pokojů (F4)"
        Me.ButtonObsazeniPokoju.UseVisualStyleBackColor = False
        '
        'LabelZruseno
        '
        Me.LabelZruseno.AutoSize = True
        Me.LabelZruseno.BackColor = System.Drawing.Color.Red
        Me.LabelZruseno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LabelZruseno.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelZruseno.ForeColor = System.Drawing.Color.Yellow
        Me.LabelZruseno.Location = New System.Drawing.Point(753, 21)
        Me.LabelZruseno.Name = "LabelZruseno"
        Me.LabelZruseno.Size = New System.Drawing.Size(189, 33)
        Me.LabelZruseno.TabIndex = 94
        Me.LabelZruseno.Tag = "NoScale"
        Me.LabelZruseno.Text = "  ZRUŠENO  "
        Me.LabelZruseno.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LabelZruseno.Visible = False
        '
        'ButtonPlatby
        '
        Me.ButtonPlatby.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonPlatby.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonPlatby.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPlatby.Location = New System.Drawing.Point(977, 297)
        Me.ButtonPlatby.Name = "ButtonPlatby"
        Me.ButtonPlatby.Size = New System.Drawing.Size(133, 67)
        Me.ButtonPlatby.TabIndex = 92
        Me.ButtonPlatby.Text = "Platba (F5)"
        Me.ButtonPlatby.UseVisualStyleBackColor = False
        '
        'CheckBoxAkceRestaurace
        '
        Me.CheckBoxAkceRestaurace.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblObjednavkaBindingSource, "AkceRestaurace", True))
        Me.CheckBoxAkceRestaurace.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CheckBoxAkceRestaurace.Location = New System.Drawing.Point(689, 163)
        Me.CheckBoxAkceRestaurace.Name = "CheckBoxAkceRestaurace"
        Me.CheckBoxAkceRestaurace.Size = New System.Drawing.Size(18, 25)
        Me.CheckBoxAkceRestaurace.TabIndex = 47
        Me.CheckBoxAkceRestaurace.UseVisualStyleBackColor = True
        '
        'PocetOsobAkceTextBox
        '
        Me.PocetOsobAkceTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "PocetOsobAkce", True))
        Me.PocetOsobAkceTextBox.Enabled = False
        Me.PocetOsobAkceTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.PocetOsobAkceTextBox.Location = New System.Drawing.Point(689, 195)
        Me.PocetOsobAkceTextBox.Name = "PocetOsobAkceTextBox"
        Me.PocetOsobAkceTextBox.Size = New System.Drawing.Size(36, 23)
        Me.PocetOsobAkceTextBox.TabIndex = 49
        '
        'CheckBoxSvatba
        '
        Me.CheckBoxSvatba.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblObjednavkaBindingSource, "Svatba", True))
        Me.CheckBoxSvatba.Enabled = False
        Me.CheckBoxSvatba.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CheckBoxSvatba.Location = New System.Drawing.Point(689, 221)
        Me.CheckBoxSvatba.Name = "CheckBoxSvatba"
        Me.CheckBoxSvatba.Size = New System.Drawing.Size(22, 25)
        Me.CheckBoxSvatba.TabIndex = 51
        Me.CheckBoxSvatba.UseVisualStyleBackColor = True
        '
        'CheckBoxSvatbaVMiste
        '
        Me.CheckBoxSvatbaVMiste.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblObjednavkaBindingSource, "SvatbaVMiste", True))
        Me.CheckBoxSvatbaVMiste.Enabled = False
        Me.CheckBoxSvatbaVMiste.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CheckBoxSvatbaVMiste.Location = New System.Drawing.Point(689, 248)
        Me.CheckBoxSvatbaVMiste.Name = "CheckBoxSvatbaVMiste"
        Me.CheckBoxSvatbaVMiste.Size = New System.Drawing.Size(22, 25)
        Me.CheckBoxSvatbaVMiste.TabIndex = 53
        Me.CheckBoxSvatbaVMiste.UseVisualStyleBackColor = True
        '
        'CheckBoxOslava
        '
        Me.CheckBoxOslava.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblObjednavkaBindingSource, "Oslava", True))
        Me.CheckBoxOslava.Enabled = False
        Me.CheckBoxOslava.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CheckBoxOslava.Location = New System.Drawing.Point(689, 307)
        Me.CheckBoxOslava.Name = "CheckBoxOslava"
        Me.CheckBoxOslava.Size = New System.Drawing.Size(22, 25)
        Me.CheckBoxOslava.TabIndex = 57
        Me.CheckBoxOslava.UseVisualStyleBackColor = True
        '
        'CheckBoxNajem
        '
        Me.CheckBoxNajem.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblObjednavkaBindingSource, "Najem", True))
        Me.CheckBoxNajem.Enabled = False
        Me.CheckBoxNajem.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CheckBoxNajem.Location = New System.Drawing.Point(689, 275)
        Me.CheckBoxNajem.Name = "CheckBoxNajem"
        Me.CheckBoxNajem.Size = New System.Drawing.Size(22, 25)
        Me.CheckBoxNajem.TabIndex = 55
        Me.CheckBoxNajem.UseVisualStyleBackColor = True
        '
        'SnidaneCheckBox
        '
        Me.SnidaneCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblObjednavkaBindingSource, "Snidane", True))
        Me.SnidaneCheckBox.Enabled = False
        Me.SnidaneCheckBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.SnidaneCheckBox.Location = New System.Drawing.Point(397, 191)
        Me.SnidaneCheckBox.Name = "SnidaneCheckBox"
        Me.SnidaneCheckBox.Size = New System.Drawing.Size(21, 25)
        Me.SnidaneCheckBox.TabIndex = 32
        Me.SnidaneCheckBox.UseVisualStyleBackColor = True
        '
        'ObedCheckBox
        '
        Me.ObedCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblObjednavkaBindingSource, "Obed", True))
        Me.ObedCheckBox.Enabled = False
        Me.ObedCheckBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ObedCheckBox.Location = New System.Drawing.Point(397, 217)
        Me.ObedCheckBox.Name = "ObedCheckBox"
        Me.ObedCheckBox.Size = New System.Drawing.Size(21, 25)
        Me.ObedCheckBox.TabIndex = 35
        Me.ObedCheckBox.UseVisualStyleBackColor = True
        '
        'VecereCheckBox
        '
        Me.VecereCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblObjednavkaBindingSource, "Vecere", True))
        Me.VecereCheckBox.Enabled = False
        Me.VecereCheckBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.VecereCheckBox.Location = New System.Drawing.Point(397, 244)
        Me.VecereCheckBox.Name = "VecereCheckBox"
        Me.VecereCheckBox.Size = New System.Drawing.Size(21, 25)
        Me.VecereCheckBox.TabIndex = 38
        Me.VecereCheckBox.UseVisualStyleBackColor = True
        '
        'PolopenzeCheckBox
        '
        Me.PolopenzeCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblObjednavkaBindingSource, "Polopenze", True))
        Me.PolopenzeCheckBox.Enabled = False
        Me.PolopenzeCheckBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.PolopenzeCheckBox.Location = New System.Drawing.Point(397, 271)
        Me.PolopenzeCheckBox.Name = "PolopenzeCheckBox"
        Me.PolopenzeCheckBox.Size = New System.Drawing.Size(21, 25)
        Me.PolopenzeCheckBox.TabIndex = 41
        Me.PolopenzeCheckBox.UseVisualStyleBackColor = True
        '
        'PlnaPenzeCheckBox
        '
        Me.PlnaPenzeCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblObjednavkaBindingSource, "PlnaPenze", True))
        Me.PlnaPenzeCheckBox.Enabled = False
        Me.PlnaPenzeCheckBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.PlnaPenzeCheckBox.Location = New System.Drawing.Point(397, 297)
        Me.PlnaPenzeCheckBox.Name = "PlnaPenzeCheckBox"
        Me.PlnaPenzeCheckBox.Size = New System.Drawing.Size(21, 25)
        Me.PlnaPenzeCheckBox.TabIndex = 44
        Me.PlnaPenzeCheckBox.UseVisualStyleBackColor = True
        '
        'TextBoxDenOd
        '
        Me.TextBoxDenOd.BackColor = System.Drawing.Color.Khaki
        Me.TextBoxDenOd.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxDenOd.ForeColor = System.Drawing.Color.Maroon
        Me.TextBoxDenOd.Location = New System.Drawing.Point(395, 123)
        Me.TextBoxDenOd.Name = "TextBoxDenOd"
        Me.TextBoxDenOd.ReadOnly = True
        Me.TextBoxDenOd.Size = New System.Drawing.Size(23, 23)
        Me.TextBoxDenOd.TabIndex = 1
        Me.TextBoxDenOd.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TextBoxDenDo
        '
        Me.TextBoxDenDo.BackColor = System.Drawing.Color.Khaki
        Me.TextBoxDenDo.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxDenDo.ForeColor = System.Drawing.Color.Maroon
        Me.TextBoxDenDo.Location = New System.Drawing.Point(722, 123)
        Me.TextBoxDenDo.Name = "TextBoxDenDo"
        Me.TextBoxDenDo.ReadOnly = True
        Me.TextBoxDenDo.Size = New System.Drawing.Size(23, 23)
        Me.TextBoxDenDo.TabIndex = 14
        Me.TextBoxDenDo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'LabelZaplaceno
        '
        Me.LabelZaplaceno.AutoSize = True
        Me.LabelZaplaceno.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.LabelZaplaceno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LabelZaplaceno.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelZaplaceno.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelZaplaceno.Location = New System.Drawing.Point(942, 21)
        Me.LabelZaplaceno.Name = "LabelZaplaceno"
        Me.LabelZaplaceno.Size = New System.Drawing.Size(222, 33)
        Me.LabelZaplaceno.TabIndex = 95
        Me.LabelZaplaceno.Tag = "NoScale"
        Me.LabelZaplaceno.Text = "  ZAPLACENO  "
        Me.LabelZaplaceno.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.LabelZaplaceno.Visible = False
        '
        'TblObjednavkaTableAdapter
        '
        Me.TblObjednavkaTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.tblObjednavkaTableAdapter = Me.TblObjednavkaTableAdapter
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
        'TblZakaznikTableAdapter
        '
        Me.TblZakaznikTableAdapter.ClearBeforeFill = True
        '
        'RegKomunikaceTableAdapter
        '
        Me.RegKomunikaceTableAdapter.ClearBeforeFill = True
        '
        'ZrusenoDneTextBox
        '
        Me.ZrusenoDneTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "ZrusenoDne", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, "0", "d"))
        Me.ZrusenoDneTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ZrusenoDneTextBox.Location = New System.Drawing.Point(795, 487)
        Me.ZrusenoDneTextBox.Name = "ZrusenoDneTextBox"
        Me.ZrusenoDneTextBox.Size = New System.Drawing.Size(135, 23)
        Me.ZrusenoDneTextBox.TabIndex = 85
        Me.ZrusenoDneTextBox.Visible = False
        '
        'ZrusenoDneLabel
        '
        Me.ZrusenoDneLabel.AutoSize = True
        Me.ZrusenoDneLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ZrusenoDneLabel.Location = New System.Drawing.Point(687, 491)
        Me.ZrusenoDneLabel.Name = "ZrusenoDneLabel"
        Me.ZrusenoDneLabel.Size = New System.Drawing.Size(93, 17)
        Me.ZrusenoDneLabel.TabIndex = 84
        Me.ZrusenoDneLabel.Text = "Zrušeno dne:"
        Me.ZrusenoDneLabel.Visible = False
        '
        'TextBoxPes
        '
        Me.TextBoxPes.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "PesPocet", True))
        Me.TextBoxPes.Enabled = False
        Me.TextBoxPes.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxPes.Location = New System.Drawing.Point(169, 300)
        Me.TextBoxPes.Name = "TextBoxPes"
        Me.TextBoxPes.Size = New System.Drawing.Size(36, 23)
        Me.TextBoxPes.TabIndex = 28
        '
        'DatumLiborTextBox
        '
        Me.DatumLiborTextBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.DatumLiborTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "DatumLibor", True))
        Me.DatumLiborTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DatumLiborTextBox.Location = New System.Drawing.Point(795, 456)
        Me.DatumLiborTextBox.Name = "DatumLiborTextBox"
        Me.DatumLiborTextBox.Size = New System.Drawing.Size(135, 23)
        Me.DatumLiborTextBox.TabIndex = 83
        Me.DatumLiborTextBox.Visible = False
        '
        'DatumLiborLabel
        '
        Me.DatumLiborLabel.AutoSize = True
        Me.DatumLiborLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DatumLiborLabel.Location = New System.Drawing.Point(603, 460)
        Me.DatumLiborLabel.Name = "DatumLiborLabel"
        Me.DatumLiborLabel.Size = New System.Drawing.Size(179, 17)
        Me.DatumLiborLabel.TabIndex = 82
        Me.DatumLiborLabel.Text = "Projednáno s Liborem dne:"
        Me.DatumLiborLabel.Visible = False
        '
        'CheckBoxTubus
        '
        Me.CheckBoxTubus.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblObjednavkaBindingSource, "Tubus", True))
        Me.CheckBoxTubus.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CheckBoxTubus.Location = New System.Drawing.Point(895, 217)
        Me.CheckBoxTubus.Name = "CheckBoxTubus"
        Me.CheckBoxTubus.Size = New System.Drawing.Size(22, 25)
        Me.CheckBoxTubus.TabIndex = 105
        Me.CheckBoxTubus.UseVisualStyleBackColor = True
        '
        'ButtonMail
        '
        Me.ButtonMail.BackColor = System.Drawing.Color.PowderBlue
        Me.ButtonMail.Enabled = False
        Me.ButtonMail.Location = New System.Drawing.Point(438, 411)
        Me.ButtonMail.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.ButtonMail.Name = "ButtonMail"
        Me.ButtonMail.Size = New System.Drawing.Size(103, 49)
        Me.ButtonMail.TabIndex = 106
        Me.ButtonMail.Text = "Automatická odpověď"
        Me.ButtonMail.UseVisualStyleBackColor = False
        '
        'KontrolaPrekroceniPoctuLuzekCheckBox
        '
        Me.KontrolaPrekroceniPoctuLuzekCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblObjednavkaBindingSource, "KontrolaPrekroceniPoctuLuzek", True))
        Me.KontrolaPrekroceniPoctuLuzekCheckBox.Location = New System.Drawing.Point(795, 520)
        Me.KontrolaPrekroceniPoctuLuzekCheckBox.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.KontrolaPrekroceniPoctuLuzekCheckBox.Name = "KontrolaPrekroceniPoctuLuzekCheckBox"
        Me.KontrolaPrekroceniPoctuLuzekCheckBox.Size = New System.Drawing.Size(34, 16)
        Me.KontrolaPrekroceniPoctuLuzekCheckBox.TabIndex = 108
        Me.KontrolaPrekroceniPoctuLuzekCheckBox.UseVisualStyleBackColor = True
        Me.KontrolaPrekroceniPoctuLuzekCheckBox.Visible = False
        '
        'KontrolaPrekroceniPoctuLuzekLabel
        '
        Me.KontrolaPrekroceniPoctuLuzekLabel.AutoSize = True
        Me.KontrolaPrekroceniPoctuLuzekLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.KontrolaPrekroceniPoctuLuzekLabel.Location = New System.Drawing.Point(578, 519)
        Me.KontrolaPrekroceniPoctuLuzekLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.KontrolaPrekroceniPoctuLuzekLabel.Name = "KontrolaPrekroceniPoctuLuzekLabel"
        Me.KontrolaPrekroceniPoctuLuzekLabel.Size = New System.Drawing.Size(212, 17)
        Me.KontrolaPrekroceniPoctuLuzekLabel.TabIndex = 109
        Me.KontrolaPrekroceniPoctuLuzekLabel.Text = "Kontrola překročení počtu lůžek:"
        Me.KontrolaPrekroceniPoctuLuzekLabel.Visible = False
        '
        'ZavaznePozadavekCheckBox
        '
        Me.ZavaznePozadavekCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TblObjednavkaBindingSource, "ZavaznePozadavek", True))
        Me.ZavaznePozadavekCheckBox.Location = New System.Drawing.Point(404, 477)
        Me.ZavaznePozadavekCheckBox.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.ZavaznePozadavekCheckBox.Name = "ZavaznePozadavekCheckBox"
        Me.ZavaznePozadavekCheckBox.Size = New System.Drawing.Size(35, 16)
        Me.ZavaznePozadavekCheckBox.TabIndex = 75
        Me.ZavaznePozadavekCheckBox.UseVisualStyleBackColor = True
        '
        'ZavaznePozadavekDatumTextBox
        '
        Me.ZavaznePozadavekDatumTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "ZavaznePozadavekDatum", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, "0", "d"))
        Me.ZavaznePozadavekDatumTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ZavaznePozadavekDatumTextBox.Location = New System.Drawing.Point(237, 507)
        Me.ZavaznePozadavekDatumTextBox.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.ZavaznePozadavekDatumTextBox.Name = "ZavaznePozadavekDatumTextBox"
        Me.ZavaznePozadavekDatumTextBox.Size = New System.Drawing.Size(183, 23)
        Me.ZavaznePozadavekDatumTextBox.TabIndex = 77
        '
        'ZalohaZaplacenaDneTextBox
        '
        Me.ZalohaZaplacenaDneTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblObjednavkaBindingSource, "ZalohaZaplacenaDne", True))
        Me.ZalohaZaplacenaDneTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ZalohaZaplacenaDneTextBox.Location = New System.Drawing.Point(795, 409)
        Me.ZalohaZaplacenaDneTextBox.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.ZalohaZaplacenaDneTextBox.Name = "ZalohaZaplacenaDneTextBox"
        Me.ZalohaZaplacenaDneTextBox.Size = New System.Drawing.Size(134, 23)
        Me.ZalohaZaplacenaDneTextBox.TabIndex = 113
        '
        'ButtonPrint
        '
        Me.ButtonPrint.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonPrint.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ButtonPrint.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonPrint.Location = New System.Drawing.Point(977, 411)
        Me.ButtonPrint.Name = "ButtonPrint"
        Me.ButtonPrint.Size = New System.Drawing.Size(133, 67)
        Me.ButtonPrint.TabIndex = 114
        Me.ButtonPrint.Text = "&Tisk objednávky (Alt+T)"
        Me.ButtonPrint.UseVisualStyleBackColor = False
        '
        'Objednavka
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.AutoScroll = True
        Me.AutoSize = True
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(1174, 703)
        Me.Controls.Add(Me.ButtonPrint)
        Me.Controls.Add(ZalohaZaplacenaDneLabel)
        Me.Controls.Add(Me.ZalohaZaplacenaDneTextBox)
        Me.Controls.Add(Me.ZavaznePozadavekDatumTextBox)
        Me.Controls.Add(Me.ZavaznePozadavekCheckBox)
        Me.Controls.Add(ZavaznePozadavekDatumLabel)
        Me.Controls.Add(ZavaznePozadavekLabel)
        Me.Controls.Add(Me.KontrolaPrekroceniPoctuLuzekLabel)
        Me.Controls.Add(Me.KontrolaPrekroceniPoctuLuzekCheckBox)
        Me.Controls.Add(Me.ButtonMail)
        Me.Controls.Add(TubusLabel)
        Me.Controls.Add(Me.CheckBoxTubus)
        Me.Controls.Add(Me.DatumLiborLabel)
        Me.Controls.Add(Me.DatumLiborTextBox)
        Me.Controls.Add(Me.TextBoxPes)
        Me.Controls.Add(Me.ZrusenoDneLabel)
        Me.Controls.Add(Me.ZrusenoDneTextBox)
        Me.Controls.Add(Me.LabelZaplaceno)
        Me.Controls.Add(Me.TextBoxDenDo)
        Me.Controls.Add(Me.TextBoxDenOd)
        Me.Controls.Add(Me.PlnaPenzeCheckBox)
        Me.Controls.Add(Me.PolopenzeCheckBox)
        Me.Controls.Add(Me.VecereCheckBox)
        Me.Controls.Add(Me.ObedCheckBox)
        Me.Controls.Add(Me.SnidaneCheckBox)
        Me.Controls.Add(NajemLabel)
        Me.Controls.Add(Me.CheckBoxNajem)
        Me.Controls.Add(OslavaLabel)
        Me.Controls.Add(Me.CheckBoxOslava)
        Me.Controls.Add(SvatbaVMisteLabel)
        Me.Controls.Add(Me.CheckBoxSvatbaVMiste)
        Me.Controls.Add(SvatbaLabel)
        Me.Controls.Add(Me.CheckBoxSvatba)
        Me.Controls.Add(PocetOsobAkceLabel)
        Me.Controls.Add(Me.PocetOsobAkceTextBox)
        Me.Controls.Add(AkceRestauraceLabel)
        Me.Controls.Add(Me.CheckBoxAkceRestaurace)
        Me.Controls.Add(Me.ButtonPlatby)
        Me.Controls.Add(Me.LabelZruseno)
        Me.Controls.Add(Me.ButtonObsazeniPokoju)
        Me.Controls.Add(Me.LabelZavazneObjednano)
        Me.Controls.Add(ID_ZavazneFormaLabel)
        Me.Controls.Add(Me.ComboBoxZavazneForma)
        Me.Controls.Add(ZavazneDatumLabel)
        Me.Controls.Add(Me.TextBoxZavazneDatum)
        Me.Controls.Add(Me.OdpovedOdeslanaDatumTextBox)
        Me.Controls.Add(Me.ObjPrijataTextBox)
        Me.Controls.Add(ZalohaZaplacenaLabel)
        Me.Controls.Add(Me.TextBoxZalohaZaplacena)
        Me.Controls.Add(ZalohaVyzadanaLabel)
        Me.Controls.Add(Me.TextBoxZalohaVyzadana)
        Me.Controls.Add(Me.ButtonZruseniObjednavky)
        Me.Controls.Add(ID_OdpovedOdeslanaFormaLabel)
        Me.Controls.Add(Me.ComboBoxOdpovedOdeslanaForma)
        Me.Controls.Add(OdpovedOdeslanaDatumLabel)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ComboBoxObjednavkaForma)
        Me.Controls.Add(ObjPrijataLabel)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(Me.ButtonZakaznik)
        Me.Controls.Add(PoznamkaLabel)
        Me.Controls.Add(Me.PoznamkaTextBox)
        Me.Controls.Add(DetskaPostylkaLabel)
        Me.Controls.Add(Me.CheckBoxDetskaPostylka)
        Me.Controls.Add(KolaLabel)
        Me.Controls.Add(Me.CheckBoxKola)
        Me.Controls.Add(SalLabel)
        Me.Controls.Add(Me.CheckBoxSal)
        Me.Controls.Add(DalsiSluzbyLabel)
        Me.Controls.Add(Me.TextBoxPlnaPenzePocet)
        Me.Controls.Add(Me.TextBoxPolopenzePocet)
        Me.Controls.Add(Me.TextBoxVecerePocet)
        Me.Controls.Add(Me.TextBoxObedPocet)
        Me.Controls.Add(Me.TextBoxSnidanePocet)
        Me.Controls.Add(PlnaPenzeLabel)
        Me.Controls.Add(PolopenzeLabel)
        Me.Controls.Add(VecereLabel)
        Me.Controls.Add(ObedLabel)
        Me.Controls.Add(SnidaneLabel)
        Me.Controls.Add(StravovaniLabel)
        Me.Controls.Add(Me.CheckBoxStravovani)
        Me.Controls.Add(PesLabel)
        Me.Controls.Add(Deti_0_2Label)
        Me.Controls.Add(Me.TextBoxDeti_0_2)
        Me.Controls.Add(Deti_2_6Label)
        Me.Controls.Add(Me.TextBoxDeti_2_6)
        Me.Controls.Add(Deti_6_15Label)
        Me.Controls.Add(Me.TextBoxDeti_6_15)
        Me.Controls.Add(DospeliLabel)
        Me.Controls.Add(Me.TextBoxDospeli)
        Me.Controls.Add(UbytovaniLabel)
        Me.Controls.Add(Me.CheckBoxUbytovani)
        Me.Controls.Add(PocetNociLabel)
        Me.Controls.Add(Me.TextBoxPocetNoci)
        Me.Controls.Add(ID_ZakaznikLabel)
        Me.Controls.Add(Me.ID_ZakaznikTextBox)
        Me.Controls.Add(DatumDoLabel)
        Me.Controls.Add(Me.DatumDoDateTimePicker)
        Me.Controls.Add(DatumOdLabel)
        Me.Controls.Add(Me.DatumOdDateTimePicker)
        Me.Controls.Add(JmenoLabel)
        Me.Controls.Add(Me.JmenoTextBox)
        Me.Controls.Add(PrijmeniLabel)
        Me.Controls.Add(Me.PrijmeniTextBox)
        Me.Controls.Add(IDLabel)
        Me.Controls.Add(Me.IDTextBox)
        Me.Controls.Add(Me.TblObjednavkaBindingNavigator)
        Me.Controls.Add(Me.FillByTextToolStrip)
        Me.Controls.Add(Me.FillByTextToolStrip1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Name = "Objednavka"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Objednávka"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.TblObjednavkaBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblObjednavkaBindingNavigator.ResumeLayout(False)
        Me.TblObjednavkaBindingNavigator.PerformLayout()
        CType(Me.TblObjednavkaBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblZakaznikBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegKomunikaceBindingSource2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegKomunikaceBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegKomunikaceBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FillByTextToolStrip.ResumeLayout(False)
        Me.FillByTextToolStrip.PerformLayout()
        Me.FillByTextToolStrip1.ResumeLayout(False)
        Me.FillByTextToolStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataPenzionDataSet As WindowsApplication1.DataPenzionDataSet
    Friend WithEvents TblObjednavkaBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TblObjednavkaTableAdapter As WindowsApplication1.DataPenzionDataSetTableAdapters.tblObjednavkaTableAdapter
    Friend WithEvents TableAdapterManager As WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager
    Friend WithEvents TblObjednavkaBindingNavigator As System.Windows.Forms.BindingNavigator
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
    Friend WithEvents TblObjednavkaBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents TblZakaznikTableAdapter As WindowsApplication1.DataPenzionDataSetTableAdapters.tblZakaznikTableAdapter
    Friend WithEvents IDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TblZakaznikBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PrijmeniTextBox As System.Windows.Forms.TextBox
    Friend WithEvents JmenoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DatumOdDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents DatumDoDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents ID_ZakaznikTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxPocetNoci As System.Windows.Forms.TextBox
    Friend WithEvents CheckBoxUbytovani As System.Windows.Forms.CheckBox
    Friend WithEvents TextBoxDospeli As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxDeti_6_15 As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxDeti_2_6 As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxDeti_0_2 As System.Windows.Forms.TextBox
    Friend WithEvents CheckBoxStravovani As System.Windows.Forms.CheckBox
    Friend WithEvents TextBoxSnidanePocet As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxObedPocet As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxVecerePocet As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxPolopenzePocet As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxPlnaPenzePocet As System.Windows.Forms.TextBox
    Friend WithEvents CheckBoxSal As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBoxKola As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBoxDetskaPostylka As System.Windows.Forms.CheckBox
    Friend WithEvents PoznamkaTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ButtonZakaznik As System.Windows.Forms.Button
    Friend WithEvents ButtonKonec As System.Windows.Forms.Button
    Friend WithEvents ComboBoxObjednavkaForma As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents ComboBoxOdpovedOdeslanaForma As System.Windows.Forms.ComboBox
    Friend WithEvents ButtonZruseniObjednavky As System.Windows.Forms.Button
    Friend WithEvents RegKomunikaceBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents RegKomunikaceTableAdapter As WindowsApplication1.DataPenzionDataSetTableAdapters.regKomunikaceTableAdapter
    Friend WithEvents TextBoxZalohaVyzadana As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxZalohaZaplacena As System.Windows.Forms.TextBox
    Friend WithEvents ObjPrijataTextBox As System.Windows.Forms.TextBox
    Friend WithEvents OdpovedOdeslanaDatumTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxZavazneDatum As System.Windows.Forms.TextBox
    Friend WithEvents ComboBoxZavazneForma As System.Windows.Forms.ComboBox
    Friend WithEvents LabelZavazneObjednano As System.Windows.Forms.Label
    Friend WithEvents FillByTextToolStrip As System.Windows.Forms.ToolStrip
    Friend WithEvents FillByTextToolStripButton As System.Windows.Forms.ToolStripButton
    Friend WithEvents FillByTextToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents FillByTextToolStripButton1 As System.Windows.Forms.ToolStripButton
    Friend WithEvents ButtonObsazeniPokoju As System.Windows.Forms.Button
    Friend WithEvents LabelZruseno As System.Windows.Forms.Label
    Friend WithEvents RegKomunikaceBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents RegKomunikaceBindingSource2 As System.Windows.Forms.BindingSource
    Friend WithEvents ButtonPlatby As System.Windows.Forms.Button
    Friend WithEvents CheckBoxAkceRestaurace As System.Windows.Forms.CheckBox
    Friend WithEvents PocetOsobAkceTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CheckBoxSvatba As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBoxSvatbaVMiste As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBoxOslava As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBoxNajem As System.Windows.Forms.CheckBox
    Friend WithEvents SnidaneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents ObedCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents VecereCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents PolopenzeCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents PlnaPenzeCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents TextBoxDenOd As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxDenDo As System.Windows.Forms.TextBox
    Friend WithEvents LabelZaplaceno As System.Windows.Forms.Label
    Friend WithEvents ZrusenoDneTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ZrusenoDneLabel As System.Windows.Forms.Label
    Friend WithEvents TextBoxPes As TextBox
    Friend WithEvents DatumLiborTextBox As TextBox
    Friend WithEvents DatumLiborLabel As Label
    Friend WithEvents CheckBoxTubus As CheckBox
    Friend WithEvents ButtonMail As Button
    Friend WithEvents KontrolaPrekroceniPoctuLuzekCheckBox As CheckBox
    Friend WithEvents KontrolaPrekroceniPoctuLuzekLabel As Label
    Friend WithEvents ZavaznePozadavekCheckBox As CheckBox
    Friend WithEvents ZavaznePozadavekDatumTextBox As TextBox
    Friend WithEvents ZalohaZaplacenaDneTextBox As TextBox
    Friend WithEvents ButtonPrint As Button
End Class
