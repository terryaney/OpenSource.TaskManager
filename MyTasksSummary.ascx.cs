using System;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using BenefitTechnologyResources.GeneralTaskList.WebService;
using System.Web.UI;
using System.Linq;

/// <summary>
///		Summary description for TaskListSummary.
/// </summary>
namespace BenefitTechnologyResources.GeneralTaskList
{
    public partial class MyTasksSummary : System.Web.UI.UserControl
    {
		public event EventHandler TaskListSelected;

        protected override void OnInit( EventArgs e )
        {
            base.OnInit( e );
            if ( Cache.Get( "summary" ) == null ) Cache.Insert( "summary", true );
        }

        protected void Page_Load( object sender, System.EventArgs e )
        {
            int pageSize = ConfigData.GetItemsPerPage( (string)Session[ "UserToken" ] );

            if ( pageSize > 0 )
            {
                summaryGrid.PageSize = pageSize;
                summaryGrid.AllowPaging = true;
            }
        }

		protected void status_ItemCommand( object sender, DataListCommandEventArgs e )
		{
			if ( TaskListSelected != null )
			{
				Session.Remove( "criteriaInitialized" );

				long taskListID = int.Parse( e.CommandName.ToString() );
				long statusValue = int.Parse( e.CommandArgument.ToString() );
				SelectedValue = taskListID;
				SelectedStatus = statusValue;

				TaskListSelected( this, new CommandEventArgs( "TaskListID", Convert.ToString( taskListID ) ) );
			}
		}

        protected void summaryGrid_RowCommand( object sender, GridViewCommandEventArgs e )
        {
            if ( e.CommandName == "Select" && TaskListSelected != null )
            {
                Session.Remove( "criteriaInitialized" );

                long taskListID = int.Parse( e.CommandArgument.ToString() ); //Convert.ToInt32( summaryGrid.DataKeys[ int.Parse( e.CommandArgument.ToString() ) ].Value );
				SelectedValue = taskListID;
				SelectedStatus = null;

				TaskListSelected( this, new CommandEventArgs( "TaskListID", Convert.ToString( taskListID ) ) );
            }
        }

        protected void summaryGrid_PreRender( object sender, EventArgs e )
        {
            foreach ( DataControlField field in summaryGrid.Columns )
            {
                if ( field.HeaderText.ToLower() == "workload" ) field.Visible = ShowWorkload;
            }
        }

        /// <summary>
        /// Gets current user
        /// </summary>
        private UserInformation CurrentUser
        {
            get { return (UserInformation)Session[ "CurrentUser" ]; }
        }

        /// <summary>
        /// Show workload?
        /// </summary>
        protected bool ShowWorkload
        {
            get { return CurrentUser.IsAdministrator && CurrentUser.CalculateHoursWorked; }
        }

		/// <summary>
		/// Gets or sets data source ID
		/// </summary>
		public string DataSourceID
		{
			get { return summaryGrid.DataSourceID; }
			set { summaryGrid.DataSourceID = value; }
		}

		public long? SelectedValue
		{
			get { return (long?)ViewState[ "TaskListID" ]; }
			set { ViewState[ "TaskListID" ] = value; }
		}

		public long? SelectedStatus
		{
			get { return (long?)ViewState[ "SelectedStatus" ]; }
			set { ViewState[ "SelectedStatus" ] = value; }
		}

		/// <summary>
		/// Get task list name
		/// </summary>
		/// <param name="container">Container</param>
		/// <returns>Task list name</returns>
		protected BenefitTechnologyResources.GeneralTaskList.TaskListData.TaskListSitesRow[] TaskListSiteLinks( object container )
		{
			var item = GetItem( container );

			return null;
/*			var siteRows = item.GetTaskListItemSitesRows().Select( sr => sr.TaskListSitesRow ).ToArray();

			// Legacy
			if ( siteRows.Length < 1 ) siteRows = new[] { item.TaskListNamesRow.TaskListSitesRow };

			return siteRows;*/
		}

		/// <summary>
		/// Get task list item
		/// </summary>
		/// <param name="container">Container</param>
		/// <returns>Task list item</returns>
		private TaskListData.TaskListItemsRow GetItem( object container )
		{
//			DataRowView rowView = (DataRowView)DataBinder.Eval( container, "DataItem" );
//			return ( rowView != null ) ? (TaskListData.TaskListItemsRow)rowView.Row : null;
			return null;
		}
	}
}