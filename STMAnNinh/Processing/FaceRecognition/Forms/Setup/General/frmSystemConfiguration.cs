using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using AForge.Video.DirectShow;
using SilverSea.Video.Tools;
using SilverSea.IODevice;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Newtonsoft.Json.Linq;
using STM_AnNinh.Core;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Controls.Common;
using STM_AnNinh.Forms.Setup.Devices;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Core.Services;

namespace STM_AnNinh.Forms.Setup.General
{
    public partial class frmSystemConfiguration : Form
    {
        // video capture device collection
        private FilterInfoCollection videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);

        // các dòng camera được sinh động theo số camera trong DB
        private class CameraRow
        {
            /// <summary>Camera của dòng (theo đối tượng): dùng để giữ lựa chọn chưa lưu khi dựng lại danh sách.</summary>
            public Camera Cam;
            public Panel Panel;
            public CheckBox Check;
            public TextBox Info;
            public Button ThietLap;
            public Button Play;
            public Button Xoa;
            /// <summary>Ô hiển thị trên lưới video: mục 0 = tự động, mục k = ô k-1.</summary>
            public ComboBox O;
        }
        private readonly List<CameraRow> cameraRows = new List<CameraRow>();
        private Panel pnlCameraRows;
        private Button btnAddCamera;
        private int rowPitch;
        private int rowWidth;

