namespace STM_CanhBao
{
    partial class TuKyThuatControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TuKyThuatControl));
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblTenTu = new System.Windows.Forms.Label();
            this.checkIPWorker = new System.ComponentModel.BackgroundWorker();
            this.timerCheckIP = new System.Windows.Forms.Timer(this.components);
            this.ReconnectAdamWorker = new System.ComponentModel.BackgroundWorker();
            this.lblIODev = new System.Windows.Forms.Label();
            this.lblUpdateTime = new System.Windows.Forms.Label();
            this.lblBaoDong1 = new System.Windows.Forms.Label();
            this.picBaoDong1 = new System.Windows.Forms.PictureBox();
            this.lblBaoDong2 = new System.Windows.Forms.Label();
            this.picBaoDong2 = new System.Windows.Forms.PictureBox();
            this.picIO = new System.Windows.Forms.PictureBox();
            this.lblViTri = new System.Windows.Forms.Label();
            this.picCam2 = new System.Windows.Forms.PictureBox();
            this.lblTenCam2 = new System.Windows.Forms.Label();
            this.picCam1 = new System.Windows.Forms.PictureBox();
            this.lblTenCam1 = new System.Windows.Forms.Label();
            this.picCam3 = new System.Windows.Forms.PictureBox();
            this.lblTenCam3 = new System.Windows.Forms.Label();
            this.picCam6 = new System.Windows.Forms.PictureBox();
            this.lblTenCam6 = new System.Windows.Forms.Label();
            this.picCam5 = new System.Windows.Forms.PictureBox();
            this.lblTenCam5 = new System.Windows.Forms.Label();
            this.picCam4 = new System.Windows.Forms.PictureBox();
            this.lblTenCam4 = new System.Windows.Forms.Label();
            this.lblBaoDong3 = new System.Windows.Forms.Label();
            this.picBaoDong3 = new System.Windows.Forms.PictureBox();
            this.lblBaoDong4 = new System.Windows.Forms.Label();
            this.picBaoDong4 = new System.Windows.Forms.PictureBox();
            this.lblBaoDong5 = new System.Windows.Forms.Label();
            this.picBaoDong5 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picBaoDong1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBaoDong2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIO)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCam2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCam1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCam3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCam6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCam5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCam4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBaoDong3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBaoDong4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBaoDong5)).BeginInit();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lblTenTu
            // 
            this.lblTenTu.BackColor = System.Drawing.Color.LightGreen;
            this.lblTenTu.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenTu.ForeColor = System.Drawing.Color.Black;
            this.lblTenTu.Location = new System.Drawing.Point(-1, 0);
            this.lblTenTu.Name = "lblTenTu";
            this.lblTenTu.Size = new System.Drawing.Size(242, 39);
            this.lblTenTu.TabIndex = 239;
            this.lblTenTu.Text = "TỦ KỸ THUẬT 01";
            this.lblTenTu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // checkIPWorker
            // 
            this.checkIPWorker.WorkerReportsProgress = true;
            this.checkIPWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.checkIPWorker_DoWork);
            // 
            // timerCheckIP
            // 
            this.timerCheckIP.Enabled = true;
            this.timerCheckIP.Interval = 2000;
            this.timerCheckIP.Tick += new System.EventHandler(this.timerCheckIP_Tick);
            // 
            // ReconnectAdamWorker
            // 
            this.ReconnectAdamWorker.WorkerReportsProgress = true;
            this.ReconnectAdamWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.ReconnectAdamWorker_DoWork);
            // 
            // lblIODev
            // 
            this.lblIODev.AutoSize = true;
            this.lblIODev.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIODev.ForeColor = System.Drawing.Color.Black;
            this.lblIODev.Location = new System.Drawing.Point(37, 67);
            this.lblIODev.Name = "lblIODev";
            this.lblIODev.Size = new System.Drawing.Size(75, 19);
            this.lblIODev.TabIndex = 242;
            this.lblIODev.Text = "Thiết bị IO";
            // 
            // lblUpdateTime
            // 
            this.lblUpdateTime.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUpdateTime.ForeColor = System.Drawing.Color.Black;
            this.lblUpdateTime.Location = new System.Drawing.Point(140, 346);
            this.lblUpdateTime.Name = "lblUpdateTime";
            this.lblUpdateTime.Size = new System.Drawing.Size(99, 20);
            this.lblUpdateTime.TabIndex = 268;
            this.lblUpdateTime.Text = "HH:mm:ss";
            this.lblUpdateTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblBaoDong1
            // 
            this.lblBaoDong1.AutoSize = true;
            this.lblBaoDong1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBaoDong1.ForeColor = System.Drawing.Color.Black;
            this.lblBaoDong1.Location = new System.Drawing.Point(37, 92);
            this.lblBaoDong1.Name = "lblBaoDong1";
            this.lblBaoDong1.Size = new System.Drawing.Size(125, 19);
            this.lblBaoDong1.TabIndex = 269;
            this.lblBaoDong1.Text = "Tên bộ báo động 1";
            this.lblBaoDong1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // picBaoDong1
            // 
            this.picBaoDong1.Image = global::STM_CanhBao1.Properties.Resources.NA;
            this.picBaoDong1.Location = new System.Drawing.Point(9, 87);
            this.picBaoDong1.Name = "picBaoDong1";
            this.picBaoDong1.Size = new System.Drawing.Size(25, 25);
            this.picBaoDong1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picBaoDong1.TabIndex = 271;
            this.picBaoDong1.TabStop = false;
            // 
            // lblBaoDong2
            // 
            this.lblBaoDong2.AutoSize = true;
            this.lblBaoDong2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBaoDong2.ForeColor = System.Drawing.Color.Black;
            this.lblBaoDong2.Location = new System.Drawing.Point(37, 116);
            this.lblBaoDong2.Name = "lblBaoDong2";
            this.lblBaoDong2.Size = new System.Drawing.Size(125, 19);
            this.lblBaoDong2.TabIndex = 275;
            this.lblBaoDong2.Text = "Tên bộ báo động 2";
            // 
            // picBaoDong2
            // 
            this.picBaoDong2.Image = ((System.Drawing.Image)(resources.GetObject("picBaoDong2.Image")));
            this.picBaoDong2.Location = new System.Drawing.Point(9, 111);
            this.picBaoDong2.Name = "picBaoDong2";
            this.picBaoDong2.Size = new System.Drawing.Size(25, 25);
            this.picBaoDong2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picBaoDong2.TabIndex = 277;
            this.picBaoDong2.TabStop = false;
            // 
            // picIO
            // 
            this.picIO.Image = global::STM_CanhBao1.Properties.Resources.NA;
            this.picIO.Location = new System.Drawing.Point(9, 64);
            this.picIO.Name = "picIO";
            this.picIO.Size = new System.Drawing.Size(25, 25);
            this.picIO.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picIO.TabIndex = 278;
            this.picIO.TabStop = false;
            // 
            // lblViTri
            // 
            this.lblViTri.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblViTri.ForeColor = System.Drawing.Color.Black;
            this.lblViTri.Location = new System.Drawing.Point(-1, 39);
            this.lblViTri.Name = "lblViTri";
            this.lblViTri.Size = new System.Drawing.Size(242, 20);
            this.lblViTri.TabIndex = 284;
            this.lblViTri.Text = "...";
            this.lblViTri.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // picCam2
            // 
            this.picCam2.Image = ((System.Drawing.Image)(resources.GetObject("picCam2.Image")));
            this.picCam2.Location = new System.Drawing.Point(9, 232);
            this.picCam2.Name = "picCam2";
            this.picCam2.Size = new System.Drawing.Size(25, 25);
            this.picCam2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picCam2.TabIndex = 288;
            this.picCam2.TabStop = false;
            // 
            // lblTenCam2
            // 
            this.lblTenCam2.AutoSize = true;
            this.lblTenCam2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenCam2.ForeColor = System.Drawing.Color.Black;
            this.lblTenCam2.Location = new System.Drawing.Point(37, 237);
            this.lblTenCam2.Name = "lblTenCam2";
            this.lblTenCam2.Size = new System.Drawing.Size(73, 19);
            this.lblTenCam2.TabIndex = 287;
            this.lblTenCam2.Text = "Tên cam 2";
            // 
            // picCam1
            // 
            this.picCam1.Image = ((System.Drawing.Image)(resources.GetObject("picCam1.Image")));
            this.picCam1.Location = new System.Drawing.Point(9, 208);
            this.picCam1.Name = "picCam1";
            this.picCam1.Size = new System.Drawing.Size(25, 25);
            this.picCam1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picCam1.TabIndex = 286;
            this.picCam1.TabStop = false;
            // 
            // lblTenCam1
            // 
            this.lblTenCam1.AutoSize = true;
            this.lblTenCam1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenCam1.ForeColor = System.Drawing.Color.Black;
            this.lblTenCam1.Location = new System.Drawing.Point(37, 213);
            this.lblTenCam1.Name = "lblTenCam1";
            this.lblTenCam1.Size = new System.Drawing.Size(73, 19);
            this.lblTenCam1.TabIndex = 285;
            this.lblTenCam1.Text = "Tên cam 1";
            this.lblTenCam1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // picCam3
            // 
            this.picCam3.Image = ((System.Drawing.Image)(resources.GetObject("picCam3.Image")));
            this.picCam3.Location = new System.Drawing.Point(9, 256);
            this.picCam3.Name = "picCam3";
            this.picCam3.Size = new System.Drawing.Size(25, 25);
            this.picCam3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picCam3.TabIndex = 290;
            this.picCam3.TabStop = false;
            // 
            // lblTenCam3
            // 
            this.lblTenCam3.AutoSize = true;
            this.lblTenCam3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenCam3.ForeColor = System.Drawing.Color.Black;
            this.lblTenCam3.Location = new System.Drawing.Point(37, 261);
            this.lblTenCam3.Name = "lblTenCam3";
            this.lblTenCam3.Size = new System.Drawing.Size(73, 19);
            this.lblTenCam3.TabIndex = 289;
            this.lblTenCam3.Text = "Tên cam 3";
            // 
            // picCam6
            // 
            this.picCam6.Image = ((System.Drawing.Image)(resources.GetObject("picCam6.Image")));
            this.picCam6.Location = new System.Drawing.Point(9, 329);
            this.picCam6.Name = "picCam6";
            this.picCam6.Size = new System.Drawing.Size(25, 25);
            this.picCam6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picCam6.TabIndex = 296;
            this.picCam6.TabStop = false;
            // 
            // lblTenCam6
            // 
            this.lblTenCam6.AutoSize = true;
            this.lblTenCam6.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenCam6.ForeColor = System.Drawing.Color.Black;
            this.lblTenCam6.Location = new System.Drawing.Point(37, 334);
            this.lblTenCam6.Name = "lblTenCam6";
            this.lblTenCam6.Size = new System.Drawing.Size(73, 19);
            this.lblTenCam6.TabIndex = 295;
            this.lblTenCam6.Text = "Tên cam 6";
            // 
            // picCam5
            // 
            this.picCam5.Image = ((System.Drawing.Image)(resources.GetObject("picCam5.Image")));
            this.picCam5.Location = new System.Drawing.Point(9, 305);
            this.picCam5.Name = "picCam5";
            this.picCam5.Size = new System.Drawing.Size(25, 25);
            this.picCam5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picCam5.TabIndex = 294;
            this.picCam5.TabStop = false;
            // 
            // lblTenCam5
            // 
            this.lblTenCam5.AutoSize = true;
            this.lblTenCam5.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenCam5.ForeColor = System.Drawing.Color.Black;
            this.lblTenCam5.Location = new System.Drawing.Point(37, 310);
            this.lblTenCam5.Name = "lblTenCam5";
            this.lblTenCam5.Size = new System.Drawing.Size(73, 19);
            this.lblTenCam5.TabIndex = 293;
            this.lblTenCam5.Text = "Tên cam 5";
            // 
            // picCam4
            // 
            this.picCam4.Image = ((System.Drawing.Image)(resources.GetObject("picCam4.Image")));
            this.picCam4.Location = new System.Drawing.Point(9, 281);
            this.picCam4.Name = "picCam4";
            this.picCam4.Size = new System.Drawing.Size(25, 25);
            this.picCam4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picCam4.TabIndex = 292;
            this.picCam4.TabStop = false;
            // 
            // lblTenCam4
            // 
            this.lblTenCam4.AutoSize = true;
            this.lblTenCam4.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenCam4.ForeColor = System.Drawing.Color.Black;
            this.lblTenCam4.Location = new System.Drawing.Point(37, 286);
            this.lblTenCam4.Name = "lblTenCam4";
            this.lblTenCam4.Size = new System.Drawing.Size(73, 19);
            this.lblTenCam4.TabIndex = 291;
            this.lblTenCam4.Text = "Tên cam 4";
            this.lblTenCam4.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblBaoDong3
            // 
            this.lblBaoDong3.AutoSize = true;
            this.lblBaoDong3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBaoDong3.ForeColor = System.Drawing.Color.Black;
            this.lblBaoDong3.Location = new System.Drawing.Point(37, 140);
            this.lblBaoDong3.Name = "lblBaoDong3";
            this.lblBaoDong3.Size = new System.Drawing.Size(125, 19);
            this.lblBaoDong3.TabIndex = 275;
            this.lblBaoDong3.Text = "Tên bộ báo động 3";
            // 
            // picBaoDong3
            // 
            this.picBaoDong3.Image = ((System.Drawing.Image)(resources.GetObject("picBaoDong3.Image")));
            this.picBaoDong3.Location = new System.Drawing.Point(9, 135);
            this.picBaoDong3.Name = "picBaoDong3";
            this.picBaoDong3.Size = new System.Drawing.Size(25, 25);
            this.picBaoDong3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picBaoDong3.TabIndex = 277;
            this.picBaoDong3.TabStop = false;
            // 
            // lblBaoDong4
            // 
            this.lblBaoDong4.AutoSize = true;
            this.lblBaoDong4.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBaoDong4.ForeColor = System.Drawing.Color.Black;
            this.lblBaoDong4.Location = new System.Drawing.Point(37, 165);
            this.lblBaoDong4.Name = "lblBaoDong4";
            this.lblBaoDong4.Size = new System.Drawing.Size(125, 19);
            this.lblBaoDong4.TabIndex = 275;
            this.lblBaoDong4.Text = "Tên bộ báo động 4";
            // 
            // picBaoDong4
            // 
            this.picBaoDong4.Image = ((System.Drawing.Image)(resources.GetObject("picBaoDong4.Image")));
            this.picBaoDong4.Location = new System.Drawing.Point(9, 160);
            this.picBaoDong4.Name = "picBaoDong4";
            this.picBaoDong4.Size = new System.Drawing.Size(25, 25);
            this.picBaoDong4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picBaoDong4.TabIndex = 277;
            this.picBaoDong4.TabStop = false;
            // 
            // lblBaoDong5
            // 
            this.lblBaoDong5.AutoSize = true;
            this.lblBaoDong5.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBaoDong5.ForeColor = System.Drawing.Color.Black;
            this.lblBaoDong5.Location = new System.Drawing.Point(37, 189);
            this.lblBaoDong5.Name = "lblBaoDong5";
            this.lblBaoDong5.Size = new System.Drawing.Size(125, 19);
            this.lblBaoDong5.TabIndex = 275;
            this.lblBaoDong5.Text = "Tên bộ báo động 5";
            // 
            // picBaoDong5
            // 
            this.picBaoDong5.Image = ((System.Drawing.Image)(resources.GetObject("picBaoDong5.Image")));
            this.picBaoDong5.Location = new System.Drawing.Point(9, 184);
            this.picBaoDong5.Name = "picBaoDong5";
            this.picBaoDong5.Size = new System.Drawing.Size(25, 25);
            this.picBaoDong5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picBaoDong5.TabIndex = 277;
            this.picBaoDong5.TabStop = false;
            // 
            // TuKyThuatControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.picCam6);
            this.Controls.Add(this.lblTenCam6);
            this.Controls.Add(this.picCam5);
            this.Controls.Add(this.lblTenCam5);
            this.Controls.Add(this.picCam4);
            this.Controls.Add(this.lblTenCam4);
            this.Controls.Add(this.picCam3);
            this.Controls.Add(this.lblTenCam3);
            this.Controls.Add(this.picCam2);
            this.Controls.Add(this.lblTenCam2);
            this.Controls.Add(this.picCam1);
            this.Controls.Add(this.lblTenCam1);
            this.Controls.Add(this.lblViTri);
            this.Controls.Add(this.picIO);
            this.Controls.Add(this.picBaoDong5);
            this.Controls.Add(this.lblBaoDong5);
            this.Controls.Add(this.picBaoDong3);
            this.Controls.Add(this.picBaoDong4);
            this.Controls.Add(this.lblBaoDong3);
            this.Controls.Add(this.lblBaoDong4);
            this.Controls.Add(this.picBaoDong2);
            this.Controls.Add(this.lblBaoDong2);
            this.Controls.Add(this.picBaoDong1);
            this.Controls.Add(this.lblBaoDong1);
            this.Controls.Add(this.lblUpdateTime);
            this.Controls.Add(this.lblIODev);
            this.Controls.Add(this.lblTenTu);
            this.Name = "TuKyThuatControl";
            this.Size = new System.Drawing.Size(242, 370);
            ((System.ComponentModel.ISupportInitialize)(this.picBaoDong1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBaoDong2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIO)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCam2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCam1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCam3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCam6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCam5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCam4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBaoDong3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBaoDong4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBaoDong5)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        public System.Windows.Forms.Label lblTenTu;
        private System.ComponentModel.BackgroundWorker checkIPWorker;
        private System.Windows.Forms.Timer timerCheckIP;
        private System.ComponentModel.BackgroundWorker ReconnectAdamWorker;
        public System.Windows.Forms.Label lblIODev;
        public System.Windows.Forms.Label lblUpdateTime;
        public System.Windows.Forms.Label lblBaoDong1;
        public System.Windows.Forms.PictureBox picBaoDong1;
        public System.Windows.Forms.Label lblBaoDong2;
        public System.Windows.Forms.PictureBox picBaoDong2;
        public System.Windows.Forms.PictureBox picIO;
        public System.Windows.Forms.Label lblViTri;
        public System.Windows.Forms.PictureBox picCam2;
        public System.Windows.Forms.Label lblTenCam2;
        public System.Windows.Forms.PictureBox picCam1;
        public System.Windows.Forms.Label lblTenCam1;
        public System.Windows.Forms.PictureBox picCam3;
        public System.Windows.Forms.Label lblTenCam3;
        public System.Windows.Forms.PictureBox picCam6;
        public System.Windows.Forms.Label lblTenCam6;
        public System.Windows.Forms.PictureBox picCam5;
        public System.Windows.Forms.Label lblTenCam5;
        public System.Windows.Forms.PictureBox picCam4;
        public System.Windows.Forms.Label lblTenCam4;
        public System.Windows.Forms.Label lblBaoDong3;
        public System.Windows.Forms.PictureBox picBaoDong3;
        public System.Windows.Forms.Label lblBaoDong4;
        public System.Windows.Forms.PictureBox picBaoDong4;
        public System.Windows.Forms.Label lblBaoDong5;
        public System.Windows.Forms.PictureBox picBaoDong5;
    }
}
