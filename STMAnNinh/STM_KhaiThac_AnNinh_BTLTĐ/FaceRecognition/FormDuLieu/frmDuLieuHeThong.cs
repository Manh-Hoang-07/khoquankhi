
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmDuLieuHeThong : Form
    {
        List<SuaTenThongTin> listSuaPhongBan = new List<SuaTenThongTin>();
        List<SuaTenThongTin> listSuaChucVu = new List<SuaTenThongTin>();
        List<SuaTenThongTin> listSuaNhom = new List<SuaTenThongTin>();
        public bool isCoThayDoi = false;

        public frmDuLieuHeThong()
        {
            InitializeComponent();

            lblTieuDe.BackColor = StaticPool.SilverSeaColors.Color_PanelTop;

        }
        #region FOr customize form

        bool isTopPanelDragged = false;
        bool isLeftPanelDragged = false;
        bool isRightPanelDragged = false;
        bool isBottomPanelDragged = false;
        bool isTopBorderPanelDragged = false;
        bool isWindowMaximized = false;
        Point offset;
        Size _normalWindowSize;
        Point _normalWindowLocation = Point.Empty;


        private void TopPanel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isTopPanelDragged = true;
                Point pointStartPosition = this.PointToScreen(new Point(e.X, e.Y));
                offset = new Point();
                offset.X = this.Location.X - pointStartPosition.X;
                offset.Y = this.Location.Y - pointStartPosition.Y;
            }
            else
            {
                isTopPanelDragged = false;
            }
            if (e.Clicks == 2)
            {
                isTopPanelDragged = false;
                _MaxButton_Click(sender, e);
            }
        }

        private void TopPanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (isTopPanelDragged)
            {
                Point newPoint = lblTieuDe.PointToScreen(new Point(e.X, e.Y));
                newPoint.Offset(offset);
                this.Location = newPoint;

                if (this.Location.X > 2 || this.Location.Y > 2)
                {
                    if (this.WindowState == FormWindowState.Maximized)
                    {
                        this.Location = _normalWindowLocation;
                        this.Size = _normalWindowSize;
                        //_MaxButton.CFormState = MinMaxButton.CustomFormState.Normal;
                        isWindowMaximized = false;
                    }
                }
            }
        }

        private void TopPanel_MouseUp(object sender, MouseEventArgs e)
        {
            isTopPanelDragged = false;
            if (this.Location.Y <= 5)
            {
                if (!isWindowMaximized)
                {
                    _normalWindowSize = this.Size;
                    _normalWindowLocation = this.Location;

                    Rectangle rect = Screen.PrimaryScreen.WorkingArea;
                    this.Location = new Point(0, 0);
                    this.Size = new System.Drawing.Size(rect.Width, rect.Height);
                    //_MaxButton.CFormState = MinMaxButton.CustomFormState.Maximize;
                    isWindowMaximized = true;
                }
            }
        }


        private void _CloseButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _MaxButton_Click(object sender, EventArgs e)
        {
            if (isWindowMaximized)
            {
                this.Location = _normalWindowLocation;
                this.Size = _normalWindowSize;
                //_MaxButton.CFormState = MinMaxButton.CustomFormState.Normal;
                isWindowMaximized = false;
            }
            else
            {
                _normalWindowSize = this.Size;
                _normalWindowLocation = this.Location;

                Rectangle rect = Screen.PrimaryScreen.WorkingArea;
                this.Location = new Point(0, 0);
                this.Size = new System.Drawing.Size(rect.Width, rect.Height);
                //_MaxButton.CFormState = MinMaxButton.CustomFormState.Maximize;
                isWindowMaximized = true;
            }
        }

        private void _MinButton_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        #endregion

        private void frmDuLieuHeThong_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < MainForm.configs.dsPhongBan.Count; i++)
            {
                listPhongBan.Items.Add(MainForm.configs.dsPhongBan[i]);
            }

            for (int i = 0; i < MainForm.configs.dsChucVu.Count; i++)
            {
                listChucVu.Items.Add(MainForm.configs.dsChucVu[i]);
            }
            for (int i = 0; i < MainForm.configs.dsNhom.Count; i++)
            {
                listNhom.Items.Add(MainForm.configs.dsNhom[i]);
            }
            for (int i = 0; i < MainForm.configs.dsDiaDiem.Count; i++)
            {
                listDiaDiem.Items.Add(MainForm.configs.dsDiaDiem[i]);
            }

            #region load lịch mở cửa
            string command = "select * from tblLichMoCua where ID >= 0 order by id";
            DataTable dt = MainForm.configs.GetTable(command);
            if (dt != null && dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dtr = dt.Rows[i];
                    string trangThai = "";
                    if (Convert.ToBoolean(dtr["IsActive"].ToString()))
                    {
                        trangThai = StaticPool.language != "en-US" ? "Kích hoạt" : "Actived";
                    }
                    dataGridViewLichMoCua.Rows.Add(i + 1, dtr["ID"].ToString(), dtr["TenLich"].ToString(), trangThai);
                }
            }
            #endregion

            tabControl1.TabPages.RemoveAt(3);
            tabControl1.TabPages.RemoveAt(3);
            tabControl1.TabPages.RemoveAt(3);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            MainForm.configs.dsPhongBan = listPhongBan.Items.Cast<String>().ToList();
            MainForm.configs.dsChucVu = listChucVu.Items.Cast<String>().ToList();
            MainForm.configs.dsNhom = listNhom.Items.Cast<String>().ToList();
            MainForm.configs.dsDiaDiem = listDiaDiem.Items.Cast<String>().ToList();
            MainForm.configs.dsGhiChuXuLyCanhBao = listGhiChu.Items.Cast<String>().ToList();

            MainForm.configs.UpdateOption();

            if (listSuaPhongBan.Count > 0)
            {
                for (int i = 0; i < listSuaPhongBan.Count; i++)
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn có muốn chuyển dữ liệu Phòng Ban đã lưu với tên " : "Do you want to change saved Department data with the name " + listSuaPhongBan[i].tenCu + StaticPool.language != "en-US" ? " sang tên mới " : " to the new name " + listSuaPhongBan[i].tenMoi;
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        //DateTime now = MainForm.configs.ServerTimeNow;
                        //while ((now.Year * 12 + now.Month) >= (2018*12 + 12))
                        //{
                        string commandUpdate = "update tblNhanVien set PhongBan = N'" + listSuaPhongBan[i].tenMoi + "' where PhongBan = N'" + listSuaPhongBan[i].tenCu + "'";
                        MainForm.configs.ExecuteCommand(commandUpdate);
                        //    now = now.AddMonths(-1);
                        //}
                    }
                }
            }
            if (listSuaChucVu.Count > 0)
            {
                for (int i = 0; i < listSuaChucVu.Count; i++)
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn có muốn chuyển dữ liệu Chức Vụ đã lưu với tên " : "Do you want to change saved Position data with name " + listSuaChucVu[i].tenCu + StaticPool.language != "en-US" ? " sang tên mới " : " to the new name " + listSuaChucVu[i].tenMoi;
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        //DateTime now = MainForm.configs.ServerTimeNow;
                        //while ((now.Year * 12 + now.Month) >= (2018 * 12 + 12))
                        //{
                        string commandUpdate = "update tblNhanVien set ChucVu = N'" + listSuaChucVu[i].tenMoi + "' where ChucVu = N'" + listSuaChucVu[i].tenCu + "'";
                        MainForm.configs.ExecuteCommand(commandUpdate);
                        //    now = now.AddMonths(-1);
                        //}
                    }
                }
            }
            if (listSuaNhom.Count > 0)
            {
                for (int i = 0; i < listSuaNhom.Count; i++)
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn có muốn chuyển dữ liệu Nhóm đã lưu với tên " : "Do you want to change saved Group data with name" + listSuaNhom[i].tenCu + StaticPool.language != "en-US" ? " sang tên mới " : " to the new name " + listSuaNhom[i].tenMoi;
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        //DateTime now = MainForm.configs.ServerTimeNow;
                        //while ((now.Year * 12 + now.Month) >= (2018 * 12 + 12))
                        //{
                        string commandUpdate = "update tblNhanVien set Nhom = N'" + listSuaNhom[i].tenMoi + "' where Nhom = N'" + listSuaNhom[i].tenCu + "'";
                        MainForm.configs.ExecuteCommand(commandUpdate);
                        //now = now.AddMonths(-1);
                        //}
                    }
                }
            }

            //if (listSuaDiaDiem.Count > 0)
            //{
            //for (int i = 0; i < listSuaDiaDiem.Count; i++)
            //{
            //    frmQuestion frm = new frmQuestion();
            //    frm.Message = "Bạn có muốn chuyển dữ liệu Địa điểm đã lưu với tên " + listSuaDiaDiem[i].tenCu + " sang tên mới " + listSuaDiaDiem[i].tenMoi;
            //    if (frm.ShowDialog() == DialogResult.OK)
            //    {
            //        //DateTime now = MainForm.configs.ServerTimeNow;
            //        //while ((now.Year * 12 + now.Month) >= (2018 * 12 + 12))
            //        //{
            //        string commandUpdate = "update tblNhanVien set Nhom = N'" + listSuaNhom[i].tenMoi + "' where Nhom = N'" + listSuaNhom[i].tenCu + "'";
            //        MainForm.configs.ExecuteCommand(commandUpdate);
            //        //now = now.AddMonths(-1);
            //        //}
            //    }
            //}
            //}

            //kiểm tra lịch mở cửa
            if (dataGridViewLichMoCua.Rows.Count == 0)
            {
                frmMessage frm = new frmMessage();
                frm.Message = StaticPool.language != "en-US" ? "Chưa có lịch mở cửa" : "There is no schedule yet";

                frm.ShowDialog(this);
                return;
            }
            else
            {
                bool isCoActive = false;
                for (int i = 0; i < dataGridViewLichMoCua.Rows.Count; i++)
                {
                    if (dataGridViewLichMoCua.Rows[i].Cells["TrangThaiColumn"].Value.ToString() != "")
                    {
                        isCoActive = true;
                        break;
                    }
                }
                if (!isCoActive)
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Chưa kích hoạt lịch mở cửa" : "Opening schedule has not been activated yet";

                    frm.ShowDialog();
                    return;
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnThemPhongBan_Click(object sender, EventArgs e)
        {
            try
            {
                frmThongTin frm = new frmThongTin();
                frm.TieuDe = StaticPool.language != "en-US" ? "Tên phòng ban" : "Department name";

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    int index = listPhongBan.FindStringExact(frm.ThongTin);
                    if (index == -1) //them mới
                    {
                        listPhongBan.Items.Add(frm.ThongTin);
                    }
                    else
                    {
                        frmMessage frm2 = new frmMessage();
                        frm2.Message = StaticPool.language != "en-US" ? "Đã có tên phòng ban này" : "This department name already exists";

                        frm2.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnSuaPhongBan_Click(object sender, EventArgs e)
        {
            try
            {
                if (listPhongBan.Items.Count > 0 && listPhongBan.SelectedItem != null)
                {
                    frmThongTin frm = new frmThongTin();
                    frm.TieuDe = StaticPool.language != "en-US" ? "Tên phòng ban" : "Department name";

                    frm.ThongTin = listPhongBan.SelectedItem.ToString();

                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        int index = listPhongBan.FindStringExact(frm.ThongTin);
                        if (index == -1) //sửa tên
                        {
                            SuaTenThongTin suaTenThongTin = new SuaTenThongTin();
                            suaTenThongTin.tenCu = listPhongBan.SelectedItem.ToString();
                            suaTenThongTin.tenMoi = frm.ThongTin;
                            listSuaPhongBan.Add(suaTenThongTin);

                            listPhongBan.Items[listPhongBan.SelectedIndex] = frm.ThongTin;

                        }
                        else
                        {
                            frmMessage frm2 = new frmMessage();
                            frm2.Message = StaticPool.language != "en-US" ? "Đã có tên phòng ban này" : "This department name already exists";
                            frm2.ShowDialog();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnXoaPhongBan_Click(object sender, EventArgs e)
        {
            try
            {
                if (listPhongBan.Items.Count > 1 && listPhongBan.SelectedItem != null)
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn có chắc muốn xoá thông tin này" : "Are you sure you want to delete this information?";
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        listPhongBan.Items.RemoveAt(listPhongBan.SelectedIndex);
                    }
                }
                else
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Phải có tối thiểu 1 phòng ban" : "Must have at least 1 department";

                    frm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnThemChucVu_Click(object sender, EventArgs e)
        {
            try
            {
                frmThongTin frm = new frmThongTin();
                frm.TieuDe = StaticPool.language != "en-US" ? "Tên chức vụ" : "Position name";
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    // Find the string in ListBox2.
                    int index = listChucVu.FindStringExact(frm.ThongTin);
                    if (index == -1) //them mới
                    {
                        listChucVu.Items.Add(frm.ThongTin);
                    }
                    else
                    {
                        frmMessage frm2 = new frmMessage();
                        frm2.Message = StaticPool.language != "en-US" ? "Đã có tên chức vụ này" : "This position name already exists";
                        frm2.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnSuaChucVu_Click(object sender, EventArgs e)
        {
            try
            {
                if (listChucVu.Items.Count > 0 && listChucVu.SelectedItem != null)
                {
                    frmThongTin frm = new frmThongTin();
                    frm.TieuDe = StaticPool.language != "en-US" ? "Tên chức vụ" : "Position name";
                    frm.ThongTin = listChucVu.SelectedItem.ToString();

                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        int index = listChucVu.FindStringExact(frm.ThongTin);
                        if (index == -1) //sửa tên
                        {
                            SuaTenThongTin suaTenThongTin = new SuaTenThongTin();
                            suaTenThongTin.tenCu = listChucVu.SelectedItem.ToString();
                            suaTenThongTin.tenMoi = frm.ThongTin;
                            listSuaChucVu.Add(suaTenThongTin);

                            listChucVu.Items[listChucVu.SelectedIndex] = frm.ThongTin;
                        }
                        else
                        {
                            frmMessage frm2 = new frmMessage();
                            frm2.Message = StaticPool.language != "en-US" ? "Đã có tên chức vụ này" : "This position name already exists";
                            frm2.ShowDialog();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnXoaChucVu_Click(object sender, EventArgs e)
        {
            try
            {
                if (listChucVu.Items.Count > 1 && listChucVu.SelectedItem != null)
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn có chắc muốn xoá thông tin này" : "Are you sure you want to delete this information?";
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        listChucVu.Items.RemoveAt(listChucVu.SelectedIndex);
                    }
                }
                else
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Phải có tối thiểu 1 chức vụ" : "Must have at least 1 position";
                    frm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnThemNhom_Click(object sender, EventArgs e)
        {
            try
            {
                frmThongTin frm = new frmThongTin();
                frm.TieuDe = StaticPool.language != "en-US" ? "Tên nhóm" : "Group name";
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    // Find the string in ListBox2.
                    int index = listNhom.FindStringExact(frm.ThongTin);
                    if (index == -1) //them mới
                    {
                        listNhom.Items.Add(frm.ThongTin);
                    }
                    else
                    {
                        frmMessage frm2 = new frmMessage();
                        frm2.Message = StaticPool.language != "en-US" ? "Đã có tên nhóm này" : "This group name already exists";
                        frm2.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnSuaNhom_Click(object sender, EventArgs e)
        {
            try
            {
                if (listNhom.Items.Count > 0 && listNhom.SelectedItem != null)
                {
                    frmThongTin frm = new frmThongTin();
                    frm.TieuDe = StaticPool.language != "en-US" ? "Tên nhóm" : "Group name";
                    frm.ThongTin = listNhom.SelectedItem.ToString();

                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        int index = listNhom.FindStringExact(frm.ThongTin);
                        if (index == -1) //sửa tên
                        {
                            SuaTenThongTin suaTenThongTin = new SuaTenThongTin();
                            suaTenThongTin.tenCu = listNhom.SelectedItem.ToString();
                            suaTenThongTin.tenMoi = frm.ThongTin;
                            listSuaNhom.Add(suaTenThongTin);

                            listNhom.Items[listNhom.SelectedIndex] = frm.ThongTin;
                        }
                        else
                        {
                            frmMessage frm2 = new frmMessage();
                            frm2.Message = StaticPool.language != "en-US" ? "Đã có tên nhóm này" : "This group name already exists";
                            frm2.ShowDialog();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnXoaNhom_Click(object sender, EventArgs e)
        {
            try
            {
                frmQuestion frm = new frmQuestion();
                frm.Message = StaticPool.language != "en-US" ? "Bạn có chắc muốn xoá thông tin này" : "Are you sure you want to delete this information?";
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    listNhom.Items.RemoveAt(listNhom.SelectedIndex);
                }

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnThemDiaDiem_Click(object sender, EventArgs e)
        {
            try
            {
                frmThongTin frm = new frmThongTin();
                frm.TieuDe = StaticPool.language != "en-US" ? "Tên địa điêm" : "Location";
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    // Find the string in ListBox2.
                    int index = listDiaDiem.FindStringExact(frm.ThongTin);
                    if (index == -1) //them mới
                    {
                        listDiaDiem.Items.Add(frm.ThongTin);
                    }
                    else
                    {
                        frmMessage frm2 = new frmMessage();
                        frm2.Message = StaticPool.language != "en-US" ? "Đã có tên địa điểm này" : "This location name already exists";
                        frm2.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnSuaDiaDiem_Click(object sender, EventArgs e)
        {
            try
            {
                if (listDiaDiem.Items.Count > 0 && listDiaDiem.SelectedItem != null)
                {
                    frmThongTin frm = new frmThongTin();
                    frm.TieuDe = StaticPool.language != "en-US" ? "Tên địa điêm" : "Location";
                    frm.ThongTin = listDiaDiem.SelectedItem.ToString();

                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        int index = listDiaDiem.FindStringExact(frm.ThongTin);
                        if (index == -1) //sửa tên
                        {
                            listDiaDiem.Items[listDiaDiem.SelectedIndex] = frm.ThongTin;
                        }
                        else
                        {
                            frmMessage frm2 = new frmMessage();
                            frm2.Message = StaticPool.language != "en-US" ? "Đã có tên địa điểm này" : "This location name already exists";
                            frm2.ShowDialog();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnXoaDiaDiem_Click(object sender, EventArgs e)
        {
            try
            {
                frmQuestion frm = new frmQuestion();
                frm.Message = StaticPool.language != "en-US" ? "Bạn có chắc muốn xoá thông tin này" : "Are you sure you want to delete this information?";
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    listDiaDiem.Items.RemoveAt(listDiaDiem.SelectedIndex);
                }

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnThemGhiChu_Click(object sender, EventArgs e)
        {
            try
            {
                frmThongTin frm = new frmThongTin();
                frm.TieuDe = StaticPool.language != "en-US" ? "Tên ghi chú xử lý cảnh báo" : "Note name";
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    // Find the string in ListBox2.
                    int index = listGhiChu.FindStringExact(frm.ThongTin);
                    if (index == -1) //them mới
                    {
                        listGhiChu.Items.Add(frm.ThongTin);
                    }
                    else
                    {
                        frmMessage frm2 = new frmMessage();
                        frm2.Message = StaticPool.language != "en-US" ? "Đã có tên ghi chú này" : "This note already has a name";
                        frm2.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnSuaGhiChu_Click(object sender, EventArgs e)
        {
            try
            {
                if (listGhiChu.Items.Count > 0 && listGhiChu.SelectedItem != null)
                {
                    frmThongTin frm = new frmThongTin();
                    frm.TieuDe = StaticPool.language != "en-US" ? "Tên ghi chú xử lý cảnh báo" : "Note name";
                    frm.ThongTin = listGhiChu.SelectedItem.ToString();

                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        int index = listGhiChu.FindStringExact(frm.ThongTin);
                        if (index == -1) //sửa tên
                        {
                            //SuaTenThongTin suaTenThongTin = new SuaTenThongTin();
                            //suaTenThongTin.tenCu = listGhiChu.SelectedItem.ToString();
                            //suaTenThongTin.tenMoi = frm.ThongTin;
                            //listSuaGhiChuXuLy.Add(suaTenThongTin);

                            listGhiChu.Items[listGhiChu.SelectedIndex] = frm.ThongTin;
                        }
                        else
                        {
                            frmMessage frm2 = new frmMessage();
                            frm2.Message = StaticPool.language != "en-US" ? "Đã có tên ghi chú này" : "This note already has a name";
                            frm2.ShowDialog();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnXoaGhiChu_Click(object sender, EventArgs e)
        {
            try
            {
                frmQuestion frm = new frmQuestion();
                frm.Message = StaticPool.language != "en-US" ? "Bạn có chắc muốn xoá thông tin này" : "Are you sure you want to delete this information?";
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    listGhiChu.Items.RemoveAt(listGhiChu.SelectedIndex);
                }

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        ///////////////////////////////////////////////////////////////
        private void btnThemLich_Click(object sender, EventArgs e)
        {
            try
            {
                resetLichMoCua();
                lblThemMoi.Visible = true;
                lblThemMoi.Text = StaticPool.language != "en-US" ? "Lưu mới" : "Add";
                panelLichMoCua.Enabled = true;
                btnLuu.Text = StaticPool.language != "en-US" ? "Lưu mới" : "Add";
                if (dataGridViewLichMoCua.RowCount == 0)
                {
                    chkActive.Checked = true;
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        string tenLichSua = "";
        private void btnSuaLich_Click(object sender, EventArgs e)
        {
            try
            {
                resetLichMoCua();

                lblThemMoi.Visible = true;
                lblThemMoi.Text = StaticPool.language != "en-US" ? "Sửa lịch" : "Save";
                panelLichMoCua.Enabled = true;
                btnLuu.Text = StaticPool.language != "en-US" ? "Lưu sửa" : "Save";
                if (dataGridViewLichMoCua.RowCount == 0)
                {
                    chkActive.Checked = true;
                }

                Int64 idEvent = Convert.ToInt64(dataGridViewLichMoCua.CurrentRow.Cells["IDColumn"].Value.ToString());
                DataTable dt = MainForm.configs.GetTable("select * from tblLichMoCua where ID = " + idEvent);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dtr = dt.Rows[0];
                    txtTenLich.Text = dtr["TenLich"].ToString();
                    tenLichSua = dtr["TenLich"].ToString();
                    chkActive.Checked = Convert.ToBoolean(dtr["IsActive"].ToString());
                    #region lịch thứ 2
                    string thu2SQL = dtr["Thu2"].ToString();
                    if (thu2SQL != "" && thu2SQL.Contains("[") && thu2SQL.Contains("]"))
                    {
                        List<JsonLichMoCua> listLichMoCua = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu2SQL);
                        for (int i = 0; i < listLichMoCua.Count; i++)
                        {
                            DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                            string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                            dataGridViewT2.Rows.Add(dataGridViewT2.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                        }
                    }
                    #endregion
                    #region lịch thứ 3
                    string thu3SQL = dtr["Thu3"].ToString();
                    if (thu3SQL != "" && thu3SQL.Contains("[") && thu3SQL.Contains("]"))
                    {
                        List<JsonLichMoCua> listLichMoCua = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu3SQL);
                        for (int i = 0; i < listLichMoCua.Count; i++)
                        {
                            DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                            string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                            dataGridViewT3.Rows.Add(dataGridViewT3.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                        }
                    }
                    #endregion
                    #region lịch thứ 4
                    string thu4SQL = dtr["Thu4"].ToString();
                    if (thu4SQL != "" && thu4SQL.Contains("[") && thu4SQL.Contains("]"))
                    {
                        List<JsonLichMoCua> listLichMoCua = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu4SQL);
                        for (int i = 0; i < listLichMoCua.Count; i++)
                        {
                            DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                            string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                            dataGridViewT4.Rows.Add(dataGridViewT4.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                        }
                    }
                    #endregion
                    #region lịch thứ 5
                    string thu5SQL = dtr["Thu5"].ToString();
                    if (thu5SQL != "" && thu5SQL.Contains("[") && thu5SQL.Contains("]"))
                    {
                        List<JsonLichMoCua> listLichMoCua = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu5SQL);
                        for (int i = 0; i < listLichMoCua.Count; i++)
                        {
                            DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                            string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                            dataGridViewT5.Rows.Add(dataGridViewT5.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                        }
                    }
                    #endregion
                    #region lịch thứ 6
                    string thu6SQL = dtr["Thu6"].ToString();
                    if (thu6SQL != "" && thu6SQL.Contains("[") && thu6SQL.Contains("]"))
                    {
                        List<JsonLichMoCua> listLichMoCua = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu6SQL);
                        for (int i = 0; i < listLichMoCua.Count; i++)
                        {
                            DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                            string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                            dataGridViewT6.Rows.Add(dataGridViewT6.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                        }
                    }
                    #endregion
                    #region lịch thứ 7
                    string thu7SQL = dtr["Thu7"].ToString();
                    if (thu7SQL != "" && thu7SQL.Contains("[") && thu7SQL.Contains("]"))
                    {
                        List<JsonLichMoCua> listLichMoCua = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu7SQL);
                        for (int i = 0; i < listLichMoCua.Count; i++)
                        {
                            DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                            string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                            dataGridViewT7.Rows.Add(dataGridViewT7.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                        }
                    }
                    #endregion
                    #region lịch chủ nhật
                    string chuNhatSQL = dtr["ChuNhat"].ToString();
                    if (chuNhatSQL != "" && chuNhatSQL.Contains("[") && chuNhatSQL.Contains("]"))
                    {
                        List<JsonLichMoCua> listLichMoCua = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(chuNhatSQL);
                        for (int i = 0; i < listLichMoCua.Count; i++)
                        {
                            DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                            string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                            dataGridViewCN.Rows.Add(dataGridViewCN.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                        }
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnXoaLich_Click(object sender, EventArgs e)
        {
            try
            {
                Int64 idEvent = Convert.ToInt64(dataGridViewLichMoCua.CurrentRow.Cells["IDColumn"].Value.ToString());
                int countNhanVien = 0;
                for (int i = 0; i < MainForm.configs.nhanViens.Count; i++)
                {
                    if (MainForm.configs.nhanViens[i].IDLichMoCua == idEvent)
                        countNhanVien++;
                }
                frmQuestion frm = new frmQuestion();
                if (countNhanVien == 0)
                    frm.Message = StaticPool.language != "en-US" ? "Bạn có chắc muốn xoá Lịch này không?" : "Are you sure you want to delete this information?";
                else
                    frm.Message = StaticPool.language != "en-US" ? "Đang có " + countNhanVien.ToString() + " nhân viên sử dụng lịch này. Nếu xoá, lịch mở cửa của các nhân viên này sẽ được chuyển sang Lịch chung. Bạn có chắc muốn xoá không?" : "There are " + countNhanVien.ToString() + " employees using this calendar. If deleted, the opening schedules of these employees will be transferred to the General Calendar. Are you sure you want to delete?";

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    string tenLich = dataGridViewLichMoCua.CurrentRow.Cells["TenLichColumn"].Value.ToString();
                    if (MainForm.configs.ExecuteCommand("delete from tblLichMoCua where ID = " + idEvent))
                    {
                        string mota = StaticPool.language != "en-US" ? "Xoá lịch mở cửa : " : "Delete schedule: " + tenLich + "; " + MainForm.configs.currentUser.Name;
                        MainForm.configs.ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer() + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

                        dataGridViewLichMoCua.Rows.RemoveAt(dataGridViewLichMoCua.CurrentRow.Index);
                        for (int i = 0; i < MainForm.configs.nhanViens.Count; i++)
                        {
                            if (MainForm.configs.nhanViens[i].IDLichMoCua == idEvent)
                            {
                                MainForm.configs.nhanViens[i].IDLichMoCua = -1;
                                MainForm.configs.EditNhanVien(MainForm.configs.nhanViens[i]);
                            }
                        }
                    }
                    else
                    {
                        frmMessage frm2 = new frmMessage();
                        frm2.Message = StaticPool.language != "en-US" ? "Có lỗi" : "Error";
                        frm2.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void dataGridViewLichMoCua_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnSuaLich_Click(null, null);
        }

        private void resetLichMoCua()
        {
            try
            {
                tenLichSua = "";
                lblThemMoi.Visible = false;

                txtTenLich.Text = "";
                chkActive.Checked = false;
                dataGridViewT2.Rows.Clear();
                dataGridViewT3.Rows.Clear();
                dataGridViewT4.Rows.Clear();
                dataGridViewT5.Rows.Clear();
                dataGridViewT6.Rows.Clear();
                dataGridViewT7.Rows.Clear();
                dataGridViewCN.Rows.Clear();
                tabControl2.SelectedIndex = 0;
                panelLichMoCua.Enabled = false;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                //lưu mới
                if (txtTenLich.Text != "")
                {
                    #region thu2
                    string thu2 = "";
                    if (dataGridViewT2.Rows.Count > 0)
                    {
                        List<JsonLichMoCua> listLichMoCua = new List<JsonLichMoCua>();
                        for (int i = 0; i < dataGridViewT2.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT2.Rows[i].Cells["dateTimeFromThu2Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT2.Rows[i].Cells["dateTimeToThu2Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        thu2 = JsonConvert.SerializeObject(listLichMoCua, Formatting.Indented);
                    }
                    #endregion
                    #region thu3
                    string thu3 = "";
                    if (dataGridViewT3.Rows.Count > 0)
                    {
                        List<JsonLichMoCua> listLichMoCua = new List<JsonLichMoCua>();
                        for (int i = 0; i < dataGridViewT3.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT3.Rows[i].Cells["dateTimeFromThu3Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT3.Rows[i].Cells["dateTimeToThu3Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        thu3 = JsonConvert.SerializeObject(listLichMoCua, Formatting.Indented);
                    }
                    #endregion
                    #region thu4
                    string thu4 = "";
                    if (dataGridViewT4.Rows.Count > 0)
                    {
                        List<JsonLichMoCua> listLichMoCua = new List<JsonLichMoCua>();
                        for (int i = 0; i < dataGridViewT4.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT4.Rows[i].Cells["dateTimeFromThu4Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT4.Rows[i].Cells["dateTimeToThu4Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        thu4 = JsonConvert.SerializeObject(listLichMoCua, Formatting.Indented);
                    }
                    #endregion
                    #region thu5
                    string thu5 = "";
                    if (dataGridViewT5.Rows.Count > 0)
                    {
                        List<JsonLichMoCua> listLichMoCua = new List<JsonLichMoCua>();
                        for (int i = 0; i < dataGridViewT5.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT5.Rows[i].Cells["dateTimeFromThu5Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT5.Rows[i].Cells["dateTimeToThu5Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        thu5 = JsonConvert.SerializeObject(listLichMoCua, Formatting.Indented);
                    }
                    #endregion
                    #region thu6
                    string thu6 = "";
                    if (dataGridViewT6.Rows.Count > 0)
                    {
                        List<JsonLichMoCua> listLichMoCua = new List<JsonLichMoCua>();
                        for (int i = 0; i < dataGridViewT6.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT6.Rows[i].Cells["dateTimeFromThu6Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT6.Rows[i].Cells["dateTimeToThu6Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        thu6 = JsonConvert.SerializeObject(listLichMoCua, Formatting.Indented);
                    }
                    #endregion
                    #region thu7
                    string thu7 = "";
                    if (dataGridViewT7.Rows.Count > 0)
                    {
                        List<JsonLichMoCua> listLichMoCua = new List<JsonLichMoCua>();
                        for (int i = 0; i < dataGridViewT7.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT7.Rows[i].Cells["dateTimeFromThu7Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT7.Rows[i].Cells["dateTimeToThu7Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        thu7 = JsonConvert.SerializeObject(listLichMoCua, Formatting.Indented);
                    }
                    #endregion
                    #region chunhat
                    string chuNhat = "";
                    if (dataGridViewCN.Rows.Count > 0)
                    {
                        List<JsonLichMoCua> listLichMoCua = new List<JsonLichMoCua>();
                        for (int i = 0; i < dataGridViewCN.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewCN.Rows[i].Cells["dateTimeFromCNColumn"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewCN.Rows[i].Cells["dateTimeToCNColumn"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        chuNhat = JsonConvert.SerializeObject(listLichMoCua, Formatting.Indented);
                    }
                    #endregion

                    if (chkActive.Checked)
                    {
                        //reset tất cả lịch active bằng lịch active mới
                        MainForm.configs.ExecuteCommand("update tblLichMoCua set IsActive = '0'");
                        //xoá hết trạng thái kích hoạt
                        for (int i = 0; i < dataGridViewLichMoCua.Rows.Count; i++)
                        {
                            dataGridViewLichMoCua.Rows[i].Cells["TrangThaiColumn"].Value = "";
                        }
                    }
                    string trangThai = "";
                    if (chkActive.Checked)
                        trangThai = StaticPool.language != "en-US" ? "Kích hoạt" : "Actived";

                    if (btnLuu.Text == "Lưu mới")
                    {
                        //kiểm tra tên lịch với các tên lịch đã lưu
                        LichMoCua lichMoCua = MainForm.configs.lichMoCuas.GetLichMoCuaByTenLich(txtTenLich.Text);
                        if (lichMoCua != null)
                        {
                            frmMessage frm = new frmMessage();
                            frm.Message = StaticPool.language != "en-US" ? "Đã có lịch mở cửa sử dụng tên này" : "Exist name";
                            frm.ShowDialog(this);
                            return;
                        }

                        //lưu mới
                        string commandString = "insert into tblLichMoCua(TenLich, NgayGio, NguoiLapLich, IsActive, Thu2, Thu3, Thu4, Thu5, Thu6, Thu7, ChuNhat, GhiChu) values (N'" + txtTenLich.Text + "', '" + MainForm.configs.ServerTimeNow + "', N'" + MainForm.configs.currentUser.Name + "', '" + chkActive.Checked + "', N'" + thu2 + "', N'" + thu3 + "', N'" + thu4 + "', N'" + thu5 + "', N'" + thu6 + "', N'" + thu7 + "', N'" + chuNhat + "', '')";

                        object ob = MainForm.configs.GetValue(commandString + ";SELECT SCOPE_IDENTITY()");
                        if (ob != null)
                        {
                            string mota = StaticPool.language != "en-US" ? "Thêm lịch mở cửa mới : " : "Add new schedule: " + txtTenLich.Text + "; " + MainForm.configs.currentUser.Name;
                            MainForm.configs.ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer() + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

                            //Int64 idEvent = Convert.ToInt64(ob.ToString());
                            //thêm vào datagridview

                            dataGridViewLichMoCua.Rows.Add(dataGridViewLichMoCua.RowCount + 1, ob.ToString(), txtTenLich.Text, trangThai);
                            dataGridViewLichMoCua.CurrentCell = dataGridViewLichMoCua[0, dataGridViewLichMoCua.RowCount - 1];
                            resetLichMoCua();
                        }
                    }
                    else
                    {
                        if (txtTenLich.Text != tenLichSua)
                        {
                            LichMoCua lichMoCua = MainForm.configs.lichMoCuas.GetLichMoCuaByTenLich(txtTenLich.Text);
                            if (lichMoCua != null)
                            {
                                frmMessage frm = new frmMessage();
                                frm.Message = StaticPool.language != "en-US" ? "Đã có lịch mở cửa sử dụng tên này" : "Exist name";
                                frm.ShowDialog(this);
                                return;
                            }
                        }

                        //lưu sửa
                        Int64 idEvent = Convert.ToInt64(dataGridViewLichMoCua.CurrentRow.Cells["IDColumn"].Value.ToString());
                        string commandString = "update tblLichMoCua set TenLich = N'" + txtTenLich.Text + "', NgayGio = '" + MainForm.configs.ServerTimeNow + "', NguoiLapLich = N'" + MainForm.configs.currentUser.Name + "', IsActive = '" + chkActive.Checked + "', Thu2 = N'" + thu2 + "', Thu3 = N'" + thu3 + "', Thu4 = N'" + thu4 + "', Thu5 = N'" + thu5 + "', Thu6 = N'" + thu6 + "', Thu7 = N'" + thu7 + "', ChuNhat = N'" + chuNhat + "' where ID = " + idEvent;

                        if (MainForm.configs.ExecuteCommand(commandString))
                        {
                            string mota = StaticPool.language != "en-US" ? "Sửa lịch mở cửa: " : "Update schedule: " + txtTenLich.Text + "; " + MainForm.configs.currentUser.Name;
                            MainForm.configs.ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer() + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

                            //Int64 idEvent = Convert.ToInt64(ob.ToString());
                            //thêm vào datagridview
                            dataGridViewLichMoCua.CurrentRow.Cells["TenLichColumn"].Value = txtTenLich.Text;
                            dataGridViewLichMoCua.CurrentRow.Cells["TrangThaiColumn"].Value = trangThai;
                            resetLichMoCua();
                        }
                    }

                    isCoThayDoi = true;
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Chưa có tên lịch" : "No schedule name yet";

                    frm.ShowDialog(this);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            resetLichMoCua();
        }

        //////////////////////////////////////////////////////////////

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                frmLichMoCua frm = new frmLichMoCua();
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + frm.NgayGioFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + frm.NgayGioTo.ToString("HH:mm:ss");
                    switch (tabControl2.SelectedTab.Name)
                    {
                        case "tabThu2":
                            dataGridViewT2.Rows.Add(dataGridViewT2.RowCount + 1, lichMoCua, frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss"), frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss"));
                            break;
                        case "tabThu3":
                            dataGridViewT3.Rows.Add(dataGridViewT3.RowCount + 1, lichMoCua, frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss"), frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss"));
                            break;
                        case "tabThu4":
                            dataGridViewT4.Rows.Add(dataGridViewT4.RowCount + 1, lichMoCua, frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss"), frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss"));
                            break;
                        case "tabThu5":
                            dataGridViewT5.Rows.Add(dataGridViewT5.RowCount + 1, lichMoCua, frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss"), frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss"));
                            break;
                        case "tabThu6":
                            dataGridViewT6.Rows.Add(dataGridViewT6.RowCount + 1, lichMoCua, frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss"), frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss"));
                            break;
                        case "tabThu7":
                            dataGridViewT7.Rows.Add(dataGridViewT7.RowCount + 1, lichMoCua, frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss"), frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss"));
                            break;
                        case "tabChuNhat":
                            dataGridViewCN.Rows.Add(dataGridViewCN.RowCount + 1, lichMoCua, frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss"), frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss"));
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                frmLichMoCua frm = new frmLichMoCua();
                switch (tabControl2.SelectedTab.Name)
                {
                    case "tabThu2":
                        if (dataGridViewT2.CurrentRow != null)
                        {
                            frm.NgayGioFrom = DateTime.ParseExact(dataGridViewT2.CurrentRow.Cells["dateTimeFromThu2Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            frm.NgayGioTo = DateTime.ParseExact(dataGridViewT2.CurrentRow.Cells["dateTimeToThu2Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + frm.NgayGioFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + frm.NgayGioTo.ToString("HH:mm:ss");
                                dataGridViewT2.CurrentRow.Cells["LichThu2Column"].Value = lichMoCua;
                                dataGridViewT2.CurrentRow.Cells["dateTimeFromThu2Column"].Value = frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss");
                                dataGridViewT2.CurrentRow.Cells["dateTimeToThu2Column"].Value = frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss");

                            }
                        }
                        break;
                    case "tabThu3":
                        if (dataGridViewT3.CurrentRow != null)
                        {
                            frm.NgayGioFrom = DateTime.ParseExact(dataGridViewT3.CurrentRow.Cells["dateTimeFromThu3Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            frm.NgayGioTo = DateTime.ParseExact(dataGridViewT3.CurrentRow.Cells["dateTimeToThu3Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + frm.NgayGioFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + frm.NgayGioTo.ToString("HH:mm:ss");
                                dataGridViewT3.CurrentRow.Cells["LichThu3Column"].Value = lichMoCua;
                                dataGridViewT3.CurrentRow.Cells["dateTimeFromThu3Column"].Value = frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss");
                                dataGridViewT3.CurrentRow.Cells["dateTimeToThu3Column"].Value = frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss");

                            }
                        }
                        break;
                    case "tabThu4":
                        if (dataGridViewT4.CurrentRow != null)
                        {
                            frm.NgayGioFrom = DateTime.ParseExact(dataGridViewT4.CurrentRow.Cells["dateTimeFromThu4Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            frm.NgayGioTo = DateTime.ParseExact(dataGridViewT4.CurrentRow.Cells["dateTimeToThu4Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + frm.NgayGioFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + frm.NgayGioTo.ToString("HH:mm:ss");
                                dataGridViewT4.CurrentRow.Cells["LichThu4Column"].Value = lichMoCua;
                                dataGridViewT4.CurrentRow.Cells["dateTimeFromThu4Column"].Value = frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss");
                                dataGridViewT4.CurrentRow.Cells["dateTimeToThu4Column"].Value = frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss");

                            }
                        }
                        break;
                    case "tabThu5":
                        if (dataGridViewT5.CurrentRow != null)
                        {
                            frm.NgayGioFrom = DateTime.ParseExact(dataGridViewT5.CurrentRow.Cells["dateTimeFromThu5Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            frm.NgayGioTo = DateTime.ParseExact(dataGridViewT5.CurrentRow.Cells["dateTimeToThu5Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + frm.NgayGioFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + frm.NgayGioTo.ToString("HH:mm:ss");
                                dataGridViewT5.CurrentRow.Cells["LichThu5Column"].Value = lichMoCua;
                                dataGridViewT5.CurrentRow.Cells["dateTimeFromThu5Column"].Value = frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss");
                                dataGridViewT5.CurrentRow.Cells["dateTimeToThu5Column"].Value = frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss");

                            }
                        }
                        break;
                    case "tabThu6":
                        if (dataGridViewT6.CurrentRow != null)
                        {
                            frm.NgayGioFrom = DateTime.ParseExact(dataGridViewT6.CurrentRow.Cells["dateTimeFromThu6Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            frm.NgayGioTo = DateTime.ParseExact(dataGridViewT6.CurrentRow.Cells["dateTimeToThu6Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + frm.NgayGioFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + frm.NgayGioTo.ToString("HH:mm:ss");
                                dataGridViewT6.CurrentRow.Cells["LichThu6Column"].Value = lichMoCua;
                                dataGridViewT6.CurrentRow.Cells["dateTimeFromThu6Column"].Value = frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss");
                                dataGridViewT6.CurrentRow.Cells["dateTimeToThu6Column"].Value = frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss");

                            }
                        }
                        break;
                    case "tabThu7":
                        if (dataGridViewT7.CurrentRow != null)
                        {
                            frm.NgayGioFrom = DateTime.ParseExact(dataGridViewT7.CurrentRow.Cells["dateTimeFromThu7Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            frm.NgayGioTo = DateTime.ParseExact(dataGridViewT7.CurrentRow.Cells["dateTimeToThu7Column"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + frm.NgayGioFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + frm.NgayGioTo.ToString("HH:mm:ss");
                                dataGridViewT7.CurrentRow.Cells["LichThu7Column"].Value = lichMoCua;
                                dataGridViewT7.CurrentRow.Cells["dateTimeFromThu7Column"].Value = frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss");
                                dataGridViewT7.CurrentRow.Cells["dateTimeToThu7Column"].Value = frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss");

                            }
                        }
                        break;
                    case "tabChuNhat":
                        if (dataGridViewCN.CurrentRow != null)
                        {
                            frm.NgayGioFrom = DateTime.ParseExact(dataGridViewCN.CurrentRow.Cells["dateTimeFromThuCNColumn"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            frm.NgayGioTo = DateTime.ParseExact(dataGridViewCN.CurrentRow.Cells["dateTimeToThuCNColumn"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + frm.NgayGioFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + frm.NgayGioTo.ToString("HH:mm:ss");
                                dataGridViewCN.CurrentRow.Cells["LichCNColumn"].Value = lichMoCua;
                                dataGridViewCN.CurrentRow.Cells["dateTimeFromCNColumn"].Value = frm.NgayGioFrom.ToString("dd/MM/yyyy HH:mm:ss");
                                dataGridViewCN.CurrentRow.Cells["dateTimeToCNColumn"].Value = frm.NgayGioTo.ToString("dd/MM/yyyy HH:mm:ss");

                            }
                        }
                        break;

                }

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                switch (tabControl2.SelectedTab.Name)
                {
                    case "tabThu2":
                        dataGridViewT2.Rows.RemoveAt(dataGridViewT2.CurrentRow.Index);
                        break;
                    case "tabThu3":
                        dataGridViewT3.Rows.RemoveAt(dataGridViewT3.CurrentRow.Index);
                        break;
                    case "tabThu4":
                        dataGridViewT4.Rows.RemoveAt(dataGridViewT4.CurrentRow.Index);
                        break;
                    case "tabThu5":
                        dataGridViewT5.Rows.RemoveAt(dataGridViewT5.CurrentRow.Index);
                        break;
                    case "tabThu6":
                        dataGridViewT6.Rows.RemoveAt(dataGridViewT6.CurrentRow.Index);
                        break;
                    case "tabThu7":
                        dataGridViewT7.Rows.RemoveAt(dataGridViewT7.CurrentRow.Index);
                        break;
                    case "tabChuNhat":
                        dataGridViewCN.Rows.RemoveAt(dataGridViewCN.CurrentRow.Index);
                        break;
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnApDungChoNgayKhac_Click(object sender, EventArgs e)
        {
            try
            {
                frmQuestion frm = new frmQuestion();
                frmLichMoCuaCacNgayKhac frm2 = new frmLichMoCuaCacNgayKhac();
                List<JsonLichMoCua> listLichMoCua = new List<JsonLichMoCua>();
                switch (tabControl2.SelectedTab.Name)
                {
                    case "tabThu2":
                        frm.Message = StaticPool.language != "en-US" ? "Bạn muốn đặt lịch của ngày thứ 2 cho các ngày khác ?" : "Do you want to reserve Monday's schedule for other days?";
                        frm2.TieuDe = StaticPool.language != "en-US" ? "ÁP DỤNG LỊCH THỨ 2 CHO NGÀY KHÁC" : "APPLY MONDAY FOR ANOTHER DAY";
                        frm2.Thu2 = true;
                        for (int i = 0; i < dataGridViewT2.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT2.Rows[i].Cells["dateTimeFromThu2Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT2.Rows[i].Cells["dateTimeToThu2Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        break;
                    case "tabThu3":
                        frm.Message = StaticPool.language != "en-US" ? "Bạn muốn đặt lịch của ngày thứ 3 cho các ngày khác ?" : "Do you want to reserve Tuesday's schedule for other days?";
                        frm2.TieuDe = StaticPool.language != "en-US" ? "ÁP DỤNG LỊCH THỨ 3 CHO NGÀY KHÁC" : "APPLY TUESDAY FOR ANOTHER DAY";
                        frm2.Thu3 = true;
                        for (int i = 0; i < dataGridViewT3.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT3.Rows[i].Cells["dateTimeFromThu3Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT3.Rows[i].Cells["dateTimeToThu3Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        break;
                    case "tabThu4":
                        frm.Message = StaticPool.language != "en-US" ? "Bạn muốn đặt lịch của ngày thứ 4 cho các ngày khác ?" : "Do you want to reserve Wednesday's schedule for other days?";
                        frm2.TieuDe = StaticPool.language != "en-US" ? "ÁP DỤNG LỊCH THỨ 4 CHO NGÀY KHÁC" : "APPLY WEDNESDAY FOR ANOTHER DAY";
                        frm2.Thu4 = true;
                        for (int i = 0; i < dataGridViewT4.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT4.Rows[i].Cells["dateTimeFromThu4Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT4.Rows[i].Cells["dateTimeToThu4Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        break;
                    case "tabThu5":
                        frm.Message = StaticPool.language != "en-US" ? "Bạn muốn đặt lịch của ngày thứ 5 cho các ngày khác ?" : "Do you want to reserve Thursday's schedule for other days?";
                        frm2.TieuDe = StaticPool.language != "en-US" ? "ÁP DỤNG LỊCH THỨ 5 CHO NGÀY KHÁC" : "APPLY THURSDAY FOR ANOTHER DAY";
                        frm2.Thu5 = true;
                        for (int i = 0; i < dataGridViewT5.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT5.Rows[i].Cells["dateTimeFromThu5Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT5.Rows[i].Cells["dateTimeToThu5Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        break;
                    case "tabThu6":
                        frm.Message = StaticPool.language != "en-US" ? "Bạn muốn đặt lịch của ngày thứ 6 cho các ngày khác ?" : "Do you want to reserve Friday's schedule for other days?";
                        frm2.TieuDe = StaticPool.language != "en-US" ? "ÁP DỤNG LỊCH THỨ 6 CHO NGÀY KHÁC" : "APPLY FRIDAY FOR ANOTHER DAY";
                        frm2.Thu6 = true;
                        for (int i = 0; i < dataGridViewT6.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT6.Rows[i].Cells["dateTimeFromThu6Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT6.Rows[i].Cells["dateTimeToThu6Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        break;
                    case "tabThu7":
                        frm.Message = StaticPool.language != "en-US" ? "Bạn muốn đặt lịch của ngày thứ 7 cho các ngày khác ?" : "Do you want to reserve Saturday's schedule for other days?";
                        frm2.TieuDe = StaticPool.language != "en-US" ? "ÁP DỤNG LỊCH THỨ 7 CHO NGÀY KHÁC" : "APPLY SATURDAY FOR ANOTHER DAY";
                        frm2.Thu7 = true;
                        for (int i = 0; i < dataGridViewT7.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewT7.Rows[i].Cells["dateTimeFromThu7Column"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewT7.Rows[i].Cells["dateTimeToThu7Column"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        break;
                    case "tabChuNhat":
                        frm.Message = StaticPool.language != "en-US" ? "Bạn muốn đặt lịch của ngày chủ nhật cho các ngày khác ?" : "Do you want to reserve Sunday's schedule for other days?";
                        frm2.TieuDe = StaticPool.language != "en-US" ? "ÁP DỤNG LỊCH CHỦ NHẬT CHO NGÀY KHÁC" : "APPLY SUNDAY FOR ANOTHER DAY";
                        frm2.ChuNhat = true;
                        for (int i = 0; i < dataGridViewCN.Rows.Count; i++)
                        {
                            JsonLichMoCua lichMoCua = new JsonLichMoCua();
                            lichMoCua.dateTimeFrom = dataGridViewCN.Rows[i].Cells["dateTimeFromCNColumn"].Value.ToString();
                            lichMoCua.dateTimeTo = dataGridViewCN.Rows[i].Cells["dateTimeToCNColumn"].Value.ToString();
                            listLichMoCua.Add(lichMoCua);
                        }
                        break;
                }

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (listLichMoCua.Count > 0 && frm2.ShowDialog() == DialogResult.OK)
                    {
                        if (frm2.Thu2 && !frm2.TieuDe.Contains("THỨ 2") && !frm2.TieuDe.Contains("MONDAY"))
                        {
                            dataGridViewT2.Rows.Clear();
                            for (int i = 0; i < listLichMoCua.Count; i++)
                            {
                                DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                                dataGridViewT2.Rows.Add(dataGridViewT2.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                            }
                        }
                        if (frm2.Thu3 && !frm2.TieuDe.Contains("THỨ 3") && !frm2.TieuDe.Contains("TUESDAY"))
                        {
                            dataGridViewT3.Rows.Clear();
                            for (int i = 0; i < listLichMoCua.Count; i++)
                            {
                                DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                                dataGridViewT3.Rows.Add(dataGridViewT3.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                            }
                        }
                        if (frm2.Thu4 && !frm2.TieuDe.Contains("THỨ 4") && !frm2.TieuDe.Contains("WEDNESDAY"))
                        {
                            dataGridViewT4.Rows.Clear();
                            for (int i = 0; i < listLichMoCua.Count; i++)
                            {
                                DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                                dataGridViewT4.Rows.Add(dataGridViewT4.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                            }
                        }
                        if (frm2.Thu5 && !frm2.TieuDe.Contains("THỨ 5") && !frm2.TieuDe.Contains("THURSDAY"))
                        {
                            dataGridViewT5.Rows.Clear();
                            for (int i = 0; i < listLichMoCua.Count; i++)
                            {
                                DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                                dataGridViewT5.Rows.Add(dataGridViewT5.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                            }
                        }
                        if (frm2.Thu6 && !frm2.TieuDe.Contains("THỨ 6") && !frm2.TieuDe.Contains("FRIDAY"))
                        {
                            dataGridViewT6.Rows.Clear();
                            for (int i = 0; i < listLichMoCua.Count; i++)
                            {
                                DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                                dataGridViewT6.Rows.Add(dataGridViewT6.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                            }
                        }
                        if (frm2.Thu7 && !frm2.TieuDe.Contains("THỨ 7") & !frm2.TieuDe.Contains("SATURDAY"))
                        {
                            dataGridViewT7.Rows.Clear();
                            for (int i = 0; i < listLichMoCua.Count; i++)
                            {
                                DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                                dataGridViewT7.Rows.Add(dataGridViewT7.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                            }
                        }
                        if (frm2.ChuNhat && !frm2.TieuDe.Contains("CHỦ NHẬT") && !frm2.TieuDe.Contains("SUNDAY"))
                        {
                            dataGridViewCN.Rows.Clear();
                            for (int i = 0; i < listLichMoCua.Count; i++)
                            {
                                DateTime dateTimeFrom = DateTime.ParseExact(listLichMoCua[i].dateTimeFrom, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                DateTime dateTimeTo = DateTime.ParseExact(listLichMoCua[i].dateTimeTo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                                string lichMoCua = StaticPool.language != "en-US" ? "Từ " : "From " + dateTimeFrom.ToString("HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTimeTo.ToString("HH:mm:ss");
                                dataGridViewCN.Rows.Add(dataGridViewCN.RowCount + 1, lichMoCua, listLichMoCua[i].dateTimeFrom, listLichMoCua[i].dateTimeTo);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void dataGridViewT2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnSua_Click(null, null);
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }
    }
}
