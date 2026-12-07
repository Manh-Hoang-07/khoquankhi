using Microsoft.Win32;
using Nest;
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
using STM_KhaiThac_AnNinh.Controls;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Models;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Models.Domain;
using STM_KhaiThac_AnNinh.Models.Results;

namespace STM_KhaiThac_AnNinh.Forms.Reports
{
    public partial class frmBCBienSoAnh : Form
    {
        public frmBCBienSoAnh()
        {
            InitializeComponent();


        }

        public bool isTimDuLieuXuLyVideo = false;
        public bool isDayManHinh = false;


        private void frmEventList_Load(object sender, EventArgs e)
        {
            lblTieuDe.BackColor =
            lblDieuKienTimKiem.BackColor =
            StaticPool.SilverSeaColors.Color_PanelTop;

            dataGridView.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            dataGridView.EnableDoubleBuffer();   // bớt nháy khi cuộn và nạp trang





            cbxCamera.Items.Clear();
            cbxCamera.Items.Add(StaticPool.language != "en-US" ? "Tất cả" : "All");
            var collectionDiemGS = AppState.configs.LoadCamera();

            for (int i = 0; i < collectionDiemGS.Count; i++)
            {
                cbxCamera.Items.Add(collectionDiemGS[i]);
            }
            if (isTimDuLieuXuLyVideo)
            {
                btnRunReport_Click(null, null);
            }


            cbxCamera.SelectedIndex = 0;
            cbxLoaiXe.SelectedIndex = 0;
            cbxMauBien.SelectedIndex = 0;
            cbxMauXe.SelectedIndex = 0;
            cbxHienThi_BS.SelectedIndex = 0;


            cbxSapXep.SelectedIndex = 0;

        }

        private void cbxLoaiBaoCao_SelectedIndexChanged(object sender, EventArgs e)
        {
            dataGridView.Columns[3].Visible = true;
            dataGridView.Columns[4].Visible = true;
            panelBS.Visible = true;

            lblTieuDe.Text = StaticPool.language != "en-US" ? "Danh sách biển số" : "List License plate";
            cbxCamera.Items.Clear();
            cbxCamera.Items.Add(StaticPool.language != "en-US" ? "Tất cả" : "All");
            DiemGiamSatCollection diemGS_GiaoThong = new DiemGiamSatCollection();
            AppState.configs.LoadDiemGiamSat_GiaoThong(ref diemGS_GiaoThong);
            for (int i = 0; i < diemGS_GiaoThong.Count; i++)
            {
                cbxCamera.Items.Add(diemGS_GiaoThong[i].MoTaDiemGS);
            }
            cbxCamera.SelectedIndex = 0;
        }


        DateTime dateFrom_timkiem = DateTime.Now;
        DateTime dateTo_timkiem = DateTime.Now;
        DateTime dateFrom_BS = DateTime.Now;
        DateTime dateTo_BS = DateTime.Now;
        int chonLoaiXe = 0;
        string biensotimkiem = "";
        string biensotimkiem_CoKyTuChu = "";//tìm bằng willcard khi gõ đẩy đủ biển số không hiện kết quả, chuyển sang search bằng match_phrase_prefix
        string xacNhanXoa = "false";
        string chonIsDoiChieuThanhCong_BS = "";
        string chonIsDungDinhDang_BS = "";
        string chonLoaiXeTimKiem = "";
        string chonLoaiXeOto = ""; //car/truck/bus/motor
        int[] chonLoaiXeTimKiem_term = new int[] { };
        string chonMauBienTimKiem = "";
        string chonMauXeTimKiem = "";
        string[] chonMauXeTimKiem_term = new string[] { };
        string tencamtimkiem = "";
        int indexChonSapXep = 0;

        private class TongHopTimKiemBienSo
        {
            // Constructor
            public TongHopTimKiemBienSo()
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

