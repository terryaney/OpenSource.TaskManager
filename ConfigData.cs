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
	/// Summary description for ConfigData
	/// </summary>
	public class ConfigData : DataProviderHelper
	{
		public ConfigData()
		{
			//
			// TODO: Add constructor logic here
			//
		}

		/// <summary>
		/// Get number of items to display per page
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <returns>Number of items</returns>
		public static int GetItemsPerPage( string userToken )
		{
			if ( userToken == null ) return -1;

			using ( Command command = CreateCommand( "TaskList_GetNumberOfItemsToDisplayPerPage", userToken, true ) )
			{
				using ( IDataProvider provider = GetProvider() )
				{
					string items = (string)provider.ExecuteScalar( command );
					return ( string.IsNullOrEmpty( items ) || items.ToLower() == "all" ) ? -1 : Convert.ToInt32( items );
				}
			}
		}

		/// <summary>
		/// Get task list assignments for user
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <param name="userID">User to retrieve task list assignments for</param>
		/// <returns>Include/exclude table of assignments</returns>
		/// <remarks>
		/// We return results as an array of tables even though there'll only be one.  This is so we can use the data in a FormView
		/// and reduce coding.
		/// </remarks>
		public static DataTable[] GetUserAssignments( string userToken, long userID )
		{
			using ( Command command = CreateCommand( "TaskList_GetTaskListList", userToken, true ) )
			{
				command.Parameters.Add( "userID", userID );

				DataTable data = new DataTable();
				DataColumn column = data.Columns.Add( "Assigned", typeof( bool ) );

				using ( IDataProvider provider = GetProvider() ) provider.Fill( data, command );

				column.ReadOnly = false;

				return new DataTable[] { data };
			}
		}

		/// <summary>
		/// Get groups for user
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <param name="userID">User to retrieve task list assignments for</param>
		/// <returns>Include/exclude table of groups</returns>
		/// <remarks>
		/// We return results as an array of tables even though there'll only be one.  This is so we can use the data in a FormView
		/// and reduce coding.
		/// </remarks>
		public static TaskListData.TaskListUsersDataTable GetUserGroupsDetail( string userToken, long userID )
		{
			using ( Command command = CreateCommand( "GetUserGroups", true ) )
			{
				command.Parameters.Add( "userToken", userToken );
				command.Parameters.Add( "groupUserID", userID );

				TableMappingsDictionary mappings = new TableMappingsDictionary(
					"TaskListUsers", "TaskListUserGroup" );

				TaskListData data = new TaskListData();

				using ( IDataProvider provider = GetProvider() ) provider.Fill( data, command, mappings );
				data.TaskListUsers.IncludeColumn.ReadOnly = false;

				return data.TaskListUsers;
			}
		}

		/// <summary>
		/// Get groups for user
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <param name="userID">User to retrieve task list assignments for</param>
		/// <returns>Include/exclude table of groups</returns>
		/// <remarks>
		/// We return results as an array of tables even though there'll only be one.  This is so we can use the data in a FormView
		/// and reduce coding.
		/// </remarks>
		public static DataTable[] GetUserGroups( string userToken, long userID )
		{
			return new DataTable[] { GetUserGroupsDetail( userToken, userID ) };
		}

		/// <summary>
		/// Get user assignments for task list
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <param name="taskListID">Task list ID</param>
		/// <returns>Include/exclude table for task list user assignments</returns>
		/// <remarks>
		/// We return results as an array of tables even though there'll only be one.  This is so we can use the data in a FormView
		/// and reduce coding.
		/// </remarks>
		public static DataTable[] GetTaskListAssignments( string userToken, long taskListID, bool systemUsers )
		{
			DataTable data = new DataTable();
			data.PrimaryKey = new DataColumn[] { data.Columns.Add( "UserID", typeof( long ) ) };
			data.Columns.Add( "DisplayName" );
			data.Columns.Add( "Assigned", typeof( bool ) ).DefaultValue = false;

			DataTable assigned = new DataTable();

			using ( Command command = CreateCommand( "TaskList_GetUserList", userToken, true ) )
			{
				using ( IDataProvider provider = GetProvider() ) provider.Fill( data, command );
			}

			using ( Command command = CreateCommand( "TaskList_GetUsersAssignedToTaskList", userToken, true ) )
			{
				command.Parameters.Add( "taskListID", taskListID );
				command.Parameters.Add( "systemUsers", systemUsers );

				using ( IDataProvider provider = GetProvider() ) provider.Fill( assigned, command );
			}

			// Set assigned flag
			foreach ( DataRow row in assigned.Rows )
			{
				if ( data.Rows.Count > 0 && data.PrimaryKey.Length > 0 )
				{
					data.Rows.Find( row[ data.PrimaryKey[ 0 ].ColumnName ] )[ "Assigned" ] = true;
				}
				else
				{
					data.Rows.Add(
						row[ "UserID" ],
						row.IsNull( "DisplayName" ) ? row[ "Username" ] : row[ "DisplayName" ],
						true,
						row[ "Username" ] );
				}
			}

			data.AcceptChanges();

			return new DataTable[] { data };
		}

		/// <summary>
		/// Update task list assignments
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <param name="taskListID">Task list ID</param>
		/// <param name="assignments">Assignments</param>
		public static void UpdateAssignments( string userToken, long? taskListID, long? userID, DataTable assignments )
		{
			DataTable changes = assignments.GetChanges( DataRowState.Modified );

			if ( changes != null )
			{
				DataTable current = new DataTable();

				using ( Command command = CreateCommand(
					"SELECT * FROM TaskListAssignments WHERE " + ( taskListID.HasValue ? "TaskListID=@id" : "UserID=@id" ),
					false ) )
				{
					// Get current assignments
					command.Parameters.Add( "id", taskListID.HasValue ? taskListID.Value : userID.Value );

					using ( IDataProvider provider = GetProvider() ) provider.Fill( current, command );
				}

				foreach ( DataRow row in changes.Rows )
				{
					// Make sure Assigned has changed from its original value (if an item is added and then removed
					// before saving, it'll still show up as a change)
					if ( !row[ "Assigned", DataRowVersion.Original ].Equals( row[ "Assigned", DataRowVersion.Current ] ) )
					{
						long? newUserID = userID.HasValue ? userID.Value : (long?)row[ "UserID" ];
						long? newTaskListID = taskListID.HasValue ? taskListID.Value : (long?)row[ "TaskListID" ];

						if ( (bool)row[ "Assigned" ] )
						{
							DataRow newRow = current.NewRow();
							newRow[ "UserID" ] = newUserID;
							newRow[ "TaskListID" ] = newTaskListID;
							newRow[ "Notify" ] = true;
							newRow[ "Internal" ] = false;
							current.Rows.Add( newRow );
						}
						else
						{
							foreach ( DataRow delete in current.Select( string.Format( "TaskListID={0} AND UserID={1}", newTaskListID, newUserID ) ) )
							{
								delete.Delete();
							}
						}
					}
				}

				using ( Command command = CreateCommand( "SELECT * FROM TaskListAssignments", false ) )
				{
					using ( IDataProvider provider = GetProvider() )
					{
						provider.BeginTransaction();
						provider.Update( current, command );
						provider.Commit();
					}
				}
			}
		}

		/// <summary>
		/// Update user groups
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <param name="userID">User ID</param>
		/// <param name="groups">Groups</param>
		public static void UpdateUserGroups( string userToken, long? userID, TaskListData data )
		{
			foreach ( TaskListData.TaskListUsersRow user in data.TaskListUsers.Rows )
			{
				// Make sure Assigned has changed from its original value (if an item is added and then removed
				// before saving, it'll still show up as a change)
				if ( user.RowState != DataRowState.Unchanged
					&& !user[ "Include", DataRowVersion.Original ].Equals( user[ "Include", DataRowVersion.Current ] ) )
				{
					if ( user.Include )
					{
						data.TaskListUserGroup.AddTaskListUserGroupRow( userID.Value, user );
					}
					else
					{
						foreach ( TaskListData.TaskListUserGroupRow group in data.TaskListUserGroup.Select( string.Format( "UserID={0} AND SystemUserID={1}", userID, user.ID ) ) )
						{
							group.Delete();
						}
					}
				}
			}

			using ( Command command = CreateCommand( "SELECT [ID], [UserID], [SystemUserID] FROM TaskListUserGroup", false ) )
			{
				using ( IDataProvider provider = GetProvider() ) provider.Update( data.TaskListUserGroup, command );
			}
		}

		/// <summary>
		/// Get task list properties
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <param name="taskListID">Task list ID</param>
		/// <returns>Task list properties</returns>
		public static DataTable GetTaskListProperties( string userToken, long taskListID )
		{
			using ( Command command = CreateCommand( "TaskList_GetTaskListProperties", userToken, true ) )
			{
				command.Parameters.Add( "taskListID", taskListID );

				DataTable data = new DataTable();

				using ( IDataProvider provider = GetProvider() ) provider.Fill( data, command );

				return data;
			}
		}

		/// <summary>
		/// Get user properties
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <param name="userID">Task list ID</param>
		/// <returns>Task list properties</returns>
		public static DataTable GetUserProperties( string userToken, long userID )
		{
			using ( Command command = CreateCommand( "TaskList_GetUserProperties", userToken, true ) )
			{
				command.Parameters.Add( "userID", userID );

				DataTable data = new DataTable();

				using ( IDataProvider provider = GetProvider() ) provider.Fill( data, command );

				return data;
			}
		}

		/// <summary>
		/// Get task list details
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <param name="taskListID">Task list ID</param>
		/// <returns>Task list properties</returns>
		public static DataTable GetTaskListDetails( string userToken, long taskListID )
		{
			using ( Command command = CreateCommand( "SELECT * FROM TaskListNames WHERE [ID]=@taskListID", false ) )
			{
				command.Parameters.Add( "taskListID", taskListID );

				DataTable data = new DataTable();

				using ( IDataProvider provider = GetProvider() ) provider.Fill( data, command );

				return data;
			}
		}

		/// <summary>
		/// Get task list details
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <param name="taskListID">Task list ID</param>
		/// <returns>Task list properties</returns>
		public static int UpdateTaskListDetails( string userToken, long taskListID, DataTable data )
		{
			using ( Command command = CreateCommand( "SELECT * FROM TaskListNames", false ) )
			{
				using ( IDataProvider provider = GetProvider() ) return provider.Update( data, command );
			}
		}

		/// <summary>
		/// Get task list details
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <param name="taskListID">Task list ID</param>
		/// <returns>Task list properties</returns>
		public static DataTable GetUserRoles( string userToken )
		{
			using ( Command command = CreateCommand( "GetUserRoles", true ) )
			{
				command.Parameters.Add( "userToken", userToken );

				DataTable data = new DataTable();

				using ( IDataProvider provider = GetProvider() ) provider.Fill( data, command );

				return data;
			}
		}
	}
}