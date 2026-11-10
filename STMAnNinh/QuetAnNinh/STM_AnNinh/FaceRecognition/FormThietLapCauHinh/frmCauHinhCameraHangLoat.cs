using Newtonsoft.Json;
using SilverSea.Video.Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STM_AnNinh.FormThietLapCauHinh
{
    public partial class frmCauHinhCameraHangLoat : Form
    {
        public frmCauHinhCameraHangLoat()
        {
            InitializeComponent();
        }

        private void timerDateTime_Tick(object sender, EventArgs e)
        {
            tsDatetime.Text = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
        }

        private void frmCauHinhCameraHangLoat_Load(object sender, EventArgs e)
        {
            //Hiển thị danh sách camera từ Cms-ais
            HienThiDS();
            HienThiDSAI();
        }
        List<tblCamera> camBSs = new List<tblCamera>();
        //Lấy danh sách cam toàn cảnh
        List<tblCamera> camToanCanhs = new List<tblCamera>();
        //Danh sách camera KM từ bảng DB AI
        List<tblCamera> camKMs = new List<tblCamera>();
        //Danh sách camera DD từ bảng DB AI
        List<tblCamera> camDDs = new List<tblCamera>();
        /// <summary>
        /// Danh sách camera AI cũ, ID tương ứng trên tblCamera
        /// </summary>
        List<tblCamera> cameras = new List<tblCamera>();
        /// <summary>
        /// Danh sách camera từ View100
        /// </summary>
        List<tblCamera> camerasView100 = new List<tblCamera>();
        private void HienThiDS()
        {
            try
            {
                dataGridViewAll.Rows.Clear();
                string tenCam = txtTenCamTimKiem.Text.Trim();
                string sql = "select * from tblCamera";
                if (tenCam.Length > 0 && tenCam.Length < 50)
                {
                    sql += $" Where Name like N'%{tenCam}%'";
                }
                //Danh sách toàn bộ camera
                DataTable dt = MainForm.configs.databaseConnection_Cam.GetTable(sql);
                int stt = 1;
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dtr in dt.Rows)
                    {
                        int id = Convert.ToInt32(dtr["ID"].ToString());
                        string ten = dtr["Name"].ToString();
                        string diaChiIP = dtr["HttpURL"].ToString();
                        string chungLoai = dtr["CameraType"].ToString();
                        string streamType = dtr["StreamType"].ToString();
                        string ProtocolType = dtr["ProtocolType"].ToString();
                        string kinhDo = dtr["Longitude"].ToString();
                        string viDo = dtr["Latitude"].ToString();

                        dataGridViewAll.Rows.Add(stt, ten, diaChiIP, chungLoai, streamType, ProtocolType, id);

                        stt++;
                        
                        //Cam
                        tblCamera camera = new tblCamera();
                        camera.VideoSource = Configuration.View100Server_Cam;
                        camera.CameraType = "View100Server";
                        camera.Name = ten;
                        camera.TextOverlay = ten;
                        camera.Chanel = id;
                        camera.Login = Configuration.UserNameVMS;
                        camera.Password = Configuration.PasswordVMS;
                        camera.LaneDirection = 0;
                        camera.LaneID = 1;
                        camera.GateID = MainForm.configs.idMayTinh;
                        camera.StreamType = "h264";
                        camera.StreamType2 = "h264";
                        camera.ProtocolType = "rtsp";
                        camera.UsingPlugins = 3;
                        HieuUngAI hieuUngAI = new HieuUngAI();
                        hieuUngAI.kinhDo = kinhDo;
                        hieuUngAI.viDo = viDo;

                        camera.GPS = JsonConvert.SerializeObject(hieuUngAI);
                        camera.SyncID = StaticPool.GetSyncID();
                        camerasView100.Add(camera);
                    }

                    dt.Dispose();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }
        private void HienThiDSAI()
        {
            try
            {
                dataGridViewBS.Rows.Clear();
                dataGridViewTC.Rows.Clear();
                dataGridViewKM.Rows.Clear();
                dataGridViewDD.Rows.Clear();
                camBSs.Clear();
                camToanCanhs.Clear();
                camKMs.Clear();
                camDDs.Clear();
                TblCameraBusiness cameraBusiness = new TblCameraBusiness();
                cameras = cameraBusiness.GetListAll().ToList();

                int stt = 1;
                //Danh sách camera BS từ bảng DB AI
                stt = 1;
                for (int i = 0; i < cameras.Count; i++)
                {
                    string gps = "";
                    HieuUngAI hieuUngAI = new HieuUngAI();
                    if (!string.IsNullOrEmpty(cameras[i].GPS))
                    {
                        hieuUngAI = JsonConvert.DeserializeObject<HieuUngAI>(cameras[i].GPS);
                        if (hieuUngAI == null)
                            hieuUngAI = new HieuUngAI();
                        if (hieuUngAI.isNDBienSo)
                        {
                            camBSs.Add(cameras[i]);
                        }
                    }
                }
                if (camBSs.Count > 0)
                {
                    foreach (var item in camBSs)
                    {
                        int id = item.ID;
                        string ten = item.Name;
                        int kenh = item.Chanel ?? 0;
                        int idMay = item.GateID ?? 0;
                        string syncID = "";
                        if (!string.IsNullOrEmpty(item.SyncID))
                        {
                            syncID = item.SyncID;
                        }
                        else syncID = StaticPool.GetSyncID();
                        dataGridViewBS.Rows.Add(stt, ten, kenh, idMay, id, syncID);

                        stt++;
                    }
                }

                for (int i = 0; i < cameras.Count; i++)
                {
                    string gps = "";
                    HieuUngAI hieuUngAI = new HieuUngAI();
                    if (!string.IsNullOrEmpty(cameras[i].GPS))
                    {
                        hieuUngAI = JsonConvert.DeserializeObject<HieuUngAI>(cameras[i].GPS);
                        if (hieuUngAI == null)
                            hieuUngAI = new HieuUngAI();
                        if (!hieuUngAI.isNDBienSo && !hieuUngAI.isNDKhuonMat && !hieuUngAI.isDamDong)
                        {
                            camToanCanhs.Add(cameras[i]);
                        }
                    }
                }
                stt = 1;
                if (camToanCanhs.Count > 0)
                {
                    foreach (var item in camToanCanhs)
                    {
                        int id = item.ID;
                        string ten = item.Name;
                        int kenh = item.Chanel ?? 0;
                        int idMay = item.GateID ?? 0;
                        string syncID = "";
                        if (!string.IsNullOrEmpty(item.SyncID))
                        {
                            syncID = item.SyncID;
                        }
                        else syncID = StaticPool.GetSyncID();
                        dataGridViewTC.Rows.Add(stt, ten, kenh, idMay, id, syncID);

                        stt++;
                    }
                }

                for (int i = 0; i < cameras.Count; i++)
                {
                    string gps = "";
                    HieuUngAI hieuUngAI = new HieuUngAI();
                    if (!string.IsNullOrEmpty(cameras[i].GPS))
                    {
                        hieuUngAI = JsonConvert.DeserializeObject<HieuUngAI>(cameras[i].GPS);
                        if (hieuUngAI == null)
                            hieuUngAI = new HieuUngAI();
                        if (hieuUngAI.isNDKhuonMat)
                        {
                            camKMs.Add(cameras[i]);
                        }
                    }
                }
                if (camKMs.Count > 0)
                {
                    stt = 1;
                    foreach (var item in camKMs)
                    {
                        int id = item.ID;
                        string ten = item.Name;
                        int kenh = item.Chanel ?? 0;
                        int idMay = item.GateID ?? 0;
                        string syncID = "";
                        if (!string.IsNullOrEmpty(item.SyncID))
                        {
                            syncID = item.SyncID;
                        }
                        else syncID = StaticPool.GetSyncID();
                        dataGridViewKM.Rows.Add(stt, ten, kenh, idMay, id, syncID);

                        stt++;
                    }
                }

                for (int i = 0; i < cameras.Count; i++)
                {
                    string gps = "";
                    HieuUngAI hieuUngAI = new HieuUngAI();
                    if (!string.IsNullOrEmpty(cameras[i].GPS))
                    {
                        hieuUngAI = JsonConvert.DeserializeObject<HieuUngAI>(cameras[i].GPS);
                        if (hieuUngAI == null)
                            hieuUngAI = new HieuUngAI();
                        if (hieuUngAI.isDamDong)
                        {
                            camDDs.Add(cameras[i]);
                        }
                    }
                }
                if (camDDs.Count > 0)
                {
                    stt = 1;
                    foreach (var item in camDDs)
                    {
                        int id = item.ID;
                        string ten = item.Name;
                        int kenh = item.Chanel ?? 0;
                        int idMay = item.GateID ?? 0;
                        string syncID = "";
                        if (!string.IsNullOrEmpty(item.SyncID))
                        {
                            syncID = item.SyncID;
                        }
                        else syncID = StaticPool.GetSyncID();
                        dataGridViewDD.Rows.Add(stt, ten, kenh, idMay, id, syncID);

                        stt++;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            HienThiDS();
        }

        #region Menu
        private void miDoiMatKhau_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                SilverSeaMessageBox.Show(StaticPool.language != "en-US" ? "Đã đổi mật khẩu thành công." : "Password changed successfully.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Information);
                Configuration.logger.Information("Change Password");
            }
        }

        private void miDangNhap_Click(object sender, EventArgs e)
        {

        }

        private void miDangXuat_Click(object sender, EventArgs e)
        {

        }

        private void miThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void miGioiThieu_Click(object sender, EventArgs e)
        {
            frmAbout2 frm = new frmAbout2();
            frm.ShowDialog();
        }
        #endregion

        private void CopyProperties<T>(T source, T target)
        {
            if (source == null || target == null)
                throw new ArgumentNullException("Source or target cannot be null");

            foreach (var property in typeof(T).GetProperties())
            {
                if (property.CanRead && property.CanWrite)
                {
                    var value = property.GetValue(source);
                    property.SetValue(target, value);
                }
            }
        }

        private void btnChonCamBS_Click(object sender, EventArgs e)
        {
            //Số lượng license
            int license = 18;
            if (dataGridViewBS.RowCount >= license)
            {
                MessageBox.Show("Đã vượt quá số lượng license");
                return;
            }
            //lấy id cam đang chọn
            int chanel = 0;
            try
            {
                int.TryParse("" + dataGridViewAll.CurrentRow.Cells["colID"].Value, out chanel);
               
                if (chanel > 0)
                {
                    tblCamera tblC = camerasView100.FirstOrDefault(d => d.Chanel == chanel);

                    if (tblC != null)
                    {
                        tblCamera tbl = new tblCamera();
                        CopyProperties(tblC, tbl);
                        //Kiểm tra trong danh sách đã tồn tại cam đó chưa
                        var exist = camBSs.Any(d => d.Chanel == chanel);
                        if (!exist)
                        {
                            HieuUngAI hieuUngAI = new HieuUngAI();
                            
                            if (!string.IsNullOrEmpty(tbl.GPS))
                            {
                                hieuUngAI = JsonConvert.DeserializeObject<HieuUngAI>(tbl.GPS);
                                if (hieuUngAI == null)
                                {
                                    hieuUngAI = new HieuUngAI();
                                }
                            }
                            hieuUngAI.isNDBienSo = true;
                            hieuUngAI.timerBienSo = 300;
                            tbl.GPS = JsonConvert.SerializeObject(hieuUngAI);
                            tbl.CaptureMode = 2; //1- chuyển động, 2 - timer

                            camBSs.Add(tbl);

                            int id = tbl.ID;
                            string ten = tbl.Name;
                            int kenh = tbl.Chanel ?? 0;
                            int idMay = tbl.GateID ?? 0;
                            string syncID = tbl.SyncID;
                            dataGridViewBS.Rows.Add(dataGridViewBS.RowCount + 1, ten, kenh, idMay, id, syncID);
                        }
                    }
                }
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnChonCamTC_Click(object sender, EventArgs e)
        {
            //lấy id cam đang chọn
            int chanel = 0;
            try
            {
                int.TryParse("" + dataGridViewAll.CurrentRow.Cells["colID"].Value, out chanel);
               
                if (chanel > 0)
                {
                    tblCamera tblC = camerasView100.FirstOrDefault(d => d.Chanel == chanel);
                    
                    if (tblC != null)
                    {
                        tblCamera tbl = new tblCamera();
                        CopyProperties(tblC, tbl);
                        //Kiểm tra trong danh sách đã tồn tại cam đó chưa
                        var exist = camToanCanhs.Any(d => d.Chanel == chanel);
                        if (!exist)
                        {
                            camToanCanhs.Add(tbl);

                            int id = tbl.ID;
                            string ten = tbl.Name;
                            int kenh = tbl.Chanel ?? 0;
                            int idMay = tbl.GateID ?? 0;
                            string syncID = tbl.SyncID;
                            dataGridViewTC.Rows.Add(dataGridViewTC.RowCount + 1, ten, kenh, idMay, id, syncID);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnChonCamKM_Click(object sender, EventArgs e)
        {
            //Số lượng license
            int license = 4;
            if (dataGridViewBS.RowCount >= license)
            {
                MessageBox.Show("Đã vượt quá số lượng license");
                return;
            }
            //lấy id cam đang chọn
            int chanel = 0;
            try
            {
                int.TryParse("" + dataGridViewAll.CurrentRow.Cells["colID"].Value, out chanel);
               
                if (chanel > 0)
                {
                    tblCamera tblC = camerasView100.FirstOrDefault(d => d.Chanel == chanel);

                    if (tblC != null)
                    {
                        tblCamera tbl = new tblCamera();
                        CopyProperties(tblC, tbl);
                        //Kiểm tra trong danh sách đã tồn tại cam đó chưa
                        var exist = camKMs.Any(d => d.Chanel == chanel);
                        if (!exist)
                        {
                            HieuUngAI hieuUngAI = new HieuUngAI();

                            if (!string.IsNullOrEmpty(tbl.GPS))
                            {
                                hieuUngAI = JsonConvert.DeserializeObject<HieuUngAI>(tbl.GPS);
                                if (hieuUngAI == null)
                                {
                                    hieuUngAI = new HieuUngAI();
                                }
                            }
                            hieuUngAI.isNDKhuonMat = true;
                            hieuUngAI.isNDBienSo = false;
                            hieuUngAI.isDamDong = false;
                            hieuUngAI.timerKhuonMat = 500;
                            tbl.GPS = JsonConvert.SerializeObject(hieuUngAI);
                            tbl.CaptureMode = 2; //1- chuyển động, 2 - timer

                            tbl.GateID = 3;
                            camKMs.Add(tbl);

                            int id = tbl.ID;
                            string ten = tbl.Name;
                            int kenh = tbl.Chanel ?? 0;
                            int idMay = tbl.GateID ?? 0;
                            string syncID = tbl.SyncID;
                            dataGridViewKM.Rows.Add(dataGridViewKM.RowCount + 1, ten, kenh, idMay, id, syncID);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnChonCamDD_Click(object sender, EventArgs e)
        {
            //Số lượng license
            int license = 6;
            if (dataGridViewBS.RowCount >= license)
            {
                MessageBox.Show("Đã vượt quá số lượng license");
                return;
            }
            //lấy id cam đang chọn
            int chanel = 0;
            try
            {
                int.TryParse("" + dataGridViewAll.CurrentRow.Cells["colID"].Value, out chanel);
               
                if (chanel > 0)
                {
                    tblCamera tblC = camerasView100.FirstOrDefault(d => d.Chanel == chanel);

                    if (tblC != null)
                    {
                        tblCamera tbl = new tblCamera();
                        CopyProperties(tblC, tbl);
                        //Kiểm tra trong danh sách đã tồn tại cam đó chưa
                        var exist = camDDs.Any(d => d.Chanel == chanel);
                        if (!exist)
                        {
                            HieuUngAI hieuUngAI = new HieuUngAI();

                            if (!string.IsNullOrEmpty(tbl.GPS))
                            {
                                hieuUngAI = JsonConvert.DeserializeObject<HieuUngAI>(tbl.GPS);
                                if (hieuUngAI == null)
                                {
                                    hieuUngAI = new HieuUngAI();
                                }
                            }
                            hieuUngAI.isDamDong = true;
                            hieuUngAI.timerDamDong = 1000;
                            hieuUngAI.isNDBienSo = false;
                            hieuUngAI.isNDKhuonMat = false;
                            tbl.GPS = JsonConvert.SerializeObject(hieuUngAI);
                            tbl.CaptureMode = 2; //1- chuyển động, 2 - timer

                            tbl.GateID = 4;
                            camDDs.Add(tbl);

                            int id = tbl.ID;
                            string ten = tbl.Name;
                            int kenh = tbl.Chanel ?? 0;
                            int idMay = tbl.GateID ?? 0;
                            string syncID = tbl.SyncID;

                            dataGridViewDD.Rows.Add(dataGridViewDD.RowCount + 1, ten, kenh, idMay, id, syncID);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void dataGridViewBS_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 6 && e.RowIndex >= 0)
            {
                int id = 0;
                int.TryParse(dataGridViewBS.CurrentRow.Cells[4].Value + "", out id);
                string syncID = dataGridViewBS.CurrentRow.Cells[5].Value + "";
                tblCamera tbl = null;
                if (id > 0)
                {
                    tbl = camBSs.FirstOrDefault(d => d.ID == id);
                }
                else if (!string.IsNullOrEmpty(syncID))
                {
                    tbl = camBSs.FirstOrDefault(d => d.SyncID == syncID);
                }
                if (tbl != null)
                {
                    frmImageSetting2 frm = new frmImageSetting2(tbl);
                    frm.ShowDialog();
                }
            }
            else if (e.ColumnIndex == 7 && e.RowIndex >= 0)
            {
                int id = 0;
                int.TryParse(dataGridViewBS.CurrentRow.Cells[4].Value + "", out id);
                string syncID = dataGridViewBS.CurrentRow.Cells[5].Value + "";
                Console.WriteLine(syncID);
                if ((id > 0 || !string.IsNullOrEmpty(syncID)) && MessageBox.Show("Bạn có muốn xóa thông tin camera này?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    tblCamera tbl = null;
                    if (id > 0)
                        tbl = camBSs.FirstOrDefault(d => d.ID == id);
                    else if (!string.IsNullOrEmpty(syncID))
                    {
                        tbl = camBSs.FirstOrDefault(d => d.SyncID == syncID);
                    }
                    if (tbl != null)
                    {
                        dataGridViewBS.Rows.RemoveAt(e.RowIndex);
                        dataGridViewBS.Refresh();
                        camBSs.Remove(tbl);

                        //Đánh lại số TT
                        UpdateSTT(dataGridViewBS);
                    }
                }
            }
        }
        private void UpdateSTT(DataGridView dataGridView)
        {
            for (int i = 0; i < dataGridView.Rows.Count; i++)
            {
                dataGridView.Rows[i].Cells[0].Value = i + 1;
            }
        }
        private void dataGridViewTC_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 6 && e.RowIndex >= 0)
            {
                int id = 0;
                int.TryParse(dataGridViewTC.CurrentRow.Cells[4].Value + "", out id);
                string syncID = dataGridViewTC.CurrentRow.Cells[5].Value + "";
                tblCamera tbl = null;
                if (id > 0)
                {
                    tbl = camToanCanhs.FirstOrDefault(d => d.ID == id);
                }
                else if (!string.IsNullOrEmpty(syncID))
                {
                    tbl = camToanCanhs.FirstOrDefault(d => d.SyncID == syncID);
                }
                if (tbl != null)
                {
                    frmImageSetting2 frm = new frmImageSetting2(tbl);
                    frm.IsCamToanCanh = true;
                    frm.ShowDialog();
                }
            }
            else if (e.ColumnIndex == 7 && e.RowIndex >= 0)
            {
                int id = 0;
                int.TryParse(dataGridViewTC.CurrentRow.Cells[4].Value + "", out id);
                string syncID = dataGridViewTC.CurrentRow.Cells[5].Value + "";
                if ((id > 0 || !string.IsNullOrEmpty(syncID)) && MessageBox.Show("Bạn có muốn xóa thông tin camera này?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    tblCamera tbl = null;
                    if (id > 0)
                        tbl = camToanCanhs.FirstOrDefault(d => d.ID == id);
                    else if (!string.IsNullOrEmpty(syncID))
                    {
                        tbl = camToanCanhs.FirstOrDefault(d => d.SyncID == syncID);
                    }
                    if (tbl != null)
                    {
                        
                        dataGridViewTC.Rows.RemoveAt(e.RowIndex);
                        dataGridViewTC.Refresh();
                        camToanCanhs.Remove(tbl);

                        UpdateSTT(dataGridViewTC);
                    }
                }
            }
        }

        private void dataGridViewKM_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 6 && e.RowIndex >= 0)
            {
                int id = 0;
                int.TryParse(dataGridViewKM.CurrentRow.Cells[4].Value + "", out id);
                string syncID = dataGridViewKM.CurrentRow.Cells[5].Value + "";
                tblCamera tbl = null;
                if (id > 0)
                {
                    tbl = camKMs.FirstOrDefault(d => d.ID == id);
                }
                else if (!string.IsNullOrEmpty(syncID))
                {
                    tbl = camKMs.FirstOrDefault(d => d.SyncID == syncID);
                }
                if (tbl != null)
                {
                    frmImageSetting2 frm = new frmImageSetting2(tbl);
                    frm.ShowDialog();
                }
            }
            else if (e.ColumnIndex == 7 && e.RowIndex >= 0)
            {
                int id = 0;
                int.TryParse(dataGridViewKM.CurrentRow.Cells[4].Value + "", out id);
                string syncID = dataGridViewKM.CurrentRow.Cells[5].Value + "";
                if ((id > 0 || !string.IsNullOrEmpty(syncID)) && MessageBox.Show("Bạn có muốn xóa thông tin camera này?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    tblCamera tbl = null;
                    if (id > 0)
                        tbl = camKMs.FirstOrDefault(d => d.ID == id);
                    else if (!string.IsNullOrEmpty(syncID))
                    {
                        tbl = camKMs.FirstOrDefault(d => d.SyncID == syncID);
                    }
                    if (tbl != null)
                    {
                        dataGridViewKM.Rows.RemoveAt(e.RowIndex);
                        dataGridViewKM.Refresh();
                        camKMs.Remove(tbl);
                        UpdateSTT(dataGridViewKM);
                    }
                }
            }
        }

        private void dataGridViewDD_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 6 && e.RowIndex >= 0)
            {
                int id = 0;
                int.TryParse(dataGridViewDD.CurrentRow.Cells[4].Value + "", out id);
                string syncID = dataGridViewDD.CurrentRow.Cells[5].Value + "";
                tblCamera tbl = null;
                if (id > 0)
                {
                    tbl = camDDs.FirstOrDefault(d => d.ID == id);
                }
                else if (!string.IsNullOrEmpty(syncID))
                {
                    tbl = camDDs.FirstOrDefault(d => d.SyncID == syncID);
                }
                if (tbl != null)
                {
                    frmImageSetting2 frm = new frmImageSetting2(tbl);
                    frm.ShowDialog();
                }
            }
            else if (e.ColumnIndex == 7 && e.RowIndex >= 0)
            {
                int id = 0;
                int.TryParse(dataGridViewDD.CurrentRow.Cells[4].Value + "", out id);
                string syncID = dataGridViewDD.CurrentRow.Cells[5].Value + "";
                if ((id > 0 || !string.IsNullOrEmpty(syncID)) && MessageBox.Show("Bạn có muốn xóa thông tin camera này?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    tblCamera tbl = null;
                    if (id > 0)
                        tbl = camDDs.FirstOrDefault(d => d.ID == id);
                    else if (!string.IsNullOrEmpty(syncID))
                    {
                        tbl = camDDs.FirstOrDefault(d => d.SyncID == syncID);
                    }
                    if (tbl != null)
                    {
                        dataGridViewDD.Rows.RemoveAt(e.RowIndex);
                        dataGridViewDD.Refresh();
                        camDDs.Remove(tbl);
                        UpdateSTT(dataGridViewDD);
                    }
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                List<tblCamera> camerasNew = new List<tblCamera>();
                camerasNew.AddRange(camDDs);
                camerasNew.AddRange(camBSs);
                camerasNew.AddRange(camKMs);
                camerasNew.AddRange(camToanCanhs);

                //Lấy danh sách cam cũ so với danh sách cam mới
                //1. Danh sách cam mới có ID không nằm trong list cũ =>>> Add vào
                var newCamerasOnly = camerasNew.Where(newCam => !cameras.Any(oldCam => oldCam.ID == newCam.ID)).ToList();
                //2. Danh sách cam cũ có ID không nằm trong list mới =>>> Xóa đi
                var oldCamerasOnly = cameras.Where(oldCam => !camerasNew.Any(newCam => newCam.ID == oldCam.ID)).ToList();
                //3. Danh sách cam nằm trong cả list cũ và list mới =>>> Update
                var commonCameras = camerasNew.Where(newCam => cameras.Any(oldCam => oldCam.ID == newCam.ID)).ToList();

                TblCameraBusiness cameraBusiness = new TblCameraBusiness();
                if (newCamerasOnly != null && newCamerasOnly.Count > 0)
                {
                    for (int i = 0; i < newCamerasOnly.Count; i++)
                    {
                        newCamerasOnly[i].SyncID = StaticPool.GetSyncID();
                        cameraBusiness.Add(newCamerasOnly[i]);
                    }
                }
                if (oldCamerasOnly != null && oldCamerasOnly.Count > 0)
                {
                    for (int i = 0; i < oldCamerasOnly.Count; i++)
                    {
                        cameraBusiness.DeleteByID(oldCamerasOnly[i].ID);
                    }
                }
                if (commonCameras != null && commonCameras.Count > 0)
                {
                    for (int i = 0; i < commonCameras.Count; i++)
                    {
                        cameraBusiness.Update(commonCameras[i]);
                    }
                }

                HienThiDSAI();
                MessageBox.Show("Lưu thông tin cấu hình thành công", "Thông báo");
                //MainForm.configs.UpdateCapNhapThongTinCamera();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }
    }
}
