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
            this.button2 = new System.Windows.Forms.Button();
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
            ((System.ComponentModel.ISupportInitialize)(this.maxDistanceUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maxAngleUpDown)).BeginInit();
            this.groupBox1.SuspendLayout();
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
            this.filesListBox.Location = new System.Drawing.Point(12, 77);
            this.filesListBox.Name = "filesListBox";
            this.filesListBox.Size = new System.Drawing.Size(332, 264);
            this.filesListBox.TabIndex = 0;
            this.filesListBox.SelectedIndexChanged += new System.EventHandler(this.filesListBox_SelectedIndexChanged);
            // 
            // addFilesButton
            // 
            this.addFilesButton.Location = new System.Drawing.Point(12, 12);
            this.addFilesButton.Name = "addFilesButton";
            this.addFilesButton.Size = new System.Drawing.Size(75, 23);
            this.addFilesButton.TabIndex = 1;
            this.addFilesButton.Text = "Add";
            this.addFilesButton.UseVisualStyleBackColor = true;
            this.addFilesButton.Click += new System.EventHandler(this.addFilesButton_Click);
            // 
            // selectedScanHdr
            // 
            this.selectedScanHdr.FormattingEnabled = true;
            this.selectedScanHdr.Location = new System.Drawing.Point(350, 77);
            this.selectedScanHdr.Name = "selectedScanHdr";
            this.selectedScanHdr.Size = new System.Drawing.Size(223, 264);
            this.selectedScanHdr.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Files list";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(347, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Statistic for selected file";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "maxDistance";
            // 
            // maxDistanceUpDown
            // 
            this.maxDistanceUpDown.DecimalPlaces = 2;
            this.maxDistanceUpDown.Increment = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.maxDistanceUpDown.Location = new System.Drawing.Point(96, 19);
            this.maxDistanceUpDown.Name = "maxDistanceUpDown";
            this.maxDistanceUpDown.Size = new System.Drawing.Size(120, 20);
            this.maxDistanceUpDown.TabIndex = 8;
            this.maxDistanceUpDown.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 43);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "maxAngle";
            // 
            // maxAngleUpDown
            // 
            this.maxAngleUpDown.DecimalPlaces = 2;
            this.maxAngleUpDown.Increment = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.maxAngleUpDown.Location = new System.Drawing.Point(96, 43);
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
            this.groupBox1.Controls.Add(this.button2);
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
            this.groupBox1.Location = new System.Drawing.Point(12, 347);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(561, 101);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Increase settings";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(243, 71);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 19;
            this.button2.Text = "Save to";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // saveToBox
            // 
            this.saveToBox.Location = new System.Drawing.Point(324, 74);
            this.saveToBox.Name = "saveToBox";
            this.saveToBox.ReadOnly = true;
            this.saveToBox.Size = new System.Drawing.Size(231, 20);
            this.saveToBox.TabIndex = 18;
            // 
            // pClsUpDown
            // 
            this.pClsUpDown.Location = new System.Drawing.Point(285, 43);
            this.pClsUpDown.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.pClsUpDown.Name = "pClsUpDown";
            this.pClsUpDown.Size = new System.Drawing.Size(120, 20);
            this.pClsUpDown.TabIndex = 16;
            this.pClsUpDown.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            // 
            // pCountUpDown
            // 
            this.pCountUpDown.Location = new System.Drawing.Point(285, 19);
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
            this.label7.Location = new System.Drawing.Point(244, 45);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(27, 13);
            this.label7.TabIndex = 14;
            this.label7.Text = "pCls";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(244, 21);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(41, 13);
            this.label6.TabIndex = 13;
            this.label6.Text = "pCount";
            // 
            // distanceAngleUpDown
            // 
            this.distanceAngleUpDown.DecimalPlaces = 2;
            this.distanceAngleUpDown.Increment = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.distanceAngleUpDown.Location = new System.Drawing.Point(96, 67);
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
            this.label5.Location = new System.Drawing.Point(7, 69);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(74, 13);
            this.label5.TabIndex = 11;
            this.label5.Text = "distanceAngle";
            // 
            // increaseButton
            // 
            this.increaseButton.Location = new System.Drawing.Point(498, 463);
            this.increaseButton.Name = "increaseButton";
            this.increaseButton.Size = new System.Drawing.Size(75, 23);
            this.increaseButton.TabIndex = 17;
            this.increaseButton.Text = "Increase";
            this.increaseButton.UseVisualStyleBackColor = true;
            this.increaseButton.Click += new System.EventHandler(this.increaseButton_Click);
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(12, 463);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(405, 23);
            this.progressBar1.TabIndex = 18;
            // 
            // ProgressLabel
            // 
            this.ProgressLabel.AutoSize = true;
            this.ProgressLabel.Location = new System.Drawing.Point(423, 468);
            this.ProgressLabel.Name = "ProgressLabel";
            this.ProgressLabel.Size = new System.Drawing.Size(12, 13);
            this.ProgressLabel.TabIndex = 19;
            this.ProgressLabel.Text = "/";
            this.ProgressLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // removeFilesButton
            // 
            this.removeFilesButton.Location = new System.Drawing.Point(93, 12);
            this.removeFilesButton.Name = "removeFilesButton";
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
            this.ClientSize = new System.Drawing.Size(585, 492);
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
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.Text = "Уплотнение ТЛС";
            ((System.ComponentModel.ISupportInitialize)(this.maxDistanceUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maxAngleUpDown)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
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
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox saveToBox;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label ProgressLabel;
        private System.Windows.Forms.Button removeFilesButton;
    }
}

