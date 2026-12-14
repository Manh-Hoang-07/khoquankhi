using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Integration.Servers
{
    public class AIServer
    {
        private string serverIP = "127.0.0.1";
        public string ServerIP
        {
            get { return serverIP; }
            set { serverIP = value; }
        }

        private int serverPort = 88;
        public int ServerPort
        {
            get { return serverPort; }
            set { serverPort = value; }
        }

        private string secretKey = "";
        public string APIKey
        {
            get { return secretKey; }
            set { secretKey = value; }
        }

        private int numOfRequest = 0;
        public int NumOfRequest
        {
            get { return numOfRequest; }
            set { numOfRequest = value; }
        }

        // constructor
        private string welcomeMessage = "";
        public AIServer(string welcomeMessage) 
        { 
            this.welcomeMessage = welcomeMessage;
        }

        public void Start(string filePath)
        {
            System.Threading.ThreadPool.QueueUserWorkItem(Start, filePath);
        }

        private System.Diagnostics.Process procAIServer = null;
        private string procAIServerName = "AIBienSo_CPU";
        public void Start(object obj)
        {
            try
            {
                numOfRequest = 0;
                FileInfo fi = new FileInfo((string)obj);
                if (fi.Exists)
                {
                    procAIServerName = fi.Name.Replace(".exe", "");

                    KillAIServerProcess(procAIServerName);

                    // create the ProcessStartInfo using "cmd" as the program to be run,
                    // and "/c " as the parameters.
                    // Incidentally, /c tells cmd that we want it to execute the command that follows,
                    // and then exit.
                    System.Diagnostics.ProcessStartInfo procStartInfo =
                        new System.Diagnostics.ProcessStartInfo("cmd.exe", "/c " + fi.Name);

                    procStartInfo.WorkingDirectory = fi.DirectoryName;
                    // The following commands are needed to redirect the standard output.
                    // This means that it will be redirected to the Process.StandardOutput StreamReader.
                    procStartInfo.UseShellExecute = false;
                    // Do not create the black window.
                    procStartInfo.CreateNoWindow = true;

                    // Now we create a process, assign its ProcessStartInfo and start it
                    procAIServer = new System.Diagnostics.Process();
                    procAIServer.StartInfo = procStartInfo;

                    procAIServer.Start();

                    //// Get the output into a string
                    //// Display the command output.
                }
            }
            catch (Exception objException)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lỗi trong Start", objException);
            }
        }

        public void Stop()
        {
            try
            {
                if (procAIServer != null)
                {
                    SendCtrlC(procAIServer);

                    if (!procAIServer.WaitForExit(1000))
                    {
                        procAIServer.Kill();
                        procAIServer.WaitForExit();
                    }

                    if (procAIServer != null)
                    {
                        procAIServer.Dispose();
                        procAIServer = null;
                    }
                }
            }
            catch (Exception objException)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lỗi trong Stop", objException);
            }

            // kill process
            KillAIServerProcess(procAIServerName);
        }

        #region is ai server running

        public Task<bool> IsRunning()
        {
            Func<bool> myfunc = () => {
                bool ret = false;

                try
                {
                    string requestUrl = "http://" + serverIP + ":" + serverPort;
                    var client = new RestSharp.RestClient(requestUrl);
                    client.Timeout = 5000;
                    var request = new RestSharp.RestRequest
                    {
                        Resource = "/",
                        Method = RestSharp.Method.GET
                    };

                    var response = client.Execute(request);
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        if (!string.IsNullOrEmpty(response.Content))
                            ret = response.Content == welcomeMessage;
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.AI, "Lỗi trong IsRunning", ex);
                }

                return ret;
            };

            Task<bool> task = new Task<bool>(myfunc);
            task.Start(); // chạy thread

            // Làm gì đó sau khi chạy Task ở đây
            Console.WriteLine("Async1: Làm gì đó sau khi task chạy");
            return task;
        }
        #endregion

        #region kill ai anpr process
        public void KillAIServerProcess(string processName)
        {
            try
            {
                Process[] ps = Process.GetProcesses();
                foreach (Process p in ps)
                {
                    if (p.ProcessName.ToLower().Contains(processName.ToLower()))
                    {
                        p.Kill();
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lỗi trong KillAIServerProcess", ex);
            }
        }
        #endregion

        #region send Ctrl + C to process
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AttachConsole(uint dwProcessId);
        [DllImport("kernel32.dll", ExactSpelling = true, SetLastError = true)]
        private static extern bool FreeConsole();
        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GenerateConsoleCtrlEvent(CtrlTypes dwCtrlEvent, uint dwProcessGroupId);
        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetConsoleCtrlHandler(EventHandler HandlerRoutine, bool Add);
        public static void SendCtrlC(Process proc)
        {
            try
            {
                if (AttachConsole((uint)proc.Id))
                {
                    SetConsoleCtrlHandler(null, true);
                    GenerateConsoleCtrlEvent(CtrlTypes.CTRL_C_EVENT, 0);
                    proc.WaitForExit(100);
                    FreeConsole();
                    SetConsoleCtrlHandler(null, false);
                }
            }
            catch
            {
            }
        }

        public enum CtrlTypes : uint
        {
            CTRL_C_EVENT,
            CTRL_BREAK_EVENT,
            CTRL_CLOSE_EVENT,
            CTRL_LOGOFF_EVENT = 5u,
            CTRL_SHUTDOWN_EVENT
        }
        #endregion
    }
}
