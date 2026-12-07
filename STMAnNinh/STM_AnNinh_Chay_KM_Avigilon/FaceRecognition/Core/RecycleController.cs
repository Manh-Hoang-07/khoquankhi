using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using STM_AnNinh.Forms.Main;

namespace STM_AnNinh.Core
{
    public class RecycleController
    {
        #region Fields

        // số hàng đợi chứa file chờ xóa, và số hàng đợi chứa thư mục chờ xóa
        private const int SoHangDoiFile = 14;
        private const int SoHangDoiThuMuc = 2;

        // Số worker thực sự được tạo để xóa file. Lưu ý: hiện chỉ có 5 worker xử lý 5 hàng đợi file đầu tiên (hàng đợi 1..5);
        // các hàng đợi file còn lại và hàng đợi thư mục chưa có worker nào xử lý, nên file/thư mục đưa vào đó chỉ nằm chờ trong bộ nhớ.
        private const int SoWorkerXoaFile = 5;

        // file / thư mục chờ xóa
        private readonly Queue[] fileToDeletes = TaoHangDoi(SoHangDoiFile);
        private readonly Queue[] folderToDeletes = TaoHangDoi(SoHangDoiThuMuc);

        private System.Timers.Timer deleteTimer = new System.Timers.Timer();
        private BackgroundWorker[] deleteWorkers = new BackgroundWorker[SoWorkerXoaFile];
        private DoWorkEventHandler[] deleteHandlers = new DoWorkEventHandler[SoWorkerXoaFile];

        private int fileIndex = 0;
        private int folderIndex = 0;

        #endregion

        #region Properties

        public int FileToDeleteCount
        {
            get
            {
                int tong = 0;
                foreach (Queue q in fileToDeletes)
                    tong += q.Count;
                return tong;
            }
        }

        public int FolderToDeleteCount
        {
            get
            {
                int tong = 0;
                foreach (Queue q in folderToDeletes)
                    tong += q.Count;
                return tong;
            }
        }

        #endregion

        #region Constructor / destructor

        public RecycleController()
        {
            InitialDeleteWorker();

            // delete timer
            deleteTimer.AutoReset = true;
            deleteTimer.Interval = 5; //mili second
            deleteTimer.Elapsed += new System.Timers.ElapsedEventHandler(deleteTimer_Tick);
            GC.KeepAlive(deleteTimer);
            deleteTimer.Enabled = true;
        }

        ~RecycleController()
        {
            ClearQueues();

            deleteTimer.Stop();
            deleteTimer.Enabled = false;

            CloseDeleteWorker();
        }

        #endregion

        #region Thêm file / thư mục cần xóa

        public void AddFile(string filePath)
        {
            fileIndex++;
            if (fileIndex > 10000)
                fileIndex = 0;

            ThemFileVaoHangDoi(filePath, fileIndex % SoHangDoiFile);
        }

        public void AddFiles(List<string> filePaths)
        {
            for (int i = 0; i < filePaths.Count; i++)
                ThemFileVaoHangDoi(filePaths[i], i % SoHangDoiFile);
        }

        public void AddFolder(string folderPath)
        {
            folderIndex++;
            if (folderIndex > 10000)
                folderIndex = 0;

            if (folderIndex % 2 == 0)
                folderToDeletes[0].Enqueue(folderPath);
            else
                folderToDeletes[1].Enqueue(folderPath);
        }

        // Phân file vào hàng đợi theo số dư: 1..13 vào hàng đợi 1..13, số dư 0 vào hàng đợi 14 (cuối cùng)
        private void ThemFileVaoHangDoi(string filePath, int soDu)
        {
            Queue hangDoi = (soDu >= 1 && soDu < SoHangDoiFile) ? fileToDeletes[soDu - 1] : fileToDeletes[SoHangDoiFile - 1];

            if (!hangDoi.Contains(filePath))
                hangDoi.Enqueue(filePath);
        }

        #endregion

        #region Start / stop

        public void Stop()
        {
            deleteTimer.Stop();
            deleteTimer.Enabled = false;

            foreach (BackgroundWorker worker in deleteWorkers)
            {
                if (worker != null)
                    worker.CancelAsync();
            }

            ClearQueues();
        }

        // close delete worker
        public void CloseDeleteWorker()
        {
            for (int i = 0; i < deleteWorkers.Length; i++)
            {
                if (deleteWorkers[i] != null)
                {
                    deleteWorkers[i].DoWork -= deleteHandlers[i];
                    deleteWorkers[i].CancelAsync();
                    deleteWorkers[i] = null;
                }
            }
        }

        private void ClearQueues()
        {
            foreach (Queue q in fileToDeletes)
                q.Clear();

            foreach (Queue q in folderToDeletes)
                q.Clear();
        }

        #endregion

        #region Delete workers

        private static Queue[] TaoHangDoi(int soLuong)
        {
            Queue[] hangDois = new Queue[soLuong];
            for (int i = 0; i < soLuong; i++)
                hangDois[i] = new Queue();
            return hangDois;
        }

        // initial delete worker
        private void InitialDeleteWorker()
        {
            for (int i = 0; i < SoWorkerXoaFile; i++)
            {
                Queue hangDoi = fileToDeletes[i];

                BackgroundWorker worker = new BackgroundWorker();
                worker.WorkerSupportsCancellation = true;
                worker.WorkerReportsProgress = true;

                deleteHandlers[i] = new DoWorkEventHandler((sender, e) => XoaMotFile(sender as BackgroundWorker, hangDoi));
                worker.DoWork += deleteHandlers[i];

                deleteWorkers[i] = worker;
            }
        }

        // delete timer tick
        private void deleteTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                foreach (BackgroundWorker worker in deleteWorkers)
                {
                    if (worker != null && !worker.IsBusy)
                        worker.RunWorkerAsync();
                }
            }
            catch (Exception)
            {
                // lỗi khi chạy worker (ví dụ đang đóng) được bỏ qua
            }
        }

        // lấy 1 file ở đầu hàng đợi ra xóa
        private void XoaMotFile(BackgroundWorker worker, Queue hangDoi)
        {
            if (worker.CancellationPending)
                return;

            try
            {
                if (hangDoi.Count > 0)
                {
                    string fileName = (string)hangDoi.Dequeue();

                    if (!string.IsNullOrEmpty(fileName))
                        File.Delete(fileName);
                }
            }
            catch (Exception ex)
            {
                MainForm.configs.LogError(ex);
            }
        }

        #endregion
    }
}
