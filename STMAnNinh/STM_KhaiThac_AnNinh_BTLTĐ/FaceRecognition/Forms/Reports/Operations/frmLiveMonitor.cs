using Nest;
using Newtonsoft.Json;
using SilverSea.Video.Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Models.Results;
using STM_KhaiThac_AnNinh.Controls.Panels;
using STM_KhaiThac_AnNinh.Core.Live;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Logging;

namespace STM_KhaiThac_AnNinh.Forms.Reports.Operations

{


    public partial class frmLiveMonitor : Form
    {
        // hàng đợi cảnh báo riêng của cửa sổ này: nhận suốt lúc cửa sổ mở, kể cả khi màn chính đang ở màn khác
        readonly LiveEventSubscriber live = LiveEventHub.Subscribe();

        public frmLiveMonitor()
        {
            InitializeComponent();
            Lang.Apply(this);
            Disposed += (s, e) => live.Dispose();
        }


        private void frmBaoCaoCapNhat_Load(object sender, EventArgs e)
        {
            cbxLoaiHienThi.SelectedIndex = 0;

            // nạp 20 cảnh báo gần nhất: tạm ngừng layout để chỉ sắp xếp lại một lần
            flpKMCanhBao.SuspendLayout();
            flpBSCanhBao.SuspendLayout();
            try
            {
                LoadCanhBaoKhuonMat();

                DateTime dateFrom_ = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
                Int64 countBS_CanhBao = 0;
                LoadCanhBaoBienSo(dateFrom_, ref countBS_CanhBao);
            }
            finally
            {
                flpBSCanhBao.ResumeLayout(true);
                flpKMCanhBao.ResumeLayout(true);
            }

            timer1.Start();
            timer2.Start();
        }

