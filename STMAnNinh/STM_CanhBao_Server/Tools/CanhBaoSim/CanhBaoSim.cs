// Công cụ giả lập thiết bị để test STM_CanhBao Server/Client khi không có phần cứng:
//   1. Bộ IO Modbus TCP (kiểu Advantech ADAM) lắng nghe cổng 502 trên MỌI địa chỉ 127.x.x.x.
//      Mỗi IP đích (127.0.0.1, 127.0.0.2, ...) là một bộ IO riêng với trạng thái 64 kênh riêng.
//   2. MQTT broker cổng 1883 (không xác thực) để Server đẩy trạng thái, Client nhận.
// Dùng:  CanhBaoSim.exe [--on 2:0,2:1] [--no-mqtt] [--no-modbus]
//   --on  : kênh đang có tín hiệu báo động ngay khi khởi động, dạng <số IP cuối>:<kênh>
// Lệnh khi chạy:  "<số IP cuối> <kênh>" bật/tắt kênh (vd "2 0"),  s = xem trạng thái,  c = tắt hết,  q = thoát
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MQTTnet;
using MQTTnet.Server;

static class CanhBaoSim
{
    const int Coils = 64;
    static readonly object gate = new object();
    static readonly Dictionary<string, bool[]> modules = new Dictionary<string, bool[]>();

    static bool[] State(string ip)
    {
        lock (gate)
        {
            bool[] s;
            if (!modules.TryGetValue(ip, out s)) { s = new bool[Coils]; modules[ip] = s; }
            return s;
        }
    }

    static void Log(string msg) { Console.WriteLine(DateTime.Now.ToString("HH:mm:ss") + "  " + msg); }

    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        bool mqtt = !args.Contains("--no-mqtt"), modbus = !args.Contains("--no-modbus");
        int on = Array.IndexOf(args, "--on");
        if (on >= 0 && on + 1 < args.Length)
            foreach (string p in args[on + 1].Split(','))
            {
                string[] x = p.Split(':');
                int last, ch;
                if (x.Length == 2 && int.TryParse(x[0], out last) && int.TryParse(x[1], out ch) && ch >= 0 && ch < Coils)
                    State("127.0.0." + last)[ch] = true;
            }

        if (modbus) StartModbus();
        if (mqtt) StartMqtt();
        Console.WriteLine();
        Console.WriteLine("Lệnh: \"<số IP cuối> <kênh>\" bật/tắt kênh (vd \"2 0\" = IO 127.0.0.2 kênh 0), s = trạng thái, c = tắt hết, q = thoát");
        PrintState();

