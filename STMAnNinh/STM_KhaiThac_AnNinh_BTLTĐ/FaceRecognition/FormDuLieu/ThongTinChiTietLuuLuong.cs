using LiveCharts;
using LiveCharts.Wpf;
using Newtonsoft.Json;
using SilverSea.Video.Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STM_KhaiThac_AnNinh
{
    public partial class ThongTinChiTietLuuLuong : Form
    {
        public ThongTinChiTietLuuLuong()
        {
            InitializeComponent();
        }
                
        public string ThoiGian
        {
            //get { return nhanVien; }
            set { lblThoiGian.Text = value; }
        }
        public string ViTri
        {
            //get { return nhanVien; }
            set { lblViTri.Text = value; }
        }

        public int MaSoDiemGS = 0;
        public string MoTaDiemGS = "";
        public string LinkRTSP = "";

        private void ThongTinDoiTuong_Load(object sender, EventArgs e)
        {
            try
            {
                //string diaChi = "http://" + Configuration.IPMayChu + ":5500/api/";
                string diaChi = "http://" + Configuration.ipMayLuuElasticBienSo + ":8080";
                //MessageBox.Show(diaChi);

                var client = new RestSharp.RestClient(diaChi);

                client.Timeout = 60000;
                var request = new RestSharp.RestRequest
                {
                    Resource = "/LuuLuongPhuongTien",
                    Method = RestSharp.Method.POST
                };
                //request.AddHeader("Content-Type", "application/json; charset=utf-8");
                //request.RequestFormat = DataFormat.Json;
                int soPhutLuiLai = 5;
                List<ObjectLuuLuongSearch> listRequests = new List<ObjectLuuLuongSearch>();
                ObjectLuuLuongSearch ttRequet = new ObjectLuuLuongSearch();
                ttRequet.tenBang = "tbleventbs_" + DateTime.Now.ToString("yyyy_MM_dd");
                ttRequet.dateFrom = DateTime.Now.AddMinutes(-soPhutLuiLai).ToString("yyyy-MM-ddTHH:mm:ss");
                ttRequet.dateTo = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");
                ttRequet.maSoDiemGS = MaSoDiemGS;
                ttRequet.vitri = MoTaDiemGS;
                listRequests.Add(ttRequet);

                ObjectRequestLuuLuongSearch ttRequet_sent = new ObjectRequestLuuLuongSearch();
                ttRequet_sent.hesoquydoiSangGio = 60 / soPhutLuiLai;
                ttRequet_sent.listRequestLuuLuongs = listRequests;

                request.AddJsonBody(ttRequet_sent);
                var response = client.Execute(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    if (response.Content.Length > 3)
                    {
                        List<ObjectResponseLuuLuongSearch> listTraLois = JsonConvert.DeserializeObject<List<ObjectResponseLuuLuongSearch>>(response.Content);
                        if (listTraLois.Count > 0)
                        {
                            HienBieuDoTron(listTraLois[0].xehaibanh, listTraLois[0].oto, listTraLois[0].xetai, listTraLois[0].xebus);
                            
                            //HienBieuDoNgangLuuLuongTucThoi(listTraLois, chartLuuLuongPhuongTien, ref listTens);
                        }
                    }
                }
                else
                    MessageBox.Show("có lỗi kết nối với máy chủ");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void HienBieuDoTron(Int64 countXe2Banh, Int64 countOto, Int64 countXeTai, Int64 countXeBuyt)
        {
            try
            {
                Func<ChartPoint, string> labelPoint = chartPoint =>
                string.Format("{0} ({1:P})", chartPoint.Y, chartPoint.Participation);

                pieChartVPLoaiPhuongTien.Series = new SeriesCollection
                {
                    new PieSeries
                    {
                        Title = "Xe hai bánh",
                        Values = new ChartValues<double> {countXe2Banh},
                        DataLabels = true,
                        LabelPoint = labelPoint,
                        //Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(153,153,153))
                    },
                    new PieSeries
                    {
                        Title = "Ô tô",
                        Values = new ChartValues<double> {countOto},
                        //PushOut = 15,
                        DataLabels = true,
                        LabelPoint = labelPoint
                    },
                    new PieSeries
                    {
                        Title = "Xe tải",
                        Values = new ChartValues<double> {countXeTai},
                        //PushOut = 15,
                        DataLabels = true,
                        LabelPoint = labelPoint
                    },
                    new PieSeries
                    {
                        Title = "Xe buýt",
                        Values = new ChartValues<double> {countOto},
                        //PushOut = 15,
                        DataLabels = true,
                        LabelPoint = labelPoint
                    }
                };

                pieChartVPLoaiPhuongTien.LegendLocation = LegendLocation.Bottom;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnXemCam_Click(object sender, EventArgs e)
        {
            try
            {                               
                ObjectCamera objectCamera = new ObjectCamera();
                objectCamera.tenCam = lblViTri.Text;
                objectCamera.linkRTSP = LinkRTSP;
                frmViewCamera frm = new frmViewCamera();
                frm.objectCamera = objectCamera;
                frm.ShowDialog();
    
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
    }
}
