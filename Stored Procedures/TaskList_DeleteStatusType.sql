-- =============================================
-- TaskList_DeleteStatusType
-- =============================================
-- creating the store procedure
IF EXISTS (SELECT name 
	   FROM   sysobjects 
	   WHERE  name = N'TaskList_DeleteStatusType' 
	   AND 	  type = 'P')
    DROP PROCEDURE TaskList_DeleteStatusType
GO

CREATE PROCEDURE TaskList_DeleteStatusType
	@StatusID BigInt
AS
DELETE FROM TaskListStatus WHERE ID = @StatusID;