        public void LoadCanhBaoKhuonMat()
        {
            try
            {
                string tenBang = "tblEvent_" + DateTime.Now.ToString("yyyy_MM");
                DateTime dateFrom_ = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);



                DataTable dt = AppState.configs.Repo.Reports.LatestMatchedFaces(dateFrom_, 20);
                if (dt != null && dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dtr = dt.Rows[i];

                        KetQuaObjectAI chiTietKhuonMat = new KetQuaObjectAI();

                        chiTietKhuonMat.LoaiBaoCao = "khuon_mat";
                        chiTietKhuonMat.IndexCam = Convert.ToInt32(dtr["indexCamera"].ToString());
                        chiTietKhuonMat.TenCam = dtr["TenCam"].ToString();

                        chiTietKhuonMat.EventDateTime = Convert.ToDateTime(dtr["EventDateTime"].ToString());
                        chiTietKhuonMat.IsDoiChieuOK = Convert.ToBoolean(dtr["IsDoiChieuThanhCong"].ToString());
                        chiTietKhuonMat.IdEvent = Convert.ToInt64(dtr["ID"].ToString());

                        chiTietKhuonMat.TenDoiTuong = dtr["TenNhanVien"].ToString();
                        chiTietKhuonMat.IdDoiTuong = Convert.ToInt32(dtr["IDNhanVien"].ToString());

                        chiTietKhuonMat.PhongBan = dtr["PhongBan"].ToString();
                        chiTietKhuonMat.ChucVu = dtr["ChucVu"].ToString();

                        chiTietKhuonMat.NamSinh = dtr["NamSinh"].ToString();
                        chiTietKhuonMat.VuViec = dtr["VuViec"].ToString();
                        chiTietKhuonMat.BietDanh = dtr["BietDanh"].ToString();
                        chiTietKhuonMat.DoViCanCanhBao = dtr["DonViCanCanhBao"].ToString();
                        chiTietKhuonMat.DiaChi = dtr["DiaChi"].ToString(); ; ;
                        chiTietKhuonMat.Nhom = "";
                        chiTietKhuonMat.GhiChu = dtr["GhiChu"].ToString(); ;

                        chiTietKhuonMat.FileAnhTrungKhop = dtr["FileAnhTrungKhop"].ToString();
                        chiTietKhuonMat.FileAnh = dtr["FileAnh"].ToString();

                        chiTietKhuonMat.PathImageAIObj = dtr["FileAnh"].ToString();
                        chiTietKhuonMat.PathImageToanCanh = dtr["FileAnhGoc"].ToString();
                        chiTietKhuonMat.PathImageToanCanhVeHinh = dtr["FileAnh"].ToString() + ".VeHinhKM.jpg";
                        //080915_674_Cam2_View100ID_94_94_1BBAI.jpg0.jpgKM.jpg
                        //080915_674_Cam2_View100ID_94_94_1BBAI.jpg1.jpgDacDiemAI
                        chiTietKhuonMat.PathAIDacTinhKM = dtr["FileAnh"].ToString().Replace("KM.jpg", "DacDiemAI");



                        chiTietKhuonMat.FileAnhTrungKhop = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnhTrungKhop"].ToString(), AppState.configs.ipMayCATP);

                        chiTietKhuonMat.FileAnh = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), dtr["IPMayXuLy"].ToString());
                        chiTietKhuonMat.PathImageAIObj = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), dtr["IPMayXuLy"].ToString());
                        chiTietKhuonMat.PathImageToanCanh = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnhGoc"].ToString(), dtr["IPMayXuLy"].ToString());
                        chiTietKhuonMat.PathImageToanCanhVeHinh = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString() + ".VeHinhKM.jpg", dtr["IPMayXuLy"].ToString());
                        chiTietKhuonMat.PathAIDacTinhKM = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString().Replace("KM.jpg", "DacDiemAI"), dtr["IPMayXuLy"].ToString());



                        chiTietKhuonMat.FaceRecX = Convert.ToInt32(dtr["FaceRecX"].ToString());
                        chiTietKhuonMat.FaceRecY = Convert.ToInt32(dtr["FaceRecY"].ToString());
                        chiTietKhuonMat.FaceRecWidth = Convert.ToInt32(dtr["FaceRecWidth"].ToString());
                        chiTietKhuonMat.FaceRecHeight = Convert.ToInt32(dtr["FaceRecHeight"].ToString());
                        chiTietKhuonMat.ListFaceRecs = dtr["ListRec"].ToString();

                        chiTietKhuonMat.MaKhongMoCua = dtr["MaKhongMoCua"].ToString();

                        if (dtr["IsMoCua"].ToString() != "")
                        {
                            chiTietKhuonMat.IsMoCua = Convert.ToBoolean(dtr["IsMoCua"].ToString());
                        }

                        chiTietKhuonMat.GioiTinh = dtr["GioiTinh"].ToString();
                        chiTietKhuonMat.Tuoi = Convert.ToInt32(dtr["Tuoi"].ToString());
                        chiTietKhuonMat.CamXuc = dtr["CamXuc"].ToString();
                        chiTietKhuonMat.KhauTrang = dtr["KhauTrang"].ToString();
                        chiTietKhuonMat.DeoKinh = dtr["DeoKinh"].ToString();
                        chiTietKhuonMat.RauRia = dtr["RauRia"].ToString();

                        chiTietKhuonMat.IpMayXuLy = dtr["IPMayXuLy"].ToString();

                        chiTietKhuonMat.RecBienSo = new Rectangle(chiTietKhuonMat.FaceRecX, chiTietKhuonMat.FaceRecY, chiTietKhuonMat.FaceRecWidth, chiTietKhuonMat.FaceRecHeight);
                        chiTietKhuonMat.KinhDo = dtr["KinhDo"].ToString();
                        chiTietKhuonMat.ViDo = dtr["ViDo"].ToString();

                        panelKhuonMat2Anh faceInfoPanel = new panelKhuonMat2Anh();
                        faceInfoPanel.ObjectKM = chiTietKhuonMat;
                        faceInfoPanel.Tag = i;
                        flpKMCanhBao.Controls.Add(faceInfoPanel);

                        flpKMCanhBao.SafeInvoke(d => d.Controls.SetChildIndex(faceInfoPanel, 0));


                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong LoadCanhBaoKhuonMat", ex);
            }
        }

        public void LoadCanhBaoBienSo(DateTime dateFrom_, ref Int64 countBS_CanhBao)
        {
            try
            {
                List<KetQuaObjectAI> items = PlateAlertLoader.Load(dateFrom_, 20);
                countBS_CanhBao = items.Count;
                foreach (KetQuaObjectAI item in items)
                {
                    panelBienSo ucBienSoCB = new panelBienSo();
                    ucBienSoCB.ObjectBS = item;

                    flpBSCanhBao.Controls.Add(ucBienSoCB);
                    flpBSCanhBao.SafeInvoke(d => d.Controls.SetChildIndex(ucBienSoCB, 0));
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong LoadCanhBaoBienSo", ex);
            }
        }

        private void cbxLoaiHienThi_SelectedIndexChanged(object sender, EventArgs e)
        {
            DatLaiLayoutGiaoDien();
        }

        private void DatLaiLayoutGiaoDien()
        {
            try
            {
                TableLayoutColumnStyleCollection styles1 = tableLayoutPanelTong.ColumnStyles;
                ColumnStyle styleKhuonMat = styles1[0];
                //camera
                styleKhuonMat.Width = 37;
                ColumnStyle styleBienSo = styles1[1];
                //bienso
                styleBienSo.Width = 37;
                ColumnStyle styleAnNinh = styles1[2];
                //bienso
                styleAnNinh.Width = 26;
                if (cbxLoaiHienThi.SelectedIndex == 0)
                {
                    //km + an
                    styleKhuonMat.Width = 37;
                    styleBienSo.Width = 37;
                    styleAnNinh.Width = 26;

                    live.ReceiveFaces = true;
                    live.ReceivePlates = true;
                    live.ReceiveSecurity = true;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 1)
                {
                    //km + bs
                    styleKhuonMat.Width = 50;
                    styleBienSo.Width = 50;
                    styleAnNinh.Width = 0;

                    live.ReceiveFaces = true;
                    live.ReceivePlates = true;
                    live.ReceiveSecurity = false;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 2)
                {
                    //km + an
                    styleKhuonMat.Width = 50;
                    styleBienSo.Width = 0;
                    styleAnNinh.Width = 50;
                    live.ReceiveFaces = true;
                    live.ReceivePlates = false;
                    live.ReceiveSecurity = true;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 3)
                {
                    //bs + an
                    styleKhuonMat.Width = 0;
                    styleBienSo.Width = 50;
                    styleAnNinh.Width = 50;
                    live.ReceiveFaces = false;
                    live.ReceivePlates = true;
                    live.ReceiveSecurity = true;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 4)
                {
                    styleKhuonMat.Width = 100;
                    styleBienSo.Width = 0;
                    styleAnNinh.Width = 0;
                    live.ReceiveFaces = true;
                    live.ReceivePlates = false;
                    live.ReceiveSecurity = false;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 5)
                {
                    styleKhuonMat.Width = 0;
                    styleBienSo.Width = 100;
                    styleAnNinh.Width = 0;
                    live.ReceiveFaces = false;
                    live.ReceivePlates = true;
                    live.ReceiveSecurity = false;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 6)
                {
                    styleKhuonMat.Width = 0;
                    styleBienSo.Width = 0;
                    styleAnNinh.Width = 100;
                    live.ReceiveFaces = false;
                    live.ReceivePlates = false;
                    live.ReceiveSecurity = true;
                }

            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong DatLaiLayoutGiaoDien", ex);
            }

        }

        // Ba worker dưới đây: đọc hàng đợi + parse JSON + đổi đường dẫn ảnh ở luồng nền,
        // luồng giao diện chỉ thêm/cập nhật panel theo lô (xem LiveEventFeed).

        private void HienThiKMWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                if (worker.CancellationPending) return;

                List<KetQuaObjectAI> items = LiveEventFeed.ReadBatch(live.Faces, km =>
                {
                    km.FileAnh = AppState.configs.ConvertPathImageToNetworkLink(km.FileAnh, km.IpMayXuLy);
                    km.FileAnhTrungKhop = AppState.configs.ConvertPathImageToNetworkLink(km.FileAnhTrungKhop, AppState.configs.ipMayCATP);
                    km.PathImageAIObj = AppState.configs.ConvertPathImageToNetworkLink(km.PathImageAIObj, km.IpMayXuLy);
                    km.PathImageToanCanh = AppState.configs.ConvertPathImageToNetworkLink(km.PathImageToanCanh, km.IpMayXuLy);
                    km.PathImageToanCanhVeHinh = AppState.configs.ConvertPathImageToNetworkLink(km.PathImageToanCanhVeHinh, km.IpMayXuLy);
                    km.PathAIDacTinhKM = AppState.configs.ConvertPathImageToNetworkLink(km.PathAIDacTinhKM, km.IpMayXuLy);
                    return true;
                });

                LiveEventFeed.ApplyOnUi(this, new[] { flpKMCanhBao, flpKhuonMat }, items, (km, after) => HienThiKhuonMat(km));
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong HienThiKMWorker_DoWork", ex);
            }
        }

        private void HienThiKhuonMat(KetQuaObjectAI mqtt_WebBaoCao_KM)
        {
            if (mqtt_WebBaoCao_KM.IsThemMoiXuLy)
            {
                if (mqtt_WebBaoCao_KM.IsDoiChieuOK)
                {
                    panelKhuonMat2Anh faceInfo = new panelKhuonMat2Anh();
                    faceInfo.MaUID = mqtt_WebBaoCao_KM.MaUID;
                    faceInfo.ObjectKM = mqtt_WebBaoCao_KM;
                    LiveEventFeed.AddOnTop(flpKMCanhBao, faceInfo, 20);
                }
                else
                {
                    panelKhuonMat1Anh faceInfo = new panelKhuonMat1Anh();
                    faceInfo.MaUID = mqtt_WebBaoCao_KM.MaUID;
                    faceInfo.ObjectKM = mqtt_WebBaoCao_KM;
                    LiveEventFeed.AddOnTop(flpKhuonMat, faceInfo, AppState.configs.soKhuonMatPhanTrang);
                }
            }
            else
            {
                // cập nhật vào panel đã có cùng MaUID
                if (mqtt_WebBaoCao_KM.IsDoiChieuOK)
                {
                    foreach (Control controlKM in flpKMCanhBao.Controls)
                    {
                        panelKhuonMat2Anh faceKMControl = controlKM as panelKhuonMat2Anh;
                        if (faceKMControl != null && faceKMControl.MaUID == mqtt_WebBaoCao_KM.MaUID)
                        {
                            faceKMControl.ObjectKM = mqtt_WebBaoCao_KM;
                            break;
                        }
                    }
                }
                else
                {
                    foreach (Control controlKM in flpKhuonMat.Controls)
                    {
                        panelKhuonMat1Anh faceKMControl = controlKM as panelKhuonMat1Anh;
                        if (faceKMControl != null && faceKMControl.MaUID == mqtt_WebBaoCao_KM.MaUID)
                        {
                            faceKMControl.ObjectKM = mqtt_WebBaoCao_KM;
                            break;
                        }
                    }
                }
            }
        }

        private void HienThiBSWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                if (worker.CancellationPending) return;

                List<KetQuaObjectAI> items = LiveEventFeed.ReadBatch(live.Plates, bs =>
                {
                    bs.PathImageAIObj = AppState.configs.ConvertPathImageToNetworkLink(bs.PathImageAIObj, bs.IpMayXuLy);
                    bs.PathImagePhuongTien = AppState.configs.ConvertPathImageToNetworkLink(bs.PathImagePhuongTien, bs.IpMayXuLy);
                    bs.PathImageToanCanh = AppState.configs.ConvertPathImageToNetworkLink(bs.PathImageToanCanh, bs.IpMayXuLy);
                    bs.PathImageToanCanhVeHinh = AppState.configs.ConvertPathImageToNetworkLink(bs.PathImageToanCanhVeHinh, bs.IpMayXuLy);
                    return true;
                });

                LiveEventFeed.ApplyOnUi(this, new[] { flpBSCanhBao, flpBienSo }, items, (bs, after) =>
                {
                    panelBienSo ucBienSo = new panelBienSo();
                    ucBienSo.ObjectBS = bs;
                    if (bs.IsDoiChieuOK)
                        LiveEventFeed.AddOnTop(flpBSCanhBao, ucBienSo, 20);
                    else
                        LiveEventFeed.AddOnTop(flpBienSo, ucBienSo, AppState.configs.soKhuonMatPhanTrang);
                });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong HienThiBSWorker_DoWork", ex);
            }
        }

        private void HienThiANWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                if (worker.CancellationPending) return;

                List<KetQuaObjectAI> items = LiveEventFeed.ReadBatch(live.Security, an =>
                {
                    an.PathImageAIObj = AppState.configs.ConvertPathImageToNetworkLink(an.PathImageAIObj, an.IpMayXuLy);
                    an.PathImageToanCanh = AppState.configs.ConvertPathImageToNetworkLink(an.PathImageToanCanh, an.IpMayXuLy);
                    an.PathImageToanCanhVeHinh = AppState.configs.ConvertPathImageToNetworkLink(an.PathImageToanCanhVeHinh, an.IpMayXuLy);
                    return true;
                });

                LiveEventFeed.ApplyOnUi(this, new[] { flpANCanhBao }, items, (an, after) =>
                {
                    panelAnNinh ucAnNinh = new panelAnNinh();
                    ucAnNinh.ObjectAN = an;
                    LiveEventFeed.AddOnTop(flpANCanhBao, ucAnNinh, AppState.configs.soKhuonMatPhanTrang);
                });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong HienThiANWorker_DoWork", ex);
            }
        }

        private void HienThiCamWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                if (!worker.CancellationPending)
                {
                    // chỉ giải mã khung hình mới nhất, bỏ các khung cũ; giải mã ở luồng nền, luồng giao diện chỉ gán ảnh
                    string data = live.CameraFrames.DequeueLatest();
                    if (data == null) return;
                    Image img = Base64ToImage(data);
                    if (IsDisposed || !IsHandleCreated) { img.Dispose(); return; }
                    this.Invoke((MethodInvoker)delegate
                    {
                        Image old = pictureBox1.Image;
                        pictureBox1.Image = img;
                        if (old != null) old.Dispose();
                    });
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong HienThiCamWorker_DoWork", ex);
            }
        }

        public Image Base64ToImage(string base64String)
        {
            // Convert base 64 string to byte[]
            byte[] imageBytes = Convert.FromBase64String(base64String);
            // Convert byte[] to Image
            // giải mã hết vào Bitmap mới để ảnh không phụ thuộc stream đã đóng
            using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
            using (Image image = Image.FromStream(ms, true))
            {
                return new Bitmap(image);
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (!HienThiBSWorker.IsBusy)
                    HienThiBSWorker.RunWorkerAsync();
                if (!HienThiKMWorker.IsBusy)
                    HienThiKMWorker.RunWorkerAsync();
                if (!HienThiANWorker.IsBusy)
                    HienThiANWorker.RunWorkerAsync();


                #region kiểm tra loại bỏ các object Cảnh báo đã xử lý

                if (AppState.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN > 0)
                {
                    switch (AppState.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN)
                    {
                        case 1://khuon mat
                            if (AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet == "KhuonMatCanhBao")
                            {
                                foreach (Control control in flpKMCanhBao.Controls)
                                {
                                    if (control is panelKhuonMat2Anh)
                                    {
                                        if (((panelKhuonMat2Anh)control).ObjectKM.IdEvent == AppState.configs.thongTinObjectKhongHienThi.idEvent)
                                        {
                                            flpKMCanhBao.Controls.RemoveAndDispose(control);
                                            break;
                                        }
                                    }
                                }
                            }
                            else if (AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet == "KhuonMat")
                            {
                                foreach (Control control in flpKhuonMat.Controls)
                                {
                                    if (control is panelKhuonMat1Anh)
                                    {
                                        if (((panelKhuonMat1Anh)control).ObjectKM.IdEvent == AppState.configs.thongTinObjectKhongHienThi.idEvent)
                                        {
                                            flpKhuonMat.Controls.RemoveAndDispose(control);
                                            break;
                                        }
                                    }
                                }
                            }
                            break;
                        case 2://bien so
                            if (AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet == "BienSoCanhBao")
                            {
                                foreach (Control control in flpBSCanhBao.Controls)
                                {
                                    if (control is panelKhuonMat1Anh)
                                    {
                                    }
                                }
                            }
                            else if (AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet == "BienSo")
                            {
                            }
                            break;
                        case 3://an ninh


                            break;
                    }

                    AppState.configs.thongTinObjectKhongHienThi = new ThongTinObjectKhongHienThi();
                }
                #endregion
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong timer1_Tick", ex);
            }
        }


        private void timer2_Tick(object sender, EventArgs e)
        {
            if (!HienThiCamWorker.IsBusy)
                HienThiCamWorker.RunWorkerAsync();
        }

        private void frmBCCapNhat_FormClosing(object sender, FormClosingEventArgs e)
        {
            HienThiKMWorker.CancelAsync();
            HienThiBSWorker.CancelAsync();
            HienThiANWorker.CancelAsync();
        }


    }

}
