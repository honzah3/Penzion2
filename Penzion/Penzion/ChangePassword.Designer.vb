<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ChangePassword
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
        Dim PrijmeniLabel As System.Windows.Forms.Label
        Dim JmenoLabel As System.Windows.Forms.Label
        Dim LoginLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ChangePassword))
        Me.OK_Button = New System.Windows.Forms.Button()
        Me.Cancel_Button = New System.Windows.Forms.Button()
        Me.DataPenzionDataSet = New WindowsApplication1.DataPenzionDataSet()
        Me.TblAdminBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TblAdminTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblAdminTableAdapter()
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TextBoxPuvodniHeslo = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TextBoxNoveHeslo1 = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TextBoxNoveHeslo2 = New System.Windows.Forms.TextBox()
        PrijmeniLabel = New System.Windows.Forms.Label()
        JmenoLabel = New System.Windows.Forms.Label()
        LoginLabel = New System.Windows.Forms.Label()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblAdminBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblAdminBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblAdminBindingNavigator.SuspendLayout()
        Me.SuspendLayout()
        '
        'PrijmeniLabel
        '
        PrijmeniLabel.AutoSize = True
        PrijmeniLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        PrijmeniLabel.Location = New System.Drawing.Point(98, 38)
        PrijmeniLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        PrijmeniLabel.Name = "PrijmeniLabel"
        PrijmeniLabel.Size = New System.Drawing.Size(87, 25)
        PrijmeniLabel.TabIndex = 2
        PrijmeniLabel.Text = "Příjmení:"
        '
        'JmenoLabel
        '
        JmenoLabel.AutoSize = True
        JmenoLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        JmenoLabel.Location = New System.Drawing.Point(468, 38)
        JmenoLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        JmenoLabel.Name = "JmenoLabel"
        JmenoLabel.Size = New System.Drawing.Size(78, 25)
        JmenoLabel.TabIndex = 4
        JmenoLabel.Text = "Jméno:"
        '
        'LoginLabel
        '
        LoginLabel.AutoSize = True
        LoginLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        LoginLabel.Location = New System.Drawing.Point(136, 109)
        LoginLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        LoginLabel.Name = "LoginLabel"
        LoginLabel.Size = New System.Drawing.Size(181, 25)
        LoginLabel.TabIndex = 6
        LoginLabel.Text = "Přihlašovací jméno:"
        '
        'OK_Button
        '
        Me.OK_Button.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.OK_Button.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.OK_Button.Location = New System.Drawing.Point(184, 380)
        Me.OK_Button.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.OK_Button.Name = "OK_Button"
        Me.OK_Button.Size = New System.Drawing.Size(188, 100)
        Me.OK_Button.TabIndex = 0
        Me.OK_Button.Text = "OK"
        Me.OK_Button.UseVisualStyleBackColor = False
        '
        'Cancel_Button
        '
        Me.Cancel_Button.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Cancel_Button.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Cancel_Button.Location = New System.Drawing.Point(448, 380)
        Me.Cancel_Button.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Cancel_Button.Name = "Cancel_Button"
        Me.Cancel_Button.Size = New System.Drawing.Size(188, 100)
        Me.Cancel_Button.TabIndex = 1
        Me.Cancel_Button.Text = "Cancel"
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
        Me.TblAdminBindingNavigator.Size = New System.Drawing.Size(756, 32)
        Me.TblAdminBindingNavigator.TabIndex = 1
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
        'PrijmeniTextBox
        '
        Me.PrijmeniTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblAdminBindingSource, "Prijmeni", True))
        Me.PrijmeniTextBox.Enabled = False
        Me.PrijmeniTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.PrijmeniTextBox.Location = New System.Drawing.Point(189, 34)
        Me.PrijmeniTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.PrijmeniTextBox.Name = "PrijmeniTextBox"
        Me.PrijmeniTextBox.Size = New System.Drawing.Size(248, 30)
        Me.PrijmeniTextBox.TabIndex = 3
        '
        'JmenoTextBox
        '
        Me.JmenoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblAdminBindingSource, "Jmeno", True))
        Me.JmenoTextBox.Enabled = False
        Me.JmenoTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.JmenoTextBox.Location = New System.Drawing.Point(554, 34)
        Me.JmenoTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.JmenoTextBox.Name = "JmenoTextBox"
        Me.JmenoTextBox.Size = New System.Drawing.Size(148, 30)
        Me.JmenoTextBox.TabIndex = 5
        '
        'LoginTextBox
        '
        Me.LoginTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblAdminBindingSource, "Login", True))
        Me.LoginTextBox.Enabled = False
        Me.LoginTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.LoginTextBox.Location = New System.Drawing.Point(328, 105)
        Me.LoginTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.LoginTextBox.Name = "LoginTextBox"
        Me.LoginTextBox.Size = New System.Drawing.Size(248, 30)
        Me.LoginTextBox.TabIndex = 7
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label1.Location = New System.Drawing.Point(230, 183)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(141, 25)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "Původní heslo:"
        '
        'TextBoxPuvodniHeslo
        '
        Me.TextBoxPuvodniHeslo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxPuvodniHeslo.Location = New System.Drawing.Point(381, 178)
        Me.TextBoxPuvodniHeslo.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxPuvodniHeslo.Name = "TextBoxPuvodniHeslo"
        Me.TextBoxPuvodniHeslo.Size = New System.Drawing.Size(196, 30)
        Me.TextBoxPuvodniHeslo.TabIndex = 9
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label2.Location = New System.Drawing.Point(254, 232)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(116, 25)
        Me.Label2.TabIndex = 10
        Me.Label2.Text = "Nové heslo:"
        '
        'TextBoxNoveHeslo1
        '
        Me.TextBoxNoveHeslo1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxNoveHeslo1.Location = New System.Drawing.Point(381, 228)
        Me.TextBoxNoveHeslo1.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxNoveHeslo1.Name = "TextBoxNoveHeslo1"
        Me.TextBoxNoveHeslo1.Size = New System.Drawing.Size(196, 30)
        Me.TextBoxNoveHeslo1.TabIndex = 11
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label3.Location = New System.Drawing.Point(132, 278)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(235, 25)
        Me.Label3.TabIndex = 12
        Me.Label3.Text = "Opakování nového hesla:"
        '
        'TextBoxNoveHeslo2
        '
        Me.TextBoxNoveHeslo2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxNoveHeslo2.Location = New System.Drawing.Point(381, 274)
        Me.TextBoxNoveHeslo2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TextBoxNoveHeslo2.Name = "TextBoxNoveHeslo2"
        Me.TextBoxNoveHeslo2.Size = New System.Drawing.Size(196, 30)
        Me.TextBoxNoveHeslo2.TabIndex = 13
        '
        'ChangePassword
        '
        Me.AcceptButton = Me.OK_Button
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.Cancel_Button
        Me.ClientSize = New System.Drawing.Size(832, 526)
        Me.ControlBox = False
        Me.Controls.Add(Me.OK_Button)
        Me.Controls.Add(Me.Cancel_Button)
        Me.Controls.Add(Me.TextBoxNoveHeslo2)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.TextBoxNoveHeslo1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.TextBoxPuvodniHeslo)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(LoginLabel)
        Me.Controls.Add(Me.LoginTextBox)
        Me.Controls.Add(JmenoLabel)
        Me.Controls.Add(Me.JmenoTextBox)
        Me.Controls.Add(PrijmeniLabel)
        Me.Controls.Add(Me.PrijmeniTextBox)
        Me.Controls.Add(Me.TblAdminBindingNavigator)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "ChangePassword"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Změna hesla"
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblAdminBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblAdminBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblAdminBindingNavigator.ResumeLayout(False)
        Me.TblAdminBindingNavigator.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents OK_Button As System.Windows.Forms.Button
    Friend WithEvents Cancel_Button As System.Windows.Forms.Button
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
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents TextBoxPuvodniHeslo As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents TextBoxNoveHeslo1 As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents TextBoxNoveHeslo2 As System.Windows.Forms.TextBox

End Class
