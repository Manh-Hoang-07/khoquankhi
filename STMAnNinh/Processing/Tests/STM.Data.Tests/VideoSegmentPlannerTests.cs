using System;
using System.Linq;
using Xunit;
using STM_AnNinh.Data.Repository;

namespace STM.Data.Tests;

/// <summary>Chia khoảng xem video thành các đoạn theo từng file ghi hình của VMS (thuần tính toán, không cần CSDL hay ffmpeg).</summary>
public class VideoSegmentPlannerTests
{
    static readonly DateTime T0 = new DateTime(2026, 5, 1, 10, 0, 0);

    static RecordingFile File(int startSec, int endSec, string name = "f") =>
        new RecordingFile { CreationTime = T0.AddSeconds(startSec), LastWriteTime = T0.AddSeconds(endSec), Location = name };

    [Fact]
    public void Event_inside_one_file_gives_one_segment()
    {
        var segs = VideoSegmentPlanner.Plan(new[] { File(0, 60, "a") }, T0.AddSeconds(20), T0.AddSeconds(37));
        var s = Assert.Single(segs);
        Assert.Equal("a", s.File.Location);
        Assert.Equal(20, s.Start);
        Assert.Equal(17, s.Seconds);
        Assert.Equal(0, s.GapBeforeSeconds);
    }

    [Fact]
    public void Event_near_file_end_continues_into_next_file()
    {
        // cửa sổ 55..72: 5 giây cuối file a (0..60) rồi 12 giây đầu file b (60..120)
        var segs = VideoSegmentPlanner.Plan(new[] { File(0, 60, "a"), File(60, 120, "b") }, T0.AddSeconds(55), T0.AddSeconds(72));
        Assert.Equal(2, segs.Count);
        Assert.Equal("a", segs[0].File.Location);
        Assert.Equal(55, segs[0].Start);
        Assert.Equal(5, segs[0].Seconds);
        Assert.Equal("b", segs[1].File.Location);
        Assert.Equal(0, segs[1].Start);
        Assert.Equal(12, segs[1].Seconds);
        Assert.Equal(0, segs[1].GapBeforeSeconds);
    }

    [Fact]
    public void Event_near_file_start_takes_the_end_of_previous_file()
    {
        var segs = VideoSegmentPlanner.Plan(new[] { File(60, 120, "b"), File(0, 60, "a") }, T0.AddSeconds(55), T0.AddSeconds(72));
        Assert.Equal(new[] { "a", "b" }, segs.Select(x => x.File.Location).ToArray());
    }

    [Fact]
    public void Gap_between_files_is_reported()
    {
        var segs = VideoSegmentPlanner.Plan(new[] { File(0, 58, "a"), File(64, 120, "b") }, T0.AddSeconds(50), T0.AddSeconds(70));
        Assert.Equal(2, segs.Count);
        Assert.Equal(6, segs[1].GapBeforeSeconds, 3);
    }

    [Fact]
    public void Overlapping_files_do_not_repeat_footage()
    {
        // b bắt đầu sớm 2 giây so với lúc a kết thúc: đoạn của b bắt đầu từ giây 58 của a, tức giây 2 của b
        var segs = VideoSegmentPlanner.Plan(new[] { File(0, 60, "a"), File(58, 120, "b") }, T0.AddSeconds(50), T0.AddSeconds(70));
        Assert.Equal(2, segs.Count);
        Assert.Equal(2, segs[1].Start);
        Assert.Equal(10, segs[1].Seconds);
    }

    [Fact]
    public void File_without_end_time_is_skipped()
    {
        var open = new RecordingFile { CreationTime = T0.AddSeconds(60), LastWriteTime = null, Location = "open" };
        var segs = VideoSegmentPlanner.Plan(new[] { File(0, 60, "a"), open }, T0.AddSeconds(55), T0.AddSeconds(72));
        var s = Assert.Single(segs);
        Assert.Equal("a", s.File.Location);
        Assert.Equal(5, s.Seconds);
    }

    [Fact]
    public void Fractional_seconds_round_outward()
    {
        var segs = VideoSegmentPlanner.Plan(new[] { File(0, 60, "a") }, T0.AddSeconds(20.4), T0.AddSeconds(30.2));
        var s = Assert.Single(segs);
        Assert.Equal(20, s.Start);
        Assert.Equal(11, s.Seconds);   // 20 .. 31
    }

    [Fact]
    public void Sliver_of_a_neighbour_file_is_ignored()
    {
        // file a chỉ phủ 0.4 giây đầu cửa sổ 59.6..70: không đáng cắt thêm file a
        var segs = VideoSegmentPlanner.Plan(new[] { File(0, 60, "a"), File(60, 120, "b") }, T0.AddSeconds(59.6), T0.AddSeconds(70));
        var s = Assert.Single(segs);
        Assert.Equal("b", s.File.Location);
    }

    [Fact]
    public void Segment_count_is_capped_and_empty_inputs_are_safe()
    {
        var many = Enumerable.Range(0, 10).Select(i => File(i * 10, i * 10 + 10, "f" + i)).ToArray();
        Assert.Equal(VideoSegmentPlanner.MaxSegments, VideoSegmentPlanner.Plan(many, T0, T0.AddSeconds(100)).Count);
        Assert.Empty(VideoSegmentPlanner.Plan(null, T0, T0.AddSeconds(10)));
        Assert.Empty(VideoSegmentPlanner.Plan(many, T0.AddSeconds(10), T0.AddSeconds(10)));
    }
}
