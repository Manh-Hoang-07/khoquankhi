using Microsoft.Win32;
using Nest;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Controls;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Models;
using STM_KhaiThac_AnNinh.Models.AI;

namespace STM_KhaiThac_AnNinh.Forms.Reports
{
    public partial class frmBCAnNinhAnh : Form
    {
        private LoaiCanhBaoAnNinh loaiBaoCaoAnh = LoaiCanhBaoAnNinh.DamDong;
        private Size sizePanel = new Size(125, 150);
        public frmBCAnNinhAnh()
        {
            InitializeComponent();

        }


        /// <summary>Tên hiển thị của từng loại trong combo "Loại báo cáo" (theo bản OEM).</summary>
        private static string TenLoaiTrongCombo(LoaiCanhBaoAnNinh loai)
        {
            bool btltd = StaticPool.oemInfo == "BTLTD";
            switch (loai)
            {
                case LoaiCanhBaoAnNinh.DamDong: return "Cảnh báo đám đông";
                case LoaiCanhBaoAnNinh.VungCam: return "Người xâm nhập vùng cấm";
                case LoaiCanhBaoAnNinh.KhoiChay: return "Cảnh báo khói/cháy";
                case LoaiCanhBaoAnNinh.VungCamKM: return btltd ? "Xâm nhập vùng cấm (Khuôn mặt)" : "Người nằm xuống";
                case LoaiCanhBaoAnNinh.DanhNhau: return "Cảnh báo đánh nhau";
                default: return loai.ToString();
            }
        }

        private void GiaoDienBaoCaoAnhThumbnailTheoOemInfor()
        {
            if (AppState.configs.oemInfo == "PMH")
            {
                /*Fix luôn chức năng biển số*/
                cbxLoaiBaoCao.SelectedIndex = 1;
                cbxLoaiBaoCao.Enabled = false;
            }
            else if (AppState.configs.oemInfo == "MOBIFONE")
            {
                /*Fix luôn chức năng khuôn mặt*/
                cbxLoaiBaoCao.SelectedIndex = 0;
                cbxLoaiBaoCao.Enabled = false;
            }
        }
        private void frmBCAnNinhAnh_Load(object sender, EventArgs e)
        {
            StaticPool.NapComboLoaiAnNinh(cbxLoaiBaoCao, TenLoaiTrongCombo);
            lblTieuDe.BackColor = 
            lblDieuKienTimKiem.BackColor = 
            StaticPool.SilverSeaColors.Color_PanelTop;

            dataGridView1.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            dataGridView1.EnableDoubleBuffer();   // bớt nháy khi cuộn và nạp trang

            cbxLoaiBaoCao.SelectedIndex = 0;
            GiaoDienBaoCaoAnhThumbnailTheoOemInfor();

            cbxCamera.Items.Clear();
            cbxCamera.Items.Add(StaticPool.language != "en-US" ? "Tất cả" : "All");
            foreach (CameraItem cam in AppState.configs.LoadCameraItems())
                cbxCamera.Items.Add(cam);
            cbxCamera.SelectedIndex = 0;

            cbxCamera.SelectedIndex = 0;
            cbxSapXep.SelectedIndex = 0;

        }
        private void cbxLoaiBaoCao_SelectedIndexChanged(object sender, EventArgs e)
        {

            flpDoiChieu.Controls.ClearAndDispose();
            dataGridView1.Rows.Clear();
            cbxCamera.Items.Clear();
            cbxCamera.Items.Add(StaticPool.language != "en-US" ? "Tất cả" : "All");
            foreach (CameraItem cam in AppState.configs.LoadCameraItems())
                cbxCamera.Items.Add(cam);
            cbxCamera.SelectedIndex = 0;

            //Cảnh báo đám đông
            //Người xâm nhập vùng cấm
            dataGridView1.Columns[3].Visible = false;
            dataGridView1.Columns[4].Visible = false;

            if (StaticPool.oemInfo == "BTLTD")
            {
                if (cbxLoaiBaoCao.SelectedIndex == 2)
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "Khói cháy" : "Fire Smoke";
                else if (cbxLoaiBaoCao.SelectedIndex == 1)
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "Vùng cấm (Khuôn mặt)" : "PROHIBITED ZONE";
                else if (cbxLoaiBaoCao.SelectedIndex == 0)
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "Đám đông" : "CROWD";
                else if (cbxLoaiBaoCao.SelectedIndex == 3)
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "Vùng cấm" : "PROHIBITED ZONE";
            }
            else
            {
                if (cbxLoaiBaoCao.SelectedIndex == 2)
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "Đám đông" : "CROWD";
                else if (cbxLoaiBaoCao.SelectedIndex == 3)
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "VÙNG CẤM" : "PROHIBITED ZONE";
            }
               
        }

