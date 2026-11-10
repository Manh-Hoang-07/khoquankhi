namespace STM_AnNinh
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("tblCamera")]
    public partial class tblCamera
    {
        public int ID { get; set; }

        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(100)]
        public string VideoSource { get; set; }

        public int? Chanel { get; set; }

        public int? StreamIndex { get; set; }

        [StringLength(100)]
        public string Login { get; set; }

        [StringLength(100)]
        public string Password { get; set; }

        [StringLength(20)]
        public string CameraType { get; set; }

        [StringLength(20)]
        public string StreamType { get; set; }

        [StringLength(20)]
        public string ProtocolType { get; set; }

        [StringLength(20)]
        public string Resolution { get; set; }

        [StringLength(20)]
        public string Quality { get; set; }

        public int? FrameRate { get; set; }

        public bool? EnableDualStream { get; set; }

        [StringLength(20)]
        public string StreamType2 { get; set; }

        public bool? FlipX { get; set; }

        public bool? FlipY { get; set; }

        public bool? Rotare90 { get; set; }

        [StringLength(50)]
        public string TextOverlay { get; set; }

        [StringLength(50)]
        public string TextOverlayColor { get; set; }

        [StringLength(50)]
        public string TextOverlayLocation { get; set; }

        public int? TextOverlaySize { get; set; }

        public bool? ShowOverlayFrameRate { get; set; }

        public int? DisplayRate { get; set; }

        public bool? EnableMotionDetection { get; set; }

        public int? MotionDetectionInterval { get; set; }

        public int? MotionAlarmLevel { get; set; }

        [StringLength(50)]
        public string MotionRegions { get; set; }

        public bool? DisplayMotionRegion { get; set; }

        public bool? UsingDeinterlaceFilter { get; set; }

        [StringLength(50)]
        public string DeinterlaceFilterName { get; set; }

        public int? UsingPlugins { get; set; }

        [StringLength(100)]
        public string Description { get; set; }

        [StringLength(50)]
        public string LPRRegions { get; set; }

        [StringLength(50)]
        public string RecognitionRegions { get; set; }

        public int? MinPlateWidth { get; set; }

        public int? MinPlateHeight { get; set; }

        public int? MaxPlateWidth { get; set; }

        public int? MaxPlateHeight { get; set; }

        public int? GateID { get; set; }

        public int? LaneID { get; set; }

        public int? LaneDirection { get; set; }

        [StringLength(50)]
        public string LaneLocation { get; set; }

        [StringLength(100)]
        public string LaneDescription { get; set; }

        public string GPS { get; set; }

        public int? CaptureMode { get; set; }

        public int? CaptureInterval { get; set; }

        public int? Input { get; set; }

        public int? TGCX { get; set; }

        public int? TGN { get; set; }

        public bool? EnableExternalANPRServer { get; set; }

        [StringLength(50)]
        public string ExternalANPRServerIP { get; set; }

        [StringLength(100)]
        public string VideoPath { get; set; }

        [StringLength(50)]
        public string MotionPolygonPointString { get; set; }

        [StringLength(50)]
        public string SyncID { get; set; }

        public int? ExternalANPRServerPort { get; set; }

        public int? MinFaceWidth { get; set; }

        public int? MinFaceHeight { get; set; }

        public int? MaxFaceWidth { get; set; }

        public int? MaxFaceHeight { get; set; }
    }
}
