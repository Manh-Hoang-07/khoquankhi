using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AForge.Video.DirectShow;
using SilverSea.Video.Tools;
using SilverSea.IODevice;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Newtonsoft.Json.Linq;

namespace STM_AnNinh
{
    public partial class frmSystemConfiguration : Form
    {
        // video capture device collection
        private FilterInfoCollection videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);

        // các dòng camera được sinh động theo số camera trong DB
        private class CameraRow
        {
            public Panel Panel;
            public CheckBox Check;
            public TextBox Info;
            public Button ThietLap;
            public Button Play;
            public Button Xoa;
        }
        private readonly List<CameraRow> cameraRows = new List<CameraRow>();
        private Panel pnlCameraRows;
        private Button btnAddCamera;
        private int rowPitch;
        private int rowWidth;

        /// <summary>Gọi trước mọi thao tác làm thay đổi cấu hình hoặc cần chiếm camera / thiết bị IO.
        /// Bên mở form tự bảo đảm chỉ ngắt một lần.</summary>
        public Action YeuCauDungCamera;

        /// <summary>(chỉ số camera, thao tác lưu): bên mở form ngắt riêng camera đó, gọi thao tác lưu rồi chạy lại nó.
        /// Kết quả trả về là mô tả lỗi nếu camera không chạy lại được, ngược lại null.</summary>
        public Func<int, Action, string> SuaMotCamera;

        private void DungCameraTruocKhiSua()
        {
            if (YeuCauDungCamera != null)
                ChayKhiKhoaForm(YeuCauDungCamera);
        }

        // Lúc ngắt camera thư viện video gọi Application.DoEvents: phải khóa form, nếu không người dùng
        // bấm tiếp / đóng form được ngay giữa lúc camera đang ngắt dở
        private void ChayKhiKhoaForm(Action thaoTac)
        {
            bool dangMo = this.Enabled;
            this.Enabled = false;
            this.UseWaitCursor = true;
            try { thaoTac(); }
            finally
            {
                this.UseWaitCursor = false;
                this.Enabled = dangMo;
            }
        }

        #region constructor
        public frmSystemConfiguration()
        {
            InitializeComponent();
            KhoiTaoDanhSachCamera();
        }
        #endregion

        #region dynamic camera rows
        private void KhoiTaoDanhSachCamera()
        {
            // lấy dòng camera 1 và 2 trong designer làm mẫu (kích thước, vị trí, hình ảnh nút)
            rowPitch = panel2.Top - panel1.Top;
            if (rowPitch <= 0)
                rowPitch = panel1.Height + 4;
            rowWidth = panel1.Width;

            pnlCameraRows = new Panel();
            pnlCameraRows.Location = new Point(panel1.Left, panel1.Top);
            pnlCameraRows.Size = new Size(tabPage1.ClientSize.Width - panel1.Left, tabPage1.ClientSize.Height - panel1.Top);
            pnlCameraRows.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlCameraRows.AutoScroll = true;
            pnlCameraRows.BackColor = tabPage1.BackColor;

            // bỏ 10 dòng cố định của designer khỏi tab (các control vẫn tồn tại để dùng làm mẫu)
            Panel[] mau = new Panel[] { panel1, panel2, panel3, panel4, panel5, panel6, panel7, panel8, panelCam9, panelCam10 };
            foreach (Panel p in mau)
                tabPage1.Controls.Remove(p);
            tabPage1.Controls.Add(pnlCameraRows);

            // nút thêm camera, đặt cùng hàng với nút Lưu / Đóng
            btnAddCamera = new Button();
            btnAddCamera.Text = "Thêm camera";
            btnAddCamera.Size = new Size(110, btnSaveLane.Height);
            btnAddCamera.Location = new Point(tabControl1.Left, btnSaveLane.Top);
            btnAddCamera.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAddCamera.UseVisualStyleBackColor = true;
            btnAddCamera.Click += btnAddCamera_Click;
            this.Controls.Add(btnAddCamera);
            btnAddCamera.BringToFront();

        }

