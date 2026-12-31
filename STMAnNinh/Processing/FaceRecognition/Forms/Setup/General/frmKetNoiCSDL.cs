using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pg;
using STM.Shared.Security;
using STM_AnNinh.Core;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Core.Startup;
using STM_AnNinh.Core.Stores;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Data.Connection;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Storage;

namespace STM_AnNinh.Forms.Setup.General
{
    /// <summary>
    /// Cấu hình kết nối CSDL ngay trên phần mềm: kiểm tra kết nối, tạo / nâng cấp CSDL theo version,
    /// chọn máy xử lý của máy tính này, thông số lưu ảnh và ElasticSearch.
    /// Mọi thao tác CSDL chạy nền (Task); giao diện chỉ khóa nút và hiện tiến trình.
    /// </summary>
    public partial class frmKetNoiCSDL : Form
    {
        static readonly Color MauOk = Color.SeaGreen;
        static readonly Color MauCanhBao = Color.DarkOrange;
        static readonly Color MauLoi = Color.Firebrick;

        readonly ConnectionConfig original;
        readonly string startupError;
        readonly bool isStartup;

        bool busy;
        /// <summary>Kết nối được và cấu trúc CSDL đã ở phiên bản mới nhất.</summary>
        bool dbReady;

        /// <summary>0 = Máy hiện tại (ổ local + cổng web 85), 1 = Máy khác (đường dẫn mạng \\IP\\Share + tài khoản).</summary>
        const int CheDoMayHienTai = 0;
        const int CheDoMayKhac = 1;

        /// <summary>Cấu hình đã lưu (khi DialogResult = OK).</summary>
        public ConnectionConfig Config { get; private set; }

        /// <summary>Thông số kết nối hoặc máy xử lý đã đổi so với lúc mở form (đang chạy thì phải khởi động lại).</summary>
        public bool ConnectionChanged { get; private set; }

        class MayItem
        {
            public MachineRecord May;
            public override string ToString()
            {
                string s = May.DisplayText;
                if (May.CameraCount > 0) s += "  (" + May.CameraCount + " camera)";
                if (May.IsOnline && !string.IsNullOrEmpty(May.HostName) &&
                    !string.Equals(May.HostName, Environment.MachineName, StringComparison.OrdinalIgnoreCase))
                    s += "  — đang chạy trên " + May.HostName;
                return s;
            }
        }

        /// <summary>Constructor cho Designer.</summary>
        public frmKetNoiCSDL() : this(new ConnectionConfig(), null, false) { }

        /// <param name="cfg">Cấu hình hiện tại (không bị sửa trực tiếp).</param>
        /// <param name="error">Lỗi lúc khởi động (hiện ở dòng trạng thái).</param>
        /// <param name="startup">Mở lúc khởi động: nút Hủy thành Thoát.</param>
        public frmKetNoiCSDL(ConnectionConfig cfg, string error, bool startup)
        {
            InitializeComponent();
            original = (cfg ?? new ConnectionConfig()).Clone();
            startupError = error;
            isStartup = startup;
        }

        #region nạp / dựng cấu hình
        private async void frmKetNoiCSDL_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            ConnectionConfig c = original;
            txtHost.Text = c.Host;
            numPort.Value = Clamp(c.Port, numPort);
            txtDatabase.Text = c.Database;
            txtUser.Text = c.Username;
            txtPassword.Text = c.Password;
            numPoolMax.Value = Clamp(c.PoolMax, numPoolMax);
            numTimeout.Value = Clamp(c.ConnectTimeout, numTimeout);

            cbvNoiLuuAnh.Items.Clear();
            cbvNoiLuuAnh.Items.Add("Máy hiện tại");
            cbvNoiLuuAnh.Items.Add("Máy khác");
            txtIPMayChu.Text = c.IPMayChu;
            txtThuMucAnh.Text = c.ImageFolder;
            numPortImageServer.Value = Clamp(c.ImageServerPort > 0 ? c.ImageServerPort : 85, numPortImageServer);
            if (c.ShareCredential != null)
            {
                txtShareUser.Text = c.ShareCredential.TaiKhoan ?? "";
                txtSharePassword.Text = "";
            }
            cbvNoiLuuAnh.SelectedIndex = StorageFolders.LaDuongDanMang(c.ImageFolder) ? CheDoMayKhac : CheDoMayHienTai;
            CapNhatCheDoNoiLuuAnh();
            numTimeDemNguoc.Value = Clamp(c.TimeDemNguoc, numTimeDemNguoc);
            txtUriES.Text = c.UriES;
            txtUserES.Text = c.UserES;
            txtPassES.Text = c.PassES;
            txtKeyES.Text = c.KeyES;

