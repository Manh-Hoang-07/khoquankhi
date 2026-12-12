using System;
using System.Collections.Generic;
using Pg;
using STM_Monitor.Core.Machine;

namespace STM_Monitor.Data.Repository
{
    /// <summary>Trạng thái một máy giám sát ghi vào tbl_monitored_computers (các chuỗi trạng thái giữ nguyên như bản cũ).</summary>
    public class MonitorStatus
    {
        public string Cpu, Ram, Download, Upload, SsdDisk, DataDisk;
        public string Software1Name, Software1Status, Software2Name, Software2Status, Software3Name, Software3Status;
    }

    /// <summary>
    /// Phần mềm giám sát chỉ ghi đúng hai thứ vào CSDL dùng chung với STM_CanhBao_Server:
    /// cập nhật trạng thái máy (tbl_monitored_computers) và thêm cảnh báo (tbl_computer_alerts).
    /// Thời gian lấy theo đồng hồ của máy chủ PostgreSQL (localtimestamp) để không phụ thuộc giờ máy giám sát.
    /// </summary>
    public class MonitorRepository
    {
        readonly Db db;
        public MonitorRepository(Db db) { this.db = db; }

        /// <summary>Cập nhật trạng thái máy theo mã số. Trả số dòng được sửa (0 = máy chưa được khai báo ở STM_CanhBao_Server/Client).</summary>
        public int UpdateStatus(int computerCode, MonitorStatus s)
        {
            return db.Execute(
                "update tbl_monitored_computers set updated_at = localtimestamp, " +
                "cpu_status = @cpu, ram_status = @ram, download_status = @down, upload_status = @up, ssd_disk_status = @ssd, data_disk_status = @data, " +
                "software1_name = @n1, software1_status = @s1, software2_name = @n2, software2_status = @s2, software3_name = @n3, software3_status = @s3 " +
                "where computer_code = @code",
                new
                {
                    code = computerCode, cpu = s.Cpu, ram = s.Ram, down = s.Download, up = s.Upload, ssd = s.SsdDisk, data = s.DataDisk,
                    n1 = s.Software1Name, s1 = s.Software1Status, n2 = s.Software2Name, s2 = s.Software2Status, n3 = s.Software3Name, s3 = s.Software3Status
                });
        }

        /// <summary>Thêm cảnh báo phần cứng/phần mềm của máy (không có cảnh báo IP: máy tự báo thì IP đang tốt).</summary>
        public void InsertAlert(string computerIp, int computerCode, string computerName, bool isHardwareAlert, string hardwareReason, bool isSoftwareAlert, string softwareReason)
        {
            db.Execute(
                "insert into tbl_computer_alerts (alert_time, computer_ip, computer_code, computer_name, direction_description, " +
                "is_hardware_alert, hardware_alert_reason, is_software_alert, software_alert_reason, is_ip_alert, ip_alert_reason) " +
                "values (localtimestamp, @ip, @code, @name, '', @hw, @hwr, @sw, @swr, false, '')",
                new { ip = computerIp, code = computerCode, name = computerName, hw = isHardwareAlert, hwr = Cut(hardwareReason), sw = isSoftwareAlert, swr = Cut(softwareReason) });
        }

        // cột lý do cảnh báo là varchar(255)
        static string Cut(string s)
        {
            s = s ?? "";
            return s.Length <= 255 ? s : s.Substring(0, 252) + "...";
        }

        bool hasDiskTable;

        /// <summary>Ghi đè danh sách ổ đĩa của máy. Bỏ qua nếu CSDL chưa có bảng tbl_computer_disks (CSDL cũ).</summary>
        public void SaveDisks(int computerCode, List<DiskStatus> disks)
        {
            if (computerCode <= 0) return;
            if (!hasDiskTable)
            {
                hasDiskTable = db.Scalar<bool>("select to_regclass('tbl_computer_disks') is not null");
                if (!hasDiskTable) return;
            }

            db.InTransaction(tx =>
            {
                tx.Execute("delete from tbl_computer_disks where computer_code = @code", new { code = computerCode });
                for (int i = 0; i < disks.Count; i++)
                {
                    DiskStatus d = disks[i];
                    tx.Execute(
                        "insert into tbl_computer_disks (computer_code, sort_order, disk_kind, disk_name, total_gb, free_gb, health, status_text, is_warning, updated_at) " +
                        "values (@code, @order, @kind, @name, @total, @free, @health, @text, @warning, localtimestamp)",
                        new
                        {
                            code = computerCode, order = i, kind = d.Kind, name = d.Name ?? "",
                            total = (decimal?)d.TotalGb, free = (decimal?)d.FreeGb, health = d.Health ?? "", text = d.Text ?? "", warning = d.Warning
                        });
                }
            });
        }
    }
}
