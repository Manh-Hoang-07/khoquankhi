namespace STM_KhaiThac_AnNinh.Forms.Reports
{
    partial class frmLiveMonitor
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
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.lblKhuonMatCB = new System.Windows.Forms.Label();
            this.flpKhuonMat = new System.Windows.Forms.FlowLayoutPanel();
            this.cbxLoaiHienThi = new System.Windows.Forms.ComboBox();
            this.btnHienLuaChon = new System.Windows.Forms.Button();
            this.btnThemAnhHangLoat = new System.Windows.Forms.Button();
            this.tableLayoutPanelTong = new System.Windows.Forms.TableLayoutPanel();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.flpKMCanhBao = new System.Windows.Forms.FlowLayoutPanel();
            this.label4 = new System.Windows.Forms.Label();
            this.flpBienSo = new System.Windows.Forms.FlowLayoutPanel();
            this.flpBSCanhBao = new System.Windows.Forms.FlowLayoutPanel();
            this.label2 = new System.Windows.Forms.Label();
            this.flpANCanhBao = new System.Windows.Forms.FlowLayoutPanel();
            this.HienThiKMWorker = new System.ComponentModel.BackgroundWorker();
            this.HienThiBSWorker = new System.ComponentModel.BackgroundWorker();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.HienThiANWorker = new System.ComponentModel.BackgroundWorker();
            this.HienThiCamWorker = new System.ComponentModel.BackgroundWorker();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.tableLayoutPanelTong.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.Filter = "JPEG files (*.jpg)|*.jpg|All files (*.*)|*.*";
            this.saveFileDialog1.Title = "Địa chỉ lưu";
            // 
            // lblKhuonMatCB
            // 
            this.lblKhuonMatCB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblKhuonMatCB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKhuonMatCB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblKhuonMatCB.ForeColor = System.Drawing.Color.White;
            this.lblKhuonMatCB.Location = new System.Drawing.Point(3, 0);
            this.lblKhuonMatCB.Name = "lblKhuonMatCB";
            this.lblKhuonMatCB.Size = new System.Drawing.Size(197, 25);
            this.lblKhuonMatCB.TabIndex = 128;
            this.lblKhuonMatCB.Text = "KHUÔN MẶT CẢNH BÁO";
            this.lblKhuonMatCB.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flpKhuonMat
            // 
            this.flpKhuonMat.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpKhuonMat.AutoScroll = true;
            this.flpKhuonMat.BackColor = System.Drawing.Color.Snow;
            this.flpKhuonMat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpKhuonMat.Location = new System.Drawing.Point(3, 98);
            this.flpKhuonMat.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.flpKhuonMat.Name = "flpKhuonMat";
            this.flpKhuonMat.Size = new System.Drawing.Size(197, 171);
            this.flpKhuonMat.TabIndex = 129;
            // 
            // cbxLoaiHienThi
            // 
            this.cbxLoaiHienThi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxLoaiHienThi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbxLoaiHienThi.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxLoaiHienThi.FormattingEnabled = true;
            this.cbxLoaiHienThi.Items.AddRange(new object[] {
            "Khuôn mặt + Biển số + An ninh",
            "Khuôn mặt + Biển số",
            "Khuôn mặt + An Ninh",
            "Biển số + An Ninh",
            "Khuôn mặt",
            "Biển số",
            "An ninh"});
            this.cbxLoaiHienThi.Location = new System.Drawing.Point(49, 42);
            this.cbxLoaiHienThi.Name = "cbxLoaiHienThi";
            this.cbxLoaiHienThi.Size = new System.Drawing.Size(236, 22);
            this.cbxLoaiHienThi.TabIndex = 263;
            this.cbxLoaiHienThi.SelectedIndexChanged += new System.EventHandler(this.cbxLoaiHienThi_SelectedIndexChanged);
            // 
            // btnHienLuaChon
            // 
            this.btnHienLuaChon.Location = new System.Drawing.Point(1802, 897);
            this.btnHienLuaChon.Name = "btnHienLuaChon";
            this.btnHienLuaChon.Size = new System.Drawing.Size(105, 30);
            this.btnHienLuaChon.TabIndex = 133;
            this.btnHienLuaChon.Text = "Hiện lựa chọn";
            this.btnHienLuaChon.UseVisualStyleBackColor = true;
            // 
            // btnThemAnhHangLoat
            // 
            this.btnThemAnhHangLoat.Location = new System.Drawing.Point(1614, 897);
            this.btnThemAnhHangLoat.Name = "btnThemAnhHangLoat";
            this.btnThemAnhHangLoat.Size = new System.Drawing.Size(182, 30);
            this.btnThemAnhHangLoat.TabIndex = 134;
            this.btnThemAnhHangLoat.Text = "Thêm ảnh chọn vào 1 CB";
            this.btnThemAnhHangLoat.UseVisualStyleBackColor = true;
            this.btnThemAnhHangLoat.Visible = false;
            // 
            // tableLayoutPanelTong
            // 
            this.tableLayoutPanelTong.ColumnCount = 3;
            this.tableLayoutPanelTong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanelTong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanelTong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanelTong.Controls.Add(this.label8, 1, 0);
            this.tableLayoutPanelTong.Controls.Add(this.label6, 1, 2);
            this.tableLayoutPanelTong.Controls.Add(this.flpKhuonMat, 0, 3);
            this.tableLayoutPanelTong.Controls.Add(this.flpKMCanhBao, 0, 1);
            this.tableLayoutPanelTong.Controls.Add(this.label4, 0, 2);
            this.tableLayoutPanelTong.Controls.Add(this.flpBienSo, 1, 3);
            this.tableLayoutPanelTong.Controls.Add(this.flpBSCanhBao, 1, 1);
            this.tableLayoutPanelTong.Controls.Add(this.label2, 2, 0);
            this.tableLayoutPanelTong.Controls.Add(this.flpANCanhBao, 2, 1);
            this.tableLayoutPanelTong.Controls.Add(this.lblKhuonMatCB, 0, 0);
            this.tableLayoutPanelTong.Location = new System.Drawing.Point(44, 40);
            this.tableLayoutPanelTong.Name = "tableLayoutPanelTong";
            this.tableLayoutPanelTong.RowCount = 4;
            this.tableLayoutPanelTong.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanelTong.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanelTong.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanelTong.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 80F));
            this.tableLayoutPanelTong.Size = new System.Drawing.Size(509, 273);
            this.tableLayoutPanelTong.TabIndex = 265;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(206, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(197, 25);
            this.label8.TabIndex = 272;
            this.label8.Text = "BIỂN SỐ CẢNH BÁO";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(206, 69);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(197, 24);
            this.label6.TabIndex = 270;
            this.label6.Text = "BIỂN SỐ CẬP NHẬT";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flpKMCanhBao
            // 
            this.flpKMCanhBao.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpKMCanhBao.AutoScroll = true;
            this.flpKMCanhBao.BackColor = System.Drawing.Color.Snow;
            this.flpKMCanhBao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpKMCanhBao.Location = new System.Drawing.Point(3, 29);
            this.flpKMCanhBao.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.flpKMCanhBao.Name = "flpKMCanhBao";
            this.flpKMCanhBao.Size = new System.Drawing.Size(197, 36);
            this.flpKMCanhBao.TabIndex = 268;
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(3, 69);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(197, 24);
            this.label4.TabIndex = 268;
            this.label4.Text = "KHUÔN MẶT CẬP NHẬT";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flpBienSo
            // 
            this.flpBienSo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpBienSo.AutoScroll = true;
            this.flpBienSo.BackColor = System.Drawing.Color.Snow;
            this.flpBienSo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpBienSo.Location = new System.Drawing.Point(206, 98);
            this.flpBienSo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.flpBienSo.Name = "flpBienSo";
            this.flpBienSo.Size = new System.Drawing.Size(197, 171);
            this.flpBienSo.TabIndex = 266;
            // 
            // flpBSCanhBao
            // 
            this.flpBSCanhBao.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpBSCanhBao.AutoScroll = true;
            this.flpBSCanhBao.BackColor = System.Drawing.Color.Snow;
            this.flpBSCanhBao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpBSCanhBao.Location = new System.Drawing.Point(206, 29);
            this.flpBSCanhBao.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.flpBSCanhBao.Name = "flpBSCanhBao";
            this.flpBSCanhBao.Size = new System.Drawing.Size(197, 36);
            this.flpBSCanhBao.TabIndex = 269;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(409, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 25);
            this.label2.TabIndex = 266;
            this.label2.Text = "CẢNH BÁO AN NINH";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flpANCanhBao
            // 
            this.flpANCanhBao.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpANCanhBao.AutoScroll = true;
            this.flpANCanhBao.BackColor = System.Drawing.Color.Snow;
            this.flpANCanhBao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpANCanhBao.Location = new System.Drawing.Point(409, 29);
            this.flpANCanhBao.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.flpANCanhBao.Name = "flpANCanhBao";
            this.tableLayoutPanelTong.SetRowSpan(this.flpANCanhBao, 3);
            this.flpANCanhBao.Size = new System.Drawing.Size(97, 240);
            this.flpANCanhBao.TabIndex = 270;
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
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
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
            // timer2
            // 
            this.timer2.Interval = 50;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(6, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1253, 671);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 266;
            this.pictureBox1.TabStop = false;
            // 
            // frmLiveMonitor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.cbxLoaiHienThi);
            this.Controls.Add(this.tableLayoutPanelTong);
            this.Controls.Add(this.btnThemAnhHangLoat);
            this.Controls.Add(this.btnHienLuaChon);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MinimizeBox = false;
            this.Name = "frmLiveMonitor";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BÁO CÁO CẬP NHẬT";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmBCCapNhat_FormClosing);
            this.Load += new System.EventHandler(this.frmBaoCaoCapNhat_Load);
            this.tableLayoutPanelTong.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Label lblKhuonMatCB;
        private System.Windows.Forms.FlowLayoutPanel flpKhuonMat;
        private System.Windows.Forms.Button btnHienLuaChon;
        private System.Windows.Forms.Button btnThemAnhHangLoat;
        private System.Windows.Forms.ComboBox cbxLoaiHienThi;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelTong;
        private System.Windows.Forms.FlowLayoutPanel flpBienSo;
        private System.Windows.Forms.FlowLayoutPanel flpKMCanhBao;
        private System.Windows.Forms.FlowLayoutPanel flpBSCanhBao;
        private System.Windows.Forms.FlowLayoutPanel flpANCanhBao;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.ComponentModel.BackgroundWorker HienThiKMWorker;
        private System.ComponentModel.BackgroundWorker HienThiBSWorker;
        private System.Windows.Forms.Timer timer1;
        private System.ComponentModel.BackgroundWorker HienThiANWorker;
        private System.ComponentModel.BackgroundWorker HienThiCamWorker;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}