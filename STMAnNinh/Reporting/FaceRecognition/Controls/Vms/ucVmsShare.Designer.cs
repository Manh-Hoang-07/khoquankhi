namespace STM_KhaiThac_AnNinh.Controls.Vms
{
    partial class ucVmsShare
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlTypes = new System.Windows.Forms.Panel();
            this.pnlImages = new System.Windows.Forms.Panel();
            this.pnlLine = new System.Windows.Forms.Panel();
            this.pnlCameras = new System.Windows.Forms.Panel();
            this.pnlQuick = new System.Windows.Forms.Panel();
            this.chkEnabled = new System.Windows.Forms.CheckBox();
            this.lblSummary = new System.Windows.Forms.Label();
            this.lblContentTitle = new System.Windows.Forms.Label();
            this.lblTypes = new System.Windows.Forms.Label();
            this.flowTypes = new System.Windows.Forms.FlowLayoutPanel();
            this.chkFace = new System.Windows.Forms.CheckBox();
            this.chkPlateEvent = new System.Windows.Forms.CheckBox();
            this.chkFireSmoke = new System.Windows.Forms.CheckBox();
            this.chkWeapon = new System.Windows.Forms.CheckBox();
            this.chkCrowd = new System.Windows.Forms.CheckBox();
            this.chkRestrictedArea = new System.Windows.Forms.CheckBox();
            this.chkFall = new System.Windows.Forms.CheckBox();
            this.chkLeave = new System.Windows.Forms.CheckBox();
            this.chkMaskGlasses = new System.Windows.Forms.CheckBox();
            this.lblImages = new System.Windows.Forms.Label();
            this.flowImages = new System.Windows.Forms.FlowLayoutPanel();
            this.chkFrame = new System.Windows.Forms.CheckBox();
            this.chkCrop = new System.Windows.Forms.CheckBox();
            this.chkPlateImage = new System.Windows.Forms.CheckBox();
            this.lblImageMode = new System.Windows.Forms.Label();
            this.cboImageMode = new System.Windows.Forms.ComboBox();
            this.chkSelfSigned = new System.Windows.Forms.CheckBox();
            this.lblCameraTitle = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cboShow = new System.Windows.Forms.ComboBox();
            this.cboMachine = new System.Windows.Forms.ComboBox();
            this.btnFindIds = new FontAwesome.Sharp.IconButton();
            this.btnTest = new FontAwesome.Sharp.IconButton();
            this.btnRefresh = new FontAwesome.Sharp.IconButton();
            this.lblQuick = new System.Windows.Forms.Label();
            this.lblUrl = new System.Windows.Forms.Label();
            this.txtUrl = new System.Windows.Forms.TextBox();
            this.lblToken = new System.Windows.Forms.Label();
            this.txtToken = new System.Windows.Forms.TextBox();
            this.btnApply = new FontAwesome.Sharp.IconButton();
            this.grid = new System.Windows.Forms.DataGridView();
            this.lblStatus = new System.Windows.Forms.Label();
            this.colEnabled = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colMachine = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCamera = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUrl = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colToken = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVmsId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLast = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colResult = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFailed = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlHeader.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlTypes.SuspendLayout();
            this.flowTypes.SuspendLayout();
            this.pnlImages.SuspendLayout();
            this.flowImages.SuspendLayout();
            this.pnlCameras.SuspendLayout();
            this.pnlQuick.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(236, 242, 250);
            this.pnlHeader.Controls.Add(this.lblSummary);
            this.pnlHeader.Controls.Add(this.chkEnabled);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(980, 44);
            this.pnlHeader.TabIndex = 0;
            // 
            // chkEnabled
            // 
            this.chkEnabled.AutoSize = true;
            this.chkEnabled.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.chkEnabled.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.chkEnabled.UseVisualStyleBackColor = true;
            this.chkEnabled.Location = new System.Drawing.Point(12, 11);
            this.chkEnabled.Name = "chkEnabled";
            this.chkEnabled.TabIndex = 0;
            this.chkEnabled.Text = "Chia sẻ sự kiện nhận dạng sang VMS";
            this.chkEnabled.CheckedChanged += new System.EventHandler(this.chkEnabled_CheckedChanged);
            // 
            // lblSummary
            // 
            this.lblSummary.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblSummary.Location = new System.Drawing.Point(440, 0);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(528, 44);
            this.lblSummary.TabIndex = 1;
            // 
            // pnlContent
            // 
            this.pnlContent.Controls.Add(this.lblContentTitle);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlContent.Location = new System.Drawing.Point(0, 44);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(980, 34);
            this.pnlContent.TabIndex = 1;
            // 
            // lblContentTitle
            // 
            this.lblContentTitle.AutoSize = true;
            this.lblContentTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblContentTitle.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblContentTitle.Location = new System.Drawing.Point(12, 10);
            this.lblContentTitle.Name = "lblContentTitle";
            this.lblContentTitle.TabIndex = 0;
            this.lblContentTitle.Text = "Nội dung gửi";
            // 
            // pnlTypes
            // 
            this.pnlTypes.Controls.Add(this.flowTypes);
            this.pnlTypes.Controls.Add(this.lblTypes);
            this.pnlTypes.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTypes.Location = new System.Drawing.Point(0, 78);
            this.pnlTypes.Name = "pnlTypes";
            this.pnlTypes.Size = new System.Drawing.Size(980, 54);
            this.pnlTypes.Resize += new System.EventHandler(this.pnlRows_Resize);
            this.pnlTypes.TabIndex = 2;
            // 
            // lblTypes
            // 
            this.lblTypes.AutoSize = true;
            this.lblTypes.Location = new System.Drawing.Point(12, 5);
            this.lblTypes.Name = "lblTypes";
            this.lblTypes.TabIndex = 0;
            this.lblTypes.Text = "Loại sự kiện:";
            // 
            // flowTypes
            // 
            this.flowTypes.Controls.Add(this.chkFace);
            this.flowTypes.Controls.Add(this.chkPlateEvent);
            this.flowTypes.Controls.Add(this.chkFireSmoke);
            this.flowTypes.Controls.Add(this.chkWeapon);
            this.flowTypes.Controls.Add(this.chkCrowd);
            this.flowTypes.Controls.Add(this.chkRestrictedArea);
            this.flowTypes.Controls.Add(this.chkFall);
            this.flowTypes.Controls.Add(this.chkLeave);
            this.flowTypes.Controls.Add(this.chkMaskGlasses);
            this.flowTypes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.flowTypes.Location = new System.Drawing.Point(120, 0);
            this.flowTypes.Name = "flowTypes";
            this.flowTypes.Size = new System.Drawing.Size(848, 50);
            this.flowTypes.TabIndex = 1;
            // 
            // chkFace
            // 
            this.chkFace.AutoSize = true;
            this.chkFace.Margin = new System.Windows.Forms.Padding(0, 4, 22, 2);
            this.chkFace.Tag = "khuon_mat";
            this.chkFace.UseVisualStyleBackColor = true;
            this.chkFace.Location = new System.Drawing.Point(0, 0);
            this.chkFace.Name = "chkFace";
            this.chkFace.TabIndex = 0;
            this.chkFace.Text = "Khuôn mặt";
            // 
            // chkPlateEvent
            // 
            this.chkPlateEvent.AutoSize = true;
            this.chkPlateEvent.Margin = new System.Windows.Forms.Padding(0, 4, 22, 2);
            this.chkPlateEvent.Tag = "bien_so";
            this.chkPlateEvent.UseVisualStyleBackColor = true;
            this.chkPlateEvent.Location = new System.Drawing.Point(0, 0);
            this.chkPlateEvent.Name = "chkPlateEvent";
            this.chkPlateEvent.TabIndex = 1;
            this.chkPlateEvent.Text = "Biển số";
            // 
            // chkFireSmoke
            // 
            this.chkFireSmoke.AutoSize = true;
            this.chkFireSmoke.Margin = new System.Windows.Forms.Padding(0, 4, 22, 2);
            this.chkFireSmoke.Tag = "khoi_chay";
            this.chkFireSmoke.UseVisualStyleBackColor = true;
            this.chkFireSmoke.Location = new System.Drawing.Point(0, 0);
            this.chkFireSmoke.Name = "chkFireSmoke";
            this.chkFireSmoke.TabIndex = 2;
            this.chkFireSmoke.Text = "Khói lửa";
            // 
            // chkWeapon
            // 
            this.chkWeapon.AutoSize = true;
            this.chkWeapon.Margin = new System.Windows.Forms.Padding(0, 4, 22, 2);
            this.chkWeapon.Tag = "vu_khi";
            this.chkWeapon.UseVisualStyleBackColor = true;
            this.chkWeapon.Location = new System.Drawing.Point(0, 0);
            this.chkWeapon.Name = "chkWeapon";
            this.chkWeapon.TabIndex = 3;
            this.chkWeapon.Text = "Vũ khí";
            // 
            // chkCrowd
            // 
            this.chkCrowd.AutoSize = true;
            this.chkCrowd.Margin = new System.Windows.Forms.Padding(0, 4, 22, 2);
            this.chkCrowd.Tag = "dam_dong";
            this.chkCrowd.UseVisualStyleBackColor = true;
            this.chkCrowd.Location = new System.Drawing.Point(0, 0);
            this.chkCrowd.Name = "chkCrowd";
            this.chkCrowd.TabIndex = 4;
            this.chkCrowd.Text = "Đám đông";
            // 
            // chkRestrictedArea
            // 
            this.chkRestrictedArea.AutoSize = true;
            this.chkRestrictedArea.Margin = new System.Windows.Forms.Padding(0, 4, 22, 2);
            this.chkRestrictedArea.Tag = "vung_cam";
            this.chkRestrictedArea.UseVisualStyleBackColor = true;
            this.chkRestrictedArea.Location = new System.Drawing.Point(0, 0);
            this.chkRestrictedArea.Name = "chkRestrictedArea";
            this.chkRestrictedArea.TabIndex = 5;
            this.chkRestrictedArea.Text = "Xâm nhập vùng cấm";
            // 
            // chkFall
            // 
            this.chkFall.AutoSize = true;
            this.chkFall.Margin = new System.Windows.Forms.Padding(0, 4, 22, 2);
            this.chkFall.Tag = "nga";
            this.chkFall.UseVisualStyleBackColor = true;
            this.chkFall.Location = new System.Drawing.Point(0, 0);
            this.chkFall.Name = "chkFall";
            this.chkFall.TabIndex = 6;
            this.chkFall.Text = "Ngã";
            // 
            // chkLeave
            // 
            this.chkLeave.AutoSize = true;
            this.chkLeave.Margin = new System.Windows.Forms.Padding(0, 4, 22, 2);
            this.chkLeave.Tag = "roi_di";
            this.chkLeave.UseVisualStyleBackColor = true;
            this.chkLeave.Location = new System.Drawing.Point(0, 0);
            this.chkLeave.Name = "chkLeave";
            this.chkLeave.TabIndex = 7;
            this.chkLeave.Text = "Rời vị trí";
            // 
            // chkMaskGlasses
            // 
            this.chkMaskGlasses.AutoSize = true;
            this.chkMaskGlasses.Margin = new System.Windows.Forms.Padding(0, 4, 22, 2);
            this.chkMaskGlasses.Tag = "khautrang_kinhram";
            this.chkMaskGlasses.UseVisualStyleBackColor = true;
            this.chkMaskGlasses.Location = new System.Drawing.Point(0, 0);
            this.chkMaskGlasses.Name = "chkMaskGlasses";
            this.chkMaskGlasses.TabIndex = 8;
            this.chkMaskGlasses.Text = "Khẩu trang và kính râm";
            // 
            // pnlImages
            // 
            this.pnlImages.Controls.Add(this.flowImages);
            this.pnlImages.Controls.Add(this.lblImages);
            this.pnlImages.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlImages.Location = new System.Drawing.Point(0, 132);
            this.pnlImages.Name = "pnlImages";
            this.pnlImages.Size = new System.Drawing.Size(980, 38);
            this.pnlImages.TabIndex = 3;
            // 
            // lblImages
            // 
            this.lblImages.AutoSize = true;
            this.lblImages.Location = new System.Drawing.Point(12, 6);
            this.lblImages.Name = "lblImages";
            this.lblImages.TabIndex = 0;
            this.lblImages.Text = "Ảnh gửi kèm:";
            // 
            // flowImages
            // 
            this.flowImages.Controls.Add(this.chkFrame);
            this.flowImages.Controls.Add(this.chkCrop);
            this.flowImages.Controls.Add(this.chkPlateImage);
            this.flowImages.Controls.Add(this.lblImageMode);
            this.flowImages.Controls.Add(this.cboImageMode);
            this.flowImages.Controls.Add(this.chkSelfSigned);
            this.flowImages.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.flowImages.Location = new System.Drawing.Point(120, 1);
            this.flowImages.Name = "flowImages";
            this.flowImages.Size = new System.Drawing.Size(848, 30);
            this.flowImages.TabIndex = 1;
            // 
            // chkFrame
            // 
            this.chkFrame.AutoSize = true;
            this.chkFrame.Margin = new System.Windows.Forms.Padding(0, 4, 22, 2);
            this.chkFrame.UseVisualStyleBackColor = true;
            this.chkFrame.Location = new System.Drawing.Point(0, 0);
            this.chkFrame.Name = "chkFrame";
            this.chkFrame.TabIndex = 0;
            this.chkFrame.Text = "Toàn cảnh";
            // 
            // chkCrop
            // 
            this.chkCrop.AutoSize = true;
            this.chkCrop.Margin = new System.Windows.Forms.Padding(0, 4, 22, 2);
            this.chkCrop.UseVisualStyleBackColor = true;
            this.chkCrop.Location = new System.Drawing.Point(0, 0);
            this.chkCrop.Name = "chkCrop";
            this.chkCrop.TabIndex = 1;
            this.chkCrop.Text = "Đối tượng";
            // 
            // chkPlateImage
            // 
            this.chkPlateImage.AutoSize = true;
            this.chkPlateImage.Margin = new System.Windows.Forms.Padding(0, 4, 22, 2);
            this.chkPlateImage.UseVisualStyleBackColor = true;
            this.chkPlateImage.Location = new System.Drawing.Point(0, 0);
            this.chkPlateImage.Name = "chkPlateImage";
            this.chkPlateImage.TabIndex = 2;
            this.chkPlateImage.Text = "Biển số";
            // 
            // lblImageMode
            // 
            this.lblImageMode.AutoSize = true;
            this.lblImageMode.Margin = new System.Windows.Forms.Padding(0, 5, 4, 0);
            this.lblImageMode.Location = new System.Drawing.Point(0, 0);
            this.lblImageMode.Name = "lblImageMode";
            this.lblImageMode.TabIndex = 3;
            this.lblImageMode.Text = "Cách truyền ảnh:";
            // 
            // cboImageMode
            // 
            this.cboImageMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboImageMode.Items.AddRange(new object[] { "File (multipart)", "Base64 (trong JSON)" });
            this.cboImageMode.Margin = new System.Windows.Forms.Padding(0, 1, 22, 2);
            this.cboImageMode.Location = new System.Drawing.Point(0, 0);
            this.cboImageMode.Name = "cboImageMode";
            this.cboImageMode.Size = new System.Drawing.Size(150, 23);
            this.cboImageMode.TabIndex = 4;
            // 
            // chkSelfSigned
            // 
            this.chkSelfSigned.AutoSize = true;
            this.chkSelfSigned.Margin = new System.Windows.Forms.Padding(0, 4, 22, 2);
            this.toolTip.SetToolTip(this.chkSelfSigned, "Bật khi VMS trong mạng nội bộ dùng chứng chỉ tự tạo. Chỉ áp dụng cho kết nối tới VMS.");
            this.chkSelfSigned.UseVisualStyleBackColor = true;
            this.chkSelfSigned.Location = new System.Drawing.Point(0, 0);
            this.chkSelfSigned.Name = "chkSelfSigned";
            this.chkSelfSigned.TabIndex = 5;
            this.chkSelfSigned.Text = "Chấp nhận chứng chỉ HTTPS tự ký";
            // 
            // pnlLine
            // 
            this.pnlLine.BackColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.pnlLine.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLine.Location = new System.Drawing.Point(0, 170);
            this.pnlLine.Name = "pnlLine";
            this.pnlLine.Size = new System.Drawing.Size(980, 1);
            this.pnlLine.TabIndex = 4;
            // 
            // pnlCameras
            // 
            this.pnlCameras.Controls.Add(this.btnRefresh);
            this.pnlCameras.Controls.Add(this.btnTest);
            this.pnlCameras.Controls.Add(this.btnFindIds);
            this.pnlCameras.Controls.Add(this.cboMachine);
            this.pnlCameras.Controls.Add(this.cboShow);
            this.pnlCameras.Controls.Add(this.txtSearch);
            this.pnlCameras.Controls.Add(this.lblCameraTitle);
            this.pnlCameras.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCameras.Location = new System.Drawing.Point(0, 171);
            this.pnlCameras.Name = "pnlCameras";
            this.pnlCameras.Size = new System.Drawing.Size(980, 70);
            this.pnlCameras.TabIndex = 5;
            // 
            // lblCameraTitle
            // 
            this.lblCameraTitle.AutoSize = true;
            this.lblCameraTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblCameraTitle.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblCameraTitle.Location = new System.Drawing.Point(12, 10);
            this.lblCameraTitle.Name = "lblCameraTitle";
            this.lblCameraTitle.TabIndex = 0;
            this.lblCameraTitle.Text = "Camera và địa chỉ nhận";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(12, 37);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(180, 23);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // cboShow
            // 
            this.cboShow.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboShow.Items.AddRange(new object[] { "Tất cả camera", "Đang chia sẻ", "Đang có lỗi", "Thiếu VMS ID" });
            this.cboShow.Location = new System.Drawing.Point(200, 37);
            this.cboShow.Name = "cboShow";
            this.cboShow.Size = new System.Drawing.Size(150, 23);
            this.cboShow.TabIndex = 2;
            this.cboShow.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // cboMachine
            // 
            this.cboMachine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMachine.Location = new System.Drawing.Point(358, 37);
            this.cboMachine.Name = "cboMachine";
            this.cboMachine.Size = new System.Drawing.Size(170, 23);
            this.cboMachine.TabIndex = 3;
            this.cboMachine.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // btnFindIds
            // 
            this.btnFindIds.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFindIds.BackColor = System.Drawing.Color.White;
            this.btnFindIds.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.btnFindIds.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindIds.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnFindIds.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.btnFindIds.IconColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnFindIds.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnFindIds.IconSize = 16;
            this.btnFindIds.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnFindIds.UseVisualStyleBackColor = false;
            this.btnFindIds.Location = new System.Drawing.Point(604, 35);
            this.btnFindIds.Name = "btnFindIds";
            this.btnFindIds.Size = new System.Drawing.Size(132, 28);
            this.btnFindIds.TabIndex = 4;
            this.btnFindIds.Text = "Tự dò VMS ID";
            this.btnFindIds.Click += new System.EventHandler(this.btnFindIds_Click);
            // 
            // btnTest
            // 
            this.btnTest.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTest.BackColor = System.Drawing.Color.White;
            this.btnTest.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.btnTest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTest.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnTest.IconChar = FontAwesome.Sharp.IconChar.PaperPlane;
            this.btnTest.IconColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnTest.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnTest.IconSize = 16;
            this.btnTest.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnTest.UseVisualStyleBackColor = false;
            this.btnTest.Location = new System.Drawing.Point(744, 35);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(90, 28);
            this.btnTest.TabIndex = 5;
            this.btnTest.Text = "Gửi thử";
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnRefresh.IconChar = FontAwesome.Sharp.IconChar.RotateRight;
            this.btnRefresh.IconColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnRefresh.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnRefresh.IconSize = 16;
            this.btnRefresh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Location = new System.Drawing.Point(842, 35);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(126, 28);
            this.btnRefresh.TabIndex = 6;
            this.btnRefresh.Text = "Làm mới kết quả";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // pnlQuick
            // 
            this.pnlQuick.BackColor = System.Drawing.Color.FromArgb(236, 242, 250);
            this.pnlQuick.Controls.Add(this.btnApply);
            this.pnlQuick.Controls.Add(this.txtToken);
            this.pnlQuick.Controls.Add(this.lblToken);
            this.pnlQuick.Controls.Add(this.txtUrl);
            this.pnlQuick.Controls.Add(this.lblUrl);
            this.pnlQuick.Controls.Add(this.lblQuick);
            this.pnlQuick.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlQuick.Location = new System.Drawing.Point(0, 241);
            this.pnlQuick.Name = "pnlQuick";
            this.pnlQuick.Size = new System.Drawing.Size(980, 40);
            this.pnlQuick.TabIndex = 6;
            // 
            // lblQuick
            // 
            this.lblQuick.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblQuick.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblQuick.Location = new System.Drawing.Point(12, 0);
            this.lblQuick.Name = "lblQuick";
            this.lblQuick.Size = new System.Drawing.Size(212, 40);
            this.lblQuick.TabIndex = 0;
            this.lblQuick.Text = "Điền nhanh cho camera đang chọn:";
            // 
            // lblUrl
            // 
            this.lblUrl.AutoSize = true;
            this.lblUrl.Location = new System.Drawing.Point(230, 12);
            this.lblUrl.Name = "lblUrl";
            this.lblUrl.TabIndex = 1;
            this.lblUrl.Text = "REST URL:";
            // 
            // txtUrl
            // 
            this.txtUrl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtUrl.MaxLength = 500;
            this.txtUrl.Location = new System.Drawing.Point(292, 8);
            this.txtUrl.Name = "txtUrl";
            this.txtUrl.Size = new System.Drawing.Size(350, 23);
            this.txtUrl.TabIndex = 2;
            // 
            // lblToken
            // 
            this.lblToken.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblToken.AutoSize = true;
            this.lblToken.Location = new System.Drawing.Point(652, 12);
            this.lblToken.Name = "lblToken";
            this.lblToken.TabIndex = 3;
            this.lblToken.Text = "Token:";
            // 
            // txtToken
            // 
            this.txtToken.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtToken.MaxLength = 500;
            this.txtToken.UseSystemPasswordChar = true;
            this.txtToken.Location = new System.Drawing.Point(698, 8);
            this.txtToken.Name = "txtToken";
            this.txtToken.Size = new System.Drawing.Size(150, 23);
            this.txtToken.TabIndex = 4;
            // 
            // btnApply
            // 
            this.btnApply.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApply.BackColor = System.Drawing.Color.White;
            this.btnApply.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(218, 223, 231);
            this.btnApply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApply.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnApply.IconChar = FontAwesome.Sharp.IconChar.ArrowDown;
            this.btnApply.IconColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnApply.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnApply.IconSize = 16;
            this.btnApply.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnApply.UseVisualStyleBackColor = false;
            this.btnApply.Location = new System.Drawing.Point(858, 6);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(110, 28);
            this.btnApply.TabIndex = 5;
            this.btnApply.Text = "Điền vào";
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colEnabled,
            this.colMachine,
            this.colCamera,
            this.colUrl,
            this.colToken,
            this.colVmsId,
            this.colLast,
            this.colResult,
            this.colSent,
            this.colFailed});
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 281);
            this.grid.Name = "grid";
            this.grid.RowHeadersVisible = false;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(980, 269);
            this.grid.TabIndex = 5;
            this.grid.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.grid_CellFormatting);
            this.grid.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_CellValueChanged);
            this.grid.CurrentCellDirtyStateChanged += new System.EventHandler(this.grid_CurrentCellDirtyStateChanged);
            this.grid.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.grid_EditingControlShowing);
            this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);
            // 
            // colEnabled
            // 
            this.colEnabled.FillWeight = 42F;
            this.colEnabled.HeaderText = "Bật";
            this.colEnabled.MinimumWidth = 40;
            this.colEnabled.Name = "colEnabled";
            // 
            // colMachine
            // 
            this.colMachine.FillWeight = 85F;
            this.colMachine.HeaderText = "Máy xử lý";
            this.colMachine.MinimumWidth = 60;
            this.colMachine.Name = "colMachine";
            this.colMachine.ReadOnly = true;
            this.colMachine.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colCamera
            // 
            this.colCamera.FillWeight = 135F;
            this.colCamera.HeaderText = "Camera";
            this.colCamera.MinimumWidth = 90;
            this.colCamera.Name = "colCamera";
            this.colCamera.ReadOnly = true;
            this.colCamera.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colUrl
            // 
            this.colUrl.FillWeight = 290F;
            this.colUrl.HeaderText = "REST URL";
            this.colUrl.MaxInputLength = 500;
            this.colUrl.MinimumWidth = 120;
            this.colUrl.Name = "colUrl";
            this.colUrl.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colToken
            // 
            this.colToken.FillWeight = 62F;
            this.colToken.HeaderText = "Token";
            this.colToken.MinimumWidth = 55;
            this.colToken.Name = "colToken";
            this.colToken.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colVmsId
            // 
            this.colVmsId.FillWeight = 165F;
            this.colVmsId.HeaderText = "VMS ID (camera)";
            this.colVmsId.MaxInputLength = 100;
            this.colVmsId.MinimumWidth = 110;
            this.colVmsId.Name = "colVmsId";
            this.colVmsId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colLast
            // 
            this.colLast.FillWeight = 98F;
            this.colLast.HeaderText = "Gửi gần nhất";
            this.colLast.MinimumWidth = 100;
            this.colLast.Name = "colLast";
            this.colLast.ReadOnly = true;
            this.colLast.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colResult
            // 
            this.colResult.FillWeight = 150F;
            this.colResult.HeaderText = "Kết quả";
            this.colResult.MinimumWidth = 90;
            this.colResult.Name = "colResult";
            this.colResult.ReadOnly = true;
            this.colResult.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSent
            // 
            this.colSent.FillWeight = 55F;
            this.colSent.HeaderText = "Đã gửi";
            this.colSent.MinimumWidth = 55;
            this.colSent.Name = "colSent";
            this.colSent.ReadOnly = true;
            this.colSent.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colFailed
            // 
            this.colFailed.FillWeight = 58F;
            this.colFailed.HeaderText = "Lỗi";
            this.colFailed.MinimumWidth = 60;
            this.colFailed.Name = "colFailed";
            this.colFailed.ReadOnly = true;
            this.colFailed.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Location = new System.Drawing.Point(0, 550);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblStatus.Size = new System.Drawing.Size(980, 30);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ucVmsShare
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.grid);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.pnlQuick);
            this.Controls.Add(this.pnlCameras);
            this.Controls.Add(this.pnlLine);
            this.Controls.Add(this.pnlImages);
            this.Controls.Add(this.pnlTypes);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "ucVmsShare";
            this.Size = new System.Drawing.Size(980, 580);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.pnlTypes.ResumeLayout(false);
            this.pnlTypes.PerformLayout();
            this.flowTypes.ResumeLayout(false);
            this.flowTypes.PerformLayout();
            this.pnlImages.ResumeLayout(false);
            this.pnlImages.PerformLayout();
            this.flowImages.ResumeLayout(false);
            this.flowImages.PerformLayout();
            this.pnlCameras.ResumeLayout(false);
            this.pnlCameras.PerformLayout();
            this.pnlQuick.ResumeLayout(false);
            this.pnlQuick.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlTypes;
        private System.Windows.Forms.Panel pnlImages;
        private System.Windows.Forms.Panel pnlLine;
        private System.Windows.Forms.Panel pnlCameras;
        private System.Windows.Forms.Panel pnlQuick;
        private System.Windows.Forms.CheckBox chkEnabled;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Label lblContentTitle;
        private System.Windows.Forms.Label lblTypes;
        private System.Windows.Forms.FlowLayoutPanel flowTypes;
        private System.Windows.Forms.CheckBox chkFace;
        private System.Windows.Forms.CheckBox chkPlateEvent;
        private System.Windows.Forms.CheckBox chkFireSmoke;
        private System.Windows.Forms.CheckBox chkWeapon;
        private System.Windows.Forms.CheckBox chkCrowd;
        private System.Windows.Forms.CheckBox chkRestrictedArea;
        private System.Windows.Forms.CheckBox chkFall;
        private System.Windows.Forms.CheckBox chkLeave;
        private System.Windows.Forms.CheckBox chkMaskGlasses;
        private System.Windows.Forms.Label lblImages;
        private System.Windows.Forms.FlowLayoutPanel flowImages;
        private System.Windows.Forms.CheckBox chkFrame;
        private System.Windows.Forms.CheckBox chkCrop;
        private System.Windows.Forms.CheckBox chkPlateImage;
        private System.Windows.Forms.Label lblImageMode;
        private System.Windows.Forms.ComboBox cboImageMode;
        private System.Windows.Forms.CheckBox chkSelfSigned;
        private System.Windows.Forms.Label lblCameraTitle;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cboShow;
        private System.Windows.Forms.ComboBox cboMachine;
        private FontAwesome.Sharp.IconButton btnFindIds;
        private FontAwesome.Sharp.IconButton btnTest;
        private FontAwesome.Sharp.IconButton btnRefresh;
        private System.Windows.Forms.Label lblQuick;
        private System.Windows.Forms.Label lblUrl;
        private System.Windows.Forms.TextBox txtUrl;
        private System.Windows.Forms.Label lblToken;
        private System.Windows.Forms.TextBox txtToken;
        private FontAwesome.Sharp.IconButton btnApply;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colEnabled;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMachine;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCamera;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUrl;
        private System.Windows.Forms.DataGridViewTextBoxColumn colToken;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVmsId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLast;
        private System.Windows.Forms.DataGridViewTextBoxColumn colResult;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFailed;
    }
}
