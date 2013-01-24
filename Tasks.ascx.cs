using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Caching;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Web.UI;
using System.Collections.Generic;
using BenefitTechnologyResources.GeneralTaskList.WebService;

namespace BenefitTechnologyResources.GeneralTaskList
{
    /// <summary>
    ///		Summary description for Tasks.
    /// </summary>
    public partial class Tasks : System.Web.UI.UserControl
    {
        public event EventHandler TasksChanged;
		public event EventHandler TaskView;
		public event EventHandler TaskHide;

        private long lastBoundTaskListID = -1;
        private bool alternate = false;

        protected override void OnInit( EventArgs e )
        {
            base.OnInit( e );
            if ( Cache.Get( "tasks" ) == null ) Cache.Insert( "tasks", true );
        }

        protected void Page_Load( object sender, System.EventArgs e )
        {
            int pageSize = ConfigData.GetItemsPerPage( (string)Session[ "UserToken" ] );

            if ( pageSize > 0 )
            {
                taskGrid.PageSize = pageSize;
                taskGrid.AllowPaging = true;
            }
/*
			var roles = ConfigData.GetUserRoles( (string)Session[ "UserToken" ] );
			canTake = ( roles.Select( "CanTake=1" ).Length > 0 );
			canApprove = ( roles.Select( "CanApprove=1" ).Length > 0 );*/
		}

        /// <summary>
        /// Get/set task list ID
        /// </summary>
        public long TaskListID
        {
            get { return ( Session[ "TaskListID" ] is long ) ? (long)Session[ "TaskListID" ] : -1; }
        }

        /// <summary>
        /// Current user
        /// </summary>
        private UserInformation CurrentUser
        {
            get { return (UserInformation)Session[ "CurrentUser" ]; }
        }

		private List<long> DetailedTasks
		{
			get
			{
				List<long> detailedTasks = Session[ "DETAILEDTASKS" ] as List<long>;

				if ( detailedTasks == null )
				{
					detailedTasks = new List<long>();
					Session[ "DETAILEDTASKS" ] = detailedTasks;
				}

				return detailedTasks;
			}
		}

		protected bool ShowDetail( long taskID )
		{
			return DetailedTasks.BinarySearch( taskID ) >= 0;
		}

		protected void ToggleDetail( long taskID )
		{
			List<long> detailedTasks = DetailedTasks;
			int pos = detailedTasks.BinarySearch( taskID );

			if ( pos >= 0  )
			{
				detailedTasks.RemoveAt( pos );
			}
			else
			{
				detailedTasks.Add( taskID );
				detailedTasks.Sort();
			}
		}

/*		protected long? DetailedTask
		{
			get { return (long?)ViewState[ "DETAILEDTASK" ]; }
			set { ViewState[ "DETAILEDTASK" ] = value; }
		}
*/
        /// <summary>
        /// Can take task?
        /// </summary>
        /// <param name="dataItem"></param>
        /// <returns></returns>
        protected bool CanTake( object dataItem )
        {
            TaskListData.TaskListItemsRow item = ( (TaskListData.TaskListItemsRow)( (DataRowView)dataItem ).Row );

            return item.Status != 1			// 1 = Closed; hard-coded hack
				&& item.Status != 4			// 4 = Review; hard-coded hack
                && ( item.IsAssignedUserIDNull()
                 || item.AssignedUserID != CurrentUser.UserID
                 || item.Status != 3 );		// 3 = In progress; hard-coded hack
        }

        /// <summary>
        /// Can review task?
        /// </summary>
        /// <param name="dataItem"></param>
        /// <returns></returns>
        protected bool CanReview( object dataItem )
        {
            TaskListData.TaskListItemsRow item = ( (TaskListData.TaskListItemsRow)( (DataRowView)dataItem ).Row );

            return item.Status == 3			// 1 = In progress; hard-coded hack
                && !item.IsAssignedUserIDNull()
                && item.AssignedUserID == CurrentUser.UserID;
        }

