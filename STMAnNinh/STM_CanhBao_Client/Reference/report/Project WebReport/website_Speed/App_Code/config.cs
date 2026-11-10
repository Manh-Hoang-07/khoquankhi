using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Xml;
using System.Reflection;
using System.Data;
using System.Data.OleDb;


    public class config
    {

        //string configPath = System.Configuration.ConfigurationManager.ConnectionStrings["configPath"].ConnectionString;
        string configPath = System.Web.HttpContext.Current.Server.MapPath("data.config");
        public string ID = "";
        public string webaddress = "";

        // Load app setting file
        public void LoadAppSettingFile()
        {

            // check file existance
            if (File.Exists(configPath))
            {
                FileStream fs = null;
                XmlTextReader xmlIn = null;

                try
                {
                    // open file
                    fs = new FileStream(configPath, FileMode.Open);
                    // create XML reader
                    xmlIn = new XmlTextReader(fs);

                    xmlIn.WhitespaceHandling = WhitespaceHandling.None;
                    xmlIn.MoveToContent();

                    // check for main node
                    if (xmlIn.Name != "configuration")
                    {
                        throw new ApplicationException("");
                    }

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for remember login node
                    if (xmlIn.Name != "Object")
                        throw new ApplicationException("object setting not found");

                    // read setting
                    ID = xmlIn.GetAttribute("ID");
                    webaddress = xmlIn.GetAttribute("webaddress");

                }
                // catch any exceptions
                catch (Exception ex)
                {

                }
                finally
                {
                    if (xmlIn != null)
                        xmlIn.Close();
                }
            }

        }

        // save app setting file
        public void SaveAppSettingFile()
        {
            try
            {
                // open file
                FileStream fs = new FileStream(configPath, FileMode.Create);
                // create XML writer
                XmlTextWriter xmlOut = new XmlTextWriter(fs, Encoding.UTF8);

                // use indenting for readability
                xmlOut.Formatting = Formatting.Indented;

                // start document
                xmlOut.WriteStartDocument();

                // main node
                xmlOut.WriteStartElement("configuration");

                // remember login node
                xmlOut.WriteStartElement("Object");
                xmlOut.WriteAttributeString("ID", ID);
                xmlOut.WriteAttributeString("webaddress", webaddress);
                xmlOut.WriteEndElement();

                xmlOut.WriteEndElement();

                // close file
                xmlOut.Close();
            }
            catch (Exception ex)
            {

            }
        }


    }

