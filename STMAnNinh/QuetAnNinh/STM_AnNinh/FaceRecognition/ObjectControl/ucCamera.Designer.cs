namespace STM_AnNinh
{
    partial class ucCamera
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
            this.panelCamera = new System.Windows.Forms.Panel();
            this.panelInfo = new System.Windows.Forms.Panel();
            this.lnkDangKyXe = new System.Windows.Forms.LinkLabel();
            this.lblMotionLevel1 = new System.Windows.Forms.Label();
            this.labelDetectionTime1 = new System.Windows.Forms.Label();
            this.labelCameraName = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.SaveBSDatabaseWorker = new System.ComponentModel.BackgroundWorker();
            this.backgroundWorkerMotion1 = new System.ComponentModel.BackgroundWorker();
            this.syncImageWorker1 = new System.ComponentModel.BackgroundWorker();
            this.XuLyWorker = new System.ComponentModel.BackgroundWorker();
            this.timerXuLy = new System.Windows.Forms.Timer(this.components);
            this.panelInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelCamera
            // 
            this.panelCamera.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCamera.Location = new System.Drawing.Point(0, 0);
            this.panelCamera.Name = "panelCamera";
            this.panelCamera.Size = new System.Drawing.Size(220, 198);
            this.panelCamera.TabIndex = 0;
            // 
            // panelInfo
            // 
            this.panelInfo.Controls.Add(this.lnkDangKyXe);
            this.panelInfo.Controls.Add(this.lblMotionLevel1);
            this.panelInfo.Controls.Add(this.labelDetectionTime1);
            this.panelInfo.Controls.Add(this.labelCameraName);
            this.panelInfo.Controls.Add(this.button1);
            this.panelInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelInfo.Location = new System.Drawing.Point(0, 198);
            this.panelInfo.Name = "panelInfo";
            this.panelInfo.Size = new System.Drawing.Size(220, 16);
            this.panelInfo.TabIndex = 1;
            // 
            // lnkDangKyXe
            // 
            this.lnkDangKyXe.AutoSize = true;
            this.lnkDangKyXe.Dock = System.Windows.Forms.DockStyle.Right;
            this.lnkDangKyXe.Location = new System.Drawing.Point(143, 0);
            this.lnkDangKyXe.Name = "lnkDangKyXe";
            this.lnkDangKyXe.Size = new System.Drawing.Size(61, 13);
            this.lnkDangKyXe.TabIndex = 5;
            this.lnkDangKyXe.TabStop = true;
            this.lnkDangKyXe.Text = "Đăng ký xe";
            this.lnkDangKyXe.Visible = false;
            this.lnkDangKyXe.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkDangKyXe_LinkClicked);
            // 
            // lblMotionLevel1
            // 
            this.lblMotionLevel1.AutoSize = true;
            this.lblMotionLevel1.Location = new System.Drawing.Point(109, 2);
            this.lblMotionLevel1.Name = "lblMotionLevel1";
            this.lblMotionLevel1.Size = new System.Drawing.Size(38, 13);
            this.lblMotionLevel1.TabIndex = 3;
            this.lblMotionLevel1.Text = "m: 0/0";
            // 
            // labelDetectionTime1
            // 
            this.labelDetectionTime1.AutoSize = true;
            this.labelDetectionTime1.Location = new System.Drawing.Point(70, 2);
            this.labelDetectionTime1.Name = "labelDetectionTime1";
            this.labelDetectionTime1.Size = new System.Drawing.Size(28, 13);
            this.labelDetectionTime1.TabIndex = 2;
            this.labelDetectionTime1.Text = "dt: 0";
            // 
            // labelCameraName
            // 
            this.labelCameraName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCameraName.Location = new System.Drawing.Point(0, 0);
            this.labelCameraName.Name = "labelCameraName";
            this.labelCameraName.Size = new System.Drawing.Size(204, 16);
            this.labelCameraName.TabIndex = 0;
            this.labelCameraName.Text = "cam1";
            this.labelCameraName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // button1
            // 
            this.button1.Dock = System.Windows.Forms.DockStyle.Right;
            this.button1.Location = new System.Drawing.Point(204, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(16, 16);
            this.button1.TabIndex = 4;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // SaveBSDatabaseWorker
            // 
            this.SaveBSDatabaseWorker.WorkerSupportsCancellation = true;
            this.SaveBSDatabaseWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.SaveBSDatabaseWorker_DoWork);
            // 
            // backgroundWorkerMotion1
            // 
            this.backgroundWorkerMotion1.WorkerSupportsCancellation = true;
            this.backgroundWorkerMotion1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorkerMotion1_DoWork);
            // 
            // syncImageWorker1
            // 
            this.syncImageWorker1.WorkerSupportsCancellation = true;
            this.syncImageWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.syncImageWorker1_DoWork);
            // 
            // XuLyWorker
            // 
            this.XuLyWorker.WorkerSupportsCancellation = true;
            this.XuLyWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.XuLyWorker_DoWork);
            // 
            // timerXuLy
            // 
            this.timerXuLy.Enabled = true;
            this.timerXuLy.Tick += new System.EventHandler(this.timerXuLy_Tick);
            // 
            // ucCamera
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.panelCamera);
            this.Controls.Add(this.panelInfo);
            this.Name = "ucCamera";
            this.Size = new System.Drawing.Size(220, 214);
            this.Load += new System.EventHandler(this.ucCamera_Load);
            this.panelInfo.ResumeLayout(false);
            this.panelInfo.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelCamera;
        private System.Windows.Forms.Panel panelInfo;
        private System.Windows.Forms.Label labelCameraName;
        private System.ComponentModel.BackgroundWorker SaveBSDatabaseWorker;
        private System.ComponentModel.BackgroundWorker backgroundWorkerMotion1;
        private System.Windows.Forms.Label lblMotionLevel1;
        private System.Windows.Forms.Label labelDetectionTime1;
        private System.ComponentModel.BackgroundWorker syncImageWorker1;
        private System.ComponentModel.BackgroundWorker XuLyWorker;
        private System.Windows.Forms.Timer timerXuLy;
        private System.Windows.Forms.LinkLabel lnkDangKyXe;
        private System.Windows.Forms.Button button1;
    }
}
