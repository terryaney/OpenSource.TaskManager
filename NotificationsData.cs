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
	/// Summary description for NotificationsData
	/// </summary>
	public class NotificationsData : DataProviderHelper
	{
		public NotificationsData()
		{
			//
			// TODO: Add constructor logic here
			//
		}

		/// <summary>
		/// Get notifications
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <param name="taskListID">Task list ID</param>
		/// <returns>Notifications</returns>
		public static DataTable GetNotifications( string userToken, long? taskListID )
		{
			if ( userToken == null ) return null;

			using ( Command command = CreateCommand( "TaskList_GetNotificationDetails", userToken, true ) )
			{
				command.Parameters.Add( "TaskListID", taskListID );

				DataTable data = new DataTable();

				using ( IDataProvider provider = GetProvider() ) provider.Fill( data, command );

				DataView dataView = data.DefaultView;
				dataView.Sort = "DisplayName, Username";
				dataView.RowFilter = "Notify=1";

				return data;
			}
		}

		/// <summary>
		/// Get pending notifications
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <param name="taskListID">Optional task list ID</param>
		/// <param name="taskID">Optional task ID</param>
		/// <returns></returns>
		public static DataView GetPendingNotifications( string userToken, long? taskListID, long? taskID )
		{
			if ( userToken == null ) return null;

			DataSet data = new DataSet();

			using ( Command command = CreateCommand( "TaskList_GetNotifyPending", userToken, true ) )
			{
				command.Parameters.Add( "TaskListID", taskListID );
				command.Parameters.Add( "TaskID", taskID );

				TableMappingsDictionary mappings = new TableMappingsDictionary(
					"TaskListNotifyPending", "TaskListStatusNotifyPreferences", "TaskListNames" );

				using ( IDataProvider provider = GetProvider() ) provider.Fill( data, command, mappings );
			}

			data.Relations.Add(
				"TaskListNames_TaskListNotifyPending",
				data.Tables[ "TaskListNames" ].Columns[ "ID" ],
				data.Tables[ "TaskListNotifyPending" ].Columns[ "TaskListID" ] );

			data.Tables[ "TaskListNotifyPending" ].Columns[ "Selected" ].ReadOnly = false;
			data.Tables[ "TaskListNames" ].DefaultView.RowFilter = "Count(Child(TaskListNames_TaskListNotifyPending).ID)>0";

			return data.Tables[ "TaskListNames" ].DefaultView;
			/*
					// The SP doesn't return exactly what we want, so manually grab the name
					// TODO: Make SP return task list name in first table. then simplify this method

					DataTable pending = new DataTable();
					pending.PrimaryKey = new DataColumn[] { pending.Columns.Add( "TaskListID", typeof( long ) ) };
					pending.Columns.Add( "TaskListName" );
					pending.Columns.Add( "Count", typeof( int ) );

					DataTable names = data.Tables[ "TaskListNames" ];

					foreach ( DataRow row in data.Tables[ "TaskListNotifyPending" ].Rows )
					{
						long id = (long)row[ "TaskListID" ];
						DataRow nameRow = names.Rows.Find( id );
						string name = ( nameRow != null ) ? nameRow[ "Name" ].ToString() : "(Unknown)";

						DataRow pendingRow = pending.Rows.Find( id );

						if ( pendingRow == null )
						{
							pendingRow = pending.Rows.Add( new object[] { id, name, 1 } );
						}
						else
						{
							pendingRow[ "Count" ] = ( (int)pendingRow[ "Count" ] ) + 1;
						}
					}

					return pending;*/
		}
	}
}