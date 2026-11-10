using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Xml;
using System.Windows.Forms;
using Microsoft.SqlServer.Management.Smo;
using Microsoft.SqlServer.Management.Common;
using System.Text.RegularExpressions;
using System.Security.Cryptography;

namespace DatabaseConfig
{
    public partial class MainFrom_DatabaseConfig : Form
    {
        string configFile1 = Application.StartupPath + @"\configFile\database.config";
        int DatabaseType1 = 0;
        string ServerName1 = "";
        string DatabaseName1 = "";
        int Authentication1 = 0;
        string UserName1 = "sa";
        string Password1 = "";
        bool EnableMARS1 = false;
        string IPMayChu = "127.0.0.1";
        string imageFolder = "D:\\DuLieuAnh";
        bool nhanDangKM = true;
        bool nhanDangNhieuKM = true;
        int timeDemNguoc = 0;
        string uriES = "http://127.0.0.1:9200/";
        string userES = "SSiUaSDjBckp7n1sZ8lx6Q==";
        string passES = "vfCBWqhNEiw8BEmPygEtcw==";
        string keyES = "";

        public MainFrom_DatabaseConfig()
        {
            InitializeComponent();
        }

        private void MainFrom_DatabaseConfig_Load(object sender, EventArgs e)
        {
            this.Text = "Database Config - " + Application.ProductVersion;

            LoadDatabaseConfigFile();

            cbxServerName.Text = ServerName1;
            cbxAuthentication.SelectedIndex = Authentication1;
            txtUserName.Text = UserName1;
            txtPassword.Text = Password1;
            cbxDatabaseName.Text = DatabaseName1;

            txtElasticSeachURL.Text = uriES;
            txtElasticSearchLogin.Text = userES;
            txtElasticSearchPassword.Text = passES;

            txtIpMayChu.Text = IPMayChu;
            txtThuMucLuuAnh.Text = imageFolder;
        }

        private void btnLoadSQL_Click(object sender, EventArgs e)
        {
            btnManageSQL.Enabled = false;
            this.Cursor = Cursors.WaitCursor;
            LoadSQLServer();
            this.Cursor = Cursors.Default;
        }

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            LoadDatabase(cbxServerName.Text);
            this.Cursor = Cursors.Default;
        }

        private void btnManageSQL_Click(object sender, EventArgs e)
        {
            SQLServerManegement frm = new SQLServerManegement();
            frm.SQLServer = sqlServer;
            frm.ShowDialog();
            btnTestConnection_Click(null, null);
        }

        private void btnSaveConfig_Click(object sender, EventArgs e)
        {
            DatabaseType1 = 0;
            ServerName1 = cbxServerName.Text;
            DatabaseName1 = cbxDatabaseName.Text;
            Authentication1 = cbxAuthentication.SelectedIndex;
            UserName1 = txtUserName.Text;
            Password1 = txtPassword.Text;

            uriES = txtElasticSeachURL.Text;
            userES = txtElasticSearchLogin.Text;
            passES = txtElasticSearchPassword.Text;

            IPMayChu = txtIpMayChu.Text;
            imageFolder = txtThuMucLuuAnh.Text;

            SaveDatabaseConfigFile();

            //MessageBox.Show("Đã lưu thiết lập Cơ sở dữ liệu!", "Thông báo");
            this.Close();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (System.IO.File.Exists(Application.StartupPath + "\\sql64.bat"))
            {
                System.Diagnostics.Process.Start(Application.StartupPath + "\\sql64.bat");
            }
            else
            {
                //SQL Server 2017
                //C:\Windows\SysWOW64\SQLServerManager14.msc
                //SQL Server 2016
                //C:\Windows\SysWOW64\SQLServerManager13.msc
                //SQL Server 2014
                //C:\Windows\SysWOW64\SQLServerManager12.msc
                //SQL Server 2012
                //C:\Windows\SysWOW64\SQLServerManager11.msc
                System.Diagnostics.Process.Start("SQLServerManager12.msc");
            }
        }

