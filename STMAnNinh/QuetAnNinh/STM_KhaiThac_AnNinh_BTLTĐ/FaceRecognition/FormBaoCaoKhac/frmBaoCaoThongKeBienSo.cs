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
    public partial class frmBaoCaoThongKeBienSo : Form
    {
        public frmBaoCaoThongKeBienSo()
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

        List<KetQuaSQLLuuLuong> ListKetQuaLuuLuongs = new List<KetQuaSQLLuuLuong>();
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
     
                dateFrom_BS = Convert.ToDateTime(dtpDateFrom.Value.ToString("yyyy/MM/dd") + " " + dtpTimeFrom.Value.ToString("HH:mm:ss"));
                dateTo_BS = Convert.ToDateTime(dtpDateTo.Value.ToString("yyyy/MM/dd") + " " + dtpTimeTo.Value.ToString("HH:mm:ss"));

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
                int soNgay = (int)(dateTo_BS - dateFrom_BS).TotalDays + 1;

                if (soNgay >= 0)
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


                    List<ObjectLuuLuongSearch> listRequests = new List<ObjectLuuLuongSearch>();

                    for (int i = 0; i < soNgay; i++)
                    {
                        DateTime dateFrom_ = dateFrom_BS.AddDays(i);
                        if (i == 0)
                            dateFrom_ = dateFrom_BS;
                        else
                            dateFrom_ = new DateTime(dateFrom_.Year, dateFrom_.Month, dateFrom_.Day, 0, 0, 0);

                        DateTime dateTo_ = new DateTime(dateFrom_.Year, dateFrom_.Month, dateFrom_.Day, 23, 59, 59);
                        if (i == soNgay - 1)
                            dateTo_ = dateTo_BS;
                        //if (dateTo_.Date == dateTo_BS.Date)
                        //    dateTo_ = dateTo_BS;

                        string tenBang = "tbleventbs_" + dateFrom_.ToString("yyyy_MM_dd");
                        for (int j = 0; j < diemGS_GiaoThong.Count; j++)
                        {
                            ObjectLuuLuongSearch ttRequet = new ObjectLuuLuongSearch();
                            ttRequet.tenBang = tenBang;
                            ttRequet.dateFrom = dateFrom_.ToString("yyyy-MM-ddTHH:mm:ss");
                            ttRequet.dateTo = dateTo_.ToString("yyyy-MM-ddTHH:mm:ss");
                            ttRequet.maSoDiemGS = diemGS_GiaoThong[j].MaSoDiemGS;
                            ttRequet.vitri = diemGS_GiaoThong[j].MoTaDiemGS;
                            listRequests.Add(ttRequet);
                        }
                       
                    }

                    ObjectRequestLuuLuongSearch ttRequet_sent = new ObjectRequestLuuLuongSearch();
                    ttRequet_sent.hesoquydoiSangGio = 1;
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
                                for (int i = 0; i < diemGS_GiaoThong.Count; i++)
                                {
                                    DiemGiamSat diemgs = diemGS_GiaoThong[i];
                                    KetQuaSQLLuuLuong ketQua = new KetQuaSQLLuuLuong();
                                    ketQua.stt = ListKetQuaLuuLuongs.Count + 1;
                                    ketQua.vitri = diemgs.MoTaDiemGS;
                                    for (int j = 0; j < listTraLois.Count; j++)
                                    {
                                        if(diemgs.MaSoDiemGS == listTraLois[j].maSoDiemGS)
                                        {
                                            ketQua.luuluongxe2banh += listTraLois[j].xehaibanh;
                                            ketQua.luuluongoto += listTraLois[j].oto;
                                            ketQua.luuluongxetai += listTraLois[j].xetai;
                                            ketQua.luuluongxebuyt += listTraLois[j].xebus;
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

            }
        }

        private void taiDuLieuTuSQL_Worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                Int64 tongXe2Banh = 0;
                Int64 tongOto = 0;
                Int64 tongXeTai = 0;
                Int64 tongXeBuyt = 0;
                picLoading.Visible = false;
                if(ListKetQuaLuuLuongs.Count > 0)
                {
                    for (int i = 0; i < ListKetQuaLuuLuongs.Count; i++)
                    {
                        KetQuaSQLLuuLuong ketQua = ListKetQuaLuuLuongs[i];
                        tongXe2Banh += ketQua.luuluongxe2banh;
                        tongOto += ketQua.luuluongoto;
                        tongXeTai += ketQua.luuluongxetai;
                        tongXeBuyt += ketQua.luuluongxebuyt;

                        dataGridView.Rows.Add(i+1, ketQua.vitri, ketQua.luuluongxe2banh.ToString("n0"), ketQua.luuluongoto.ToString("n0"), ketQua.luuluongxetai.ToString("n0"), ketQua.luuluongxebuyt.ToString("n0"), (ketQua.luuluongxe2banh + ketQua.luuluongoto + ketQua.luuluongxetai + ketQua.luuluongxebuyt).ToString("n0"));
                    }

                    dataGridView.Rows.Add("", "Tổng", tongXe2Banh.ToString("n0"), tongOto.ToString("n0"), tongXeTai.ToString("n0"), tongXeBuyt.ToString("n0"), (tongXe2Banh + tongOto + tongXeTai + tongXeBuyt).ToString("n0"));
                    dataGridView.Rows[dataGridView.Rows.Count - 1].DefaultCellStyle.BackColor = Color.LightPink;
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
}