        // một ToolTip dùng chung cho mọi dòng camera (tạo mới mỗi dòng thì Panel.Dispose không giải phóng được)
        private readonly ToolTip tipCameraRows = new ToolTip();

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            tipCameraRows.Dispose();
            base.OnFormClosing(e);
        }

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

        #region máy xử lý
        static readonly string NL = Environment.NewLine;

        /// <summary>Máy xử lý mới đã chọn và lưu (khác máy đang chạy): bên mở form hỏi khởi động lại.</summary>
        public int? MayXuLyMoi { get; private set; }

        private bool dangNapMay;

        private class MayItem
        {
            public MachineRecord May;
            public override string ToString()
            {
                string s = May.DisplayText + "  (" + May.CameraCount + " camera)";
                if (May.Id == AppState.configs.idMayTinh) s += "  — đang chạy";
                else if (May.IsOnline && !string.IsNullOrEmpty(May.HostName)) s += "  — đang chạy trên " + May.HostName;
                return s;
            }
        }

        private MachineRecord MayDangChon
        {
            get { var it = cboMayXuLy.SelectedItem as MayItem; return it != null ? it.May : null; }
        }

        // đọc danh mục máy chạy nền, không chặn lúc mở form
        private async System.Threading.Tasks.Task NapDanhSachMayAsync()
        {
            int idHienTai = AppState.configs.idMayTinh;
            dangNapMay = true;
            cboMayXuLy.Items.Clear();
            cboMayXuLy.Items.Add(new MayItem { May = new MachineRecord { Id = idHienTai, Name = "đang đọc danh sách máy..." } });
            cboMayXuLy.SelectedIndex = 0;
            cboMayXuLy.Enabled = false;
            dangNapMay = false;

            List<MachineRecord> ds = null;
            try
            {
                ds = await System.Threading.Tasks.Task.Run(() => AppState.configs.Repo.Machines.GetAll());
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Đọc danh mục máy xử lý lỗi", ex);
            }
            if (IsDisposed) return;

            try
            {
                dangNapMay = true;
                cboMayXuLy.BeginUpdate();
                cboMayXuLy.Items.Clear();
                if (ds != null)
                    foreach (MachineRecord m in ds)
                        if (m.IsActive || m.Id == idHienTai)
                            cboMayXuLy.Items.Add(new MayItem { May = m });
                if (ds == null || !ds.Exists(m => m.Id == idHienTai))
                    cboMayXuLy.Items.Insert(0, new MayItem { May = new MachineRecord { Id = idHienTai, Name = ds == null ? "(không đọc được danh mục máy)" : "" } });
                cboMayXuLy.EndUpdate();
                ChonMay(idHienTai);
                dangNapMay = false;
                cboMayXuLy.Enabled = ds != null && AccessManager.currentUser.Has("camera.manage");
                CapNhatGoiYMay();
            }
            catch (Exception ex)
            {
                dangNapMay = false;
                AppLog.Add(LogType.Error, LogModule.UI, "Hiển thị danh mục máy xử lý lỗi", ex);
            }
        }

        private void ChonMay(int id)
        {
            for (int i = 0; i < cboMayXuLy.Items.Count; i++)
                if (((MayItem)cboMayXuLy.Items[i]).May.Id == id)
                    cboMayXuLy.SelectedIndex = i;
        }

        private void cboMayXuLy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dangNapMay)
                CapNhatGoiYMay();
        }

        private void CapNhatGoiYMay()
        {
            MachineRecord may = MayDangChon;
            if (may != null && may.Id != AppState.configs.idMayTinh)
            {
                lblMayXuLyGoiY.Text = "Bấm \"Lưu\" để đổi sang máy " + may.Id + ": phần mềm khởi động lại và chạy " + may.CameraCount + " camera của máy đó.";
                lblMayXuLyGoiY.ForeColor = Color.DarkOrange;
            }
            else
            {
                lblMayXuLyGoiY.Text = "Máy xử lý của máy tính này. Đổi máy thì phần mềm khởi động lại và chạy camera của máy được chọn.";
                lblMayXuLyGoiY.ForeColor = SystemColors.GrayText;
            }
        }
        #endregion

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
            btnAddCamera.Size = new Size(130, btnSaveLane.Height);
            btnAddCamera.Location = new Point(tabControl1.Left, btnSaveLane.Top);
            btnAddCamera.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnAddCamera.Click += btnAddCamera_Click;
            btnSaveLane.Parent.Controls.Add(btnAddCamera);   // cùng dải chân trang với Lưu / Đóng
        }

        private void HienThiDanhSachCamera()
        {
            pnlCameraRows.SuspendLayout();

            // giữ lựa chọn chưa lưu (bật/tắt, ô hiển thị) của các dòng cũ: thêm/xóa camera dựng lại toàn bộ danh sách
            var daChon = new List<KeyValuePair<Camera, int[]>>();
            foreach (CameraRow r in cameraRows)
            {
                if (r.Cam != null)
                    daChon.Add(new KeyValuePair<Camera, int[]>(r.Cam, new[] { r.Check.Checked ? 1 : 0, r.O.SelectedIndex }));
                pnlCameraRows.Controls.Remove(r.Panel);
                r.Panel.Dispose();
            }
            cameraRows.Clear();

            for (int i = 0; i < AppState.configs.cameras.Count; i++)
            {
                CameraRow row = TaoDongCamera(i);
                // so theo đối tượng (không theo số thứ tự: xóa camera làm các dòng sau dồn lên)
                foreach (KeyValuePair<Camera, int[]> kv in daChon)
                {
                    if (!ReferenceEquals(kv.Key, row.Cam))
                        continue;
                    row.Check.Checked = kv.Value[0] == 1;
                    if (kv.Value[1] >= 0 && kv.Value[1] < row.O.Items.Count)
                        row.O.SelectedIndex = kv.Value[1];
                    break;
                }
                cameraRows.Add(row);
            }

            pnlCameraRows.ResumeLayout();
        }

        private CameraRow TaoDongCamera(int index)
        {
            Camera camera = AppState.configs.cameras[index];
            CameraRow row = new CameraRow();
            row.Cam = camera;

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
            tipCameraRows.SetToolTip(row.ThietLap, "Thiết lập camera");
            tipCameraRows.SetToolTip(row.Play, "Cài đặt ảnh");
            row.Play.Click += delegate { CaiDatAnhCamera(cameraRows.IndexOf(row)); };

            // nút chữ (Button chuẩn không có icon): xếp từ phải sang trái  [ô chọn vị trí][Thiết lập][Hình ảnh][Xóa], ô thông tin lấy phần còn lại
            const int wXoa = 30, wAnh = 30, wThietLap = 30, wO = 100, gap = 4;
            FontAwesome.Sharp.IconButton btnXoa = new FontAwesome.Sharp.IconButton();
            btnXoa.IconChar = FontAwesome.Sharp.IconChar.TrashCan; btnXoa.IconColor = AppTheme.DeleteIcon;
            btnXoa.IconFont = FontAwesome.Sharp.IconFont.Auto; btnXoa.IconSize = 16;
            row.Xoa = btnXoa;
            row.Xoa.Size = new Size(wXoa, row.Play.Height);
            row.Xoa.Location = new Point(rowWidth - wXoa, row.Play.Top);
            row.Xoa.Anchor = row.Play.Anchor;
            row.Play.Size = new Size(wAnh, row.Play.Height);
            row.Play.Left = row.Xoa.Left - gap - wAnh;
            row.ThietLap.Size = new Size(wThietLap, row.ThietLap.Height);
            row.ThietLap.Left = row.Play.Left - gap - wThietLap;
            int oLeft = row.ThietLap.Left - gap - wO;
            row.Info.Width = oLeft - gap - row.Info.Left;
            row.Xoa.Enabled = AccessManager.currentUser.Has("camera.manage");
            row.Xoa.Click += delegate { XoaCamera(cameraRows.IndexOf(row)); };
            tipCameraRows.SetToolTip(row.Xoa, "Xóa camera này");

            row.O = new ComboBox(); row.O.DropDownStyle = ComboBoxStyle.DropDownList;
            row.O.Location = new Point(oLeft, row.Info.Top);
            row.O.Width = wO;
            row.O.Anchor = row.Play.Anchor;
            row.O.Items.Add("Ô: tự động");
            int soO = MainForm.maxCamera;
            for (int o = 0; o < soO; o++)
                row.O.Items.Add("Ô " + (o + 1));
            int oDaDat;
            row.O.SelectedIndex = camera.ID > 0 && AppState.configs.oHienThiCamera.TryGetValue(camera.ID, out oDaDat) && oDaDat < soO ? oDaDat + 1 : 0;
            row.O.Enabled = AccessManager.currentUser.Has("camera.manage");
            tipCameraRows.SetToolTip(row.O, "Vị trí trên lưới video (đánh số theo cột). \"Tự động\": xếp vào ô trống đầu tiên.");

            row.Panel.Controls.Add(row.Info);
            row.Panel.Controls.Add(row.O);
            row.Panel.Controls.Add(row.Xoa);
            row.Panel.Controls.Add(row.ThietLap);
            row.Panel.Controls.Add(row.Check);
            row.Panel.Controls.Add(row.Play);
            pnlCameraRows.Controls.Add(row.Panel);
            return row;
        }

        /// <summary>Tạo bản sao (cùng kiểu, vị trí, kích thước, kiểu nút/icon) của control mẫu trong designer để dựng dòng camera.</summary>
        private static Control SaoChep(Control src)
        {
            Control c;
            if (src is CheckBox) c = new CheckBox();
            else if (src is TextBox) c = new TextBox();
            else c = new FontAwesome.Sharp.IconButton();

            if (c is TextBox) ((TextBox)c).AutoSize = false;
            c.Location = src.Location;
            c.Size = src.Size;
            c.Font = src.Font;
            c.Text = src.Text;
            c.ForeColor = src.ForeColor;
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
                STM_AnNinh.Controls.Common.AppTheme.SetPlaceholder(d, STM_AnNinh.Controls.Common.AppTheme.GetPlaceholder(s));
            }
            else
            {
                FontAwesome.Sharp.IconButton s = (FontAwesome.Sharp.IconButton)src, d = (FontAwesome.Sharp.IconButton)c;
                d.IconChar = s.IconChar; d.IconColor = s.IconColor; d.IconFont = s.IconFont; d.IconSize = s.IconSize;
                d.ImageAlign = s.ImageAlign;
            }
            return c;
        }

        private void btnAddCamera_Click(object sender, EventArgs e)
        {
            int toiDa;
            try
            {
                toiDa = SoCameraToiDa();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Đọc số camera tối đa của máy xử lý lỗi", ex);
                MessageBox.Show("Không đọc được số camera tối đa của máy xử lý.\n" + UserError.Text(ex), "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AppState.configs.cameras.Count >= toiDa)
            {
                bool licenseChot = AppState.configs.gioiHanLicenseCam > 0 && toiDa == AppState.configs.gioiHanLicenseCam;
                MessageBox.Show(licenseChot
                    ? "Giới hạn bản quyền cho tối đa " + toiDa + " camera. Cần tăng giới hạn bản quyền (camera_license_limit) để thêm camera."
                    : "Máy xử lý này chỉ cho tối đa " + toiDa + " camera.\nTăng \"Camera tối đa\" ở danh mục máy xử lý nếu cần thêm.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DungCameraTruocKhiSua();
            int n = AppState.configs.cameras.Count + 1;
            AppState.configs.cameras.Add(TaoCameraTrong(n - 1));
            CameraSetupService.SaveCameraConfigFile();

            HienThiDanhSachCamera();

            if (n > MainForm.maxCamera)
                MessageBox.Show("Lưới video đang có " + MainForm.maxCamera + " ô. Hãy tăng số hàng / cột trong Tùy chọn để camera mới được chạy.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Số camera tối đa cho máy xử lý đang chạy: lấy giá trị nhỏ hơn của giới hạn bản quyền (camera_license_limit)
        /// và "Camera tối đa" của máy; để trống / 0 thì lấy số ô của lưới video lớn nhất. Giới hạn bản quyền là trần,
        /// không được vượt chỉ vì máy được phép nhiều hơn.
        /// </summary>
        private static int SoCameraToiDa()
        {
            MachineRecord may = AppState.configs.Repo.Machines.Get(AppState.configs.idMayTinh);
            int toiDa = may != null && may.MaxCameras.HasValue && may.MaxCameras.Value > 0
                ? may.MaxCameras.Value
                : MachineLayoutRepository.MaxGrid * MachineLayoutRepository.MaxGrid;
            if (AppState.configs.gioiHanLicenseCam > 0 && AppState.configs.gioiHanLicenseCam < toiDa)
                toiDa = AppState.configs.gioiHanLicenseCam;
            return toiDa;
        }

        private void XoaCamera(int index)
        {
            if (index < 0 || index >= AppState.configs.cameras.Count)
                return;

            string ten = "Camera " + (index + 1).ToString("00");
            string noiDung = "Xóa " + ten + " khỏi cấu hình?\nThao tác này không thể hoàn tác. Cần khởi động lại phần mềm để áp dụng.";
            if (index < AppState.configs.cameras.Count - 1)
                noiDung += "\nCác camera phía sau sẽ được dồn lên (số thứ tự đổi, ID camera giữ nguyên).";

            if (MessageBox.Show(noiDung, "Xác nhận xóa camera", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            DungCameraTruocKhiSua();

            // các dữ liệu khác tham chiếu camera theo số thứ tự phải được cập nhật trước khi xóa
            // (kể cả camera cuối: có thể đang là cam toàn cảnh / cam mở cửa của ai đó)
            if (!CapNhatThamChieuChiSoCamera(index))
                return;

            AppState.configs.cameras.RemoveAt(index);
            CameraSetupService.SaveCameraConfigFile();
            AppLog.Add(LogType.Info, LogModule.UI, "Đã xóa khỏi cấu hình", data: new { ten = ten });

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
                DataTable dt = AppState.configs.db.GetTable(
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
                    AppState.configs.db.InTransaction(tx =>
                    {
                        foreach (var kv in capNhat)
                            tx.Execute("update tbl_employees set door_camera_indexes = @d where id = @id", new { d = kv.Value, id = kv.Key });
                    });
                    AppLog.Add(LogType.Info, LogModule.UI, "Xóa camera: đã cập nhật quyền mở cửa của người", data: new { capNhatCount = capNhat.Count });
                }

                // 2) Index Cam Toàn Cảnh của các camera khác (nằm trong JSON ở trường GPS)
                for (int i = 0; i < AppState.configs.cameras.Count; i++)
                {
                    if (i == viTriXoa) continue;
                    Camera cam = AppState.configs.cameras[i];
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
                AppLog.Add(LogType.Error, LogModule.UI, "Xóa camera - cập nhật chỉ số tham chiếu lỗi", ex);
                MessageBox.Show("Không cập nhật được dữ liệu tham chiếu camera (quyền mở cửa / cam toàn cảnh), đã hủy xóa camera.\n" + UserError.Text(ex),
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CameraSetupService.LoadCameraConfigFile(); // hoàn lại các chỉnh sửa GPS trong bộ nhớ
                return false;
            }
        }

        private static Camera TaoCameraTrong(int index)
        {
            // ID = 0: DB cấp id khi lưu. n chỉ dùng để đặt cổng và chữ trên hình mặc định.
            int n = index + 1;
            foreach (Camera c in AppState.configs.cameras)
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
            if (index < 0 || index >= AppState.configs.cameras.Count)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Thiết lập camera: chỉ số không hợp lệ", data: new { index = index, cameraCount = AppState.configs.cameras.Count });
                return;
            }
            try
            {
                AppLog.Add(LogType.Info, LogModule.UI, "Mở thiết lập Camera", data: new { cameraNo = (index + 1) });
                // sửa trên bản sao: camera đang chạy không bị ngắt khi mở cửa sổ, và Cancel không ảnh hưởng gì
                Camera banSao = CameraRepository.TaoBanSao(AppState.configs.cameras[index]);
                CameraForm form = new CameraForm();
                form.Camera = banSao;
                form.EnableEditCameraName = false;
                // set callback for camera name checking
                form.CheckCameraFunction = new CheckCameraHandler(CheckCamera);

                // show dialogs
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;

                // lưu xuống DB trước khi ngắt camera: nếu thư viện video kẹt lúc ngắt thì cấu hình vừa nhập không mất
                if (!CameraSetupService.LuuCameraThayThe(index, banSao))
                    return;
                AppLog.Add(LogType.Info, LogModule.UI, "Đã lưu cấu hình Camera", data: new { cameraNo = (index + 1) });

                Action apDung = delegate
                {
                    CameraRepository.ChepCauHinh(banSao, AppState.configs.cameras[index]);
                    // nạp lại từ DB để bộ nhớ khớp với dữ liệu đã lưu
                    CameraSetupService.LoadCameraConfigFile();
                };

                string loiCamera = null;
                if (SuaMotCamera != null)
                    ChayKhiKhoaForm(delegate { loiCamera = SuaMotCamera(index, apDung); });
                else
                    apDung();
                cameraRows[index].Info.Text = GetCameraInfo(AppState.configs.cameras[index]);
                // báo sau khi form đã được mở khóa
                if (loiCamera != null)
                    MessageBox.Show(this, "Đã lưu cấu hình nhưng không mở được Camera " + (index + 1).ToString("00") + ":\n" + loiCamera,
                        "Lỗi camera", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Thiết lập Camera lỗi", ex, new { cameraNo = (index + 1) });
                MessageBox.Show(UserError.Text(ex));
            }
        }

        private void CaiDatAnhCamera(int index)
        {
            if (index < 0 || index >= AppState.configs.cameras.Count)
                return;
            DungCameraTruocKhiSua();
            frmImageSetting frm = new frmImageSetting();
            frm.Text = "Camera " + (index + 1);
            frm.CurrentCamera = AppState.configs.cameras[index];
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
                btnSaveLane.Enabled = AccessManager.currentUser.Has("camera.manage");
                btnAddCamera.Enabled = AccessManager.currentUser.Has("camera.manage");
                // fire-and-forget có chủ đích: đọc danh mục máy chạy nền, không chặn lúc mở form
                _ = NapDanhSachMayAsync();

                HienThiDanhSachCamera();

                txtIODevice1.Text = GetIODeviceInfo(AppState.configs.ioDevices[0]);
                txtIODevice2.Text = GetIODeviceInfo(AppState.configs.ioDevices[1]);
                txtIODevice3.Text = GetIODeviceInfo(AppState.configs.ioDevices[2]);
                txtIODevice4.Text = GetIODeviceInfo(AppState.configs.ioDevices[3]);
                txtIODevice5.Text = GetIODeviceInfo(AppState.configs.ioDevices[4]);
                txtIODevice6.Text = GetIODeviceInfo(AppState.configs.ioDevices[5]);
                txtIODevice7.Text = GetIODeviceInfo(AppState.configs.ioDevices[6]);
                txtIODevice8.Text = GetIODeviceInfo(AppState.configs.ioDevices[7]);
                txtIODevice9.Text = GetIODeviceInfo(AppState.configs.ioDevices[8]);
                txtIODevice10.Text = GetIODeviceInfo(AppState.configs.ioDevices[9]);
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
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
            // hai camera không được chọn cùng một ô
            var oTrung = cameraRows.Where(r => r.O.SelectedIndex > 0).GroupBy(r => r.O.SelectedIndex).FirstOrDefault(g => g.Count() > 1);
            if (oTrung != null)
            {
                MessageBox.Show(this, string.Join(", ", oTrung.Select(r => r.Check.Text)) + " đang cùng chọn " + oTrung.First().O.Text + ".",
                    "Ô hiển thị", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MachineRecord mayChon = MayDangChon;
            bool doiMay = mayChon != null && mayChon.Id != AppState.configs.idMayTinh;
            if (doiMay && MessageBox.Show(this,
                    "Đổi máy xử lý của máy tính này sang " + mayChon.DisplayText + " (" + mayChon.CameraCount + " camera)?" + NL + NL +
                    "Cấu hình camera hiện tại được lưu cho máy " + AppState.configs.idMayTinh + " như cũ; " +
                    "sau khi khởi động lại, máy tính này chạy camera của máy " + mayChon.Id + "." + NL +
                    "Muốn chuyển camera giữa các máy, dùng mục \"Máy xử lý & gán camera\".",
                    "Đổi máy xử lý", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                ChonMay(AppState.configs.idMayTinh);
                return;
            }

            // phải ngắt trước khi đổi Enable: StopCamera dựa vào Enable để biết camera nào đang chạy
            DungCameraTruocKhiSua();

            AppState.configs.ioDevices[0].Enable = chkIODevice1.Checked;
            AppState.configs.ioDevices[1].Enable = chkIODevice2.Checked;
            AppState.configs.ioDevices[2].Enable = chkIODevice3.Checked;
            AppState.configs.ioDevices[3].Enable = chkIODevice4.Checked;
            AppState.configs.ioDevices[4].Enable = chkIODevice5.Checked;
            AppState.configs.ioDevices[5].Enable = chkIODevice6.Checked;
            AppState.configs.ioDevices[6].Enable = chkIODevice7.Checked;
            AppState.configs.ioDevices[7].Enable = chkIODevice8.Checked;
            AppState.configs.ioDevices[8].Enable = chkIODevice9.Checked;
            AppState.configs.ioDevices[9].Enable = chkIODevice10.Checked;

            for (int i = 0; i < cameraRows.Count; i++)
                AppState.configs.cameras[i].Enable = cameraRows[i].Check.Checked;

            // save (camera lưu cho máy đang chạy; đổi máy chỉ ghi connections.json, áp dụng sau khi khởi động lại)
            CameraSetupService.SaveCameraConfigFile();
            AppState.configs.SaveAppSettingFile();

            // ô hiển thị: ghi sau khi lưu camera (camera mới đã có ID)
            var oHienThi = new Dictionary<int, int?>();
            for (int i = 0; i < cameraRows.Count && i < AppState.configs.cameras.Count; i++)
                if (AppState.configs.cameras[i].ID > 0)
                    oHienThi[AppState.configs.cameras[i].ID] = cameraRows[i].O.SelectedIndex > 0 ? cameraRows[i].O.SelectedIndex - 1 : (int?)null;
            if (!CameraSetupService.LuuOHienThiCamera(oHienThi))
                MessageBox.Show(this, "Không lưu được ô hiển thị của camera.", "Ô hiển thị", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            AppState.configs.UpdateCapNhapThongTin();

            if (doiMay)
            {
                try
                {
                    if (!CameraSetupService.DoiMayXuLy(mayChon.Id))
                    {
                        // không ghi được (chưa có kết nối hoặc đang chạy đúng máy): báo thật thay vì đóng form như đã đổi
                        MessageBox.Show(this, "Chưa đổi được máy xử lý sang " + mayChon.DisplayText + ". Hãy kiểm tra kết nối CSDL rồi thử lại.", "Đổi máy xử lý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    MayXuLyMoi = mayChon.Id;
                    this.Close();
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.UI, "Đổi máy xử lý lỗi", ex);
                    MessageBox.Show(this, "Không ghi được máy xử lý mới: " + UserError.Text(ex), "Đổi máy xử lý", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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
                frm.IODeviceName = AppState.configs.ioDevices[index].Name;
                frm.DeviceID = AppState.configs.ioDevices[index].DeviceID;
                frm.IODeviceType = AppState.configs.ioDevices[index].DeviceType;
                frm.IODeviceModel = AppState.configs.ioDevices[index].DeviceModel;
                frm.CommType = (SilverSea.AccessControl.CommunicationType)AppState.configs.ioDevices[index].CommType;
                frm.ComPort = AppState.configs.ioDevices[index].ComPort;
                frm.BaudRate = AppState.configs.ioDevices[index].BaudRate;
                frm.IONormalState = AppState.configs.ioDevices[index].NormalState;
                frm.Description = AppState.configs.ioDevices[index].Description;

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    DungCameraTruocKhiSua();
                    AppState.configs.ioDevices[index].Name = frm.IODeviceName;
                    AppState.configs.ioDevices[index].DeviceID = frm.DeviceID;
                    AppState.configs.ioDevices[index].DeviceType = frm.IODeviceType;
                    AppState.configs.ioDevices[index].DeviceModel = frm.IODeviceModel;
                    AppState.configs.ioDevices[index].CommType = (int)frm.CommType;
                    AppState.configs.ioDevices[index].ComPort = frm.ComPort;
                    AppState.configs.ioDevices[index].BaudRate = frm.BaudRate;
                    AppState.configs.ioDevices[index].NormalState = frm.IONormalState;
                    AppState.configs.ioDevices[index].Description = frm.Description;

                    CameraSetupService.SaveCameraConfigFile();

                    switch (index)
                    {
                        case 0:
                            txtIODevice1.Text = GetIODeviceInfo(AppState.configs.ioDevices[index]);
                            break;
                        case 1:
                            txtIODevice2.Text = GetIODeviceInfo(AppState.configs.ioDevices[index]);
                            break;
                        case 2:
                            txtIODevice3.Text = GetIODeviceInfo(AppState.configs.ioDevices[index]);
                            break;
                        case 3:
                            txtIODevice4.Text = GetIODeviceInfo(AppState.configs.ioDevices[index]);
                            break;
                        case 4:
                            txtIODevice5.Text = GetIODeviceInfo(AppState.configs.ioDevices[index]);
                            break;
                        case 5:
                            txtIODevice6.Text = GetIODeviceInfo(AppState.configs.ioDevices[index]);
                            break;
                        case 6:
                            txtIODevice7.Text = GetIODeviceInfo(AppState.configs.ioDevices[index]);
                            break;
                        case 7:
                            txtIODevice8.Text = GetIODeviceInfo(AppState.configs.ioDevices[index]);
                            break;
                        case 8:
                            txtIODevice9.Text = GetIODeviceInfo(AppState.configs.ioDevices[index]);
                            break;
                        case 9:
                            txtIODevice10.Text = GetIODeviceInfo(AppState.configs.ioDevices[index]);
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong thietLapIODevice", ex);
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

                if (AppState.configs.ioDevices[index].DeviceType == 2)
                {
                    int comPortID = 1;
                    if (int.TryParse(AppState.configs.ioDevices[index].ComPort.Substring(3), out comPortID))
                    {
                        frmTestAdam40XX frm = new frmTestAdam40XX();
                        frm.DeviceModel = AppState.configs.ioDevices[index].DeviceModel;
                        frm.DeviceID = AppState.configs.ioDevices[index].DeviceID;
                        frm.ComPort = comPortID;
                        frm.ShowDialog();
                    }
                    else
                        MessageBox.Show(StaticPool.language != "en-US" ? "Vui lòng chọn cổng COM!" : "Please select COM PORT!", StaticPool.Information);
                }
                else if (AppState.configs.ioDevices[index].DeviceType == 0)
                {
                    if (AppState.configs.ioDevices[index].DeviceModel == "Adam6024")
                    {
                        frmTestAdam6024 frm = new frmTestAdam6024();
                        frm.IPAddress = AppState.configs.ioDevices[index].ComPort;
                        frm.Port = AppState.configs.ioDevices[index].BaudRate;
                        frm.DeviceModel = AppState.configs.ioDevices[index].DeviceModel;
                        frm.ShowDialog();
                    }
                    else
                    {
                        frmTestAdam60xx frm = new frmTestAdam60xx();
                        frm.IPAddress = AppState.configs.ioDevices[index].ComPort;
                        frm.Port = AppState.configs.ioDevices[index].BaudRate;
                        frm.DeviceModel = AppState.configs.ioDevices[index].DeviceModel;
                        frm.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong ioDevice_Setting", ex);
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
