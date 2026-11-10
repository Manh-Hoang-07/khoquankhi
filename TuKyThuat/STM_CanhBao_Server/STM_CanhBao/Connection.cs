using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.OleDb;

namespace STM_CanhBao
{
    public class Connection
    {
        public OleDbConnection conn = null;

        // Constructor
        public Connection(string databaseLocation)
        {
            conn = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source='" + databaseLocation + "';Persist Security Info=True;Jet OLEDB:Database Password=spthai");
        }

        // Open connection
        public bool Open()
        {
            try
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                conn.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Closed connection
        public void Close()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
                conn.Dispose();
            }
        }
    }
}
