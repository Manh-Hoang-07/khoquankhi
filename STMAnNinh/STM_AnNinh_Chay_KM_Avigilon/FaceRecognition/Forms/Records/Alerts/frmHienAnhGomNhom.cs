using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Forms.Records.Alerts
{
    public partial class frmHienAnhGomNhom : Form
    {
        private Int64 idEventMin = -1;
        private string maUID = "";
        private DateTime evDateTime = DateTime.Now;
        List<string> listFileAnh = new List<string>();
        int indexAnhKM = 0;

        public frmHienAnhGomNhom()
        {
            InitializeComponent();
        }

        public Int64 IDEventMin
        {
            get { return idEventMin; }
            set { idEventMin = value; }
        }
        public string MaUID
        {
            get { return maUID; }
            set { maUID = value; }
        }
        public DateTime EVDateTime
        {
            get { return evDateTime; }
            set { evDateTime = value; }
        }
        private void frmEditPlateNumber_Load(object sender, EventArgs e)
        {
            try
            {
                lblNgay.Text = StaticPool.language != "en-US" ? "Ngày " : "Date: " + evDateTime.ToString("dd/MM/yyyy");
                DateTime dtFrom = new DateTime(evDateTime.Year, evDateTime.Month, evDateTime.Day, 0, 0, 0);
                DateTime dtTo = new DateTime(evDateTime.Year, evDateTime.Month, evDateTime.Day, 23, 59, 59);
                DataTable dt = AppState.Database.Try(() => AppState.configs.Repo.Events.GetFaceGroup(idEventMin, AppState.configs.bienDoID_GomNhom, maUID), (DataTable)null);

                if (dt != null && dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dtr = dt.Rows[i];
                        string fileAnh = dtr["image_file"].ToString();
                        string fileAnhGoc = dtr["original_image_file"].ToString();

                        string tenDoiTuong = dtr["employee_name"].ToString();
                        DateTime dateTime = Convert.ToDateTime(dtr["event_time"].ToString());

                        listFileAnh.Add(fileAnhGoc);
                        if (i == 0)
                        {
                            picAnhKM1.Image = Image.FromFile(fileAnh);
                            picAnhTongThe.Image = Image.FromFile(fileAnhGoc);
                            if (tenDoiTuong != "")
                                lblMoTa1.Text = tenDoiTuong + " - " + dateTime.ToString("HH:mm:ss");
                            else
                                lblMoTa1.Text = dateTime.ToString("HH:mm:ss");
                        }
                        else if (i == 1)
                        {
                            picAnhKM2.Image = Image.FromFile(fileAnh);
                            if (tenDoiTuong != "")
                                lblMoTa2.Text = tenDoiTuong + " - " + dateTime.ToString("HH:mm:ss");
                            else
                                lblMoTa2.Text = dateTime.ToString("HH:mm:ss");
                        }
                        else if (i == 2)
                        {
                            picAnhKM3.Image = Image.FromFile(fileAnh);
                            if (tenDoiTuong != "")
                                lblMoTa3.Text = tenDoiTuong + " - " + dateTime.ToString("HH:mm:ss");
                            else
                                lblMoTa3.Text = dateTime.ToString("HH:mm:ss");
                        }
                        else if (i == 3)
                        {
                            picAnhKM4.Image = Image.FromFile(fileAnh);
                            if (tenDoiTuong != "")
                                lblMoTa4.Text = tenDoiTuong + " - " + dateTime.ToString("HH:mm:ss");
                            else
                                lblMoTa4.Text = dateTime.ToString("HH:mm:ss");
                        }
                        else if (i == 4)
                        {
                            picAnhKM5.Image = Image.FromFile(fileAnh);
                            if (tenDoiTuong != "")
                                lblMoTa5.Text = tenDoiTuong + " - " + dateTime.ToString("HH:mm:ss");
                            else
                                lblMoTa5.Text = dateTime.ToString("HH:mm:ss");
                        }
                        else if (i == 5)
                        {
                            picAnhKM6.Image = Image.FromFile(fileAnh );
                            if (tenDoiTuong != "")
                                lblMoTa6.Text = tenDoiTuong + " - " + dateTime.ToString("HH:mm:ss");
                            else
                                lblMoTa6.Text = dateTime.ToString("HH:mm:ss");
                        }
                        else if (i == 6)
                        {
                            picAnhKM7.Image = Image.FromFile(fileAnh );

                            if (tenDoiTuong != "")
                                lblMoTa7.Text = tenDoiTuong + " - " + dateTime.ToString("HH:mm:ss");
                            else
                                lblMoTa7.Text = dateTime.ToString("HH:mm:ss");
                        }
                        else if (i == 7)
                        {
                            picAnhKM8.Image = Image.FromFile(fileAnh );
                            if (tenDoiTuong != "")
                                lblMoTa8.Text = tenDoiTuong + " - " + dateTime.ToString("HH:mm:ss");
                            else
                                lblMoTa8.Text = dateTime.ToString("HH:mm:ss");
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong frmEditPlateNumber_Load", ex);
            }
        }
        private void picAnhKM1_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 0;
            picAnhTongThe.Image = Image.FromFile(listFileAnh[indexAnhKM]);
        }

        private void picAnhKM2_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 1;
            picAnhTongThe.Image = Image.FromFile(listFileAnh[indexAnhKM]);
        }

        private void picAnhKM3_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 2;
            picAnhTongThe.Image = Image.FromFile(listFileAnh[indexAnhKM]);
        }

        private void picAnhKM4_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 3;
            picAnhTongThe.Image = Image.FromFile(listFileAnh[indexAnhKM]);
        }

        private void picAnhKM5_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 4;
            picAnhTongThe.Image = Image.FromFile(listFileAnh[indexAnhKM]);
        }

        private void picAnhKM6_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 5;
            picAnhTongThe.Image = Image.FromFile(listFileAnh[indexAnhKM]);
        }
        private void picAnhKM7_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 6;
            picAnhTongThe.Image = Image.FromFile(listFileAnh[indexAnhKM]);
        }
        private void picAnhKM8_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 7;
            picAnhTongThe.Image = Image.FromFile(listFileAnh[indexAnhKM]);
        }
    }
}
