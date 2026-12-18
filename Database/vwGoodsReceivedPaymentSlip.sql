
IF object_id('vwGoodsReceivedPaymentSlip') IS NOT NULL
	DROP VIEW vwGoodsReceivedPaymentSlip 
GO

CREATE VIEW vwGoodsReceivedPaymentSlip AS
SELECT
	-- RECORD
	PK_GoodsReceivedPaymentSlipID
	,GRPS.Code
	,GRPS.IssuedDate
	,GRPS.ReceivedAmount
	,GRPS.MessageText
	,GRPS.UpdatedOn
	,GRPS.UpdatedBy
	,GRPS.CreatedOn
	,GRPS.CreatedBy
	,GRPS.InProcess
	
	-- FORIEGN KEYS DATA
	,GRPS.FK_GoodsReceiptNoteID
	,GRPS.FK_IssuedBy
	,GRPS.EnmDocStatus
	
	-- FORIEGN TEXTUAL DATA	
	,U.Name          AS Issuer
	,EV.Value		 AS DocStatus
	,S.Name          AS SupplierName
	,S.Code          AS SupplierCode
	,VO.Code         AS VOCode
	,VO.IssueDate    AS VOIssueDate
	,GRN.Code        AS GRNCode
	,GRN.IssuedDate  AS GRNIssuedDate
	
FROM   GoodsReceivedPaymentSlip GRPS
       INNER JOIN dbo.GoodsReceiptNote GRN
               ON GRPS.FK_GoodsReceiptNoteID = GRN.PK_GoodsReceiptNoteID
       INNER JOIN dbo.VendorOrder VO
               ON GRN.FK_VendorOrderID = VO.PK_VendorOrderID 
       INNER JOIN dbo.Supplier S
               ON VO.FK_SupplierID = S.PK_SupplierID 
       INNER JOIN dbo.EnumerationValue EV
               ON GRPS.EnmDocStatus = 
                  EV.PK_EnumerationValueID
       LEFT JOIN dbo.SysUser U
               ON GRPS.FK_IssuedBy = U.PK_SysUserID 