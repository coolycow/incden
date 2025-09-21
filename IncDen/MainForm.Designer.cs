namespace IncDen
{
    partial class MainForm
    {
        /// <summary>
        /// Требуется переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Обязательный метод для поддержки конструктора - не изменяйте
        /// содержимое данного метода при помощи редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.filesListBox = new System.Windows.Forms.ListBox();
            this.addFilesButton = new System.Windows.Forms.Button();
            this.selectedScanHdr = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.maxDistanceUpDown = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.maxAngleUpDown = new System.Windows.Forms.NumericUpDown();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.timeDifferenceUpDown = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.IgnoreClassesBox = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.TestModeBox = new System.Windows.Forms.CheckBox();
            this.SaveToButton = new System.Windows.Forms.Button();
            this.saveToBox = new System.Windows.Forms.TextBox();
            this.pClsUpDown = new System.Windows.Forms.NumericUpDown();
            this.pCountUpDown = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.distanceAngleUpDown = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.increaseButton = new System.Windows.Forms.Button();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.ProgressLabel = new System.Windows.Forms.Label();
            this.removeFilesButton = new System.Windows.Forms.Button();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            ((System.ComponentModel.ISupportInitialize)(this.maxDistanceUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maxAngleUpDown)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.timeDifferenceUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pClsUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pCountUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.distanceAngleUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // filesListBox
            // 
            this.filesListBox.FormattingEnabled = true;
            this.helpProvider1.SetHelpString(this.filesListBox, "Files list");
            this.filesListBox.Location = new System.Drawing.Point(12, 33);
            this.filesListBox.Name = "filesListBox";
            this.helpProvider1.SetShowHelp(this.filesListBox, true);
            this.filesListBox.Size = new System.Drawing.Size(332, 264);
            this.filesListBox.TabIndex = 0;
            this.filesListBox.SelectedIndexChanged += new System.EventHandler(this.filesListBox_SelectedIndexChanged);
            // 
            // addFilesButton
            // 
            this.helpProvider1.SetHelpString(this.addFilesButton, "Add bin-files");
            this.addFilesButton.Location = new System.Drawing.Point(61, 4);
            this.addFilesButton.Name = "addFilesButton";
            this.helpProvider1.SetShowHelp(this.addFilesButton, true);
            this.addFilesButton.Size = new System.Drawing.Size(75, 23);
            this.addFilesButton.TabIndex = 1;
            this.addFilesButton.Text = "Add";
            this.addFilesButton.UseVisualStyleBackColor = true;
            this.addFilesButton.Click += new System.EventHandler(this.addFilesButton_Click);
            // 
            // selectedScanHdr
            // 
            this.selectedScanHdr.FormattingEnabled = true;
            this.helpProvider1.SetHelpString(this.selectedScanHdr, "Information from header of selected file");
            this.selectedScanHdr.Location = new System.Drawing.Point(350, 33);
            this.selectedScanHdr.Name = "selectedScanHdr";
            this.helpProvider1.SetShowHelp(this.selectedScanHdr, true);
            this.selectedScanHdr.Size = new System.Drawing.Size(223, 264);
            this.selectedScanHdr.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Files list";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(347, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Statistic for selected file";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.helpProvider1.SetHelpString(this.label3, "Maximum distance between two neighboring points");
            this.label3.Location = new System.Drawing.Point(7, 19);
            this.label3.Name = "label3";
            this.helpProvider1.SetShowHelp(this.label3, true);
            this.label3.Size = new System.Drawing.Size(73, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Max distance:";
            // 
            // maxDistanceUpDown
            // 
            this.maxDistanceUpDown.DecimalPlaces = 2;
            this.maxDistanceUpDown.Increment = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.maxDistanceUpDown.Location = new System.Drawing.Point(96, 17);
            this.maxDistanceUpDown.Name = "maxDistanceUpDown";
            this.maxDistanceUpDown.Size = new System.Drawing.Size(120, 20);
            this.maxDistanceUpDown.TabIndex = 8;
            this.maxDistanceUpDown.Value = new decimal(new int[] {
            15,
            0,
            0,
            65536});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.helpProvider1.SetHelpString(this.label4, "Maximum angle between two neighboring points");
            this.label4.Location = new System.Drawing.Point(6, 43);
            this.label4.Name = "label4";
            this.helpProvider1.SetShowHelp(this.label4, true);
            this.label4.Size = new System.Drawing.Size(59, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Max angle:";
            // 
            // maxAngleUpDown
            // 
            this.maxAngleUpDown.DecimalPlaces = 2;
            this.maxAngleUpDown.Increment = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.maxAngleUpDown.Location = new System.Drawing.Point(96, 41);
            this.maxAngleUpDown.Maximum = new decimal(new int[] {
            90,
            0,
            0,
            0});
            this.maxAngleUpDown.Name = "maxAngleUpDown";
            this.maxAngleUpDown.Size = new System.Drawing.Size(120, 20);
            this.maxAngleUpDown.TabIndex = 10;
            this.maxAngleUpDown.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.timeDifferenceUpDown);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.IgnoreClassesBox);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.TestModeBox);
            this.groupBox1.Controls.Add(this.SaveToButton);
            this.groupBox1.Controls.Add(this.saveToBox);
            this.groupBox1.Controls.Add(this.pClsUpDown);
            this.groupBox1.Controls.Add(this.pCountUpDown);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.distanceAngleUpDown);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.maxDistanceUpDown);
            this.groupBox1.Controls.Add(this.maxAngleUpDown);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Location = new System.Drawing.Point(12, 303);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(561, 145);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Increase settings";
            // 
            // timeDifferenceUpDown
            // 
            this.timeDifferenceUpDown.DecimalPlaces = 5;
            this.timeDifferenceUpDown.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.timeDifferenceUpDown.Location = new System.Drawing.Point(294, 65);
            this.timeDifferenceUpDown.Name = "timeDifferenceUpDown";
            this.timeDifferenceUpDown.Size = new System.Drawing.Size(120, 20);
            this.timeDifferenceUpDown.TabIndex = 24;
            this.timeDifferenceUpDown.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(238, 67);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(50, 13);
            this.label9.TabIndex = 23;
            this.label9.Text = "Time diff:";
            // 
            // IgnoreClassesBox
            // 
            this.IgnoreClassesBox.Location = new System.Drawing.Point(96, 92);
            this.IgnoreClassesBox.Name = "IgnoreClassesBox";
            this.IgnoreClassesBox.Size = new System.Drawing.Size(458, 20);
            this.IgnoreClassesBox.TabIndex = 22;
            this.IgnoreClassesBox.Text = "12, 13, 202, 203";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(9, 95);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(78, 13);
            this.label8.TabIndex = 21;
            this.label8.Text = "Ignore classes:";
            // 
            // TestModeBox
            // 
            this.TestModeBox.AutoSize = true;
            this.helpProvider1.SetHelpString(this.TestModeBox, "Test mode change point\'s classes");
            this.TestModeBox.Location = new System.Drawing.Point(448, 19);
            this.TestModeBox.Name = "TestModeBox";
            this.helpProvider1.SetShowHelp(this.TestModeBox, true);
            this.TestModeBox.Size = new System.Drawing.Size(106, 17);
            this.TestModeBox.TabIndex = 20;
            this.TestModeBox.Text = "Run in test mode";
            this.TestModeBox.UseVisualStyleBackColor = true;
            // 
            // SaveToButton
            // 
            this.helpProvider1.SetHelpString(this.SaveToButton, "Save files with generated points to...");
            this.SaveToButton.Location = new System.Drawing.Point(9, 115);
            this.SaveToButton.Name = "SaveToButton";
            this.helpProvider1.SetShowHelp(this.SaveToButton, true);
            this.SaveToButton.Size = new System.Drawing.Size(75, 23);
            this.SaveToButton.TabIndex = 19;
            this.SaveToButton.Text = "Save to";
            this.SaveToButton.UseVisualStyleBackColor = true;
            this.SaveToButton.Click += new System.EventHandler(this.SaveToButton_Click);
            // 
            // saveToBox
            // 
            this.saveToBox.Location = new System.Drawing.Point(90, 118);
            this.saveToBox.Name = "saveToBox";
            this.saveToBox.ReadOnly = true;
            this.saveToBox.Size = new System.Drawing.Size(464, 20);
            this.saveToBox.TabIndex = 18;
            // 
            // pClsUpDown
            // 
            this.pClsUpDown.Location = new System.Drawing.Point(294, 41);
            this.pClsUpDown.Maximum = new decimal(new int[] {
            256,
            0,
            0,
            0});
            this.pClsUpDown.Name = "pClsUpDown";
            this.pClsUpDown.Size = new System.Drawing.Size(120, 20);
            this.pClsUpDown.TabIndex = 16;
            // 
            // pCountUpDown
            // 
            this.pCountUpDown.Location = new System.Drawing.Point(294, 17);
            this.pCountUpDown.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.pCountUpDown.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.pCountUpDown.Name = "pCountUpDown";
            this.pCountUpDown.Size = new System.Drawing.Size(120, 20);
            this.pCountUpDown.TabIndex = 15;
            this.pCountUpDown.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.helpProvider1.SetHelpString(this.label7, "Class for generated points");
            this.label7.Location = new System.Drawing.Point(238, 43);
            this.label7.Name = "label7";
            this.helpProvider1.SetShowHelp(this.label7, true);
            this.label7.Size = new System.Drawing.Size(35, 13);
            this.label7.TabIndex = 14;
            this.label7.Text = "Class:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.helpProvider1.SetHelpString(this.label6, "How many points must be added between two neighboring points");
            this.label6.Location = new System.Drawing.Point(238, 20);
            this.label6.Name = "label6";
            this.helpProvider1.SetShowHelp(this.label6, true);
            this.label6.Size = new System.Drawing.Size(49, 13);
            this.label6.TabIndex = 13;
            this.label6.Text = "Quantity:";
            // 
            // distanceAngleUpDown
            // 
            this.distanceAngleUpDown.DecimalPlaces = 2;
            this.distanceAngleUpDown.Increment = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.distanceAngleUpDown.Location = new System.Drawing.Point(96, 65);
            this.distanceAngleUpDown.Name = "distanceAngleUpDown";
            this.distanceAngleUpDown.Size = new System.Drawing.Size(120, 20);
            this.distanceAngleUpDown.TabIndex = 12;
            this.distanceAngleUpDown.Value = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.helpProvider1.SetHelpString(this.label5, "The distance at which the angle between neighboring points is ignored");
            this.label5.Location = new System.Drawing.Point(7, 67);
            this.label5.Name = "label5";
            this.helpProvider1.SetShowHelp(this.label5, true);
            this.label5.Size = new System.Drawing.Size(80, 13);
            this.label5.TabIndex = 11;
            this.label5.Text = "Angle distance:";
            // 
            // increaseButton
            // 
            this.helpProvider1.SetHelpString(this.increaseButton, "Запустить операцию увеличения количества точек");
            this.increaseButton.Location = new System.Drawing.Point(498, 454);
            this.increaseButton.Name = "increaseButton";
            this.helpProvider1.SetShowHelp(this.increaseButton, true);
            this.increaseButton.Size = new System.Drawing.Size(75, 23);
            this.increaseButton.TabIndex = 17;
            this.increaseButton.Text = "Increase";
            this.increaseButton.UseVisualStyleBackColor = true;
            this.increaseButton.Click += new System.EventHandler(this.increaseButton_Click);
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(12, 454);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(405, 23);
            this.progressBar1.TabIndex = 18;
            // 
            // ProgressLabel
            // 
            this.ProgressLabel.AutoSize = true;
            this.ProgressLabel.Location = new System.Drawing.Point(423, 459);
            this.ProgressLabel.Name = "ProgressLabel";
            this.ProgressLabel.Size = new System.Drawing.Size(12, 13);
            this.ProgressLabel.TabIndex = 19;
            this.ProgressLabel.Text = "/";
            this.ProgressLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // removeFilesButton
            // 
            this.helpProvider1.SetHelpString(this.removeFilesButton, "Remove selected bin-files");
            this.removeFilesButton.Location = new System.Drawing.Point(142, 4);
            this.removeFilesButton.Name = "removeFilesButton";
            this.helpProvider1.SetShowHelp(this.removeFilesButton, true);
            this.removeFilesButton.Size = new System.Drawing.Size(75, 23);
            this.removeFilesButton.TabIndex = 20;
            this.removeFilesButton.Text = "Remove";
            this.removeFilesButton.UseVisualStyleBackColor = true;
            this.removeFilesButton.Click += new System.EventHandler(this.removeFilesButton_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 483);
            this.Controls.Add(this.removeFilesButton);
            this.Controls.Add(this.ProgressLabel);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.increaseButton);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.selectedScanHdr);
            this.Controls.Add(this.addFilesButton);
            this.Controls.Add(this.filesListBox);
            this.HelpButton = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MainForm";
            this.Text = "Уплотнение ТЛС";
            ((System.ComponentModel.ISupportInitialize)(this.maxDistanceUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maxAngleUpDown)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.timeDifferenceUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pClsUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pCountUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.distanceAngleUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.ListBox filesListBox;
        private System.Windows.Forms.Button addFilesButton;
        private System.Windows.Forms.ListBox selectedScanHdr;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown maxDistanceUpDown;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown maxAngleUpDown;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.NumericUpDown pClsUpDown;
        private System.Windows.Forms.NumericUpDown pCountUpDown;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown distanceAngleUpDown;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button increaseButton;
        private System.Windows.Forms.Button SaveToButton;
        private System.Windows.Forms.TextBox saveToBox;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label ProgressLabel;
        private System.Windows.Forms.Button removeFilesButton;
        private System.Windows.Forms.HelpProvider helpProvider1;
        private System.Windows.Forms.CheckBox TestModeBox;
        private System.Windows.Forms.TextBox IgnoreClassesBox;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown timeDifferenceUpDown;
    }
}

