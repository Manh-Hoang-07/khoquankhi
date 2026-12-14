using System;
using STM_Monitor.Core.Logging;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using STM_Monitor.Core;
using STM_Monitor.Core.Common;
using STM_Monitor.Core.Stores;
using STM_Monitor.Integration.Camera;

namespace STM_Monitor.Forms.Setup.General
{
    public partial class frmOption : Form
    {
        public frmOption()
        {
            InitializeComponent();
        }

        private void frmOption_Load(object sender, EventArgs e)
        {
            LoadElasticsearch();
            try
            {
                chkTuDongKhoiDongLaiMT.Checked = AppState.configs.isTuDongKhoiDongLaiMayTinh;
                panelRestart.Enabled = AppState.configs.isTuDongKhoiDongLaiMayTinh;
                chkT2.Checked = AppState.configs.ngayKhoiDongLai[0];
                chkT3.Checked = AppState.configs.ngayKhoiDongLai[1];
                chkT4.Checked = AppState.configs.ngayKhoiDongLai[2];
                chkT5.Checked = AppState.configs.ngayKhoiDongLai[3];
                chkT6.Checked = AppState.configs.ngayKhoiDongLai[4];
                chkT7.Checked = AppState.configs.ngayKhoiDongLai[5];
                chkCN.Checked = AppState.configs.ngayKhoiDongLai[6];
                dtpTimeKhoiDongLai.Value = AppState.configs.gioKhoiDongLai;

                chkAutoBackupES.Checked = AppState.configs.isTuDongBackUpES;
                panelES.Enabled = AppState.configs.isTuDongBackUpES;
                chkT2ES.Checked = AppState.configs.ngayBackUpES[0];
                chkT3ES.Checked = AppState.configs.ngayBackUpES[1];
                chkT4ES.Checked = AppState.configs.ngayBackUpES[2];
                chkT5ES.Checked = AppState.configs.ngayBackUpES[3];
                chkT6ES.Checked = AppState.configs.ngayBackUpES[4];
                chkT7ES.Checked = AppState.configs.ngayBackUpES[5];
                chkCNES.Checked = AppState.configs.ngayBackUpES[6];
                dtpTimeAutoBackupES.Value = AppState.configs.gioBackUpES;
                txtInputES.Text = AppState.configs.inputES;
                txtOutputES.Text = AppState.configs.outputES;
                numSoNgayLuuTruBackup.Value = AppState.configs.soNgayLuuTruBackup;

                chkGiamSatPMBiTreo1.Checked = AppState.configs.isGiamSatPMKhiBiTreo1;
                chkBatPMKhiKhongChay1.Checked = AppState.configs.isBatPMKhiKhongChay1;
                txtTenPM1.Text = AppState.configs.tenPhanMem1;
                txtTenFullPM1.Text = AppState.configs.duongDanPM1;
                txtTenPhanMemLuuSQL1.Text = AppState.configs.tenPhanMemLuuSQL1;

                chkGiamSatPMBiTreo2.Checked = AppState.configs.isGiamSatPMKhiBiTreo2;
                chkBatPMKhiKhongChay2.Checked = AppState.configs.isBatPMKhiKhongChay2;
                txtTenPM2.Text = AppState.configs.tenPhanMem2;
                txtTenFullPM2.Text = AppState.configs.duongDanPM2;
                txtTenPhanMemLuuSQL2.Text = AppState.configs.tenPhanMemLuuSQL2;

                chkGiamSatPMBiTreo3.Checked = AppState.configs.isGiamSatPMKhiBiTreo3;
                chkBatPMKhiKhongChay3.Checked = AppState.configs.isBatPMKhiKhongChay3;
                txtTenPM3.Text = AppState.configs.tenPhanMem3;
                txtTenFullPM3.Text = AppState.configs.duongDanPM3;
                txtTenPhanMemLuuSQL3.Text = AppState.configs.tenPhanMemLuuSQL3;

                numNguongGS.Value = AppState.configs.nguongGS;
                chkSetDoPhanGiai.Checked = AppState.configs.isSetDoPhanGiai;
                numChieuRong.Value = AppState.configs.chieuRong;
                numChieuCao.Value = AppState.configs.chieuCao;

                chkTuDongDongBoThoiGianCamera.Checked = AppState.configs.isDongBoThoiGianCamera;
                numSoLanDemKhoiDongLaiPhanMem.Value = AppState.configs.soLanDemKhoiDongPhanMem;

                chkTuDongXoaFolderVideo.Checked = AppState.configs.isTuDongXoaFolderVideo;
                txtFolderXoaVideo.Text = AppState.configs.tenFolderVideo;

                chkTuDongXoaFolderVideo2.Checked = AppState.configs.isTuDongXoaFolderVideo2;
                txtFolderXoaVideo2.Text = AppState.configs.tenFolderVideo2;

                chkTuDongXoaFolderAnh.Checked = AppState.configs.isTuDongXoaFolderAnh;
                txtFolderXoaAnh.Text = AppState.configs.tenFolderAnh;
                numDungLuongXoaTran.Value = AppState.configs.dungLuongXoaTran;

                chkTuDongXoaFolderAnh2.Checked = AppState.configs.isTuDongXoaFolderAnh2;
                txtFolderXoaAnh2.Text = AppState.configs.tenFolderAnh2;
                numDungLuongXoaTran2.Value = AppState.configs.dungLuongXoaTran2;

                chkTuDongXoaFolderAnh3.Checked = AppState.configs.isTuDongXoaFolderAnh3;
                txtFolderXoaAnh3.Text = AppState.configs.tenFolderAnh3;
                numDungLuongXoaTran3.Value = AppState.configs.dungLuongXoaTran3;
                chkXoaTranIndexES.Checked = AppState.configs.isXoaTranIndexES;
                chkDongPMKhiNotResponding.Checked = AppState.configs.isDongPMKhiNotResponding;
                //điều khiển hồng ngoại
                chkEnableIRControl.Checked = AppState.configs.enableIRControl;
                dtpTimeStartIRControl.Value = AppState.configs.timeStartIR;
                dtpTimeStopIRControl.Value = AppState.configs.timeStopIR;
                dtpTimeStartIRControl.Enabled = dtpTimeStopIRControl.Enabled = chkEnableIRControl.Checked;

                numMaSoMayTinh.Value = AppState.configs.masoMayTinh;
                txtIPMayTinh.Text = AppState.configs.IPMayTinh;
                txtTenMayTinh.Text = AppState.configs.TenMayTinh;
                chkGiamSatCPURam.Checked = AppState.configs.isGiamSatCPURam;
                chkGiamSatDiskSSD.Checked = AppState.configs.isGiamSatDiskSSD;
                chkGiamSatDiskData.Checked = AppState.configs.isGiamSatDiskData;
                chkGiamSatBangThongMang.Checked = AppState.configs.isGiamSatBangThongMang;

                //hiện danh sách tên card mạng
                PerformanceCounterCategory category = new PerformanceCounterCategory("Network Interface");
                string[] instancename = category.GetInstanceNames();

                string tenCardMang_ = "";
          
                foreach (string name in instancename)
                {
                    //Console.WriteLine(name);
                    //MessageBox.Show(name);
                    cbxTenCardMang.Items.Add(name);
                    if (name.ToUpper().Contains("ETHERNET") || !name.ToUpper().Contains("WI-FI"))
                    {
                        tenCardMang_ = name;
                    }
                }
                tenCardMang_ = STM_Monitor.Core.Machine.NetworkCard.Resolve(tenCardMang_);   // mặc định là card đang dùng
                if (AppState.configs.tenCardMang == "" || (cbxTenCardMang.Items.Count > 0 && !cbxTenCardMang.Items.Contains(AppState.configs.tenCardMang)))
                    AppState.configs.tenCardMang = tenCardMang_;

                if (cbxTenCardMang.Items.Count > 0 && AppState.configs.tenCardMang != "")
                {
                    cbxTenCardMang.Text = AppState.configs.tenCardMang;
                }
             
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong frmOption", ex);
            }
            

            
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            AppState.configs.isTuDongKhoiDongLaiMayTinh = chkTuDongKhoiDongLaiMT.Checked;
            AppState.configs.ngayKhoiDongLai[0] = chkT2.Checked;
            AppState.configs.ngayKhoiDongLai[1] = chkT3.Checked;
            AppState.configs.ngayKhoiDongLai[2] = chkT4.Checked;
            AppState.configs.ngayKhoiDongLai[3] = chkT5.Checked;
            AppState.configs.ngayKhoiDongLai[4] = chkT6.Checked;
            AppState.configs.ngayKhoiDongLai[5] = chkT7.Checked;
            AppState.configs.ngayKhoiDongLai[6] = chkCN.Checked;
            AppState.configs.gioKhoiDongLai = dtpTimeKhoiDongLai.Value;

            AppState.configs.isTuDongBackUpES = chkAutoBackupES.Checked;
            AppState.configs.ngayBackUpES[0] = chkT2ES.Checked;
            AppState.configs.ngayBackUpES[1] = chkT3ES.Checked;
            AppState.configs.ngayBackUpES[2] = chkT4ES.Checked;
            AppState.configs.ngayBackUpES[3] = chkT5ES.Checked;
            AppState.configs.ngayBackUpES[4] = chkT6ES.Checked;
            AppState.configs.ngayBackUpES[5] = chkT7ES.Checked;
            AppState.configs.ngayBackUpES[6] = chkCNES.Checked;
            AppState.configs.gioBackUpES = dtpTimeAutoBackupES.Value;
            AppState.configs.inputES = txtInputES.Text;
            AppState.configs.outputES = txtOutputES.Text;
            AppState.configs.soNgayLuuTruBackup = (int)numSoNgayLuuTruBackup.Value;

            AppState.configs.isGiamSatPMKhiBiTreo1 = chkGiamSatPMBiTreo1.Checked;
            AppState.configs.tenPhanMem1 = txtTenPM1.Text;
            AppState.configs.isBatPMKhiKhongChay1 = chkBatPMKhiKhongChay1.Checked;
            AppState.configs.duongDanPM1 = txtTenFullPM1.Text;      
            AppState.configs.tenPhanMemLuuSQL1 = txtTenPhanMemLuuSQL1.Text;


            AppState.configs.isGiamSatPMKhiBiTreo2 = chkGiamSatPMBiTreo2.Checked;
            AppState.configs.tenPhanMem2 = txtTenPM2.Text;
            AppState.configs.isBatPMKhiKhongChay2 = chkBatPMKhiKhongChay2.Checked;
            AppState.configs.duongDanPM2 = txtTenFullPM2.Text;      
            AppState.configs.tenPhanMemLuuSQL2 = txtTenPhanMemLuuSQL2.Text;

            AppState.configs.isGiamSatPMKhiBiTreo3 = chkGiamSatPMBiTreo3.Checked;
            AppState.configs.tenPhanMem3 = txtTenPM3.Text;
            AppState.configs.isBatPMKhiKhongChay3 = chkBatPMKhiKhongChay3.Checked;
            AppState.configs.duongDanPM3 = txtTenFullPM3.Text;          
            AppState.configs.tenPhanMemLuuSQL3 = txtTenPhanMemLuuSQL3.Text;

            AppState.configs.nguongGS = (long)numNguongGS.Value;
            AppState.configs.isSetDoPhanGiai = chkSetDoPhanGiai.Checked;
            AppState.configs.chieuRong = (Int32)numChieuRong.Value;
            AppState.configs.chieuCao = (Int32)numChieuCao.Value;
            AppState.configs.isDongBoThoiGianCamera = chkTuDongDongBoThoiGianCamera.Checked;
            AppState.configs.soLanDemKhoiDongPhanMem = (int)numSoLanDemKhoiDongLaiPhanMem.Value;

            AppState.configs.isTuDongXoaFolderVideo = chkTuDongXoaFolderVideo.Checked;
            AppState.configs.tenFolderVideo = txtFolderXoaVideo.Text;

            AppState.configs.isTuDongXoaFolderVideo2 = chkTuDongXoaFolderVideo2.Checked;
            AppState.configs.tenFolderVideo2 = txtFolderXoaVideo2.Text;

            AppState.configs.isTuDongXoaFolderAnh = chkTuDongXoaFolderAnh.Checked;
            AppState.configs.tenFolderAnh = txtFolderXoaAnh.Text;
            AppState.configs.dungLuongXoaTran = (int)numDungLuongXoaTran.Value;

            AppState.configs.isTuDongXoaFolderAnh2 = chkTuDongXoaFolderAnh2.Checked;
            AppState.configs.tenFolderAnh2 = txtFolderXoaAnh2.Text;
            AppState.configs.dungLuongXoaTran2 = (int)numDungLuongXoaTran2.Value;

            AppState.configs.isTuDongXoaFolderAnh3 = chkTuDongXoaFolderAnh3.Checked;
            AppState.configs.tenFolderAnh3 = txtFolderXoaAnh3.Text;
            AppState.configs.dungLuongXoaTran3 = (int)numDungLuongXoaTran3.Value;
            AppState.configs.isXoaTranIndexES = chkXoaTranIndexES.Checked;
            AppState.configs.isDongPMKhiNotResponding = chkDongPMKhiNotResponding.Checked;
            //dieu khien den hong ngoai
            AppState.configs.enableIRControl = chkEnableIRControl.Checked;
            AppState.configs.timeStartIR = dtpTimeStartIRControl.Value;
            AppState.configs.timeStopIR = dtpTimeStopIRControl.Value;

            AppState.configs.masoMayTinh = (int)numMaSoMayTinh.Value;
            AppState.configs.IPMayTinh = txtIPMayTinh.Text;
            AppState.configs.TenMayTinh = txtTenMayTinh.Text;
            AppState.configs.isGiamSatCPURam = chkGiamSatCPURam.Checked;
            AppState.configs.isGiamSatDiskSSD = chkGiamSatDiskSSD.Checked;
            AppState.configs.isGiamSatDiskData = chkGiamSatDiskData.Checked;
            AppState.configs.isGiamSatBangThongMang = chkGiamSatBangThongMang.Checked;
            AppState.configs.tenCardMang = cbxTenCardMang.Text;
            AppState.configs.SaveSetting();
            SaveElasticsearch();
        }

