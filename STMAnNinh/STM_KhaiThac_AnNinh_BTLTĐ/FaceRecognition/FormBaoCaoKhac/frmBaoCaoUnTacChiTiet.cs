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
using Newtonsoft.Json;
using SilverSea.Untilities;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmBaoCaoUnTacChiTiet : Form
    {
        public frmBaoCaoUnTacChiTiet()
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

        List<int> listketQuaTraVe_MaSoDiemGS = new List<int>();
        private void btnDiemGiamSat_Click(object sender, EventArgs e)
        {
            lblDiaDiemGS.Text = "TẤT CẢ";
            listketQuaTraVe_MaSoDiemGS.Clear();
            frmChonDiemGiamSat frm = new frmChonDiemGiamSat();
            frm.diemGS_GiaoThong = diemGS_GiaoThong;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                lblDiaDiemGS.Text = frm.KetQuaTraVe;
                listketQuaTraVe_MaSoDiemGS = frm.ListketQuaTraVe;
                if (lblDiaDiemGS.Text == "" && listketQuaTraVe_MaSoDiemGS.Count > 1)
                {
                    lblDiaDiemGS.Text = "Chọn " + listketQuaTraVe_MaSoDiemGS.Count + " vị trí";
                }
                else
                {
                    DiemGiamSat diemGS = diemGS_GiaoThong.GetDiemGiamSatByMaSoDiemGS(listketQuaTraVe_MaSoDiemGS[0]);
                    lblDiaDiemGS.Text = diemGS.MoTaDiemGS + " hướng " + diemGS.MoTaHuongGS;
                }
            }
        }
        List<KetQuaSQLLuuLuong> ListKetQuaLuuLuongs = new List<KetQuaSQLLuuLuong>();
        List<ListDateTimeTimKiem> listDateTimeTimKiems = new List<ListDateTimeTimKiem>();
      
        private void btnFind_Click(object sender, EventArgs e)
        {
            try
            {
                ListKetQuaLuuLuongs.Clear();
                listDateTimeTimKiems.Clear();
                picLoading.Visible = true;
                toolStripPaging.Enabled = false;
                dataGridView.Rows.Clear();
     
                DateTime dateFrom = Convert.ToDateTime(dtpDateFrom.Value.ToString("yyyy/MM/dd") + " " + dtpTimeFrom.Value.ToString("HH:mm:ss"));
                DateTime dateTo = Convert.ToDateTime(dtpDateTo.Value.ToString("yyyy/MM/dd") + " " + dtpTimeTo.Value.ToString("HH:mm:ss"));

     
                             
                #region tinh so thang giua dateFrom va dateTo
                int soThangTimKiem = 0;
                bool isContinue = false;
                if (dateFrom > dateTo)
                {
                    isContinue = false;
                }
                else
                {
                    isContinue = true;
                    DateTime dateFrom1 = new DateTime(dateFrom.Year, dateFrom.Month, 1, 0, 0, 0);
                    DateTime dateTo1 = new DateTime(dateTo.Year, dateTo.Month, 1, 23, 59, 59);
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
                    timkiem.dateTimeFrom = dateFrom;
                    timkiem.dateTimeTo = dateTo;
                    listDateTimeTimKiems.Add(timkiem);
                }
                else if (soThangTimKiem == 1)
                {
                    //tim trong 2 thang
                    ListDateTimeTimKiem timkiem = new ListDateTimeTimKiem();
                    timkiem.dateTimeFrom = dateFrom;
                    //ngay dau cua thang sau
                    DateTime ngayDauThangSau = new DateTime(dateFrom.AddMonths(1).Year, dateFrom.AddMonths(1).Month, 1, 23, 59, 59);
                    timkiem.dateTimeTo = ngayDauThangSau.AddDays(-1);
                    listDateTimeTimKiems.Add(timkiem);

                    ListDateTimeTimKiem timkiem1 = new ListDateTimeTimKiem();
                    timkiem1.dateTimeTo = dateTo;
                    //ngay dau thang
                    timkiem1.dateTimeFrom = new DateTime(dateTo.Year, dateTo.Month, 1, 0, 0, 0);
                    listDateTimeTimKiems.Add(timkiem1);
                }
                else if (soThangTimKiem > 1)
                {
                    //tim trong thang đầu
                    ListDateTimeTimKiem timkiem = new ListDateTimeTimKiem();
                    timkiem.dateTimeFrom = dateFrom;
                    //ngay dau cua thang sau
                    DateTime ngayDauThangSau = new DateTime(dateFrom.AddMonths(1).Year, dateFrom.AddMonths(1).Month, 1, 23, 59, 59);
                    timkiem.dateTimeTo = ngayDauThangSau.AddDays(-1);
                    listDateTimeTimKiems.Add(timkiem);

                    //các tháng tiếp theo
                    for (int i = 1; i < soThangTimKiem; i++)
                    {
                        ListDateTimeTimKiem timkiemNew = new ListDateTimeTimKiem();
                        timkiemNew.dateTimeFrom = new DateTime(dateFrom.AddMonths(i).Year, dateFrom.AddMonths(i).Month, 1, 0, 0, 0);
                        //ngay dau cua thang sau
                        DateTime ngayDauThangSauNew = new DateTime(timkiemNew.dateTimeFrom.AddMonths(1).Year, timkiemNew.dateTimeFrom.AddMonths(1).Month, 1, 23, 59, 59);
                        timkiemNew.dateTimeTo = ngayDauThangSauNew.AddDays(-1);
                        listDateTimeTimKiems.Add(timkiemNew);
                    }
                    //add them thang cuoi cung
                    ListDateTimeTimKiem timkiem1 = new ListDateTimeTimKiem();
                    timkiem1.dateTimeTo = dateTo;
                    timkiem1.dateTimeFrom = new DateTime(dateTo.Year, dateTo.Month, 1, 0, 0, 0);
                    listDateTimeTimKiems.Add(timkiem1);
                }
                #endregion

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
                for (int i = 0; i < listDateTimeTimKiems.Count(); i++)
                {
                    DateTime dateFrom = listDateTimeTimKiems[i].dateTimeFrom;
                    DateTime dateTo = listDateTimeTimKiems[i].dateTimeTo;
                    string tenBang = "tblEventLuuLuong_" + dateFrom.ToString("yyyy_M");
                    //baocao(dateFrom, dateTo, ref totalBlackList, ref totalBlackList, isGioiHan, isTatCaDiemGS);
                    string conditionString = "select * from " + tenBang + " where NgayGio >= '" + dateFrom + "' and NgayGio <= '" + dateTo + "' order by NgayGio desc";

                    DataTable dt = MainForm.configs.databaseConnection.GetTable(conditionString);
                    if(dt != null && dt.Rows.Count > 0)
                    {
                        for (int j = 0; j < dt.Rows.Count; j++)
                        {
                            DataRow dtr = dt.Rows[j];
                            KetQuaSQLLuuLuong ketQuaSQLLuuLuong = new KetQuaSQLLuuLuong();
                            DateTime ngayGio = Convert.ToDateTime(dtr["NgayGio"].ToString());
                            int masoDiemGS = Convert.ToInt32(dtr["Cam1MasoDiemGS"].ToString());
                            if (listketQuaTraVe_MaSoDiemGS.Count == 0 || listketQuaTraVe_MaSoDiemGS.Contains(masoDiemGS))
                            {
                                ketQuaSQLLuuLuong = new KetQuaSQLLuuLuong();
                                ketQuaSQLLuuLuong.thoigian = ngayGio;
                                ketQuaSQLLuuLuong.luuluongxe2banh = Convert.ToInt32(dtr["Cam1XeHaiBanh"].ToString());
                                ketQuaSQLLuuLuong.luuluongoto = Convert.ToInt32(dtr["Cam1Oto"].ToString());
                                ketQuaSQLLuuLuong.luuluongxebuyt = Convert.ToInt32(dtr["Cam1XeBuyt"].ToString());
                                ketQuaSQLLuuLuong.luuluongxetai = Convert.ToInt32(dtr["Cam1XeTai"].ToString());
                                ketQuaSQLLuuLuong.luuluongtong = Convert.ToInt32(dtr["Cam1LuuLuongThucTe"].ToString());
                                ketQuaSQLLuuLuong.gioihan = Convert.ToInt32(dtr["Cam1LuuLuongGioiHan"].ToString());
                                if (ketQuaSQLLuuLuong.luuluongtong > ketQuaSQLLuuLuong.gioihan)
                                    ketQuaSQLLuuLuong.tinhtrang = "ùn tắc";
                                DiemGiamSat diemGS = diemGS_GiaoThong.GetDiemGiamSatByMaSoDiemGS(masoDiemGS);
                                if (diemGS != null)
                                    ketQuaSQLLuuLuong.vitri = diemGS.MoTaDiemGS;
                                ketQuaSQLLuuLuong.stt = ListKetQuaLuuLuongs.Count + 1;
                                ListKetQuaLuuLuongs.Add(ketQuaSQLLuuLuong);
                            }

                            masoDiemGS = Convert.ToInt32(dtr["Cam2MasoDiemGS"].ToString());
                            if (listketQuaTraVe_MaSoDiemGS.Count == 0 || listketQuaTraVe_MaSoDiemGS.Contains(masoDiemGS))
                            {
                                ketQuaSQLLuuLuong = new KetQuaSQLLuuLuong();
                                ketQuaSQLLuuLuong.thoigian = ngayGio;
                                ketQuaSQLLuuLuong.luuluongxe2banh = Convert.ToInt32(dtr["Cam2XeHaiBanh"].ToString());
                                ketQuaSQLLuuLuong.luuluongoto = Convert.ToInt32(dtr["Cam2Oto"].ToString());
                                ketQuaSQLLuuLuong.luuluongxebuyt = Convert.ToInt32(dtr["Cam2XeBuyt"].ToString());
                                ketQuaSQLLuuLuong.luuluongxetai = Convert.ToInt32(dtr["Cam2XeTai"].ToString());
                                ketQuaSQLLuuLuong.luuluongtong = Convert.ToInt32(dtr["Cam2LuuLuongThucTe"].ToString());
                                ketQuaSQLLuuLuong.gioihan = Convert.ToInt32(dtr["Cam2LuuLuongGioiHan"].ToString());
                                if (ketQuaSQLLuuLuong.luuluongtong > ketQuaSQLLuuLuong.gioihan)
                                    ketQuaSQLLuuLuong.tinhtrang = "ùn tắc";
                                DiemGiamSat diemGS = diemGS_GiaoThong.GetDiemGiamSatByMaSoDiemGS(masoDiemGS);
                                if (diemGS != null)
                                    ketQuaSQLLuuLuong.vitri = diemGS.MoTaDiemGS;
                                ketQuaSQLLuuLuong.stt = ListKetQuaLuuLuongs.Count + 1;
                                ListKetQuaLuuLuongs.Add(ketQuaSQLLuuLuong);
                            }

                            masoDiemGS = Convert.ToInt32(dtr["Cam3MasoDiemGS"].ToString());
                            if (listketQuaTraVe_MaSoDiemGS.Count == 0 || listketQuaTraVe_MaSoDiemGS.Contains(masoDiemGS))
                            {
                                ketQuaSQLLuuLuong = new KetQuaSQLLuuLuong();
                                ketQuaSQLLuuLuong.thoigian = ngayGio;
                                ketQuaSQLLuuLuong.luuluongxe2banh = Convert.ToInt32(dtr["Cam3XeHaiBanh"].ToString());
                                ketQuaSQLLuuLuong.luuluongoto = Convert.ToInt32(dtr["Cam3Oto"].ToString());
                                ketQuaSQLLuuLuong.luuluongxebuyt = Convert.ToInt32(dtr["Cam3XeBuyt"].ToString());
                                ketQuaSQLLuuLuong.luuluongxetai = Convert.ToInt32(dtr["Cam3XeTai"].ToString());
                                ketQuaSQLLuuLuong.luuluongtong = Convert.ToInt32(dtr["Cam3LuuLuongThucTe"].ToString());
                                ketQuaSQLLuuLuong.gioihan = Convert.ToInt32(dtr["Cam3LuuLuongGioiHan"].ToString());
                                if (ketQuaSQLLuuLuong.luuluongtong > ketQuaSQLLuuLuong.gioihan)
                                    ketQuaSQLLuuLuong.tinhtrang = "ùn tắc";
                                DiemGiamSat diemGS = diemGS_GiaoThong.GetDiemGiamSatByMaSoDiemGS(masoDiemGS);
                                if (diemGS != null)
                                    ketQuaSQLLuuLuong.vitri = diemGS.MoTaDiemGS;
                                ketQuaSQLLuuLuong.stt = ListKetQuaLuuLuongs.Count + 1;
                                ListKetQuaLuuLuongs.Add(ketQuaSQLLuuLuong);
                            }

                            masoDiemGS = Convert.ToInt32(dtr["Cam4MasoDiemGS"].ToString());
                            if (listketQuaTraVe_MaSoDiemGS.Count == 0 || listketQuaTraVe_MaSoDiemGS.Contains(masoDiemGS))
                            {
                                ketQuaSQLLuuLuong = new KetQuaSQLLuuLuong();
                                ketQuaSQLLuuLuong.thoigian = ngayGio;
                                ketQuaSQLLuuLuong.luuluongxe2banh = Convert.ToInt32(dtr["Cam4XeHaiBanh"].ToString());
                                ketQuaSQLLuuLuong.luuluongoto = Convert.ToInt32(dtr["Cam4Oto"].ToString());
                                ketQuaSQLLuuLuong.luuluongxebuyt = Convert.ToInt32(dtr["Cam4XeBuyt"].ToString());
                                ketQuaSQLLuuLuong.luuluongxetai = Convert.ToInt32(dtr["Cam4XeTai"].ToString());
                                ketQuaSQLLuuLuong.luuluongtong = Convert.ToInt32(dtr["Cam4LuuLuongThucTe"].ToString());
                                ketQuaSQLLuuLuong.gioihan = Convert.ToInt32(dtr["Cam4LuuLuongGioiHan"].ToString());
                                if (ketQuaSQLLuuLuong.luuluongtong > ketQuaSQLLuuLuong.gioihan)
                                    ketQuaSQLLuuLuong.tinhtrang = "ùn tắc";
                                DiemGiamSat diemGS = diemGS_GiaoThong.GetDiemGiamSatByMaSoDiemGS(masoDiemGS);
                                if (diemGS != null)
                                    ketQuaSQLLuuLuong.vitri = diemGS.MoTaDiemGS;
                                ketQuaSQLLuuLuong.stt = ListKetQuaLuuLuongs.Count + 1;
                                ListKetQuaLuuLuongs.Add(ketQuaSQLLuuLuong);
                            }

                            masoDiemGS = Convert.ToInt32(dtr["Cam5MasoDiemGS"].ToString());
                            if (listketQuaTraVe_MaSoDiemGS.Count == 0 || listketQuaTraVe_MaSoDiemGS.Contains(masoDiemGS))
                            {
                                ketQuaSQLLuuLuong = new KetQuaSQLLuuLuong();
                                ketQuaSQLLuuLuong.thoigian = ngayGio;
                                ketQuaSQLLuuLuong.luuluongxe2banh = Convert.ToInt32(dtr["Cam5XeHaiBanh"].ToString());
                                ketQuaSQLLuuLuong.luuluongoto = Convert.ToInt32(dtr["Cam5Oto"].ToString());
                                ketQuaSQLLuuLuong.luuluongxebuyt = Convert.ToInt32(dtr["Cam5XeBuyt"].ToString());
                                ketQuaSQLLuuLuong.luuluongxetai = Convert.ToInt32(dtr["Cam5XeTai"].ToString());
                                ketQuaSQLLuuLuong.luuluongtong = Convert.ToInt32(dtr["Cam5LuuLuongThucTe"].ToString());
                                ketQuaSQLLuuLuong.gioihan = Convert.ToInt32(dtr["Cam5LuuLuongGioiHan"].ToString());
                                if (ketQuaSQLLuuLuong.luuluongtong > ketQuaSQLLuuLuong.gioihan)
                                    ketQuaSQLLuuLuong.tinhtrang = "ùn tắc";
                                DiemGiamSat diemGS = diemGS_GiaoThong.GetDiemGiamSatByMaSoDiemGS(masoDiemGS);
                                if (diemGS != null)
                                    ketQuaSQLLuuLuong.vitri = diemGS.MoTaDiemGS;
                                ketQuaSQLLuuLuong.stt = ListKetQuaLuuLuongs.Count + 1;
                                ListKetQuaLuuLuongs.Add(ketQuaSQLLuuLuong);
                            }

                            masoDiemGS = Convert.ToInt32(dtr["Cam6MasoDiemGS"].ToString());
                            if (listketQuaTraVe_MaSoDiemGS.Count == 0 || listketQuaTraVe_MaSoDiemGS.Contains(masoDiemGS))
                            {
                                ketQuaSQLLuuLuong = new KetQuaSQLLuuLuong();
                                ketQuaSQLLuuLuong.thoigian = ngayGio;
                                ketQuaSQLLuuLuong.luuluongxe2banh = Convert.ToInt32(dtr["Cam6XeHaiBanh"].ToString());
                                ketQuaSQLLuuLuong.luuluongoto = Convert.ToInt32(dtr["Cam6Oto"].ToString());
                                ketQuaSQLLuuLuong.luuluongxebuyt = Convert.ToInt32(dtr["Cam6XeBuyt"].ToString());
                                ketQuaSQLLuuLuong.luuluongxetai = Convert.ToInt32(dtr["Cam6XeTai"].ToString());
                                ketQuaSQLLuuLuong.luuluongtong = Convert.ToInt32(dtr["Cam6LuuLuongThucTe"].ToString());
                                ketQuaSQLLuuLuong.gioihan = Convert.ToInt32(dtr["Cam6LuuLuongGioiHan"].ToString());
                                if (ketQuaSQLLuuLuong.luuluongtong > ketQuaSQLLuuLuong.gioihan)
                                    ketQuaSQLLuuLuong.tinhtrang = "ùn tắc";
                                DiemGiamSat diemGS = diemGS_GiaoThong.GetDiemGiamSatByMaSoDiemGS(masoDiemGS);
                                if (diemGS != null)
                                    ketQuaSQLLuuLuong.vitri = diemGS.MoTaDiemGS;
                                ketQuaSQLLuuLuong.stt = ListKetQuaLuuLuongs.Count + 1;
                                ListKetQuaLuuLuongs.Add(ketQuaSQLLuuLuong);
                            }

                            masoDiemGS = Convert.ToInt32(dtr["Cam7MasoDiemGS"].ToString());
                            if (listketQuaTraVe_MaSoDiemGS.Count == 0 || listketQuaTraVe_MaSoDiemGS.Contains(masoDiemGS))
                            {
                                ketQuaSQLLuuLuong = new KetQuaSQLLuuLuong();
                                ketQuaSQLLuuLuong.thoigian = ngayGio;
                                ketQuaSQLLuuLuong.luuluongxe2banh = Convert.ToInt32(dtr["Cam7XeHaiBanh"].ToString());
                                ketQuaSQLLuuLuong.luuluongoto = Convert.ToInt32(dtr["Cam7Oto"].ToString());
                                ketQuaSQLLuuLuong.luuluongxebuyt = Convert.ToInt32(dtr["Cam7XeBuyt"].ToString());
                                ketQuaSQLLuuLuong.luuluongxetai = Convert.ToInt32(dtr["Cam7XeTai"].ToString());
                                ketQuaSQLLuuLuong.luuluongtong = Convert.ToInt32(dtr["Cam7LuuLuongThucTe"].ToString());
                                ketQuaSQLLuuLuong.gioihan = Convert.ToInt32(dtr["Cam7LuuLuongGioiHan"].ToString());
                                if (ketQuaSQLLuuLuong.luuluongtong > ketQuaSQLLuuLuong.gioihan)
                                    ketQuaSQLLuuLuong.tinhtrang = "ùn tắc";
                                DiemGiamSat diemGS = diemGS_GiaoThong.GetDiemGiamSatByMaSoDiemGS(masoDiemGS);
                                if (diemGS != null)
                                    ketQuaSQLLuuLuong.vitri = diemGS.MoTaDiemGS;
                                ketQuaSQLLuuLuong.stt = ListKetQuaLuuLuongs.Count + 1;
                                ListKetQuaLuuLuongs.Add(ketQuaSQLLuuLuong);
                            }

                            masoDiemGS = Convert.ToInt32(dtr["Cam8MasoDiemGS"].ToString());
                            if (listketQuaTraVe_MaSoDiemGS.Count == 0 || listketQuaTraVe_MaSoDiemGS.Contains(masoDiemGS))
                            {
                                ketQuaSQLLuuLuong = new KetQuaSQLLuuLuong();
                                ketQuaSQLLuuLuong.thoigian = ngayGio;
                                ketQuaSQLLuuLuong.luuluongxe2banh = Convert.ToInt32(dtr["Cam8XeHaiBanh"].ToString());
                                ketQuaSQLLuuLuong.luuluongoto = Convert.ToInt32(dtr["Cam8Oto"].ToString());
                                ketQuaSQLLuuLuong.luuluongxebuyt = Convert.ToInt32(dtr["Cam8XeBuyt"].ToString());
                                ketQuaSQLLuuLuong.luuluongxetai = Convert.ToInt32(dtr["Cam8XeTai"].ToString());
                                ketQuaSQLLuuLuong.luuluongtong = Convert.ToInt32(dtr["Cam8LuuLuongThucTe"].ToString());
                                ketQuaSQLLuuLuong.gioihan = Convert.ToInt32(dtr["Cam8LuuLuongGioiHan"].ToString());
                                if (ketQuaSQLLuuLuong.luuluongtong > ketQuaSQLLuuLuong.gioihan)
                                    ketQuaSQLLuuLuong.tinhtrang = "ùn tắc";
                                DiemGiamSat diemGS = diemGS_GiaoThong.GetDiemGiamSatByMaSoDiemGS(masoDiemGS);
                                if (diemGS != null)
                                    ketQuaSQLLuuLuong.vitri = diemGS.MoTaDiemGS;
                                ketQuaSQLLuuLuong.stt = ListKetQuaLuuLuongs.Count + 1;
                                ListKetQuaLuuLuongs.Add(ketQuaSQLLuuLuong);
                            }

                            masoDiemGS = Convert.ToInt32(dtr["Cam9MasoDiemGS"].ToString());
                            if (listketQuaTraVe_MaSoDiemGS.Count == 0 || listketQuaTraVe_MaSoDiemGS.Contains(masoDiemGS))
                            {
                                ketQuaSQLLuuLuong = new KetQuaSQLLuuLuong();
                                ketQuaSQLLuuLuong.thoigian = ngayGio;
                                ketQuaSQLLuuLuong.luuluongxe2banh = Convert.ToInt32(dtr["Cam9XeHaiBanh"].ToString());
                                ketQuaSQLLuuLuong.luuluongoto = Convert.ToInt32(dtr["Cam9Oto"].ToString());
                                ketQuaSQLLuuLuong.luuluongxebuyt = Convert.ToInt32(dtr["Cam9XeBuyt"].ToString());
                                ketQuaSQLLuuLuong.luuluongxetai = Convert.ToInt32(dtr["Cam9XeTai"].ToString());
                                ketQuaSQLLuuLuong.luuluongtong = Convert.ToInt32(dtr["Cam9LuuLuongThucTe"].ToString());
                                ketQuaSQLLuuLuong.gioihan = Convert.ToInt32(dtr["Cam9LuuLuongGioiHan"].ToString());
                                if (ketQuaSQLLuuLuong.luuluongtong > ketQuaSQLLuuLuong.gioihan)
                                    ketQuaSQLLuuLuong.tinhtrang = "ùn tắc";
                                DiemGiamSat diemGS = diemGS_GiaoThong.GetDiemGiamSatByMaSoDiemGS(masoDiemGS);
                                if (diemGS != null)
                                    ketQuaSQLLuuLuong.vitri = diemGS.MoTaDiemGS;
                                ketQuaSQLLuuLuong.stt = ListKetQuaLuuLuongs.Count + 1;
                                ListKetQuaLuuLuongs.Add(ketQuaSQLLuuLuong);
                            }

                            masoDiemGS = Convert.ToInt32(dtr["Cam10MasoDiemGS"].ToString());
                            if (listketQuaTraVe_MaSoDiemGS.Count == 0 || listketQuaTraVe_MaSoDiemGS.Contains(masoDiemGS))
                            {
                                ketQuaSQLLuuLuong = new KetQuaSQLLuuLuong();
                                ketQuaSQLLuuLuong.thoigian = ngayGio;
                                ketQuaSQLLuuLuong.luuluongxe2banh = Convert.ToInt32(dtr["Cam10XeHaiBanh"].ToString());
                                ketQuaSQLLuuLuong.luuluongoto = Convert.ToInt32(dtr["Cam10Oto"].ToString());
                                ketQuaSQLLuuLuong.luuluongxebuyt = Convert.ToInt32(dtr["Cam10XeBuyt"].ToString());
                                ketQuaSQLLuuLuong.luuluongxetai = Convert.ToInt32(dtr["Cam10XeTai"].ToString());
                                ketQuaSQLLuuLuong.luuluongtong = Convert.ToInt32(dtr["Cam10LuuLuongThucTe"].ToString());
                                ketQuaSQLLuuLuong.gioihan = Convert.ToInt32(dtr["Cam10LuuLuongGioiHan"].ToString());
                                if (ketQuaSQLLuuLuong.luuluongtong > ketQuaSQLLuuLuong.gioihan)
                                    ketQuaSQLLuuLuong.tinhtrang = "ùn tắc";
                                DiemGiamSat diemGS = diemGS_GiaoThong.GetDiemGiamSatByMaSoDiemGS(masoDiemGS);
                                if (diemGS != null)
                                    ketQuaSQLLuuLuong.vitri = diemGS.MoTaDiemGS;
                                ketQuaSQLLuuLuong.stt = ListKetQuaLuuLuongs.Count + 1;
                                ListKetQuaLuuLuongs.Add(ketQuaSQLLuuLuong);
                            }
                        }
                    }
                }
              
             
         

                //if (ListViPhamRLs.Count > 0 && loaiSapXep > 0)
                //{
                //    if (loaiSapXep == 3)//theo số phieu bao tang dan
                //    {
                //        ListViPhamRLs = ListViPhamRLs.OrderBy(o => (o.soPhieuInPhieuBao)).ToList();
                //    }
                //    else if (loaiSapXep == 4)//theo số phieu bao giam dan
                //    {
                //        ListViPhamRLs = ListViPhamRLs.OrderByDescending(o => (o.soPhieuInPhieuBao)).ToList();
                //    }
                //}
            }
        }
        private int currentPage = 1;
        int pagesCount = 1;
        int pageRows = MainForm.configs.soKhuonMatPhanTrang;
        int tongsoViPham = 0;
        private void taiDuLieuTuSQL_Worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                picLoading.Visible = false;
                tongsoViPham = ListKetQuaLuuLuongs.Count;
                if (tongsoViPham > 0)
                {
                    toolStripPaging.Enabled = true;
                    pagesCount = Convert.ToInt32(Math.Ceiling(tongsoViPham * 1.0 / pageRows));
                }

                if (dataGridView.RowCount == 0)
                {
                    currentPage = 1;
                    refreshPagination();
                    rebindGridForPageChange();
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        private void rebindGridForPageChange()
        {
            try
            {
                dataGridView.Rows.Clear();
                //Rebinding the Datagridview with data
                int datasourcestartIndex = (currentPage - 1) * pageRows;
                for (int i = datasourcestartIndex; i < datasourcestartIndex + pageRows; i++)
                {
                    if (i >= ListKetQuaLuuLuongs.Count)
                        break;
                    KetQuaSQLLuuLuong listViPham = ListKetQuaLuuLuongs[i];

                    dataGridView.Rows.Add(listViPham.stt, listViPham.thoigian.ToString("dd/MM/yyyy HH:mm"), listViPham.vitri, listViPham.luuluongxe2banh, listViPham.luuluongoto, listViPham.luuluongxetai, listViPham.luuluongxebuyt, listViPham.luuluongtong, listViPham.gioihan, listViPham.tinhtrang);

                    if (listViPham.tinhtrang != "")
                        dataGridView.Rows[dataGridView.RowCount - 1].DefaultCellStyle.BackColor = Color.LightPink;
                    else
                        dataGridView.Rows[dataGridView.RowCount - 1].DefaultCellStyle.BackColor = Color.White;
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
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
            catch (Exception) { }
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

            for (int i = 0; i < toolStripPaging.Items.Count; i++)
            {
                if (toolStripPaging.Items[i].Text == currentPage.ToString())
                    toolStripPaging.Items[i].BackColor = Color.Green;
                else
                    toolStripPaging.Items[i].BackColor = Color.White;

            }
        }

        private void btnXuatExcell_Click(object sender, EventArgs e)
        {
            if (dataGridView.Rows.Count > 0)
            {
                ExportDGV.PrintTitle = "Báo cáo thống kê tình trạng lưu lượng";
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

        private void lblDiaDiemGS_MouseEnter(object sender, EventArgs e)
        {
            lblDiaDiemGS.BackColor = Color.Green;
        }

        private void lblDiaDiemGS_MouseLeave(object sender, EventArgs e)
        {
            lblDiaDiemGS.BackColor = Color.DarkGray;
        }

        private void cbxLoaiBaoCao_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }

    public class KetQuaSQLLuuLuong
    {
        // constructor
        public KetQuaSQLLuuLuong()
        {

        }
        public int stt = 0;
        public DateTime thoigian = DateTime.Now;
        public string vitri = "";
        public Int64 luuluongxe2banh = 0;
        public Int64 luuluongoto = 0;
        public Int64 luuluongxetai = 0;
        public Int64 luuluongxebuyt = 0;
        public Int64 luuluongtong = 0;
        public Int64 gioihan = 0;
        public string tinhtrang = "";
    }
}
