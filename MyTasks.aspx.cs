using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using BenefitTechnologyResources.GeneralTaskList;
using BenefitTechnologyResources.GeneralTaskList.WebService;

namespace BenefitTechnologyResources.GeneralTaskList
{
	public partial class MyTasks : System.Web.UI.Page
	{
		protected void Page_Load( object sender, EventArgs e )
		{
			var user = CurrentUser;
			/*		System.Diagnostics.Trace.WriteLine( string.Format( "BTRTM: {0} requested {1}",
						( user != null ) ? user.Username + " (" + user.DisplayName + ")" : "[Unknown user]",
						Request.RawUrl ) );*/

			if ( Request.QueryString[ "tl" ] != null )
			{
				long taskListID = long.Parse( Request.QueryString[ "tl" ] );
				SetHeading( taskListID );

				view.SetActiveView( detailView );
				OnTaskListChanged( taskListID );
			}
			else OnTaskListChanged( null );
		}

		protected UserInformation CurrentUser
		{
			get { return (UserInformation)Session[ "CurrentUser" ]; }
		}

		protected void lnkMyPreferences_Click( object sender, System.EventArgs e )
		{
			Response.Redirect( "Preferences.aspx" );
		}

		/// <summary>
		/// Tasks changed
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">Event arguments</param>
		protected void tasks_TasksChanged( object sender, EventArgs e )
		{
			OnTaskListChanged( e.GetCommandId() );
		}

		/// <summary>
		/// Raise TaskListChanged event
		/// </summary>
		/// <param name="taskListID"></param>
		protected void OnTaskListChanged( long? taskListID )
		{
			Master.OnTaskListChanged( taskListID );
		}

		protected void summary_TaskListSelected( object sender, EventArgs e )
		{
			var taskListID = e.GetCommandId();

			SetHeading( taskListID );
			view.SetActiveView( detailView );
			OnTaskListChanged( taskListID );

			//		Response.Redirect( string.Format( "MyTasks.aspx?tl={0}", taskListID ) );
		}

		protected void showSummary_Click( object sender, EventArgs e )
		{
			SetHeading( null );
			view.SetActiveView( summaryView );
		}

		private void SetHeading( long? taskListID )
		{
			if ( taskListID.HasValue )
			{
				var nameData = CriteriaData.GetTaskListNames( (string)Session[ "UserToken" ], null, taskListID );
				var nameInfo = nameData.Tables[ "TaskList" ].Rows.Cast<DataRow>().FirstOrDefault();

				if ( nameInfo != null )
				{
					taskListName.InnerText = nameInfo[ "TaskListName" ].ToString();

					var sites = nameData.Tables[ "Sites" ];

					if ( sites != null )
					{
						taskListSiteLinks.InnerHtml = string.Concat(
							sites.Rows.Cast<DataRow>().Select( r => string.Format(
								"<div><a href=\"https://{0}\" onclick=\"window.open('https://{0}','_blank'); return false;\">{1}</a></div>",
								r[ "Url" ], r[ "Name" ] ) ) );
					}
				}
			}
			else
			{
				taskListName.InnerText = null;
				taskListSiteLinks.InnerText = null;
			}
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
			view.SetActiveView( detailView );
		}

		/// <summary>
		/// Refreshed
		/// </summary>
		protected void refresh_Click( object sender, EventArgs e )
		{
			view.GetActiveView().DataBind();
		}

		/// <summary>
		/// Get print URL
		/// </summary>
		protected string PrintUrl
		{
			get
			{
				return string.Format( "MyTasksReport.aspx?uid={0}{1}",
					assigned.SelectedValue,
					( view.GetActiveView() == summaryView ) ? "" : "&tl=" + summary.SelectedValue.ToString() );
			}
		}
	}
}