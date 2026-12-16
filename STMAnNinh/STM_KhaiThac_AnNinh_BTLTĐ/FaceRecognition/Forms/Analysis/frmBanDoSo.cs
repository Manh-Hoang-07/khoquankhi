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
using System.Diagnostics;
using System.Security;
using System.Collections;
using System.Threading;
using SilverSea.Untilities;
using Newtonsoft.Json;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using Microsoft.VisualBasic;
using Nest;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Forms.CameraView;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Models.Domain;
using STM_KhaiThac_AnNinh.Models.Results;
using STM_KhaiThac_AnNinh.Models.Mqtt;
using frmViewCamera = STM_KhaiThac_AnNinh.Forms.CameraView.frmViewCamera;
using STM_KhaiThac_AnNinh.Controls.Panels;
using STM_KhaiThac_AnNinh.Core.Live;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Forms.Records.Details;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Services;
using STM_KhaiThac_AnNinh.Core.Imaging;
using STM_KhaiThac_AnNinh.Core.Security;

namespace STM_KhaiThac_AnNinh.Forms.Analysis
{
    public partial class frmBanDoSo : Form
    {
        // Hàng đợi cảnh báo riêng, CHƯA BẬT (Active = false): phần hiển thị cảnh báo trên bản đồ chưa làm xong
        // (đọc sai kiểu bản tin, lỗi thì hiện MessageBox). Trước đây trên thực tế bản đồ cũng không nhận được sự kiện
        // vì cờ cho phép nhận bị tắt khi mở màn bản đồ. Làm xong phần hiển thị thì đổi thành Subscribe().
        readonly LiveEventSubscriber live = LiveEventHub.Subscribe(active: false);

        // Cảnh báo biển số trực tiếp dùng hàng đợi riêng (phần khuôn mặt, an ninh chưa làm xong nên không bật)
        readonly LiveEventSubscriber livePlates = LiveEventHub.Subscribe();

        public frmBanDoSo()
        {
            InitializeComponent();
            Lang.Apply(this);
            livePlates.ReceiveFaces = false;
            livePlates.ReceiveSecurity = false;
            livePlates.ReceiveCameraFrames = false;
            Disposed += (s2, e) => { live.Dispose(); livePlates.Dispose(); };
        }
        private List<DoiTuongChonTracking> listDoiTuongChonTrackings = new List<DoiTuongChonTracking>();
        public List<DoiTuongChonTracking> ListDoiTuongChonTrackings
        {
            get { return listDoiTuongChonTrackings; }
            set { listDoiTuongChonTrackings = value; }
        }
        private void FullScreen()
        {
            // save window position
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;

        }
        public bool isFullScreen = true;
        DiemGiamSatCollection diemGiamSats_AN = new DiemGiamSatCollection();
        DiemGiamSatCollection diemGiamSats_GT = new DiemGiamSatCollection();

        private void frmEventList_Load(object sender, EventArgs e)
        {
            if (isFullScreen)
                FullScreen();

            // như Báo cáo cập nhật: ẩn các lựa chọn có chứa nhóm đang tắt trong features.json
            const TinhNangBaoCao KM = TinhNangBaoCao.KhuonMat, BS = TinhNangBaoCao.BienSo, AN = TinhNangBaoCao.AnNinh;
            StaticPool.LocComboTheoTinhNang(cbxLoaiHienThi, new[] { KM | BS | AN, KM | BS, KM | AN, BS | AN, KM, BS, AN });
            chkHienCanhBao.Visible = cbxLoaiHienThi.Items.Count > 0; // tắt hết thì không có cảnh báo để hiện

            DatLaiLayoutGiaoDien();

            map.MinZoom = 5;//Minimum Zoom
            map.MaxZoom = 100;//Maximum Zoom
            map.Zoom = 12;


            GMapProviders.GoogleMap.ApiKey = @"AIzaSyBCUP74RlosyRb1fwtY3o6taoY7sUFaPs8";
            GMaps.Instance.Mode = AccessMode.ServerAndCache;
            map.CacheLocation = @"cache";
            map.DragButton = MouseButtons.Left;
            map.MapProvider = GMapProviders.GoogleMap;
            map.ShowCenter = false;
            
            map.SetPositionByKeywords("Bacgiang, Vietnam");

            MonitorPointService.LoadDiemGiamSat_AnNinh(ref diemGiamSats_AN);
            MonitorPointService.LoadDiemGiamSat_GiaoThong(ref diemGiamSats_GT);

            cbxViTriCam.Visible = true;
            cbxViTriCam.SelectedIndex = 0;
            hienViTri(0);

            timer1.Start();

            LoadCanhBaoKhuonMat();
            DateTime dateFrom_ = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
            Int64 countBS_CanhBao = 0;
            LoadCanhBaoBienSo(dateFrom_, ref countBS_CanhBao);
        }
        public void LoadCanhBaoKhuonMat()
        {









        }

