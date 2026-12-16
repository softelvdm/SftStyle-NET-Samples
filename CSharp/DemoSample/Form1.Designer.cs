namespace DemoSample {
    partial class Form1 {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.groupControls = new System.Windows.Forms.GroupBox();
            this.labelName = new System.Windows.Forms.Label();
            this.textName = new System.Windows.Forms.TextBox();
            this.labelCity = new System.Windows.Forms.Label();
            this.comboCity = new System.Windows.Forms.ComboBox();
            this.checkUpdates = new System.Windows.Forms.CheckBox();
            this.radioEmail = new System.Windows.Forms.RadioButton();
            this.radioPhone = new System.Windows.Forms.RadioButton();
            this.listOrders = new System.Windows.Forms.ListView();
            this.columnOrder = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnCustomer = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnAmount = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.labelQuantity = new System.Windows.Forms.Label();
            this.numericQuantity = new System.Windows.Forms.NumericUpDown();
            this.progressImport = new System.Windows.Forms.ProgressBar();
            this.groupSliders = new System.Windows.Forms.GroupBox();
            this.labelVolume = new System.Windows.Forms.Label();
            this.sliderVolume = new Softelvdm.SftStyleNET.SftSlider();
            this.labelPrice = new System.Windows.Forms.Label();
            this.sliderPrice = new Softelvdm.SftStyleNET.SftSlider();
            this.labelSliders = new System.Windows.Forms.Label();
            this.groupDialogs = new System.Windows.Forms.GroupBox();
            this.buttonMessageBox = new System.Windows.Forms.Button();
            this.buttonTaskDialog = new System.Windows.Forms.Button();
            this.buttonColorDialog = new System.Windows.Forms.Button();
            this.panelColor = new System.Windows.Forms.Panel();
            this.labelResult = new System.Windows.Forms.Label();
            this.groupOptions = new System.Windows.Forms.GroupBox();
            this.labelDarkMode = new System.Windows.Forms.Label();
            this.comboDarkMode = new System.Windows.Forms.ComboBox();
            this.labelHighContrast = new System.Windows.Forms.Label();
            this.comboHighContrast = new System.Windows.Forms.ComboBox();
            this.labelLook = new System.Windows.Forms.Label();
            this.comboLook = new System.Windows.Forms.ComboBox();
            this.labelState = new System.Windows.Forms.Label();
            this.sftStyle1 = new Softelvdm.SftStyleNET.SftStyle(this.components);
            this.sftColorDialog1 = new Softelvdm.SftStyleNET.SftColorDialog();
            this.groupControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericQuantity)).BeginInit();
            this.groupSliders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sliderVolume)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderPrice)).BeginInit();
            this.groupDialogs.SuspendLayout();
            this.groupOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sftStyle1)).BeginInit();
            this.SuspendLayout();
            //
            // groupControls
            //
            this.groupControls.Controls.Add(this.labelName);
            this.groupControls.Controls.Add(this.textName);
            this.groupControls.Controls.Add(this.labelCity);
            this.groupControls.Controls.Add(this.comboCity);
            this.groupControls.Controls.Add(this.checkUpdates);
            this.groupControls.Controls.Add(this.radioEmail);
            this.groupControls.Controls.Add(this.radioPhone);
            this.groupControls.Controls.Add(this.listOrders);
            this.groupControls.Controls.Add(this.labelQuantity);
            this.groupControls.Controls.Add(this.numericQuantity);
            this.groupControls.Controls.Add(this.progressImport);
            this.groupControls.Location = new System.Drawing.Point(12, 12);
            this.groupControls.Name = "groupControls";
            this.groupControls.Size = new System.Drawing.Size(372, 280);
            this.groupControls.TabIndex = 0;
            this.groupControls.TabStop = false;
            this.groupControls.Text = "Standard controls";
            //
            // labelName
            //
            this.labelName.AutoSize = true;
            this.labelName.Location = new System.Drawing.Point(12, 25);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(38, 13);
            this.labelName.TabIndex = 0;
            this.labelName.Text = "&Name:";
            //
            // textName
            //
            this.textName.Location = new System.Drawing.Point(100, 22);
            this.textName.Name = "textName";
            this.textName.Size = new System.Drawing.Size(260, 20);
            this.textName.TabIndex = 1;
            this.textName.Text = "Avery Johnson";
            //
            // labelCity
            //
            this.labelCity.AutoSize = true;
            this.labelCity.Location = new System.Drawing.Point(12, 52);
            this.labelCity.Name = "labelCity";
            this.labelCity.Size = new System.Drawing.Size(27, 13);
            this.labelCity.TabIndex = 2;
            this.labelCity.Text = "&City:";
            //
            // comboCity
            //
            this.comboCity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboCity.FormattingEnabled = true;
            this.comboCity.Location = new System.Drawing.Point(100, 49);
            this.comboCity.Name = "comboCity";
            this.comboCity.Size = new System.Drawing.Size(260, 21);
            this.comboCity.TabIndex = 3;
            //
            // checkUpdates
            //
            this.checkUpdates.AutoSize = true;
            this.checkUpdates.Checked = true;
            this.checkUpdates.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkUpdates.Location = new System.Drawing.Point(100, 77);
            this.checkUpdates.Name = "checkUpdates";
            this.checkUpdates.Size = new System.Drawing.Size(137, 17);
            this.checkUpdates.TabIndex = 4;
            this.checkUpdates.Text = "&Send me order updates";
            this.checkUpdates.UseVisualStyleBackColor = true;
            //
            // radioEmail
            //
            this.radioEmail.AutoSize = true;
            this.radioEmail.Location = new System.Drawing.Point(100, 101);
            this.radioEmail.Name = "radioEmail";
            this.radioEmail.Size = new System.Drawing.Size(53, 17);
            this.radioEmail.TabIndex = 5;
            this.radioEmail.TabStop = true;
            this.radioEmail.Text = "&E-mail";
            this.radioEmail.UseVisualStyleBackColor = true;
            //
            // radioPhone
            //
            this.radioPhone.AutoSize = true;
            this.radioPhone.Location = new System.Drawing.Point(190, 101);
            this.radioPhone.Name = "radioPhone";
            this.radioPhone.Size = new System.Drawing.Size(56, 17);
            this.radioPhone.TabIndex = 6;
            this.radioPhone.Text = "&Phone";
            this.radioPhone.UseVisualStyleBackColor = true;
            //
            // listOrders
            //
            this.listOrders.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnOrder,
            this.columnCustomer,
            this.columnAmount});
            this.listOrders.FullRowSelect = true;
            this.listOrders.HideSelection = false;
            this.listOrders.Location = new System.Drawing.Point(12, 128);
            this.listOrders.Name = "listOrders";
            this.listOrders.Size = new System.Drawing.Size(348, 108);
            this.listOrders.TabIndex = 7;
            this.listOrders.UseCompatibleStateImageBehavior = false;
            this.listOrders.View = System.Windows.Forms.View.Details;
            //
            // columnOrder
            //
            this.columnOrder.Text = "Order";
            this.columnOrder.Width = 70;
            //
            // columnCustomer
            //
            this.columnCustomer.Text = "Customer";
            this.columnCustomer.Width = 150;
            //
            // columnAmount
            //
            this.columnAmount.Text = "Amount";
            this.columnAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnAmount.Width = 100;
            //
            // labelQuantity
            //
            this.labelQuantity.AutoSize = true;
            this.labelQuantity.Location = new System.Drawing.Point(12, 249);
            this.labelQuantity.Name = "labelQuantity";
            this.labelQuantity.Size = new System.Drawing.Size(49, 13);
            this.labelQuantity.TabIndex = 8;
            this.labelQuantity.Text = "&Quantity:";
            //
            // numericQuantity
            //
            this.numericQuantity.Location = new System.Drawing.Point(100, 246);
            this.numericQuantity.Name = "numericQuantity";
            this.numericQuantity.Size = new System.Drawing.Size(80, 20);
            this.numericQuantity.TabIndex = 9;
            this.numericQuantity.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            //
            // progressImport
            //
            this.progressImport.Location = new System.Drawing.Point(196, 246);
            this.progressImport.Name = "progressImport";
            this.progressImport.Size = new System.Drawing.Size(164, 20);
            this.progressImport.TabIndex = 10;
            this.progressImport.Value = 60;
            //
            // groupSliders
            //
            this.groupSliders.Controls.Add(this.labelVolume);
            this.groupSliders.Controls.Add(this.sliderVolume);
            this.groupSliders.Controls.Add(this.labelPrice);
            this.groupSliders.Controls.Add(this.sliderPrice);
            this.groupSliders.Controls.Add(this.labelSliders);
            this.groupSliders.Location = new System.Drawing.Point(12, 300);
            this.groupSliders.Name = "groupSliders";
            this.groupSliders.Size = new System.Drawing.Size(372, 180);
            this.groupSliders.TabIndex = 1;
            this.groupSliders.TabStop = false;
            this.groupSliders.Text = "SftSlider";
            //
            // labelVolume
            //
            this.labelVolume.AutoSize = true;
            this.labelVolume.Location = new System.Drawing.Point(12, 32);
            this.labelVolume.Name = "labelVolume";
            this.labelVolume.Size = new System.Drawing.Size(45, 13);
            this.labelVolume.TabIndex = 0;
            this.labelVolume.Text = "&Volume:";
            //
            // sliderVolume
            //
            this.sliderVolume.Contents = ((Softelvdm.SftStyleNET.ContentsClass)(resources.GetObject("sliderVolume.Contents")));
            this.sliderVolume.LargeChange = 10;
            this.sliderVolume.Location = new System.Drawing.Point(100, 20);
            this.sliderVolume.Maximum = 100;
            this.sliderVolume.Name = "sliderVolume";
            this.sliderVolume.Size = new System.Drawing.Size(260, 45);
            this.sliderVolume.TabIndex = 1;
            this.sliderVolume.TickFrequency = 10;
            this.sliderVolume.Value = 30;
            this.sliderVolume.ValueChanged += new System.EventHandler(this.sliderVolume_ValueChanged);
            //
            // labelPrice
            //
            this.labelPrice.AutoSize = true;
            this.labelPrice.Location = new System.Drawing.Point(12, 92);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Size = new System.Drawing.Size(64, 13);
            this.labelPrice.TabIndex = 2;
            this.labelPrice.Text = "P&rice range:";
            //
            // sliderPrice
            //
            this.sliderPrice.Contents = ((Softelvdm.SftStyleNET.ContentsClass)(resources.GetObject("sliderPrice.Contents")));
            this.sliderPrice.LargeChange = 100;
            this.sliderPrice.Location = new System.Drawing.Point(100, 76);
            this.sliderPrice.LowerValue = 200;
            this.sliderPrice.Maximum = 1000;
            this.sliderPrice.MinimumRange = 50;
            this.sliderPrice.Name = "sliderPrice";
            this.sliderPrice.RangeMode = true;
            this.sliderPrice.ShowTickLabels = true;
            this.sliderPrice.Size = new System.Drawing.Size(260, 60);
            this.sliderPrice.SmallChange = 10;
            this.sliderPrice.TabIndex = 3;
            this.sliderPrice.TickFrequency = 250;
            this.sliderPrice.UpperValue = 600;
            this.sliderPrice.RangeChanged += new System.EventHandler(this.sliderPrice_RangeChanged);
            //
            // labelSliders
            //
            this.labelSliders.AutoSize = true;
            this.labelSliders.Location = new System.Drawing.Point(12, 150);
            this.labelSliders.Name = "labelSliders";
            this.labelSliders.Size = new System.Drawing.Size(0, 13);
            this.labelSliders.TabIndex = 4;
            //
            // groupDialogs
            //
            this.groupDialogs.Controls.Add(this.buttonMessageBox);
            this.groupDialogs.Controls.Add(this.buttonTaskDialog);
            this.groupDialogs.Controls.Add(this.buttonColorDialog);
            this.groupDialogs.Controls.Add(this.panelColor);
            this.groupDialogs.Controls.Add(this.labelResult);
            this.groupDialogs.Location = new System.Drawing.Point(396, 12);
            this.groupDialogs.Name = "groupDialogs";
            this.groupDialogs.Size = new System.Drawing.Size(376, 140);
            this.groupDialogs.TabIndex = 2;
            this.groupDialogs.TabStop = false;
            this.groupDialogs.Text = "Dialogs";
            //
            // buttonMessageBox
            //
            this.buttonMessageBox.Location = new System.Drawing.Point(12, 24);
            this.buttonMessageBox.Name = "buttonMessageBox";
            this.buttonMessageBox.Size = new System.Drawing.Size(150, 28);
            this.buttonMessageBox.TabIndex = 0;
            this.buttonMessageBox.Text = "&Message box...";
            this.buttonMessageBox.UseVisualStyleBackColor = true;
            this.buttonMessageBox.Click += new System.EventHandler(this.buttonMessageBox_Click);
            //
            // buttonTaskDialog
            //
            this.buttonTaskDialog.Location = new System.Drawing.Point(12, 60);
            this.buttonTaskDialog.Name = "buttonTaskDialog";
            this.buttonTaskDialog.Size = new System.Drawing.Size(150, 28);
            this.buttonTaskDialog.TabIndex = 1;
            this.buttonTaskDialog.Text = "&Task dialog...";
            this.buttonTaskDialog.UseVisualStyleBackColor = true;
            this.buttonTaskDialog.Click += new System.EventHandler(this.buttonTaskDialog_Click);
            //
            // buttonColorDialog
            //
            this.buttonColorDialog.Location = new System.Drawing.Point(12, 96);
            this.buttonColorDialog.Name = "buttonColorDialog";
            this.buttonColorDialog.Size = new System.Drawing.Size(150, 28);
            this.buttonColorDialog.TabIndex = 2;
            this.buttonColorDialog.Text = "C&olor dialog...";
            this.buttonColorDialog.UseVisualStyleBackColor = true;
            this.buttonColorDialog.Click += new System.EventHandler(this.buttonColorDialog_Click);
            //
            // panelColor
            //
            this.panelColor.BackColor = System.Drawing.Color.SeaGreen;
            this.panelColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelColor.Location = new System.Drawing.Point(176, 96);
            this.panelColor.Name = "panelColor";
            this.panelColor.Size = new System.Drawing.Size(40, 28);
            this.panelColor.TabIndex = 3;
            //
            // labelResult
            //
            this.labelResult.Location = new System.Drawing.Point(176, 30);
            this.labelResult.Name = "labelResult";
            this.labelResult.Size = new System.Drawing.Size(188, 56);
            this.labelResult.TabIndex = 4;
            this.labelResult.Text = "The dialogs show the form\'s mode.";
            //
            // groupOptions
            //
            this.groupOptions.Controls.Add(this.labelDarkMode);
            this.groupOptions.Controls.Add(this.comboDarkMode);
            this.groupOptions.Controls.Add(this.labelHighContrast);
            this.groupOptions.Controls.Add(this.comboHighContrast);
            this.groupOptions.Controls.Add(this.labelLook);
            this.groupOptions.Controls.Add(this.comboLook);
            this.groupOptions.Controls.Add(this.labelState);
            this.groupOptions.Location = new System.Drawing.Point(396, 160);
            this.groupOptions.Name = "groupOptions";
            this.groupOptions.Size = new System.Drawing.Size(376, 150);
            this.groupOptions.TabIndex = 3;
            this.groupOptions.TabStop = false;
            this.groupOptions.Text = "SftStyle";
            //
            // labelDarkMode
            //
            this.labelDarkMode.AutoSize = true;
            this.labelDarkMode.Location = new System.Drawing.Point(12, 27);
            this.labelDarkMode.Name = "labelDarkMode";
            this.labelDarkMode.Size = new System.Drawing.Size(61, 13);
            this.labelDarkMode.TabIndex = 0;
            this.labelDarkMode.Text = "&Dark mode:";
            //
            // comboDarkMode
            //
            this.comboDarkMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDarkMode.FormattingEnabled = true;
            this.comboDarkMode.Location = new System.Drawing.Point(130, 24);
            this.comboDarkMode.Name = "comboDarkMode";
            this.comboDarkMode.Size = new System.Drawing.Size(150, 21);
            this.comboDarkMode.TabIndex = 1;
            this.comboDarkMode.SelectedIndexChanged += new System.EventHandler(this.comboDarkMode_SelectedIndexChanged);
            //
            // labelHighContrast
            //
            this.labelHighContrast.AutoSize = true;
            this.labelHighContrast.Location = new System.Drawing.Point(12, 55);
            this.labelHighContrast.Name = "labelHighContrast";
            this.labelHighContrast.Size = new System.Drawing.Size(73, 13);
            this.labelHighContrast.TabIndex = 2;
            this.labelHighContrast.Text = "&High contrast:";
            //
            // comboHighContrast
            //
            this.comboHighContrast.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboHighContrast.FormattingEnabled = true;
            this.comboHighContrast.Location = new System.Drawing.Point(130, 52);
            this.comboHighContrast.Name = "comboHighContrast";
            this.comboHighContrast.Size = new System.Drawing.Size(150, 21);
            this.comboHighContrast.TabIndex = 3;
            this.comboHighContrast.SelectedIndexChanged += new System.EventHandler(this.comboHighContrast_SelectedIndexChanged);
            //
            // labelLook
            //
            this.labelLook.AutoSize = true;
            this.labelLook.Location = new System.Drawing.Point(12, 83);
            this.labelLook.Name = "labelLook";
            this.labelLook.Size = new System.Drawing.Size(61, 13);
            this.labelLook.TabIndex = 4;
            this.labelLook.Text = "Slider &look:";
            //
            // comboLook
            //
            this.comboLook.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboLook.FormattingEnabled = true;
            this.comboLook.Location = new System.Drawing.Point(130, 80);
            this.comboLook.Name = "comboLook";
            this.comboLook.Size = new System.Drawing.Size(150, 21);
            this.comboLook.TabIndex = 5;
            this.comboLook.SelectedIndexChanged += new System.EventHandler(this.comboLook_SelectedIndexChanged);
            //
            // labelState
            //
            this.labelState.Location = new System.Drawing.Point(12, 112);
            this.labelState.Name = "labelState";
            this.labelState.Size = new System.Drawing.Size(352, 26);
            this.labelState.TabIndex = 6;
            //
            // sftStyle1
            //
            this.sftStyle1.Contents = "<xml><Information Version=\"3.0.0.0\" License=\"STY0000000\" LicenseKey=\"484227031998" +
    "5633536\" ControlType=\"SftStyle\" /></xml>";
            this.sftStyle1.DarkModeChanged += new System.EventHandler(this.sftStyle1_DarkModeChanged);
            this.sftStyle1.HighContrastChanged += new System.EventHandler(this.sftStyle1_HighContrastChanged);
            //
            // sftColorDialog1
            //
            this.sftColorDialog1.Contents = "<xml><Information Version=\"3.0.0.0\" License=\"STY0000000\" LicenseKey=\"484227031998" +
    "5633536\" ControlType=\"SftColorDialog\" /></xml>";
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 492);
            this.Controls.Add(this.groupControls);
            this.Controls.Add(this.groupSliders);
            this.Controls.Add(this.groupDialogs);
            this.Controls.Add(this.groupOptions);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "SftStyle/NET Demo Sample";
            this.groupControls.ResumeLayout(false);
            this.groupControls.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericQuantity)).EndInit();
            this.groupSliders.ResumeLayout(false);
            this.groupSliders.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sliderVolume)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderPrice)).EndInit();
            this.groupDialogs.ResumeLayout(false);
            this.groupOptions.ResumeLayout(false);
            this.groupOptions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sftStyle1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupControls;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.TextBox textName;
        private System.Windows.Forms.Label labelCity;
        private System.Windows.Forms.ComboBox comboCity;
        private System.Windows.Forms.CheckBox checkUpdates;
        private System.Windows.Forms.RadioButton radioEmail;
        private System.Windows.Forms.RadioButton radioPhone;
        private System.Windows.Forms.ListView listOrders;
        private System.Windows.Forms.ColumnHeader columnOrder;
        private System.Windows.Forms.ColumnHeader columnCustomer;
        private System.Windows.Forms.ColumnHeader columnAmount;
        private System.Windows.Forms.Label labelQuantity;
        private System.Windows.Forms.NumericUpDown numericQuantity;
        private System.Windows.Forms.ProgressBar progressImport;
        private System.Windows.Forms.GroupBox groupSliders;
        private System.Windows.Forms.Label labelVolume;
        private Softelvdm.SftStyleNET.SftSlider sliderVolume;
        private System.Windows.Forms.Label labelPrice;
        private Softelvdm.SftStyleNET.SftSlider sliderPrice;
        private System.Windows.Forms.Label labelSliders;
        private System.Windows.Forms.GroupBox groupDialogs;
        private System.Windows.Forms.Button buttonMessageBox;
        private System.Windows.Forms.Button buttonTaskDialog;
        private System.Windows.Forms.Button buttonColorDialog;
        private System.Windows.Forms.Panel panelColor;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.GroupBox groupOptions;
        private System.Windows.Forms.Label labelDarkMode;
        private System.Windows.Forms.ComboBox comboDarkMode;
        private System.Windows.Forms.Label labelHighContrast;
        private System.Windows.Forms.ComboBox comboHighContrast;
        private System.Windows.Forms.Label labelLook;
        private System.Windows.Forms.ComboBox comboLook;
        private System.Windows.Forms.Label labelState;
        private Softelvdm.SftStyleNET.SftStyle sftStyle1;
        private Softelvdm.SftStyleNET.SftColorDialog sftColorDialog1;
    }
}
