<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class JednotnaCenaUbytovani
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
        Dim ID_ObjLabel As System.Windows.Forms.Label
        Dim Dospeli_bezKLabel As System.Windows.Forms.Label
        Dim Dite_6_15_bezKLabel As System.Windows.Forms.Label
        Dim Dite_2_6_bezKLabel As System.Windows.Forms.Label
        Dim Dite_0_2_bezKLabel As System.Windows.Forms.Label
        Dim Dospeli_sKLabel As System.Windows.Forms.Label
        Dim Dite_6_15_sKLabel As System.Windows.Forms.Label
        Dim Dite_2_6_sKLabel As System.Windows.Forms.Label
        Dim Dite_0_2_sKLabel As System.Windows.Forms.Label
        Dim PristylkaLabel As System.Windows.Forms.Label
        Dim PesLabel As System.Windows.Forms.Label
        Dim DPHLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(JednotnaCenaUbytovani))
        Me.RegCenikyJednotnaCenaBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.RegCenikyJednotnaCenaBindingSource = New System.Windows.Forms.BindingSource(Me.components)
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
        Me.RegCenikyJednotnaCenaBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.ID_ObjTextBox = New System.Windows.Forms.TextBox()
        Me.Dospeli_bezK_sDPHTextBox = New System.Windows.Forms.TextBox()
        Me.Dite_6_15_bezKTextBox = New System.Windows.Forms.TextBox()
        Me.Dite_2_6_bezKTextBox = New System.Windows.Forms.TextBox()
        Me.Dite_0_2_bezKTextBox = New System.Windows.Forms.TextBox()
        Me.Dospeli_sK_sDPHTextBox = New System.Windows.Forms.TextBox()
        Me.Dite_6_15_sKTextBox = New System.Windows.Forms.TextBox()
        Me.Dite_2_6_sKTextBox = New System.Windows.Forms.TextBox()
        Me.Dite_0_2_sKTextBox = New System.Windows.Forms.TextBox()
        Me.PristylkaTextBox = New System.Windows.Forms.TextBox()
        Me.PesTextBox = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.LabelPristylka = New System.Windows.Forms.Label()
        Me.LabelPes = New System.Windows.Forms.Label()
        Me.LabelDeti0_2_bezK = New System.Windows.Forms.Label()
        Me.LabelDeti2_6_bezK = New System.Windows.Forms.Label()
        Me.LabelDeti6_15_bezK = New System.Windows.Forms.Label()
        Me.LabelDospeli_bezK = New System.Windows.Forms.Label()
        Me.LabelDeti0_2_sK = New System.Windows.Forms.Label()
        Me.LabelDeti2_6_sK = New System.Windows.Forms.Label()
        Me.LabelDeti6_15_sK = New System.Windows.Forms.Label()
        Me.LabelDospeli_sK = New System.Windows.Forms.Label()
        Me.ButtonVymazat = New System.Windows.Forms.Button()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.LabelDPH = New System.Windows.Forms.Label()
        Me.DPHTextBox = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Dospeli_bezK_bezDPHTextBox = New System.Windows.Forms.TextBox()
        Me.Dospeli_sK_bezDPHTextBox = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.RegCenikyJednotnaCenaTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.regCenikyJednotnaCenaTableAdapter()
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
        ID_ObjLabel = New System.Windows.Forms.Label()
        Dospeli_bezKLabel = New System.Windows.Forms.Label()
        Dite_6_15_bezKLabel = New System.Windows.Forms.Label()
        Dite_2_6_bezKLabel = New System.Windows.Forms.Label()
        Dite_0_2_bezKLabel = New System.Windows.Forms.Label()
        Dospeli_sKLabel = New System.Windows.Forms.Label()
        Dite_6_15_sKLabel = New System.Windows.Forms.Label()
        Dite_2_6_sKLabel = New System.Windows.Forms.Label()
        Dite_0_2_sKLabel = New System.Windows.Forms.Label()
        PristylkaLabel = New System.Windows.Forms.Label()
        PesLabel = New System.Windows.Forms.Label()
        DPHLabel = New System.Windows.Forms.Label()
        CType(Me.RegCenikyJednotnaCenaBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RegCenikyJednotnaCenaBindingNavigator.SuspendLayout()
        CType(Me.RegCenikyJednotnaCenaBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatapenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ID_ObjLabel
        '
        ID_ObjLabel.AutoSize = True
        ID_ObjLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        ID_ObjLabel.Location = New System.Drawing.Point(29, 17)
        ID_ObjLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        ID_ObjLabel.Name = "ID_ObjLabel"
        ID_ObjLabel.Size = New System.Drawing.Size(47, 16)
        ID_ObjLabel.TabIndex = 1
        ID_ObjLabel.Text = "ID Obj:"
        '
        'Dospeli_bezKLabel
        '
        Dospeli_bezKLabel.AutoSize = True
        Dospeli_bezKLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Dospeli_bezKLabel.Location = New System.Drawing.Point(49, 162)
        Dospeli_bezKLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Dospeli_bezKLabel.Name = "Dospeli_bezKLabel"
        Dospeli_bezKLabel.Size = New System.Drawing.Size(140, 16)
        Dospeli_bezKLabel.TabIndex = 3
        Dospeli_bezKLabel.Text = "Dospělí bez koupelny:"
        '
        'Dite_6_15_bezKLabel
        '
        Dite_6_15_bezKLabel.AutoSize = True
        Dite_6_15_bezKLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Dite_6_15_bezKLabel.Location = New System.Drawing.Point(43, 188)
        Dite_6_15_bezKLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Dite_6_15_bezKLabel.Name = "Dite_6_15_bezKLabel"
        Dite_6_15_bezKLabel.Size = New System.Drawing.Size(145, 16)
        Dite_6_15_bezKLabel.TabIndex = 6
        Dite_6_15_bezKLabel.Text = "Děti 6-15 bez koupelny:"
        '
        'Dite_2_6_bezKLabel
        '
        Dite_2_6_bezKLabel.AutoSize = True
        Dite_2_6_bezKLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Dite_2_6_bezKLabel.Location = New System.Drawing.Point(49, 214)
        Dite_2_6_bezKLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Dite_2_6_bezKLabel.Name = "Dite_2_6_bezKLabel"
        Dite_2_6_bezKLabel.Size = New System.Drawing.Size(138, 16)
        Dite_2_6_bezKLabel.TabIndex = 8
        Dite_2_6_bezKLabel.Text = "Děti 2-6 bez koupelny:"
        '
        'Dite_0_2_bezKLabel
        '
        Dite_0_2_bezKLabel.AutoSize = True
        Dite_0_2_bezKLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Dite_0_2_bezKLabel.Location = New System.Drawing.Point(49, 240)
        Dite_0_2_bezKLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Dite_0_2_bezKLabel.Name = "Dite_0_2_bezKLabel"
        Dite_0_2_bezKLabel.Size = New System.Drawing.Size(138, 16)
        Dite_0_2_bezKLabel.TabIndex = 10
        Dite_0_2_bezKLabel.Text = "Děti 0-2 bez koupelny:"
        '
        'Dospeli_sKLabel
        '
        Dospeli_sKLabel.AutoSize = True
        Dospeli_sKLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Dospeli_sKLabel.Location = New System.Drawing.Point(56, 286)
        Dospeli_sKLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Dospeli_sKLabel.Name = "Dospeli_sKLabel"
        Dospeli_sKLabel.Size = New System.Drawing.Size(133, 16)
        Dospeli_sKLabel.TabIndex = 12
        Dospeli_sKLabel.Text = "Dospělí s koupelnou:"
        '
        'Dite_6_15_sKLabel
        '
        Dite_6_15_sKLabel.AutoSize = True
        Dite_6_15_sKLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Dite_6_15_sKLabel.Location = New System.Drawing.Point(51, 312)
        Dite_6_15_sKLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Dite_6_15_sKLabel.Name = "Dite_6_15_sKLabel"
        Dite_6_15_sKLabel.Size = New System.Drawing.Size(138, 16)
        Dite_6_15_sKLabel.TabIndex = 15
        Dite_6_15_sKLabel.Text = "Děti 6-15 s koupelnou:"
        '
        'Dite_2_6_sKLabel
        '
        Dite_2_6_sKLabel.AutoSize = True
        Dite_2_6_sKLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Dite_2_6_sKLabel.Location = New System.Drawing.Point(57, 338)
        Dite_2_6_sKLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Dite_2_6_sKLabel.Name = "Dite_2_6_sKLabel"
        Dite_2_6_sKLabel.Size = New System.Drawing.Size(131, 16)
        Dite_2_6_sKLabel.TabIndex = 17
        Dite_2_6_sKLabel.Text = "Děti 2-6 s koupelnou:"
        '
        'Dite_0_2_sKLabel
        '
        Dite_0_2_sKLabel.AutoSize = True
        Dite_0_2_sKLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Dite_0_2_sKLabel.Location = New System.Drawing.Point(58, 364)
        Dite_0_2_sKLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Dite_0_2_sKLabel.Name = "Dite_0_2_sKLabel"
        Dite_0_2_sKLabel.Size = New System.Drawing.Size(131, 16)
        Dite_0_2_sKLabel.TabIndex = 19
        Dite_0_2_sKLabel.Text = "Děti 0-2 s koupelnou:"
        '
        'PristylkaLabel
        '
        PristylkaLabel.AutoSize = True
        PristylkaLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        PristylkaLabel.Location = New System.Drawing.Point(127, 413)
        PristylkaLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        PristylkaLabel.Name = "PristylkaLabel"
        PristylkaLabel.Size = New System.Drawing.Size(61, 16)
        PristylkaLabel.TabIndex = 21
        PristylkaLabel.Text = "Přistýlka:"
        '
        'PesLabel
        '
        PesLabel.AutoSize = True
        PesLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        PesLabel.Location = New System.Drawing.Point(153, 439)
        PesLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        PesLabel.Name = "PesLabel"
        PesLabel.Size = New System.Drawing.Size(34, 16)
        PesLabel.TabIndex = 23
        PesLabel.Text = "Pes:"
        '
        'DPHLabel
        '
        DPHLabel.AutoSize = True
        DPHLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        DPHLabel.Location = New System.Drawing.Point(149, 469)
        DPHLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        DPHLabel.Name = "DPHLabel"
        DPHLabel.Size = New System.Drawing.Size(39, 16)
        DPHLabel.TabIndex = 25
        DPHLabel.Text = "DPH:"
        '
        'RegCenikyJednotnaCenaBindingNavigator
        '
        Me.RegCenikyJednotnaCenaBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.RegCenikyJednotnaCenaBindingNavigator.BindingSource = Me.RegCenikyJednotnaCenaBindingSource
        Me.RegCenikyJednotnaCenaBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.RegCenikyJednotnaCenaBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.RegCenikyJednotnaCenaBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.RegCenikyJednotnaCenaBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.RegCenikyJednotnaCenaBindingNavigatorSaveItem})
        Me.RegCenikyJednotnaCenaBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.RegCenikyJednotnaCenaBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.RegCenikyJednotnaCenaBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.RegCenikyJednotnaCenaBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.RegCenikyJednotnaCenaBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.RegCenikyJednotnaCenaBindingNavigator.Name = "RegCenikyJednotnaCenaBindingNavigator"
        Me.RegCenikyJednotnaCenaBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 2, 0)
        Me.RegCenikyJednotnaCenaBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.RegCenikyJednotnaCenaBindingNavigator.Size = New System.Drawing.Size(803, 21)
        Me.RegCenikyJednotnaCenaBindingNavigator.TabIndex = 0
        Me.RegCenikyJednotnaCenaBindingNavigator.Text = "BindingNavigator1"
        Me.RegCenikyJednotnaCenaBindingNavigator.Visible = False
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(28, 18)
        Me.BindingNavigatorAddNewItem.Text = "Přidat nový"
        '
        'RegCenikyJednotnaCenaBindingSource
        '
        Me.RegCenikyJednotnaCenaBindingSource.DataMember = "regCenikyJednotnaCena"
        Me.RegCenikyJednotnaCenaBindingSource.DataSource = Me.DatapenzionDataSet
        '
        'DatapenzionDataSet
        '
        Me.DatapenzionDataSet.DataSetName = "datapenzionDataSet"
        Me.DatapenzionDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(29, 18)
        Me.BindingNavigatorCountItem.Text = "z {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Celkový počet položek"
        '
        'BindingNavigatorDeleteItem
        '
        Me.BindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorDeleteItem.Image = CType(resources.GetObject("BindingNavigatorDeleteItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorDeleteItem.Name = "BindingNavigatorDeleteItem"
        Me.BindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorDeleteItem.Size = New System.Drawing.Size(28, 18)
        Me.BindingNavigatorDeleteItem.Text = "Odstranit"
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(28, 18)
        Me.BindingNavigatorMoveFirstItem.Text = "Přesunout na první"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(28, 18)
        Me.BindingNavigatorMovePreviousItem.Text = "Přesunout na předchozí"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 21)
        '
        'BindingNavigatorPositionItem
        '
        Me.BindingNavigatorPositionItem.AccessibleName = "Umístění"
        Me.BindingNavigatorPositionItem.AutoSize = False
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(35, 23)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.ToolTipText = "Aktuální pozice"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator1"
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 21)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(28, 18)
        Me.BindingNavigatorMoveNextItem.Text = "Přesunout na další"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(28, 18)
        Me.BindingNavigatorMoveLastItem.Text = "Přesunout na poslední"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 21)
        '
        'RegCenikyJednotnaCenaBindingNavigatorSaveItem
        '
        Me.RegCenikyJednotnaCenaBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.RegCenikyJednotnaCenaBindingNavigatorSaveItem.Image = CType(resources.GetObject("RegCenikyJednotnaCenaBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.RegCenikyJednotnaCenaBindingNavigatorSaveItem.Name = "RegCenikyJednotnaCenaBindingNavigatorSaveItem"
        Me.RegCenikyJednotnaCenaBindingNavigatorSaveItem.Size = New System.Drawing.Size(28, 18)
        Me.RegCenikyJednotnaCenaBindingNavigatorSaveItem.Text = "Uložit data"
        '
        'ID_ObjTextBox
        '
        Me.ID_ObjTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.RegCenikyJednotnaCenaBindingSource, "ID_Obj", True))
        Me.ID_ObjTextBox.Enabled = False
        Me.ID_ObjTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ID_ObjTextBox.Location = New System.Drawing.Point(80, 14)
        Me.ID_ObjTextBox.Margin = New System.Windows.Forms.Padding(2)
        Me.ID_ObjTextBox.Name = "ID_ObjTextBox"
        Me.ID_ObjTextBox.ReadOnly = True
        Me.ID_ObjTextBox.Size = New System.Drawing.Size(68, 22)
        Me.ID_ObjTextBox.TabIndex = 2
        '
        'Dospeli_bezK_sDPHTextBox
        '
        Me.Dospeli_bezK_sDPHTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.RegCenikyJednotnaCenaBindingSource, "Dospeli_bezK", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, Nothing, "N2"))
        Me.Dospeli_bezK_sDPHTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Dospeli_bezK_sDPHTextBox.Location = New System.Drawing.Point(194, 159)
        Me.Dospeli_bezK_sDPHTextBox.Margin = New System.Windows.Forms.Padding(2)
        Me.Dospeli_bezK_sDPHTextBox.Name = "Dospeli_bezK_sDPHTextBox"
        Me.Dospeli_bezK_sDPHTextBox.Size = New System.Drawing.Size(93, 22)
        Me.Dospeli_bezK_sDPHTextBox.TabIndex = 4
        '
        'Dite_6_15_bezKTextBox
        '
        Me.Dite_6_15_bezKTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.RegCenikyJednotnaCenaBindingSource, "Dite_6_15_bezK", True))
        Me.Dite_6_15_bezKTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Dite_6_15_bezKTextBox.Location = New System.Drawing.Point(194, 185)
        Me.Dite_6_15_bezKTextBox.Margin = New System.Windows.Forms.Padding(2)
        Me.Dite_6_15_bezKTextBox.Name = "Dite_6_15_bezKTextBox"
        Me.Dite_6_15_bezKTextBox.Size = New System.Drawing.Size(93, 22)
        Me.Dite_6_15_bezKTextBox.TabIndex = 7
        '
        'Dite_2_6_bezKTextBox
        '
        Me.Dite_2_6_bezKTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.RegCenikyJednotnaCenaBindingSource, "Dite_2_6_bezK", True))
        Me.Dite_2_6_bezKTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Dite_2_6_bezKTextBox.Location = New System.Drawing.Point(194, 211)
        Me.Dite_2_6_bezKTextBox.Margin = New System.Windows.Forms.Padding(2)
        Me.Dite_2_6_bezKTextBox.Name = "Dite_2_6_bezKTextBox"
        Me.Dite_2_6_bezKTextBox.Size = New System.Drawing.Size(93, 22)
        Me.Dite_2_6_bezKTextBox.TabIndex = 9
        '
        'Dite_0_2_bezKTextBox
        '
        Me.Dite_0_2_bezKTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.RegCenikyJednotnaCenaBindingSource, "Dite_0_2_bezK", True))
        Me.Dite_0_2_bezKTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Dite_0_2_bezKTextBox.Location = New System.Drawing.Point(194, 237)
        Me.Dite_0_2_bezKTextBox.Margin = New System.Windows.Forms.Padding(2)
        Me.Dite_0_2_bezKTextBox.Name = "Dite_0_2_bezKTextBox"
        Me.Dite_0_2_bezKTextBox.Size = New System.Drawing.Size(92, 22)
        Me.Dite_0_2_bezKTextBox.TabIndex = 11
        '
        'Dospeli_sK_sDPHTextBox
        '
        Me.Dospeli_sK_sDPHTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.RegCenikyJednotnaCenaBindingSource, "Dospeli_sK", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, Nothing, "N2"))
        Me.Dospeli_sK_sDPHTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Dospeli_sK_sDPHTextBox.Location = New System.Drawing.Point(194, 283)
        Me.Dospeli_sK_sDPHTextBox.Margin = New System.Windows.Forms.Padding(2)
        Me.Dospeli_sK_sDPHTextBox.Name = "Dospeli_sK_sDPHTextBox"
        Me.Dospeli_sK_sDPHTextBox.Size = New System.Drawing.Size(93, 22)
        Me.Dospeli_sK_sDPHTextBox.TabIndex = 13
        '
        'Dite_6_15_sKTextBox
        '
        Me.Dite_6_15_sKTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.RegCenikyJednotnaCenaBindingSource, "Dite_6_15_sK", True))
        Me.Dite_6_15_sKTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Dite_6_15_sKTextBox.Location = New System.Drawing.Point(194, 309)
        Me.Dite_6_15_sKTextBox.Margin = New System.Windows.Forms.Padding(2)
        Me.Dite_6_15_sKTextBox.Name = "Dite_6_15_sKTextBox"
        Me.Dite_6_15_sKTextBox.Size = New System.Drawing.Size(93, 22)
        Me.Dite_6_15_sKTextBox.TabIndex = 16
        '
        'Dite_2_6_sKTextBox
        '
        Me.Dite_2_6_sKTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.RegCenikyJednotnaCenaBindingSource, "Dite_2_6_sK", True))
        Me.Dite_2_6_sKTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Dite_2_6_sKTextBox.Location = New System.Drawing.Point(194, 335)
        Me.Dite_2_6_sKTextBox.Margin = New System.Windows.Forms.Padding(2)
        Me.Dite_2_6_sKTextBox.Name = "Dite_2_6_sKTextBox"
        Me.Dite_2_6_sKTextBox.Size = New System.Drawing.Size(93, 22)
        Me.Dite_2_6_sKTextBox.TabIndex = 18
        '
        'Dite_0_2_sKTextBox
        '
        Me.Dite_0_2_sKTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.RegCenikyJednotnaCenaBindingSource, "Dite_0_2_sK", True))
        Me.Dite_0_2_sKTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Dite_0_2_sKTextBox.Location = New System.Drawing.Point(194, 361)
        Me.Dite_0_2_sKTextBox.Margin = New System.Windows.Forms.Padding(2)
        Me.Dite_0_2_sKTextBox.Name = "Dite_0_2_sKTextBox"
        Me.Dite_0_2_sKTextBox.Size = New System.Drawing.Size(93, 22)
        Me.Dite_0_2_sKTextBox.TabIndex = 20
        '
        'PristylkaTextBox
        '
        Me.PristylkaTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.RegCenikyJednotnaCenaBindingSource, "Pristylka", True))
        Me.PristylkaTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.PristylkaTextBox.Location = New System.Drawing.Point(194, 410)
        Me.PristylkaTextBox.Margin = New System.Windows.Forms.Padding(2)
        Me.PristylkaTextBox.Name = "PristylkaTextBox"
        Me.PristylkaTextBox.Size = New System.Drawing.Size(93, 22)
        Me.PristylkaTextBox.TabIndex = 22
        '
        'PesTextBox
        '
        Me.PesTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.RegCenikyJednotnaCenaBindingSource, "Pes", True))
        Me.PesTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.PesTextBox.Location = New System.Drawing.Point(194, 436)
        Me.PesTextBox.Margin = New System.Windows.Forms.Padding(2)
        Me.PesTextBox.Name = "PesTextBox"
        Me.PesTextBox.Size = New System.Drawing.Size(93, 22)
        Me.PesTextBox.TabIndex = 24
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label9.Location = New System.Drawing.Point(54, 109)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(116, 16)
        Me.Label9.TabIndex = 32
        Me.Label9.Tag = "NoScale"
        Me.Label9.Text = "Upravené ceny:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label8.Location = New System.Drawing.Point(452, 109)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(121, 16)
        Me.Label8.TabIndex = 31
        Me.Label8.Tag = "NoScale"
        Me.Label8.Text = "Ceny dle ceníku:"
        '
        'LabelPristylka
        '
        Me.LabelPristylka.AutoSize = True
        Me.LabelPristylka.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelPristylka.Location = New System.Drawing.Point(469, 411)
        Me.LabelPristylka.Name = "LabelPristylka"
        Me.LabelPristylka.Size = New System.Drawing.Size(92, 16)
        Me.LabelPristylka.TabIndex = 39
        Me.LabelPristylka.Text = "LabelPristylka"
        '
        'LabelPes
        '
        Me.LabelPes.AutoSize = True
        Me.LabelPes.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelPes.Location = New System.Drawing.Point(469, 437)
        Me.LabelPes.Name = "LabelPes"
        Me.LabelPes.Size = New System.Drawing.Size(65, 16)
        Me.LabelPes.TabIndex = 38
        Me.LabelPes.Text = "LabelPes"
        '
        'LabelDeti0_2_bezK
        '
        Me.LabelDeti0_2_bezK.AutoSize = True
        Me.LabelDeti0_2_bezK.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelDeti0_2_bezK.Location = New System.Drawing.Point(469, 238)
        Me.LabelDeti0_2_bezK.Name = "LabelDeti0_2_bezK"
        Me.LabelDeti0_2_bezK.Size = New System.Drawing.Size(123, 16)
        Me.LabelDeti0_2_bezK.TabIndex = 37
        Me.LabelDeti0_2_bezK.Text = "LabelDeti0_2_bezK"
        '
        'LabelDeti2_6_bezK
        '
        Me.LabelDeti2_6_bezK.AutoSize = True
        Me.LabelDeti2_6_bezK.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelDeti2_6_bezK.Location = New System.Drawing.Point(469, 212)
        Me.LabelDeti2_6_bezK.Name = "LabelDeti2_6_bezK"
        Me.LabelDeti2_6_bezK.Size = New System.Drawing.Size(123, 16)
        Me.LabelDeti2_6_bezK.TabIndex = 36
        Me.LabelDeti2_6_bezK.Text = "LabelDeti2_6_bezK"
        '
        'LabelDeti6_15_bezK
        '
        Me.LabelDeti6_15_bezK.AutoSize = True
        Me.LabelDeti6_15_bezK.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelDeti6_15_bezK.Location = New System.Drawing.Point(469, 186)
        Me.LabelDeti6_15_bezK.Name = "LabelDeti6_15_bezK"
        Me.LabelDeti6_15_bezK.Size = New System.Drawing.Size(130, 16)
        Me.LabelDeti6_15_bezK.TabIndex = 35
        Me.LabelDeti6_15_bezK.Text = "LabelDeti6_15_bezK"
        '
        'LabelDospeli_bezK
        '
        Me.LabelDospeli_bezK.AutoSize = True
        Me.LabelDospeli_bezK.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelDospeli_bezK.Location = New System.Drawing.Point(469, 160)
        Me.LabelDospeli_bezK.Name = "LabelDospeli_bezK"
        Me.LabelDospeli_bezK.Size = New System.Drawing.Size(125, 16)
        Me.LabelDospeli_bezK.TabIndex = 33
        Me.LabelDospeli_bezK.Text = "LabelDospeli_bezK"
        '
        'LabelDeti0_2_sK
        '
        Me.LabelDeti0_2_sK.AutoSize = True
        Me.LabelDeti0_2_sK.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelDeti0_2_sK.Location = New System.Drawing.Point(469, 362)
        Me.LabelDeti0_2_sK.Name = "LabelDeti0_2_sK"
        Me.LabelDeti0_2_sK.Size = New System.Drawing.Size(108, 16)
        Me.LabelDeti0_2_sK.TabIndex = 43
        Me.LabelDeti0_2_sK.Text = "LabelDeti0_2_sK"
        '
        'LabelDeti2_6_sK
        '
        Me.LabelDeti2_6_sK.AutoSize = True
        Me.LabelDeti2_6_sK.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelDeti2_6_sK.Location = New System.Drawing.Point(469, 336)
        Me.LabelDeti2_6_sK.Name = "LabelDeti2_6_sK"
        Me.LabelDeti2_6_sK.Size = New System.Drawing.Size(108, 16)
        Me.LabelDeti2_6_sK.TabIndex = 42
        Me.LabelDeti2_6_sK.Text = "LabelDeti2_6_sK"
        '
        'LabelDeti6_15_sK
        '
        Me.LabelDeti6_15_sK.AutoSize = True
        Me.LabelDeti6_15_sK.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelDeti6_15_sK.Location = New System.Drawing.Point(469, 310)
        Me.LabelDeti6_15_sK.Name = "LabelDeti6_15_sK"
        Me.LabelDeti6_15_sK.Size = New System.Drawing.Size(115, 16)
        Me.LabelDeti6_15_sK.TabIndex = 41
        Me.LabelDeti6_15_sK.Text = "LabelDeti6_15_sK"
        '
        'LabelDospeli_sK
        '
        Me.LabelDospeli_sK.AutoSize = True
        Me.LabelDospeli_sK.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelDospeli_sK.Location = New System.Drawing.Point(469, 284)
        Me.LabelDospeli_sK.Name = "LabelDospeli_sK"
        Me.LabelDospeli_sK.Size = New System.Drawing.Size(110, 16)
        Me.LabelDospeli_sK.TabIndex = 40
        Me.LabelDospeli_sK.Text = "LabelDospeli_sK"
        '
        'ButtonVymazat
        '
        Me.ButtonVymazat.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonVymazat.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonVymazat.Location = New System.Drawing.Point(633, 152)
        Me.ButtonVymazat.Name = "ButtonVymazat"
        Me.ButtonVymazat.Size = New System.Drawing.Size(115, 60)
        Me.ButtonVymazat.TabIndex = 44
        Me.ButtonVymazat.Text = "&Vymazat vše"
        Me.ButtonVymazat.UseVisualStyleBackColor = False
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.ForeColor = System.Drawing.SystemColors.ControlText
        Me.ButtonKonec.Location = New System.Drawing.Point(342, 517)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(115, 60)
        Me.ButtonKonec.TabIndex = 30
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'LabelDPH
        '
        Me.LabelDPH.AutoSize = True
        Me.LabelDPH.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LabelDPH.Location = New System.Drawing.Point(469, 469)
        Me.LabelDPH.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.LabelDPH.Name = "LabelDPH"
        Me.LabelDPH.Size = New System.Drawing.Size(70, 16)
        Me.LabelDPH.TabIndex = 49
        Me.LabelDPH.Text = "LabelDPH"
        '
        'DPHTextBox
        '
        Me.DPHTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.RegCenikyJednotnaCenaBindingSource, "DPH", True))
        Me.DPHTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.DPHTextBox.Location = New System.Drawing.Point(194, 468)
        Me.DPHTextBox.Margin = New System.Windows.Forms.Padding(2)
        Me.DPHTextBox.Name = "DPHTextBox"
        Me.DPHTextBox.Size = New System.Drawing.Size(68, 22)
        Me.DPHTextBox.TabIndex = 26
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label1.Location = New System.Drawing.Point(69, 46)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(260, 16)
        Me.Label1.TabIndex = 51
        Me.Label1.Tag = "NoScale"
        Me.Label1.Text = "Zadej cenu Dospělí s DPH nebo bez DPH."
        '
        'Dospeli_bezK_bezDPHTextBox
        '
        Me.Dospeli_bezK_bezDPHTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.RegCenikyJednotnaCenaBindingSource, "Dospeli_bezK_bezDPH", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, Nothing, "N2"))
        Me.Dospeli_bezK_bezDPHTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Dospeli_bezK_bezDPHTextBox.Location = New System.Drawing.Point(330, 159)
        Me.Dospeli_bezK_bezDPHTextBox.Margin = New System.Windows.Forms.Padding(2)
        Me.Dospeli_bezK_bezDPHTextBox.Name = "Dospeli_bezK_bezDPHTextBox"
        Me.Dospeli_bezK_bezDPHTextBox.Size = New System.Drawing.Size(93, 22)
        Me.Dospeli_bezK_bezDPHTextBox.TabIndex = 5
        '
        'Dospeli_sK_bezDPHTextBox
        '
        Me.Dospeli_sK_bezDPHTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.RegCenikyJednotnaCenaBindingSource, "Dospeli_sK_bezDPH", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, Nothing, "N2"))
        Me.Dospeli_sK_bezDPHTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Dospeli_sK_bezDPHTextBox.Location = New System.Drawing.Point(330, 283)
        Me.Dospeli_sK_bezDPHTextBox.Margin = New System.Windows.Forms.Padding(2)
        Me.Dospeli_sK_bezDPHTextBox.Name = "Dospeli_sK_bezDPHTextBox"
        Me.Dospeli_sK_bezDPHTextBox.Size = New System.Drawing.Size(93, 22)
        Me.Dospeli_sK_bezDPHTextBox.TabIndex = 14
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label2.Location = New System.Drawing.Point(179, 131)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(46, 16)
        Me.Label2.TabIndex = 54
        Me.Label2.Text = "s DPH"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label3.Location = New System.Drawing.Point(330, 129)
        Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(61, 16)
        Me.Label3.TabIndex = 55
        Me.Label3.Text = "bez DPH"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label4.Location = New System.Drawing.Point(69, 71)
        Me.Label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(225, 16)
        Me.Label4.TabIndex = 56
        Me.Label4.Tag = "NoScale"
        Me.Label4.Text = "Pak uprav podle potřeby ceny u dětí."
        '
        'RegCenikyJednotnaCenaTableAdapter
        '
        Me.RegCenikyJednotnaCenaTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.MSysCompactErrorTableAdapter = Nothing
        Me.TableAdapterManager.regBudovyTableAdapter = Nothing
        Me.TableAdapterManager.regCenikSluzbyTableAdapter = Nothing
        Me.TableAdapterManager.regCenikStravovaniTableAdapter = Nothing
        Me.TableAdapterManager.regCenikUbytovaniCelaBudovaTableAdapter = Nothing
        Me.TableAdapterManager.regCenikyJednotnaCenaTableAdapter = Me.RegCenikyJednotnaCenaTableAdapter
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
        'JednotnaCenaUbytovani
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(803, 599)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Dospeli_sK_bezDPHTextBox)
        Me.Controls.Add(Me.Dospeli_bezK_bezDPHTextBox)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(DPHLabel)
        Me.Controls.Add(Me.DPHTextBox)
        Me.Controls.Add(Me.LabelDPH)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(Me.ButtonVymazat)
        Me.Controls.Add(Me.LabelDeti0_2_sK)
        Me.Controls.Add(Me.LabelDeti2_6_sK)
        Me.Controls.Add(Me.LabelDeti6_15_sK)
        Me.Controls.Add(Me.LabelDospeli_sK)
        Me.Controls.Add(Me.LabelPristylka)
        Me.Controls.Add(Me.LabelPes)
        Me.Controls.Add(Me.LabelDeti0_2_bezK)
        Me.Controls.Add(Me.LabelDeti2_6_bezK)
        Me.Controls.Add(Me.LabelDeti6_15_bezK)
        Me.Controls.Add(Me.LabelDospeli_bezK)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(PesLabel)
        Me.Controls.Add(Me.PesTextBox)
        Me.Controls.Add(PristylkaLabel)
        Me.Controls.Add(Me.PristylkaTextBox)
        Me.Controls.Add(Dite_0_2_sKLabel)
        Me.Controls.Add(Me.Dite_0_2_sKTextBox)
        Me.Controls.Add(Dite_2_6_sKLabel)
        Me.Controls.Add(Me.Dite_2_6_sKTextBox)
        Me.Controls.Add(Dite_6_15_sKLabel)
        Me.Controls.Add(Me.Dite_6_15_sKTextBox)
        Me.Controls.Add(Dospeli_sKLabel)
        Me.Controls.Add(Me.Dospeli_sK_sDPHTextBox)
        Me.Controls.Add(Dite_0_2_bezKLabel)
        Me.Controls.Add(Me.Dite_0_2_bezKTextBox)
        Me.Controls.Add(Dite_2_6_bezKLabel)
        Me.Controls.Add(Me.Dite_2_6_bezKTextBox)
        Me.Controls.Add(Dite_6_15_bezKLabel)
        Me.Controls.Add(Me.Dite_6_15_bezKTextBox)
        Me.Controls.Add(Dospeli_bezKLabel)
        Me.Controls.Add(Me.Dospeli_bezK_sDPHTextBox)
        Me.Controls.Add(ID_ObjLabel)
        Me.Controls.Add(Me.ID_ObjTextBox)
        Me.Controls.Add(Me.RegCenikyJednotnaCenaBindingNavigator)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "JednotnaCenaUbytovani"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Jednotná cena ubytování"
        CType(Me.RegCenikyJednotnaCenaBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RegCenikyJednotnaCenaBindingNavigator.ResumeLayout(False)
        Me.RegCenikyJednotnaCenaBindingNavigator.PerformLayout()
        CType(Me.RegCenikyJednotnaCenaBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatapenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DatapenzionDataSet As datapenzionDataSet
    Friend WithEvents RegCenikyJednotnaCenaBindingSource As BindingSource
    Friend WithEvents RegCenikyJednotnaCenaTableAdapter As datapenzionDataSetTableAdapters.regCenikyJednotnaCenaTableAdapter
    Friend WithEvents TableAdapterManager As datapenzionDataSetTableAdapters.TableAdapterManager
    Friend WithEvents RegCenikyJednotnaCenaBindingNavigator As BindingNavigator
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
    Friend WithEvents RegCenikyJednotnaCenaBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents ID_ObjTextBox As TextBox
    Friend WithEvents Dospeli_bezK_sDPHTextBox As TextBox
    Friend WithEvents Dite_6_15_bezKTextBox As TextBox
    Friend WithEvents Dite_2_6_bezKTextBox As TextBox
    Friend WithEvents Dite_0_2_bezKTextBox As TextBox
    Friend WithEvents Dospeli_sK_sDPHTextBox As TextBox
    Friend WithEvents Dite_6_15_sKTextBox As TextBox
    Friend WithEvents Dite_2_6_sKTextBox As TextBox
    Friend WithEvents Dite_0_2_sKTextBox As TextBox
    Friend WithEvents PristylkaTextBox As TextBox
    Friend WithEvents PesTextBox As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents LabelPristylka As Label
    Friend WithEvents LabelPes As Label
    Friend WithEvents LabelDeti0_2_bezK As Label
    Friend WithEvents LabelDeti2_6_bezK As Label
    Friend WithEvents LabelDeti6_15_bezK As Label
    Friend WithEvents LabelDospeli_bezK As Label
    Friend WithEvents LabelDeti0_2_sK As Label
    Friend WithEvents LabelDeti2_6_sK As Label
    Friend WithEvents LabelDeti6_15_sK As Label
    Friend WithEvents LabelDospeli_sK As Label
    Friend WithEvents ButtonVymazat As Button
    Friend WithEvents ButtonKonec As Button
    Friend WithEvents LabelDPH As Label
    Friend WithEvents DPHTextBox As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Dospeli_bezK_bezDPHTextBox As TextBox
    Friend WithEvents Dospeli_sK_bezDPHTextBox As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
End Class
