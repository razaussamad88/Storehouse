
IF object_id('vwGoodsReceivedPaymentSlipDetail') IS NOT NULL
	DROP VIEW vwGoodsReceivedPaymentSlipDetail 
GO

CREATE VIEW vwGoodsReceivedPaymentSlipDetail AS
SELECT
		PK_GoodsReceivedPaymentSlipID
		,GRPS.Code
		,GRPS.UpdatedOn
		,GRPS.UpdatedBy
		,GRPS.CreatedOn
		,GRPS.CreatedBy

		,vwGRNDetail.Price
		,vwGRNDetail.FK_GoodsReceiptNoteID
		,vwGRNDetail.FK_ProductID
		,vwGRNDetail.ProductName
		,vwGRNDetail.ProductCode
		,vwGRNDetail.GRNCode

FROM   dbo.GoodsReceivedPaymentSlip AS GRPS
       INNER JOIN dbo.vwGoodsReceiptNoteDetail AS vwGRNDetail
               ON GRPS.FK_GoodsReceiptNoteID = vwGRNDetail.FK_GoodsReceiptNoteID 