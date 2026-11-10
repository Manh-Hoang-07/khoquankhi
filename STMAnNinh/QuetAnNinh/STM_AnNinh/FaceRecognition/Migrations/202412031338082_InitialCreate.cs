namespace STM_AnNinh.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.tblCamera",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Name = c.String(maxLength: 100),
                        VideoSource = c.String(maxLength: 100),
                        Chanel = c.Int(),
                        StreamIndex = c.Int(),
                        Login = c.String(maxLength: 100),
                        Password = c.String(maxLength: 100),
                        CameraType = c.String(maxLength: 20),
                        StreamType = c.String(maxLength: 20),
                        ProtocolType = c.String(maxLength: 20),
                        Resolution = c.String(maxLength: 20),
                        Quality = c.String(maxLength: 20),
                        FrameRate = c.Int(),
                        EnableDualStream = c.Boolean(),
                        StreamType2 = c.String(maxLength: 20),
                        FlipX = c.Boolean(),
                        FlipY = c.Boolean(),
                        Rotare90 = c.Boolean(),
                        TextOverlay = c.String(maxLength: 50),
                        TextOverlayColor = c.String(maxLength: 50),
                        TextOverlayLocation = c.String(maxLength: 50),
                        TextOverlaySize = c.Int(),
                        ShowOverlayFrameRate = c.Boolean(),
                        DisplayRate = c.Int(),
                        EnableMotionDetection = c.Boolean(),
                        MotionDetectionInterval = c.Int(),
                        MotionAlarmLevel = c.Int(),
                        MotionRegions = c.String(maxLength: 50),
                        DisplayMotionRegion = c.Boolean(),
                        UsingDeinterlaceFilter = c.Boolean(),
                        DeinterlaceFilterName = c.String(maxLength: 50),
                        UsingPlugins = c.Int(),
                        Description = c.String(maxLength: 100),
                        LPRRegions = c.String(maxLength: 50),
                        RecognitionRegions = c.String(maxLength: 50),
                        MinPlateWidth = c.Int(),
                        MinPlateHeight = c.Int(),
                        MaxPlateWidth = c.Int(),
                        MaxPlateHeight = c.Int(),
                        MinFaceWidth = c.Int(),
                        MinFaceHeight = c.Int(),
                        MaxFaceWidth = c.Int(),
                        MaxFaceHeight = c.Int(),
                        GateID = c.Int(),
                        LaneID = c.Int(),
                        LaneDirection = c.Int(),
                        LaneLocation = c.String(maxLength: 50),
                        LaneDescription = c.String(maxLength: 100),
                        GPS = c.String(),
                        CaptureMode = c.Int(),
                        CaptureInterval = c.Int(),
                        Input = c.Int(),
                        TGCX = c.Int(),
                        TGN = c.Int(),
                        EnableExternalANPRServer = c.Boolean(),
                        ExternalANPRServerIP = c.String(maxLength: 50),
                        VideoPath = c.String(maxLength: 100),
                        MotionPolygonPointString = c.String(maxLength: 50),
                        SyncID = c.String(maxLength: 50),
                        ExternalANPRServerPort = c.Int(),
                    })
                .PrimaryKey(t => t.ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.tblCamera");
        }
    }
}
