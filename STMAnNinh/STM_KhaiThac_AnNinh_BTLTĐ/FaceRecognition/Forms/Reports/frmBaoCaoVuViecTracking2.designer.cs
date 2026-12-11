namespace STM_KhaiThac_AnNinh.Forms.Reports
{
    partial class frmBaoCaoVuViecTracking2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBaoCaoVuViecTracking2));
            this.btnCopyAnh = new System.Windows.Forms.Button();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.STTColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ChonColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.IDEventColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TimeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BienSoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ViTriColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KinhDoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ViDoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GhiChuColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TrangThaiColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button3 = new System.Windows.Forms.Button();
            this.panelChiTiet = new System.Windows.Forms.Panel();
            this.panelBanDo = new System.Windows.Forms.Panel();
            this.map = new GMap.NET.WindowsForms.GMapControl();
            this.lblTieuDe = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.panelChiTiet.SuspendLayout();
            this.panelBanDo.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCopyAnh
            // 
            resources.ApplyResources(this.btnCopyAnh, "btnCopyAnh");
            this.btnCopyAnh.Name = "btnCopyAnh";
            this.btnCopyAnh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCopyAnh.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnCopyAnh.UseVisualStyleBackColor = true;
            this.btnCopyAnh.Click += new System.EventHandler(this.btnCopyAnh_Click);
            // 
            // dataGridView
            // 
            resources.ApplyResources(this.dataGridView, "dataGridView");
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AllowUserToResizeRows = false;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.STTColumn,
            this.ChonColumn,
            this.IDEventColumn,
            this.DateColumn,
            this.TimeColumn,
            this.BienSoColumn,
            this.ViTriColumn,
            this.KinhDoColumn,
            this.ViDoColumn,
            this.GhiChuColumn,
            this.TrangThaiColumn});
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView.EnableHeadersVisualStyles = false;
            this.dataGridView.GridColor = System.Drawing.Color.FromArgb(232, 236, 242);
            this.dataGridView.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dataGridView.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dataGridView.ColumnHeadersHeight = 32;
            this.dataGridView.ReadOnly = true;
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellDoubleClick);
            this.dataGridView.CellMouseUp += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_CellMouseUp);
            this.dataGridView.CellValueNeeded += new System.Windows.Forms.DataGridViewCellValueEventHandler(this.dataGridView1_CellValueNeeded);
            this.dataGridView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);
            this.dataGridView.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyUp);
            // 
            // STTColumn
            // 
            resources.ApplyResources(this.STTColumn, "STTColumn");
            this.STTColumn.Name = "STTColumn";
            this.STTColumn.ReadOnly = true;
            this.STTColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ChonColumn
            // 
            resources.ApplyResources(this.ChonColumn, "ChonColumn");
            this.ChonColumn.Name = "ChonColumn";
            this.ChonColumn.ReadOnly = true;
            this.ChonColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ChonColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // IDEventColumn
            // 
            resources.ApplyResources(this.IDEventColumn, "IDEventColumn");
            this.IDEventColumn.Name = "IDEventColumn";
            this.IDEventColumn.ReadOnly = true;
            // 
            // DateColumn
            // 
            resources.ApplyResources(this.DateColumn, "DateColumn");
            this.DateColumn.Name = "DateColumn";
            this.DateColumn.ReadOnly = true;
            this.DateColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // TimeColumn
            // 
            resources.ApplyResources(this.TimeColumn, "TimeColumn");
            this.TimeColumn.Name = "TimeColumn";
            this.TimeColumn.ReadOnly = true;
            this.TimeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // BienSoColumn
            // 
            resources.ApplyResources(this.BienSoColumn, "BienSoColumn");
            this.BienSoColumn.Name = "BienSoColumn";
            this.BienSoColumn.ReadOnly = true;
            // 
            // ViTriColumn
            // 
            resources.ApplyResources(this.ViTriColumn, "ViTriColumn");
            this.ViTriColumn.Name = "ViTriColumn";
            this.ViTriColumn.ReadOnly = true;
            // 
            // KinhDoColumn
            // 
            resources.ApplyResources(this.KinhDoColumn, "KinhDoColumn");
            this.KinhDoColumn.Name = "KinhDoColumn";
            this.KinhDoColumn.ReadOnly = true;
            // 
            // ViDoColumn
            // 
            resources.ApplyResources(this.ViDoColumn, "ViDoColumn");
            this.ViDoColumn.Name = "ViDoColumn";
            this.ViDoColumn.ReadOnly = true;
            // 
            // GhiChuColumn
            // 
            resources.ApplyResources(this.GhiChuColumn, "GhiChuColumn");
            this.GhiChuColumn.Name = "GhiChuColumn";
            this.GhiChuColumn.ReadOnly = true;
            // 
            // TrangThaiColumn
            // 
            resources.ApplyResources(this.TrangThaiColumn, "TrangThaiColumn");
            this.TrangThaiColumn.Name = "TrangThaiColumn";
            this.TrangThaiColumn.ReadOnly = true;
            // 
            // textBox1
            // 
            resources.ApplyResources(this.textBox1, "textBox1");
            this.textBox1.Name = "textBox1";
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            // 
            // button3
            // 
            resources.ApplyResources(this.button3, "button3");
            this.button3.Name = "button3";
            this.button3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // panelChiTiet
            // 
            resources.ApplyResources(this.panelChiTiet, "panelChiTiet");
            this.panelChiTiet.Controls.Add(this.dataGridView);
            this.panelChiTiet.Controls.Add(this.panelBanDo);
            this.panelChiTiet.Name = "panelChiTiet";
            // 
            // panelBanDo
            // 
            resources.ApplyResources(this.panelBanDo, "panelBanDo");
            this.panelBanDo.Controls.Add(this.map);
            this.panelBanDo.Name = "panelBanDo";
            // 
            // map
            // 
            resources.ApplyResources(this.map, "map");
            this.map.Bearing = 0F;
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
            this.map.OnMarkerDoubleClick += new GMap.NET.WindowsForms.MarkerDoubleClick(this.map_OnMarkerDoubleClick);
            // 
            // lblTieuDe
            // 
            resources.ApplyResources(this.lblTieuDe, "lblTieuDe");
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            // 
            // frmBaoCaoVuViecTracking2
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.panelChiTiet);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.btnCopyAnh);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBaoCaoVuViecTracking2";
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.BackColor = System.Drawing.Color.White;
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.frmEventList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.panelChiTiet.ResumeLayout(false);
            this.panelBanDo.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnCopyAnh;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Panel panelChiTiet;
        private System.Windows.Forms.Panel panelBanDo;
        private GMap.NET.WindowsForms.GMapControl map;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.DataGridViewTextBoxColumn STTColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ChonColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDEventColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TimeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn BienSoColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ViTriColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn KinhDoColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ViDoColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn GhiChuColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TrangThaiColumn;
    }
}