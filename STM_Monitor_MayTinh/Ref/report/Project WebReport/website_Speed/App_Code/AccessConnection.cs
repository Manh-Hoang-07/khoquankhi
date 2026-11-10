using System;
using System.Data;
using System.Configuration;
//using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
//using System.Xml.Linq;
using System.Data;
using System.Data.OleDb;

/// <summary>
/// Summary description for Class1
/// </summary>
public class AccessConnection
{
    public OleDbConnection conn = null;

    // Constructor
    public AccessConnection(string databaseLocation)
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
