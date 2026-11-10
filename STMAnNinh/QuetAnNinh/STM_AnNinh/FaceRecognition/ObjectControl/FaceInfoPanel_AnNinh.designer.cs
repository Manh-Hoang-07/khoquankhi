namespace STM_AnNinh
{
    partial class FaceInfoPanel_AnNinh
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
            this.picGiaMao = new System.Windows.Forms.PictureBox();
            this.chkChon = new System.Windows.Forms.CheckBox();
            this.pictureBoxFaceImage = new System.Windows.Forms.PictureBox();
            this.labelThongTin = new System.Windows.Forms.Label();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picGiaMao)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxFaceImage)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Gray;
            this.panel2.Controls.Add(this.picGiaMao);
            this.panel2.Controls.Add(this.chkChon);
            this.panel2.Controls.Add(this.pictureBoxFaceImage);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 18);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(127, 130);
            this.panel2.TabIndex = 2;
            // 
            // picGiaMao
            // 
            this.picGiaMao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.picGiaMao.BackColor = System.Drawing.Color.Transparent;
            this.picGiaMao.Location = new System.Drawing.Point(105, 2);
            this.picGiaMao.Name = "picGiaMao";
            this.picGiaMao.Size = new System.Drawing.Size(20, 20);
            this.picGiaMao.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picGiaMao.TabIndex = 4;
            this.picGiaMao.TabStop = false;
            // 
            // chkChon
            // 
            this.chkChon.AutoSize = true;
            this.chkChon.Location = new System.Drawing.Point(3, 3);
            this.chkChon.Name = "chkChon";
            this.chkChon.Size = new System.Drawing.Size(15, 14);
            this.chkChon.TabIndex = 2;
            this.chkChon.UseVisualStyleBackColor = true;
            this.chkChon.Visible = false;
            // 
            // pictureBoxFaceImage
            // 
            this.pictureBoxFaceImage.BackColor = System.Drawing.Color.Gray;
            this.pictureBoxFaceImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBoxFaceImage.Location = new System.Drawing.Point(0, 0);
            this.pictureBoxFaceImage.Name = "pictureBoxFaceImage";
            this.pictureBoxFaceImage.Size = new System.Drawing.Size(127, 130);
            this.pictureBoxFaceImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxFaceImage.TabIndex = 0;
            this.pictureBoxFaceImage.TabStop = false;
            this.pictureBoxFaceImage.Click += new System.EventHandler(this.pictureBoxFaceImage_Click);
            this.pictureBoxFaceImage.DoubleClick += new System.EventHandler(this.kichDupChuot);
            // 
            // labelThongTin
            // 
            this.labelThongTin.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.labelThongTin.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelThongTin.ForeColor = System.Drawing.Color.Yellow;
            this.labelThongTin.Location = new System.Drawing.Point(0, 148);
            this.labelThongTin.Name = "labelThongTin";
            this.labelThongTin.Size = new System.Drawing.Size(127, 36);
            this.labelThongTin.TabIndex = 0;
            this.labelThongTin.Text = "...";
            this.labelThongTin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelThongTin.Click += new System.EventHandler(this.pictureBoxFaceImage_Click);
            this.labelThongTin.DoubleClick += new System.EventHandler(this.kichDupChuot);
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.Yellow;
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(127, 18);
            this.lblTieuDe.TabIndex = 5;
            this.lblTieuDe.Text = "Tiêu đề";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FaceInfoPanel_AnNinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.Gray;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.labelThongTin);
            this.MinimumSize = new System.Drawing.Size(80, 100);
            this.Name = "FaceInfoPanel_AnNinh";
            this.Size = new System.Drawing.Size(127, 184);
            this.DoubleClick += new System.EventHandler(this.kichDupChuot);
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
        private System.Windows.Forms.CheckBox chkChon;
        private System.Windows.Forms.PictureBox picGiaMao;
        private System.Windows.Forms.Label lblTieuDe;
    }
}