        // mục elasticsearch của connections.json
        ElasticsearchConnection savedElasticsearch;

        private void LoadElasticsearch()
        {
            string error;
            AppConnections connections = ConnectionStore.Load(out error);
            savedElasticsearch = connections != null && connections.Elasticsearch != null ? connections.Elasticsearch : new ElasticsearchConnection();
            txtElasticUri.Text = savedElasticsearch.Uri;
            txtElasticUser.Text = savedElasticsearch.Username;
            txtElasticFingerprint.Text = savedElasticsearch.CertificateFingerprint;
        }

        private void SaveElasticsearch()
        {
            var input = new ElasticsearchConnection
            {
                Uri = txtElasticUri.Text.Trim(),
                Username = txtElasticUser.Text.Trim(),
                Password = ConnectionStore.Protect(txtElasticPassword.Text),
                CertificateFingerprint = txtElasticFingerprint.Text.Trim(),
            };
            // để trống = giữ mật khẩu cũ, chỉ khi địa chỉ và tài khoản không đổi
            if (txtElasticPassword.Text == "" && input.Uri == savedElasticsearch.Uri && input.Username == savedElasticsearch.Username)
                input.Password = savedElasticsearch.Password;
            if (input.Uri == savedElasticsearch.Uri && input.Username == savedElasticsearch.Username
                && input.Password == savedElasticsearch.Password && input.CertificateFingerprint == savedElasticsearch.CertificateFingerprint)
                return;   // không đổi thì không ghi file kết nối

            try
            {
                string error;
                AppConnections connections = ConnectionStore.Load(out error);
                // file hỏng thì không ghi đè, tránh mất kết nối CSDL đang khai
                if (error != null) throw new InvalidOperationException(error);
                connections = connections ?? new AppConnections();
                connections.Elasticsearch = input;
                ConnectionStore.Save(connections);
                savedElasticsearch = input;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không lưu được cấu hình ElasticSearch", ex);
                MessageBox.Show("Không lưu được cấu hình ElasticSearch: " + ex.Message);
            }
        }

