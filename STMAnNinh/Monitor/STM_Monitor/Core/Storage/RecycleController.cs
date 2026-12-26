using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.Threading;
using System.ComponentModel;
using System.IO;
using STM_Monitor.Core.Logging;

namespace STM_Monitor.Core.Storage
{
    public class RecycleController
    {
        // file to delete
        private Queue fileToDelete1s = new Queue();
        private Queue fileToDelete2s = new Queue();
        private Queue fileToDelete3s = new Queue();
        private Queue fileToDelete4s = new Queue();
        private Queue fileToDelete5s = new Queue();
        private Queue fileToDelete6s = new Queue();
        private Queue fileToDelete7s = new Queue();
        private Queue fileToDelete8s = new Queue();
        private Queue fileToDelete9s = new Queue();
        private Queue fileToDelete10s = new Queue();
        private Queue fileToDelete11s = new Queue();
        private Queue fileToDelete12s = new Queue();
        private Queue fileToDelete13s = new Queue();
        private Queue fileToDelete14s = new Queue();

        private Queue folderToDelete1s = new Queue();
        private Queue folderToDelete2s = new Queue();

        private System.Timers.Timer deleteTimer = new System.Timers.Timer();
        private BackgroundWorker deleteWorker1 = null;
        private BackgroundWorker deleteWorker2 = null;
        private BackgroundWorker deleteWorker3 = null;
        private BackgroundWorker deleteWorker4 = null;
        private BackgroundWorker deleteWorker5 = null;
        private BackgroundWorker deleteWorker6 = null;
        private BackgroundWorker deleteWorker7 = null;
        private BackgroundWorker deleteWorker8 = null;
        private BackgroundWorker deleteWorker9 = null;
        private BackgroundWorker deleteWorker10 = null;
        private BackgroundWorker deleteWorker11 = null;
        private BackgroundWorker deleteWorker12 = null;
        private BackgroundWorker deleteWorker13 = null;
        private BackgroundWorker deleteWorker14 = null;
        private BackgroundWorker deleteWorker15 = null;
        private BackgroundWorker deleteWorker16 = null;

        public int FileToDeleteCount
        {
            get
            {
                return fileToDelete1s.Count +
                    fileToDelete2s.Count +
                    fileToDelete3s.Count +
                    fileToDelete4s.Count +
                    fileToDelete5s.Count +
                    fileToDelete6s.Count +
                    fileToDelete7s.Count +
                    fileToDelete8s.Count +
                    fileToDelete9s.Count +
                    fileToDelete10s.Count +
                    fileToDelete11s.Count +
                    fileToDelete12s.Count +
                    fileToDelete13s.Count +
                    fileToDelete14s.Count;
            }
        }

        public int FolderToDeleteCount
        {
            get { return folderToDelete1s.Count + folderToDelete2s.Count; }
        }

        // constructor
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

        // delete timer tick
        private void deleteTimer_Tick(object sender, EventArgs e)
        {
            if (deleteWorker1 != null && !deleteWorker1.IsBusy)
                deleteWorker1.RunWorkerAsync();

            if (deleteWorker2 != null && !deleteWorker2.IsBusy)
                deleteWorker2.RunWorkerAsync();

            if (deleteWorker3 != null && !deleteWorker3.IsBusy)
                deleteWorker3.RunWorkerAsync();

            if (deleteWorker4 != null && !deleteWorker4.IsBusy)
                deleteWorker4.RunWorkerAsync();

            if (deleteWorker5 != null && !deleteWorker5.IsBusy)
                deleteWorker5.RunWorkerAsync();

            if (deleteWorker6 != null && !deleteWorker6.IsBusy)
                deleteWorker6.RunWorkerAsync();

            if (deleteWorker7 != null && !deleteWorker7.IsBusy)
                deleteWorker7.RunWorkerAsync();

            if (deleteWorker8 != null && !deleteWorker8.IsBusy)
                deleteWorker8.RunWorkerAsync();

            if (deleteWorker9 != null && !deleteWorker9.IsBusy)
                deleteWorker9.RunWorkerAsync();

            if (deleteWorker10 != null && !deleteWorker10.IsBusy)
                deleteWorker10.RunWorkerAsync();

            if (deleteWorker11 != null && !deleteWorker11.IsBusy)
                deleteWorker11.RunWorkerAsync();

            if (deleteWorker12 != null && !deleteWorker12.IsBusy)
                deleteWorker12.RunWorkerAsync();

            if (deleteWorker13 != null && !deleteWorker13.IsBusy)
                deleteWorker13.RunWorkerAsync();

            if (deleteWorker14 != null && !deleteWorker14.IsBusy)
                deleteWorker14.RunWorkerAsync();

            if (deleteWorker15 != null && !deleteWorker15.IsBusy)
                deleteWorker15.RunWorkerAsync();

            if (deleteWorker16 != null && !deleteWorker16.IsBusy)
                deleteWorker16.RunWorkerAsync();
        }

