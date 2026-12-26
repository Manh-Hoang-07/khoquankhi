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
using System.Diagnostics;
using System.Security;
using System.Collections;
using System.Threading;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;

namespace STM_KhaiThac_AnNinh.Forms.Records.Alerts
{
    public partial class frmHienAnhGomNhom : Form
    {
        public frmHienAnhGomNhom()
        {
            InitializeComponent();
            Lang.Apply(this);
        }

        private Int64 idEventMin = -1;
        public Int64 IDEventMin
        {
            get { return idEventMin; }
            set { idEventMin = value; }
        }
        private string maUID = "";
        public string MaUID
        {
            get { return maUID; }
            set { maUID = value; }
        }
        private DateTime evDateTime = DateTime.Now;
        public DateTime EVDateTime
        {
            get { return evDateTime; }
            set { evDateTime = value; }
        }
        List<string> listFileAnh = new List<string>();
        private void frmEditPlateNumber_Load(object sender, EventArgs e)
        {
            try
            {
                lblNgay.Text = Lang.T("Ngày ") + evDateTime.ToString("dd/MM/yyyy");
                DateTime dtFrom = new DateTime(evDateTime.Year, evDateTime.Month, evDateTime.Day, 0, 0, 0);
                DateTime dtTo = new DateTime(evDateTime.Year, evDateTime.Month, evDateTime.Day, 23, 59, 59);
                DataTable dt = AppState.configs.Repo.Reports.FaceGroup(idEventMin, AppState.configs.bienDoID_GomNhom, maUID);

                if (dt != null && dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dtr = dt.Rows[i];
                        string fileAnh = dtr["FileAnh"].ToString();
                        string fileAnhGoc = dtr["FileAnhGoc"].ToString();

                        string tenDoiTuong = dtr["TenNhanVien"].ToString();
                        DateTime dateTime = Convert.ToDateTime(dtr["EventDateTime"].ToString());

                        listFileAnh.Add(fileAnhGoc);
                        if (i == 0)
                        {
                            ImageHelper.SetImage(picAnhKM1, ImageHelper.LoadNoLock(fileAnh));

                            ImageHelper.SetImage(picAnhTongThe, ImageHelper.LoadNoLock(fileAnhGoc));
                            if (tenDoiTuong != "")
                                lblMoTa1.Text = tenDoiTuong + " - " + dateTime.ToString("HH:mm:ss");
                            else
                                lblMoTa1.Text = dateTime.ToString("HH:mm:ss");
                        }
                        else if (i == 1)
                        {
                            ImageHelper.SetImage(picAnhKM2, ImageHelper.LoadNoLock(fileAnh));
                            if (tenDoiTuong != "")
                                lblMoTa2.Text = tenDoiTuong + " - " + dateTime.ToString("HH:mm:ss");
                            else
                                lblMoTa2.Text = dateTime.ToString("HH:mm:ss");
                        }
                        else if (i == 2)
                        {
                            ImageHelper.SetImage(picAnhKM3, ImageHelper.LoadNoLock(fileAnh));
                            if (tenDoiTuong != "")
                                lblMoTa3.Text = tenDoiTuong + " - " + dateTime.ToString("HH:mm:ss");
                            else
                                lblMoTa3.Text = dateTime.ToString("HH:mm:ss");
                        }
                        else if (i == 3)
                        {
                            ImageHelper.SetImage(picAnhKM4, ImageHelper.LoadNoLock(fileAnh));
                            if (tenDoiTuong != "")
                                lblMoTa4.Text = tenDoiTuong + " - " + dateTime.ToString("HH:mm:ss");
                            else
                                lblMoTa4.Text = dateTime.ToString("HH:mm:ss");
                        }
                        else if (i == 4)
                        {
                            ImageHelper.SetImage(picAnhKM5, ImageHelper.LoadNoLock(fileAnh));
                            if (tenDoiTuong != "")
                                lblMoTa5.Text = tenDoiTuong + " - " + dateTime.ToString("HH:mm:ss");
                            else
                                lblMoTa5.Text = dateTime.ToString("HH:mm:ss");
                        }
                        else if (i == 5)
                        {
                            ImageHelper.SetImage(picAnhKM6, ImageHelper.LoadNoLock(fileAnh));
                            if (tenDoiTuong != "")
                                lblMoTa6.Text = tenDoiTuong + " - " + dateTime.ToString("HH:mm:ss");
                            else
                                lblMoTa6.Text = dateTime.ToString("HH:mm:ss");
                        }
                        else if (i == 6)
                        {
                            ImageHelper.SetImage(picAnhKM7, ImageHelper.LoadNoLock(fileAnh));
                 
                            if (tenDoiTuong != "")
                                lblMoTa7.Text = tenDoiTuong + " - " + dateTime.ToString("HH:mm:ss");
                            else
                                lblMoTa7.Text = dateTime.ToString("HH:mm:ss");
                        }
                        else if (i == 7)
                        {
                            ImageHelper.SetImage(picAnhKM8, ImageHelper.LoadNoLock(fileAnh));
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
        int indexAnhKM = 0;
        private void picAnhKM1_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 0;
            ImageHelper.SetImage(picAnhTongThe, ImageHelper.LoadNoLock(listFileAnh[indexAnhKM]));
        }

        private void picAnhKM2_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 1;
            ImageHelper.SetImage(picAnhTongThe, ImageHelper.LoadNoLock(listFileAnh[indexAnhKM]));
        }

        private void picAnhKM3_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 2;
            ImageHelper.SetImage(picAnhTongThe, ImageHelper.LoadNoLock(listFileAnh[indexAnhKM]));
        }

        private void picAnhKM4_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 3;
            ImageHelper.SetImage(picAnhTongThe, ImageHelper.LoadNoLock(listFileAnh[indexAnhKM]));
        }

        private void picAnhKM5_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 4;
            ImageHelper.SetImage(picAnhTongThe, ImageHelper.LoadNoLock(listFileAnh[indexAnhKM]));
        }

        private void picAnhKM6_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 5;
            ImageHelper.SetImage(picAnhTongThe, ImageHelper.LoadNoLock(listFileAnh[indexAnhKM]));
        }
        private void picAnhKM7_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 6;
            ImageHelper.SetImage(picAnhTongThe, ImageHelper.LoadNoLock(listFileAnh[indexAnhKM]));
        }
        private void picAnhKM8_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 7;
            ImageHelper.SetImage(picAnhTongThe, ImageHelper.LoadNoLock(listFileAnh[indexAnhKM]));
        }

    }
}