        private void btnBrowse1_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string duongDan = openFileDialog.FileName;
                txtTenPM1.Text = duongDan.Substring(duongDan.LastIndexOf("\\") + 1);
                txtTenPM1.Text = txtTenPM1.Text.Substring(0, txtTenPM1.Text.Length - 4);
                txtTenFullPM1.Text = duongDan;
            }
        }

        private void chkTuDongKhoiDongLaiMT_CheckedChanged(object sender, EventArgs e)
        {
            panelRestart.Enabled = chkTuDongKhoiDongLaiMT.Checked;
        }

        private void btnBrowse2_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string duongDan = openFileDialog.FileName;
                txtTenPM2.Text = duongDan.Substring(duongDan.LastIndexOf("\\") + 1);
                txtTenPM2.Text = txtTenPM2.Text.Substring(0, txtTenPM2.Text.Length - 4);
                txtTenFullPM2.Text = duongDan;
            }
        }

        private void btnBrowse3_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string duongDan = openFileDialog.FileName;
                txtTenPM3.Text = duongDan.Substring(duongDan.LastIndexOf("\\") + 1);
                txtTenPM3.Text = txtTenPM3.Text.Substring(0, txtTenPM3.Text.Length - 4);
                txtTenFullPM3.Text = duongDan;
            }
        }

        private void chkAutoBackupES_CheckedChanged(object sender, EventArgs e)
        {
            panelES.Enabled = !panelES.Enabled;
        }

        private void btnTestBackup_Click(object sender, EventArgs e)
        {
            AppState.configs.inputES = txtInputES.Text;
            AppState.configs.outputES = txtOutputES.Text;

            AppState.configs.isTestBackupES = true;
            string tenFolderBackup = AppState.configs.inputES.Substring(AppState.configs.inputES.LastIndexOf("\\") + 1);
            string output = AppState.configs.outputES + "\\" + DateTime.Now.ToString("yyyy_MM_dd");
            output = output + "\\" + tenFolderBackup;
            MessageBox.Show("Kiểm tra tại " + output);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                //string command = "xcopy " + configs.inputES + " " + output + " /c /s";
                string command = "Remove-Item " + txtInputES.Text + " -Force -Recurse";

                var startInfo = new ProcessStartInfo()
                {
                    FileName = "powershell.exe",
                    //Arguments = $"-NoProfile -ExecutionPolicy ByPass -File \"{ps1File}\"",
                    Arguments = $"-NoProfile -ExecutionPolicy ByPass -command " + command,
                    CreateNoWindow = true,
                    UseShellExecute = false
                };
                Process.Start(startInfo);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void chkEnableIRControl_CheckedChanged(object sender, EventArgs e)
        {
            dtpTimeStartIRControl.Enabled = dtpTimeStopIRControl.Enabled = chkEnableIRControl.Checked;
        }

        private void btnStartIR_Click(object sender, EventArgs e)
        {
            InfraredControl.batHongNgoai();
        }

        private void btnStopIR_Click(object sender, EventArgs e)
        {
            InfraredControl.tatHongNgoai();
        }
    }
}