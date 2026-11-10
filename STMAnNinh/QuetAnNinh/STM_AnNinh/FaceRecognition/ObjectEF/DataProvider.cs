using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM_AnNinh
{
    public class DataProvider
    {
        private ModelAIAnNinh _Entities = null;

        public ModelAIAnNinh Entities
        {
            get
            {
                if (_Entities == null)
                {
                    _Entities = new ModelAIAnNinh(Configuration.connectionString);
                }

                return _Entities;
            }
        }
        public static bool CheckConnect()
        {
            string connectionString = Configuration.ConString;

            SqlConnectionStringBuilder scb = new SqlConnectionStringBuilder(connectionString);
            scb.ConnectTimeout = 1;
            try
            {
                using (SqlConnection connection = new SqlConnection(scb.ToString()))
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception)
            {
                return false; // Kết nối thất bại
            }

        }
    }
}
