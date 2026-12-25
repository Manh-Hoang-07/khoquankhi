#region Using 
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Linq;
using System.Drawing.Imaging;
using System.Threading;
using SilverSea.Video.Tools;
using SilverSea.IODevice;
using RestSharp;
using ClipperLib;
using System.Timers;
using Serilog.Core;
using System.ServiceProcess;
using System.Runtime.InteropServices;
using CefSharp.DevTools.SystemInfo;
using OfficeOpenXml.FormulaParsing.ExpressionGraph.FunctionCompilers;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using FontAwesome.Sharp;
using System.Security.AccessControl;
using System.Globalization;
using STM_AnNinh.Core;
using STM_AnNinh.Models.AI;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Controls.Panels;
using STM_AnNinh.Forms.Records.Details;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Integration.Api;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Ui;
using STM_AnNinh.Core.Imaging;

#endregion

namespace STM_AnNinh.Forms.Main
{
    public partial class MainForm
    {
        #region CompleteEvent
        private void MainForm_NhanDangKMCompleteEvent(object sender, List<KetQuaObjectAI> listKQKhuonMats)
        {
            if (!StaticPool.prepareToRestartOrShutdown)
            {
                ChiaSeVms(listKQKhuonMats);
                List<KetQuaObjectAI> banSao = listKQKhuonMats != null ? listKQKhuonMats.ToList() : null;
                QueueRealtimeUi("HienThiKMLenGiaoDien", () => HienThiKMLenGiaoDien(banSao));
            }
        }

        #endregion

        #region gỡ thẻ cảnh báo
        // Gỡ thẻ khỏi danh sách và giải phóng luôn: chỉ Remove thì ảnh và handle Windows của thẻ cũ
        // tích lại, phần mềm chạy càng lâu càng chậm. Chỉ gọi trên luồng giao diện.
        private static void GoTheCanhBao(Control the)
        {
            if (the == null)
                return;
            if (the.Parent != null)
                the.Parent.Controls.Remove(the);
            GiaiPhongAnh(the);
            the.Dispose();
        }

        // Chèn thẻ mới lên đầu danh sách và bỏ thẻ cũ nhất. Danh sách có cả trăm thẻ, mỗi thẻ vài cửa sổ con:
        // để Windows vẽ lại theo từng bước thì mỗi thẻ mới giữ luồng giao diện hàng chục ms. Tắt vẽ, xếp một lần rồi vẽ lại
        private static void ThemTheLenDau(FlowLayoutPanel danhSach, Control the, int soToiDa)
        {
            // WM_SETREDRAW bật lại sẽ làm hiện cả cửa sổ đang ẩn, nên chỉ dùng khi danh sách đang hiển thị
            bool tatVe = danhSach.IsHandleCreated && IsWindowVisible(danhSach.Handle);
            if (tatVe)
                SendMessage(danhSach.Handle, WM_SETREDRAW, 0, 0);
            try
            {
                danhSach.SuspendLayout();
                try
                {
                    danhSach.Controls.Add(the);
                    danhSach.Controls.SetChildIndex(the, 0);
                    // giữ đúng soToiDa thẻ (số cấu hình "Số lượng sự kiện hiển thị trong mỗi vùng")
                    while (soToiDa > 0 && danhSach.Controls.Count > soToiDa)
                        GoTheCanhBao(danhSach.Controls[danhSach.Controls.Count - 1]);
                }
                finally
                {
                    danhSach.ResumeLayout(true);
                }
            }
            finally
            {
                if (tatVe)
                {
                    SendMessage(danhSach.Handle, WM_SETREDRAW, 1, 0);
                    RedrawWindow(danhSach.Handle, IntPtr.Zero, IntPtr.Zero, RDW_INVALIDATE | RDW_ERASE | RDW_ALLCHILDREN | RDW_FRAME);
                }
            }
        }

        private const uint RDW_INVALIDATE = 0x0001, RDW_ERASE = 0x0004, RDW_ALLCHILDREN = 0x0080, RDW_FRAME = 0x0400;

        [DllImport("user32.dll")]
        private static extern bool RedrawWindow(IntPtr hWnd, IntPtr lprcUpdate, IntPtr hrgnUpdate, uint flags);