        private int fileIndex = 0;
        public void AddFile(string filePath)
        {
            fileIndex++;
            if (fileIndex > 10000)
                fileIndex = 0;
            int index = fileIndex % 14;

            switch (index)
            {
                case 1:
                    if (!fileToDelete1s.Contains(filePath))
                        fileToDelete1s.Enqueue(filePath);
                    break;
                case 2:
                    if (!fileToDelete2s.Contains(filePath))
                        fileToDelete2s.Enqueue(filePath);
                    break;
                case 3:
                    if (!fileToDelete3s.Contains(filePath))
                        fileToDelete3s.Enqueue(filePath);
                    break;
                case 4:
                    if (!fileToDelete4s.Contains(filePath))
                        fileToDelete4s.Enqueue(filePath);
                    break;
                case 5:
                    if (!fileToDelete5s.Contains(filePath))
                        fileToDelete5s.Enqueue(filePath);
                    break;
                case 6:
                    if (!fileToDelete6s.Contains(filePath))
                        fileToDelete6s.Enqueue(filePath);
                    break;
                case 7:
                    if (!fileToDelete7s.Contains(filePath))
                        fileToDelete7s.Enqueue(filePath);
                    break;
                case 8:
                    if (!fileToDelete8s.Contains(filePath))
                        fileToDelete8s.Enqueue(filePath);
                    break;
                case 9:
                    if (!fileToDelete9s.Contains(filePath))
                        fileToDelete9s.Enqueue(filePath);
                    break;
                case 10:
                    if (!fileToDelete10s.Contains(filePath))
                        fileToDelete10s.Enqueue(filePath);
                    break;
                case 11:
                    if (!fileToDelete11s.Contains(filePath))
                        fileToDelete11s.Enqueue(filePath);
                    break;
                case 12:
                    if (!fileToDelete12s.Contains(filePath))
                        fileToDelete12s.Enqueue(filePath);
                    break;
                case 13:
                    if (!fileToDelete13s.Contains(filePath))
                        fileToDelete13s.Enqueue(filePath);
                    break;
                default:
                    if (!fileToDelete14s.Contains(filePath))
                        fileToDelete14s.Enqueue(filePath);
                    break;
            }
        }