        // Load config file
        public void LoadDatabaseConfigFile()
        {
            // check file existance
            if (File.Exists(configFile1))
            {
                CryptorEngine.SetKey("STM - 2011 - 1");

                FileStream fs = null;
                XmlTextReader xmlIn = null;

                try
                {
                    // open file
                    fs = new FileStream(configFile1, FileMode.Open);
                    // create XML reader
                    xmlIn = new XmlTextReader(fs);

                    xmlIn.WhitespaceHandling = WhitespaceHandling.None;
                    xmlIn.MoveToContent();

                    // check for main node
                    if (xmlIn.Name != "configuration")
                        throw new ApplicationException("database configuration not found!");

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for Database Type node
                    if (xmlIn.Name != "DatabaseType")
                        throw new ApplicationException("database type node not found!");

                    // read server name
                    DatabaseType1 = Convert.ToInt32(xmlIn.GetAttribute("databaseType"));

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for Server node
                    if (xmlIn.Name != "Server")
                        throw new ApplicationException("server node not found!");

                    // read server name
                    ServerName1 = xmlIn.GetAttribute("server");

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for Database node
                    if (xmlIn.Name != "Database")
                        throw new ApplicationException("database node notfound!");

                    DatabaseName1 = xmlIn.GetAttribute("database");

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for Authentication node
                    if (xmlIn.Name != "Authentication")
                        throw new ApplicationException("authentication node notfound!");

                    Authentication1 = Convert.ToInt32(xmlIn.GetAttribute("authentication"));

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for user name node
                    if (xmlIn.Name != "UserName")
                        throw new ApplicationException("user name node not found!");

                    UserName1 = xmlIn.GetAttribute("username");
                    UserName1 = CryptorEngine.Decrypt(UserName1, true);
                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for password node
                    if (xmlIn.Name != "Password")
                        throw new ApplicationException("password node not found!");

                    Password1 = xmlIn.GetAttribute("password");
                    Password1 = CryptorEngine.Decrypt(Password1, true);
                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for enable MARS node
                    if (xmlIn.Name != "EnableMARS")
                        throw new ApplicationException("mars node not found!");

                    EnableMARS1 = Convert.ToBoolean(xmlIn.GetAttribute("enableMARS"));

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    ////giai ma username va password cua Database
                    //string key = CryptorEngine.key;
                    //CryptorEngine.key = "@#$Le Hong Thai$#@";
                    //databaseUserName = CryptorEngine.Decrypt(databaseUserName, true);
                    //databasePassword = CryptorEngine.Decrypt(databasePassword, true);
                    //CryptorEngine.key = key;

                    // check for enable MARS node
                    if (xmlIn.Name != "IPMayChu")
                        throw new ApplicationException("IPMayChu node not found!");

                    IPMayChu = xmlIn.GetAttribute("ipMayChu");

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for enable MARS node
                    if (xmlIn.Name != "TenThuMucAnh")
                        throw new ApplicationException("TenThuMucAnh node not found!");

                    imageFolder = xmlIn.GetAttribute("tenThuMucAnh");

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for enable MARS node
                    if (xmlIn.Name != "NhanDangKM")
                        throw new ApplicationException("NhanDangKM node not found!");

                    nhanDangKM = Convert.ToBoolean(xmlIn.GetAttribute("nhanDangKM"));

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for enable MARS node
                    if (xmlIn.Name != "NhanDangNhieuKM")
                        throw new ApplicationException("NhanDangNhieuKM node not found!");

                    nhanDangNhieuKM = Convert.ToBoolean(xmlIn.GetAttribute("nhanDangNhieuKM"));

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for enable MARS node
                    if (xmlIn.Name != "TimeDemNguoc")
                        throw new ApplicationException("timeDemNguoc node not found!");

                    timeDemNguoc = Convert.ToInt16(xmlIn.GetAttribute("timeDemNguoc"));

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for enable MARS node
                    if (xmlIn.Name != "ElasticSearch")
                        throw new ApplicationException("ElasticSearch node not found!");

                    uriES = xmlIn.GetAttribute("uriES");
                    userES = xmlIn.GetAttribute("userES");
                    userES = Decrypt(userES);
                    passES = xmlIn.GetAttribute("passES");
                    passES = Decrypt(passES);
                    keyES = xmlIn.GetAttribute("keyES");
                    keyES = Decrypt(keyES);

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                }
                // catch any exceptions
                catch (Exception ex)
                {
                    //MessageBox.Show("Error while reading database config file: " + ex.ToString());
                    SaveToLogFile(ex.ToString());
                    Application.Restart();
                }
                finally
                {
                    if (xmlIn != null)
                        xmlIn.Close();
                    fs.Close();
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy file cấu hình hệ thống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public static string Encrypt(string toEncrypt)
        {
            try
            {
                string keyString = "toiyeubienbac0000000000000000000"; //replace with your key
                string ivString = "toiyeubienbac000"; //replace with your iv

                byte[] key = Encoding.ASCII.GetBytes(keyString);
                byte[] iv = Encoding.ASCII.GetBytes(ivString);



                using (var rijndaelManaged = new RijndaelManaged { Key = key, IV = iv, Mode = CipherMode.CBC })
                {
                    rijndaelManaged.BlockSize = 128;
                    rijndaelManaged.KeySize = 256;

                    //key = File.ReadAllBytes("key");
                    //iv = File.ReadAllBytes("iv");

                    var encryptor = rijndaelManaged.CreateEncryptor(key, iv);
                    var msEncrypt = new MemoryStream();
                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    using (var swEncrypt = new StreamWriter(csEncrypt))
                    {
                        swEncrypt.Write(toEncrypt);
                    }

                    return Convert.ToBase64String(msEncrypt.ToArray());
                }
            }
            catch (Exception)
            {
                return "";
            }
        }

        public static string Decrypt(string toDecrypt)
        {
            try
            {
                string keyString = "toiyeubienbac0000000000000000000"; //replace with your key
                string ivString = "toiyeubienbac000"; //replace with your iv

                byte[] key = Encoding.ASCII.GetBytes(keyString);
                byte[] iv = Encoding.ASCII.GetBytes(ivString);

                using (var rijndaelManaged = new RijndaelManaged { Key = key, IV = iv, Mode = CipherMode.CBC })
                {
                    rijndaelManaged.BlockSize = 128;
                    rijndaelManaged.KeySize = 256;
                    using (var memoryStream = new MemoryStream(Convert.FromBase64String(toDecrypt)))
                    {
                        using (var cryptoStream = new CryptoStream(
                            memoryStream,
                            rijndaelManaged.CreateDecryptor(key, iv),
                            CryptoStreamMode.Read))
                        {
                            return new StreamReader(cryptoStream).ReadToEnd();
                        }
                    }
                }
            }
            catch (Exception)
            {
                return "";
            }
        }

        // Save Config File
        private void SaveDatabaseConfigFile()
        {
            // open file
            FileStream fs = new FileStream(configFile1, FileMode.Create);
            // create XML writer
            XmlTextWriter xmlOut = new XmlTextWriter(fs, Encoding.UTF8);

            // use indenting for readability
            xmlOut.Formatting = Formatting.Indented;

            // start document
            xmlOut.WriteStartDocument();

            // main node
            xmlOut.WriteStartElement("configuration");

            // Database Type node
            xmlOut.WriteStartElement("DatabaseType");
            xmlOut.WriteAttributeString("databaseType", DatabaseType1.ToString());
            xmlOut.WriteEndElement();

            // Server node
            xmlOut.WriteStartElement("Server");
            xmlOut.WriteAttributeString("server", ServerName1);
            xmlOut.WriteEndElement();

            // Database node
            xmlOut.WriteStartElement("Database");
            xmlOut.WriteAttributeString("database", DatabaseName1);
            xmlOut.WriteEndElement();

            // Authentication node
            xmlOut.WriteStartElement("Authentication");
            xmlOut.WriteAttributeString("authentication", Authentication1.ToString());
            xmlOut.WriteEndElement();

            // User Name node
            xmlOut.WriteStartElement("UserName");
            xmlOut.WriteAttributeString("username",CryptorEngine.Encrypt( UserName1,true));
            xmlOut.WriteEndElement();

            // Password node
            xmlOut.WriteStartElement("Password");
            xmlOut.WriteAttributeString("password", CryptorEngine.Encrypt(Password1,true));
            xmlOut.WriteEndElement();

            // Enable MARS node
            xmlOut.WriteStartElement("EnableMARS");
            xmlOut.WriteAttributeString("enableMARS", EnableMARS1.ToString());
            xmlOut.WriteEndElement();

            // IPMayChu node
            xmlOut.WriteStartElement("IPMayChu");
            xmlOut.WriteAttributeString("ipMayChu", IPMayChu.ToString());
            xmlOut.WriteEndElement();

            // TenThuMucAnh node
            xmlOut.WriteStartElement("TenThuMucAnh");
            xmlOut.WriteAttributeString("tenThuMucAnh", imageFolder.ToString());
            xmlOut.WriteEndElement();

            // NhanDangKM node
            xmlOut.WriteStartElement("NhanDangKM");
            xmlOut.WriteAttributeString("nhanDangKM", nhanDangKM.ToString());
            xmlOut.WriteEndElement();

            // NhanDangNhieuKM node
            xmlOut.WriteStartElement("NhanDangNhieuKM");
            xmlOut.WriteAttributeString("nhanDangNhieuKM", nhanDangNhieuKM.ToString());
            xmlOut.WriteEndElement();

            // TimeDemNguoc node
            xmlOut.WriteStartElement("TimeDemNguoc");
            xmlOut.WriteAttributeString("timeDemNguoc", timeDemNguoc.ToString());
            xmlOut.WriteEndElement();

            // ElasticSearch node
            xmlOut.WriteStartElement("ElasticSearch");
            xmlOut.WriteAttributeString("uriES", uriES.ToString());
            xmlOut.WriteAttributeString("userES", Encrypt(userES.ToString()));
            xmlOut.WriteAttributeString("passES", Encrypt(passES.ToString()));
            xmlOut.WriteAttributeString("keyES", Encrypt(keyES.ToString()));
            xmlOut.WriteEndElement();

            xmlOut.WriteEndElement();

            // close file
            xmlOut.Close();
        }

        #region Tools
        // Load all SQL Server on Network
        private void LoadSQLServer()
        {
                try
                {
                    this.cbxServerName.Items.Clear();
                    DataTable dtSQLServer = SmoApplication.EnumAvailableSqlServers();
                    foreach (DataRow row in dtSQLServer.Rows)
                    {
                        string server = row["Server"].ToString();
                        if (row["Instance"] != null && row["Instance"].ToString().Length > 0)
                            server = server + "\\" + row["Instance"].ToString();

                        this.cbxServerName.Items.Add(server);
                    }

                    MessageBox.Show("Tải các Máy chủ Cơ sở Dữ liệu hiện có thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải các Máy chủ Cơ sở Dữ liệu hiện có: " + "\n" + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
        }

        // Load all Database in a SQL Server
        private Server sqlServer = null;
        private void LoadDatabase(string server)
        {
                try
                {
                    ServerConnection serverConnection = new ServerConnection();

                    if (cbxAuthentication.SelectedIndex == 0)
                        serverConnection.LoginSecure = true;
                    else
                    {
                        serverConnection.LoginSecure = false;
                        serverConnection.Login = txtUserName.Text;
                        serverConnection.Password = txtPassword.Text;
                    }

                    serverConnection.ServerInstance = server;
                    sqlServer = new Server(serverConnection);

                    cbxDatabaseName.Items.Clear();
                    foreach (Database database in sqlServer.Databases)
                    {
                        cbxDatabaseName.Items.Add(database.Name);
                    }

                    MessageBox.Show("Kết nối thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnManageSQL.Enabled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kết nối không thành công!" + "\n" + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnManageSQL.Enabled = false;
                }
        }

        #endregion

        private void cbxAuthentication_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtUserName.Enabled = txtPassword.Enabled = cbxAuthentication.SelectedIndex == 1;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
        public bool IsBase64String(string base64)
        {
            base64 = base64.Trim();
            return (base64.Length % 4 == 0) && Regex.IsMatch(base64, @"^[a-zA-Z0-9\+/]*={0,3}$", RegexOptions.None);
        }

        //Save event
        public static void SaveToLogFile(string logEvent)
        {
            try
            {
                string pathFile = Path.GetDirectoryName(Application.ExecutablePath);
                pathFile += @"\logs\LogFile_" + DateTime.Now.ToString("yyyyMMdd") + ".txt";

                using (StreamWriter writer = new StreamWriter(pathFile, true))
                { //false means: textfile is overwritten
                    writer.WriteLine();
                    writer.Write("Date: " + DateTime.Now.ToString("dd/MM/yyyy") + " - " + "Time: " + DateTime.Now.ToString("HH:mm:ss") + " - " + "Message: " + logEvent);
                    writer.WriteLine();
                }
            }
            catch
            {

            }
        }
    }
}
