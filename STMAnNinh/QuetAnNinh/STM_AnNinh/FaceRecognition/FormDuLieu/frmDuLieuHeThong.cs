using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STM_AnNinh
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

            //CustomizeForm();
            //this.Height = this.Height - 35;
            //this.Width = this.Width - 10;
        }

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

            //tabControl1.TabPages.RemoveAt(2);
            tabControl1.TabPages.RemoveAt(2);
            tabControl1.TabPages.RemoveAt(2);
            tabControl1.TabPages.RemoveAt(1);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            MainForm.configs.dsPhongBan = listPhongBan.Items.Cast<String>().ToList();
            MainForm.configs.dsChucVu = listChucVu.Items.Cast<String>().ToList();
            MainForm.configs.dsNhom = listNhom.Items.Cast<String>().ToList();
            MainForm.configs.dsDiaDiem = listDiaDiem.Items.Cast<String>().ToList();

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


        private void label28_Click(object sender, EventArgs e)
        {

        }
    }
}