        public void AddFiles(List<string> filePaths)
        {
            if (filePaths.Count > 0)
            {
                for(int i=0;i<filePaths.Count;i++)
                {
                    string filePath = filePaths[i];

                    int index = i % 14;

                    switch (index)
                    {
                        case 1:
                            if (!fileToDelete1s.Contains(filePath))
                                fileToDelete1s.Enqueue(filePath);
                            break;
                        case 2:
                            if (!fileToDelete2s.Contains(filePath))
                                fileToDelete2s.Enqueue(filePath);
                            break;
                        case 3:
                            if (!fileToDelete3s.Contains(filePath))
                                fileToDelete3s.Enqueue(filePath);
                            break;
                        case 4:
                            if (!fileToDelete4s.Contains(filePath))
                                fileToDelete4s.Enqueue(filePath);
                            break;
                        case 5:
                            if (!fileToDelete5s.Contains(filePath))
                                fileToDelete5s.Enqueue(filePath);
                            break;
                        case 6:
                            if (!fileToDelete6s.Contains(filePath))
                                fileToDelete6s.Enqueue(filePath);
                            break;
                        case 7:
                            if (!fileToDelete7s.Contains(filePath))
                                fileToDelete7s.Enqueue(filePath);
                            break;
                        case 8:
                            if (!fileToDelete8s.Contains(filePath))
                                fileToDelete8s.Enqueue(filePath);
                            break;
                        case 9:
                            if (!fileToDelete9s.Contains(filePath))
                                fileToDelete9s.Enqueue(filePath);
                            break;
                        case 10:
                            if (!fileToDelete10s.Contains(filePath))
                                fileToDelete10s.Enqueue(filePath);
                            break;
                        case 11:
                            if (!fileToDelete11s.Contains(filePath))
                                fileToDelete11s.Enqueue(filePath);
                            break;
                        case 12:
                            if (!fileToDelete12s.Contains(filePath))
                                fileToDelete12s.Enqueue(filePath);
                            break;
                        case 13:
                            if (!fileToDelete13s.Contains(filePath))
                                fileToDelete13s.Enqueue(filePath);
                            break;
                        default:
                            if (!fileToDelete14s.Contains(filePath))
                                fileToDelete14s.Enqueue(filePath);
                            break;
                    }
                }
            }
        }

        private int folderIndex = 0;
        public void AddFolder(string folderPath)
        {
            folderIndex++;
            if (folderIndex > 10000)
                folderIndex = 0;

            if (folderIndex % 2 == 0)
                folderToDelete1s.Enqueue(folderPath);
            else
                folderToDelete2s.Enqueue(folderPath);
        }

        public void Stop()
        {
            deleteTimer.Stop();
            deleteTimer.Enabled = false;

            if (deleteWorker1 != null)
                deleteWorker1.CancelAsync();

            if (deleteWorker2 != null)
                deleteWorker2.CancelAsync();

            if (deleteWorker3 != null)
                deleteWorker3.CancelAsync();

            if (deleteWorker4 != null)
                deleteWorker4.CancelAsync();

            if (deleteWorker5 != null)
                deleteWorker5.CancelAsync();

            if (deleteWorker6 != null)
                deleteWorker6.CancelAsync();

            if (deleteWorker7 != null)
                deleteWorker7.CancelAsync();

            if (deleteWorker8 != null)
                deleteWorker8.CancelAsync();

            if (deleteWorker9 != null)
                deleteWorker9.CancelAsync();

            if (deleteWorker10 != null)
                deleteWorker10.CancelAsync();

            if (deleteWorker11 != null)
                deleteWorker11.CancelAsync();

            if (deleteWorker12 != null)
                deleteWorker12.CancelAsync();

            if (deleteWorker13 != null)
                deleteWorker13.CancelAsync();

            if (deleteWorker14 != null)
                deleteWorker14.CancelAsync();

            if (deleteWorker15 != null)
                deleteWorker15.CancelAsync();

            if (deleteWorker16 != null)
                deleteWorker16.CancelAsync();


            fileToDelete1s.Clear();
            fileToDelete2s.Clear();
            fileToDelete3s.Clear();
            fileToDelete4s.Clear();
            fileToDelete5s.Clear();
            fileToDelete6s.Clear();
            fileToDelete7s.Clear();
            fileToDelete8s.Clear();
            fileToDelete9s.Clear();
            fileToDelete10s.Clear();
            fileToDelete11s.Clear();
            fileToDelete12s.Clear();
            fileToDelete13s.Clear();
            fileToDelete14s.Clear();

            folderToDelete1s.Clear();
            folderToDelete2s.Clear();
        }