            NapCauHinhVms(c.Video ?? new VideoPlaybackConfig());
            original.Mqtt = ConnectionConfigStore.LoadMqtt() ?? original.Mqtt;
            FillMqtt(original.Mqtt ?? new MqttEndpointConfig());

            if (isStartup) btnHuy.Text = "Thoát";
            CapNhatNutLuu();

            if (!string.IsNullOrWhiteSpace(c.Host) && !string.IsNullOrWhiteSpace(c.Database))
                await KiemTraAsync(startupError);
            else
                HienTrangThai(startupError ?? "Nhập thông tin máy chủ rồi bấm \"Kiểm tra kết nối\".", startupError != null ? MauLoi : SystemColors.ControlText);
        }

        static decimal Clamp(int v, NumericUpDown n)
        {
            return Math.Max(n.Minimum, Math.Min(n.Maximum, v));
        }

        ConnectionConfig BuildConfig()
        {
            ConnectionConfig c = original.Clone();
            c.Host = txtHost.Text.Trim();
            c.Port = (int)numPort.Value;
            c.Database = txtDatabase.Text.Trim();
            c.Username = txtUser.Text.Trim();
            c.Password = txtPassword.Text;
            c.PoolMax = (int)numPoolMax.Value;
            c.ConnectTimeout = (int)numTimeout.Value;

            var may = cboMay.SelectedItem as MayItem;
            c.MachineId = may != null ? may.May.Id : (int?)null;

            c.IPMayChu = txtIPMayChu.Text.Trim();
            c.ImageFolder = txtThuMucAnh.Text.Trim();
            c.ImageServerPort = (int)numPortImageServer.Value;
            string mayShare, share;
            if (StorageFolders.ChiaUNC(c.ImageFolder, out mayShare, out share) &&
                !string.IsNullOrWhiteSpace(txtShareUser.Text))
            {
                c.ShareCredential = new ShareCredentialConfig
                {
                    TaiKhoan = txtShareUser.Text.Trim(),
                    Password = txtSharePassword.Text
                };
            }
            else if (StorageFolders.ChiaUNC(c.ImageFolder, out mayShare, out share) &&
                     original.ShareCredential != null &&
                     string.Equals(original.ImageFolder != null ? StorageFolders.MayCua(original.ImageFolder) : "", mayShare, StringComparison.OrdinalIgnoreCase))
            {
                // Tài khoản chưa đổi (trường mật khẩu trống), đường dẫn UNC vẫn trỏ cùng máy.
                c.ShareCredential = original.ShareCredential;
            }
            else
            {
                c.ShareCredential = null;
            }
            c.TimeDemNguoc = (int)numTimeDemNguoc.Value;
            c.UriES = txtUriES.Text.Trim();
            c.UserES = txtUserES.Text.Trim();
            c.PassES = txtPassES.Text;
            c.KeyES = txtKeyES.Text.Trim();
            c.Video = BuildVideoConfig();
            c.Mqtt = BuildMqttConfig();
            return c;
        }
        #endregion

        #region trạng thái giao diện
        void HienTrangThai(string text, Color color)
        {
            lblTrangThai.Text = text;
            lblTrangThai.ForeColor = color;
            toolTip.SetToolTip(lblTrangThai, text);
        }

        void SetBusy(bool value)
        {
            busy = value;
            grpKetNoi.Enabled = !value;
            grpMay.Enabled = !value;
            tabLuuTru.Enabled = !value;
            tabElastic.Enabled = !value;
            tabVms.Enabled = !value;
            tabMqtt.Enabled = !value;
            btnHuy.Enabled = !value;
            progressBar.Visible = value;
            UseWaitCursor = value;
            CapNhatNutLuu();
        }

        void CapNhatNutLuu()
        {
            btnLuu.Enabled = !busy && dbReady && cboMay.SelectedItem != null;
            btnThemMay.Enabled = !busy && dbReady;
            txtTenMayMoi.Enabled = dbReady;
            cboMay.Enabled = dbReady;
        }

