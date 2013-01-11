using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

namespace BenefitTechnologyResources.GeneralTaskList
{
	public partial class AdminReport : System.Web.UI.Page
	{
		protected void Page_Load( object sender, EventArgs e )
		{

		}

		protected void report_CriteriaChanged( object sender, EventArgs e )
		{
			OnTaskListChanged( null );
		}

		/// <summary>
		/// Raise TaskListChanged event
		/// </summary>
		/// <param name="taskListID"></param>
		protected void OnTaskListChanged( long? taskListID )
		{
			if ( taskListID == null || taskListID <= -100 ) taskListID = report.TaskListID;

			Master.OnTaskListChanged( taskListID );
		}
	}
}