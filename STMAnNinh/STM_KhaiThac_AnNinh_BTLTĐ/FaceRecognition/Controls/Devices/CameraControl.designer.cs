namespace STM_KhaiThac_AnNinh.Controls.Devices
{
    partial class CameraControl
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.picFullScreen = new System.Windows.Forms.PictureBox();
            this.picHome = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pictureBoxFaceImage = new System.Windows.Forms.PictureBox();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFullScreen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picHome)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxFaceImage)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Gray;
            this.panel2.Controls.Add(this.picFullScreen);
            this.panel2.Controls.Add(this.picHome);
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Controls.Add(this.lblTieuDe);
            this.panel2.Controls.Add(this.pictureBoxFaceImage);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(217, 206);
            this.panel2.TabIndex = 2;
            // 
            // picFullScreen
            // 
            this.picFullScreen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.picFullScreen.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.fullscreen;
            this.picFullScreen.Location = new System.Drawing.Point(186, 0);
            this.picFullScreen.Name = "picFullScreen";
            this.picFullScreen.Size = new System.Drawing.Size(31, 30);
            this.picFullScreen.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picFullScreen.TabIndex = 163;
            this.picFullScreen.TabStop = false;
            this.picFullScreen.Click += new System.EventHandler(this.kichDupChuot);
            // 
            // picHome
            // 
            this.picHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.picHome.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.home;
            this.picHome.Location = new System.Drawing.Point(0, 0);
            this.picHome.Name = "picHome";
            this.picHome.Size = new System.Drawing.Size(31, 30);
            this.picHome.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picHome.TabIndex = 162;
            this.picHome.TabStop = false;
            this.picHome.Click += new System.EventHandler(this.picHome_Click);
            // 
            // panel1
            // 
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 30);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(217, 176);
            this.panel1.TabIndex = 161;
            this.panel1.DoubleClick += new System.EventHandler(this.kichDupChuot);
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(217, 30);
            this.lblTieuDe.TabIndex = 160;
            this.lblTieuDe.Text = "THÔNG TIN";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTieuDe.DoubleClick += new System.EventHandler(this.kichDupChuot);
            // 
            // pictureBoxFaceImage
            // 
            this.pictureBoxFaceImage.BackColor = System.Drawing.Color.Gray;
            this.pictureBoxFaceImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBoxFaceImage.Location = new System.Drawing.Point(0, 0);
            this.pictureBoxFaceImage.Name = "pictureBoxFaceImage";
            this.pictureBoxFaceImage.Size = new System.Drawing.Size(217, 206);
            this.pictureBoxFaceImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxFaceImage.TabIndex = 0;
            this.pictureBoxFaceImage.TabStop = false;
            this.pictureBoxFaceImage.DoubleClick += new System.EventHandler(this.kichDupChuot);
            // 
            // CameraControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Gray;
            this.Controls.Add(this.panel2);
            this.MinimumSize = new System.Drawing.Size(80, 100);
            this.Name = "CameraControl";
            this.Size = new System.Drawing.Size(217, 206);
            this.Load += new System.EventHandler(this.CameraControl_Load);
            this.DoubleClick += new System.EventHandler(this.kichDupChuot);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picFullScreen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picHome)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxFaceImage)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxFaceImage;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox picHome;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.PictureBox picFullScreen;
    }
}
