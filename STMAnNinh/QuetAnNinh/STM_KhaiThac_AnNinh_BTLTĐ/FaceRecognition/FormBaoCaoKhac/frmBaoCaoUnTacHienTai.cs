using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using SilverSea.Untilities;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmBaoCaoUnTacHienTai : Form
    {
        public frmBaoCaoUnTacHienTai()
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
        private void frmBaoCaoLog_Load(object sender, EventArgs e)
        {
            dataGridView.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            btnRefesh_Click(null, null);                
        }
        private string printTitle1 = "";
        private string printTitle2 = "";

        private void btnRefesh_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            BieuDoLuuLuongTucThoi_CallAPI_TrucTiep();
            timer1.Start();
        }

        DiemGiamSatCollection diemGS_GiaoThong = new DiemGiamSatCollection();
        List<string> listTens = new List<string>();
        private void BieuDoLuuLuongTucThoi_CallAPI_TrucTiep()
        {
            try
            {
                MainForm.configs.LoadDiemGiamSat_GiaoThong(ref diemGS_GiaoThong);
                dataGridView.Rows.Clear();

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
                for (int i = 0; i < diemGS_GiaoThong.Count; i++)
                {
                    ObjectLuuLuongSearch ttRequet = new ObjectLuuLuongSearch();
                    ttRequet.tenBang = "tbleventbs_" + DateTime.Now.ToString("yyyy_MM");
                    ttRequet.dateFrom = DateTime.Now.AddMinutes(-soPhutLuiLai).ToString("yyyy-MM-ddTHH:mm:ss");
                    ttRequet.dateTo = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");
                    ttRequet.maSoDiemGS = diemGS_GiaoThong[i].MaSoDiemGS;
                    ttRequet.vitri = diemGS_GiaoThong[i].MoTaDiemGS;
                    listRequests.Add(ttRequet);
                }

                ObjectRequestLuuLuongSearch ttRequet_sent = new ObjectRequestLuuLuongSearch();
                ttRequet_sent.hesoquydoiSangGio = 60 / soPhutLuiLai;
                ttRequet_sent.listRequestLuuLuongs = listRequests;

                string result_XaBon = JsonConvert.SerializeObject(listRequests, Formatting.Indented);
              
                request.AddJsonBody(ttRequet_sent);
                var response = client.Execute(request);

                int count_untac = 0;
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {        
                    if (response.Content.Length > 3)
                    {
                      
                        List<ObjectResponseLuuLuongSearch> listTraLois = JsonConvert.DeserializeObject<List<ObjectResponseLuuLuongSearch>>(response.Content);
                        if (listTraLois.Count > 0)
                        {
                            for (int i = 0; i < listTraLois.Count; i++)
                            {
                                Int64 countTongXe = listTraLois[i].xehaibanh + listTraLois[i].oto + listTraLois[i].xetai + listTraLois[i].xebus;
                                Int64 gioiHanLuuLuong = 1000;
                                string linkRTSP = "";
                                try
                                {
                                    if (diemGS_GiaoThong[i] != null)
                                    {
                                        gioiHanLuuLuong = diemGS_GiaoThong[i].GioiHanLuuLuong;
                                        linkRTSP = "rtsp://" + diemGS_GiaoThong[i].IPMayVMS + ":8554/view100/cam" + diemGS_GiaoThong[i].MaSoDiemGS;
                                    }
                                }
                                catch (Exception)
                                {
                                 
                                }
                                string tinhTrang = "";
                                if (countTongXe > gioiHanLuuLuong)
                                {
                                    tinhTrang = "ùn tắc";
                                    count_untac++;
                                }

                                dataGridView.Rows.Add(i+1, listTraLois[i].vitri, listTraLois[i].xehaibanh, listTraLois[i].oto, listTraLois[i].xetai, listTraLois[i].xebus, countTongXe, gioiHanLuuLuong, tinhTrang, linkRTSP);
                                //doi mau
                                if(tinhTrang != "")
                                {
                                    dataGridView.Rows[dataGridView.Rows.Count - 1].DefaultCellStyle.BackColor = Color.LightPink;
                                }    
                                else
                                    dataGridView.Rows[dataGridView.Rows.Count - 1].DefaultCellStyle.BackColor = Color.White;
                            }                           
                        }
                    }
                }
                else
                    MessageBox.Show("có lỗi kết nối với máy chủ");

                lblTieuDeSoLuongVPLoaiPhuongTien.Text = "Thời gian " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + " số lượng ùn tắc: " + count_untac.ToString() + " vị trí.";
            }
            catch (Exception ex)
            {
          
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            btnRefesh_Click(null, null);
        }

        private void dataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string linkRTSP = dataGridView.CurrentRow.Cells["LinkRTSPColumn"].Value.ToString();
                string tenCam = dataGridView.CurrentRow.Cells["ViTriCamColumn"].Value.ToString();
                ObjectCamera objectCamera = new ObjectCamera();
                objectCamera.tenCam = tenCam;
                objectCamera.linkRTSP = linkRTSP;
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
