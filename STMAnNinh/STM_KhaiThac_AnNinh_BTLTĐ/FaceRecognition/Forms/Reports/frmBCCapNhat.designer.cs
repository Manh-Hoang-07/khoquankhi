namespace STM_KhaiThac_AnNinh.Forms.Reports
{
    partial class frmBCCapNhat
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBCCapNhat));
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.lblKhuonMatCB = new System.Windows.Forms.Label();
            this.flpKhuonMat = new System.Windows.Forms.FlowLayoutPanel();
            this.cbxLoaiHienThi = new STM_KhaiThac_AnNinh.Core.ComboLoc();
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
            this.tableLayoutPanelTong.SuspendLayout();
            this.SuspendLayout();
            // 
            // saveFileDialog1
            // 
            resources.ApplyResources(this.saveFileDialog1, "saveFileDialog1");
            // 
            // lblKhuonMatCB
            // 
            resources.ApplyResources(this.lblKhuonMatCB, "lblKhuonMatCB");
            this.lblKhuonMatCB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblKhuonMatCB.ForeColor = System.Drawing.Color.White;
            this.lblKhuonMatCB.Name = "lblKhuonMatCB";
            // 
            // flpKhuonMat
            // 
            resources.ApplyResources(this.flpKhuonMat, "flpKhuonMat");
            this.flpKhuonMat.BackColor = System.Drawing.Color.Snow;
            this.flpKhuonMat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpKhuonMat.Name = "flpKhuonMat";
            // 
            // cbxLoaiHienThi
            // 
            resources.ApplyResources(this.cbxLoaiHienThi, "cbxLoaiHienThi");
            this.cbxLoaiHienThi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxLoaiHienThi.FormattingEnabled = true;
            this.cbxLoaiHienThi.Items.AddRange(new object[] {
            resources.GetString("cbxLoaiHienThi.Items"),
            resources.GetString("cbxLoaiHienThi.Items1"),
            resources.GetString("cbxLoaiHienThi.Items2"),
            resources.GetString("cbxLoaiHienThi.Items3"),
            resources.GetString("cbxLoaiHienThi.Items4"),
            resources.GetString("cbxLoaiHienThi.Items5"),
            resources.GetString("cbxLoaiHienThi.Items6")});
            this.cbxLoaiHienThi.Name = "cbxLoaiHienThi";
            this.cbxLoaiHienThi.SelectedIndexChanged += new System.EventHandler(this.cbxLoaiHienThi_SelectedIndexChanged);
            // 
            // btnHienLuaChon
            // 
            resources.ApplyResources(this.btnHienLuaChon, "btnHienLuaChon");
            this.btnHienLuaChon.Name = "btnHienLuaChon";
            this.btnHienLuaChon.UseVisualStyleBackColor = true;
            // 
            // btnThemAnhHangLoat
            // 
            resources.ApplyResources(this.btnThemAnhHangLoat, "btnThemAnhHangLoat");
            this.btnThemAnhHangLoat.Name = "btnThemAnhHangLoat";
            this.btnThemAnhHangLoat.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanelTong
            // 
            resources.ApplyResources(this.tableLayoutPanelTong, "tableLayoutPanelTong");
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
            this.tableLayoutPanelTong.Name = "tableLayoutPanelTong";
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Name = "label8";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Name = "label6";
            // 
            // flpKMCanhBao
            // 
            resources.ApplyResources(this.flpKMCanhBao, "flpKMCanhBao");
            this.flpKMCanhBao.BackColor = System.Drawing.Color.Snow;
            this.flpKMCanhBao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpKMCanhBao.Name = "flpKMCanhBao";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Name = "label4";
            // 
            // flpBienSo
            // 
            resources.ApplyResources(this.flpBienSo, "flpBienSo");
            this.flpBienSo.BackColor = System.Drawing.Color.Snow;
            this.flpBienSo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpBienSo.Name = "flpBienSo";
            // 
            // flpBSCanhBao
            // 
            resources.ApplyResources(this.flpBSCanhBao, "flpBSCanhBao");
            this.flpBSCanhBao.BackColor = System.Drawing.Color.Snow;
            this.flpBSCanhBao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpBSCanhBao.Name = "flpBSCanhBao";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Name = "label2";
            // 
            // flpANCanhBao
            // 
            resources.ApplyResources(this.flpANCanhBao, "flpANCanhBao");
            this.flpANCanhBao.BackColor = System.Drawing.Color.Snow;
            this.flpANCanhBao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpANCanhBao.Name = "flpANCanhBao";
            this.tableLayoutPanelTong.SetRowSpan(this.flpANCanhBao, 3);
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
            // frmBCCapNhat
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.cbxLoaiHienThi);
            this.Controls.Add(this.tableLayoutPanelTong);
            this.Controls.Add(this.btnThemAnhHangLoat);
            this.Controls.Add(this.btnHienLuaChon);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBCCapNhat";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmBCCapNhat_FormClosing);
            this.Load += new System.EventHandler(this.frmBaoCaoCapNhat_Load);
            this.tableLayoutPanelTong.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Label lblKhuonMatCB;
        private System.Windows.Forms.FlowLayoutPanel flpKhuonMat;
        private System.Windows.Forms.Button btnHienLuaChon;
        private System.Windows.Forms.Button btnThemAnhHangLoat;
        private STM_KhaiThac_AnNinh.Core.ComboLoc cbxLoaiHienThi;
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
    }
}