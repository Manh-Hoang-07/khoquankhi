namespace STM_KhaiThac_AnNinh.Forms.Records
{
    partial class ThongTinAnNinh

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ThongTinAnNinh));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblBienSo = new System.Windows.Forms.Label();
            this.picObject = new System.Windows.Forms.PictureBox();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.btnCopyAnh = new System.Windows.Forms.Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.lblTime = new System.Windows.Forms.Label();
            this.map = new GMap.NET.WindowsForms.GMapControl();
            this.txtKinhDo = new System.Windows.Forms.TextBox();
            this.txtViDo = new System.Windows.Forms.TextBox();
            this.txtTenDiemGS = new System.Windows.Forms.TextBox();
            this.timerAutoClose = new System.Windows.Forms.Timer(this.components);
            this.btnBatZoom = new System.Windows.Forms.Button();
            this.panelXemAnh = new System.Windows.Forms.Panel();
            this.chromiumWebBrowser1 = new CefSharp.WinForms.ChromiumWebBrowser();
            this.picAnhToanCanh = new System.Windows.Forms.PictureBox();
            this.panelContent = new System.Windows.Forms.Panel();
            this.btnVideo = new System.Windows.Forms.Button();
            this.picKM = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picObject)).BeginInit();
            this.panelXemAnh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAnhToanCanh)).BeginInit();
            this.panelContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picKM)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lblBienSo);
            this.panel1.Controls.Add(this.picKM);
            this.panel1.Controls.Add(this.picObject);
            this.panel1.Name = "panel1";
            // 
            // lblBienSo
            // 
            resources.ApplyResources(this.lblBienSo, "lblBienSo");
            this.lblBienSo.ForeColor = System.Drawing.Color.Black;
            this.lblBienSo.Name = "lblBienSo";
            // 
            // picObject
            // 
            resources.ApplyResources(this.picObject, "picObject");
            this.picObject.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picObject.Name = "picObject";
            this.picObject.TabStop = false;
            this.picObject.Click += new System.EventHandler(this.picBienSo_Click);
            // 
            // lblTieuDe
            // 
            resources.ApplyResources(this.lblTieuDe, "lblTieuDe");
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Name = "lblTieuDe";
            // 
            // lblThongTin
            // 
            resources.ApplyResources(this.lblThongTin, "lblThongTin");
            this.lblThongTin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblThongTin.ForeColor = System.Drawing.Color.White;
            this.lblThongTin.Name = "lblThongTin";
            // 
            // btnCopyAnh
            // 
            resources.ApplyResources(this.btnCopyAnh, "btnCopyAnh");
            this.btnCopyAnh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnCopyAnh.ForeColor = System.Drawing.Color.White;
            this.btnCopyAnh.Name = "btnCopyAnh";
            this.btnCopyAnh.UseVisualStyleBackColor = false;
            this.btnCopyAnh.Click += new System.EventHandler(this.btnCopyAnh_Click);
            // 
            // saveFileDialog1
            // 
            resources.ApplyResources(this.saveFileDialog1, "saveFileDialog1");
            // 
            // lblTime
            // 
            resources.ApplyResources(this.lblTime, "lblTime");
            this.lblTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblTime.ForeColor = System.Drawing.Color.White;
            this.lblTime.Name = "lblTime";
            // 
            // map
            // 
            resources.ApplyResources(this.map, "map");
            this.map.BackColor = System.Drawing.Color.White;
            this.map.Bearing = 0F;
            this.map.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.map.CanDragMap = true;
            this.map.EmptyTileColor = System.Drawing.Color.Navy;
            this.map.GrayScaleMode = false;
            this.map.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            this.map.LevelsKeepInMemory = 5;
            this.map.MarkersEnabled = true;
            this.map.MaxZoom = 2;
            this.map.MinZoom = 2;
            this.map.MouseWheelZoomEnabled = true;
            this.map.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            this.map.Name = "map";
            this.map.NegativeMode = false;
            this.map.PolygonsEnabled = true;
            this.map.RetryLoadTile = 0;
            this.map.RoutesEnabled = true;
            this.map.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            this.map.SelectedAreaFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(225)))));
            this.map.ShowTileGridLines = false;
            this.map.Zoom = 0D;
            // 
            // txtKinhDo
            // 
            resources.ApplyResources(this.txtKinhDo, "txtKinhDo");
            this.txtKinhDo.BackColor = System.Drawing.Color.White;
            this.txtKinhDo.Name = "txtKinhDo";
            this.txtKinhDo.ReadOnly = true;
            // 
            // txtViDo
            // 
            resources.ApplyResources(this.txtViDo, "txtViDo");
            this.txtViDo.BackColor = System.Drawing.Color.White;
            this.txtViDo.Name = "txtViDo";
            this.txtViDo.ReadOnly = true;
            // 
            // txtTenDiemGS
            // 
            resources.ApplyResources(this.txtTenDiemGS, "txtTenDiemGS");
            this.txtTenDiemGS.BackColor = System.Drawing.Color.White;
            this.txtTenDiemGS.Name = "txtTenDiemGS";
            this.txtTenDiemGS.ReadOnly = true;
            // 
            // timerAutoClose
            // 
            this.timerAutoClose.Interval = 1000;
            this.timerAutoClose.Tick += new System.EventHandler(this.timerAutoClose_Tick);
            // 
            // btnBatZoom
            // 
            resources.ApplyResources(this.btnBatZoom, "btnBatZoom");
            this.btnBatZoom.Name = "btnBatZoom";
            this.btnBatZoom.UseVisualStyleBackColor = true;
            this.btnBatZoom.Click += new System.EventHandler(this.btnBatZoom_Click);
            // 
            // panelXemAnh
            // 
            resources.ApplyResources(this.panelXemAnh, "panelXemAnh");
            this.panelXemAnh.BackColor = System.Drawing.Color.White;
            this.panelXemAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelXemAnh.Controls.Add(this.chromiumWebBrowser1);
            this.panelXemAnh.Name = "panelXemAnh";
            // 
            // chromiumWebBrowser1
            // 
            resources.ApplyResources(this.chromiumWebBrowser1, "chromiumWebBrowser1");
            this.chromiumWebBrowser1.ActivateBrowserOnCreation = false;
            this.chromiumWebBrowser1.Name = "chromiumWebBrowser1";
            // 
            // picAnhToanCanh
            // 
            resources.ApplyResources(this.picAnhToanCanh, "picAnhToanCanh");
            this.picAnhToanCanh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAnhToanCanh.Name = "picAnhToanCanh";
            this.picAnhToanCanh.TabStop = false;
            // 
            // panelContent
            // 
            resources.ApplyResources(this.panelContent, "panelContent");
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Controls.Add(this.map);
            this.panelContent.Controls.Add(this.txtKinhDo);
            this.panelContent.Controls.Add(this.btnBatZoom);
            this.panelContent.Controls.Add(this.txtViDo);
            this.panelContent.Controls.Add(this.panelXemAnh);
            this.panelContent.Controls.Add(this.txtTenDiemGS);
            this.panelContent.Controls.Add(this.picAnhToanCanh);
            this.panelContent.Controls.Add(this.panel1);
            this.panelContent.Name = "panelContent";
            // 
            // btnVideo
            // 
            resources.ApplyResources(this.btnVideo, "btnVideo");
            this.btnVideo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnVideo.ForeColor = System.Drawing.Color.White;
            this.btnVideo.Name = "btnVideo";
            this.btnVideo.UseVisualStyleBackColor = false;
            this.btnVideo.Click += new System.EventHandler(this.btnVideo_Click);
            // 
            // picKM
            // 
            resources.ApplyResources(this.picKM, "picKM");
            this.picKM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picKM.Name = "picKM";
            this.picKM.TabStop = false;
            this.picKM.Click += new System.EventHandler(this.picBienSo_Click);
            // 
            // ThongTinAnNinh
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.Controls.Add(this.btnVideo);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.btnCopyAnh);
            this.Controls.Add(this.lblThongTin);
            this.Controls.Add(this.lblTieuDe);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MinimizeBox = false;
            this.Name = "ThongTinAnNinh";
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.ThongTinAnNinh_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picObject)).EndInit();
            this.panelXemAnh.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picAnhToanCanh)).EndInit();
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picKM)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox picObject;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Button btnCopyAnh;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblBienSo;
        private GMap.NET.WindowsForms.GMapControl map;
        private System.Windows.Forms.TextBox txtKinhDo;
        private System.Windows.Forms.TextBox txtViDo;
        private System.Windows.Forms.TextBox txtTenDiemGS;
        private System.Windows.Forms.Timer timerAutoClose;
        private System.Windows.Forms.Button btnBatZoom;
        private System.Windows.Forms.Panel panelXemAnh;
        private CefSharp.WinForms.ChromiumWebBrowser chromiumWebBrowser1;
        private System.Windows.Forms.PictureBox picAnhToanCanh;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Button btnVideo;
        private System.Windows.Forms.PictureBox picKM;
    }
}