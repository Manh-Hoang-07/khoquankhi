using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nest;
using STM_AnNinh;
using System.Windows.Media.Media3D;
using SilverSea.Video.Tools;

namespace STM_AnNinh
{
    public class TblCameraBusiness
    {
        DataProvider dataProvider = new DataProvider();
        public bool Add(tblCamera obj)
        {
            bool ret = false;

            try
            {
                if (obj != null)
                {
                    dataProvider.Entities.tblCameras.Add(obj);
                    dataProvider.Entities.SaveChanges();
                }
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                foreach (var validationErrors in ex.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        Console.WriteLine($"Property: {validationError.PropertyName} Error: {validationError.ErrorMessage}");
                        StaticPool.SaveToLogFile($"Property: {validationError.PropertyName} Error: {validationError.ErrorMessage}"); 
                    }
                }
                //throw; // Để tái phát sinh lỗi sau khi log
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile(ex.ToString()); Console.WriteLine(ex);
            }

            return ret;
        }
        public bool DeleteBySyncID(string syncID)
        {
            bool ret = false;
            try
            {
                tblCamera objNV = dataProvider.Entities.tblCameras.ToList().Where(e => e.SyncID == syncID).FirstOrDefault();
                if (objNV != null)
                {
                    dataProvider.Entities.tblCameras.Remove(objNV);
                    dataProvider.Entities.SaveChanges();

                    return true;
                }
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile(ex.ToString()); Console.WriteLine(ex);
            }

            return ret;
        }
        public bool DeleteByID(int id)
        {
            bool ret = false;
            try
            {
                SqlParameter[] pars = new SqlParameter[1];
                pars[0] = new SqlParameter("@ID", SqlDbType.Int);
                pars[0].Value = id;

                string sql = "Delete from tblCamera WHERE ID = @ID";

                return dataProvider.Entities.Database.ExecuteSqlCommand(sql, pars) > 0;
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile(ex.ToString()); Console.WriteLine(ex);
            }

            return ret;
        }
        public tblCamera GetById(int id)
        {
            try
            {
                return dataProvider.Entities.tblCameras.Where(e => e.ID.Equals(id)).FirstOrDefault();
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile(ex.ToString()); Console.WriteLine(ex);
            }

            return null;
        }

        public IEnumerable<tblCamera> GetList()
        {
            try
            {
                SqlParameter[] pars = new SqlParameter[1];
                pars[0] = new SqlParameter("@GateID", SqlDbType.Int);
                pars[0].Value = MainForm.configs.idMayTinh;

                string sql = "Select * from tblCamera WHERE GateID = @GateID";

                return dataProvider.Entities.Database.SqlQuery<tblCamera>(sql, pars).ToList();
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile(ex.ToString());
            }

            return new List<tblCamera>();
        }

        public IEnumerable<tblCamera> GetListAll()
        {
            try
            {
                string sql = "Select * from tblCamera";

                return dataProvider.Entities.Database.SqlQuery<tblCamera>(sql).ToList();
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile(ex.ToString());
            }

            return new List<tblCamera>();
        }
        //public IEnumerable<tblCamera> GetList()
        //{
        //    try
        //    {
        //        return dataProvider.Entities.tblCameras.ToList();
        //    }
        //    catch (Exception ex)
        //    {
        //        StaticPool.SaveToLogFile(ex.ToString()); Console.WriteLine(ex);
        //    }

