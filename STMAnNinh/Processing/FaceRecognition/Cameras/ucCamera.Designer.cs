namespace STM_AnNinh.Cameras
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
            this.panelCamera = new System.Windows.Forms.Panel();
            this.panelInfo = new System.Windows.Forms.Panel();
            this.pnlInfoText = new System.Windows.Forms.Panel();
            this.lblMotionLevel1 = new System.Windows.Forms.Label();
            this.labelDetectionTime1 = new System.Windows.Forms.Label();
            this.labelCameraName = new System.Windows.Forms.Label();
            this.btnImageSetting = new System.Windows.Forms.Button();
            this.btnQuickAdd = new FontAwesome.Sharp.IconButton();
            this.pnlButtonGap = new System.Windows.Forms.Panel();
            this.tipInfo = new System.Windows.Forms.ToolTip();
            this.SaveBSDatabaseWorker = new System.ComponentModel.BackgroundWorker();
            this.SaveParDatabaseWorker = new System.ComponentModel.BackgroundWorker();
            this.backgroundWorkerMotion1 = new System.ComponentModel.BackgroundWorker();
            this.panelInfo.SuspendLayout();
            this.pnlInfoText.SuspendLayout();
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
            this.panelInfo.Controls.Add(this.pnlInfoText);
            this.panelInfo.Controls.Add(this.btnQuickAdd);
            this.panelInfo.Controls.Add(this.pnlButtonGap);
            this.panelInfo.Controls.Add(this.btnImageSetting);
            this.panelInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelInfo.Location = new System.Drawing.Point(0, 198);
            this.panelInfo.Name = "panelInfo";
            this.panelInfo.Size = new System.Drawing.Size(220, 16);
            this.panelInfo.TabIndex = 1;
            //
            // pnlInfoText
            //
            this.pnlInfoText.Controls.Add(this.lblMotionLevel1);
            this.pnlInfoText.Controls.Add(this.labelDetectionTime1);
            this.pnlInfoText.Controls.Add(this.labelCameraName);
            this.pnlInfoText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInfoText.Location = new System.Drawing.Point(0, 0);
            this.pnlInfoText.Name = "pnlInfoText";
            this.pnlInfoText.Size = new System.Drawing.Size(180, 16);
            this.pnlInfoText.TabIndex = 0;
            this.pnlInfoText.Layout += new System.Windows.Forms.LayoutEventHandler(this.pnlInfoText_Layout);
            //
            // lblMotionLevel1
            // 
            this.lblMotionLevel1.AutoSize = true;
            this.lblMotionLevel1.Location = new System.Drawing.Point(109, 2);
            this.lblMotionLevel1.Name = "lblMotionLevel1";
            this.lblMotionLevel1.Size = new System.Drawing.Size(38, 13);
            this.lblMotionLevel1.TabIndex = 3;
            this.lblMotionLevel1.Text = "m: 0/0";
            this.lblMotionLevel1.TextChanged += new System.EventHandler(this.infoLabel_TextChanged);
            // 
            // labelDetectionTime1
            // 
            this.labelDetectionTime1.AutoSize = true;
            this.labelDetectionTime1.Location = new System.Drawing.Point(70, 2);
            this.labelDetectionTime1.Name = "labelDetectionTime1";
            this.labelDetectionTime1.Size = new System.Drawing.Size(28, 13);
            this.labelDetectionTime1.TabIndex = 2;
            this.labelDetectionTime1.Text = "dt: 0";
            this.labelDetectionTime1.TextChanged += new System.EventHandler(this.infoLabel_TextChanged);
            // 
            // labelCameraName
            // 
            this.labelCameraName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCameraName.Location = new System.Drawing.Point(0, 0);
            this.labelCameraName.Name = "labelCameraName";
            this.labelCameraName.Size = new System.Drawing.Size(180, 16);
            this.labelCameraName.TabIndex = 0;
            this.labelCameraName.Text = "cam1";
            this.labelCameraName.TextChanged += new System.EventHandler(this.infoLabel_TextChanged);
            this.labelCameraName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnImageSetting
            // 
            this.btnImageSetting.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnImageSetting.Location = new System.Drawing.Point(204, 0);
            this.btnImageSetting.Name = "btnImageSetting";
            this.btnImageSetting.Size = new System.Drawing.Size(16, 16);
            this.btnImageSetting.TabIndex = 1;
            this.btnImageSetting.UseVisualStyleBackColor = true;
            this.btnImageSetting.Visible = false;
            this.btnImageSetting.Click += new System.EventHandler(this.btnImageSetting_Click);
            // 
            // btnQuickAdd
            // 
            this.btnQuickAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuickAdd.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnQuickAdd.FlatAppearance.BorderSize = 0;
            this.btnQuickAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickAdd.IconChar = FontAwesome.Sharp.IconChar.Plus;
            this.btnQuickAdd.IconColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnQuickAdd.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnQuickAdd.IconSize = 14;
            this.btnQuickAdd.Location = new System.Drawing.Point(180, 0);
            this.btnQuickAdd.Name = "btnQuickAdd";
            this.btnQuickAdd.Size = new System.Drawing.Size(18, 16);
            this.btnQuickAdd.TabIndex = 4;
            this.btnQuickAdd.UseVisualStyleBackColor = true;
            this.btnQuickAdd.Visible = false;
            this.btnQuickAdd.Click += new System.EventHandler(this.btnQuickAdd_Click);
            // 
            // pnlButtonGap
            // 
            this.pnlButtonGap.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlButtonGap.Location = new System.Drawing.Point(198, 0);
            this.pnlButtonGap.Name = "pnlButtonGap";
            this.pnlButtonGap.Size = new System.Drawing.Size(6, 16);
            this.pnlButtonGap.TabIndex = 5;
            // 
            // SaveBSDatabaseWorker
            // 
            this.SaveBSDatabaseWorker.WorkerSupportsCancellation = true;
            this.SaveBSDatabaseWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.SaveBSDatabaseWorker_DoWork);
            this.SaveBSDatabaseWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.SaveBSDatabaseWorker_RunWorkerCompleted);
            //
            // SaveParDatabaseWorker
            //
            this.SaveParDatabaseWorker.WorkerSupportsCancellation = true;
            this.SaveParDatabaseWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.SaveParDatabaseWorker_DoWork);
            this.SaveParDatabaseWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.SaveParDatabaseWorker_RunWorkerCompleted);
            //
            // backgroundWorkerMotion1
            // 
            this.backgroundWorkerMotion1.WorkerSupportsCancellation = true;
            this.backgroundWorkerMotion1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorkerMotion1_DoWork);
            // 
            // ucCamera
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelCamera);
            this.Controls.Add(this.panelInfo);
            this.Name = "ucCamera";
            this.Size = new System.Drawing.Size(220, 214);
            this.Load += new System.EventHandler(this.ucCamera_Load);
            this.pnlInfoText.ResumeLayout(false);
            this.pnlInfoText.PerformLayout();
            this.panelInfo.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelCamera;
        private System.Windows.Forms.Panel panelInfo;
        private System.Windows.Forms.Panel pnlInfoText;
        private System.Windows.Forms.Label labelCameraName;
        private System.Windows.Forms.Button btnImageSetting;
        private FontAwesome.Sharp.IconButton btnQuickAdd;
        private System.Windows.Forms.Panel pnlButtonGap;
        private System.Windows.Forms.ToolTip tipInfo;
        private System.ComponentModel.BackgroundWorker SaveBSDatabaseWorker;
        private System.ComponentModel.BackgroundWorker SaveParDatabaseWorker;
        private System.ComponentModel.BackgroundWorker backgroundWorkerMotion1;
        private System.Windows.Forms.Label lblMotionLevel1;
        private System.Windows.Forms.Label labelDetectionTime1;
    }
}
