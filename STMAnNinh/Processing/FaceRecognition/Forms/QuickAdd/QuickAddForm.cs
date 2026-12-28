using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Plates;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Forms.Employees;
using STM_AnNinh.Forms.Vehicles;
using STM_AnNinh.Integration.Api;

namespace STM_AnNinh.Forms.QuickAdd
{
    /// <summary>
    /// Thêm nhanh từ một camera: chụp khung hình hiện tại, liệt kê biển số / khuôn mặt tìm thấy,
    /// bấm vào mục nào thì mở form thêm xe / thêm người đã điền sẵn.
    /// Chức năng camera không bật thì ẩn phần đó và không gửi ảnh lên server tương ứng.
    /// </summary>
    public partial class QuickAddForm : Form
    {
        private readonly Func<string, bool> captureFrame;
        private readonly bool usePlates;
        private readonly bool useFaces;
        private readonly PlateRequestOptions plateOptions;
        private readonly List<string> captureFiles = new List<string>();
        private List<RecognizedPlate> plates = new List<RecognizedPlate>();
        private List<ExtractedFace> faces = new List<ExtractedFace>();
        private int session;

        /// <param name="captureFrame">Lưu khung hình hiện tại của camera vào đường dẫn cho trước; false nếu không chụp được.</param>
        public QuickAddForm(string cameraName, Func<string, bool> captureFrame, bool usePlates, bool useFaces, PlateRequestOptions plateOptions = null)
        {
            InitializeComponent();
            this.captureFrame = captureFrame;
            this.usePlates = usePlates;
            this.useFaces = useFaces;
            this.plateOptions = plateOptions;

            btnRecapture.Text = ReportText.T("Chụp lại", "Capture again");
            btnClose.Text = ReportText.T("Đóng", "Close");
            btnManualPlate.Text = ReportText.T("Nhập tay", "Type in");
            lblPlates.Text = ReportText.T("Biển số (bấm vào biển để thêm)", "Plates (click one to add)");
            lblFaces.Text = ReportText.T("Khuôn mặt (bấm vào ảnh để thêm)", "Faces (click one to add)");
            Text = ReportText.T("Thêm nhanh từ ", "Quick add from ") + cameraName;

            pnlPlates.Visible = usePlates;
            pnlFaces.Visible = useFaces;
            if (!useFaces)
                pnlPlates.Dock = DockStyle.Fill;
        }

        private void QuickAddForm_Shown(object sender, EventArgs e)
        {
            Capture();
        }

        private void btnRecapture_Click(object sender, EventArgs e)
        {
            Capture();
        }

