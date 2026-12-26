using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;
using Pg;

namespace STM_KhaiThac_AnNinh.Data.Repository
{
    /// <summary>Bảng tbl_options: đúng 1 dòng (id = 0). Lỗi DB được ném lên.</summary>
    public class OptionRepository
    {
        static readonly Regex ColumnName = new Regex("^[a-z][a-z0-9_]*$", RegexOptions.Compiled);
        readonly Db db;

        public OptionRepository(Db db)
        {
            this.db = db;
        }

        /// <summary>Dòng cấu hình (0 hoặc 1 dòng).</summary>
        public DataTable GetTable()
        {
            return db.GetTable("select * from tbl_options where id = 0");
        }

        /// <summary>Ghi các cột trong từ điển (tên cột = khóa); giá trị luôn là tham số.</summary>
        public void Update(IDictionary<string, object> columns)
        {
            if (columns == null || columns.Count == 0) return;
            var sets = new List<string>();
            foreach (string c in columns.Keys)
            {
                if (!ColumnName.IsMatch(c)) throw new ArgumentException("Tên cột không hợp lệ: " + c);
                sets.Add(c + " = @" + c);
            }
            db.Execute("update tbl_options set " + string.Join(", ", sets) + " where id = 0", columns);
        }

        /// <summary>Đánh dấu thời điểm có thay đổi để các máy khác nạp lại (cũng đổi camera_updated_at nếu cameraToo).</summary>
        public void Touch(DateTime at, bool general)
        {
            if (general)
                db.Execute("update tbl_options set updated_at = @t, camera_updated_at = @t where id = 0", new { t = at });
            else
                db.Execute("update tbl_options set camera_updated_at = @t where id = 0", new { t = at });
        }

        /// <summary>updated_at, camera_updated_at.</summary>
        public DataTable GetUpdateTimes()
        {
            return db.GetTable("select updated_at, camera_updated_at from tbl_options where id = 0");
        }

        public DateTime? GetUpdatedAt()
        {
            return db.Scalar<DateTime?>("select updated_at from tbl_options where id = 0");
        }
    }

    /// <summary>Bảng tbl_company_infos: đúng 1 dòng (id = 0).</summary>
    public class CompanyInfoRepository
    {
        readonly Db db;

        public CompanyInfoRepository(Db db)
        {
            this.db = db;
        }

        public DataTable GetTable()
        {
            return db.GetTable("select * from tbl_company_infos where id = 0");
        }

        public void Update(string name, string address, string tel, string website, byte[] logo, string nameReport, string addressReport)
        {
            db.Execute("update tbl_company_infos set company_name = @name, company_address = @addr, company_tel = @tel, website = @web, " +
                       "logo_company_image = @logo, company_name_report = @nameRep, company_address_report = @addrRep where id = 0",
                new { name, addr = address, tel, web = website, logo, nameRep = nameReport, addrRep = addressReport });
        }
    }
}
