
IF object_id('vwVendorOrderDetail') IS NOT NULL
	DROP VIEW vwVendorOrderDetail 
GO

CREATE VIEW vwVendorOrderDetail AS
SELECT 
		Detail.Quantity

		-- FORIEGN KEYS DATA
		,Detail.FK_VendorOrderID
		,Detail.FK_ProductID

		-- FORIEGN TEXTUAL DATA	
		,P.Name          AS ProductFullName
		,P.Code          AS ProductCode
		,0				 AS RESERVED_1
        
FROM   dbo.VendorOrderDetail Detail
       INNER JOIN dbo.Product P 
               ON Detail.FK_ProductID = P.PK_ProductID 
       INNER JOIN dbo.VendorOrder VO
               ON Detail.FK_VendorOrderID = 
                  VO.PK_VendorOrderID
				  