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
    /// <summary>Danh sách máy tính cần giám sát: tìm kiếm + nút Thêm ở trên, Sửa/Xóa là icon trên từng dòng (cùng kiểu app Avigilon).</summary>
    public partial class frmMayTinhGiamSats : Form
    {
        public bool isCoThayDoi = false;

        public frmMayTinhGiamSats()
        {
            InitializeComponent();
            AppTheme.SetActionIcon(colEdit, AppTheme.EditBitmap, "Sửa máy tính");
            AppTheme.SetActionIcon(colDelete, AppTheme.DeleteBitmap, "Xóa máy tính");
            AppTheme.EnableActionColumns(dataGridView);
            AppTheme.SetPlaceholder(txtSearch, "Tìm theo mã số, tên máy, IP...");
        }

        private void frmCustomers_Load(object sender, EventArgs e)
        {
            ComputerService.LoadMayTinhGiamSat();
            HienThi();
        }

        private void HienThi()
        {
            DisplayMayTinhGiamSat(dataGridView);
            ListFilter.Apply(dataGridView, txtSearch.Text);
            dataGridView.ClearSelection();
            AppTheme.ShowCount(lblCount, dataGridView, "máy tính");
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ListFilter.Apply(dataGridView, txtSearch.Text);
            AppTheme.ShowCount(lblCount, dataGridView, "máy tính");
        }

        private MayTinhObject MayAt(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dataGridView.RowCount) return null;
            int id = Convert.ToInt32(dataGridView.Rows[rowIndex].Cells["ID"].Value);
            return ComputerService.mayTinhs.GetMayTinhByID(id);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmMayTinhGiamSat frm = new frmMayTinhGiamSat();
            if (frm.ShowDialog(this) != DialogResult.OK) return;
            if (ComputerService.AddMayTinhGiamSat(frm.MayTinhGS))
            {
                isCoThayDoi = true;
                ComputerService.LoadMayTinhGiamSat();
                HienThi();
            }
            else
                MessageBox.Show("Lỗi thêm máy tính giám sát", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void EditRow(int rowIndex)
        {
            MayTinhObject mayTinh = MayAt(rowIndex);
            if (mayTinh == null) return;
            frmMayTinhGiamSat frm = new frmMayTinhGiamSat();
            frm.MayTinhGS = mayTinh;
            if (frm.ShowDialog(this) == DialogResult.OK && ComputerService.EditMayTinhGiamSat(mayTinh, frm.MayTinhGS))
            {
                isCoThayDoi = true;
                HienThi();
            }
        }

        private void DeleteRow(int rowIndex)
        {
            MayTinhObject mayTinh = MayAt(rowIndex);
            if (mayTinh == null) return;
            frmQuestion frm = new frmQuestion();
            frm.Message = "Bạn muốn xóa máy tính này?";
            if (frm.ShowDialog() != DialogResult.OK) return;
            if (ComputerService.DeleteMayTinhGiamSat(mayTinh))
            {
                isCoThayDoi = true;
                ComputerService.LoadMayTinhGiamSat();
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

        // display máy tính giám sát
        private void DisplayMayTinhGiamSat(DataGridView dataGridView)
        {
            try
            {
                dataGridView.Rows.Clear();
                List<MonitoredComputerRecord> list = AppState.configs.Repo.Computers.GetAllByCode();
                Color backColor = Color.White;
                for (int i = 0; i < list.Count; i++)
                {
                    MonitoredComputerRecord m = list[i];
                    int num = i + 1;
                    string masoString = "MÁY TÍNH " + m.ComputerCode;

                    dataGridView.Rows.Add(num.ToString(), m.Id.ToString(), masoString, m.ComputerName, m.ComputerIp);

                    if (i % 2 == 0)
                        backColor = Color.Beige;
                    else
                        backColor = Color.White;

                    dataGridView.Rows[i].DefaultCellStyle.BackColor = backColor;
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while loading and diplay table MayTinhGiamSat", ex);
            }
        }
    }
}
