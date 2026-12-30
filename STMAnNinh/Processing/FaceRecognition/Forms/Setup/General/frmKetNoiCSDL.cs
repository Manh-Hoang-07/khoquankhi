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
    /// Cáº¥u hÃ¬nh káº¿t ná»‘i CSDL ngay trÃªn pháº§n má»m: kiá»ƒm tra káº¿t ná»‘i, táº¡o / nÃ¢ng cáº¥p CSDL theo version,
    /// chá»n mÃ¡y xá»­ lÃ½ cá»§a mÃ¡y tÃ­nh nÃ y, thÃ´ng sá»‘ lÆ°u áº£nh vÃ  ElasticSearch.
    /// Má»i thao tÃ¡c CSDL cháº¡y ná»n (Task); giao diá»‡n chá»‰ khÃ³a nÃºt vÃ  hiá»‡n tiáº¿n trÃ¬nh.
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
        /// <summary>Káº¿t ná»‘i Ä‘Æ°á»£c vÃ  cáº¥u trÃºc CSDL Ä‘Ã£ á»Ÿ phiÃªn báº£n má»›i nháº¥t.</summary>
        bool dbReady;

        /// <summary>0 = Máy hiện tại (ổ local + cổng web 85), 1 = Máy khác (đường dẫn mạng \\IP\\Share + tài khoản).</summary>
        const int CheDoMayHienTai = 0;
        const int CheDoMayKhac = 1;

        /// <summary>Cáº¥u hÃ¬nh Ä‘Ã£ lÆ°u (khi DialogResult = OK).</summary>
        public ConnectionConfig Config { get; private set; }

        /// <summary>ThÃ´ng sá»‘ káº¿t ná»‘i hoáº·c mÃ¡y xá»­ lÃ½ Ä‘Ã£ Ä‘á»•i so vá»›i lÃºc má»Ÿ form (Ä‘ang cháº¡y thÃ¬ pháº£i khá»Ÿi Ä‘á»™ng láº¡i).</summary>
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
                    s += "  â€” Ä‘ang cháº¡y trÃªn " + May.HostName;
                return s;
            }
        }

        /// <summary>Constructor cho Designer.</summary>
        public frmKetNoiCSDL() : this(new ConnectionConfig(), null, false) { }

        /// <param name="cfg">Cáº¥u hÃ¬nh hiá»‡n táº¡i (khÃ´ng bá»‹ sá»­a trá»±c tiáº¿p).</param>
        /// <param name="error">Lá»—i lÃºc khá»Ÿi Ä‘á»™ng (hiá»‡n á»Ÿ dÃ²ng tráº¡ng thÃ¡i).</param>
        /// <param name="startup">Má»Ÿ lÃºc khá»Ÿi Ä‘á»™ng: nÃºt Há»§y thÃ nh ThoÃ¡t.</param>
        public frmKetNoiCSDL(ConnectionConfig cfg, string error, bool startup)
        {
            InitializeComponent();
            original = (cfg ?? new ConnectionConfig()).Clone();
            startupError = error;
            isStartup = startup;
        }

        #region náº¡p / dá»±ng cáº¥u hÃ¬nh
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

            if (isStartup) btnHuy.Text = "ThoÃ¡t";
            CapNhatNutLuu();

            if (!string.IsNullOrWhiteSpace(c.Host) && !string.IsNullOrWhiteSpace(c.Database))
                await KiemTraAsync(startupError);
            else
                HienTrangThai(startupError ?? "Nháº­p thÃ´ng tin mÃ¡y chá»§ rá»“i báº¥m \"Kiá»ƒm tra káº¿t ná»‘i\".", startupError != null ? MauLoi : SystemColors.ControlText);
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
                    May = mayShare,
                    TaiKhoan = txtShareUser.Text.Trim(),
                    Password = txtSharePassword.Text
                };
            }
            else if (StorageFolders.ChiaUNC(c.ImageFolder, out mayShare, out share) &&
                     original.ShareCredential != null &&
                     string.Equals(original.ShareCredential.May, mayShare, StringComparison.OrdinalIgnoreCase))
            {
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

        #region tráº¡ng thÃ¡i giao diá»‡n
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

        /// <summary>Chế độ "Máy hiện tại" chỉ dùng cổng web; "Máy khác" chỉ dùng tài khoản/mật khẩu.</summary>
        void CapNhatCheDoNoiLuuAnh()
        {
            bool mayKhac = cbvNoiLuuAnh.SelectedIndex == CheDoMayKhac;
            numPortImageServer.Enabled = !mayKhac;
            lblPortImageServer.Enabled = !mayKhac;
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

        #region kiá»ƒm tra káº¿t ná»‘i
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
                HienTrangThai("Nháº­p Ä‘á»§ mÃ¡y chá»§, tÃªn CSDL vÃ  tÃ i khoáº£n.", MauLoi);
                return;
            }

            int? mayDangChon = cfg.MachineId ?? original.MachineId;
            SetBusy(true);
            HienTrangThai("Äang káº¿t ná»‘i " + cfg.Host + ":" + cfg.Port + "...", SystemColors.ControlText);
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
                XoaThongTinCsdl("ChÆ°a káº¿t ná»‘i.");
                HienTrangThai(truoc + "KhÃ´ng káº¿t ná»‘i Ä‘Æ°á»£c: " + t.Error, MauLoi);
                return;
            }

            string mayChu = "PostgreSQL " + t.ServerVersion + ", " + t.LatencyMs + " ms";
            if (!t.DatabaseExists)
            {
                XoaThongTinCsdl("CSDL \"" + txtDatabase.Text.Trim() + "\" chÆ°a tá»“n táº¡i.");
                string quyen = t.CanCreateDatabase == false ? " TÃ i khoáº£n nÃ y KHÃ”NG cÃ³ quyá»n táº¡o CSDL." : "";
                HienTrangThai("Káº¿t ná»‘i mÃ¡y chá»§ Ä‘Æ°á»£c (" + mayChu + "). CSDL chÆ°a cÃ³: báº¥m \"Táº¡o / nÃ¢ng cáº¥p CSDL\" Ä‘á»ƒ táº¡o má»›i Ä‘áº§y Ä‘á»§." + quyen,
                              t.CanCreateDatabase == false ? MauLoi : MauCanhBao);
                return;
            }

            if (t.Error != null || kq.Error != null)
            {
                XoaThongTinCsdl("KhÃ´ng Ä‘á»c Ä‘Æ°á»£c thÃ´ng tin CSDL.");
                HienTrangThai("Lá»—i: " + (t.Error ?? kq.Error), MauLoi);
                return;
            }

            // lá»‹ch sá»­ migrate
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
            lblPhienBan.Text = "PhiÃªn báº£n cáº¥u trÃºc: " + kq.Version + " / " + latest + "    Dung lÆ°á»£ng: " + kq.Size;

            if (kq.Version > latest)
            {
                XoaThongTinCsdl(lblPhienBan.Text);
                HienTrangThai("CSDL Ä‘Ã£ Ä‘Æ°á»£c pháº§n má»m báº£n má»›i hÆ¡n nÃ¢ng cáº¥p (phiÃªn báº£n " + kq.Version + "). HÃ£y cáº­p nháº­t pháº§n má»m.", MauLoi);
                return;
            }
            if (kq.Version < latest)
            {
                dbReady = false;
                cboMay.Items.Clear();
                CapNhatNutLuu();
                HienTrangThai("Káº¿t ná»‘i Ä‘Æ°á»£c (" + mayChu + "). Cáº¥u trÃºc CSDL cáº§n nÃ¢ng cáº¥p lÃªn phiÃªn báº£n " + latest +
                              ": báº¥m \"Táº¡o / nÃ¢ng cáº¥p CSDL\".", MauCanhBao);
                return;
            }

            dbReady = true;
            NapDanhSachMay(kq.Machines, mayDangChon);
            HienTrangThai("Káº¿t ná»‘i thÃ nh cÃ´ng (" + mayChu + "). CSDL Ä‘Ã£ á»Ÿ phiÃªn báº£n má»›i nháº¥t." +
                          (cboMay.SelectedItem == null ? " Chá»n hoáº·c thÃªm mÃ¡y xá»­ lÃ½ cho mÃ¡y tÃ­nh nÃ y." : ""),
                          cboMay.SelectedItem == null ? MauCanhBao : MauOk);
        }
        #endregion

        #region táº¡o / nÃ¢ng cáº¥p
        private async void btnTaoNangCap_Click(object sender, EventArgs e)
        {
            ConnectionConfig cfg = BuildConfig();
            if (string.IsNullOrWhiteSpace(cfg.Database))
            {
                HienTrangThai("Nháº­p tÃªn CSDL.", MauLoi);
                txtDatabase.Focus();
                return;
            }
            if (MessageBox.Show(this,
                    "Táº¡o má»›i (náº¿u chÆ°a cÃ³) hoáº·c nÃ¢ng cáº¥p cáº¥u trÃºc CSDL \"" + cfg.Database + "\" trÃªn " + cfg.Host + "?\n\n" +
                    "NÃ¢ng cáº¥p khÃ´ng xÃ³a dá»¯ liá»‡u. Vá»›i CSDL lá»›n nÃªn sao lÆ°u trÆ°á»›c.",
                    "Táº¡o / nÃ¢ng cáº¥p CSDL", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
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
                AppLog.Add(LogType.Error, LogModule.Db, "Táº¡o / nÃ¢ng cáº¥p CSDL lá»—i", ex);
            }
            finally
            {
                SetBusy(false);
            }

            if (loi != null)
            {
                HienTrangThai("Táº¡o / nÃ¢ng cáº¥p CSDL lá»—i (khÃ´ng cÃ³ thay Ä‘á»•i nÃ o Ä‘Æ°á»£c Ã¡p dá»¥ng): " + loi, MauLoi);
                return;
            }

            string daLam = kq.Applied.Count == 0
                ? "Cáº¥u trÃºc CSDL Ä‘Ã£ má»›i nháº¥t."
                : "ÄÃ£ Ã¡p dá»¥ng " + string.Join(", ", kq.Applied.Select(v => "V" + v.ToString("000"))) + ".";
            await KiemTraAsync(daLam);
        }
        #endregion

        #region mÃ¡y xá»­ lÃ½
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
                // chÆ°a chá»n: gá»£i Ã½ mÃ¡y tá»«ng cháº¡y trÃªn mÃ¡y tÃ­nh nÃ y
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
                lblMayGoiY.Text = "MÃ¡y xá»­ lÃ½ nÃ y Ä‘ang cháº¡y trÃªn " + item.May.HostName + ": hai mÃ¡y cÃ¹ng sá»‘ sáº½ cháº¡y trÃ¹ng camera.";
            }
            else
            {
                lblMayGoiY.ForeColor = Color.DimGray;
                lblMayGoiY.Text = "Camera vÃ  bá»‘ cá»¥c hiá»ƒn thá»‹ Ä‘Æ°á»£c lÆ°u trong CSDL theo mÃ¡y xá»­ lÃ½ Ä‘Ã£ chá»n.";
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
                HienTrangThai("ThÃªm mÃ¡y xá»­ lÃ½ lá»—i: " + loi, MauLoi);
                return;
            }
            txtTenMayMoi.Clear();
            NapDanhSachMay(list, moi.Id);
            HienTrangThai("ÄÃ£ thÃªm mÃ¡y xá»­ lÃ½ sá»‘ " + moi.Id + " (" + ten + ").", MauOk);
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

        /// <summary>Báº£n má»›i cá»§a má»¥c "video" (khÃ´ng sá»­a cáº¥u hÃ¬nh Ä‘ang dÃ¹ng); null náº¿u chÆ°a tá»«ng cáº¥u hÃ¬nh vÃ  váº«n Ä‘á»ƒ trá»‘ng.</summary>
        VideoPlaybackConfig BuildVideoConfig()
        {
            if (original.Video == null && txtVmsHost.Text.Trim().Length == 0 && txtVmsDbName.Text.Trim().Length == 0 &&
                txtVmsPass.Text.Length == 0)
                return null;

            // Ä‘á»‹a chá»‰ mÃ¡y VMS vÃ  cá»•ng chá»‰ sá»­a trong file; Ä‘á»‹a chá»‰ Ä‘ang trÃ¹ng mÃ¡y CSDL ghi hÃ¬nh thÃ¬ Ä‘á»•i theo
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
                // Ä‘Æ°á»ng dáº«n VLC khÃ´ng sá»­a á»Ÿ Ä‘Ã¢y ná»¯a: giá»¯ nguyÃªn giÃ¡ trá»‹ Ä‘Ã£ lÆ°u (TÃ¹y chá»n > Thiáº¿t láº­p chung)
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
                HienTrangThaiVms("Nháº­p Ä‘á»§ mÃ¡y chá»§, tÃªn CSDL vÃ  tÃ i khoáº£n.", MauLoi);
                return;
            }

            SetBusy(true);
            HienTrangThaiVms("Äang káº¿t ná»‘i...", SystemColors.ControlText);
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
                HienTrangThaiVms("KhÃ´ng káº¿t ná»‘i Ä‘Æ°á»£c: " + loi, MauLoi);
            else
                HienTrangThaiVms("Káº¿t ná»‘i thÃ nh cÃ´ng.", MauOk);
        }

        void HienTrangThaiVms(string text, Color color)
        {
            lblVmsTrangThai.Text = text;
            lblVmsTrangThai.ForeColor = color;
            toolTip.SetToolTip(lblVmsTrangThai, text);
        }

        #endregion

        #region connection tests (image server, ElasticSearch, VMS account)
        /// <summary>Cháº¡y phÃ©p thá»­ á»Ÿ luá»“ng ná»n; test tráº£ vá» null náº¿u káº¿t ná»‘i Ä‘Æ°á»£c, ngÆ°á»£c láº¡i lÃ  ná»™i dung lá»—i.</summary>
        async Task RunTestAsync(Label status, Func<string> test)
        {
            SetBusy(true);
            ShowTestStatus(status, "Äang káº¿t ná»‘i...", SystemColors.ControlText);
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
                ShowTestStatus(status, "KhÃ´ng káº¿t ná»‘i Ä‘Æ°á»£c: " + error, MauLoi);
            else
                ShowTestStatus(status, "Káº¿t ná»‘i thÃ nh cÃ´ng.", MauOk);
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
                ShowTestStatus(lblImageServerStatus, "Nháº­p Ä‘á»‹a chá»‰ mÃ¡y chá»§ áº£nh.", MauLoi);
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

        // web tráº£ lá»i báº¥t ká»³ mÃ£ nÃ o (ká»ƒ cáº£ 403/404 á»Ÿ trang gá»‘c) lÃ  thÃ´ng
        static string TestImageServer(string host, int port)
        {
            try
            {
                using var response = HttpGet.Send("http://" + host + ":" + port + "/", 5000);
                return null; // Má»i mÃ£ HTTP Ä‘á»u cho biáº¿t mÃ¡y chá»§ Ä‘Ã£ tráº£ lá»i.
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
                ShowTestStatus(lblElasticStatus, "Nháº­p Ä‘á»‹a chá»‰ ElasticSearch.", MauLoi);
                return;
            }
            Uri uri;
            if (!Uri.TryCreate(address, UriKind.Absolute, out uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                ShowTestStatus(lblElasticStatus, "Äá»‹a chá»‰ khÃ´ng há»£p lá»‡, vÃ­ dá»¥: http://127.0.0.1:9200", MauLoi);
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
            if (status == 401 || status == 403) return "sai tÃ i khoáº£n, máº­t kháº©u hoáº·c thiáº¿u quyá»n (HTTP " + status + ").";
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
                ShowTestStatus(lblVmsAccountStatus, "Nháº­p mÃ¡y chá»§ VMS (Ã´ MÃ¡y chá»§ á»Ÿ nhÃ³m CSDL ghi hÃ¬nh).", MauLoi);
                return;
            }
            if (user.Length == 0 || password.Length == 0)
            {
                ShowTestStatus(lblVmsAccountStatus, "Nháº­p tÃ i khoáº£n vÃ  máº­t kháº©u mÃ¡y VMS.", MauLoi);
                return;
            }
            int port = v.ApiPort;
            await RunTestAsync(lblVmsAccountStatus, () => TestVmsAccount(host, port, user, password));
        }

        // cÃ¹ng cÃ¡ch Ä‘Äƒng nháº­p vá»›i lÃºc xem video: chá»‰ coi lÃ  Ä‘Æ°á»£c khi mÃ¡y VMS tráº£ token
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
            return "mÃ¡y VMS tá»« chá»‘i Ä‘Äƒng nháº­p, kiá»ƒm tra tÃ i khoáº£n vÃ  máº­t kháº©u.";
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
                ShowMqttStatus("Nháº­p Ä‘á»‹a chá»‰ mÃ¡y chá»§ MQTT.", MauLoi);
                return;
            }

            SetBusy(true);
            ShowMqttStatus("Äang káº¿t ná»‘i...", SystemColors.ControlText);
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
                ShowMqttStatus("KhÃ´ng káº¿t ná»‘i Ä‘Æ°á»£c: " + error, MauLoi);
            else
                ShowMqttStatus("Káº¿t ná»‘i thÃ nh cÃ´ng.", MauOk);
        }

        void ShowMqttStatus(string text, Color color)
        {
            lblMqttStatus.Text = text;
            lblMqttStatus.ForeColor = color;
            toolTip.SetToolTip(lblMqttStatus, text);
        }
        #endregion

        #region lÆ°u / Ä‘Ã³ng
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!dbReady || cboMay.SelectedItem == null)
                return;

            TextBox thieu = txtIPMayChu.Text.Trim().Length == 0 ? txtIPMayChu : txtThuMucAnh.Text.Trim().Length == 0 ? txtThuMucAnh : null;
            if (thieu != null)
            {
                MessageBox.Show(this, "HÃ£y nháº­p Ä‘á»‹a chá»‰ mÃ¡y chá»§ áº£nh vÃ  thÆ° má»¥c áº£nh.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                AppLog.Add(LogType.Error, LogModule.UI, "KhÃ´ng ghi Ä‘Æ°á»£c file káº¿t ná»‘i", ex, new { file = ConnectionConfigStore.FilePath });
                MessageBox.Show(this, "KhÃ´ng ghi Ä‘Æ°á»£c file cáº¥u hÃ¬nh káº¿t ná»‘i. Chi tiáº¿t xem trong nháº­t kÃ½ pháº§n má»m.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ActivityLog.Record("config", "system.connection.update", "LÆ°u cáº¥u hÃ¬nh káº¿t ná»‘i CSDL", permission: "system.connection", detail: new { changes = ActivityLog.Diff(original, cfg) });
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
            // Ä‘ang cháº¡y táº¡o/nÃ¢ng cáº¥p: khÃ´ng cho Ä‘Ã³ng giá»¯a chá»«ng
            if (busy && e.CloseReason == CloseReason.UserClosing)
                e.Cancel = true;
        }
        #endregion
    }
}
