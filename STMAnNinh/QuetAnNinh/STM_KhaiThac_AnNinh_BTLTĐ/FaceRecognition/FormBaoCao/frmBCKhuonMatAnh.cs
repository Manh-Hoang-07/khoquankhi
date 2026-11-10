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
using System.ComponentModel.Design;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmBCKhuonMatAnh : Form
    {
        public frmBCKhuonMatAnh()
        {
            InitializeComponent();

        }
   
        public string TenVideo
        { 
            set 
            { 
                cbxHienThi.SelectedIndex = 3;
            }
        }

        public DateTime DateTimeFrom
        {
            set
            {
                dtpDateFrom.Value = value;
                dtpTimeFrom.Value = value;
            }
        }

        public DateTime DateTimeTo
        {
            set
            {
                dtpDateTo.Value = value;
                dtpTimeTo.Value = value;
            }
        }


        public bool isTimDuLieuXuLyVideo = false;
        bool xacNhanXoa = false;

        private void frmEventList_Load(object sender, EventArgs e)
        {
            if (MainForm.configs.dsNhom.Count > 0)
            {
                for (int i = 0; i < MainForm.configs.dsNhom.Count; i++)
                {
                    if (MainForm.configs.dsNhom[i] != "")
                        cboNhom.Items.Add(MainForm.configs.dsNhom[i]);
                }
                cboNhom.Items.Insert(0, StaticPool.language != "en-US" ? "Tất cả" : "All");
            }

            lblTieuDe.BackColor =
            lblDieuKienTimKiem.BackColor =
            StaticPool.SilverSeaColors.Color_PanelTop;

            dataGridView1.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;

            //DiemGiamSatCollection diemGS_GiaoThong = new DiemGiamSatCollection();
            //MainForm.configs.LoadDiemGiamSat_GiaoThong(ref diemGS_GiaoThong);
            //cbxCamera.Items.Clear();
            //cbxCamera.Items.Add("Tất cả");
            //for (int i = 0; i < diemGS_GiaoThong.Count; i++)
            //{
            //    cbxCamera.Items.Add(diemGS_GiaoThong[i].MoTaDiemGS);
            //}
            //cbxCamera.SelectedIndex = 0;

            MainForm.configs.LoadDiemGS();
            DiemGSCollection collectionDiemGS = MainForm.configs.diemGSs;
            for (int i = 0; i < collectionDiemGS.Count; i++)
            {
                cbxCamera.Items.Add(collectionDiemGS[i].TenDiemGS);
            }

            cbxHienThi.SelectedIndex = 0;
            if (isTimDuLieuXuLyVideo)
            {
                cbxHienThi.SelectedIndex = 5;
                btnRunReport_Click(null, null);
            }

            //SetDoubleBuffered(flpDoiChieu);
            cbxCamera.SelectedIndex = 0;
 
            cbxSapXep.SelectedIndex = 0;
            cbxHienThi.SelectedIndex = 0;
            cboKhauTrang.SelectedIndex = 0;
            cboKinh.SelectedIndex = 0;
        }

        private void cbxLoaiBaoCao_SelectedIndexChanged(object sender, EventArgs e)
        {
            dataGridView1.Columns[3].Visible = true;
            dataGridView1.Columns[4].Visible = true;
            panelKM.Visible = true;
            lblTieuDe.Text = StaticPool.language != "en-US" ? "Danh sách khuôn mặt" : "FACES";
        }


        #region Chọn KM từ Danh sách
        Int64 idNhanVien = -1;

        private void btnCanBo_Click(object sender, EventArgs e)
        {
            frmDanhSachNguoiCB frm = new frmDanhSachNguoiCB();
            frm.isChonNhanVien = true;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.nhanVien != null)
                {
                    txtTenNhanVienTimKiem.Text = frm.nhanVien.HoTen + StaticPool.language != "en-US" ? "; Mã số: " : ";Code: " + frm.nhanVien.MaSoNhanVien + StaticPool.language != "en-US" ? "; Phòng ban: " : ";Department: "+ frm.nhanVien.PhongBan;
                    idNhanVien = frm.nhanVien.ID;
                }
                else
                {
                    txtTenNhanVienTimKiem.Text = "";
                    idNhanVien = -1;
                }
            }
            else
                txtTenNhanVienTimKiem.Text = "";
        }
        #endregion

        string printTitle1 = "";
        string printTitle2 = ""; 
        string commandStringDK = "";
        List<TongHopTimKiemKhuonMat> dsTongHopKhuonMat = new List<TongHopTimKiemKhuonMat>();
        //List<DanhSachBaoCaoThumbnail2> dsChiTietKhuonMat = new List<DanhSachBaoCaoThumbnail2>();
        List<KetQuaObjectAI> dsChiTietKhuonMat = new List<KetQuaObjectAI>();

        List<ListDateTimeTimKiem> listDateTimeTimKiems = new List<ListDateTimeTimKiem>();
        private class TongHopTimKiemKhuonMat
        {
            // Constructor
            public TongHopTimKiemKhuonMat()
            {
                stt = 0;
                eventDateTime = DateTime.Now;
                countKhuonMat = 0;
                countKhuonMatNhanVien = 0;
                countKhuonMatKhac = 0;
                tenBangEvent = "";
            }

            public int stt { get; set; }
            public DateTime eventDateTime { get; set; }
            public int countKhuonMat { get; set; }
            public int countKhuonMatNhanVien { get; set; }
            public int countKhuonMatKhac { get; set; }
            public string tenBangEvent { get; set; }
        }


        bool isCoGomNhom = false;
        DateTime dateFrom_timkiem = DateTime.Now;
        DateTime dateTo_timkiem = DateTime.Now;

        //int chonHienThiBS = 0;
        string chonIsDoiChieuThanhCong_BS = "";

        string tencamtimkiem = "";

        int indexChonSapXep = 0;

        int chonKhauTrang = 0;//0-tat ca, 1-co,2-khong
        int chonKinh = 0;//0-tat ca, 1-kinh trang,2-kinh ram,3-trang+ram, 4-Khong kinh
        private void btnRunReport_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.Rows.Clear();
                xacNhanXoa = false;

                isCoGomNhom = chkGomNhom.Checked;
                chonKhauTrang = cboKhauTrang.SelectedIndex;
                chonKinh = cboKinh.SelectedIndex;

                dsChiTietKhuonMat.Clear();
                flpDoiChieu.Controls.Clear();

                if (timkiemWorker.IsBusy)
                    timkiemWorker.CancelAsync();
                listDateTimeTimKiems.Clear();
                indexChonSapXep = cbxSapXep.SelectedIndex;

                commandStringDK = "";
                if (txtTenNhanVienTimKiem.Text != "")
                    commandStringDK += " and IDNhanVien = " + idNhanVien;

                if (cbxCamera.SelectedIndex > 0)//không phải tất cả
                    commandStringDK += " and TenCam = N'" + cbxCamera.Text + "'";

                //Tất cả khuôn mặt          
                //Đối tượng cảnh báo
                //Đối tượng không cảnh báo       

                if (cbxHienThi.SelectedIndex == 0)//Tất cả khuôn mặt
                {

                }
                else if (cbxHienThi.SelectedIndex == 1)//Đối tượng cảnh báo
                {
                    commandStringDK += " and IsDoiChieuThanhCong = '1'";
                }
                else if (cbxHienThi.SelectedIndex == 2)//Đối tượng không cảnh báo
                {
                    commandStringDK += " and IsDoiChieuThanhCong = '0'";
                }

                if (chkGomNhom.Checked)
                    commandStringDK += " and CountLapLai <= 1";
                #region ĐK về nhóm
                if (cboNhom.SelectedIndex > 0)//không phải tất cả
                {
                    commandStringDK += " and MaKhongMoCua = N'" + cboNhom.Text + "'";
                }
                #endregion

                #region ĐK về Khẩu trang, Râu ria, Kính
                if (chonKhauTrang > 0)
                {
                    if (chonKhauTrang == 1)
                        commandStringDK += " and KhauTrang = 'khau_trang'";
                    else if (chonKhauTrang == 2)
                        commandStringDK += " and KhauTrang = ''";
                }
                if (chonKinh > 0)
                {
                    if (chonKinh == 1)
                        commandStringDK += " and DeoKinh = 'kinh'";
                    else if (chonKinh == 2)
                        commandStringDK += " and DeoKinh = 'kinh_ram'";
                    else if (chonKinh == 3)
                        commandStringDK += " and (DeoKinh = 'kinh' or DeoKinh = 'kinh_ram')";
                    else if (chonKinh == 4)
                        commandStringDK += " and DeoKinh = ''";
                }
                #endregion

                dsTongHopKhuonMat.Clear();
                dataGridView1.Rows.Clear();
                picLoading.Visible = true;


                dateFrom_timkiem = Convert.ToDateTime(dtpDateFrom.Value.ToString("yyyy/MM/dd") + " " + dtpTimeFrom.Value.ToString("HH:mm:ss"));
                dateTo_timkiem = Convert.ToDateTime(dtpDateTo.Value.ToString("yyyy/MM/dd") + " " + dtpTimeTo.Value.ToString("HH:mm:ss"));

                printTitle1 = printTitle1 = StaticPool.language != "en-US" ? "Từ " : "From " + dtpDateFrom.Value.ToString("dd/MM/yyyy HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dtpDateTo.Value.ToString("dd/MM/yyyy HH:mm:ss");
                printTitle2 = "";

                #region tinh toan so thang giua dieu kien tim kiem
                int soThangTimKiem = 0;
                bool isContinue = false;
                if (dateFrom_timkiem > dateTo_timkiem)
                {
                    isContinue = false;
                }
                else
                {
                    isContinue = true;
                    DateTime dateFrom1 = new DateTime(dateFrom_timkiem.Year, dateFrom_timkiem.Month, 1, 0, 0, 0);
                    DateTime dateTo1 = new DateTime(dateTo_timkiem.Year, dateTo_timkiem.Month, 1, 23, 59, 59);
                    while (dateTo1 > dateFrom1)
                    {
                        dateFrom1 = dateFrom1.AddMonths(1);
                        if (dateTo1 > dateFrom1)
                            soThangTimKiem++;
                    }
                }

                if (soThangTimKiem == 0)
                {
                    //tim trong cung 1 thang
                    ListDateTimeTimKiem timkiem = new ListDateTimeTimKiem();
                    timkiem.dateTimeFrom = dateFrom_timkiem;
                    timkiem.dateTimeTo = dateTo_timkiem;
                    listDateTimeTimKiems.Add(timkiem);
                }
                else if (soThangTimKiem == 1)
                {
                    //tim trong 2 thang
                    ListDateTimeTimKiem timkiem = new ListDateTimeTimKiem();
                    timkiem.dateTimeFrom = dateFrom_timkiem;
                    //ngay dau cua thang sau
                    DateTime ngayDauThangSau = new DateTime(dateFrom_timkiem.AddMonths(1).Year, dateFrom_timkiem.AddMonths(1).Month, 1, 23, 59, 59);
                    timkiem.dateTimeTo = ngayDauThangSau.AddDays(-1);
                    listDateTimeTimKiems.Add(timkiem);

                    ListDateTimeTimKiem timkiem1 = new ListDateTimeTimKiem();
                    timkiem1.dateTimeTo = dateTo_timkiem;
                    //ngay dau thang
                    timkiem1.dateTimeFrom = new DateTime(dateTo_timkiem.Year, dateTo_timkiem.Month, 1, 0, 0, 0);
                    listDateTimeTimKiems.Add(timkiem1);
                }
                else if (soThangTimKiem > 1)
                {
                    //tim trong thang đầu
                    ListDateTimeTimKiem timkiem = new ListDateTimeTimKiem();
                    timkiem.dateTimeFrom = dateFrom_timkiem;
                    //ngay dau cua thang sau
                    DateTime ngayDauThangSau = new DateTime(dateFrom_timkiem.AddMonths(1).Year, dateFrom_timkiem.AddMonths(1).Month, 1, 23, 59, 59);
                    timkiem.dateTimeTo = ngayDauThangSau.AddDays(-1);
                    listDateTimeTimKiems.Add(timkiem);

                    //các tháng tiếp theo
                    for (int i = 1; i < soThangTimKiem; i++)
                    {
                        ListDateTimeTimKiem timkiemNew = new ListDateTimeTimKiem();
                        timkiemNew.dateTimeFrom = new DateTime(dateFrom_timkiem.AddMonths(i).Year, dateFrom_timkiem.AddMonths(i).Month, 1, 0, 0, 0);
                        //ngay dau cua thang sau
                        DateTime ngayDauThangSauNew = new DateTime(timkiemNew.dateTimeFrom.AddMonths(1).Year, timkiemNew.dateTimeFrom.AddMonths(1).Month, 1, 23, 59, 59);
                        timkiemNew.dateTimeTo = ngayDauThangSauNew.AddDays(-1);
                        listDateTimeTimKiems.Add(timkiemNew);
                    }
                    //add them thang cuoi cung
                    ListDateTimeTimKiem timkiem1 = new ListDateTimeTimKiem();
                    timkiem1.dateTimeTo = dateTo_timkiem;
                    timkiem1.dateTimeFrom = new DateTime(dateTo_timkiem.Year, dateTo_timkiem.Month, 1, 0, 0, 0);
                    listDateTimeTimKiems.Add(timkiem1);
                }
                #endregion

                if (isContinue)
                {
                    if (!timkiemWorker.IsBusy)
                        timkiemWorker.RunWorkerAsync();
                }

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void HienDanhSachKhuonMat(DataGridViewRow row)
        {
            try
            {
                pageRows = MainForm.configs.soKhuonMatPhanTrang;

                if (loadKhuonMatWorker.IsBusy)
                    loadKhuonMatWorker.CancelAsync();

                picLoading2.Visible = true;

                dsChiTietKhuonMat.Clear();
                if (!loadKhuonMatWorker.IsBusy)
                    loadKhuonMatWorker.RunWorkerAsync();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                HienDanhSachKhuonMat(dataGridView1.CurrentRow);
            }
        }
        
        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            HienDanhSachKhuonMat(dataGridView1.CurrentRow);
        }
        
        private void dataGridView1_KeyUp(object sender, KeyEventArgs e)
        {
            HienDanhSachKhuonMat(dataGridView1.CurrentRow);
        }

        private void btnTien_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow.Index < dataGridView1.Rows.Count - 1)
            {
                dataGridView1.Rows[dataGridView1.CurrentRow.Index + 1].Selected = true;
                dataGridView1.CurrentCell = dataGridView1[0, dataGridView1.CurrentRow.Index + 1];

                HienDanhSachKhuonMat(dataGridView1.CurrentRow);
            }
        }

        private void btnLui_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow.Index > 0)
            {
                dataGridView1.Rows[dataGridView1.CurrentRow.Index - 1].Selected = true;
                dataGridView1.CurrentCell = dataGridView1[0, dataGridView1.CurrentRow.Index - 1];

                HienDanhSachKhuonMat(dataGridView1.CurrentRow);

            }
        }

        private void dataGridView1_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            try
            {
                if (dsTongHopKhuonMat.Count > e.RowIndex)
                {
                    if (e.ColumnIndex == 0)
                    {
                        e.Value = dsTongHopKhuonMat[e.RowIndex].stt.ToString("n0");
                    }
                    else if (e.ColumnIndex == 1)
                    {
                        e.Value = dsTongHopKhuonMat[e.RowIndex].eventDateTime.ToString("dd/MM/yyyy");
                    }
                    else if (e.ColumnIndex == 2)
                    {
                        DateTime dtTime = dsTongHopKhuonMat[e.RowIndex].eventDateTime;
                        DateTime dtFrom = new DateTime(dtTime.Year, dtTime.Month, dtTime.Day, 0, 0, 0);
                        DateTime dtTo = new DateTime(dtTime.Year, dtTime.Month, dtTime.Day, 23, 59, 59);
                        if (dtFrom.Date == dateFrom_timkiem.Date)
                            dtFrom = dateFrom_timkiem;
                        if (dtTo.Date == dateTo_timkiem.Date)
                            dtTo = dateTo_timkiem;

                        e.Value = dtFrom.ToString("HH:mm:ss") + " => " + dtTo.ToString("HH:mm:ss");
                    }
                    else if (e.ColumnIndex == 3)
                    {
                        e.Value = dsTongHopKhuonMat[e.RowIndex].countKhuonMatNhanVien.ToString("n0");
                    }
                    else if (e.ColumnIndex == 4)
                    {
                        e.Value = dsTongHopKhuonMat[e.RowIndex].countKhuonMatKhac.ToString("n0");
                    }
                    else if (e.ColumnIndex == 5)
                    {
                        e.Value = dsTongHopKhuonMat[e.RowIndex].countKhuonMat.ToString("n0");
                    }
                    else if (e.ColumnIndex == 6)
                    {
                        e.Value = dsTongHopKhuonMat[e.RowIndex].eventDateTime.ToString();
                    }
                    else if (e.ColumnIndex == 7)
                    {
                        e.Value = dsTongHopKhuonMat[e.RowIndex].tenBangEvent;
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }


        private void CopyFileAnh(string filePath)
        {
            try
            {
                if (System.IO.File.Exists(filePath))
                {
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        // create video source
                        string copyAdrress = saveFileDialog1.FileName;
                        System.IO.File.Copy(filePath, copyAdrress);
                    }
                }
            }
            catch (Exception ex)
            {
                //logger.Error(ex.ToString());
            }
        }

        private void timkiemWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    if (listDateTimeTimKiems.Count > 0)
                    {

                        for (int j = 0; j < listDateTimeTimKiems.Count; j++)
                        {
                            string bangDatabase = "tblEvent_" + listDateTimeTimKiems[j].dateTimeFrom.ToString("yyyy_MM");
                            string commandString = "select CAST(EventDateTime AS DATE), count(ID), IsDoiChieuThanhCong from " + bangDatabase + " where isXoaTam = '0' and EventDateTime >= '" + listDateTimeTimKiems[j].dateTimeFrom.ToString("yyyy-MM-dd HH:mm:ss") + "' and EventDateTime <= '" + listDateTimeTimKiems[j].dateTimeTo.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                            commandString += commandStringDK + " GROUP BY CAST(EventDateTime AS DATE), IsDoiChieuThanhCong ORDER BY CAST(EventDateTime AS DATE)";
                            if (isCoGomNhom)
                            {
                                commandString = "select CAST(EventDateTime AS DATE), count(ID), IsDoiChieuThanhCong from " + bangDatabase + " where isXoaTam = '0' and CountLapLai< 1 and EventDateTime >= '" + listDateTimeTimKiems[j].dateTimeFrom.ToString("yyyy-MM-dd HH:mm:ss") + "' and EventDateTime <= '" + listDateTimeTimKiems[j].dateTimeTo.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                                commandString += commandStringDK + " GROUP BY CAST(EventDateTime AS DATE), IsDoiChieuThanhCong ORDER BY CAST(EventDateTime AS DATE)";
                            }

                            DataTable table = MainForm.configs.GetTable(commandString);
                            if (table != null)
                            {
                                int numRows = table.Rows.Count;
                                if (numRows > 0)
                                {
                                    string lastEventDateTime = "";
                                    for (int index = 0; index < numRows; index++)
                                    {
                                        DataRow dtr = table.Rows[index];
                                        DateTime evDateTime = Convert.ToDateTime(dtr[0].ToString());
                                        bool isDoiChieuThanhCong = Convert.ToBoolean(dtr["IsDoiChieuThanhCong"].ToString());

                                        if (lastEventDateTime != evDateTime.ToString("dd/MM/yyyy"))
                                        {
                                            //them moi
                                            TongHopTimKiemKhuonMat biensobaocao = new TongHopTimKiemKhuonMat();
                                            biensobaocao.countKhuonMat = Convert.ToInt32(dtr[1].ToString());
                                            if (isDoiChieuThanhCong)
                                                biensobaocao.countKhuonMatNhanVien = Convert.ToInt32(dtr[1].ToString());
                                            else
                                                biensobaocao.countKhuonMatKhac = Convert.ToInt32(dtr[1].ToString());

                                            biensobaocao.eventDateTime = evDateTime;
                                            biensobaocao.stt = dsTongHopKhuonMat.Count + 1;
                                            if (biensobaocao.countKhuonMat > 0)
                                                dsTongHopKhuonMat.Add(biensobaocao);

                                            lastEventDateTime = evDateTime.ToString("dd/MM/yyyy");
                                        }
                                        else
                                        {
                                            dsTongHopKhuonMat[dsTongHopKhuonMat.Count - 1].countKhuonMat += Convert.ToInt32(dtr[1].ToString());
                                            //update
                                            if (isDoiChieuThanhCong)
                                            {
                                                dsTongHopKhuonMat[dsTongHopKhuonMat.Count - 1].countKhuonMatNhanVien = Convert.ToInt32(dtr[1].ToString());
                                            }
                                            else
                                                dsTongHopKhuonMat[dsTongHopKhuonMat.Count - 1].countKhuonMatKhac = Convert.ToInt32(dtr[1].ToString());
                                        }

                                    }
                                }
                                table.Dispose();
                            }
                        }


                    }
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
        }

        private void timkiemWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                dataGridView1.RowCount = dsTongHopKhuonMat.Count;
                dataGridView1.VirtualMode = true;
                picLoading.Visible = false;

                //hiện luôn ảnh của row đầu tiên
                if (dataGridView1.Rows.Count > 0 && dataGridView1.CurrentRow != null)
                {
                    HienDanhSachKhuonMat(dataGridView1.CurrentRow);
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void loadKhuonMatWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    string dateTimeFull = dataGridView1.CurrentRow.Cells["dateTimeFull"].Value.ToString();

                    if (dateTimeFull != null && dateTimeFull != "")
                    {
                        DateTime dtTime = Convert.ToDateTime(dateTimeFull);
                        DateTime dtFrom = new DateTime(dtTime.Year, dtTime.Month, dtTime.Day, 0, 0, 0);
                        DateTime dtTo = new DateTime(dtTime.Year, dtTime.Month, dtTime.Day, 23, 59, 29);
                        if (dtFrom.Date == dateFrom_timkiem.Date)
                            dtFrom = dateFrom_timkiem;
                        if (dtTo.Date == dateTo_timkiem.Date)
                            dtTo = dateTo_timkiem;

                        string commandString = "select ID, IPMayXuLy, EventDateTime, TenNhanVien, FileAnh, FileAnhTrungKhop, TenCam, MaKhongMoCua from tblEvent_" + dtFrom.ToString("yyyy_MM") + " where isXoaTam = '0' and EventDateTime >= '" + dtFrom.ToString("yyyy-MM-dd HH:mm:ss") + "' and CountLapLai < 1 and EventDateTime <= '" + dtTo.ToString("yyyy-MM-dd HH:mm:ss") + "'" + commandStringDK;
                        if (!isCoGomNhom)
                            commandString = "select ID, IPMayXuLy, EventDateTime, TenNhanVien, FileAnh, FileAnhTrungKhop, TenCam, MaKhongMoCua from tblEvent_" + dtFrom.ToString("yyyy_MM") + " where isXoaTam = '0' and EventDateTime >= '" + dtFrom.ToString("yyyy-MM-dd HH:mm:ss") + "' and EventDateTime <= '" + dtTo.ToString("yyyy-MM-dd HH:mm:ss") + "'" + commandStringDK;
                        if (indexChonSapXep == 0)
                            commandString += " order by EventDateTime desc";
                        else
                            commandString += " order by EventDateTime";

                        DataTable table = MainForm.configs.GetTable(commandString);
                        if (table != null)
                        {
                            int numRows = table.Rows.Count;
                            pagesCount = Convert.ToInt32(Math.Ceiling(numRows * 1.0 / pageRows));
                            if (numRows > 0)
                            {
                                for (int index = 0; index < numRows; index++)
                                {
                                    DataRow dtr = table.Rows[index];
                                    //add doi tuong cuoi
                                    

                                    KetQuaObjectAI chiTietKhuonMat = new KetQuaObjectAI();
       

                                    chiTietKhuonMat.LoaiBaoCao = "khuon_mat";
                                    //chiTietKhuonMat.IndexCam = Convert.ToInt32(dtr["indexCamera"].ToString());
                                    chiTietKhuonMat.TenCam = dtr["TenCam"].ToString();

                                    chiTietKhuonMat.EventDateTime = Convert.ToDateTime(dtr["EventDateTime"].ToString());
                                    //chiTietKhuonMat.MaSoDiemGS = Convert.ToInt32(dtr["CameraID"].ToString());

                                    //chiTietKhuonMat.IsDoiChieuOK = Convert.ToBoolean(dtr["IsDoiChieuThanhCong"].ToString());
                                    chiTietKhuonMat.IdEvent = Convert.ToInt64(dtr["ID"].ToString());

                                    chiTietKhuonMat.TenDoiTuong = dtr["TenNhanVien"].ToString();
                                    if (chiTietKhuonMat.TenDoiTuong != "")
                                        chiTietKhuonMat.IsDoiChieuOK = true;

                                    //chiTietKhuonMat.IdDoiTuong = idNhanVien;

                                    //chiTietKhuonMat.PhongBan = dtr["PhongBan"].ToString();
                                    //chiTietKhuonMat.ChucVu = dtr["ChucVu"].ToString();

                                    //chiTietKhuonMat.NamSinh =  dtr["NamSinh"].ToString(); 
                                    //chiTietKhuonMat.VuViec = dtr["VuViec"].ToString();
                                    //chiTietKhuonMat.BietDanh = dtr["BietDanh"].ToString();
                                    //chiTietKhuonMat.DoViCanCanhBao = dtr["DonViCanCanhBao"].ToString();
                                    //chiTietKhuonMat.DiaChi = dtr["DiaChi"].ToString(); ;
                                    chiTietKhuonMat.Nhom = dtr["MaKhongMoCua"].ToString();
                                    //chiTietKhuonMat.GhiChu = dtr["GhiChu"].ToString();

                                    //080915_674_Cam2_View100ID_94_94_1BBAI.jpg0.jpgKM.jpg
                                    //080915_674_Cam2_View100ID_94_94_1BBAI.jpg1.jpgDacDiemAI
                                    if (MainForm.configs.localReport)
                                    {
                                        chiTietKhuonMat.FileAnhTrungKhop = dtr["FileAnhTrungKhop"].ToString();
                                        chiTietKhuonMat.FileAnh = dtr["FileAnh"].ToString();

                                        chiTietKhuonMat.PathImageAIObj = dtr["FileAnh"].ToString();
                                        //chiTietKhuonMat.PathImageToanCanh = dtr["FileAnhGoc"].ToString();
                                        //chiTietKhuonMat.PathImageToanCanhVeHinh = dtr["FileAnh"].ToString() + ".VeHinhKM.jpg";
                                        //chiTietKhuonMat.PathAIDacTinhKM = dtr["FileAnh"].ToString().Replace("KM.jpg", "DacDiemAI");
                                    }
                                    else
                                    {
                                        //chiTietKhuonMat.FileAnhTrungKhop = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnhTrungKhop"].ToString(), dtr["IPMayXuLy"].ToString());
                                        chiTietKhuonMat.FileAnhTrungKhop = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnhTrungKhop"].ToString(), MainForm.configs.ipMayCATP);

                                        chiTietKhuonMat.FileAnh = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), dtr["IPMayXuLy"].ToString());

                                        chiTietKhuonMat.PathImageAIObj = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), dtr["IPMayXuLy"].ToString());
                                        //chiTietKhuonMat.PathImageToanCanh = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnhGoc"].ToString(), dtr["IPMayXuLy"].ToString());
                                        //chiTietKhuonMat.PathImageToanCanhVeHinh = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString() + ".VeHinhKM.jpg", dtr["IPMayXuLy"].ToString());
                                        //chiTietKhuonMat.PathAIDacTinhKM = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString().Replace("KM.jpg", "DacDiemAI"), dtr["IPMayXuLy"].ToString());

                                    }

                                    //chiTietKhuonMat.FaceRecX = Convert.ToInt32(dtr["FaceRecX"].ToString());
                                    //chiTietKhuonMat.FaceRecY = Convert.ToInt32(dtr["FaceRecY"].ToString());
                                    //chiTietKhuonMat.FaceRecWidth = Convert.ToInt32(dtr["FaceRecWidth"].ToString());
                                    //chiTietKhuonMat.FaceRecHeight = Convert.ToInt32(dtr["FaceRecHeight"].ToString());
                                    //chiTietKhuonMat.ListFaceRecs = dtr["ListRec"].ToString();

                                    //chiTietKhuonMat.MaKhongMoCua = dtr["MaKhongMoCua"].ToString();

                                    //if (dtr["IsMoCua"].ToString() != "")
                                    //{
                                    //    chiTietKhuonMat.IsMoCua = Convert.ToBoolean(dtr["IsMoCua"].ToString());

                                    //}

                                    //chiTietKhuonMat.GioiTinh = dtr["GioiTinh"].ToString();
                                    //chiTietKhuonMat.Tuoi =Convert.ToInt32( dtr["Tuoi"].ToString());

                                    //chiTietKhuonMat.CamXuc = dtr["CamXuc"].ToString();
                                    //chiTietKhuonMat.KhauTrang = dtr["KhauTrang"].ToString();
                                    //chiTietKhuonMat.DeoKinh = dtr["DeoKinh"].ToString();
                                    //chiTietKhuonMat.RauRia = dtr["RauRia"].ToString();

                                    chiTietKhuonMat.IpMayXuLy = dtr["IPMayXuLy"].ToString();


                                    //chiTietKhuonMat.RecBienSo = new Rectangle(chiTietKhuonMat.FaceRecX, chiTietKhuonMat.FaceRecY, chiTietKhuonMat.FaceRecWidth, chiTietKhuonMat.FaceRecHeight);

                                    //chiTietKhuonMat.KinhDo = dtr["KinhDo"].ToString();
                                    //chiTietKhuonMat.ViDo = dtr["ViDo"].ToString();
                                    //chiTietKhuonMat.MaUID = dtr["MaUID"].ToString();                          

                                    dsChiTietKhuonMat.Add(chiTietKhuonMat);
                                }
                            }
                        }
                        table.Dispose();

                    }
                }
                catch (Exception ex)
                {
                    //MessageBox.Show(ex.ToString());
                    Configuration.logger.Error(ex.ToString());
                }
            }
        }

        private void loadKhuonMatWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                tongsoViPham = dsChiTietKhuonMat.Count;
                picLoading2.Visible = false;

                currentPage = 1;
                refreshPagination();
                rebindGridForPageChange();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                //logger.Error(ex.ToString());
            }
        }

        #region che do phan trang
        private int tongsoViPham = 0;
        private int currentPage = 1;
        private int pagesCount = 1;
        private int pageRows = 30;
        private void rebindGridForPageChange()
        {
            try
            {
                //dataGridView1.Rows.Clear();
                flpDoiChieu.Controls.Clear();
                flpDoiChieu.WrapContents = true;
                flpDoiChieu.AutoScroll = true;
                //Rebinding the Datagridview with data
                int datasourcestartIndex = (currentPage - 1) * pageRows;
                for (int i = datasourcestartIndex; i < datasourcestartIndex + pageRows; i++)
                {
                    if (i >= dsChiTietKhuonMat.Count)
                        break;

                    KetQuaObjectAI chiTietKhuonMat = dsChiTietKhuonMat[i];
                    if (chiTietKhuonMat.TenDoiTuong != "")
                    {
                        // Trường hợp khuôn mặt giống
                        if (MainForm.configs.isHienKemAnhDangKy)
                        {
                            panelKhuonMat2Anh faceInfo = new panelKhuonMat2Anh();

                            faceInfo.ObjectKM = chiTietKhuonMat;

                            flpDoiChieu.Controls.Add(faceInfo);
                        }
                        else
                        {
                            panelKhuonMat1Anh faceInfo = new panelKhuonMat1Anh();
                            faceInfo.ObjectKM = chiTietKhuonMat;

                            flpDoiChieu.Controls.Add(faceInfo);
                        }
                    }
                    else
                    {
                        // Trường hợp khuôn mặt không giống
                        panelKhuonMat1Anh faceInfo = new panelKhuonMat1Anh();
                        faceInfo.ObjectKM = chiTietKhuonMat;

                        faceInfo.Tag = i;

                        //if (chiTietKhuonMat.MaKhongMoCua.Contains("999"))
                        //    faceInfo.IsGiaMao = true;

                        //if (btnHienLuaChon.Text == "Ẩn lựa chọn")
                        //{
                        //    faceInfo.HienLuaChon = true;
                        //}

                        flpDoiChieu.Controls.Add(faceInfo);
                    }

                }
                //UpdateStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                //logger.Error(ex.ToString());
            }
        }

        //Method that handles the pagination button clicks
        private void ToolStripButtonClick(object sender, EventArgs e)
        {
            try
            {
                ToolStripButton ToolStripButton = ((ToolStripButton)sender);

                //Determining the current page
                if (ToolStripButton == btnBackward)
                    currentPage--;
                else if (ToolStripButton == btnForward)
                    currentPage++;
                else if (ToolStripButton == btnLast)
                    currentPage = pagesCount;
                else if (ToolStripButton == btnFirst)
                    currentPage = 1;
                else
                    currentPage = Convert.ToInt32(ToolStripButton.Text, CultureInfo.InvariantCulture);

                if (currentPage < 1)
                    currentPage = 1;
                else if (currentPage > pagesCount)
                    currentPage = pagesCount;

                //Rebind the Datagridview with the data.
                rebindGridForPageChange();

                //Change the pagiantions buttons according to page number
                refreshPagination();
            }
            catch (Exception)
            { }
        }

        private void refreshPagination()
        {
            ToolStripButton[] items = new ToolStripButton[] { toolStripButton1, toolStripButton2, toolStripButton3, toolStripButton4, toolStripButton5 };

            //pageStartIndex contains the first button number of pagination.
            int pageStartIndex = 1;

            if (pagesCount > 5 && currentPage > 2)
                pageStartIndex = currentPage - 2;

            if (pagesCount > 5 && currentPage > pagesCount - 2)
                pageStartIndex = pagesCount - 4;

            for (int i = pageStartIndex; i < pageStartIndex + 5; i++)
            {
                if (i > pagesCount)
                {
                    items[i - pageStartIndex].Visible = false;
                }
                else
                {
                    items[i - pageStartIndex].Visible = true;

                    //Changing the page numbers
                    items[i - pageStartIndex].Text = i.ToString(CultureInfo.InvariantCulture);
                    if (items[i - pageStartIndex].Text == currentPage.ToString())
                    {
                        items[i - pageStartIndex].BackColor = Color.Green;
                    }
                    else items[i - pageStartIndex].BackColor = Color.White;
                }
            }

            //Enabling or Disalbing pagination first, last, previous , next buttons
            if (currentPage == 1)
                btnBackward.Enabled = btnFirst.Enabled = false;
            else
                btnBackward.Enabled = btnFirst.Enabled = true;

            if (currentPage == pagesCount)
                btnForward.Enabled = btnLast.Enabled = false;
            else
                btnForward.Enabled = btnLast.Enabled = true;
        }

        #endregion

        

        private void btnHienLuaChon_Click(object sender, EventArgs e)
        {
            try
            {
                string btn = StaticPool.language != "en-US" ? "Hiện lựa chọn" : "Show option";
                if (btnHienLuaChon.Text == btn)
                {
                    foreach (Control item in flpDoiChieu.Controls)
                    {
                       if (item is panelKhuonMat1Anh)
                        {
                            ((panelKhuonMat1Anh)item).HienLuaChon = true;
                            ((panelKhuonMat1Anh)item).IsChon = false;
                        }
                    }

                    btnHienLuaChon.Text = StaticPool.language != "en-US" ? "Ẩn lựa chọn" : "Hide option";
                    btnThemAnhHangLoat.Visible = true;
                }
                else
                {
                    foreach (Control item in flpDoiChieu.Controls)
                    {
                       if (item is panelKhuonMat1Anh)
                        {
                            ((panelKhuonMat1Anh)item).HienLuaChon = false;
                            ((panelKhuonMat1Anh)item).IsChon = false;
                        }
                    }

                    btnHienLuaChon.Text = StaticPool.language != "en-US" ? "Hiện lựa chọn" : "Show option";
                    btnThemAnhHangLoat.Visible = false;
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnThemAnhHangLoat_Click(object sender, EventArgs e)
        {
            try
            {
                if (MainForm.configs.currentUser == null)
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn chưa đăng nhập" : "Not Logged In";
                    frm.ShowDialog();
                    return;
                }
                else
                {
                    if (MainForm.configs.currentUser.QuanLyNhanVien.Contains("Sua=True"))
                    {
                        string tienTo = "NV_";
                        DateTime now = MainForm.configs.GetDateTimeFromServer();
                        List<string> listFileAnhBSNhanh = new List<string>();
                        for (int i = 0; i < flpDoiChieu.Controls.Count; i++)
                        {
                            Control item = flpDoiChieu.Controls[i];
                            
                            
                            string imageFileAnhKM = "";
                            string imageFileAnhGoc = "";
                            string fileDactinh = "";
                           if (item is panelKhuonMat1Anh)
                            {
                                if (((panelKhuonMat1Anh)item).IsChon)
                                {
                                    //080915_674_Cam2_View100ID_94_94_1BBAI.jpg
                                    //080915_674_Cam2_View100ID_94_94_1BBAI.jpg.VeHinhKM.jpg
                                    //080915_674_Cam2_View100ID_94_94_1BBAI.jpg0.jpgKM.jpg
                                    //080915_674_Cam2_View100ID_94_94_1BBAI.jpg0.jpgDacDiemAI

                                    imageFileAnhKM = ((panelKhuonMat1Anh)item).ObjectKM.PathImageAIObj;
                                    imageFileAnhGoc = ((panelKhuonMat1Anh)item).ObjectKM.PathImageToanCanh;
                                    fileDactinh = ((panelKhuonMat1Anh)item).ObjectKM.PathAIDacTinhKM;
                                }
                            }

                            string pathFileAnh = "";
                            pathFileAnh = MainForm.configs.CreateImageFolder_DKXeThang() + "\\" + tienTo + i.ToString() + "_" + now.ToString("HH_mm_ss_tttt") + "_KhuonMat.jpg";
                            if (File.Exists(fileDactinh))
                            {
                                File.Copy(imageFileAnhGoc, pathFileAnh, true);
                                File.Copy(imageFileAnhKM, pathFileAnh + "KM.jpg", true);
                                File.Copy(fileDactinh, pathFileAnh + "DacDiemAI", true);

                                //frmDanhSachNhanVien frm = new frmDanhSachNhanVien();
                                //frm.fileAnhBoSungNhanh = imageFile;
                                //frm.ShowDialog();
                                listFileAnhBSNhanh.Add(pathFileAnh);
                            }
                        }
                        frmDanhSachNguoiCB frmNV = new frmDanhSachNguoiCB();
                        frmNV.listFileAnhBoSungNhanh = listFileAnhBSNhanh;
                        frmNV.ShowDialog();
                        //loai bo cac tich chon
                        for (int i = 0; i < flpDoiChieu.Controls.Count; i++)
                        {
                            Control item = flpDoiChieu.Controls[i];

                            if (item is panelKhuonMat1Anh)
                            {
                                if (((panelKhuonMat1Anh)item).IsChon)
                                {
                                    ((panelKhuonMat1Anh)item).IsChon = false;
                                }
                            }
                        }
                    }
                    else
                    {
                        frmMessage frm = new frmMessage();
                        frm.Message = StaticPool.language != "en-US" ?  "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
                        frm.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }

        }

        // if a key press
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            const int WM_KEYDOWN = 0x100;
            const int WM_SYSKEYDOWN = 0x104;


            if ((msg.Msg == WM_KEYDOWN) || (msg.Msg == WM_SYSKEYDOWN))
            {
                switch (keyData)
                {
                    case Keys.Enter:
                        btnRunReport_Click(null, null);
                        break;

                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void frmBCKhuonMatAnh_FormClosing(object sender, FormClosingEventArgs e)
        {
            timkiemWorker.CancelAsync();
            loadKhuonMatWorker.CancelAsync();
        }

    }

}
