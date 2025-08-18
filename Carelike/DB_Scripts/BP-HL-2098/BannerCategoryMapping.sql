USE [CareLikeDb]
GO

/****** Object:  Table [dbo].[BannerCategoryMapping]    Script Date: 30-09-2024 17:18:05 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[BannerCategoryMapping](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CategoryId] [int] NOT NULL,
	[BannerId] [int] NOT NULL
) ON [PRIMARY]
GO


