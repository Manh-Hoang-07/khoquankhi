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
    public partial class frmBaoCaoCacDiemPhatHienViPhamGT : Form
    {
        public frmBaoCaoCacDiemPhatHienViPhamGT()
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
            BaoCaoCacDiemViPhamGiaoThong();
            timer1.Start();
        }

        DiemGiamSatCollection diemGS_GiaoThong = new DiemGiamSatCollection();
        List<string> listTens = new List<string>();
        private void BaoCaoCacDiemViPhamGiaoThong()
        {
            try
            {
                MainForm.configs.LoadDiemGiamSat_GiaoThong(ref diemGS_GiaoThong);
                List<CanhBaoDiemVPGT> listKetQuas = new List<CanhBaoDiemVPGT>();
                for (int i = 0; i < diemGS_GiaoThong.Count; i++)
                {
                    CanhBaoDiemVPGT canhBaoDiemVPGT = new CanhBaoDiemVPGT();
                    canhBaoDiemVPGT.maSoDiemGS = diemGS_GiaoThong[i].MaSoDiemGS;
                    canhBaoDiemVPGT.vitri = diemGS_GiaoThong[i].MoTaDiemGS;
                    canhBaoDiemVPGT.linkRTSP = "rtsp://" + diemGS_GiaoThong[i].IPMayVMS + ":8554/view100/cam" + diemGS_GiaoThong[i].MaSoDiemGS;
                    listKetQuas.Add(canhBaoDiemVPGT);
                }
                dataGridView.Rows.Clear();
                DateTime dtTrungGian = DateTime.Now;
                DateTime dtFrom = new DateTime(dtTrungGian.Year, dtTrungGian.Month, dtTrungGian.Day, 0, 0, 0);
                DateTime dtTo = new DateTime(dtTrungGian.Year, dtTrungGian.Month, dtTrungGian.Day, 23, 59, 59);

                #region DenDo
                string tenBangDenDo = "tblEventRL_" + dtFrom.ToString("yyyy_M");         
                //bao cao den do
                string commandDenDo = "select count(id) as countID, MaSoDiemGS from " + tenBangDenDo + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by MaSoDiemGS";
                DataTable dt_dendo = MainForm.configs.databaseConnection.GetTable(commandDenDo);
                if (dt_dendo != null && dt_dendo.Rows.Count > 0)
                {
                    for (int i = 0; i < dt_dendo.Rows.Count; i++)
                    {
                        DataRow dtr = dt_dendo.Rows[i];
                        Int64 MaSoDiemGS = Convert.ToInt64(dtr["MaSoDiemGS"].ToString());
                        for (int j = 0; j < listKetQuas.Count; j++)
                        {
                            if(MaSoDiemGS == listKetQuas[j].maSoDiemGS)
                            {
                                listKetQuas[j].denxanhdo = Convert.ToInt64(dtr["countID"].ToString());
                                break;
                            }
                        }
                    }
                }
                #endregion

                #region DuongCam        
                string tenBangDuongCam = "tblEventVC_" + dtFrom.ToString("yyyy_M");  
                //bao cao den do
                string commandDuongCam = "select count(id) as countID, MaSoDiemGS from " + tenBangDuongCam + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by MaSoDiemGS";
                DataTable dt_DuongCam = MainForm.configs.databaseConnection.GetTable(commandDuongCam);
                if (dt_DuongCam != null && dt_DuongCam.Rows.Count > 0)
                {
                    for (int i = 0; i < dt_DuongCam.Rows.Count; i++)
                    {
                        DataRow dtr = dt_DuongCam.Rows[i];
                        Int64 MaSoDiemGS = Convert.ToInt64(dtr["MaSoDiemGS"].ToString());
                        for (int j = 0; j < listKetQuas.Count; j++)
                        {
                            if (MaSoDiemGS == listKetQuas[j].maSoDiemGS)
                            {
                                listKetQuas[j].duongcam = Convert.ToInt64(dtr["countID"].ToString());
                                break;
                            }
                        }
                    }
                }
                #endregion

                #region DeVach/SaiLa

                string tenBangDeVach = "tblEventDV_" + dtFrom.ToString("yyyy_M");
                //bao cao den do
                string commandDeVach = "select count(id) as countID, MaSoDiemGS from " + tenBangDeVach + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by MaSoDiemGS";
                DataTable dt_DeVach = MainForm.configs.databaseConnection.GetTable(commandDeVach);
                if (dt_DeVach != null && dt_DeVach.Rows.Count > 0)
                {
                    for (int i = 0; i < dt_DeVach.Rows.Count; i++)
                    {
                        DataRow dtr = dt_DeVach.Rows[i];
                        Int64 MaSoDiemGS = Convert.ToInt64(dtr["MaSoDiemGS"].ToString());
                        for (int j = 0; j < listKetQuas.Count; j++)
                        {
                            if (MaSoDiemGS == listKetQuas[j].maSoDiemGS)
                            {
                                listKetQuas[j].sailan = Convert.ToInt64(dtr["countID"].ToString());
                                break;
                            }
                        }
                    }
                }

                #endregion

                #region NguocChieu

                string tenBangNguocChieu = "tblEventNC_" + dtFrom.ToString("yyyy_M");
                //bao cao den do
                string commandNguocChieu = "select count(id) as countID, MaSoDiemGS from " + tenBangNguocChieu + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by MaSoDiemGS";
                DataTable dt_NguocChieu = MainForm.configs.databaseConnection.GetTable(commandNguocChieu);
                if (dt_NguocChieu != null && dt_NguocChieu.Rows.Count > 0)
                {
                    for (int i = 0; i < dt_NguocChieu.Rows.Count; i++)
                    {
                        DataRow dtr = dt_NguocChieu.Rows[i];
                        Int64 MaSoDiemGS = Convert.ToInt64(dtr["MaSoDiemGS"].ToString());
                        for (int j = 0; j < listKetQuas.Count; j++)
                        {
                            if (MaSoDiemGS == listKetQuas[j].maSoDiemGS)
                            {
                                listKetQuas[j].nguochieu = Convert.ToInt64(dtr["countID"].ToString());
                                break;
                            }
                        }
                    }
                }

                #endregion

                #region DungDo

                string tenBangDungDo = "tblEventDD_" + dtFrom.ToString("yyyy_M");
                //bao cao den do
                string commandDungDo = "select count(id) as countID, MaSoDiemGS from " + tenBangDungDo + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by MaSoDiemGS";
                DataTable dt_DungDo = MainForm.configs.databaseConnection.GetTable(commandDungDo);
                if (dt_DungDo != null && dt_DungDo.Rows.Count > 0)
                {
                    for (int i = 0; i < dt_DungDo.Rows.Count; i++)
                    {
                        DataRow dtr = dt_DungDo.Rows[i];
                        Int64 MaSoDiemGS = Convert.ToInt64(dtr["MaSoDiemGS"].ToString());
                        for (int j = 0; j < listKetQuas.Count; j++)
                        {
                            if (MaSoDiemGS == listKetQuas[j].maSoDiemGS)
                            {
                                listKetQuas[j].dungdo = Convert.ToInt64(dtr["countID"].ToString());
                                break;
                            }
                        }
                    }
                }

                #endregion

                #region MuBaoHiem

                string tenBangMuBaoHiem = "tblEventMBH_" + dtFrom.ToString("yyyy_M");
                //bao cao den do
                string commandMuBaoHiem = "select count(id) as countID, MaSoDiemGS from " + tenBangMuBaoHiem + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by MaSoDiemGS";
                DataTable dt_MuBaoHiem = MainForm.configs.databaseConnection.GetTable(commandMuBaoHiem);
                if (dt_MuBaoHiem != null && dt_MuBaoHiem.Rows.Count > 0)
                {
                    for (int i = 0; i < dt_MuBaoHiem.Rows.Count; i++)
                    {
                        DataRow dtr = dt_MuBaoHiem.Rows[i];
                        Int64 MaSoDiemGS = Convert.ToInt64(dtr["MaSoDiemGS"].ToString());
                        for (int j = 0; j < listKetQuas.Count; j++)
                        {
                            if (MaSoDiemGS == listKetQuas[j].maSoDiemGS)
                            {
                                listKetQuas[j].mubaohiem = Convert.ToInt64(dtr["countID"].ToString());
                                break;
                            }
                        }
                    }
                }

                #endregion

                #region QuaSoNguoi

                string tenBangQuaSoNguoi = "tblEventSoNguoi_" + dtFrom.ToString("yyyy_M");
                //bao cao den do
                string commandQuaSoNguoi = "select count(id) as countID, MaSoDiemGS from " + tenBangQuaSoNguoi + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by MaSoDiemGS";
                DataTable dt_QuaSoNguoi = MainForm.configs.databaseConnection.GetTable(commandQuaSoNguoi);
                if (dt_QuaSoNguoi != null && dt_QuaSoNguoi.Rows.Count > 0)
                {
                    for (int i = 0; i < dt_QuaSoNguoi.Rows.Count; i++)
                    {
                        DataRow dtr = dt_QuaSoNguoi.Rows[i];
                        Int64 MaSoDiemGS = Convert.ToInt64(dtr["MaSoDiemGS"].ToString());
                        for (int j = 0; j < listKetQuas.Count; j++)
                        {
                            if (MaSoDiemGS == listKetQuas[j].maSoDiemGS)
                            {
                                listKetQuas[j].quasonguoi = Convert.ToInt64(dtr["countID"].ToString());
                                break;
                            }
                        }
                    }
                }

                #endregion

                CanhBaoDiemVPGT canhBaoDiemVPGT_Tong = new CanhBaoDiemVPGT();
                for (int i = 0; i < listKetQuas.Count; i++)
                {
                    canhBaoDiemVPGT_Tong.denxanhdo += listKetQuas[i].denxanhdo;
                    canhBaoDiemVPGT_Tong.duongcam += listKetQuas[i].duongcam;
                    canhBaoDiemVPGT_Tong.sailan += listKetQuas[i].sailan;
                    canhBaoDiemVPGT_Tong.nguochieu += listKetQuas[i].nguochieu;
                    canhBaoDiemVPGT_Tong.dungdo += listKetQuas[i].dungdo;
                    canhBaoDiemVPGT_Tong.mubaohiem += listKetQuas[i].mubaohiem;
                    canhBaoDiemVPGT_Tong.quasonguoi += listKetQuas[i].quasonguoi;


                    dataGridView.Rows.Add(i+1, listKetQuas[i].vitri, listKetQuas[i].denxanhdo.ToString("n0"), listKetQuas[i].duongcam.ToString("n0"), listKetQuas[i].sailan.ToString("n0"), listKetQuas[i].nguochieu.ToString("n0"), listKetQuas[i].dungdo.ToString("n0"), listKetQuas[i].mubaohiem.ToString("n0"), listKetQuas[i].quasonguoi.ToString("n0"), listKetQuas[i].linkRTSP);
                }
                dataGridView.Rows.Add("", "Tổng", canhBaoDiemVPGT_Tong.denxanhdo.ToString("n0"), canhBaoDiemVPGT_Tong.duongcam.ToString("n0"), canhBaoDiemVPGT_Tong.sailan.ToString("n0"), canhBaoDiemVPGT_Tong.nguochieu.ToString("n0"), canhBaoDiemVPGT_Tong.dungdo.ToString("n0"), canhBaoDiemVPGT_Tong.mubaohiem.ToString("n0"), canhBaoDiemVPGT_Tong.quasonguoi.ToString("n0"),"");
                dataGridView.Rows[dataGridView.Rows.Count - 1].DefaultCellStyle.BackColor = Color.LightPink;

                lblTieuDeSoLuongVPLoaiPhuongTien.Text = "Số liệu cảnh báo vi phạm giao thông từ 0 giờ 0 phút đến " + DateTime.Now.ToString("HH") + " giờ " + DateTime.Now.ToString("mm") + " phút ngày " + DateTime.Now.ToString("dd/MM/yyyy");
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
                if (tenCam != "Tổng")
                {
                    ObjectCamera objectCamera = new ObjectCamera();
                    objectCamera.tenCam = tenCam;
                    objectCamera.linkRTSP = linkRTSP;
                    frmViewCamera frm = new frmViewCamera();
                    frm.objectCamera = objectCamera;
                    frm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
    }

    public class CanhBaoDiemVPGT
    {
        // constructor
        public CanhBaoDiemVPGT()
        {
            denxanhdo = 0;
            duongcam = 0;
            sailan = 0;
            nguochieu = 0;
            dungdo = 0;
            mubaohiem = 0;
            quasonguoi = 0;
            maSoDiemGS = -1;
            vitri = "";
            linkRTSP = "";
        }

        public Int64 denxanhdo { get; set; }
        public Int64 duongcam { get; set; }
        public Int64 sailan { get; set; }
        public Int64 nguochieu { get; set; }
        public Int64 dungdo { get; set; }
        public Int64 mubaohiem { get; set; }
        public Int64 quasonguoi { get; set; }
        public Int64 maSoDiemGS { get; set; }
        public string vitri { get; set; }
        public string linkRTSP { get; set; }

    }
}
