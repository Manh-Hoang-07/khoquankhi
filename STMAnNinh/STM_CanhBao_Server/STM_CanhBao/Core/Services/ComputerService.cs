using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Xml;
using System.Windows.Forms;
using System.Reflection;
using System.ComponentModel;
using System.Data;
using Serilog;
using SilverSea.Untilities;
using Pg;
using SilverSea.Registration;
using System.Web.UI.WebControls;
using STM_CanhBao.Data.Repository;
using STM_CanhBao.Integration.Mqtt;
using STM_CanhBao.Models.Domain;
using STM_CanhBao.Models.Users;
using STM_CanhBao.Integration.Io;
using STM_CanhBao.Core.Logging;
using STM_CanhBao.Data.Connection;
using STM_CanhBao;
using STM_CanhBao.Core;
using STM_CanhBao.Core.Common;
using STM_CanhBao.Core.Reports;
using STM_CanhBao.Core.Security;
using STM_CanhBao.Core.Services;
using STM_CanhBao.Core.Ui;

namespace STM_CanhBao.Core.Services
{
    public static class ComputerService
    {
        static Repositories Repo { get { return AppState.configs.Repo; } }

        public static MayTinhCollection mayTinhs = new MayTinhCollection();
                
        // load máy tính giám sát
        public static void LoadMayTinhGiamSat()
        {
            try
            {
                mayTinhs.Clear();
                foreach (MonitoredComputerRecord r in Repo.Computers.GetAll())
                    mayTinhs.Add(RepoMap.ToObject(r));
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while loading table MayTinhGiamSat", ex);
            }
        }

        public static bool AddMayTinhGiamSat(MayTinhObject mayTinhGS)
        {
            return AppState.Database.Try(() => Repo.Computers.Add(mayTinhGS.MaSo, mayTinhGS.TenMayTinh, mayTinhGS.IPMayTinh, DateTime.Now) > 0);
        }

        public static bool EditMayTinhGiamSat(MayTinhObject mayTinhGS, MayTinhObject mayTinhGS_Moi)
        {
            return AppState.Database.Try(() => Repo.Computers.UpdateBasic(mayTinhGS.ID, mayTinhGS_Moi.MaSo, mayTinhGS_Moi.TenMayTinh, mayTinhGS_Moi.IPMayTinh, mayTinhGS_Moi.ThoiGianUpdate));
        }

        // delete máy tính giám sát
        public static bool DeleteMayTinhGiamSat(MayTinhObject mayTinhGS)
        {
            if (AppState.Database.Try(() => Repo.Computers.Delete(mayTinhGS.ID)))
            {
                mayTinhs.Remove(mayTinhGS);
                return true;
            }
            return false;
        }
    }
}