        DateTime dateFrom_timkiem = DateTime.Now;
        DateTime dateTo_timkiem = DateTime.Now;

        bool xacNhanXoa = false;
        string tencamtimkiem = "";
        int indexChonSapXep = 0;
        List<EventCond> commandStringDK = new List<EventCond>();

        private class TongHopTimKiemCBAnNinh
        {
            // Constructor
            public TongHopTimKiemCBAnNinh()
            {
                stt = 0;
                eventDateTime = DateTime.Now;
                countBienSo = 0;
                countBienSoGiong = 0;
                countBienSoKhac = 0;
                tenBangEvent = "";
            }

            public int stt { get; set; }
            public DateTime eventDateTime { get; set; }
            public int countBienSo { get; set; }
            public int countBienSoGiong { get; set; }
            public int countBienSoKhac { get; set; }
            public string tenBangEvent { get; set; }
        }

        List<TongHopTimKiemCBAnNinh> dsTongHopCBAnNinh = new List<TongHopTimKiemCBAnNinh>();
        List<KetQuaObjectAI> dsChiTietCBAnNinh = new List<KetQuaObjectAI>();
        List<ListDateTimeTimKiem> listDateTimeTimKiems = new List<ListDateTimeTimKiem>();



        private void btnRunReport_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.Rows.Clear();
                loaiBaoCaoAnh = (LoaiCanhBaoAnNinh)cbxLoaiBaoCao.SelectedIndex;
                xacNhanXoa = false;

                dsTongHopCBAnNinh.Clear();
                flpDoiChieu.Controls.ClearAndDispose();

                if (timkiemWorker.IsBusy)
                    timkiemWorker.CancelAsync();
                listDateTimeTimKiems.Clear();
                indexChonSapXep = cbxSapXep.SelectedIndex;


                commandStringDK = new List<EventCond>();

                if (cbxCamera.SelectedIndex > 0)//không phải tất cả
                {
                    commandStringDK.Add(new EventCond("indexCamera", "=", ((CameraItem)cbxCamera.SelectedItem).No));
                }

                dsTongHopCBAnNinh.Clear();
                dataGridView1.Rows.Clear();
                picLoading.Visible = true;


                dateFrom_timkiem = Convert.ToDateTime(dtpDateFrom.Value.ToString("yyyy/MM/dd") + " " + dtpTimeFrom.Value.ToString("HH:mm:ss"));
                dateTo_timkiem = Convert.ToDateTime(dtpDateTo.Value.ToString("yyyy/MM/dd") + " " + dtpTimeTo.Value.ToString("HH:mm:ss"));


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
                            string bangDatabase = StaticPool.BangSuKienCuaLoai(loaiBaoCaoAnh);
                            var dieuKien = new List<EventCond>(commandStringDK); dieuKien.Add(new EventCond("XacNhanXoa", "=", xacNhanXoa));
                            DataTable table = AppState.configs.Repo.Reports.CountByDate(bangDatabase, listDateTimeTimKiems[j].dateTimeFrom, listDateTimeTimKiems[j].dateTimeTo, dieuKien, false);

                            if (table != null)
                            {
                                int numRows = table.Rows.Count;
                                if (numRows > 0)
                                {
                                    for (int index = 0; index < numRows; index++)
                                    {
                                        DataRow dtr = table.Rows[index];
                                        TongHopTimKiemCBAnNinh baocaoCBAnNinh = new TongHopTimKiemCBAnNinh();
                                        baocaoCBAnNinh.countBienSo = Convert.ToInt32(dtr[1].ToString());
                                        baocaoCBAnNinh.eventDateTime = Convert.ToDateTime(dtr[0].ToString());
                                        baocaoCBAnNinh.stt = dsTongHopCBAnNinh.Count + 1;
                                        baocaoCBAnNinh.tenBangEvent = bangDatabase;
                                        if (baocaoCBAnNinh.countBienSo > 0)
                                        {
                                            dsTongHopCBAnNinh.Add(baocaoCBAnNinh);
                                        }
                                    }
                                }
                                table.Dispose();
                            }
                        }