        private void HienThiDanhSachCamera()
        {
            pnlCameraRows.SuspendLayout();
            foreach (CameraRow r in cameraRows)
            {
                pnlCameraRows.Controls.Remove(r.Panel);
                r.Panel.Dispose();
            }
            cameraRows.Clear();

            // đã đạt số camera tối đa thì ẩn nút thêm mới
            btnAddCamera.Visible = MainForm.configs.cameras.Count < MainForm.maxCamera;

            for (int i = 0; i < MainForm.configs.cameras.Count; i++)
                cameraRows.Add(TaoDongCamera(i));

            pnlCameraRows.ResumeLayout();
        }

        private CameraRow TaoDongCamera(int index)
        {
            Camera camera = MainForm.configs.cameras[index];
            CameraRow row = new CameraRow();

            row.Panel = new Panel();
            row.Panel.Size = new Size(rowWidth, panel1.Height);
            row.Panel.Location = new Point(0, index * rowPitch);

            row.Check = (CheckBox)SaoChep(chkCamera1);
            row.Check.Text = "Camera " + (index + 1).ToString("00");
            row.Check.Checked = camera.Enable;

            row.Info = (TextBox)SaoChep(txtCamera1);
            row.Info.ReadOnly = true;
            row.Info.Text = GetCameraInfo(camera);

            row.ThietLap = (Button)SaoChep(btnCamera1_ThietLap);
            row.ThietLap.Click += delegate { ThietLapCamera(cameraRows.IndexOf(row)); };

            row.Play = (Button)SaoChep(btnCamera1_Setting);
            row.Play.Click += delegate { CaiDatAnhCamera(cameraRows.IndexOf(row)); };

            // nút xóa ở cuối dòng: thu hẹp ô thông tin và dời 2 nút sang trái để lấy chỗ
            const int choNutXoa = 32;
            row.Info.Width -= choNutXoa;
            row.ThietLap.Left -= choNutXoa;
            row.Play.Left -= choNutXoa;
            row.Xoa = new Button();
            row.Xoa.Text = "✕";
            row.Xoa.ForeColor = Color.Firebrick;
            row.Xoa.Font = new Font(row.Play.Font.FontFamily, 10f, FontStyle.Bold);
            row.Xoa.Size = new Size(28, row.Play.Height);
            row.Xoa.Location = new Point(row.Play.Right + 4, row.Play.Top);
            row.Xoa.Anchor = row.Play.Anchor;
            row.Xoa.UseVisualStyleBackColor = true;
            row.Xoa.Enabled = MainForm.configs.currentUser.Has("camera.manage");
            row.Xoa.Click += delegate { XoaCamera(cameraRows.IndexOf(row)); };
            new ToolTip().SetToolTip(row.Xoa, "Xóa camera này");

            row.Panel.Controls.Add(row.Info);
            row.Panel.Controls.Add(row.Xoa);
            row.Panel.Controls.Add(row.ThietLap);
            row.Panel.Controls.Add(row.Check);
            row.Panel.Controls.Add(row.Play);
            pnlCameraRows.Controls.Add(row.Panel);
            return row;
        }

        private static Control SaoChep(Control src)
        {
            Control c;
            if (src is CheckBox) c = new CheckBox();
            else if (src is TextBox) c = new TextBox();
            else c = new Button();

            c.Location = src.Location;
            c.Size = src.Size;
            c.Font = src.Font;
            c.Text = src.Text;
            c.ForeColor = src.ForeColor;
            c.BackColor = src.BackColor;
            c.Anchor = src.Anchor;

            if (src is CheckBox)
            {
                CheckBox s = (CheckBox)src, d = (CheckBox)c;
                d.AutoSize = s.AutoSize;
                d.CheckAlign = s.CheckAlign;
                d.TextAlign = s.TextAlign;
            }
            else if (src is TextBox)
            {
                TextBox s = (TextBox)src, d = (TextBox)c;
                d.BorderStyle = s.BorderStyle;
            }
            else
            {
                Button s = (Button)src, d = (Button)c;
                d.Image = s.Image;
                d.ImageAlign = s.ImageAlign;
                d.TextAlign = s.TextAlign;
                d.TextImageRelation = s.TextImageRelation;
                d.FlatStyle = s.FlatStyle;
                d.UseVisualStyleBackColor = true;
            }
            return c;
        }

