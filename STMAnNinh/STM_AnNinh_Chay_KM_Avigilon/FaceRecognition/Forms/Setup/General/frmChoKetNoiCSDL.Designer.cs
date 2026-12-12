namespace STM_AnNinh.Forms.Setup.General
{
    partial class frmChoKetNoiCSDL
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
            this.components = new System.ComponentModel.Container();
            this.picCanhBao = new System.Windows.Forms.PictureBox();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblMayChu = new System.Windows.Forms.Label();
            this.lblLoi = new System.Windows.Forms.Label();
            this.lblDemNguoc = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblGoiY = new System.Windows.Forms.Label();
            this.pnlNut = new System.Windows.Forms.Panel();
            this.btnKetNoiLai = new System.Windows.Forms.Button();
            this.btnCauHinh = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.timerDemNguoc = new System.Windows.Forms.Timer(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.picCanhBao)).BeginInit();
            this.pnlNut.SuspendLayout();
            this.SuspendLayout();
            //
            // picCanhBao
            //
            this.picCanhBao.Location = new System.Drawing.Point(18, 18);
            this.picCanhBao.Name = "picCanhBao";
            this.picCanhBao.Size = new System.Drawing.Size(48, 48);
            this.picCanhBao.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCanhBao.TabIndex = 0;
            this.picCanhBao.TabStop = false;
            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.Firebrick;
            this.lblTieuDe.Location = new System.Drawing.Point(78, 16);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(296, 25);
            this.lblTieuDe.TabIndex = 1;
            this.lblTieuDe.Text = "Chưa kết nối được cơ sở dữ liệu";
            //
            // lblMayChu
            //
            this.lblMayChu.AutoEllipsis = true;
            this.lblMayChu.Location = new System.Drawing.Point(80, 46);
            this.lblMayChu.Name = "lblMayChu";
            this.lblMayChu.Size = new System.Drawing.Size(468, 20);
            this.lblMayChu.TabIndex = 2;
            this.lblMayChu.Text = "Máy chủ: localhost:5432    CSDL: dbstmanninh";
            //
            // lblLoi
            //
            this.lblLoi.AutoEllipsis = true;
            this.lblLoi.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblLoi.Location = new System.Drawing.Point(80, 68);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(468, 48);
            this.lblLoi.TabIndex = 3;
            this.lblLoi.Text = "Lý do lỗi";
            //
            // lblDemNguoc
            //
            this.lblDemNguoc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDemNguoc.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblDemNguoc.Location = new System.Drawing.Point(80, 122);
            this.lblDemNguoc.Name = "lblDemNguoc";
            this.lblDemNguoc.Size = new System.Drawing.Size(468, 22);
            this.lblDemNguoc.TabIndex = 4;
            this.lblDemNguoc.Text = "Tự kết nối lại sau 10 giây";
            //
            // progressBar
            //
            this.progressBar.Location = new System.Drawing.Point(80, 148);
            this.progressBar.MarqueeAnimationSpeed = 30;
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(468, 6);
            this.progressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressBar.TabIndex = 5;
            this.progressBar.Visible = false;
            //
            // lblGoiY
            //
            this.lblGoiY.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblGoiY.Location = new System.Drawing.Point(80, 160);
            this.lblGoiY.Name = "lblGoiY";
            this.lblGoiY.Size = new System.Drawing.Size(468, 36);
            this.lblGoiY.TabIndex = 6;
            this.lblGoiY.Text = "Phần mềm tự vào màn hình giám sát ngay khi kết nối được, không cần thao tác. Chỉ mở \"Cấu hình CSDL\" khi thông số máy chủ bị sai.";
            //
            // pnlNut
            //
            this.pnlNut.BackColor = System.Drawing.SystemColors.Control;
            this.pnlNut.Controls.Add(this.btnKetNoiLai);
            this.pnlNut.Controls.Add(this.btnCauHinh);
            this.pnlNut.Controls.Add(this.btnThoat);
            this.pnlNut.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlNut.Location = new System.Drawing.Point(0, 206);
            this.pnlNut.Name = "pnlNut";
            this.pnlNut.Size = new System.Drawing.Size(564, 54);
            this.pnlNut.TabIndex = 0;
            //
            // btnKetNoiLai
            //
            this.btnKetNoiLai.Location = new System.Drawing.Point(132, 15);
            this.btnKetNoiLai.Name = "btnKetNoiLai";
            this.btnKetNoiLai.Size = new System.Drawing.Size(140, 25);
            this.btnKetNoiLai.TabIndex = 0;
            this.btnKetNoiLai.Text = "Kết nối lại ngay";
            this.btnKetNoiLai.UseVisualStyleBackColor = true;
            this.btnKetNoiLai.Click += new System.EventHandler(this.btnKetNoiLai_Click);
            //
            // btnCauHinh
            //
            this.btnCauHinh.Location = new System.Drawing.Point(278, 15);
            this.btnCauHinh.Name = "btnCauHinh";
            this.btnCauHinh.Size = new System.Drawing.Size(140, 25);
            this.btnCauHinh.TabIndex = 1;
            this.btnCauHinh.Text = "Cấu hình CSDL...";
            this.btnCauHinh.UseVisualStyleBackColor = true;
            this.btnCauHinh.Click += new System.EventHandler(this.btnCauHinh_Click);
            //
            // btnThoat
            //
            this.btnThoat.Location = new System.Drawing.Point(424, 15);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(124, 25);
            this.btnThoat.TabIndex = 2;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            //
            // timerDemNguoc
            //
            this.timerDemNguoc.Interval = 1000;
            this.timerDemNguoc.Tick += new System.EventHandler(this.timerDemNguoc_Tick);
            //
            // frmChoKetNoiCSDL
            //
            this.AcceptButton = this.btnKetNoiLai;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ControlBox = false;
            this.Controls.Add(this.picCanhBao);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblMayChu);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.lblDemNguoc);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.lblGoiY);
            this.Controls.Add(this.pnlNut);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmChoKetNoiCSDL";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CMS-AIS - Đang chờ kết nối cơ sở dữ liệu";
            this.ClientSize = new System.Drawing.Size(564, 260);
            this.TopMost = true;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmChoKetNoiCSDL_FormClosing);
            this.Load += new System.EventHandler(this.frmChoKetNoiCSDL_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picCanhBao)).EndInit();
            this.pnlNut.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picCanhBao;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblMayChu;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Label lblDemNguoc;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblGoiY;
        private System.Windows.Forms.Panel pnlNut;
        private System.Windows.Forms.Button btnKetNoiLai;
        private System.Windows.Forms.Button btnCauHinh;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Timer timerDemNguoc;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
