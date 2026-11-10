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
using SilverSea.Databases;
using SilverSea.Untilities;
using Newtonsoft.Json;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using Microsoft.VisualBasic;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmBanDoCanhBaoLuuLuong : Form
    {
        public frmBanDoCanhBaoLuuLuong()
        {
            InitializeComponent();

        }

        private void frmEventList_Load(object sender, EventArgs e)
        {
            try
            {
                map.MinZoom = 5;//Minimum Zoom
                map.MaxZoom = 100;//Maximum Zoom
                map.Zoom = 14;

                GMapProviders.GoogleMap.ApiKey = @"AIzaSyBCUP74RlosyRb1fwtY3o6taoY7sUFaPs8";
                GMaps.Instance.Mode = AccessMode.ServerAndCache;
                map.CacheLocation = @"cache";
                map.DragButton = MouseButtons.Left;
                map.MapProvider = GMapProviders.GoogleMap;
                map.ShowCenter = false;
                map.SetPositionByKeywords("Phú Mỹ Hưng, Khu đô thị Phú Mỹ Hưng, Tân Phú, District 7, Ho Chi Minh City, Vietnam");

                MainForm.configs.LoadDiemGiamSat_GiaoThong(ref diemGS_GiaoThong);
                //tracking
                HienBanDoCanhBao();
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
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

        private void AddMarker3(PointLatLng pointToAdd, int solanCanhBao, string tenCam, int maSoDiemGS)
        {
            try
            {
                //Bitmap bmpMarker = (Bitmap)Image.FromFile("img/location.png");
                Bitmap bmpMarker = Properties.Resources.camred;
                if(solanCanhBao == 0)
                {
                    bmpMarker = Properties.Resources.blue;
                }    

                //var marker = new GMarkerGoogle(pointToAdd, bmpMarker)
                //{
                //    //ToolTipText = $"{tenCam}, \nVĩ độ: {pointToAdd.Lat}, \nKinh độ: {pointToAdd.Lng}, \nIP: {ipCam}"
                //    ToolTipText = $"{tenCam} mã số {maSoDiemGS}, \nSố lần cảnh báo ùn tắc trong ngày: {solanCanhBao}"
                //};
                //var toolTip = new GMapToolTip(marker)
                //{
                //    Fill = new SolidBrush(Color.DarkBlue),
                //    Foreground = new SolidBrush(Color.White),
                //    Offset = new Point(30, -30),
                //    Stroke = new Pen(new SolidBrush(Color.Red))
                //};
                ////toolTip.Fill = new SolidBrush(Color.DarkBlue);
                ////toolTip.Foreground = new SolidBrush(Color.White);
                ////toolTip.Offset = new Point(30, 30);
                ////toolTip.Stroke = new Pen(new SolidBrush(Color.Red));

                //marker.ToolTip = toolTip;

                //markers.Markers.Add(marker);
                ////map.Overlays.Add(markers);
                ///

                var marker = new GMarkerGoogle(pointToAdd, bmpMarker)
                {
                    //ToolTipText = $"{tenCam}, \nVĩ độ: {pointToAdd.Lat}, \nKinh độ: {pointToAdd.Lng}, \nIP: {ipCam}"
                    ToolTipText = $"{tenCam} mã số {maSoDiemGS}, \nSố lần cảnh báo ùn tắc trong ngày: {solanCanhBao.ToString()}"

                };
                var toolTip = new GMapToolTip(marker)
                {
                    Fill = new SolidBrush(Color.DarkBlue),
                    Foreground = new SolidBrush(Color.White),
                    Offset = new Point(30, -30),
                    Stroke = new Pen(new SolidBrush(Color.Red))
                };
                //toolTip.Fill = new SolidBrush(Color.DarkBlue);
                //toolTip.Foreground = new SolidBrush(Color.White);
                //toolTip.Offset = new Point(30, 30);
                //toolTip.Stroke = new Pen(new SolidBrush(Color.Red));

                marker.ToolTip = toolTip;

                markers.Markers.Add(marker);
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
            }
          
        }

        private void map_OnMarkerDoubleClick(GMapMarker item, MouseEventArgs e)
        {
            try
            {
                for (int i = 0; i < diemGS_GiaoThong.Count; i++)
                {
                    //string tenCam = MainForm.configs.khaiBaoCameras[listDoiTuongChonTrackings[j].camerajsonIndex].tenCam;
                    string tenCam = diemGS_GiaoThong[i].MoTaDiemGS;
                    string checkTenCam = tenCam + " mã số " + diemGS_GiaoThong[i].MaSoDiemGS + ",";
      
                    if (item.ToolTipText.Contains(checkTenCam))
                    {
                    
                        ThongTinChiTietLuuLuong frm = new ThongTinChiTietLuuLuong();
                        frm.ViTri = tenCam;
                        frm.ThoiGian = "Thời gian: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                        frm.MaSoDiemGS = diemGS_GiaoThong[i].MaSoDiemGS;
                        frm.MoTaDiemGS = diemGS_GiaoThong[i].MoTaDiemGS;
                        frm.LinkRTSP = "rtsp://" + diemGS_GiaoThong[i].IPMayVMS + ":8554/view100/cam" + diemGS_GiaoThong[i].MaSoDiemGS;
                        frm.ShowDialog();         

                        break;
                    }
                    else
                    {
                        //MessageBox.Show("b");

                    }
                }
            }
            catch (Exception ex)
            {
               MessageBox.Show(ex.ToString());
            }
        }

        DiemGiamSatCollection diemGS_GiaoThong = new DiemGiamSatCollection();
        private void HienBanDoCanhBao()
        {
            try
            {
                map.Overlays.Clear();
                markers.Clear();
                List<PointLatLng> _points = new List<PointLatLng>();

    
                List<int> listCountCanhBaos = new List<int>();
                List<string> listTenCams = new List<string>();
                DateTime now = DateTime.Now;
                DateTime dateFrom = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
                DateTime dateTo = now;

                for (int i = 0; i < diemGS_GiaoThong.Count; i++)
                {

                    int maSoDiemGS = diemGS_GiaoThong[i].MaSoDiemGS;

                    listTenCams.Add("Vị trí " + (i + 1).ToString() + ": " + diemGS_GiaoThong[i].MoTaDiemGS);
                    int countCanhBao = 0;
                    string tenBang = "tblEventLuuLuong_" + DateTime.Now.ToString("yyyy_M");
                    string commandSQL = "select count(id) from " + tenBang + " where NgayGio >= '" + dateFrom + "' and NgayGio <= '" + dateTo + "' and ((Cam1TacDuong = 1 and Cam1MasoDiemGS = " + maSoDiemGS + ") or (Cam2TacDuong = 1 and Cam2MasoDiemGS = " + maSoDiemGS + ") or (Cam3TacDuong = 1 and Cam3MasoDiemGS = " + maSoDiemGS + ") or (Cam4TacDuong = 1 and Cam4MasoDiemGS = " + maSoDiemGS + ") or (Cam5TacDuong = 1 and Cam5MasoDiemGS = " + maSoDiemGS + ")" +
                        " or (Cam6TacDuong = 1 and Cam6MasoDiemGS = " + maSoDiemGS + ") or (Cam7TacDuong = 1 and Cam7MasoDiemGS = " + maSoDiemGS + ") or (Cam8TacDuong = 1 and Cam8MasoDiemGS = " + maSoDiemGS + ") or (Cam9TacDuong = 1 and Cam9MasoDiemGS = " + maSoDiemGS + ") or (Cam10TacDuong = 1 and Cam10MasoDiemGS = " + maSoDiemGS + "))";

                    object ob = MainForm.configs.databaseConnection.GetValue(commandSQL);
                    if (ob != null && ob.ToString() != "")
                        countCanhBao = Convert.ToInt32(ob.ToString());

                    listCountCanhBaos.Add(countCanhBao);
                }

                for (int i = 0; i < diemGS_GiaoThong.Count; i++)
                {
                    //MessageBox.Show(diemGS_GiaoThong[i].ViDo + "         " + diemGS_GiaoThong[i].KinhDo);
                    //MessageBox.Show(listDoiTuongChonTrackings[i].camerajsonIndex.ToString());
                    //KhaiBaoCamera khaiBaoCamera = MainForm.configs.khaiBaoCameras[listDoiTuongChonTrackings[i].camerajsonIndex];
                    PointLatLng point = new PointLatLng(Convert.ToDouble(diemGS_GiaoThong[i].ViDo), Convert.ToDouble(diemGS_GiaoThong[i].KinhDo));
                    AddMarker3(point, listCountCanhBaos[i], listTenCams[i], diemGS_GiaoThong[i].MaSoDiemGS);
                    _points.Add(point);
                }

                map.Overlays.Add(markers);        

                RefreshMap();
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }
    }
}
