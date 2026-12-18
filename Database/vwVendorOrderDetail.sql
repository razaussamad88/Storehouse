USE [Storehouse]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE VIEW dbo.vwVendorOrderDetail
AS
SELECT
    VO.PK_VendorOrderID,
    P.PCode,
    P.PName,
    VOD.Quantity,
    VO.IssueDate,
    VO.MessageText,
    VO.DocStatus,
    VOD.PK_ProductID
FROM dbo.VendorOrder VO
INNER JOIN dbo.VendorOrderDetail VOD
    ON VO.PK_VendorOrderID = VOD.PK_VendorOrderID
INNER JOIN dbo.Product P
    ON VOD.PK_ProductID = P.PK_ProductID;
GO