        /// <summary>
        /// "Máy khác" hiện thêm tài khoản/mật khẩu máy lưu. Ô Cổng vẫn sửa được ở cả hai chế độ:
        /// đó là cổng web phục vụ ảnh (mặc định 85), không phải cổng SMB 445 của thư mục mạng.
        /// </summary>
        void CapNhatCheDoNoiLuuAnh()
        {
            bool mayKhac = cbvNoiLuuAnh.SelectedIndex == CheDoMayKhac;
            txtShareUser.Enabled = mayKhac;
            lblShareUser.Enabled = mayKhac;
            txtSharePassword.Enabled = mayKhac;
            lblSharePassword.Enabled = mayKhac;
        }

        private void cbvNoiLuuAnh_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatCheDoNoiLuuAnh();
        }

        void XoaThongTinCsdl(string phienBan)
        {
            dbReady = false;
            lblPhienBan.Text = phienBan;
            lvLichSu.Items.Clear();
            cboMay.Items.Clear();
            CapNhatNutLuu();
        }

        void ChayTrenGiaoDien(Action a)
        {
            if (IsDisposed) return;
            if (InvokeRequired) BeginInvoke(a); else a();
        }
        #endregion

        #region kiểm tra kết nối
        private async void btnKiemTra_Click(object sender, EventArgs e)
        {
            await KiemTraAsync(null);
        }

        class KetQuaKiemTra
        {
            public DbTestResult Test;
            public int Version;
            public DataTable History;
            public string Size;
            public List<MachineRecord> Machines;
            public string Error;
        }

        async Task KiemTraAsync(string loiTruoc)
        {
            ConnectionConfig cfg = BuildConfig();
            if (string.IsNullOrWhiteSpace(cfg.Host) || string.IsNullOrWhiteSpace(cfg.Database) || string.IsNullOrWhiteSpace(cfg.Username))
            {
                HienTrangThai("Nhập đủ máy chủ, tên CSDL và tài khoản.", MauLoi);
                return;
            }

            int? mayDangChon = cfg.MachineId ?? original.MachineId;
            SetBusy(true);
            HienTrangThai("Đang kết nối " + cfg.Host + ":" + cfg.Port + "...", SystemColors.ControlText);
            KetQuaKiemTra kq;
            try
            {
                kq = await Task.Run(() => DocThongTin(cfg));
            }
            finally
            {
                SetBusy(false);
            }
            HienKetQua(kq, mayDangChon, loiTruoc);
        }

        static KetQuaKiemTra DocThongTin(ConnectionConfig cfg)
        {
            var kq = new KetQuaKiemTra();
            AppDatabase.StartLocalPostgresServiceIfNeeded(cfg.Host);
            kq.Test = DbBootstrapper.Test(cfg.ToPgOptions(DatabaseBootstrap.AppName("setup")));
            if (!kq.Test.ServerReachable || !kq.Test.DatabaseExists || kq.Test.Error != null)
                return kq;
            try
            {
                kq.Version = DatabaseBootstrap.GetSchemaVersion(cfg);
                kq.History = DatabaseBootstrap.GetHistory(cfg);
                kq.Size = DatabaseBootstrap.GetDatabaseSize(cfg);
                if (kq.Version == DatabaseBootstrap.LatestVersion)
                    kq.Machines = new MachineRepository(DatabaseBootstrap.OpenSetupDb(cfg)).GetAll();
            }
            catch (Exception ex)
            {
                kq.Error = UserError.Text(ex);
            }
            return kq;
        }

        void HienKetQua(KetQuaKiemTra kq, int? mayDangChon, string loiTruoc)
        {
            DbTestResult t = kq.Test;
            int latest = DatabaseBootstrap.LatestVersion;
            string truoc = string.IsNullOrEmpty(loiTruoc) ? "" : loiTruoc + Environment.NewLine;

            if (!t.ServerReachable || (t.Error != null && !t.DatabaseExists))
            {
                XoaThongTinCsdl("Chưa kết nối.");
                HienTrangThai(truoc + "Không kết nối được: " + t.Error, MauLoi);
                return;
            }

            string mayChu = "PostgreSQL " + t.ServerVersion + ", " + t.LatencyMs + " ms";
            if (!t.DatabaseExists)
            {
                XoaThongTinCsdl("CSDL \"" + txtDatabase.Text.Trim() + "\" chưa tồn tại.");
                string quyen = t.CanCreateDatabase == false ? " Tài khoản này KHÔNG có quyền tạo CSDL." : "";
                HienTrangThai("Kết nối máy chủ được (" + mayChu + "). CSDL chưa có: bấm \"Tạo / nâng cấp CSDL\" để tạo mới đầy đủ." + quyen,
                              t.CanCreateDatabase == false ? MauLoi : MauCanhBao);
                return;
            }

            if (t.Error != null || kq.Error != null)
            {
                XoaThongTinCsdl("Không đọc được thông tin CSDL.");
                HienTrangThai("Lỗi: " + (t.Error ?? kq.Error), MauLoi);
                return;
            }

            // lịch sử migrate
            lvLichSu.BeginUpdate();
            lvLichSu.Items.Clear();
            if (kq.History != null)
            {
                foreach (DataRow r in kq.History.Rows)
                {
                    var item = new ListViewItem("V" + Convert.ToInt32(r["version"]).ToString("000"));
                    item.SubItems.Add(Convert.ToString(r["name"]).Replace('_', ' '));
                    item.SubItems.Add(r["applied_at"] is DateTime ? ((DateTime)r["applied_at"]).ToString("dd/MM/yyyy HH:mm:ss") : "");
                    lvLichSu.Items.Add(item);
                }
            }
            lvLichSu.EndUpdate();
            lblPhienBan.Text = "Phiên bản cấu trúc: " + kq.Version + " / " + latest + "    Dung lượng: " + kq.Size;

            if (kq.Version > latest)
            {
                XoaThongTinCsdl(lblPhienBan.Text);
                HienTrangThai("CSDL đã được phần mềm bản mới hơn nâng cấp (phiên bản " + kq.Version + "). Hãy cập nhật phần mềm.", MauLoi);
                return;
            }
            if (kq.Version < latest)
            {
                dbReady = false;
                cboMay.Items.Clear();
                CapNhatNutLuu();
                HienTrangThai("Kết nối được (" + mayChu + "). Cấu trúc CSDL cần nâng cấp lên phiên bản " + latest +
                              ": bấm \"Tạo / nâng cấp CSDL\".", MauCanhBao);
                return;
            }

            dbReady = true;
            NapDanhSachMay(kq.Machines, mayDangChon);
            HienTrangThai("Kết nối thành công (" + mayChu + "). CSDL đã ở phiên bản mới nhất." +
                          (cboMay.SelectedItem == null ? " Chọn hoặc thêm máy xử lý cho máy tính này." : ""),
                          cboMay.SelectedItem == null ? MauCanhBao : MauOk);
        }
        #endregion

        #region tạo / nâng cấp
        private async void btnTaoNangCap_Click(object sender, EventArgs e)
        {
            ConnectionConfig cfg = BuildConfig();
            if (string.IsNullOrWhiteSpace(cfg.Database))
            {
                HienTrangThai("Nhập tên CSDL.", MauLoi);
                txtDatabase.Focus();
                return;
            }
            if (MessageBox.Show(this,
                    "Tạo mới (nếu chưa có) hoặc nâng cấp cấu trúc CSDL \"" + cfg.Database + "\" trên " + cfg.Host + "?\n\n" +
                    "Nâng cấp không xóa dữ liệu. Với CSDL lớn nên sao lưu trước.",
                    "Tạo / nâng cấp CSDL", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
                return;

            int? mayDangChon = cfg.MachineId ?? original.MachineId;
            SetBusy(true);
            string loi = null;
            MigrationResult kq = null;
            try
            {
                kq = await Task.Run(() => DatabaseBootstrap.EnsureDatabase(cfg, s => ChayTrenGiaoDien(() => HienTrangThai(s, SystemColors.ControlText))));
            }
            catch (Exception ex)
            {
                loi = UserError.Text(ex);
                AppLog.Add(LogType.Error, LogModule.Db, "Tạo / nâng cấp CSDL lỗi", ex);
            }
            finally
            {
                SetBusy(false);
            }

            if (loi != null)
            {
                HienTrangThai("Tạo / nâng cấp CSDL lỗi (không có thay đổi nào được áp dụng): " + loi, MauLoi);
                return;
            }

            string daLam = kq.Applied.Count == 0
                ? "Cấu trúc CSDL đã mới nhất."
                : "Đã áp dụng " + string.Join(", ", kq.Applied.Select(v => "V" + v.ToString("000"))) + ".";
            await KiemTraAsync(daLam);
        }
        #endregion

        #region máy xử lý
        void NapDanhSachMay(List<MachineRecord> list, int? chon)
        {
            cboMay.BeginUpdate();
            cboMay.Items.Clear();
            MayItem selected = null;
            if (list != null)
            {
                foreach (MachineRecord m in list)
                {
                    var item = new MayItem { May = m };
                    cboMay.Items.Add(item);
                    if (chon.HasValue && m.Id == chon.Value)
                        selected = item;
                }
                // chưa chọn: gợi ý máy từng chạy trên máy tính này
                if (selected == null && !chon.HasValue)
                    selected = cboMay.Items.Cast<MayItem>().FirstOrDefault(i =>
                        string.Equals(i.May.HostName, Environment.MachineName, StringComparison.OrdinalIgnoreCase));
            }
            cboMay.SelectedItem = selected;
            cboMay.EndUpdate();
            CapNhatNutLuu();
            CapNhatGoiYMay();
        }

        private void cboMay_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatNutLuu();
            CapNhatGoiYMay();
        }

        void CapNhatGoiYMay()
        {
            var item = cboMay.SelectedItem as MayItem;
            if (item != null && item.May.IsOnline && !string.IsNullOrEmpty(item.May.HostName) &&
                !string.Equals(item.May.HostName, Environment.MachineName, StringComparison.OrdinalIgnoreCase))
            {
                lblMayGoiY.ForeColor = MauCanhBao;
                lblMayGoiY.Text = "Máy xử lý này đang chạy trên " + item.May.HostName + ": hai máy cùng số sẽ chạy trùng camera.";
            }
            else
            {
                lblMayGoiY.ForeColor = Color.DimGray;
                lblMayGoiY.Text = "Camera và bố cục hiển thị được lưu trong CSDL theo máy xử lý đã chọn.";
            }
        }

        private async void btnThemMay_Click(object sender, EventArgs e)
        {
            ConnectionConfig cfg = BuildConfig();
            string ten = txtTenMayMoi.Text.Trim();
            if (ten.Length == 0) ten = Environment.MachineName;

            SetBusy(true);
            string loi = null;
            MachineRecord moi = null;
            List<MachineRecord> list = null;
            try
            {
                await Task.Run(() =>
                {
                    var repo = new MachineRepository(DatabaseBootstrap.OpenSetupDb(cfg));
                    moi = new MachineRecord { Id = repo.NextId(), Name = ten, IsActive = true };
                    repo.Insert(moi);
                    list = repo.GetAll();
                });
            }
            catch (Exception ex)
            {
                loi = UserError.Text(ex);
            }
            finally
            {
                SetBusy(false);
            }

            if (loi != null)
            {
                HienTrangThai("Thêm máy xử lý lỗi: " + loi, MauLoi);
                return;
            }
            txtTenMayMoi.Clear();
            NapDanhSachMay(list, moi.Id);
            HienTrangThai("Đã thêm máy xử lý số " + moi.Id + " (" + ten + ").", MauOk);
        }
        #endregion

        #region VMS (xem video)
        void NapCauHinhVms(VideoPlaybackConfig v)
        {
            txtVmsHost.Text = v.VmsDbHost;
            numVmsPort.Value = Clamp(v.VmsDbPort, numVmsPort);
            txtVmsDbName.Text = v.VmsDbName;
            txtVmsDbUser.Text = v.VmsDbUsername;
            txtVmsDbPass.Text = v.VmsDbPassword;
            txtVmsUser.Text = v.VmsUser;
            txtVmsPass.Text = v.VmsPassword;
            numGiayTruoc.Value = Clamp(v.SecondsBefore, numGiayTruoc);
            numGiaySau.Value = Clamp(v.SecondsAfter, numGiaySau);
        }

        /// <summary>Bản mới của mục "video" (không sửa cấu hình đang dùng); null nếu chưa từng cấu hình và vẫn để trống.</summary>
        VideoPlaybackConfig BuildVideoConfig()
        {
            if (original.Video == null && txtVmsHost.Text.Trim().Length == 0 && txtVmsDbName.Text.Trim().Length == 0 &&
                txtVmsPass.Text.Length == 0)
                return null;

            // địa chỉ máy VMS và cổng chỉ sửa trong file; địa chỉ đang trùng máy CSDL ghi hình thì đổi theo
            VideoPlaybackConfig cu = original.Video ?? new VideoPlaybackConfig();
            bool theoCsdl = string.IsNullOrWhiteSpace(cu.ServerHost) || cu.ServerHost == cu.VmsDbHost;
            return new VideoPlaybackConfig
            {
                ServerHost = theoCsdl ? "" : cu.ServerHost,
                ApiPort = cu.ApiPort,
                RecordPort = cu.RecordPort,
                VmsDbHost = txtVmsHost.Text.Trim(),
                VmsDbPort = (int)numVmsPort.Value,
                VmsDbName = txtVmsDbName.Text.Trim(),
                VmsDbUsername = txtVmsDbUser.Text.Trim(),
                VmsDbPassword = txtVmsDbPass.Text,
                VmsUser = txtVmsUser.Text.Trim(),
                VmsPassword = txtVmsPass.Text,
                // đường dẫn VLC không sửa ở đây nữa: giữ nguyên giá trị đã lưu (Tùy chọn > Thiết lập chung)
                VlcPath = cu.VlcPath,
                SecondsBefore = (int)numGiayTruoc.Value,
                SecondsAfter = (int)numGiaySau.Value,
            };
        }

        private async void btnKiemTraVms_Click(object sender, EventArgs e)
        {
            VideoPlaybackConfig v = BuildVideoConfig();
            if (v == null || !v.HasVmsDatabase || v.VmsDbUsername.Length == 0)
            {
                HienTrangThaiVms("Nhập đủ máy chủ, tên CSDL và tài khoản.", MauLoi);
                return;
            }

            SetBusy(true);
            HienTrangThaiVms("Đang kết nối...", SystemColors.ControlText);
            string loi = null;
            try
            {
                loi = await Task.Run(() =>
                {
                    string err;
                    return new Db(v.ToPgOptions()).Ping(out err) ? null : err;
                });
            }
            catch (Exception ex)
            {
                loi = UserError.Text(ex);
            }
            finally
            {
                SetBusy(false);
            }

            if (loi != null)
                HienTrangThaiVms("Không kết nối được: " + loi, MauLoi);
            else
                HienTrangThaiVms("Kết nối thành công.", MauOk);
        }

        void HienTrangThaiVms(string text, Color color)
        {
            lblVmsTrangThai.Text = text;
            lblVmsTrangThai.ForeColor = color;
            toolTip.SetToolTip(lblVmsTrangThai, text);
        }

        #endregion

        #region connection tests (image server, ElasticSearch, VMS account)
        /// <summary>Chạy phép thử ở luồng nền; test trả về null nếu kết nối được, ngược lại là nội dung lỗi.</summary>
        async Task RunTestAsync(Label status, Func<string> test)
        {
            SetBusy(true);
            ShowTestStatus(status, "Đang kết nối...", SystemColors.ControlText);
            string error;
            try
            {
                error = await Task.Run(test);
            }
            catch (Exception ex)
            {
                error = UserError.Text(ex);
            }
            finally
            {
                SetBusy(false);
            }

            if (error != null)
                ShowTestStatus(status, "Không kết nối được: " + error, MauLoi);
            else
                ShowTestStatus(status, "Kết nối thành công.", MauOk);
        }

        void ShowTestStatus(Label status, string text, Color color)
        {
            status.Text = text;
            status.ForeColor = color;
            toolTip.SetToolTip(status, text);
        }

        private async void btnTestImageServer_Click(object sender, EventArgs e)
        {
            if (cbvNoiLuuAnh.SelectedIndex == CheDoMayKhac)
            {
                string folder = txtThuMucAnh.Text.Trim();
                string mayShare, share;
                if (!StorageFolders.ChiaUNC(folder, out mayShare, out share))
                {
                    ShowTestStatus(lblImageServerStatus,
                        "Máy khác cần thư mục dạng \\\\MáyLưu\\Share (ví dụ \\\\192.168.1.106\\Share).", MauLoi);
                    txtThuMucAnh.Focus();
                    return;
                }
                string taiKhoan = txtShareUser.Text.Trim();
                if (string.IsNullOrWhiteSpace(taiKhoan))
                {
                    ShowTestStatus(lblImageServerStatus, "Nhập tài khoản máy lưu.", MauLoi);
                    txtShareUser.Focus();
                    return;
                }
                string matKhau = txtSharePassword.Text;
                await RunTestAsync(lblImageServerStatus, () => TestThuMucMang(folder, mayShare, share, taiKhoan, matKhau));
                return;
            }
            string host = txtIPMayChu.Text.Trim();
            if (host.Length == 0)
            {
                ShowTestStatus(lblImageServerStatus, "Nhập địa chỉ máy chủ ảnh.", MauLoi);
                return;
            }
            int port = (int)numPortImageServer.Value;
            await RunTestAsync(lblImageServerStatus, () => TestImageServer(host, port));
        }

        static string TestThuMucMang(string folder, string may, string share, string taiKhoan, string matKhau)
        {
            // KetNoi tự ngắt session cũ (1219) rồi thử lại nên không cần xử lý riêng ở đây.
            string loi = UncCredentials.KetNoi(may, share, taiKhoan, matKhau);
            if (loi != null) return loi;
            return StorageFolders.KiemTraGhiDuoc(folder, chonGocShareDuoc: true);
        }

        // web trả lời bất kỳ mã nào (kể cả 403/404 ở trang gốc) là thông.
        // Không dùng HttpGet.Send: nó trả HttpResponseMessage mà using ở đây
        // chưa đọc body, nên exception (ví dụ cổng 85 không mở) lọt ra ngoài
        // và được ghi thành lỗi UI thay vì trả về cho RunTestAsync.
        static string TestImageServer(string host, int port)
        {
            try
            {
                using var client = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(5) };
                using (var response = client.GetAsync("http://" + host + ":" + port + "/").GetAwaiter().GetResult())
                {
                    // Đọc body để hoàn tất request; mọi mã HTTP đều cho biết máy chủ đã trả lời.
                    response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();
                }
                return null;
            }
            catch (Exception ex)
            {
                return UserError.Text(ex);
            }
        }

        private async void btnTestElastic_Click(object sender, EventArgs e)
        {
            string address = txtUriES.Text.Trim(), user = txtUserES.Text.Trim(), password = txtPassES.Text, fingerprint = txtKeyES.Text.Trim();
            if (address.Length == 0)
            {
                ShowTestStatus(lblElasticStatus, "Nhập địa chỉ ElasticSearch.", MauLoi);
                return;
            }
            Uri uri;
            if (!Uri.TryCreate(address, UriKind.Absolute, out uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                ShowTestStatus(lblElasticStatus, "Địa chỉ không hợp lệ, ví dụ: http://127.0.0.1:9200", MauLoi);
                return;
            }
            await RunTestAsync(lblElasticStatus, () => TestElastic(uri, user, password, fingerprint));
        }

        static string TestElastic(Uri uri, string user, string password, string fingerprint)
        {
            var settings = new Nest.ConnectionSettings(uri).BasicAuthentication(user, password);
            if (uri.Scheme == Uri.UriSchemeHttps)
                settings = settings.CertificateFingerprint(fingerprint);
            var response = new Nest.ElasticClient(settings).Ping(p => p.RequestConfiguration(r => r.RequestTimeout(TimeSpan.FromSeconds(5))));
            if (response.IsValid) return null;

            int? status = response.ApiCall != null ? response.ApiCall.HttpStatusCode : null;
            if (status == 401 || status == 403) return "sai tài khoản, mật khẩu hoặc thiếu quyền (HTTP " + status + ").";
            if (response.OriginalException != null) return UserError.Text(response.OriginalException);
            return UserError.Http(status);
        }

        private async void btnTestVmsAccount_Click(object sender, EventArgs e)
        {
            VideoPlaybackConfig v = BuildVideoConfig();
            string host = v != null ? v.RecorderHost : "";
            string user = txtVmsUser.Text.Trim(), password = txtVmsPass.Text;
            if (host.Length == 0)
            {
                ShowTestStatus(lblVmsAccountStatus, "Nhập máy chủ VMS (ô Máy chủ ở nhóm CSDL ghi hình).", MauLoi);
                return;
            }
            if (user.Length == 0 || password.Length == 0)
            {
                ShowTestStatus(lblVmsAccountStatus, "Nhập tài khoản và mật khẩu máy VMS.", MauLoi);
                return;
            }
            int port = v.ApiPort;
            await RunTestAsync(lblVmsAccountStatus, () => TestVmsAccount(host, port, user, password));
        }

        // cùng cách đăng nhập với lúc xem video: chỉ coi là được khi máy VMS trả token
        static string TestVmsAccount(string host, int port, string user, string password)
        {
            var response = STM_AnNinh.Integration.Api.AiHttp.PostJson("http://" + host + ":" + port, "/vms/get_token", new { username = user, password }, 5000);
            if (response.ErrorException != null)
                return UserError.Text(response.ErrorException);
            if (response.StatusCode != HttpStatusCode.OK || string.IsNullOrEmpty(response.Content))
                return UserError.Http((int)response.StatusCode);

            JObject json = JObject.Parse(response.Content);
            var data = json["data"] as JObject;
            if (data != null && !string.IsNullOrEmpty((string)data["token"])) return null;
            return "máy VMS từ chối đăng nhập, kiểm tra tài khoản và mật khẩu.";
        }
        #endregion

        #region MQTT
        void FillMqtt(MqttEndpointConfig m)
        {
            txtMqttHost.Text = m.Host;
            numMqttPort.Value = Clamp(m.Port, numMqttPort);
            txtMqttUser.Text = m.Username;
            txtMqttPassword.Text = m.Password;
            chkMqttTls.Checked = m.UseTls;
        }

        MqttEndpointConfig BuildMqttConfig()
        {
            if (original.Mqtt == null && txtMqttHost.Text.Trim().Length == 0) return null;
            return new MqttEndpointConfig
            {
                Host = txtMqttHost.Text.Trim(),
                Port = (int)numMqttPort.Value,
                Username = txtMqttUser.Text.Trim(),
                Password = txtMqttPassword.Text,
                UseTls = chkMqttTls.Checked,
            };
        }

        private async void btnTestMqtt_Click(object sender, EventArgs e)
        {
            string host = txtMqttHost.Text.Trim();
            if (host.Length == 0)
            {
                ShowMqttStatus("Nhập địa chỉ máy chủ MQTT.", MauLoi);
                return;
            }

            SetBusy(true);
            ShowMqttStatus("Đang kết nối...", SystemColors.ControlText);
            string error;
            try
            {
                error = await STM_AnNinh.Integration.Mqtt.MqttClient_Publisher.TestConnectionAsync(host, (int)numMqttPort.Value, txtMqttUser.Text.Trim(), txtMqttPassword.Text, chkMqttTls.Checked);
            }
            finally
            {
                SetBusy(false);
            }

            if (error != null)
                ShowMqttStatus("Không kết nối được: " + error, MauLoi);
            else
                ShowMqttStatus("Kết nối thành công.", MauOk);
        }

        void ShowMqttStatus(string text, Color color)
        {
            lblMqttStatus.Text = text;
            lblMqttStatus.ForeColor = color;
            toolTip.SetToolTip(lblMqttStatus, text);
        }
        #endregion

        #region lưu / đóng
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!dbReady || cboMay.SelectedItem == null)
                return;

            TextBox thieu = txtIPMayChu.Text.Trim().Length == 0 ? txtIPMayChu : txtThuMucAnh.Text.Trim().Length == 0 ? txtThuMucAnh : null;
            if (thieu != null)
            {
                MessageBox.Show(this, "Hãy nhập địa chỉ máy chủ ảnh và thư mục ảnh.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                for (Control c = thieu.Parent; c != null; c = c.Parent)
                {
                    var tab = c as TabPage;
                    if (tab != null) ((TabControl)tab.Parent).SelectedTab = tab;
                }
                thieu.Focus();
                return;
            }

            ConnectionConfig cfg = BuildConfig();
            if (cfg.ShareCredential != null)
            {
                string mayShare, share;
                if (StorageFolders.ChiaUNC(cfg.ImageFolder, out mayShare, out share) &&
                    UncCredentials.KetNoi(mayShare, share, cfg.ShareCredential.TaiKhoan, cfg.ShareCredential.Password) != null)
                {
                    MessageBox.Show(this, "Không kết nối được thư mục mạng:\n" + cfg.ImageFolder +
                        "\nHãy kiểm tra tài khoản/mật khẩu máy lưu rồi bấm \"Kiểm tra kết nối\".",
                        Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            try
            {
                ConnectionConfigStore.Save(cfg);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không ghi được file kết nối", ex, new { file = ConnectionConfigStore.FilePath });
                MessageBox.Show(this, "Không ghi được file cấu hình kết nối. Chi tiết xem trong nhật ký phần mềm.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ActivityLog.Record("config", "system.connection.update", "Lưu cấu hình kết nối CSDL", permission: "system.connection", detail: new { changes = ActivityLog.Diff(original, cfg) });
            ConnectionChanged = cfg.Host != original.Host || cfg.Port != original.Port || cfg.Database != original.Database ||
                                cfg.Username != original.Username || cfg.Password != original.Password ||
                                cfg.MachineId != original.MachineId ||
                                (cfg.Mqtt != null && !cfg.Mqtt.SameAs(original.Mqtt));
            Config = cfg;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void frmKetNoiCSDL_FormClosing(object sender, FormClosingEventArgs e)
        {
            // đang chạy tạo/nâng cấp: không cho đóng giữa chừng
            if (busy && e.CloseReason == CloseReason.UserClosing)
                e.Cancel = true;
        }
        #endregion
    }
}
