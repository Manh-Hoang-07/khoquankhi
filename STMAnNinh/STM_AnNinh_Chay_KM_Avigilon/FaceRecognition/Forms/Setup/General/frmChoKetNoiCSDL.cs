using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Startup;
using STM_AnNinh.Core.Stores;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Forms.Setup.General
{
    /// <summary>
    /// Lúc khởi động chưa kết nối được CSDL vì lỗi tạm thời (máy chủ / mạng chưa sẵn sàng sau khi bật máy):
    /// báo lỗi và tự kết nối lại theo chu kỳ, kết nối được thì tự đóng để phần mềm chạy tiếp mà không cần người vận hành.
    /// Lỗi cần sửa cấu hình (sai mật khẩu, CSDL chưa có...) thì tự chuyển sang form Cấu hình CSDL.
    /// </summary>
    public partial class frmChoKetNoiCSDL : Form
    {
        public enum KetQuaCho { DaKetNoi, MoCauHinh, Thoat }

        /// <summary>Số giây chờ giữa hai lần thử.</summary>
        const int ChuKyGiay = 10;

        readonly ConnectionConfig cfg;
        readonly DateTime batDau = DateTime.Now;
        string loiDaGhiLog;
        int conLai;
        int soLanThu = 1;   // lần kiểm tra lúc khởi động trước khi mở form
        bool dangThu;
        bool daChon;

        /// <summary>Lý do form đóng.</summary>
        public KetQuaCho KetQua { get; private set; }

        /// <summary>Kết quả kiểm tra cuối cùng (Error = null khi đã kết nối được).</summary>
        public DatabaseBootstrap.KetQuaKhoiDong KetQuaCuoi { get; private set; }

        /// <summary>Lỗi không thể chạy tiếp (vd. CSDL mới hơn phần mềm).</summary>
        public Exception LoiNghiemTrong { get; private set; }

        /// <summary>Constructor cho Designer.</summary>
        public frmChoKetNoiCSDL() : this(new ConnectionConfig(), null) { }

        public frmChoKetNoiCSDL(ConnectionConfig cfg, string loi)
        {
            InitializeComponent();
            this.cfg = cfg ?? new ConnectionConfig();
            KetQua = KetQuaCho.Thoat;
            KetQuaCuoi = DatabaseBootstrap.KetQuaKhoiDong.Loi(loi, true);
            loiDaGhiLog = loi;
            picCanhBao.Image = SystemIcons.Warning.ToBitmap();
        }

        private void frmChoKetNoiCSDL_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            lblMayChu.Text = "Máy chủ: " + cfg.Host + ":" + cfg.Port + "    CSDL: " + cfg.Database +
                             (cfg.MachineId.HasValue ? "    Máy xử lý: " + cfg.MachineId.Value : "");
            HienLoi(KetQuaCuoi.Error);
            BatDauDemNguoc();
        }

        void HienLoi(string loi)
        {
            lblLoi.Text = loi ?? "";
            toolTip.SetToolTip(lblLoi, loi ?? "");
        }

        void BatDauDemNguoc()
        {
            conLai = ChuKyGiay;
            HienDemNguoc();
            timerDemNguoc.Start();
        }

        void HienDemNguoc()
        {
            lblDemNguoc.Text = "Tự kết nối lại sau " + conLai + " giây   (đã thử " + soLanThu + " lần, chờ " + ThoiGianCho() + ")";
        }

        string ThoiGianCho()
        {
            TimeSpan t = DateTime.Now - batDau;
            if (t.TotalHours >= 1) return (int)t.TotalHours + " giờ " + t.Minutes + " phút";
            if (t.TotalMinutes >= 1) return (int)t.TotalMinutes + " phút " + t.Seconds + " giây";
            return t.Seconds + " giây";
        }

        private void timerDemNguoc_Tick(object sender, EventArgs e)
        {
            conLai--;
            if (conLai > 0)
                HienDemNguoc();
            else
                ThuKetNoi();
        }

        private void btnKetNoiLai_Click(object sender, EventArgs e)
        {
            ThuKetNoi();
        }

        async void ThuKetNoi()
        {
            if (dangThu || daChon) return;
            dangThu = true;
            timerDemNguoc.Stop();
            progressBar.Visible = true;
            btnKetNoiLai.Enabled = false;
            lblDemNguoc.Text = "Đang kết nối lại (lần " + (soLanThu + 1) + ")...";

            DatabaseBootstrap.KetQuaKhoiDong kq;
            try
            {
                kq = await Task.Run(() => DatabaseBootstrap.KiemTraKhoiDong(cfg));
            }
            catch (Exception ex)
            {
                if (ex is SchemaTooNewException)
                {
                    LoiNghiemTrong = ex;
                    Dong(KetQuaCho.Thoat);
                    return;
                }
                kq = DatabaseBootstrap.KetQuaKhoiDong.Loi("Lỗi khi kết nối: " + UserError.Text(ex), true);
            }
            finally
            {
                dangThu = false;
            }
            soLanThu++;
            if (IsDisposed || daChon) return;   // người dùng đã chọn Cấu hình / Thoát trong lúc đang thử

            progressBar.Visible = false;
            btnKetNoiLai.Enabled = true;
            KetQuaCuoi = kq;

            if (kq.Error == null)
            {
                AppLog.Add(LogType.Info, LogModule.Db, "Đã kết nối CSDL sau lần thử", data: new { soLanThu = soLanThu, thoiGianCho = ThoiGianCho() });
                Dong(KetQuaCho.DaKetNoi);
                return;
            }

            if (!kq.Transient)
            {
                // máy chủ đã trả lời nhưng cấu hình sai / thiếu: chờ nữa cũng không được, chuyển sang trang cấu hình
                AppLog.Add(LogType.Error, LogModule.Db, "Khởi động CSDL lỗi (cần sửa cấu hình)", data: new { error = kq.Error });
                Dong(KetQuaCho.MoCauHinh);
                return;
            }

            // chỉ ghi log khi lý do lỗi thay đổi, tránh đầy log khi chờ lâu
            if (kq.Error != loiDaGhiLog)
            {
                AppLog.Add(LogType.Warning, LogModule.Db, "Chờ kết nối CSDL", data: new { error = kq.Error });
                loiDaGhiLog = kq.Error;
            }
            HienLoi(kq.Error);
            BatDauDemNguoc();
        }

        void Dong(KetQuaCho ketQua)
        {
            if (daChon) return;   // đã đóng vì kết quả khác (vd. kết nối được trong lúc đang hỏi Thoát)
            daChon = true;
            timerDemNguoc.Stop();
            KetQua = ketQua;
            Close();
        }

        private void btnCauHinh_Click(object sender, EventArgs e)
        {
            Dong(KetQuaCho.MoCauHinh);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            // tạm dừng đếm ngược trong lúc hỏi để không vừa hỏi vừa kết nối
            timerDemNguoc.Stop();
            if (MessageBox.Show(this, "Thoát phần mềm? Camera sẽ không được giám sát cho tới khi bật lại.", Text,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                Dong(KetQuaCho.Thoat);
            else if (!daChon && !dangThu)
                timerDemNguoc.Start();
        }

        private void frmChoKetNoiCSDL_FormClosing(object sender, FormClosingEventArgs e)
        {
            timerDemNguoc.Stop();
        }
    }
}
