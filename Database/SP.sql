USE [Storehouse]
GO

ALTER PROCEDURE [dbo].[usp_GET_NextSequence]
    @rName VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ret NUMERIC(20,0);

    BEGIN TRANSACTION;

    SELECT @ret = CAST(NextValue AS NUMERIC(20,0))
    FROM dbo.METACOUNTER WITH (UPDLOCK, HOLDLOCK)
    WHERE Name = @rName;

    IF @ret IS NULL
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50001, 'Counter name does not exist.', 1;
    END;

    UPDATE dbo.METACOUNTER
    SET
        CurrentValue = CAST(@ret AS VARCHAR(50)),
        NextValue = CAST(@ret + 1 AS VARCHAR(50))
    WHERE Name = @rName;

    COMMIT TRANSACTION;

    SELECT @ret AS NextSequence;
END
GO