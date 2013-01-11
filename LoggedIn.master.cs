using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Text.RegularExpressions;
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
	public partial class LoggedIn : System.Web.UI.MasterPage
	{
		//Our web service
		private TaskList tl = new TaskList();
		private Regex tlRegex = new Regex( "tl=[0-9]*", RegexOptions.Compiled );

		private UserInformation CurrentUser
		{
			get { return (UserInformation)Session[ "CurrentUser" ]; }
		}

		protected void Page_Load( object sender, EventArgs e )
		{
		}

		protected void SelectMenuItem( MenuItemCollection items )
		{
			foreach ( MenuItem item in items )
			{
				item.Selected = string.Equals( item.NavigateUrl, Page.AppRelativeVirtualPath, StringComparison.OrdinalIgnoreCase );

				if ( item.ChildItems.Count > 0 ) SelectMenuItem( item.ChildItems );
			}
		}
		/*
			protected void SelectMenuItem( TreeNodeCollection nodes )
			{
				foreach ( TreeNode node in nodes )
				{
					node.Selected = string.Equals( node.NavigateUrl, Page.AppRelativeVirtualPath, StringComparison.OrdinalIgnoreCase );

					if ( node.ChildNodes.Count > 0 ) SelectMenuItem( node.ChildNodes );
				}
			}*/

		protected override void OnPreRender( EventArgs e )
		{
			if ( CurrentUser == null ) return;

			managerMenu.Visible = ( CurrentUser.IsManager && !CurrentUser.IsAdministrator );
			adminMenu.Visible = CurrentUser.IsAdministrator;
			notifications.Visible = ( TaskListID.HasValue && TaskListID >= 0 );

			if ( menu.Visible ) SelectMenuItem( menu.Items );
			if ( managerMenu.Visible ) SelectMenuItem( managerMenu.Items );
			if ( adminMenu.Visible ) SelectMenuItem( adminMenu.Items );

			// Lazy hack - Replace 'Create task' URL
			if ( TaskListID.HasValue && TaskListID.Value >= 0 )
			{
				string tl = string.Format( "?tl={0}", TaskListID );
				SetTargetList( menu.FindItem( "tasks/detail" ) );
				SetTargetList( menu.FindItem( "tasks/summary" ) );
				SetTargetList( menu.FindItem( "tasks/report" ) );
				SetTargetList( menu.FindItem( "actions/createTask" ) );
				SetTargetList( managerMenu.FindItem( "admin/manageTaskList" ) );
				SetTargetList( adminMenu.FindItem( "admin/manageTaskList" ) );
			}

			base.OnPreRender( e );
		}

		private void SetTargetList( MenuItem item )
		{
			string param = string.Format( "tl={0}", TaskListID );
			Match match = tlRegex.Match( item.NavigateUrl );

			item.NavigateUrl = ( match.Captures.Count > 0 )
				? tlRegex.Replace( item.NavigateUrl, param )
				: item.NavigateUrl + ( item.NavigateUrl.Contains( "?" ) ? "&" : "?" ) + param;
		}

		public void OnTaskListChanged( long? taskListID )
		{
			//		long? old = TaskListID;
			TaskListID = taskListID;
			pending.DataBind();
			//		notifications.DataBind();
		}

		/// <summary>
		/// Get task list ID
		/// </summary>
		public long? TaskListID
		{
			get { return (long?)Session[ "TaskListID" ]; }
			set { Session[ "TaskListID" ] = value; }
		}

		protected void pending_Changed( object sender, EventArgs e )
		{
		}
	}
}