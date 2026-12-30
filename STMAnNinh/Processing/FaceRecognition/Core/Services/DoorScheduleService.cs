using System;
using System.Threading;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.ServiceProcess;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using AForge.Vision.Motion;
using Nest;
using Pg;
using Serilog;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Video.Tools;
using STM_AnNinh.Models.Domain;
using STM_AnNinh.Models.Settings;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Data.Connection;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Models.Users;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Security;

namespace STM_AnNinh.Core.Services
{
    public static class DoorScheduleService
    {
        public static LichMoCuaCollection lichMoCuas = new LichMoCuaCollection();

        static Repositories Repo { get { return AppState.configs.Repo; } }
        static AppDatabase Database { get { return AppState.Database; } }

        #region Lá»‹ch má»Ÿ cá»­a

        public static void LoadLichMoCuas()
        {
            lichMoCuas.Clear();

            try
            {
                DataTable dt = Repo.Schedules.GetAllTable();
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dtr in dt.Rows)
                    {
                        LichMoCua lichMoCua = new LichMoCua();
                        lichMoCua.ID = Convert.ToInt32(dtr["id"].ToString());
                        lichMoCua.TenLich = dtr["name"].ToString();
                        lichMoCua.NgayGio = Convert.ToDateTime(dtr["created_at"].ToString());
                        lichMoCua.NguoiLapLich = dtr["created_by"].ToString();
                        lichMoCua.IsActive = Convert.ToBoolean(dtr["is_active"].ToString());
                        lichMoCua.GhiChu = dtr["note"].ToString();

                        #region lá»‹ch thá»© 2
                        string thu2SQL = dtr["monday_schedule"].ToString();
                        if (thu2SQL != "" && thu2SQL.Contains("[") && thu2SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu2 = Json.Deserialize<List<JsonLichMoCua>>(thu2SQL);
                        }
                        #endregion
                        #region lá»‹ch thá»© 3
                        string thu3SQL = dtr["tuesday_schedule"].ToString();
                        if (thu3SQL != "" && thu3SQL.Contains("[") && thu3SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu3 = Json.Deserialize<List<JsonLichMoCua>>(thu3SQL);
                        }
                        #endregion
                        #region lá»‹ch thá»© 4
                        string thu4SQL = dtr["wednesday_schedule"].ToString();
                        if (thu4SQL != "" && thu4SQL.Contains("[") && thu4SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu4 = Json.Deserialize<List<JsonLichMoCua>>(thu4SQL);
                        }
                        #endregion
                        #region lá»‹ch thá»© 5
                        string thu5SQL = dtr["thursday_schedule"].ToString();
                        if (thu5SQL != "" && thu5SQL.Contains("[") && thu5SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu5 = Json.Deserialize<List<JsonLichMoCua>>(thu5SQL);
                        }
                        #endregion
                        #region lá»‹ch thá»© 6
                        string thu6SQL = dtr["friday_schedule"].ToString();
                        if (thu6SQL != "" && thu6SQL.Contains("[") && thu6SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu6 = Json.Deserialize<List<JsonLichMoCua>>(thu6SQL);
                        }
                        #endregion
                        #region lá»‹ch thá»© 7
                        string thu7SQL = dtr["saturday_schedule"].ToString();
                        if (thu7SQL != "" && thu7SQL.Contains("[") && thu7SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu7 = Json.Deserialize<List<JsonLichMoCua>>(thu7SQL);
                        }
                        #endregion
                        #region lá»‹ch chá»§ nháº­t
                        string chuNhatSQL = dtr["sunday_schedule"].ToString();
                        if (chuNhatSQL != "" && chuNhatSQL.Contains("[") && chuNhatSQL.Contains("]"))
                        {
                            lichMoCua.ListLichChuNhat = Json.Deserialize<List<JsonLichMoCua>>(chuNhatSQL);
                        }
                        #endregion

                        lichMoCuas.Add(lichMoCua);

                        if (lichMoCua.IsActive)
                        {
                            #region lá»‹ch Active
                            #region lá»‹ch thá»© 2
                            if (thu2SQL != "" && thu2SQL.Contains("[") && thu2SQL.Contains("]"))
                            {
                                AppState.configs.listLichThu2 = Json.Deserialize<List<JsonLichMoCua>>(thu2SQL);
                            }
                            #endregion
                            #region lá»‹ch thá»© 3
                            if (thu3SQL != "" && thu3SQL.Contains("[") && thu3SQL.Contains("]"))
                            {
                                AppState.configs.listLichThu3 = Json.Deserialize<List<JsonLichMoCua>>(thu3SQL);
                            }
                            #endregion
                            #region lá»‹ch thá»© 4
                            if (thu4SQL != "" && thu4SQL.Contains("[") && thu4SQL.Contains("]"))
                            {
                                AppState.configs.listLichThu4 = Json.Deserialize<List<JsonLichMoCua>>(thu4SQL);
                            }
                            #endregion
                            #region lá»‹ch thá»© 5
                            if (thu5SQL != "" && thu5SQL.Contains("[") && thu5SQL.Contains("]"))
                            {
                                AppState.configs.listLichThu5 = Json.Deserialize<List<JsonLichMoCua>>(thu5SQL);
                            }
                            #endregion
                            #region lá»‹ch thá»© 6
                            if (thu6SQL != "" && thu6SQL.Contains("[") && thu6SQL.Contains("]"))
                            {
                                AppState.configs.listLichThu6 = Json.Deserialize<List<JsonLichMoCua>>(thu6SQL);
                            }
                            #endregion
                            #region lá»‹ch thá»© 7
                            if (thu7SQL != "" && thu7SQL.Contains("[") && thu7SQL.Contains("]"))
                            {
                                AppState.configs.listLichThu7 = Json.Deserialize<List<JsonLichMoCua>>(thu7SQL);
                            }
                            #endregion
                            #region lá»‹ch chá»§ nháº­t
                            if (chuNhatSQL != "" && chuNhatSQL.Contains("[") && chuNhatSQL.Contains("]"))
                            {
                                AppState.configs.listLichCN = Json.Deserialize<List<JsonLichMoCua>>(chuNhatSQL);
                            }
                            #endregion
                            #endregion
                        }
                    }

                    dt.Dispose();
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lá»—i trong LoadLichMoCuas", ex);
            }
        }
        #endregion
    }
}
