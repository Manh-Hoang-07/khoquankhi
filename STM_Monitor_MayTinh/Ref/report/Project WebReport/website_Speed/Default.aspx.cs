using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using System.Data.OleDb;
using System.IO;
using System.Drawing;
using System.Media;



public partial class _Default : System.Web.UI.Page 
{
    private List<Row> Data
    {
        get
        {
            if (this.ViewState["Data"] == null)
            {
                this.ViewState["Data"] = new List<Row>();
            }

            return this.ViewState["Data"] as List<Row>;
        }
    }

    public static config configData = new config();

    AccessConnection connection;

    string databasePath = System.Configuration.ConfigurationManager.ConnectionStrings["databasePath"].ConnectionString;
    string error = System.Configuration.ConfigurationManager.ConnectionStrings["error"].ConnectionString;
    string locate = System.Configuration.ConfigurationManager.ConnectionStrings["locate"].ConnectionString;
    string adress = System.Configuration.ConfigurationManager.ConnectionStrings["adress"].ConnectionString;
    string TimerInterval = System.Configuration.ConfigurationManager.ConnectionStrings["Timer"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {

        connection = new AccessConnection(databasePath);
        connection.Open();

        if (!IsPostBack)
        {            
            DDLDate.SelectedValue = DateTime.Now.Day.ToString();
            DDLMonth.SelectedValue = DateTime.Now.Month.ToString();
            DDLYear0.SelectedValue = DateTime.Now.Year.ToString();
            DDLYear0.SelectedValue = DateTime.Now.Year.ToString();
            DDLYear1.SelectedValue = DateTime.Now.Year.ToString();
            DDLMonth0.SelectedValue = DateTime.Now.Month.ToString();
            DDLMonth1.SelectedValue = DateTime.Now.Month.ToString();
            DDLDate0.SelectedValue = DateTime.Now.Day.ToString();
            DDLDate1.SelectedValue = DateTime.Now.Day.ToString();

            // control width of gridview
            GridView1.Columns[0].ItemStyle.Width = 35;
            GridView1.Columns[1].ItemStyle.Width = 100;
            GridView1.Columns[2].ItemStyle.Width = 85;
            GridView1.Columns[3].ItemStyle.Width = 120;
            GridView1.Columns[4].ItemStyle.Width = 120;
            GridView1.Columns[5].ItemStyle.Width = 65;
            GridView1.Columns[6].ItemStyle.Width = 65;
            GridView1.Columns[7].ItemStyle.Width = 75;
            GridView1.Columns[8].ItemStyle.Width = 70;

            lblError.Text = error;
            lblLocate.Text = locate;

            Timer1.Interval = Convert.ToInt32(TimerInterval);
        }

    }

    private void GetData()
    {
        GridView1.DataSource = this.Data;
        GridView1.DataBind();
    }

    // Execute Command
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

    public void DisplayViolationReport(GridView gridView, string conditionString)
    {
        //clear gridview
        this.Data.Clear();
        gridView.DataSource = null;
        gridView.DataBind();
        //

        string commandString = "select * from tblEvent " + conditionString;
        OleDbDataAdapter dataAdapter = new OleDbDataAdapter(commandString, connection.conn);
        DataSet dataSet = new DataSet();
        try
        {
            int NotPunish = 0;
            int Annous = 0;
            int Accept = 0;


            int numRows = dataAdapter.Fill(dataSet);
            if (numRows > 0)
            {
                for (int index = 0; index < numRows; index++)
                {

                    DataRow dtr = dataSet.Tables[0].Rows[index];
                    
                    Row contentRow = new Row();
                    if (!cbxAuto.Checked)
                    {
                        contentRow.STT = (index + 1).ToString();                        
                    }
                    else
                    {
                        contentRow.STT = (numRows - index).ToString();
                    }
                            
                    contentRow.DateTime = Convert.ToDateTime(dtr["EventDateTime"].ToString()).ToString("dd/MM/yyyy");
                    contentRow.Time = Convert.ToDateTime(dtr["EventDateTime"].ToString()).ToString("HH:mm:ss");
                    contentRow.PlateNumber = dtr["PlateNumber"].ToString();
                    contentRow.Speed = dtr["Speed"].ToString();
                    contentRow.SpeedLimit = dtr["SpeedLimit"].ToString();
                    contentRow.SpeedOver = dtr["SpeedOver"].ToString();
                    contentRow.Code = dtr["ID"].ToString();

                    if (cbxAuto.Checked && index == 0)
                    {
                       txtIDend.Text = dtr["ID"].ToString();
                    }

                    string STATUS = dtr["Status"].ToString();
                    switch (STATUS)
                    {
                        case "0":
                            contentRow.Status= "Chưa xử lý";
                            NotPunish++;
                            break;
                            
                        case "1":
                            contentRow.Status = "Đã thông báo";
                            Annous++;
                            break;
                          
                        case "2":                         
                            contentRow.Status = "Đã chấp hành";
                            Accept++;
                            break;
                           
                        default:
                            contentRow.Status = "Chưa xử lý";
                            NotPunish++;
                            break;
                    }

                    this.Data.Add(contentRow);
                }

                this.GetData();
                txtNotPunish.Text = NotPunish.ToString();
                txtAccept.Text = Accept.ToString();
                txtAnnous.Text = Annous.ToString();
                txtSum.Text = numRows.ToString();
            }
            
        }

        catch (Exception ex)
        {
            
        }
    }

    string conditionString = "";
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        imgWarning.Visible = false;

        lblSum.Visible = true;
        txtSum.Visible = true;
        lblNotPunish.Visible = true;
        txtNotPunish.Visible = true;
        lblAnnous.Visible = true;
        txtAnnous.Visible = true;
        lblAccept.Visible = true;
        txtAccept.Visible = true;
        txtSum.Text = "0";
        txtNotPunish.Text = "0";
        txtAnnous.Text = "0";
        txtAccept.Text = "0";

        if (cbxAuto.Checked)
        {
            Timer1.Enabled = true;
            Panel2.Enabled = false;
            Panel1.Enabled = false;
            Panel3.Enabled = false;

            DateTime dateFrom = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
            DateTime dateTo = DateTime.Now;
            string conditionString = " where EventDateTime >= #" + dateFrom + "# and EventDateTime <= #" + dateTo + "# order by ID desc";
            DisplayViolationReport(GridView1, conditionString);
            //cbxAccept.Enabled = false;
            //cbxAnnous.Enabled = false;
            //cbxNotPunish.Enabled = false;
        }
        else
        {
            Timer1.Enabled = false;

            // chose Find folow date
            if (Extend.Text == "Mở rộng")
            {
                DateTime dateFrom = new DateTime(Convert.ToInt16(DDLYear.SelectedValue), Convert.ToInt16(DDLMonth.SelectedValue), Convert.ToInt16(DDLDate.SelectedValue), 0, 0, 0);
                DateTime dateTo = new DateTime(Convert.ToInt16(DDLYear.SelectedValue), Convert.ToInt16(DDLMonth.SelectedValue), Convert.ToInt16(DDLDate.SelectedValue), 23, 59, 59);
                if (txtSpeedOver.Text != "")
                {
                    conditionString = "where EventDateTime >= #" + dateFrom + "# and EventDateTime <= #" + dateTo + "# and SpeedOver >= " + Convert.ToInt16(txtSpeedOver.Text) + " ";
                }
                else
                {
                    conditionString = "where EventDateTime >= #" + dateFrom + "# and EventDateTime <= #" + dateTo + "#";
                }

            }
            if (Extend.Text == "Thu hẹp")
            {
                DateTime dateFrom = new DateTime(Convert.ToInt16(DDLYear0.SelectedValue), Convert.ToInt16(DDLMonth0.SelectedValue), Convert.ToInt16(DDLDate0.SelectedValue), 0, 0, 0);
                DateTime dateTo = new DateTime(Convert.ToInt16(DDLYear1.SelectedValue), Convert.ToInt16(DDLMonth1.SelectedValue), Convert.ToInt16(DDLDate1.SelectedValue), 23, 59, 59);
                if (txtSpeedOver.Text != "")
                {
                    conditionString = "where EventDateTime >= #" + dateFrom + "# and EventDateTime <= #" + dateTo + "# and SpeedOver >= " + Convert.ToInt16(txtSpeedOver.Text) + "";
                }
                else
                {
                    conditionString = "where EventDateTime >= #" + dateFrom + "# and EventDateTime <= #" + dateTo + "#";
                }
            }

            // 1 cái bằng true, 2 cái bằng false
            if (cbxNotPunish.Checked == false && cbxAnnous.Checked == false && cbxAccept.Checked == true)
            {
                conditionString += " and Status = 2";
            }
            if (cbxNotPunish.Checked == false && cbxAnnous.Checked == true && cbxAccept.Checked == false)
            {
                conditionString += " and Status = 1";
            }
            if (cbxNotPunish.Checked == true && cbxAnnous.Checked == false && cbxAccept.Checked == false)
            {
                conditionString += " and Status = 0";
            }
            // 2 cái bằng true, 1 cái bằng false
            if (cbxNotPunish.Checked == true && cbxAnnous.Checked == true && cbxAccept.Checked == false)
            {
                conditionString += " and ( Status = 0 or Status = 1 )";
            }
            if (cbxNotPunish.Checked == true && cbxAnnous.Checked == false && cbxAccept.Checked == true)
            {
                conditionString += " and ( Status = 0 or Status = 2 )";
            }
            if (cbxNotPunish.Checked == false && cbxAnnous.Checked == true && cbxAccept.Checked == true)
            {
                conditionString += " and ( Status = 1 or Status = 2 )";
            }

            conditionString += " order by ID";

            if (cbxNotPunish.Checked == false && cbxAnnous.Checked == false && cbxAccept.Checked == false)
            {
                //clear gridview
                this.Data.Clear();
                GridView1.DataSource = null;
                GridView1.DataBind();
            }
            else
            {
                DisplayViolationReport(GridView1, conditionString);
            }
        }
    }