        string line;
        while ((line = Console.ReadLine()) != null)
        {
            line = line.Trim();
            if (line == "q") break;
            if (line == "s" || line == "") { PrintState(); continue; }
            if (line == "c") { lock (gate) foreach (bool[] s in modules.Values) Array.Clear(s, 0, s.Length); PrintState(); continue; }
            string[] t = line.Split(new[] { ' ', ':' }, StringSplitOptions.RemoveEmptyEntries);
            int ip, ch;
            if (t.Length == 2 && int.TryParse(t[0], out ip) && int.TryParse(t[1], out ch) && ch >= 0 && ch < Coils)
            {
                bool[] s = State("127.0.0." + ip);
                lock (gate) s[ch] = !s[ch];
                Log("IO 127.0.0." + ip + " kênh " + ch + " => " + (s[ch] ? "BÁO ĐỘNG (bật)" : "bình thường (tắt)"));
            }
            else Console.WriteLine("Không hiểu lệnh.");
        }
    }

    static void PrintState()
    {
        lock (gate)
        {
            if (modules.Count == 0) { Console.WriteLine("(chưa có bộ IO nào được app kết nối)"); return; }
            foreach (var kv in modules.OrderBy(k => k.Key))
                Console.WriteLine("IO " + kv.Key + ": " + string.Concat(kv.Value.Take(8).Select(b => b ? "1" : "0")) + "  (kênh 0..7, 1 = báo động)");
        }
    }

    // ---------------- Modbus TCP slave ----------------
    static void StartModbus()
    {
        try
        {
            var l = new TcpListener(IPAddress.Any, 502);
            l.Start();
            Log("Modbus TCP lắng nghe cổng 502");
            Task.Run(() =>
            {
                while (true)
                {
                    TcpClient c;
                    try { c = l.AcceptTcpClient(); } catch { return; }
                    Task.Run(() => Serve(c));
                }
            });
        }
        catch (Exception ex) { Log("KHÔNG mở được cổng 502: " + ex.Message + " (cổng đang bị chiếm?)"); }
    }

    static void Serve(TcpClient c)
    {
        string local = ((IPEndPoint)c.Client.LocalEndPoint).Address.ToString();
        string remote = c.Client.RemoteEndPoint.ToString();
        Log("Modbus: " + remote + " kết nối tới IO " + local);
        State(local);
        try
        {
            NetworkStream ns = c.GetStream();
            byte[] hdr = new byte[7];
            while (ReadFull(ns, hdr, 7))
            {
                int len = (hdr[4] << 8) | hdr[5];          // gồm unit id (1 byte) + PDU
                byte[] pdu = new byte[Math.Max(0, len - 1)];
                if (!ReadFull(ns, pdu, pdu.Length) || pdu.Length < 1) break;
                byte fn = pdu[0];
                byte[] resp;
                if ((fn == 1 || fn == 2) && pdu.Length >= 5)
                {
                    int addr = (pdu[1] << 8) | pdu[2], qty = (pdu[3] << 8) | pdu[4];
                    if (qty < 1 || qty > 2000) { resp = new byte[] { (byte)(fn | 0x80), 3 }; }
                    else
                    {
                        bool[] s = State(local);
                        int nb = (qty + 7) / 8;
                        resp = new byte[2 + nb];
                        resp[0] = fn; resp[1] = (byte)nb;
                        lock (gate)
                            for (int i = 0; i < qty; i++)
                                if (s[(addr + i) % Coils]) resp[2 + i / 8] |= (byte)(1 << (i % 8));
                    }
                }
                else resp = new byte[] { (byte)(fn | 0x80), 1 };   // chức năng không hỗ trợ

                byte[] outp = new byte[7 + resp.Length];
                outp[0] = hdr[0]; outp[1] = hdr[1]; outp[2] = 0; outp[3] = 0;
                outp[4] = (byte)((resp.Length + 1) >> 8); outp[5] = (byte)((resp.Length + 1) & 0xFF); outp[6] = hdr[6];
                Array.Copy(resp, 0, outp, 7, resp.Length);
                ns.Write(outp, 0, outp.Length);
            }
        }
        catch { }
        finally { try { c.Close(); } catch { } Log("Modbus: " + remote + " ngắt kết nối"); }
    }

    static bool ReadFull(NetworkStream ns, byte[] buf, int n)
    {
        int got = 0;
        while (got < n)
        {
            int r = ns.Read(buf, got, n - got);
            if (r <= 0) return false;
            got += r;
        }
        return true;
    }

    // ---------------- MQTT broker ----------------
    static IMqttServer broker;

    static void StartMqtt()
    {
        try
        {
            broker = new MqttFactory().CreateMqttServer();
            broker.UseClientConnectedHandler(e => Log("MQTT: client " + e.ClientId + " kết nối"));
            broker.UseClientDisconnectedHandler(e => Log("MQTT: client " + e.ClientId + " ngắt kết nối"));
            broker.UseApplicationMessageReceivedHandler(e =>
            {
                string p = e.ApplicationMessage.Payload == null ? "" : Encoding.UTF8.GetString(e.ApplicationMessage.Payload);
                p = p.Replace("\r", "").Replace("\n", " ");
                Log("MQTT nhận [" + e.ApplicationMessage.Topic + "] " + (p.Length > 110 ? p.Substring(0, 110) + "..." : p));
            });
            broker.StartAsync(new MqttServerOptionsBuilder().WithDefaultEndpointPort(1883).Build()).GetAwaiter().GetResult();
            Log("MQTT broker lắng nghe cổng 1883 (không xác thực)");
        }
        catch (Exception ex) { Log("KHÔNG mở được MQTT 1883: " + ex.Message + " (đã có broker khác chạy?)"); }
    }
}
