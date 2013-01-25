using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using BTR.Data.Provider;

namespace BenefitTechnologyResources.GeneralTaskList
{
	/// <summary>
	/// Summary description for CriteriaData
	/// </summary>
	public class CriteriaData : DataProviderHelper
	{
		public CriteriaData()
		{
			//
			// TODO: Add constructor logic here
			//
		}

		/// <summary>
		/// Get task criteria
		/// </summary>
		/// <param name="userToken">User token</param>
		public static TaskListData[] GetTaskCriteria( string userToken )
		{
			using ( Command command = CreateCommand( "GetTaskCriteria", true ) )
			{
				command.Parameters.Add( "userToken", userToken );

				TableMappingsDictionary mappings = new TableMappingsDictionary(
					"TaskListNames", "TaskListStatus", "TaskListCategories", "TaskListUsers", "TaskListAssignments" );

				TaskListData data = new TaskListData();
				data.EnforceConstraints = false;

				using ( IDataProvider provider = GetProvider() ) provider.Fill( data, command, mappings );

				return new TaskListData[] { data };
			}
		}

		/// <summary>
		/// Get task list names
		/// </summary>
		/// <param name="userToken">User token</param>
		public static DataSet GetTaskListNames( string userToken )
		{
			return GetTaskListNames( userToken, null, null );
		}

		/// <summary>
		/// Get task list names
		/// </summary>
		/// <param name="userToken">User token</param>
		public static DataSet GetTaskListNames( string userToken, long? userID )
		{
			return GetTaskListNames( userToken, userID, null );
		}

		/// <summary>
		/// Get task list names
		/// </summary>
		/// <param name="userToken">User token</param>
		public static DataSet GetTaskListNames( string userToken, long? userID, long? taskListID )
		{
			using ( Command command = CreateCommand( "TaskList_GetTaskListList", userToken, true ) )
			{
				command.Parameters.Add( "UserID", userID );
				command.Parameters.Add( "TaskListID", taskListID );

				TableMappingsDictionary mappings = new TableMappingsDictionary(
					"TaskList", "Sites" );

				var data = new DataSet();
				data.EnforceConstraints = false;

				using ( IDataProvider provider = GetProvider() ) provider.Fill( data, command, mappings );

				return data;
			}
		}

		/// <summary>
		/// Get task edit criteria
		/// </summary>
		/// <param name="userToken">User token</param>
		public static TaskListData[] GetTaskEditCriteria( string userToken, long taskListID, long? taskID, bool? isAdd )
		{
			using ( Command command = CreateCommand( "GetTaskEditCriteria", true ) )
			{
				command.Parameters.Add( "userToken", userToken );
				command.Parameters.Add( "taskListID", taskListID );
				command.Parameters.Add( "taskID", taskID );
				command.Parameters.Add( "isAdd", isAdd );

				TableMappingsDictionary mappings = new TableMappingsDictionary(
					"TaskListNames", "TaskListStatus", "TaskListCategories", "TaskListUsers", "TaskListSites", "TaskListSiteAssignments" );

				TaskListData data = new TaskListData();

				using ( IDataProvider provider = GetProvider() ) provider.Fill( data, command, mappings );

				return new TaskListData[] { data };
			}
		}

		/// <summary>
		/// Get users
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <returns>Users</returns>
		public static DataTable GetUsers( string userToken )
		{
			using ( Command command = CreateCommand( "TaskList_GetUserList", userToken, true ) )
			{
				DataTable data = new DataTable();

				using ( IDataProvider provider = GetProvider() ) provider.Fill( data, command );

				return data;
			}
		}

		/// <summary>
		/// Get status values and descriptions
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <returns>Status values and descriptions</returns>
		public static DataTable GetStatus( string userToken )
		{
			using ( Command command = CreateCommand( "TaskList_GetStatusList", userToken, true ) )
			{
				DataTable data = new DataTable();

				using ( IDataProvider provider = GetProvider() ) provider.Fill( data, command );

				return data;
			}
		}

		/// <summary>
		/// Get categories
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <returns>Status values and descriptions</returns>
		public static DataTable GetCategories( string userToken )
		{
			using ( Command command = CreateCommand( "TaskList_GetCategoryList", userToken, true ) )
			{
				DataTable data = new DataTable();

				using ( IDataProvider provider = GetProvider() ) provider.Fill( data, command );

				return data;
			}
		}

		/// <summary>
		/// Get filters for specified user and filter group
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <param name="filterGroup">Filter group</param>
		/// <returns>Filters</returns>
		public static DataTable GetFilters( string userToken, string filterGroup )
		{
			using ( Command command = CreateCommand( "GetFilters", true ) )
			{
				command.Parameters.Add( "userToken", userToken );
				command.Parameters.Add( "filterGroup", filterGroup );

				DataTable data = new DataTable();

				using ( IDataProvider provider = GetProvider() ) provider.Fill( data, command );

				return data;
			}
		}

		/// <summary>
		/// Update filters
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <param name="filterGroup">Filter group</param>
		/// <param name="filters">Filters</param>
		public static void UpdateFilters( string userToken, DataTable filters )
		{
			using ( Command command = CreateCommand( "SELECT * FROM TaskListUserFilters", false ) )
			{
				using ( IDataProvider provider = GetProvider() ) provider.Update( filters, command );
			}
		}
	}
}