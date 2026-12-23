namespace STM_AnNinh.Forms.Reports.Common
{
    partial class EventReportForm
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
            this.menu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuSave = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.split = new System.Windows.Forms.SplitContainer();
            this.grid = new System.Windows.Forms.DataGridView();
            this.preview = new System.Windows.Forms.TableLayoutPanel();
            this.picMain = new STM_AnNinh.Controls.Reports.ZoomPictureBox();
            this.tblHeader = new System.Windows.Forms.TableLayoutPanel();
            this.picPlate = new System.Windows.Forms.PictureBox();
            this.flowTitle = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblBadge = new System.Windows.Forms.Label();
            this.tblInfo = new System.Windows.Forms.TableLayoutPanel();
            this.tblActions = new System.Windows.Forms.TableLayoutPanel();
            this.btnVmsVideo = new FontAwesome.Sharp.IconButton();
            this.btnAlertVideo = new FontAwesome.Sharp.IconButton();
            this.btnSave = new FontAwesome.Sharp.IconButton();
            this.btnView = new FontAwesome.Sharp.IconButton();
            this.btnDetail = new FontAwesome.Sharp.IconButton();
            this.btnRegBlack = new FontAwesome.Sharp.IconButton();
            this.pager = new STM_AnNinh.Controls.Reports.ReportPager();
            this.filter = new STM_AnNinh.Controls.Reports.ReportFilterBar();
            this.lblCameraKey = new System.Windows.Forms.Label();
            this.lblCamera = new System.Windows.Forms.Label();
            this.lblVehicleKey = new System.Windows.Forms.Label();
            this.lblVehicle = new System.Windows.Forms.Label();
            this.lblVehicleColorKey = new System.Windows.Forms.Label();
            this.lblVehicleColor = new System.Windows.Forms.Label();
            this.lblPlateColorKey = new System.Windows.Forms.Label();
            this.lblPlateColor = new System.Windows.Forms.Label();
            this.lblContentKey = new System.Windows.Forms.Label();
            this.lblContent = new System.Windows.Forms.Label();
            this.lblGpsKey = new System.Windows.Forms.Label();
            this.lblGps = new System.Windows.Forms.Label();
            this.lblNoteKey = new System.Windows.Forms.Label();
            this.lblNote = new System.Windows.Forms.Label();
            this.miSave1 = new System.Windows.Forms.ToolStripMenuItem();
            this.miSave2 = new System.Windows.Forms.ToolStripMenuItem();
            this.miSave3 = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.split)).BeginInit();
            this.split.Panel1.SuspendLayout();
            this.split.Panel2.SuspendLayout();
            this.split.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPlate)).BeginInit();
            this.preview.SuspendLayout();
            this.tblHeader.SuspendLayout();
            this.flowTitle.SuspendLayout();
            this.tblInfo.SuspendLayout();
            this.menuSave.SuspendLayout();
            this.tblActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // menu
            // 
            this.menu.Name = "menu";
            this.menu.Size = new System.Drawing.Size(61, 4);
            this.menu.Opening += new System.ComponentModel.CancelEventHandler(this.menu_Opening);
            // 
            // menuSave
            // 
            this.menuSave.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.miSave1, this.miSave2, this.miSave3 });
            this.menuSave.Name = "menuSave";
            this.menuSave.Size = new System.Drawing.Size(61, 4);
            // 
            // miSave1
            // 
            this.miSave1.Name = "miSave1";
            this.miSave1.Size = new System.Drawing.Size(180, 22);
            this.miSave1.Text = "Ảnh 1...";
            this.miSave1.Click += new System.EventHandler(this.miSave_Click);
            // 
            // miSave2
            // 
            this.miSave2.Name = "miSave2";
            this.miSave2.Size = new System.Drawing.Size(180, 22);
            this.miSave2.Text = "Ảnh 2...";
            this.miSave2.Click += new System.EventHandler(this.miSave_Click);
            // 
            // miSave3
            // 
            this.miSave3.Name = "miSave3";
            this.miSave3.Size = new System.Drawing.Size(180, 22);
            this.miSave3.Text = "Ảnh 3...";
            this.miSave3.Click += new System.EventHandler(this.miSave_Click);
            // 
            // split
            // 
            this.split.Dock = System.Windows.Forms.DockStyle.Fill;
            this.split.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.split.Location = new System.Drawing.Point(0, 203);
            this.split.Name = "split";
            // 
            // split.Panel1
            // 
            this.split.Panel1.Controls.Add(this.grid);
            // 
            // split.Panel2
            // 
            this.split.Panel2.BackColor = System.Drawing.Color.White;
            this.split.Panel2.Controls.Add(this.preview);
            this.split.Size = new System.Drawing.Size(1000, 401);
            this.split.SplitterDistance = 560;
            this.split.TabIndex = 0;
            // 
            // grid
            // 
            this.grid.ContextMenuStrip = this.menu;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 0);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(560, 401);
            this.grid.TabIndex = 0;
            this.grid.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grid_CellMouseDown);
            this.grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_CellDoubleClick);
            this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);
            this.grid.KeyDown += new System.Windows.Forms.KeyEventHandler(this.grid_KeyDown);
            // 
            // preview
            // 
            this.preview.BackColor = System.Drawing.Color.White;
            this.preview.ColumnCount = 1;
            this.preview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.preview.Controls.Add(this.picMain, 0, 0);
            this.preview.Controls.Add(this.tblHeader, 0, 1);
            this.preview.Controls.Add(this.tblInfo, 0, 2);
            this.preview.Controls.Add(this.tblActions, 0, 3);
            this.preview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.preview.Location = new System.Drawing.Point(0, 0);
            this.preview.Name = "preview";
            this.preview.Padding = new System.Windows.Forms.Padding(10, 8, 10, 10);
            this.preview.RowCount = 4;
            this.preview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.preview.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.preview.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.preview.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.preview.Size = new System.Drawing.Size(436, 401);
            this.preview.TabIndex = 0;
            // 
            // picMain
            // 
            this.picMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picMain.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.picMain.Name = "picMain";
            this.picMain.Size = new System.Drawing.Size(416, 150);
            this.picMain.TabIndex = 0;
            // 
            // tblHeader
            // 
            this.tblHeader.AutoSize = true;
            this.tblHeader.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tblHeader.ColumnCount = 2;
            this.tblHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tblHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblHeader.Controls.Add(this.picPlate, 0, 0);
            this.tblHeader.Controls.Add(this.flowTitle, 1, 0);
            this.tblHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.tblHeader.Name = "tblHeader";
            this.tblHeader.RowCount = 1;
            this.tblHeader.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblHeader.Size = new System.Drawing.Size(416, 56);
            this.tblHeader.TabIndex = 1;
            // 
            // picPlate
            // 
            this.picPlate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.picPlate.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.picPlate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPlate.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.picPlate.Name = "picPlate";
            this.picPlate.Size = new System.Drawing.Size(120, 48);
            this.picPlate.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPlate.TabIndex = 0;
            this.picPlate.TabStop = false;
            // 
            // flowTitle
            // 
            this.flowTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.flowTitle.AutoSize = true;
            this.flowTitle.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowTitle.Controls.Add(this.lblTitle);
            this.flowTitle.Controls.Add(this.lblSubtitle);
            this.flowTitle.Controls.Add(this.lblBadge);
            this.flowTitle.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.flowTitle.Name = "flowTitle";
            this.flowTitle.Size = new System.Drawing.Size(200, 56);
            this.flowTitle.TabIndex = 1;
            this.flowTitle.WrapContents = false;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(80, 25);
            this.lblTitle.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(1, 1, 0, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(80, 15);
            this.lblSubtitle.TabIndex = 1;
            // 
            // lblBadge
            // 
            this.lblBadge.AutoSize = true;
            this.lblBadge.BackColor = System.Drawing.Color.FromArgb(253, 236, 234);
            this.lblBadge.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblBadge.ForeColor = System.Drawing.Color.FromArgb(180, 35, 24);
            this.lblBadge.Margin = new System.Windows.Forms.Padding(1, 5, 0, 0);
            this.lblBadge.Name = "lblBadge";
            this.lblBadge.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.lblBadge.Size = new System.Drawing.Size(60, 17);
            this.lblBadge.TabIndex = 2;
            this.lblBadge.Visible = false;
            // 
            // tblInfo
            // 
            this.tblInfo.AutoSize = true;
            this.tblInfo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tblInfo.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
            this.tblInfo.ColumnCount = 2;
            this.tblInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tblInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblInfo.Controls.Add(this.lblCameraKey, 0, 0);
            this.tblInfo.Controls.Add(this.lblCamera, 1, 0);
            this.tblInfo.Controls.Add(this.lblVehicleKey, 0, 1);
            this.tblInfo.Controls.Add(this.lblVehicle, 1, 1);
            this.tblInfo.Controls.Add(this.lblVehicleColorKey, 0, 2);
            this.tblInfo.Controls.Add(this.lblVehicleColor, 1, 2);
            this.tblInfo.Controls.Add(this.lblPlateColorKey, 0, 3);
            this.tblInfo.Controls.Add(this.lblPlateColor, 1, 3);
            this.tblInfo.Controls.Add(this.lblContentKey, 0, 4);
            this.tblInfo.Controls.Add(this.lblContent, 1, 4);
            this.tblInfo.Controls.Add(this.lblGpsKey, 0, 5);
            this.tblInfo.Controls.Add(this.lblGps, 1, 5);
            this.tblInfo.Controls.Add(this.lblNoteKey, 0, 6);
            this.tblInfo.Controls.Add(this.lblNote, 1, 6);
            this.tblInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblInfo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.tblInfo.Name = "tblInfo";
            this.tblInfo.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.tblInfo.RowCount = 7;
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.Size = new System.Drawing.Size(416, 40);
            this.tblInfo.TabIndex = 2;
            // 
            // lblCameraKey
            // 
            this.lblCameraKey.AutoSize = true;
            this.lblCameraKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCameraKey.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblCameraKey.Margin = new System.Windows.Forms.Padding(0, 3, 16, 3);
            this.lblCameraKey.Name = "lblCameraKey";
            this.lblCameraKey.Size = new System.Drawing.Size(60, 15);
            this.lblCameraKey.TabIndex = 0;
            this.lblCameraKey.Text = "Camera";
            // 
            // lblCamera
            // 
            this.lblCamera.AutoSize = true;
            this.lblCamera.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCamera.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblCamera.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblCamera.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblCamera.Name = "lblCamera";
            this.lblCamera.Size = new System.Drawing.Size(60, 15);
            this.lblCamera.TabIndex = 1;
            this.lblCamera.Text = "—";
            // 
            // lblVehicleKey
            // 
            this.lblVehicleKey.AutoSize = true;
            this.lblVehicleKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVehicleKey.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblVehicleKey.Margin = new System.Windows.Forms.Padding(0, 3, 16, 3);
            this.lblVehicleKey.Name = "lblVehicleKey";
            this.lblVehicleKey.Size = new System.Drawing.Size(60, 15);
            this.lblVehicleKey.TabIndex = 2;
            this.lblVehicleKey.Text = "Loại xe";
            // 
            // lblVehicle
            // 
            this.lblVehicle.AutoSize = true;
            this.lblVehicle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblVehicle.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblVehicle.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblVehicle.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblVehicle.Name = "lblVehicle";
            this.lblVehicle.Size = new System.Drawing.Size(60, 15);
            this.lblVehicle.TabIndex = 3;
            this.lblVehicle.Text = "—";
            // 
            // lblVehicleColorKey
            // 
            this.lblVehicleColorKey.AutoSize = true;
            this.lblVehicleColorKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVehicleColorKey.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblVehicleColorKey.Margin = new System.Windows.Forms.Padding(0, 3, 16, 3);
            this.lblVehicleColorKey.Name = "lblVehicleColorKey";
            this.lblVehicleColorKey.Size = new System.Drawing.Size(60, 15);
            this.lblVehicleColorKey.TabIndex = 4;
            this.lblVehicleColorKey.Text = "Màu xe";
            // 
            // lblVehicleColor
            // 
            this.lblVehicleColor.AutoSize = true;
            this.lblVehicleColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblVehicleColor.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblVehicleColor.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblVehicleColor.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblVehicleColor.Name = "lblVehicleColor";
            this.lblVehicleColor.Size = new System.Drawing.Size(60, 15);
            this.lblVehicleColor.TabIndex = 5;
            this.lblVehicleColor.Text = "—";
            // 
            // lblPlateColorKey
            // 
            this.lblPlateColorKey.AutoSize = true;
            this.lblPlateColorKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPlateColorKey.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblPlateColorKey.Margin = new System.Windows.Forms.Padding(0, 3, 16, 3);
            this.lblPlateColorKey.Name = "lblPlateColorKey";
            this.lblPlateColorKey.Size = new System.Drawing.Size(60, 15);
            this.lblPlateColorKey.TabIndex = 6;
            this.lblPlateColorKey.Text = "Màu biển";
            // 
            // lblPlateColor
            // 
            this.lblPlateColor.AutoSize = true;
            this.lblPlateColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPlateColor.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblPlateColor.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblPlateColor.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblPlateColor.Name = "lblPlateColor";
            this.lblPlateColor.Size = new System.Drawing.Size(60, 15);
            this.lblPlateColor.TabIndex = 7;
            this.lblPlateColor.Text = "—";
            // 
            // lblContentKey
            // 
            this.lblContentKey.AutoSize = true;
            this.lblContentKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblContentKey.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblContentKey.Margin = new System.Windows.Forms.Padding(0, 3, 16, 3);
            this.lblContentKey.Name = "lblContentKey";
            this.lblContentKey.Size = new System.Drawing.Size(60, 15);
            this.lblContentKey.TabIndex = 8;
            this.lblContentKey.Text = "Đối tượng";
            // 
            // lblContent
            // 
            this.lblContent.AutoSize = true;
            this.lblContent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblContent.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblContent.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblContent.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblContent.Name = "lblContent";
            this.lblContent.Size = new System.Drawing.Size(60, 15);
            this.lblContent.TabIndex = 9;
            this.lblContent.Text = "—";
            // 
            // lblGpsKey
            // 
            this.lblGpsKey.AutoSize = true;
            this.lblGpsKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGpsKey.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblGpsKey.Margin = new System.Windows.Forms.Padding(0, 3, 16, 3);
            this.lblGpsKey.Name = "lblGpsKey";
            this.lblGpsKey.Size = new System.Drawing.Size(60, 15);
            this.lblGpsKey.TabIndex = 10;
            this.lblGpsKey.Text = "Tọa độ GPS";
            // 
            // lblGps
            // 
            this.lblGps.AutoSize = true;
            this.lblGps.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblGps.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblGps.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblGps.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblGps.Name = "lblGps";
            this.lblGps.Size = new System.Drawing.Size(60, 15);
            this.lblGps.TabIndex = 11;
            this.lblGps.Text = "—";
            // 
            // lblNoteKey
            // 
            this.lblNoteKey.AutoSize = true;
            this.lblNoteKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNoteKey.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblNoteKey.Margin = new System.Windows.Forms.Padding(0, 3, 16, 3);
            this.lblNoteKey.Name = "lblNoteKey";
            this.lblNoteKey.Size = new System.Drawing.Size(60, 15);
            this.lblNoteKey.TabIndex = 12;
            this.lblNoteKey.Text = "Ghi chú";
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = true;
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblNote.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblNote.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(60, 15);
            this.lblNote.TabIndex = 13;
            this.lblNote.Text = "—";
            // 
            // tblActions
            // 
            this.tblActions.AutoSize = true;
            this.tblActions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tblActions.ColumnCount = 2;
            this.tblActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblActions.Controls.Add(this.btnVmsVideo, 0, 0);
            this.tblActions.Controls.Add(this.btnAlertVideo, 1, 0);
            this.tblActions.Controls.Add(this.btnSave, 0, 1);
            this.tblActions.Controls.Add(this.btnView, 1, 1);
            this.tblActions.Controls.Add(this.btnDetail, 0, 2);
            this.tblActions.SetColumnSpan(this.btnDetail, 2);
            this.tblActions.Controls.Add(this.btnRegBlack, 0, 3);
            this.tblActions.SetColumnSpan(this.btnRegBlack, 2);
            this.tblActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblActions.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.tblActions.Name = "tblActions";
            this.tblActions.RowCount = 4;
            this.tblActions.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblActions.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblActions.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblActions.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblActions.Size = new System.Drawing.Size(416, 120);
            this.tblActions.TabIndex = 3;
            // 
            // btnVmsVideo
            // 
            this.btnVmsVideo.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnVmsVideo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVmsVideo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnVmsVideo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnVmsVideo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 98, 196);
            this.btnVmsVideo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVmsVideo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnVmsVideo.ForeColor = System.Drawing.Color.White;
            this.btnVmsVideo.IconChar = FontAwesome.Sharp.IconChar.Play;
            this.btnVmsVideo.IconColor = System.Drawing.Color.White;
            this.btnVmsVideo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnVmsVideo.IconSize = 16;
            this.btnVmsVideo.Margin = new System.Windows.Forms.Padding(0, 0, 4, 6);
            this.btnVmsVideo.Name = "btnVmsVideo";
            this.btnVmsVideo.Size = new System.Drawing.Size(200, 32);
            this.btnVmsVideo.TabIndex = 0;
            this.btnVmsVideo.Text = "Video VMS";
            this.btnVmsVideo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnVmsVideo.UseVisualStyleBackColor = false;
            this.btnVmsVideo.Click += new System.EventHandler(this.btnVmsVideo_Click);
            // 
            // btnAlertVideo
            // 
            this.btnAlertVideo.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnAlertVideo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAlertVideo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAlertVideo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnAlertVideo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 98, 196);
            this.btnAlertVideo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlertVideo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAlertVideo.ForeColor = System.Drawing.Color.White;
            this.btnAlertVideo.IconChar = FontAwesome.Sharp.IconChar.Bell;
            this.btnAlertVideo.IconColor = System.Drawing.Color.White;
            this.btnAlertVideo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnAlertVideo.IconSize = 16;
            this.btnAlertVideo.Margin = new System.Windows.Forms.Padding(4, 0, 0, 6);
            this.btnAlertVideo.Name = "btnAlertVideo";
            this.btnAlertVideo.Size = new System.Drawing.Size(200, 32);
            this.btnAlertVideo.TabIndex = 0;
            this.btnAlertVideo.Text = "Video cảnh báo";
            this.btnAlertVideo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAlertVideo.UseVisualStyleBackColor = false;
            this.btnAlertVideo.Click += new System.EventHandler(this.btnAlertVideo_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.White;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 206, 214);
            this.btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 245, 251);
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(45, 52, 62);
            this.btnSave.IconChar = FontAwesome.Sharp.IconChar.Download;
            this.btnSave.IconColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.btnSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSave.IconSize = 16;
            this.btnSave.Margin = new System.Windows.Forms.Padding(0, 0, 4, 6);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(200, 32);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Lưu ảnh";
            this.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.Padding = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.btnSave.Paint += new System.Windows.Forms.PaintEventHandler(this.DropDownButton_Paint);
            // 
            // btnView
            // 
            this.btnView.BackColor = System.Drawing.Color.White;
            this.btnView.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnView.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 206, 214);
            this.btnView.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 245, 251);
            this.btnView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnView.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnView.ForeColor = System.Drawing.Color.FromArgb(45, 52, 62);
            this.btnView.IconChar = FontAwesome.Sharp.IconChar.Expand;
            this.btnView.IconColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.btnView.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnView.IconSize = 16;
            this.btnView.Margin = new System.Windows.Forms.Padding(4, 0, 0, 6);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(200, 32);
            this.btnView.TabIndex = 2;
            this.btnView.Text = "Xem ảnh lớn";
            this.btnView.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnView.UseVisualStyleBackColor = false;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // btnDetail
            // 
            this.btnDetail.BackColor = System.Drawing.Color.White;
            this.btnDetail.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDetail.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 206, 214);
            this.btnDetail.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 245, 251);
            this.btnDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDetail.ForeColor = System.Drawing.Color.FromArgb(45, 52, 62);
            this.btnDetail.IconChar = FontAwesome.Sharp.IconChar.CircleInfo;
            this.btnDetail.IconColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.btnDetail.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnDetail.IconSize = 16;
            this.btnDetail.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnDetail.Name = "btnDetail";
            this.btnDetail.Size = new System.Drawing.Size(200, 32);
            this.btnDetail.TabIndex = 3;
            this.btnDetail.Text = "Xem chi tiết";
            this.btnDetail.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDetail.UseVisualStyleBackColor = false;
            this.btnDetail.Click += new System.EventHandler(this.btnDetail_Click);
            // 
            // btnRegBlack
            // 
            this.btnRegBlack.BackColor = System.Drawing.Color.White;
            this.btnRegBlack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegBlack.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRegBlack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 206, 214);
            this.btnRegBlack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 245, 251);
            this.btnRegBlack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegBlack.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRegBlack.ForeColor = System.Drawing.Color.FromArgb(180, 35, 24);
            this.btnRegBlack.IconChar = FontAwesome.Sharp.IconChar.TriangleExclamation;
            this.btnRegBlack.IconColor = System.Drawing.Color.FromArgb(180, 35, 24);
            this.btnRegBlack.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnRegBlack.IconSize = 16;
            this.btnRegBlack.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnRegBlack.Name = "btnRegBlack";
            this.btnRegBlack.Size = new System.Drawing.Size(200, 32);
            this.btnRegBlack.TabIndex = 4;
            this.btnRegBlack.Text = "Đăng ký biển số cảnh báo";
            this.btnRegBlack.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRegBlack.UseVisualStyleBackColor = false;
            this.btnRegBlack.Click += new System.EventHandler(this.btnRegBlack_Click);
            // 
            // toolTip
            // 
            this.toolTip.SetToolTip(this.btnVmsVideo, "Mở video ghi hình trên VMS quanh thời điểm sự kiện");
            this.toolTip.SetToolTip(this.btnAlertVideo, "Mở video phần mềm tự ghi từ lúc có cảnh báo");
            // 
            // pager
            // 
            this.pager.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.pager.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pager.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pager.Location = new System.Drawing.Point(0, 604);
            this.pager.Name = "pager";
            this.pager.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.pager.PageSize = 100;
            this.pager.Size = new System.Drawing.Size(1000, 36);
            this.pager.TabIndex = 1;
            this.pager.PageRequested += new System.EventHandler<int>(this.pager_PageRequested);
            // 
            // filter
            // 
            this.filter.AutoSize = true;
            this.filter.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.filter.Dock = System.Windows.Forms.DockStyle.Top;
            this.filter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.filter.Location = new System.Drawing.Point(0, 0);
            this.filter.Name = "filter";
            this.filter.Padding = new System.Windows.Forms.Padding(12, 8, 12, 10);
            this.filter.ShowDeletedOption = true;
            this.filter.Size = new System.Drawing.Size(1000, 203);
            this.filter.TabIndex = 2;
            this.filter.SearchClicked += new System.EventHandler(this.filter_SearchClicked);
            this.filter.ExportClicked += new System.EventHandler<STM_Shared.Reports.ExportFormat>(this.filter_ExportClicked);
            this.filter.SourceChanged += new System.EventHandler(this.filter_SourceChanged);
            // 
            // EventReportForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.split);
            this.Controls.Add(this.pager);
            this.Controls.Add(this.filter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "EventReportForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "BÁO CÁO SỰ KIỆN";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.EventReportForm_KeyDown);
            this.split.Panel1.ResumeLayout(false);
            this.split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.split)).EndInit();
            this.split.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPlate)).EndInit();
            this.tblActions.ResumeLayout(false);
            this.tblActions.PerformLayout();
            this.menuSave.ResumeLayout(false);
            this.menuSave.PerformLayout();
            this.tblInfo.ResumeLayout(false);
            this.tblInfo.PerformLayout();
            this.flowTitle.ResumeLayout(false);
            this.flowTitle.PerformLayout();
            this.tblHeader.ResumeLayout(false);
            this.tblHeader.PerformLayout();
            this.preview.ResumeLayout(false);
            this.preview.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ContextMenuStrip menu;
        private System.Windows.Forms.ContextMenuStrip menuSave;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.SplitContainer split;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.TableLayoutPanel preview;
        private STM_AnNinh.Controls.Reports.ZoomPictureBox picMain;
        private System.Windows.Forms.TableLayoutPanel tblHeader;
        private System.Windows.Forms.PictureBox picPlate;
        private System.Windows.Forms.FlowLayoutPanel flowTitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblBadge;
        private System.Windows.Forms.TableLayoutPanel tblInfo;
        private System.Windows.Forms.TableLayoutPanel tblActions;
        private FontAwesome.Sharp.IconButton btnVmsVideo;
        private FontAwesome.Sharp.IconButton btnAlertVideo;
        private FontAwesome.Sharp.IconButton btnSave;
        private FontAwesome.Sharp.IconButton btnView;
        private FontAwesome.Sharp.IconButton btnDetail;
        private FontAwesome.Sharp.IconButton btnRegBlack;
        private STM_AnNinh.Controls.Reports.ReportPager pager;
        private STM_AnNinh.Controls.Reports.ReportFilterBar filter;
        private System.Windows.Forms.Label lblCameraKey;
        private System.Windows.Forms.Label lblCamera;
        private System.Windows.Forms.Label lblVehicleKey;
        private System.Windows.Forms.Label lblVehicle;
        private System.Windows.Forms.Label lblVehicleColorKey;
        private System.Windows.Forms.Label lblVehicleColor;
        private System.Windows.Forms.Label lblPlateColorKey;
        private System.Windows.Forms.Label lblPlateColor;
        private System.Windows.Forms.Label lblContentKey;
        private System.Windows.Forms.Label lblContent;
        private System.Windows.Forms.Label lblGpsKey;
        private System.Windows.Forms.Label lblGps;
        private System.Windows.Forms.Label lblNoteKey;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.ToolStripMenuItem miSave1;
        private System.Windows.Forms.ToolStripMenuItem miSave2;
        private System.Windows.Forms.ToolStripMenuItem miSave3;
    }
}
