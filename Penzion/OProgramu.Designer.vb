<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class OProgramu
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
        Dim VerzeDatLabel As System.Windows.Forms.Label
        Dim RevizeDatLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(OProgramu))
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TextBoxProduct = New System.Windows.Forms.TextBox()
        Me.TblVerzeDatBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.TblVerzeDatBindingSource = New System.Windows.Forms.BindingSource(Me.components)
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
        Me.TblVerzeDatBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.VerzeDatTextBox = New System.Windows.Forms.TextBox()
        Me.RevizeDatTextBox = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.TextBoxAssemblyVersion = New System.Windows.Forms.TextBox()
        Me.TextBoxFileVersion = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.TextBoxNadpis = New System.Windows.Forms.TextBox()
        Me.TextBoxTitle = New System.Windows.Forms.TextBox()
        Me.TextBoxDescription = New System.Windows.Forms.TextBox()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.BackgroundWorker2 = New System.ComponentModel.BackgroundWorker()
        Me.BackgroundWorker3 = New System.ComponentModel.BackgroundWorker()
        Me.BackgroundWorker4 = New System.ComponentModel.BackgroundWorker()
        Me.BackgroundWorker5 = New System.ComponentModel.BackgroundWorker()
        Me.BackgroundWorker6 = New System.ComponentModel.BackgroundWorker()
        Me.BackgroundWorker7 = New System.ComponentModel.BackgroundWorker()
        Me.TextBoxCompany = New System.Windows.Forms.TextBox()
        Me.BackgroundWorker8 = New System.ComponentModel.BackgroundWorker()
        Me.BackgroundWorker9 = New System.ComponentModel.BackgroundWorker()
        Me.TextBoxCopyright = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.TblVerzeDatTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblVerzeDatTableAdapter()
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.TextBoxCestaKDatum = New System.Windows.Forms.TextBox()
        Me.TextBoxPracovniOblast = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.LogoPictureBox2 = New System.Windows.Forms.PictureBox()
        Me.TextBoxVerzePublikovani = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        VerzeDatLabel = New System.Windows.Forms.Label()
        RevizeDatLabel = New System.Windows.Forms.Label()
        CType(Me.TblVerzeDatBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblVerzeDatBindingNavigator.SuspendLayout()
        CType(Me.TblVerzeDatBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LogoPictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'VerzeDatLabel
        '
        VerzeDatLabel.AutoSize = True
        VerzeDatLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        VerzeDatLabel.Location = New System.Drawing.Point(794, 395)
        VerzeDatLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        VerzeDatLabel.Name = "VerzeDatLabel"
        VerzeDatLabel.Size = New System.Drawing.Size(102, 25)
        VerzeDatLabel.TabIndex = 7
        VerzeDatLabel.Text = "Verze dat:"
        '
        'RevizeDatLabel
        '
        RevizeDatLabel.AutoSize = True
        RevizeDatLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        RevizeDatLabel.Location = New System.Drawing.Point(788, 435)
        RevizeDatLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        RevizeDatLabel.Name = "RevizeDatLabel"
        RevizeDatLabel.Size = New System.Drawing.Size(109, 25)
        RevizeDatLabel.TabIndex = 9
        RevizeDatLabel.Text = "Revize dat:"
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(574, 652)
        Me.ButtonKonec.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(180, 92)
        Me.ButtonKonec.TabIndex = 0
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label2.Location = New System.Drawing.Point(201, 128)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(105, 25)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Jan Hirsch"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label3.Location = New System.Drawing.Point(68, 128)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(125, 25)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Programmer:"
        '
        'TextBoxProduct
        '
        Me.TextBoxProduct.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxProduct.Location = New System.Drawing.Point(214, 431)
        Me.TextBoxProduct.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxProduct.Name = "TextBoxProduct"
        Me.TextBoxProduct.ReadOnly = True
        Me.TextBoxProduct.Size = New System.Drawing.Size(474, 30)
        Me.TextBoxProduct.TabIndex = 5
        '
        'TblVerzeDatBindingNavigator
        '
        Me.TblVerzeDatBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.TblVerzeDatBindingNavigator.BindingSource = Me.TblVerzeDatBindingSource
        Me.TblVerzeDatBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TblVerzeDatBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.TblVerzeDatBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.TblVerzeDatBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.TblVerzeDatBindingNavigatorSaveItem})
        Me.TblVerzeDatBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TblVerzeDatBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TblVerzeDatBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TblVerzeDatBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TblVerzeDatBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TblVerzeDatBindingNavigator.Name = "TblVerzeDatBindingNavigator"
        Me.TblVerzeDatBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.TblVerzeDatBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TblVerzeDatBindingNavigator.Size = New System.Drawing.Size(1174, 32)
        Me.TblVerzeDatBindingNavigator.TabIndex = 6
        Me.TblVerzeDatBindingNavigator.Text = "BindingNavigator1"
        Me.TblVerzeDatBindingNavigator.Visible = False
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
        'TblVerzeDatBindingSource
        '
        Me.TblVerzeDatBindingSource.DataMember = "tblVerzeDat"
        Me.TblVerzeDatBindingSource.DataSource = Me.DataPenzionDataSet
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
        Me.BindingNavigatorPositionItem.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(73, 39)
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
        'TblVerzeDatBindingNavigatorSaveItem
        '
        Me.TblVerzeDatBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TblVerzeDatBindingNavigatorSaveItem.Image = CType(resources.GetObject("TblVerzeDatBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TblVerzeDatBindingNavigatorSaveItem.Name = "TblVerzeDatBindingNavigatorSaveItem"
        Me.TblVerzeDatBindingNavigatorSaveItem.Size = New System.Drawing.Size(34, 27)
        Me.TblVerzeDatBindingNavigatorSaveItem.Text = "Save Data"
        '
        'VerzeDatTextBox
        '
        Me.VerzeDatTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblVerzeDatBindingSource, "VerzeDat", True))
        Me.VerzeDatTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.VerzeDatTextBox.Location = New System.Drawing.Point(914, 391)
        Me.VerzeDatTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.VerzeDatTextBox.Name = "VerzeDatTextBox"
        Me.VerzeDatTextBox.ReadOnly = True
        Me.VerzeDatTextBox.Size = New System.Drawing.Size(344, 30)
        Me.VerzeDatTextBox.TabIndex = 8
        '
        'RevizeDatTextBox
        '
        Me.RevizeDatTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblVerzeDatBindingSource, "RevizeDat", True))
        Me.RevizeDatTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.RevizeDatTextBox.Location = New System.Drawing.Point(914, 431)
        Me.RevizeDatTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.RevizeDatTextBox.Name = "RevizeDatTextBox"
        Me.RevizeDatTextBox.ReadOnly = True
        Me.RevizeDatTextBox.Size = New System.Drawing.Size(344, 30)
        Me.RevizeDatTextBox.TabIndex = 10
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label5.Location = New System.Drawing.Point(334, 128)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(151, 25)
        Me.Label5.TabIndex = 11
        Me.Label5.Text = "tel. 606 617 925"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label6.Location = New System.Drawing.Point(518, 128)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(233, 25)
        Me.Label6.TabIndex = 12
        Me.Label6.Text = "e-mail:   hirschj@volny.cz"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label7.Location = New System.Drawing.Point(114, 435)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(85, 25)
        Me.Label7.TabIndex = 13
        Me.Label7.Text = "Product:"
        '
        'TextBoxAssemblyVersion
        '
        Me.TextBoxAssemblyVersion.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxAssemblyVersion.Location = New System.Drawing.Point(914, 272)
        Me.TextBoxAssemblyVersion.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxAssemblyVersion.Name = "TextBoxAssemblyVersion"
        Me.TextBoxAssemblyVersion.ReadOnly = True
        Me.TextBoxAssemblyVersion.Size = New System.Drawing.Size(344, 30)
        Me.TextBoxAssemblyVersion.TabIndex = 15
        '
        'TextBoxFileVersion
        '
        Me.TextBoxFileVersion.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxFileVersion.Location = New System.Drawing.Point(914, 312)
        Me.TextBoxFileVersion.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxFileVersion.Name = "TextBoxFileVersion"
        Me.TextBoxFileVersion.ReadOnly = True
        Me.TextBoxFileVersion.Size = New System.Drawing.Size(344, 30)
        Me.TextBoxFileVersion.TabIndex = 16
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label10.Location = New System.Drawing.Point(740, 277)
        Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(158, 25)
        Me.Label10.TabIndex = 18
        Me.Label10.Text = "Verze sestavení:"
        '
        'TextBoxNadpis
        '
        Me.TextBoxNadpis.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.TextBoxNadpis.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxNadpis.ForeColor = System.Drawing.Color.Maroon
        Me.TextBoxNadpis.Location = New System.Drawing.Point(149, 43)
        Me.TextBoxNadpis.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxNadpis.Name = "TextBoxNadpis"
        Me.TextBoxNadpis.ReadOnly = True
        Me.TextBoxNadpis.Size = New System.Drawing.Size(1027, 39)
        Me.TextBoxNadpis.TabIndex = 20
        Me.TextBoxNadpis.Tag = "NoScale"
        Me.TextBoxNadpis.Text = "Program pro evidenci zákazníků v penzionu a restauraci Žlebská Lhotka"
        Me.TextBoxNadpis.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TextBoxTitle
        '
        Me.TextBoxTitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxTitle.Location = New System.Drawing.Point(214, 271)
        Me.TextBoxTitle.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxTitle.Name = "TextBoxTitle"
        Me.TextBoxTitle.ReadOnly = True
        Me.TextBoxTitle.Size = New System.Drawing.Size(474, 30)
        Me.TextBoxTitle.TabIndex = 21
        '
        'TextBoxDescription
        '
        Me.TextBoxDescription.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxDescription.Location = New System.Drawing.Point(214, 311)
        Me.TextBoxDescription.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxDescription.Multiline = True
        Me.TextBoxDescription.Name = "TextBoxDescription"
        Me.TextBoxDescription.ReadOnly = True
        Me.TextBoxDescription.Size = New System.Drawing.Size(474, 62)
        Me.TextBoxDescription.TabIndex = 22
        '
        'TextBoxCompany
        '
        Me.TextBoxCompany.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxCompany.Location = New System.Drawing.Point(214, 389)
        Me.TextBoxCompany.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxCompany.Name = "TextBoxCompany"
        Me.TextBoxCompany.ReadOnly = True
        Me.TextBoxCompany.Size = New System.Drawing.Size(474, 30)
        Me.TextBoxCompany.TabIndex = 23
        '
        'TextBoxCopyright
        '
        Me.TextBoxCopyright.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxCopyright.Location = New System.Drawing.Point(214, 471)
        Me.TextBoxCopyright.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxCopyright.Name = "TextBoxCopyright"
        Me.TextBoxCopyright.ReadOnly = True
        Me.TextBoxCopyright.Size = New System.Drawing.Size(474, 30)
        Me.TextBoxCopyright.TabIndex = 24
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label1.Location = New System.Drawing.Point(144, 277)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(55, 25)
        Me.Label1.TabIndex = 25
        Me.Label1.Text = "Title:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label4.Location = New System.Drawing.Point(81, 320)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(115, 25)
        Me.Label4.TabIndex = 26
        Me.Label4.Text = "Description:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label8.Location = New System.Drawing.Point(96, 394)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(103, 25)
        Me.Label8.TabIndex = 27
        Me.Label8.Text = "Company:"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label11.Location = New System.Drawing.Point(98, 475)
        Me.Label11.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(102, 25)
        Me.Label11.TabIndex = 28
        Me.Label11.Text = "Copyright:"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label12.Location = New System.Drawing.Point(768, 317)
        Me.Label12.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(127, 25)
        Me.Label12.TabIndex = 30
        Me.Label12.Text = "Verze revize:"
        '
        'TblVerzeDatTableAdapter
        '
        Me.TblVerzeDatTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.tblProtokolZmenTableAdapter = Nothing
        Me.TableAdapterManager.tblPSCTableAdapter = Nothing
        Me.TableAdapterManager.tblStatistikaSumaTableAdapter = Nothing
        Me.TableAdapterManager.tblStatistikaTableAdapter = Nothing
        Me.TableAdapterManager.tblTrzbyPrehledTableAdapter = Nothing
        Me.TableAdapterManager.tblUbytovaciKapacitaTableAdapter = Nothing
        Me.TableAdapterManager.tblUbytovaciKnihaKontrolaTableAdapter = Nothing
        Me.TableAdapterManager.tblUbytovaciKnihaTableAdapter = Nothing
        Me.TableAdapterManager.tblVerzeDatTableAdapter = Me.TblVerzeDatTableAdapter
        Me.TableAdapterManager.tblZakaznikTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label13.Location = New System.Drawing.Point(56, 529)
        Me.Label13.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(144, 25)
        Me.Label13.TabIndex = 31
        Me.Label13.Text = "Cesta k datům:"
        '
        'TextBoxCestaKDatum
        '
        Me.TextBoxCestaKDatum.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxCestaKDatum.Location = New System.Drawing.Point(214, 525)
        Me.TextBoxCestaKDatum.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxCestaKDatum.Name = "TextBoxCestaKDatum"
        Me.TextBoxCestaKDatum.ReadOnly = True
        Me.TextBoxCestaKDatum.Size = New System.Drawing.Size(722, 30)
        Me.TextBoxCestaKDatum.TabIndex = 32
        '
        'TextBoxPracovniOblast
        '
        Me.TextBoxPracovniOblast.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxPracovniOblast.Location = New System.Drawing.Point(214, 565)
        Me.TextBoxPracovniOblast.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxPracovniOblast.Name = "TextBoxPracovniOblast"
        Me.TextBoxPracovniOblast.ReadOnly = True
        Me.TextBoxPracovniOblast.Size = New System.Drawing.Size(253, 30)
        Me.TextBoxPracovniOblast.TabIndex = 34
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label14.Location = New System.Drawing.Point(44, 571)
        Me.Label14.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(151, 25)
        Me.Label14.TabIndex = 35
        Me.Label14.Text = "Pracovní oblast:"
        '
        'LogoPictureBox2
        '
        Me.LogoPictureBox2.Image = CType(resources.GetObject("LogoPictureBox2.Image"), System.Drawing.Image)
        Me.LogoPictureBox2.Location = New System.Drawing.Point(999, 111)
        Me.LogoPictureBox2.Name = "LogoPictureBox2"
        Me.LogoPictureBox2.Size = New System.Drawing.Size(222, 129)
        Me.LogoPictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.LogoPictureBox2.TabIndex = 37
        Me.LogoPictureBox2.TabStop = False
        Me.LogoPictureBox2.Tag = "NoScale"
        '
        'TextBoxVerzePublikovani
        '
        Me.TextBoxVerzePublikovani.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxVerzePublikovani.Location = New System.Drawing.Point(914, 351)
        Me.TextBoxVerzePublikovani.Name = "TextBoxVerzePublikovani"
        Me.TextBoxVerzePublikovani.ReadOnly = True
        Me.TextBoxVerzePublikovani.Size = New System.Drawing.Size(344, 30)
        Me.TextBoxVerzePublikovani.TabIndex = 38
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label9.Location = New System.Drawing.Point(724, 354)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(173, 25)
        Me.Label9.TabIndex = 39
        Me.Label9.Text = "Verze publikování:"
        '
        'OProgramu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(1336, 789)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.TextBoxVerzePublikovani)
        Me.Controls.Add(Me.LogoPictureBox2)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.TextBoxPracovniOblast)
        Me.Controls.Add(Me.TextBoxCestaKDatum)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TextBoxCopyright)
        Me.Controls.Add(Me.TextBoxCompany)
        Me.Controls.Add(Me.TextBoxDescription)
        Me.Controls.Add(Me.TextBoxTitle)
        Me.Controls.Add(Me.TextBoxNadpis)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.TextBoxFileVersion)
        Me.Controls.Add(Me.TextBoxAssemblyVersion)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(RevizeDatLabel)
        Me.Controls.Add(Me.RevizeDatTextBox)
        Me.Controls.Add(VerzeDatLabel)
        Me.Controls.Add(Me.VerzeDatTextBox)
        Me.Controls.Add(Me.TextBoxProduct)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(Me.TblVerzeDatBindingNavigator)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "OProgramu"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "O programu"
        CType(Me.TblVerzeDatBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblVerzeDatBindingNavigator.ResumeLayout(False)
        Me.TblVerzeDatBindingNavigator.PerformLayout()
        CType(Me.TblVerzeDatBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LogoPictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ButtonKonec As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents TextBoxProduct As System.Windows.Forms.TextBox
    Friend WithEvents DataPenzionDataSet As WindowsApplication1.DataPenzionDataSet
    Friend WithEvents TblVerzeDatBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TblVerzeDatTableAdapter As WindowsApplication1.DataPenzionDataSetTableAdapters.tblVerzeDatTableAdapter
    Friend WithEvents TableAdapterManager As WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager
    Friend WithEvents TblVerzeDatBindingNavigator As System.Windows.Forms.BindingNavigator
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
    Friend WithEvents TblVerzeDatBindingNavigatorSaveItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents VerzeDatTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RevizeDatTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents TextBoxAssemblyVersion As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxFileVersion As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents TextBoxNadpis As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxTitle As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxDescription As System.Windows.Forms.TextBox
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents BackgroundWorker2 As System.ComponentModel.BackgroundWorker
    Friend WithEvents BackgroundWorker3 As System.ComponentModel.BackgroundWorker
    Friend WithEvents BackgroundWorker4 As System.ComponentModel.BackgroundWorker
    Friend WithEvents BackgroundWorker5 As System.ComponentModel.BackgroundWorker
    Friend WithEvents BackgroundWorker6 As System.ComponentModel.BackgroundWorker
    Friend WithEvents BackgroundWorker7 As System.ComponentModel.BackgroundWorker
    Friend WithEvents TextBoxCompany As System.Windows.Forms.TextBox
    Friend WithEvents BackgroundWorker8 As System.ComponentModel.BackgroundWorker
    Friend WithEvents BackgroundWorker9 As System.ComponentModel.BackgroundWorker
    Friend WithEvents TextBoxCopyright As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents TextBoxCestaKDatum As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxPracovniOblast As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents LogoPictureBox2 As PictureBox
    Friend WithEvents TextBoxVerzePublikovani As TextBox
    Friend WithEvents Label9 As Label
End Class
