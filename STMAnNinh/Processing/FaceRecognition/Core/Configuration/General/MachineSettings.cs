using System;
using System.Collections.Generic;
using System.Globalization;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Core.Startup;
using STM_AnNinh.Core.Logging;
using STM.Shared.Security;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Core
{
    /// <summary>
    /// Cấu hình riêng của máy xử lý chỉ lưu trong CSDL (tbl_machine_settings, tbl_machine_layouts).
    /// appsettings.json cũ còn các khóa này: chép lên CSDL (khóa nào CSDL chưa có) rồi bỏ khỏi file.
    /// </summary>
    public partial class Configuration
    {
        #region lưới camera
        /// <summary>Số hàng / cột của lưới video trên màn hình chính (tbl_machine_layouts).</summary>
        public int soHangLuoiCamera = 5;
        public int soCotLuoiCamera = 2;

        /// <summary>Số ô video tối đa của lưới.</summary>
        public int SoOLuoiCamera
        {
            get { return Math.Max(1, soHangLuoiCamera) * Math.Max(1, soCotLuoiCamera); }
        }

        /// <summary>
        /// Ô hiển thị cố định của camera (ID camera → ô, đánh số theo cột). Camera không có trong danh sách tự xếp vào ô trống.
        /// Nạp cùng cấu hình camera; thay cả đối tượng khi nạp lại nên đọc ở luồng khác không bị lỗi.
        /// </summary>
        public Dictionary<int, int> oHienThiCamera = new Dictionary<int, int>();
        #endregion

        /// <summary>Địa chỉ máy chủ bản đồ trong mạng LAN; rỗng thì không hiện bản đồ.</summary>
        public string mapServerUrl = "";
        /// <summary>Loại bản đồ: offline hoặc google; rỗng là chưa chọn.</summary>
        public string mapProvider = "";
        public string googleMapsApiKey = "";
        /// <summary>Thư mục lưu ảnh thêm ngoài thư mục mặc định, cách nhau bởi dấu |. Xem Core.Storage.StorageFolders.</summary>
        public string storageFolders = "";
        /// <summary>Tài khoản các máy lưu ảnh qua mạng (UNC), JSON [{may, taiKhoan, passwordProtected}] — mật khẩu đã mã hóa, một cặp cho mỗi máy.</summary>
        public string shareCredentials = "";

        #region bảng khóa cấu hình máy
        sealed class MucCauHinh
        {
            public string Key;
            public Func<Configuration, string> Get;
            public Action<Configuration, string> Set;
        }

        static MucCauHinh B(string key, Func<Configuration, bool> get, Action<Configuration, bool> set)
        {
            return new MucCauHinh
            {
                Key = key,
                Get = c => get(c).ToString(),
                Set = (c, v) => { bool b; if (bool.TryParse(v, out b)) set(c, b); }
            };
        }

        static MucCauHinh I(string key, Func<Configuration, int> get, Action<Configuration, int> set)
        {
            return new MucCauHinh
            {
                Key = key,
                Get = c => get(c).ToString(CultureInfo.InvariantCulture),
                Set = (c, v) => { int n; if (int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out n)) set(c, n); }
            };
        }

        static MucCauHinh S(string key, Func<Configuration, string> get, Action<Configuration, string> set)
        {
            return new MucCauHinh { Key = key, Get = c => get(c) ?? "", Set = (c, v) => set(c, v ?? "") };
        }

        // khóa = tên thuộc tính trong node ViewSetting cũ
        static readonly MucCauHinh[] CauHinhMay =
        {
            I("timerNDKM", c => c.timerNDKM, (c, v) => c.timerNDKM = v > 0 ? v : 500),
            B("hienThiPopup", c => c.hienThiPopup, (c, v) => c.hienThiPopup = v),
            B("phatAmThanh", c => c.phatAmThanh, (c, v) => c.phatAmThanh = v),
            S("amThanhCanhBao", c => c.amThanhCanhBao, (c, v) => c.amThanhCanhBao = v),
            B("isCanhBaoFormat", c => c.isCanhBaoFormat, (c, v) => c.isCanhBaoFormat = v),
            I("CheDoXoaDuLieu", c => c.CheDoXoaDuLieu, (c, v) => c.CheDoXoaDuLieu = v),
            I("soNgayTuDongXoaDuLieu", c => c.soNgayTuDongXoaDuLieu, (c, v) => c.soNgayTuDongXoaDuLieu = Math.Max(6, v)),
            I("dungLuongXoaTran", c => c.dungLuongXoaTran, (c, v) => c.dungLuongXoaTran = v),
            S("storageFolders", c => c.storageFolders, (c, v) => c.storageFolders = v),
            // mật khẩu trong JSON đã mã hóa sẵn (DbSecrets) nên không qua nhánh *Key của SaveMachineSettings
            S("shareCredentials", c => c.shareCredentials, (c, v) => c.shareCredentials = v),
            B("isNhanDangNhieuKM", c => c.isNhanDangNhieuKM, (c, v) => c.isNhanDangNhieuKM = v),
            I("thoiGianGiuMoCua", c => c.thoiGianGiuMoCua, (c, v) => c.thoiGianGiuMoCua = v),
            I("soKMXuLyHienThi", c => c.soKMXuLyHienThi, (c, v) => c.soKMXuLyHienThi = v),
            I("soKMCanhBaoHienThi", c => c.soKMCanhBaoHienThi, (c, v) => c.soKMCanhBaoHienThi = v),
            I("congServiceKhauTrang", c => c.congServiceKhauTrang, (c, v) => c.congServiceKhauTrang = v),

            S("apiFaceIP", c => c.apiFaceIP, (c, v) => c.apiFaceIP = v),
            I("apiFacePort", c => c.apiFacePort, (c, v) => c.apiFacePort = v),
            S("apiFaceKey", c => c.apiFaceKey, (c, v) => c.apiFaceKey = v),
            S("apiFacePath", c => c.apiFacePath, (c, v) => c.apiFacePath = v),

            S("apiFaceEmotionIP", c => c.apiFaceEmotionIP, (c, v) => c.apiFaceEmotionIP = v),
            I("apiFaceEmotionPort", c => c.apiFaceEmotionPort, (c, v) => c.apiFaceEmotionPort = v),
            S("apiFaceEmotionKey", c => c.apiFaceEmotionKey, (c, v) => c.apiFaceEmotionKey = v),
            S("apiFaceEmotionPath", c => c.apiFaceEmotionPath, (c, v) => c.apiFaceEmotionPath = v),

            S("apiHeadIP", c => c.apiHeadIP, (c, v) => c.apiHeadIP = v),
            I("apiHeadPort", c => c.apiHeadPort, (c, v) => c.apiHeadPort = v),
            S("apiHeadKey", c => c.apiHeadKey, (c, v) => c.apiHeadKey = v),
            S("apiHeadPath", c => c.apiHeadPath, (c, v) => c.apiHeadPath = v),

            S("apiVuKhiIP", c => c.apiVuKhiIP, (c, v) => c.apiVuKhiIP = v),
            I("apiVuKhiPort", c => c.apiVuKhiPort, (c, v) => c.apiVuKhiPort = v),
            S("apiVuKhiKey", c => c.apiVuKhiKey, (c, v) => c.apiVuKhiKey = v),
            S("apiVuKhiPath", c => c.apiVuKhiPath, (c, v) => c.apiVuKhiPath = v),

            S("apiSigLIPIP", c => c.apiSigLIPIP, (c, v) => c.apiSigLIPIP = v),
            I("apiSigLIPPort", c => c.apiSigLIPPort, (c, v) => c.apiSigLIPPort = v),
            S("apiSigLIPKey", c => c.apiSigLIPKey, (c, v) => c.apiSigLIPKey = v),
            I("siglipTimeoutMs", c => c.siglipTimeoutMs, (c, v) => c.siglipTimeoutMs = v),

            S("apiDanhNhauIP", c => c.apiDanhNhauIP, (c, v) => c.apiDanhNhauIP = v),
            I("apiDanhNhauPort", c => c.apiDanhNhauPort, (c, v) => c.apiDanhNhauPort = v),
            S("apiDanhNhauKey", c => c.apiDanhNhauKey, (c, v) => c.apiDanhNhauKey = v),
            S("apiDanhNhauPath", c => c.apiDanhNhauPath, (c, v) => c.apiDanhNhauPath = v),

            S("apiPoseIP", c => c.apiPoseIP, (c, v) => c.apiPoseIP = v),
            I("apiPosePort", c => c.apiPosePort, (c, v) => c.apiPosePort = v),
            S("apiPoseKey", c => c.apiPoseKey, (c, v) => c.apiPoseKey = v),
            S("apiPosePath", c => c.apiPosePath, (c, v) => c.apiPosePath = v),

            S("apiBienSoIP", c => c.apiBienSoIP, (c, v) => c.apiBienSoIP = v),
            I("apiBienSoPort", c => c.apiBienSoPort, (c, v) => c.apiBienSoPort = v),
            S("apiBienSoKey", c => c.apiBienSoKey, (c, v) => c.apiBienSoKey = v),
            S("apiBienSoPath", c => c.apiBienSoPath, (c, v) => c.apiBienSoPath = v),

            S("apiParIP", c => c.apiParIP, (c, v) => c.apiParIP = v),
            I("apiParPort", c => c.apiParPort, (c, v) => c.apiParPort = v),
            S("apiParKey", c => c.apiParKey, (c, v) => c.apiParKey = v),
            S("apiParPath", c => c.apiParPath, (c, v) => c.apiParPath = v),

            S("ipMayTinh", c => c.ipMayTinh, (c, v) => c.ipMayTinh = v),
            S("mapServerUrl", c => c.mapServerUrl, (c, v) => c.mapServerUrl = v),
            S("mapProvider", c => c.mapProvider, (c, v) => c.mapProvider = v),
            S("googleMapsApiKey", c => c.googleMapsApiKey, (c, v) => c.googleMapsApiKey = v),
            B("isSuDungTimerChinhXac", c => c.isSuDungTimerChinhXac, (c, v) => c.isSuDungTimerChinhXac = v),
        };
        #endregion

        #region đọc / ghi
        /// <summary>Đã đọc được cấu hình máy từ CSDL. Chưa đọc được thì không ghi lên, tránh đè bằng giá trị mặc định.</summary>
        bool daNapCauHinhMay;

        /// <summary>Máy xử lý đang chạy; null khi chưa có CSDL (lúc dựng Configuration).</summary>
        int? MayXuLyDangChay
        {
            get
            {
                if (db == null || DatabaseBootstrap.Current == null) return null;
                return DatabaseBootstrap.Current.MachineId;
            }
        }

        /// <summary>API key: mã hóa trước khi ghi tbl_machine_settings.</summary>
        static bool IsSecretSetting(string key)
        {
            return key.EndsWith("Key", StringComparison.Ordinal);
        }

        /// <summary>Ghi cấu hình máy, API key ở dạng mã hóa. Trả về lý do nếu có API key chưa ghi được; null = đã ghi đủ.</summary>
        string SaveMachineSettings(int machineId)
        {
            Dictionary<string, string> values = LayCauHinhMay();
            string skipped = null;
            foreach (MucCauHinh m in CauHinhMay)
            {
                if (!IsSecretSetting(m.Key)) continue;
                string plain = values[m.Key];
                try
                {
                    values[m.Key] = DbSecrets.Protect(plain);
                }
                catch (SecretKeyException ex)
                {
                    values.Remove(m.Key);
                    if (!string.IsNullOrEmpty(plain)) skipped = UserError.Text(ex);
                }
            }
            Repo.MachineSettings.SaveAll(machineId, values);
            return skipped;
        }

        Dictionary<string, string> LayCauHinhMay()
        {
            var d = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (MucCauHinh m in CauHinhMay)
                d[m.Key] = m.Get(this);
            return d;
        }

        MachineLayoutRecord LayBoCuc(int machineId)
        {
            return new MachineLayoutRecord
            {
                MachineId = machineId,
                GridRows = GioiHanLuoi(soHangLuoiCamera),
                GridCols = GioiHanLuoi(soCotLuoiCamera),
                PanelCameraPct = Phan(rongPanelCamera),
                PanelObjectPct = Phan(caoPanelDoiTuong),
                PanelFacePct = Phan(rongPanelKhuonMat),
                PanelPlatePct = Phan(rongPanelBienSo)
            };
        }

        static int GioiHanLuoi(int v)
        {
            return Math.Max(1, Math.Min(MachineLayoutRepository.MaxGrid, v));
        }

        static decimal Phan(double v)
        {
            return Math.Round((decimal)Math.Max(0, Math.Min(100, v)), 2);
        }

        /// <summary>Đọc cấu hình và bố cục của máy từ CSDL. Lần đầu thì chép giá trị đang có (mặc định hoặc file cũ) lên CSDL.</summary>
        void NapCauHinhMay()
        {
            int? id = MayXuLyDangChay;
            if (!id.HasValue) return;

            try
            {
                Dictionary<string, string> d = Repo.MachineSettings.GetAll(id.Value);
                if (d.Count == 0)
                {
                    SaveMachineSettings(id.Value);
                    AppLog.Add(LogType.Info, LogModule.App, "Đã chép cấu hình máy (appsettings.json) lên CSDL cho máy xử lý", data: new { value = id.Value });
                }
                else
                {
                    foreach (MucCauHinh m in CauHinhMay)
                    {
                        string v;
                        if (d.TryGetValue(m.Key, out v))
                            m.Set(this, IsSecretSetting(m.Key) ? DbSecrets.RevealOrEmpty(v, m.Key) : v);
                    }
                    // khóa CSDL chưa có: ghi luôn để không mất khi bỏ khỏi file
                    if (Array.Exists(CauHinhMay, m => !d.ContainsKey(m.Key)))
                        SaveMachineSettings(id.Value);
                }

                MachineLayoutRecord l = Repo.Layouts.Get(id.Value);
                if (l == null)
                {
                    Repo.Layouts.Save(LayBoCuc(id.Value));
                    AppLog.Add(LogType.Info, LogModule.App, "Đã chép bố cục hiển thị lên CSDL cho máy xử lý", data: new { value = id.Value });
                }
                else
                {
                    soHangLuoiCamera = GioiHanLuoi(l.GridRows);
                    soCotLuoiCamera = GioiHanLuoi(l.GridCols);
                    rongPanelCamera = (double)l.PanelCameraPct;
                    caoPanelDoiTuong = (double)l.PanelObjectPct;
                    rongPanelKhuonMat = (double)l.PanelFacePct;
                    rongPanelBienSo = (double)l.PanelPlatePct;
                }

                daNapCauHinhMay = true;
                GhiFileCauHinh();   // bỏ các khóa đã có trong CSDL khỏi file
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.App, "Không đọc được cấu hình máy xử lý từ CSDL, dùng tạm giá trị đang có", ex);
            }
        }

        /// <summary>Ghi cấu hình và bố cục của máy lên CSDL. false nếu lỗi (đã ghi log).</summary>
        bool LuuCauHinhMay()
        {
            int? id = MayXuLyDangChay;
            if (!id.HasValue) return true;
            if (!daNapCauHinhMay)
            {
                AppLog.Add(LogType.Warning, LogModule.App, "Chưa đọc được cấu hình máy từ CSDL nên không ghi cấu hình máy lên.");
                return false;
            }

            try
            {
                string skipped = SaveMachineSettings(id.Value);
                Repo.Layouts.Save(LayBoCuc(id.Value));
                if (skipped != null)
                {
                    AppLog.Add(LogType.Error, LogModule.App, "Chưa lưu được API key lên CSDL", data: new { error = skipped });
                    STM_AnNinh.Core.Common.ErrorReporter.Show("Chưa lưu được API key. " + skipped);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Không lưu được cấu hình máy xử lý lên CSDL", ex);
                return false;
            }
        }
        #endregion
    }
}
