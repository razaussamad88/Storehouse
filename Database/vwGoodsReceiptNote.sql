
IF object_id('vwGoodsReceiptNote') IS NOT NULL
	DROP VIEW vwGoodsReceiptNote 
GO

CREATE VIEW vwGoodsReceiptNote AS
SELECT
	-- RECORD
	PK_GoodsReceiptNoteID
	,GRN.Code
	,GRN.Amount
	,GRN.IssuedDate
	,GRN.MessageText
	
	-- FORIEGN KEYS DATA
	,EV.PK_EnumerationValueID
	,GRN.FK_BuyingLotID
	,GRN.FK_IssuedBy
	,GRN.FK_VendorOrderID
	,GRN.EnmDocStatus
	
	-- FORIEGN TEXTUAL DATA	
	,U.Name          AS IssuerName
	,EV.Value		 AS DocStatus
	,S.Name          AS SupplierName
	,S.Code          AS SupplierCode
	,VO.Code         AS VendorOrderCode
	,VO.IssueDate    AS VendorOrderIssueDate
	,BL.LotNumber    AS LotNumber
	
FROM   dbo.GoodsReceiptNote GRN
       INNER JOIN dbo.VendorOrder VO
               ON GRN.FK_VendorOrderID = VO.PK_VendorOrderID 
       INNER JOIN dbo.Supplier S
               ON VO.FK_SupplierID = S.PK_SupplierID 
       INNER JOIN dbo.EnumerationValue EV
               ON GRN.EnmDocStatus = 
                  EV.PK_EnumerationValueID 
       INNER JOIN dbo.BuyingLot BL
               ON GRN.FK_BuyingLotID = 
                  BL.PK_BuyingLotID 
       LEFT JOIN dbo.SysUser U
               ON GRN.FK_IssuedBy = U.PK_SysUserID 
			   
			   