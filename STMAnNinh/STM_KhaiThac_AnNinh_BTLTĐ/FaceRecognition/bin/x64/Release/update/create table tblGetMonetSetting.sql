USE [PARKINGDB_XeMay_Full_Trigger]
GO

/****** Object:  Table [dbo].[tblGetMoneySetting]    Script Date: 12/01/2012 00:08:02 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[tblGetMoneySetting](
	[GetMoneyMode] [int] NULL,
	[MocNgay] [int] NULL,
	[MocDem] [int] NULL,
	[ThoiGianTre] [int] NULL,
	[ThoiGianBlock] [int] NULL,
	[ThoiGianDongGia] [int] NULL,
	[ThoiGianDemToiThieu] [int] NULL,
	[DonGiaOtoLuot] [int] NULL,
	[DonGiaXeMayLuot] [int] NULL,
	[DonGiaXeDapLuot] [int] NULL,
	[DonGiaOtoBlock] [int] NULL,
	[DonGiaXemayBlock] [int] NULL,
	[DonGiaXeDapBlock] [int] NULL,
	[DonGiaOtoDem] [int] NULL,
	[DonGiaXeMayDem] [int] NULL,
	[DonGiaXeDapDem] [int] NULL,
	[DonGiaOtoThang] [int] NULL,
	[DonGiaXeMayThang] [int] NULL,
	[DonGiaXeDapThang] [int] NULL
) ON [PRIMARY]

GO

