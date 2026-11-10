USE [DBSTMANNINH]
GO

/****** Object:  Table [dbo].[tblCanhBaoMayTinh]    Script Date: 10/18/2024 14:09:52 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[tblCanhBaoMayTinh](
	[ID] [bigint] IDENTITY(1,1) NOT NULL,
	[NgayGio] [datetime] NULL,
	[IPMayTinh] [nvarchar](50) NULL,
	[MaSo] [int] NULL,
	[TenMayTinh] [nvarchar](50) NULL,
	[HuongGS] [nvarchar](255) NULL,
	[CanhBaoPhanCung] [bit] NULL,
	[GiaiThichCBPhanCung] [nvarchar](255) NULL,
	[CanhBaoPhanMem] [bit] NULL,
	[GiaiThichCBPhanMem] [nvarchar](255) NULL,
	[CanhBaoIP] [bit] NULL,
	[GiaiThichCBIP] [nvarchar](255) NULL,
 CONSTRAINT [PK_tblCanhBaoMayTinh] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[tblCanhBaoMayTinh] ADD  CONSTRAINT [DF_tblCanhBaoMayTinh_CanhBaoPhanCung]  DEFAULT ((0)) FOR [CanhBaoPhanCung]
GO

ALTER TABLE [dbo].[tblCanhBaoMayTinh] ADD  CONSTRAINT [DF_tblCanhBaoMayTinh_CanhBaoPhanMem]  DEFAULT ((0)) FOR [CanhBaoPhanMem]
GO

ALTER TABLE [dbo].[tblCanhBaoMayTinh] ADD  CONSTRAINT [DF_tblCanhBaoMayTinh_CanhBaoIP]  DEFAULT ((0)) FOR [CanhBaoIP]
GO

