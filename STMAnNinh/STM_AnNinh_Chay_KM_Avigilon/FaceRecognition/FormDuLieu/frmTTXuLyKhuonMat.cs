using Newtonsoft.Json;
using SilverSea.Video.Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STM_AnNinh
{
    public partial class frmTTXuLyKhuonMat : Form
    {
        public frmTTXuLyKhuonMat()
        {
            InitializeComponent();
        }

        public int indexCamera = 0;
        Font font = new Font("Arial", 30);
        SolidBrush blueBrush = new SolidBrush(Color.Yellow);
        Pen penBlue = new Pen(Color.Yellow, 5);
        Pen penGreen = new Pen(Color.Green, 5);

        string tblTenBang = "";
        string commandString = "";
        //string imageFileDangKy = "";
        private void ThongTinDoiTuong_Load(object sender, EventArgs e)
        {
            lblTieuDe.Text = "CAMERA: " + MainForm.configs.cameras[indexCamera].TextOverlay;

            //lay du lieu ảnh hiện tại
            tblTenBang = "tbl_face_events";

            commandString = "select event_time, original_image_file, rec_list_json, detail_json from " + tblTenBang + " where camera_index = " + indexCamera + " and detail_json is not null order by id desc limit 1";

            timerSQL.Start();
        }

        DateTime lastDateTime = DateTime.Now;
        private void LoadDuLieu()
        {
            try
            {
                DataTable table = MainForm.configs.GetTable(commandString);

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
                            string imageFile = dtr["original_image_file"].ToString();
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
                            Configuration.logger.Error(ex.ToString());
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
                Configuration.logger.Error(ex.ToString());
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
