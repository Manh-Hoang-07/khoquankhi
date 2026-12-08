using System;
using System.Collections.Generic;
using System.Linq;
using Pg;

namespace STM_AnNinh.Data.Repository
{
    /// <summary>Bố cục màn hình chính của một máy xử lý (tbl_machine_layouts).</summary>
    public class MachineLayoutRecord
    {
        public int MachineId { get; set; }
        public int GridRows { get; set; }
        public int GridCols { get; set; }
        /// <summary>Độ rộng vùng camera (%) – rongPanelCamera.</summary>
        public decimal PanelCameraPct { get; set; }
        /// <summary>Chiều cao vùng đối tượng (%) – caoPanelDoiTuong.</summary>
        public decimal PanelObjectPct { get; set; }
        /// <summary>Độ rộng cột khuôn mặt (%) – rongPanelKhuonMat.</summary>
        public decimal PanelFacePct { get; set; }
        /// <summary>Độ rộng cột biển số (%) – rongPanelBienSo.</summary>
        public decimal PanelPlatePct { get; set; }
    }

    /// <summary>Bố cục hiển thị theo máy xử lý; trước đây ở node LayoutHienThi của configFile\setting.config.</summary>
    public class MachineLayoutRepository
    {
        public const int MaxGrid = 8;

        readonly Db db;

        public MachineLayoutRepository(Db db)
        {
            this.db = db;
        }

        /// <summary>null nếu máy chưa có bố cục.</summary>
        public MachineLayoutRecord Get(int machineId)
        {
            return db.QueryFirstOrDefault<MachineLayoutRecord>(
                "select machine_id, grid_rows, grid_cols, panel_camera_pct, panel_object_pct, panel_face_pct, panel_plate_pct" +
                " from tbl_machine_layouts where machine_id = @machineId", new { machineId });
        }

        public void Save(MachineLayoutRecord l)
        {
            db.Execute(
                "insert into tbl_machine_layouts (machine_id, grid_rows, grid_cols, panel_camera_pct, panel_object_pct, panel_face_pct, panel_plate_pct, updated_at)" +
                " values (@MachineId, @GridRows, @GridCols, @PanelCameraPct, @PanelObjectPct, @PanelFacePct, @PanelPlatePct, now())" +
                " on conflict (machine_id) do update set grid_rows = excluded.grid_rows, grid_cols = excluded.grid_cols," +
                " panel_camera_pct = excluded.panel_camera_pct, panel_object_pct = excluded.panel_object_pct," +
                " panel_face_pct = excluded.panel_face_pct, panel_plate_pct = excluded.panel_plate_pct, updated_at = now()",
                l);
        }
    }

    /// <summary>
    /// Cấu hình riêng của từng máy xử lý dạng khóa/giá trị (tbl_machine_settings);
    /// khóa giống tên thuộc tính XML cũ trong node ViewSetting của configFile\setting.config.
    /// </summary>
    public class MachineSettingRepository
    {
        readonly Db db;

        public MachineSettingRepository(Db db)
        {
            this.db = db;
        }

        class Row
        {
            public string Key { get; set; }
            public string Value { get; set; }
        }

        public Dictionary<string, string> GetAll(int machineId)
        {
            return db.Query<Row>("select key, value from tbl_machine_settings where machine_id = @machineId", new { machineId })
                     .ToDictionary(r => r.Key, r => r.Value, StringComparer.Ordinal);
        }

        /// <summary>Ghi (thêm / cập nhật) các khóa trong một giao dịch; khóa không có trong values giữ nguyên.</summary>
        public void SaveAll(int machineId, IDictionary<string, string> values)
        {
            db.InTransaction(tx =>
            {
                foreach (KeyValuePair<string, string> kv in values)
                    tx.Execute(
                        "insert into tbl_machine_settings (machine_id, key, value, updated_at) values (@machineId, @key, @value, now())" +
                        " on conflict (machine_id, key) do update set value = excluded.value, updated_at = now()" +
                        " where tbl_machine_settings.value is distinct from excluded.value",
                        new { machineId, key = kv.Key, value = kv.Value });
            });
        }
    }
}