        public void LoadCanhBaoBienSo(DateTime dateFrom_, ref Int64 countBS_CanhBao)
        {
            try
            {
                List<KetQuaObjectAI> items = PlateAlertLoader.Load(dateFrom_, 20);
                countBS_CanhBao = items.Count;

                flpBSCanhBao.SuspendLayout();
                try
                {
                    // danh sách đã sắp mới nhất trước: thêm lần lượt để mới nhất nằm trên cùng
                    foreach (KetQuaObjectAI item in items)
                    {
                        panelBienSo ucBienSo = new panelBienSo();
                        ucBienSo.ObjectBS = item;
                        flpBSCanhBao.Controls.Add(ucBienSo);
                    }
                }
                finally { flpBSCanhBao.ResumeLayout(true); }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong LoadCanhBaoBienSo", ex);
            }
        }

        public void RefreshMap()
        {
            map.Zoom--;
            map.Zoom++;
        }
        private void LoadMap(PointLatLng point)
        {
            map.Position = point;
        }
        GMapOverlay markers = new GMapOverlay("markers");

        //private void AddMarker(PointLatLng pointToAdd, string ipCam, string tenCam, GMarkerGoogleType markerType = GMarkerGoogleType.arrow)
        private void AddMarker(PointLatLng pointToAdd, string idCam, string tenCam, Bitmap bmpMarker, string loaiCam)
        {
            var marker = new GMarkerGoogle(pointToAdd, bmpMarker)
            {
                ToolTipText = $"{tenCam}, \n{loaiCam}, ID: {idCam}"
            };
           
            var toolTip = new GMapToolTip(marker)
            {
                Fill = new SolidBrush(Color.DarkBlue),
                Foreground = new SolidBrush(Color.White),
                Offset = new Point(30, -30),
                Stroke = new Pen(new SolidBrush(Color.Red))
            };

            marker.ToolTip = toolTip;

            markers.Markers.Add(marker);
        }

        private void hienViTri(int loaiHienThi)//0: tat ca, 1:an ninh, 2:giao thong
        {
            try
            {
                map.Overlays.Clear();
                markers.Clear();

                if (loaiHienThi == 0 || loaiHienThi == 1)
                {
                    for (int i = 0; i < diemGiamSats_AN.Count; i++)
                    {
                        if (diemGiamSats_AN[i].ViDo != "" && diemGiamSats_AN[i].KinhDo != "")
                        {
                            Bitmap bmp = Properties.Resources.blue;

                            double vido = Convert.ToDouble(diemGiamSats_AN[i].ViDo);
                            double kinhDo = Convert.ToDouble(diemGiamSats_AN[i].KinhDo);
                            PointLatLng point = new PointLatLng(vido, kinhDo);

                            AddMarker(point, diemGiamSats_AN[i].MaSoDiemGS.ToString(), diemGiamSats_AN[i].MoTaDiemGS, bmp, "Cam an ninh");
                        }
                    }
                }
                if (loaiHienThi == 0 || loaiHienThi == 2)
                {
                    for (int i = 0; i < diemGiamSats_GT.Count; i++)
                    {
                        if (diemGiamSats_GT[i].ViDo != "" && diemGiamSats_GT[i].KinhDo != "")
                        {
                            Bitmap bmp = Properties.Resources.camred;

                            double vido = Convert.ToDouble(diemGiamSats_GT[i].ViDo);
                            double kinhDo = Convert.ToDouble(diemGiamSats_GT[i].KinhDo);
                            PointLatLng point = new PointLatLng(vido, kinhDo);

                            AddMarker(point, diemGiamSats_GT[i].MaSoDiemGS.ToString(), diemGiamSats_GT[i].MoTaDiemGS, bmp, Lang.T("Cam giao thông"));
                        }
                    }
                }
                map.Overlays.Add(markers);
                map.ZoomAndCenterMarkers("markers");
                RefreshMap();
             
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong hienViTri", ex);
            }
        }

