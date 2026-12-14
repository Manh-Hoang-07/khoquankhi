using Newtonsoft.Json;
using SilverSea.Video.Tools;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Models.AI;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Forms.Records.Alerts
{
    public partial class frmTTXuLyKhuonMat : Form
    {
        public int indexCamera = 0;
        Font font = new Font("Arial", 30);
        SolidBrush blueBrush = new SolidBrush(Color.Yellow);
        Pen penBlue = new Pen(Color.Yellow, 5);
        Pen penGreen = new Pen(Color.Green, 5);
        DateTime lastDateTime = DateTime.Now;

        public frmTTXuLyKhuonMat()
        {
            InitializeComponent();
        }


        private void ThongTinDoiTuong_Load(object sender, EventArgs e)
        {
            lblTieuDe.Text = "CAMERA: " + AppState.configs.cameras[indexCamera].TextOverlay;

            //lay du lieu ảnh hiện tại

            timerSQL.Start();
        }

        private void LoadDuLieu()
        {
            try
            {
                DataTable table = AppState.Database.Try(() => AppState.configs.Repo.Events.GetLatestFaceWithDetail(indexCamera), (DataTable)null);

                if (table != null)
                {
                    int numRows = table.Rows.Count;
                    if (numRows > 0)
                    {
                        try
                        {
                            labelMessage.Visible = false;

                            DataRow dtr = table.Rows[0];
                            lastDateTime = Convert.ToDateTime(dtr["event_time"].ToString());
                            string imageFile = STM_AnNinh.Core.Reports.ReportImages.ToLocalFile(dtr["original_image_file"].ToString());
                            string chitietJson = dtr["detail_json"].ToString();

                            if (File.Exists(imageFile))
                            {
                                List<ObjectChiTietJson> list_ChiTietJson = new List<ObjectChiTietJson>();
                                if (chitietJson != "" && chitietJson.Contains("[") && chitietJson.Contains("]"))
                                {
                                    list_ChiTietJson = JsonConvert.DeserializeObject<List<ObjectChiTietJson>>(chitietJson);
                                }

                                picAnhDoiTuong.Image = new Bitmap(Image.FromFile(imageFile));
                                Image image = picAnhDoiTuong.Image;

                                int khoangCach = 40;

                                using (Graphics g = Graphics.FromImage(image))
                                {
                                    //ve hcn face
                                    string listRecString = dtr["rec_list_json"].ToString();
                                    List<Rectangle> listRecs = JsonConvert.DeserializeObject<List<Rectangle>>(listRecString);
                                    Rectangle[] recs = listRecs.ToArray();
                                    g.DrawRectangles(penGreen, recs);

                                    //ve ten nhan vien
                                    for (int i = 0; i < list_ChiTietJson.Count; i++)
                                    {
                                        ObjectChiTietJson obChiTietJson = list_ChiTietJson[i];
                                        if (obChiTietJson.tenNhanvien != "")
                                        {
                                            Rectangle rec = new Rectangle(obChiTietJson.facex, obChiTietJson.facey, obChiTietJson.facew, obChiTietJson.faceh);
                                            g.DrawRectangle(penBlue, rec);
                                            g.DrawString(obChiTietJson.tenNhanvien, font, blueBrush, obChiTietJson.facex, obChiTietJson.facey - khoangCach);
                                        }
                                    }
                                }
                            }
                            else
                                picAnhDoiTuong.Image = null;
                        }
                        catch (Exception ex)
                        {
                            AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong LoadDuLieu", ex);
                        }
                    }
                }
                else
                {
                    if (lastDateTime.AddSeconds(5) < DateTime.Now)
                    {
                        picAnhDoiTuong.Image = null;
                        labelMessage.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong LoadDuLieu", ex);
            }
        }

        private void picAnhDoiTuong_DoubleClick(object sender, EventArgs e)
        {
            if (picAnhDoiTuong.Image != null)
            {
                frmViewImage frm = new frmViewImage();
                frm.CurrentImage = picAnhDoiTuong.Image;
                frm.ShowDialog();
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
        }

        private void timerSQL_Tick(object sender, EventArgs e)
        {
            LoadDuLieu();
        }
    }
}
