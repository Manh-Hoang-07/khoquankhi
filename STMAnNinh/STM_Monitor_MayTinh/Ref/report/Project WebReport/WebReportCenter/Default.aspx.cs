using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using System.Data;
using System.Configuration;  

public partial class _Default : System.Web.UI.Page
{

    AccessConnection connection;
    public static config configLogin = new config();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            configLogin.LoadAppSettingFile();

            if (configLogin.rememberLogin == true)
            {
                cbxRemember.Checked = true;
                Login.Text = configLogin.login;
                Password.Attributes.Add("value", configLogin.password);
            }
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        Password.Attributes.Add("value", Password.Text);

        if (cbxRemember.Checked)
        {
            configLogin.rememberLogin = true;
            configLogin.login = Login.Text;
            configLogin.password = Password.Text;
            configLogin.SaveAppSettingFile();
        }
        if (!cbxRemember.Checked)
        {
            configLogin.rememberLogin = false;
            configLogin.SaveAppSettingFile();
        }

        bool Authenticated = false;
        Authenticated = checkLogin(Login.Text, Password.Text);
        if (Authenticated == true)
        {
            Panel1.Visible = false;
            Panel2.Visible = true;
        }
        else
        {
            lblCheck.Visible = true;
        }


    }

    private bool checkLogin(string UserName, string Password)
    {
        bool boolReturnValue = false;
        // Insert code that implements a site-specific custom 
        // authentication method here.
        // This example implementation always returns false.

        string databasePath = System.Web.HttpContext.Current.Server.MapPath("Login.mdb");

        connection = new AccessConnection(databasePath);

        connection.Open();
        string commandString = "select * from tblUser";
        OleDbDataAdapter dataAdapter = new OleDbDataAdapter(commandString, connection.conn);
        DataSet dataSet = new DataSet();

        int numRows = dataAdapter.Fill(dataSet);
        if (numRows > 0)
        {
            for (int index = 0; index < numRows; index++)
            {
                DataRow dtr = dataSet.Tables[0].Rows[index];
                if ((UserName == dtr["Login"].ToString()) & (Password == dtr["Password"].ToString()))
                {
                    boolReturnValue = true;
                }
            }
        }
        return boolReturnValue;
    }

}