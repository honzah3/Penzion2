<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MailNastaveniPolozek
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
        Dim IDLabel As System.Windows.Forms.Label
        Dim NazevMailuLabel As System.Windows.Forms.Label
        Dim MailPredmetLabel As System.Windows.Forms.Label
        Dim TextUvodLabel As System.Windows.Forms.Label
        Dim Text1Label As System.Windows.Forms.Label
        Dim Text2Label As System.Windows.Forms.Label
        Dim Text3Label As System.Windows.Forms.Label
        Dim Text4Label As System.Windows.Forms.Label
        Dim Text5Label As System.Windows.Forms.Label
        Dim Text6Label As System.Windows.Forms.Label
        Dim TextPozdravLabel As System.Windows.Forms.Label
        Dim TextPodpisLabel As System.Windows.Forms.Label
        Dim CisloMailuLabel As System.Windows.Forms.Label
        Dim TextPodpis2Label As System.Windows.Forms.Label
        Dim TextPodpis3Label As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MailNastaveniPolozek))
        Me.TblMailBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.TblMailBindingSource = New System.Windows.Forms.BindingSource(Me.components)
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
        Me.TblMailBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.IDTextBox = New System.Windows.Forms.TextBox()
        Me.NazevMailuTextBox = New System.Windows.Forms.TextBox()
        Me.MailPredmetTextBox = New System.Windows.Forms.TextBox()
        Me.TextUvodTextBox = New System.Windows.Forms.TextBox()
        Me.Text1TextBox = New System.Windows.Forms.TextBox()
        Me.Text2TextBox = New System.Windows.Forms.TextBox()
        Me.Text3TextBox = New System.Windows.Forms.TextBox()
        Me.Text4TextBox = New System.Windows.Forms.TextBox()
        Me.Text5TextBox = New System.Windows.Forms.TextBox()
        Me.Text6TextBox = New System.Windows.Forms.TextBox()
        Me.TextPozdravTextBox = New System.Windows.Forms.TextBox()
        Me.TextPodpisTextBox = New System.Windows.Forms.TextBox()
        Me.CisloMailuTextBox = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.TextPodpis2TextBox = New System.Windows.Forms.TextBox()
        Me.TextPodpis3TextBox = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TblMailTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblMailTableAdapter()
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
        Me.Label5 = New System.Windows.Forms.Label()
        IDLabel = New System.Windows.Forms.Label()
        NazevMailuLabel = New System.Windows.Forms.Label()
        MailPredmetLabel = New System.Windows.Forms.Label()
        TextUvodLabel = New System.Windows.Forms.Label()
        Text1Label = New System.Windows.Forms.Label()
        Text2Label = New System.Windows.Forms.Label()
        Text3Label = New System.Windows.Forms.Label()
        Text4Label = New System.Windows.Forms.Label()
        Text5Label = New System.Windows.Forms.Label()
        Text6Label = New System.Windows.Forms.Label()
        TextPozdravLabel = New System.Windows.Forms.Label()
        TextPodpisLabel = New System.Windows.Forms.Label()
        CisloMailuLabel = New System.Windows.Forms.Label()
        TextPodpis2Label = New System.Windows.Forms.Label()
        TextPodpis3Label = New System.Windows.Forms.Label()
        CType(Me.TblMailBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblMailBindingNavigator.SuspendLayout()
        CType(Me.TblMailBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatapenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'IDLabel
        '
        IDLabel.AutoSize = True
        IDLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        IDLabel.Location = New System.Drawing.Point(152, 62)
        IDLabel.Name = "IDLabel"
        IDLabel.Size = New System.Drawing.Size(37, 25)
        IDLabel.TabIndex = 2
        IDLabel.Text = "ID:"
        '
        'NazevMailuLabel
        '
        NazevMailuLabel.AutoSize = True
        NazevMailuLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        NazevMailuLabel.Location = New System.Drawing.Point(453, 125)
        NazevMailuLabel.Name = "NazevMailuLabel"
        NazevMailuLabel.Size = New System.Drawing.Size(126, 25)
        NazevMailuLabel.TabIndex = 6
        NazevMailuLabel.Text = "Název Mailu:"
        '
        'MailPredmetLabel
        '
        MailPredmetLabel.AutoSize = True
        MailPredmetLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        MailPredmetLabel.Location = New System.Drawing.Point(99, 255)
        MailPredmetLabel.Name = "MailPredmetLabel"
        MailPredmetLabel.Size = New System.Drawing.Size(91, 25)
        MailPredmetLabel.TabIndex = 14
        MailPredmetLabel.Text = "Předmět:"
        '
        'TextUvodLabel
        '
        TextUvodLabel.AutoSize = True
        TextUvodLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        TextUvodLabel.Location = New System.Drawing.Point(82, 302)
        TextUvodLabel.Name = "TextUvodLabel"
        TextUvodLabel.Size = New System.Drawing.Size(108, 25)
        TextUvodLabel.TabIndex = 16
        TextUvodLabel.Text = "Text Úvod:"
        '
        'Text1Label
        '
        Text1Label.AutoSize = True
        Text1Label.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Text1Label.Location = New System.Drawing.Point(126, 346)
        Text1Label.Name = "Text1Label"
        Text1Label.Size = New System.Drawing.Size(68, 25)
        Text1Label.TabIndex = 18
        Text1Label.Text = "Text1:"
        '
        'Text2Label
        '
        Text2Label.AutoSize = True
        Text2Label.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Text2Label.Location = New System.Drawing.Point(126, 391)
        Text2Label.Name = "Text2Label"
        Text2Label.Size = New System.Drawing.Size(68, 25)
        Text2Label.TabIndex = 20
        Text2Label.Text = "Text2:"
        '
        'Text3Label
        '
        Text3Label.AutoSize = True
        Text3Label.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Text3Label.Location = New System.Drawing.Point(126, 437)
        Text3Label.Name = "Text3Label"
        Text3Label.Size = New System.Drawing.Size(68, 25)
        Text3Label.TabIndex = 22
        Text3Label.Text = "Text3:"
        '
        'Text4Label
        '
        Text4Label.AutoSize = True
        Text4Label.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Text4Label.Location = New System.Drawing.Point(126, 486)
        Text4Label.Name = "Text4Label"
        Text4Label.Size = New System.Drawing.Size(68, 25)
        Text4Label.TabIndex = 24
        Text4Label.Text = "Text4:"
        '
        'Text5Label
        '
        Text5Label.AutoSize = True
        Text5Label.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Text5Label.Location = New System.Drawing.Point(126, 538)
        Text5Label.Name = "Text5Label"
        Text5Label.Size = New System.Drawing.Size(68, 25)
        Text5Label.TabIndex = 26
        Text5Label.Text = "Text5:"
        '
        'Text6Label
        '
        Text6Label.AutoSize = True
        Text6Label.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Text6Label.Location = New System.Drawing.Point(126, 588)
        Text6Label.Name = "Text6Label"
        Text6Label.Size = New System.Drawing.Size(68, 25)
        Text6Label.TabIndex = 28
        Text6Label.Text = "Text6:"
        '
        'TextPozdravLabel
        '
        TextPozdravLabel.AutoSize = True
        TextPozdravLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        TextPozdravLabel.Location = New System.Drawing.Point(57, 638)
        TextPozdravLabel.Name = "TextPozdravLabel"
        TextPozdravLabel.Size = New System.Drawing.Size(134, 25)
        TextPozdravLabel.TabIndex = 30
        TextPozdravLabel.Text = "Text Pozdrav:"
        '
        'TextPodpisLabel
        '
        TextPodpisLabel.AutoSize = True
        TextPodpisLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        TextPodpisLabel.Location = New System.Drawing.Point(54, 691)
        TextPodpisLabel.Name = "TextPodpisLabel"
        TextPodpisLabel.Size = New System.Drawing.Size(138, 25)
        TextPodpisLabel.TabIndex = 32
        TextPodpisLabel.Text = "Text Podpis 1:"
        '
        'CisloMailuLabel
        '
        CisloMailuLabel.AutoSize = True
        CisloMailuLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        CisloMailuLabel.Location = New System.Drawing.Point(69, 125)
        CisloMailuLabel.Name = "CisloMailuLabel"
        CisloMailuLabel.Size = New System.Drawing.Size(114, 25)
        CisloMailuLabel.TabIndex = 4
        CisloMailuLabel.Text = "Číslo Mailu:"
        '
        'TextPodpis2Label
        '
        TextPodpis2Label.AutoSize = True
        TextPodpis2Label.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        TextPodpis2Label.Location = New System.Drawing.Point(54, 745)
        TextPodpis2Label.Name = "TextPodpis2Label"
        TextPodpis2Label.Size = New System.Drawing.Size(138, 25)
        TextPodpis2Label.TabIndex = 39
        TextPodpis2Label.Text = "Text Podpis 2:"
        '
        'TextPodpis3Label
        '
        TextPodpis3Label.AutoSize = True
        TextPodpis3Label.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        TextPodpis3Label.Location = New System.Drawing.Point(57, 808)
        TextPodpis3Label.Name = "TextPodpis3Label"
        TextPodpis3Label.Size = New System.Drawing.Size(133, 25)
        TextPodpis3Label.TabIndex = 40
        TextPodpis3Label.Text = "Text Podpis3:"
        '
        'TblMailBindingNavigator
        '
        Me.TblMailBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.TblMailBindingNavigator.BindingSource = Me.TblMailBindingSource
        Me.TblMailBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TblMailBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.TblMailBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.TblMailBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.TblMailBindingNavigatorSaveItem})
        Me.TblMailBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TblMailBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TblMailBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TblMailBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TblMailBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TblMailBindingNavigator.Name = "TblMailBindingNavigator"
        Me.TblMailBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.TblMailBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TblMailBindingNavigator.Size = New System.Drawing.Size(1444, 40)
        Me.TblMailBindingNavigator.TabIndex = 0
        Me.TblMailBindingNavigator.Text = "BindingNavigator1"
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
        'TblMailBindingSource
        '
        Me.TblMailBindingSource.DataMember = "tblMail"
        Me.TblMailBindingSource.DataSource = Me.DatapenzionDataSet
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
        'TblMailBindingNavigatorSaveItem
        '
        Me.TblMailBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TblMailBindingNavigatorSaveItem.Image = CType(resources.GetObject("TblMailBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TblMailBindingNavigatorSaveItem.Name = "TblMailBindingNavigatorSaveItem"
        Me.TblMailBindingNavigatorSaveItem.Size = New System.Drawing.Size(34, 35)
        Me.TblMailBindingNavigatorSaveItem.Text = "Uložit data"
        '
        'IDTextBox
        '
        Me.IDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblMailBindingSource, "ID", True))
        Me.IDTextBox.Enabled = False
        Me.IDTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.IDTextBox.Location = New System.Drawing.Point(198, 58)
        Me.IDTextBox.Name = "IDTextBox"
        Me.IDTextBox.ReadOnly = True
        Me.IDTextBox.Size = New System.Drawing.Size(100, 30)
        Me.IDTextBox.TabIndex = 3
        '
        'NazevMailuTextBox
        '
        Me.NazevMailuTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblMailBindingSource, "NazevMailu", True))
        Me.NazevMailuTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.NazevMailuTextBox.Location = New System.Drawing.Point(596, 122)
        Me.NazevMailuTextBox.Name = "NazevMailuTextBox"
        Me.NazevMailuTextBox.Size = New System.Drawing.Size(757, 30)
        Me.NazevMailuTextBox.TabIndex = 7
        '
        'MailPredmetTextBox
        '
        Me.MailPredmetTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblMailBindingSource, "MailPredmet", True))
        Me.MailPredmetTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.MailPredmetTextBox.Location = New System.Drawing.Point(198, 251)
        Me.MailPredmetTextBox.Name = "MailPredmetTextBox"
        Me.MailPredmetTextBox.Size = New System.Drawing.Size(601, 30)
        Me.MailPredmetTextBox.TabIndex = 15
        '
        'TextUvodTextBox
        '
        Me.TextUvodTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblMailBindingSource, "TextUvod", True))
        Me.TextUvodTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextUvodTextBox.Location = New System.Drawing.Point(198, 297)
        Me.TextUvodTextBox.Name = "TextUvodTextBox"
        Me.TextUvodTextBox.Size = New System.Drawing.Size(1154, 30)
        Me.TextUvodTextBox.TabIndex = 17
        '
        'Text1TextBox
        '
        Me.Text1TextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblMailBindingSource, "Text1", True))
        Me.Text1TextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Text1TextBox.Location = New System.Drawing.Point(198, 343)
        Me.Text1TextBox.Name = "Text1TextBox"
        Me.Text1TextBox.Size = New System.Drawing.Size(1154, 30)
        Me.Text1TextBox.TabIndex = 19
        '
        'Text2TextBox
        '
        Me.Text2TextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblMailBindingSource, "Text2", True))
        Me.Text2TextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Text2TextBox.Location = New System.Drawing.Point(198, 388)
        Me.Text2TextBox.Name = "Text2TextBox"
        Me.Text2TextBox.Size = New System.Drawing.Size(1154, 30)
        Me.Text2TextBox.TabIndex = 21
        '
        'Text3TextBox
        '
        Me.Text3TextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblMailBindingSource, "Text3", True))
        Me.Text3TextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Text3TextBox.Location = New System.Drawing.Point(198, 434)
        Me.Text3TextBox.Name = "Text3TextBox"
        Me.Text3TextBox.Size = New System.Drawing.Size(1154, 30)
        Me.Text3TextBox.TabIndex = 23
        '
        'Text4TextBox
        '
        Me.Text4TextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblMailBindingSource, "Text4", True))
        Me.Text4TextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Text4TextBox.Location = New System.Drawing.Point(198, 483)
        Me.Text4TextBox.Name = "Text4TextBox"
        Me.Text4TextBox.Size = New System.Drawing.Size(1154, 30)
        Me.Text4TextBox.TabIndex = 25
        '
        'Text5TextBox
        '
        Me.Text5TextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblMailBindingSource, "Text5", True))
        Me.Text5TextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Text5TextBox.Location = New System.Drawing.Point(198, 535)
        Me.Text5TextBox.Name = "Text5TextBox"
        Me.Text5TextBox.Size = New System.Drawing.Size(1154, 30)
        Me.Text5TextBox.TabIndex = 27
        '
        'Text6TextBox
        '
        Me.Text6TextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblMailBindingSource, "Text6", True))
        Me.Text6TextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Text6TextBox.Location = New System.Drawing.Point(198, 586)
        Me.Text6TextBox.Name = "Text6TextBox"
        Me.Text6TextBox.Size = New System.Drawing.Size(1154, 30)
        Me.Text6TextBox.TabIndex = 29
        '
        'TextPozdravTextBox
        '
        Me.TextPozdravTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblMailBindingSource, "TextPozdrav", True))
        Me.TextPozdravTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextPozdravTextBox.Location = New System.Drawing.Point(198, 634)
        Me.TextPozdravTextBox.Name = "TextPozdravTextBox"
        Me.TextPozdravTextBox.Size = New System.Drawing.Size(612, 30)
        Me.TextPozdravTextBox.TabIndex = 31
        '
        'TextPodpisTextBox
        '
        Me.TextPodpisTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblMailBindingSource, "TextPodpis1", True))
        Me.TextPodpisTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextPodpisTextBox.Location = New System.Drawing.Point(198, 686)
        Me.TextPodpisTextBox.Name = "TextPodpisTextBox"
        Me.TextPodpisTextBox.Size = New System.Drawing.Size(612, 30)
        Me.TextPodpisTextBox.TabIndex = 33
        '
        'CisloMailuTextBox
        '
        Me.CisloMailuTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblMailBindingSource, "CisloMailu", True))
        Me.CisloMailuTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CisloMailuTextBox.Location = New System.Drawing.Point(198, 122)
        Me.CisloMailuTextBox.Name = "CisloMailuTextBox"
        Me.CisloMailuTextBox.Size = New System.Drawing.Size(204, 30)
        Me.CisloMailuTextBox.TabIndex = 5
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label2.Location = New System.Drawing.Point(84, 202)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(128, 25)
        Me.Label2.TabIndex = 38
        Me.Label2.Text = "Obsah mailů:"
        '
        'ButtonKonec
        '
        Me.ButtonKonec.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(640, 868)
        Me.ButtonKonec.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(170, 89)
        Me.ButtonKonec.TabIndex = 39
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'TextPodpis2TextBox
        '
        Me.TextPodpis2TextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblMailBindingSource, "TextPodpis2", True))
        Me.TextPodpis2TextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextPodpis2TextBox.Location = New System.Drawing.Point(198, 742)
        Me.TextPodpis2TextBox.Name = "TextPodpis2TextBox"
        Me.TextPodpis2TextBox.Size = New System.Drawing.Size(612, 30)
        Me.TextPodpis2TextBox.TabIndex = 40
        '
        'TextPodpis3TextBox
        '
        Me.TextPodpis3TextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblMailBindingSource, "TextPodpis3", True))
        Me.TextPodpis3TextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextPodpis3TextBox.Location = New System.Drawing.Point(198, 803)
        Me.TextPodpis3TextBox.Name = "TextPodpis3TextBox"
        Me.TextPodpis3TextBox.Size = New System.Drawing.Size(612, 30)
        Me.TextPodpis3TextBox.TabIndex = 41
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label1.Location = New System.Drawing.Point(852, 691)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(303, 25)
        Me.Label1.TabIndex = 42
        Me.Label1.Text = "podpis pro info@zlebskalhotka cz"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label3.Location = New System.Drawing.Point(852, 745)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(368, 25)
        Me.Label3.TabIndex = 43
        Me.Label3.Text = "podpis pro postmaster@zlebskalhotka cz"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label4.Location = New System.Drawing.Point(852, 806)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(368, 25)
        Me.Label4.TabIndex = 44
        Me.Label4.Text = "podpis pro postmaster@zlebskalhotka cz"
        '
        'TblMailTableAdapter
        '
        Me.TblMailTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.tblMailTableAdapter = Me.TblMailTableAdapter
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
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label5.Location = New System.Drawing.Point(484, 65)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(442, 25)
        Me.Label5.TabIndex = 45
        Me.Label5.Text = "Nastavení položek pro jednotlivé typy mailů (1 - 5)"
        '
        'MailNastaveniPolozek
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(1444, 988)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(TextPodpis3Label)
        Me.Controls.Add(Me.TextPodpis3TextBox)
        Me.Controls.Add(TextPodpis2Label)
        Me.Controls.Add(Me.TextPodpis2TextBox)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(CisloMailuLabel)
        Me.Controls.Add(Me.CisloMailuTextBox)
        Me.Controls.Add(TextPodpisLabel)
        Me.Controls.Add(Me.TextPodpisTextBox)
        Me.Controls.Add(TextPozdravLabel)
        Me.Controls.Add(Me.TextPozdravTextBox)
        Me.Controls.Add(Text6Label)
        Me.Controls.Add(Me.Text6TextBox)
        Me.Controls.Add(Text5Label)
        Me.Controls.Add(Me.Text5TextBox)
        Me.Controls.Add(Text4Label)
        Me.Controls.Add(Me.Text4TextBox)
        Me.Controls.Add(Text3Label)
        Me.Controls.Add(Me.Text3TextBox)
        Me.Controls.Add(Text2Label)
        Me.Controls.Add(Me.Text2TextBox)
        Me.Controls.Add(Text1Label)
        Me.Controls.Add(Me.Text1TextBox)
        Me.Controls.Add(TextUvodLabel)
        Me.Controls.Add(Me.TextUvodTextBox)
        Me.Controls.Add(MailPredmetLabel)
        Me.Controls.Add(Me.MailPredmetTextBox)
        Me.Controls.Add(NazevMailuLabel)
        Me.Controls.Add(Me.NazevMailuTextBox)
        Me.Controls.Add(IDLabel)
        Me.Controls.Add(Me.IDTextBox)
        Me.Controls.Add(Me.TblMailBindingNavigator)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Name = "MailNastaveniPolozek"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Nastavení položek Mailu"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.TblMailBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblMailBindingNavigator.ResumeLayout(False)
        Me.TblMailBindingNavigator.PerformLayout()
        CType(Me.TblMailBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatapenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DatapenzionDataSet As datapenzionDataSet
    Friend WithEvents TblMailBindingSource As BindingSource
    Friend WithEvents TblMailTableAdapter As datapenzionDataSetTableAdapters.tblMailTableAdapter
    Friend WithEvents TableAdapterManager As datapenzionDataSetTableAdapters.TableAdapterManager
    Friend WithEvents TblMailBindingNavigator As BindingNavigator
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
    Friend WithEvents TblMailBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents IDTextBox As TextBox
    Friend WithEvents NazevMailuTextBox As TextBox
    Friend WithEvents MailPredmetTextBox As TextBox
    Friend WithEvents TextUvodTextBox As TextBox
    Friend WithEvents Text1TextBox As TextBox
    Friend WithEvents Text2TextBox As TextBox
    Friend WithEvents Text3TextBox As TextBox
    Friend WithEvents Text4TextBox As TextBox
    Friend WithEvents Text5TextBox As TextBox
    Friend WithEvents Text6TextBox As TextBox
    Friend WithEvents TextPozdravTextBox As TextBox
    Friend WithEvents TextPodpisTextBox As TextBox
    Friend WithEvents CisloMailuTextBox As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents ButtonKonec As Button
    Friend WithEvents TextPodpis2TextBox As TextBox
    Friend WithEvents TextPodpis3TextBox As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
End Class