        //    return new List<tblCamera>();
        //}
        public bool Update2(tblCamera obj)
        {
            bool ret = false;
            try
            {
                if (obj != null)
                {
                    dataProvider.Entities.tblCameras.Add(obj);
                    dataProvider.Entities.Entry(obj).State = System.Data.Entity.EntityState.Modified;
                    dataProvider.Entities.SaveChanges();

                    return true;
                }
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile(ex.ToString()); Console.WriteLine(ex);
            }

            return ret;
        }
        public bool UpdateEF(tblCamera obj)
        {
            bool ret = false;
            try
            {
                if (obj != null)
                {
                    dataProvider.Entities.tblCameras.Attach(obj);
                    dataProvider.Entities.Entry(obj).State = EntityState.Modified;
                    dataProvider.Entities.SaveChanges();

                    ret = true;
                }
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                foreach (var validationError in ex.EntityValidationErrors)
                {
                    foreach (var error in validationError.ValidationErrors)
                    {
                        StaticPool.SaveToLogFile($"Property: {error.PropertyName} Error: {error.ErrorMessage}");
                    }
                }
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile(ex.ToString());
                Console.WriteLine(ex);
            }

            return ret;
        }
        public bool Update(tblCamera camera)
        {
            bool ret = false;
            try
            {
                if (camera != null)
                {
                    SqlParameter[] pars = new SqlParameter[60];

                    pars[0] = new SqlParameter("@ID", SqlDbType.Int);
                    pars[0].Value = camera.ID;

                    pars[1] = new SqlParameter("@Name", SqlDbType.NVarChar, 100);
                    pars[1].Value = camera.Name ?? "";

                    pars[2] = new SqlParameter("@VideoSource", SqlDbType.NVarChar, 100);
                    pars[2].Value = camera.VideoSource ?? "";

                    pars[3] = new SqlParameter("@Chanel", SqlDbType.Int);
                    pars[3].Value = camera.Chanel.HasValue ? (object)camera.Chanel.Value : DBNull.Value;

                    pars[4] = new SqlParameter("@StreamIndex", SqlDbType.Int);
                    pars[4].Value = camera.StreamIndex.HasValue ? (object)camera.StreamIndex.Value : DBNull.Value;

                    pars[5] = new SqlParameter("@Login", SqlDbType.NVarChar, 100);
                    pars[5].Value = camera.Login ?? "";

                    pars[6] = new SqlParameter("@Password", SqlDbType.NVarChar, 100);
                    pars[6].Value = camera.Password ?? "";

                    pars[7] = new SqlParameter("@CameraType", SqlDbType.NVarChar, 20);
                    pars[7].Value = camera.CameraType ?? "";

                    pars[8] = new SqlParameter("@StreamType", SqlDbType.NVarChar, 20);
                    pars[8].Value = camera.StreamType ?? "";

                    pars[9] = new SqlParameter("@ProtocolType", SqlDbType.NVarChar, 20);
                    pars[9].Value = camera.ProtocolType ?? "";

                    pars[10] = new SqlParameter("@Resolution", SqlDbType.NVarChar, 20);
                    pars[10].Value = camera.Resolution ?? "";

                    pars[11] = new SqlParameter("@Quality", SqlDbType.NVarChar, 20);
                    pars[11].Value = camera.Quality ?? "";

                    pars[12] = new SqlParameter("@FrameRate", SqlDbType.Int);
                    pars[12].Value = camera.FrameRate.HasValue ? (object)camera.FrameRate.Value : DBNull.Value;

                    pars[13] = new SqlParameter("@EnableDualStream", SqlDbType.Bit);
                    pars[13].Value = camera.EnableDualStream.HasValue ? (object)camera.EnableDualStream.Value : DBNull.Value;

                    pars[14] = new SqlParameter("@StreamType2", SqlDbType.NVarChar, 20);
                    pars[14].Value = camera.StreamType2 ?? "";

                    pars[15] = new SqlParameter("@FlipX", SqlDbType.Bit);
                    pars[15].Value = camera.FlipX.HasValue ? (object)camera.FlipX.Value : DBNull.Value;

                    pars[16] = new SqlParameter("@FlipY", SqlDbType.Bit);
                    pars[16].Value = camera.FlipY.HasValue ? (object)camera.FlipY.Value : DBNull.Value;

                    pars[17] = new SqlParameter("@Rotare90", SqlDbType.Bit);
                    pars[17].Value = camera.Rotare90.HasValue ? (object)camera.Rotare90.Value : DBNull.Value;

                    pars[18] = new SqlParameter("@TextOverlay", SqlDbType.NVarChar, 50);
                    pars[18].Value = camera.TextOverlay ?? "";

                    pars[19] = new SqlParameter("@TextOverlayColor", SqlDbType.NVarChar, 50);
                    pars[19].Value = camera.TextOverlayColor ?? "";

                    pars[20] = new SqlParameter("@TextOverlayLocation", SqlDbType.NVarChar, 50);
                    pars[20].Value = camera.TextOverlayLocation ?? "";

                    pars[21] = new SqlParameter("@TextOverlaySize", SqlDbType.Int);
                    pars[21].Value = camera.TextOverlaySize.HasValue ? (object)camera.TextOverlaySize.Value : DBNull.Value;

                    pars[22] = new SqlParameter("@ShowOverlayFrameRate", SqlDbType.Bit);
                    pars[22].Value = camera.ShowOverlayFrameRate.HasValue ? (object)camera.ShowOverlayFrameRate.Value : DBNull.Value;

                    pars[23] = new SqlParameter("@DisplayRate", SqlDbType.Int);
                    pars[23].Value = camera.DisplayRate.HasValue ? (object)camera.DisplayRate.Value : DBNull.Value;

                    pars[24] = new SqlParameter("@EnableMotionDetection", SqlDbType.Bit);
                    pars[24].Value = camera.EnableMotionDetection.HasValue ? (object)camera.EnableMotionDetection.Value : DBNull.Value;

                    pars[25] = new SqlParameter("@MotionDetectionInterval", SqlDbType.Int);
                    pars[25].Value = camera.MotionDetectionInterval.HasValue ? (object)camera.MotionDetectionInterval.Value : DBNull.Value;

                    pars[26] = new SqlParameter("@MotionAlarmLevel", SqlDbType.Int);
                    pars[26].Value = camera.MotionAlarmLevel.HasValue ? (object)camera.MotionAlarmLevel.Value : DBNull.Value;

                    pars[27] = new SqlParameter("@MotionRegions", SqlDbType.NVarChar, 50);
                    pars[27].Value = camera.MotionRegions ?? "";

                    pars[28] = new SqlParameter("@DisplayMotionRegion", SqlDbType.Bit);
                    pars[28].Value = camera.DisplayMotionRegion.HasValue ? (object)camera.DisplayMotionRegion.Value : DBNull.Value;

                    pars[29] = new SqlParameter("@UsingDeinterlaceFilter", SqlDbType.Bit);
                    pars[29].Value = camera.UsingDeinterlaceFilter.HasValue ? (object)camera.UsingDeinterlaceFilter.Value : DBNull.Value;

                    pars[30] = new SqlParameter("@DeinterlaceFilterName", SqlDbType.NVarChar, 50);
                    pars[30].Value = camera.DeinterlaceFilterName ?? "";

                    pars[31] = new SqlParameter("@UsingPlugins", SqlDbType.Int);
                    pars[31].Value = camera.UsingPlugins.HasValue ? (object)camera.UsingPlugins.Value : DBNull.Value;

                    pars[32] = new SqlParameter("@Description", SqlDbType.NVarChar, 100);
                    pars[32].Value = camera.Description ?? "";

                    pars[33] = new SqlParameter("@LPRRegions", SqlDbType.NVarChar, 50);
                    pars[33].Value = camera.LPRRegions ?? "";

                    pars[34] = new SqlParameter("@RecognitionRegions", SqlDbType.NVarChar, 50);
                    pars[34].Value = camera.RecognitionRegions ?? "";

                    pars[35] = new SqlParameter("@MinPlateWidth", SqlDbType.Int);
                    pars[35].Value = camera.MinPlateWidth.HasValue ? (object)camera.MinPlateWidth.Value : DBNull.Value;

                    pars[36] = new SqlParameter("@MinPlateHeight", SqlDbType.Int);
                    pars[36].Value = camera.MinPlateHeight.HasValue ? (object)camera.MinPlateHeight.Value : DBNull.Value;

                    pars[37] = new SqlParameter("@MaxPlateWidth", SqlDbType.Int);
                    pars[37].Value = camera.MaxPlateWidth.HasValue ? (object)camera.MaxPlateWidth.Value : DBNull.Value;

                    pars[38] = new SqlParameter("@MaxPlateHeight", SqlDbType.Int);
                    pars[38].Value = camera.MaxPlateHeight.HasValue ? (object)camera.MaxPlateHeight.Value : DBNull.Value;

                    pars[39] = new SqlParameter("@GateID", SqlDbType.Int);
                    pars[39].Value = camera.GateID.HasValue ? (object)camera.GateID.Value : DBNull.Value;

                    pars[40] = new SqlParameter("@LaneID", SqlDbType.Int);
                    pars[40].Value = camera.LaneID.HasValue ? (object)camera.LaneID.Value : DBNull.Value;

                    pars[41] = new SqlParameter("@LaneDirection", SqlDbType.Int);
                    pars[41].Value = camera.LaneDirection.HasValue ? (object)camera.LaneDirection.Value : DBNull.Value;

                    pars[42] = new SqlParameter("@LaneLocation", SqlDbType.NVarChar, 50);
                    pars[42].Value = camera.LaneLocation ?? "";

                    pars[43] = new SqlParameter("@LaneDescription", SqlDbType.NVarChar, 100);
                    pars[43].Value = camera.LaneDescription ?? "";

                    pars[44] = new SqlParameter("@GPS", SqlDbType.NVarChar);
                    pars[44].Value = camera.GPS ?? "";

                    pars[45] = new SqlParameter("@CaptureMode", SqlDbType.Int);
                    pars[45].Value = camera.CaptureMode.HasValue ? (object)camera.CaptureMode.Value : DBNull.Value;

                    pars[46] = new SqlParameter("@CaptureInterval", SqlDbType.Int);
                    pars[46].Value = camera.CaptureInterval.HasValue ? (object)camera.CaptureInterval.Value : DBNull.Value;

                    pars[47] = new SqlParameter("@Input", SqlDbType.Int);
                    pars[47].Value = camera.Input.HasValue ? (object)camera.Input.Value : DBNull.Value;

                    pars[48] = new SqlParameter("@TGCX", SqlDbType.Int);
                    pars[48].Value = camera.TGCX.HasValue ? (object)camera.TGCX.Value : DBNull.Value;

                    pars[49] = new SqlParameter("@TGN", SqlDbType.Int);
                    pars[49].Value = camera.TGN.HasValue ? (object)camera.TGN.Value : DBNull.Value;

                    pars[50] = new SqlParameter("@EnableExternalANPRServer", SqlDbType.Bit);
                    pars[50].Value = camera.EnableExternalANPRServer.HasValue ? (object)camera.EnableExternalANPRServer.Value : DBNull.Value;

                    pars[51] = new SqlParameter("@ExternalANPRServerIP", SqlDbType.NVarChar, 50);
                    pars[51].Value = camera.ExternalANPRServerIP ?? "";

                    pars[52] = new SqlParameter("@VideoPath", SqlDbType.NVarChar, 100);
                    pars[52].Value = camera.VideoPath ?? "";

                    pars[53] = new SqlParameter("@MotionPolygonPointString", SqlDbType.NVarChar, 50);
                    pars[53].Value = camera.MotionPolygonPointString ?? "";

                    pars[54] = new SqlParameter("@SyncID", SqlDbType.NVarChar, 50);
                    pars[54].Value = camera.SyncID ?? "";

                    pars[55] = new SqlParameter("@ExternalANPRServerPort", SqlDbType.Int);
                    pars[55].Value = camera.ExternalANPRServerPort.HasValue ? (object)camera.ExternalANPRServerPort.Value : DBNull.Value;

                    pars[56] = new SqlParameter("@MinFaceWidth", SqlDbType.Int);
                    pars[56].Value = camera.MinFaceWidth.HasValue ? (object)camera.MinFaceWidth.Value : DBNull.Value;

                    pars[57] = new SqlParameter("@MinFaceHeight", SqlDbType.Int);
                    pars[57].Value = camera.MinFaceHeight.HasValue ? (object)camera.MinFaceHeight.Value : DBNull.Value;

                    pars[58] = new SqlParameter("@MaxFaceWidth", SqlDbType.Int);
                    pars[58].Value = camera.MaxFaceWidth.HasValue ? (object)camera.MaxFaceWidth.Value : DBNull.Value;

                    pars[59] = new SqlParameter("@MaxFaceHeight", SqlDbType.Int);
                    pars[59].Value = camera.MaxFaceHeight.HasValue ? (object)camera.MaxFaceHeight.Value : DBNull.Value;

                    string query = @"UPDATE tblCamera
                                    SET 
                                        Name = @Name,
                                        VideoSource = @VideoSource,
                                        Chanel = @Chanel,
                                        StreamIndex = @StreamIndex,
                                        Login = @Login,
                                        Password = @Password,
                                        CameraType = @CameraType,
                                        StreamType = @StreamType,
                                        ProtocolType = @ProtocolType,
                                        Resolution = @Resolution,
                                        Quality = @Quality,
                                        FrameRate = @FrameRate,
                                        EnableDualStream = @EnableDualStream,
                                        StreamType2 = @StreamType2,
                                        FlipX = @FlipX,
                                        FlipY = @FlipY,
                                        Rotare90 = @Rotare90,
                                        TextOverlay = @TextOverlay,
                                        TextOverlayColor = @TextOverlayColor,
                                        TextOverlayLocation = @TextOverlayLocation,
                                        TextOverlaySize = @TextOverlaySize,
                                        ShowOverlayFrameRate = @ShowOverlayFrameRate,
                                        DisplayRate = @DisplayRate,
                                        EnableMotionDetection = @EnableMotionDetection,
                                        MotionDetectionInterval = @MotionDetectionInterval,
                                        MotionAlarmLevel = @MotionAlarmLevel,
                                        MotionRegions = @MotionRegions,
                                        DisplayMotionRegion = @DisplayMotionRegion,
                                        UsingDeinterlaceFilter = @UsingDeinterlaceFilter,
                                        DeinterlaceFilterName = @DeinterlaceFilterName,
                                        UsingPlugins = @UsingPlugins,
                                        Description = @Description,
                                        LPRRegions = @LPRRegions,
                                        RecognitionRegions = @RecognitionRegions,
                                        MinPlateWidth = @MinPlateWidth,
                                        MinPlateHeight = @MinPlateHeight,
                                        MaxPlateWidth = @MaxPlateWidth,
                                        MaxPlateHeight = @MaxPlateHeight,
                                        MinFaceWidth = @MinFaceWidth,
                                        MinFaceHeight = @MinFaceHeight,
                                        MaxFaceWidth = @MaxFaceWidth,
                                        MaxFaceHeight = @MaxFaceHeight,
                                        GateID = @GateID,
                                        LaneID = @LaneID,
                                        LaneDirection = @LaneDirection,
                                        LaneLocation = @LaneLocation,
                                        LaneDescription = @LaneDescription,
                                        GPS = @GPS,
                                        CaptureMode = @CaptureMode,
                                        CaptureInterval = @CaptureInterval,
                                        Input = @Input,
                                        TGCX = @TGCX,
                                        TGN = @TGN,
                                        EnableExternalANPRServer = @EnableExternalANPRServer,
                                        ExternalANPRServerIP = @ExternalANPRServerIP,
                                        VideoPath = @VideoPath,
                                        MotionPolygonPointString = @MotionPolygonPointString,
                                        SyncID = @SyncID,
                                        ExternalANPRServerPort = @ExternalANPRServerPort
                                    WHERE ID = @ID";

                    return dataProvider.Entities.Database.ExecuteSqlCommand(query, pars) > 0;
                }
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile(ex.ToString());
            }

            return ret;
        }

