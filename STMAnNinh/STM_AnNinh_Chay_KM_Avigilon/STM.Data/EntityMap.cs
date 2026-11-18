using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace STM.Data
{
    /// <summary>Gắn lớp với tên bảng.</summary>
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class TableAttribute : Attribute
    {
        public string Name { get; private set; }
        public TableAttribute(string name) { Name = name; }
    }

    /// <summary>Đặt tên cột khác quy ước snake_case cho 1 thuộc tính.</summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ColumnAttribute : Attribute
    {
        public string Name { get; private set; }
        public ColumnAttribute(string name) { Name = name; }
    }

    /// <summary>Ánh xạ lớp ↔ bảng, sinh sẵn các câu SQL CRUD (tham số hóa, tên cột đặt trong ngoặc kép).</summary>
    public sealed class EntityMap
    {
        public string Table { get; private set; }
        /// <summary>Thuộc tính ↔ cột, không gồm Id.</summary>
        public IReadOnlyList<KeyValuePair<string, string>> Columns { get; private set; }

        public string InsertSql { get; private set; }
        public string UpdateSql { get; private set; }
        public string SelectAllSql { get; private set; }
        public string SelectByIdSql { get; private set; }
        public string DeleteSql { get; private set; }

        static readonly ConcurrentDictionary<Type, EntityMap> cache = new ConcurrentDictionary<Type, EntityMap>();

        public static EntityMap For<T>() { return For(typeof(T)); }

        public static EntityMap For(Type t)
        {
            return cache.GetOrAdd(t, Build);
        }

        static EntityMap Build(Type t)
        {
            var ta = (TableAttribute)Attribute.GetCustomAttribute(t, typeof(TableAttribute));
            if (ta == null) throw new InvalidOperationException(t.Name + " thiếu [Table]");
            if (t.GetProperty("Id") == null) throw new InvalidOperationException(t.Name + " thiếu thuộc tính Id");

            var cols = new List<KeyValuePair<string, string>>();
            foreach (PropertyInfo p in t.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (p.Name == "Id") continue;
                var ca = (ColumnAttribute)Attribute.GetCustomAttribute(p, typeof(ColumnAttribute));
                cols.Add(new KeyValuePair<string, string>(p.Name, ca != null ? ca.Name : ToSnake(p.Name)));
            }

            var m = new EntityMap { Table = ta.Name, Columns = cols };
            string names = string.Join(", ", cols.Select(c => "\"" + c.Value + "\""));
            string values = string.Join(", ", cols.Select(c => "@" + c.Key));
            string all = "id, " + string.Join(", ", cols.Select(c => "\"" + c.Value + "\""));
            m.InsertSql = "insert into " + m.Table + " (" + names + ") values (" + values + ")";
            m.UpdateSql = "update " + m.Table + " set " + string.Join(", ", cols.Select(c => "\"" + c.Value + "\" = @" + c.Key)) + " where id = @Id";
            m.SelectAllSql = "select " + all + " from " + m.Table + " order by id";
            m.SelectByIdSql = "select " + all + " from " + m.Table + " where id = @id";
            m.DeleteSql = "delete from " + m.Table + " where id = @id";
            return m;
        }

        /// <summary>FullName → full_name, IsBlacklist → is_blacklist.</summary>
        public static string ToSnake(string name)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < name.Length; i++)
            {
                char c = name[i];
                if (char.IsUpper(c) && i > 0) sb.Append('_');
                sb.Append(char.ToLowerInvariant(c));
            }
            return sb.ToString();
        }
    }
}