                        if (dsTongHopCBAnNinh.Count > 0)
                        {
                            for (int i = 0; i < dsTongHopCBAnNinh.Count; i++)
                            {
                                dsTongHopCBAnNinh[i].countBienSoKhac = dsTongHopCBAnNinh[i].countBienSo;
                                dsTongHopCBAnNinh[i].countBienSoGiong = 0;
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
                dataGridView1.RowCount = dsTongHopCBAnNinh.Count;
                dataGridView1.VirtualMode = true;
                picLoading.Visible = false;

                //hiện luôn ảnh của row đầu tiên
                if (dataGridView1.Rows.Count > 0 && dataGridView1.CurrentRow != null)
                {
                    hienDanhSachCBAnNinh(dataGridView1.CurrentRow);
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void hienDanhSachCBAnNinh(DataGridViewRow row)
        {
            try
            {
                pageRows = AppState.configs.soKhuonMatPhanTrang;

                if (loadCBAnNinhWorker.IsBusy)
                {
                    loadCBAnNinhWorker.CancelAsync();
                }

                picLoadingAnh.Visible = true;
     
                dsChiTietCBAnNinh.Clear();
                if (!loadCBAnNinhWorker.IsBusy)
                {
                    loadCBAnNinhWorker.RunWorkerAsync();
                }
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
                hienDanhSachCBAnNinh(dataGridView1.CurrentRow);
            }
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            hienDanhSachCBAnNinh(dataGridView1.CurrentRow);
        }

        private void dataGridView1_KeyUp(object sender, KeyEventArgs e)
        {
            hienDanhSachCBAnNinh(dataGridView1.CurrentRow);
        }

        private void dataGridView1_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            try
            {
                // Thêm dữ liệu vào GridView
                if (dsTongHopCBAnNinh.Count > e.RowIndex)
                {
                    if (e.ColumnIndex == 0)
                    {
                        e.Value = dsTongHopCBAnNinh[e.RowIndex].stt.ToString("n0");
                    }
                    else if (e.ColumnIndex == 1)
                    {
                        e.Value = dsTongHopCBAnNinh[e.RowIndex].eventDateTime.ToString("dd/MM/yyyy");
                    }
                    else if (e.ColumnIndex == 2)
                    {
                        DateTime dtTime = dsTongHopCBAnNinh[e.RowIndex].eventDateTime;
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
                        e.Value = dsTongHopCBAnNinh[e.RowIndex].countBienSoGiong.ToString("n0");
                    }
                    else if (e.ColumnIndex == 4)
                    {
                        e.Value = dsTongHopCBAnNinh[e.RowIndex].countBienSoKhac.ToString("n0");
                    }
                    else if (e.ColumnIndex == 5)
                    {
                        e.Value = dsTongHopCBAnNinh[e.RowIndex].countBienSo.ToString("n0");
                    }
                    else if (e.ColumnIndex == 6)
                    {
                        e.Value = dsTongHopCBAnNinh[e.RowIndex].eventDateTime.ToString();
                    }
                    else if (e.ColumnIndex == 7)
                    {
                        e.Value = dsTongHopCBAnNinh[e.RowIndex].tenBangEvent;
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnTien_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow.Index < dataGridView1.Rows.Count - 1)
            {
                dataGridView1.Rows[dataGridView1.CurrentRow.Index + 1].Selected = true;
                dataGridView1.CurrentCell = dataGridView1[0, dataGridView1.CurrentRow.Index + 1];

                hienDanhSachCBAnNinh(dataGridView1.CurrentRow);
            }
        }

        private void btnLui_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow.Index > 0)
            {
                dataGridView1.Rows[dataGridView1.CurrentRow.Index - 1].Selected = true;
                dataGridView1.CurrentCell = dataGridView1[0, dataGridView1.CurrentRow.Index - 1];

                hienDanhSachCBAnNinh(dataGridView1.CurrentRow);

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
            }
        }





        #region BackgroundWorker load ảnh
        private void loadCBAnNinhWorker_DoWork(object sender, DoWorkEventArgs e)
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

                        string tenBang = dataGridView1.CurrentRow.Cells["BangEventColumn"].Value.ToString();
                        var dieuKien = new List<EventCond>(commandStringDK); dieuKien.Add(new EventCond("XacNhanXoa", "=", xacNhanXoa));
                        DataTable table = AppState.configs.Repo.Reports.Events(tenBang, dtFrom, dtTo, dieuKien, null, indexChonSapXep == 0);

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
                                    KetQuaObjectAI chiTietCBAnNinh = new KetQuaObjectAI();
                                    
                                    chiTietCBAnNinh.LoaiBaoCao = StaticPool.KhoaCuaLoai(loaiBaoCaoAnh);

                                    chiTietCBAnNinh.IdEvent = Convert.ToInt64(dtr["ID"].ToString());
                                    chiTietCBAnNinh.IndexCam = Convert.ToInt32(dtr["indexCamera"].ToString());
                                    chiTietCBAnNinh.TenCam = dtr["ViTri"].ToString();
                                    chiTietCBAnNinh.KinhDo = dtr["KinhDo"].ToString();
                                    chiTietCBAnNinh.ViDo = dtr["ViDo"].ToString();

                                    chiTietCBAnNinh.EventDateTime = Convert.ToDateTime(dtr["EventDateTime"].ToString());
                                    chiTietCBAnNinh.MaSoDiemGS = Convert.ToInt32(dtr["MaSoDiemGS"].ToString());

                                    chiTietCBAnNinh.IpMayXuLy = dtr["IPMayXuLy"].ToString();
                                    if (AppState.configs.localReport)
                                    {

                                        chiTietCBAnNinh.PathImageAIObj = dtr["FileAnh"].ToString() + ".jpg";
                                        chiTietCBAnNinh.PathImageToanCanh = dtr["FileAnhGoc"].ToString();
                                        chiTietCBAnNinh.PathImageToanCanhVeHinh = dtr["FileAnh"].ToString();
                                        if (loaiBaoCaoAnh == LoaiCanhBaoAnNinh.DanhNhau)
                                            chiTietCBAnNinh.PathImageAIObj = dtr["FileAnh"].ToString();
                                    }
                                    
                                    else
                                    {
                                        chiTietCBAnNinh.PathImageAIObj = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString() + ".jpg", dtr["IPMayXuLy"].ToString());
                                        chiTietCBAnNinh.PathImageToanCanh = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnhGoc"].ToString(), dtr["IPMayXuLy"].ToString());
                                        chiTietCBAnNinh.PathImageToanCanhVeHinh = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), dtr["IPMayXuLy"].ToString());

                                    }


                                    dsChiTietCBAnNinh.Add(chiTietCBAnNinh);
                                    

                                }
                            }
                        }
                        table.Dispose();
                    }
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
        }

        private void loadCBAnNinhWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                tongsoViPham = dsChiTietCBAnNinh.Count;
                picLoadingAnh.Visible = false;

                currentPage = 1;
                refreshPagination();
                rebindGridForPageChange();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        #endregion

        #region Phân trnag hiển thị ảnhg
        private int tongsoViPham = 0;
        private int currentPage = 1;
        private int pagesCount = 1;
        private int pageRows = 30;
        private void rebindGridForPageChange()
        {
            try
            {
                flpDoiChieu.Controls.ClearAndDispose();
                flpDoiChieu.WrapContents = true;
                flpDoiChieu.AutoScroll = true;
                //Rebinding the Datagridview with data
                int datasourcestartIndex = (currentPage - 1) * pageRows;
                for (int i = datasourcestartIndex; i < datasourcestartIndex + pageRows; i++)
                {
                    if (i >= dsChiTietCBAnNinh.Count)
                        break;

                    KetQuaObjectAI chiTietCBAnNinh = dsChiTietCBAnNinh[i];

                    //hiển thị panel danh sách khuôn mặt
                    panelAnNinh ucCanhBaoAnNinh = new panelAnNinh();
                    ucCanhBaoAnNinh.Size = sizePanel;
                    ucCanhBaoAnNinh.ObjectAN = chiTietCBAnNinh;
                    flpDoiChieu.Controls.Add(ucCanhBaoAnNinh);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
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


        private void btnSave_Click(object sender, EventArgs e)
        {
        }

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

        private void frmBCAnNinhAnh_FormClosing(object sender, FormClosingEventArgs e)
        {
            timkiemWorker.CancelAsync();
            loadCBAnNinhWorker.CancelAsync();
        }
    }

}