        public tblCamera GetByName(string name)
        {
            tblCamera objNV = null;
            try
            {
                objNV = dataProvider.Entities.tblCameras.Where(e => e.Name == name).FirstOrDefault();
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile(ex.ToString()); Console.WriteLine(ex);
            }

            return objNV;
        }
        public bool ClearAndAddNewList(List<tblCamera> companies)
        {
            bool ret = false;
            using (DbContextTransaction transaction = dataProvider.Entities.Database.BeginTransaction())
            {
                try
                {
                    foreach (var item in dataProvider.Entities.tblCameras)
                    {
                        dataProvider.Entities.tblCameras.Remove(item);
                    }
                    if (companies != null && companies.Count > 0)
                    {
                        dataProvider.Entities.tblCameras.AddRange(companies);
                    }
                    dataProvider.Entities.SaveChanges();
                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    StaticPool.SaveToLogFile($"Error while ClearAndAddNewList companies: " + ex.ToString());
                }
                return ret;
            }

        }
        public tblCamera GetBySyncID(string syncID)
        {
            tblCamera objNV = null;
            try
            {
                return dataProvider.Entities.tblCameras.ToList().Where(e => e.SyncID == syncID).FirstOrDefault();
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile(ex.ToString()); Console.WriteLine(ex);
            }

            return objNV;
        }
        public async Task<string> GetAutoName(string preCode = "CAM")
        {
            try
            {
                string value = "";
                //string value = await RestService.GetCompanyCode();
                return value;

            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile(ex.ToString()); Console.WriteLine(ex);
            }
            return "";

        }
    }
}