        private void btnAddCamera_Click(object sender, EventArgs e)
        {
            if (MainForm.configs.cameras.Count >= MainForm.maxCamera)
            {
                MessageBox.Show("Giao diện giám sát hiển thị tối đa " + MainForm.maxCamera + " camera.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DungCameraTruocKhiSua();
            int n = MainForm.configs.cameras.Count + 1;
            MainForm.configs.cameras.Add(TaoCameraTrong(n - 1));
            MainForm.configs.SaveCameraConfigFile();

            HienThiDanhSachCamera();
            MessageBox.Show("Đã thêm Camera " + n.ToString("00") + ". Bấm \"Thiết lập\" để cấu hình nguồn video. Cần khởi động lại phần mềm để áp dụng.",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void XoaCamera(int index)
        {
            if (index < 0 || index >= MainForm.configs.cameras.Count)
                return;

            string ten = "Camera " + (index + 1).ToString("00");
            string noiDung = "Xóa " + ten + " khỏi cấu hình?\nThao tác này không thể hoàn tác. Cần khởi động lại phần mềm để áp dụng.";
            if (index < MainForm.configs.cameras.Count - 1)
                noiDung += "\nCác camera phía sau sẽ được dồn lên (số thứ tự đổi, ID camera giữ nguyên).";

            if (MessageBox.Show(noiDung, "Xác nhận xóa camera", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            DungCameraTruocKhiSua();

            // các dữ liệu khác tham chiếu camera theo số thứ tự phải được cập nhật trước khi xóa
            // (kể cả camera cuối: có thể đang là cam toàn cảnh / cam mở cửa của ai đó)
            if (!CapNhatThamChieuChiSoCamera(index))
                return;

            MainForm.configs.cameras.RemoveAt(index);
            MainForm.configs.SaveCameraConfigFile();
            Configuration.logger.Information("Đã xóa " + ten + " khỏi cấu hình");

            HienThiDanhSachCamera();
        }

        /// <summary>Quy tắc dịch chỉ số sau khi xóa camera ở viTriXoa: trùng -> -1 (bỏ), lớn hơn -> trừ 1.</summary>
        private static int DichChiSo(int chiSo, int viTriXoa)
        {
            if (chiSo == viTriXoa) return -1;
            return chiSo > viTriXoa ? chiSo - 1 : chiSo;
        }

        /// <summary>
        /// Cập nhật các tham chiếu theo số thứ tự camera: "Index Cam Toàn Cảnh" của các camera còn lại
        /// (trong JSON GPS) và danh sách camera được mở cửa của từng người (tbl_employees.door_camera_indexes).
        /// Trả về false nếu lỗi (khi đó không xóa camera).
        /// </summary>
        private bool CapNhatThamChieuChiSoCamera(int viTriXoa)
        {
            try
            {
                // 1) danh sách cửa của từng người, định dạng "0=2=3" (chỉ số bắt đầu từ 0)
                var capNhat = new List<KeyValuePair<long, string>>();
                DataTable dt = MainForm.configs.db.GetTable(
                    "select id, door_camera_indexes from tbl_employees where door_camera_indexes is not null and door_camera_indexes <> ''");
                foreach (DataRow row in dt.Rows)
                {
                    string cu = Convert.ToString(row["door_camera_indexes"]);
                    var moi = new List<string>();
                    foreach (string s in cu.Split('='))
                    {
                        int v;
                        if (!int.TryParse(s.Trim(), out v)) continue;
                        v = DichChiSo(v, viTriXoa);
                        if (v >= 0) moi.Add(v.ToString());
                    }
                    string chuoiMoi = string.Join("=", moi.ToArray());
                    if (chuoiMoi != cu)
                        capNhat.Add(new KeyValuePair<long, string>(Convert.ToInt64(row["id"]), chuoiMoi));
                }

                if (capNhat.Count > 0)
                {
                    MainForm.configs.db.InTransaction(tx =>
                    {
                        foreach (var kv in capNhat)
                            tx.Execute("update tbl_employees set door_camera_indexes = @d where id = @id", new { d = kv.Value, id = kv.Key });
                    });
                    Configuration.logger.Information("Xóa camera: đã cập nhật quyền mở cửa của " + capNhat.Count + " người");
                }

                // 2) Index Cam Toàn Cảnh của các camera khác (nằm trong JSON ở trường GPS)
                for (int i = 0; i < MainForm.configs.cameras.Count; i++)
                {
                    if (i == viTriXoa) continue;
                    Camera cam = MainForm.configs.cameras[i];
                    if (string.IsNullOrEmpty(cam.GPS)) continue;

                    JObject jo;
                    try { jo = JObject.Parse(cam.GPS); }
                    catch { continue; } // GPS không phải JSON cấu hình AI

                    JToken tk = jo["indexCamToanCanh"];
                    if (tk == null || tk.Type != JTokenType.Integer) continue;
                    int cu = (int)tk;
                    if (cu < 0) continue;
                    int moi = DichChiSo(cu, viTriXoa);
                    if (moi != cu)
                    {
                        jo["indexCamToanCanh"] = moi;
                        cam.GPS = jo.ToString(Newtonsoft.Json.Formatting.None);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("Xóa camera - cập nhật chỉ số tham chiếu lỗi: " + ex.ToString());
                MessageBox.Show("Không cập nhật được dữ liệu tham chiếu camera (quyền mở cửa / cam toàn cảnh), đã hủy xóa camera.\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MainForm.configs.LoadCameraConfigFile(); // hoàn lại các chỉnh sửa GPS trong bộ nhớ
                return false;
            }
        }

        private static Camera TaoCameraTrong(int index)
        {
            // ID = 0: DB cấp id khi lưu. n chỉ dùng để đặt cổng và chữ trên hình mặc định.
            int n = index + 1;
            foreach (Camera c in MainForm.configs.cameras)
                if (c.ID >= n) n = c.ID + 1;
            Camera camera = new Camera();
            camera.Enable = false;
            camera.ID = 0;
            camera.GateID = n;
            camera.Name = "Camera";
            camera.TextOverlay = "Cam" + n;
            return camera;
        }

        private void ThietLapCamera(int index)
        {
            if (index < 0 || index >= MainForm.configs.cameras.Count)
            {
                Configuration.logger.Error("Thiết lập camera: chỉ số không hợp lệ " + index + " (số camera: " + MainForm.configs.cameras.Count + ")");
                return;
            }
            try
            {
                Configuration.logger.Information("Mở thiết lập Camera " + (index + 1));
                // sửa trên bản sao: camera đang chạy không bị ngắt khi mở cửa sổ, và Cancel không ảnh hưởng gì
                Camera banSao = CameraRepository.TaoBanSao(MainForm.configs.cameras[index]);
                CameraForm form = new CameraForm();
                form.Camera = banSao;
                form.EnableEditCameraName = false;
                // set callback for camera name checking
                form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

                // show dialogs
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;

                // lưu xuống DB trước khi ngắt camera: nếu thư viện video kẹt lúc ngắt thì cấu hình vừa nhập không mất
                if (!MainForm.configs.LuuCameraThayThe(index, banSao))
                    return;
                Configuration.logger.Information("Đã lưu cấu hình Camera " + (index + 1));

                Action apDung = delegate
                {
                    CameraRepository.ChepCauHinh(banSao, MainForm.configs.cameras[index]);
                    // nạp lại từ DB để bộ nhớ khớp với dữ liệu đã lưu
                    MainForm.configs.LoadCameraConfigFile();
                };

                string loiCamera = null;
                if (SuaMotCamera != null)
                    ChayKhiKhoaForm(delegate { loiCamera = SuaMotCamera(index, apDung); });
                else
                    apDung();
                cameraRows[index].Info.Text = GetCameraInfo(MainForm.configs.cameras[index]);
                // báo sau khi form đã được mở khóa
                if (loiCamera != null)
                    MessageBox.Show(this, "Đã lưu cấu hình nhưng không mở được Camera " + (index + 1).ToString("00") + ":\n" + loiCamera,
                        "Lỗi camera", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("Thiết lập Camera " + (index + 1) + " lỗi: " + ex.ToString());
                MessageBox.Show(ex.ToString());
            }
        }

        private void CaiDatAnhCamera(int index)
        {
            if (index < 0 || index >= MainForm.configs.cameras.Count)
                return;
            DungCameraTruocKhiSua();
            frmImageSetting frm = new frmImageSetting();
            frm.Text = "Camera " + (index + 1);
            frm.CurrentCamera = MainForm.configs.cameras[index];
            frm.indexCam = index;
            frm.EnablePlateLocationSetting = true;
            frm.ShowDialog(this);
        }
        #endregion

        #region form load
        private void frmSystemConfiguration_Load(object sender, EventArgs e)
        {
            try
            {
                tabControl1.TabPages.RemoveAt(1);
                // enable/disable [Save] button
                btnSaveLane.Enabled = MainForm.configs.currentUser.Has("camera.manage");
                btnAddCamera.Enabled = MainForm.configs.currentUser.Has("camera.manage");
                StaticPool.SetValue(numIDMayTinh, MainForm.configs.idMayTinh);

                HienThiDanhSachCamera();

                txtIODevice1.Text = GetIODeviceInfo(MainForm.configs.ioDevices[0]);
                txtIODevice2.Text = GetIODeviceInfo(MainForm.configs.ioDevices[1]);
                txtIODevice3.Text = GetIODeviceInfo(MainForm.configs.ioDevices[2]);
                txtIODevice4.Text = GetIODeviceInfo(MainForm.configs.ioDevices[3]);
                txtIODevice5.Text = GetIODeviceInfo(MainForm.configs.ioDevices[4]);
                txtIODevice6.Text = GetIODeviceInfo(MainForm.configs.ioDevices[5]);
                txtIODevice7.Text = GetIODeviceInfo(MainForm.configs.ioDevices[6]);
                txtIODevice8.Text = GetIODeviceInfo(MainForm.configs.ioDevices[7]);
                txtIODevice9.Text = GetIODeviceInfo(MainForm.configs.ioDevices[8]);
                txtIODevice10.Text = GetIODeviceInfo(MainForm.configs.ioDevices[9]);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        #endregion

        #region get camera info
        private string GetCameraInfo(Camera camera)
        {
            string videoSource = "";

            if (camera != null)
            {
                if (camera.CameraType == CameraType.VideoCaptureDevice)
                {
                    for (int i = 0; i < videoDevices.Count; i++)
                    {
                        if (camera.VideoSource == videoDevices[i].MonikerString)
                        {
                            videoSource = videoDevices[i].Name;
                            if (camera.Chanel > 0)
                                videoSource += " # " + camera.Chanel;
                            break;
                        }
                    }
                }
                else
                {
                    videoSource = camera.VideoSource;
                }

                videoSource += " - [ " + camera.CameraType.ToString() + " ]";
            }

            return videoSource;
        }
        #endregion

        #region get IODevice info
        private string GetIODeviceInfo(IODeviceSource ioDevice)
        {
            string videoSource = "";

            if (ioDevice != null)
            {
                videoSource = ioDevice.DeviceModel + "-" + ioDevice.ComPort + ":" + ioDevice.BaudRate;
            }

            return videoSource;
        }
        #endregion

        #region close
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region save camera setting
        private void btnSaveLane_Click(object sender, EventArgs e)
        {
            // phải ngắt trước khi đổi Enable: StopCamera dựa vào Enable để biết camera nào đang chạy
            DungCameraTruocKhiSua();

            MainForm.configs.ioDevices[0].Enable = chkIODevice1.Checked;
            MainForm.configs.ioDevices[1].Enable = chkIODevice2.Checked;
            MainForm.configs.ioDevices[2].Enable = chkIODevice3.Checked;
            MainForm.configs.ioDevices[3].Enable = chkIODevice4.Checked;
            MainForm.configs.ioDevices[4].Enable = chkIODevice5.Checked;
            MainForm.configs.ioDevices[5].Enable = chkIODevice6.Checked;
            MainForm.configs.ioDevices[6].Enable = chkIODevice7.Checked;
            MainForm.configs.ioDevices[7].Enable = chkIODevice8.Checked;
            MainForm.configs.ioDevices[8].Enable = chkIODevice9.Checked;
            MainForm.configs.ioDevices[9].Enable = chkIODevice10.Checked;

            for (int i = 0; i < cameraRows.Count; i++)
                MainForm.configs.cameras[i].Enable = cameraRows[i].Check.Checked;

            MainForm.configs.idMayTinh = (int)numIDMayTinh.Value;

            // save
            MainForm.configs.SaveCameraConfigFile();
            MainForm.configs.SaveAppSettingFile();

            MainForm.configs.UpdateCapNhapThongTin();
        }
        #endregion

        #region handler của designer (giữ để designer biên dịch được, chuyển sang hàm dùng chung)
        private void btnCamera1_ThietLap_Click(object sender, EventArgs e) { ThietLapCamera(0); }
        private void btnCamera1_Setting_Click(object sender, EventArgs e) { CaiDatAnhCamera(0); }
        private void btnCamera2_ThietLap_Click(object sender, EventArgs e) { ThietLapCamera(1); }
        private void btnCamera2_Setting_Click(object sender, EventArgs e) { CaiDatAnhCamera(1); }
        private void btnCamera3_ThietLap_Click(object sender, EventArgs e) { ThietLapCamera(2); }
        private void btnCamera3_Setting_Click(object sender, EventArgs e) { CaiDatAnhCamera(2); }
        private void btnCamera4_ThietLap_Click(object sender, EventArgs e) { ThietLapCamera(3); }
        private void btnCamera4_Setting_Click(object sender, EventArgs e) { CaiDatAnhCamera(3); }
        private void btnCamera5_ThietLap_Click(object sender, EventArgs e) { ThietLapCamera(4); }
        private void btnCamera5_Setting_Click(object sender, EventArgs e) { CaiDatAnhCamera(4); }
        private void btnCamera6_ThietLap_Click(object sender, EventArgs e) { ThietLapCamera(5); }
        private void btnCamera6_Setting_Click(object sender, EventArgs e) { CaiDatAnhCamera(5); }
        private void btnCamera7_ThietLap_Click(object sender, EventArgs e) { ThietLapCamera(6); }
        private void btnCamera7_Setting_Click(object sender, EventArgs e) { CaiDatAnhCamera(6); }
        private void btnCamera8_ThietLap_Click(object sender, EventArgs e) { ThietLapCamera(7); }
        private void btnCamera8_Setting_Click(object sender, EventArgs e) { CaiDatAnhCamera(7); }
        private void btnCamera9_ThietLap_Click(object sender, EventArgs e) { ThietLapCamera(8); }
        private void btnCamera9_Setting_Click(object sender, EventArgs e) { CaiDatAnhCamera(8); }
        private void btnCamera10_ThietLap_Click(object sender, EventArgs e) { ThietLapCamera(9); }
        private void btnCamera10_Setting_Click(object sender, EventArgs e) { CaiDatAnhCamera(9); }
        #endregion

        #region check camera name
        private bool CheckCamera(Camera camera)
        {
            return true;
        }
        #endregion

        #region On "Apply" button in camera properties window
        private void editCamera_Apply(object sender, System.EventArgs e)
        {
            if (((PagedWizard)sender).SelectedPageIndex == 0)
            {

            }
        }
        #endregion
       
        private void btnIODevice1_ThietLap_Click(object sender, EventArgs e)
        {
            thietLapIODevice(0);
        }

        private void thietLapIODevice(int index)
        {
            try
            {
                frmIODevice frm = new frmIODevice();
                frm.IODeviceName = MainForm.configs.ioDevices[index].Name;
                frm.DeviceID = MainForm.configs.ioDevices[index].DeviceID;
                frm.IODeviceType = MainForm.configs.ioDevices[index].DeviceType;
                frm.IODeviceModel = MainForm.configs.ioDevices[index].DeviceModel;
                frm.CommType = (SilverSea.AccessControl.CommunicationType)MainForm.configs.ioDevices[index].CommType;
                frm.ComPort = MainForm.configs.ioDevices[index].ComPort;
                frm.BaudRate = MainForm.configs.ioDevices[index].BaudRate;
                frm.IONormalState = MainForm.configs.ioDevices[index].NormalState;
                frm.Description = MainForm.configs.ioDevices[index].Description;

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    DungCameraTruocKhiSua();
                    MainForm.configs.ioDevices[index].Name = frm.IODeviceName;
                    MainForm.configs.ioDevices[index].DeviceID = frm.DeviceID;
                    MainForm.configs.ioDevices[index].DeviceType = frm.IODeviceType;
                    MainForm.configs.ioDevices[index].DeviceModel = frm.IODeviceModel;
                    MainForm.configs.ioDevices[index].CommType = (int)frm.CommType;
                    MainForm.configs.ioDevices[index].ComPort = frm.ComPort;
                    MainForm.configs.ioDevices[index].BaudRate = frm.BaudRate;
                    MainForm.configs.ioDevices[index].NormalState = frm.IONormalState;
                    MainForm.configs.ioDevices[index].Description = frm.Description;

                    MainForm.configs.SaveCameraConfigFile();

                    switch (index)
                    {
                        case 0:
                            txtIODevice1.Text = GetIODeviceInfo(MainForm.configs.ioDevices[index]);
                            break;
                        case 1:
                            txtIODevice2.Text = GetIODeviceInfo(MainForm.configs.ioDevices[index]);
                            break;
                        case 2:
                            txtIODevice3.Text = GetIODeviceInfo(MainForm.configs.ioDevices[index]);
                            break;
                        case 3:
                            txtIODevice4.Text = GetIODeviceInfo(MainForm.configs.ioDevices[index]);
                            break;
                        case 4:
                            txtIODevice5.Text = GetIODeviceInfo(MainForm.configs.ioDevices[index]);
                            break;
                        case 5:
                            txtIODevice6.Text = GetIODeviceInfo(MainForm.configs.ioDevices[index]);
                            break;
                        case 6:
                            txtIODevice7.Text = GetIODeviceInfo(MainForm.configs.ioDevices[index]);
                            break;
                        case 7:
                            txtIODevice8.Text = GetIODeviceInfo(MainForm.configs.ioDevices[index]);
                            break;
                        case 8:
                            txtIODevice9.Text = GetIODeviceInfo(MainForm.configs.ioDevices[index]);
                            break;
                        case 9:
                            txtIODevice10.Text = GetIODeviceInfo(MainForm.configs.ioDevices[index]);
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnIODevice2_ThietLap_Click(object sender, EventArgs e)
        {
            thietLapIODevice(1);
        }

        private void btnIODevice3_ThietLap_Click(object sender, EventArgs e)
        {
            thietLapIODevice(2);
        }

        private void btnIODevice4_ThietLap_Click(object sender, EventArgs e)
        {
            thietLapIODevice(3);
        }

        private void btnIODevice5_ThietLap_Click(object sender, EventArgs e)
        {
            thietLapIODevice(4);
        }

        private void btnIODevice6_ThietLap_Click(object sender, EventArgs e)
        {
            thietLapIODevice(5);
        }

        private void btnIODevice7_ThietLap_Click(object sender, EventArgs e)
        {
            thietLapIODevice(6);
        }

        private void btnIODevice8_ThietLap_Click(object sender, EventArgs e)
        {
            thietLapIODevice(7);
        }

        private void btnIODevice1_Setting_Click(object sender, EventArgs e)
        {
            ioDevice_Setting(0);
        }

        private void ioDevice_Setting(int index)
        {
            try
            {
                DungCameraTruocKhiSua();

                if (MainForm.configs.ioDevices[index].DeviceType == 2)
                {
                    int comPortID = 1;
                    if (int.TryParse(MainForm.configs.ioDevices[index].ComPort.Substring(3), out comPortID))
                    {
                        frmTestAdam40XX frm = new frmTestAdam40XX();
                        frm.DeviceModel = MainForm.configs.ioDevices[index].DeviceModel;
                        frm.DeviceID = MainForm.configs.ioDevices[index].DeviceID;
                        frm.ComPort = comPortID;
                        frm.ShowDialog();
                    }
                    else
                        MessageBox.Show(StaticPool.language != "en-US" ? "Vui lòng chọn cổng COM!" : "Please select COM PORT!", StaticPool.Information);
                }
                else if (MainForm.configs.ioDevices[index].DeviceType == 0)
                {
                    if (MainForm.configs.ioDevices[index].DeviceModel == "Adam6024")
                    {
                        frmTestAdam6024 frm = new frmTestAdam6024();
                        frm.IPAddress = MainForm.configs.ioDevices[index].ComPort;
                        frm.Port = MainForm.configs.ioDevices[index].BaudRate;
                        frm.DeviceModel = MainForm.configs.ioDevices[index].DeviceModel;
                        frm.ShowDialog();
                    }
                    else
                    {
                        frmTestAdam60xx frm = new frmTestAdam60xx();
                        frm.IPAddress = MainForm.configs.ioDevices[index].ComPort;
                        frm.Port = MainForm.configs.ioDevices[index].BaudRate;
                        frm.DeviceModel = MainForm.configs.ioDevices[index].DeviceModel;
                        frm.ShowDialog();
                    }
                }
                //else if (MainForm.configs.ioDevices[index].DeviceType == 3)
                //{
                //    OpenIngressusSDKDemo();
                //}
                //else if (MainForm.configs.ioDevices[index].DeviceType == 4)
                //{
                //    frmTestTSAIO frm = new frmTestTSAIO();
                //    frm.ComPort = MainForm.configs.ioDevices[index].ComPort;
                //    frm.ShowDialog();
                //}
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnIODevice2_Setting_Click(object sender, EventArgs e)
        {
            ioDevice_Setting(1);

        }

        private void btnIODevice3_Setting_Click(object sender, EventArgs e)
        {
            ioDevice_Setting(2);

        }

        private void btnIODevice4_Setting_Click(object sender, EventArgs e)
        {
            ioDevice_Setting(3);

        }

        private void btnIODevice5_Setting_Click(object sender, EventArgs e)
        {
            ioDevice_Setting(4);

        }

        private void btnIODevice6_Setting_Click(object sender, EventArgs e)
        {
            ioDevice_Setting(5);

        }

        private void btnIODevice7_Setting_Click(object sender, EventArgs e)
        {
            ioDevice_Setting(6);

        }

        private void btnIODevice8_Setting_Click(object sender, EventArgs e)
        {
            ioDevice_Setting(7);
        }

        private void btnIODevice9_ThietLap_Click(object sender, EventArgs e)
        {
            thietLapIODevice(8);
        }

        private void btnIODevice10_ThietLap_Click(object sender, EventArgs e)
        {
            thietLapIODevice(9);
        }

        private void btnIODevice9_Setting_Click(object sender, EventArgs e)
        {
            ioDevice_Setting(8);
        }

        private void btnIODevice10_Setting_Click(object sender, EventArgs e)
        {
            ioDevice_Setting(9);

        }

    }
}
