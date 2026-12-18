
IF object_id('vwVendorOrder') IS NOT NULL
	DROP VIEW vwVendorOrder 
GO

CREATE VIEW vwVendorOrder AS
SELECT 
	-- RECORD
	PK_VendorOrderID
	,VO.Code
	,VO.IssueDate
	,VO.MessageText
	
	-- FORIEGN KEYS DATA
	,VO.FK_IssueBy
	,VO.FK_MessageTemplateID
	,VO.FK_SupplierID
	,VO.EnmDocStatus
	,EV.PK_EnumerationValueID
	,U.PK_SysUserID
	
	-- FORIEGN TEXTUAL DATA	
	,U.Name           AS IssuerName
	,EV.Value AS DocStatus
	,S.Name          AS SupplierName
	,S.Code          AS SupplierCode
	
FROM   dbo.VendorOrder VO
       INNER JOIN dbo.Supplier S
               ON VO.FK_SupplierID = S.PK_SupplierID 
       INNER JOIN dbo.EnumerationValue EV
               ON VO.EnmDocStatus = 
                  EV.PK_EnumerationValueID 
       LEFT JOIN dbo.SysUser U
               ON VO.FK_IssueBy = U.PK_SysUserID 
			   