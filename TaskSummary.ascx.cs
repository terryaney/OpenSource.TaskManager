//===========================================================================
// This file was modified as part of an ASP.NET 2.0 Web project conversion.
// The class name was changed and the class modified to inherit from the abstract base class 
// in file 'App_Code\Migrated\Stub_TaskSummary_ascx_cs.cs'.
// During runtime, this allows other classes in your web application to bind and access 
// the code-behind page using the abstract base class.
// The associated content page 'TaskSummary.ascx' was also modified to refer to the new class name.
// For more information on this code pattern, please refer to http://go.microsoft.com/fwlink/?LinkId=46995 
//===========================================================================
using System;
using System.Collections;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Collections.Specialized;
using BenefitTechnologyResources.GeneralTaskList.WebService;

namespace BenefitTechnologyResources.GeneralTaskList
{
	/// <summary>
	///		Summary description for TaskSummary.
	/// </summary>
	public partial class TaskSummary : UserControl
	{
		private bool showTaskListName = false;
		private bool compact = false;

		protected System.Web.UI.WebControls.Image imgCategoryIcon;

		protected void Page_Load(object sender, System.EventArgs e)
		{
			// Put user code to initialize the page here
		}

		/// <summary>
		/// Show task list name?
		/// </summary>
		public bool ShowTaskListName
		{
			get { return showTaskListName; }
			set { showTaskListName = value; }
		}

		/// <summary>
		/// Compact view?
		/// </summary>
		public bool Compact
		{
			get { return compact; }
			set { compact = value; }
		}

        protected UserInformation CurrentUser
        {
            get { return (UserInformation)Session[ "CurrentUser" ]; }
        }

		/// <summary>
		/// Get task list item
		/// </summary>
		/// <param name="container">Container</param>
		/// <returns>Task list item</returns>
		private TaskListData.TaskListItemsRow GetItem( object container )
		{
			DataRowView rowView = (DataRowView)DataBinder.Eval( container, "DataItem" );
			return ( rowView != null ) ? (TaskListData.TaskListItemsRow)rowView.Row : null;
		}

		/// <summary>
		/// Get task list name
		/// </summary>
		/// <param name="container">Container</param>
		/// <returns>Task list name</returns>
		protected string TaskListName( object container )
		{
			TaskListData.TaskListNamesRow nameRow = GetItem( container ).TaskListNamesRow;

			return ( nameRow != null ) ? nameRow.Name : null;
		}

		/// <summary>
		/// Get task list site links
		/// </summary>
		/// <param name="container">Container</param>
		/// <returns>Task list site links</returns>
		protected BenefitTechnologyResources.GeneralTaskList.TaskListData.TaskListSitesRow[] TaskListSiteLinks( object container )
		{
			var item = GetItem( container );
			var siteRows = item.GetTaskListItemSitesRows().Select( sr => sr.TaskListSitesRow ).ToArray();

			// Legacy
			if ( siteRows.Length < 1 ) siteRows = new[] { item.TaskListNamesRow.TaskListSitesRow };

			return siteRows;
		}

        /// <summary>
        /// Get task list name
        /// </summary>
        /// <param name="container">Container</param>
        /// <returns>Task list name</returns>
        protected string CategoryName( object container )
        {
            TaskListData.TaskListCategoriesRow catRow = GetItem( container ).TaskListCategoriesRow;

            return ( catRow != null ) ? catRow.Description : null;
        }

		/// <summary>
		/// Get task ID
		/// </summary>
		/// <param name="container"></param>
		/// <returns></returns>
		protected string TaskID( object container )
		{
			TaskListData.TaskListItemsRow item = GetItem( container );

			return item.ID.ToString();
		}

        /// <summary>
		/// Get subject
		/// </summary>
		/// <param name="container">Container</param>
		/// <returns>Subject</returns>
		protected string Subject( object container )
		{
			TaskListData.TaskListItemsRow item = GetItem( container );

			string subject = item.IsSubjectNull() ? "" : item.Subject;

			string startTag = item.TaskListStatusRow.StatusFontFlags;
			if ( startTag.Length > 0 ) subject = startTag + subject + "</Font>";

			return subject;
		}

		/// <summary>
		/// Get 'assigned to'
		/// </summary>
		/// <param name="container">Container</param>
		/// <returns>Assigned to</returns>
		protected string AssignedTo( object container )
		{
			TaskListData.TaskListItemsRow item = GetItem( container );
			TaskListData.TaskListUsersRow user = item.TaskListUsersRowByTaskListUsersTaskListItems1;

			if ( user == null ) return "";

			string name = user.IsDisplayNameNull() ? user.Username : user.DisplayName;

			return ( name != null && name.Trim().Length > 0 )
				? "[" + name + "]"
				: "";
		}

		/// <summary>
		/// Get task list URL
		/// </summary>
		/// <param name="container">Container</param>
		/// <returns>Task list URL</returns>
		protected string TaskListUrl( object container )
		{
			TaskListData.TaskListItemsRow item = GetItem( container );

			return ( item != null )
				? string.Format( "~/Default.aspx?tl={1}", Server.MapPath( "~/Default.aspx" ), item.TaskListID )
				: null;
		}

		/// <summary>
		/// Get direct task URL
		/// </summary>
		/// <param name="container">Container</param>
		/// <returns>Task URL</returns>
		protected string TaskUrl( object container )
		{
			TaskListData.TaskListItemsRow item = GetItem( container );

			return ( item != null )
				? string.Format( "~/Default.aspx?tl={1}&tid={2}", Server.MapPath( "~/Default.aspx" ), item.TaskListID, item.ID )
				: null;
		}