    // Ham kich vao link trong GridView
    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string currentCommand = e.CommandName;

        int currentRowIndex = Int32.Parse(e.CommandArgument.ToString());
        string IDdatabase = GridView1.Rows[currentRowIndex].Cells[0].Text.ToString();

        configData.ID = GridView1.Rows[currentRowIndex].Cells[9].Text.ToString();
        configData.SaveAppSettingFile();
        Response.Redirect(adress+"chitiet.aspx");
    }

    // Liet ke cac cot, muc dich la chi dien thong tin vao cac cot nhat dinh, ko phai la dien tat ca du lieu trong DataBase
    [Serializable()]
    public class Row
    {
        private string stt;
        public string STT
        {
            get { return stt; }
            set { stt = value; }
        }

        private string time;
        public string Time
        {
            get { return time; }
            set { time = value; }
        }

        private string datetime;
        public string DateTime
        {
            get { return datetime; }
            set { datetime = value; }
        }

        private string platenumber;
        public string PlateNumber
        {
            get { return platenumber; }
            set { platenumber = value; }
        }

        private string speed;
        public string Speed
        {
            get { return speed; }
            set { speed = value; }
        }

        private string speedlimit;
        public string SpeedLimit
        {
            get { return speedlimit; }
            set { speedlimit = value; }
        }

        private string speedover;
        public string SpeedOver
        {
            get { return speedover; }
            set { speedover = value; }
        }

        private string status;
        public string Status
        {
            get { return status; }
            set { status = value; }
        }

        private string code;
        public string Code
        {
            get { return code; }
            set { code = value; }
        }
    }
    
    protected void Extend_Click(object sender, EventArgs e)
    {
        txtSum.Text = "0";
        txtNotPunish.Text = "0";
        txtAnnous.Text = "0";
        txtAccept.Text = "0";

        //clear gridview
        this.Data.Clear();
        GridView1.DataSource = null;
        GridView1.DataBind();
        
        if (Extend.Text == "Mở rộng")
        {
            Panel2.Visible = true;
            Panel1.Visible = false;

            Extend.Text = "Thu hẹp";
        }
        else
        {
            Panel2.Visible = false;
            Panel1.Visible = true;

            Extend.Text = "Mở rộng";
        }
    }

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        // searching through the rows
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.Cells[3].Text == "Chưa xử l&#253;")         // Chưa xử lý
            {
                e.Row.BackColor = Color.FromName("#FFAAAA"); 
            }

            if (e.Row.Cells[3].Text == "Đ&#227; chấp h&#224;nh")  // Đã chấp hành
            {
                e.Row.BackColor = Color.FromName("#91D59F");
            }

            if (e.Row.Cells[3].Text == "Đ&#227; th&#244;ng b&#225;o")  // Đã thông báo
            {
                e.Row.BackColor = Color.FromName("#E0E4E4");
            }
        } 
 
    }
    protected void Timer1_Tick(object sender, EventArgs e)
    {
        //clear gridview
        this.Data.Clear();
        GridView1.DataSource = null;
        GridView1.DataBind();

        txtSum.Text = "0";
        txtNotPunish.Text = "0";
        txtAnnous.Text = "0";
        txtAccept.Text = "0";

        imgWarning.Visible = false;
        DateTime dateFrom = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
        DateTime dateTo = DateTime.Now;

        string conditionString = " where EventDateTime >= #" + dateFrom + "# and EventDateTime <= #" + dateTo + "# order by ID desc";
        string commandString = "select * from tblEvent" + conditionString;
        OleDbDataAdapter dataAdapter = new OleDbDataAdapter(commandString, connection.conn);
        DataSet dataSet = new DataSet();
        int numRows = dataAdapter.Fill(dataSet);
        if (numRows > 0)
        {
            DataRow dtr = dataSet.Tables[0].Rows[0];
            int check = Convert.ToInt32(dtr["ID"].ToString());
            if (check > Convert.ToInt32(txtIDend.Text))
            {
                //string alarmPath = System.Web.HttpContext.Current.Server.MapPath("Alarm.wav");
                //Open(alarmPath);
                imgWarning.Visible = true;
            }
            DisplayViolationReport(GridView1, conditionString);
        }

    }
    protected void Open(string sFileName)
    {

        string _path = sFileName;

        //Method 1 using sound player class
        SoundPlayer _sm = new SoundPlayer(_path);
        _sm.Play();

    }


}