        // Dispose control không tự giải phóng PictureBox.Image. Ảnh trên thẻ được nạp riêng từ file nên giải phóng được
        private static void GiaiPhongAnh(Control control)
        {
            PictureBox pic = control as PictureBox;
            if (pic != null && pic.Image != null)
            {
                Image anh = pic.Image;
                pic.Image = null;
                anh.Dispose();
            }
            foreach (Control con in control.Controls)
                GiaiPhongAnh(con);
        }
        #endregion

        #region HienThiKMLenGiaoDien
        // Sử dụng cho nhân dạng khuôn mặt
        DateTime lastTimeThemMoiNguoiLa = DateTime.UtcNow;
        // hàng đợi gom nhóm khuôn mặt theo chỉ số camera (trước đây mảng cố định 10 camera)
        readonly Dictionary<int, List<PanelKhuonMat1AnhObject>> panelKhuonMat1AnhObjects = new Dictionary<int, List<PanelKhuonMat1AnhObject>>();
        List<PanelKhuonMat1AnhObject> HangDoiGomNhom(int indexCam)
        {
            List<PanelKhuonMat1AnhObject> ds;
            if (!panelKhuonMat1AnhObjects.TryGetValue(indexCam, out ds))
            {
                ds = new List<PanelKhuonMat1AnhObject>();
                panelKhuonMat1AnhObjects[indexCam] = ds;
            }
            return ds;
        }
        int countLimitHangDoiGomNhom = 5;
        private void HienThiKMLenGiaoDien(List<KetQuaObjectAI> ketQuaKhuonMats)
        {
            try
            {
                string tenBang = "tbl_face_events";
                if (ketQuaKhuonMats != null && ketQuaKhuonMats.Count > 0)
                {
                    for (int i = 0; i < ketQuaKhuonMats.Count; i++)
                    {
                        KetQuaObjectAI ketQuaKhuonMat = ketQuaKhuonMats[i];
                        int indexCam = ketQuaKhuonMat.IndexCam;
                        bool isThemMoiXuLy = true;

                        // Ảnh của thẻ đọc + thu nhỏ trên luồng này (luồng hiển thị nền), luồng giao diện chỉ gán.
                        // Ảnh nào giao cho thẻ thì đặt null; còn lại giải phóng ở cuối vòng.
                        Bitmap anhHienTai = null, anhDangKy = null;
                        try
                        {
                            # region Gom nhom cac khuon mat doi chieu thanh cong
                            if (ketQuaKhuonMat.IsDoiChieuOK)
                            {
                                anhHienTai = ImageService.DocAnhThuNho(ketQuaKhuonMat.PathImageAIObj);
                                if (AppState.configs.isHienKemAnhDangKy && !string.IsNullOrEmpty(ketQuaKhuonMat.FileAnhTrungKhop))
                                    anhDangKy = ImageService.DocAnhThuNho(ketQuaKhuonMat.FileAnhTrungKhop + "KM.jpg");
                            }

                            if (ketQuaKhuonMat.IsDoiChieuOK && AppState.configs.isGomNhomDoiChieuGiong)
                            {
                                // cập nhật mã UID vào DB làm SAU khi rời luồng giao diện
                                var ghiUid = new List<Action>();
                                ChayTrenGiaoDien("KM#GomNhomGiong", delegate
                                {
                                    if (flpDSTrungKhop.Controls.Count > 0)
                                    {
                                        Control control = null;
                                        foreach (Control controlKM in flpDSTrungKhop.Controls)
                                        {
                                            if (AppState.configs.isHienKemAnhDangKy)
                                            {
                                                //width 125-hien canh bao Bien so, 183 la canh bao khuon mat
                                                if (controlKM.Width >= 150)
                                                {
                                                    ucFaceTCB ucKhuonMatCanhBao = controlKM as ucFaceTCB;
                                                    if (ucKhuonMatCanhBao != null && ucKhuonMatCanhBao.ObjectKM.IdDoiTuong == ketQuaKhuonMat.IdDoiTuong)
                                                    {
                                                        if (!ucKhuonMatCanhBao.isDaLuuUIDLanDau)
                                                        {
                                                            ghiUid.Add(GhiUid(tenBang, ucKhuonMatCanhBao.ObjectKM.IdEvent, ucKhuonMatCanhBao.MaUID, ucKhuonMatCanhBao.countLapLai));
                                                            ucKhuonMatCanhBao.isDaLuuUIDLanDau = true;
                                                        }
                                                        ucKhuonMatCanhBao.countLapLai++;

                                                        ucKhuonMatCanhBao.GanDuLieu(ketQuaKhuonMat, anhHienTai, anhDangKy);
                                                        anhHienTai = null;
                                                        anhDangKy = null;
                                                        ketQuaKhuonMat.MaUID = ucKhuonMatCanhBao.MaUID;

                                                        ghiUid.Add(GhiUid(tenBang, ucKhuonMatCanhBao.ObjectKM.IdEvent, ucKhuonMatCanhBao.MaUID, ucKhuonMatCanhBao.countLapLai));

                                                        isThemMoiXuLy = false;
                                                        control = ucKhuonMatCanhBao;
                                                        break;
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                ucFaceTCB_CXD ucKmCanhBao = controlKM as ucFaceTCB_CXD;

                                                if (ucKmCanhBao != null && ucKmCanhBao.ObjectKM.IndexCam == ketQuaKhuonMat.IndexCam &&
                                                    ucKmCanhBao.ObjectKM.IdDoiTuong == ketQuaKhuonMat.IdDoiTuong &&
                                                    ucKmCanhBao.ObjectKM.EventDateTime.AddSeconds(AppState.configs.tgGomNhom) >= ketQuaKhuonMat.EventDateTime)
                                                {
                                                    if (!ucKmCanhBao.isDaLuuUIDLanDau)
                                                    {
                                                        ghiUid.Add(GhiUid(tenBang, ucKmCanhBao.ObjectKM.IdEvent, ucKmCanhBao.MaUID, ucKmCanhBao.countLapLai));
                                                        ucKmCanhBao.isDaLuuUIDLanDau = true;
                                                    }
                                                    ucKmCanhBao.countLapLai++;

                                                    ucKmCanhBao.GanDuLieu(ketQuaKhuonMat, anhHienTai);
                                                    anhHienTai = null;
                                                    ketQuaKhuonMat.MaUID = ucKmCanhBao.MaUID;

                                                    ghiUid.Add(GhiUid(tenBang, ucKmCanhBao.ObjectKM.IdEvent, ucKmCanhBao.MaUID, ucKmCanhBao.countLapLai));
                                                    isThemMoiXuLy = false;
                                                    control = ucKmCanhBao;
                                                    break;
                                                }
                                            }
                                        }

                                        if (control != null && flpDSTrungKhop.Controls.IndexOf(control) > 5)
                                        {
                                            flpDSTrungKhop.Controls.SetChildIndex(control, 0);
                                        }
                                    }
                                });
                                foreach (Action ghi in ghiUid)
                                    ghi();
                            }
                            #endregion

                            #region Gom nhom cac khuon mat khac
                            if (!ketQuaKhuonMat.IsDoiChieuOK && AppState.configs.isGomNhomDoiChieuKhac)
                            {
                                string fileDacDiemAI1 = ketQuaKhuonMat.PathAIDacTinhKM;

                                if (HangDoiGomNhom(indexCam).Count > 0)
                                {
                                    for (int j = HangDoiGomNhom(indexCam).Count - 1; j >= 0; j--)
                                    {
                                        if (HangDoiGomNhom(indexCam)[j].EventDateTime.AddSeconds(AppState.configs.tgGomNhom) >= ketQuaKhuonMat.EventDateTime)
                                        {
                                            PanelKhuonMat1AnhObject faceKMControl = HangDoiGomNhom(indexCam)[j];
                                            string fileDacDiemAI2 = faceKMControl.PathAIDacTinhKM;

                                            if (DoiChieuVector(fileDacDiemAI1, fileDacDiemAI2))
                                            {
                                                //update mauid vao sql
                                                if (!faceKMControl.isDaLuuUIDLanDau)
                                                {
                                                    GhiUid(tenBang, ketQuaKhuonMat.IdEvent, faceKMControl.MaUID, faceKMControl.countLapLai)();
                                                    faceKMControl.isDaLuuUIDLanDau = true;
                                                }

                                                faceKMControl.EventDateTime = ketQuaKhuonMat.EventDateTime;
                                                faceKMControl.PathAIDacTinhKM = ketQuaKhuonMat.PathAIDacTinhKM;
                                                faceKMControl.countLapLai++;
                                                faceKMControl.PathAnhKhuonMat = ketQuaKhuonMat.PathImageAIObj;

                                                GhiUid(tenBang, ketQuaKhuonMat.IdEvent, faceKMControl.MaUID, faceKMControl.countLapLai)();

                                                isThemMoiXuLy = false;
                                                break;
                                            }
                                        }
                                        else
                                            break;
                                    }
                                }
                            }
                            #endregion

                            bool isHienPopupCanhBao = false;
                            if (isThemMoiXuLy)
                            {
                                #region Khuôn mặt cảnh báo
                                if (ketQuaKhuonMat.IsDoiChieuOK)
                                {
                                    ChayTrenGiaoDien("KM#CanhBao", delegate
                                    {
                                        Control the;
                                        if (AppState.configs.isHienKemAnhDangKy)
                                        {
                                            ucFaceTCB ucKhuonMatCanhBao = new ucFaceTCB();
                                            ucKhuonMatCanhBao.GanDuLieu(ketQuaKhuonMat, anhHienTai, anhDangKy);
                                            ketQuaKhuonMat.MaUID = ucKhuonMatCanhBao.MaUID;
                                            the = ucKhuonMatCanhBao;
                                        }
                                        else
                                        {
                                            ucFaceTCB_CXD ucKmCanhBao = new ucFaceTCB_CXD();
                                            ucKmCanhBao.GanDuLieu(ketQuaKhuonMat, anhHienTai);
                                            ketQuaKhuonMat.MaUID = ucKmCanhBao.MaUID;
                                            the = ucKmCanhBao;
                                        }
                                        anhHienTai = null;
                                        if (the is ucFaceTCB) anhDangKy = null;

                                        ThemTheLenDau(flpDSTrungKhop, the, AppState.configs.soKMCanhBaoHienThi);
                                        isHienPopupCanhBao = true;
                                    });
                                }
                                #endregion

                                #region Khuôn mặt liên tục
                                else
                                {
                                    lastTimeThemMoiNguoiLa = DateTime.UtcNow;
                                    if (isHienThiAnh)
                                    {
                                        anhHienTai = ImageService.DocAnhThuNho(ketQuaKhuonMat.PathImageAIObj);
                                        ChayTrenGiaoDien("KM#LienTuc", delegate
                                        {
                                            ucFaceTCB_CXD ucKhuonMatLienTuc = new ucFaceTCB_CXD();
                                            ucKhuonMatLienTuc.GanDuLieu(ketQuaKhuonMat, anhHienTai);
                                            anhHienTai = null;
                                            ketQuaKhuonMat.MaUID = ucKhuonMatLienTuc.MaUID;

                                            ThemTheLenDau(flpDSKhuonMat, ucKhuonMatLienTuc, AppState.configs.soKMXuLyHienThi);
                                        });
                                    }

                                    PanelKhuonMat1AnhObject panelKhuonMat1AnhObject = new PanelKhuonMat1AnhObject();
                                    panelKhuonMat1AnhObject.EventDateTime = ketQuaKhuonMat.EventDateTime;
                                    panelKhuonMat1AnhObject.PathAIDacTinhKM = ketQuaKhuonMat.PathAIDacTinhKM;
                                    panelKhuonMat1AnhObject.countLapLai = 0;
                                    panelKhuonMat1AnhObject.IdEvent = ketQuaKhuonMat.IdEvent;
                                    panelKhuonMat1AnhObject.MaUID = Ulid.NewUlid().ToString();

                                    panelKhuonMat1AnhObject.PathAnhKhuonMat = ketQuaKhuonMat.PathImageAIObj;

                                    if (HangDoiGomNhom(indexCam).Count >= countLimitHangDoiGomNhom)
                                        HangDoiGomNhom(indexCam).RemoveAt(0);
                                    HangDoiGomNhom(indexCam).Add(panelKhuonMat1AnhObject);
                                }
                                #endregion
                            }

                            ketQuaKhuonMat.IsThemMoiXuLy = isThemMoiXuLy;
                            try { STM_AnNinh.Core.Monitoring.MachineHealthTracker.EventProcessed(); } catch { }
                            GuiMQTTEventKM(ketQuaKhuonMat);
                            if (AppState.configs.isKichHienThongTinBS)
                                break;

                            if (isHienPopupCanhBao)
                            {
                                if (AppState.configs.thoiGianHienCanhBaoPopup > 0 && AppState.configs.phatAmThanh) /*Phát âm thanh cảnh báo*/
                                {
                                    Task.Run(() => UiHelper.PlaySoundFile(UiHelper.DuongDanAmThanh("redalert.wav")));
                                }
                                if (AppState.configs.thoiGianHienCanhBaoPopup > 0 && AppState.configs.hienThiPopup) /*Hiển thị popup cảnh báo*/
                                {
                                    KetQuaObjectAI doiTuong = ketQuaKhuonMat;
                                    int demNguoc = AppState.configs.thoiGianHienCanhBaoPopup;
                                    HienPopupCanhBao(() => new ThongTinKhuonMatGiong { ObjectKM = doiTuong, CountDemNguoc = demNguoc });
                                }
                            }
                        }
                        finally
                        {
                            if (anhHienTai != null) anhHienTai.Dispose();
                            if (anhDangKy != null) anhDangKy.Dispose();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi NhanDangKhuonMatComplete", ex);
            }
        }

        /// <summary>Tạo việc ghi mã UID gom nhóm vào DB với giá trị chụp tại thời điểm gọi (chạy ngoài luồng giao diện).</summary>
        private static Action GhiUid(string tenBang, long idEvent, string maUID, long countLapLai)
        {
            return () => AppState.Database.Try(() => { AppState.configs.Repo.Events.SetUid(tenBang, idEvent, maUID, countLapLai); return true; });
        }
        private bool DoiChieuVector(string fileDacDiemAI1, string fileDacDiemAI2)
        {
            try
            {
                string diaChi = "http://" + AppState.configs.apiFaceIP + ":" + AppState.configs.apiFacePort.ToString();

                var client = new RestSharp.RestClient(diaChi);

                client.Timeout = 300;

                var request = new RestSharp.RestRequest
                {
                    Resource = "/faceVerify0",
                    Method = RestSharp.Method.POST
                };

                ObjectRequestFaceVerify ttRequet = new ObjectRequestFaceVerify();
                ttRequet.face_vector1 = fileDacDiemAI1;
                ttRequet.face_vector2 = fileDacDiemAI2;

                if (File.Exists(fileDacDiemAI1) && File.Exists(fileDacDiemAI2))
                {
                    request.AddJsonBody(ttRequet);

                    var response = client.Execute(request);

                    if (response.StatusCode == System.Net.HttpStatusCode.OK && response.Content != "")
                    {
                        double score = 0;
                        double.TryParse(response.Content, out score);
                        if (score < AppState.configs.diemGHGomNhomDoiChieuKhac)
                            return true;
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi DoiChieuVector", ex);
            }
            return false;
        }
        private void SendFaceEventToViewPro(object obj)
        {
            //    //request.AddParameter("username", username);
            //    //request.AddParameter("password", password);
        }

        #endregion

        #region HienThiDD&VC&RoiDiLenGiaoDien
        private ThongTinAnNinh frmThongTinAnNinh;
        private void HienThiCanhBaoLenGiaoDien(KetQuaObjectAI ketQuaDamDongVungCam, string sound)
        {
            // Gửi sự kiện sang BTLTĐ (báo cáo cập nhật) trước và KHÔNG phụ thuộc việc có hiện ảnh/popup trên màn hình này:
            // trước đây lệnh này nằm sau popup ShowDialog và trong điều kiện isHienThiAnh nên tắt "Hiển thị ảnh" là BTLTĐ mất sự kiện.
            GuiMQTTEventAN(ketQuaDamDongVungCam);
            Bitmap anh = null;
            try
            {
                if (isHienThiAnh && !AppState.configs.isKichHienThongTinBS)
                {
                    anh = ImageService.DocAnhThuNho(ketQuaDamDongVungCam.PathImageAIObj);
                    ChayTrenGiaoDien("AnNinh#" + ketQuaDamDongVungCam.LoaiBaoCao, delegate
                    {
                        panelAnNinh ucCanhBaoAnNinh = new panelAnNinh();
                        ucCanhBaoAnNinh.GanDuLieu(ketQuaDamDongVungCam, anh);
                        anh = null;

                        ThemTheLenDau(flpDSDamDongVungCam, ucCanhBaoAnNinh, AppState.configs.soKMXuLyHienThi);
                        if (AppState.configs.thoiGianHienCanhBaoPopup > 0 && AppState.configs.phatAmThanh) /*Phát âm thanh cảnh báo*/
                        {
                            if (this.WindowState != FormWindowState.Minimized)
                            {
                                this.Show();
                            }
                            Task.Run(() => UiHelper.PlaySoundFile(UiHelper.DuongDanAmThanh(sound)));
                        }
                    });

                    if (AppState.configs.thoiGianHienCanhBaoPopup > 0 && AppState.configs.hienThiPopup) /*Hiển thị popup cảnh báo*/
                        HienPopupAnNinh(ketQuaDamDongVungCam, AppState.configs.thoiGianHienCanhBaoPopup);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi HienThiCanhBaoLenGiaoDien", ex);
            }
            finally
            {
                if (anh != null) anh.Dispose();
            }
        }

        private ThongTinChiTietCanhBao securityDetailPopup;
        private KetQuaObjectAI pendingSecurityAlert;
        private int pendingSecuritySeconds;

        /// <summary>Popup an ninh đang mở thì chỉ cập nhật nội dung; chưa có thì xếp hàng hiện (không chặn luồng gọi).</summary>
        private void HienPopupAnNinh(KetQuaObjectAI ketQua, int demNguoc)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try
            {
                BeginInvoke((MethodInvoker)delegate
                {
                    if (TryUpdateSecurityPopup(ketQua, demNguoc)) return;
                    // nhiều sự kiện dồn lại trong lúc chờ thì chỉ hiện cái mới nhất
                    pendingSecurityAlert = ketQua;
                    pendingSecuritySeconds = demNguoc;
                    HienPopupCanhBao(CreatePendingSecurityPopup);
                });
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }

        private bool TryUpdateSecurityPopup(KetQuaObjectAI alert, int seconds)
        {
            var detail = securityDetailPopup;
            if (detail != null && !detail.IsDisposed && detail.Visible)
            {
                // người dùng đang thao tác trên popup: không đổi nội dung, sự kiện mới hiện sau khi họ đóng
                if (!detail.CanReplace) return false;
                if (!detail.TryShowEvent(alert)) { detail.Close(); return false; }
                detail.CountDemNguoc = seconds;
                detail.BringToFront();
                return true;
            }
            if (frmThongTinAnNinh != null && !frmThongTinAnNinh.IsDisposed && frmThongTinAnNinh.Visible)
            {
                if (!frmThongTinAnNinh.CanReplace) return false;
                // sự kiện mới có màn đầy đủ nút: đóng màn gọn, không đổ sự kiện đó vào màn gọn
                if (ThongTinChiTietCanhBao.HasDetail(alert)) { frmThongTinAnNinh.Close(); return false; }
                frmThongTinAnNinh.ObjectAN = alert;
                frmThongTinAnNinh.CountDemNguoc = seconds;
                frmThongTinAnNinh.BringToFront();
                return true;
            }
            return false;
        }

        private Form CreatePendingSecurityPopup()
        {
            KetQuaObjectAI alert = pendingSecurityAlert;
            pendingSecurityAlert = null;
            return alert == null ? null : CreateSecurityPopup(alert, pendingSecuritySeconds);
        }

        /// <summary>Popup giống màn mở từ báo cáo; sự kiện không lưu bản ghi thì dùng màn gọn.</summary>
        private Form CreateSecurityPopup(KetQuaObjectAI alert, int seconds)
        {
            var detail = ThongTinChiTietCanhBao.ForLiveEvent(alert);
            if (detail != null)
            {
                detail.CountDemNguoc = seconds;
                return securityDetailPopup = detail;
            }
            return frmThongTinAnNinh = new ThongTinAnNinh { ObjectAN = alert, CountDemNguoc = seconds };
        }

        private KetQuaObjectAI pendingPlateAlert;
        private int pendingPlateSeconds;

        private Form CreatePendingPlatePopup()
        {
            KetQuaObjectAI alert = pendingPlateAlert;
            pendingPlateAlert = null;
            if (alert == null) return null;
            return frmThongTinBienSo = new ThongTinBienSo { ObjectBS = alert, CountDemNguoc = pendingPlateSeconds };
        }

        /// <summary>Popup biển số: cùng cách với popup an ninh.</summary>
        private void HienPopupBienSo(KetQuaObjectAI ketQua, int demNguoc)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try
            {
                BeginInvoke((MethodInvoker)delegate
                {
                    // người dùng đang thao tác trên popup: không đổi nội dung, sự kiện mới hiện sau khi họ đóng
                    if (frmThongTinBienSo != null && !frmThongTinBienSo.IsDisposed && frmThongTinBienSo.CanReplace)
                    {
                        frmThongTinBienSo.ObjectBS = ketQua;
                        frmThongTinBienSo.CountDemNguoc = demNguoc;
                        frmThongTinBienSo.BringToFront();
                        return;
                    }
                    pendingPlateAlert = ketQua;
                    pendingPlateSeconds = demNguoc;
                    HienPopupCanhBao(CreatePendingPlatePopup);
                });
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }
        #endregion

        #region HienThiBSLenGiaoDien
        private ThongTinBienSo frmThongTinBienSo;
        private void HienThiBSLenGiaoDien(List<KetQuaObjectAI> ketQuaBienSos)
        {
            try
            {
                {
                    if (ketQuaBienSos != null && ketQuaBienSos.Count > 0)
                    {
                        for (int i = 0; i < ketQuaBienSos.Count; i++)
                        {
                            KetQuaObjectAI kqBienSo = ketQuaBienSos[i];

                            if (kqBienSo.IsDoiChieuOK || (!kqBienSo.IsDungDinhDangBS && AppState.configs.isCanhBaoFormat))
                            {
                                Bitmap anhThe = panelBienSo.NapAnhThuNho(kqBienSo);

                                bool daGan = ChayTrenGiaoDien("BienSo#CanhBao", delegate
                                {
                                    if (AppState.configs.thoiGianHienCanhBaoPopup > 0 && AppState.configs.phatAmThanh) /*Phát âm thanh cảnh báo*/
                                    {
                                        if (this.WindowState != FormWindowState.Minimized)
                                        {
                                            this.Show();
                                        }
                                        Task.Run(() => UiHelper.PlaySoundFile(UiHelper.DuongDanAmThanh("redalert.wav")));
                                    }

                                    panelBienSo ucBienSoXeCanhBao = new panelBienSo();
                                    ucBienSoXeCanhBao.GanDuLieu(kqBienSo, anhThe);

                                    ThemTheLenDau(flpDSTrungKhop, ucBienSoXeCanhBao, AppState.configs.soKMCanhBaoHienThi);
                                });
                                if (!daGan && anhThe != null) anhThe.Dispose();

                                if (AppState.configs.thoiGianHienCanhBaoPopup > 0 && AppState.configs.hienThiPopup) /*Hiển thị popup cảnh báo*/
                                    HienPopupBienSo(kqBienSo, AppState.configs.thoiGianHienCanhBaoPopup);

                                GuiMQTTEventBS(kqBienSo);
                            }
                            else if (kqBienSo.IsDungDinhDangBS)
                            {
                                Bitmap anhThe = panelBienSo.NapAnhThuNho(kqBienSo);
                                bool daGan = ChayTrenGiaoDien("BienSo#LienTuc", delegate
                                {
                                    //hiển thị panel danh sách khuôn mặt
                                    panelBienSo ucBienSoLienTuc = new panelBienSo();
                                    ucBienSoLienTuc.GanDuLieu(kqBienSo, anhThe);

                                    ThemTheLenDau(flpDSBienSo, ucBienSoLienTuc, AppState.configs.soKMXuLyHienThi);
                                });
                                if (!daGan && anhThe != null) anhThe.Dispose();
                                GuiMQTTEventBS(kqBienSo);
                            }

                            // gửi về viewpro

                            if (isGuiViewPro)
                                hangGuiViewPro.Them(() => SendANPREventToViewPro(kqBienSo));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi HienThiBSLenGiaoDien", ex);
            }
        }

        string reportServerIP = "192.168.40.145";
        string imageServerIP = "192.168.40.9";
        int reportServerPort = 10243;
        // Cờ gửi biển số sang View100 ở địa chỉ trên. Đang tắt, đổi thành true nếu cần gửi
        private readonly bool isGuiViewPro = false;

        private string ConvertPathImageToNetworkLink(string path, string ipMayXuLy = "127.0.0.1")
        {
            try
            {
                if (path != "")
                {
                    // "D:\\DuLieuAnh\\2023_Thang_06\\07_06_2023\\Cam1\\135521_673_Cam1_View100ID_63_63_1BBAI.jpg.VeHinhBS.jpg"
                    // http://192.168.40.9:5000/Image/DuLieuAnh/2023_Thang_06/07_06_2023/Cam1/135521_673_Cam1_View100ID_63_63_1BBAI.jpg.VeHinhBS.jpg
                    string path1 = path.Substring(3);
                    string path2 = "http://" + ipMayXuLy + ":5000/Image/" + path1;
                    return path2;
                }
                else
                    return path;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong ConvertPathImageToNetworkLink", ex);
                return path;
            }
        }
        private readonly HangGuiNen hangGuiViewPro = new HangGuiNen("GuiViewPro", 2, 500);

        // Trả về false khi không liên lạc được máy chủ
        private bool SendANPREventToViewPro(object obj)
        {
            KetQuaObjectAI kqBienSo = (KetQuaObjectAI)obj;

            #region create anprobject
            ViewPro_ANPRObject aNPRObject = new ViewPro_ANPRObject
            {
                gateID = kqBienSo.IndexCam,
                laneID = kqBienSo.IndexCam,
                laneDirection = 0,
                laneLocation = "",
                laneDescription = "",
                laneGPS = "",
                cameraID = kqBienSo.MaSoDiemGS,
                cameraName = "",
                dateTime = kqBienSo.EventDateTime,
                plateNumber = kqBienSo.BienSo,
                vehicleImagePath = ConvertPathImageToNetworkLink(kqBienSo.PathImageToanCanh, imageServerIP),
                ownerImagePath = ConvertPathImageToNetworkLink(kqBienSo.PathImageAIObj, imageServerIP),
                ownerImagePath2 = ConvertPathImageToNetworkLink(kqBienSo.PathImagePhuongTien, imageServerIP),
                description = "",
                plateLocation = kqBienSo.RecBienSo.X + "," + kqBienSo.RecBienSo.Y + "," + kqBienSo.RecBienSo.Width + "," + kqBienSo.RecBienSo.Height, // x,y,w,h
                recognizeTime = 0,
                serverIP = "127.0.0.1"
            };
            #endregion

            try
            {
                var client = new RestSharp.RestClient("http://" + reportServerIP + ":" + reportServerPort + "/view100");
                client.Timeout = 5000;
                var request = new RestSharp.RestRequest
                {
                    Resource = "/anpr",
                    Method = RestSharp.Method.POST
                };
                request.JsonSerializer.ContentType = "application/json; charset=utf-8";

                request.AddJsonBody(aNPRObject);
                var response = client.Execute(request);
                if (response.StatusCode != System.Net.HttpStatusCode.OK) // nếu gửi không thành công
                {
                }


                if (response.ResponseStatus != RestSharp.ResponseStatus.Completed)
                {
                    AppLog.Add(LogType.Warning, LogModule.UI, "Không gửi được biển số sang", data: new { reportServerIP = reportServerIP, reportServerPort = reportServerPort, errorMessage = response.ErrorMessage });
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong SendANPREventToViewPro", ex);
                return false;
            }
        }

        #endregion
    }
}
