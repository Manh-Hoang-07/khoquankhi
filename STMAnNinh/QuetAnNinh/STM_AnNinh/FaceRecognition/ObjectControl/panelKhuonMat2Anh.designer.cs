namespace STM_AnNinh
{
    partial class panelKhuonMat2Anh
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(panelKhuonMat2Anh));
            this.panel2 = new System.Windows.Forms.Panel();
            this.chkChon = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.labelThongTin = new System.Windows.Forms.Label();
            this.picDangKy = new System.Windows.Forms.PictureBox();
            this.picGiaMao = new System.Windows.Forms.PictureBox();
            this.pictureBoxFaceImage = new System.Windows.Forms.PictureBox();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDangKy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picGiaMao)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxFaceImage)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.BackColor = System.Drawing.Color.Gray;
            this.panel2.Controls.Add(this.chkChon);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.picDangKy);
            this.panel2.Controls.Add(this.picGiaMao);
            this.panel2.Controls.Add(this.pictureBoxFaceImage);
            this.panel2.Name = "panel2";
            // 
            // chkChon
            // 
            resources.ApplyResources(this.chkChon, "chkChon");
            this.chkChon.Name = "chkChon";
            this.chkChon.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.Yellow;
            this.label2.Name = "label2";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Yellow;
            this.label1.Name = "label1";
            // 
            // labelThongTin
            // 
            resources.ApplyResources(this.labelThongTin, "labelThongTin");
            this.labelThongTin.ForeColor = System.Drawing.Color.Yellow;
            this.labelThongTin.Name = "labelThongTin";
            this.labelThongTin.DoubleClick += new System.EventHandler(this.hienThiChiTiet);
            // 
            // picDangKy
            // 
            resources.ApplyResources(this.picDangKy, "picDangKy");
            this.picDangKy.BackColor = System.Drawing.Color.Gray;
            this.picDangKy.Name = "picDangKy";
            this.picDangKy.TabStop = false;
            this.picDangKy.DoubleClick += new System.EventHandler(this.hienThiChiTiet);
            // 
            // picGiaMao
            // 
            resources.ApplyResources(this.picGiaMao, "picGiaMao");
            this.picGiaMao.BackColor = System.Drawing.Color.Transparent;
            this.picGiaMao.Name = "picGiaMao";
            this.picGiaMao.TabStop = false;
            // 
            // pictureBoxFaceImage
            // 
            resources.ApplyResources(this.pictureBoxFaceImage, "pictureBoxFaceImage");
            this.pictureBoxFaceImage.BackColor = System.Drawing.Color.Gray;
            this.pictureBoxFaceImage.Name = "pictureBoxFaceImage";
            this.pictureBoxFaceImage.TabStop = false;
            this.pictureBoxFaceImage.DoubleClick += new System.EventHandler(this.hienThiChiTiet);
            // 
            // panelKhuonMat2Anh
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gray;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.labelThongTin);
            this.Name = "panelKhuonMat2Anh";
            this.Tag = "";
            this.DoubleClick += new System.EventHandler(this.hienThiChiTiet);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDangKy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picGiaMao)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxFaceImage)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxFaceImage;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label labelThongTin;
        private System.Windows.Forms.PictureBox picGiaMao;
        private System.Windows.Forms.PictureBox picDangKy;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chkChon;
    }
}
