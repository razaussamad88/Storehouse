USE [ProjectDejaVu]
GO
/****** Object:  StoredProcedure [dbo].[usp_GET_NextSequence]    Script Date: 09/12/2016 03:54:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE
--ALTER 
PROCEDURE [dbo].[usp_GET_NextSequence] 
	@rName varchar(50)
AS
BEGIN
	
	SET NOCOUNT ON;
	Declare @ret int
	
	SELECT @ret = NEXTVALUE FROM METACOUNTER
	WHERE NAME = @rName
	
	UPDATE METACOUNTER
	SET NEXTVALUE = @ret+1,
		CURRENTVALUE = @ret
	WHERE NAME = @rName;
	
END
