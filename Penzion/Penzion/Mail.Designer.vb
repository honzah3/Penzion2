<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Mail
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Mail))
        Me.TextBoxOd = New System.Windows.Forms.TextBox()
        Me.TextBoxKomu = New System.Windows.Forms.TextBox()
        Me.TextBoxText = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TextBoxPredmet = New System.Windows.Forms.TextBox()
        Me.ButtonOdeslat = New System.Windows.Forms.Button()
        Me.ButtonKonec = New System.Windows.Forms.Button()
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
        Me.CheckBoxHonza = New System.Windows.Forms.CheckBox()
        Me.CheckBoxInfo = New System.Windows.Forms.CheckBox()
        Me.TblObjednavkaTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblObjednavkaTableAdapter()
        Me.TableAdapterManager = New WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager()
        Me.TblMailBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TblMailTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblMailTableAdapter()
        Me.ComboBoxOd = New System.Windows.Forms.ComboBox()
        Me.TblMailSMTPBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TblMailSMTPTableAdapter = New WindowsApplication1.DataPenzionDataSetTableAdapters.tblMailSMTPTableAdapter()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        CType(Me.TblObjednavkaBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TblObjednavkaBindingNavigator.SuspendLayout()
        CType(Me.TblObjednavkaBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblMailBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblMailSMTPBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TextBoxOd
        '
        Me.TextBoxOd.BackColor = System.Drawing.SystemColors.Window
        Me.TextBoxOd.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxOd.Location = New System.Drawing.Point(174, 128)
        Me.TextBoxOd.Name = "TextBoxOd"
        Me.TextBoxOd.ReadOnly = True
        Me.TextBoxOd.Size = New System.Drawing.Size(720, 30)
        Me.TextBoxOd.TabIndex = 0
        '
        'TextBoxKomu
        '
        Me.TextBoxKomu.BackColor = System.Drawing.SystemColors.Window
        Me.TextBoxKomu.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxKomu.Location = New System.Drawing.Point(174, 169)
        Me.TextBoxKomu.Name = "TextBoxKomu"
        Me.TextBoxKomu.Size = New System.Drawing.Size(720, 30)
        Me.TextBoxKomu.TabIndex = 1
        '
        'TextBoxText
        '
        Me.TextBoxText.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxText.Location = New System.Drawing.Point(174, 260)
        Me.TextBoxText.Multiline = True
        Me.TextBoxText.Name = "TextBoxText"
        Me.TextBoxText.Size = New System.Drawing.Size(720, 273)
        Me.TextBoxText.TabIndex = 2
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label1.Location = New System.Drawing.Point(114, 132)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(45, 25)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Od:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label2.Location = New System.Drawing.Point(90, 174)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(70, 25)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Komu:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label3.Location = New System.Drawing.Point(102, 260)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(57, 25)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Text:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label4.Location = New System.Drawing.Point(64, 218)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(91, 25)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Předmět:"
        '
        'TextBoxPredmet
        '
        Me.TextBoxPredmet.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TextBoxPredmet.Location = New System.Drawing.Point(174, 214)
        Me.TextBoxPredmet.Name = "TextBoxPredmet"
        Me.TextBoxPredmet.Size = New System.Drawing.Size(720, 30)
        Me.TextBoxPredmet.TabIndex = 6
        '
        'ButtonOdeslat
        '
        Me.ButtonOdeslat.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonOdeslat.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonOdeslat.Location = New System.Drawing.Point(286, 626)
        Me.ButtonOdeslat.Name = "ButtonOdeslat"
        Me.ButtonOdeslat.Size = New System.Drawing.Size(166, 80)
        Me.ButtonOdeslat.TabIndex = 8
        Me.ButtonOdeslat.Text = "Odeslat (F10)"
        Me.ButtonOdeslat.UseVisualStyleBackColor = False
        '
        'ButtonKonec
        '
        Me.ButtonKonec.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ButtonKonec.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonKonec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ButtonKonec.Location = New System.Drawing.Point(556, 626)
        Me.ButtonKonec.Name = "ButtonKonec"
        Me.ButtonKonec.Size = New System.Drawing.Size(166, 80)
        Me.ButtonKonec.TabIndex = 9
        Me.ButtonKonec.Text = "Konec (ESC)"
        Me.ButtonKonec.UseVisualStyleBackColor = False
        '
        'TblObjednavkaBindingNavigator
        '
        Me.TblObjednavkaBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.TblObjednavkaBindingNavigator.BindingSource = Me.TblObjednavkaBindingSource
        Me.TblObjednavkaBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TblObjednavkaBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.TblObjednavkaBindingNavigator.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.TblObjednavkaBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.TblObjednavkaBindingNavigatorSaveItem})
        Me.TblObjednavkaBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TblObjednavkaBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TblObjednavkaBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TblObjednavkaBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TblObjednavkaBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TblObjednavkaBindingNavigator.Name = "TblObjednavkaBindingNavigator"
        Me.TblObjednavkaBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.TblObjednavkaBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TblObjednavkaBindingNavigator.Size = New System.Drawing.Size(1006, 32)
        Me.TblObjednavkaBindingNavigator.TabIndex = 10
        Me.TblObjednavkaBindingNavigator.Text = "BindingNavigator1"
        Me.TblObjednavkaBindingNavigator.Visible = False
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
        Me.BindingNavigatorPositionItem.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(50, 31)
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
        'TblObjednavkaBindingNavigatorSaveItem
        '
        Me.TblObjednavkaBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TblObjednavkaBindingNavigatorSaveItem.Image = CType(resources.GetObject("TblObjednavkaBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TblObjednavkaBindingNavigatorSaveItem.Name = "TblObjednavkaBindingNavigatorSaveItem"
        Me.TblObjednavkaBindingNavigatorSaveItem.Size = New System.Drawing.Size(34, 27)
        Me.TblObjednavkaBindingNavigatorSaveItem.Text = "Uložit data"
        '
        'CheckBoxHonza
        '
        Me.CheckBoxHonza.AutoSize = True
        Me.CheckBoxHonza.Checked = True
        Me.CheckBoxHonza.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckBoxHonza.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CheckBoxHonza.Location = New System.Drawing.Point(141, 565)
        Me.CheckBoxHonza.Name = "CheckBoxHonza"
        Me.CheckBoxHonza.Size = New System.Drawing.Size(314, 29)
        Me.CheckBoxHonza.TabIndex = 11
        Me.CheckBoxHonza.Text = "poslat kopii na hirschj@volny.cz"
        Me.CheckBoxHonza.UseVisualStyleBackColor = True
        '
        'CheckBoxInfo
        '
        Me.CheckBoxInfo.AutoSize = True
        Me.CheckBoxInfo.Checked = True
        Me.CheckBoxInfo.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckBoxInfo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.CheckBoxInfo.Location = New System.Drawing.Point(556, 565)
        Me.CheckBoxInfo.Name = "CheckBoxInfo"
        Me.CheckBoxInfo.Size = New System.Drawing.Size(362, 29)
        Me.CheckBoxInfo.TabIndex = 12
        Me.CheckBoxInfo.Text = "poslat kopii na info@zlebskalhotka.cz"
        Me.CheckBoxInfo.UseVisualStyleBackColor = True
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
        Me.TableAdapterManager.tblZakaznikTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = WindowsApplication1.DataPenzionDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'TblMailBindingSource
        '
        Me.TblMailBindingSource.DataMember = "tblMail"
        Me.TblMailBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'TblMailTableAdapter
        '
        Me.TblMailTableAdapter.ClearBeforeFill = True
        '
        'ComboBoxOd
        '
        Me.ComboBoxOd.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.TblMailBindingSource, "ID_SMTP", True))
        Me.ComboBoxOd.DataSource = Me.TblMailSMTPBindingSource
        Me.ComboBoxOd.DisplayMember = "DomenaLogin"
        Me.ComboBoxOd.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ComboBoxOd.FormattingEnabled = True
        Me.ComboBoxOd.Location = New System.Drawing.Point(174, 31)
        Me.ComboBoxOd.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ComboBoxOd.Name = "ComboBoxOd"
        Me.ComboBoxOd.Size = New System.Drawing.Size(720, 33)
        Me.ComboBoxOd.TabIndex = 13
        Me.ComboBoxOd.ValueMember = "ID"
        '
        'TblMailSMTPBindingSource
        '
        Me.TblMailSMTPBindingSource.DataMember = "tblMailSMTP"
        Me.TblMailSMTPBindingSource.DataSource = Me.DataPenzionDataSet
        '
        'TblMailSMTPTableAdapter
        '
        Me.TblMailSMTPTableAdapter.ClearBeforeFill = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label5.Location = New System.Drawing.Point(45, 86)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(172, 25)
        Me.Label5.TabIndex = 14
        Me.Label5.Tag = "NoScale"
        Me.Label5.Text = "Sestavení mailu:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Label6.Location = New System.Drawing.Point(52, 35)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(105, 25)
        Me.Label6.TabIndex = 15
        Me.Label6.Text = "Výběr OD:"
        '
        'Mail
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonKonec
        Me.ClientSize = New System.Drawing.Size(1006, 749)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.ComboBoxOd)
        Me.Controls.Add(Me.CheckBoxInfo)
        Me.Controls.Add(Me.CheckBoxHonza)
        Me.Controls.Add(Me.ButtonKonec)
        Me.Controls.Add(Me.ButtonOdeslat)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.TextBoxPredmet)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TextBoxText)
        Me.Controls.Add(Me.TextBoxKomu)
        Me.Controls.Add(Me.TextBoxOd)
        Me.Controls.Add(Me.TblObjednavkaBindingNavigator)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Mail"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Mail zákazníkovi"
        CType(Me.TblObjednavkaBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TblObjednavkaBindingNavigator.ResumeLayout(False)
        Me.TblObjednavkaBindingNavigator.PerformLayout()
        CType(Me.TblObjednavkaBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataPenzionDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblMailBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblMailSMTPBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TextBoxOd As TextBox
    Friend WithEvents TextBoxKomu As TextBox
    Friend WithEvents TextBoxText As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents TextBoxPredmet As TextBox
    Friend WithEvents ButtonOdeslat As Button
    Friend WithEvents ButtonKonec As Button
    Friend WithEvents DataPenzionDataSet As DataPenzionDataSet
    Friend WithEvents TblObjednavkaBindingSource As BindingSource
    Friend WithEvents TblObjednavkaTableAdapter As DataPenzionDataSetTableAdapters.tblObjednavkaTableAdapter
    Friend WithEvents TableAdapterManager As DataPenzionDataSetTableAdapters.TableAdapterManager
    Friend WithEvents TblObjednavkaBindingNavigator As BindingNavigator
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
    Friend WithEvents TblObjednavkaBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents CheckBoxHonza As CheckBox
    Friend WithEvents CheckBoxInfo As CheckBox
    Friend WithEvents TblMailBindingSource As BindingSource
    Friend WithEvents TblMailTableAdapter As datapenzionDataSetTableAdapters.tblMailTableAdapter
    Friend WithEvents ComboBoxOd As ComboBox
    Friend WithEvents TblMailSMTPBindingSource As BindingSource
    Friend WithEvents TblMailSMTPTableAdapter As datapenzionDataSetTableAdapters.tblMailSMTPTableAdapter
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
End Class
