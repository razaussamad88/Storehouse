USE [Storehouse]
GO
/****** Object:  StoredProcedure [dbo].[usp_GET_NextSequence]    Script Date: 09/12/2016 03:54:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[MetaCounter]
(
    [PK_MetaCounterID] INT IDENTITY(1,1) NOT NULL,
    [Name]             VARCHAR(100) NOT NULL,
    [CurrentValue]     VARCHAR(50) NULL,
    [NextValue]        VARCHAR(50) NULL,

    CONSTRAINT [PK_MetaCounter]
        PRIMARY KEY CLUSTERED ([PK_MetaCounterID] ASC),

    CONSTRAINT [UK_MetaCounter_Name]
        UNIQUE ([Name])
);
GO

/*
CREATE TABLE META_COUNTER
  (
    Counter_Name VARCHAR(100) NOT NULL,
    Start_Value  NUMERIC(19, 0) DEFAULT((1)) NULL,
    MAX_VALUE    NUMERIC(19, 0) DEFAULT((999999999)) NULL,
    PREFIX_VALUE VARCHAR(30) NULL,
    Increment_By VARCHAR(30) NOT NULL,
    IS_CYCLIC    NUMERIC(1, 0) DEFAULT((0)) NOT NULL,
    IMPL_CLASS   VARCHAR(100) NULL,
    FORMAT_EXP   VARCHAR(1024) NULL,
    RESET_TYPE   VARCHAR(30) NULL,
    Created_On   DATE DEFAULT getdate() NOT NULL,
    CREATED_BY   VARCHAR(50) NOT NULL,
    Updated_On   DATE DEFAULT getdate() NOT NULL,
    UPDATED_BY   VARCHAR(50) NOT NULL,
    CONSTRAINT Pk_META_COUNTER PRIMARY KEY(COUNTER_NAME)
  ) ;

CREATE TABLE COUNTER_VALUE
  (
    COUNTER_NAME VARCHAR(100) NOT NULL,
    Unique_Id    VARCHAR(30) NOT NULL,
    Next_Value   NUMERIC(20, 0) DEFAULT(0) NOT NULL,
    Created_On   DATE DEFAULT getdate() NOT NULL,
    CREATED_BY   VARCHAR(50) NOT NULL,
    Updated_On   DATE DEFAULT getdate() NOT NULL,
    UPDATED_BY   VARCHAR(50) NOT NULL,
    CONSTRAINT Pk_Counter_Value PRIMARY KEY(Counter_Name, Unique_Id),
    CONSTRAINT RefMETA_COUNTER1215 FOREIGN KEY(COUNTER_NAME) REFERENCES META_COUNTER(COUNTER_NAME)
  ) ;
*/





USE [Storehouse]
GO

