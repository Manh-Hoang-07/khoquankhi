using System;
using System.Collections.Concurrent;
using System.ComponentModel;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Models.Results;

namespace STM_AnNinh.Cameras
{
    public partial class ucCamera
    {
        #region Lưu người (PAR) vào Elasticsearch tblpar_yyyy_MM

        // Cờ 0/1: 1 nghĩa là SaveParDatabaseWorker đang chạy (hoặc đã claim lượt chạy).
        // Theo đúng mẫu SaveBSDatabaseWorker của biển số.
        private int saveParWorkerDangChay;

        /// <summary>Khởi động SaveParDatabaseWorker nếu hàng đợi không rỗng và worker chưa chạy. An toàn gọi từ nhiều luồng.</summary>
        private void KichHoatLuuPar()
        {
            if (hangDoiLuuParES.IsEmpty) return;
            if (System.Threading.Interlocked.CompareExchange(ref saveParWorkerDangChay, 1, 0) != 0) return;
            try
            {
                if (!SaveParDatabaseWorker.IsBusy)
                {
                    SaveParDatabaseWorker.RunWorkerAsync();
                    return;
                }
            }
            catch (InvalidOperationException)
            {
                // Worker vừa kết thúc và RunWorkerCompleted chưa kịp reset cờ; handler đó sẽ kích hoạt lại.
            }
            System.Threading.Interlocked.Exchange(ref saveParWorkerDangChay, 0);
        }

        private void SaveParDatabaseWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            System.Threading.Interlocked.Exchange(ref saveParWorkerDangChay, 0);
            if (!prepareToStop && !hangDoiLuuParES.IsEmpty)
                KichHoatLuuPar();
        }

        private void SaveParDatabaseWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            ObjectPar_ElasticSearch objectLuuES = null;
            while (!worker.CancellationPending && !prepareToStop && hangDoiLuuParES.TryDequeue(out objectLuuES))
            {
                try
                {
                    XuLyThongTinPar(objectLuuES);
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.AI, "Lỗi SaveParDatabaseWorker", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
                }
            }
        }

        private void XuLyThongTinPar(ObjectPar_ElasticSearch objectLuuES)
        {
            if (objectLuuES == null) return;

            ParLuuES parLuuES = new ParLuuES();
            parLuuES.CameraID = objectLuuES.CamID;
            parLuuES.ngaygio = objectLuuES.ngayGio;
            parLuuES.IPMayXuLy = AppState.configs.ipMayTinh;
            parLuuES.camera_name = tenCameras ?? "";
            parLuuES.track_id = objectLuuES.track_id;
            parLuuES.event_date_time = objectLuuES.ngayGio.ToString("yyyy-MM-dd") + "T" + objectLuuES.ngayGio.ToString("HH:mm:ss.fffffff") + "+07:00";
            parLuuES.fileAnhCrop = objectLuuES.fileAnhCrop ?? "";
            parLuuES.fileAnhGoc = objectLuuES.fileAnhGoc ?? "";
            parLuuES.detection_score = objectLuuES.detection_score;
            parLuuES.gender = objectLuuES.gender ?? "";
            parLuuES.gender_score = objectLuuES.gender_score;
            parLuuES.top = objectLuuES.top ?? "";
            parLuuES.top_score = objectLuuES.top_score;
            parLuuES.bottom = objectLuuES.bottom ?? "";
            parLuuES.bottom_score = objectLuuES.bottom_score;
            parLuuES.hat = objectLuuES.hat;
            parLuuES.hat_score = objectLuuES.hat_score;
            parLuuES.bag = objectLuuES.bag;
            parLuuES.bag_score = objectLuuES.bag_score;
            parLuuES.embedding = objectLuuES.embedding ?? new System.Collections.Generic.List<float>();
            parLuuES.recPerson = objectLuuES.recPerson.X + ";" + objectLuuES.recPerson.Y + ";" + objectLuuES.recPerson.Width + ";" + objectLuuES.recPerson.Height;
            parLuuES.recGioiHan = objectLuuES.recGioiHan.X + ";" + objectLuuES.recGioiHan.Y + ";" + objectLuuES.recGioiHan.Width + ";" + objectLuuES.recGioiHan.Height;
            parLuuES.recognizeTime = objectLuuES.recognizeTime;
            parLuuES.traLoiFull_AI = objectLuuES.traLoiFull_AI ?? "";

            LuuParVaoElasticSearch(parLuuES, objectLuuES.ngayGio);
        }

        // Tạo index theo tên index, khóa theo từng tên để hai camera cùng ghi
        // tháng mới không tạo song song (race: Exists->false ở cả hai, cả hai Create).
        // Index đã tạo xong thì nhớ lại, không hỏi ES cho mỗi người.
        private static readonly ConcurrentDictionary<string, object> khoasTaoIndexParES = new ConcurrentDictionary<string, object>();
        private static readonly ConcurrentDictionary<string, byte> indexParESDaTao = new ConcurrentDictionary<string, byte>();

        private static void TaoIndexParNeuChuaCo(string tenIndex)
        {
            if (indexParESDaTao.ContainsKey(tenIndex)) return;
            var khoa = khoasTaoIndexParES.GetOrAdd(tenIndex, _ => new object());
            lock (khoa)
            {
                if (indexParESDaTao.ContainsKey(tenIndex)) return;
                if (!AppState.configs.clientES.Indices.Exists(tenIndex).Exists)
                {
                    var created = AppState.configs.clientES.Indices.Create(tenIndex, c => c
                         .Map<ParLuuES>(m => m.AutoMap()));
                    if (!created.IsValid && !AppState.configs.clientES.Indices.Exists(tenIndex).Exists)
                        throw new InvalidOperationException("Không tạo được index PAR: " + created.DebugInformation);
                }
                indexParESDaTao[tenIndex] = 1;
            }
        }

        private void LuuParVaoElasticSearch(ParLuuES parLuuES, DateTime ngayGio)
        {
            try
            {
                string tenBangHangThang = "tblpar_" + ngayGio.ToString("yyyy_MM");
                TaoIndexParNeuChuaCo(tenBangHangThang);

                var response = AppState.configs.clientES.Index(parLuuES, idx => idx.Index(tenBangHangThang));
                if (!response.IsValid || string.IsNullOrWhiteSpace(response.Id))
                {
                    indexParESDaTao.TryRemove(tenBangHangThang, out _);
                    throw new InvalidOperationException("Không lưu được PAR vào ES: " + response.DebugInformation);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lỗi LuuParVaoElasticSearch", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }

        #endregion
    }
}
