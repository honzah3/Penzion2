<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UsersRights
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
        Dim CenikyLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UsersRights))
        Me.TextBoxLogin = New System.Windows.Forms.TextBox()
        Me.TextBoxAdministrator = New System.Windows.Forms.TextBox()
        Me.TextBoxZakaznik = New System.Windows.Forms.TextBox()
        Me.TextBoxObjednavka = New System.Windows.Forms.TextBox()
        Me.TextBoxCiselniky = New System.Windows.Forms.TextBox()
        Me.TextBoxIdentifikace = New System.Windows.Forms.TextBox()
        Me.TextBoxZalohovani = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.TblAdminBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.TblAdminBindingSource = New System.Windows.Forms.BindingSource(Me.components)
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
        Me.TblAdminBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.TextBoxCeniky = New System.Windows.Forms.TextBox()
        Me.ButtonKonec = New System.Windows.Forms.Button()
        Me.TextBoxSluzby = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TblAdminTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblAdminTableAdapter()
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
        Me.TextBoxPrepinace = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.TextBoxLogy = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.TextBoxSV = New System.Windows.Forms.TextBox()
        Me.TextBoxUK = New System.Windows.Forms.TextBox()
        Me.TextBoxTrzby = New System.Windows.Forms.TextBox()
        Me.TextBoxKontrolaDatCelkova = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.RegPravaBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.RegPravaTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.regPravaTableAdapter()
        Me.TextBoxLite = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        CenikyLabel = New System.Windows.Forms.Label()
        CType(Me.TblAdminBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblAdminBindingNavigator.SuspendLayout()
        CType(Me.TblAdminBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RegPravaBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CenikyLabel
        '
        CenikyLabel.AutoSize = True
        CenikyLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        CenikyLabel.Location = New System.Drawing.Point(456, 215)
        CenikyLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        CenikyLabel.Name = "CenikyLabel"
        CenikyLabel.Size = New System.Drawing.Size(79, 25)
        CenikyLabel.TabIndex = 11
        CenikyLabel.Text = "Ceniky:"
        '
        'TextBoxLogin
        '
        Me.TextBoxLogin.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.TextBoxLogin.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxLogin.ForeColor = System.Drawing.Color.Maroon
        Me.TextBoxLogin.Location = New System.Drawing.Point(429, 75)
        Me.TextBoxLogin.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxLogin.Name = "TextBoxLogin"
        Me.TextBoxLogin.ReadOnly = True
        Me.TextBoxLogin.Size = New System.Drawing.Size(456, 35)
        Me.TextBoxLogin.TabIndex = 2
        Me.TextBoxLogin.Tag = "NoScale"
        '
        'TextBoxAdministrator
        '
        Me.TextBoxAdministrator.BackColor = System.Drawing.Color.White
        Me.TextBoxAdministrator.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxAdministrator.ForeColor = System.Drawing.Color.Black
        Me.TextBoxAdministrator.Location = New System.Drawing.Point(222, 168)
        Me.TextBoxAdministrator.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxAdministrator.Name = "TextBoxAdministrator"
        Me.TextBoxAdministrator.ReadOnly = True
        Me.TextBoxAdministrator.Size = New System.Drawing.Size(148, 30)
        Me.TextBoxAdministrator.TabIndex = 4
        '
        'TextBoxZakaznik
        '
        Me.TextBoxZakaznik.BackColor = System.Drawing.Color.White
        Me.TextBoxZakaznik.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxZakaznik.ForeColor = System.Drawing.Color.Black
        Me.TextBoxZakaznik.Location = New System.Drawing.Point(222, 208)
        Me.TextBoxZakaznik.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxZakaznik.Name = "TextBoxZakaznik"
        Me.TextBoxZakaznik.ReadOnly = True
        Me.TextBoxZakaznik.Size = New System.Drawing.Size(148, 30)
        Me.TextBoxZakaznik.TabIndex = 6
        '
        'TextBoxObjednavka
        '
        Me.TextBoxObjednavka.BackColor = System.Drawing.Color.White
        Me.TextBoxObjednavka.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxObjednavka.ForeColor = System.Drawing.Color.Black
        Me.TextBoxObjednavka.Location = New System.Drawing.Point(222, 251)
        Me.TextBoxObjednavka.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxObjednavka.Name = "TextBoxObjednavka"
        Me.TextBoxObjednavka.ReadOnly = True
        Me.TextBoxObjednavka.Size = New System.Drawing.Size(148, 30)
        Me.TextBoxObjednavka.TabIndex = 8
        '
        'TextBoxCiselniky
        '
        Me.TextBoxCiselniky.BackColor = System.Drawing.Color.White
        Me.TextBoxCiselniky.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxCiselniky.ForeColor = System.Drawing.Color.Black
        Me.TextBoxCiselniky.Location = New System.Drawing.Point(538, 332)
        Me.TextBoxCiselniky.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxCiselniky.Name = "TextBoxCiselniky"
        Me.TextBoxCiselniky.ReadOnly = True
        Me.TextBoxCiselniky.Size = New System.Drawing.Size(148, 30)
        Me.TextBoxCiselniky.TabIndex = 10
        '
        'TextBoxIdentifikace
        '
        Me.TextBoxIdentifikace.BackColor = System.Drawing.Color.White
        Me.TextBoxIdentifikace.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxIdentifikace.ForeColor = System.Drawing.Color.Black
        Me.TextBoxIdentifikace.Location = New System.Drawing.Point(538, 251)
        Me.TextBoxIdentifikace.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxIdentifikace.Name = "TextBoxIdentifikace"
        Me.TextBoxIdentifikace.ReadOnly = True
        Me.TextBoxIdentifikace.Size = New System.Drawing.Size(148, 30)
        Me.TextBoxIdentifikace.TabIndex = 14
        '
        'TextBoxZalohovani
        '
        Me.TextBoxZalohovani.BackColor = System.Drawing.Color.White
        Me.TextBoxZalohovani.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxZalohovani.ForeColor = System.Drawing.Color.Black
        Me.TextBoxZalohovani.Location = New System.Drawing.Point(538, 292)
        Me.TextBoxZalohovani.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxZalohovani.Name = "TextBoxZalohovani"
        Me.TextBoxZalohovani.ReadOnly = True
        Me.TextBoxZalohovani.Size = New System.Drawing.Size(148, 30)
        Me.TextBoxZalohovani.TabIndex = 16
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label1.Location = New System.Drawing.Point(208, 80)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(200, 25)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Přihlášený uživatel:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label2.Location = New System.Drawing.Point(81, 172)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(131, 25)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Administrace:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label3.Location = New System.Drawing.Point(112, 215)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(101, 25)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Zákazníci:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label4.Location = New System.Drawing.Point(88, 255)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(123, 25)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Objednávky:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label5.Location = New System.Drawing.Point(436, 337)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(97, 25)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "Číselníky:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label7.Location = New System.Drawing.Point(411, 257)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(116, 25)
        Me.Label7.TabIndex = 13
        Me.Label7.Text = "Identifikace:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label8.Location = New System.Drawing.Point(417, 297)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(114, 25)
        Me.Label8.TabIndex = 15
        Me.Label8.Text = "Zálohování:"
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
        Me.TblAdminBindingNavigator.Size = New System.Drawing.Size(1232, 32)
        Me.TblAdminBindingNavigator.TabIndex = 16
        Me.TblAdminBindingNavigator.Text = "BindingNavigator1"
        Me.TblAdminBindingNavigator.Visible = False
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
        'TblAdminBindingSource
        '
        Me.TblAdminBindingSource.DataMember = "tblAdmin"
        Me.TblAdminBindingSource.DataSource = Me.DataPenzionDataSet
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
        'TblAdminBindingNavigatorSaveItem
        '
        Me.TblAdminBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TblAdminBindingNavigatorSaveItem.Image = CType(resources.GetObject("TblAdminBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TblAdminBindingNavigatorSaveItem.Name = "TblAdminBindingNavigatorSaveItem"
        Me.TblAdminBindingNavigatorSaveItem.Size = New System.Drawing.Size(34, 27)
        Me.TblAdminBindingNavigatorSaveItem.Text = "Save Data"
        '
        'TextBoxCeniky
        '
        Me.TextBoxCeniky.BackColor = System.Drawing.Color.White
        Me.TextBoxCeniky.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblAdminBindingSource, "Ceniky", True))
        Me.TextBoxCeniky.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxCeniky.ForeColor = System.Drawing.Color.Black
        Me.TextBoxCeniky.Location = New System.Drawing.Point(538, 211)
        Me.TextBoxCeniky.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxCeniky.Name = "TextBoxCeniky"
        Me.TextBoxCeniky.ReadOnly = True
        Me.TextBoxCeniky.Size = New System.Drawing.Size(148, 30)
        Me.TextBoxCeniky.TabIndex = 12
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(538, 458)
        Me.ButtonKonec.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(172, 92)
        Me.ButtonKonec.TabIndex = 17
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'TextBoxSluzby
        '
        Me.TextBoxSluzby.BackColor = System.Drawing.Color.White
        Me.TextBoxSluzby.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxSluzby.Location = New System.Drawing.Point(538, 168)
        Me.TextBoxSluzby.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxSluzby.Name = "TextBoxSluzby"
        Me.TextBoxSluzby.ReadOnly = True
        Me.TextBoxSluzby.Size = New System.Drawing.Size(148, 30)
        Me.TextBoxSluzby.TabIndex = 18
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label6.Location = New System.Drawing.Point(453, 174)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(78, 25)
        Me.Label6.TabIndex = 19
        Me.Label6.Text = "Služby:"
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
        Me.TableAdapterManager.regPravaTableAdapter = Nothing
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
        'TextBoxPrepinace
        '
        Me.TextBoxPrepinace.BackColor = System.Drawing.Color.White
        Me.TextBoxPrepinace.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxPrepinace.ForeColor = System.Drawing.Color.Black
        Me.TextBoxPrepinace.Location = New System.Drawing.Point(538, 377)
        Me.TextBoxPrepinace.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxPrepinace.Name = "TextBoxPrepinace"
        Me.TextBoxPrepinace.ReadOnly = True
        Me.TextBoxPrepinace.Size = New System.Drawing.Size(148, 30)
        Me.TextBoxPrepinace.TabIndex = 20
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label9.Location = New System.Drawing.Point(424, 382)
        Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(106, 25)
        Me.Label9.TabIndex = 21
        Me.Label9.Text = "Přepínače:"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label10.Location = New System.Drawing.Point(789, 297)
        Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(131, 25)
        Me.Label10.TabIndex = 29
        Me.Label10.Text = "Záznam logů:"
        '
        'TextBoxLogy
        '
        Me.TextBoxLogy.BackColor = System.Drawing.Color.White
        Me.TextBoxLogy.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxLogy.ForeColor = System.Drawing.Color.Black
        Me.TextBoxLogy.Location = New System.Drawing.Point(926, 292)
        Me.TextBoxLogy.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxLogy.Name = "TextBoxLogy"
        Me.TextBoxLogy.ReadOnly = True
        Me.TextBoxLogy.Size = New System.Drawing.Size(148, 30)
        Me.TextBoxLogy.TabIndex = 28
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label11.Location = New System.Drawing.Point(756, 215)
        Me.Label11.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(161, 25)
        Me.Label11.TabIndex = 26
        Me.Label11.Text = "Statistický výkaz."
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label12.Location = New System.Drawing.Point(760, 174)
        Me.Label12.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(156, 25)
        Me.Label12.TabIndex = 24
        Me.Label12.Text = "Ubytovací kniha:"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label13.Location = New System.Drawing.Point(854, 255)
        Me.Label13.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(68, 25)
        Me.Label13.TabIndex = 22
        Me.Label13.Text = "Tržby:"
        '
        'TextBoxSV
        '
        Me.TextBoxSV.BackColor = System.Drawing.Color.White
        Me.TextBoxSV.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxSV.ForeColor = System.Drawing.Color.Black
        Me.TextBoxSV.Location = New System.Drawing.Point(926, 211)
        Me.TextBoxSV.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxSV.Name = "TextBoxSV"
        Me.TextBoxSV.ReadOnly = True
        Me.TextBoxSV.Size = New System.Drawing.Size(148, 30)
        Me.TextBoxSV.TabIndex = 27
        '
        'TextBoxUK
        '
        Me.TextBoxUK.BackColor = System.Drawing.Color.White
        Me.TextBoxUK.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxUK.ForeColor = System.Drawing.Color.Black
        Me.TextBoxUK.Location = New System.Drawing.Point(926, 169)
        Me.TextBoxUK.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxUK.Name = "TextBoxUK"
        Me.TextBoxUK.ReadOnly = True
        Me.TextBoxUK.Size = New System.Drawing.Size(148, 30)
        Me.TextBoxUK.TabIndex = 25
        '
        'TextBoxTrzby
        '
        Me.TextBoxTrzby.BackColor = System.Drawing.Color.White
        Me.TextBoxTrzby.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxTrzby.ForeColor = System.Drawing.Color.Black
        Me.TextBoxTrzby.Location = New System.Drawing.Point(926, 251)
        Me.TextBoxTrzby.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxTrzby.Name = "TextBoxTrzby"
        Me.TextBoxTrzby.ReadOnly = True
        Me.TextBoxTrzby.Size = New System.Drawing.Size(148, 30)
        Me.TextBoxTrzby.TabIndex = 23
        '
        'TextBoxKontrolaDatCelkova
        '
        Me.TextBoxKontrolaDatCelkova.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxKontrolaDatCelkova.Location = New System.Drawing.Point(926, 332)
        Me.TextBoxKontrolaDatCelkova.Name = "TextBoxKontrolaDatCelkova"
        Me.TextBoxKontrolaDatCelkova.Size = New System.Drawing.Size(148, 30)
        Me.TextBoxKontrolaDatCelkova.TabIndex = 30
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label14.Location = New System.Drawing.Point(798, 337)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(123, 25)
        Me.Label14.TabIndex = 31
        Me.Label14.Text = "Kontrola dat:"
        '
        'RegPravaBindingSource
        '
        Me.RegPravaBindingSource.DataMember = "regPrava"
        Me.RegPravaBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'RegPravaTableAdapter
        '
        Me.RegPravaTableAdapter.ClearBeforeFill = True
        '
        'TextBoxLite
        '
        Me.TextBoxLite.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxLite.Location = New System.Drawing.Point(222, 332)
        Me.TextBoxLite.Name = "TextBoxLite"
        Me.TextBoxLite.Size = New System.Drawing.Size(148, 30)
        Me.TextBoxLite.TabIndex = 32
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label15.Location = New System.Drawing.Point(50, 312)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(161, 50)
        Me.Label15.TabIndex = 33
        Me.Label15.Text = "Odlehčená verze" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "programu:"
        '
        'UsersRights
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(1232, 586)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.TextBoxLite)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.TextBoxKontrolaDatCelkova)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.TextBoxLogy)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.TextBoxSV)
        Me.Controls.Add(Me.TextBoxUK)
        Me.Controls.Add(Me.TextBoxTrzby)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.TextBoxPrepinace)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.TextBoxSluzby)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(CenikyLabel)
        Me.Controls.Add(Me.TextBoxCeniky)
        Me.Controls.Add(Me.TblAdminBindingNavigator)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TextBoxZalohovani)
        Me.Controls.Add(Me.TextBoxIdentifikace)
        Me.Controls.Add(Me.TextBoxCiselniky)
        Me.Controls.Add(Me.TextBoxObjednavka)
        Me.Controls.Add(Me.TextBoxZakaznik)
        Me.Controls.Add(Me.TextBoxAdministrator)
        Me.Controls.Add(Me.TextBoxLogin)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "UsersRights"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Moje uživatelská práva"
        CType(Me.TblAdminBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblAdminBindingNavigator.ResumeLayout(False)
        Me.TblAdminBindingNavigator.PerformLayout()
        CType(Me.TblAdminBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RegPravaBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TextBoxLogin As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxAdministrator As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxZakaznik As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxObjednavka As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxCiselniky As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxIdentifikace As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxZalohovani As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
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
    Friend WithEvents TextBoxCeniky As System.Windows.Forms.TextBox
    Friend WithEvents ButtonKonec As System.Windows.Forms.Button
    Friend WithEvents TextBoxSluzby As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents TextBoxPrepinace As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents TextBoxLogy As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents TextBoxSV As TextBox
    Friend WithEvents TextBoxUK As TextBox
    Friend WithEvents TextBoxTrzby As TextBox
    Friend WithEvents TextBoxKontrolaDatCelkova As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents RegPravaBindingSource As BindingSource
    Friend WithEvents RegPravaTableAdapter As DataPenzionDataSetTableAdapters.regPravaTableAdapter
    Friend WithEvents TextBoxLite As TextBox
    Friend WithEvents Label15 As Label
End Class
