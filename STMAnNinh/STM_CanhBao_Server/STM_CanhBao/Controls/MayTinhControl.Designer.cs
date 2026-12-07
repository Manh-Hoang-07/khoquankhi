namespace STM_CanhBao.Controls
{
    partial class MayTinhControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MayTinhControl));
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblMaSoMay = new System.Windows.Forms.Label();
            this.checkIPWorker = new System.ComponentModel.BackgroundWorker();
            this.timerCheckIP = new System.Windows.Forms.Timer(this.components);
            this.lblUpdateTime = new System.Windows.Forms.Label();
            this.lblTenMayTinh = new System.Windows.Forms.Label();
            this.lblPhanMem1 = new System.Windows.Forms.Label();
            this.lblIPMayTinh = new System.Windows.Forms.Label();
            this.lblPhanMem2 = new System.Windows.Forms.Label();
            this.lblCPU = new System.Windows.Forms.Label();
            this.lblRam = new System.Windows.Forms.Label();
            this.lblPhanMem3 = new System.Windows.Forms.Label();
            this.lblDiskSSD = new System.Windows.Forms.Label();
            this.lblDiskData = new System.Windows.Forms.Label();
            this.picIO = new System.Windows.Forms.PictureBox();
            this.lblNetworkUpload = new System.Windows.Forms.Label();
            this.lblNetworkDownload = new System.Windows.Forms.Label();
            this.LayThongTinTuSQLWorker = new System.ComponentModel.BackgroundWorker();
            ((System.ComponentModel.ISupportInitialize)(this.picIO)).BeginInit();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lblMaSoMay
            // 
            this.lblMaSoMay.BackColor = System.Drawing.Color.LightGreen;
            this.lblMaSoMay.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaSoMay.ForeColor = System.Drawing.Color.Black;
            this.lblMaSoMay.Location = new System.Drawing.Point(-1, 0);
            this.lblMaSoMay.Name = "lblMaSoMay";
            this.lblMaSoMay.Size = new System.Drawing.Size(265, 39);
            this.lblMaSoMay.TabIndex = 239;
            this.lblMaSoMay.Text = "MÁY TÍNH 01";
            this.lblMaSoMay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            // lblUpdateTime
            // 
            this.lblUpdateTime.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUpdateTime.ForeColor = System.Drawing.Color.Black;
            this.lblUpdateTime.Location = new System.Drawing.Point(162, 282);
            this.lblUpdateTime.Name = "lblUpdateTime";
            this.lblUpdateTime.Size = new System.Drawing.Size(99, 20);
            this.lblUpdateTime.TabIndex = 268;
            this.lblUpdateTime.Text = "HH:mm:ss";
            this.lblUpdateTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTenMayTinh
            // 
            this.lblTenMayTinh.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenMayTinh.ForeColor = System.Drawing.Color.Black;
            this.lblTenMayTinh.Location = new System.Drawing.Point(-1, 39);
            this.lblTenMayTinh.Name = "lblTenMayTinh";
            this.lblTenMayTinh.Size = new System.Drawing.Size(242, 20);
            this.lblTenMayTinh.TabIndex = 284;
            this.lblTenMayTinh.Text = "...";
            this.lblTenMayTinh.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPhanMem1
            // 
            this.lblPhanMem1.AutoSize = true;
            this.lblPhanMem1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhanMem1.ForeColor = System.Drawing.Color.Black;
            this.lblPhanMem1.Location = new System.Drawing.Point(7, 194);
            this.lblPhanMem1.Name = "lblPhanMem1";
            this.lblPhanMem1.Size = new System.Drawing.Size(84, 19);
            this.lblPhanMem1.TabIndex = 287;
            this.lblPhanMem1.Text = "Phần mềm 1";
            // 
            // lblIPMayTinh
            // 
            this.lblIPMayTinh.AutoSize = true;
            this.lblIPMayTinh.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIPMayTinh.ForeColor = System.Drawing.Color.Black;
            this.lblIPMayTinh.Location = new System.Drawing.Point(39, 74);
            this.lblIPMayTinh.Name = "lblIPMayTinh";
            this.lblIPMayTinh.Size = new System.Drawing.Size(76, 19);
            this.lblIPMayTinh.TabIndex = 285;
            this.lblIPMayTinh.Text = "IP máy tính";
            this.lblIPMayTinh.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblPhanMem2
            // 
            this.lblPhanMem2.AutoSize = true;
            this.lblPhanMem2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhanMem2.ForeColor = System.Drawing.Color.Black;
            this.lblPhanMem2.Location = new System.Drawing.Point(7, 218);
            this.lblPhanMem2.Name = "lblPhanMem2";
            this.lblPhanMem2.Size = new System.Drawing.Size(84, 19);
            this.lblPhanMem2.TabIndex = 289;
            this.lblPhanMem2.Text = "Phần mềm 2";
            // 
            // lblCPU
            // 
            this.lblCPU.AutoSize = true;
            this.lblCPU.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCPU.ForeColor = System.Drawing.Color.Black;
            this.lblCPU.Location = new System.Drawing.Point(7, 102);
            this.lblCPU.Name = "lblCPU";
            this.lblCPU.Size = new System.Drawing.Size(40, 19);
            this.lblCPU.TabIndex = 291;
            this.lblCPU.Text = "CPU";
            this.lblCPU.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblRam
            // 
            this.lblRam.AutoSize = true;
            this.lblRam.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRam.ForeColor = System.Drawing.Color.Black;
            this.lblRam.Location = new System.Drawing.Point(7, 124);
            this.lblRam.Name = "lblRam";
            this.lblRam.Size = new System.Drawing.Size(44, 19);
            this.lblRam.TabIndex = 292;
            this.lblRam.Text = "RAM";
            this.lblRam.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblPhanMem3
            // 
            this.lblPhanMem3.AutoSize = true;
            this.lblPhanMem3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhanMem3.ForeColor = System.Drawing.Color.Black;
            this.lblPhanMem3.Location = new System.Drawing.Point(7, 242);
            this.lblPhanMem3.Name = "lblPhanMem3";
            this.lblPhanMem3.Size = new System.Drawing.Size(84, 19);
            this.lblPhanMem3.TabIndex = 293;
            this.lblPhanMem3.Text = "Phần mềm 3";
            // 
            // lblDiskSSD
            // 
            this.lblDiskSSD.AutoSize = true;
            this.lblDiskSSD.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiskSSD.ForeColor = System.Drawing.Color.Black;
            this.lblDiskSSD.Location = new System.Drawing.Point(7, 147);
            this.lblDiskSSD.Name = "lblDiskSSD";
            this.lblDiskSSD.Size = new System.Drawing.Size(63, 19);
            this.lblDiskSSD.TabIndex = 294;
            this.lblDiskSSD.Text = "SSD (C)";
            this.lblDiskSSD.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblDiskData
            // 
            this.lblDiskData.AutoSize = true;
            this.lblDiskData.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiskData.ForeColor = System.Drawing.Color.Black;
            this.lblDiskData.Location = new System.Drawing.Point(7, 170);
            this.lblDiskData.Name = "lblDiskData";
            this.lblDiskData.Size = new System.Drawing.Size(72, 19);
            this.lblDiskData.TabIndex = 295;
            this.lblDiskData.Text = "DATA (D)";
            this.lblDiskData.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // picIO
            // 
            this.picIO.Image = ((System.Drawing.Image)(resources.GetObject("picIO.Image")));
            this.picIO.Location = new System.Drawing.Point(11, 69);
            this.picIO.Name = "picIO";
            this.picIO.Size = new System.Drawing.Size(25, 25);
            this.picIO.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picIO.TabIndex = 286;
            this.picIO.TabStop = false;
            // 
            // lblNetworkUpload
            // 
            this.lblNetworkUpload.AutoSize = true;
            this.lblNetworkUpload.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNetworkUpload.ForeColor = System.Drawing.Color.Black;
            this.lblNetworkUpload.Location = new System.Drawing.Point(118, 127);
            this.lblNetworkUpload.Name = "lblNetworkUpload";
            this.lblNetworkUpload.Size = new System.Drawing.Size(54, 19);
            this.lblNetworkUpload.TabIndex = 297;
            this.lblNetworkUpload.Text = "Upload";
            this.lblNetworkUpload.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblNetworkDownload
            // 
            this.lblNetworkDownload.AutoSize = true;
            this.lblNetworkDownload.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNetworkDownload.ForeColor = System.Drawing.Color.Black;
            this.lblNetworkDownload.Location = new System.Drawing.Point(118, 102);
            this.lblNetworkDownload.Name = "lblNetworkDownload";
            this.lblNetworkDownload.Size = new System.Drawing.Size(72, 19);
            this.lblNetworkDownload.TabIndex = 296;
            this.lblNetworkDownload.Text = "Download";
            this.lblNetworkDownload.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // LayThongTinTuSQLWorker
            // 
            this.LayThongTinTuSQLWorker.WorkerReportsProgress = true;
            this.LayThongTinTuSQLWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.LayThongTinTuSQLWorker_DoWork);
            // 
            // MayTinhControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.lblNetworkUpload);
            this.Controls.Add(this.lblNetworkDownload);
            this.Controls.Add(this.lblDiskData);
            this.Controls.Add(this.lblDiskSSD);
            this.Controls.Add(this.lblPhanMem3);
            this.Controls.Add(this.lblRam);
            this.Controls.Add(this.lblCPU);
            this.Controls.Add(this.lblPhanMem2);
            this.Controls.Add(this.lblPhanMem1);
            this.Controls.Add(this.picIO);
            this.Controls.Add(this.lblIPMayTinh);
            this.Controls.Add(this.lblTenMayTinh);
            this.Controls.Add(this.lblUpdateTime);
            this.Controls.Add(this.lblMaSoMay);
            this.Name = "MayTinhControl";
            this.Size = new System.Drawing.Size(262, 304);
            ((System.ComponentModel.ISupportInitialize)(this.picIO)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        public System.Windows.Forms.Label lblMaSoMay;
        private System.ComponentModel.BackgroundWorker checkIPWorker;
        private System.Windows.Forms.Timer timerCheckIP;
        public System.Windows.Forms.Label lblUpdateTime;
        public System.Windows.Forms.Label lblTenMayTinh;
        public System.Windows.Forms.Label lblPhanMem1;
        public System.Windows.Forms.PictureBox picIO;
        public System.Windows.Forms.Label lblIPMayTinh;
        public System.Windows.Forms.Label lblPhanMem2;
        public System.Windows.Forms.Label lblCPU;
        public System.Windows.Forms.Label lblRam;
        public System.Windows.Forms.Label lblPhanMem3;
        public System.Windows.Forms.Label lblDiskSSD;
        public System.Windows.Forms.Label lblDiskData;
        public System.Windows.Forms.Label lblNetworkUpload;
        public System.Windows.Forms.Label lblNetworkDownload;
        private System.ComponentModel.BackgroundWorker LayThongTinTuSQLWorker;
    }
}
