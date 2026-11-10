USE [DBSTMANNINH_KhoQuanKhi]
GO

/****** Object:  Table [dbo].[tblTuKyThuat]    Script Date: 10/18/2024 14:09:27 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[tblTuKyThuat_tmp](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[MaTu] [int] NULL,
	[ViTri] [nvarchar](200) NULL,
	[IPIOAdam] [nvarchar](50) NULL,
	[TenBoBaoDong1] [nvarchar](200) NULL,
	[InputIOBaoDong1] [int] NULL,
	[TenBoBaoDong2] [nvarchar](200) NULL,
	[InputIOBaoDong2] [int] NULL,
	[TenBoBaoDong3] [nvarchar](200) NULL,
	[InputIOBaoDong3] [int] NULL,
	[IPCam1] [nvarchar](50) NULL,
	[TenCam1] [nvarchar](200) NULL,
	[IPCam2] [nvarchar](50) NULL,
	[TenCam2] [nvarchar](200) NULL,
	[IPCam3] [nvarchar](50) NULL,
	[TenCam3] [nvarchar](200) NULL,
	[IPCam4] [nvarchar](50) NULL,
	[TenCam4] [nvarchar](200) NULL,
	[IPCam5] [nvarchar](50) NULL,
	[TenCam5] [nvarchar](200) NULL,
	[IPCam6] [nvarchar](50) NULL,
	[TenCam6] [nvarchar](200) NULL,
 CONSTRAINT [PK_tblTuKyThuat_tmp] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

INSERT INTO [dbo].[tblTuKyThuat_tmp](
	[MaTu],
	[ViTri],
	[IPIOAdam],
	[TenBoBaoDong1],
	[InputIOBaoDong1] ,
	[TenBoBaoDong2],
	[InputIOBaoDong2] ,
	[TenBoBaoDong3],
	[InputIOBaoDong3] ,
	[IPCam1],
	[TenCam1],
	[IPCam2],
	[TenCam2],
	[IPCam3],
	[TenCam3],
	[IPCam4],
	[TenCam4],
	[IPCam5],
	[TenCam5],
	[IPCam6],
	[TenCam6])
SELECT 
	[MaTu],
	[ViTri],
	[IPIOAdam],
	[TenBoBaoDong1],
	[InputIOBaoDong1] ,
	[TenBoBaoDong2],
	[InputIOBaoDong2] ,
	NULL AS [TenBoBaoDong3],
	NULL AS [InputIOBaoDong3] ,
	[IPCam1],
	[TenCam1],
	[IPCam2],
	[TenCam2],
	[IPCam3],
	[TenCam3],
	[IPCam4],
	[TenCam4],
	[IPCam5],
	[TenCam5],
	[IPCam6],
	[TenCam6]
FROM [dbo].[tblTuKyThuat]
DROP TABLE [dbo].[tblTuKyThuat]
EXEC sp_rename 'tblTuKyThuat_tmp', 'tblTuKyThuat';

