USE [master]
GO
/****** Object:  Database [Storehouse]    Script Date: 09/11/2016 05:26:55 ******/
CREATE DATABASE [Storehouse] ON  PRIMARY 
( NAME = N'Storehouse', FILENAME = N'E:\MSSQL_Databases\Storehouse.mdf' , SIZE = 2048KB , MAXSIZE = UNLIMITED, FILEGROWTH = 1024KB )
 LOG ON 
( NAME = N'Storehouse_log', FILENAME = N'E:\MSSQL_Databases\Storehouse_log.ldf' , SIZE = 1024KB , MAXSIZE = 2048GB , FILEGROWTH = 10%)
GO
EXEC dbo.sp_dbcmptlevel @dbname=N'Storehouse', @new_cmptlevel=90
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [Storehouse].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [Storehouse] SET ANSI_NULL_DEFAULT OFF
GO
ALTER DATABASE [Storehouse] SET ANSI_NULLS OFF
GO
ALTER DATABASE [Storehouse] SET ANSI_PADDING OFF
GO
ALTER DATABASE [Storehouse] SET ANSI_WARNINGS OFF
GO
ALTER DATABASE [Storehouse] SET ARITHABORT OFF
GO
ALTER DATABASE [Storehouse] SET AUTO_CLOSE OFF
GO
ALTER DATABASE [Storehouse] SET AUTO_CREATE_STATISTICS ON
GO
ALTER DATABASE [Storehouse] SET AUTO_SHRINK OFF
GO
ALTER DATABASE [Storehouse] SET AUTO_UPDATE_STATISTICS ON
GO
ALTER DATABASE [Storehouse] SET CURSOR_CLOSE_ON_COMMIT OFF
GO
ALTER DATABASE [Storehouse] SET CURSOR_DEFAULT  GLOBAL
GO
ALTER DATABASE [Storehouse] SET CONCAT_NULL_YIELDS_NULL OFF
GO
ALTER DATABASE [Storehouse] SET NUMERIC_ROUNDABORT OFF
GO
ALTER DATABASE [Storehouse] SET QUOTED_IDENTIFIER OFF
GO
ALTER DATABASE [Storehouse] SET RECURSIVE_TRIGGERS OFF
GO
ALTER DATABASE [Storehouse] SET  DISABLE_BROKER
GO
ALTER DATABASE [Storehouse] SET AUTO_UPDATE_STATISTICS_ASYNC OFF
GO
ALTER DATABASE [Storehouse] SET DATE_CORRELATION_OPTIMIZATION OFF
GO
ALTER DATABASE [Storehouse] SET TRUSTWORTHY OFF
GO
ALTER DATABASE [Storehouse] SET ALLOW_SNAPSHOT_ISOLATION OFF
GO
ALTER DATABASE [Storehouse] SET PARAMETERIZATION SIMPLE
GO
ALTER DATABASE [Storehouse] SET READ_COMMITTED_SNAPSHOT OFF
GO
ALTER DATABASE [Storehouse] SET  READ_WRITE
GO
ALTER DATABASE [Storehouse] SET RECOVERY SIMPLE
GO
ALTER DATABASE [Storehouse] SET  MULTI_USER
GO
ALTER DATABASE [Storehouse] SET PAGE_VERIFY CHECKSUM
GO
ALTER DATABASE [Storehouse] SET DB_CHAINING OFF
GO
ALTER DATABASE [Storehouse] SET COMPATIBILITY_LEVEL = 160;
GO


