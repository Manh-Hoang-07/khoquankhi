using System;
using System.Collections.Generic;
using System.Text;

namespace STM_AnNinh.Models.NguoiDung
{
    /// <summary>Vai trò (tbl_roles). Quyền là tập mã quyền thật trong tbl_permissions (vd. "employee.view").</summary>
    public class NhomUser
    {
        public NhomUser()
        {
            ID = 0;
            TenNhom = "";
            GhiChu = "";
            IsSystem = false;
            Permissions = new HashSet<string>();
        }

        public int ID { get; set; }
        public string TenNhom { get; set; }
        public string GhiChu { get; set; }
        public bool IsSystem { get; set; }
        public HashSet<string> Permissions { get; set; }

        public bool Has(string permissionCode)
        {
            return Permissions != null && Permissions.Contains(permissionCode);
        }
    }
}