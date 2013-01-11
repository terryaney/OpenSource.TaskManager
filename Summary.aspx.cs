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
	public partial class Summary : System.Web.UI.Page
	{
		protected void Page_Load( object sender, EventArgs e )
		{
			filter.Visible = ( Request.QueryString[ "tid" ] == null );
			if ( !IsPostBack ) OnTaskListChanged( null );
		}

		private UserInformation CurrentUser
		{
			get { return (UserInformation)Session[ "CurrentUser" ]; }
		}

		protected void lnkMyPreferences_Click( object sender, System.EventArgs e )
		{
			Response.Redirect( "Preferences.aspx" );
		}

		/// <summary>
		/// Criteria changed
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">Event arguments</param>
		protected void filter_CriteriaChanged( object sender, EventArgs e )
		{
			Cache.Remove( "editCriteria" );
			filter_Refreshed( sender, e );
			OnTaskListChanged( null );
		}

		/// <summary>
		/// Filter refreshed
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">Event arguments</param>
		protected void filter_Refreshed( object sender, EventArgs e )
		{
			Cache.Remove( "summary" );
			summary.DataBind();
		}

		/// <summary>
		/// Raise TaskListChanged event
		/// </summary>
		/// <param name="taskListID"></param>
		protected void OnTaskListChanged( long? taskListID )
		{
			if ( taskListID == null || taskListID <= -100 ) taskListID = filter.TaskList;

			Master.OnTaskListChanged( taskListID );
		}

		/// <summary>
		/// Task list selected
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		protected void summary_TaskListSelected( object sender, EventArgs e )
		{
			var taskListID = e.GetCommandId() ?? filter.TaskList;

			if ( taskListID <= -100 ) taskListID = filter.TaskList;

			Response.Redirect( string.Format( "Default.aspx?tl={0}&summary=1", taskListID ) );
		}
	}
}