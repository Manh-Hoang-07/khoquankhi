namespace STM_AnNinh
{
    partial class frmBaoCaoVuViecTracking3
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
            this.panelChiTiet = new System.Windows.Forms.Panel();
            this.map = new GMap.NET.WindowsForms.GMapControl();
            this.lblTieuDe = new System.Windows.Forms.Label();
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
            this.panelChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // panelChiTiet
            // 
            this.panelChiTiet.Controls.Add(this.map);
            this.panelChiTiet.Controls.Add(this.dataGridView);
            this.panelChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelChiTiet.Location = new System.Drawing.Point(0, 31);
            this.panelChiTiet.Name = "panelChiTiet";
            this.panelChiTiet.Size = new System.Drawing.Size(1259, 636);
            this.panelChiTiet.TabIndex = 1;
            // 
            // map
            // 
            this.map.Bearing = 0F;
            this.map.CanDragMap = true;
            this.map.Dock = System.Windows.Forms.DockStyle.Fill;
            this.map.EmptyTileColor = System.Drawing.Color.Navy;
            this.map.GrayScaleMode = false;
            this.map.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            this.map.LevelsKeepInMemory = 5;
            this.map.Location = new System.Drawing.Point(411, 0);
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
            this.map.Size = new System.Drawing.Size(848, 636);
            this.map.TabIndex = 0;
            this.map.Zoom = 0D;
            this.map.OnMarkerDoubleClick += new GMap.NET.WindowsForms.MarkerDoubleClick(this.map_OnMarkerDoubleClick);
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(1259, 31);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Tracking đối tượng";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dataGridView
            // 
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AllowUserToResizeRows = false;
            this.dataGridView.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView.ColumnHeadersHeight = 35;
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
            this.dataGridView.Dock = System.Windows.Forms.DockStyle.Left;
            this.dataGridView.Location = new System.Drawing.Point(0, 0);
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.ReadOnly = true;
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.Size = new System.Drawing.Size(411, 636);
            this.dataGridView.TabIndex = 0;
            this.dataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellDoubleClick);
            this.dataGridView.CellMouseUp += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_CellMouseUp);
            this.dataGridView.CellValueNeeded += new System.Windows.Forms.DataGridViewCellValueEventHandler(this.dataGridView1_CellValueNeeded);
            this.dataGridView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);
            this.dataGridView.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyUp);
            // 
            // STTColumn
            // 
            this.STTColumn.HeaderText = "STT";
            this.STTColumn.Name = "STTColumn";
            this.STTColumn.ReadOnly = true;
            this.STTColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.STTColumn.Width = 40;
            // 
            // ChonColumn
            // 
            this.ChonColumn.HeaderText = "ChonColumn";
            this.ChonColumn.Name = "ChonColumn";
            this.ChonColumn.ReadOnly = true;
            this.ChonColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ChonColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.ChonColumn.Visible = false;
            // 
            // IDEventColumn
            // 
            this.IDEventColumn.HeaderText = "IDEventColumn";
            this.IDEventColumn.Name = "IDEventColumn";
            this.IDEventColumn.ReadOnly = true;
            this.IDEventColumn.Visible = false;
            // 
            // DateColumn
            // 
            this.DateColumn.HeaderText = "Ngày";
            this.DateColumn.Name = "DateColumn";
            this.DateColumn.ReadOnly = true;
            this.DateColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // TimeColumn
            // 
            this.TimeColumn.HeaderText = "Giờ";
            this.TimeColumn.Name = "TimeColumn";
            this.TimeColumn.ReadOnly = true;
            this.TimeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // BienSoColumn
            // 
            this.BienSoColumn.HeaderText = "Biển số";
            this.BienSoColumn.Name = "BienSoColumn";
            this.BienSoColumn.ReadOnly = true;
            // 
            // ViTriColumn
            // 
            this.ViTriColumn.HeaderText = "Vị trí";
            this.ViTriColumn.Name = "ViTriColumn";
            this.ViTriColumn.ReadOnly = true;
            // 
            // KinhDoColumn
            // 
            this.KinhDoColumn.HeaderText = "KinhDoColumn";
            this.KinhDoColumn.Name = "KinhDoColumn";
            this.KinhDoColumn.ReadOnly = true;
            this.KinhDoColumn.Visible = false;
            // 
            // ViDoColumn
            // 
            this.ViDoColumn.HeaderText = "ViDoColumn";
            this.ViDoColumn.Name = "ViDoColumn";
            this.ViDoColumn.ReadOnly = true;
            this.ViDoColumn.Visible = false;
            // 
            // GhiChuColumn
            // 
            this.GhiChuColumn.HeaderText = "GhiChuColumn";
            this.GhiChuColumn.Name = "GhiChuColumn";
            this.GhiChuColumn.ReadOnly = true;
            this.GhiChuColumn.Visible = false;
            // 
            // TrangThaiColumn
            // 
            this.TrangThaiColumn.HeaderText = "TrangThaiColumn";
            this.TrangThaiColumn.Name = "TrangThaiColumn";
            this.TrangThaiColumn.ReadOnly = true;
            this.TrangThaiColumn.Visible = false;
            // 
            // frmBaoCaoVuViecTracking3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1259, 667);
            this.Controls.Add(this.panelChiTiet);
            this.Controls.Add(this.lblTieuDe);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBaoCaoVuViecTracking3";
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.frmEventList_Load);
            this.panelChiTiet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panelChiTiet;
        private GMap.NET.WindowsForms.GMapControl map;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.DataGridView dataGridView;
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