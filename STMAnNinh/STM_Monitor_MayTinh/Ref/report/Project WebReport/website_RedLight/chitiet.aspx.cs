using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using System.Data;
using System.IO;

public partial class chitiet : System.Web.UI.Page
{
    public static config configData = new config();
    AccessConnection connection;
    string databasePath = System.Configuration.ConfigurationManager.ConnectionStrings["databasePath"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            
            configData.LoadAppSettingFile();

            ReadData();

        }

    }

    // Read database
    string adress = System.Configuration.ConfigurationManager.ConnectionStrings["adress"].ConnectionString;
    public void ReadData()
    {
        connection = new AccessConnection(databasePath);
        connection.Open();

        //string commandString = "select * from tblEvent " + "where EventDateTime <= #" + DateTime.Now + "# order by ID";
        string commandString = "select * from tblEvent where ID = "+configData.ID;
        OleDbDataAdapter dataAdapter = new OleDbDataAdapter(commandString, connection.conn);
        DataSet dataSet = new DataSet();
        try
        {
            dataAdapter.Fill(dataSet);

            DataRow dtr = dataSet.Tables[0].Rows[0];
            txtNameOwner.Text = dtr["NameOwner"].ToString();
            txtNameViolation.Text = dtr["NameViolation"].ToString();
            txtSumPunishment.Text = dtr["SumPunishment"].ToString();
            txtSumViolation.Text = dtr["SumViolation"].ToString();

            txtDescription.Text = dtr["Description"].ToString();
            DDLStatus.SelectedIndex = Convert.ToInt32(dtr["Status"].ToString());
            DDLTimeAnnous.SelectedIndex = Convert.ToInt32(dtr["TimeAnnous"].ToString());

            txtTransactionPath.Text = dtr["TransactionPath"].ToString();

            txtTimeBegin.Text = dtr["TimeBegin"].ToString();
            txtTimeAccept.Text = dtr["TimeAccept"].ToString();

        }

        catch (Exception ex)
        {

        }
    }


    protected void btnSave_Click(object sender, EventArgs e)
    {
        connection = new AccessConnection(databasePath);
        connection.Open();

        if (ExecuteCommand("update tblEvent set NameOwner = '" + txtNameOwner.Text + "', NameViolation = '" + txtNameViolation.Text + "', Description = '" + txtDescription.Text + "', SumPunishment = '" + txtSumPunishment.Text + "', SumViolation = '" + txtSumViolation.Text + "', TimeAccept = '" + txtTimeAccept.Text + "', TimeBegin = '" + txtTimeBegin.Text + "', Status = " + DDLStatus.SelectedIndex + ", TimeAnnous = " + DDLTimeAnnous.SelectedIndex + " where ID = " + configData.ID))
            {
                MessageBox("Thay đổi thành công");
            }
        else
        {
            MessageBox("Thay đổi không thành công");
        }
    }

    protected void btnOpen_Click(object sender, EventArgs e)
    {
        DirectoryInfo directoryInfo = new DirectoryInfo(txtTransactionPath.Text);
        string webaddress = adress + directoryInfo.Parent.Name + "/" + directoryInfo.Name;
        Response.Redirect(webaddress);
    }

    protected void MessageBox(string Message)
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

    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect(adress);
    }
}