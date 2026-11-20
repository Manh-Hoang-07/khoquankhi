using STM_CanhBao;
using STM_Monitor;

namespace STM.Suite.Tests
{
    /// <summary>STM_CanhBao_Server/Client (Repository chung) và STM_Monitor (ghi trạng thái/cảnh báo) trên cùng DB, đúng như chạy thật.</summary>
    [Collection("db")]
    public class CanhBaoAndMonitorTests
    {
        readonly DbFixture fx;
        public CanhBaoAndMonitorTests(DbFixture fx) { this.fx = fx; }

        [SkippableFact]
        public void Migrations_Applied_In_Order_And_Rerun_Is_NoOp()
        {
            fx.RequireDb();
            Assert.Equal(4, Migrator.GetCurrentVersion(fx.Strict, "canhbao"));
            Assert.Equal(1, Migrator.GetCurrentVersion(fx.Strict, "khaithac"));
            MigrationResult r = Migrator.Run(fx.Strict, "canhbao", DbFixture.LoadMigrations(DbFixture.ServerMigrationsDir));
            Assert.Empty(r.Applied);
            Migrator.Require(fx.Strict, "canhbao", 4);
            Assert.Throws<MigrationException>(() => Migrator.Require(fx.Strict, "canhbao", 5));
            // V004: danh mục loại và bảng gộp có đủ, bảng cũ không còn
            Assert.Equal(7, fx.Strict.Scalar<int>("select count(*) from tbl_event_types"));
            foreach (string gone in new[] { "tbl_crowd_events", "tbl_fall_events", "tbl_temp_crowd_events", "tbl_temp_weapon_events" })
                Assert.Null(fx.Strict.Scalar<string>("select to_regclass('" + gone + "')::text"));
        }

        [SkippableFact]
        public void IoModule_Cabinet_Save_Replaces_Devices_In_One_Transaction()
        {
            fx.RequireDb();
            var io = new IoModuleRepository(fx.Strict);
            var cab = new CabinetRepository(fx.Strict);

            long m1 = io.Insert(new IoModuleRecord { Name = "ADAM 1", Ip = "10.0.0.5", Port = 502, ModuleType = "Adam-6060", ChannelCount = 6 });
            long m2 = io.Insert(new IoModuleRecord { Name = "ADAM 2", Ip = "10.0.0.6", Port = 502, ModuleType = "Adam-6060", ChannelCount = 6 });
            Assert.True(io.IpExists("10.0.0.5", 502, 0));
            Assert.False(io.IpExists("10.0.0.5", 502, m1));   // chính nó thì không tính trùng

            var d = new CabinetDetail { Cabinet = new CabinetRecord { CabinetCode = 701, Location = "Tủ 'A'" } };
            d.AlarmPoints.Add(new AlarmPointRecord { IoModuleId = m1, InputChannel = 0, Name = "Cửa" });
            d.AlarmPoints.Add(new AlarmPointRecord { IoModuleId = m2, InputChannel = 1, Name = "Nhiệt" });
            d.Cameras.Add(new CabinetCameraRecord { Name = "Cam 1", Ip = "10.0.1.1" });
            d.Cameras.Add(new CabinetCameraRecord { Name = "Cam 2", Ip = "10.0.1.2" });
            long id = cab.Save(d);
            Assert.True(id > 0);

            CabinetDetail got = cab.GetAllWithDevices().Single(x => x.Cabinet.Id == id);
            Assert.Equal("Tủ 'A'", got.Cabinet.Location);
            Assert.Equal(new[] { "Cửa", "Nhiệt" }, got.AlarmPoints.Select(a => a.Name).ToArray());
            Assert.Equal(new[] { 1, 2 }, got.AlarmPoints.Select(a => a.SortOrder).ToArray());
            Assert.Equal(2, got.Cameras.Count);
            Assert.Equal(1, io.CountAlarmPoints(m1));
            Assert.Equal(2, io.CountCabinets(m1) + io.CountCabinets(m2));

            // sửa: ghi đè toàn bộ thiết bị
            got.Cabinet.Location = "Tủ B";
            got.AlarmPoints.RemoveAt(1);
            got.Cameras.Clear();
            Assert.Equal(id, cab.Save(got));
            CabinetDetail again = cab.GetAllWithDevices().Single(x => x.Cabinet.Id == id);
            Assert.Equal("Tủ B", again.Cabinet.Location);
            Assert.Single(again.AlarmPoints);
            Assert.Empty(again.Cameras);
            Assert.Equal(0, io.CountAlarmPoints(m2));
        }

