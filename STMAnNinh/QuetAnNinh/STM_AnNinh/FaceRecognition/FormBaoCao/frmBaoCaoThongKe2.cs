using LiveCharts.Wpf;
using LiveCharts;
using Nest;
using SilverSea.Untilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STM_AnNinh.FormBaoCao
{
    public partial class frmBaoCaoThongKe2 : Form
    {
        public frmBaoCaoThongKe2()
        {
            InitializeComponent();
        }

        private void btnPrintPreview_Click(object sender, EventArgs e)
        {

            PrintDGV.PrintTitle = "BÁO CÁO THỐNG KÊ";

            PrintDGV.PrintTitleDetail1 = printTitle1;
            ExportDGV.PrintTitleDetail2 = printTitle2;

            PrintDGV.IsLandscape = false;
            PrintDGV.FitToPageWidth = true;
            PrintDGV.HeaderHeight = 45;
            PrintDGV.DisplayPrintOption = false;
            PrintDGV.PrintDateTime = true;
            PrintDGV.Print(dataGridView);

            int loaiLog = 103;
            if (cbxLoaiBaoCao.SelectedIndex == 0)//khuon mat
                loaiLog = 103;
            else if (cbxLoaiBaoCao.SelectedIndex == 1)//bs
                loaiLog = 102;
            else if (cbxLoaiBaoCao.SelectedIndex == 2)//đám đông
                loaiLog = 104;
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                string mota = "Xuất Excell báo cáo thống kê";
                //MainForm.configs.connectionRL.ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer() + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

                ExportDGV.PrintTitle = "BÁO CÁO THỐNG KÊ";
                ExportDGV.PrintTitleDetail1 = printTitle1;
                ExportDGV.PrintTitleDetail2 = printTitle2;

                ExportDGV.IsLanscape = false;
                ExportDGV.HeaderHeight = 45;
                ExportDGV.FitToPageWidth = false;
                ExportDGV.DisplayPrintOption = false;
                ExportDGV.FastExport = true;
                ExportDGV.Export(dataGridView);

                int loaiLog = 103;
                if (cbxLoaiBaoCao.SelectedIndex == 0)//khuon mat
                    loaiLog = 103;
                else if (cbxLoaiBaoCao.SelectedIndex == 1)//bs
                    loaiLog = 102;
                else if (cbxLoaiBaoCao.SelectedIndex == 2)//đám đông
                    loaiLog = 104;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        List<bool> listIsConnect = new List<bool>(4);
        string[] listIPDiemGSSplit = null;
        private void frmRevenuesReports_Load(object sender, EventArgs e)
        {
            try
            {
                FullScreen();
                cbxXeTinh.SelectedIndex = 0;

                List<ThongTinDiemGSTheoCam> thongTinDiemGSTheoCams = MainForm.configs.GetDatasourceCamera();

                cbxCamera.DisplayMember = "TenCam";
                cbxCamera.ValueMember = "ID";
                cbxCamera.DataSource = thongTinDiemGSTheoCams;

                cbxCamera.SelectedIndex = 0;

                cbxLoaiBaoCao.SelectedIndex = 0;

                // Set the value of the double-buffering style bits to true.
                this.SetStyle(ControlStyles.DoubleBuffer |
                   ControlStyles.UserPaint |
                   ControlStyles.AllPaintingInWmPaint,
                   true);
                this.UpdateStyles();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        // Full screen
        private void FullScreen()
        {
            //flpKhuonMatMoi.Anchor = AnchorStyles.Top;
            //dataGridView1.Anchor = AnchorStyles.Top;
            //PagingPanel.Anchor = AnchorStyles.Top;

            // save window position
            //this.FormBorderStyle = FormBorderStyle.None;
            //this.WindowState = FormWindowState.Maximized;
            //Win32.SetWinFullScreen(this.Handle, 0, 0);
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private string printTitle1 = "";
        private string printTitle2 = "";
        List<ListDateTimeTimKiemTheoNgay> listDateTimeTimKiemsTheoNgays = new List<ListDateTimeTimKiemTheoNgay>();


        DateTime dateFrom = DateTime.Now;
        DateTime dateTo = DateTime.Now;
        List<Int64> listCountXM = new List<long>();
        List<Int64> listCountOto = new List<long>();
        List<Int64> listCountKM = new List<long>();
        List<string> listNgay = new List<string>();
        int chonXeTinh = 0;
        string commandDK = "";
        int loaiThongKe = 0;//0-Số luong, 1-Lưu lượng
        int IDCamTimKiem = 0;
        string biensoTinh = "";
        private void btnRunReport_Click(object sender, EventArgs e)
        {
            try
            {
                if (radThongKeTheoSoLuong.Checked)
                    loaiThongKe = 0;
                else loaiThongKe = 1;

                commandDK = "";
                chonXeTinh = cbxXeTinh.SelectedIndex;

                if (chonXeTinh == 1) //Thái Bình
                {
                    biensoTinh = "17*";
                }

                if (timkiemWorker.IsBusy)
                    timkiemWorker.CancelAsync();
                listDateTimeTimKiemsTheoNgays.Clear();

                listCountXM.Clear();
                listCountOto.Clear();
                listCountKM.Clear();
                listNgay.Clear();

                dataGridView.Rows.Clear();
                picLoading.Visible = true;

                //DateTime dateFrom = Convert.ToDateTime(dtpDateFrom.Value.ToString("yyyy/MM/dd") + " 00:00:00");
                //DateTime dateTo = Convert.ToDateTime(dtpDateTo.Value.ToString("yyyy/MM/dd") + " 23:59:59");
                dateFrom = Convert.ToDateTime(dtpDateFrom.Value.ToString("yyyy/MM/dd") + " " + dtpTimeFrom.Value.ToString("HH:mm:ss"));
                dateTo = Convert.ToDateTime(dtpDateTo.Value.ToString("yyyy/MM/dd") + " " + dtpTimeTo.Value.ToString("HH:mm:ss"));

                printTitle1 = "Từ " + dateFrom.ToString("dd/MM/yyyy HH:mm:ss") + " đến " + dateTo.ToString("dd/MM/yyyy HH:mm:ss");
                printTitle2 = "";
                if (cbxXeTinh.SelectedIndex == 1)
                    printTitle2 = "Xe tỉnh Thái Bình";
                if (cbxXeTinh.SelectedIndex == 2)
                    printTitle2 = "Xe tỉnh khác";

                if (cbxCamera.SelectedIndex > 0)
                    printTitle2 += " Camera " + cbxCamera.Text;

                idCamTimKiem = new int[] { };
                IDCamTimKiem = (int)cbxCamera.SelectedValue;
                if (cbxLoaiBaoCao.SelectedIndex == 1)// khuôn mặt
                {
                    if (cbxCamera.SelectedIndex > 0)//không phải tất cả
                        commandDK += " and indexCamera = '%" + IDCamTimKiem + "%'"; //tính từ 0
                }
                else if (cbxLoaiBaoCao.SelectedIndex == 3)//đám đông
                {
                    commandDK += " and LyDoXoaTam = ''";
                    if (cbxCamera.SelectedIndex > 0)//không phải tất cả
                        commandDK += " and indexCamera like '%" + IDCamTimKiem + "%'";
                }

                if (IDCamTimKiem > 0)
                {
                    idCamTimKiem = new int[] { IDCamTimKiem };
                }

                #region tinh toan so thang giua dieu kien tim kiem
                int soThangTimKiem = 0;
                bool isContinue = false;
                if (dateFrom > dateTo)
                {
                    isContinue = false;
                }
                else
                {
                    isContinue = true;
                    int soNgay = 1;

                    DateTime trungGian = dateFrom;
                    while (dateTo.Date > trungGian.Date)
                    {
                        soNgay++;
                        trungGian = trungGian.AddDays(1);
                    }
                    if (soNgay == 1)
                    {
                        ListDateTimeTimKiemTheoNgay listNgay2 = new ListDateTimeTimKiemTheoNgay();
                        listNgay2.dateTimeFrom = dateFrom;
                        listNgay2.dateTimeTo = dateTo;
                        listDateTimeTimKiemsTheoNgays.Add(listNgay2);
                    }
                    else if (soNgay == 2)
                    {
                        ListDateTimeTimKiemTheoNgay listNgay2 = new ListDateTimeTimKiemTheoNgay();
                        listNgay2.dateTimeFrom = dateFrom;
                        listNgay2.dateTimeTo = new DateTime(dateFrom.Year, dateFrom.Month, dateFrom.Day, 23, 59, 59);
                        listDateTimeTimKiemsTheoNgays.Add(listNgay2);

                        ListDateTimeTimKiemTheoNgay listNgay3 = new ListDateTimeTimKiemTheoNgay();
                        listNgay3.dateTimeFrom = new DateTime(dateTo.Year, dateTo.Month, dateTo.Day, 0, 0, 0);
                        listNgay3.dateTimeTo = dateTo;
                        listDateTimeTimKiemsTheoNgays.Add(listNgay3);
                    }
                    else
                    {
                        //them ngay dau
                        ListDateTimeTimKiemTheoNgay listNgay2 = new ListDateTimeTimKiemTheoNgay();
                        listNgay2.dateTimeFrom = dateFrom;
                        listNgay2.dateTimeTo = new DateTime(dateFrom.Year, dateFrom.Month, dateFrom.Day, 23, 59, 59);
                        listDateTimeTimKiemsTheoNgays.Add(listNgay2);

                        for (int i = 1; i < soNgay - 1; i++)
                        {
                            ListDateTimeTimKiemTheoNgay listNgay = new ListDateTimeTimKiemTheoNgay();
                            listNgay.dateTimeFrom = new DateTime(dateFrom.AddDays(i).Year, dateFrom.AddDays(i).Month, dateFrom.AddDays(i).Day, 0, 0, 0);
                            listNgay.dateTimeTo = listNgay.dateTimeFrom.AddDays(1).AddSeconds(-1);
                            listDateTimeTimKiemsTheoNgays.Add(listNgay);
                        }

                        ListDateTimeTimKiemTheoNgay listNgay3 = new ListDateTimeTimKiemTheoNgay();
                        listNgay3.dateTimeFrom = new DateTime(dateTo.Year, dateTo.Month, dateTo.Day, 0, 0, 0);
                        listNgay3.dateTimeTo = dateTo;
                        listDateTimeTimKiemsTheoNgays.Add(listNgay3);
                    }
                    ////them ngay cuoi cung

                }

                #endregion

                if (isContinue)
                {
                    picLoading.Visible = true;
                    if (!timkiemWorker.IsBusy)
                        timkiemWorker.RunWorkerAsync();
                }


            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }


        private void frmSummaryReports_FormClosing(object sender, FormClosingEventArgs e)
        {
            //this.Close();
        }

        int[] idCamTimKiem = new int[] { };

        private void timkiemWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    if (listDateTimeTimKiemsTheoNgays.Count > 0)
                    {
                        #region đám đông
                        for (int j = 0; j < listDateTimeTimKiemsTheoNgays.Count; j++)
                        {
                            string bangDatabase = "tblEventDamDong_" + listDateTimeTimKiemsTheoNgays[j].dateTimeFrom.ToString("yyyy_MM");
                            string commandString = "select count(ID) from " + bangDatabase + " where EventDateTime >= '" + listDateTimeTimKiemsTheoNgays[j].dateTimeFrom + "' and EventDateTime <= '" + listDateTimeTimKiemsTheoNgays[j].dateTimeTo + "' and LyDoXoaTam = ''" + commandDK;

                            object ob = MainForm.configs.GetValue(commandString);
                            if (ob != null)
                            {
                                listDateTimeTimKiemsTheoNgays[j].damdong = Convert.ToInt64(ob.ToString());
                            }
                        }
                        #endregion

                        #region khuôn mặt
                        for (int j = 0; j < listDateTimeTimKiemsTheoNgays.Count; j++)
                        {
                            string bangDatabase = "tblEvent_" + listDateTimeTimKiemsTheoNgays[j].dateTimeFrom.ToString("yyyy_MM");
                            string commandString = "select count(ID) from " + bangDatabase + " where isXoaTam = '0' and EventDateTime >= '" + listDateTimeTimKiemsTheoNgays[j].dateTimeFrom + "' and EventDateTime <= '" + listDateTimeTimKiemsTheoNgays[j].dateTimeTo + "'" + commandDK;

                            object ob = MainForm.configs.GetValue(commandString);
                            if (ob != null)
                            {
                                listDateTimeTimKiemsTheoNgays[j].khuonmat = Convert.ToInt64(ob.ToString());
                            }
                        }
                        #endregion

                        if (loaiThongKe == 0)
                        {
                            #region biển số theo số lượng
                            for (int j = 0; j < listDateTimeTimKiemsTheoNgays.Count; j++)
                            {
                                string bangDatabase = "tbleventbs_" + listDateTimeTimKiemsTheoNgays[j].dateTimeFrom.ToString("yyyy_MM");

                                DateTime datetimeStart = listDateTimeTimKiemsTheoNgays[j].dateTimeFrom;
                                DateTime datetimeStop = listDateTimeTimKiemsTheoNgays[j].dateTimeTo;

                                //string commandDK = "";
                                if (chonXeTinh == 1)//xe tinh Thái Bình
                                    commandDK += " and (PlateNumber like '17%')";
                                else if (chonXeTinh == 2)//xe tỉnh khác
                                    commandDK += " and (PlateNumber not like '17%')";

                                {
                                    string[] xeMayTimKiem_term = new string[] { "motor" };
                                    ISearchResponse<BienSoLuuES> responseXeMay = MainForm.configs.clientES.Search<BienSoLuuES>(s => s
                                        .Index(bangDatabase) //or specify index via settings.DefaultIndex("mytweetindex");
                                        .TrackTotalHits(true)
                                        .Source(false)
                                        .From(0)
                                        .Query(q => q.Bool(b => b.Must(
                                        //mu => mu.Wildcard(c => c.Field(p => p.PlateNumber).Value(biensotimkiem)),
                                        //mu => mu.MatchPhrasePrefix(m => m.Field(f => f.PlateNumber).Query(biensotimkiem_CoKyTuChu)),
                                        //mu => mu.Match(m => m.Field(f => f.VehicleTypeByAI).Query(chonLoaiXeTimKiem) ), 
                                        //mu => mu.Match(m => m.Field(f => f.VehicleTypeByAI).Query(chonLoaiXeOto)),
                                        // Điều kiện bắt đầu bằng "17"
                                        m =>
                                        {
                                            if (chonXeTinh == 0)
                                            {
                                                return m.MatchAll(); // Không kiểm tra PlateNumber
                                            }
                                            else if (chonXeTinh == 1)
                                            {
                                                return m.Wildcard(wc => wc
                                                    .Field(f => f.PlateNumber)
                                                    .Value("17*")
                                                );
                                            }
                                            else if (chonXeTinh == 2)
                                            {
                                                return m.Bool(bq => bq
                                                    .MustNot(mn => mn
                                                        .Wildcard(wc => wc
                                                            .Field(f => f.PlateNumber)
                                                            .Value("17*")
                                                        )
                                                    )
                                                );
                                            }
                                            return m.MatchAll(); // Mặc định trả về tất cả
                                        },
                                        mu => mu.Terms(c => c.Field(p => p.VehicleTypeByAI).Terms(xeMayTimKiem_term)),
                                        mu => mu.Terms(c => c.Field(p => p.CamID).Terms(idCamTimKiem)),
                                        mu => mu.DateRange(r => r.Field(f => f.EventDateTime).GreaterThanOrEquals(datetimeStart).LessThanOrEquals(datetimeStop).TimeZone("+07:00"))
                                        )//endMust
                                    )//endBool
                                )//endQuerry
                            );
                                    if (responseXeMay.IsValid)
                                    {
                                        listDateTimeTimKiemsTheoNgays[j].xemay = responseXeMay.Total;
                                    }
                                }

                                {
                                    string[] oToTTimKiem_term = new string[] { "car", "bus", "truck" };
                                    ISearchResponse<BienSoLuuES> responseOTo = MainForm.configs.clientES.Search<BienSoLuuES>(s => s
                                        .Index(bangDatabase) //or specify index via settings.DefaultIndex("mytweetindex");
                                        .TrackTotalHits(true)
                                        .Source(false)
                                        .From(0)
                                        .Query(q => q.Bool(b => b.Must(
                                                    //mu => mu.Wildcard(c => c.Field(p => p.PlateNumber).Value(biensotimkiem)),
                                                    //mu => mu.MatchPhrasePrefix(m => m.Field(f => f.PlateNumber).Query(biensotimkiem_CoKyTuChu)),
                                                    //mu => mu.Match(m => m.Field(f => f.VehicleTypeByAI).Query(chonLoaiXeTimKiem) ), 
                                                    //mu => mu.Match(m => m.Field(f => f.VehicleTypeByAI).Query(chonLoaiXeOto)),
                                                    m =>
                                                    {
                                                        if (chonXeTinh == 0)
                                                        {
                                                            return m.MatchAll(); // Không kiểm tra PlateNumber
                                                        }
                                                        else if (chonXeTinh == 1)
                                                        {
                                                            return m.Wildcard(wc => wc
                                                                .Field(f => f.PlateNumber)
                                                                .Value("17*")
                                                            );
                                                        }
                                                        else if (chonXeTinh == 2)
                                                        {
                                                            return m.Bool(bq => bq
                                                                .MustNot(mn => mn
                                                                    .Wildcard(wc => wc
                                                                        .Field(f => f.PlateNumber)
                                                                        .Value("17*")
                                                                    )
                                                                )
                                                            );
                                                        }
                                                        return m.MatchAll(); // Mặc định trả về tất cả
                                                    },
                                                    mu => mu.Terms(c => c.Field(p => p.VehicleTypeByAI).Terms(oToTTimKiem_term)),
                                                    mu => mu.Terms(c => c.Field(p => p.CamID).Terms(idCamTimKiem)),
                                                    mu => mu.DateRange(r => r.Field(f => f.EventDateTime).GreaterThanOrEquals(datetimeStart).LessThanOrEquals(datetimeStop).TimeZone("+07:00"))
                                                    )//endMust
                                                )//endBool
                                            )//endQuerry
                                        );
                                    if (responseOTo.IsValid)
                                    {
                                        listDateTimeTimKiemsTheoNgays[j].oto = responseOTo.Total;
                                    }
                                }

                                listDateTimeTimKiemsTheoNgays[j].tatca = listDateTimeTimKiemsTheoNgays[j].xemay + listDateTimeTimKiemsTheoNgays[j].oto;
                            }
                            #endregion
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
                picLoading.Visible = false;
                Int64 tongXemay = 0;
                Int64 tongOto = 0;
                Int64 tongDamDong = 0;
                Int64 tongKhuonMat = 0;

                dataGridView.Rows.Clear();
                for (int i = 0; i < listDateTimeTimKiemsTheoNgays.Count; i++)
                {
                    string ngay = listDateTimeTimKiemsTheoNgays[i].dateTimeFrom.ToString("dd/MM/yyyy");
                    Int64 xemay = listDateTimeTimKiemsTheoNgays[i].xemay;
                    Int64 oto = listDateTimeTimKiemsTheoNgays[i].oto;
                    Int64 damdong = listDateTimeTimKiemsTheoNgays[i].damdong;
                    Int64 khuonmat = listDateTimeTimKiemsTheoNgays[i].khuonmat;
                    tongXemay += xemay;
                    tongOto += oto;
                    tongDamDong += damdong;
                    tongKhuonMat += khuonmat;

                    listNgay.Add(ngay);
                    listCountXM.Add(xemay);
                    listCountOto.Add(oto);
                    listCountKM.Add(khuonmat);

                    dataGridView.Rows.Add(i + 1, ngay, xemay.ToString("n0"), oto.ToString("n0"), (xemay + oto).ToString("n0"), khuonmat.ToString("n0"), damdong.ToString("n0"));
                }

                //them dong tong
                dataGridView.Rows.Add("", "Tổng", tongXemay.ToString("n0"), tongOto.ToString("n0"), (tongXemay + tongOto).ToString("n0"), tongKhuonMat.ToString("n0"), tongDamDong.ToString("n0"));
                HienBieuDoNgang();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void HienBieuDoNgang()
        {
            try
            {
                //MessageBox.Show("abc");
                cartesianChart1.Series.Clear();
                cartesianChart1.AxisY.Clear();
                cartesianChart1.AxisX.Clear();
                int count = listNgay.Count;
                var valuesXM = new ChartValues<double>();
                var valuesOTo = new ChartValues<double>();
                var valuesKM = new ChartValues<double>();
                //var labels = new[](string);
                for (var i = 0; i < count; i++)
                {
                    valuesXM.Add(listCountXM[i]);
                    valuesOTo.Add(listCountOto[i]);
                    valuesKM.Add(listCountKM[i]);
                }
                cartesianChart1.Series = new SeriesCollection
                {
                    new RowSeries
                    {
                        Title = "Xe máy",
                        Values = valuesXM,
                        DataLabels = true,
                        //LabelPoint = point => point.Y + "K"
                    }
                };

                //adding series will update and animate the chart automatically
                cartesianChart1.Series.Add(new RowSeries
                {
                    Title = "Ô tô",
                    Values = valuesOTo,
                    DataLabels = true
                });

                //cartesianChart1.Series.Add(new RowSeries
                //{
                //    Title = "Khuôn mặt",
                //    Values = valuesKM,
                //    DataLabels = true
                //});

                cartesianChart1.AxisY.Add(new Axis
                {
                    //MaxValue = count,
                    //MinValue = 0,
                    Labels = listNgay,
                    Separator = new Separator // force the separator step to 1, so it always display all labels
                    {
                        Step = 2,
                        IsEnabled = true //disable it to make it invisible.
                    },
                });

                cartesianChart1.AxisX.Add(new Axis
                {
                    LabelFormatter = value => value.ToString("n0"),

                    //LabelsRotation = 5
                });

                var tooltip = new DefaultTooltip
                {
                    SelectionMode = TooltipSelectionMode.SharedYValues
                };

                cartesianChart1.DataTooltip = tooltip;
                cartesianChart1.LegendLocation = LegendLocation.Right;
                //cartesianChart1.Zoom = ZoomingOptions.Y; // Cho phép zoom trục Y
                //cartesianChart1.Pan = PanningOptions.Y;  // Cho phép cuộn trục Y
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cbxLoaiBaoCao_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxLoaiBaoCao.SelectedIndex == 0)
            {
                dataGridView.Columns[2].Visible = true;
                dataGridView.Columns[3].Visible = true;
                dataGridView.Columns[4].Visible = true;
                dataGridView.Columns[5].Visible = true;
                dataGridView.Columns[6].Visible = true;
            }
            else if (cbxLoaiBaoCao.SelectedIndex == 1)//khuon mat
            {
                dataGridView.Columns[2].Visible = false;
                dataGridView.Columns[3].Visible = false;
                dataGridView.Columns[4].Visible = false;
                dataGridView.Columns[5].Visible = true;
                dataGridView.Columns[6].Visible = false;
            }
            else if (cbxLoaiBaoCao.SelectedIndex == 2)//bien so
            {
                dataGridView.Columns[2].Visible = true;
                dataGridView.Columns[3].Visible = true;
                dataGridView.Columns[4].Visible = true;
                dataGridView.Columns[5].Visible = false;
                dataGridView.Columns[6].Visible = false;
            }
            //else if (cbxLoaiBaoCao.SelectedIndex == 3)//dam dong
            //{
            //    cbxCamera.Items.Clear();
            //    cbxCamera.Items.Add("Tất cả");
            //    if (MainForm.configs.dsCamDD.Count > 0)
            //    {
            //        for (int i = 0; i < MainForm.configs.dsCamDD.Count; i++)
            //        {
            //            if (MainForm.configs.dsCamDD[i] != "")
            //                cbxCamera.Items.Add(MainForm.configs.dsCamDD[i]);
            //        }
            //    }

            //    dataGridView.Columns[2].Visible = false;
            //    dataGridView.Columns[3].Visible = false;
            //    dataGridView.Columns[4].Visible = false;
            //    dataGridView.Columns[5].Visible = false;
            //    dataGridView.Columns[6].Visible = true;
            //}

            cbxCamera.SelectedIndex = 0;
        }

        private void cbxTime_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cbxTime.Text == "Ngày")
                {
                    // Đặt khoảng thời gian mặc định là 1 tuần
                    dtpDateFrom.Value = DateTime.Now.Date;
                    dtpDateTo.Value = DateTime.Now.Date;

                }
                else if (cbxTime.Text == "Tuần")
                {
                    // Đặt khoảng thời gian mặc định là 1 tuần
                    dtpDateFrom.Value = DateTime.Now.Date;
                    dtpDateTo.Value = DateTime.Now.Date.AddDays(7);

                }
                else if (cbxTime.Text == "Tháng")
                {
                    // Đặt khoảng thời gian mặc định theo tháng
                    var now = DateTime.Now;
                    dtpDateFrom.Value = new DateTime(now.Year, now.Month, 1);
                    dtpDateTo.Value = new DateTime(now.Year, now.Month, DateTime.DaysInMonth(now.Year, now.Month));

                }
                else if (cbxTime.Text == "Quý")
                {
                    // Xác định quý hiện tại
                    var now = DateTime.Now;
                    int quarter = (now.Month - 1) / 3 + 1;
                    dtpDateFrom.Value = new DateTime(now.Year, (quarter - 1) * 3 + 1, 1);
                    dtpDateTo.Value = new DateTime(now.Year, quarter * 3, DateTime.DaysInMonth(now.Year, quarter * 3));

                }
                else if (cbxTime.Text == "Năm")
                {
                    // Đặt khoảng thời gian mặc định theo năm
                    var now = DateTime.Now;
                    dtpDateFrom.Value = new DateTime(now.Year, 1, 1);
                    dtpDateTo.Value = new DateTime(now.Year, 12, 31);

                }
            }
            catch (Exception)
            {

            }
        }
    }
}
