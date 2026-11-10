using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using System.Data;
using System.Text;

public partial class Default2 : System.Web.UI.Page
{
    AccessConnection connection;
    int ID = 0;
    StringBuilder msgbox = new StringBuilder();

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnEdit_Click(object sender, EventArgs e)
    {
        PasswordOld.Attributes.Add("value",PasswordOld.Text);
        PasswordNew.Attributes.Add("value", PasswordNew.Text);
        Password.Attributes.Add("value", Password.Text);

        if ((LoginNew.Text != "") && (PasswordNew.Text!=""))
        {
            bool Authenticated = false;
            Authenticated = checkLogin(LoginOld.Text, PasswordOld.Text);
            if (Authenticated == true)
            {
                if (PasswordNew.Text == Password.Text)
                {
                    //Response.Redirect("Default.aspx");
                    if (ExecuteCommand("update tblUser set Login = '" + LoginNew.Text + "', [Password] = '" + PasswordNew.Text + "' where ID = " + ID + ""))
                    {
                        MessageBox("Thay đổi thành công");
                    }
                }
                else
                {
                    MessageBox("Mật khẩu mới không giống nhau");
                }
            }
            else
            {
                MessageBox("Tên đăng nhập hoặc mặt khẩu nhập không đúng");
            }
        }
        else
        {
            MessageBox("Đề nghị nhập vào tên đăng nhập và mật khẩu mới");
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
                    ID = Convert.ToByte(dtr["ID"].ToString());
                    boolReturnValue = true;
                }
            }

        }
        return boolReturnValue;
    }

    private void MessageBox(string Message)
    {
        Guid Key = Guid.NewGuid();
        string K = Key.ToString().Replace("-", "");
        Page.ClientScript.RegisterStartupScript(this.GetType(), K, "alert('" + Message + "');", true);
    }

    // execute command
    public bool ExecuteCommand(string commandString)
    {
        OleDbCommand cmd = new OleDbCommand(commandString, connection.conn);
        try
        {
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
    }
}