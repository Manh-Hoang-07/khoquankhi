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
    public static class CabinetService
    {
        static Repositories Repo { get { return AppState.configs.Repo; } }

        public static TuKyThuatCollection tuKyThuats = new TuKyThuatCollection();
        // load tu ky thuat (kèm điểm báo động và camera); nạp bộ IO trước để tham chiếu
        public static void LoadTuKyThuat()
        {
            try
            {
                IoModuleService.LoadIoModules();
                tuKyThuats.Clear();
                foreach (CabinetDetail d in Repo.Cabinets.GetAllWithDevices())
                    tuKyThuats.Add(RepoMap.ToObject(d));
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while loading table TuKyThuat", ex);
            }
        }

        public static bool AddTuKyThuat(TuKyThuatObject tuKyThuat)
        {
            tuKyThuat.ID = -1;
            return AppState.Database.Try(() => Repo.Cabinets.Save(RepoMap.ToDetail(tuKyThuat)) > 0);
        }

        public static bool EditTuKyThuat(TuKyThuatObject tuKyThuat, TuKyThuatObject tuKyThuat_Moi)
        {
            tuKyThuat_Moi.ID = tuKyThuat.ID;
            return AppState.Database.Try(() => Repo.Cabinets.Save(RepoMap.ToDetail(tuKyThuat_Moi)) > 0);
        }

        // delete tu ky thuat (điểm báo động và camera xóa theo khóa ngoại)
        public static bool DeleteTuKyThuat(TuKyThuatObject tuKyThuat)
        {
            if (AppState.Database.Try(() => Repo.Cabinets.Delete(tuKyThuat.ID)))
            {
                tuKyThuats.Remove(tuKyThuat);
                return true;
            }
            return false;
        }
    }
}
