namespace ImageDownScaler
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            openFileDialog1 = new OpenFileDialog();
            browseImageBtn = new Button();
            browsedImageLbl = new Label();
            groupBox1 = new GroupBox();
            DownScaleLbl = new Label();
            numericFactor = new NumericUpDown();
            groupBox2 = new GroupBox();
            LinearElapsedLbl = new Label();
            LinearStartBtn = new Button();
            MultiCancelBtn = new Button();
            SaveImgBtn = new Button();
            groupBox3 = new GroupBox();
            MultiElapsedLbl = new Label();
            StartMultiDownscaling = new Button();
            label1 = new Label();
            numericCoreCount = new NumericUpDown();
            progressBar1 = new ProgressBar();
            SaveImgLbl = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericFactor).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericCoreCount).BeginInit();
            SuspendLayout();
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // browseImageBtn
            // 
            browseImageBtn.BackColor = SystemColors.ActiveCaption;
            browseImageBtn.BackgroundImageLayout = ImageLayout.None;
            browseImageBtn.FlatStyle = FlatStyle.Flat;
            browseImageBtn.Font = new Font("Segoe UI Symbol", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            browseImageBtn.Location = new Point(8, 56);
            browseImageBtn.Name = "browseImageBtn";
            browseImageBtn.Size = new Size(740, 37);
            browseImageBtn.TabIndex = 0;
            browseImageBtn.Text = "Browse image..";
            browseImageBtn.UseVisualStyleBackColor = false;
            browseImageBtn.Click += browseImageBtn_Click;
            // 
            // browsedImageLbl
            // 
            browsedImageLbl.AutoSize = true;
            browsedImageLbl.Font = new Font("Microsoft JhengHei UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            browsedImageLbl.Location = new Point(6, 30);
            browsedImageLbl.Name = "browsedImageLbl";
            browsedImageLbl.Size = new Size(168, 22);
            browsedImageLbl.TabIndex = 1;
            browsedImageLbl.Text = "Image loaded from:";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.InactiveCaption;
            groupBox1.Controls.Add(browsedImageLbl);
            groupBox1.Controls.Add(browseImageBtn);
            groupBox1.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(756, 101);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Load the image";
            // 
            // DownScaleLbl
            // 
            DownScaleLbl.AutoSize = true;
            DownScaleLbl.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DownScaleLbl.Location = new Point(16, 119);
            DownScaleLbl.Name = "DownScaleLbl";
            DownScaleLbl.Size = new Size(275, 25);
            DownScaleLbl.TabIndex = 4;
            DownScaleLbl.Text = "Set downscaling factor (%):";
            // 
            // numericFactor
            // 
            numericFactor.Font = new Font("Microsoft JhengHei UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numericFactor.Location = new Point(293, 119);
            numericFactor.Name = "numericFactor";
            numericFactor.ReadOnly = true;
            numericFactor.Size = new Size(475, 29);
            numericFactor.TabIndex = 4;
            numericFactor.TextAlign = HorizontalAlignment.Center;
            numericFactor.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.InactiveCaption;
            groupBox2.Controls.Add(LinearElapsedLbl);
            groupBox2.Controls.Add(LinearStartBtn);
            groupBox2.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(12, 153);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(756, 103);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Linear functionality";
            // 
            // LinearElapsedLbl
            // 
            LinearElapsedLbl.AutoSize = true;
            LinearElapsedLbl.Font = new Font("Microsoft JhengHei UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LinearElapsedLbl.Location = new Point(6, 72);
            LinearElapsedLbl.Name = "LinearElapsedLbl";
            LinearElapsedLbl.Size = new Size(267, 22);
            LinearElapsedLbl.TabIndex = 4;
            LinearElapsedLbl.Text = "Elapsed time to downscale (ms): ";
            // 
            // LinearStartBtn
            // 
            LinearStartBtn.BackColor = SystemColors.ActiveCaption;
            LinearStartBtn.BackgroundImageLayout = ImageLayout.None;
            LinearStartBtn.FlatStyle = FlatStyle.Flat;
            LinearStartBtn.Font = new Font("Segoe UI Symbol", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LinearStartBtn.Location = new Point(6, 33);
            LinearStartBtn.Name = "LinearStartBtn";
            LinearStartBtn.Size = new Size(742, 36);
            LinearStartBtn.TabIndex = 4;
            LinearStartBtn.Text = "Start downscaling";
            LinearStartBtn.UseVisualStyleBackColor = false;
            LinearStartBtn.Click += LinearStartBtn_Click;
            // 
            // MultiCancelBtn
            // 
            MultiCancelBtn.BackColor = SystemColors.ActiveCaption;
            MultiCancelBtn.BackgroundImageLayout = ImageLayout.None;
            MultiCancelBtn.FlatStyle = FlatStyle.Flat;
            MultiCancelBtn.Font = new Font("Segoe UI Symbol", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            MultiCancelBtn.Location = new Point(371, 69);
            MultiCancelBtn.Name = "MultiCancelBtn";
            MultiCancelBtn.Size = new Size(379, 36);
            MultiCancelBtn.TabIndex = 5;
            MultiCancelBtn.Text = "Cancel";
            MultiCancelBtn.UseVisualStyleBackColor = false;
            MultiCancelBtn.Click += MultiCancelBtn_Click;
            // 
            // SaveImgBtn
            // 
            SaveImgBtn.BackColor = SystemColors.InactiveCaption;
            SaveImgBtn.BackgroundImageLayout = ImageLayout.None;
            SaveImgBtn.FlatStyle = FlatStyle.Flat;
            SaveImgBtn.Font = new Font("Segoe UI Symbol", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SaveImgBtn.Location = new Point(12, 451);
            SaveImgBtn.Name = "SaveImgBtn";
            SaveImgBtn.Size = new Size(756, 40);
            SaveImgBtn.TabIndex = 4;
            SaveImgBtn.Text = "Save the image";
            SaveImgBtn.UseVisualStyleBackColor = false;
            SaveImgBtn.Click += SaveImgBtn_Click;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = SystemColors.InactiveCaption;
            groupBox3.Controls.Add(MultiElapsedLbl);
            groupBox3.Controls.Add(StartMultiDownscaling);
            groupBox3.Controls.Add(label1);
            groupBox3.Controls.Add(MultiCancelBtn);
            groupBox3.Controls.Add(numericCoreCount);
            groupBox3.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(12, 261);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(756, 138);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            groupBox3.Text = "Multi-threaded functionality";
            groupBox3.Enter += groupBox3_Enter;
            // 
            // MultiElapsedLbl
            // 
            MultiElapsedLbl.AutoSize = true;
            MultiElapsedLbl.Font = new Font("Microsoft JhengHei UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MultiElapsedLbl.Location = new Point(8, 111);
            MultiElapsedLbl.Name = "MultiElapsedLbl";
            MultiElapsedLbl.Size = new Size(267, 22);
            MultiElapsedLbl.TabIndex = 7;
            MultiElapsedLbl.Text = "Elapsed time to downscale (ms): ";
            MultiElapsedLbl.Click += MultiElapsedLbl_Click;
            // 
            // StartMultiDownscaling
            // 
            StartMultiDownscaling.BackColor = SystemColors.ActiveCaption;
            StartMultiDownscaling.BackgroundImageLayout = ImageLayout.None;
            StartMultiDownscaling.FlatStyle = FlatStyle.Flat;
            StartMultiDownscaling.Font = new Font("Segoe UI Symbol", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            StartMultiDownscaling.Location = new Point(8, 69);
            StartMultiDownscaling.Name = "StartMultiDownscaling";
            StartMultiDownscaling.Size = new Size(350, 36);
            StartMultiDownscaling.TabIndex = 6;
            StartMultiDownscaling.Text = "Start multi-downscaling";
            StartMultiDownscaling.UseVisualStyleBackColor = false;
            StartMultiDownscaling.Click += StartMultiDownscaling_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft JhengHei UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(8, 35);
            label1.Name = "label1";
            label1.Size = new Size(275, 22);
            label1.TabIndex = 1;
            label1.Text = "Set amount of cores to work with:";
            // 
            // numericCoreCount
            // 
            numericCoreCount.Font = new Font("Microsoft JhengHei UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numericCoreCount.Location = new Point(281, 33);
            numericCoreCount.Name = "numericCoreCount";
            numericCoreCount.ReadOnly = true;
            numericCoreCount.Size = new Size(469, 29);
            numericCoreCount.TabIndex = 0;
            numericCoreCount.TextAlign = HorizontalAlignment.Center;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(12, 406);
            progressBar1.MarqueeAnimationSpeed = 10;
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(756, 40);
            progressBar1.Step = 5;
            progressBar1.TabIndex = 7;
            progressBar1.Click += progressBar1_Click;
            // 
            // SaveImgLbl
            // 
            SaveImgLbl.AutoSize = true;
            SaveImgLbl.Font = new Font("Microsoft JhengHei UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SaveImgLbl.Location = new Point(12, 461);
            SaveImgLbl.Name = "SaveImgLbl";
            SaveImgLbl.Size = new Size(174, 22);
            SaveImgLbl.TabIndex = 8;
            SaveImgLbl.Text = "Image was saved in:";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(778, 499);
            Controls.Add(DownScaleLbl);
            Controls.Add(SaveImgLbl);
            Controls.Add(progressBar1);
            Controls.Add(numericFactor);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(SaveImgBtn);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MaximumSize = new Size(800, 550);
            MdiChildrenMinimizedAnchorBottom = false;
            MinimumSize = new Size(800, 550);
            Name = "MainForm";
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Image Downscaler";
            Load += MainForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericFactor).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericCoreCount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private OpenFileDialog openFileDialog1;
        private Button browseImageBtn;
        private Label browsedImageLbl;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label DownScaleLbl;
        private NumericUpDown numericFactor;
        private Button LinearStartBtn;
        private Button SaveImgBtn;
        private Label LinearElapsedLbl;
        private Button MultiCancelBtn;
        private GroupBox groupBox3;
        private Label label1;
        private NumericUpDown numericCoreCount;
        private Button StartMultiDownscaling;
        private Label MultiElapsedLbl;
        private ProgressBar progressBar1;
        private Label SaveImgLbl;
    }
}
