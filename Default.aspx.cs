using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using BenefitTechnologyResources.GeneralTaskList;
using BenefitTechnologyResources.GeneralTaskList.WebService;

namespace BenefitTechnologyResources.GeneralTaskList
{
	public partial class _Default : System.Web.UI.Page
	{
		private TaskList tl = new TaskList();

		protected override void OnLoad( EventArgs e )
		{
			base.OnLoad( e );

			var user = CurrentUser;
			/*		System.Diagnostics.Trace.WriteLine( string.Format( "BTRTM: {0} requested {1}",
						( user != null ) ? user.Username + " (" + user.DisplayName + ")" : "[Unknown user]",
						Request.RawUrl ) );
			*/
			filter.Visible = ( Request.QueryString[ "tid" ] == null );
			if ( Request.QueryString[ "summary" ] != null ) filter.FilterGroup = "Summary";
			if ( Request.QueryString[ "edit" ] != null ) tasks.EditIndex = 0;
			if ( !IsPostBack ) OnTaskListChanged( null );
		}

		private UserInformation CurrentUser
		{
			get { return (UserInformation)Session[ "CurrentUser" ]; }
		}

		/// <summary>
		/// Raise TaskListChanged event
		/// </summary>
		/// <param name="taskListID"></param>
		protected long? OnTaskListChanged( long? taskListID )
		{
			if ( taskListID == null && filter != null ) taskListID = filter.TaskList;

			Master.OnTaskListChanged( taskListID );

			return taskListID;
		}

		/// <summary>
		/// Filter refreshed
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">Event arguments</param>
		protected void filter_Refreshed( object sender, EventArgs e )
		{
			tasks_TasksChanged( sender, e );
			tasks.DataBind();
		}

		/// <summary>
		/// Filter criteria changed
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">Event arguments</param>
		protected void filter_CriteriaChanged( object sender, EventArgs e )
		{
			tasks_TasksChanged( sender, e );
			tasks.DataBind();
		}

		/// <summary>
		/// Tasks changed
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">Event arguments</param>
		protected void tasks_TasksChanged( object sender, EventArgs e )
		{
			Cache.Remove( "editCriteria" );
			Cache.Remove( "tasks" );

			OnTaskListChanged( e.GetCommandId() ?? filter.TaskList );
		}

		/// <summary>
		/// Task viewed
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">Event arguments</param>
		protected void tasks_TaskView( object sender, EventArgs e )
		{
			Session[ "taskID" ] = e.GetCommandId();
			view.SetActiveView( taskView );
			task.EditIndex = 0;
		}

		/// <summary>
		/// Task hidden
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">Event arguments</param>
		protected void task_TaskHide( object sender, EventArgs e )
		{
			Session.Remove( "taskID" );
			view.SetActiveView( tasksView );
		}

		/// <summary>r
		/// Get task list ID
		/// </summary>
		protected long TaskListID
		{
			get { return ( Session[ "TaskListID" ] is long ? (long)Session[ "TaskListID" ] : -1 ); }
		}
	}
}