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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SftSlider1 = New Softelvdm.SftStyleNET.SftSlider()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.SftSlider2 = New Softelvdm.SftStyleNET.SftSlider()
        Me.CheckDark = New System.Windows.Forms.CheckBox()
        Me.CheckLeaveList = New System.Windows.Forms.CheckBox()
        Me.ButtonTaskDialog = New System.Windows.Forms.Button()
        Me.ButtonColorDialog = New System.Windows.Forms.Button()
        Me.ButtonClear = New System.Windows.Forms.Button()
        Me.ListView1 = New System.Windows.Forms.ListView()
        Me.ColumnEvent = New System.Windows.Forms.ColumnHeader()
        Me.ColumnValues = New System.Windows.Forms.ColumnHeader()
        Me.SftStyle1 = New Softelvdm.SftStyleNET.SftStyle(Me.components)
        Me.SftColorDialog1 = New Softelvdm.SftStyleNET.SftColorDialog()
        CType(Me.SftSlider1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftSlider2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftStyle1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        ' label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 22)
        Me.Label1.Name = "label1"
        Me.Label1.Size = New System.Drawing.Size(45, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "&Volume:"
        '
        ' sftSlider1
        '
        Me.SftSlider1.Contents = CType(resources.GetObject("SftSlider1.Contents"), Softelvdm.SftStyleNET.ContentsClass)
        Me.SftSlider1.LargeChange = 10
        Me.SftSlider1.Location = New System.Drawing.Point(100, 10)
        Me.SftSlider1.Maximum = 100
        Me.SftSlider1.Name = "sftSlider1"
        Me.SftSlider1.Size = New System.Drawing.Size(300, 45)
        Me.SftSlider1.TabIndex = 1
        Me.SftSlider1.TickFrequency = 10
        Me.SftSlider1.Value = 30
        '
        ' label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 72)
        Me.Label2.Name = "label2"
        Me.Label2.Size = New System.Drawing.Size(64, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "P&rice range:"
        '
        ' sftSlider2
        '
        Me.SftSlider2.Contents = CType(resources.GetObject("SftSlider2.Contents"), Softelvdm.SftStyleNET.ContentsClass)
        Me.SftSlider2.LargeChange = 100
        Me.SftSlider2.Location = New System.Drawing.Point(100, 60)
        Me.SftSlider2.LowerValue = 200
        Me.SftSlider2.Maximum = 1000
        Me.SftSlider2.MinimumRange = 50
        Me.SftSlider2.Name = "sftSlider2"
        Me.SftSlider2.RangeMode = True
        Me.SftSlider2.Size = New System.Drawing.Size(300, 45)
        Me.SftSlider2.SmallChange = 10
        Me.SftSlider2.TabIndex = 3
        Me.SftSlider2.TickFrequency = 100
        Me.SftSlider2.UpperValue = 600
        '
        ' checkDark
        '
        Me.CheckDark.AutoSize = True
        Me.CheckDark.Location = New System.Drawing.Point(430, 14)
        Me.CheckDark.Name = "checkDark"
        Me.CheckDark.Size = New System.Drawing.Size(77, 17)
        Me.CheckDark.TabIndex = 4
        Me.CheckDark.Text = "&Dark mode"
        Me.CheckDark.UseVisualStyleBackColor = True
        '
        ' checkLeaveList
        '
        Me.CheckLeaveList.AutoSize = True
        Me.CheckLeaveList.Location = New System.Drawing.Point(430, 38)
        Me.CheckLeaveList.Name = "checkLeaveList"
        Me.CheckLeaveList.Size = New System.Drawing.Size(258, 17)
        Me.CheckLeaveList.TabIndex = 5
        Me.CheckLeaveList.Text = "&Leave the event list as it is (Styling cancels it)"
        Me.CheckLeaveList.UseVisualStyleBackColor = True
        '
        ' buttonTaskDialog
        '
        Me.ButtonTaskDialog.Location = New System.Drawing.Point(430, 66)
        Me.ButtonTaskDialog.Name = "buttonTaskDialog"
        Me.ButtonTaskDialog.Size = New System.Drawing.Size(120, 25)
        Me.ButtonTaskDialog.TabIndex = 6
        Me.ButtonTaskDialog.Text = "&Task dialog..."
        Me.ButtonTaskDialog.UseVisualStyleBackColor = True
        '
        ' buttonColorDialog
        '
        Me.ButtonColorDialog.Location = New System.Drawing.Point(560, 66)
        Me.ButtonColorDialog.Name = "buttonColorDialog"
        Me.ButtonColorDialog.Size = New System.Drawing.Size(120, 25)
        Me.ButtonColorDialog.TabIndex = 7
        Me.ButtonColorDialog.Text = "C&olor dialog..."
        Me.ButtonColorDialog.UseVisualStyleBackColor = True
        '
        ' buttonClear
        '
        Me.ButtonClear.Location = New System.Drawing.Point(12, 116)
        Me.ButtonClear.Name = "buttonClear"
        Me.ButtonClear.Size = New System.Drawing.Size(100, 25)
        Me.ButtonClear.TabIndex = 8
        Me.ButtonClear.Text = "&Clear Events"
        Me.ButtonClear.UseVisualStyleBackColor = True
        '
        ' listView1
        '
        Me.ListView1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ListView1.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnEvent, Me.ColumnValues})
        Me.ListView1.FullRowSelect = True
        Me.ListView1.HideSelection = False
        Me.ListView1.Location = New System.Drawing.Point(12, 150)
        Me.ListView1.Name = "listView1"
        Me.ListView1.Size = New System.Drawing.Size(876, 438)
        Me.ListView1.TabIndex = 9
        Me.ListView1.UseCompatibleStateImageBehavior = False
        Me.ListView1.View = System.Windows.Forms.View.Details
        '
        ' columnEvent
        '
        Me.ColumnEvent.Text = "Event"
        Me.ColumnEvent.Width = 280
        '
        ' columnValues
        '
        Me.ColumnValues.Text = "Event Data"
        Me.ColumnValues.Width = 580
        '
        ' sftStyle1
        '
        Me.SftStyle1.Contents = "<xml><Information Version=""3.0.0.0"" License=""STY0000000"" LicenseKey=""484227031998" &
            "5633536"" ControlType=""SftStyle"" /></xml>"
        Me.SftStyle1.DarkMode = Softelvdm.SftStyleNET.Controls.DarkModeEnum.Off
        '
        ' sftColorDialog1
        '
        Me.SftColorDialog1.AllowAlpha = True
        Me.SftColorDialog1.Contents = "<xml><Information Version=""3.0.0.0"" License=""STY0000000"" LicenseKey=""484227031998" &
            "5633536"" ControlType=""SftColorDialog"" /></xml>"
        Me.SftColorDialog1.FullOpen = True
        Me.SftColorDialog1.ShowHelp = True
        '
        ' Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(900, 600)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.SftSlider1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.SftSlider2)
        Me.Controls.Add(Me.CheckDark)
        Me.Controls.Add(Me.CheckLeaveList)
        Me.Controls.Add(Me.ButtonTaskDialog)
        Me.Controls.Add(Me.ButtonColorDialog)
        Me.Controls.Add(Me.ButtonClear)
        Me.Controls.Add(Me.ListView1)
        Me.Icon = CType(resources.GetObject("$Me.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.Text = "SftStyle/NET 3.0 - Event Viewer"
        CType(Me.SftSlider1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftSlider2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftStyle1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents SftSlider1 As Softelvdm.SftStyleNET.SftSlider
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents SftSlider2 As Softelvdm.SftStyleNET.SftSlider
    Friend WithEvents CheckDark As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLeaveList As System.Windows.Forms.CheckBox
    Friend WithEvents ButtonTaskDialog As System.Windows.Forms.Button
    Friend WithEvents ButtonColorDialog As System.Windows.Forms.Button
    Friend WithEvents ButtonClear As System.Windows.Forms.Button
    Friend WithEvents ListView1 As System.Windows.Forms.ListView
    Friend WithEvents ColumnEvent As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnValues As System.Windows.Forms.ColumnHeader
    Friend WithEvents SftStyle1 As Softelvdm.SftStyleNET.SftStyle
    Friend WithEvents SftColorDialog1 As Softelvdm.SftStyleNET.SftColorDialog

End Class
