USE [Storehouse]
GO

INSERT INTO [dbo].[MetaCounter]([Name],[CurrentValue],[NextValue])
VALUES ('SUPPLIER_CODE', 0, 1)
GO

INSERT INTO [dbo].[MetaCounter]([Name],[CurrentValue],[NextValue])
VALUES ('PRODUCT_CODE', 0, 1)
GO

INSERT INTO [dbo].[MetaCounter]([Name],[CurrentValue],[NextValue])
VALUES ('VENDOR_ORDER', 0, 1)
GO

INSERT INTO [dbo].[MetaCounter]([Name],[CurrentValue],[NextValue])
VALUES ('VENDOR_INVOICE', 0, 1)
GO

INSERT INTO [dbo].[MetaCounter]([Name],[CurrentValue],[NextValue])
VALUES ('GRN', 0, 1)
GO

INSERT INTO [dbo].[MetaCounter]([Name],[CurrentValue],[NextValue])
VALUES ('PURCHASE_RETURN', 0, 1)
GO

INSERT INTO [dbo].[MetaCounter]([Name],[CurrentValue],[NextValue])
VALUES ('VENDOR_PAYMENT_SLIP', 0, 1)
GO

INSERT INTO [dbo].[MetaCounter]([Name],[CurrentValue],[NextValue])
VALUES ('PURCHASE_RETURN_PAYMENT_SLIP', 0, 1)
GO