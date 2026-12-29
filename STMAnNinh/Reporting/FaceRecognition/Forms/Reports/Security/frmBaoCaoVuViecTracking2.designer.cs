namespace STM_KhaiThac_AnNinh.Forms.Reports.Security
{
    partial class frmBaoCaoVuViecTracking2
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
            this.mapView = new STM_KhaiThac_AnNinh.Controls.Maps.WebMapView();
            this.map = new GMap.NET.WindowsForms.GMapControl();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.panelChiTiet = new System.Windows.Forms.Panel();
            this.panelBanDo = new System.Windows.Forms.Panel();
            this.splitter1 = new System.Windows.Forms.Splitter();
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
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.panelChiTiet.SuspendLayout();
            this.panelBanDo.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoEllipsis = true;
            this.lblTieuDe.BackColor = System.Drawing.Color.White;
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Padding = new System.Windows.Forms.Padding(14, 0, 14, 0);
            this.lblTieuDe.Size = new System.Drawing.Size(1200, 56);
            this.lblTieuDe.Text = "Tracking đối tượng";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dataGridView
            // 
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AllowUserToResizeRows = false;
            this.dataGridView.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(236, 242, 250);
            this.dataGridView.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dataGridView.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dataGridView.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dataGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.dataGridView.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dataGridView.ColumnHeadersDefaultCellStyle.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.dataGridView.ColumnHeadersHeight = 36;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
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
            this.dataGridView.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dataGridView.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.dataGridView.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.dataGridView.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(51, 153, 255);
            this.dataGridView.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView.EnableHeadersVisualStyles = false;
            this.dataGridView.GridColor = System.Drawing.Color.FromArgb(232, 236, 242);
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.ReadOnly = true;
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.RowTemplate.Height = 36;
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
            this.STTColumn.HeaderText = "Stt";
            this.STTColumn.Name = "STTColumn";
            this.STTColumn.ReadOnly = true;
            this.STTColumn.Width = 50;
            this.STTColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ChonColumn
            // 
            this.ChonColumn.HeaderText = "Chọn";
            this.ChonColumn.Name = "ChonColumn";
            this.ChonColumn.ReadOnly = true;
            this.ChonColumn.Width = 45;
            this.ChonColumn.Visible = false;
            // 
            // IDEventColumn
            // 
            this.IDEventColumn.HeaderText = "IDEventColumn";
            this.IDEventColumn.Name = "IDEventColumn";
            this.IDEventColumn.ReadOnly = true;
            this.IDEventColumn.Width = 100;
            this.IDEventColumn.Visible = false;
            // 
            // DateColumn
            // 
            this.DateColumn.HeaderText = "Ngày";
            this.DateColumn.Name = "DateColumn";
            this.DateColumn.ReadOnly = true;
            this.DateColumn.Width = 100;
            this.DateColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // TimeColumn
            // 
            this.TimeColumn.HeaderText = "Giờ";
            this.TimeColumn.Name = "TimeColumn";
            this.TimeColumn.ReadOnly = true;
            this.TimeColumn.Width = 90;
            this.TimeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // BienSoColumn
            // 
            this.BienSoColumn.HeaderText = "Biển số";
            this.BienSoColumn.Name = "BienSoColumn";
            this.BienSoColumn.ReadOnly = true;
            this.BienSoColumn.Width = 120;
            // 
            // ViTriColumn
            // 
            this.ViTriColumn.HeaderText = "Vị trí";
            this.ViTriColumn.Name = "ViTriColumn";
            this.ViTriColumn.ReadOnly = true;
            this.ViTriColumn.Width = 200;
            // 
            // KinhDoColumn
            // 
            this.KinhDoColumn.HeaderText = "Kinh độ";
            this.KinhDoColumn.Name = "KinhDoColumn";
            this.KinhDoColumn.ReadOnly = true;
            this.KinhDoColumn.Width = 120;
            // 
            // ViDoColumn
            // 
            this.ViDoColumn.HeaderText = "Vĩ độ";
            this.ViDoColumn.Name = "ViDoColumn";
            this.ViDoColumn.ReadOnly = true;
            this.ViDoColumn.Width = 120;
            // 
            // GhiChuColumn
            // 
            this.GhiChuColumn.HeaderText = "Ghi chú";
            this.GhiChuColumn.Name = "GhiChuColumn";
            this.GhiChuColumn.ReadOnly = true;
            this.GhiChuColumn.Width = 200;
            // 
            // TrangThaiColumn
            // 
            this.TrangThaiColumn.HeaderText = "Nguồn dữ liệu";
            this.TrangThaiColumn.Name = "TrangThaiColumn";
            this.TrangThaiColumn.ReadOnly = true;
            this.TrangThaiColumn.Width = 140;
            // 
            // panelChiTiet
            // 
            this.panelChiTiet.Controls.Add(this.dataGridView);
            this.panelChiTiet.BackColor = System.Drawing.Color.White;
            this.panelChiTiet.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelChiTiet.Name = "panelChiTiet";
            this.panelChiTiet.Padding = new System.Windows.Forms.Padding(14, 14, 0, 14);
            this.panelChiTiet.Size = new System.Drawing.Size(580, 664);
            // 
            // splitter1
            // 
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(6, 664);
            this.splitter1.TabStop = false;
            // 
            // panelBanDo
            // 
            this.panelBanDo.Controls.Add(this.map);
            this.panelBanDo.Controls.Add(this.mapView);
            this.panelBanDo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBanDo.Name = "panelBanDo";
            this.panelBanDo.Padding = new System.Windows.Forms.Padding(4, 14, 14, 14);
            // 
            // map
            // 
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
            this.map.MouseWheelZoomType = GMap.NET.Controls.MouseWheelZoomType.MousePositionAndCenter;
            this.map.Name = "map";
            this.map.Dock = System.Windows.Forms.DockStyle.Fill;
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
            // mapView
            // 
            this.mapView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mapView.Name = "mapView";
            this.mapView.Visible = false;
            // 
            // frmBaoCaoVuViecTracking2
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(242, 244, 248);
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.panelBanDo);
            this.Controls.Add(this.splitter1);
            this.Controls.Add(this.panelChiTiet);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "frmBaoCaoVuViecTracking2";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BÁO CÁO DẠNG DANH SÁCH";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmEventList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.panelChiTiet.ResumeLayout(false);
            this.panelBanDo.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private GMap.NET.WindowsForms.GMapControl map;
        private STM_KhaiThac_AnNinh.Controls.Maps.WebMapView mapView;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.Panel panelChiTiet;
        private System.Windows.Forms.Panel panelBanDo;
        private System.Windows.Forms.Splitter splitter1;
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
