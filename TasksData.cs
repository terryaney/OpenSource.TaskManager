using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BenefitTechnologyResources.GeneralTaskList;
using BTR.Data.Provider;
using Legacy = BenefitTechnologyResources.GeneralTaskList.WebService;
using BenefitTechnologyResources.GeneralTaskList.Linq;
using BenefitTechnologyResources.GeneralTaskList.WebService;

namespace BenefitTechnologyResources.GeneralTaskList
{
	/// <summary>
	/// Summary description for Data
	/// </summary>
	public class TasksData : DataProviderHelper
	{
		/// <summary>
		/// Get tasks
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <param name="taskListID">Task list ID</param>
		/// <param name="assignedUserID">Assigned user ID</param>
		/// <param name="status">Status</param>
		/// <param name="category">Category</param>
		public static TaskListData.TaskListItemsDataTable GetTasks(
			string userToken,
			long? taskID,
			long? taskListID,
			long? assignedUserID,
			long? status,
			long? category,
			long? ownerUserID,
			long? priority,
			long? workload,
			DateTime? lastModified )
		{
			using ( Command command = CreateCommand( "GetTasks", true ) )
			{
				command.Parameters.Add( "userToken", userToken );
				command.Parameters.Add( "taskID", taskID );
				command.Parameters.Add( "taskListID", taskListID );
				command.Parameters.Add( "assignedUserID", assignedUserID );
				command.Parameters.Add( "status", status );
				command.Parameters.Add( "category", category );
				command.Parameters.Add( "ownerUserID", ownerUserID );
				command.Parameters.Add( "priority", priority );
				command.Parameters.Add( "workload", workload );
				command.Parameters.Add( "lastModified", lastModified );

				TableMappingsDictionary mappings = new TableMappingsDictionary(
					"TaskListUsers", "TaskListNames", "TaskListStatus", "TaskListCategories", "TaskListItems", "TaskListSites", "TaskListSiteAssignments", "TaskListItemSites" );

				TaskListData data = new TaskListData();
				data.EnforceConstraints = false;

				using ( IDataProvider provider = GetProvider() ) provider.Fill( data, command, mappings );

				return data.TaskListItems;
			}
		}

		/// <summary>
		/// Get task
		/// </summary>
		/// <param name="task">Task list item</param>
		public static Legacy.TaskListItem GetTask( string userToken, long taskListID, long taskID )
		{
			UserInformation currentUser = (UserInformation)HttpContext.Current.Session[ "CurrentUser" ];
			return new TaskList().GetTaskListItem( currentUser, taskID, taskListID );
		}

		/// <summary>
		/// Insert task
		/// </summary>
		/// <param name="task">Task list item</param>
		public static void InsertTask( Legacy.TaskListItem item )
		{
			UserInformation currentUser = (UserInformation)HttpContext.Current.Session[ "CurrentUser" ];
			new TaskList().Add( currentUser, item );
		}

		/// <summary>
		/// Update task
		/// </summary>
		/// <param name="task">Task list item</param>
		public static void UpdateTask( Legacy.TaskListItem item )
		{
			UserInformation currentUser = (UserInformation)HttpContext.Current.Session[ "CurrentUser" ];
			new TaskList().Modify( currentUser, item, item.ID, true );
		}

		/// <summary>
		/// Update task
		/// </summary>
		/// <param name="task">Task list item</param>
		public static void DeleteTask( Legacy.TaskListItem item )
		{
			UserInformation currentUser = (UserInformation)HttpContext.Current.Session[ "CurrentUser" ];

			new TaskList().Delete( currentUser, item.TaskListID, item.ID );
			TaskList.DeleteAttachments( item.Attachments );
		}

