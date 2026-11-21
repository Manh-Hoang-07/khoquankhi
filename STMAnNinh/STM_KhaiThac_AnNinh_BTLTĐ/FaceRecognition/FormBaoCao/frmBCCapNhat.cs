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

namespace STM_KhaiThac_AnNinh
{
    public partial class frmBCCapNhat : Form
    {
        public frmBCCapNhat()
        {
            InitializeComponent();


        }

       
        private void frmBaoCaoCapNhat_Load(object sender, EventArgs e)
        {
            // Khuôn mặt tắt: ẩn các lựa chọn có khuôn mặt (0: KM+BS+AN, 1: KM+BS, 2: KM+AN, 4: KM)
            if (!StaticPool.isCoKhuonMat)
                StaticPool.AnItemTheoChiSo(cbxLoaiHienThi, new[] { 0, 1, 2, 4 });
            cbxLoaiHienThi.SelectedIndex = 5;
            //LoadCanhBaoKhuonMat();

            DateTime dateFrom_ = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
            Int64 countBS_CanhBao = 0;
            //LoadCanhBaoBienSo(dateFrom_, ref countBS_CanhBao);
            //if(countBS_CanhBao == 0)
            //{
            //    LoadCanhBaoBienSo(dateFrom_.AddDays(-1), ref countBS_CanhBao);
            //}

            timer1.Start();
            timer2.Start();
        }

