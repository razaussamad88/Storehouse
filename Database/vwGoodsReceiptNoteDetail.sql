
IF object_id('vwGoodsReceiptNoteDetail') IS NOT NULL
	DROP VIEW vwGoodsReceiptNoteDetail 
GO

CREATE VIEW vwGoodsReceiptNoteDetail AS
SELECT
	-- RECORD
	Detail.Price
	
	-- FORIEGN KEYS DATA
	,Detail.FK_GoodsReceiptNoteID
	,Detail.FK_ProductID
	
	-- FORIEGN TEXTUAL DATA	
	,P.Name          AS ProductName
	,P.Code          AS ProductCode
	,GRN.Code        AS GRNCode
	
FROM   GoodsReceiptNoteDetail Detail
       INNER JOIN dbo.GoodsReceiptNote GRN
               ON Detail.FK_GoodsReceiptNoteID = GRN.PK_GoodsReceiptNoteID
       INNER JOIN dbo.Product P
               ON Detail.FK_ProductID = P.PK_ProductID