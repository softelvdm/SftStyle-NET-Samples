namespace EventViewer {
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
            this.label1 = new System.Windows.Forms.Label();
            this.sftSlider1 = new Softelvdm.SftStyleNET.SftSlider();
            this.label2 = new System.Windows.Forms.Label();
            this.sftSlider2 = new Softelvdm.SftStyleNET.SftSlider();
            this.checkDark = new System.Windows.Forms.CheckBox();
            this.checkLeaveList = new System.Windows.Forms.CheckBox();
            this.buttonTaskDialog = new System.Windows.Forms.Button();
            this.buttonColorDialog = new System.Windows.Forms.Button();
            this.buttonClear = new System.Windows.Forms.Button();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnEvent = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnValues = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.sftStyle1 = new Softelvdm.SftStyleNET.SftStyle(this.components);
            this.sftColorDialog1 = new Softelvdm.SftStyleNET.SftColorDialog();
            ((System.ComponentModel.ISupportInitialize)(this.sftSlider1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftSlider2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftStyle1)).BeginInit();
            this.SuspendLayout();
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "&Volume:";
            //
            // sftSlider1
            //
            this.sftSlider1.Contents = ((Softelvdm.SftStyleNET.ContentsClass)(resources.GetObject("sftSlider1.Contents")));
            this.sftSlider1.LargeChange = 10;
            this.sftSlider1.Location = new System.Drawing.Point(100, 10);
            this.sftSlider1.Maximum = 100;
            this.sftSlider1.Name = "sftSlider1";
            this.sftSlider1.Size = new System.Drawing.Size(300, 45);
            this.sftSlider1.TabIndex = 1;
            this.sftSlider1.TickFrequency = 10;
            this.sftSlider1.Value = 30;
            this.sftSlider1.Scroll += new System.EventHandler(this.sftSlider1_Scroll);
            this.sftSlider1.ValueChanged += new System.EventHandler(this.sftSlider1_ValueChanged);
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 72);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "P&rice range:";
            //
            // sftSlider2
            //
            this.sftSlider2.Contents = ((Softelvdm.SftStyleNET.ContentsClass)(resources.GetObject("sftSlider2.Contents")));
            this.sftSlider2.LargeChange = 100;
            this.sftSlider2.Location = new System.Drawing.Point(100, 60);
            this.sftSlider2.LowerValue = 200;
            this.sftSlider2.Maximum = 1000;
            this.sftSlider2.MinimumRange = 50;
            this.sftSlider2.Name = "sftSlider2";
            this.sftSlider2.RangeMode = true;
            this.sftSlider2.Size = new System.Drawing.Size(300, 45);
            this.sftSlider2.SmallChange = 10;
            this.sftSlider2.TabIndex = 3;
            this.sftSlider2.TickFrequency = 100;
            this.sftSlider2.UpperValue = 600;
            this.sftSlider2.RangeChanged += new System.EventHandler(this.sftSlider2_RangeChanged);
            this.sftSlider2.Scroll += new System.EventHandler(this.sftSlider2_Scroll);
            this.sftSlider2.ValueChanged += new System.EventHandler(this.sftSlider2_ValueChanged);
            //
            // checkDark
            //
            this.checkDark.AutoSize = true;
            this.checkDark.Location = new System.Drawing.Point(430, 14);
            this.checkDark.Name = "checkDark";
            this.checkDark.Size = new System.Drawing.Size(77, 17);
            this.checkDark.TabIndex = 4;
            this.checkDark.Text = "&Dark mode";
            this.checkDark.UseVisualStyleBackColor = true;
            this.checkDark.CheckedChanged += new System.EventHandler(this.checkDark_CheckedChanged);
            //
            // checkLeaveList
            //
            this.checkLeaveList.AutoSize = true;
            this.checkLeaveList.Location = new System.Drawing.Point(430, 38);
            this.checkLeaveList.Name = "checkLeaveList";
            this.checkLeaveList.Size = new System.Drawing.Size(258, 17);
            this.checkLeaveList.TabIndex = 5;
            this.checkLeaveList.Text = "&Leave the event list as it is (Styling cancels it)";
            this.checkLeaveList.UseVisualStyleBackColor = true;
            //
            // buttonTaskDialog
            //
            this.buttonTaskDialog.Location = new System.Drawing.Point(430, 66);
            this.buttonTaskDialog.Name = "buttonTaskDialog";
            this.buttonTaskDialog.Size = new System.Drawing.Size(120, 25);
            this.buttonTaskDialog.TabIndex = 6;
            this.buttonTaskDialog.Text = "&Task dialog...";
            this.buttonTaskDialog.UseVisualStyleBackColor = true;
            this.buttonTaskDialog.Click += new System.EventHandler(this.buttonTaskDialog_Click);
            //
            // buttonColorDialog
            //
            this.buttonColorDialog.Location = new System.Drawing.Point(560, 66);
            this.buttonColorDialog.Name = "buttonColorDialog";
            this.buttonColorDialog.Size = new System.Drawing.Size(120, 25);
            this.buttonColorDialog.TabIndex = 7;
            this.buttonColorDialog.Text = "C&olor dialog...";
            this.buttonColorDialog.UseVisualStyleBackColor = true;
            this.buttonColorDialog.Click += new System.EventHandler(this.buttonColorDialog_Click);
            //
            // buttonClear
            //
            this.buttonClear.Location = new System.Drawing.Point(12, 116);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(100, 25);
            this.buttonClear.TabIndex = 8;
            this.buttonClear.Text = "&Clear Events";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            //
            // listView1
            //
            this.listView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnEvent,
            this.columnValues});
            this.listView1.FullRowSelect = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(12, 150);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(876, 438);
            this.listView1.TabIndex = 9;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            //
            // columnEvent
            //
            this.columnEvent.Text = "Event";
            this.columnEvent.Width = 280;
            //
            // columnValues
            //
            this.columnValues.Text = "Event Data";
            this.columnValues.Width = 580;
            //
            // sftStyle1
            //
            this.sftStyle1.Contents = "<xml><Information Version=\"3.0.0.0\" License=\"STY0000000\" LicenseKey=\"484227031998" +
    "5633536\" ControlType=\"SftStyle\" /></xml>";
            this.sftStyle1.DarkMode = Softelvdm.SftStyleNET.Controls.DarkModeEnum.Off;
            this.sftStyle1.DarkModeChanged += new System.EventHandler(this.sftStyle1_DarkModeChanged);
            this.sftStyle1.HighContrastChanged += new System.EventHandler(this.sftStyle1_HighContrastChanged);
            this.sftStyle1.Styling += new System.EventHandler<Softelvdm.SftStyleNET.StylingEventArgs>(this.sftStyle1_Styling);
            this.sftStyle1.Scaling += new System.EventHandler<Softelvdm.SftStyleNET.ScalingEventArgs>(this.sftStyle1_Scaling);
            //
            // sftColorDialog1
            //
            this.sftColorDialog1.AllowAlpha = true;
            this.sftColorDialog1.Contents = "<xml><Information Version=\"3.0.0.0\" License=\"STY0000000\" LicenseKey=\"484227031998" +
    "5633536\" ControlType=\"SftColorDialog\" /></xml>";
            this.sftColorDialog1.FullOpen = true;
            this.sftColorDialog1.ShowHelp = true;
            this.sftColorDialog1.HelpRequest += new System.EventHandler(this.sftColorDialog1_HelpRequest);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.sftSlider1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.sftSlider2);
            this.Controls.Add(this.checkDark);
            this.Controls.Add(this.checkLeaveList);
            this.Controls.Add(this.buttonTaskDialog);
            this.Controls.Add(this.buttonColorDialog);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.listView1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "SftStyle/NET 3.0 - Event Viewer";
            ((System.ComponentModel.ISupportInitialize)(this.sftSlider1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftSlider2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftStyle1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private Softelvdm.SftStyleNET.SftSlider sftSlider1;
        private System.Windows.Forms.Label label2;
        private Softelvdm.SftStyleNET.SftSlider sftSlider2;
        private System.Windows.Forms.CheckBox checkDark;
        private System.Windows.Forms.CheckBox checkLeaveList;
        private System.Windows.Forms.Button buttonTaskDialog;
        private System.Windows.Forms.Button buttonColorDialog;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader columnEvent;
        private System.Windows.Forms.ColumnHeader columnValues;
        private Softelvdm.SftStyleNET.SftStyle sftStyle1;
        private Softelvdm.SftStyleNET.SftColorDialog sftColorDialog1;
    }
}
