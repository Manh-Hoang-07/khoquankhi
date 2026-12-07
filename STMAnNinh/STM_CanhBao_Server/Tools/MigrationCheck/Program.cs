using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Pg;
using STM_CanhBao.Data.Repository;

class T
{
    static int fails = 0;
    static void Check(string name, bool ok, string extra = "")
    {
        Console.WriteLine((ok ? "PASS " : "FAIL ") + name + (ok ? "" : "  " + extra));
        if (!ok) fails++;
    }

    static List<MigrationScript> Load(string dir)
    {
        var l = new List<MigrationScript>();
        foreach (var f in Directory.GetFiles(dir, "V*__*.sql"))
        {
            var n = Path.GetFileNameWithoutExtension(f);
            int i = n.IndexOf("__");
            l.Add(new MigrationScript { Version = int.Parse(n.Substring(1, i - 1)), Name = n.Substring(i + 2), Sql = File.ReadAllText(f) });
        }
        return l.OrderBy(x => x.Version).ToList();
    }

    static int Main(string[] a)
    {
        // Cách dùng: dotnet run -- <thư mục Migrations> "<chuỗi kết nối Npgsql tới DB THỬ>"
        // DB thử phải có schema nền (Database..04_*.sql của STM_AnNinh) và đã nạp seed.sql; KHÔNG chạy trên DB thật (test ghi dữ liệu).
        string dir = a[0];
        var db = new Db(a[1]);
        var scripts = Load(dir);
        Check("tìm thấy 3 script", scripts.Count == 3, scripts.Count.ToString());
        Check("version ban đầu = 0", Migrator.GetCurrentVersion(db, "canhbao") == 0);
        bool threw = false;
        try { Migrator.Require(db, "canhbao", 3); } catch (MigrationException) { threw = true; }
        Check("Require ném lỗi khi DB cũ", threw);

        var r = Migrator.Run(db, "canhbao", scripts);
        Check("áp dụng V1,V2,V3", string.Join(",", r.Applied) == "1,2,3" && r.CurrentVersion == 3, string.Join(",", r.Applied) + " cur=" + r.CurrentVersion);
        Check("tbl_schema_versions có 3 dòng", db.Scalar<int>("select count(*) from tbl_schema_versions where module = 'canhbao'") == 3);
        Check("io_modules = 2", db.Scalar<int>("select count(*) from tbl_io_modules") == 2, db.Scalar<int>("select count(*) from tbl_io_modules").ToString());
        Check("alarm_points = 5", db.Scalar<int>("select count(*) from tbl_cabinet_alarm_points") == 5, db.Scalar<int>("select count(*) from tbl_cabinet_alarm_points").ToString());
        Check("cameras = 3", db.Scalar<int>("select count(*) from tbl_cabinet_cameras") == 3, db.Scalar<int>("select count(*) from tbl_cabinet_cameras").ToString());
        Check("trùng kênh bị bỏ", db.Scalar<int>("select count(*) from tbl_cabinet_alarm_points where name = 'trùng kênh'") == 0);
        Check("tủ không IP/loopback không có điểm báo động", db.Scalar<int>("select count(*) from tbl_cabinet_alarm_points p join tbl_technical_cabinets c on c.id = p.cabinet_id where c.cabinet_code in (3, 4)") == 0);
        Check("camera 127.0.0.1 bị bỏ", db.Scalar<int>("select count(*) from tbl_cabinet_cameras where ip = '127.0.0.1'") == 0);
        Check("điểm báo động tủ 5 kênh 5", db.Scalar<int>("select input_channel from tbl_cabinet_alarm_points where name = 'F'") == 5);
        Check("comment cột cũ deprecated", (db.Scalar<string>("select col_description('tbl_technical_cabinets'::regclass, (select attnum from pg_attribute where attrelid = 'tbl_technical_cabinets'::regclass and attname = 'alarm_unit1_name'))") ?? "").StartsWith("DEPRECATED"));

        var r2 = Migrator.Run(db, "canhbao", scripts);
        Check("chạy lần 2 không đổi gì", r2.Applied.Count == 0 && r2.CurrentVersion == 3);

        var changed = Load(dir);
        changed[1].Sql += "\n-- sửa";
        threw = false;
        string msg = "";
        try { Migrator.Run(db, "canhbao", changed); } catch (MigrationException ex) { threw = true; msg = ex.Message; }
        Check("script đã áp dụng bị sửa thì từ chối", threw, msg);

        var bad = Load(dir);
        bad.Add(new MigrationScript { Version = 4, Name = "loi", Sql = "create table tbl_tam_x (id int); select 1/0;" });
        threw = false;
        try { Migrator.Run(db, "canhbao", bad); } catch (Exception) { threw = true; }
        Check("script lỗi bị ném", threw);
        Check("script lỗi rollback (không còn bảng tam_x, version vẫn 3)", db.Scalar<bool>("select to_regclass('tbl_tam_x') is null") && Migrator.GetCurrentVersion(db, "canhbao") == 3);
        var other = Migrator.Run(db, "khac", new List<MigrationScript> { new MigrationScript { Version = 1, Name = "x", Sql = "select 1" } });
        Check("module khác có lịch sử riêng", other.Applied.Count == 1 && Migrator.GetCurrentVersion(db, "canhbao") == 3);

        // ---- repository
        var io = new IoModuleRepository(db);
        var cab = new CabinetRepository(db);
        var all = cab.GetAllWithDevices();
        Check("5 tủ", all.Count == 5);
        var c1 = all.First(x => x.Cabinet.CabinetCode == 1);
        Check("tủ 1: 2 báo động, 2 camera, đúng thứ tự", c1.AlarmPoints.Count == 2 && c1.Cameras.Count == 2 && c1.AlarmPoints[0].Name == "báo động 1" && c1.AlarmPoints[1].InputChannel == 1);
        var mods = io.GetAll();
        Check("2 bộ IO, tên Adam ...", mods.Count == 2 && mods.All(m => m.Name.StartsWith("Adam ") && m.ModuleType == "Adam-6060" && m.ChannelCount == 6 && m.Port == 502));
        var m113 = mods.First(m => m.Ip == "192.168.40.113");
        Check("IpExists", io.IpExists("192.168.40.113", 502, 0) && !io.IpExists("192.168.40.113", 502, m113.Id) && !io.IpExists("1.1.1.1", 502, 0));
        Check("CountAlarmPoints/CountCabinets bộ IO 113", io.CountAlarmPoints(m113.Id) == 4 && io.CountCabinets(m113.Id) == 2, io.CountAlarmPoints(m113.Id) + "/" + io.CountCabinets(m113.Id));
        threw = false;
        try { io.Delete(m113.Id); } catch (Exception) { threw = true; }
        Check("xóa bộ IO đang dùng bị chặn bởi khóa ngoại", threw);
        long newMod = io.Insert(new IoModuleRecord { Name = "Adam mới", Ip = "10.0.0.5", Port = 502, ModuleType = "Adam-6050", ChannelCount = 12 });
        Check("thêm bộ IO mới, loại nhập tự do", newMod > 0 && io.Get(newMod).ModuleType == "Adam-6050" && io.Get(newMod).ChannelCount == 12);
        threw = false;
        try { io.Insert(new IoModuleRecord { Name = "trùng", Ip = "10.0.0.5", Port = 502, ModuleType = "", ChannelCount = 6 }); } catch (Exception) { threw = true; }
        Check("trùng IP+cổng bị chặn", threw);

        var d = new CabinetDetail();
        d.Cabinet = new CabinetRecord { CabinetCode = 9, Location = "tủ mới" };
        d.AlarmPoints.Add(new AlarmPointRecord { IoModuleId = m113.Id, InputChannel = 4, Name = "b1" });
        d.AlarmPoints.Add(new AlarmPointRecord { IoModuleId = newMod, InputChannel = 11, Name = "b2" });
        d.AlarmPoints.Add(new AlarmPointRecord { IoModuleId = newMod, InputChannel = 0, Name = "b3" });
        d.Cameras.Add(new CabinetCameraRecord { Ip = "1.2.3.4", Name = "c1" });
        d.Cameras.Add(new CabinetCameraRecord { Ip = "1.2.3.5", Name = "c2" });
        long id = cab.Save(d);
        var back = cab.GetAllWithDevices().First(x => x.Cabinet.Id == id);
        Check("lưu tủ mới trả id và đọc lại đủ", id > 0 && back.AlarmPoints.Count == 3 && back.Cameras.Count == 2 && back.Cabinet.Location == "tủ mới" && back.AlarmPoints[1].IoModuleId == newMod);
        back.AlarmPoints.RemoveAt(0);
        back.Cameras.Clear();
        back.Cabinet.Location = "đã sửa";
        cab.Save(back);
        var back2 = cab.GetAllWithDevices().First(x => x.Cabinet.Id == id);
        Check("sửa tủ: ghi đè danh sách, sort_order lại từ 1", back2.AlarmPoints.Count == 2 && back2.Cameras.Count == 0 && back2.Cabinet.Location == "đã sửa" && back2.AlarmPoints[0].SortOrder == 1 && back2.AlarmPoints[1].SortOrder == 2);
        Check("lưu tủ không đụng cột cũ", db.Scalar<string>("select coalesce(io_adam_ip, '(null)') from tbl_technical_cabinets where id = @id", new { id }) == "(null)");
        var dup = cab.GetAllWithDevices().First(x => x.Cabinet.Id == id);
        dup.AlarmPoints.Add(new AlarmPointRecord { IoModuleId = dup.AlarmPoints[0].IoModuleId, InputChannel = dup.AlarmPoints[0].InputChannel, Name = "trùng" });
        threw = false;
        try { cab.Save(dup); } catch (Exception) { threw = true; }
        Check("trùng (bộ IO, kênh) trong 1 tủ bị chặn và rollback (vẫn 2 điểm)", threw && cab.GetAllWithDevices().First(x => x.Cabinet.Id == id).AlarmPoints.Count == 2);
        cab.Delete(id);
        Check("xóa tủ xóa luôn điểm báo động", db.Scalar<int>("select count(*) from tbl_cabinet_alarm_points where cabinet_id = @id", new { id }) == 0);
        Check("giờ xóa được bộ IO mới (không còn dùng)", io.CountAlarmPoints(newMod) == 0 && io.Delete(newMod));

        var ca = new CabinetAlertRepository(db);
        var pa = new ComputerAlertRepository(db);
        long a1 = ca.Insert(new CabinetAlertRecord { AlertTime = DateTime.Now, TechnicalCabinetId = (int)c1.Cabinet.Id, CabinetCode = 1, Location = "vt", DirectionDescription = "", IsAlarmUnitAlert = true, AlarmUnitAlertReason = "Lỗi 'x'", IsIpAlert = false, IpAlertReason = "" });
        var t = ca.Search(DateTime.Now.AddMinutes(-1), DateTime.Now.AddMinutes(1), c1.Cabinet.Id, true);
        Check("ghi và lọc cảnh báo tủ", a1 > 0 && t.Rows.Count == 1 && (bool)t.Rows[0]["is_alarm_unit_alert"] && (string)t.Rows[0]["alarm_unit_alert_reason"] == "Lỗi 'x'");
        Check("lọc cảnh báo tủ khác = 0", ca.Search(DateTime.Now.AddMinutes(-1), DateTime.Now.AddMinutes(1), c1.Cabinet.Id + 999, false).Rows.Count == 0);
        long p1 = pa.Insert(new ComputerAlertRecord { AlertTime = DateTime.Now, ComputerIp = "10.1.1.1", ComputerCode = 7, ComputerName = "PC", DirectionDescription = "", IsIpAlert = true, IpAlertReason = "mất" });
        Check("ghi và lọc cảnh báo máy tính (theo mã, sắp theo máy)", p1 > 0 && pa.Search(DateTime.Now.AddMinutes(-1), DateTime.Now.AddMinutes(1), 7, true).Rows.Count == 1 && pa.Search(DateTime.Now.AddMinutes(-1), DateTime.Now.AddMinutes(1), 8, false).Rows.Count == 0);

        var pc = new ComputerRepository(db);
        long pid = pc.Add(3, "PC3", "10.1.1.3", DateTime.Now);
        db.Execute("update tbl_monitored_computers set cpu_status = '12%' where id = @pid", new { pid });
        var st = pc.GetRecentStatus(pid, 10);
        Check("máy tính: Add + GetRecentStatus trong 10s", pid > 0 && st != null && st.CpuStatus == "12%" && st.ComputerName == "PC3");
        pc.UpdateBasic(pid, 4, "PC4", "10.1.1.4", DateTime.Now.AddMinutes(-5));
        Check("UpdateBasic không đụng cột trạng thái; quá 10s thì null", pc.Get(pid).CpuStatus == "12%" && pc.Get(pid).ComputerName == "PC4" && pc.GetRecentStatus(pid, 10) == null);
        Console.WriteLine(fails == 0 ? "TẤT CẢ ĐẠT" : ("CÓ LỖI: " + fails));
        return fails;
    }
}
