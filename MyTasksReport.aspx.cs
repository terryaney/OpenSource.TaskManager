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
using BenefitTechnologyResources.GeneralTaskList.WebService;

namespace BenefitTechnologyResources.GeneralTaskList
{
	public partial class MyTasksReport : System.Web.UI.Page
	{
		private long lastBoundTaskListID = -1;
		private bool alternate = false;

		protected void Page_Load( object sender, EventArgs e )
		{
		}

		/// <summary>
		/// Alternating background colors
		/// </summary>
		protected void taskGrid_ItemDataBound( object sender, System.Web.UI.WebControls.DataListItemEventArgs e )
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

		/// <summary>
		/// Get user name
		/// </summary>
		protected string UserName
		{
			get
			{
				UserInformation user = (UserInformation)Session[ "CurrentUser" ];

				if ( Request.QueryString[ "uid" ] != null )
				{
					return new TaskList().GetUserItem( user, long.Parse( Request.QueryString[ "uid" ] ) ).DisplayName;
				}

				return user.DisplayName;
			}
		}
	}
}