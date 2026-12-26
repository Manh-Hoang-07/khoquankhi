using System.Collections.Generic;

namespace Pg.Crud
{
    /// <summary>CRUD tổng quát cho một bảng phẳng; câu SQL sinh từ <see cref="EntityMap"/>, mọi giá trị đều là tham số. Lỗi được ném lên như <see cref="Db"/>.</summary>
    public class EntityRepository<T> where T : class
    {
        protected readonly Db Db;
        protected readonly EntityMap Map = EntityMap.For<T>();

        public EntityRepository(Db db)
        {
            Db = db;
        }

        public string TableName { get { return Map.Table; } }

        public List<T> GetAll()
        {
            return Db.Query<T>(Map.SelectAllSql);
        }

        /// <summary>Mọi dòng của bảng (mọi cột) dạng DataTable, sắp xếp theo id.</summary>
        public System.Data.DataTable GetAllTable()
        {
            return Db.GetTable("select * from " + Map.Table + " order by id");
        }

        public T Get(long id)
        {
            return Db.QueryFirstOrDefault<T>(Map.SelectByIdSql, new { id });
        }

        /// <summary>Thêm dòng mới, trả id mới.</summary>
        public long Insert(T entity)
        {
            return Db.Scalar<long>(Map.InsertSql + " returning id", entity);
        }

        public bool Update(T entity)
        {
            return Db.Execute(Map.UpdateSql, entity) > 0;
        }

        public bool Delete(long id)
        {
            return Db.Execute(Map.DeleteSql, new { id }) > 0;
        }

        public long Count()
        {
            return Db.Scalar<long>("select count(*) from " + Map.Table);
        }
    }
}