		/// <summary>
		/// Can publish to live?
		/// </summary>
		/// <param name="dataItem"></param>
		/// <returns></returns>
		protected bool CanPublish( object dataItem )
		{
			TaskListData.TaskListItemsRow item = ( (TaskListData.TaskListItemsRow)( (DataRowView)dataItem ).Row );

			return item.Status == 4;			// 1 = Review; hard-coded hack
		}

		/// <summary>
		/// Can close?
		/// </summary>
		/// <param name="dataItem"></param>
		/// <returns></returns>
		protected bool CanClose( object dataItem )
		{
			TaskListData.TaskListItemsRow item = ( (TaskListData.TaskListItemsRow)( (DataRowView)dataItem ).Row );

			return item.Status == 4;			// 4 = Review; hard-coded hack
		}

		/// <summary>
		/// Can start work?
		/// </summary>
		/// <param name="dataItem"></param>
		/// <returns></returns>
		protected bool CanStart( object dataItem )
		{
			return !CanStop( dataItem );
		}

		/// <summary>
		/// Can start work?
		/// </summary>
		/// <param name="dataItem"></param>
		/// <returns></returns>
		protected bool CanStop( object dataItem )
		{
			TaskListData.TaskListItemsRow item = ( (TaskListData.TaskListItemsRow)( (DataRowView)dataItem ).Row );

			return TaskProvider.CanStopWork( CurrentUser.UserID, item.ID );
		}

		/// <summary>
		/// Can toggle workload?
		/// </summary>
		/// <param name="dataItem">The data item.</param>
		/// <returns>
		/// 	<c>true</c> if this instance [can toggle workload] the specified data item; otherwise, <c>false</c>.
		/// </returns>
		protected bool CanToggleWorkload( object dataItem )
		{
			TaskListData.TaskListItemsRow item = ( (TaskListData.TaskListItemsRow)( (DataRowView)dataItem ).Row );

			return ShowHoursWorked
				&& item.Status != 1				// 1 = Closed; hard-coded hack
				&& item.Status != 4;			// 4 = Review; hard-coded hack
		}

		/// <summary>
		/// Toggle workload
		/// </summary>
		/// <param name="dataItem"></param>
		/// <returns></returns>
		protected string ToggleWorkload( object dataItem )
		{
			TaskListData.TaskListItemsRow item = ( (TaskListData.TaskListItemsRow)( (DataRowView)dataItem ).Row );

			// Assume workload is either 0 or 1 and just toggle it
			long workload = item.IsWorkloadNull() ? 1 : ( item.Workload == 0 ? 1 : 0 );

			return TaskList.Workload( workload );
		}

        /// <summary>
        /// Get task list name
        /// </summary>
        /// <param name="dataItem">Data item</param>
        /// <returns>Task list name</returns>
        protected string GetTaskListName( object dataItem )
        {
            TaskListData.TaskListItemsRow item = (TaskListData.TaskListItemsRow)( (DataRowView)dataItem ).Row;

            return ( item != null ) ? item.TaskListNamesRow.Name : null;
        }

        /// <summary>
        /// Show hours worked?
        /// </summary>
        protected bool ShowHoursWorked
        {
            get { return CurrentUser.CalculateHoursWorked; }
        }

        /// <summary>
        /// Raise TasksChanged event
        /// </summary>
        protected void OnTasksChanged( long? taskListID )
        {
            if ( TasksChanged != null ) TasksChanged( this, new CommandEventArgs( "TaskListID", Convert.ToString( taskListID ) ) );
        }

        protected TaskListData.TaskListItemsRow GetItem( long? key )
        {
            TaskListData.TaskListItemsDataTable data = TasksData.GetTasks(
                (string)Session[ "UserToken" ], key, null, null, null, null, null, null, null, null );

            return ( data != null && data.Count > 0 )
                ? (TaskListData.TaskListItemsRow)data[ 0 ]
                : null;
        }