        private void map_OnMarkerDoubleClick(GMapMarker item, MouseEventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.VideoView)) return;
            try
            {
                int indexID = item.ToolTipText.IndexOf("ID:");
                string idcamstring = item.ToolTipText.Substring(indexID + 4);

                if (item.ToolTipText.Contains("Cam an ninh"))
                {
                    string ipMayVMS = "";
                    string tenCam = "";
                    for (int i = 0; i < diemGiamSats_AN.Count; i++)
                    {
                        if (idcamstring == diemGiamSats_AN[i].MaSoDiemGS.ToString())
                        {
                            ipMayVMS = diemGiamSats_AN[i].IPMayVMS;
                            tenCam = diemGiamSats_AN[i].MoTaDiemGS;
                            break;
                        }
                    }
                    frmViewCamera frm = new frmViewCamera();                    
                    ObjectCamera ob = new ObjectCamera();               
                    ob.tenCam = "Cam an ninh " + tenCam;
                    ob.linkRTSP = "rtsp://" + ipMayVMS + ":8554/view100/cam" + idcamstring;
                    frm.objectCamera = ob;
                    frm.ShowDialog();
                }
                else
                {
                    string ipMayVMS = "";
                    string tenCam = "";
                    for (int i = 0; i < diemGiamSats_GT.Count; i++)
                    {
                        if (idcamstring == diemGiamSats_GT[i].MaSoDiemGS.ToString())
                        {
                            ipMayVMS = diemGiamSats_GT[i].IPMayVMS;
                            tenCam = diemGiamSats_GT[i].MoTaDiemGS;
                            break;
                        }
                    }
                    frmViewCamera frm = new frmViewCamera();
                    ObjectCamera ob = new ObjectCamera();
                    ob.tenCam = "Cam an ninh " + tenCam;
                    ob.linkRTSP = "rtsp://" + ipMayVMS + ":8554/view100/cam" + idcamstring;
                    frm.objectCamera = ob;
                    frm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void map_OnMapDrag()
        {

        }
        private void map_MouseDown(object sender, MouseEventArgs e)
        {
        }

        private void map_MouseUp(object sender, MouseEventArgs e)
        {
            if (map.SelectedArea.WidthLng > 0 && map.SelectedArea.HeightLat > 0)
            {
                if (!PermissionGuard.Demand(PermissionGuard.VideoView)) return;
                List<ObjectCamera> listObjectCameras = new List<ObjectCamera>();

                foreach (GMapMarker item in markers.Markers)
                {
                    if (map.SelectedArea.Contains(item.Position))
                    {
                        try
                        {
                            int indexID = item.ToolTipText.IndexOf("ID:");
                            string idcamstring = item.ToolTipText.Substring(indexID + 4);

                            if (item.ToolTipText.Contains("Cam an ninh"))
                            {
                                string ipMayVMS = "";
                                string tenCam = "";
                                for (int i = 0; i < diemGiamSats_AN.Count; i++)
                                {
                                    if (idcamstring == diemGiamSats_AN[i].MaSoDiemGS.ToString())
                                    {
                                        ipMayVMS = diemGiamSats_AN[i].IPMayVMS;
                                        tenCam = diemGiamSats_AN[i].MoTaDiemGS;
                                        break;
                                    }
                                }

                                ObjectCamera ob = new ObjectCamera();
                                ob.tenCam = "Cam an ninh " + tenCam;
                                ob.linkRTSP = "rtsp://" + ipMayVMS + ":8554/view100/cam" + idcamstring;
                                listObjectCameras.Add(ob);
                            }
                            else
                            {
                                string ipMayVMS = "";
                                string tenCam = "";
                                for (int i = 0; i < diemGiamSats_GT.Count; i++)
                                {
                                    if (idcamstring == diemGiamSats_GT[i].MaSoDiemGS.ToString())
                                    {
                                        ipMayVMS = diemGiamSats_GT[i].IPMayVMS;
                                        tenCam = diemGiamSats_GT[i].MoTaDiemGS;
                                        break;
                                    }
                                }

                                ObjectCamera ob = new ObjectCamera();
                                ob.tenCam = "Cam an ninh " + tenCam;
                                ob.linkRTSP = "rtsp://" + ipMayVMS + ":8554/view100/cam" + idcamstring;
                                listObjectCameras.Add(ob);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.ToString());
                        }
                    }
                }

                if (listObjectCameras.Count > 0)
                {
                    if (listObjectCameras.Count == 1)
                    {
                        frmViewCamera frm = new frmViewCamera();
                        frm.objectCamera = listObjectCameras[0];
                        frm.ShowDialog();
                    }
                    else if (listObjectCameras.Count <= 4)
                    {
                        frmViewCamera4 frm = new frmViewCamera4();
                        frm.listObjectCameras = listObjectCameras;
                        frm.ShowDialog();
                    }
                    else if (listObjectCameras.Count <= 9)
                    {
                        frmViewCamera9 frm = new frmViewCamera9();
                        frm.listObjectCameras = listObjectCameras;
                        frm.ShowDialog();
                    }
                    else if (listObjectCameras.Count <= 16)
                    {
                        frmViewCamera16 frm = new frmViewCamera16();
                        frm.listObjectCameras = listObjectCameras;
                        frm.ShowDialog();
                    }
                }
            }
        }

        private void btnHienBanDo_Click(object sender, EventArgs e)
        {
            hienViTri(cbxViTriCam.SelectedIndex);
        }



        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if(chkIsChonNhieuCam.Checked)
                map.DragButton = MouseButtons.Right;
            else
                map.DragButton = MouseButtons.Left;

            map.SelectedArea = new RectLatLng();
        }

        private void cbxLoaiHienThi_SelectedIndexChanged(object sender, EventArgs e)
        {
            DatLaiLayoutGiaoDienCanhBao();
        }
        private void DatLaiLayoutGiaoDienCanhBao()
        {
            try
            {
                TableLayoutColumnStyleCollection styles1 = tableLayoutPanelCanhBao.ColumnStyles;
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
                    styleKhuonMat.Width = 33;
                    styleBienSo.Width = 33;
                    styleAnNinh.Width = 34;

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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong DatLaiLayoutGiaoDienCanhBao", ex);
            }

        }
        private void DatLaiLayoutGiaoDien()
        {
            try
            {
                cbxLoaiHienThi.Visible = chkHienCanhBao.Checked; // bộ lọc chỉ dùng cho phần cảnh báo

                TableLayoutRowStyleCollection styles1 = tableLayoutPanel1.RowStyles;
                RowStyle styleBanDoSo = styles1[0];
                styleBanDoSo.Height = 100;
                RowStyle styleCanhBao = styles1[1];
                styleCanhBao.Height = 0;

                if (chkHienCanhBao.Checked)
                {
                    styleBanDoSo.Height = 75;
                    styleCanhBao.Height = 25;
                    live.ReceiveFaces = true;
                    live.ReceivePlates = true;
                    live.ReceiveSecurity = true;
                    cbxLoaiHienThi.SelectedIndex = 0;
                }
                else
                {
                    styleBanDoSo.Height = 100;
                    styleCanhBao.Height = 0;
                    live.ReceiveFaces = false;
                    live.ReceivePlates = false;
                    live.ReceiveSecurity = false;
                    cbxLoaiHienThi.SelectedIndex = 0;
                }
                // mục đang chọn có thể không đổi (không phát sự kiện): chia cột theo mục đang chọn
                DatLaiLayoutGiaoDienCanhBao();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong DatLaiLayoutGiaoDien", ex);
            }

        }

        private void chkHienCanhBao_CheckedChanged(object sender, EventArgs e)
        {
            DatLaiLayoutGiaoDien();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (!HienThiBSWorker.IsBusy)
                HienThiBSWorker.RunWorkerAsync();
            if (!HienThiKMWorker.IsBusy)
                HienThiKMWorker.RunWorkerAsync();
            if (!HienThiANWorker.IsBusy)
                HienThiANWorker.RunWorkerAsync();
        }

        private void HienThiKMWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                this.Invoke((MethodInvoker)delegate
                {
                    while (live.Faces.Count > 0)
                    {
                        try
                        {
                            string data = (string)live.Faces.Dequeue();

                            MQTT_WebBaoCao_KM mqtt_WebBaoCao_KM = JsonConvert.DeserializeObject<MQTT_WebBaoCao_KM>(data);
                            if (mqtt_WebBaoCao_KM.isThemMoi)
                            {
                                if (mqtt_WebBaoCao_KM.isDoiChieuOK)
                                {
                                    panelKhuonMat2Anh faceInfo = new panelKhuonMat2Anh();


                                    flpKMCanhBao.Controls.Add(faceInfo);
                                    flpKMCanhBao.SafeInvoke(d => d.Controls.SetChildIndex(faceInfo, 0));

                                    if (flpKMCanhBao.Controls.Count >= 20)
                                    {
                                        flpKMCanhBao.Controls.RemoveAtAndDispose(flpKMCanhBao.Controls.Count - 1);
                                    }

                                    if (AppState.configs.thoiGianHienCanhBaoPopup > 0)
                                    {
                                        ThongTinKhuonMatGiong frm = new ThongTinKhuonMatGiong();
                                        frm.ObjectKM.IdEvent = mqtt_WebBaoCao_KM.IDEvent;
                                        frm.ObjectKM.EventDateTime = DateTime.ParseExact(mqtt_WebBaoCao_KM.thoiGian, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                        frm.CountDemNguoc = AppState.configs.thoiGianHienCanhBaoPopup;
                                        frm.ShowDialog();
                                    }
                                }                             
                            }
                            else
                            {
                                if (mqtt_WebBaoCao_KM.isDoiChieuOK && flpKMCanhBao.Controls.Count > 0)
                                {
                                    foreach (Control controlKM in flpKMCanhBao.Controls)
                                    {
                                        //cap nhat vao control da co
                                        panelKhuonMat2Anh faceKMControl = (panelKhuonMat2Anh)controlKM;


                                    }
                                }
                           

                            }
                        }
                        catch (Exception ex)
                        {
                            AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong HienThiKMWorker_DoWork", ex);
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
                if (worker.CancellationPending) return;

                // chỉ hiện biển số đối chiếu thành công (khung cảnh báo)
                List<KetQuaObjectAI> items = LiveEventFeed.ReadBatch(livePlates.Plates, bs =>
                {
                    if (!bs.IsDoiChieuOK) return false;
                    bs.PathImageAIObj = ImageService.ConvertPathImageToNetworkLink(bs.PathImageAIObj, bs.IpMayXuLy);
                    bs.PathImagePhuongTien = ImageService.ConvertPathImageToNetworkLink(bs.PathImagePhuongTien, bs.IpMayXuLy);
                    bs.PathImageToanCanh = ImageService.ConvertPathImageToNetworkLink(bs.PathImageToanCanh, bs.IpMayXuLy);
                    bs.PathImageToanCanhVeHinh = ImageService.ConvertPathImageToNetworkLink(bs.PathImageToanCanhVeHinh, bs.IpMayXuLy);
                    return true;
                });

                LiveEventFeed.ApplyOnUi(this, new[] { flpBSCanhBao }, items, (bs, after) =>
                {
                    panelBienSo ucBienSo = new panelBienSo();
                    ucBienSo.ObjectBS = bs;
                    LiveEventFeed.AddOnTop(flpBSCanhBao, ucBienSo, 20);
                });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong HienThiBSWorker_DoWork", ex);
            }
        }

        private void HienThiBSWorker_DoWork_old(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                this.Invoke((MethodInvoker)delegate
                {
                    while (live.Plates.Count > 0)
                    {
                        try
                        {
                            string data = (string)live.Plates.Dequeue();

                            MQTT_WebBaoCao_BS mqtt_WebBaoCao_BS = JsonConvert.DeserializeObject<MQTT_WebBaoCao_BS>(data);

                            panelKhuonMat1Anh faceInfo = new panelKhuonMat1Anh();

                            ////faceInfo.Tag = i;
                            ////faceInfo.FaceImageFile = mqtt_WebBaoCao_BS.fileAnhBS;

                            ////faceInfo.fileAnh = mqtt_WebBaoCao_BS.fileAnhBS;
                            ////faceInfo.fileAnhGoc = mqtt_WebBaoCao_BS.fileAnh;
                            ////faceInfo.tblTenBang = "tbleventbs_" + faceInfo.FaceDateTime.ToString("yyyy_MM_dd");


                            ////faceInfo.IDEvent = kmtd.idEvent;
                            ////faceInfo.loaiBaoCao = 1;
                            ////faceInfo.tblTenBang = mqtt_WebBaoCao_BS..tenBang;
                            ////faceInfo.idElasticBienSo = mqtt_WebBaoCao_BS.bienSo;


                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.ToString());
                            AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong HienThiBSWorker_DoWork_old", ex);
                        }
                    }
                });
            }
        }

        private void HienThiANWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                this.Invoke((MethodInvoker)delegate
                {



                });
            }
        }
    }
}
