namespace STM_KhaiThac_AnNinh.Forms.Reports.Operations
{
    partial class frmBCCapNhat
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>Required method for Designer support - do not modify the contents of this method with the code editor.</summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblHienThi = new System.Windows.Forms.Label();
            this.cbxLoaiHienThi = new STM_KhaiThac_AnNinh.Core.Common.ComboLoc();
            this.panelTop = new System.Windows.Forms.TableLayoutPanel();
            this.lblKhuonMatCB = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.flpKMCanhBao = new System.Windows.Forms.FlowLayoutPanel();
            this.flpBSCanhBao = new System.Windows.Forms.FlowLayoutPanel();
            this.flpANCanhBao = new System.Windows.Forms.FlowLayoutPanel();
            this.flpKhuonMat = new System.Windows.Forms.FlowLayoutPanel();
            this.flpBienSo = new System.Windows.Forms.FlowLayoutPanel();
            this.tableLayoutPanelTong = new System.Windows.Forms.TableLayoutPanel();
            this.HienThiKMWorker = new System.ComponentModel.BackgroundWorker();
            this.HienThiBSWorker = new System.ComponentModel.BackgroundWorker();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.HienThiANWorker = new System.ComponentModel.BackgroundWorker();
            this.HienThiCamWorker = new System.ComponentModel.BackgroundWorker();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.panelTop.SuspendLayout();
            this.tableLayoutPanelTong.SuspendLayout();
            this.SuspendLayout();
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.Filter = "JPEG (*.jpg)|*.jpg";
            // 
            // lblKhuonMatCB
            // 
            this.lblKhuonMatCB.AutoEllipsis = true;
            this.lblKhuonMatCB.BackColor = System.Drawing.Color.FromArgb(255, 243, 224);
            this.lblKhuonMatCB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKhuonMatCB.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblKhuonMatCB.ForeColor = System.Drawing.Color.FromArgb(230, 126, 0);
            this.lblKhuonMatCB.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKhuonMatCB.Name = "lblKhuonMatCB";
            this.lblKhuonMatCB.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblKhuonMatCB.Text = "Khuôn mặt cảnh báo";
            this.lblKhuonMatCB.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.AutoEllipsis = true;
            this.label8.BackColor = System.Drawing.Color.FromArgb(255, 243, 224);
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.FromArgb(230, 126, 0);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.label8.Text = "Biển số cảnh báo";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.AutoEllipsis = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(255, 243, 224);
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(230, 126, 0);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.label2.Text = "Cảnh báo an ninh";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.AutoEllipsis = true;
            this.label4.BackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.label4.Text = "Khuôn mặt cập nhật";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.AutoEllipsis = true;
            this.label6.BackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.label6.Text = "Biển số cập nhật";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flpKMCanhBao
            // 
            this.flpKMCanhBao.AutoScroll = true;
            this.flpKMCanhBao.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.flpKMCanhBao.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.flpKMCanhBao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpKMCanhBao.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.flpKMCanhBao.Name = "flpKMCanhBao";
            // 
            // flpBSCanhBao
            // 
            this.flpBSCanhBao.AutoScroll = true;
            this.flpBSCanhBao.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.flpBSCanhBao.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.flpBSCanhBao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpBSCanhBao.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.flpBSCanhBao.Name = "flpBSCanhBao";
            // 
            // flpANCanhBao
            // 
            this.flpANCanhBao.AutoScroll = true;
            this.flpANCanhBao.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.flpANCanhBao.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.flpANCanhBao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpANCanhBao.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.flpANCanhBao.Name = "flpANCanhBao";
            // 
            // flpKhuonMat
            // 
            this.flpKhuonMat.AutoScroll = true;
            this.flpKhuonMat.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.flpKhuonMat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.flpKhuonMat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpKhuonMat.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.flpKhuonMat.Name = "flpKhuonMat";
            // 
            // flpBienSo
            // 
            this.flpBienSo.AutoScroll = true;
            this.flpBienSo.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.flpBienSo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.flpBienSo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpBienSo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.flpBienSo.Name = "flpBienSo";
            // 
            // tableLayoutPanelTong
            // 
            this.tableLayoutPanelTong.ColumnCount = 3;
            this.tableLayoutPanelTong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanelTong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanelTong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanelTong.Controls.Add(this.lblKhuonMatCB, 0, 0);
            this.tableLayoutPanelTong.Controls.Add(this.label8, 1, 0);
            this.tableLayoutPanelTong.Controls.Add(this.label2, 2, 0);
            this.tableLayoutPanelTong.Controls.Add(this.flpKMCanhBao, 0, 1);
            this.tableLayoutPanelTong.Controls.Add(this.flpBSCanhBao, 1, 1);
            this.tableLayoutPanelTong.Controls.Add(this.flpANCanhBao, 2, 1);
            this.tableLayoutPanelTong.Controls.Add(this.label4, 0, 2);
            this.tableLayoutPanelTong.Controls.Add(this.label6, 1, 2);
            this.tableLayoutPanelTong.Controls.Add(this.flpKhuonMat, 0, 3);
            this.tableLayoutPanelTong.Controls.Add(this.flpBienSo, 1, 3);
            this.tableLayoutPanelTong.SetRowSpan(this.flpANCanhBao, 3);
            this.tableLayoutPanelTong.BackColor = System.Drawing.Color.FromArgb(242, 244, 248);
            this.tableLayoutPanelTong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelTong.Name = "tableLayoutPanelTong";
            this.tableLayoutPanelTong.Padding = new System.Windows.Forms.Padding(10, 6, 10, 10);
            this.tableLayoutPanelTong.RowCount = 4;
            this.tableLayoutPanelTong.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableLayoutPanelTong.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanelTong.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableLayoutPanelTong.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 80F));
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoEllipsis = true;
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Text = "Báo cáo cập nhật";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHienThi
            // 
            this.lblHienThi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHienThi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHienThi.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblHienThi.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblHienThi.Name = "lblHienThi";
            this.lblHienThi.Text = "Hiển thị";
            this.lblHienThi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cbxLoaiHienThi
            // 
            this.cbxLoaiHienThi.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbxLoaiHienThi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxLoaiHienThi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxLoaiHienThi.FormattingEnabled = true;
            this.cbxLoaiHienThi.Items.AddRange(new object[] {
            "Khuôn mặt + Biển số + An ninh",
            "Khuôn mặt + Biển số",
            "Khuôn mặt + An Ninh",
            "Biển số + An Ninh",
            "Khuôn mặt",
            "Biển số",
            "An ninh"});
            this.cbxLoaiHienThi.Margin = new System.Windows.Forms.Padding(0);
            this.cbxLoaiHienThi.Name = "cbxLoaiHienThi";
            this.cbxLoaiHienThi.Size = new System.Drawing.Size(260, 25);
            this.cbxLoaiHienThi.TabIndex = 1;
            this.cbxLoaiHienThi.SelectedIndexChanged += new System.EventHandler(this.cbxLoaiHienThi_SelectedIndexChanged);
            // 
            // panelTop
            // 
            this.panelTop.ColumnCount = 3;
            this.panelTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.panelTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.panelTop.Controls.Add(this.lblTieuDe, 0, 0);
            this.panelTop.Controls.Add(this.lblHienThi, 1, 0);
            this.panelTop.Controls.Add(this.cbxLoaiHienThi, 2, 0);
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(14, 9, 14, 9);
            this.panelTop.RowCount = 1;
            this.panelTop.Size = new System.Drawing.Size(1264, 52);
            this.panelTop.TabIndex = 0;
            this.panelTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // HienThiKMWorker
            // 
            this.HienThiKMWorker.WorkerReportsProgress = true;
            this.HienThiKMWorker.WorkerSupportsCancellation = true;
            this.HienThiKMWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.HienThiKMWorker_DoWork);
            // 
            // HienThiBSWorker
            // 
            this.HienThiBSWorker.WorkerReportsProgress = true;
            this.HienThiBSWorker.WorkerSupportsCancellation = true;
            this.HienThiBSWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.HienThiBSWorker_DoWork);
            // 
            // HienThiANWorker
            // 
            this.HienThiANWorker.WorkerReportsProgress = true;
            this.HienThiANWorker.WorkerSupportsCancellation = true;
            this.HienThiANWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.HienThiANWorker_DoWork);
            // 
            // HienThiCamWorker
            // 
            this.HienThiCamWorker.WorkerReportsProgress = true;
            this.HienThiCamWorker.WorkerSupportsCancellation = true;
            this.HienThiCamWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.HienThiCamWorker_DoWork);
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // timer2
            // 
            this.timer2.Interval = 50;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // frmBCCapNhat
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(242, 244, 248);
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmBCCapNhat";
            this.ShowIcon = false;
            this.Text = "BÁO CÁO CẬP NHẬT";
            this.Controls.Add(this.tableLayoutPanelTong);
            this.Controls.Add(this.panelTop);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmBCCapNhat_FormClosing);
            this.Load += new System.EventHandler(this.frmBaoCaoCapNhat_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.tableLayoutPanelTong.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblHienThi;
        private STM_KhaiThac_AnNinh.Core.Common.ComboLoc cbxLoaiHienThi;
        private System.Windows.Forms.TableLayoutPanel panelTop;
        private System.Windows.Forms.Label lblKhuonMatCB;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.FlowLayoutPanel flpKMCanhBao;
        private System.Windows.Forms.FlowLayoutPanel flpBSCanhBao;
        private System.Windows.Forms.FlowLayoutPanel flpANCanhBao;
        private System.Windows.Forms.FlowLayoutPanel flpKhuonMat;
        private System.Windows.Forms.FlowLayoutPanel flpBienSo;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelTong;
        private System.ComponentModel.BackgroundWorker HienThiKMWorker;
        private System.ComponentModel.BackgroundWorker HienThiBSWorker;
        private System.Windows.Forms.Timer timer1;
        private System.ComponentModel.BackgroundWorker HienThiANWorker;
        private System.ComponentModel.BackgroundWorker HienThiCamWorker;
        private System.Windows.Forms.Timer timer2;
    }
}
