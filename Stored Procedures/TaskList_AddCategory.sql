-- =============================================
-- Tasklist_AddCategory
-- =============================================
-- creating the store procedure
IF EXISTS (SELECT name 
	   FROM   sysobjects 
	   WHERE  name = N'Tasklist_AddCategory' 
	   AND 	  type = 'P')
    DROP PROCEDURE Tasklist_AddCategory
GO

CREATE PROCEDURE Tasklist_AddCategory 
	@Description VarChar(25),
  @IconUrl VarChar(500)
AS

INSERT INTO TaskListCategories(Description, IconUrl) VALUES (@Description, @IconUrl)
RETURN @@Identity;