        protected void taskGrid_RowCommand( object sender, GridViewCommandEventArgs e )
        {
            switch ( e.CommandName )
            {
                case "EditTask":
                    {
						try
						{
							long taskID = long.Parse( e.CommandArgument.ToString() );

							if ( CurrentUser.FullPageTaskView )
							{
								if ( TaskView != null ) TaskView( this, new CommandEventArgs( "View", Convert.ToString( taskID ) ) );
							}
							else
							{
								for ( int index = 0; index < taskGrid.DataKeys.Count; ++index )
								{
									if ( taskGrid.DataKeys[ index ].Value.Equals( taskID ) )
									{
										taskGrid.EditIndex = index;
										break;
									}
								}

								OnTasksChanged( GetItem( long.Parse( e.CommandArgument.ToString() ) ).TaskListID );
							}
						}
						catch ( Exception ex )
						{
							System.Diagnostics.Trace.WriteLine( "BTRTM ERROR: EditTask - " + ex.Message + ex.StackTrace );
							throw;
						}

                        break;
                    }

                case "Cancel":
                    {
						long taskID = long.Parse( e.CommandArgument.ToString() );

						if ( TaskHide != null ) TaskHide( this, new CommandEventArgs( "View", Convert.ToString( taskID ) ) );

                        OnTasksChanged( null );
                        break;
                    }

                case "SaveTask":
                case "DeleteTask":
                case "CancelTask":
                    {
                        taskGrid.EditIndex = -1;

                        // Raise 'TasksChanged' event as some controls might have context based on currently edited task
                        OnTasksChanged( null );

                        break;
                    }

                case "TakeTask":
                    {
						long taskID = long.Parse( e.CommandArgument.ToString() );
						if ( !ShowDetail( taskID ) ) ToggleDetail( taskID );
                        TakeTask( GetItem( taskID ) );
                        break;
                    }

                case "ReviewTask":
                    {
						var taskEdit = ( e.CommandSource as Control ).FindControl( "taskEdit" ) as TaskEditor;

						if ( taskEdit != null ) taskEdit.Save();

                        ReviewTask( GetItem( long.Parse( e.CommandArgument.ToString() ) ) );
                        break;
                    }

				case "PublishTask":
					{
						PublishTask( GetItem( long.Parse( e.CommandArgument.ToString() ) ) );
						break;
					}

				case "CloseTask":
					{
						CloseTask( GetItem( long.Parse( e.CommandArgument.ToString() ) ) );
						break;
					}

				case "StartWork":
					{
						long taskID = long.Parse( e.CommandArgument.ToString() );
						TaskProvider.StartWork( CurrentUser.UserID, taskID, TimeSpan.FromMinutes( 30 ) );
						OnTasksChanged( null );
						taskGrid.DataBind();
						break;
					}

				case "StopWork":
					{
						long taskID = long.Parse( e.CommandArgument.ToString() );
						TaskProvider.StopWork( CurrentUser.UserID, taskID, null );
						OnTasksChanged( null );
						taskGrid.DataBind();
						break;
					}

				case "ToggleTaskWorkload":
					{
						ToggleTaskWorkload( GetItem( long.Parse( e.CommandArgument.ToString() ) ) );
						break;
					}

				case "ToggleCompact":
					{
						long taskID = long.Parse( e.CommandArgument.ToString() );
						ToggleDetail( taskID );
//						DetailedTask = ( DetailedTask != taskID ) ? (long?)taskID : null;
						taskGrid.DataBind();
						break;
					}
            }
        }

        /// <summary>
        /// Take task
        /// </summary>
        /// <param name="item">Task list item</param>
        private void TakeTask( TaskListData.TaskListItemsRow item )
        {
			ModifyTask( item, delegate( TaskListItem ti )
			{
				// ti.Body += "\n\n" + TaskList.GetTimeStamp();
				ti.AssignedUserID = CurrentUser.UserID;
				ti.StatusValue = 3;	// In progress (hard-coded hack)
				ti.StatusName = "In Progress";
				TaskProvider.StartWork( CurrentUser.UserID, ti.ID, TimeSpan.FromMinutes( 30 ) );
				return false;
			} );
        }

        /// <summary>
        /// Review task
        /// </summary>
        /// <param name="item">Task list item</param>
        private void ReviewTask( TaskListData.TaskListItemsRow item )
        {
			ModifyTask( item, delegate( TaskListItem ti )
			{
				ti.Body += "\n\n" + TaskList.GetTimeStamp() + "\nDone.";
				ti.AssignedUserID = CurrentUser.UserID;
				ti.StatusValue = 4;	// Review (hard-coded hack)
				ti.StatusName = "Review";
				TaskProvider.StopWork( CurrentUser.UserID, ti.ID, null );
				return true;
			} );
        }

