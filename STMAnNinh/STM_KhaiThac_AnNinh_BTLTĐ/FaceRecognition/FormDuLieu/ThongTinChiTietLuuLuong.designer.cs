namespace STM_KhaiThac_AnNinh
{
    partial class ThongTinChiTietLuuLuong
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.pieChartVPLoaiPhuongTien = new LiveCharts.WinForms.PieChart();
            this.lblThoiGian = new System.Windows.Forms.Label();
            this.lblViTri = new System.Windows.Forms.Label();
            this.btnXemCam = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Location = new System.Drawing.Point(3, 2);
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(743, 31);
            this.lblTieuDe.TabIndex = 129;
            this.lblTieuDe.Text = "THÔNG TIN CHI TIẾT LƯU LƯỢNG PHƯƠNG TIỆN (XE/GIỜ)";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.Filter = "JPEG files (*.jpg)|*.jpg|All files (*.*)|*.*";
            this.saveFileDialog1.Title = "Địa chỉ lưu";
            // 
            // pieChartVPLoaiPhuongTien
            // 
            this.pieChartVPLoaiPhuongTien.Location = new System.Drawing.Point(85, 88);
            this.pieChartVPLoaiPhuongTien.Name = "pieChartVPLoaiPhuongTien";
            this.pieChartVPLoaiPhuongTien.Size = new System.Drawing.Size(554, 480);
            this.pieChartVPLoaiPhuongTien.TabIndex = 283;
            this.pieChartVPLoaiPhuongTien.Text = "pieChart1";
            // 
            // lblThoiGian
            // 
            this.lblThoiGian.AutoSize = true;
            this.lblThoiGian.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThoiGian.Location = new System.Drawing.Point(3, 35);
            this.lblThoiGian.Name = "lblThoiGian";
            this.lblThoiGian.Size = new System.Drawing.Size(227, 20);
            this.lblThoiGian.TabIndex = 285;
            this.lblThoiGian.Text = "Thời gian: 10/10/2022 11:21:22";
            this.lblThoiGian.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblViTri
            // 
            this.lblViTri.AutoSize = true;
            this.lblViTri.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblViTri.Location = new System.Drawing.Point(3, 59);
            this.lblViTri.Name = "lblViTri";
            this.lblViTri.Size = new System.Drawing.Size(231, 20);
            this.lblViTri.TabIndex = 286;
            this.lblViTri.Text = "Vị trí: đường Hùng Vương.... ......";
            this.lblViTri.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // btnXemCam
            // 
            this.btnXemCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.btnXemCam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemCam.Font = new System.Drawing.Font("Arial", 10F);
            this.btnXemCam.ForeColor = System.Drawing.Color.White;
            this.btnXemCam.Location = new System.Drawing.Point(672, 2);
            this.btnXemCam.Name = "btnXemCam";
            this.btnXemCam.Size = new System.Drawing.Size(75, 31);
            this.btnXemCam.TabIndex = 287;
            this.btnXemCam.Text = "Xem cam";
            this.btnXemCam.UseVisualStyleBackColor = false;
            this.btnXemCam.Click += new System.EventHandler(this.btnXemCam_Click);
            // 
            // ThongTinChiTietLuuLuong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(748, 609);
            this.Controls.Add(this.btnXemCam);
            this.Controls.Add(this.lblViTri);
            this.Controls.Add(this.lblThoiGian);
            this.Controls.Add(this.pieChartVPLoaiPhuongTien);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Arial", 12F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ThongTinChiTietLuuLuong";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thông Tin";
            this.Load += new System.EventHandler(this.ThongTinDoiTuong_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private LiveCharts.WinForms.PieChart pieChartVPLoaiPhuongTien;
        private System.Windows.Forms.Label lblThoiGian;
        private System.Windows.Forms.Label lblViTri;
        private System.Windows.Forms.Button btnXemCam;
    }
}