        private new void Capture()
        {
            try
            {
                string folder = Path.Combine(Path.GetTempPath(), "CMS-AIS");
                Directory.CreateDirectory(folder);
                string path = Path.Combine(folder, "QuickAdd_" + DateTime.Now.ToString("HHmmss_fff") + ".jpg");
                Image image = captureFrame(path) ? ReportImages.Load(path) : null;
                if (image == null)
                {
                    MessageBox.Show(this, ReportText.T("Không chụp được hình từ camera. Kiểm tra camera rồi bấm \"Chụp lại\".",
                        "Could not capture a frame. Check the camera and capture again."), StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                captureFiles.Add(path);

                int current = ++session;
                Image old = picFrame.Image;
                picFrame.Image = image;
                old?.Dispose();
                plates = new List<RecognizedPlate>();
                faces = new List<ExtractedFace>();
                ClearList(lvPlates, ilPlates);
                ClearList(lvFaces, ilFaces);

                // hai phần chạy song song: lỗi / chậm bên này không chặn bên kia
                if (usePlates) RecognizePlates(path, current);
                if (useFaces) ExtractFaces(path, current);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Thêm nhanh: chụp hình lỗi", ex);
                MessageBox.Show(this, UserError.Text(ex), StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void RecognizePlates(string path, int current)
        {
            lblPlateStatus.Text = ReportText.T("Đang nhận dạng...", "Recognizing...");
            try
            {
                List<RecognizedPlate> found = await Task.Run(() => PlateRecognitionClient.Recognize(path, plateOptions));
                if (current != session || IsDisposed) return;
                // chỉ lấy biển đúng định dạng, cùng quy tắc với lúc camera tự nhận dạng
                plates = found.Where(p => PlateFormat.GetVehicleType(p.Plate) != "").ToList();
                for (int i = 0; i < plates.Count; i++)
                {
                    using (Bitmap crop = Crop(plates[i].PlateRect))
                        AddItem(lvPlates, ilPlates, crop, plates[i].Plate);
                }
                int skipped = found.Count - plates.Count;
                if (skipped > 0)
                    lblPlateStatus.Text = ReportText.T("Đã bỏ qua " + skipped + " biển sai định dạng.", "Skipped " + skipped + " plate(s) with an invalid format.");
                else
                    lblPlateStatus.Text = plates.Count == 0 ? ReportText.T("Không thấy biển số.", "No plate found.") : "";
                picFrame.Invalidate();
            }
            catch (Exception ex)
            {
                if (current != session || IsDisposed) return;
                AppLog.Add(LogType.Error, LogModule.UI, "Thêm nhanh: nhận dạng biển số lỗi", ex);
                lblPlateStatus.Text = UserError.Text(ex);
            }
        }

        private async void ExtractFaces(string path, int current)
        {
            lblFaceStatus.Text = ReportText.T("Đang tìm khuôn mặt...", "Looking for faces...");
            try
            {
                List<ExtractedFace> found = await Task.Run(() => FaceExtractionClient.Extract(path, "NV_"));
                if (current != session || IsDisposed) return;
                faces = found;
                for (int i = 0; i < faces.Count; i++)
                {
                    using (Image crop = Image.FromStream(new MemoryStream(File.ReadAllBytes(faces[i].CropFile))))
                        AddItem(lvFaces, ilFaces, crop, (i + 1).ToString());
                }
                lblFaceStatus.Text = faces.Count == 0 ? ReportText.T("Không thấy khuôn mặt đủ rõ để đăng ký.", "No face clear enough to register.") : "";
                picFrame.Invalidate();
            }
            catch (Exception ex)
            {
                if (current != session || IsDisposed) return;
                AppLog.Add(LogType.Error, LogModule.UI, "Thêm nhanh: cắt khuôn mặt lỗi", ex);
                lblFaceStatus.Text = UserError.Text(ex);
            }
        }

        /// <summary>Cắt một vùng (nới thêm viền) từ khung hình đang hiện; vùng không hợp lệ thì trả cả ảnh.</summary>
        private Bitmap Crop(Rectangle rect)
        {
            var frame = (Bitmap)picFrame.Image;
            rect.Inflate(rect.Width / 8, rect.Height / 8);
            rect.Intersect(new Rectangle(Point.Empty, frame.Size));
            if (rect.Width <= 0 || rect.Height <= 0)
                return new Bitmap(frame);
            return frame.Clone(rect, frame.PixelFormat);
        }

        private static void AddItem(ListView list, ImageList images, Image picture, string text)
        {
            // ImageList ép ảnh về đúng cỡ nên vẽ vào khung trước để giữ tỉ lệ
            Size size = images.ImageSize;
            using (var thumb = new Bitmap(size.Width, size.Height))
            {
                using (Graphics g = Graphics.FromImage(thumb))
                {
                    float scale = Math.Min((float)size.Width / picture.Width, (float)size.Height / picture.Height);
                    float w = picture.Width * scale, h = picture.Height * scale;
                    g.DrawImage(picture, (size.Width - w) / 2, (size.Height - h) / 2, w, h);
                }
                images.Images.Add(thumb);
                IntPtr handle = images.Handle;   // chép ảnh vào ImageList ngay, trước khi ảnh tạm bị hủy
            }
            list.Items.Add(text, images.Images.Count - 1);
        }

        private static void ClearList(ListView list, ImageList images)
        {
            list.Items.Clear();
            images.Images.Clear();
        }

        private void lvPlates_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && lvPlates.GetItemAt(e.X, e.Y) != null)
                AddSelectedPlate();
        }

        private void lvPlates_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.Handled = e.SuppressKeyPress = true;
            AddSelectedPlate();
        }

        private void AddSelectedPlate()
        {
            if (lvPlates.SelectedIndices.Count == 0) return;
            int i = lvPlates.SelectedIndices[0];
            if (i >= plates.Count) return;
            picFrame.Invalidate();
            RecognizedPlate p = plates[i];
            using (Bitmap crop = Crop(p.PlateRect))
                VehicleRegistration.Register(this, p.Plate, p.VehicleTypeName, p.VehicleColorName, true, crop);
        }

        private void btnManualPlate_Click(object sender, EventArgs e)
        {
            VehicleRegistration.Register(this, "", "", "", true);
        }

        private void lvFaces_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && lvFaces.GetItemAt(e.X, e.Y) != null)
                AddSelectedFace();
        }

        private void lvFaces_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.Handled = e.SuppressKeyPress = true;
            AddSelectedFace();
        }

        private void AddSelectedFace()
        {
            if (lvFaces.SelectedIndices.Count == 0) return;
            int i = lvFaces.SelectedIndices[0];
            if (i >= faces.Count) return;
            picFrame.Invalidate();
            PersonRegistration.Register(this, faces[i].File);
        }

        /// <summary>Khung biển số (xanh lá) và khuôn mặt (xanh dương) trên ảnh; mục đang chọn màu vàng.</summary>
        private void picFrame_ImagePainted(object sender, PaintEventArgs e)
        {
            if (picFrame.Image == null) return;
            RectangleF bounds = picFrame.ImageBounds;
            float scale = bounds.Width / picFrame.Image.Width;
            float ox = bounds.X;
            float oy = bounds.Y;

            Action<Rectangle, Color> draw = (r, color) =>
            {
                if (r.Width <= 0 || r.Height <= 0) return;
                using (var pen = new Pen(color, 2))
                    e.Graphics.DrawRectangle(pen, ox + r.X * scale, oy + r.Y * scale, r.Width * scale, r.Height * scale);
            };
            for (int i = 0; i < plates.Count; i++)
                draw(plates[i].PlateRect, IsSelected(lvPlates, i) ? Color.Yellow : Color.Lime);
            for (int i = 0; i < faces.Count; i++)
                draw(faces[i].FaceRect, IsSelected(lvFaces, i) ? Color.Yellow : Color.DeepSkyBlue);
        }

        // SelectedIndices.Contains ném lỗi khi danh sách chưa có mục đó; lỗi trong lúc vẽ làm hỏng cả khung ảnh
        private static bool IsSelected(ListView list, int i)
        {
            return i < list.Items.Count && list.Items[i].Selected;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            session++;
            picFrame.Image?.Dispose();
            picFrame.Image = null;
            foreach (string file in captureFiles)
            {
                try { File.Delete(file); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
            base.OnFormClosed(e);
        }
    }
}
