using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Advantech.Adam;
using STM_CanhBao.Core;
using Configuration = STM_CanhBao.Core.Configuration;
using STM_CanhBao.Models.Domain;

namespace STM_CanhBao.Integration
{
    /// <summary>Ảnh chụp trạng thái gần nhất của một bộ IO.</summary>
    public sealed class IoModuleState
    {
        /// <summary>Đã thử kết nối/đọc ít nhất một lần (false = chưa biết, không coi là lỗi).</summary>
        public bool Checked;
        /// <summary>Kết nối được và đọc được các kênh input.</summary>
        public bool Connected;
        /// <summary>Giá trị các kênh input (true = có tín hiệu báo động); null khi chưa đọc được.</summary>
        public bool[] Inputs;
        public DateTime LastRead;
        public string Error = "";
    }

    /// <summary>
    /// Đọc input của các bộ IO (Advantech Adam, Modbus TCP). Mỗi bộ IO có một luồng nền riêng, tự ping, kết nối và đọc lại
    /// định kỳ; nhiều tủ dùng chung một bộ IO chỉ tốn một kết nối và một lần đọc mỗi chu kỳ. Giao diện chỉ đọc ảnh chụp trạng thái.
    /// </summary>
    public sealed class IoModuleHub
    {
        const int ReadIntervalMs = 500;
        const int RetryIntervalMs = 3000;
        const int PingTimeoutMs = 1000;

        sealed class Worker
        {
            public IoModuleObject Module;
            public CancellationTokenSource Cts = new CancellationTokenSource();
            public volatile IoModuleState State = new IoModuleState();
        }

        readonly object gate = new object();
        readonly Dictionary<int, Worker> workers = new Dictionary<int, Worker>();

        /// <summary>Trạng thái hiện tại của bộ IO; bắt đầu đọc nền ở lần gọi đầu tiên.</summary>
        public IoModuleState GetState(IoModuleObject module)
        {
            if (module == null) return new IoModuleState();
            lock (gate)
            {
                Worker w;
                if (!workers.TryGetValue(module.ID, out w))
                {
                    w = new Worker { Module = Copy(module) };
                    workers[module.ID] = w;
                    Worker started = w;
                    Task.Run(() => Loop(started));
                }
                return w.State;
            }
        }

        /// <summary>Gọi sau khi danh sách bộ IO đổi: dừng luồng của bộ IO đã xóa hoặc đổi IP/cổng/số kênh (sẽ tự bắt đầu lại khi có người hỏi).</summary>
        public void Reload(IEnumerable<IoModuleObject> modules)
        {
            var current = modules.ToDictionary(m => m.ID);
            lock (gate)
            {
                foreach (int id in workers.Keys.ToList())
                {
                    IoModuleObject m;
                    Worker w = workers[id];
                    if (!current.TryGetValue(id, out m) || m.IP != w.Module.IP || m.Port != w.Module.Port || m.ChannelCount != w.Module.ChannelCount)
                    {
                        w.Cts.Cancel();
                        workers.Remove(id);
                    }
                }
            }
        }

        public void Stop()
        {
            lock (gate)
            {
                foreach (Worker w in workers.Values) w.Cts.Cancel();
                workers.Clear();
            }
        }

        static IoModuleObject Copy(IoModuleObject m)
        {
            return new IoModuleObject { ID = m.ID, Name = m.Name, IP = m.IP, Port = m.Port, ModuleType = m.ModuleType, ChannelCount = m.ChannelCount };
        }

        static void Sleep(Worker w, int ms)
        {
            w.Cts.Token.WaitHandle.WaitOne(ms);
        }

        static void Loop(Worker w)
        {
            AdamSocket socket = null;
            Ping ping = new Ping();
            while (!w.Cts.IsCancellationRequested)
            {
                try
                {
                    if (socket == null)
                    {
                        bool pingOk = false;
                        try { pingOk = ping.Send(w.Module.IP, PingTimeoutMs).Status == IPStatus.Success; }
                        catch { pingOk = false; }
                        if (!pingOk)
                        {
                            w.State = new IoModuleState { Checked = true, Connected = false, Error = "Không ping được " + w.Module.IP };
                            Sleep(w, RetryIntervalMs);
                            continue;
                        }

                        socket = new AdamSocket();
                        socket.SetTimeout(1000, 1000, 1000);
                        if (!socket.Connect(w.Module.IP, ProtocolType.Tcp, w.Module.Port))
                        {
                            Close(ref socket);
                            w.State = new IoModuleState { Checked = true, Connected = false, Error = "Không kết nối Modbus " + w.Module.IP + ":" + w.Module.Port };
                            Configuration.logger.Error("Bộ IO " + w.Module.Name + ": không kết nối Modbus " + w.Module.IP + ":" + w.Module.Port);
                            Sleep(w, RetryIntervalMs);
                            continue;
                        }
                    }

                    bool[] data;
                    if (socket.Modbus().ReadCoilStatus(1, w.Module.ChannelCount, out data) && data != null)
                    {
                        w.State = new IoModuleState { Checked = true, Connected = true, Inputs = data, LastRead = DateTime.Now };
                        Sleep(w, ReadIntervalMs);
                    }
                    else
                    {
                        Close(ref socket);
                        w.State = new IoModuleState { Checked = true, Connected = false, Error = "Không đọc được input của " + w.Module.IP };
                        Sleep(w, RetryIntervalMs);
                    }
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error("Bộ IO " + w.Module.Name + ": " + ex);
                    Close(ref socket);
                    w.State = new IoModuleState { Checked = true, Connected = false, Error = ex.Message };
                    Sleep(w, RetryIntervalMs);
                }
            }
            Close(ref socket);
        }

        static void Close(ref AdamSocket socket)
        {
            if (socket == null) return;
            try { socket.Disconnect(); } catch { }
            socket = null;
        }
    }
}
