namespace STM_AnNinh
{
    partial class ThongTinChiTietCanhBao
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ThongTinChiTietCanhBao));
            this.picMatDoiTuong0 = new System.Windows.Forms.PictureBox();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblNgayGio = new System.Windows.Forms.Label();
            this.btnCopyAnh = new System.Windows.Forms.Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.btnVideo = new System.Windows.Forms.Button();
            this.btnXacNhanXuLy = new System.Windows.Forms.Button();
            this.picAnhDoiTuong = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picMatDoiTuong0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnhDoiTuong)).BeginInit();
            this.SuspendLayout();
            // 
            // picMatDoiTuong0
            // 
            resources.ApplyResources(this.picMatDoiTuong0, "picMatDoiTuong0");
            this.picMatDoiTuong0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picMatDoiTuong0.Name = "picMatDoiTuong0";
            this.picMatDoiTuong0.TabStop = false;
            // 
            // lblTieuDe
            // 
            resources.ApplyResources(this.lblTieuDe, "lblTieuDe");
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Name = "lblTieuDe";
            // 
            // lblNgayGio
            // 
            resources.ApplyResources(this.lblNgayGio, "lblNgayGio");
            this.lblNgayGio.ForeColor = System.Drawing.Color.Black;
            this.lblNgayGio.Name = "lblNgayGio";
            // 
            // btnCopyAnh
            // 
            resources.ApplyResources(this.btnCopyAnh, "btnCopyAnh");
            this.btnCopyAnh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.btnCopyAnh.ForeColor = System.Drawing.Color.White;
            this.btnCopyAnh.Name = "btnCopyAnh";
            this.btnCopyAnh.UseVisualStyleBackColor = false;
            this.btnCopyAnh.Click += new System.EventHandler(this.btnCopyAnh_Click);
            // 
            // saveFileDialog1
            // 
            resources.ApplyResources(this.saveFileDialog1, "saveFileDialog1");
            // 
            // btnVideo
            // 
            resources.ApplyResources(this.btnVideo, "btnVideo");
            this.btnVideo.Name = "btnVideo";
            this.btnVideo.UseVisualStyleBackColor = true;
            this.btnVideo.Click += new System.EventHandler(this.btnVideo_Click);
            // 
            // btnXacNhanXuLy
            // 
            resources.ApplyResources(this.btnXacNhanXuLy, "btnXacNhanXuLy");
            this.btnXacNhanXuLy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.btnXacNhanXuLy.ForeColor = System.Drawing.Color.White;
            this.btnXacNhanXuLy.Name = "btnXacNhanXuLy";
            this.btnXacNhanXuLy.UseVisualStyleBackColor = false;
            this.btnXacNhanXuLy.Click += new System.EventHandler(this.btnXacNhanXuLy_Click);
            // 
            // picAnhDoiTuong
            // 
            resources.ApplyResources(this.picAnhDoiTuong, "picAnhDoiTuong");
            this.picAnhDoiTuong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAnhDoiTuong.Name = "picAnhDoiTuong";
            this.picAnhDoiTuong.TabStop = false;
            this.picAnhDoiTuong.DoubleClick += new System.EventHandler(this.picAnhDoiTuong_DoubleClick);
            // 
            // ThongTinChiTietCanhBao
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.btnXacNhanXuLy);
            this.Controls.Add(this.btnVideo);
            this.Controls.Add(this.btnCopyAnh);
            this.Controls.Add(this.lblNgayGio);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.picAnhDoiTuong);
            this.Controls.Add(this.picMatDoiTuong0);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ThongTinChiTietCanhBao";
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.ThongTinDoiTuong_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picMatDoiTuong0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnhDoiTuong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox picMatDoiTuong0;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblNgayGio;
        private System.Windows.Forms.Button btnCopyAnh;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Button btnVideo;
        private System.Windows.Forms.Button btnXacNhanXuLy;
        private System.Windows.Forms.PictureBox picAnhDoiTuong;
    }
}