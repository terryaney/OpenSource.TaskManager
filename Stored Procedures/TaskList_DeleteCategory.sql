-- =============================================
-- TaskList_DeleteCategory
-- =============================================
-- creating the store procedure
IF EXISTS (SELECT name 
	   FROM   sysobjects 
	   WHERE  name = N'TaskList_DeleteCategory' 
	   AND 	  type = 'P')
    DROP PROCEDURE TaskList_DeleteCategory
GO

CREATE PROCEDURE TaskList_DeleteCategory
	@CategoryID BigInt
AS

DELETE FROM TaskListCategories WHERE ID = @CategoryID;