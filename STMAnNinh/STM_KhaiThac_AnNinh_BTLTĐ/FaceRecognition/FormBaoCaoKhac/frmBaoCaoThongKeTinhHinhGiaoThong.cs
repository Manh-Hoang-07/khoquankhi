using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SilverSea.Untilities;
using SilverSea.Databases;
using System.Threading.Tasks;
using System.Diagnostics;
using LiveCharts;
using LiveCharts.Wpf;
using System.Windows.Media;
using LiveCharts.Configurations;
using Newtonsoft.Json;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmBaoCaoThongKeTinhHinhGiaoThong : Form
    {
        public frmBaoCaoThongKeTinhHinhGiaoThong()
        {
            InitializeComponent();

            #region khai bao cho biểu đồ thay đổi giá trị liên tục (ConstantChanges)
            //To handle live data easily, in this case we built a specialized type
            //the MeasureModel class, it only contains 2 properties
            //DateTime and Value
            //We need to configure LiveCharts to handle MeasureModel class
            //The next code configures MEasureModel  globally, this means
            //that livecharts learns to plot MeasureModel and will use this config every time
            //a ChartValues instance uses this type.
            //this code ideally should only run once, when application starts is reccomended.
            //you can configure series in many ways, learn more at http://lvcharts.net/App/examples/v1/wpf/Types%20and%20Configuration

            var mapper = Mappers.Xy<MeasureModel>()
                //.X(model => model.DateTime.Ticks)   //use DateTime.Ticks as X
                .X(model => model.DateTime.Ticks)   //use DateTime.Ticks as X

                .Y(model => model.Value);           //use the value property as Y

            //lets save the mapper globally.
            Charting.For<MeasureModel>(mapper);

            //the ChartValues property will store our values array
            ChartValues = new ChartValues<MeasureModel>();
            chartSoLuongPhuongTien.Series = new SeriesCollection
                {
                    new LineSeries
                    {
                        Title = "Số lượng phương tiện lưu thông",
                        Values = ChartValues,
                        DataLabels = true,
                        PointGeometrySize = 18,
                        StrokeThickness = 4
                    }
                };
          
            chartSoLuongPhuongTien.AxisX.Add(new Axis
            {
                DisableAnimations = true,
                LabelFormatter = value => new System.DateTime((long)value).ToString("HH:mm:ss"),
                Separator = new Separator
                {
                    Step = TimeSpan.FromSeconds(5).Ticks
                }
            });

            SetAxisLimits(System.DateTime.Now);

            //The next code simulates data changes every 500 ms
            TimerThongKeSoLuongPhuongTienLuuThong = new Timer
            {
                Interval = 5000
            };
            TimerThongKeSoLuongPhuongTienLuuThong.Tick += TimerOnTick;
            R = new Random();
            //bat dau chay
            //Timer.Start();
            #endregion
        }


        List<bool> listIsConnect = new List<bool>(4);
        string[] listIPDiemGSSplit = null;
        DiemGiamSatCollection diemGS_GiaoThong = new DiemGiamSatCollection();

        private void frmRevenuesReports_Load(object sender, EventArgs e)
        {
            try
            {
                FullScreen();

                // Set the value of the double-buffering style bits to true.
                this.SetStyle(ControlStyles.DoubleBuffer |
                   ControlStyles.UserPaint |
                   ControlStyles.AllPaintingInWmPaint,
                   true);
                this.UpdateStyles();

                MainForm.configs.LoadDiemGiamSat_GiaoThong(ref diemGS_GiaoThong);
                if(diemGS_GiaoThong.Count > 0)
                {
                    for (int i = 0; i < diemGS_GiaoThong.Count; i++)
                    {
                        cbxLuuLuongTheoLoaiPhuongTien.Items.Add(diemGS_GiaoThong[i].MoTaDiemGS);
                    }
                }    
                ////DateTime dtFrom = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0).AddDays(-7);
                ////DateTime dtTo = DateTime.Now;
                ////ThongKeViPhamTheoLoaiPhuongTien(dtFrom, dtTo);
                ////ThongKeViPhamTheoLoiViPham(dtFrom, dtTo);
                ///
                cbxViPhamTheoLoaiPhuongTien.SelectedIndex = 0;
                cbxViPhamTheoLoiViPham.SelectedIndex = 0;
                cbxViPhamTheoDiaDiem.SelectedIndex = 0;
                cbxLuuLuongTheoLoaiPhuongTien.SelectedIndex = 0;

                TimerThongKeSoLuongPhuongTienLuuThong.Start();
                timerLuuLuongTucThoi.Start();

                BieuDoCanhBaoUnTacTrongNgay();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            
        }

        private void ThongKeViPhamTheoLoaiPhuongTienTron(DateTime dtFromTimKiem, DateTime dtToTimKiem)
        {
            try
            {
                long listCountXM = 0;
                long listCountOto = 0;

                int soNgay = (int)(dtToTimKiem.Date - dtFromTimKiem.Date).TotalDays;
                //MessageBox.Show(soNgay.ToString());
                for (int k = 0; k <= soNgay; k++)
                {
                    DateTime dtTrungGian = dtFromTimKiem.AddDays(k);
                    listNgay.Add(dtTrungGian.ToString("dd/MM/yyyy"));

                    DateTime dtFrom = new DateTime(dtTrungGian.Year, dtTrungGian.Month, dtTrungGian.Day, 0, 0, 0);
                    DateTime dtTo = new DateTime(dtTrungGian.Year, dtTrungGian.Month, dtTrungGian.Day, 23, 59, 59);

                    #region DenDo
                    string tenBangDenDo = "tblEventRL_" + dtFrom.ToString("yyyy_M");
                    Int64 countXM_DenDo = 0;
                    Int64 countOto_DenDo = 0;
                    //bao cao den do
                    string commandDenDo = "select count(id) as countID, VehicleType from " + tenBangDenDo + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by VehicleType";
                    DataTable dt_dendo = MainForm.configs.databaseConnection.GetTable(commandDenDo);
                    if (dt_dendo != null && dt_dendo.Rows.Count > 0)
                    {             
                        for (int i = 0; i < dt_dendo.Rows.Count; i++)
                        {
                            DataRow dtr = dt_dendo.Rows[i];
                            if (dtr["VehicleType"].ToString() == "2")
                                countOto_DenDo += Convert.ToInt64(dtr["countID"].ToString());
                            else
                                countXM_DenDo += Convert.ToInt64(dtr["countID"].ToString());
                        }
                    }
                    #endregion

                    #region DuongCam        
                    string tenBangDuongCam = "tblEventVC_" + dtFrom.ToString("yyyy_M");
                    Int64 countXM_DuongCam = 0;
                    Int64 countOto_DuongCam = 0;
                    //bao cao den do
                    string commandDuongCam = "select count(id) as countID, VehicleType from " + tenBangDuongCam + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by VehicleType";
                    DataTable dt_DuongCam = MainForm.configs.databaseConnection.GetTable(commandDuongCam);
                    if (dt_DuongCam != null && dt_DuongCam.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt_DuongCam.Rows.Count; i++)
                        {
                            DataRow dtr = dt_DuongCam.Rows[i];
                            if (dtr["VehicleType"].ToString() == "2")
                                countOto_DuongCam += Convert.ToInt64(dtr["countID"].ToString());
                            else
                                countXM_DuongCam += Convert.ToInt64(dtr["countID"].ToString());
                        }
                    }
                    #endregion

                    #region DeVach/SaiLa

                    string tenBangDeVach = "tblEventDV_" + dtFrom.ToString("yyyy_M");
                    Int64 countXM_DeVach = 0;
                    Int64 countOto_DeVach = 0;
                    //bao cao den do
                    string commandDeVach = "select count(id) as countID, VehicleType from " + tenBangDeVach + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by VehicleType";
                    DataTable dt_DeVach = MainForm.configs.databaseConnection.GetTable(commandDeVach);
                    if (dt_DeVach != null && dt_DeVach.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt_DeVach.Rows.Count; i++)
                        {
                            DataRow dtr = dt_DeVach.Rows[i];
                            if (dtr["VehicleType"].ToString() == "2")
                                countOto_DeVach += Convert.ToInt64(dtr["countID"].ToString());
                            else
                                countXM_DeVach += Convert.ToInt64(dtr["countID"].ToString());
                        }
                    }

                    #endregion

                    #region NguocChieu

                    string tenBangNguocChieu = "tblEventNC_" + dtFrom.ToString("yyyy_M");
                    Int64 countXM_NguocChieu = 0;
                    Int64 countOto_NguocChieu = 0;
                    //bao cao den do
                    string commandNguocChieu = "select count(id) as countID, VehicleType from " + tenBangNguocChieu + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by VehicleType";
                    DataTable dt_NguocChieu = MainForm.configs.databaseConnection.GetTable(commandNguocChieu);
                    if (dt_NguocChieu != null && dt_NguocChieu.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt_NguocChieu.Rows.Count; i++)
                        {
                            DataRow dtr = dt_NguocChieu.Rows[i];
                            if (dtr["VehicleType"].ToString() == "2")
                                countOto_NguocChieu += Convert.ToInt64(dtr["countID"].ToString());
                            else
                                countXM_NguocChieu += Convert.ToInt64(dtr["countID"].ToString());
                        }
                    }

                    #endregion

                    #region DungDo

                    string tenBangDungDo = "tblEventDD_" + dtFrom.ToString("yyyy_M");
                    Int64 countXM_DungDo = 0;
                    Int64 countOto_DungDo = 0;
                    //bao cao den do
                    string commandDungDo = "select count(id) as countID, VehicleType from " + tenBangDungDo + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by VehicleType";
                    DataTable dt_DungDo = MainForm.configs.databaseConnection.GetTable(commandDungDo);
                    if (dt_DungDo != null && dt_DungDo.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt_DungDo.Rows.Count; i++)
                        {
                            DataRow dtr = dt_DungDo.Rows[i];
                            if (dtr["VehicleType"].ToString() == "2")
                                countOto_DungDo += Convert.ToInt64(dtr["countID"].ToString());
                            else
                                countXM_DungDo += Convert.ToInt64(dtr["countID"].ToString());
                        }
                    }

                    #endregion

                    #region MuBaoHiem

                    string tenBangMuBaoHiem = "tblEventMBH_" + dtFrom.ToString("yyyy_M");
                    Int64 countXM_MuBaoHiem = 0;
                    Int64 countOto_MuBaoHiem = 0;
                    //bao cao den do
                    string commandMuBaoHiem = "select count(id) from " + tenBangMuBaoHiem + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "'";
                    object obMuBaoHiem = MainForm.configs.databaseConnection.GetValue(commandMuBaoHiem);
                    if (obMuBaoHiem != null && obMuBaoHiem.ToString() != "")
                        countXM_MuBaoHiem = Convert.ToInt64(obMuBaoHiem.ToString());

                    #endregion

                    #region QuaSoNguoi

                    string tenBangQuaSoNguoi = "tblEventSoNguoi_" + dtFrom.ToString("yyyy_M");
                    Int64 countXM_QuaSoNguoi = 0;
                    Int64 countOto_QuaSoNguoi = 0;
                    //bao cao den do
                    string commandQuaSoNguoi = "select count(id) from " + tenBangQuaSoNguoi + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "'";
                    object obQuaSoNguoi = MainForm.configs.databaseConnection.GetValue(commandQuaSoNguoi);
                    if (obQuaSoNguoi != null && obQuaSoNguoi.ToString() != "")
                        countXM_QuaSoNguoi = Convert.ToInt64(obQuaSoNguoi.ToString());

                    #endregion

                    listCountXM += (countXM_DenDo + countXM_DuongCam + countXM_DeVach + countXM_NguocChieu + countXM_DungDo + countXM_MuBaoHiem + countXM_QuaSoNguoi);
                    listCountOto += (countOto_DenDo + countOto_DuongCam + countOto_DeVach + countOto_NguocChieu + countOto_DungDo + countOto_MuBaoHiem + countOto_QuaSoNguoi);
                }

                HienBieuDoTronLoaiPhuongTienViPham(listCountXM, listCountOto);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void ThongKeViPhamTheoLoaiPhuongTien(DateTime dtFromTimKiem, DateTime dtToTimKiem)
        {
            try
            {
                List<Int64> listCountXM = new List<long>();
                List<Int64> listCountOto = new List<long>();
                List<string> listNgay = new List<string>();
                int soNgay = (int)(dtToTimKiem.Date - dtFromTimKiem.Date).TotalDays;
                MessageBox.Show(soNgay.ToString());
                for (int k = 0; k <= soNgay; k++)
                {
                    DateTime dtTrungGian = dtFromTimKiem.AddDays(k);
                    listNgay.Add(dtTrungGian.ToString("dd/MM/yyyy"));

                    DateTime dtFrom = new DateTime(dtTrungGian.Year, dtTrungGian.Month, dtTrungGian.Day, 0, 0, 0);
                    DateTime dtTo = new DateTime(dtTrungGian.Year, dtTrungGian.Month, dtTrungGian.Day, 23, 59, 59);

                    #region DenDo
                    string tenBangDenDo = "tblEventRL_" + dtFrom.ToString("yyyy_M");
                    Int64 countXM_DenDo = 0;
                    Int64 countOto_DenDo = 0;
                    //bao cao den do
                    string commandDenDo = "select count(id) as countID, VehicleType from " + tenBangDenDo + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by VehicleType";
                    DataTable dt_dendo = MainForm.configs.databaseConnection.GetTable(commandDenDo);
                    if (dt_dendo != null && dt_dendo.Rows.Count > 0)
                    {
                        MessageBox.Show(dt_dendo.Rows.Count.ToString());
                        for (int i = 0; i < dt_dendo.Rows.Count; i++)
                        {
                            DataRow dtr = dt_dendo.Rows[i];
                            if (dtr["VehicleType"].ToString() == "2")
                                countOto_DenDo += Convert.ToInt64(dtr["countID"].ToString());
                            else
                                countXM_DenDo += Convert.ToInt64(dtr["countID"].ToString());
                        }
                    }
                    #endregion

                    #region DuongCam        
                    string tenBangDuongCam = "tblEventVC_" + dtFrom.ToString("yyyy_M");
                    Int64 countXM_DuongCam = 0;
                    Int64 countOto_DuongCam = 0;
                    //bao cao den do
                    string commandDuongCam = "select count(id) as countID, VehicleType from " + tenBangDuongCam + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by VehicleType";
                    DataTable dt_DuongCam = MainForm.configs.databaseConnection.GetTable(commandDuongCam);
                    if (dt_DuongCam != null && dt_DuongCam.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt_DuongCam.Rows.Count; i++)
                        {
                            DataRow dtr = dt_DuongCam.Rows[i];
                            if (dtr["VehicleType"].ToString() == "2")
                                countOto_DuongCam += Convert.ToInt64(dtr["countID"].ToString());
                            else
                                countXM_DuongCam += Convert.ToInt64(dtr["countID"].ToString());
                        }
                    }           
                    #endregion

                    #region DeVach/SaiLa
           
                    string tenBangDeVach = "tblEventDV_" + dtFrom.ToString("yyyy_M");
                    Int64 countXM_DeVach = 0;
                    Int64 countOto_DeVach = 0;
                    //bao cao den do
                    string commandDeVach = "select count(id) as countID, VehicleType from " + tenBangDeVach + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by VehicleType";
                    DataTable dt_DeVach = MainForm.configs.databaseConnection.GetTable(commandDeVach);
                    if (dt_DeVach != null && dt_DeVach.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt_DeVach.Rows.Count; i++)
                        {
                            DataRow dtr = dt_DeVach.Rows[i];
                            if (dtr["VehicleType"].ToString() == "2")
                                countOto_DeVach += Convert.ToInt64(dtr["countID"].ToString());
                            else
                                countXM_DeVach += Convert.ToInt64(dtr["countID"].ToString());
                        }
                    }
             
                    #endregion

                    #region NguocChieu
          
                    string tenBangNguocChieu = "tblEventNC_" + dtFrom.ToString("yyyy_M");
                    Int64 countXM_NguocChieu = 0;
                    Int64 countOto_NguocChieu = 0;
                    //bao cao den do
                    string commandNguocChieu = "select count(id) as countID, VehicleType from " + tenBangNguocChieu + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by VehicleType";
                    DataTable dt_NguocChieu = MainForm.configs.databaseConnection.GetTable(commandNguocChieu);
                    if (dt_NguocChieu != null && dt_NguocChieu.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt_NguocChieu.Rows.Count; i++)
                        {
                            DataRow dtr = dt_NguocChieu.Rows[i];
                            if (dtr["VehicleType"].ToString() == "2")
                                countOto_NguocChieu += Convert.ToInt64(dtr["countID"].ToString());
                            else
                                countXM_NguocChieu += Convert.ToInt64(dtr["countID"].ToString());
                        }
                    }
          
                    #endregion

                    #region DungDo
           
                    string tenBangDungDo = "tblEventDD_" + dtFrom.ToString("yyyy_M");
                    Int64 countXM_DungDo = 0;
                    Int64 countOto_DungDo = 0;
                    //bao cao den do
                    string commandDungDo = "select count(id) as countID, VehicleType from " + tenBangDungDo + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by VehicleType";
                    DataTable dt_DungDo = MainForm.configs.databaseConnection.GetTable(commandDungDo);
                    if (dt_DungDo != null && dt_DungDo.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt_DungDo.Rows.Count; i++)
                        {
                            DataRow dtr = dt_DungDo.Rows[i];
                            if (dtr["VehicleType"].ToString() == "2")
                                countOto_DungDo += Convert.ToInt64(dtr["countID"].ToString());
                            else
                                countXM_DungDo += Convert.ToInt64(dtr["countID"].ToString());
                        }
                    }
              
                    #endregion

                    #region MuBaoHiem
            
                    string tenBangMuBaoHiem = "tblEventMBH_" + dtFrom.ToString("yyyy_M");
                    Int64 countXM_MuBaoHiem = 0;
                    Int64 countOto_MuBaoHiem = 0;
                    //bao cao den do
                    string commandMuBaoHiem = "select count(id) from " + tenBangMuBaoHiem + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "'";
                    object obMuBaoHiem = MainForm.configs.databaseConnection.GetValue(commandMuBaoHiem);
                    if (obMuBaoHiem != null && obMuBaoHiem.ToString() != "")
                        countXM_MuBaoHiem = Convert.ToInt64(obMuBaoHiem.ToString());

                    #endregion

                    #region QuaSoNguoi

                    string tenBangQuaSoNguoi = "tblEventSoNguoi_" + dtFrom.ToString("yyyy_M");
                    Int64 countXM_QuaSoNguoi = 0;
                    Int64 countOto_QuaSoNguoi = 0;
                    //bao cao den do
                    string commandQuaSoNguoi = "select count(id) from " + tenBangQuaSoNguoi + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "'";
                    object obQuaSoNguoi = MainForm.configs.databaseConnection.GetValue(commandQuaSoNguoi);
                    if (obQuaSoNguoi != null && obQuaSoNguoi.ToString() != "")
                        countXM_QuaSoNguoi = Convert.ToInt64(obQuaSoNguoi.ToString());

                    #endregion

                    listCountXM.Add(countXM_DenDo + countXM_DuongCam + countXM_DeVach + countXM_NguocChieu + countXM_DungDo + countXM_MuBaoHiem + countXM_QuaSoNguoi);
                    listCountOto.Add(countOto_DenDo + countOto_DuongCam + countOto_DeVach + countOto_NguocChieu + countOto_DungDo + countOto_MuBaoHiem + countOto_QuaSoNguoi);
                }
                MessageBox.Show(listCountXM.Count.ToString());
                //HienBieuDoNgangLoaiPhuongTienViPham(listNgay, listCountXM, listCountOto, chartViPhamLoaiPhuongTien);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }

        List<ListDateTimeTimKiem> listDateTimeTimKiems = new List<ListDateTimeTimKiem>();
        private void ThongKeViPhamTheoLoiViPhamTron(DateTime dtFromTimKiem, DateTime dtToTimKiem)
        {
            try
            {    
                Int64 listCount_DenDo = 0;
                Int64 listCount_DuongCam = 0;
                Int64 listCount_SaiLan = 0;
                Int64 listCount_NguocChieu = 0;
                Int64 listCount_DungDo = 0;
                Int64 listCount_MuBaoHiem = 0;
                Int64 listCount_QuaSoNguoi = 0;

                #region tinh toan dateFrom, dateTo
                DateTime dateFrom = dtFromTimKiem;
                DateTime dateTo = dtToTimKiem;
      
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

                for (int k = 0; k < listDateTimeTimKiems.Count; k++)
                {                  
                    DateTime dtFrom = listDateTimeTimKiems[k].dateTimeFrom;
                    DateTime dtTo = listDateTimeTimKiems[k].dateTimeTo;

                    #region DenDo
                    string tenBangDenDo = "tblEventRL_" + dtFrom.ToString("yyyy_M");
                    Int64 count_DenDo = 0;
                    //bao cao den do
                    string commandDenDo = "select count(id) from " + tenBangDenDo + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "'";
                    object ob_dendo = MainForm.configs.databaseConnection.GetValue(commandDenDo);
                    if (ob_dendo != null && ob_dendo.ToString() != "")
                        count_DenDo = Convert.ToInt64(ob_dendo.ToString());
                    listCount_DenDo += (count_DenDo);
                    #endregion

                    #region DuongCam
                    string tenBangDuongCam = "tblEventVC_" + dtFrom.ToString("yyyy_M");
                    Int64 count_DuongCam = 0;
                    //bao cao den do
                    string commandDuongCam = "select count(id) from " + tenBangDuongCam + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "'";
                    object ob_DuongCam = MainForm.configs.databaseConnection.GetValue(commandDuongCam);
                    if (ob_DuongCam != null && ob_DuongCam.ToString() != "")
                        count_DuongCam = Convert.ToInt64(ob_DuongCam.ToString());
                    listCount_DuongCam += (count_DuongCam);
                    #endregion

                    #region DeVach/sailan
                    string tenBangDeVach = "tblEventDV_" + dtFrom.ToString("yyyy_M");
                    Int64 count_DeVach = 0;
                    //bao cao den do
                    string commandDeVach = "select count(id) from " + tenBangDeVach + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "'";
                    object ob_DeVach = MainForm.configs.databaseConnection.GetValue(commandDeVach);
                    if (ob_DeVach != null && ob_DeVach.ToString() != "")
                        count_DeVach = Convert.ToInt64(ob_DeVach.ToString());
                    listCount_SaiLan += (count_DeVach);
                    #endregion

                    #region NguocChieu
                    string tenBangNguocChieu = "tblEventNC_" + dtFrom.ToString("yyyy_M");
                    Int64 count_NguocChieu = 0;
                    //bao cao den do
                    string commandNguocChieu = "select count(id) from " + tenBangNguocChieu + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "'";
                    object ob_NguocChieu = MainForm.configs.databaseConnection.GetValue(commandNguocChieu);
                    if (ob_NguocChieu != null && ob_NguocChieu.ToString() != "")
                        count_NguocChieu = Convert.ToInt64(ob_NguocChieu.ToString());
                    listCount_NguocChieu += (count_NguocChieu);
                    #endregion

                    #region DungDo
                    string tenBangDungDo = "tblEventDD_" + dtFrom.ToString("yyyy_M");
                    Int64 count_DungDo = 0;
                    //bao cao den do
                    string commandDungDo = "select count(id) from " + tenBangDungDo + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "'";
                    object ob_DungDo = MainForm.configs.databaseConnection.GetValue(commandDungDo);
                    if (ob_DungDo != null && ob_DungDo.ToString() != "")
                        count_DungDo = Convert.ToInt64(ob_DungDo.ToString());
                    listCount_DungDo += (count_DungDo);
                    #endregion

                    #region MuBaoHiem
                    string tenBangMuBaoHiem = "tblEventMBH_" + dtFrom.ToString("yyyy_M");
                    Int64 count_MuBaoHiem = 0;
                    //bao cao den do
                    string commandMuBaoHiem = "select count(id) from " + tenBangMuBaoHiem + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "'";
                    object ob_MuBaoHiem = MainForm.configs.databaseConnection.GetValue(commandMuBaoHiem);
                    if (ob_MuBaoHiem != null && ob_MuBaoHiem.ToString() != "")
                        count_MuBaoHiem = Convert.ToInt64(ob_MuBaoHiem.ToString());
                    listCount_MuBaoHiem += (count_MuBaoHiem);
                    #endregion

                    #region QuaSoNguoi
                    string tenBangQuaSoNguoi = "tblEventSoNguoi_" + dtFrom.ToString("yyyy_M");
                    Int64 count_QuaSoNguoi = 0;
                    //bao cao den do
                    string commandQuaSoNguoi = "select count(id) from " + tenBangQuaSoNguoi + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "'";
                    object ob_QuaSoNguoi = MainForm.configs.databaseConnection.GetValue(commandQuaSoNguoi);
                    if (ob_QuaSoNguoi != null && ob_QuaSoNguoi.ToString() != "")
                        count_QuaSoNguoi = Convert.ToInt64(ob_QuaSoNguoi.ToString());
                    listCount_QuaSoNguoi += (count_QuaSoNguoi);
                    #endregion
                }

                HienBieuDoTronLoiViPham(listCount_DenDo, listCount_DuongCam, listCount_SaiLan, listCount_NguocChieu, listCount_DungDo, listCount_MuBaoHiem, listCount_QuaSoNguoi);
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
 
        private void ThongKeViPhamTheoDiaDiemTron(DateTime dtFromTimKiem, DateTime dtToTimKiem)
        {
            try
            {
                //DiemGiamSatCollection diemGS_GiaoThong = new DiemGiamSatCollection();
                //MainForm.configs.LoadDiemGiamSat_GiaoThong(ref diemGS_GiaoThong);

                #region tinh toan dateFrom, dateTo
                DateTime dateFrom = dtFromTimKiem;
                DateTime dateTo = dtToTimKiem;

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

                for (int k = 0; k < listDateTimeTimKiems.Count; k++)
                {
                    DateTime dtFrom = listDateTimeTimKiems[k].dateTimeFrom;
                    DateTime dtTo = listDateTimeTimKiems[k].dateTimeTo;

                    #region DenDo
                    string tenBangDenDo = "tblEventRL_" + dtFrom.ToString("yyyy_M");               
                    //bao cao den do
                    string commandDenDo = "select count(id) as countID, MaSoDiemGS, MaSoHuongGS from " + tenBangDenDo + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by MaSoDiemGS, MaSoHuongGS";
                    DataTable dt_DenDo = MainForm.configs.databaseConnection.GetTable(commandDenDo);
                    if (dt_DenDo != null && dt_DenDo.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt_DenDo.Rows.Count; i++)
                        {
                            DataRow dtr = dt_DenDo.Rows[i];
                            int countViPham = Convert.ToInt32(dtr["countID"].ToString());
                            int maSoDiemGS = Convert.ToInt32(dtr["MaSoDiemGS"].ToString());
                            int maSoHuongGS = Convert.ToInt32(dtr["MaSoHuongGS"].ToString());
                            for (int j = 0; j < diemGS_GiaoThong.Count; j++)
                            {
                                if (diemGS_GiaoThong[j].MaSoDiemGS == maSoDiemGS && diemGS_GiaoThong[j].MaSoHuongGS == maSoHuongGS)
                                {
                                    diemGS_GiaoThong[j].CountViPhams += countViPham;
                                    break;
                                }
                            }
                        }
                    }
                    #endregion

                    #region DuongCam
                    string tenBangDuongCam = "tblEventVC_" + dtFrom.ToString("yyyy_M");
                    //bao cao den do
                    string commandDuongCam = "select count(id) as countID, MaSoDiemGS, MaSoHuongGS from " + tenBangDuongCam + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by MaSoDiemGS, MaSoHuongGS";
                    DataTable dt_DuongCam = MainForm.configs.databaseConnection.GetTable(commandDuongCam);
                    if (dt_DuongCam != null && dt_DuongCam.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt_DuongCam.Rows.Count; i++)
                        {
                            DataRow dtr = dt_DuongCam.Rows[i];
                            int countViPham = Convert.ToInt32(dtr["countID"].ToString());
                            int maSoDiemGS = Convert.ToInt32(dtr["MaSoDiemGS"].ToString());
                            int maSoHuongGS = Convert.ToInt32(dtr["MaSoHuongGS"].ToString());
                            for (int j = 0; j < diemGS_GiaoThong.Count; j++)
                            {
                                if (diemGS_GiaoThong[j].MaSoDiemGS == maSoDiemGS && diemGS_GiaoThong[j].MaSoHuongGS == maSoHuongGS)
                                {
                                    diemGS_GiaoThong[j].CountViPhams += countViPham;
                                    break;
                                }
                            }
                        }
                    }
                    #endregion

                    #region DeVach
                    string tenBangDeVach = "tblEventDV_" + dtFrom.ToString("yyyy_M");
                    //bao cao den do
                    string commandDeVach = "select count(id) as countID, MaSoDiemGS, MaSoHuongGS from " + tenBangDeVach + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by MaSoDiemGS, MaSoHuongGS";
                    DataTable dt_DeVach = MainForm.configs.databaseConnection.GetTable(commandDeVach);
                    if (dt_DeVach != null && dt_DeVach.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt_DeVach.Rows.Count; i++)
                        {
                            DataRow dtr = dt_DeVach.Rows[i];
                            int countViPham = Convert.ToInt32(dtr["countID"].ToString());
                            int maSoDiemGS = Convert.ToInt32(dtr["MaSoDiemGS"].ToString());
                            int maSoHuongGS = Convert.ToInt32(dtr["MaSoHuongGS"].ToString());
                            for (int j = 0; j < diemGS_GiaoThong.Count; j++)
                            {
                                if (diemGS_GiaoThong[j].MaSoDiemGS == maSoDiemGS && diemGS_GiaoThong[j].MaSoHuongGS == maSoHuongGS)
                                {
                                    diemGS_GiaoThong[j].CountViPhams += countViPham;
                                    break;
                                }
                            }
                        }
                    }
                    #endregion

                    #region NguocChieu
                    string tenBangNguocChieu = "tblEventNC_" + dtFrom.ToString("yyyy_M");
                    //bao cao den do
                    string commandNguocChieu = "select count(id) as countID, MaSoDiemGS, MaSoHuongGS from " + tenBangNguocChieu + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by MaSoDiemGS, MaSoHuongGS";
                    DataTable dt_NguocChieu = MainForm.configs.databaseConnection.GetTable(commandNguocChieu);
                    if (dt_NguocChieu != null && dt_NguocChieu.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt_NguocChieu.Rows.Count; i++)
                        {
                            DataRow dtr = dt_NguocChieu.Rows[i];
                            int countViPham = Convert.ToInt32(dtr["countID"].ToString());
                            int maSoDiemGS = Convert.ToInt32(dtr["MaSoDiemGS"].ToString());
                            int maSoHuongGS = Convert.ToInt32(dtr["MaSoHuongGS"].ToString());
                            for (int j = 0; j < diemGS_GiaoThong.Count; j++)
                            {
                                if (diemGS_GiaoThong[j].MaSoDiemGS == maSoDiemGS && diemGS_GiaoThong[j].MaSoHuongGS == maSoHuongGS)
                                {
                                    diemGS_GiaoThong[j].CountViPhams += countViPham;
                                    break;
                                }
                            }
                        }
                    }
                    #endregion

                    #region DungDo
                    string tenBangDungDo = "tblEventDD_" + dtFrom.ToString("yyyy_M");
                    //bao cao den do
                    string commandDungDo = "select count(id) as countID, MaSoDiemGS, MaSoHuongGS from " + tenBangDungDo + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by MaSoDiemGS, MaSoHuongGS";
                    DataTable dt_DungDo = MainForm.configs.databaseConnection.GetTable(commandDungDo);
                    if (dt_DungDo != null && dt_DungDo.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt_DungDo.Rows.Count; i++)
                        {
                            DataRow dtr = dt_DungDo.Rows[i];
                            int countViPham = Convert.ToInt32(dtr["countID"].ToString());
                            int maSoDiemGS = Convert.ToInt32(dtr["MaSoDiemGS"].ToString());
                            int maSoHuongGS = Convert.ToInt32(dtr["MaSoHuongGS"].ToString());
                            for (int j = 0; j < diemGS_GiaoThong.Count; j++)
                            {
                                if (diemGS_GiaoThong[j].MaSoDiemGS == maSoDiemGS && diemGS_GiaoThong[j].MaSoHuongGS == maSoHuongGS)
                                {
                                    diemGS_GiaoThong[j].CountViPhams += countViPham;
                                    break;
                                }
                            }
                        }
                    }
                    #endregion

                    #region MuBaoHiem
                    string tenBangMuBaoHiem = "tblEventMBH_" + dtFrom.ToString("yyyy_M");
                    //bao cao den do
                    string commandMuBaoHiem = "select count(id) as countID, MaSoDiemGS, MaSoHuongGS from " + tenBangMuBaoHiem + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by MaSoDiemGS, MaSoHuongGS";
                    DataTable dt_MuBaoHiem = MainForm.configs.databaseConnection.GetTable(commandMuBaoHiem);
                    if (dt_MuBaoHiem != null && dt_MuBaoHiem.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt_MuBaoHiem.Rows.Count; i++)
                        {
                            DataRow dtr = dt_MuBaoHiem.Rows[i];
                            int countViPham = Convert.ToInt32(dtr["countID"].ToString());
                            int maSoDiemGS = Convert.ToInt32(dtr["MaSoDiemGS"].ToString());
                            int maSoHuongGS = Convert.ToInt32(dtr["MaSoHuongGS"].ToString());
                            for (int j = 0; j < diemGS_GiaoThong.Count; j++)
                            {
                                if (diemGS_GiaoThong[j].MaSoDiemGS == maSoDiemGS && diemGS_GiaoThong[j].MaSoHuongGS == maSoHuongGS)
                                {
                                    diemGS_GiaoThong[j].CountViPhams += countViPham;
                                    break;
                                }
                            }
                        }
                    }
                    #endregion

                    #region QuaSoNguoi
                    string tenBangQuaSoNguoi = "tblEventSoNguoi_" + dtFrom.ToString("yyyy_M");
                    //bao cao den do
                    string commandQuaSoNguoi = "select count(id) as countID, MaSoDiemGS, MaSoHuongGS from " + tenBangQuaSoNguoi + " where XacNhanXoa = '0' and EventDateTime >= '" + dtFrom + "' and EventDateTime <= '" + dtTo + "' group by MaSoDiemGS, MaSoHuongGS";
                    DataTable dt_QuaSoNguoi = MainForm.configs.databaseConnection.GetTable(commandQuaSoNguoi);
                    if (dt_QuaSoNguoi != null && dt_QuaSoNguoi.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt_QuaSoNguoi.Rows.Count; i++)
                        {
                            DataRow dtr = dt_QuaSoNguoi.Rows[i];
                            int countViPham = Convert.ToInt32(dtr["countID"].ToString());
                            int maSoDiemGS = Convert.ToInt32(dtr["MaSoDiemGS"].ToString());
                            int maSoHuongGS = Convert.ToInt32(dtr["MaSoHuongGS"].ToString());
                            for (int j = 0; j < diemGS_GiaoThong.Count; j++)
                            {
                                if (diemGS_GiaoThong[j].MaSoDiemGS == maSoDiemGS && diemGS_GiaoThong[j].MaSoHuongGS == maSoHuongGS)
                                {
                                    diemGS_GiaoThong[j].CountViPhams += countViPham;
                                    break;
                                }
                            }
                        }
                    }
                    #endregion
                }

                HienBieuDoTronDiaDiem(diemGS_GiaoThong);
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
    

        // Full screen
        private void FullScreen()
        {
            //flpKhuonMatMoi.Anchor = AnchorStyles.Top;
            //dataGridView1.Anchor = AnchorStyles.Top;
            //PagingPanel.Anchor = AnchorStyles.Top;

            // save window position
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            Win32.SetWinFullScreen(this.Handle, 0, 0);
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
        List<string> listNgay = new List<string>();
        int chonXeTinh = 0;
        string commandDK = "";
        int loaiThongKe = 0;//0-Số luong, 1-Lưu lượng
        private void btnRunReport_Click(object sender, EventArgs e)
        {
           
        }


        private void frmSummaryReports_FormClosing(object sender, FormClosingEventArgs e)
        {
            //this.Close();
        }

        string bienSoTimKiem = "";
        string viTriTimKiem = "";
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
                        if (bienSoTimKiem == "")
                        {
                            //for (int j = 0; j < listDateTimeTimKiemsTheoNgays.Count; j++)
                            //{
                            //    string bangDatabase = "tblEventDamDong_" + listDateTimeTimKiemsTheoNgays[j].dateTimeFrom.ToString("yyyy_MM");
                            //    string commandString = "select count(ID) from " + bangDatabase + " where EventDateTime >= '" + listDateTimeTimKiemsTheoNgays[j].dateTimeFrom + "' and EventDateTime <= '" + listDateTimeTimKiemsTheoNgays[j].dateTimeTo + "' and isXoaTam = '0'" + commandDK;

                            //    object ob = MainForm.configs.GetValueDD(commandString);
                            //    if (ob != null)
                            //    {
                            //        listDateTimeTimKiemsTheoNgays[j].damdong = Convert.ToInt64(ob.ToString());
                            //    }
                            //}
                        }
                        #endregion

                        #region khuôn mặt
                        if (bienSoTimKiem == "")
                        {
                            for (int j = 0; j < listDateTimeTimKiemsTheoNgays.Count; j++)
                            {
                                //string bangDatabase = "tblEvent_" + listDateTimeTimKiemsTheoNgays[j].dateTimeFrom.ToString("yyyy_MM");
                                //string commandString = "select count(ID) from " + bangDatabase + " where isXoaTam = '0' and EventDateTime >= '" + listDateTimeTimKiemsTheoNgays[j].dateTimeFrom + "' and EventDateTime <= '" + listDateTimeTimKiemsTheoNgays[j].dateTimeTo + "'" + commandDK;

                                //object ob = MainForm.configs.GetValue(commandString);
                                //if (ob != null)
                                //{
                                //    listDateTimeTimKiemsTheoNgays[j].khuonmat = Convert.ToInt64(ob.ToString());
                                //}
                            }
                        }
                        #endregion

                        if (loaiThongKe == 0)
                        {
                            #region biển số theo số lượng
                            //for (int j = 0; j < listDateTimeTimKiemsTheoNgays.Count; j++)
                            //{
                            //    string bangDatabase = "tblEvent_" + listDateTimeTimKiemsTheoNgays[j].dateTimeFrom.ToString("yyyy_MM");

                            //    DateTime datetimeStart = listDateTimeTimKiemsTheoNgays[j].dateTimeFrom;
                            //    DateTime datetimeStop = listDateTimeTimKiemsTheoNgays[j].dateTimeTo;

                            //    //string commandDK = "";
                            //    if (chonXeTinh == 1)//xe tinh ca mau
                            //        commandDK += " and (PlateNumber like '17%')";
                            //    else if (chonXeTinh == 2)//xe tinh khác
                            //        commandDK += " and (PlateNumber not like '17%')";

                            //    string commandStringDD1 = "select VehicleType, count(ID) from STM_BienSo1.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + " group by VehicleType";
                            //    string commandStringDD2 = "select VehicleType, count(ID) from STM_BienSo2.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + " group by VehicleType";
                            //    string commandStringDD3 = "select VehicleType, count(ID) from STM_BienSo3.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + " group by VehicleType";
                            //    string commandStringDD4 = "select VehicleType, count(ID) from STM_BienSo4.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + " group by VehicleType";
                            //    string commandStringDD5 = "select VehicleType, count(ID) from STM_BienSo5.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + " group by VehicleType";

                            //    Int32 count0 = 0;
                            //    Int32 count1 = 0;
                            //    Int32 count2 = 0;
                            //    string commandString = commandStringDD1 + " UNION ALL " + commandStringDD2 + " UNION ALL " + commandStringDD3 + " UNION ALL " + commandStringDD4 + " UNION ALL " + commandStringDD5;

                            //    DataTable table = MainForm.configs.GetTableBS(commandString);
                            //    if (table != null)
                            //    {
                            //        int numRows = table.Rows.Count;
                            //        if (numRows > 0)
                            //        {
                            //            for (int index = 0; index < numRows; index++)
                            //            {
                            //                DataRow dtr = table.Rows[index];
                            //                int loaiXe = Convert.ToInt32(dtr[0].ToString());
                            //                if (loaiXe == 0)
                            //                    count0 += Convert.ToInt32(dtr[1].ToString());
                            //                else if (loaiXe == 1)
                            //                    count1 += Convert.ToInt32(dtr[1].ToString());
                            //                else if (loaiXe == 2)
                            //                    count2 += Convert.ToInt32(dtr[1].ToString());
                            //            }
                            //        }
                            //        table.Dispose();
                            //    }

                            //    listDateTimeTimKiemsTheoNgays[j].xemay = count0 + count1;
                            //    listDateTimeTimKiemsTheoNgays[j].oto = count2;
                            //}
                            #endregion
                        }
                        else
                        {
                            #region biển số theo lưu lượng
                            //for (int j = 0; j < listDateTimeTimKiemsTheoNgays.Count; j++)
                            //{
                            //    string bangDatabase = "tblEvent_" + listDateTimeTimKiemsTheoNgays[j].dateTimeFrom.ToString("yyyy_MM");

                            //    DateTime datetimeStart = listDateTimeTimKiemsTheoNgays[j].dateTimeFrom;
                            //    DateTime datetimeStop = listDateTimeTimKiemsTheoNgays[j].dateTimeTo;

                            //    //string commandDK = "";
                            //    if (chonXeTinh == 1)//xe tinh ca mau
                            //        commandDK += " and (PlateNumber like '17%')";
                            //    else if (chonXeTinh == 2)//xe tinh khác
                            //        commandDK += " and (PlateNumber not like '17%')";

                            //    List<ObjectBS_NgayGio> listBS_NgayGios = new List<ObjectBS_NgayGio>();
                            //    string commandStringDD1 = "select PlateNumber, VehicleType, EventDateTime from STM_BienSo1.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + "";
                            //    DataTable table = MainForm.configs.GetTableBS(commandStringDD1);
                            //    Int64 countXeMay = 0;
                            //    Int64 countOto = 0;
                            //    if (table != null)
                            //    {
                            //        int numRows = table.Rows.Count;
                            //        if (numRows > 0)
                            //        {
                            //            for (int index = 0; index < numRows; index++)
                            //            {
                            //                DataRow dtr = table.Rows[index];
                            //                string bienSo = dtr["PlateNumber"].ToString();
                            //                int loaiXe = Convert.ToInt32(dtr["VehicleType"].ToString());
                            //                DateTime ngayGio = Convert.ToDateTime(dtr["EventDateTime"].ToString());
                            //                bool isThemMoi = true;
                            //                //biển số lập lại 60giây sẽ bỏ qua
                            //                for (int i = 0; i < listBS_NgayGios.Count; i++)
                            //                {
                            //                    if(listBS_NgayGios[i].bienSo == bienSo && listBS_NgayGios[i].ngayGio.AddSeconds(60) >= ngayGio)
                            //                    {
                            //                        isThemMoi = false;
                            //                        break;
                            //                    }
                            //                }

                            //                if(isThemMoi)
                            //                {
                            //                    ObjectBS_NgayGio objectBS_NgayGio = new ObjectBS_NgayGio();
                            //                    objectBS_NgayGio.bienSo = bienSo;
                            //                    objectBS_NgayGio.loaiXe = loaiXe;
                            //                    objectBS_NgayGio.ngayGio = ngayGio;
                            //                    listBS_NgayGios.Add(objectBS_NgayGio);
                            //                    if (loaiXe == 2)
                            //                        countOto++;
                            //                    else countXeMay++;
                            //                }
                            //            }
                            //        }
                            //        table.Dispose();
                            //    }

                            //    #region STM_BienSo2
                            //    listBS_NgayGios.Clear();
                            //    string commandStringDD2 = "select PlateNumber, VehicleType, EventDateTime from STM_BienSo2.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + "";
                            //    table = MainForm.configs.GetTableBS(commandStringDD2);
                    
                            //    if (table != null)
                            //    {
                            //        int numRows = table.Rows.Count;
                            //        if (numRows > 0)
                            //        {
                            //            for (int index = 0; index < numRows; index++)
                            //            {
                            //                DataRow dtr = table.Rows[index];
                            //                string bienSo = dtr["PlateNumber"].ToString();
                            //                int loaiXe = Convert.ToInt32(dtr["VehicleType"].ToString());
                            //                DateTime ngayGio = Convert.ToDateTime(dtr["EventDateTime"].ToString());
                            //                bool isThemMoi = true;
                            //                //biển số lập lại 60giây sẽ bỏ qua
                            //                for (int i = 0; i < listBS_NgayGios.Count; i++)
                            //                {
                            //                    if (listBS_NgayGios[i].bienSo == bienSo && listBS_NgayGios[i].ngayGio.AddSeconds(60) >= ngayGio)
                            //                    {
                            //                        isThemMoi = false;
                            //                        break;
                            //                    }
                            //                }

                            //                if (isThemMoi)
                            //                {
                            //                    ObjectBS_NgayGio objectBS_NgayGio = new ObjectBS_NgayGio();
                            //                    objectBS_NgayGio.bienSo = bienSo;
                            //                    objectBS_NgayGio.loaiXe = loaiXe;
                            //                    objectBS_NgayGio.ngayGio = ngayGio;
                            //                    listBS_NgayGios.Add(objectBS_NgayGio);
                            //                    if (loaiXe == 2)
                            //                        countOto++;
                            //                    else countXeMay++;
                            //                }
                            //            }
                            //        }
                            //        table.Dispose();
                            //    }
                            //    #endregion

                            //    #region STM_BienSo3
                            //    listBS_NgayGios.Clear();
                            //    string commandStringDD3 = "select PlateNumber, VehicleType, EventDateTime from STM_BienSo3.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + "";
                            //    table = MainForm.configs.GetTableBS(commandStringDD3);

                            //    if (table != null)
                            //    {
                            //        int numRows = table.Rows.Count;
                            //        if (numRows > 0)
                            //        {
                            //            for (int index = 0; index < numRows; index++)
                            //            {
                            //                DataRow dtr = table.Rows[index];
                            //                string bienSo = dtr["PlateNumber"].ToString();
                            //                int loaiXe = Convert.ToInt32(dtr["VehicleType"].ToString());
                            //                DateTime ngayGio = Convert.ToDateTime(dtr["EventDateTime"].ToString());
                            //                bool isThemMoi = true;
                            //                //biển số lập lại 60giây sẽ bỏ qua
                            //                for (int i = 0; i < listBS_NgayGios.Count; i++)
                            //                {
                            //                    if (listBS_NgayGios[i].bienSo == bienSo && listBS_NgayGios[i].ngayGio.AddSeconds(60) >= ngayGio)
                            //                    {
                            //                        isThemMoi = false;
                            //                        break;
                            //                    }
                            //                }

                            //                if (isThemMoi)
                            //                {
                            //                    ObjectBS_NgayGio objectBS_NgayGio = new ObjectBS_NgayGio();
                            //                    objectBS_NgayGio.bienSo = bienSo;
                            //                    objectBS_NgayGio.loaiXe = loaiXe;
                            //                    objectBS_NgayGio.ngayGio = ngayGio;
                            //                    listBS_NgayGios.Add(objectBS_NgayGio);
                            //                    if (loaiXe == 2)
                            //                        countOto++;
                            //                    else countXeMay++;
                            //                }
                            //            }
                            //        }
                            //        table.Dispose();
                            //    }
                            //    #endregion

                            //    #region STM_BienSo4
                            //    listBS_NgayGios.Clear();
                            //    string commandStringDD4 = "select PlateNumber, VehicleType, EventDateTime from STM_BienSo4.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + "";
                            //    table = MainForm.configs.GetTableBS(commandStringDD4);

                            //    if (table != null)
                            //    {
                            //        int numRows = table.Rows.Count;
                            //        if (numRows > 0)
                            //        {
                            //            for (int index = 0; index < numRows; index++)
                            //            {
                            //                DataRow dtr = table.Rows[index];
                            //                string bienSo = dtr["PlateNumber"].ToString();
                            //                int loaiXe = Convert.ToInt32(dtr["VehicleType"].ToString());
                            //                DateTime ngayGio = Convert.ToDateTime(dtr["EventDateTime"].ToString());
                            //                bool isThemMoi = true;
                            //                //biển số lập lại 60giây sẽ bỏ qua
                            //                for (int i = 0; i < listBS_NgayGios.Count; i++)
                            //                {
                            //                    if (listBS_NgayGios[i].bienSo == bienSo && listBS_NgayGios[i].ngayGio.AddSeconds(60) >= ngayGio)
                            //                    {
                            //                        isThemMoi = false;
                            //                        break;
                            //                    }
                            //                }

                            //                if (isThemMoi)
                            //                {
                            //                    ObjectBS_NgayGio objectBS_NgayGio = new ObjectBS_NgayGio();
                            //                    objectBS_NgayGio.bienSo = bienSo;
                            //                    objectBS_NgayGio.loaiXe = loaiXe;
                            //                    objectBS_NgayGio.ngayGio = ngayGio;
                            //                    listBS_NgayGios.Add(objectBS_NgayGio);
                            //                    if (loaiXe == 2)
                            //                        countOto++;
                            //                    else countXeMay++;
                            //                }
                            //            }
                            //        }
                            //        table.Dispose();
                            //    }
                            //    #endregion

                            //    #region STM_BienSo5
                            //    listBS_NgayGios.Clear();
                            //    string commandStringDD5 = "select PlateNumber, VehicleType, EventDateTime from STM_BienSo5.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + "";
                            //    table = MainForm.configs.GetTableBS(commandStringDD5);

                            //    if (table != null)
                            //    {
                            //        int numRows = table.Rows.Count;
                            //        if (numRows > 0)
                            //        {
                            //            for (int index = 0; index < numRows; index++)
                            //            {
                            //                DataRow dtr = table.Rows[index];
                            //                string bienSo = dtr["PlateNumber"].ToString();
                            //                int loaiXe = Convert.ToInt32(dtr["VehicleType"].ToString());
                            //                DateTime ngayGio = Convert.ToDateTime(dtr["EventDateTime"].ToString());
                            //                bool isThemMoi = true;
                            //                //biển số lập lại 60giây sẽ bỏ qua
                            //                for (int i = 0; i < listBS_NgayGios.Count; i++)
                            //                {
                            //                    if (listBS_NgayGios[i].bienSo == bienSo && listBS_NgayGios[i].ngayGio.AddSeconds(60) >= ngayGio)
                            //                    {
                            //                        isThemMoi = false;
                            //                        break;
                            //                    }
                            //                }

                            //                if (isThemMoi)
                            //                {
                            //                    ObjectBS_NgayGio objectBS_NgayGio = new ObjectBS_NgayGio();
                            //                    objectBS_NgayGio.bienSo = bienSo;
                            //                    objectBS_NgayGio.loaiXe = loaiXe;
                            //                    objectBS_NgayGio.ngayGio = ngayGio;
                            //                    listBS_NgayGios.Add(objectBS_NgayGio);
                            //                    if (loaiXe == 2)
                            //                        countOto++;
                            //                    else countXeMay++;
                            //                }
                            //            }
                            //        }
                            //        table.Dispose();
                            //    }
                            //    #endregion

                            //    //string commandStringDD1 = "select VehicleType, count(ID) from STM_BienSo1.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + " group by VehicleType";
                            //    //string commandStringDD2 = "select VehicleType, count(ID) from STM_BienSo2.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + " group by VehicleType";
                            //    //string commandStringDD3 = "select VehicleType, count(ID) from STM_BienSo3.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + " group by VehicleType";
                            //    //string commandStringDD4 = "select VehicleType, count(ID) from STM_BienSo4.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + " group by VehicleType";
                            //    //string commandStringDD5 = "select VehicleType, count(ID) from STM_BienSo5.dbo." + bangDatabase + " where EventDateTime >= '" + datetimeStart + "' and EventDateTime <= '" + datetimeStop + "'" + commandDK + " group by VehicleType";

                            //    //Int32 count0 = 0;
                            //    //Int32 count1 = 0;
                            //    //Int32 count2 = 0;
                            //    //string commandString = commandStringDD1 + " UNION ALL " + commandStringDD2 + " UNION ALL " + commandStringDD3 + " UNION ALL " + commandStringDD4 + " UNION ALL " + commandStringDD5;

                            //    //DataTable table = MainForm.configs.GetTableBS(commandString);
                            //    //if (table != null)
                            //    //{
                            //    //    int numRows = table.Rows.Count;
                            //    //    if (numRows > 0)
                            //    //    {
                            //    //        for (int index = 0; index < numRows; index++)
                            //    //        {
                            //    //            DataRow dtr = table.Rows[index];
                            //    //            int loaiXe = Convert.ToInt32(dtr[0].ToString());
                            //    //            if (loaiXe == 0)
                            //    //                count0 += Convert.ToInt32(dtr[1].ToString());
                            //    //            else if (loaiXe == 1)
                            //    //                count1 += Convert.ToInt32(dtr[1].ToString());
                            //    //            else if (loaiXe == 2)
                            //    //                count2 += Convert.ToInt32(dtr[1].ToString());
                            //    //        }
                            //    //    }
                            //    //    table.Dispose();
                            //    //}

                            //    listDateTimeTimKiemsTheoNgays[j].xemay = countXeMay;
                            //    listDateTimeTimKiemsTheoNgays[j].oto = countOto;
                            //}
                            #endregion
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    Configuration.logger.Error(ex.ToString());
                }
            }
        }

        private void timkiemWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
      
        }
        private void HienBieuDoNgangLoaiPhuongTienViPham(List<string> listNgay, List<Int64> listCountXM, List<Int64> listCountOto, LiveCharts.WinForms.CartesianChart cartesianChart1)
        {
            try
            {
                //MessageBox.Show("abc");
                cartesianChart1.Series.Clear();
                cartesianChart1.AxisY.Clear();
                cartesianChart1.AxisX.Clear();
                int count = listNgay.Count;
                var valuesXeMay = new ChartValues<double>();
                var valuesOto = new ChartValues<double>();
                //var labels = new[](string);
                for (var i = 0; i < count; i++)
                {
                    valuesXeMay.Add(listCountXM[i]);
                    valuesOto.Add(listCountOto[i]);
                }
                cartesianChart1.Series = new SeriesCollection
                {
                    new RowSeries
                    {
                        Title = "Xe máy",
                        //Values = new ChartValues<double>{ listDuLieuBieuDos[0].soluongBS, listDuLieuBieuDos[1].soluongBS, listDuLieuBieuDos[2].soluongBS, listDuLieuBieuDos[3].soluongBS, listDuLieuBieuDos[4].soluongBS, listDuLieuBieuDos[5].soluongBS, listDuLieuBieuDos[6].soluongBS },
                        //Values = new ChartValues<double> { 16658, 15629, 16733, 24768, 27770, 18333, 12298 },
                        Values = valuesXeMay,
                        DataLabels = true
                        //LabelPoint = point => point.Y + "K"
                    }
                };

                //adding series will update and animate the chart automatically
                cartesianChart1.Series.Add(new RowSeries
                {
                    Title = "Ô tô",
                    //Values = new ChartValues<double> { listDuLieuBieuDos[0].soluongKM, listDuLieuBieuDos[1].soluongKM, listDuLieuBieuDos[2].soluongKM, listDuLieuBieuDos[3].soluongKM, listDuLieuBieuDos[4].soluongKM, listDuLieuBieuDos[5].soluongKM, listDuLieuBieuDos[6].soluongKM },
                    //Values = new ChartValues<double> { 3265, 5691, 6968, 5451, 7441, 7086, 5875 },
                    Values = valuesOto,
                    DataLabels = true
                });

                ////also adding values updates and animates the chart automatically
                //cartesianChart1.Series[1].Values.Add(48d);

                cartesianChart1.AxisY.Add(new Axis
                {
                    //Labels = new[] { "07/02", "08/02", "09/02", "10/02", "11/02", "12/02", "13/02" }
                    //Labels = new[] { listDuLieuBieuDos[0].ngay.ToString("dd/MM"), listDuLieuBieuDos[1].ngay.ToString("dd/MM"), listDuLieuBieuDos[2].ngay.ToString("dd/MM"), listDuLieuBieuDos[3].ngay.ToString("dd/MM"), listDuLieuBieuDos[4].ngay.ToString("dd/MM"), listDuLieuBieuDos[5].ngay.ToString("dd/MM"), listDuLieuBieuDos[6].ngay.ToString("dd/MM") }
                    Labels = listNgay
                });

                cartesianChart1.AxisX.Add(new Axis
                {
                    LabelFormatter = value => value.ToString("n0"),
                    //Separator = new Separator // force the separator step to 1, so it always display all labels
                    //{
                    //    //Step = 1,
                    //    IsEnabled = false //disable it to make it invisible.
                    //},
                    //LabelsRotation = 5
                });

                var tooltip = new DefaultTooltip
                {
                    SelectionMode = TooltipSelectionMode.SharedYValues
                };

                cartesianChart1.DataTooltip = tooltip;
                cartesianChart1.LegendLocation = LegendLocation.Bottom;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
                
        private void HienBieuDoNgangLoiViPham(List<string> listNgay, List<Int64> listCount_DenDo, List<Int64> listCount_DuongCam, List<Int64> listCount_SaiLan, List<Int64> listCount_NguocChieu, List<Int64> listCount_DungDo, List<Int64> listCount_MuBaoHiem, List<Int64> listCount_QuaSoNguoi, LiveCharts.WinForms.CartesianChart cartesianChart1)
        {
            try
            {

                //MessageBox.Show("abc");
                cartesianChart1.Series.Clear();
                cartesianChart1.AxisY.Clear();
                cartesianChart1.AxisX.Clear();
                int count = listNgay.Count;
                var values_DenDo = new ChartValues<double>();
                var values_DuongCam = new ChartValues<double>();
                var values_SaiLan = new ChartValues<double>();
                var values_NguocChieu = new ChartValues<double>();
                var values_DungDo = new ChartValues<double>();
                var values_MuBaoHiem = new ChartValues<double>();
                var values_QuaSoNguoi = new ChartValues<double>();

                //var labels = new[](string);
                for (var i = 0; i < count; i++)
                {
                    values_DenDo.Add(listCount_DenDo[i]);
                    values_DuongCam.Add(listCount_DuongCam[i]);
                    values_SaiLan.Add(listCount_SaiLan[i]);
                    values_NguocChieu.Add(listCount_NguocChieu[i]);
                    values_DungDo.Add(listCount_DungDo[i]);
                    values_MuBaoHiem.Add(listCount_MuBaoHiem[i]);
                    values_QuaSoNguoi.Add(listCount_QuaSoNguoi[i]);
                }
                cartesianChart1.Series = new SeriesCollection
                {
                    new RowSeries
                    {
                        Title = "Lỗi đèn đỏ",
                        //Values = new ChartValues<double>{ listDuLieuBieuDos[0].soluongBS, listDuLieuBieuDos[1].soluongBS, listDuLieuBieuDos[2].soluongBS, listDuLieuBieuDos[3].soluongBS, listDuLieuBieuDos[4].soluongBS, listDuLieuBieuDos[5].soluongBS, listDuLieuBieuDos[6].soluongBS },
                        //Values = new ChartValues<double> { 16658, 15629, 16733, 24768, 27770, 18333, 12298 },
                        Values = values_DenDo,
                        DataLabels = true
                        //LabelPoint = point => point.Y + "K"
                    }
                };

                //adding series will update and animate the chart automatically
                cartesianChart1.Series.Add(new RowSeries
                {
                    Title = "Lỗi đường cấm",
                    //Values = new ChartValues<double> { listDuLieuBieuDos[0].soluongKM, listDuLieuBieuDos[1].soluongKM, listDuLieuBieuDos[2].soluongKM, listDuLieuBieuDos[3].soluongKM, listDuLieuBieuDos[4].soluongKM, listDuLieuBieuDos[5].soluongKM, listDuLieuBieuDos[6].soluongKM },
                    //Values = new ChartValues<double> { 3265, 5691, 6968, 5451, 7441, 7086, 5875 },
                    Values = values_DuongCam,
                    DataLabels = true
                });
                cartesianChart1.Series.Add(new RowSeries
                {
                    Title = "Lỗi sai làn",
                    Values = values_SaiLan,
                    DataLabels = true
                });
                cartesianChart1.Series.Add(new RowSeries
                {
                    Title = "Lỗi ngược chiều",
                    Values = values_NguocChieu,
                    DataLabels = true
                });
                cartesianChart1.Series.Add(new RowSeries
                {
                    Title = "Lỗi dừng đỗ",
                    Values = values_DungDo,
                    DataLabels = true
                });
                cartesianChart1.Series.Add(new RowSeries
                {
                    Title = "Lỗi mũ bảo hiểm",
                    Values = values_MuBaoHiem,
                    DataLabels = true
                });
                cartesianChart1.Series.Add(new RowSeries
                {
                    Title = "Lỗi quá số người",
                    Values = values_QuaSoNguoi,
                    DataLabels = true
                });
                ////also adding values updates and animates the chart automatically
                //cartesianChart1.Series[1].Values.Add(48d);

                cartesianChart1.AxisY.Add(new Axis
                {
                    //Labels = new[] { "07/02", "08/02", "09/02", "10/02", "11/02", "12/02", "13/02" }
                    //Labels = new[] { listDuLieuBieuDos[0].ngay.ToString("dd/MM"), listDuLieuBieuDos[1].ngay.ToString("dd/MM"), listDuLieuBieuDos[2].ngay.ToString("dd/MM"), listDuLieuBieuDos[3].ngay.ToString("dd/MM"), listDuLieuBieuDos[4].ngay.ToString("dd/MM"), listDuLieuBieuDos[5].ngay.ToString("dd/MM"), listDuLieuBieuDos[6].ngay.ToString("dd/MM") }
                    Labels = listNgay
                });

                cartesianChart1.AxisX.Add(new Axis
                {
                    LabelFormatter = value => value.ToString("n0"),
                    //Separator = new Separator // force the separator step to 1, so it always display all labels
                    //{
                    //    //Step = 1,
                    //    IsEnabled = false //disable it to make it invisible.
                    //},
                    //LabelsRotation = 5
                });

                var tooltip = new DefaultTooltip
                {
                    SelectionMode = TooltipSelectionMode.SharedYValues
                };

                cartesianChart1.DataTooltip = tooltip;
                cartesianChart1.LegendLocation = LegendLocation.Bottom;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void HienBieuDoTronLoiViPham(Int64 count_DenDo, Int64 count_DuongCam, Int64 count_SaiLan, Int64 count_NguocChieu, Int64 count_DungDo, Int64 count_MuBaoHiem, Int64 count_QuaSoNguoi)
        {
            try
            {
                Func<ChartPoint, string> labelPoint = chartPoint =>
                string.Format("{0} ({1:P})", chartPoint.Y, chartPoint.Participation);

                pieChartVPLoiViPham.InnerRadius = 60;
                pieChartVPLoiViPham.Series = new SeriesCollection
                {
                    new PieSeries
                    {
                        Title = "Đèn đỏ",
                        Values = new ChartValues<double> {count_DenDo},
                        //PushOut = 15,
                        DataLabels = true,
                        LabelPoint = labelPoint
                    },
                    new PieSeries
                    {
                        Title = "Đường cấm",
                        Values = new ChartValues<double> {count_DuongCam},
                        DataLabels = true,
                        LabelPoint = labelPoint
                    },
                    new PieSeries
                    {
                        Title = "Sai làn",
                        Values = new ChartValues<double> {count_SaiLan},
                        DataLabels = true,
                        LabelPoint = labelPoint
                    },
                    new PieSeries
                    {
                        Title = "Mũ bảo hiểm",
                        Values = new ChartValues<double> {count_MuBaoHiem},
                        DataLabels = true,
                        LabelPoint = labelPoint                        
                    },
                    new PieSeries
                    {
                        Title = "Dừng đỗ",
                        Values = new ChartValues<double> {count_DungDo},
                        DataLabels = true,
                        LabelPoint = labelPoint
                    },
                    new PieSeries
                    {
                        Title = "Ngược chiều",
                        Values = new ChartValues<double> {count_NguocChieu},
                        DataLabels = true,
                        LabelPoint = labelPoint
                    },
                    new PieSeries
                    {
                        Title = "Quá số người",
                        Values = new ChartValues<double> {count_QuaSoNguoi},
                        DataLabels = true,
                        LabelPoint = labelPoint
                    }

                };

                pieChartVPLoiViPham.LegendLocation = LegendLocation.Bottom;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void HienBieuDoTronDiaDiem(DiemGiamSatCollection diemGSs)
        {
            try
            {
                Func<ChartPoint, string> labelPoint = chartPoint =>
                string.Format("{0} ({1:P})", chartPoint.Y, chartPoint.Participation);

                Int64 count_1 = 0;
                Int64 count_2 = 0;
                Int64 count_3 = 0;
                Int64 count_4 = 0;
                Int64 count_5 = 0;
                Int64 count_6 = 0;
                Int64 count_7 = 0;
                Int64 count_8 = 0;
                Int64 count_9 = 0;
                Int64 count_10 = 0;
                string viTri_1 = "";
                string viTri_2 = "";
                string viTri_3 = "";
                string viTri_4 = "";
                string viTri_5 = "";
                string viTri_6 = "";
                string viTri_7 = "";
                string viTri_8 = "";
                string viTri_9 = "";
                string viTri_10 = "";
                List<string> listViTri_ko_dulieu = new List<string>();
                for (int i = 0; i < diemGSs.Count; i++)
                {
                    if(diemGSs[i].CountViPhams > 0)
                    {
                        if(count_1 == 0)
                        {
                            count_1 = diemGSs[i].CountViPhams;
                            viTri_1 = diemGSs[i].MoTaDiemGS;
                        }    
                        else if (count_2 == 0)
                        {
                            count_2 = diemGSs[i].CountViPhams;
                            viTri_2 = diemGSs[i].MoTaDiemGS;
                        }
                        else if (count_3 == 0)
                        {
                            count_3 = diemGSs[i].CountViPhams;
                            viTri_3 = diemGSs[i].MoTaDiemGS;
                        }
                        else if (count_4 == 0)
                        {
                            count_4 = diemGSs[i].CountViPhams;
                            viTri_4 = diemGSs[i].MoTaDiemGS;
                        }
                        else if (count_5 == 0)
                        {
                            count_5 = diemGSs[i].CountViPhams;
                            viTri_5 = diemGSs[i].MoTaDiemGS;
                        }
                        else if (count_6 == 0)
                        {
                            count_6 = diemGSs[i].CountViPhams;
                            viTri_6 = diemGSs[i].MoTaDiemGS;
                        }
                        else if (count_7 == 0)
                        {
                            count_7 = diemGSs[i].CountViPhams;
                            viTri_7 = diemGSs[i].MoTaDiemGS;
                        }
                        else if (count_8 == 0)
                        {
                            count_8 = diemGSs[i].CountViPhams;
                            viTri_8 = diemGSs[i].MoTaDiemGS;
                        }
                        else if (count_9 == 0)
                        {
                            count_9 = diemGSs[i].CountViPhams;
                            viTri_9 = diemGSs[i].MoTaDiemGS;
                        }
                        else if (count_10 == 0)
                        {
                            count_10 = diemGSs[i].CountViPhams;
                            viTri_10 = diemGSs[i].MoTaDiemGS;
                        }
                    }
                    else
                    {
                        listViTri_ko_dulieu.Add(diemGSs[i].MoTaDiemGS);
                    }                         
                }

                if(viTri_1 == "" && listViTri_ko_dulieu.Count >= 10)
                {
                    viTri_1 = listViTri_ko_dulieu[0];
                    viTri_2 = listViTri_ko_dulieu[1];
                    viTri_3 = listViTri_ko_dulieu[2];
                    viTri_4 = listViTri_ko_dulieu[3];
                    viTri_5 = listViTri_ko_dulieu[4];
                    viTri_6 = listViTri_ko_dulieu[5];
                    viTri_7 = listViTri_ko_dulieu[6];
                    viTri_8 = listViTri_ko_dulieu[7];
                    viTri_9 = listViTri_ko_dulieu[8];
                    viTri_10 = listViTri_ko_dulieu[9];
                }
                else if (viTri_2 == "" && listViTri_ko_dulieu.Count >= 9)
                {       
                    viTri_2 = listViTri_ko_dulieu[0];
                    viTri_3 = listViTri_ko_dulieu[1];
                    viTri_4 = listViTri_ko_dulieu[2];
                    viTri_5 = listViTri_ko_dulieu[3];
                    viTri_6 = listViTri_ko_dulieu[4];
                    viTri_7 = listViTri_ko_dulieu[5];
                    viTri_8 = listViTri_ko_dulieu[6];
                    viTri_9 = listViTri_ko_dulieu[7];
                    viTri_10 = listViTri_ko_dulieu[8];
                }
                else if (viTri_3 == "" && listViTri_ko_dulieu.Count >= 8)
                {
                    viTri_3 = listViTri_ko_dulieu[0];
                    viTri_4 = listViTri_ko_dulieu[1];
                    viTri_5 = listViTri_ko_dulieu[2];
                    viTri_6 = listViTri_ko_dulieu[3];
                    viTri_7 = listViTri_ko_dulieu[4];
                    viTri_8 = listViTri_ko_dulieu[5];
                    viTri_9 = listViTri_ko_dulieu[6];
                    viTri_10 = listViTri_ko_dulieu[7];
                }
                else if (viTri_4 == "" && listViTri_ko_dulieu.Count >= 7)
                {           
                    viTri_4 = listViTri_ko_dulieu[0];
                    viTri_5 = listViTri_ko_dulieu[1];
                    viTri_6 = listViTri_ko_dulieu[2];
                    viTri_7 = listViTri_ko_dulieu[3];
                    viTri_8 = listViTri_ko_dulieu[4];
                    viTri_9 = listViTri_ko_dulieu[5];
                    viTri_10 = listViTri_ko_dulieu[6];
                }
                else if (viTri_5 == "" && listViTri_ko_dulieu.Count >= 6)
                {  
                    viTri_5 = listViTri_ko_dulieu[0];
                    viTri_6 = listViTri_ko_dulieu[1];
                    viTri_7 = listViTri_ko_dulieu[2];
                    viTri_8 = listViTri_ko_dulieu[3];
                    viTri_9 = listViTri_ko_dulieu[4];
                    viTri_10 = listViTri_ko_dulieu[5];
                }
                else if (viTri_6 == "" && listViTri_ko_dulieu.Count >= 5)
                {           
                    viTri_6 = listViTri_ko_dulieu[0];
                    viTri_7 = listViTri_ko_dulieu[1];
                    viTri_8 = listViTri_ko_dulieu[2];
                    viTri_9 = listViTri_ko_dulieu[3];
                    viTri_10 = listViTri_ko_dulieu[4];
                }
                else if (viTri_7 == "" && listViTri_ko_dulieu.Count >= 4)
                {                
                    viTri_7 = listViTri_ko_dulieu[0];
                    viTri_8 = listViTri_ko_dulieu[1];
                    viTri_9 = listViTri_ko_dulieu[2];
                    viTri_10 = listViTri_ko_dulieu[3];
                }
                else if (viTri_8 == "" && listViTri_ko_dulieu.Count >= 3)
                {                
                    viTri_8 = listViTri_ko_dulieu[0];
                    viTri_9 = listViTri_ko_dulieu[1];
                    viTri_10 = listViTri_ko_dulieu[2];
                }
                else if (viTri_9 == "" && listViTri_ko_dulieu.Count >= 2)
                {            
                    viTri_9 = listViTri_ko_dulieu[0];
                    viTri_10 = listViTri_ko_dulieu[1];
                }
                else if (viTri_10 == "" && listViTri_ko_dulieu.Count >= 1)
                {           
                    viTri_10 = listViTri_ko_dulieu[0];
                }

                pieChartVPDiaDiem.Series = new SeriesCollection
                {
                    new PieSeries
                    {
                        Title = "Vị trí 1",
                        Values = new ChartValues<double> {count_1},
                        //PushOut = 15,
                        DataLabels = true,
                        LabelPoint = labelPoint
                    },
                    new PieSeries
                    {
                        Title = "Vị trí 2",
                        Values = new ChartValues<double> {count_2},
                        DataLabels = true,
                        LabelPoint = labelPoint
                    },
                    new PieSeries
                    {
                        Title = "Vị trí 3",
                        Values = new ChartValues<double> {count_3},
                        DataLabels = true,
                        LabelPoint = labelPoint
                    },
                    new PieSeries
                    {
                        Title = "Vị trí 4",
                        Values = new ChartValues<double> {count_4},
                        DataLabels = true,
                        LabelPoint = labelPoint
                    },
                    new PieSeries
                    {
                        Title = "Vị trí 5",
                        Values = new ChartValues<double> {count_5},
                        DataLabels = true,
                        LabelPoint = labelPoint
                    },
                    new PieSeries
                    {
                        Title = "Vị trí 6",
                        Values = new ChartValues<double> {count_6},
                        DataLabels = true,
                        LabelPoint = labelPoint
                    },
                    new PieSeries
                    {
                        Title = "Vị trí 7",
                        Values = new ChartValues<double> {count_7},
                        DataLabels = true,
                        LabelPoint = labelPoint
                    },
                    new PieSeries
                    {
                        Title = "Vị trí 8",
                        Values = new ChartValues<double> {count_8},
                        DataLabels = true,
                        LabelPoint = labelPoint
                    },
                    new PieSeries
                    {
                        Title = "Vị trí 9",
                        Values = new ChartValues<double> {count_9},
                        DataLabels = true,
                        LabelPoint = labelPoint
                    },
                    new PieSeries
                    {
                        Title = "Vị trí 10",
                        Values = new ChartValues<double> {count_10},
                        DataLabels = true,
                        LabelPoint = labelPoint
                    }

                };

                pieChartVPDiaDiem.LegendLocation = LegendLocation.Bottom;
                //lblViTri1.Text = "1-" + viTri_1;
                //lblViTri2.Text = "2-" + viTri_2;
                //lblViTri3.Text = "3-" + viTri_3;
                //lblViTri4.Text = "4-" + viTri_4;
                //lblViTri5.Text = "5-" + viTri_5;
                //lblViTri6.Text = "6-" + viTri_6;
                //lblViTri7.Text = "7-" + viTri_7;
                //lblViTri8.Text = "8-" + viTri_8;
                //lblViTri9.Text = "9-" + viTri_9;
                //lblViTri10.Text = "10-" + viTri_10;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void HienBieuDoNgang()
        {
     
        }
        private void HienBieuDoTronLoaiPhuongTienViPham(Int64 countXeMay, Int64 countOto)
        {
            try
            {
                Func<ChartPoint, string> labelPoint = chartPoint =>
                string.Format("{0} ({1:P})", chartPoint.Y, chartPoint.Participation);

                pieChartVPLoaiPhuongTien.Series = new SeriesCollection
                {
                    new PieSeries
                    {
                        Title = "Xe máy",
                        Values = new ChartValues<double> {countXeMay},
                        DataLabels = true,
                        LabelPoint = labelPoint,
                        //Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(153,153,153))
                    },
                    new PieSeries
                    {
                        Title = "Ô tô",
                        Values = new ChartValues<double> {countOto},
                        PushOut = 15,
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
        private void cbxLoaiBaoCao_SelectedIndexChanged(object sender, EventArgs e)
        {
 
        }

        private void cbxViPhamTheoLoaiPhuongTien_SelectedIndexChanged(object sender, EventArgs e)
        {            
            DateTime dtFrom = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
            DateTime dtTo = DateTime.Now;
            if (cbxViPhamTheoLoaiPhuongTien.SelectedIndex == 0)//du lieu trong ngay hom nay
            {
                lblTieuDeSoLuongVPLoaiPhuongTien.Text = "Số liệu ngày " + DateTime.Now.ToString("dd/MM/yyyy");
                ThongKeViPhamTheoLoaiPhuongTienTron(dtFrom, dtTo);
            }
            else if (cbxViPhamTheoLoaiPhuongTien.SelectedIndex == 1)//7 ngày gần nhất
            {
                dtFrom = dtFrom.AddDays(-6);
                dtTo = DateTime.Now;
                lblTieuDeSoLuongVPLoaiPhuongTien.Text = "Số liệu từ " + dtFrom.ToString("dd/MM/yyyy") + "=>" + dtTo.ToString("dd/MM/yyyy");

                ThongKeViPhamTheoLoaiPhuongTienTron(dtFrom, dtTo);
            }
            else if (cbxViPhamTheoLoaiPhuongTien.SelectedIndex == 2)//30 ngày gần nhất
            {
                dtFrom = dtFrom.AddDays(-29);
                dtTo = DateTime.Now;
                lblTieuDeSoLuongVPLoaiPhuongTien.Text = "Số liệu từ " + dtFrom.ToString("dd/MM/yyyy") + "=>" + dtTo.ToString("dd/MM/yyyy");

                ThongKeViPhamTheoLoaiPhuongTienTron(dtFrom, dtTo);
            }

        }

        private void cbxViPhamTheoLoiViPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime dtFrom = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
            DateTime dtTo = DateTime.Now;
            if (cbxViPhamTheoLoiViPham.SelectedIndex == 0)//du lieu trong ngay hom nay
            {
                lblTieuDeSoLuongVPLoiViPham.Text = "Số liệu ngày " + DateTime.Now.ToString("dd/MM/yyyy");
                ThongKeViPhamTheoLoiViPhamTron(dtFrom, dtTo);
            }
            else if (cbxViPhamTheoLoiViPham.SelectedIndex == 1)//7 ngày gần nhất
            {
                dtFrom = dtFrom.AddDays(-6);
                dtTo = DateTime.Now;
                lblTieuDeSoLuongVPLoiViPham.Text = "Số liệu từ " + dtFrom.ToString("dd/MM/yyyy") + "=>" + dtTo.ToString("dd/MM/yyyy");

                ThongKeViPhamTheoLoiViPhamTron(dtFrom, dtTo);
            }
            else if (cbxViPhamTheoLoiViPham.SelectedIndex == 2)//30 ngày gần nhất
            {
                dtFrom = dtFrom.AddDays(-29);
                dtTo = DateTime.Now;
                lblTieuDeSoLuongVPLoiViPham.Text = "Số liệu từ " + dtFrom.ToString("dd/MM/yyyy") + "=>" + dtTo.ToString("dd/MM/yyyy");

                ThongKeViPhamTheoLoiViPhamTron(dtFrom, dtTo);
            }
        }

        private void cbxViPhamTheoDiaDiem_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime dtFrom = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
            DateTime dtTo = DateTime.Now;
            if (cbxViPhamTheoDiaDiem.SelectedIndex == 0)//du lieu trong ngay hom nay
            {
                lblTieuDeSoLuongVPDiaDiem.Text = "Số liệu ngày " + DateTime.Now.ToString("dd/MM/yyyy");
                ThongKeViPhamTheoDiaDiemTron(dtFrom, dtTo);
            }
            else if (cbxViPhamTheoDiaDiem.SelectedIndex == 1)//7 ngày gần nhất
            {
                dtFrom = dtFrom.AddDays(-6);
                dtTo = DateTime.Now;
                lblTieuDeSoLuongVPDiaDiem.Text = "Số liệu từ " + dtFrom.ToString("dd/MM/yyyy") + "=>" + dtTo.ToString("dd/MM/yyyy");

                ThongKeViPhamTheoDiaDiemTron(dtFrom, dtTo);
            }
            else if (cbxViPhamTheoDiaDiem.SelectedIndex == 2)//30 ngày gần nhất
            {
                dtFrom = dtFrom.AddDays(-29);
                dtTo = DateTime.Now;
                lblTieuDeSoLuongVPDiaDiem.Text = "Số liệu từ " + dtFrom.ToString("dd/MM/yyyy") + "=>" + dtTo.ToString("dd/MM/yyyy");

                ThongKeViPhamTheoDiaDiemTron(dtFrom, dtTo);
            }
        }

        private void btnTuyChonPhuongTien_Click(object sender, EventArgs e)
        {
            try
            {                
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            
        }

        public ChartValues<MeasureModel> ChartValues { get; set; }
        public Timer TimerThongKeSoLuongPhuongTienLuuThong { get; set; }
        public Random R { get; set; }

        private void SetAxisLimits(System.DateTime now)
        {
            chartSoLuongPhuongTien.AxisX[0].MaxValue = now.Ticks + TimeSpan.FromSeconds(1).Ticks; // lets force the axis to be 100ms ahead
            chartSoLuongPhuongTien.AxisX[0].MinValue = now.Ticks - TimeSpan.FromSeconds(5*8).Ticks; //we only care about the last 8 seconds
        }

        private void TimerOnTick(object sender, EventArgs eventArgs)
        {
            try
            {
                var now = System.DateTime.Now;

                ChartValues.Add(new MeasureModel
                {
                    DateTime = now,
                    //Value = R.Next(0, 10)
                    Value = MainForm.configs.CountBienSoTucThoi
                });

                SetAxisLimits(now);

                //lets only use the last 30 values
                if (ChartValues.Count > 12) ChartValues.RemoveAt(0);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cbxLuuLuongTheoLoaiPhuongTien_SelectedIndexChanged(object sender, EventArgs e)
        {            
            try
            {
                if (cbxLuuLuongTheoLoaiPhuongTien.SelectedIndex == 0)
                {
                    //BieuDoLuuLuongTucThoi();
                    BieuDoLuuLuongTucThoi_CallAPI_TrucTiep();
                }
                else
                {
                    DiemGiamSat diemGiamSat = diemGS_GiaoThong.GetDiemGiamSatByMoTaDiemGS(cbxLuuLuongTheoLoaiPhuongTien.Text);
                    if(diemGiamSat != null)
                    {
                        BieuDoLuuLuongTungViTri(diemGiamSat);
                    }    
                }    
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                BieuDoLuuLuongTucThoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        List<string> listTens = new List<string>();
        private void BieuDoLuuLuongTucThoi_CallAPI_TrucTiep()
        {
            try
            {
                lblTieuDeLuuLuong.Text = "Lưu lượng xe lúc " + DateTime.Now.ToString("HH:mm") + " ngày " + DateTime.Now.ToString("dd/MM/yyyy") + " (xe/giờ)";
                //DiemGiamSatCollection diemGS_GiaoThong = new DiemGiamSatCollection();
                //MainForm.configs.LoadDiemGiamSat_GiaoThong(ref diemGS_GiaoThong);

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

                request.AddJsonBody(ttRequet_sent);
                var response = client.Execute(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    if (response.Content.Length > 3)
                    {                    
                        List<ObjectResponseLuuLuongSearch> listTraLois = JsonConvert.DeserializeObject<List<ObjectResponseLuuLuongSearch>>(response.Content);
                        if (listTraLois.Count > 0)
                        {

                            HienBieuDoNgangLuuLuongTucThoi(listTraLois, chartLuuLuongPhuongTien, ref listTens);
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
        private void BieuDoLuuLuongTucThoi()
        {
            try
            {
                lblTieuDeLuuLuong.Text = "Lưu lượng xe lúc " + DateTime.Now.ToString("HH:mm") + " ngày " + DateTime.Now.ToString("dd/MM/yyyy") + " (xe/giờ)";
                                
                if (MainForm.configs.listLuuLuongTucThois.Count > 0)
                {
                    HienBieuDoNgangLuuLuongTucThoi(MainForm.configs.listLuuLuongTucThois, chartLuuLuongPhuongTien, ref listTens);
                    MainForm.configs.listLuuLuongTucThois.Clear();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }
        private void BieuDoCanhBaoUnTacTrongNgay()
        {
            try
            {
                List<int> listCountCanhBaos = new List<int>();
                List<string> listTenCams = new List<string>();
                DateTime now = DateTime.Now;
                DateTime dateFrom = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
                DateTime dateTo = now;

                for (int i = 0; i < diemGS_GiaoThong.Count; i++)
                {
                    int maSoDiemGS = diemGS_GiaoThong[i].MaSoDiemGS;

                    listTenCams.Add("Vị trí " + (i+1).ToString() + ": " + diemGS_GiaoThong[i].MoTaDiemGS);
                    int countCanhBao = 0;
                    string tenBang = "tblEventLuuLuong_" + DateTime.Now.ToString("yyyy_M");
                    string commandSQL = "select count(id) from " + tenBang + " where NgayGio >= '" + dateFrom + "' and NgayGio <= '" + dateTo + "' and ((Cam1TacDuong = 1 and Cam1MasoDiemGS = " + maSoDiemGS + ") or (Cam2TacDuong = 1 and Cam2MasoDiemGS = " + maSoDiemGS + ") or (Cam3TacDuong = 1 and Cam3MasoDiemGS = " + maSoDiemGS + ") or (Cam4TacDuong = 1 and Cam4MasoDiemGS = " + maSoDiemGS + ") or (Cam5TacDuong = 1 and Cam5MasoDiemGS = " + maSoDiemGS + ")" +
                        " or (Cam6TacDuong = 1 and Cam6MasoDiemGS = " + maSoDiemGS + ") or (Cam7TacDuong = 1 and Cam7MasoDiemGS = " + maSoDiemGS + ") or (Cam8TacDuong = 1 and Cam8MasoDiemGS = " + maSoDiemGS + ") or (Cam9TacDuong = 1 and Cam9MasoDiemGS = " + maSoDiemGS + ") or (Cam10TacDuong = 1 and Cam10MasoDiemGS = " + maSoDiemGS + "))";

                    object ob = MainForm.configs.databaseConnection.GetValue(commandSQL);
                    if (ob != null && ob.ToString() != "")
                        countCanhBao = Convert.ToInt32(ob.ToString());

                    listCountCanhBaos.Add(countCanhBao);
                }

                HienBieuDoCotCanhBaoTacDuong(listCountCanhBaos, listTenCams, chartCanhBaoUnTac);
                //HienBieuDoNgang(chartCanhBaoUnTac);

            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }
        private void BieuDoLuuLuongTungViTri(DiemGiamSat diemGS)
        {
            try
            {
                lblTieuDeLuuLuong.Text = "Lưu lượng xe tại " + diemGS.MoTaDiemGS + " ngày " + DateTime.Now.ToString("dd/MM/yyyy") + " (xe/giờ)";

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
                DateTime now = DateTime.Now;
                for (int i = 0; i < 24; i++)
                {
                    ObjectLuuLuongSearch ttRequet = new ObjectLuuLuongSearch();
                    ttRequet.tenBang = "tbleventbs_" + DateTime.Now.ToString("yyyy_MM");
                    ttRequet.dateFrom = new DateTime(now.Year, now.Month, now.Day, i, 0, 0).ToString("yyyy-MM-ddTHH:mm:ss");
                    ttRequet.dateTo = new DateTime(now.Year, now.Month, now.Day, i, 59, 59).ToString("yyyy-MM-ddTHH:mm:ss");
                    ttRequet.maSoDiemGS = diemGS.MaSoDiemGS;
                    ttRequet.vitri = diemGS.MoTaDiemGS;
                    listRequests.Add(ttRequet);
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
                            HienBieuDoNgangLuuLuongTungCam(listTraLois, chartLuuLuongPhuongTien);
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
        private void HienBieuDoCotCanhBaoTacDuong(List<int> listCountCanhBaos, List<string> listTenCams, LiveCharts.WinForms.CartesianChart cartesianChart1)
        {
            try
            {         
                cartesianChart1.Series.Clear();
                cartesianChart1.AxisY.Clear();
                cartesianChart1.AxisX.Clear();

                var valuesCanhBao = new ChartValues<double>();
                List<string> listViTris = new List<string>();
                //var labels = new[](string);
                for (var i = listCountCanhBaos.Count - 1; i >= 0; i--)
                {
                    valuesCanhBao.Add(listCountCanhBaos[i]);
                    //listViTris.Add("Vị trí " + (i + 1).ToString());
                    listViTris.Add(listTenCams[i]);
                }

                cartesianChart1.Series.Add(new RowSeries
                {
                    Title = "Số lần cảnh báo tắc đường",
                    Values = valuesCanhBao,
                    DataLabels = true

                });

                cartesianChart1.AxisY.Add(new Axis
                {
                    //Labels = new[] { "07/02", "08/02", "09/02", "10/02", "11/02", "12/02", "13/02" }
                    //Labels = new[] { "Vị trí 10", "Vị trí 9", "Vị trí 8", "Vị trí 7", "Vị trí 6", "Vị trí 5", "Vị trí 4", "Vị trí 3", "Vị trí 2", "Vị trí 1" }
                    Labels = listViTris
                });
                cartesianChart1.AxisX.Add(new Axis
                {
                    LabelFormatter = value => value.ToString("n0"),
                    //Separator = new Separator // force the separator step to 1, so it always display all labels
                    //{
                    //    //Step = 1,
                    //    IsEnabled = false //disable it to make it invisible.
                    //},
                    //LabelsRotation = 5
                });

                //cartesianChart1.AxisX.Add(new Axis
                //{
                //    Separator = new Separator { Step = 1 }
                //});

                //cartesianChart1.AxisY.Add(new Axis
                //{
                //    MinValue = 0
                //});


                var tooltip = new DefaultTooltip
                {
                    SelectionMode = TooltipSelectionMode.SharedYValues
                };

                cartesianChart1.DataTooltip = tooltip;
                cartesianChart1.LegendLocation = LegendLocation.Bottom;

            }
            catch (Exception ex)
            {
               // MessageBox.Show(ex.ToString());
            }
        }

        private void HienBieuDoNgangLuuLuongTucThoi(List<ObjectResponseLuuLuongSearch> listTraLois, LiveCharts.WinForms.CartesianChart cartesianChart1, ref List<string> listTens)
        {
            try
            {
                //MessageBox.Show("abc");
                cartesianChart1.Series.Clear();
                cartesianChart1.AxisY.Clear();
                cartesianChart1.AxisX.Clear();

                List<string> listViTris = new List<string>();
                var valuesXeHaiBanh = new ChartValues<double>();
                var valuesOto = new ChartValues<double>();
                var valuesXeTai = new ChartValues<double>();
                var valuesXeBuyt = new ChartValues<double>();

                //var labels = new[](string);
                for (var i = listTraLois.Count - 1; i >= 0; i--)
                {
                    valuesXeHaiBanh.Add(listTraLois[i].xehaibanh);
                    valuesOto.Add(listTraLois[i].oto);
                    valuesXeTai.Add(listTraLois[i].xetai);
                    valuesXeBuyt.Add(listTraLois[i].xebus);
                    listViTris.Add("Vị trí " + (i+1).ToString());
                    listTens.Add("Vị trí " + (i + 1).ToString() + "   " + listTraLois[i].vitri);
                }

                cartesianChart1.Series.Add(new StackedRowSeries
                {
                    Title = "Xe hai bánh",
                    Values = valuesXeHaiBanh,
                    DataLabels = true

                });
                cartesianChart1.Series.Add(new StackedRowSeries
                {
                    Title = "Ô tô",
                    Values = valuesOto,
                    DataLabels = true

                });
                cartesianChart1.Series.Add(new StackedRowSeries
                {
                    Title = "Xe tải",
                    Values = valuesXeTai,
                    DataLabels = true

                });
                cartesianChart1.Series.Add(new StackedRowSeries
                {
                    Title = "Xe buýt",
                    Values = valuesXeBuyt,
                    DataLabels = true

                });

                cartesianChart1.AxisY.Add(new Axis
                {
                    //Labels = new[] { "07/02", "08/02", "09/02", "10/02", "11/02", "12/02", "13/02" }
                    //Labels = new[] { "Vị trí 10", "Vị trí 9", "Vị trí 8", "Vị trí 7", "Vị trí 6", "Vị trí 5", "Vị trí 4", "Vị trí 3", "Vị trí 2", "Vị trí 1" }
                    Labels = listViTris
                });
                cartesianChart1.AxisX.Add(new Axis
                {
                    LabelFormatter = value => value.ToString("n0"),
                    //Separator = new Separator // force the separator step to 1, so it always display all labels
                    //{
                    //    //Step = 1,
                    //    IsEnabled = false //disable it to make it invisible.
                    //},
                    //LabelsRotation = 5
                });

                //cartesianChart1.AxisX.Add(new Axis
                //{
                //    Separator = new Separator { Step = 1 }
                //});

                //cartesianChart1.AxisY.Add(new Axis
                //{
                //    MinValue = 0
                //});


                var tooltip = new DefaultTooltip
                {
                    SelectionMode = TooltipSelectionMode.SharedYValues
                };

                cartesianChart1.DataTooltip = tooltip;
                cartesianChart1.LegendLocation = LegendLocation.Bottom;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void HienBieuDoNgangLuuLuongTungCam(List<ObjectResponseLuuLuongSearch> listTraLois, LiveCharts.WinForms.CartesianChart cartesianChart1)
        {
            try
            {
                //MessageBox.Show("abc");
                cartesianChart1.Series.Clear();
                cartesianChart1.AxisY.Clear();
                cartesianChart1.AxisX.Clear();

                List<string> listViTris = new List<string>();
                var valuesXeHaiBanh = new ChartValues<double>();
                var valuesOto = new ChartValues<double>();
                var valuesXeTai = new ChartValues<double>();
                var valuesXeBuyt = new ChartValues<double>();

                //var labels = new[](string);
                for (var i = listTraLois.Count - 1; i >= 0; i--)
                {
                    valuesXeHaiBanh.Add(listTraLois[i].xehaibanh);
                    valuesOto.Add(listTraLois[i].oto);
                    valuesXeTai.Add(listTraLois[i].xetai);
                    valuesXeBuyt.Add(listTraLois[i].xebus);
                    listViTris.Add((i + 1).ToString() + " giờ");
                }

                cartesianChart1.Series.Add(new StackedRowSeries
                {
                    Title = "Xe hai bánh",
                    Values = valuesXeHaiBanh,
                    DataLabels = true

                });
                cartesianChart1.Series.Add(new StackedRowSeries
                {
                    Title = "Ô tô",
                    Values = valuesOto,
                    DataLabels = true

                });
                cartesianChart1.Series.Add(new StackedRowSeries
                {
                    Title = "Xe tải",
                    Values = valuesXeTai,
                    DataLabels = true

                });
                cartesianChart1.Series.Add(new StackedRowSeries
                {
                    Title = "Xe buýt",
                    Values = valuesXeBuyt,
                    DataLabels = true

                });

                cartesianChart1.AxisY.Add(new Axis
                {
                    //Labels = new[] { "07/02", "08/02", "09/02", "10/02", "11/02", "12/02", "13/02" }
                    //Labels = new[] { "Vị trí 10", "Vị trí 9", "Vị trí 8", "Vị trí 7", "Vị trí 6", "Vị trí 5", "Vị trí 4", "Vị trí 3", "Vị trí 2", "Vị trí 1" }
                    Labels = listViTris,
                    
                });
                cartesianChart1.AxisX.Add(new Axis
                {
                    LabelFormatter = value => value.ToString("n0"),
                    //Separator = new Separator // force the separator step to 1, so it always display all labels
                    //{
                    //    //Step = 1,
                    //    IsEnabled = false //disable it to make it invisible.
                    //},
                    //LabelsRotation = 5
                });

                //cartesianChart1.AxisX.Add(new Axis
                //{
                //    Separator = new Separator { Step = 1 }
                //});

                //cartesianChart1.AxisY.Add(new Axis
                //{
                //    Separator = new Separator { Step = 1 }
                //});


                var tooltip = new DefaultTooltip
                {
                    SelectionMode = TooltipSelectionMode.SharedYValues
                };

                cartesianChart1.DataTooltip = tooltip;
                cartesianChart1.LegendLocation = LegendLocation.Bottom;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void timerLuuLuongTucThoi_Tick(object sender, EventArgs e)
        {
            if (cbxLuuLuongTheoLoaiPhuongTien.SelectedIndex == 0)
                BieuDoLuuLuongTucThoi();

            BieuDoCanhBaoUnTacTrongNgay();
        }

        private void btnTuyChonCBUnTac_Click(object sender, EventArgs e)
        {
            BieuDoCanhBaoUnTacTrongNgay();
        }

        private void lblKhuonMatCB_DoubleClick(object sender, EventArgs e)
        {
            string abc = JsonConvert.SerializeObject(listTens, Formatting.Indented);
            MessageBox.Show(abc);
        }

        private void btnBanDoCanhBaoLuuLuong_Click(object sender, EventArgs e)
        {
            frmBanDoCanhBaoLuuLuong frm = new frmBanDoCanhBaoLuuLuong();
            //frmBaoCaoTracking4 frm = new frmBaoCaoTracking4();
            frm.ShowDialog();
        }

        private void btnCanhBaoUnTacHienTai_Click(object sender, EventArgs e)
        {
            frmBaoCaoUnTacHienTai frm = new frmBaoCaoUnTacHienTai();
            frm.ShowDialog();
        }

        private void btnBaoCaoChiTietLuuLuong_Click(object sender, EventArgs e)
        {
            frmBaoCaoUnTacChiTiet frm = new frmBaoCaoUnTacChiTiet();
            frm.ShowDialog();
        }

        private void btnBaoCaoThongKeBienSo_Click(object sender, EventArgs e)
        {
            frmBaoCaoThongKeBienSo frm = new frmBaoCaoThongKeBienSo();
            frm.ShowDialog();
        }

        private void btnCanhBaoCacDiemPhatHienVPGT_Click(object sender, EventArgs e)
        {
            frmBaoCaoCacDiemPhatHienViPhamGT frm = new frmBaoCaoCacDiemPhatHienViPhamGT();
            frm.ShowDialog();
        }

        private void btnGiamSatBienSoLuuThongTheoGio_Click(object sender, EventArgs e)
        {
            frmGiamSatBienSoLuuThongTheoGio frm = new frmGiamSatBienSoLuuThongTheoGio();
            frm.ShowDialog();
        }
    }

    public class MeasureModel
    {
        public System.DateTime DateTime { get; set; }
        //public string DateTime_string { get; set; }

        public double Value { get; set; }
    }
}
