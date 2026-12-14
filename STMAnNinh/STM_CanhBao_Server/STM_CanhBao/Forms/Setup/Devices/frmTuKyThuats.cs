using System;
using System.Windows.Forms;
using STM_CanhBao.Forms.Main;
using STM_CanhBao.Models.Domain;
using STM_CanhBao.Controls.Common;
using STM_CanhBao.Core.Common;
using STM_CanhBao;
using STM_CanhBao.Core;
using STM_CanhBao.Core.Logging;
using STM_CanhBao.Core.Reports;
using STM_CanhBao.Core.Ui;
using STM_CanhBao.Data.Connection;
using STM_CanhBao.Data.Repository;
using STM_CanhBao.Integration.Io;
using STM_CanhBao.Integration.Mqtt;
using STM_CanhBao.Models.Users;
using STM_CanhBao.Core.Services;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace STM_CanhBao.Forms.Setup.Devices
{
    /// <summary>Danh sách tủ kỹ thuật: tìm kiếm + nút Thêm ở trên, Sửa/Xóa là icon trên từng dòng (cùng kiểu app Avigilon).</summary>
    public partial class frmTuKyThuats : Form
    {
        public bool isCoThayDoi = false;

        public frmTuKyThuats()
        {
            InitializeComponent();
            AppTheme.SetActionIcon(colEdit, AppTheme.EditBitmap, "Sửa tủ kỹ thuật");
            AppTheme.SetActionIcon(colDelete, AppTheme.DeleteBitmap, "Xóa tủ kỹ thuật");
            AppTheme.EnableActionColumns(dataGridView);
            AppTheme.SetPlaceholder(txtSearch, "Tìm theo mã tủ, vị trí, bộ IO, camera...");
        }

        private void frmCustomers_Load(object sender, EventArgs e)
        {
            CabinetService.LoadTuKyThuat();
            HienThi();
        }

        private void HienThi()
        {
            DisplayTuKyThuat(dataGridView);
            ListFilter.Apply(dataGridView, txtSearch.Text);
            dataGridView.ClearSelection();
            AppTheme.ShowCount(lblCount, dataGridView, "tủ kỹ thuật");
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ListFilter.Apply(dataGridView, txtSearch.Text);
            AppTheme.ShowCount(lblCount, dataGridView, "tủ kỹ thuật");
        }

        private TuKyThuatObject TuAt(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dataGridView.RowCount) return null;
            int id = Convert.ToInt32(dataGridView.Rows[rowIndex].Cells["ID"].Value);
            return CabinetService.tuKyThuats.GetTuKyThuatByID(id);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmTuKyThuat frm = new frmTuKyThuat();
            if (frm.ShowDialog(this) != DialogResult.OK) return;
            if (CabinetService.AddTuKyThuat(frm.TuKyThuat))
            {
                isCoThayDoi = true;
                CabinetService.LoadTuKyThuat();
                HienThi();
            }
            else
                MessageBox.Show("Lỗi thêm tủ kỹ thuật", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void EditRow(int rowIndex)
        {
            TuKyThuatObject tuKyThuat = TuAt(rowIndex);
            if (tuKyThuat == null) return;
            frmTuKyThuat frm = new frmTuKyThuat();
            frm.TuKyThuat = tuKyThuat;
            if (frm.ShowDialog(this) == DialogResult.OK && CabinetService.EditTuKyThuat(tuKyThuat, frm.TuKyThuat))
            {
                isCoThayDoi = true;
                HienThi();
            }
        }

        private void DeleteRow(int rowIndex)
        {
            TuKyThuatObject tuKyThuat = TuAt(rowIndex);
            if (tuKyThuat == null) return;
            frmQuestion frm = new frmQuestion();
            frm.Message = "Bạn muốn xóa tủ kỹ thuật này?";
            if (frm.ShowDialog() != DialogResult.OK) return;
            if (CabinetService.DeleteTuKyThuat(tuKyThuat))
            {
                isCoThayDoi = true;
                CabinetService.LoadTuKyThuat();
                HienThi();
            }
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex == colEdit.Index) EditRow(e.RowIndex);
            else if (e.ColumnIndex == colDelete.Index) DeleteRow(e.RowIndex);
        }

        private void dataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && !(dataGridView.Columns[e.ColumnIndex] is DataGridViewImageColumn))
                EditRow(e.RowIndex);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // phím Delete trên lưới = xóa dòng đang chọn
            if (keyData == Keys.Delete && dataGridView.Focused && dataGridView.CurrentRow != null)
            {
                DeleteRow(dataGridView.CurrentRow.Index);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // display tu ky thuat
        private void DisplayTuKyThuat(DataGridView dataGridView)
        {
            try
            {
                dataGridView.Rows.Clear();
                List<TuKyThuatObject> list = CabinetService.tuKyThuats.Cast<TuKyThuatObject>().OrderBy(t => t.MaTu).ThenBy(t => t.ID).ToList();
                Color backColor = Color.White;
                for (int i = 0; i < list.Count; i++)
                {
                    TuKyThuatObject t = list[i];
                    string matuString = "TỦ KỸ THUẬT " + t.MaTu;

                    var modNames = new List<string>();
                    var alarms = new List<string>();
                    foreach (AlarmPointObject a in t.AlarmPoints)
                    {
                        IoModuleObject m = IoModuleService.GetIoModule(a.IoModuleID);
                        string mn = m != null ? m.ToString() : "(bộ IO đã xóa)";
                        if (!modNames.Contains(mn)) modNames.Add(mn);
                        alarms.Add(a.Name + " (" + mn + ", input " + a.Channel + ")");
                    }
                    var cams = t.Cameras.Select(c => c.Name + " (IP " + c.IP + ")").ToList();

                    dataGridView.Rows.Add((i + 1).ToString(), t.ID.ToString(), matuString, t.ViTri, string.Join(", ", modNames), string.Join("; ", alarms), string.Join("; ", cams));

                    backColor = i % 2 == 0 ? Color.Beige : Color.White;
                    dataGridView.Rows[i].DefaultCellStyle.BackColor = backColor;
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while loading and diplay table TuKyThuat", ex);
            }
        }
    }
}
