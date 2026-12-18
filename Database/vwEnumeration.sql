USE [Storehouse]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE VIEW dbo.vwEnumeration
AS
SELECT
    E.Name,
    E.Description,
    EV.PK_EnumerationValueID,
    EV.Value,
    EV.FK_EnumerationID
FROM dbo.Enumeration E
INNER JOIN dbo.EnumerationValue EV
    ON E.PK_EnumerationID = EV.FK_EnumerationID;
GO