		/// <summary>
		/// Get mailto: with task in body
		/// </summary>
		/// <param name="container"></param>
		/// <returns></returns>
		protected string TaskEmail( object container )
		{
			TaskListData.TaskListItemsRow item = GetItem( container );

			if ( item == null ) return null;

			string subject = Server.HtmlDecode( item.Subject ).Replace( " ", "%20" ).Replace( "\"", "%22" ).Replace( "&", "%26" ).Replace( "#", "%23" );

			return string.Format( "mailto:?subject=Task: {0}&body=Task: {0}%0A{1}://{2}{3}Default.aspx?tl={4}%26tid={5}",
				subject,
				Request.Url.Scheme,
				Request.Url.Host,
				string.Join( "", Request.Url.Segments, 0, Request.Url.Segments.Length - 1 ),
				item.TaskListID,
				item.ID );
		}

		/// <summary>
		/// Get user name
		/// </summary>
		/// <param name="container">Container</param>
		/// <returns>User name</returns>
		protected string UserName( object container )
		{
			TaskListData.TaskListUsersRow user = GetItem( container ).TaskListUsersRowByTaskListUsersTaskListItems;

			if ( user == null ) return "(Unknown)";

			return user.IsDisplayNameNull() ? user.Username : user.DisplayName;
		}

		/// <summary>
		/// Get status
		/// </summary>
		/// <param name="container">Container</param>
		/// <returns>Status</returns>
		protected string Status( object container )
		{
			TaskListData.TaskListStatusRow status = GetItem( container ).TaskListStatusRow;

			return status.StatusDescription;
		}

		/// <summary>
		/// Get priority
		/// </summary>
		/// <param name="container">Container</param>
		/// <returns>Priority</returns>
		public static string Priority( long? priority )
		{
            string priorityText = TaskList.Priority( priority );

			return ( priorityText != null ) ? priorityText : "(None)";
		}

		/// <summary>
		/// Get priority
		/// </summary>
		/// <param name="container">Container</param>
		/// <returns>Priority</returns>
		protected string Priority( object container )
		{
			TaskListData.TaskListItemsRow item = GetItem( container );

			return Priority( !item.IsPriorityNull() ? (long?)item.Priority : null );
		}

		/// <summary>
		/// Get workload
		/// </summary>
		/// <param name="container">Container</param>
		/// <returns>Priority</returns>
		protected string Workload( object container )
		{
			TaskListData.TaskListItemsRow item = GetItem( container );

			return TaskList.Workload( !item.IsWorkloadNull() ? (long?)item.Workload : null );
		}

		/// <summary>
		/// Get priority
		/// </summary>
		/// <param name="container">Container</param>
		/// <returns>Priority</returns>
		protected string WorkloadTooltip( object container )
		{
			TaskListData.TaskListItemsRow item = GetItem( container );

			return ( !item.IsWorkloadNull() && item.Workload > 0 ) ? "More than one hour" : "Less than one hour";
		}

		/// <summary>
        /// Show total hours worked?
        /// </summary>
        /// <param name="container">Container</param>
        /// <returns>Show total hours worked?</returns>
        protected bool ShowHoursWorked( object container )
        {
            if ( !CurrentUser.IsAdministrator || !CurrentUser.CalculateHoursWorked ) return false;

            TaskListData.TaskListItemsRow item = GetItem( container );

            return !item.IsTotalHoursWorkedNull();
        }

		/// <summary>
		/// Get icon URL
		/// </summary>
		/// <param name="container">Container</param>
		/// <returns>URL</returns>
		protected string IconUrl( object container )
		{
			TaskListData.TaskListCategoriesRow category = GetItem( container ).TaskListCategoriesRow;

			return category.IconUrl;
		}

		/// <summary>
		/// Get task body
		/// </summary>
		/// <param name="container">Container</param>
		/// <returns>Body text</returns>
		protected string Body( object container )
		{
			return TaskList.FormatTaskText( Eval( "Body" ).ToString(), compact ? 3 : 10000, 3 );
//            return "Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...Test text...";
			return TaskList.FormatTaskText(
				Server.HtmlDecode( DataBinder.Eval( container, "DataItem.Body" ).ToString() ),
				compact ? 3 : 10000,
				3 );
		}

		/// <summary>
		/// The Date/Time the Task was created
		/// </summary>
		public string TodayDate( object dateObj )
		{
			DateTime date = (DateTime)dateObj;

			return ( DateTime.Today.Date.Equals( date.Date ) )
				? "Today @ " + date.ToShortTimeString()
				: date.ToString( "MM/dd/yy HH:mm:ss" );
		}

		/// <summary>
		/// Show detail?
		/// </summary>
		/// <param name="dataItem"></param>
		/// <returns></returns>
		protected bool ShowDescription( object container )
		{
			if ( !Compact ) return true;

			object status = DataBinder.Eval( container, "DataItem.Status" );

			DataSet data = TaskList.GetUserPreferences( (UserInformation)Session["CurrentUser"] );

			return ( data.Tables[ "TaskListStatusNotifyPreferences" ].Select(
				string.Format( "StatusID='{0}' AND EnhancedSummary=1", status ) ).Length > 0 );
		}
	}
}