        // initial delete worker
        private void InitialDeleteWorker()
        {
            deleteWorker1 = new BackgroundWorker();
            deleteWorker1.WorkerSupportsCancellation = true;
            deleteWorker1.WorkerReportsProgress = true;
            deleteWorker1.DoWork += new DoWorkEventHandler(deleteWorker1_DoWork);

            deleteWorker2 = new BackgroundWorker();
            deleteWorker2.WorkerSupportsCancellation = true;
            deleteWorker2.WorkerReportsProgress = true;
            deleteWorker2.DoWork += new DoWorkEventHandler(deleteWorker2_DoWork);

            deleteWorker3 = new BackgroundWorker();
            deleteWorker3.WorkerSupportsCancellation = true;
            deleteWorker3.WorkerReportsProgress = true;
            deleteWorker3.DoWork += new DoWorkEventHandler(deleteWorker3_DoWork);

            deleteWorker4 = new BackgroundWorker();
            deleteWorker4.WorkerSupportsCancellation = true;
            deleteWorker4.WorkerReportsProgress = true;
            deleteWorker4.DoWork += new DoWorkEventHandler(deleteWorker4_DoWork);

            deleteWorker5 = new BackgroundWorker();
            deleteWorker5.WorkerSupportsCancellation = true;
            deleteWorker5.WorkerReportsProgress = true;
            deleteWorker5.DoWork += new DoWorkEventHandler(deleteWorker5_DoWork);

            deleteWorker6 = new BackgroundWorker();
            deleteWorker6.WorkerSupportsCancellation = true;
            deleteWorker6.WorkerReportsProgress = true;
            deleteWorker6.DoWork += new DoWorkEventHandler(deleteWorker6_DoWork);

            deleteWorker7 = new BackgroundWorker();
            deleteWorker7.WorkerSupportsCancellation = true;
            deleteWorker7.WorkerReportsProgress = true;
            deleteWorker7.DoWork += new DoWorkEventHandler(deleteWorker7_DoWork);

            deleteWorker8 = new BackgroundWorker();
            deleteWorker8.WorkerSupportsCancellation = true;
            deleteWorker8.WorkerReportsProgress = true;
            deleteWorker8.DoWork += new DoWorkEventHandler(deleteWorker8_DoWork);

            deleteWorker9 = new BackgroundWorker();
            deleteWorker9.WorkerSupportsCancellation = true;
            deleteWorker9.WorkerReportsProgress = true;
            deleteWorker9.DoWork += new DoWorkEventHandler(deleteWorker9_DoWork);

            deleteWorker10 = new BackgroundWorker();
            deleteWorker10.WorkerSupportsCancellation = true;
            deleteWorker10.WorkerReportsProgress = true;
            deleteWorker10.DoWork += new DoWorkEventHandler(deleteWorker10_DoWork);

            deleteWorker11 = new BackgroundWorker();
            deleteWorker11.WorkerSupportsCancellation = true;
            deleteWorker11.WorkerReportsProgress = true;
            deleteWorker11.DoWork += new DoWorkEventHandler(deleteWorker11_DoWork);

            deleteWorker12 = new BackgroundWorker();
            deleteWorker12.WorkerSupportsCancellation = true;
            deleteWorker12.WorkerReportsProgress = true;
            deleteWorker12.DoWork += new DoWorkEventHandler(deleteWorker12_DoWork);

            deleteWorker13 = new BackgroundWorker();
            deleteWorker13.WorkerSupportsCancellation = true;
            deleteWorker13.WorkerReportsProgress = true;
            deleteWorker13.DoWork += new DoWorkEventHandler(deleteWorker13_DoWork);

            deleteWorker14 = new BackgroundWorker();
            deleteWorker14.WorkerSupportsCancellation = true;
            deleteWorker14.WorkerReportsProgress = true;
            deleteWorker14.DoWork += new DoWorkEventHandler(deleteWorker14_DoWork);

            deleteWorker15 = new BackgroundWorker();
            deleteWorker15.WorkerSupportsCancellation = true;
            deleteWorker15.WorkerReportsProgress = true;
            deleteWorker15.DoWork += new DoWorkEventHandler(deleteWorker15_DoWork);

            deleteWorker16 = new BackgroundWorker();
            deleteWorker16.WorkerSupportsCancellation = true;
            deleteWorker16.WorkerReportsProgress = true;
            deleteWorker16.DoWork += new DoWorkEventHandler(deleteWorker16_DoWork);
        }

