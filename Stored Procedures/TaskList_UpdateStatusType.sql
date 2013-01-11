-- =============================================
-- TaskList_UpdateStatusType
-- =============================================
-- creating the store procedure
IF EXISTS (SELECT name 
	   FROM   sysobjects 
	   WHERE  name = N'TaskList_UpdateStatusType' 
	   AND 	  type = 'P')
    DROP PROCEDURE TaskList_UpdateStatusType
GO

CREATE PROCEDURE TaskList_UpdateStatusType
  @StatusID BigInt,
	@Description VarChar(25),
  @StatusFontFlags VarChar(500)
AS

UPDATE TaskListStatus SET
  StatusDescription = @Description,
  StatusFontFlags = @StatusFontFlags
WHERE ID = @StatusID;