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
using STM_AnNinh.Controls;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.DuLieu;
using STM_AnNinh.Integration;
using STM_AnNinh.Models;
using STM_AnNinh.Models.AI;
using STM_AnNinh.Models.KetQua;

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
                Task.Run(() => HienThiKMLenGiaoDien(listKQKhuonMats));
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
                    if (danhSach.Controls.Count >= soToiDa)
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
        List<PanelKhuonMat1AnhObject>[] panelKhuonMat1AnhObjects = { new List<PanelKhuonMat1AnhObject>(), new List<PanelKhuonMat1AnhObject>(), new List<PanelKhuonMat1AnhObject>(), new List<PanelKhuonMat1AnhObject>(), new List<PanelKhuonMat1AnhObject>(), new List<PanelKhuonMat1AnhObject>(), new List<PanelKhuonMat1AnhObject>(), new List<PanelKhuonMat1AnhObject>(), new List<PanelKhuonMat1AnhObject>(), new List<PanelKhuonMat1AnhObject>() };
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

                        # region Gom nhom cac khuon mat doi chieu thanh cong  
                        if (ketQuaKhuonMat.IsDoiChieuOK && DungChung.configs.isGomNhomDoiChieuGiong)
                        {
                            this.Invoke((MethodInvoker)delegate
                            {
                                if (flpDSTrungKhop.Controls.Count > 0)
                                {
                                    Control control = null;
                                    foreach (Control controlKM in flpDSTrungKhop.Controls)
                                    {
                                        if (DungChung.configs.isHienKemAnhDangKy)
                                        {
                                            //width 125-hien canh bao Bien so, 183 la canh bao khuon mat
                                            if (controlKM.Width >= 150)
                                            {
                                                ucFaceTCB ucKhuonMatCanhBao = controlKM as ucFaceTCB; //ucKhuonMatCanhBao.ObjectKM.IndexCam == ketQuaKhuonMat.IndexCam && // && ucKhuonMatCanhBao.ObjectKM.EventDateTime.AddSeconds(DungChung.configs.tgGomNhom) >= ketQuaKhuonMat.EventDateTime
                                                if (ucKhuonMatCanhBao != null && ucKhuonMatCanhBao.ObjectKM.IdDoiTuong == ketQuaKhuonMat.IdDoiTuong)
                                                {
                                                    //update mauid vao sql
                                                    if (!ucKhuonMatCanhBao.isDaLuuUIDLanDau)
                                                    {
                                                        DungChung.configs.Try(() => { DungChung.configs.Repo.Events.SetUid(tenBang, ucKhuonMatCanhBao.ObjectKM.IdEvent, ucKhuonMatCanhBao.MaUID, ucKhuonMatCanhBao.countLapLai); return true; });
                                                        ucKhuonMatCanhBao.isDaLuuUIDLanDau = true;
                                                    }
                                                    ucKhuonMatCanhBao.countLapLai++;

                                                    ucKhuonMatCanhBao.ObjectKM = ketQuaKhuonMat;
                                                    ketQuaKhuonMat.MaUID = ucKhuonMatCanhBao.MaUID;

                                                    DungChung.configs.Try(() => { DungChung.configs.Repo.Events.SetUid(tenBang, ucKhuonMatCanhBao.ObjectKM.IdEvent, ucKhuonMatCanhBao.MaUID, ucKhuonMatCanhBao.countLapLai); return true; });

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
                                                ucKmCanhBao.ObjectKM.EventDateTime.AddSeconds(DungChung.configs.tgGomNhom) >= ketQuaKhuonMat.EventDateTime)
                                            {
                                                //update mauid vao sql
                                                if (!ucKmCanhBao.isDaLuuUIDLanDau)
                                                {
                                                    DungChung.configs.Try(() => { DungChung.configs.Repo.Events.SetUid(tenBang, ucKmCanhBao.ObjectKM.IdEvent, ucKmCanhBao.MaUID, ucKmCanhBao.countLapLai); return true; });
                                                    ucKmCanhBao.isDaLuuUIDLanDau = true;
                                                }
                                                ucKmCanhBao.countLapLai++;

                                                ucKmCanhBao.ObjectKM = ketQuaKhuonMat;
                                                ketQuaKhuonMat.MaUID = ucKmCanhBao.MaUID;

                                                DungChung.configs.Try(() => { DungChung.configs.Repo.Events.SetUid(tenBang, ucKmCanhBao.ObjectKM.IdEvent, ucKmCanhBao.MaUID, ucKmCanhBao.countLapLai); return true; });
                                                isThemMoiXuLy = false;
                                                control = ucKmCanhBao;
                                                break;
                                            }
                                        }
                                    }

                                    if (control != null && flpDSTrungKhop.Controls.IndexOf(control) > 5)
                                    {
                                        flpDSTrungKhop.SafeInvoke(d => d.Controls.SetChildIndex(control, 0));
                                    }
                                }
                            });
                        }
                        #endregion

                        #region Gom nhom cac khuon mat khac
                        if (!ketQuaKhuonMat.IsDoiChieuOK && DungChung.configs.isGomNhomDoiChieuKhac)
                        {
                            string fileDacDiemAI1 = ketQuaKhuonMat.PathAIDacTinhKM;

                            if (panelKhuonMat1AnhObjects[indexCam].Count > 0)
                            {
                                for (int j = panelKhuonMat1AnhObjects[indexCam].Count - 1; j >= 0; j--)
                                {
                                    if (panelKhuonMat1AnhObjects[indexCam][j].EventDateTime.AddSeconds(DungChung.configs.tgGomNhom) >= ketQuaKhuonMat.EventDateTime)
                                    {
                                        PanelKhuonMat1AnhObject faceKMControl = panelKhuonMat1AnhObjects[indexCam][j];
                                        string fileDacDiemAI2 = faceKMControl.PathAIDacTinhKM; ;

                                        if (DoiChieuVector(fileDacDiemAI1, fileDacDiemAI2))
                                        {
                                            //update mauid vao sql
                                            if (!faceKMControl.isDaLuuUIDLanDau)
                                            {
                                                DungChung.configs.Try(() => { DungChung.configs.Repo.Events.SetUid(tenBang, ketQuaKhuonMat.IdEvent, faceKMControl.MaUID, faceKMControl.countLapLai); return true; });
                                                faceKMControl.isDaLuuUIDLanDau = true;
                                            }

                                            faceKMControl.EventDateTime = ketQuaKhuonMat.EventDateTime;
                                            faceKMControl.PathAIDacTinhKM = ketQuaKhuonMat.PathAIDacTinhKM;
                                            faceKMControl.countLapLai++;
                                            faceKMControl.PathAnhKhuonMat = ketQuaKhuonMat.PathImageAIObj;

                                            DungChung.configs.Try(() => { DungChung.configs.Repo.Events.SetUid(tenBang, ketQuaKhuonMat.IdEvent, faceKMControl.MaUID, faceKMControl.countLapLai); return true; });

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
                                this.Invoke((MethodInvoker)delegate
                                {
                                    if (DungChung.configs.isHienKemAnhDangKy)
                                    {
                                        ucFaceTCB ucKhuonMatCanhBao = new ucFaceTCB();

                                        ucKhuonMatCanhBao.ObjectKM = ketQuaKhuonMat;
                                        ketQuaKhuonMat.MaUID = ucKhuonMatCanhBao.MaUID;

                                        flpDSTrungKhop.Controls.Add(ucKhuonMatCanhBao);
                                        flpDSTrungKhop.SafeInvoke(d => d.Controls.SetChildIndex(ucKhuonMatCanhBao, 0));

                                        if (flpDSTrungKhop.Controls.Count >= DungChung.configs.soKMCanhBaoHienThi + 1)
                                        {
                                            GoTheCanhBao(flpDSTrungKhop.Controls[flpDSTrungKhop.Controls.Count - 1]);
                                        }
                                    }
                                    else
                                    {
                                        ucFaceTCB_CXD ucKmCanhBao = new ucFaceTCB_CXD();
                                        ucKmCanhBao.ObjectKM = ketQuaKhuonMat;
                                        ketQuaKhuonMat.MaUID = ucKmCanhBao.MaUID;

                                        flpDSTrungKhop.Controls.Add(ucKmCanhBao);
                                        flpDSTrungKhop.SafeInvoke(d => d.Controls.SetChildIndex(ucKmCanhBao, 0));

                                        if (flpDSTrungKhop.Controls.Count >= DungChung.configs.soKMCanhBaoHienThi + 1)
                                        {
                                            GoTheCanhBao(flpDSTrungKhop.Controls[flpDSTrungKhop.Controls.Count - 1]);
                                        }
                                    }

                                    isHienPopupCanhBao = true;
                                });
                            }
                            #endregion

                            #region Khuôn mặt liên tục
                            else
                            {
                                {
                                    lastTimeThemMoiNguoiLa = DateTime.UtcNow;
                                    if (isHienThiAnh)
                                    {
                                        this.Invoke((MethodInvoker)delegate
                                        {
                                            ucFaceTCB_CXD ucKhuonMatLienTuc = new ucFaceTCB_CXD();
                                            ucKhuonMatLienTuc.ObjectKM = ketQuaKhuonMat;
                                            ketQuaKhuonMat.MaUID = ucKhuonMatLienTuc.MaUID;

                                            flpDSKhuonMat.Controls.Add(ucKhuonMatLienTuc);
                                            flpDSKhuonMat.SafeInvoke(d => d.Controls.SetChildIndex(ucKhuonMatLienTuc, 0));

                                            if (flpDSKhuonMat.Controls.Count >= DungChung.configs.soKMXuLyHienThi + 1)
                                            {
                                                GoTheCanhBao(flpDSKhuonMat.Controls[flpDSKhuonMat.Controls.Count - 1]);
                                            }
                                        });
                                    }

                                    PanelKhuonMat1AnhObject panelKhuonMat1AnhObject = new PanelKhuonMat1AnhObject();
                                    panelKhuonMat1AnhObject.EventDateTime = ketQuaKhuonMat.EventDateTime;
                                    panelKhuonMat1AnhObject.PathAIDacTinhKM = ketQuaKhuonMat.PathAIDacTinhKM;
                                    panelKhuonMat1AnhObject.countLapLai = 0;
                                    panelKhuonMat1AnhObject.IdEvent = ketQuaKhuonMat.IdEvent;
                                    panelKhuonMat1AnhObject.MaUID = Ulid.NewUlid().ToString();

                                    panelKhuonMat1AnhObject.PathAnhKhuonMat = ketQuaKhuonMat.PathImageAIObj;

                                    if (panelKhuonMat1AnhObjects[indexCam].Count >= countLimitHangDoiGomNhom)
                                        panelKhuonMat1AnhObjects[indexCam].RemoveAt(0);
                                    panelKhuonMat1AnhObjects[indexCam].Add(panelKhuonMat1AnhObject);
                                }
                            }
                            #endregion
                        }

                        ketQuaKhuonMat.IsThemMoiXuLy = isThemMoiXuLy;
                        GuiMQTTEventKM(ketQuaKhuonMat);
                        Thread.Sleep(1);
                        if (DungChung.configs.isKichHienThongTinBS)
                            break;

                        if (isHienPopupCanhBao)
                        {
                            this.Invoke((MethodInvoker)delegate
                            {
                                if (DungChung.configs.thoiGianHienCanhBaoPopup > 0 && DungChung.configs.phatAmThanh) /*Phát âm thanh cảnh báo*/
                                {
                                    Task.Run(() => DungChung.configs.PlaySoundFile(Application.StartupPath + "\\sound\\redalert.wav"));
                                }
                                //if (DungChung.configs.thoiGianHienCanhBaoPopup > 0 && DungChung.configs.isGomNhomDoiChieuGiong) /*Hiển thị popup cảnh báo*/
                                if (DungChung.configs.thoiGianHienCanhBaoPopup > 0 && DungChung.configs.hienThiPopup) /*Hiển thị popup cảnh báo*/
                                {
                                    ThongTinKhuonMatGiong frm = new ThongTinKhuonMatGiong();
                                    frm.ObjectKM = ketQuaKhuonMat;
                                    frm.CountDemNguoc = DungChung.configs.thoiGianHienCanhBaoPopup;
                                    frm.ShowDialog(this);
                                }
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("NhanDangKhuonMatComplete: " + ex.ToString());
            }
        }
        private bool DoiChieuVector(string fileDacDiemAI1, string fileDacDiemAI2)
        {
            try
            {
                string diaChi = "http://" + DungChung.configs.apiFaceIP + ":" + DungChung.configs.apiFacePort.ToString();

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
                        if (score < DungChung.configs.diemGHGomNhomDoiChieuKhac)
                            return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("DoiChieuVector error: " + ex.ToString());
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
            try
            {
                if (isHienThiAnh && !DungChung.configs.isKichHienThongTinBS)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        panelAnNinh ucCanhBaoAnNinh = new panelAnNinh();
                        ucCanhBaoAnNinh.ObjectAN = ketQuaDamDongVungCam;

                        ThemTheLenDau(flpDSDamDongVungCam, ucCanhBaoAnNinh, DungChung.configs.soKMXuLyHienThi);
                        if (DungChung.configs.thoiGianHienCanhBaoPopup > 0 && DungChung.configs.phatAmThanh) /*Phát âm thanh cảnh báo*/
                        {
                            if (this.WindowState != FormWindowState.Minimized)
                            {
                                this.Show();
                            }
                            Task.Run(() => DungChung.configs.PlaySoundFile(Application.StartupPath + "\\sound\\" + sound));
                        }
                        if (DungChung.configs.thoiGianHienCanhBaoPopup > 0 && DungChung.configs.hienThiPopup) /*Hiển thị popup cảnh báo*/
                        {
                                if (frmThongTinAnNinh == null || frmThongTinAnNinh.IsDisposed)
                                {
                                    // Nếu form chưa được tạo hoặc đã bị dispose, tạo form mới
                                    frmThongTinAnNinh = new ThongTinAnNinh
                                    {
                                        ObjectAN = ketQuaDamDongVungCam,
                                        CountDemNguoc = DungChung.configs.thoiGianHienCanhBaoPopup
                                    };
                                    frmThongTinAnNinh.ShowDialog(this);
                                }
                                else
                                {
                                    // Nếu form đã tồn tại, chỉ cập nhật thông tin
                                    frmThongTinAnNinh.ObjectAN = ketQuaDamDongVungCam;
                                    frmThongTinAnNinh.CountDemNguoc = DungChung.configs.thoiGianHienCanhBaoPopup;
                                    frmThongTinAnNinh.BringToFront(); // Đưa form ra trước nếu đang bị che
                                }
                        }
                        //// gửi về viewpro
                    });
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("HienThiCanhBaoLenGiaoDien error: " + ex.ToString());
            }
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

                            if (kqBienSo.IsDoiChieuOK || (!kqBienSo.IsDungDinhDangBS && DungChung.configs.isCanhBaoFormat))
                            {
                                Bitmap anhThe = panelBienSo.NapAnhThuNho(kqBienSo);

                                this.Invoke((MethodInvoker)delegate
                                {
                                    if (DungChung.configs.thoiGianHienCanhBaoPopup > 0 && DungChung.configs.phatAmThanh) /*Phát âm thanh cảnh báo*/
                                    {
                                        if (this.WindowState != FormWindowState.Minimized)
                                        {
                                            this.Show();
                                        }
                                        Task.Run(() => DungChung.configs.PlaySoundFile(Application.StartupPath + "\\sound\\redalert.wav"));
                                    }

                                    if (DungChung.configs.thoiGianHienCanhBaoPopup > 0 && DungChung.configs.hienThiPopup) /*Hiển thị popup cảnh báo*/
                                    {
                                        // Popup phải tạo/hiển thị trên luồng giao diện (tránh lỗi cross-thread).
                                        // Dùng BeginInvoke để ShowDialog (modal) không chặn luồng xử lý biển số.
                                        this.BeginInvoke((MethodInvoker)delegate
                                        {
                                            try
                                            {
                                                if (frmThongTinBienSo == null || frmThongTinBienSo.IsDisposed)
                                                {
                                                    // Nếu form chưa được tạo hoặc đã bị dispose, tạo form mới
                                                    frmThongTinBienSo = new ThongTinBienSo
                                                    {
                                                        ObjectBS = kqBienSo,
                                                        CountDemNguoc = DungChung.configs.thoiGianHienCanhBaoPopup
                                                    };
                                                    frmThongTinBienSo.ShowDialog(this);
                                                }
                                                else
                                                {
                                                    // Nếu form đã tồn tại, chỉ cập nhật thông tin
                                                    frmThongTinBienSo.ObjectBS = kqBienSo;
                                                    frmThongTinBienSo.CountDemNguoc = DungChung.configs.thoiGianHienCanhBaoPopup;
                                                    frmThongTinBienSo.BringToFront(); // Đưa form ra trước nếu đang bị che
                                                }
                                            }
                                            catch (Exception exPopup)
                                            {
                                                Configuration.logger.Error("Popup biển số error: " + exPopup.ToString());
                                            }
                                        });
                                    }

                                    panelBienSo ucBienSoXeCanhBao = new panelBienSo();
                                    ucBienSoXeCanhBao.GanDuLieu(kqBienSo, anhThe);

                                    ThemTheLenDau(flpDSTrungKhop, ucBienSoXeCanhBao, DungChung.configs.soKMCanhBaoHienThi);
                                });
                                GuiMQTTEventBS(kqBienSo);
                            }
                            else if (kqBienSo.IsDungDinhDangBS)
                            {
                                Bitmap anhThe = panelBienSo.NapAnhThuNho(kqBienSo);
                                this.Invoke((MethodInvoker)delegate
                                {
                                    //hiển thị panel danh sách khuôn mặt
                                    panelBienSo ucBienSoLienTuc = new panelBienSo();
                                    ucBienSoLienTuc.GanDuLieu(kqBienSo, anhThe);

                                    ThemTheLenDau(flpDSBienSo, ucBienSoLienTuc, DungChung.configs.soKMXuLyHienThi);
                                });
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
                Configuration.logger.Error("HienThiBSLenGiaoDien error: " + ex.ToString());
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
                Configuration.logger.Error(ex.ToString());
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

                LogInfo_Debug("SendANPREventToViewPro.....");
                LogInfo_Debug("aNPRObject.ownerImagePath : " + aNPRObject.ownerImagePath);
                LogInfo_Debug("aNPRObject.vehicleImagePath : " + aNPRObject.vehicleImagePath);

                if (response.ResponseStatus != RestSharp.ResponseStatus.Completed)
                {
                    Configuration.logger.Warning("Không gửi được biển số sang " + reportServerIP + ":" + reportServerPort + ": " + response.ErrorMessage);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                DungChung.configs.LogError(ex);
                return false;
            }
        }

        #endregion
    }
}
