using System;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

namespace BenefitTechnologyResources.GeneralTaskList
{
	/// <summary>
	///		Summary description for TaskListSummary.
	/// </summary>
	public partial class TaskListSummary : System.Web.UI.UserControl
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

		protected void summaryGrid_RowCommand( object sender, GridViewCommandEventArgs e )
		{
			if ( e.CommandName == "OpenTaskList" && TaskListSelected != null )
			{
				Session.Remove( "criteriaInitialized" );

				long taskListID = int.Parse( e.CommandArgument.ToString() );// Convert.ToInt32( summaryGrid.DataKeys[ int.Parse( e.CommandArgument.ToString() ) ].Value );

				TaskListSelected( this, new CommandEventArgs( "TaskListID", Convert.ToString( taskListID ) ) );
			}
		}

		/// <summary>
		/// Gets or sets the data source ID
		/// </summary>
		public string DataSourceID
		{
			get { return summaryGrid.DataSourceID; }
			set { summaryGrid.DataSourceID = value; }
		}
	}
}