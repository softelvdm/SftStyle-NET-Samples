<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.GroupControls = New System.Windows.Forms.GroupBox()
        Me.LabelName = New System.Windows.Forms.Label()
        Me.TextName = New System.Windows.Forms.TextBox()
        Me.LabelCity = New System.Windows.Forms.Label()
        Me.ComboCity = New System.Windows.Forms.ComboBox()
        Me.CheckUpdates = New System.Windows.Forms.CheckBox()
        Me.RadioEmail = New System.Windows.Forms.RadioButton()
        Me.RadioPhone = New System.Windows.Forms.RadioButton()
        Me.ListOrders = New System.Windows.Forms.ListView()
        Me.ColumnOrder = New System.Windows.Forms.ColumnHeader()
        Me.ColumnCustomer = New System.Windows.Forms.ColumnHeader()
        Me.ColumnAmount = New System.Windows.Forms.ColumnHeader()
        Me.LabelQuantity = New System.Windows.Forms.Label()
        Me.NumericQuantity = New System.Windows.Forms.NumericUpDown()
        Me.ProgressImport = New System.Windows.Forms.ProgressBar()
        Me.GroupSliders = New System.Windows.Forms.GroupBox()
        Me.LabelVolume = New System.Windows.Forms.Label()
        Me.SliderVolume = New Softelvdm.SftStyleNET.SftSlider()
        Me.LabelPrice = New System.Windows.Forms.Label()
        Me.SliderPrice = New Softelvdm.SftStyleNET.SftSlider()
        Me.LabelSliders = New System.Windows.Forms.Label()
        Me.GroupDialogs = New System.Windows.Forms.GroupBox()
        Me.ButtonMessageBox = New System.Windows.Forms.Button()
        Me.ButtonTaskDialog = New System.Windows.Forms.Button()
        Me.ButtonColorDialog = New System.Windows.Forms.Button()
        Me.PanelColor = New System.Windows.Forms.Panel()
        Me.LabelResult = New System.Windows.Forms.Label()
        Me.GroupOptions = New System.Windows.Forms.GroupBox()
        Me.LabelDarkMode = New System.Windows.Forms.Label()
        Me.ComboDarkMode = New System.Windows.Forms.ComboBox()
        Me.LabelHighContrast = New System.Windows.Forms.Label()
        Me.ComboHighContrast = New System.Windows.Forms.ComboBox()
        Me.LabelLook = New System.Windows.Forms.Label()
        Me.ComboLook = New System.Windows.Forms.ComboBox()
        Me.LabelState = New System.Windows.Forms.Label()
        Me.SftStyle1 = New Softelvdm.SftStyleNET.SftStyle(Me.components)
        Me.SftColorDialog1 = New Softelvdm.SftStyleNET.SftColorDialog()
        Me.GroupControls.SuspendLayout()
        CType(Me.NumericQuantity, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupSliders.SuspendLayout()
        CType(Me.SliderVolume, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SliderPrice, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupDialogs.SuspendLayout()
        Me.GroupOptions.SuspendLayout()
        CType(Me.SftStyle1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        ' groupControls
        '
        Me.GroupControls.Controls.Add(Me.LabelName)
        Me.GroupControls.Controls.Add(Me.TextName)
        Me.GroupControls.Controls.Add(Me.LabelCity)
        Me.GroupControls.Controls.Add(Me.ComboCity)
        Me.GroupControls.Controls.Add(Me.CheckUpdates)
        Me.GroupControls.Controls.Add(Me.RadioEmail)
        Me.GroupControls.Controls.Add(Me.RadioPhone)
        Me.GroupControls.Controls.Add(Me.ListOrders)
        Me.GroupControls.Controls.Add(Me.LabelQuantity)
        Me.GroupControls.Controls.Add(Me.NumericQuantity)
        Me.GroupControls.Controls.Add(Me.ProgressImport)
        Me.GroupControls.Location = New System.Drawing.Point(12, 12)
        Me.GroupControls.Name = "groupControls"
        Me.GroupControls.Size = New System.Drawing.Size(372, 280)
        Me.GroupControls.TabIndex = 0
        Me.GroupControls.TabStop = False
        Me.GroupControls.Text = "Standard controls"
        '
        ' labelName
        '
        Me.LabelName.AutoSize = True
        Me.LabelName.Location = New System.Drawing.Point(12, 25)
        Me.LabelName.Name = "labelName"
        Me.LabelName.Size = New System.Drawing.Size(38, 13)
        Me.LabelName.TabIndex = 0
        Me.LabelName.Text = "&Name:"
        '
        ' textName
        '
        Me.TextName.Location = New System.Drawing.Point(100, 22)
        Me.TextName.Name = "textName"
        Me.TextName.Size = New System.Drawing.Size(260, 20)
        Me.TextName.TabIndex = 1
        Me.TextName.Text = "Avery Johnson"
        '
        ' labelCity
        '
        Me.LabelCity.AutoSize = True
        Me.LabelCity.Location = New System.Drawing.Point(12, 52)
        Me.LabelCity.Name = "labelCity"
        Me.LabelCity.Size = New System.Drawing.Size(27, 13)
        Me.LabelCity.TabIndex = 2
        Me.LabelCity.Text = "&City:"
        '
        ' comboCity
        '
        Me.ComboCity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboCity.FormattingEnabled = True
        Me.ComboCity.Location = New System.Drawing.Point(100, 49)
        Me.ComboCity.Name = "comboCity"
        Me.ComboCity.Size = New System.Drawing.Size(260, 21)
        Me.ComboCity.TabIndex = 3
        '
        ' checkUpdates
        '
        Me.CheckUpdates.AutoSize = True
        Me.CheckUpdates.Checked = True
        Me.CheckUpdates.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckUpdates.Location = New System.Drawing.Point(100, 77)
        Me.CheckUpdates.Name = "checkUpdates"
        Me.CheckUpdates.Size = New System.Drawing.Size(137, 17)
        Me.CheckUpdates.TabIndex = 4
        Me.CheckUpdates.Text = "&Send me order updates"
        Me.CheckUpdates.UseVisualStyleBackColor = True
        '
        ' radioEmail
        '
        Me.RadioEmail.AutoSize = True
        Me.RadioEmail.Location = New System.Drawing.Point(100, 101)
        Me.RadioEmail.Name = "radioEmail"
        Me.RadioEmail.Size = New System.Drawing.Size(53, 17)
        Me.RadioEmail.TabIndex = 5
        Me.RadioEmail.TabStop = True
        Me.RadioEmail.Text = "&E-mail"
        Me.RadioEmail.UseVisualStyleBackColor = True
        '
        ' radioPhone
        '
        Me.RadioPhone.AutoSize = True
        Me.RadioPhone.Location = New System.Drawing.Point(190, 101)
        Me.RadioPhone.Name = "radioPhone"
        Me.RadioPhone.Size = New System.Drawing.Size(56, 17)
        Me.RadioPhone.TabIndex = 6
        Me.RadioPhone.Text = "&Phone"
        Me.RadioPhone.UseVisualStyleBackColor = True
        '
        ' listOrders
        '
        Me.ListOrders.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnOrder, Me.ColumnCustomer, Me.ColumnAmount})
        Me.ListOrders.FullRowSelect = True
        Me.ListOrders.HideSelection = False
        Me.ListOrders.Location = New System.Drawing.Point(12, 128)
        Me.ListOrders.Name = "listOrders"
        Me.ListOrders.Size = New System.Drawing.Size(348, 108)
        Me.ListOrders.TabIndex = 7
        Me.ListOrders.UseCompatibleStateImageBehavior = False
        Me.ListOrders.View = System.Windows.Forms.View.Details
        '
        ' columnOrder
        '
        Me.ColumnOrder.Text = "Order"
        Me.ColumnOrder.Width = 70
        '
        ' columnCustomer
        '
        Me.ColumnCustomer.Text = "Customer"
        Me.ColumnCustomer.Width = 150
        '
        ' columnAmount
        '
        Me.ColumnAmount.Text = "Amount"
        Me.ColumnAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.ColumnAmount.Width = 100
        '
        ' labelQuantity
        '
        Me.LabelQuantity.AutoSize = True
        Me.LabelQuantity.Location = New System.Drawing.Point(12, 249)
        Me.LabelQuantity.Name = "labelQuantity"
        Me.LabelQuantity.Size = New System.Drawing.Size(49, 13)
        Me.LabelQuantity.TabIndex = 8
        Me.LabelQuantity.Text = "&Quantity:"
        '
        ' numericQuantity
        '
        Me.NumericQuantity.Location = New System.Drawing.Point(100, 246)
        Me.NumericQuantity.Name = "numericQuantity"
        Me.NumericQuantity.Size = New System.Drawing.Size(80, 20)
        Me.NumericQuantity.TabIndex = 9
        Me.NumericQuantity.Value = New Decimal(New Integer() {3, 0, 0, 0})
        '
        ' progressImport
        '
        Me.ProgressImport.Location = New System.Drawing.Point(196, 246)
        Me.ProgressImport.Name = "progressImport"
        Me.ProgressImport.Size = New System.Drawing.Size(164, 20)
        Me.ProgressImport.TabIndex = 10
        Me.ProgressImport.Value = 60
        '
        ' groupSliders
        '
        Me.GroupSliders.Controls.Add(Me.LabelVolume)
        Me.GroupSliders.Controls.Add(Me.SliderVolume)
        Me.GroupSliders.Controls.Add(Me.LabelPrice)
        Me.GroupSliders.Controls.Add(Me.SliderPrice)
        Me.GroupSliders.Controls.Add(Me.LabelSliders)
        Me.GroupSliders.Location = New System.Drawing.Point(12, 300)
        Me.GroupSliders.Name = "groupSliders"
        Me.GroupSliders.Size = New System.Drawing.Size(372, 180)
        Me.GroupSliders.TabIndex = 1
        Me.GroupSliders.TabStop = False
        Me.GroupSliders.Text = "SftSlider"
        '
        ' labelVolume
        '
        Me.LabelVolume.AutoSize = True
        Me.LabelVolume.Location = New System.Drawing.Point(12, 32)
        Me.LabelVolume.Name = "labelVolume"
        Me.LabelVolume.Size = New System.Drawing.Size(45, 13)
        Me.LabelVolume.TabIndex = 0
        Me.LabelVolume.Text = "&Volume:"
        '
        ' sliderVolume
        '
        Me.SliderVolume.Contents = CType(resources.GetObject("SliderVolume.Contents"), Softelvdm.SftStyleNET.ContentsClass)
        Me.SliderVolume.LargeChange = 10
        Me.SliderVolume.Location = New System.Drawing.Point(100, 20)
        Me.SliderVolume.Maximum = 100
        Me.SliderVolume.Name = "sliderVolume"
        Me.SliderVolume.Size = New System.Drawing.Size(260, 45)
        Me.SliderVolume.TabIndex = 1
        Me.SliderVolume.TickFrequency = 10
        Me.SliderVolume.Value = 30
        '
        ' labelPrice
        '
        Me.LabelPrice.AutoSize = True
        Me.LabelPrice.Location = New System.Drawing.Point(12, 92)
        Me.LabelPrice.Name = "labelPrice"
        Me.LabelPrice.Size = New System.Drawing.Size(64, 13)
        Me.LabelPrice.TabIndex = 2
        Me.LabelPrice.Text = "P&rice range:"
        '
        ' sliderPrice
        '
        Me.SliderPrice.Contents = CType(resources.GetObject("SliderPrice.Contents"), Softelvdm.SftStyleNET.ContentsClass)
        Me.SliderPrice.LargeChange = 100
        Me.SliderPrice.Location = New System.Drawing.Point(100, 76)
        Me.SliderPrice.LowerValue = 200
        Me.SliderPrice.Maximum = 1000
        Me.SliderPrice.MinimumRange = 50
        Me.SliderPrice.Name = "sliderPrice"
        Me.SliderPrice.RangeMode = True
        Me.SliderPrice.ShowTickLabels = True
        Me.SliderPrice.Size = New System.Drawing.Size(260, 60)
        Me.SliderPrice.SmallChange = 10
        Me.SliderPrice.TabIndex = 3
        Me.SliderPrice.TickFrequency = 250
        Me.SliderPrice.UpperValue = 600
        '
        ' labelSliders
        '
        Me.LabelSliders.AutoSize = True
        Me.LabelSliders.Location = New System.Drawing.Point(12, 150)
        Me.LabelSliders.Name = "labelSliders"
        Me.LabelSliders.Size = New System.Drawing.Size(0, 13)
        Me.LabelSliders.TabIndex = 4
        '
        ' groupDialogs
        '
        Me.GroupDialogs.Controls.Add(Me.ButtonMessageBox)
        Me.GroupDialogs.Controls.Add(Me.ButtonTaskDialog)
        Me.GroupDialogs.Controls.Add(Me.ButtonColorDialog)
        Me.GroupDialogs.Controls.Add(Me.PanelColor)
        Me.GroupDialogs.Controls.Add(Me.LabelResult)
        Me.GroupDialogs.Location = New System.Drawing.Point(396, 12)
        Me.GroupDialogs.Name = "groupDialogs"
        Me.GroupDialogs.Size = New System.Drawing.Size(376, 140)
        Me.GroupDialogs.TabIndex = 2
        Me.GroupDialogs.TabStop = False
        Me.GroupDialogs.Text = "Dialogs"
        '
        ' buttonMessageBox
        '
        Me.ButtonMessageBox.Location = New System.Drawing.Point(12, 24)
        Me.ButtonMessageBox.Name = "buttonMessageBox"
        Me.ButtonMessageBox.Size = New System.Drawing.Size(150, 28)
        Me.ButtonMessageBox.TabIndex = 0
        Me.ButtonMessageBox.Text = "&Message box..."
        Me.ButtonMessageBox.UseVisualStyleBackColor = True
        '
        ' buttonTaskDialog
        '
        Me.ButtonTaskDialog.Location = New System.Drawing.Point(12, 60)
        Me.ButtonTaskDialog.Name = "buttonTaskDialog"
        Me.ButtonTaskDialog.Size = New System.Drawing.Size(150, 28)
        Me.ButtonTaskDialog.TabIndex = 1
        Me.ButtonTaskDialog.Text = "&Task dialog..."
        Me.ButtonTaskDialog.UseVisualStyleBackColor = True
        '
        ' buttonColorDialog
        '
        Me.ButtonColorDialog.Location = New System.Drawing.Point(12, 96)
        Me.ButtonColorDialog.Name = "buttonColorDialog"
        Me.ButtonColorDialog.Size = New System.Drawing.Size(150, 28)
        Me.ButtonColorDialog.TabIndex = 2
        Me.ButtonColorDialog.Text = "C&olor dialog..."
        Me.ButtonColorDialog.UseVisualStyleBackColor = True
        '
        ' panelColor
        '
        Me.PanelColor.BackColor = System.Drawing.Color.SeaGreen
        Me.PanelColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelColor.Location = New System.Drawing.Point(176, 96)
        Me.PanelColor.Name = "panelColor"
        Me.PanelColor.Size = New System.Drawing.Size(40, 28)
        Me.PanelColor.TabIndex = 3
        '
        ' labelResult
        '
        Me.LabelResult.Location = New System.Drawing.Point(176, 30)
        Me.LabelResult.Name = "labelResult"
        Me.LabelResult.Size = New System.Drawing.Size(188, 56)
        Me.LabelResult.TabIndex = 4
        Me.LabelResult.Text = "The dialogs show the form's mode."
        '
        ' groupOptions
        '
        Me.GroupOptions.Controls.Add(Me.LabelDarkMode)
        Me.GroupOptions.Controls.Add(Me.ComboDarkMode)
        Me.GroupOptions.Controls.Add(Me.LabelHighContrast)
        Me.GroupOptions.Controls.Add(Me.ComboHighContrast)
        Me.GroupOptions.Controls.Add(Me.LabelLook)
        Me.GroupOptions.Controls.Add(Me.ComboLook)
        Me.GroupOptions.Controls.Add(Me.LabelState)
        Me.GroupOptions.Location = New System.Drawing.Point(396, 160)
        Me.GroupOptions.Name = "groupOptions"
        Me.GroupOptions.Size = New System.Drawing.Size(376, 150)
        Me.GroupOptions.TabIndex = 3
        Me.GroupOptions.TabStop = False
        Me.GroupOptions.Text = "SftStyle"
        '
        ' labelDarkMode
        '
        Me.LabelDarkMode.AutoSize = True
        Me.LabelDarkMode.Location = New System.Drawing.Point(12, 27)
        Me.LabelDarkMode.Name = "labelDarkMode"
        Me.LabelDarkMode.Size = New System.Drawing.Size(61, 13)
        Me.LabelDarkMode.TabIndex = 0
        Me.LabelDarkMode.Text = "&Dark mode:"
        '
        ' comboDarkMode
        '
        Me.ComboDarkMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboDarkMode.FormattingEnabled = True
        Me.ComboDarkMode.Location = New System.Drawing.Point(130, 24)
        Me.ComboDarkMode.Name = "comboDarkMode"
        Me.ComboDarkMode.Size = New System.Drawing.Size(150, 21)
        Me.ComboDarkMode.TabIndex = 1
        '
        ' labelHighContrast
        '
        Me.LabelHighContrast.AutoSize = True
        Me.LabelHighContrast.Location = New System.Drawing.Point(12, 55)
        Me.LabelHighContrast.Name = "labelHighContrast"
        Me.LabelHighContrast.Size = New System.Drawing.Size(73, 13)
        Me.LabelHighContrast.TabIndex = 2
        Me.LabelHighContrast.Text = "&High contrast:"
        '
        ' comboHighContrast
        '
        Me.ComboHighContrast.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboHighContrast.FormattingEnabled = True
        Me.ComboHighContrast.Location = New System.Drawing.Point(130, 52)
        Me.ComboHighContrast.Name = "comboHighContrast"
        Me.ComboHighContrast.Size = New System.Drawing.Size(150, 21)
        Me.ComboHighContrast.TabIndex = 3
        '
        ' labelLook
        '
        Me.LabelLook.AutoSize = True
        Me.LabelLook.Location = New System.Drawing.Point(12, 83)
        Me.LabelLook.Name = "labelLook"
        Me.LabelLook.Size = New System.Drawing.Size(61, 13)
        Me.LabelLook.TabIndex = 4
        Me.LabelLook.Text = "Slider &look:"
        '
        ' comboLook
        '
        Me.ComboLook.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboLook.FormattingEnabled = True
        Me.ComboLook.Location = New System.Drawing.Point(130, 80)
        Me.ComboLook.Name = "comboLook"
        Me.ComboLook.Size = New System.Drawing.Size(150, 21)
        Me.ComboLook.TabIndex = 5
        '
        ' labelState
        '
        Me.LabelState.Location = New System.Drawing.Point(12, 112)
        Me.LabelState.Name = "labelState"
        Me.LabelState.Size = New System.Drawing.Size(352, 26)
        Me.LabelState.TabIndex = 6
        '
        ' sftStyle1
        '
        Me.SftStyle1.Contents = "<xml><Information Version=""3.0.0.0"" License=""STY0000000"" LicenseKey=""484227031998" &
            "5633536"" ControlType=""SftStyle"" /></xml>"
        '
        ' sftColorDialog1
        '
        Me.SftColorDialog1.Contents = "<xml><Information Version=""3.0.0.0"" License=""STY0000000"" LicenseKey=""484227031998" &
            "5633536"" ControlType=""SftColorDialog"" /></xml>"
        '
        ' Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(784, 492)
        Me.Controls.Add(Me.GroupControls)
        Me.Controls.Add(Me.GroupSliders)
        Me.Controls.Add(Me.GroupDialogs)
        Me.Controls.Add(Me.GroupOptions)
        Me.Icon = CType(resources.GetObject("$Me.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.Text = "SftStyle/NET Demo Sample"
        Me.GroupControls.ResumeLayout(False)
        Me.GroupControls.PerformLayout()
        CType(Me.NumericQuantity, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupSliders.ResumeLayout(False)
        Me.GroupSliders.PerformLayout()
        CType(Me.SliderVolume, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SliderPrice, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupDialogs.ResumeLayout(False)
        Me.GroupOptions.ResumeLayout(False)
        Me.GroupOptions.PerformLayout()
        CType(Me.SftStyle1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupControls As System.Windows.Forms.GroupBox
    Friend WithEvents LabelName As System.Windows.Forms.Label
    Friend WithEvents TextName As System.Windows.Forms.TextBox
    Friend WithEvents LabelCity As System.Windows.Forms.Label
    Friend WithEvents ComboCity As System.Windows.Forms.ComboBox
    Friend WithEvents CheckUpdates As System.Windows.Forms.CheckBox
    Friend WithEvents RadioEmail As System.Windows.Forms.RadioButton
    Friend WithEvents RadioPhone As System.Windows.Forms.RadioButton
    Friend WithEvents ListOrders As System.Windows.Forms.ListView
    Friend WithEvents ColumnOrder As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnCustomer As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnAmount As System.Windows.Forms.ColumnHeader
    Friend WithEvents LabelQuantity As System.Windows.Forms.Label
    Friend WithEvents NumericQuantity As System.Windows.Forms.NumericUpDown
    Friend WithEvents ProgressImport As System.Windows.Forms.ProgressBar
    Friend WithEvents GroupSliders As System.Windows.Forms.GroupBox
    Friend WithEvents LabelVolume As System.Windows.Forms.Label
    Friend WithEvents SliderVolume As Softelvdm.SftStyleNET.SftSlider
    Friend WithEvents LabelPrice As System.Windows.Forms.Label
    Friend WithEvents SliderPrice As Softelvdm.SftStyleNET.SftSlider
    Friend WithEvents LabelSliders As System.Windows.Forms.Label
    Friend WithEvents GroupDialogs As System.Windows.Forms.GroupBox
    Friend WithEvents ButtonMessageBox As System.Windows.Forms.Button
    Friend WithEvents ButtonTaskDialog As System.Windows.Forms.Button
    Friend WithEvents ButtonColorDialog As System.Windows.Forms.Button
    Friend WithEvents PanelColor As System.Windows.Forms.Panel
    Friend WithEvents LabelResult As System.Windows.Forms.Label
    Friend WithEvents GroupOptions As System.Windows.Forms.GroupBox
    Friend WithEvents LabelDarkMode As System.Windows.Forms.Label
    Friend WithEvents ComboDarkMode As System.Windows.Forms.ComboBox
    Friend WithEvents LabelHighContrast As System.Windows.Forms.Label
    Friend WithEvents ComboHighContrast As System.Windows.Forms.ComboBox
    Friend WithEvents LabelLook As System.Windows.Forms.Label
    Friend WithEvents ComboLook As System.Windows.Forms.ComboBox
    Friend WithEvents LabelState As System.Windows.Forms.Label
    Friend WithEvents SftStyle1 As Softelvdm.SftStyleNET.SftStyle
    Friend WithEvents SftColorDialog1 As Softelvdm.SftStyleNET.SftColorDialog

End Class
