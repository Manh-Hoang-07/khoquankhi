namespace STM_KhaiThac_AnNinh.Controls.Panels
{
    partial class panelKhuonMat1Anh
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
            this.chkChon = new System.Windows.Forms.CheckBox();
            this.picGiaMao = new System.Windows.Forms.PictureBox();
            this.pictureBoxFaceImage = new System.Windows.Forms.PictureBox();
            this.labelThongTin = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picGiaMao)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxFaceImage)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackColor = System.Drawing.Color.Gray;
            this.panel2.Controls.Add(this.chkChon);
            this.panel2.Controls.Add(this.picGiaMao);
            this.panel2.Controls.Add(this.pictureBoxFaceImage);
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(125, 112);
            this.panel2.TabIndex = 2;
            // 
            // chkChon
            // 
            this.chkChon.AutoSize = true;
            this.chkChon.Location = new System.Drawing.Point(3, 3);
            this.chkChon.Name = "chkChon";
            this.chkChon.Size = new System.Drawing.Size(15, 14);
            this.chkChon.TabIndex = 3;
            this.chkChon.UseVisualStyleBackColor = true;
            this.chkChon.Visible = false;
            // 
            // picGiaMao
            // 
            this.picGiaMao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.picGiaMao.BackColor = System.Drawing.Color.Transparent;
            this.picGiaMao.Location = new System.Drawing.Point(98, 3);
            this.picGiaMao.Name = "picGiaMao";
            this.picGiaMao.Size = new System.Drawing.Size(20, 20);
            this.picGiaMao.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picGiaMao.TabIndex = 2;
            this.picGiaMao.TabStop = false;
            // 
            // pictureBoxFaceImage
            // 
            this.pictureBoxFaceImage.BackColor = System.Drawing.Color.Gray;
            this.pictureBoxFaceImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBoxFaceImage.Location = new System.Drawing.Point(0, 0);
            this.pictureBoxFaceImage.Name = "pictureBoxFaceImage";
            this.pictureBoxFaceImage.Size = new System.Drawing.Size(125, 112);
            this.pictureBoxFaceImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxFaceImage.TabIndex = 0;
            this.pictureBoxFaceImage.TabStop = false;
            this.pictureBoxFaceImage.DoubleClick += new System.EventHandler(this.hienThiChiTiet);
            // 
            // labelThongTin
            // 
            this.labelThongTin.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.labelThongTin.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelThongTin.ForeColor = System.Drawing.Color.Yellow;
            this.labelThongTin.Location = new System.Drawing.Point(0, 115);
            this.labelThongTin.Name = "labelThongTin";
            this.labelThongTin.Size = new System.Drawing.Size(125, 35);
            this.labelThongTin.TabIndex = 0;
            this.labelThongTin.Text = "...";
            this.labelThongTin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelKhuonMat1Anh
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Gray;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.labelThongTin);
            this.MinimumSize = new System.Drawing.Size(80, 100);
            this.Name = "panelKhuonMat1Anh";
            this.Size = new System.Drawing.Size(125, 150);
            this.Load += new System.EventHandler(this.panelKhuonMat1Anh_Load);
            this.DoubleClick += new System.EventHandler(this.hienThiChiTiet);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picGiaMao)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxFaceImage)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxFaceImage;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label labelThongTin;
        private System.Windows.Forms.PictureBox picGiaMao;
        private System.Windows.Forms.CheckBox chkChon;
    }

    //partial class panelKhuonMat1Anh
    //{
    //    /// <summary> 
    //    /// Required designer variable.
    //    /// </summary>
    //    private System.ComponentModel.IContainer components = null;

    //    /// <summary> 
    //    /// Clean up any resources being used.
    //    /// </summary>
    //    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    //    protected override void Dispose(bool disposing)
    //    {
    //        if (disposing && (components != null))
    //        {
    //            components.Dispose();
    //        }
    //        base.Dispose(disposing);
    //    }

    //    #region Component Designer generated code

    //    /// <summary> 
    //    /// Required method for Designer support - do not modify 
    //    /// the contents of this method with the code editor.
    //    /// </summary>
    //    private void InitializeComponent()
    //    {
    //        this.panel2 = new System.Windows.Forms.Panel();
    //        this.picGiaMao = new System.Windows.Forms.PictureBox();
    //        this.chkChon = new System.Windows.Forms.CheckBox();
    //        this.pictureBoxFaceImage = new System.Windows.Forms.PictureBox();
    //        this.labelThongTin = new System.Windows.Forms.Label();
    //        this.panel2.SuspendLayout();
    //        ((System.ComponentModel.ISupportInitialize)(this.picGiaMao)).BeginInit();
    //        ((System.ComponentModel.ISupportInitialize)(this.pictureBoxFaceImage)).BeginInit();
    //        this.SuspendLayout();
    //        // 
    //        // panel2
    //        // 
    //        this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
    //        | System.Windows.Forms.AnchorStyles.Left) 
    //        | System.Windows.Forms.AnchorStyles.Right)));
    //        this.panel2.BackColor = System.Drawing.Color.Gray;
    //        this.panel2.Controls.Add(this.picGiaMao);
    //        this.panel2.Controls.Add(this.chkChon);
    //        this.panel2.Controls.Add(this.pictureBoxFaceImage);
    //        this.panel2.Location = new System.Drawing.Point(0, 0);
    //        this.panel2.Name = "panel2";
    //        this.panel2.Size = new System.Drawing.Size(127, 111);
    //        this.panel2.TabIndex = 2;
    //        // 
    //        // picGiaMao
    //        // 
    //        this.picGiaMao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
    //        this.picGiaMao.BackColor = System.Drawing.Color.Transparent;
    //        this.picGiaMao.Location = new System.Drawing.Point(103, 3);
    //        this.picGiaMao.Name = "picGiaMao";
    //        this.picGiaMao.Size = new System.Drawing.Size(20, 20);
    //        this.picGiaMao.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
    //        this.picGiaMao.TabIndex = 4;
    //        this.picGiaMao.TabStop = false;
    //        // 
    //        // chkChon
    //        // 
    //        this.chkChon.AutoSize = true;
    //        this.chkChon.Location = new System.Drawing.Point(4, 4);
    //        this.chkChon.Name = "chkChon";
    //        this.chkChon.Size = new System.Drawing.Size(15, 14);
    //        this.chkChon.TabIndex = 2;
    //        this.chkChon.UseVisualStyleBackColor = true;
    //        this.chkChon.Visible = false;
    //        // 
    //        // pictureBoxFaceImage
    //        // 
    //        this.pictureBoxFaceImage.BackColor = System.Drawing.Color.Gray;
    //        this.pictureBoxFaceImage.Dock = System.Windows.Forms.DockStyle.Fill;
    //        this.pictureBoxFaceImage.Location = new System.Drawing.Point(0, 0);
    //        this.pictureBoxFaceImage.Name = "pictureBoxFaceImage";
    //        this.pictureBoxFaceImage.Size = new System.Drawing.Size(127, 111);
    //        this.pictureBoxFaceImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
    //        this.pictureBoxFaceImage.TabIndex = 0;
    //        this.pictureBoxFaceImage.TabStop = false;
    //        this.pictureBoxFaceImage.Click += new System.EventHandler(this.pictureBoxFaceImage_Click);
    //        this.pictureBoxFaceImage.DoubleClick += new System.EventHandler(this.kichDupChuot);
    //        // 
    //        // labelThongTin
    //        // 
    //        this.labelThongTin.Dock = System.Windows.Forms.DockStyle.Bottom;
    //        this.labelThongTin.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
    //        this.labelThongTin.ForeColor = System.Drawing.Color.Yellow;
    //        this.labelThongTin.Location = new System.Drawing.Point(0, 114);
    //        this.labelThongTin.Name = "labelThongTin";
    //        this.labelThongTin.Size = new System.Drawing.Size(127, 36);
    //        this.labelThongTin.TabIndex = 0;
    //        this.labelThongTin.Text = "...";
    //        this.labelThongTin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
    //        this.labelThongTin.Click += new System.EventHandler(this.pictureBoxFaceImage_Click);
    //        this.labelThongTin.DoubleClick += new System.EventHandler(this.kichDupChuot);
    //        // 
    //        // FaceInfoPanel_XuLy
    //        // 
    //        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
    //        this.BackColor = System.Drawing.Color.Gray;
    //        this.Controls.Add(this.panel2);
    //        this.Controls.Add(this.labelThongTin);
    //        this.MinimumSize = new System.Drawing.Size(80, 100);
    //        this.Name = "FaceInfoPanel_XuLy";
    //        this.Size = new System.Drawing.Size(127, 150);
    //        this.DoubleClick += new System.EventHandler(this.kichDupChuot);
    //        this.panel2.ResumeLayout(false);
    //        this.panel2.PerformLayout();
    //        ((System.ComponentModel.ISupportInitialize)(this.picGiaMao)).EndInit();
    //        ((System.ComponentModel.ISupportInitialize)(this.pictureBoxFaceImage)).EndInit();
    //        this.ResumeLayout(false);

    //    }

    //    #endregion

    //    private System.Windows.Forms.PictureBox pictureBoxFaceImage;
    //    private System.Windows.Forms.Panel panel2;
    //    private System.Windows.Forms.Label labelThongTin;
    //    private System.Windows.Forms.CheckBox chkChon;
    //    private System.Windows.Forms.PictureBox picGiaMao;
    //}
}
