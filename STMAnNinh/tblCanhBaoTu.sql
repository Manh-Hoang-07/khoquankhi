USE [DBSTMANNINH]
GO

/****** Object:  Table [dbo].[tblCanhBaoTu]    Script Date: 10/18/2024 14:10:13 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[tblCanhBaoTu](
	[ID] [bigint] IDENTITY(1,1) NOT NULL,
	[NgayGio] [datetime] NULL,
	[IDTuKyThuat] [int] NULL,
	[MaTu] [int] NULL,
	[ViTri] [nvarchar](50) NULL,
	[HuongGS] [nvarchar](255) NULL,
	[CanhBaoBoBaoDong] [bit] NULL,
	[GiaiThichCBBaoDong] [nvarchar](255) NULL,
	[CanhBaoIP] [bit] NULL,
	[GiaiThichCBIP] [nvarchar](255) NULL,
 CONSTRAINT [PK_tblCanhBaoTu] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