		/// <summary>
		/// Get task list summary
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <returns>Task list summary</returns>
		public static SummaryData GetSummary(
			string userToken,
			long? taskListID,
			long? assignedUserID,
			long? status,
			long? category,
			long? ownerUserID,
			long? priority,
			long? workload )
		{
			using ( Command command = CreateCommand( "GetSummary", true ) )
			{
				command.Parameters.Add( "userToken", userToken );
				command.Parameters.Add( "taskListID", taskListID );
				command.Parameters.Add( "assignedUserID", assignedUserID );
				command.Parameters.Add( "status", status );
				command.Parameters.Add( "category", category );
				command.Parameters.Add( "ownerUserID", ownerUserID );
				command.Parameters.Add( "priority", priority );
				command.Parameters.Add( "workload", workload );

				TableMappingsDictionary mappings = new TableMappingsDictionary(
					"TaskList", "Status", "Priority" );

				SummaryData data = new SummaryData();

				using ( IDataProvider provider = GetProvider() ) provider.Fill( data, command, mappings );

				return data;
			}
		}

		/// <summary>
		/// Get my tasks summary
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <returns>Task list summary</returns>
		public static SummaryData GetMyTasks( string userToken, long? assignedUserID )
		{
			using ( Command command = CreateCommand( "GetMyTasks", true ) )
			{
				command.Parameters.Add( "userToken", userToken );
				command.Parameters.Add( "assignedUserID", assignedUserID );

				TableMappingsDictionary mappings = new TableMappingsDictionary(
					"TaskList", "Status", "Priority", "Workload", "Sites" );

				SummaryData data = new SummaryData();
				data.EnforceConstraints = false;

				using ( IDataProvider provider = GetProvider() ) provider.Fill( data, command, mappings );

				return data;
			}
		}

		/// <summary>
		/// Get my tasks
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <param name="taskListID">Task list ID</param>
		/// <param name="assignedUserID">Assigned user ID</param>
		/// <returns>Task list items</returns>
		public static TaskListData.TaskListItemsDataTable GetMyTasksDetail(
			string userToken,
			long? taskListID,
			long? status,
			long? assignedUserID )
		{
			using ( Command command = CreateCommand( "GetMyTasksDetail", true ) )
			{
				command.Parameters.Add( "userToken", userToken );
				command.Parameters.Add( "taskListID", taskListID );
				command.Parameters.Add( "assignedUserID", assignedUserID );
				command.Parameters.Add( "statusValue", status );

				TableMappingsDictionary mappings = new TableMappingsDictionary(
					"TaskListUsers", "TaskListNames", "TaskListStatus", "TaskListCategories", "TaskListItems", "TaskListSites", "TaskListSiteAssignments", "TaskListItemSites" );

				TaskListData data = new TaskListData();
				data.EnforceConstraints = false;

				using ( IDataProvider provider = GetProvider() ) provider.Fill( data, command, mappings );

				return data.TaskListItems;
			}
		}

		/// <summary>
		/// Get my tasks for report
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <param name="assignedUserID">Assigned user ID</param>
		/// <returns>Tasks</returns>
		public static TaskListData.TaskListNamesDataTable GetMyTasksReport(
			string userToken,
			long? assignedUserID )
		{
			using ( Command command = CreateCommand( "GetMyTasksDetail", true ) )
			{
				command.Parameters.Add( "userToken", userToken );
				command.Parameters.Add( "assignedUserID", assignedUserID );

				TableMappingsDictionary mappings = new TableMappingsDictionary(
					"TaskListUsers", "TaskListNames", "TaskListStatus", "TaskListCategories", "TaskListItems", "TaskListSites", "TaskListSiteAssignments", "TaskListItemSites" );

				TaskListData data = new TaskListData();
				data.EnforceConstraints = false;

				using ( IDataProvider provider = GetProvider() ) provider.Fill( data, command, mappings );

				return data.TaskListNames;
			}
		}

		public static IEnumerable<TaskListTimeRecording> GetTimeRecording( long taskId )
		{
			var dc = new LinqDataProviderDataContext();

			return from r in dc.TaskListTimeRecordings
				   where r.TaskID == taskId
				   select r;
		}
	}
}