USE [Storehouse]
GO
/****** Object:  Table [dbo].[AccountReceivable]    Script Date: 09/11/2016 05:26:57 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[AccountReceivable](
	[PK_AccountReceivableID] [int] NOT NULL,
	[TransactionDate] [datetime] NOT NULL,
	[Description] [varchar](max) NOT NULL,
	[Debit] [numeric](18, 0) NOT NULL,
	[Credit] [numeric](18, 0) NOT NULL,
	[Balance] [numeric](18, 0) NOT NULL,
	[FK_RefTradeDocCode] [int] NOT NULL,
 CONSTRAINT [PK_AccountReceivable] PRIMARY KEY CLUSTERED 
(
	[PK_AccountReceivableID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING OFF
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Credit Sale Doc Code' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'AccountReceivable', @level2type=N'COLUMN',@level2name=N'FK_RefTradeDocCode'
GO
/****** Object:  Table [dbo].[AccountPayable]    Script Date: 09/11/2016 05:26:57 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[AccountPayable](
	[PK_AccountPayableID] [int] NOT NULL,
	[TransactionDate] [datetime] NOT NULL,
	[Description] [varchar](max) NOT NULL,
	[Debit] [numeric](18, 0) NOT NULL,
	[Credit] [numeric](18, 0) NOT NULL,
	[Balance] [numeric](18, 0) NOT NULL,
	[FK_RefTradeDocCode] [int] NOT NULL,
 CONSTRAINT [PK_AccountPayable] PRIMARY KEY CLUSTERED 
(
	[PK_AccountPayableID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING OFF
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'GRN/PR/PS Code' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'AccountPayable', @level2type=N'COLUMN',@level2name=N'FK_RefTradeDocCode'
GO
/****** Object:  Table [dbo].[Product]    Script Date: 09/11/2016 05:26:57 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[Product](
	[PK_ProductID] [int] NOT NULL,
	[Code] [varchar](10) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[CreditSellMargin] [numeric](18, 0) NOT NULL,
	[CashSellMargin] [numeric](18, 0) NOT NULL,
	[IsActive] [bit] NOT NULL,
 CONSTRAINT [PK_Product] PRIMARY KEY CLUSTERED 
(
	[PK_ProductID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING OFF
GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Product] ON [dbo].[Product] 
(
	[Code] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Supplier]    Script Date: 09/11/2016 05:26:57 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[Supplier](
	[PK_SupplierID] [int] NOT NULL,
	[Code] [varchar](10) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Address] [varchar](200) NULL,
	[Contact] [numeric](18, 0) NULL,
	[Description] [varchar](max) NULL,
	[Email] [varchar](50) NULL,
	[Weblink] [varchar](50) NULL,
	[IsActive] [bit] NOT NULL,
 CONSTRAINT [PK_Supplier] PRIMARY KEY CLUSTERED 
(
	[PK_SupplierID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING OFF
GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Supplier] ON [dbo].[Supplier] 
(
	[Code] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Enumeration]    Script Date: 09/11/2016 05:26:57 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[Enumeration](
	[PK_EnumerationID] [int] NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Description] [varchar](200) NULL,
 CONSTRAINT [PK_Enumeration] PRIMARY KEY CLUSTERED 
(
	[PK_EnumerationID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING OFF
GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Enumeration] ON [dbo].[Enumeration] 
(
	[Name] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SysUser]    Script Date: 09/11/2016 05:26:57 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[SysUser](
	[PK_SysUserID] [int] NOT NULL,
	[LoginID] [varchar](10) NOT NULL,
	[Password] [varchar](50) NOT NULL,
	[Name] [varchar](50) NOT NULL,
 CONSTRAINT [PK_SysUser] PRIMARY KEY CLUSTERED 
(
	[PK_SysUserID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING OFF
GO
/****** Object:  Table [dbo].[BuyingLot]    Script Date: 09/11/2016 05:26:57 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[BuyingLot](
	[PK_BuyingLotID] [int] NOT NULL,
	[LotNumber] [varchar](10) NOT NULL,
	[FK_VendorOrderID] [int] NOT NULL,
	[FK_RefTradeDocCode] [int] NOT NULL,
 CONSTRAINT [PK_BuyingLot] PRIMARY KEY CLUSTERED 
(
	[PK_BuyingLotID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING OFF
GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_BuyingLot] ON [dbo].[BuyingLot] 
(
	[LotNumber] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'GRN Code / PR Code' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'BuyingLot', @level2type=N'COLUMN',@level2name=N'FK_RefTradeDocCode'
GO
/****** Object:  Table [dbo].[SellingLot]    Script Date: 09/11/2016 05:26:57 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[SellingLot](
	[PK_SellingLotID] [int] NOT NULL,
	[LotNumber] [varchar](10) NULL,
	[FK_CustomerOrderID] [int] NULL,
	[FK_RefTradeDocCode] [int] NULL,
 CONSTRAINT [PK_SellingLot] PRIMARY KEY CLUSTERED 
(
	[PK_SellingLotID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING OFF
GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_SellingLot] ON [dbo].[SellingLot] 
(
	[LotNumber] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GeneralLedgerAccount]    Script Date: 09/11/2016 05:26:57 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[GeneralLedgerAccount](
	[PK_GLAccountID] [int] NOT NULL,
	[TransactionDate] [datetime] NOT NULL,
	[Description] [varchar](max) NOT NULL,
	[Debit] [numeric](18, 0) NOT NULL,
	[Credit] [numeric](18, 0) NOT NULL,
	[Balance] [numeric](18, 0) NOT NULL,
	[FK_RefTradeDocCode] [int] NOT NULL,
 CONSTRAINT [PK_GeneralLedgerAccount] PRIMARY KEY CLUSTERED 
(
	[PK_GLAccountID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING OFF
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Payment Slip / Customer Invoice Code' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GeneralLedgerAccount', @level2type=N'COLUMN',@level2name=N'FK_RefTradeDocCode'
GO
/****** Object:  UserDefinedFunction [dbo].[GetRevisedPriceCount]    Script Date: 09/11/2016 05:26:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[GetRevisedPriceCount]()
RETURNS int  
AS   
BEGIN  
   DECLARE @retval int  
   
   SELECT @retval = COUNT(1) FROM RevisedPrice
      
   RETURN @retval  
END;
GO
/****** Object:  Table [dbo].[MessageTemplate]    Script Date: 09/11/2016 05:26:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[MessageTemplate](
	[PK_MessageTemplateID] [int] NOT NULL,
	[Code] [varchar](10) NOT NULL,
	[MessageText] [varchar](max) NOT NULL,
 CONSTRAINT [PK_MessageTemplate] PRIMARY KEY CLUSTERED 
(
	[PK_MessageTemplateID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING OFF
GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_MessageTemplate] ON [dbo].[MessageTemplate] 
(
	[Code] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[VendorOrderDetail]    Script Date: 09/11/2016 05:26:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[VendorOrderDetail](
	[FK_VendorOrderID] [int] NOT NULL,
	[FK_ProductID] [int] NOT NULL,
	[Quantity] [numeric](18, 0) NOT NULL,
 CONSTRAINT [PK_VendorOrderDetail] PRIMARY KEY CLUSTERED 
(
	[FK_VendorOrderID] ASC,
	[FK_ProductID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Inventory]    Script Date: 09/11/2016 05:26:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Inventory](
	[PK_InventoryID] [int] NOT NULL,
	[FK_ProductID] [int] NOT NULL,
	[Quantity] [numeric](18, 0) NOT NULL,
	[FK_SellingLotID] [int] NULL,
	[FK_BuyingLotID] [int] NULL,
 CONSTRAINT [PK_Inventory] PRIMARY KEY CLUSTERED 
(
	[PK_InventoryID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GoodsReceiptNoteDetail]    Script Date: 09/11/2016 05:26:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GoodsReceiptNoteDetail](
	[FK_GoodsReceiptNoteID] [int] NOT NULL,
	[FK_ProductID] [int] NOT NULL,
	[Price] [numeric](18, 0) NOT NULL,
 CONSTRAINT [PK_GoodsReceiptNoteDetail_1] PRIMARY KEY CLUSTERED 
(
	[FK_GoodsReceiptNoteID] ASC,
	[FK_ProductID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[VendorInvoiceDetail]    Script Date: 09/11/2016 05:26:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[VendorInvoiceDetail](
	[FK_VendorInvoice] [int] NOT NULL,
	[FK_ProductID] [int] NOT NULL,
	[Price] [numeric](18, 0) NOT NULL,
 CONSTRAINT [PK_VendorInvoiceDetail] PRIMARY KEY CLUSTERED 
(
	[FK_VendorInvoice] ASC,
	[FK_ProductID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[RevisedPrice]    Script Date: 09/11/2016 05:26:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RevisedPrice](
	[PK_RevisedPriceID] [int] NOT NULL,
	[FK_ProductID] [int] NOT NULL,
	[AvgCashSellPrice] [numeric](18, 0) NOT NULL,
	[AvgCreditSellPrice] [numeric](18, 0) NOT NULL,
	[RevisedDate] [datetime] NOT NULL,
	[IsActive] [bit] NOT NULL,
 CONSTRAINT [PK_RevisedPrice] PRIMARY KEY CLUSTERED 
(
	[PK_RevisedPriceID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PurchaseReturnDetail]    Script Date: 09/11/2016 05:26:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PurchaseReturnDetail](
	[FK_PurchaseReturnID] [int] NOT NULL,
	[FK_ProductID] [int] NOT NULL,
	[Price] [numeric](18, 0) NOT NULL,
 CONSTRAINT [PK_PurchaseReturnDetail] PRIMARY KEY CLUSTERED 
(
	[FK_PurchaseReturnID] ASC,
	[FK_ProductID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[VendorOrder]    Script Date: 09/11/2016 05:26:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[VendorOrder](
	[PK_VendorOrderID] [int] NOT NULL,
	[Code] [varchar](10) NOT NULL,
	[IssueDate] [datetime] NOT NULL,
	[FK_IssueBy] [int] NOT NULL,
	[FK_MessageTemplateID] [int] NULL,
	[MessageText] [varchar](max) NULL,
	[FK_SupplierID] [int] NOT NULL,
	[EnmDocStatus] [int] NOT NULL,
 CONSTRAINT [PK_VendorOrder] PRIMARY KEY CLUSTERED 
(
	[PK_VendorOrderID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING OFF
GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_VendorOrder] ON [dbo].[VendorOrder] 
(
	[Code] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[VendorInvoice]    Script Date: 09/11/2016 05:26:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[VendorInvoice](
	[PK_VendorInvoice] [int] NOT NULL,
	[Code] [varchar](10) NOT NULL,
	[ReceivedDate] [datetime] NOT NULL,
	[FK_ReceivedBy] [int] NOT NULL,
	[FK_SupplierID] [int] NOT NULL,
	[FK_VendorOrderID] [int] NOT NULL,
	[Amount] [numeric](18, 0) NOT NULL,
	[EnmDocStatus] [int] NOT NULL,
 CONSTRAINT [PK_VendorInvoice] PRIMARY KEY CLUSTERED 
(
	[PK_VendorInvoice] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING OFF
GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_VendorInvoice] ON [dbo].[VendorInvoice] 
(
	[Code] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PurchaseReturn]    Script Date: 09/11/2016 05:26:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[PurchaseReturn](
	[PK_PurchaseReturnID] [int] NOT NULL,
	[Code] [varchar](10) NOT NULL,
	[FK_GoodsReceiptNoteID] [int] NOT NULL,
	[FK_VendorOrderID] [int] NOT NULL,
	[Amount] [numeric](18, 0) NOT NULL,
	[IssuedDate] [datetime] NOT NULL,
	[FK_IssuedBy] [int] NOT NULL,
	[EnmDocStatus] [int] NOT NULL,
	[MessageText] [varchar](max) NULL,
	[FK_MessageTemplateID] [int] NULL,
 CONSTRAINT [PK_PurchaseReturn] PRIMARY KEY CLUSTERED 
(
	[PK_PurchaseReturnID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING OFF
GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_PurchaseReturn] ON [dbo].[PurchaseReturn] 
(
	[Code] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GoodsReceiptNote]    Script Date: 09/11/2016 05:26:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[GoodsReceiptNote](
	[PK_GoodsReceiptNoteID] [int] NOT NULL,
	[Code] [varchar](10) NOT NULL,
	[FK_BuyingLotID] [int] NOT NULL,
	[Amount] [numeric](18, 0) NOT NULL,
	[IssuedDate] [datetime] NOT NULL,
	[FK_IssuedBy] [int] NOT NULL,
	[EnmDocStatus] [int] NOT NULL,
	[FK_VendorOrderID] [int] NOT NULL,
	[MessageText] [varchar](max) NULL,
	[FK_MessageTemplateID] [int] NULL,
 CONSTRAINT [PK_GoodsReceiptNote] PRIMARY KEY CLUSTERED 
(
	[PK_GoodsReceiptNoteID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING OFF
GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_GoodsReceiptNote] ON [dbo].[GoodsReceiptNote] 
(
	[Code] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[EnumerationValue]    Script Date: 09/11/2016 05:26:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[EnumerationValue](
	[PK_EnumerationValueID] [int] NOT NULL,
	[Value] [varchar](50) NULL,
	[FK_EnumerationID] [int] NOT NULL,
 CONSTRAINT [PK_EnumerationValue] PRIMARY KEY CLUSTERED 
(
	[PK_EnumerationValueID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING OFF
GO
/****** Object:  Table [dbo].[ProductPricing]    Script Date: 09/11/2016 05:26:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ProductPricing](
	[PK_ProductPricingID] [int] NOT NULL,
	[FK_BuyingLotID] [int] NOT NULL,
	[CashSellPrice] [numeric](18, 0) NOT NULL,
	[CreditSellPrice] [numeric](18, 0) NOT NULL,
	[IsRevised] [bit] NOT NULL,
 CONSTRAINT [PK_ProductPricing] PRIMARY KEY CLUSTERED 
(
	[PK_ProductPricingID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Check [CK_Inventory]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[Inventory]  WITH CHECK ADD  CONSTRAINT [CK_Inventory] CHECK  (([FK_SellingLotID] IS NULL AND [FK_BuyingLotID] IS NOT NULL OR [FK_SellingLotID] IS NOT NULL AND [FK_BuyingLotID] IS NULL))
GO
ALTER TABLE [dbo].[Inventory] CHECK CONSTRAINT [CK_Inventory]
GO
/****** Object:  ForeignKey [FK_SellingLot_SellingLot]    Script Date: 09/11/2016 05:26:57 ******/
ALTER TABLE [dbo].[SellingLot]  WITH CHECK ADD  CONSTRAINT [FK_SellingLot_SellingLot] FOREIGN KEY([PK_SellingLotID])
REFERENCES [dbo].[SellingLot] ([PK_SellingLotID])
GO
ALTER TABLE [dbo].[SellingLot] CHECK CONSTRAINT [FK_SellingLot_SellingLot]
GO
/****** Object:  ForeignKey [FK_VendorOrderDetail_Product]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[VendorOrderDetail]  WITH CHECK ADD  CONSTRAINT [FK_VendorOrderDetail_Product] FOREIGN KEY([FK_ProductID])
REFERENCES [dbo].[Product] ([PK_ProductID])
GO
ALTER TABLE [dbo].[VendorOrderDetail] CHECK CONSTRAINT [FK_VendorOrderDetail_Product]
GO
/****** Object:  ForeignKey [FK_VendorOrderDetail_VendorOrderDetail]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[VendorOrderDetail]  WITH CHECK ADD  CONSTRAINT [FK_VendorOrderDetail_VendorOrderDetail] FOREIGN KEY([FK_VendorOrderID])
REFERENCES [dbo].[VendorOrder] ([PK_VendorOrderID])
GO
ALTER TABLE [dbo].[VendorOrderDetail] CHECK CONSTRAINT [FK_VendorOrderDetail_VendorOrderDetail]
GO
/****** Object:  ForeignKey [FK_Inventory_BuyingLot]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[Inventory]  WITH CHECK ADD  CONSTRAINT [FK_Inventory_BuyingLot] FOREIGN KEY([FK_BuyingLotID])
REFERENCES [dbo].[BuyingLot] ([PK_BuyingLotID])
GO
ALTER TABLE [dbo].[Inventory] CHECK CONSTRAINT [FK_Inventory_BuyingLot]
GO
/****** Object:  ForeignKey [FK_Inventory_Product]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[Inventory]  WITH CHECK ADD  CONSTRAINT [FK_Inventory_Product] FOREIGN KEY([FK_ProductID])
REFERENCES [dbo].[Product] ([PK_ProductID])
GO
ALTER TABLE [dbo].[Inventory] CHECK CONSTRAINT [FK_Inventory_Product]
GO
/****** Object:  ForeignKey [FK_GoodsReceiptNoteDetail_GoodsReceiptNote]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[GoodsReceiptNoteDetail]  WITH CHECK ADD  CONSTRAINT [FK_GoodsReceiptNoteDetail_GoodsReceiptNote] FOREIGN KEY([FK_GoodsReceiptNoteID])
REFERENCES [dbo].[GoodsReceiptNote] ([PK_GoodsReceiptNoteID])
GO
ALTER TABLE [dbo].[GoodsReceiptNoteDetail] CHECK CONSTRAINT [FK_GoodsReceiptNoteDetail_GoodsReceiptNote]
GO
/****** Object:  ForeignKey [FK_GoodsReceiptNoteDetail_Product]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[GoodsReceiptNoteDetail]  WITH CHECK ADD  CONSTRAINT [FK_GoodsReceiptNoteDetail_Product] FOREIGN KEY([FK_ProductID])
REFERENCES [dbo].[Product] ([PK_ProductID])
GO
ALTER TABLE [dbo].[GoodsReceiptNoteDetail] CHECK CONSTRAINT [FK_GoodsReceiptNoteDetail_Product]
GO
/****** Object:  ForeignKey [FK_VendorInvoiceDetail_Product]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[VendorInvoiceDetail]  WITH CHECK ADD  CONSTRAINT [FK_VendorInvoiceDetail_Product] FOREIGN KEY([FK_ProductID])
REFERENCES [dbo].[Product] ([PK_ProductID])
GO
ALTER TABLE [dbo].[VendorInvoiceDetail] CHECK CONSTRAINT [FK_VendorInvoiceDetail_Product]
GO
/****** Object:  ForeignKey [FK_VendorInvoiceDetail_VendorInvoice]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[VendorInvoiceDetail]  WITH CHECK ADD  CONSTRAINT [FK_VendorInvoiceDetail_VendorInvoice] FOREIGN KEY([FK_VendorInvoice])
REFERENCES [dbo].[VendorInvoice] ([PK_VendorInvoice])
GO
ALTER TABLE [dbo].[VendorInvoiceDetail] CHECK CONSTRAINT [FK_VendorInvoiceDetail_VendorInvoice]
GO
/****** Object:  ForeignKey [FK_RevisedPrice_Product]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[RevisedPrice]  WITH CHECK ADD  CONSTRAINT [FK_RevisedPrice_Product] FOREIGN KEY([FK_ProductID])
REFERENCES [dbo].[Product] ([PK_ProductID])
GO
ALTER TABLE [dbo].[RevisedPrice] CHECK CONSTRAINT [FK_RevisedPrice_Product]
GO
/****** Object:  ForeignKey [FK_PurchaseReturnDetail_Product]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[PurchaseReturnDetail]  WITH CHECK ADD  CONSTRAINT [FK_PurchaseReturnDetail_Product] FOREIGN KEY([FK_ProductID])
REFERENCES [dbo].[Product] ([PK_ProductID])
GO
ALTER TABLE [dbo].[PurchaseReturnDetail] CHECK CONSTRAINT [FK_PurchaseReturnDetail_Product]
GO
/****** Object:  ForeignKey [FK_PurchaseReturnDetail_PurchaseReturn]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[PurchaseReturnDetail]  WITH CHECK ADD  CONSTRAINT [FK_PurchaseReturnDetail_PurchaseReturn] FOREIGN KEY([FK_PurchaseReturnID])
REFERENCES [dbo].[PurchaseReturn] ([PK_PurchaseReturnID])
GO
ALTER TABLE [dbo].[PurchaseReturnDetail] CHECK CONSTRAINT [FK_PurchaseReturnDetail_PurchaseReturn]
GO
/****** Object:  ForeignKey [FK_VendorOrder_EnumerationValue]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[VendorOrder]  WITH CHECK ADD  CONSTRAINT [FK_VendorOrder_EnumerationValue] FOREIGN KEY([EnmDocStatus])
REFERENCES [dbo].[EnumerationValue] ([PK_EnumerationValueID])
GO
ALTER TABLE [dbo].[VendorOrder] CHECK CONSTRAINT [FK_VendorOrder_EnumerationValue]
GO
/****** Object:  ForeignKey [FK_VendorOrder_MessageTemplate]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[VendorOrder]  WITH CHECK ADD  CONSTRAINT [FK_VendorOrder_MessageTemplate] FOREIGN KEY([FK_MessageTemplateID])
REFERENCES [dbo].[MessageTemplate] ([PK_MessageTemplateID])
GO
ALTER TABLE [dbo].[VendorOrder] CHECK CONSTRAINT [FK_VendorOrder_MessageTemplate]
GO
/****** Object:  ForeignKey [FK_VendorOrder_Supplier]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[VendorOrder]  WITH CHECK ADD  CONSTRAINT [FK_VendorOrder_Supplier] FOREIGN KEY([FK_SupplierID])
REFERENCES [dbo].[Supplier] ([PK_SupplierID])
GO
ALTER TABLE [dbo].[VendorOrder] CHECK CONSTRAINT [FK_VendorOrder_Supplier]
GO
/****** Object:  ForeignKey [FK_VendorOrder_SysUser]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[VendorOrder]  WITH CHECK ADD  CONSTRAINT [FK_VendorOrder_SysUser] FOREIGN KEY([FK_IssueBy])
REFERENCES [dbo].[SysUser] ([PK_SysUserID])
GO
ALTER TABLE [dbo].[VendorOrder] CHECK CONSTRAINT [FK_VendorOrder_SysUser]
GO
/****** Object:  ForeignKey [FK_VendorInvoice_EnumerationValue]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[VendorInvoice]  WITH CHECK ADD  CONSTRAINT [FK_VendorInvoice_EnumerationValue] FOREIGN KEY([EnmDocStatus])
REFERENCES [dbo].[EnumerationValue] ([PK_EnumerationValueID])
GO
ALTER TABLE [dbo].[VendorInvoice] CHECK CONSTRAINT [FK_VendorInvoice_EnumerationValue]
GO
/****** Object:  ForeignKey [FK_VendorInvoice_Supplier]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[VendorInvoice]  WITH CHECK ADD  CONSTRAINT [FK_VendorInvoice_Supplier] FOREIGN KEY([FK_SupplierID])
REFERENCES [dbo].[Supplier] ([PK_SupplierID])
GO
ALTER TABLE [dbo].[VendorInvoice] CHECK CONSTRAINT [FK_VendorInvoice_Supplier]
GO
/****** Object:  ForeignKey [FK_VendorInvoice_SysUser]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[VendorInvoice]  WITH CHECK ADD  CONSTRAINT [FK_VendorInvoice_SysUser] FOREIGN KEY([FK_ReceivedBy])
REFERENCES [dbo].[SysUser] ([PK_SysUserID])
GO
ALTER TABLE [dbo].[VendorInvoice] CHECK CONSTRAINT [FK_VendorInvoice_SysUser]
GO
/****** Object:  ForeignKey [FK_VendorInvoice_VendorOrder]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[VendorInvoice]  WITH CHECK ADD  CONSTRAINT [FK_VendorInvoice_VendorOrder] FOREIGN KEY([FK_VendorOrderID])
REFERENCES [dbo].[VendorOrder] ([PK_VendorOrderID])
GO
ALTER TABLE [dbo].[VendorInvoice] CHECK CONSTRAINT [FK_VendorInvoice_VendorOrder]
GO
/****** Object:  ForeignKey [FK_PurchaseReturn_EnumerationValue]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[PurchaseReturn]  WITH CHECK ADD  CONSTRAINT [FK_PurchaseReturn_EnumerationValue] FOREIGN KEY([EnmDocStatus])
REFERENCES [dbo].[EnumerationValue] ([PK_EnumerationValueID])
GO
ALTER TABLE [dbo].[PurchaseReturn] CHECK CONSTRAINT [FK_PurchaseReturn_EnumerationValue]
GO
/****** Object:  ForeignKey [FK_PurchaseReturn_GoodsReceiptNote]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[PurchaseReturn]  WITH CHECK ADD  CONSTRAINT [FK_PurchaseReturn_GoodsReceiptNote] FOREIGN KEY([FK_GoodsReceiptNoteID])
REFERENCES [dbo].[GoodsReceiptNote] ([PK_GoodsReceiptNoteID])
GO
ALTER TABLE [dbo].[PurchaseReturn] CHECK CONSTRAINT [FK_PurchaseReturn_GoodsReceiptNote]
GO
/****** Object:  ForeignKey [FK_PurchaseReturn_MessageTemplate]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[PurchaseReturn]  WITH CHECK ADD  CONSTRAINT [FK_PurchaseReturn_MessageTemplate] FOREIGN KEY([FK_MessageTemplateID])
REFERENCES [dbo].[MessageTemplate] ([PK_MessageTemplateID])
GO
ALTER TABLE [dbo].[PurchaseReturn] CHECK CONSTRAINT [FK_PurchaseReturn_MessageTemplate]
GO
/****** Object:  ForeignKey [FK_PurchaseReturn_SysUser]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[PurchaseReturn]  WITH CHECK ADD  CONSTRAINT [FK_PurchaseReturn_SysUser] FOREIGN KEY([FK_IssuedBy])
REFERENCES [dbo].[SysUser] ([PK_SysUserID])
GO
ALTER TABLE [dbo].[PurchaseReturn] CHECK CONSTRAINT [FK_PurchaseReturn_SysUser]
GO
/****** Object:  ForeignKey [FK_PurchaseReturn_VendorOrder]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[PurchaseReturn]  WITH CHECK ADD  CONSTRAINT [FK_PurchaseReturn_VendorOrder] FOREIGN KEY([FK_VendorOrderID])
REFERENCES [dbo].[VendorOrder] ([PK_VendorOrderID])
GO
ALTER TABLE [dbo].[PurchaseReturn] CHECK CONSTRAINT [FK_PurchaseReturn_VendorOrder]
GO
/****** Object:  ForeignKey [FK_GoodsReceiptNote_BuyingLot]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[GoodsReceiptNote]  WITH CHECK ADD  CONSTRAINT [FK_GoodsReceiptNote_BuyingLot] FOREIGN KEY([FK_BuyingLotID])
REFERENCES [dbo].[BuyingLot] ([PK_BuyingLotID])
GO
ALTER TABLE [dbo].[GoodsReceiptNote] CHECK CONSTRAINT [FK_GoodsReceiptNote_BuyingLot]
GO
/****** Object:  ForeignKey [FK_GoodsReceiptNote_EnumerationValue]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[GoodsReceiptNote]  WITH CHECK ADD  CONSTRAINT [FK_GoodsReceiptNote_EnumerationValue] FOREIGN KEY([EnmDocStatus])
REFERENCES [dbo].[EnumerationValue] ([PK_EnumerationValueID])
GO
ALTER TABLE [dbo].[GoodsReceiptNote] CHECK CONSTRAINT [FK_GoodsReceiptNote_EnumerationValue]
GO
/****** Object:  ForeignKey [FK_GoodsReceiptNote_MessageTemplate]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[GoodsReceiptNote]  WITH CHECK ADD  CONSTRAINT [FK_GoodsReceiptNote_MessageTemplate] FOREIGN KEY([FK_MessageTemplateID])
REFERENCES [dbo].[MessageTemplate] ([PK_MessageTemplateID])
GO
ALTER TABLE [dbo].[GoodsReceiptNote] CHECK CONSTRAINT [FK_GoodsReceiptNote_MessageTemplate]
GO
/****** Object:  ForeignKey [FK_GoodsReceiptNote_SysUser]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[GoodsReceiptNote]  WITH CHECK ADD  CONSTRAINT [FK_GoodsReceiptNote_SysUser] FOREIGN KEY([FK_IssuedBy])
REFERENCES [dbo].[SysUser] ([PK_SysUserID])
GO
ALTER TABLE [dbo].[GoodsReceiptNote] CHECK CONSTRAINT [FK_GoodsReceiptNote_SysUser]
GO
/****** Object:  ForeignKey [FK_GoodsReceiptNote_VendorOrder]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[GoodsReceiptNote]  WITH CHECK ADD  CONSTRAINT [FK_GoodsReceiptNote_VendorOrder] FOREIGN KEY([FK_VendorOrderID])
REFERENCES [dbo].[VendorOrder] ([PK_VendorOrderID])
GO
ALTER TABLE [dbo].[GoodsReceiptNote] CHECK CONSTRAINT [FK_GoodsReceiptNote_VendorOrder]
GO
/****** Object:  ForeignKey [FK_EnumerationValue_Enumeration]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[EnumerationValue]  WITH CHECK ADD  CONSTRAINT [FK_EnumerationValue_Enumeration] FOREIGN KEY([FK_EnumerationID])
REFERENCES [dbo].[Enumeration] ([PK_EnumerationID])
GO
ALTER TABLE [dbo].[EnumerationValue] CHECK CONSTRAINT [FK_EnumerationValue_Enumeration]
GO
/****** Object:  ForeignKey [FK_ProductPricing_BuyingLot]    Script Date: 09/11/2016 05:26:59 ******/
ALTER TABLE [dbo].[ProductPricing]  WITH CHECK ADD  CONSTRAINT [FK_ProductPricing_BuyingLot] FOREIGN KEY([FK_BuyingLotID])
REFERENCES [dbo].[BuyingLot] ([PK_BuyingLotID])
GO
ALTER TABLE [dbo].[ProductPricing] CHECK CONSTRAINT [FK_ProductPricing_BuyingLot]
GO
