namespace STM_KhaiThac_AnNinh.Forms.Records.Sites
{
    partial class frmChiTietDIemGS_Gmap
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmChiTietDIemGS_Gmap));
            this.mapView = new STM_KhaiThac_AnNinh.Controls.Maps.WebMapView();
            this.map = new GMap.NET.WindowsForms.GMapControl();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.txtViDo = new System.Windows.Forms.TextBox();
            this.txtKinhDo = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.SuspendLayout();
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
            this.map.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.map.Size = new System.Drawing.Size(778, 291);
            this.map.NegativeMode = false;
            this.map.PolygonsEnabled = true;
            this.map.RetryLoadTile = 0;
            this.map.RoutesEnabled = true;
            this.map.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            this.map.SelectedAreaFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(225)))));
            this.map.ShowTileGridLines = false;
            this.map.Zoom = 0D;
            this.map.MouseDown += new System.Windows.Forms.MouseEventHandler(this.map_MouseDown);
            // 
            // mapView
            // 
            this.mapView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.mapView.Location = new System.Drawing.Point(10, 6);
            this.mapView.Name = "mapView";
            this.mapView.Size = new System.Drawing.Size(778, 345);
            this.mapView.Visible = false;
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Image = null;
            this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnCancel.Location = new System.Drawing.Point(696, 11);
            this.btnCancel.Size = new System.Drawing.Size(88, 27);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.Name = "btnOK";
            this.btnOK.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Image = null;
            this.btnOK.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnOK.Location = new System.Drawing.Point(602, 11);
            this.btnOK.Size = new System.Drawing.Size(88, 27);
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // label13
            // 
            resources.ApplyResources(this.label13, "label13");
            this.label13.Name = "label13";
            this.label13.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label13.Location = new System.Drawing.Point(27, 334);
            // 
            // txtViDo
            // 
            resources.ApplyResources(this.txtViDo, "txtViDo");
            this.txtViDo.BackColor = System.Drawing.Color.White;
            this.txtViDo.Name = "txtViDo";
            this.txtViDo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtViDo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtViDo.AutoSize = false;
            this.txtViDo.Location = new System.Drawing.Point(86, 333);
            this.txtViDo.ReadOnly = true;
            // 
            // txtKinhDo
            // 
            resources.ApplyResources(this.txtKinhDo, "txtKinhDo");
            this.txtKinhDo.BackColor = System.Drawing.Color.White;
            this.txtKinhDo.Name = "txtKinhDo";
            this.txtKinhDo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtKinhDo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtKinhDo.AutoSize = false;
            this.txtKinhDo.Location = new System.Drawing.Point(86, 306);
            this.txtKinhDo.ReadOnly = true;
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label9.Location = new System.Drawing.Point(16, 307);
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.map);
            this.panel1.Controls.Add(this.mapView);
            this.panel1.Controls.Add(this.label13);
            this.panel1.Controls.Add(this.txtViDo);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.txtKinhDo);
            this.panel1.Name = "panel1";
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Size = new System.Drawing.Size(800, 379);
            // 
            // panelFooter
            // 
            this.panelFooter.Size = new System.Drawing.Size(800, 48);
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnOK);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 379);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.TabIndex = 90;
            // 
            // lineFooter
            // 
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(800, 1);
            this.lineFooter.TabIndex = 0;
            // 
            // frmChiTietDIemGS_Gmap
            // 
            resources.ApplyResources(this, "$this");
            this.ClientSize = new System.Drawing.Size(800, 427);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panelFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmChiTietDIemGS_Gmap";
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.BackColor = System.Drawing.Color.White;
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.frmChiTietDIemGS_Gmap_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private GMap.NET.WindowsForms.GMapControl map;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtViDo;
        private System.Windows.Forms.TextBox txtKinhDo;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Panel panel1;
        private STM_KhaiThac_AnNinh.Controls.Maps.WebMapView mapView;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel lineFooter;
    }
}