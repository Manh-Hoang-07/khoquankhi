namespace STM_CanhBao.Controls.Devices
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
            this.lblCpuCaption = new System.Windows.Forms.Label();
            this.lblRamCaption = new System.Windows.Forms.Label();
            this.lblDownloadCaption = new System.Windows.Forms.Label();
            this.lblUploadCaption = new System.Windows.Forms.Label();
            this.lblSoftware1Status = new System.Windows.Forms.Label();
            this.lblSoftware2Status = new System.Windows.Forms.Label();
            this.lblSoftware3Status = new System.Windows.Forms.Label();
            this.lblRam = new System.Windows.Forms.Label();
            this.lblPhanMem3 = new System.Windows.Forms.Label();
            this.pnlDisks = new System.Windows.Forms.FlowLayoutPanel();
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
            this.lblMaSoMay.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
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
            this.lblUpdateTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUpdateTime.Location = new System.Drawing.Point(162, 378);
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
            this.lblTenMayTinh.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTenMayTinh.Location = new System.Drawing.Point(-1, 39);
            this.lblTenMayTinh.Name = "lblTenMayTinh";
            this.lblTenMayTinh.Size = new System.Drawing.Size(262, 20);
            this.lblTenMayTinh.TabIndex = 284;
            this.lblTenMayTinh.Text = "...";
            this.lblTenMayTinh.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPhanMem1
            // 
            this.lblPhanMem1.AutoEllipsis = true;
            this.lblPhanMem1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhanMem1.ForeColor = System.Drawing.Color.Black;
            this.lblPhanMem1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPhanMem1.Location = new System.Drawing.Point(7, 292);
            this.lblPhanMem1.Name = "lblPhanMem1";
            this.lblPhanMem1.Size = new System.Drawing.Size(172, 20);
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
            this.lblPhanMem2.AutoEllipsis = true;
            this.lblPhanMem2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhanMem2.ForeColor = System.Drawing.Color.Black;
            this.lblPhanMem2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPhanMem2.Location = new System.Drawing.Point(7, 316);
            this.lblPhanMem2.Name = "lblPhanMem2";
            this.lblPhanMem2.Size = new System.Drawing.Size(172, 20);
            this.lblPhanMem2.TabIndex = 289;
            this.lblPhanMem2.Text = "Phần mềm 2";
            // 
            // lblCPU
            // 
            this.lblCPU.AutoEllipsis = true;
            this.lblCPU.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCPU.ForeColor = System.Drawing.Color.Black;
            this.lblCPU.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCPU.Location = new System.Drawing.Point(101, 102);
            this.lblCPU.Name = "lblCPU";
            this.lblCPU.Size = new System.Drawing.Size(158, 20);
            this.lblCPU.TabIndex = 291;
            this.lblCPU.Text = "-";
            // 
            // lblRam
            // 
            this.lblRam.AutoEllipsis = true;
            this.lblRam.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRam.ForeColor = System.Drawing.Color.Black;
            this.lblRam.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRam.Location = new System.Drawing.Point(101, 124);
            this.lblRam.Name = "lblRam";
            this.lblRam.Size = new System.Drawing.Size(158, 20);
            this.lblRam.TabIndex = 292;
            this.lblRam.Text = "-";
            // 
            // lblPhanMem3
            // 
            this.lblPhanMem3.AutoEllipsis = true;
            this.lblPhanMem3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhanMem3.ForeColor = System.Drawing.Color.Black;
            this.lblPhanMem3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPhanMem3.Location = new System.Drawing.Point(7, 340);
            this.lblPhanMem3.Name = "lblPhanMem3";
            this.lblPhanMem3.Size = new System.Drawing.Size(172, 20);
            this.lblPhanMem3.TabIndex = 293;
            this.lblPhanMem3.Text = "Phần mềm 3";
            // 
            // pnlDisks
            // 
            this.pnlDisks.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnlDisks.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlDisks.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDisks.Location = new System.Drawing.Point(7, 192);
            this.pnlDisks.MinimumSize = new System.Drawing.Size(252, 96);
            this.pnlDisks.Name = "pnlDisks";
            this.pnlDisks.Size = new System.Drawing.Size(252, 96);
            this.pnlDisks.TabIndex = 294;
            this.pnlDisks.WrapContents = false;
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
            this.lblNetworkUpload.AutoEllipsis = true;
            this.lblNetworkUpload.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNetworkUpload.ForeColor = System.Drawing.Color.Black;
            this.lblNetworkUpload.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNetworkUpload.Location = new System.Drawing.Point(101, 168);
            this.lblNetworkUpload.Name = "lblNetworkUpload";
            this.lblNetworkUpload.Size = new System.Drawing.Size(158, 20);
            this.lblNetworkUpload.TabIndex = 297;
            this.lblNetworkUpload.Text = "-";
            // 
            // lblNetworkDownload
            // 
            this.lblNetworkDownload.AutoEllipsis = true;
            this.lblNetworkDownload.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNetworkDownload.ForeColor = System.Drawing.Color.Black;
            this.lblNetworkDownload.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNetworkDownload.Location = new System.Drawing.Point(101, 146);
            this.lblNetworkDownload.Name = "lblNetworkDownload";
            this.lblNetworkDownload.Size = new System.Drawing.Size(158, 20);
            this.lblNetworkDownload.TabIndex = 296;
            this.lblNetworkDownload.Text = "-";
            // 
            // lblCpuCaption
            // 
            this.lblCpuCaption.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCpuCaption.ForeColor = System.Drawing.Color.Black;
            this.lblCpuCaption.Location = new System.Drawing.Point(7, 102);
            this.lblCpuCaption.Name = "lblCpuCaption";
            this.lblCpuCaption.Size = new System.Drawing.Size(94, 20);
            this.lblCpuCaption.TabIndex = 300;
            this.lblCpuCaption.Text = "CPU";
            // 
            // lblRamCaption
            // 
            this.lblRamCaption.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRamCaption.ForeColor = System.Drawing.Color.Black;
            this.lblRamCaption.Location = new System.Drawing.Point(7, 124);
            this.lblRamCaption.Name = "lblRamCaption";
            this.lblRamCaption.Size = new System.Drawing.Size(94, 20);
            this.lblRamCaption.TabIndex = 301;
            this.lblRamCaption.Text = "RAM";
            // 
            // lblDownloadCaption
            // 
            this.lblDownloadCaption.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDownloadCaption.ForeColor = System.Drawing.Color.Black;
            this.lblDownloadCaption.Location = new System.Drawing.Point(7, 146);
            this.lblDownloadCaption.Name = "lblDownloadCaption";
            this.lblDownloadCaption.Size = new System.Drawing.Size(94, 20);
            this.lblDownloadCaption.TabIndex = 302;
            this.lblDownloadCaption.Text = "Download";
            // 
            // lblUploadCaption
            // 
            this.lblUploadCaption.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUploadCaption.ForeColor = System.Drawing.Color.Black;
            this.lblUploadCaption.Location = new System.Drawing.Point(7, 168);
            this.lblUploadCaption.Name = "lblUploadCaption";
            this.lblUploadCaption.Size = new System.Drawing.Size(94, 20);
            this.lblUploadCaption.TabIndex = 303;
            this.lblUploadCaption.Text = "Upload";
            // 
            // lblSoftware1Status
            // 
            this.lblSoftware1Status.AutoEllipsis = true;
            this.lblSoftware1Status.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoftware1Status.ForeColor = System.Drawing.Color.Black;
            this.lblSoftware1Status.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSoftware1Status.Location = new System.Drawing.Point(179, 292);
            this.lblSoftware1Status.Name = "lblSoftware1Status";
            this.lblSoftware1Status.Size = new System.Drawing.Size(82, 20);
            this.lblSoftware1Status.TabIndex = 304;
            this.lblSoftware1Status.Text = "-";
            // 
            // lblSoftware2Status
            // 
            this.lblSoftware2Status.AutoEllipsis = true;
            this.lblSoftware2Status.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoftware2Status.ForeColor = System.Drawing.Color.Black;
            this.lblSoftware2Status.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSoftware2Status.Location = new System.Drawing.Point(179, 316);
            this.lblSoftware2Status.Name = "lblSoftware2Status";
            this.lblSoftware2Status.Size = new System.Drawing.Size(82, 20);
            this.lblSoftware2Status.TabIndex = 305;
            this.lblSoftware2Status.Text = "-";
            // 
            // lblSoftware3Status
            // 
            this.lblSoftware3Status.AutoEllipsis = true;
            this.lblSoftware3Status.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoftware3Status.ForeColor = System.Drawing.Color.Black;
            this.lblSoftware3Status.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSoftware3Status.Location = new System.Drawing.Point(179, 340);
            this.lblSoftware3Status.Name = "lblSoftware3Status";
            this.lblSoftware3Status.Size = new System.Drawing.Size(82, 20);
            this.lblSoftware3Status.TabIndex = 306;
            this.lblSoftware3Status.Text = "-";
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
            this.Controls.Add(this.lblCpuCaption);
            this.Controls.Add(this.lblRamCaption);
            this.Controls.Add(this.lblDownloadCaption);
            this.Controls.Add(this.lblUploadCaption);
            this.Controls.Add(this.lblSoftware1Status);
            this.Controls.Add(this.lblSoftware2Status);
            this.Controls.Add(this.lblSoftware3Status);
            this.Controls.Add(this.lblNetworkUpload);
            this.Controls.Add(this.lblNetworkDownload);
            this.Controls.Add(this.pnlDisks);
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
            this.Size = new System.Drawing.Size(262, 404);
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
        private System.Windows.Forms.FlowLayoutPanel pnlDisks;
        private System.Windows.Forms.Label lblCpuCaption;
        private System.Windows.Forms.Label lblRamCaption;
        private System.Windows.Forms.Label lblDownloadCaption;
        private System.Windows.Forms.Label lblUploadCaption;
        private System.Windows.Forms.Label lblSoftware1Status;
        private System.Windows.Forms.Label lblSoftware2Status;
        private System.Windows.Forms.Label lblSoftware3Status;
        public System.Windows.Forms.Label lblNetworkUpload;
        public System.Windows.Forms.Label lblNetworkDownload;
        private System.ComponentModel.BackgroundWorker LayThongTinTuSQLWorker;
    }
}
