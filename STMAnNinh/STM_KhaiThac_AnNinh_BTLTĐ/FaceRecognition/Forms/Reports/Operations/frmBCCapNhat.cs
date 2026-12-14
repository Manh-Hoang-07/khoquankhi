using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using SilverSea.Video.Tools;
using System.Globalization;
using Nest;
using Newtonsoft.Json;
using System.Collections;
using static OfficeOpenXml.FormulaParsing.EpplusExcelDataProvider;
using static Org.BouncyCastle.Math.EC.ECCurve;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Models.Results;
using STM_KhaiThac_AnNinh.Controls.Panels;
using STM_KhaiThac_AnNinh.Core.Live;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Forms.Records.Details;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Logging;

namespace STM_KhaiThac_AnNinh.Forms.Reports.Operations
{
    public partial class frmBCCapNhat : Form
    {
        // hàng đợi cảnh báo riêng của màn này (không giành sự kiện với cửa sổ giám sát).
        // Chỉ nhận khi màn đang hiện: chuyển sang màn khác thì bỏ sự kiện như trước, không dồn lại.
        readonly LiveEventSubscriber live = LiveEventHub.Subscribe();

        public frmBCCapNhat()
        {
            InitializeComponent();
            Lang.Apply(this);
            live.ReceiveCameraFrames = false;   // màn này không hiển thị khung hình camera
            VisibleChanged += (s, e) => live.Active = Visible && !IsDisposed;
            Disposed += (s, e) => live.Dispose();
        }

       
        private void frmBaoCaoCapNhat_Load(object sender, EventArgs e)
        {
            // Ẩn các lựa chọn có chứa nhóm báo cáo đang tắt trong features.json (thứ tự theo item gốc của combo)
            const TinhNangBaoCao KM = TinhNangBaoCao.KhuonMat, BS = TinhNangBaoCao.BienSo, AN = TinhNangBaoCao.AnNinh;
            StaticPool.LocComboTheoTinhNang(cbxLoaiHienThi, new[] { KM | BS | AN, KM | BS, KM | AN, BS | AN, KM, BS, AN });
            cbxLoaiHienThi.SelectedIndex = 5; // mặc định "Biển số"; nếu đang bị ẩn thì tự chọn mục hiển thị đầu tiên

            DateTime dateFrom_ = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
            Int64 countBS_CanhBao = 0;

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
                if(dt != null && dt.Rows.Count > 0)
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
                        chiTietKhuonMat.DiaChi = dtr["DiaChi"].ToString(); ;
                        chiTietKhuonMat.Nhom = "";
                        chiTietKhuonMat.GhiChu = dtr["GhiChu"].ToString();

                        //080915_674_Cam2_View100ID_94_94_1BBAI.jpg0.jpgKM.jpg
                        //080915_674_Cam2_View100ID_94_94_1BBAI.jpg1.jpgDacDiemAI

                        if (AppState.configs.localReport)
                        {
                            chiTietKhuonMat.FileAnhTrungKhop = dtr["FileAnhTrungKhop"].ToString();
                            chiTietKhuonMat.FileAnh = dtr["FileAnh"].ToString();

                            chiTietKhuonMat.PathImageAIObj = dtr["FileAnh"].ToString();
                            chiTietKhuonMat.PathImageToanCanh = dtr["FileAnhGoc"].ToString();
                            chiTietKhuonMat.PathImageToanCanhVeHinh = dtr["FileAnh"].ToString() + ".VeHinhKM.jpg";
                            chiTietKhuonMat.PathAIDacTinhKM = dtr["FileAnh"].ToString().Replace("KM.jpg", "DacDiemAI");
                        }
                        else
                        {
                            chiTietKhuonMat.FileAnhTrungKhop = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnhTrungKhop"].ToString(), AppState.configs.ipMayCATP);

                            chiTietKhuonMat.FileAnh = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), dtr["IPMayXuLy"].ToString());
                            chiTietKhuonMat.PathImageAIObj = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), dtr["IPMayXuLy"].ToString());
                            chiTietKhuonMat.PathImageToanCanh = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnhGoc"].ToString(), dtr["IPMayXuLy"].ToString());
                            chiTietKhuonMat.PathImageToanCanhVeHinh = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString() + ".VeHinhKM.jpg", dtr["IPMayXuLy"].ToString());
                            chiTietKhuonMat.PathAIDacTinhKM = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString().Replace("KM.jpg", "DacDiemAI"), dtr["IPMayXuLy"].ToString());

                        }

                       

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
                string tenBang = "tbleventbs_" + dateFrom_.ToString("yyyy_MM");

                ISearchResponse<BienSoLuuES> response = null;

                response = AppState.configs.clientES.Search<BienSoLuuES>(s => s
                .Index(tenBang) //or specify index via settings.DefaultIndex("mytweetindex");
                .TrackTotalHits(true)
                .From(0)
                .Size(20)
                .Query(q => q
                    .Bool(b => b
                        .Must(mu => mu.Match(m => m.Field(f => f.IsDoiChieuThanhCong).Query("true"))
                            )//endMust
                        )//endBool
                    )//endQuery
                .Sort(srt => srt.Descending(p => p.EventDateTime))
                );
         
                if (response.IsValid && response.Total > 0)
                {
                    countBS_CanhBao = response.Total;
                    int stt = 0;
                    foreach (IHit<BienSoLuuES> item in response.Hits)
                    {
                        stt++;

                        KetQuaObjectAI chiTietBienSo = new KetQuaObjectAI();

                        chiTietBienSo.IndexCam = item.Source.CamID;
                        chiTietBienSo.TenCam = item.Source.ViTri;
                        chiTietBienSo.KinhDo = item.Source.KinhDo.ToString();
                        chiTietBienSo.ViDo = item.Source.ViDo.ToString();
                        chiTietBienSo.idElasticBienSo = item.Id;
                        chiTietBienSo.BienSo = item.Source.PlateNumber;
                        chiTietBienSo.EventDateTime = item.Source.EventDateTime;
                        chiTietBienSo.IsDoiChieuOK = item.Source.IsDoiChieuThanhCong;
                        chiTietBienSo.TenDoiTuong = item.Source.PlateNumber;
                        if (item.Source.HoTenDoiTuong != "")
                        {
                            chiTietBienSo.TenDoiTuong = item.Source.HoTenDoiTuong;
                        }

                        chiTietBienSo.FileAnhTrungKhop = "";
                        chiTietBienSo.IdDoiTuong = item.Source.IDDoiTuong;
                        chiTietBienSo.FileAnh = "";


                        if (AppState.configs.localReport)
                        {
                            chiTietBienSo.PathImageAIObj = item.Source.PathImageBienSo;
                            chiTietBienSo.PathImagePhuongTien = item.Source.PathImagePhuongTien;
                            chiTietBienSo.PathImageToanCanh = item.Source.PathImageToanCanh;
                            chiTietBienSo.PathImageToanCanhVeHinh = item.Source.PathImageToanCanhVeHinh;
                        }
                        else
                        {
                            chiTietBienSo.PathImageAIObj = AppState.configs.ConvertPathImageToNetworkLink(item.Source.PathImageBienSo, item.Source.IPMay);
                            chiTietBienSo.PathImagePhuongTien = AppState.configs.ConvertPathImageToNetworkLink(item.Source.PathImagePhuongTien, item.Source.IPMay);
                            chiTietBienSo.PathImageToanCanh = AppState.configs.ConvertPathImageToNetworkLink(item.Source.PathImageToanCanh, item.Source.IPMay);
                            chiTietBienSo.PathImageToanCanhVeHinh = AppState.configs.ConvertPathImageToNetworkLink(item.Source.PathImageToanCanhVeHinh, item.Source.IPMay);
                        }


                        chiTietBienSo.MauBien = item.Source.MauBien;
                        chiTietBienSo.MauXe = item.Source.MauXe;
                        chiTietBienSo.LoaiXe = item.Source.VehicleType;

                        chiTietBienSo.IsMoCua = false;// kiểm tra đối tượng không có trong danh sách cảnh báo theo nhóm
                        chiTietBienSo.DonViTruyTim = item.Source.DonVi;
                        chiTietBienSo.GhiChuBienSoDen = item.Source.GhiChuDoiTuong;

                        if (item.Source.RecPhuongTien.Length > 6 && item.Source.RecPhuongTien.Contains(";"))
                        {
                            string[] recLoaiXe_split = item.Source.RecPhuongTien.Split(';');
                            int rec_x = 0; int rec_y = 0; int rec_w = 0; int rec_h = 0;
                            int.TryParse(recLoaiXe_split[0], out rec_x);
                            int.TryParse(recLoaiXe_split[1], out rec_y);
                            int.TryParse(recLoaiXe_split[2], out rec_w);
                            int.TryParse(recLoaiXe_split[3], out rec_h);
                            chiTietBienSo.RecPhuongTien = new Rectangle(rec_x, rec_y, rec_w, rec_h);

                        }

                        panelBienSo ucBienSoCB = new panelBienSo();
                        ucBienSoCB.ObjectBS = chiTietBienSo;

                        flpBSCanhBao.Controls.Add(ucBienSoCB);
                        flpBSCanhBao.SafeInvoke(d => d.Controls.SetChildIndex(ucBienSoCB, 0));
                    }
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
                else if(cbxLoaiHienThi.SelectedIndex == 1)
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

                if (!StaticPool.isCoKhuonMat)
                {
                    styleKhuonMat.Width = 0;
                    live.ReceiveFaces = false;
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong DatLaiLayoutGiaoDien", ex);
            }

        }

        // Ba worker dưới đây: đọc hàng đợi + parse JSON + đổi đường dẫn ảnh ở luồng nền,
        // luồng giao diện chỉ thêm/cập nhật panel theo lô (xem LiveEventFeed).
        // Popup và âm thanh cảnh báo chạy sau khi cả lô đã hiển thị xong (danh sách after).

        private void HienThiKMWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                if (worker.CancellationPending) return;

                List<KetQuaObjectAI> items = LiveEventFeed.ReadBatch(live.Faces, km =>
                {
                    if (!AppState.configs.localReport)
                    {
                        km.FileAnh = AppState.configs.ConvertPathImageToNetworkLink(km.FileAnh, km.IpMayXuLy);
                        km.FileAnhTrungKhop = AppState.configs.ConvertPathImageToNetworkLink(km.FileAnhTrungKhop, AppState.configs.ipMayCATP);
                        km.PathImageAIObj = AppState.configs.ConvertPathImageToNetworkLink(km.PathImageAIObj, km.IpMayXuLy);
                        km.PathImageToanCanh = AppState.configs.ConvertPathImageToNetworkLink(km.PathImageToanCanh, km.IpMayXuLy);
                        km.PathImageToanCanhVeHinh = AppState.configs.ConvertPathImageToNetworkLink(km.PathImageToanCanhVeHinh, km.IpMayXuLy);
                        km.PathAIDacTinhKM = AppState.configs.ConvertPathImageToNetworkLink(km.PathAIDacTinhKM, km.IpMayXuLy);
                    }
                    return true;
                });

                LiveEventFeed.ApplyOnUi(this, new[] { flpKMCanhBao, flpKhuonMat }, items, HienThiKhuonMat);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong HienThiKMWorker_DoWork", ex);
            }
        }

        private void HienThiKhuonMat(KetQuaObjectAI mqtt_WebBaoCao_KM, List<Action> after)
        {
            if (mqtt_WebBaoCao_KM.IsThemMoiXuLy)
            {
                if (mqtt_WebBaoCao_KM.IsDoiChieuOK)
                {
                    panelKhuonMat2Anh faceInfo = new panelKhuonMat2Anh();
                    faceInfo.MaUID = mqtt_WebBaoCao_KM.MaUID;
                    faceInfo.ObjectKM = mqtt_WebBaoCao_KM;
                    LiveEventFeed.AddOnTop(flpKMCanhBao, faceInfo, 20);

                    if (AppState.configs.thoiGianHienCanhBaoPopup > 0)
                    {
                        after.Add(CanhBaoAmThanh);
                        after.Add(() =>
                        {
                            ThongTinKhuonMatGiong frm = new ThongTinKhuonMatGiong();
                            frm.ObjectKM = mqtt_WebBaoCao_KM;
                            frm.CountDemNguoc = AppState.configs.thoiGianHienCanhBaoPopup;
                            frm.ShowDialog(this);
                        });
                    }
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

        /// <summary>Đưa form lên (nếu không thu nhỏ) và phát âm thanh cảnh báo ở luồng nền.</summary>
        private void CanhBaoAmThanh()
        {
            if (this.WindowState != FormWindowState.Minimized)
            {
                this.Show();
            }
            Task.Run(() => AppState.configs.PlaySoundFile(Application.StartupPath + "\\sound\\redalert.wav"));
        }

        private void HienThiBSWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                if (worker.CancellationPending) return;

                List<KetQuaObjectAI> items = LiveEventFeed.ReadBatch(live.Plates, bs =>
                {
                    if (!AppState.configs.localReport)
                    {
                        bs.PathImageAIObj = AppState.configs.ConvertPathImageToNetworkLink(bs.PathImageAIObj, bs.IpMayXuLy);
                        bs.PathImagePhuongTien = AppState.configs.ConvertPathImageToNetworkLink(bs.PathImagePhuongTien, bs.IpMayXuLy);
                        bs.PathImageToanCanh = AppState.configs.ConvertPathImageToNetworkLink(bs.PathImageToanCanh, bs.IpMayXuLy);
                        bs.PathImageToanCanhVeHinh = AppState.configs.ConvertPathImageToNetworkLink(bs.PathImageToanCanhVeHinh, bs.IpMayXuLy);
                    }
                    return true;
                });

                LiveEventFeed.ApplyOnUi(this, new[] { flpBSCanhBao, flpBienSo }, items, (bs, after) =>
                {
                    panelBienSo ucBienSo = new panelBienSo();
                    ucBienSo.ObjectBS = bs;
                    if (bs.IsDoiChieuOK)
                    {
                        LiveEventFeed.AddOnTop(flpBSCanhBao, ucBienSo, 20);
                        if (AppState.configs.thoiGianHienCanhBaoPopup > 0)
                            after.Add(CanhBaoAmThanh);
                    }
                    else
                    {
                        LiveEventFeed.AddOnTop(flpBienSo, ucBienSo, AppState.configs.soKhuonMatPhanTrang);
                    }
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
                    if (!StaticPool.CoHienLoaiAnNinh(an.LoaiBaoCao))
                        return false; // loại cảnh báo an ninh đang ẩn
                    if (!AppState.configs.localReport)
                    {
                        an.PathImageAIObj = AppState.configs.ConvertPathImageToNetworkLink(an.PathImageAIObj, an.IpMayXuLy);
                        an.PathImageToanCanh = AppState.configs.ConvertPathImageToNetworkLink(an.PathImageToanCanh, an.IpMayXuLy);
                        an.PathImageToanCanhVeHinh = AppState.configs.ConvertPathImageToNetworkLink(an.PathImageToanCanhVeHinh, an.IpMayXuLy);
                    }
                    return true;
                });

                LiveEventFeed.ApplyOnUi(this, new[] { flpANCanhBao }, items, (an, after) =>
                {
                    panelAnNinh ucAnNinh = new panelAnNinh();
                    ucAnNinh.ObjectAN = an;
                    LiveEventFeed.AddOnTop(flpANCanhBao, ucAnNinh, AppState.configs.soKhuonMatPhanTrang);
                    if (AppState.configs.thoiGianHienCanhBaoPopup > 0)
                        after.Add(CanhBaoAmThanh);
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
                    // form này không hiển thị khung hình camera: chỉ bỏ dữ liệu cho hàng đợi khỏi đầy,
                    // không giải mã (trước đây giải mã trên luồng giao diện rồi bỏ, không Dispose)
                    live.CameraFrames.Clear();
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
                                    if (control is panelBienSo)
                                    {
                                        if (((panelBienSo)control).ObjectBS.idElasticBienSo == AppState.configs.thongTinObjectKhongHienThi.idElasticBienSo)
                                        {
                                            flpBSCanhBao.Controls.RemoveAndDispose(control);
                                            break;
                                        }
                                    }
                                }
                            }
                            else if (AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet == "BienSo")
                            {
                                foreach (Control control in flpBienSo.Controls)
                                {
                                    if (control is panelBienSo)
                                    {
                                        if (((panelBienSo)control).ObjectBS.idElasticBienSo == AppState.configs.thongTinObjectKhongHienThi.idElasticBienSo)
                                        {
                                            flpBienSo.Controls.RemoveAndDispose(control);
                                            break;
                                        }
                                    }
                                }
                            }
                            break;
                        case 3://an ninh

                            foreach (Control control in flpANCanhBao.Controls)
                            {
                                if (control is FaceInfoPanel_AnNinh)
                                {
                                    if ((((FaceInfoPanel_AnNinh)control).IDEvent == AppState.configs.thongTinObjectKhongHienThi.idEvent) && (((FaceInfoPanel_AnNinh)control).tblTenBang == AppState.configs.thongTinObjectKhongHienThi.bangEvent))
                                    {
                                        flpANCanhBao.Controls.RemoveAndDispose(control);
                                        break;
                                    }
                                }
                            }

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
