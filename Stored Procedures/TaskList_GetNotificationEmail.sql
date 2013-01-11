-- =============================================
-- TaskList_GetNotificationEmail
-- =============================================
-- creating the store procedure
IF EXISTS (SELECT name 
	   FROM   sysobjects 
	   WHERE  name = N'TaskList_GetNotificationEmail' 
	   AND 	  type = 'P')
    DROP PROCEDURE TaskList_GetNotificationEmail
GO

CREATE PROCEDURE TaskList_GetNotificationEmail
AS

SELECT * FROM TaskListNotification