        // delete worker doWork
        private void deleteWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    if (fileToDelete1s.Count > 0)
                    {
                        string fileName = (string)fileToDelete1s.Dequeue();

                        if (!string.IsNullOrEmpty(fileName))
                            System.IO.File.Delete(fileName);
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Storage, "Lỗi trong deleteWorker1_DoWork", ex);
                }
            }
        }

        private void deleteWorker2_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    if (fileToDelete2s.Count > 0)
                    {
                        string fileName = (string)fileToDelete2s.Dequeue();

                        if (!string.IsNullOrEmpty(fileName))
                            System.IO.File.Delete(fileName);
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Storage, "Lỗi trong deleteWorker2_DoWork", ex);
                }
            }
        }

        private void deleteWorker3_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    if (fileToDelete3s.Count > 0)
                    {
                        string fileName = (string)fileToDelete3s.Dequeue();

                        if (!string.IsNullOrEmpty(fileName))
                            System.IO.File.Delete(fileName);
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Storage, "Lỗi trong deleteWorker3_DoWork", ex);
                }
            }
        }

        private void deleteWorker4_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    if (fileToDelete4s.Count > 0)
                    {
                        string fileName = (string)fileToDelete4s.Dequeue();

                        if (!string.IsNullOrEmpty(fileName))
                            System.IO.File.Delete(fileName);
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Storage, "Lỗi trong deleteWorker4_DoWork", ex);
                }
            }
        }

        private void deleteWorker5_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    if (fileToDelete5s.Count > 0)
                    {
                        string fileName = (string)fileToDelete5s.Dequeue();

                        if (!string.IsNullOrEmpty(fileName))
                            System.IO.File.Delete(fileName);
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Storage, "Lỗi trong deleteWorker5_DoWork", ex);
                }
            }
        }

        private void deleteWorker6_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    if (fileToDelete6s.Count > 0)
                    {
                        string fileName = (string)fileToDelete6s.Dequeue();

                        if (!string.IsNullOrEmpty(fileName))
                            System.IO.File.Delete(fileName);
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Storage, "Lỗi trong deleteWorker6_DoWork", ex);
                }
            }
        }

        private void deleteWorker7_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    if (fileToDelete7s.Count > 0)
                    {
                        string fileName = (string)fileToDelete7s.Dequeue();

                        if (!string.IsNullOrEmpty(fileName))
                            System.IO.File.Delete(fileName);
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Storage, "Lỗi trong deleteWorker7_DoWork", ex);
                }
            }
        }

        private void deleteWorker8_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    if (fileToDelete8s.Count > 0)
                    {
                        string fileName = (string)fileToDelete8s.Dequeue();

                        if (!string.IsNullOrEmpty(fileName))
                            System.IO.File.Delete(fileName);
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Storage, "Lỗi trong deleteWorker8_DoWork", ex);
                }
            }
        }

        private void deleteWorker9_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    if (fileToDelete9s.Count > 0)
                    {
                        string fileName = (string)fileToDelete9s.Dequeue();

                        if (!string.IsNullOrEmpty(fileName))
                            System.IO.File.Delete(fileName);
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Storage, "Lỗi trong deleteWorker9_DoWork", ex);
                }
            }
        }

        private void deleteWorker10_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    if (fileToDelete10s.Count > 0)
                    {
                        string fileName = (string)fileToDelete10s.Dequeue();

                        if (!string.IsNullOrEmpty(fileName))
                            System.IO.File.Delete(fileName);
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Storage, "Lỗi trong deleteWorker10_DoWork", ex);
                }
            }
        }

        private void deleteWorker11_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    if (fileToDelete11s.Count > 0)
                    {
                        string fileName = (string)fileToDelete11s.Dequeue();

                        if (!string.IsNullOrEmpty(fileName))
                            System.IO.File.Delete(fileName);
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Storage, "Lỗi trong deleteWorker11_DoWork", ex);
                }
            }
        }

        private void deleteWorker12_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    if (fileToDelete12s.Count > 0)
                    {
                        string fileName = (string)fileToDelete12s.Dequeue();

                        if (!string.IsNullOrEmpty(fileName))
                            System.IO.File.Delete(fileName);
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Storage, "Lỗi trong deleteWorker12_DoWork", ex);
                }
            }
        }

        private void deleteWorker13_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    if (fileToDelete13s.Count > 0)
                    {
                        string fileName = (string)fileToDelete13s.Dequeue();

                        if (!string.IsNullOrEmpty(fileName))
                            System.IO.File.Delete(fileName);
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Storage, "Lỗi trong deleteWorker13_DoWork", ex);
                }
            }
        }

        private void deleteWorker14_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    if (fileToDelete14s.Count > 0)
                    {
                        string fileName = (string)fileToDelete14s.Dequeue();

                        if (!string.IsNullOrEmpty(fileName))
                            System.IO.File.Delete(fileName);
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Storage, "Lỗi trong deleteWorker14_DoWork", ex);
                }
            }
        }

        private void deleteWorker15_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                if (folderToDelete1s.Count > 0)
                {
                    string folderName = (string)folderToDelete1s.Dequeue();

                    if (System.IO.Directory.Exists(folderName))
                    {
                        System.IO.Directory.Delete(folderName, true);
                    }
                }
            }
        }

        private void deleteWorker16_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                if (folderToDelete2s.Count > 0)
                {
                    string folderName = (string)folderToDelete2s.Dequeue();

                    if (System.IO.Directory.Exists(folderName))
                        System.IO.Directory.Delete(folderName, true);
                }
            }
        }

        private void DeleteDirectory(string path, bool recursive)//xoa cả folder root
        {
            try
            {
                // Delete all files and sub-folders?
                if (recursive)
                {
                    // Yep... Let's do this
                    var subfolders = Directory.GetDirectories(path);
                    foreach (var s in subfolders)
                    {
                        DeleteDirectory(s, recursive);
                    }
                }

                // Get all files of the folder
                var files = Directory.GetFiles(path);
                foreach (var f in files)
                {
                    // Get the attributes of the file
                    var attr = File.GetAttributes(f);

                    // Is this file marked as 'read-only'?
                    if ((attr & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
                    {
                        // Yes... Remove the 'read-only' attribute, then
                        File.SetAttributes(f, attr ^ FileAttributes.ReadOnly);
                    }

                    // Delete the file
                    File.Delete(f);
                }

                // When we get here, all the files of the folder were
                // already deleted, so we just delete the empty folder
                Directory.Delete(path);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Storage, "Lỗi trong DeleteDirectory", ex);
            }
        }

        // close delete worker
        public void CloseDeleteWorker()
        {
            if (deleteWorker1 != null)
            {
                deleteWorker1.DoWork -= new DoWorkEventHandler(deleteWorker1_DoWork);
                deleteWorker1.CancelAsync();
                deleteWorker1 = null;
            }

            if (deleteWorker2 != null)
            {
                deleteWorker2.DoWork -= new DoWorkEventHandler(deleteWorker2_DoWork);
                deleteWorker2.CancelAsync();
                deleteWorker2 = null;
            }

            if (deleteWorker3 != null)
            {
                deleteWorker3.DoWork -= new DoWorkEventHandler(deleteWorker3_DoWork);
                deleteWorker3.CancelAsync();
                deleteWorker3 = null;
            }

            if (deleteWorker4 != null)
            {
                deleteWorker4.DoWork -= new DoWorkEventHandler(deleteWorker4_DoWork);
                deleteWorker4.CancelAsync();
                deleteWorker4 = null;
            }

            if (deleteWorker5 != null)
            {
                deleteWorker5.DoWork -= new DoWorkEventHandler(deleteWorker5_DoWork);
                deleteWorker5.CancelAsync();
                deleteWorker5 = null;
            }

            if (deleteWorker6 != null)
            {
                deleteWorker6.DoWork -= new DoWorkEventHandler(deleteWorker6_DoWork);
                deleteWorker6.CancelAsync();
                deleteWorker6 = null;
            }

            if (deleteWorker7 != null)
            {
                deleteWorker7.DoWork -= new DoWorkEventHandler(deleteWorker7_DoWork);
                deleteWorker7.CancelAsync();
                deleteWorker7 = null;
            }

            if (deleteWorker8 != null)
            {
                deleteWorker8.DoWork -= new DoWorkEventHandler(deleteWorker8_DoWork);
                deleteWorker8.CancelAsync();
                deleteWorker8 = null;
            }

            if (deleteWorker9 != null)
            {
                deleteWorker9.DoWork -= new DoWorkEventHandler(deleteWorker9_DoWork);
                deleteWorker9.CancelAsync();
                deleteWorker9 = null;
            }

            if (deleteWorker10 != null)
            {
                deleteWorker10.DoWork -= new DoWorkEventHandler(deleteWorker10_DoWork);
                deleteWorker10.CancelAsync();
                deleteWorker10 = null;
            }

            if (deleteWorker11 != null)
            {
                deleteWorker11.DoWork -= new DoWorkEventHandler(deleteWorker11_DoWork);
                deleteWorker11.CancelAsync();
                deleteWorker11 = null;
            }

            if (deleteWorker12 != null)
            {
                deleteWorker12.DoWork -= new DoWorkEventHandler(deleteWorker12_DoWork);
                deleteWorker12.CancelAsync();
                deleteWorker12 = null;
            }

            if (deleteWorker13 != null)
            {
                deleteWorker13.DoWork -= new DoWorkEventHandler(deleteWorker13_DoWork);
                deleteWorker13.CancelAsync();
                deleteWorker13 = null;
            }

            if (deleteWorker14 != null)
            {
                deleteWorker14.DoWork -= new DoWorkEventHandler(deleteWorker14_DoWork);
                deleteWorker14.CancelAsync();
                deleteWorker14 = null;
            }

            if (deleteWorker15 != null)
            {
                deleteWorker15.DoWork -= new DoWorkEventHandler(deleteWorker15_DoWork);
                deleteWorker15.CancelAsync();
                deleteWorker15 = null;
            }

            if (deleteWorker16 != null)
            {
                deleteWorker16.DoWork -= new DoWorkEventHandler(deleteWorker16_DoWork);
                deleteWorker16.CancelAsync();
                deleteWorker16 = null;
            }
        }

        ~RecycleController()
        {
            fileToDelete1s.Clear();
            fileToDelete2s.Clear();
            fileToDelete3s.Clear();
            fileToDelete4s.Clear();
            fileToDelete5s.Clear();
            fileToDelete6s.Clear();
            fileToDelete7s.Clear();
            fileToDelete8s.Clear();
            fileToDelete9s.Clear();
            fileToDelete10s.Clear();
            fileToDelete11s.Clear();
            fileToDelete12s.Clear();
            fileToDelete13s.Clear();
            fileToDelete14s.Clear();

            folderToDelete1s.Clear();
            folderToDelete2s.Clear();

            deleteTimer.Stop();
            deleteTimer.Enabled = false;

            CloseDeleteWorker();
        }
    }
}
