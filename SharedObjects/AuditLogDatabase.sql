USE [LeverageAuditLog]
GO
/****** Object:  StoredProcedure [dbo].[RemoveOldRecords]    Script Date: 2014/01/09 4:28:01 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[RemoveOldRecords]
	-- Add the parameters for the stored procedure here
	@DaysToKeep int = 7
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
DELETE FROM dbo.[Log Type Login] WHERE exists 
  ( SELECT * FROM dbo.[General Log] where dbo.[Log Type Login].[General Log ID] = dbo.[General Log].[General Log ID]
    AND dbo.[General Log].Datetime < getdate() - @DaysToKeep )
DELETE FROM dbo.[Log Type Window Name] WHERE exists 
  ( SELECT * FROM dbo.[General Log] where dbo.[Log Type Window Name].[General Log ID] = dbo.[General Log].[General Log ID]
    AND dbo.[General Log].Datetime < getdate() - @DaysToKeep )
DELETE FROM dbo.[Log Type View Visibility Changed] WHERE exists 
  ( SELECT * FROM dbo.[General Log] where dbo.[Log Type View Visibility Changed].[General Log ID] = dbo.[General Log].[General Log ID]
    AND dbo.[General Log].Datetime < getdate() - @DaysToKeep )
DELETE FROM dbo.[Log Type Display Layout Changed] WHERE exists 
  ( SELECT * FROM dbo.[General Log] where dbo.[Log Type Display Layout Changed].[General Log ID] = dbo.[General Log].[General Log ID]
    AND dbo.[General Log].Datetime < getdate() - @DaysToKeep )
DELETE FROM dbo.[Log Type Pane] WHERE exists 
  ( SELECT * FROM dbo.[General Log] where dbo.[Log Type Pane].[General Log ID] = dbo.[General Log].[General Log ID]
    AND dbo.[General Log].Datetime < getdate() - @DaysToKeep )
DELETE FROM dbo.[Log Type Moved] WHERE exists 
  ( SELECT * FROM dbo.[General Log] where dbo.[Log Type Moved].[General Log ID] = dbo.[General Log].[General Log ID]
    AND dbo.[General Log].Datetime < getdate() - @DaysToKeep )
DELETE FROM dbo.[Log Type Video Stream Status] WHERE exists 
  ( SELECT * FROM dbo.[General Log] where dbo.[Log Type Video Stream Status].[General Log ID] = dbo.[General Log].[General Log ID]
    AND dbo.[General Log].Datetime < getdate() - @DaysToKeep )
DELETE FROM dbo.[Log Type Preset] WHERE exists 
  ( SELECT * FROM dbo.[General Log] where dbo.[Log Type Preset].[General Log ID] = dbo.[General Log].[General Log ID]
    AND dbo.[General Log].Datetime < getdate() - @DaysToKeep )
DELETE FROM dbo.[Log Type Snapshot] WHERE exists 
  ( SELECT * FROM dbo.[General Log] where dbo.[Log Type Snapshot].[General Log ID] = dbo.[General Log].[General Log ID]
    AND dbo.[General Log].Datetime < getdate() - @DaysToKeep )
DELETE FROM dbo.[Log Type Recorded Video] WHERE exists 
  ( SELECT * FROM dbo.[General Log] where dbo.[Log Type Recorded Video].[General Log ID] = dbo.[General Log].[General Log ID]
    AND dbo.[General Log].Datetime < getdate() - @DaysToKeep )
DELETE FROM dbo.[Log Type Incident] WHERE exists 
  ( SELECT * FROM dbo.[General Log] where dbo.[Log Type Incident].[General Log ID] = dbo.[General Log].[General Log ID]
    AND dbo.[General Log].Datetime < getdate() - @DaysToKeep )
DELETE FROM dbo.[Log Type Incident Transfer] WHERE exists 
  ( SELECT * FROM dbo.[General Log] where dbo.[Log Type Incident Transfer].[General Log ID] = dbo.[General Log].[General Log ID]
    AND dbo.[General Log].Datetime < getdate() - @DaysToKeep )
DELETE FROM dbo.[General Log] WHERE dbo.[General Log].Datetime < getdate() - @DaysToKeep
END

GO
/****** Object:  Table [dbo].[General Log]    Script Date: 2014/01/09 4:28:01 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[General Log](
	[Datetime] [datetime] NOT NULL,
	[General Log ID] [binary](16) NOT NULL,
	[Log Type] [varchar](256) NULL,
	[User Name] [varchar](256) NULL,
	[Source PC IP] [varchar](256) NULL,
	[Operation] [varchar](256) NULL,
 CONSTRAINT [PK_General Log] PRIMARY KEY CLUSTERED 
(
	[Datetime] ASC,
	[General Log ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
/****** Object:  Table [dbo].[Log Type Display Layout Changed]    Script Date: 2014/01/09 4:28:01 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[Log Type Display Layout Changed](
	[General Log ID] [binary](16) NOT NULL,
	[Old Columns] [smallint] NULL,
	[Old Rows] [smallint] NULL,
	[Old Left Pane View] [bit] NULL,
	[New Columns] [smallint] NULL,
	[New Rows] [smallint] NULL,
	[New Left Pane View] [bit] NULL,
 CONSTRAINT [PK_Log Type View Display Layout Changed] PRIMARY KEY CLUSTERED 
(
	[General Log ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
/****** Object:  Table [dbo].[Log Type Incident]    Script Date: 2014/01/09 4:28:01 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[Log Type Incident](
	[General Log ID] [binary](16) NOT NULL,
	[Name] [varchar](256) NULL,
	[Path] [varchar](256) NULL,
	[ID] [varchar](256) NULL,
	[Created By] [varchar](256) NULL,
	[Start Time] [datetime] NULL,
	[End Time] [datetime] NULL,
	[Camera IDs] [varchar](8000) NULL,
	[Camera Names] [varchar](8000) NULL,
 CONSTRAINT [PK_Log Type Incident] PRIMARY KEY CLUSTERED 
(
	[General Log ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
/****** Object:  Table [dbo].[Log Type Incident Transfer]    Script Date: 2014/01/09 4:28:01 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[Log Type Incident Transfer](
	[General Log ID] [binary](16) NOT NULL,
	[Volume Name] [varchar](256) NULL,
	[Incident IDs] [varchar](8000) NULL,
	[Incident Names] [varchar](8000) NULL,
 CONSTRAINT [PK_Log Type Incident Transfer] PRIMARY KEY CLUSTERED 
(
	[General Log ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
/****** Object:  Table [dbo].[Log Type Login]    Script Date: 2014/01/09 4:28:01 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[Log Type Login](
	[General Log ID] [binary](16) NOT NULL,
	[Login] [bit] NULL,
 CONSTRAINT [PK_Log Type Login] PRIMARY KEY CLUSTERED 
(
	[General Log ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
/****** Object:  Table [dbo].[Log Type Moved]    Script Date: 2014/01/09 4:28:01 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[Log Type Moved](
	[General Log ID] [binary](16) NOT NULL,
	[Old Pane ID] [smallint] NULL,
 CONSTRAINT [PK_Log Live Moved] PRIMARY KEY CLUSTERED 
(
	[General Log ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
/****** Object:  Table [dbo].[Log Type Pane]    Script Date: 2014/01/09 4:28:01 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[Log Type Pane](
	[General Log ID] [binary](16) NOT NULL,
	[Camera ID] [varchar](256) NULL,
	[Camera Name] [varchar](256) NULL,
	[Pane IDx] [smallint] NULL,
 CONSTRAINT [PK_Log Type Pane] PRIMARY KEY CLUSTERED 
(
	[General Log ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
/****** Object:  Table [dbo].[Log Type Preset]    Script Date: 2014/01/09 4:28:01 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[Log Type Preset](
	[General Log ID] [binary](16) NOT NULL,
	[Preset] [smallint] NULL,
 CONSTRAINT [PK_Log Type Preset] PRIMARY KEY CLUSTERED 
(
	[General Log ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
/****** Object:  Table [dbo].[Log Type Recorded Video]    Script Date: 2014/01/09 4:28:01 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[Log Type Recorded Video](
	[General Log ID] [binary](16) NOT NULL,
	[Start Time] [datetime] NULL,
	[Duration] [bigint] NULL,
 CONSTRAINT [PK_Log Type Recorded Video] PRIMARY KEY CLUSTERED 
(
	[General Log ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
/****** Object:  Table [dbo].[Log Type Snapshot]    Script Date: 2014/01/09 4:28:01 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[Log Type Snapshot](
	[General Log ID] [binary](16) NOT NULL,
	[Complete Filename] [varchar](256) NULL,
 CONSTRAINT [PK_Log Type Snapshot] PRIMARY KEY CLUSTERED 
(
	[General Log ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
/****** Object:  Table [dbo].[Log Type Video Stream Status]    Script Date: 2014/01/09 4:28:01 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[Log Type Video Stream Status](
	[General Log ID] [binary](16) NOT NULL,
	[Stream Profile] [varchar](256) NULL,
	[Stream Type] [varchar](256) NULL,
 CONSTRAINT [PK_Log Live Video Stream Status] PRIMARY KEY CLUSTERED 
(
	[General Log ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
/****** Object:  Table [dbo].[Log Type View Visibility Changed]    Script Date: 2014/01/09 4:28:01 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[Log Type View Visibility Changed](
	[General Log ID] [binary](16) NOT NULL,
	[Is Visible] [bit] NULL,
 CONSTRAINT [PK_Log Type View Visibility Change] PRIMARY KEY CLUSTERED 
(
	[General Log ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
/****** Object:  Table [dbo].[Log Type Window Name]    Script Date: 2014/01/09 4:28:01 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[Log Type Window Name](
	[General Log ID] [binary](16) NOT NULL,
	[Window Header] [varchar](256) NULL,
	[Window Type] [varchar](256) NULL,
	[Window View] [varchar](256) NULL,
 CONSTRAINT [PK_Log Type Window Name] PRIMARY KEY CLUSTERED 
(
	[General Log ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
/****** Object:  View [dbo].[All Fields]    Script Date: 2014/01/09 4:28:01 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE VIEW [dbo].[All Fields]
AS
SELECT        TOP (100) PERCENT dbo.[General Log].Datetime, dbo.[General Log].[General Log ID], dbo.[General Log].[Log Type], dbo.[General Log].[User Name], 
                         dbo.[General Log].[Source PC IP], dbo.[General Log].Operation, dbo.[Log Type Login].Login, dbo.[Log Type Window Name].[Window Header], 
                         dbo.[Log Type Window Name].[Window Type], dbo.[Log Type Window Name].[Window View], dbo.[Log Type View Visibility Changed].[Is Visible], 
                         dbo.[Log Type Display Layout Changed].[Old Columns], dbo.[Log Type Display Layout Changed].[Old Rows], 
                         dbo.[Log Type Display Layout Changed].[Old Left Pane View], dbo.[Log Type Display Layout Changed].[New Columns], 
                         dbo.[Log Type Display Layout Changed].[New Rows], dbo.[Log Type Display Layout Changed].[New Left Pane View], dbo.[Log Type Pane].[Camera ID], 
                         dbo.[Log Type Pane].[Camera Name], dbo.[Log Type Pane].[Pane IDx], dbo.[Log Type Incident].Name, dbo.[Log Type Incident].Path, dbo.[Log Type Incident].ID, 
                         dbo.[Log Type Incident].[Created By], dbo.[Log Type Incident].[Start Time], dbo.[Log Type Incident].[End Time], dbo.[Log Type Incident].[Camera IDs], 
                         dbo.[Log Type Incident].[Camera Names], dbo.[Log Type Incident Transfer].[Volume Name], dbo.[Log Type Incident Transfer].[Incident IDs], 
                         dbo.[Log Type Incident Transfer].[Incident Names], dbo.[Log Type Moved].[Old Pane ID], dbo.[Log Type Video Stream Status].[Stream Profile], 
                         dbo.[Log Type Video Stream Status].[Stream Type], dbo.[Log Type Preset].Preset, dbo.[Log Type Snapshot].[Complete Filename], 
                         dbo.[Log Type Recorded Video].[Start Time] AS [Start Time 2], dbo.[Log Type Recorded Video].[Duration]
FROM            dbo.[General Log] FULL OUTER JOIN
                         dbo.[Log Type Login] ON dbo.[General Log].[General Log ID] = dbo.[Log Type Login].[General Log ID] FULL OUTER JOIN
                         dbo.[Log Type Window Name] ON dbo.[General Log].[General Log ID] = dbo.[Log Type Window Name].[General Log ID] FULL OUTER JOIN
                         dbo.[Log Type View Visibility Changed] ON dbo.[General Log].[General Log ID] = dbo.[Log Type View Visibility Changed].[General Log ID] FULL OUTER JOIN
                         dbo.[Log Type Display Layout Changed] ON dbo.[General Log].[General Log ID] = dbo.[Log Type Display Layout Changed].[General Log ID] FULL OUTER JOIN
                         dbo.[Log Type Pane] ON dbo.[General Log].[General Log ID] = dbo.[Log Type Pane].[General Log ID] FULL OUTER JOIN
                         dbo.[Log Type Incident] ON dbo.[General Log].[General Log ID] = dbo.[Log Type Incident].[General Log ID] FULL OUTER JOIN
                         dbo.[Log Type Incident Transfer] ON dbo.[General Log].[General Log ID] = dbo.[Log Type Incident Transfer].[General Log ID] FULL OUTER JOIN
                         dbo.[Log Type Moved] ON dbo.[General Log].[General Log ID] = dbo.[Log Type Moved].[General Log ID] FULL OUTER JOIN
                         dbo.[Log Type Video Stream Status] ON dbo.[General Log].[General Log ID] = dbo.[Log Type Video Stream Status].[General Log ID] FULL OUTER JOIN
                         dbo.[Log Type Preset] ON dbo.[General Log].[General Log ID] = dbo.[Log Type Preset].[General Log ID] FULL OUTER JOIN
                         dbo.[Log Type Snapshot] ON dbo.[General Log].[General Log ID] = dbo.[Log Type Snapshot].[General Log ID] FULL OUTER JOIN
                         dbo.[Log Type Recorded Video] ON dbo.[General Log].[General Log ID] = dbo.[Log Type Recorded Video].[General Log ID]



GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPane1', @value=N'[0E232FF0-B466-11cf-A24F-00AA00A3EFFF, 1.00]
Begin DesignProperties = 
   Begin PaneConfigurations = 
      Begin PaneConfiguration = 0
         NumPanes = 4
         Configuration = "(H (1[41] 4[9] 2[5] 3) )"
      End
      Begin PaneConfiguration = 1
         NumPanes = 3
         Configuration = "(H (1 [50] 4 [25] 3))"
      End
      Begin PaneConfiguration = 2
         NumPanes = 3
         Configuration = "(H (1 [50] 2 [25] 3))"
      End
      Begin PaneConfiguration = 3
         NumPanes = 3
         Configuration = "(H (4 [30] 2 [40] 3))"
      End
      Begin PaneConfiguration = 4
         NumPanes = 2
         Configuration = "(H (1 [56] 3))"
      End
      Begin PaneConfiguration = 5
         NumPanes = 2
         Configuration = "(H (2 [66] 3))"
      End
      Begin PaneConfiguration = 6
         NumPanes = 2
         Configuration = "(H (4 [50] 3))"
      End
      Begin PaneConfiguration = 7
         NumPanes = 1
         Configuration = "(V (3))"
      End
      Begin PaneConfiguration = 8
         NumPanes = 3
         Configuration = "(H (1[56] 4[18] 2) )"
      End
      Begin PaneConfiguration = 9
         NumPanes = 2
         Configuration = "(H (1 [75] 4))"
      End
      Begin PaneConfiguration = 10
         NumPanes = 2
         Configuration = "(H (1[66] 2) )"
      End
      Begin PaneConfiguration = 11
         NumPanes = 2
         Configuration = "(H (4 [60] 2))"
      End
      Begin PaneConfiguration = 12
         NumPanes = 1
         Configuration = "(H (1) )"
      End
      Begin PaneConfiguration = 13
         NumPanes = 1
         Configuration = "(V (4))"
      End
      Begin PaneConfiguration = 14
         NumPanes = 1
         Configuration = "(V (2))"
      End
      ActivePaneConfig = 0
   End
   Begin DiagramPane = 
      Begin Origin = 
         Top = -288
         Left = -419
      End
      Begin Tables = 
         Begin Table = "General Log"
            Begin Extent = 
               Top = 6
               Left = 457
               Bottom = 135
               Right = 627
            End
            DisplayFlags = 280
            TopColumn = 2
         End
         Begin Table = "Log Type Login"
            Begin Extent = 
               Top = 6
               Left = 665
               Bottom = 101
               Right = 835
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "Log Type Window Name"
            Begin Extent = 
               Top = 6
               Left = 873
               Bottom = 135
               Right = 1047
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "Log Type View Visibility Changed"
            Begin Extent = 
               Top = 6
               Left = 1085
               Bottom = 101
               Right = 1255
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "Log Type Display Layout Changed"
            Begin Extent = 
               Top = 102
               Left = 665
               Bottom = 231
               Right = 858
            End
            DisplayFlags = 280
            TopColumn = 3
         End
         Begin Table = "Log Type Pane"
            Begin Extent = 
               Top = 102
               Left = 1085
               Bottom = 231
               Right = 1255
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "Log Type Incident"
            Begin Extent = 
               Top = 138
               Left = 457
        ' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'All Fields'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPane2', @value=N'       Bottom = 267
               Right = 630
            End
            DisplayFlags = 280
            TopColumn = 5
         End
         Begin Table = "Log Type Incident Transfer"
            Begin Extent = 
               Top = 138
               Left = 896
               Bottom = 267
               Right = 1068
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "Log Type Moved"
            Begin Extent = 
               Top = 234
               Left = 668
               Bottom = 329
               Right = 838
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "Log Type Video Stream Status"
            Begin Extent = 
               Top = 234
               Left = 1106
               Bottom = 346
               Right = 1276
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "Log Type Preset"
            Begin Extent = 
               Top = 270
               Left = 457
               Bottom = 365
               Right = 627
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "Log Type Snapshot"
            Begin Extent = 
               Top = 270
               Left = 876
               Bottom = 365
               Right = 1068
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "Log Type Recorded Video"
            Begin Extent = 
               Top = 330
               Left = 665
               Bottom = 442
               Right = 838
            End
            DisplayFlags = 280
            TopColumn = 0
         End
      End
   End
   Begin SQLPane = 
   End
   Begin DataPane = 
      Begin ParameterDefaults = ""
      End
      Begin ColumnWidths = 39
         Width = 284
         Width = 2730
         Width = 1485
         Width = 3750
         Width = 1500
         Width = 1500
         Width = 2190
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 2070
         Width = 1500
      End
   End
   Begin CriteriaPane = 
      Begin ColumnWidths = 11
         Column = 1440
         Alias = 900
         Table = 1170
         Output = 720
         Append = 1400
         NewValue = 1170
         SortType = 1350
         SortOrder = 1410
         GroupBy = 1350
         Filter = 1350
         Or = 1350
         Or = 1350
         Or = 1350
      End
   End
End
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'All Fields'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=2 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'All Fields'
GO

