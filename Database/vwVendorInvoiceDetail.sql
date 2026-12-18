
IF object_id('vwVendorInvoiceDetail') IS NOT NULL
	DROP VIEW vwVendorInvoiceDetail 
GO

CREATE VIEW vwVendorInvoiceDetail AS
SELECT
	-- RECORD
	Detail.Price
	
	-- FORIEGN KEYS DATA
	,Detail.FK_VendorInvoiceID
	,Detail.FK_ProductID
	
	-- FORIEGN TEXTUAL DATA	
	,P.Name          AS ProductFullName
	,P.Code          AS ProductCode
	,VI.Code         AS VICode
	
FROM   VendorInvoiceDetail Detail
       INNER JOIN dbo.VendorInvoice VI
               ON Detail.FK_VendorInvoiceID = VI.PK_VendorInvoiceID
       INNER JOIN dbo.Product P
               ON Detail.FK_ProductID = P.PK_ProductID
			   
			   
			   