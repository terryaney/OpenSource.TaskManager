using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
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
	public partial class PendingNotifications : System.Web.UI.UserControl
	{
		public event EventHandler Changed;
		private DataTable selections = null;

		protected void Page_Load( object sender, EventArgs e )
		{
		}

		/// <summary>
		/// Current user
		/// </summary>
		private UserInformation CurrentUser
		{
			get { return (UserInformation)Session[ "CurrentUser" ]; }
		}

		/// <summary>
		/// Handle notification click
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">Event arguments</param>
		protected void notifications_RowCommand( object sender, GridViewCommandEventArgs e )
		{
			/*        object key = Convert.ToInt64( e.CommandArgument );

					new TaskList().FlushNotifications( CurrentUser, Convert.ToInt32( key ) );
					notifications.DataBind();*/
		}

		protected void send_Click( object sender, EventArgs e )
		{
			TaskList tl = new TaskList();

			foreach ( DataRow row in GetSelections().Select( "Selected=1" ) )
			{
				tl.FlushNotifications( CurrentUser, (long)row[ "TaskListID" ], null, (long?)row[ "ID" ] );
			}

			OnChanged( sender, e );
		}

		protected void delete_Click( object sender, EventArgs e )
		{
			DataTable selections = GetSelections();

			foreach ( DataRow row in selections.Select( "Selected=1" ) )
			{
				row.Delete();
			}

			new TaskList().GenericUpdate( selections, "*", "TaskListNotifyPending" );

			OnChanged( sender, e );
		}

		/*    protected void test_Click( object sender, EventArgs e )
			{
				DataTable data = GetSelections();
				data.DefaultView.RowFilter = "Selected=1";
				testSelect.DataSource = data.DefaultView;
				testSelect.DataBind();
			}*/

		protected DataTable GetSelections()
		{
			if ( selections == null )
			{
				DataView listView = (DataView)notificationData.Select();
				selections = listView.DataViewManager.DataSet.Tables[ "TaskListNotifyPending" ];

				foreach ( RepeaterItem list in notifications.Items )
				{
					GridView items = (GridView)list.FindControl( "items" );

					foreach ( GridViewRow item in items.Rows )
					{
						CheckBox checkbox = (CheckBox)item.FindControl( "checked" );
						selections.Rows.Find( items.DataKeys[ item.DataItemIndex ].Value )[ "Selected" ] = checkbox.Checked;
					}
				}

				selections.AcceptChanges();
			}

			return selections;
		}

		protected void OnChanged( object sender, EventArgs e )
		{
			notifications.DataBind();
			if ( Changed != null ) Changed( sender, e );
		}

		public override void DataBind()
		{
			// Make sure we pre-cache any selections before databinding overwrites them
			GetSelections();
			base.DataBind();
		}
	}
}