/****** Object:  Table [dbo].[GoodsReceivedPaymentSlip]    Script Date: 19-Dec-26 2:46:45 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[GoodsReceivedPaymentSlip](
	[PK_GoodsReceivedPaymentSlipID] [int] IDENTITY(1,1) NOT NULL,
	[Code] [varchar](10) NOT NULL,
	[FK_GoodsReceiptNoteID] [int] NOT NULL,
	[FK_IssuedBy] [int] NULL,
	[IssuedDate] [datetime] NULL,
	[ReceivedAmount] [numeric](18, 0) NOT NULL,
	[EnmDocStatus] [int] NOT NULL,
	[MessageText] [varchar](max) NULL,
	[UpdatedOn] [datetime] NOT NULL,
	[UpdatedBy] [int] NOT NULL,
	[CreatedOn] [datetime] NOT NULL,
	[CreatedBy] [int] NOT NULL,
	[InProcess] [bit] NOT NULL,
 CONSTRAINT [PK_GoodsReceivedPaymentSlip] PRIMARY KEY CLUSTERED 
(
	[PK_GoodsReceivedPaymentSlipID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

ALTER TABLE [dbo].[GoodsReceivedPaymentSlip]  WITH CHECK ADD  CONSTRAINT [FK_GoodsReceivedPaymentSlip_EnumerationValue] FOREIGN KEY([EnmDocStatus])
REFERENCES [dbo].[EnumerationValue] ([PK_EnumerationValueID])
GO

ALTER TABLE [dbo].[GoodsReceivedPaymentSlip] CHECK CONSTRAINT [FK_GoodsReceivedPaymentSlip_EnumerationValue]
GO

ALTER TABLE [dbo].[GoodsReceivedPaymentSlip]  WITH CHECK ADD  CONSTRAINT [FK_GoodsReceivedPaymentSlip_GoodsReceivedPaymentSlip] FOREIGN KEY([FK_GoodsReceiptNoteID])
REFERENCES [dbo].[GoodsReceiptNote] ([PK_GoodsReceiptNoteID])
GO

ALTER TABLE [dbo].[GoodsReceivedPaymentSlip] CHECK CONSTRAINT [FK_GoodsReceivedPaymentSlip_GoodsReceivedPaymentSlip]
GO

ALTER TABLE [dbo].[GoodsReceivedPaymentSlip]  WITH CHECK ADD  CONSTRAINT [FK_GoodsReceivedPaymentSlip_SysUser] FOREIGN KEY([FK_IssuedBy])
REFERENCES [dbo].[SysUser] ([PK_SysUserID])
GO

ALTER TABLE [dbo].[GoodsReceivedPaymentSlip] CHECK CONSTRAINT [FK_GoodsReceivedPaymentSlip_SysUser]
GO





USE [Storehouse]
GO

/****** Object:  Table [dbo].[PurchaseReturnPaymentSlip]    Script Date: 19-Dec-26 2:55:07 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[PurchaseReturnPaymentSlip](
	[PK_PurchaseReturnPaymentSlipID] [int] IDENTITY(1,1) NOT NULL,
	[Code] [varchar](10) NOT NULL,
	[FK_PurchaseReturnID] [int] NOT NULL,
	[FK_IssuedBy] [int] NULL,
	[IssuedDate] [datetime] NULL,
	[PaymentAmount] [numeric](18, 0) NOT NULL,
	[EnmDocStatus] [int] NOT NULL,
	[MessageText] [varchar](max) NULL,
	[UpdatedOn] [datetime] NOT NULL,
	[UpdatedBy] [int] NOT NULL,
	[CreatedOn] [datetime] NOT NULL,
	[CreatedBy] [int] NOT NULL,
 CONSTRAINT [PK_PurchaseReturnPaymentSlip] PRIMARY KEY CLUSTERED 
(
	[PK_PurchaseReturnPaymentSlipID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

ALTER TABLE [dbo].[PurchaseReturnPaymentSlip]  WITH CHECK ADD  CONSTRAINT [FK_PurchaseReturnPaymentSlip_EnumerationValue] FOREIGN KEY([EnmDocStatus])
REFERENCES [dbo].[EnumerationValue] ([PK_EnumerationValueID])
GO

ALTER TABLE [dbo].[PurchaseReturnPaymentSlip] CHECK CONSTRAINT [FK_PurchaseReturnPaymentSlip_EnumerationValue]
GO

ALTER TABLE [dbo].[PurchaseReturnPaymentSlip]  WITH CHECK ADD  CONSTRAINT [FK_PurchaseReturnPaymentSlip_PurchaseReturn] FOREIGN KEY([FK_PurchaseReturnID])
REFERENCES [dbo].[PurchaseReturn] ([PK_PurchaseReturnID])
GO

ALTER TABLE [dbo].[PurchaseReturnPaymentSlip] CHECK CONSTRAINT [FK_PurchaseReturnPaymentSlip_PurchaseReturn]
GO

ALTER TABLE [dbo].[PurchaseReturnPaymentSlip]  WITH CHECK ADD  CONSTRAINT [FK_PurchaseReturnPaymentSlip_SysUser] FOREIGN KEY([FK_IssuedBy])
REFERENCES [dbo].[SysUser] ([PK_SysUserID])
GO

ALTER TABLE [dbo].[PurchaseReturnPaymentSlip] CHECK CONSTRAINT [FK_PurchaseReturnPaymentSlip_SysUser]
GO





USE [Storehouse]
GO

/****** Object:  Table [dbo].[PurchaseReturnPaymentSlip]    Script Date: 19-Dec-26 2:55:07 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

ALTER TABLE [dbo].[GoodsReceiptNote]
ADD [FK_VendorInvoiceID] INT NULL;
GO

ALTER TABLE [dbo].[GoodsReceiptNote] WITH CHECK
ADD CONSTRAINT [FK_GoodsReceiptNote_VendorInvoice]
FOREIGN KEY ([FK_VendorInvoiceID])
REFERENCES [dbo].[VendorInvoice] ([PK_VendorInvoiceID]);
GO

ALTER TABLE [dbo].[GoodsReceiptNote]
CHECK CONSTRAINT [FK_GoodsReceiptNote_VendorInvoice];
GO