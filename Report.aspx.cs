using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using BenefitTechnologyResources.GeneralTaskList.WebService;

namespace BenefitTechnologyResources.GeneralTaskList
{
	/// <summary>
	/// Summary description for Report.
	/// </summary>
	public partial class Report : System.Web.UI.Page
	{
		private long lastBoundTaskListID = -1;
		private bool alternate = false;

		protected void Page_Load(object sender, System.EventArgs e)
		{
		}

        protected void taskData_Selecting( object sender, ObjectDataSourceSelectingEventArgs e )
        {
            UserInformation currentUser = (UserInformation)Session[ "CurrentUser" ];
            e.InputParameters[ "taskListID" ] = new TaskList().GetStartupTaskListID( currentUser );
        }

		protected void taskGrid_ItemDataBound(object sender, System.Web.UI.WebControls.DataListItemEventArgs e)
		{
			if ( e.Item.ItemType != ListItemType.Header && e.Item.ItemType != ListItemType.Footer )
			{
				TaskListData.TaskListItemsRow task = (TaskListData.TaskListItemsRow)( (DataRowView)e.Item.DataItem ).Row;

				if ( lastBoundTaskListID != -1 && task.TaskListID != lastBoundTaskListID )
				{
					alternate = !alternate;
				}

				e.Item.CssClass = alternate ? "alternatingTask" : "task";
				lastBoundTaskListID = task.TaskListID;
			}		
		}
	}
}