        List<TongHopTimKiemBienSo> dsTongHopBienSo = new List<TongHopTimKiemBienSo>();
        List<KetQuaObjectAI> dsChiTietBienSo = new List<KetQuaObjectAI>();
        List<ListDateTimeTimKiem> listDateTimeTimKiems = new List<ListDateTimeTimKiem>();

        private void btnRunReport_Click(object sender, EventArgs e)
        {
            try
            {
                
                chonLoaiXeTimKiem = "";
                chonLoaiXeOto = "";
                chonMauBienTimKiem = "";
                chonLoaiXeTimKiem_term = new int[] { };

                dataGridView.Rows.Clear();
                xacNhanXoa = "false";

                dsChiTietBienSo.Clear();
                flpDoiChieu.Controls.ClearAndDispose();

                if (timkiemWorker.IsBusy)
                    timkiemWorker.CancelAsync();
                listDateTimeTimKiems.Clear();
                indexChonSapXep = cbxSapXep.SelectedIndex;
                phienTimKiem++;

                dateFrom_BS = Convert.ToDateTime(dtpDateFrom.Value.ToString("yyyy/MM/dd") + " " + dtpTimeFrom.Value.ToString("HH:mm:ss"));
                dateTo_BS = Convert.ToDateTime(dtpDateTo.Value.ToString("yyyy/MM/dd") + " " + dtpTimeTo.Value.ToString("HH:mm:ss"));

                #region Chọn camera
                if (cbxCamera.SelectedIndex > 0)//không phải tất cả
                    tencamtimkiem = cbxCamera.Text;
                else
                    tencamtimkiem = "";
                #endregion

                #region Chọn Hiển thị 
                if (cbxHienThi_BS.SelectedIndex == 0)//tat ca
                {
                    xacNhanXoa = "false";
                    chonIsDoiChieuThanhCong_BS = "";
                }
                else if (cbxHienThi_BS.SelectedIndex == 1)//canh bao
                {
                    xacNhanXoa = "false";
                    chonIsDoiChieuThanhCong_BS = "true";
                }
                else if (cbxHienThi_BS.SelectedIndex == 2)//khong canh bao
                {
                    xacNhanXoa = "false";
                    chonIsDoiChieuThanhCong_BS = "false";
                }
                else if (cbxHienThi_BS.SelectedIndex == 3)//khong canh bao
                {
                    xacNhanXoa = "true";
                    chonIsDoiChieuThanhCong_BS = "";
                }
                else if (cbxHienThi_BS.SelectedIndex == 4)//khong canh bao
                {
                    xacNhanXoa = "";
                    chonIsDoiChieuThanhCong_BS = "";
                }
                switch (cbxHienThi_BS.SelectedIndex)
                {
                    case 0:
                        xacNhanXoa = "false";
                        chonIsDoiChieuThanhCong_BS = "";
                        chonIsDungDinhDang_BS = "true";
                        break;
                    case 1:
                        xacNhanXoa = "false";
                        chonIsDoiChieuThanhCong_BS = "true";
                        chonIsDungDinhDang_BS = "true";
                        break;
                    case 2:
                        xacNhanXoa = "false";
                        chonIsDoiChieuThanhCong_BS = "false";
                        chonIsDungDinhDang_BS = "true";
                        break;
                    case 3:
                        xacNhanXoa = "false";
                        chonIsDoiChieuThanhCong_BS = "";
                        chonIsDungDinhDang_BS = "false";
                        break;
                    case 4:
                        xacNhanXoa = "true";
                        chonIsDoiChieuThanhCong_BS = "";
                        chonIsDungDinhDang_BS = "";
                        break;
                    case 5:
                        xacNhanXoa = "false";
                        chonIsDoiChieuThanhCong_BS = "";
                        chonIsDungDinhDang_BS = "";
                        break;
                }


                #endregion

                #region Chọn Biển số
                bool isTimBangWildCard = true;
                if (txtBienSo.Text.Contains("-") || txtBienSo.Text.Contains("."))
                {
                    isTimBangWildCard = false;
                }
                else
                {
                    Int64 biensotimkiem_int = 0;
                    Int64.TryParse(txtBienSo.Text, out biensotimkiem_int);
                    if (biensotimkiem_int > 0)
                        isTimBangWildCard = true;
                    else
                        isTimBangWildCard = false;
                }

                if (isTimBangWildCard)
                {
                    biensotimkiem = txtBienSo.Text;
                    biensotimkiem_CoKyTuChu = "";

                    if (!biensotimkiem.Contains("?") && !biensotimkiem.Contains("*"))
                        biensotimkiem = "*" + biensotimkiem + "*";
                }
                else
                {
                    biensotimkiem = "";
                    biensotimkiem_CoKyTuChu = txtBienSo.Text;
                }
                #endregion

                #region Chọn loại xe
                chonLoaiXe = cbxLoaiXe.SelectedIndex;

                //Tất cả
                //Xe máy
                //Ô tô
                //Xe con
                //Xe khách
                //Xe tải
                if (chonLoaiXe == 0)
                {
                    chonLoaiXeTimKiem = "";
                    chonLoaiXeOto = "";
                    chonLoaiXeTimKiem_term = new int[] { };
                }
                else if (chonLoaiXe == 1)//xe may
                {
                    chonLoaiXeTimKiem = "";
                    chonLoaiXeOto = "";
                    chonLoaiXeTimKiem_term = new int[] { -1, 0, 1 };
                }
                else if (chonLoaiXe == 2)//oto
                {
                    chonLoaiXeTimKiem = "2";
                    chonLoaiXeOto = "";
                    chonLoaiXeTimKiem_term = new int[] { };

                    chonMauBienTimKiem = (chonLoaiXe - 3).ToString();
                }
                else if (chonLoaiXe == 3)//oto con
                {
                    chonLoaiXeTimKiem = "2";
                    chonLoaiXeOto = "car";
                    chonMauBienTimKiem = (chonLoaiXe - 3).ToString();
                    chonLoaiXeTimKiem_term = new int[] { };
                }
                else if (chonLoaiXe == 4)//oto khach
                {
                    chonLoaiXeTimKiem = "2";
                    chonLoaiXeOto = "bus";
                    chonMauBienTimKiem = (chonLoaiXe - 3).ToString();
                    chonLoaiXeTimKiem_term = new int[] { };
                }
                else if (chonLoaiXe == 5)//oto tai
                {
                    chonLoaiXeTimKiem = "2";
                    chonLoaiXeOto = "truck";
                    chonMauBienTimKiem = (chonLoaiXe - 3).ToString();
                    chonLoaiXeTimKiem_term = new int[] { };
                }
                #endregion

                #region Chọn mầu xe
                if (cbxMauBien.SelectedIndex == 0)
                {
                    chonMauBienTimKiem = "";
                }
                else
                {
                    chonMauBienTimKiem = (cbxMauBien.SelectedIndex - 1).ToString();
                }

                //Tất cả
                //Đen
                //Trắng
                //Xám
                //Xanh nước biển
                //Đỏ
                //Xanh lá cây
                //Xanh lam
                //Nâu
                //Be
                //Đỏ booc-đô
                //Vàng
                //Cam
                //Tím
                //Hồng

                //mau xe cam HIK
                //Color: 0- other color, 1- white, 2- silver, 3- gray, 4- black, 5- red, 6- deep blue, 7- blue, 8- yellow, 9- green, 10- brown, 11- pink, 12- purple, 13- dark gray, 14- cyan, 0xff- unrecognized color 
                //mau xe luu string (white, silver, gray...)
                int chonMauXe = cbxMauXe.SelectedIndex;

                if (chonMauXe == 0)//tat ca
                {
                    chonMauXeTimKiem = "";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 1)//Đen
                {
                    chonMauXeTimKiem = "black";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 2)//trang
                {
                    chonMauXeTimKiem = "white";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 3)//xam
                {
                    chonMauXeTimKiem = "gray";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 4)//Xanh nước biển
                {
                    chonMauXeTimKiem = "blue";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 5)//do
                {
                    chonMauXeTimKiem = "red";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 6)//Xanh lá cây
                {
                    chonMauXeTimKiem = "green";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 7)//Xanh lam
                {
                    chonMauXeTimKiem = "cyan";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 8)//Nau
                {
                    chonMauXeTimKiem = "brown";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 9)//Be
                {
                    chonMauXeTimKiem = "beige";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 10)//Đỏ booc-đô
                {
                    chonMauXeTimKiem = "bordeaux";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 11)//vang
                {
                    chonMauXeTimKiem = "yellow";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 12)//cam
                {
                    chonMauXeTimKiem = "orange";
                    chonMauXeTimKiem_term = new string[] { };
                }
                else if (chonMauXe == 13)//tim
                {
                    chonMauXeTimKiem_term = new string[] { "purple", "violet" };
                }
                else if (chonMauXe == 14)//hong
                {
                    chonMauXeTimKiem = "pink";
                    chonMauXeTimKiem_term = new string[] { };
                }
                #endregion

                dsTongHopBienSo.Clear();
                dataGridView.Rows.Clear();
                picLoading.Visible = true;


                dateFrom_timkiem = Convert.ToDateTime(dtpDateFrom.Value.ToString("yyyy/MM/dd") + " " + dtpTimeFrom.Value.ToString("HH:mm:ss"));
                dateTo_timkiem = Convert.ToDateTime(dtpDateTo.Value.ToString("yyyy/MM/dd") + " " + dtpTimeTo.Value.ToString("HH:mm:ss"));

                #region Tinh toan so thang giua dieu kien tim kiem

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
                    {
                        timkiemWorker.RunWorkerAsync();
                    }
                }

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        /// <summary>Câu truy vấn theo điều kiện đang chọn trong khoảng [tu, den] (chụp giá trị lúc gọi).</summary>
        private Func<QueryContainerDescriptor<BienSoLuuES>, QueryContainer> TaoTruyVan(DateTime tu, DateTime den)
        {
            string bs = biensotimkiem, bsChu = biensotimkiem_CoKyTuChu, loaiXe = chonLoaiXeTimKiem, loaiOto = chonLoaiXeOto;
            int[] loaiXeTerm = chonLoaiXeTimKiem_term;
            string mauBien = chonMauBienTimKiem, mauXe = chonMauXeTimKiem, xoa = xacNhanXoa;
            string[] mauXeTerm = chonMauXeTimKiem_term;
            string doiChieu = chonIsDoiChieuThanhCong_BS, dungDinhDang = chonIsDungDinhDang_BS, cam = tencamtimkiem;

            return q => q.Bool(b => b.Must(
                mu => mu.Wildcard(c => c.Field(p => p.PlateNumber).Value(bs)),
                mu => mu.MatchPhrasePrefix(m => m.Field(f => f.PlateNumber).Query(bsChu)),
                mu => mu.Match(m => m.Field(f => f.VehicleType).Query(loaiXe)),
                mu => mu.Terms(m => m.Field(f => f.VehicleType).Terms(loaiXeTerm)),
                mu => mu.Match(m => m.Field(f => f.VehicleTypeByAI).Query(loaiOto)),
                mu => mu.Match(m => m.Field(f => f.MauBien).Query(mauBien)),
                mu => mu.Match(m => m.Field(f => f.MauXe).Query(mauXe)),
                mu => mu.Terms(m => m.Field(f => f.MauXe).Terms(mauXeTerm)),
                mu => mu.Match(m => m.Field(f => f.XacNhanXoa).Query(xoa)),
                mu => mu.Match(m => m.Field(f => f.IsDoiChieuThanhCong).Query(doiChieu)),
                mu => mu.Match(m => m.Field(f => f.IsDungDinhDangBS).Query(dungDinhDang)),
                mu => mu.QueryString(qs => qs.DefaultField(f => f.ViTri).Query(cam).DefaultOperator(Operator.And)),
                mu => mu.DateRange(r => r.Field(f => f.EventDateTime).GreaterThanOrEquals(tu).LessThanOrEquals(den).TimeZone("+07:00"))
            ));
        }

        private void timkiemWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (worker.CancellationPending) return;
            try
            {
                // Một truy vấn gộp theo ngày cho cả khoảng thời gian (trước đây: 1-2 truy vấn cho mỗi ngày, tuần tự):
                // mỗi ngày (giờ +07:00) có tổng số biển và số biển đối chiếu giống.
                DateTime tu = dateFrom_BS, den = dateTo_BS;
                var ketQua = new List<TongHopTimKiemBienSo>();
                string[] indices = tu <= den ? PlateEventSearch.ExistingIndices(AppState.configs.clientES, tu, den) : new string[0];
                if (indices.Length > 0)
                {
                    var r = AppState.configs.clientES.Search<BienSoLuuES>(s => s
                        .Index(Nest.Indices.Index(indices))
                        .IgnoreUnavailable()
                        .Size(0)
                        .Query(TaoTruyVan(tu, den))
                        .Aggregations(a => a.DateHistogram("ngay", h => h
                            .Field(f => f.EventDateTime)
                            .CalendarInterval(DateInterval.Day)
                            .TimeZone("+07:00")
                            .Format("yyyy-MM-dd")
                            .MinimumDocumentCount(1)
                            .Aggregations(aa => aa.Filter("giong", fl => fl
                                .Filter(fq => fq.Term(t => t.Field(f => f.IsDoiChieuThanhCong).Value(true))))))));
                    if (!r.IsValid)
                        throw new InvalidOperationException("Tổng hợp biển số theo ngày lỗi: " + r.DebugInformation);

                    foreach (var ngayBucket in r.Aggregations.DateHistogram("ngay").Buckets)
                    {
                        DateTime ngay = DateTime.ParseExact(ngayBucket.KeyAsString, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                        var dong = new TongHopTimKiemBienSo();
                        dong.countBienSo = (int)(ngayBucket.DocCount ?? 0);
                        var giong = ngayBucket.Filter("giong");
                        dong.countBienSoGiong = giong == null ? 0 : (int)giong.DocCount;
                        dong.countBienSoKhac = dong.countBienSo - dong.countBienSoGiong;
                        dong.eventDateTime = ngay.Date == tu.Date ? tu : ngay;
                        dong.stt = ketQua.Count + 1;
                        dong.tenBangEvent = PlateEventSearch.IndexPrefix + ngay.ToString("yyyy_MM");
                        if (dong.countBienSo > 0) ketQua.Add(dong);
                    }
                }
                dsTongHopBienSo = ketQua;
                worker.ReportProgress(100);
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void timkiemWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                dataGridView.RowCount = dsTongHopBienSo.Count;
                dataGridView.VirtualMode = true;
                picLoading.Visible = false;

                //Hiện các ảnh biển số của ngày tương ứng dòng đầu tiện trong GridView
                if (dataGridView.Rows.Count > 0 && dataGridView.CurrentRow != null)
                {
                    hienDSAnhBienSo(dataGridView.CurrentRow);
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        
        private void hienDSAnhBienSo(DataGridViewRow row)
        {
            try
            {
                pageRows = AppState.configs.soKhuonMatPhanTrang;

                if (loadAnhBSWorker.IsBusy)
                {
                    loadAnhBSWorker.CancelAsync();
                }

                picLoadingAnh.Visible = true;
                dsChiTietBienSo.Clear();

                if (!loadAnhBSWorker.IsBusy)
                {
                    loadAnhBSWorker.RunWorkerAsync();
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                hienDSAnhBienSo(dataGridView.CurrentRow);
            }
        }

        private void dataGridView_KeyDown(object sender, KeyEventArgs e)
        {
            hienDSAnhBienSo(dataGridView.CurrentRow);
        }

        private void dataGridView_KeyUp(object sender, KeyEventArgs e)
        {
            hienDSAnhBienSo(dataGridView.CurrentRow);
        }

        private void dataGridView_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            try
            {
                if (dsTongHopBienSo.Count > e.RowIndex)
                {
                    if (e.ColumnIndex == 0)
                    {
                        e.Value = dsTongHopBienSo[e.RowIndex].stt.ToString("n0");
                    }
                    else if (e.ColumnIndex == 1)
                    {
                        e.Value = dsTongHopBienSo[e.RowIndex].eventDateTime.ToString("dd/MM/yyyy");
                    }
                    else if (e.ColumnIndex == 2)
                    {
                        DateTime dtTime = dsTongHopBienSo[e.RowIndex].eventDateTime;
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
                        e.Value = dsTongHopBienSo[e.RowIndex].countBienSoGiong.ToString("n0");
                    }
                    else if (e.ColumnIndex == 4)
                    {
                        e.Value = dsTongHopBienSo[e.RowIndex].countBienSoKhac.ToString("n0");
                    }
                    else if (e.ColumnIndex == 5)
                    {
                        e.Value = dsTongHopBienSo[e.RowIndex].countBienSo.ToString("n0");
                    }
                    else if (e.ColumnIndex == 6)
                    {
                        e.Value = dsTongHopBienSo[e.RowIndex].eventDateTime.ToString();
                    }
                    else if (e.ColumnIndex == 7)
                    {
                        e.Value = dsTongHopBienSo[e.RowIndex].tenBangEvent;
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
            if (dataGridView.CurrentRow.Index < dataGridView.Rows.Count - 1)
            {
                dataGridView.Rows[dataGridView.CurrentRow.Index + 1].Selected = true;
                dataGridView.CurrentCell = dataGridView[0, dataGridView.CurrentRow.Index + 1];

                hienDSAnhBienSo(dataGridView.CurrentRow);
            }
        }

        private void btnLui_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow.Index > 0)
            {
                dataGridView.Rows[dataGridView.CurrentRow.Index - 1].Selected = true;
                dataGridView.CurrentCell = dataGridView[0, dataGridView.CurrentRow.Index - 1];

                hienDSAnhBienSo(dataGridView.CurrentRow);

            }
        }


        #region BackgroundWorker load ảnh
        private void loadAnhBSWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    string dateTimeFull = dataGridView.CurrentRow.Cells["dateTimeFull"].Value.ToString();

                    if (dateTimeFull != null && dateTimeFull != "")
                    {
                        DateTime dtTime = Convert.ToDateTime(dateTimeFull);
                        DateTime dtFrom = new DateTime(dtTime.Year, dtTime.Month, dtTime.Day, 0, 0, 0);
                        DateTime dtTo = new DateTime(dtTime.Year, dtTime.Month, dtTime.Day, 23, 59, 29);
                        if (dtFrom.Date == dateFrom_timkiem.Date)
                            dtFrom = dateFrom_timkiem;
                        if (dtTo.Date == dateTo_timkiem.Date)
                            dtTo = dateTo_timkiem;

                        int numRows = Convert.ToInt32(dataGridView.CurrentRow.Cells["TongKhuonMatColumn"].Value.ToString().Replace(",", ""));
                        pagesCount = Convert.ToInt32(Math.Ceiling(numRows * 1.0 / pageRows));

                    }
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
        }

        private void loadAnhBSWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                tongsoViPham = dsChiTietBienSo.Count;
                picLoadingAnh.Visible = false;

                currentPage = 1;
                refreshPagination();
                rebindGridForPageChange();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        #endregion


        #region Phân trnag hiển thị ảnh
        private int tongsoViPham = 0;
        private int currentPage = 1;
        private int pagesCount = 1;
        private int pageRows = 30;

        // Ảnh biển số của ngày đang chọn: lấy trang từ ES ở luồng nền (theo dữ liệu hiện tại), không chặn giao diện.
        PlateEventSearch anhTheoNgay;       // lần tìm của ngày đang chọn, dùng lại khi lật trang
        string khoaAnhTheoNgay = "";
        int phienTimKiem = 0;               // tăng mỗi lần bấm Tìm: bỏ lần tìm ảnh của điều kiện cũ
        int phienTaiAnh = 0;                // tăng mỗi lần tải trang ảnh: chỉ hiển thị lần tải mới nhất

        private async void rebindGridForPageChange()
        {
            try
            {
                if (dataGridView.CurrentRow == null) return;
                int phien = ++phienTaiAnh;
                string dateTimeFull = dataGridView.CurrentRow.Cells["dateTimeFull"].Value.ToString();

                DateTime dtTime = Convert.ToDateTime(dateTimeFull);
                DateTime dtFrom = new DateTime(dtTime.Year, dtTime.Month, dtTime.Day, 0, 0, 0);
                DateTime dtTo = new DateTime(dtTime.Year, dtTime.Month, dtTime.Day, 23, 59, 29);
                if (dtFrom.Date == dateFrom_timkiem.Date)
                    dtFrom = dateFrom_timkiem;
                if (dtTo.Date == dateTo_timkiem.Date)
                    dtTo = dateTo_timkiem;

                int size = AppState.configs.soKhuonMatPhanTrang;
                int offset = (currentPage - 1) * pageRows;
                bool giamDan = indexChonSapXep == 0;
                string khoa = phienTimKiem + "|" + dtFrom.ToString("o") + "|" + dtTo.ToString("o") + "|" + giamDan;
                var truyVan = TaoTruyVan(dtFrom, dtTo);
                var search = khoa == khoaAnhTheoNgay ? anhTheoNgay : null;

                picLoadingAnh.Visible = true;
                List<IHit<BienSoLuuES>> hits = await Task.Run(() =>
                {
                    if (search == null)
                        search = new PlateEventSearch(AppState.configs.clientES, dtFrom, dtTo, truyVan, giamDan);
                    return search.GetPage(offset, size);
                });
                if (phien != phienTaiAnh || IsDisposed) return;   // đã chọn ngày/trang khác trong lúc tải
                anhTheoNgay = search;
                khoaAnhTheoNgay = khoa;
                picLoadingAnh.Visible = false;

                // số trang theo tổng hiện tại trên ES
                pagesCount = Math.Max(1, (int)Math.Ceiling(search.Total * 1.0 / pageRows));

                flpDoiChieu.SuspendLayout();
                flpDoiChieu.Controls.ClearAndDispose();
                flpDoiChieu.WrapContents = true;
                flpDoiChieu.AutoScroll = true;

                foreach (IHit<BienSoLuuES> item in hits)
                {

                        //add doi tuong cuoi
                        KetQuaObjectAI chiTietBienSo = new KetQuaObjectAI();

                        chiTietBienSo.IndexCam = item.Source.CamID;
                        chiTietBienSo.TenCam = item.Source.ViTri;
                        chiTietBienSo.KinhDo = item.Source.KinhDo.ToString();
                        chiTietBienSo.ViDo = item.Source.ViDo.ToString();

                        chiTietBienSo.idElasticBienSo = item.Id;

                        chiTietBienSo.BienSo = item.Source.PlateNumber;
                        chiTietBienSo.EventDateTime = item.Source.EventDateTime;
                        chiTietBienSo.MaSoDiemGS = item.Source.MaSoDiemGS;

                        chiTietBienSo.IsDoiChieuOK = item.Source.IsDoiChieuThanhCong;
                        chiTietBienSo.IsDungDinhDangBS = item.Source.IsDungDinhDangBS;
                        chiTietBienSo.TenDoiTuong = item.Source.PlateNumber;
                        if (item.Source.HoTenDoiTuong != "")
                        {
                            chiTietBienSo.TenDoiTuong = item.Source.HoTenDoiTuong;
                        }

                        chiTietBienSo.FileAnhTrungKhop = "";
                        chiTietBienSo.IdDoiTuong = item.Source.IDDoiTuong;
                        chiTietBienSo.FileAnh = "";
                        if (AppState.configs.localReport)
                        {
                            chiTietBienSo.PathImageAIObj = item.Source.PathImageBienSo;
                            chiTietBienSo.PathImagePhuongTien = item.Source.PathImagePhuongTien;
                            chiTietBienSo.PathImageToanCanh = item.Source.PathImageToanCanh;
                            chiTietBienSo.PathImageToanCanhVeHinh = item.Source.PathImageToanCanhVeHinh;
                        }
                        else
                        {
                            chiTietBienSo.PathImageAIObj = AppState.configs.ConvertPathImageToNetworkLink(item.Source.PathImageBienSo, item.Source.IPMay);
                            chiTietBienSo.PathImagePhuongTien = AppState.configs.ConvertPathImageToNetworkLink(item.Source.PathImagePhuongTien, item.Source.IPMay);
                            chiTietBienSo.PathImageToanCanh = AppState.configs.ConvertPathImageToNetworkLink(item.Source.PathImageToanCanh, item.Source.IPMay);
                            chiTietBienSo.PathImageToanCanhVeHinh = AppState.configs.ConvertPathImageToNetworkLink(item.Source.PathImageToanCanhVeHinh, item.Source.IPMay);
                        }

                        


                        chiTietBienSo.MauBien = item.Source.MauBien;
                        chiTietBienSo.MauXe = item.Source.MauXe;
                        chiTietBienSo.LoaiXe = item.Source.VehicleType;
                        chiTietBienSo.LoaiXeByAI = item.Source.VehicleTypeByAI;

                        chiTietBienSo.IsMoCua = false;// kiểm tra đối tượng không có trong danh sách cảnh báo theo nhóm
                        chiTietBienSo.DonViTruyTim = item.Source.DonVi;
                        chiTietBienSo.GhiChuBienSoDen = item.Source.GhiChuDoiTuong;

                        if (item.Source.RecPhuongTien.Length > 6 && item.Source.RecPhuongTien.Contains(";"))
                        {
                            string[] recLoaiXe_split = item.Source.RecPhuongTien.Split(';');
                            int rec_x = 0; int rec_y = 0; int rec_w = 0; int rec_h = 0;
                            int.TryParse(recLoaiXe_split[0], out rec_x);
                            int.TryParse(recLoaiXe_split[1], out rec_y);
                            int.TryParse(recLoaiXe_split[2], out rec_w);
                            int.TryParse(recLoaiXe_split[3], out rec_h);
                            chiTietBienSo.RecPhuongTien = new Rectangle(rec_x, rec_y, rec_w, rec_h);

                        }

                        panelBienSo ucBienSoLienTuc = new panelBienSo();
                        ucBienSoLienTuc.ObjectBS = chiTietBienSo;
                        
                        flpDoiChieu.Controls.Add(ucBienSoLienTuc);

                    }
                flpDoiChieu.ResumeLayout();
                refreshPagination();
            }
            catch (Exception ex)
            {
                picLoadingAnh.Visible = false;
                Configuration.logger.Error(ex.ToString());
                MessageBox.Show("Không tải được ảnh biển số từ Elasticsearch: " + ex.Message);
            }
        }

        private void toolStripButton_Click(object sender, EventArgs e)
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

        private void frmBCBienSoAnh_FormClosing(object sender, FormClosingEventArgs e)
        {
            timkiemWorker.CancelAsync();
            loadAnhBSWorker.CancelAsync();   
        }
    }

}
