
IF object_id('vwVendorInvoice') IS NOT NULL
	DROP VIEW vwVendorInvoice 
GO

CREATE VIEW vwVendorInvoice AS
SELECT 
	-- RECORD
	VI.PK_VendorInvoiceID
	,VI.Code
	,VI.ReceivedDate
	,VI.Amount
	
	-- FORIEGN KEYS DATA
	,VI.FK_ReceivedBy
	,VI.FK_SupplierID
	,VI.FK_VendorOrderID
	,VI.EnmDocStatus AS DocStatusID
	
	-- FORIEGN TEXTUAL DATA	
	,U.Name          AS ReceiverName
	,EV.Value AS DocStatusValue
	,S.Name          AS SupplierFullName
	,S.Code          AS SupplierCode
	,VO.Code         AS VOCode
	,VO.IssueDate    AS VOIssueDate
	
FROM   dbo.VendorInvoice VI
       INNER JOIN dbo.VendorOrder VO
               ON VI.FK_VendorOrderID = VO.PK_VendorOrderID 
       INNER JOIN dbo.Supplier S
               ON VI.FK_SupplierID = S.PK_SupplierID 
       INNER JOIN dbo.EnumerationValue EV
               ON VI.EnmDocStatus = 
                  EV.PK_EnumerationValueID 
       LEFT JOIN dbo.SysUser U
               ON VI.FK_ReceivedBy = U.PK_SysUserID 
			   
			   
			   