		/// <summary>
		/// Publish task
		/// </summary>
		/// <param name="item">Task list item</param>
		private void CloseTask( TaskListData.TaskListItemsRow item )
		{
			ModifyTask( item, delegate( TaskListItem ti )
			{
				ti.Body += "\n\n" + TaskList.GetTimeStamp() + "\nClosed.";
				ti.StatusValue = 1;	// Publish to Live (hard-coded hack)
				ti.StatusName = "Closed";
				return true;
			} );
		}

		/// <summary>
		/// Publish task
		/// </summary>
		/// <param name="item">Task list item</param>
		private void PublishTask( TaskListData.TaskListItemsRow item )
		{
			ModifyTask( item, delegate( TaskListItem ti )
			{
				ti.Body += "\n\n" + TaskList.GetTimeStamp() + "\nPlease publish Live.";
				ti.StatusValue = 7;	// Publish to Live (hard-coded hack)
				ti.StatusName = "Publish to Live";
				return true;
			} );
		}

		/// <summary>
		/// Toggle workload
		/// </summary>
		/// <param name="item">Task list item</param>
		private void ToggleTaskWorkload( TaskListData.TaskListItemsRow item )
		{
			ModifyTask( item, delegate( TaskListItem ti )
			{
				ti.Workload = ( ti.Workload != 0 ? 0 : 1 );
				return false;
			} );
		}

		/// <summary>
		/// Publish task
		/// </summary>
		/// <param name="item">Task list item</param>
		private void ModifyTask( TaskListData.TaskListItemsRow item, Func<TaskListItem, bool> action )
		{
			if ( action != null )
			{
				var tl = new TaskList();
				var ti = tl.GetTaskListItem( CurrentUser, (long)item.ID, (long)item.TaskListID );

				if ( ti != null )
				{
					tl.Modify( CurrentUser, ti, ti.TaskListID, action( ti ) );
				}

				taskGrid.EditIndex = -1;
				OnTasksChanged( null );
				taskGrid.DataBind();
			}
		}

        protected void taskGrid_RowDataBound( object sender, GridViewRowEventArgs e )
        {
            if ( e.Row.RowType == DataControlRowType.DataRow )
            {
                TaskListData.TaskListItemsRow task = (TaskListData.TaskListItemsRow)( (DataRowView)e.Row.DataItem ).Row;

                if ( TaskListID < 0 && lastBoundTaskListID != -1 && task.TaskListID != lastBoundTaskListID )
                {
                    alternate = !alternate;
                }

                e.Row.CssClass = ( alternate ? "alternatingTask" : "task" )
                    + ( ( e.Row.RowState & DataControlRowState.Edit ) != 0 ? " selected" : null );
                lastBoundTaskListID = task.TaskListID;

                if ( TaskListID >= 0 ) alternate = !alternate;
            }
        }

		/// <summary>
		/// Gets or sets the data source ID
		/// </summary>
		public string DataSourceID
		{
			get { return taskGrid.DataSourceID; }
			set { taskGrid.DataSourceID = value; }
		}

		/// <summary>
		/// Gets or sets the currently editing item index
		/// </summary>
		public int EditIndex
		{
			get { return taskGrid.EditIndex; }
			set { taskGrid.EditIndex = value; }
		}

		protected override void OnPreRender( EventArgs e )
		{
			base.OnPreRender( e );

			if ( TaskListID >= 0 )
			{
				var namesData = CriteriaData.GetTaskListNames( (string)Session[ "UserToken" ], null, TaskListID );
				var list = namesData.Tables[ "TaskList" ].Rows.Cast<DataRow>().FirstOrDefault();

				billingInfoWarning.Visible = ( list != null && (int)list[ "RequiresBillingInfo" ] != 0 ) && CurrentUser.IsAdministrator;
				billingInfoLink.NavigateUrl = "ManageTaskList.aspx?tl=" + TaskListID.ToString();
			}
		}
    }
}