        [SkippableFact]
        public void Computer_Status_Written_By_Monitor_Is_Seen_As_Recent_By_Server()
        {
            fx.RequireDb();
            var computers = new ComputerRepository(fx.Strict);
            var monitor = new MonitorRepository(fx.Strict);

            long id = computers.Add(9001, "May 1", "10.1.1.1", DateTime.Now.AddHours(-3));   // chưa có trạng thái nào gần đây
            Assert.Null(computers.GetRecentStatus(id, 30));

            var st = new MonitorStatus { Cpu = "OK", Ram = "OK", Download = "1", Upload = "2", SsdDisk = "OK", DataDisk = "OK",
                Software1Name = "SW", Software1Status = "Running", Software2Name = "", Software2Status = "", Software3Name = "", Software3Status = "" };
            Assert.Equal(1, monitor.UpdateStatus(9001, st));
            MonitoredComputerRecord r = computers.GetRecentStatus(id, 30);   // máy giám sát ghi bằng giờ DB; Server so với giờ DB
            Assert.NotNull(r);
            Assert.Equal("OK", r.CpuStatus);
            Assert.Equal("Running", r.Software1Status);

            Assert.Equal(0, monitor.UpdateStatus(9999, st));   // máy chưa khai báo ở Server/Client
            Assert.True(computers.UpdateBasic(id, 9001, "May 1b", "10.1.1.2", DateTime.Now));
            Assert.Equal("Running", computers.Get(id).Software1Status);   // UpdateBasic không đụng cột trạng thái
            Assert.Contains(computers.GetAllByCode(), c => c.Id == id);

            // quá hạn: updated_at lùi 10 phút -> không còn "gần đây"
            fx.Strict.Execute("update tbl_monitored_computers set updated_at = localtimestamp - interval '10 minutes' where id = @id", new { id });
            Assert.Null(computers.GetRecentStatus(id, 30));
            Assert.NotNull(computers.GetRecentStatus(id, 3600));
        }

        [SkippableFact]
        public void Monitor_Alert_Insert_And_Server_Search()
        {
            fx.RequireDb();
            var monitor = new MonitorRepository(fx.Strict);
            var alerts = new ComputerAlertRepository(fx.Strict);
            DateTime t0 = DateTime.Now.AddMinutes(-1);
            monitor.InsertAlert("10.1.1.9", 9100, "May ' 9", true, "CPU cao", false, null);
            monitor.InsertAlert("10.1.1.9", 9100, "May ' 9", false, null, true, "Phần mềm dừng");
            monitor.InsertAlert("10.1.1.8", 9101, "May 8", true, "RAM", false, "");

            DataTable all = alerts.Search(t0, DateTime.Now.AddMinutes(1), null, false);
            Assert.True(all.Rows.Count >= 3);
            DataTable one = alerts.Search(t0, DateTime.Now.AddMinutes(1), 9100, true);
            Assert.Equal(2, one.Rows.Count);
            Assert.Equal("May ' 9", one.Rows[0]["computer_name"]);
            Assert.True((bool)one.Rows[0]["is_hardware_alert"]);
            Assert.False((bool)one.Rows[0]["is_ip_alert"]);
            Assert.True((bool)one.Rows[1]["is_software_alert"]);
            Assert.Equal("Phần mềm dừng", one.Rows[1]["software_alert_reason"]);

            // giờ cảnh báo lấy theo đồng hồ DB (localtimestamp), không lệch quá vài giây so với DB
            double lag = fx.Strict.Scalar<double>("select extract(epoch from (localtimestamp - max(alert_time))) from tbl_computer_alerts where computer_code = 9100");
            Assert.InRange(lag, -1, 30);
        }

        [SkippableFact]
        public void Cabinet_Alerts_Search_By_Cabinet()
        {
            fx.RequireDb();
            var alerts = new CabinetAlertRepository(fx.Strict);
            alerts.Insert(new CabinetAlertRecord { AlertTime = DateTime.Now, TechnicalCabinetId = 5, CabinetCode = 55, Location = "Tủ 55", DirectionDescription = "d", IsAlarmUnitAlert = true, AlarmUnitAlertReason = "Cửa mở" });
            alerts.Insert(new CabinetAlertRecord { AlertTime = DateTime.Now, TechnicalCabinetId = 6, CabinetCode = 66, Location = "Tủ 66", IsIpAlert = true, IpAlertReason = "mất IP" });
            DateTime a = DateTime.Now.AddMinutes(-5), b = DateTime.Now.AddMinutes(5);
            Assert.True(alerts.Search(a, b, null, true).Rows.Count >= 2);
            DataTable only = alerts.Search(a, b, 5, false);
            Assert.Single(only.Rows);
            Assert.Equal("Cửa mở", only.Rows[0]["alarm_unit_alert_reason"]);
        }

        [Fact]
        public void Server_And_Client_Share_Identical_Repository_Sources()
        {
            string server = System.IO.Path.Combine(DbFixture.Root, "STM_CanhBao_Server", "STM_CanhBao", "Repository");
            string client = System.IO.Path.Combine(DbFixture.Root, "STM_CanhBao_Client", "STM_CanhBao", "Repository");
            foreach (string f in new[] { "Entities.cs", "Repositories.cs", "RbacRepository.cs", "RepoMap.cs" })
                Assert.True(System.IO.File.ReadAllText(System.IO.Path.Combine(server, f)).Replace("\r\n", "\n") ==
                            System.IO.File.ReadAllText(System.IO.Path.Combine(client, f)).Replace("\r\n", "\n"),
                            f + " của Server và Client đã lệch nhau (hai bản phải giống hệt)");
        }
    }
}
