USE [DBSTMANNINH]
GO

/****** Object:  Table [dbo].[tblMayTinhGiamSat]    Script Date: 10/18/2024 14:09:05 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[tblMayTinhGiamSat](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[MaSo] [int] NULL,
	[TenMayTinh] [nvarchar](200) NULL,
	[IPMayTinh] [nvarchar](50) NULL,
	[ThoiGianUpdate] [datetime] NULL,
	[TrangThaiCPU] [nvarchar](50) NULL,
	[TrangThaiRam] [nvarchar](50) NULL,
	[TrangThaiDownload] [nvarchar](100) NULL,
	[TrangThaiUpload] [nvarchar](100) NULL,
	[TrangThaiOssd] [nvarchar](100) NULL,
	[TrangThaiOdata] [nvarchar](100) NULL,
	[TenPM1] [nvarchar](100) NULL,
	[TrangThaiPM1] [nvarchar](100) NULL,
	[TenPM2] [nvarchar](100) NULL,
	[TrangThaiPM2] [nvarchar](100) NULL,
	[TenPM3] [nvarchar](100) NULL,
	[TrangThaiPM3] [nvarchar](100) NULL,
 CONSTRAINT [PK_tblMayTinhGiamSat] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[tblMayTinhGiamSat] ADD  CONSTRAINT [DF_tblMayTinhGiamSat_MaSo]  DEFAULT ((0)) FOR [MaSo]
GO

