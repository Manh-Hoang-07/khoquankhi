using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Core.Storage
{
    /// <summary>
    /// Xóa file / thư mục ở nền. Một luồng xóa file và một luồng xóa thư mục, mỗi luồng ngủ khi hàng đợi trống
    /// (không dùng timer thăm dò), nên không tốn CPU lúc rảnh và xử lý hết mọi mục đã đưa vào.
    /// </summary>
    public class RecycleController
    {
        #region Fields

        // Giới hạn hàng đợi để RAM không phình vô hạn nếu đĩa xóa không theo kịp; vượt giới hạn thì bỏ mục mới
        // (ảnh tạm bị bỏ sót sẽ được dọn khi xóa thư mục theo ngày / dung lượng).
        private const int GioiHanHangDoiFile = 200000;
        private const int GioiHanHangDoiThuMuc = 1000;
        private const int ChuKyBaoCaoMs = 60000;

        private readonly BlockingCollection<string> fileToDeletes = new BlockingCollection<string>(GioiHanHangDoiFile);
        private readonly BlockingCollection<string> folderToDeletes = new BlockingCollection<string>(GioiHanHangDoiThuMuc);

        // thư mục đã nằm trong hàng đợi hoặc đang xóa: tránh đưa trùng (bộ chọn thư mục cũ nhất sẽ chọn lại đúng thư mục đó mỗi lượt)
        private readonly HashSet<string> folderDangCho = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly object khoaFolder = new object();

        private readonly CancellationTokenSource huy = new CancellationTokenSource();
        private readonly Thread luongXoaFile;
        private readonly Thread luongXoaThuMuc;

        private long soFileBoQua;      // file bị bỏ vì hàng đợi đầy
        private long soFileDaXoa;
        private long soFileLoi;
        private volatile bool daDung;

        #endregion

        #region Properties

        public int FileToDeleteCount { get { return fileToDeletes.Count; } }

        public int FolderToDeleteCount
        {
            get { lock (khoaFolder) return folderDangCho.Count; }
        }

        #endregion

        #region Constructor

        public RecycleController()
        {
            luongXoaFile = new Thread(VongXoaFile) { IsBackground = true, Name = "RecycleFile" };
            luongXoaThuMuc = new Thread(VongXoaThuMuc) { IsBackground = true, Name = "RecycleFolder" };
            luongXoaFile.Start();
            luongXoaThuMuc.Start();
        }

        #endregion

        #region Thêm file / thư mục cần xóa

        public void AddFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || daDung)
                return;

            try
            {
                // TryAdd không chặn: hàng đợi đầy thì trả false, luồng chụp ảnh không bị đứng
                if (!fileToDeletes.TryAdd(filePath))
                    Interlocked.Increment(ref soFileBoQua);
            }
            catch (InvalidOperationException)
            {
                // đã dừng
            }
        }

        public void AddFiles(List<string> filePaths)
        {
            for (int i = 0; i < filePaths.Count; i++)
                AddFile(filePaths[i]);
        }

        public void AddFolder(string folderPath)
        {
            if (string.IsNullOrEmpty(folderPath) || daDung)
                return;

            lock (khoaFolder)
            {
                if (!folderDangCho.Add(folderPath))
                    return;
            }

            bool themDuoc = false;
            try
            {
                themDuoc = folderToDeletes.TryAdd(folderPath);
            }
            catch (InvalidOperationException)
            {
                // đã dừng
            }

            if (!themDuoc)
            {
                lock (khoaFolder)
                    folderDangCho.Remove(folderPath);
            }
        }

        #endregion

        #region Start / stop

        public void Stop()
        {
            daDung = true;
            try { huy.Cancel(); } catch (ObjectDisposedException) { }
            try { fileToDeletes.CompleteAdding(); } catch (ObjectDisposedException) { }
            try { folderToDeletes.CompleteAdding(); } catch (ObjectDisposedException) { }
        }

        #endregion

        #region Luồng xóa

        // xóa liên tục khi còn việc, ngủ khi hàng đợi trống; cứ mỗi phút ghi một dòng thống kê nếu có bất thường
        private void VongXoaFile()
        {
            long moc = Environment.TickCount;
            long lanBaoCaoCuoi = moc;

            while (!huy.IsCancellationRequested)
            {
                string fileName;
                try
                {
                    if (fileToDeletes.TryTake(out fileName, 1000, huy.Token))
                    {
                        try
                        {
                            File.Delete(fileName);
                            Interlocked.Increment(ref soFileDaXoa);
                        }
                        catch (Exception ex)
                        {
                            Interlocked.Increment(ref soFileLoi);
                            GhiLoi(ex);
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                    return;
                }
                catch (InvalidOperationException)
                {
                    return; // đã CompleteAdding và hết hàng
                }

                if (Environment.TickCount - lanBaoCaoCuoi >= ChuKyBaoCaoMs)
                {
                    lanBaoCaoCuoi = Environment.TickCount;
                    BaoCaoThongKe();
                }
            }
        }

        private void VongXoaThuMuc()
        {
            while (!huy.IsCancellationRequested)
            {
                string folder;
                try
                {
                    if (!folderToDeletes.TryTake(out folder, 1000, huy.Token))
                        continue;
                }
                catch (OperationCanceledException)
                {
                    return;
                }
                catch (InvalidOperationException)
                {
                    return;
                }

                try
                {
                    if (Directory.Exists(folder))
                        Directory.Delete(folder, true);
                }
                catch (Exception ex)
                {
                    GhiLoi(ex);
                }
                finally
                {
                    lock (khoaFolder)
                        folderDangCho.Remove(folder);
                }
            }
        }

        private void BaoCaoThongKe()
        {
            long boQua = Interlocked.Exchange(ref soFileBoQua, 0);
            long loi = Interlocked.Exchange(ref soFileLoi, 0);
            long daXoa = Interlocked.Exchange(ref soFileDaXoa, 0);
            if (boQua == 0 && loi == 0)
                return;

            try
            {
                AppLog.Add(LogType.Warning, LogModule.Storage, "RecycleController 1 phút: xóa file, lỗi, bỏ qua do hàng đợi đầy, còn chờ", data: new { daXoa = daXoa, loi = loi, boQua = boQua, fileToDeletesCount = fileToDeletes.Count });
            }
            catch (Exception)
            {
            }
        }

        private static void GhiLoi(Exception ex)
        {
            try
            {
                AppLog.Add(LogType.Error, LogModule.Storage, "Lỗi trong RecycleController", ex);
            }
            catch (Exception)
            {
                // chưa có cấu hình / đang đóng: bỏ qua
            }
        }

        #endregion
    }
}
