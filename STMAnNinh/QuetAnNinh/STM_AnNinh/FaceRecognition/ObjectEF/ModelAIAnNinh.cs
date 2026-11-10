using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace STM_AnNinh
{
    public partial class ModelAIAnNinh : DbContext
    {
        //public ModelAIAnNinh() : base("name=ModelAIAnNinh") // Sử dụng chuỗi kết nối từ cấu hình
        //{
        //}
        public ModelAIAnNinh(string dbContextOptions) : base(dbContextOptions)
        {
        }

        public virtual DbSet<tblCamera> tblCameras { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
        }
    }
}
