using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading;
using System.Threading.Tasks;
using STM_CanhBao.Core;
using Configuration = STM_CanhBao.Core.Configuration;
using STM_CanhBao.Models.Domain;
using STM_CanhBao.Core.Logging;
using STM_CanhBao.Core.Common;

namespace STM_CanhBao.Integration.Io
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
    /// Đọc input của các bộ IO (Modbus TCP hoặc RTU qua COM, xem IoModuleClient). Mỗi bộ IO có một luồng nền riêng, tự ping, kết nối và đọc lại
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

        /// <summary>Gọi sau khi danh sách bộ IO đổi: dừng luồng của bộ IO đã xóa hoặc đổi thông số kết nối hoặc địa chỉ (sẽ tự bắt đầu lại khi có người hỏi).</summary>
        public void Reload(IEnumerable<IoModuleObject> modules)
        {
            var current = modules.ToDictionary(m => m.ID);
            lock (gate)
            {
                foreach (int id in workers.Keys.ToList())
                {
                    IoModuleObject m;
                    Worker w = workers[id];
                    if (!current.TryGetValue(id, out m) || !ToSpec(m).SameConnection(ToSpec(w.Module)))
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
            return new IoModuleObject
            {
                ID = m.ID, Name = m.Name, IP = m.IP, Port = m.Port, ModuleType = m.ModuleType, ChannelCount = m.ChannelCount,
                ConnectionType = m.ConnectionType, ComPort = m.ComPort, BaudRate = m.BaudRate, UnitId = m.UnitId,
                DiAddress = m.DiAddress, DiMode = m.DiMode, DoAddress = m.DoAddress, DoCount = m.DoCount
            };
        }

        /// <summary>Thông số kết nối Modbus của bộ IO (dùng cho IoModuleClient).</summary>
        public static IoModuleSpec ToSpec(IoModuleObject m)
        {
            return new IoModuleSpec
            {
                Id = m.ID, Name = m.Name, ConnectionType = m.IsSerial ? IoModuleSpec.Serial : IoModuleSpec.Tcp,
                Ip = m.IP, Port = m.Port, ComPort = m.ComPort, BaudRate = m.BaudRate, UnitId = m.UnitId,
                DiAddress = m.DiAddress, DiCount = m.ChannelCount, DiMode = m.DiMode, DoAddress = m.DoAddress, DoCount = m.DoCount
            };
        }

        static void Sleep(Worker w, int ms)
        {
            w.Cts.Token.WaitHandle.WaitOne(ms);
        }

        static void Loop(Worker w)
        {
            IoModuleSpec spec = ToSpec(w.Module);
            IoModuleClient client = null;
            Ping ping = new Ping();
            while (!w.Cts.IsCancellationRequested)
            {
                try
                {
                    if (client == null)
                    {
                        if (!spec.IsSerial)
                        {
                            bool pingOk = false;
                            try { pingOk = ping.Send(spec.Ip, PingTimeoutMs).Status == IPStatus.Success; }
                            catch { pingOk = false; }
                            if (!pingOk)
                            {
                                w.State = new IoModuleState { Checked = true, Connected = false, Error = "Không ping được " + spec.Ip };
                                Sleep(w, RetryIntervalMs);
                                continue;
                            }
                        }

                        client = new IoModuleClient(spec);
                        string err;
                        if (!client.Connect(out err))
                        {
                            Close(ref client);
                            w.State = new IoModuleState { Checked = true, Connected = false, Error = err };
                            AppLog.Add(LogType.Error, LogModule.Io, "Lỗi bộ IO", data: new { name = spec.Name, endpoint = spec.Endpoint, error = err });
                            Sleep(w, RetryIntervalMs);
                            continue;
                        }
                    }

                    bool[] data;
                    if (client.ReadInputs(out data))
                    {
                        w.State = new IoModuleState { Checked = true, Connected = true, Inputs = data, LastRead = DateTime.Now };
                        Sleep(w, ReadIntervalMs);
                    }
                    else
                    {
                        Close(ref client);
                        w.State = new IoModuleState { Checked = true, Connected = false, Error = "Không đọc được đầu vào của " + spec.Endpoint };
                        Sleep(w, RetryIntervalMs);
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Io, "Lỗi bộ IO", ex, new { name = spec.Name });
                    Close(ref client);
                    w.State = new IoModuleState { Checked = true, Connected = false, Error = UserError.Text(ex) };
                    Sleep(w, RetryIntervalMs);
                }
            }
            Close(ref client);
        }

        static void Close(ref IoModuleClient client)
        {
            if (client == null) return;
            try { client.Dispose(); } catch { }
            client = null;
        }
    }
}
