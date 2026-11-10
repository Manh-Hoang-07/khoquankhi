using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Nest;
using Newtonsoft.Json;
using SilverSea.Untilities;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmGiamSatBienSoLuuThongTheoGio : Form
    {
        public frmGiamSatBienSoLuuThongTheoGio()
        {
            InitializeComponent();
        }
        private void FullScreen()
        {
            dataGridView.Anchor = AnchorStyles.Left | AnchorStyles.Top;

            // save window position
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            Win32.SetWinFullScreen(this.Handle, 0, 0);
            //flpDoiChieu.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        }
        DiemGiamSatCollection diemGS_GiaoThong = new DiemGiamSatCollection();
        private void frmBaoCaoLog_Load(object sender, EventArgs e)
        {
            dataGridView.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;

            MainForm.configs.LoadDiemGiamSat_GiaoThong(ref diemGS_GiaoThong);
        }
        private string printTitle1 = "";
        private string printTitle2 = "";

        List<KetQuaSQLLuuLuongTheoGio> ListKetQuaLuuLuongs = new List<KetQuaSQLLuuLuongTheoGio>();
        List<ListDateTimeTimKiem> listDateTimeTimKiems = new List<ListDateTimeTimKiem>();
        DateTime dateFrom_BS = DateTime.Now;
        DateTime dateTo_BS = DateTime.Now;
        private void btnFind_Click(object sender, EventArgs e)
        {
            try
            {
                ListKetQuaLuuLuongs.Clear();
                listDateTimeTimKiems.Clear();
                picLoading.Visible = true;    
                dataGridView.Rows.Clear();
     
                dateFrom_BS = Convert.ToDateTime(dtpDateFrom.Value.ToString("yyyy/MM/dd") + " 00:00:00");
                dateTo_BS = Convert.ToDateTime(dtpDateFrom.Value.ToString("yyyy/MM/dd") + " 23:59:59");

                if (!taiDuLieuTuSQL_Worker.IsBusy)
                    taiDuLieuTuSQL_Worker.RunWorkerAsync();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void taiDuLieuTuSQL_Worker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    int soGio = 24;

                    //string diaChi = "http://" + Configuration.IPMayChu + ":5500/api/";
                    string diaChi = "http://" + Configuration.ipMayLuuElasticBienSo + ":8080";
                    //MessageBox.Show(diaChi);

                    var client = new RestSharp.RestClient(diaChi);

                    client.Timeout = 60000;
                    var request = new RestSharp.RestRequest
                    {
                        Resource = "/LuuLuongPhuongTienCount",
                        Method = RestSharp.Method.POST
                    };
                    //request.AddHeader("Content-Type", "application/json; charset=utf-8");
                    //request.RequestFormat = DataFormat.Json;


                    List<ObjectLuuLuongSearch> listRequests = new List<ObjectLuuLuongSearch>();

                    for (int i = 0; i < soGio; i++)
                    {
                        DateTime dateFrom_ = dateFrom_BS.AddHours(i);

                        DateTime dateTo_ = dateFrom_.AddHours(1).AddSeconds(-1);
                        if (i == soGio - 1)
                            dateTo_ = dateTo_BS;
                        //if (dateTo_.Date == dateTo_BS.Date)
                        //    dateTo_ = dateTo_BS;

                        string tenBang = "tbleventbs_" + dateFrom_.ToString("yyyy_MM");

                        ObjectLuuLuongSearch ttRequet = new ObjectLuuLuongSearch();
                        ttRequet.tenBang = tenBang;
                        ttRequet.dateFrom = dateFrom_.ToString("yyyy-MM-ddTHH:mm:ss");
                        ttRequet.dateTo = dateTo_.ToString("yyyy-MM-ddTHH:mm:ss");
                        ttRequet.indexGio = i;

                        listRequests.Add(ttRequet);
                    }

                    ObjectRequestLuuLuongSearch ttRequet_sent = new ObjectRequestLuuLuongSearch();

                    ttRequet_sent.listRequestLuuLuongs = listRequests;
                    //string result_XaBon = JsonConvert.SerializeObject(listRequests, Formatting.Indented);
                    //Configuration.logger.Information(result_XaBon);

                    request.AddJsonBody(ttRequet_sent);
                    var response = client.Execute(request);

                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                  
                        if (response.Content.Length > 3)
                        {
                            List<ObjectResponseLuuLuongSearchCount> listTraLois = JsonConvert.DeserializeObject<List<ObjectResponseLuuLuongSearchCount>>(response.Content);
                            if (listTraLois.Count > 0)
                            {
                                //string result_XaBon2 = JsonConvert.SerializeObject(listTraLois, Formatting.Indented);
                                //Configuration.logger.Information(result_XaBon2);

                                //MessageBox.Show(listTraLois.Count.ToString());
                                for (int i = 0; i < diemGS_GiaoThong.Count; i++)
                                {
                                    DiemGiamSat diemgs = diemGS_GiaoThong[i];
                                    KetQuaSQLLuuLuongTheoGio ketQua = new KetQuaSQLLuuLuongTheoGio();
                                    for (int k = 0; k < 25; k++)
                                    {
                                        ketQua.listCountBS.Add(0);
                                    }
                                    ketQua.stt = ListKetQuaLuuLuongs.Count + 1;
                                    ketQua.vitri = diemgs.MoTaDiemGS;
                                    for (int j = 0; j < listTraLois.Count; j++)
                                    {
                                        if (diemgs.MaSoDiemGS == listTraLois[j].maSoDiemGS)
                                        {
                                            ketQua.listCountBS[listTraLois[j].indexGio] = listTraLois[j].count;
                                        }
                                    }
                                    ListKetQuaLuuLuongs.Add(ketQua);
                                }
                            }
                        }
                    }
                    else
                        MessageBox.Show("có lỗi kết nối với máy chủ");

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }                
            }
        }

        private void taiDuLieuTuSQL_Worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {    
                picLoading.Visible = false;
                if(ListKetQuaLuuLuongs.Count > 0)
                {
                    for (int i = 0; i < ListKetQuaLuuLuongs.Count; i++)
                    {
                        KetQuaSQLLuuLuongTheoGio ketQua = ListKetQuaLuuLuongs[i];

                        string g0 = ketQua.listCountBS[0].ToString("n0");
                        string g1 = ketQua.listCountBS[1].ToString("n0");
                        string g2 = ketQua.listCountBS[2].ToString("n0");
                        string g3 = ketQua.listCountBS[3].ToString("n0");
                        string g4 = ketQua.listCountBS[4].ToString("n0");
                        string g5 = ketQua.listCountBS[5].ToString("n0");
                        string g6 = ketQua.listCountBS[6].ToString("n0");
                        string g7 = ketQua.listCountBS[7].ToString("n0");
                        string g8 = ketQua.listCountBS[8].ToString("n0");
                        string g9 = ketQua.listCountBS[9].ToString("n0");
                        string g10 = ketQua.listCountBS[10].ToString("n0");
                        string g11 = ketQua.listCountBS[11].ToString("n0");
                        string g12 = ketQua.listCountBS[12].ToString("n0");
                        string g13 = ketQua.listCountBS[13].ToString("n0");
                        string g14 = ketQua.listCountBS[14].ToString("n0");
                        string g15 = ketQua.listCountBS[15].ToString("n0");
                        string g16 = ketQua.listCountBS[16].ToString("n0");
                        string g17 = ketQua.listCountBS[17].ToString("n0");
                        string g18 = ketQua.listCountBS[18].ToString("n0");
                        string g19 = ketQua.listCountBS[19].ToString("n0");
                        string g20 = ketQua.listCountBS[20].ToString("n0");
                        string g21 = ketQua.listCountBS[21].ToString("n0");
                        string g22 = ketQua.listCountBS[22].ToString("n0");
                        string g23 = ketQua.listCountBS[23].ToString("n0");

                        dataGridView.Rows.Add(i + 1, ketQua.vitri, g0, g1, g2, g3, g4, g5, g6, g7, g8, g9, g10, g11, g12, g13, g14, g15, g16, g17, g18, g19, g20, g21, g22, g23);
                    }

                    //dataGridView.Rows.Add("", "Tổng", tongXe2Banh.ToString("n0"), tongOto.ToString("n0"), tongXeTai.ToString("n0"), tongXeBuyt.ToString("n0"), (tongXe2Banh + tongOto + tongXeTai + tongXeBuyt).ToString("n0"));
                    //dataGridView.Rows[dataGridView.Rows.Count - 1].DefaultCellStyle.BackColor = Color.LightPink;
                }


            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnXuatExcell_Click(object sender, EventArgs e)
        {
            if (dataGridView.Rows.Count > 0)
            {
                ExportDGV.PrintTitle = "Báo cáo thống kê theo biển số lưu thông";
                ExportDGV.PrintTitleDetail1 = printTitle1;
                ExportDGV.PrintTitleDetail2 = printTitle2;
                ExportDGV.CompanyName = MainForm.configs.companyName;
                ExportDGV.CompanyAddress = MainForm.configs.companyAddress;
                ExportDGV.IsLanscape = true;
                ExportDGV.FastExport = false;
                ExportDGV.HeaderHeight = 30;
                ExportDGV.DisplayPrintOption = true;
                ExportDGV.PrintDateTime = false;
                ExportDGV.PrintNotice = false;
                ExportDGV.FitToPageWidth = false;
                ExportDGV.Export(dataGridView);
            }
        }

    }

    public class KetQuaSQLLuuLuongTheoGio
    {
        // constructor
        public KetQuaSQLLuuLuongTheoGio()
        {

        }
        public int stt = 0;
        public DateTime thoigian = DateTime.Now;
        public string vitri = "";
        public List<Int64> listCountBS = new List<long>();

    }
}