        public void LoadCanhBaoKhuonMat()
        {
            try
            {
                string tenBang = "tblEvent_" + DateTime.Now.ToString("yyyy_MM");
                DateTime dateFrom_ = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);



                DataTable dt = MainForm.configs.Repo.Reports.LatestMatchedFaces(dateFrom_, 20);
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

                        if (MainForm.configs.localReport)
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
                            //chiTietKhuonMat.FileAnhTrungKhop = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnhTrungKhop"].ToString(), dtr["IPMayXuLy"].ToString());
                            chiTietKhuonMat.FileAnhTrungKhop = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnhTrungKhop"].ToString(), MainForm.configs.ipMayCATP);

                            chiTietKhuonMat.FileAnh = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), dtr["IPMayXuLy"].ToString());
                            chiTietKhuonMat.PathImageAIObj = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), dtr["IPMayXuLy"].ToString());
                            chiTietKhuonMat.PathImageToanCanh = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnhGoc"].ToString(), dtr["IPMayXuLy"].ToString());
                            chiTietKhuonMat.PathImageToanCanhVeHinh = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString() + ".VeHinhKM.jpg", dtr["IPMayXuLy"].ToString());
                            chiTietKhuonMat.PathAIDacTinhKM = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString().Replace("KM.jpg", "DacDiemAI"), dtr["IPMayXuLy"].ToString());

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
                Configuration.logger.Error(ex.ToString());
            }
        }

        public void LoadCanhBaoBienSo(DateTime dateFrom_, ref Int64 countBS_CanhBao)
        {
            try
            {   
                string tenBang = "tbleventbs_" + dateFrom_.ToString("yyyy_MM");

                ISearchResponse<BienSoLuuES> response = null;

                response = MainForm.configs.clientES.Search<BienSoLuuES>(s => s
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


                        if (MainForm.configs.localReport)
                        {
                            chiTietBienSo.PathImageAIObj = item.Source.PathImageBienSo;
                            chiTietBienSo.PathImagePhuongTien = item.Source.PathImagePhuongTien;
                            chiTietBienSo.PathImageToanCanh = item.Source.PathImageToanCanh;
                            chiTietBienSo.PathImageToanCanhVeHinh = item.Source.PathImageToanCanhVeHinh;
                        }
                        else
                        {
                            chiTietBienSo.PathImageAIObj = MainForm.configs.ConvertPathImageToNetworkLink(item.Source.PathImageBienSo, item.Source.IPMay);
                            chiTietBienSo.PathImagePhuongTien = MainForm.configs.ConvertPathImageToNetworkLink(item.Source.PathImagePhuongTien, item.Source.IPMay);
                            chiTietBienSo.PathImageToanCanh = MainForm.configs.ConvertPathImageToNetworkLink(item.Source.PathImageToanCanh, item.Source.IPMay);
                            chiTietBienSo.PathImageToanCanhVeHinh = MainForm.configs.ConvertPathImageToNetworkLink(item.Source.PathImageToanCanhVeHinh, item.Source.IPMay);
                        }


                        chiTietBienSo.MauBien = item.Source.MauBien;
                        chiTietBienSo.MauXe = item.Source.MauXe;
                        chiTietBienSo.LoaiXe = item.Source.VehicleType;

                        //chiTietBienSo.chiTietJsonBienSoAI = item.Source.chiTietJsonBienSoAI;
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
                Configuration.logger.Error(ex.ToString());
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

                    MainForm.configs.isKhuonMatBCCapNhat = true;
                    MainForm.configs.isBienSoBCCapNhat = true;
                    MainForm.configs.isAnNinhBCCapNhat = true;
                }
                else if(cbxLoaiHienThi.SelectedIndex == 1)
                {
                    //km + bs
                    styleKhuonMat.Width = 50;
                    styleBienSo.Width = 50;
                    styleAnNinh.Width = 0;

                    MainForm.configs.isKhuonMatBCCapNhat = true;
                    MainForm.configs.isBienSoBCCapNhat = true;
                    MainForm.configs.isAnNinhBCCapNhat = false;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 2)
                {
                    //km + an
                    styleKhuonMat.Width = 50;
                    styleBienSo.Width = 0;
                    styleAnNinh.Width = 50;
                    MainForm.configs.isKhuonMatBCCapNhat = true;
                    MainForm.configs.isBienSoBCCapNhat = false;
                    MainForm.configs.isAnNinhBCCapNhat = true;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 3)
                {
                    //bs + an
                    styleKhuonMat.Width = 0;
                    styleBienSo.Width = 50;
                    styleAnNinh.Width = 50;
                    MainForm.configs.isKhuonMatBCCapNhat = false;
                    MainForm.configs.isBienSoBCCapNhat = true;
                    MainForm.configs.isAnNinhBCCapNhat = true;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 4)
                {
                    styleKhuonMat.Width = 100;
                    styleBienSo.Width = 0;
                    styleAnNinh.Width = 0;
                    MainForm.configs.isKhuonMatBCCapNhat = true;
                    MainForm.configs.isBienSoBCCapNhat = false;
                    MainForm.configs.isAnNinhBCCapNhat = false;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 5)
                {
                    styleKhuonMat.Width = 0;
                    styleBienSo.Width = 100;
                    styleAnNinh.Width = 0;
                    MainForm.configs.isKhuonMatBCCapNhat = false;
                    MainForm.configs.isBienSoBCCapNhat = true;
                    MainForm.configs.isAnNinhBCCapNhat = false;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 6)
                {
                    styleKhuonMat.Width = 0;
                    styleBienSo.Width = 0;
                    styleAnNinh.Width = 100;
                    MainForm.configs.isKhuonMatBCCapNhat = false;
                    MainForm.configs.isBienSoBCCapNhat = false;
                    MainForm.configs.isAnNinhBCCapNhat = true;
                }

                if (!StaticPool.isCoKhuonMat)
                {
                    styleKhuonMat.Width = 0;
                    MainForm.configs.isKhuonMatBCCapNhat = false;
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }

        }

        private void HienThiKMWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                this.Invoke((MethodInvoker)delegate
                {
                    while (MainForm.configs.listKhuonMatsBCCapNhat.Count > 0)
                    {
                        try
                        {
                            string data = (string)MainForm.configs.listKhuonMatsBCCapNhat.Dequeue();
                      
                            KetQuaObjectAI mqtt_WebBaoCao_KM = JsonConvert.DeserializeObject<KetQuaObjectAI>(data);


                            if (!MainForm.configs.localReport)
                            {
                                mqtt_WebBaoCao_KM.FileAnh = MainForm.configs.ConvertPathImageToNetworkLink(mqtt_WebBaoCao_KM.FileAnh, mqtt_WebBaoCao_KM.IpMayXuLy);
                                mqtt_WebBaoCao_KM.FileAnhTrungKhop = MainForm.configs.ConvertPathImageToNetworkLink(mqtt_WebBaoCao_KM.FileAnhTrungKhop, MainForm.configs.ipMayCATP);

                                mqtt_WebBaoCao_KM.PathImageAIObj = MainForm.configs.ConvertPathImageToNetworkLink(mqtt_WebBaoCao_KM.PathImageAIObj, mqtt_WebBaoCao_KM.IpMayXuLy);
                                mqtt_WebBaoCao_KM.PathImageToanCanh = MainForm.configs.ConvertPathImageToNetworkLink(mqtt_WebBaoCao_KM.PathImageToanCanh, mqtt_WebBaoCao_KM.IpMayXuLy);
                                mqtt_WebBaoCao_KM.PathImageToanCanhVeHinh = MainForm.configs.ConvertPathImageToNetworkLink(mqtt_WebBaoCao_KM.PathImageToanCanhVeHinh, mqtt_WebBaoCao_KM.IpMayXuLy);
                                mqtt_WebBaoCao_KM.PathAIDacTinhKM = MainForm.configs.ConvertPathImageToNetworkLink(mqtt_WebBaoCao_KM.PathAIDacTinhKM, mqtt_WebBaoCao_KM.IpMayXuLy);
                            }



                            if (mqtt_WebBaoCao_KM.IsThemMoiXuLy)
                            {
                                if (mqtt_WebBaoCao_KM.IsDoiChieuOK)
                                {
                                    panelKhuonMat2Anh faceInfo = new panelKhuonMat2Anh();
                                    faceInfo.MaUID = mqtt_WebBaoCao_KM.MaUID;
                                    faceInfo.ObjectKM = mqtt_WebBaoCao_KM;
                                    flpKMCanhBao.Controls.Add(faceInfo);

                                    flpKMCanhBao.SafeInvoke(d => d.Controls.SetChildIndex(faceInfo, 0));

                                    if (flpKMCanhBao.Controls.Count >= 20)
                                    {
                                        flpKMCanhBao.Controls.RemoveAt(flpKMCanhBao.Controls.Count - 1);
                                    }

                                    if (MainForm.configs.thoiGianHienCanhBaoPopup > 0) /*Phát âm thanh cảnh báo*/
                                    {
                                        if (this.WindowState != FormWindowState.Minimized)
                                        {
                                            this.Show();
                                        }
                                        Task.Run(() => MainForm.configs.PlaySoundFile(Application.StartupPath + "\\sound\\redalert.wav"));
                                    }
                                    //MessageBox.Show(configs.thoiGianHienCanhBaoPopup.ToString());
                                    //if (configs.thoiGianHienCanhBaoPopup > 0 && configs.isGomNhomDoiChieuGiong) /*Hiển thị popup cảnh báo*/
                                    if (MainForm.configs.thoiGianHienCanhBaoPopup > 0) /*Hiển thị popup cảnh báo*/
                                    {
                                        ThongTinKhuonMatGiong frm = new ThongTinKhuonMatGiong();
                                        //if (this.MaUID != "")
                                        //    frm.MaUID = this.MaUID;
                                        //else if (this.objectKM.MaUID != "")
                                        //    frm.MaUID = this.objectKM.MaUID;
                                        //frm.countLapLai = this.countLapLai;
                                        frm.ObjectKM = mqtt_WebBaoCao_KM;
                                        frm.CountDemNguoc = MainForm.configs.thoiGianHienCanhBaoPopup;

                                        frm.ShowDialog(this);
                                    }
                                }
                                else
                                {
                                    panelKhuonMat1Anh faceInfo = new panelKhuonMat1Anh();
                                    faceInfo.MaUID = mqtt_WebBaoCao_KM.MaUID;
                                    faceInfo.ObjectKM = mqtt_WebBaoCao_KM;
                                    flpKhuonMat.Controls.Add(faceInfo);
                                    flpKhuonMat.SafeInvoke(d => d.Controls.SetChildIndex(faceInfo, 0));
                                    if (flpKhuonMat.Controls.Count >= MainForm.configs.soKhuonMatPhanTrang)
                                    {
                                        flpKhuonMat.Controls.RemoveAt(flpKhuonMat.Controls.Count - 1);
                                    }
                                }
                            }
                            else
                            {
                                if (mqtt_WebBaoCao_KM.IsDoiChieuOK && flpKMCanhBao.Controls.Count > 0)
                                {
                                    foreach (Control controlKM in flpKMCanhBao.Controls)
                                    {
                                        //cap nhat vao control da co
                                        panelKhuonMat2Anh faceKMControl = (panelKhuonMat2Anh)controlKM;

                                        if (faceKMControl.MaUID == mqtt_WebBaoCao_KM.MaUID)
                                        {
                                            faceKMControl.ObjectKM = mqtt_WebBaoCao_KM;

                                            //faceKMControl.IDEvent = mqtt_WebBaoCao_KM.IDEvent;
                                            //faceKMControl.fileAnh = mqtt_WebBaoCao_KM.fileAnh;
                                            //faceKMControl.FileAnhTrungKhop = mqtt_WebBaoCao_KM.fileAnhTrungKhop + "KM.jpg";

                                            //faceKMControl.ThongTin = mqtt_WebBaoCao_KM.viTri + " - " + mqtt_WebBaoCao_KM.tenNhanVien + " - " + mqtt_WebBaoCao_KM.thoiGian;
                                            //faceKMControl.FaceDateTime = DateTime.ParseExact(mqtt_WebBaoCao_KM.thoiGian, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                            //faceKMControl.idDoiTuong = ketQuaKhuonMat.IDDoiTuong;
                                            break;
                                        }
                                    }
                                }
                                else if (!mqtt_WebBaoCao_KM.IsDoiChieuOK && flpKhuonMat.Controls.Count > 0)
                                {
                                    foreach (Control controlKM in flpKhuonMat.Controls)
                                    {
                                        //cap nhat vao control da co
                                        panelKhuonMat1Anh faceKMControl = (panelKhuonMat1Anh)controlKM;
                                        if (faceKMControl.MaUID == mqtt_WebBaoCao_KM.MaUID)
                                        {
                                            faceKMControl.ObjectKM = mqtt_WebBaoCao_KM;

                                            //faceKMControl.IDEvent = mqtt_WebBaoCao_KM.IDEvent;
                                            //faceKMControl.fileAnh = mqtt_WebBaoCao_KM.fileAnh;
                                            ////faceKMControl.FileAnhTrungKhop = mqtt_WebBaoCao_KM.fileAnhTrungKhop + "KM.jpg";

                                            //faceKMControl.ThongTin = mqtt_WebBaoCao_KM.viTri + " - " + mqtt_WebBaoCao_KM.thoiGian;
                                            //faceKMControl.FaceDateTime = DateTime.ParseExact(mqtt_WebBaoCao_KM.thoiGian, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                            ////faceKMControl.idDoiTuong = ketQuaKhuonMat.IDDoiTuong;
                                            break;
                                        }
                                    }
                                }

                            }
                        }
                        catch (Exception ex)
                        {
                            Configuration.logger.Error(ex.ToString());
                        }
                    }
                });
            }
        }

        private void HienThiBSWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                if (!worker.CancellationPending)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        while (MainForm.configs.listBienSosBCCapNhat.Count > 0)
                        {
                        
                            string data = (string)MainForm.configs.listBienSosBCCapNhat.Dequeue();

                            KetQuaObjectAI mqtt_WebBaoCao_BS = JsonConvert.DeserializeObject<KetQuaObjectAI>(data);
                            if (!MainForm.configs.localReport)
                            {
                                mqtt_WebBaoCao_BS.PathImageAIObj = MainForm.configs.ConvertPathImageToNetworkLink(mqtt_WebBaoCao_BS.PathImageAIObj, mqtt_WebBaoCao_BS.IpMayXuLy);
                                mqtt_WebBaoCao_BS.PathImagePhuongTien = MainForm.configs.ConvertPathImageToNetworkLink(mqtt_WebBaoCao_BS.PathImagePhuongTien, mqtt_WebBaoCao_BS.IpMayXuLy);
                                mqtt_WebBaoCao_BS.PathImageToanCanh = MainForm.configs.ConvertPathImageToNetworkLink(mqtt_WebBaoCao_BS.PathImageToanCanh, mqtt_WebBaoCao_BS.IpMayXuLy);
                                mqtt_WebBaoCao_BS.PathImageToanCanhVeHinh = MainForm.configs.ConvertPathImageToNetworkLink(mqtt_WebBaoCao_BS.PathImageToanCanhVeHinh, mqtt_WebBaoCao_BS.IpMayXuLy);

                            }
                           
                            panelBienSo ucBienSo = new panelBienSo();
                            ucBienSo.ObjectBS = mqtt_WebBaoCao_BS;

                            if (ucBienSo.ObjectBS.IsDoiChieuOK)
                            {
                                // faceInfo.setColor(Color.Red);
                                flpBSCanhBao.Controls.Add(ucBienSo);
                                flpBSCanhBao.SafeInvoke(d => d.Controls.SetChildIndex(ucBienSo, 0));
                                if (flpBSCanhBao.Controls.Count >= 20)
                                {
                                    flpBSCanhBao.Controls.RemoveAt(flpBSCanhBao.Controls.Count - 1);
                                }

                                if (MainForm.configs.thoiGianHienCanhBaoPopup > 0) /*Phát âm thanh cảnh báo*/
                                {
                                    if (this.WindowState != FormWindowState.Minimized)
                                    {
                                        this.Show();
                                    }
                                    Task.Run(() => MainForm.configs.PlaySoundFile(Application.StartupPath + "\\sound\\redalert.wav"));
                                }

                                //if (MainForm.configs.thoiGianHienCanhBaoPopup > 0) /*Hiển thị popup cảnh báo*/
                                //{
                                //    ThongTinBienSo frm = new ThongTinBienSo();
                                //    frm.ObjectBS = mqtt_WebBaoCao_BS;
                                //    frm.CountDemNguoc = MainForm.configs.thoiGianHienCanhBaoPopup;
                                //    frm.ShowDialog(this);
                                //}
                            }
                            else
                            {
                                flpBienSo.Controls.Add(ucBienSo);
                                flpBienSo.SafeInvoke(d => d.Controls.SetChildIndex(ucBienSo, 0));

                                if (flpBienSo.Controls.Count >= MainForm.configs.soKhuonMatPhanTrang)
                                {
                                    flpBienSo.Controls.RemoveAt(flpBienSo.Controls.Count - 1);
                                }
                            }

                        }
                        
                    });
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void HienThiANWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                if (!worker.CancellationPending)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        while (MainForm.configs.listAnNinhsBCCapNhat.Count > 0)
                        {

                            string data = (string)MainForm.configs.listAnNinhsBCCapNhat.Dequeue();
                            KetQuaObjectAI mqtt_WebBaoCao_AN = JsonConvert.DeserializeObject<KetQuaObjectAI>(data);
                            if (!StaticPool.CoHienLoaiAnNinh(mqtt_WebBaoCao_AN.LoaiBaoCao))
                                continue; // loại cảnh báo an ninh đang ẩn
                            if (!MainForm.configs.localReport)
                            {
                                mqtt_WebBaoCao_AN.PathImageAIObj = MainForm.configs.ConvertPathImageToNetworkLink(mqtt_WebBaoCao_AN.PathImageAIObj, mqtt_WebBaoCao_AN.IpMayXuLy);
                                mqtt_WebBaoCao_AN.PathImageToanCanh = MainForm.configs.ConvertPathImageToNetworkLink(mqtt_WebBaoCao_AN.PathImageToanCanh, mqtt_WebBaoCao_AN.IpMayXuLy);
                                mqtt_WebBaoCao_AN.PathImageToanCanhVeHinh = MainForm.configs.ConvertPathImageToNetworkLink(mqtt_WebBaoCao_AN.PathImageToanCanhVeHinh, mqtt_WebBaoCao_AN.IpMayXuLy);
                            }

                            panelAnNinh ucAnNinh = new panelAnNinh();
                            ucAnNinh.ObjectAN = mqtt_WebBaoCao_AN;
                            
                            flpANCanhBao.Controls.Add(ucAnNinh);
                            flpANCanhBao.SafeInvoke(d => d.Controls.SetChildIndex(ucAnNinh, 0));
                            if (flpANCanhBao.Controls.Count >= MainForm.configs.soKhuonMatPhanTrang)
                            {
                                flpANCanhBao.Controls.RemoveAt(flpANCanhBao.Controls.Count - 1);
                            }

                            if (MainForm.configs.thoiGianHienCanhBaoPopup > 0) /*Phát âm thanh cảnh báo*/
                            {
                                if (this.WindowState != FormWindowState.Minimized)
                                {
                                    this.Show();
                                }
                                Task.Run(() => MainForm.configs.PlaySoundFile(Application.StartupPath + "\\sound\\redalert.wav"));
                            }

                            //ThongTinAnNinh frm = new ThongTinAnNinh();
                            //frm.ObjectAN = mqtt_WebBaoCao_AN;
                            //frm.CountDemNguoc = MainForm.configs.thoiGianHienCanhBaoPopup;
                            //frm.ShowDialog(this);
                        }
                    });

                    //this.Invoke((MethodInvoker)delegate
                    //{
                    //    while (MainForm.configs.listAnNinhsBCCapNhat_DN.Count > 0)
                    //    {
                    //        try
                    //        {
                    //            string data = (string)MainForm.configs.listAnNinhsBCCapNhat_DN.Dequeue();
                    //            MQTT_WebBaoCao_BS mqtt_WebBaoCao_AN = JsonConvert.DeserializeObject<MQTT_WebBaoCao_BS>(data);
                    //            //bool isTiepTuc = false;
                    //            //if (MainForm.configs.currentUser.Lever == 0 || MainForm.configs.currentUser.IsKhaiThacAll)
                    //            //{
                    //            //    isTiepTuc = true;
                    //            //}
                    //            //else
                    //            //{
                    //            //    List<string> listIDDiemGSSplit = MainForm.configs.currentUser.ListIDDiemGS.Split('-').ToList();
                    //            //    if (listIDDiemGSSplit.Contains(mqtt_WebBaoCao_AN.maSoDiemGS.ToString()))
                    //            //    {
                    //            //        isTiepTuc = true;
                    //            //    }
                    //            //}
                    //            //if (isTiepTuc)
                    //            {
                    //                FaceInfoPanel_AnNinh faceInfo = new FaceInfoPanel_AnNinh();
                    //                //faceInfo.Tag = i;
                    //                faceInfo.TenCam = mqtt_WebBaoCao_AN.viTri;
                    //                faceInfo.FaceDateTime = DateTime.ParseExact(mqtt_WebBaoCao_AN.thoiGian, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                    //                faceInfo.FaceImageFile = mqtt_WebBaoCao_AN.fileAnhAN;
                    //                faceInfo.fileAnh = mqtt_WebBaoCao_AN.fileAnh;
                    //                faceInfo.fileAnhGoc = mqtt_WebBaoCao_AN.fileAnh;

                    //                faceInfo.ThongTin = mqtt_WebBaoCao_AN.bienSo + " - " + faceInfo.TenCam + " - " + faceInfo.FaceDateTime.ToString("HH:mm:ss");
                    //                if (mqtt_WebBaoCao_AN.loiViPham == "DanhNhau")
                    //                {
                    //                    faceInfo.TieuDe = "Đánh nhau";
                    //                    faceInfo.loaiBaoCao = 2;
                    //                    faceInfo.tblTenBang = "tblEventDanhNhau_" + faceInfo.FaceDateTime.ToString("yyyy_MM");
                    //                }
                    //                else if (mqtt_WebBaoCao_AN.loiViPham == "VungCam")
                    //                {
                    //                    faceInfo.TieuDe = "Vùng cấm";
                    //                    faceInfo.loaiBaoCao = 3;
                    //                    faceInfo.tblTenBang = "tblEventVungCam_" + faceInfo.FaceDateTime.ToString("yyyy_MM");
                    //                }
                    //                else if (mqtt_WebBaoCao_AN.loiViPham == "DamDong")
                    //                {
                    //                    faceInfo.TieuDe = "Đám đông";
                    //                    faceInfo.loaiBaoCao = 4;
                    //                    faceInfo.tblTenBang = "tblEventDamDong_" + faceInfo.FaceDateTime.ToString("yyyy_MM");
                    //                }
                    //                else if (mqtt_WebBaoCao_AN.loiViPham == "VuKhi")
                    //                {
                    //                    faceInfo.TieuDe = "Vũ khí";
                    //                    faceInfo.loaiBaoCao = 5;
                    //                    faceInfo.tblTenBang = "tblEventVuKhi_" + faceInfo.FaceDateTime.ToString("yyyy_MM");
                    //                }
                    //                else if (mqtt_WebBaoCao_AN.loiViPham == "Nga")
                    //                {
                    //                    faceInfo.TieuDe = "Cảnh báo Ngã";
                    //                    faceInfo.loaiBaoCao = 6;
                    //                    faceInfo.tblTenBang = "tblEventNga_" + faceInfo.FaceDateTime.ToString("yyyy_MM");
                    //                }
                    //                else if (mqtt_WebBaoCao_AN.loiViPham == "KhoiChay")
                    //                {
                    //                    faceInfo.TieuDe = "Khói cháy";
                    //                    faceInfo.loaiBaoCao = 7;
                    //                    faceInfo.tblTenBang = "tblEventKhoiChay_" + faceInfo.FaceDateTime.ToString("yyyy_MM");
                    //                }
                    //                else if (mqtt_WebBaoCao_AN.loiViPham == "CamChe")
                    //                {
                    //                    faceInfo.TieuDe = "Cam che";
                    //                    faceInfo.loaiBaoCao = 8;
                    //                    faceInfo.tblTenBang = "tblEventCamChe_" + faceInfo.FaceDateTime.ToString("yyyy_MM");
                    //                }
                    //                else if (mqtt_WebBaoCao_AN.loiViPham == "TaiNan")
                    //                {
                    //                    faceInfo.TieuDe = "Tai nạn";
                    //                    faceInfo.loaiBaoCao = 9;
                    //                    faceInfo.tblTenBang = "tblEventTN_" + faceInfo.FaceDateTime.ToString("yyyy_M");
                    //                }
                    //                else if (mqtt_WebBaoCao_AN.loiViPham == "KhongBS")
                    //                {
                    //                    faceInfo.TieuDe = "Xe không biển số";
                    //                    faceInfo.loaiBaoCao = 10;
                    //                    faceInfo.tblTenBang = "tblEventKhongBS_" + faceInfo.FaceDateTime.ToString("yyyy_M");
                    //                }

                    //                faceInfo.IDEvent = mqtt_WebBaoCao_AN.IDEvent;
                    //                flpANCanhBao.Controls.Add(faceInfo);
                    //                flpANCanhBao.SafeInvoke(d => d.Controls.SetChildIndex(faceInfo, 0));
                    //                if (flpANCanhBao.Controls.Count >= MainForm.configs.soKhuonMatPhanTrang)
                    //                {
                    //                    flpANCanhBao.Controls.RemoveAt(flpANCanhBao.Controls.Count - 1);
                    //                }
                    //            }
                    //        }
                    //        catch (Exception ex)
                    //        {
                    //            Configuration.logger.Error(ex.ToString());
                    //        }
                    //    }
                    //});
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }

            
        }

        private void HienThiCamWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                if (!worker.CancellationPending)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        while (MainForm.configs.listImage.Count > 0)
                        {
                            string data = (string)MainForm.configs.listImage.Dequeue();
                            Image img = Base64ToImage(data);
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }

        public Image Base64ToImage(string base64String)
        {
            // Convert base 64 string to byte[]
            byte[] imageBytes = Convert.FromBase64String(base64String);
            // Convert byte[] to Image
            using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
            {
                Image image = Image.FromStream(ms, true);
                return image;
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

                if (MainForm.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN > 0)
                {
                    switch (MainForm.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN)
                    {
                        case 1://khuon mat
                            if (MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet == "KhuonMatCanhBao")
                            {
                                foreach (Control control in flpKMCanhBao.Controls)
                                {
                                    if (control is panelKhuonMat2Anh)
                                    {
                                        if (((panelKhuonMat2Anh)control).ObjectKM.IdEvent == MainForm.configs.thongTinObjectKhongHienThi.idEvent)
                                        {
                                            flpKMCanhBao.Controls.Remove(control);
                                            break;
                                        }
                                    }
                                }
                            }
                            else if (MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet == "KhuonMat")
                            {
                                foreach (Control control in flpKhuonMat.Controls)
                                {
                                    if (control is panelKhuonMat1Anh)
                                    {
                                        if (((panelKhuonMat1Anh)control).ObjectKM.IdEvent == MainForm.configs.thongTinObjectKhongHienThi.idEvent)
                                        {
                                            flpKhuonMat.Controls.Remove(control);
                                            break;
                                        }
                                    }
                                }
                            }
                            break;
                        case 2://bien so
                            if (MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet == "BienSoCanhBao")
                            {
                                foreach (Control control in flpBSCanhBao.Controls)
                                {
                                    if (control is panelBienSo)
                                    {
                                        if (((panelBienSo)control).ObjectBS.idElasticBienSo == MainForm.configs.thongTinObjectKhongHienThi.idElasticBienSo)
                                        {
                                            flpBSCanhBao.Controls.Remove(control);
                                            break;
                                        }
                                    }
                                }
                            }
                            else if (MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet == "BienSo")
                            {
                                foreach (Control control in flpBienSo.Controls)
                                {
                                    if (control is panelBienSo)
                                    {
                                        if (((panelBienSo)control).ObjectBS.idElasticBienSo == MainForm.configs.thongTinObjectKhongHienThi.idElasticBienSo)
                                        {
                                            flpBienSo.Controls.Remove(control);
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
                                    if ((((FaceInfoPanel_AnNinh)control).IDEvent == MainForm.configs.thongTinObjectKhongHienThi.idEvent) && (((FaceInfoPanel_AnNinh)control).tblTenBang == MainForm.configs.thongTinObjectKhongHienThi.bangEvent))
                                    {
                                        flpANCanhBao.Controls.Remove(control);
                                        break;
                                    }
                                }
                            }

                            break;
                    }

                    MainForm.configs.thongTinObjectKhongHienThi = new ThongTinObjectKhongHienThi();
                }
                #endregion
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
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
