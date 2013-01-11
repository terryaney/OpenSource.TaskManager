using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.IO;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using BenefitTechnologyResources.GeneralTaskList;
using ICSharpCode.SharpZipLib.Zip;
using BenefitTechnologyResources.GeneralTaskList.WebService;

namespace BenefitTechnologyResources.GeneralTaskList
{
	public partial class TaskReport : System.Web.UI.UserControl
	{
		public event EventHandler CriteriaChanged;

		private long lastBoundTaskListID = -1;
		private bool alternate = false;

		protected void Page_Load( object sender, EventArgs e )
		{
			int pageSize = ConfigData.GetItemsPerPage( (string)Session[ "UserToken" ] );

			if ( pageSize > 0 )
			{
				taskGrid.PageSize = pageSize;
				taskGrid.AllowPaging = true;
			}
		}

		protected void taskGrid_RowDataBound( object sender, GridViewRowEventArgs e )
		{
			//		if ( e.Row.RowType != DataControlRowType.Header && e.Row.RowType != DataControlRowType.Footer )
			if ( e.Row.DataItem != null )
			{
				TaskListData.TaskListItemsRow task = (TaskListData.TaskListItemsRow)( (DataRowView)e.Row.DataItem ).Row;

				if ( lastBoundTaskListID != -1 && task.TaskListID != lastBoundTaskListID )
				{
					alternate = !alternate;
				}

				e.Row.CssClass = alternate ? "alternatingTask" : "task";
				lastBoundTaskListID = task.TaskListID;
			}
		}

		/// <summary>
		/// Get task
		/// </summary>
		/// <param name="dataItem">Data item</param>
		/// <returns>Task</returns>
		protected TaskListData.TaskListItemsRow Item( object dataItem )
		{
			return (TaskListData.TaskListItemsRow)( (DataRowView)dataItem ).Row;
		}

		/// <summary>
		/// Get subject
		/// </summary>
		/// <param name="dataItem">Data item</param>
		/// <returns>Subject</returns>
		protected string Subject( object dataItem )
		{
			TaskListData.TaskListItemsRow item = Item( dataItem );

			string subject = item.IsSubjectNull() ? "" : item.Subject;

			string startTag = item.TaskListStatusRow.StatusFontFlags;
			if ( startTag.Length > 0 ) subject = startTag + subject + "</Font>";

			return subject;
		}

		/// <summary>
		/// Get URL
		/// </summary>
		/// <param name="dataItem">Data item</param>
		/// <returns>URL</returns>
		protected string Url( object dataItem )
		{
			TaskListData.TaskListItemsRow item = Item( dataItem );

			return string.Format( "~/Default.aspx?tl={0}&tid={1}", item.TaskListID, item.ID );
		}

		/// <summary>
		/// Get task list name
		/// </summary>
		/// <param name="dataItem">Data item</param>
		/// <returns>Task list name</returns>
		protected string TaskListName( object dataItem )
		{
			return Item( dataItem ).TaskListNamesRow.Name;
		}

		/// <summary>
		/// Get status
		/// </summary>
		/// <param name="dataItem">Data item</param>
		/// <returns>Status</returns>
		protected string Status( object dataItem )
		{
			return Item( dataItem ).TaskListStatusRow.StatusDescription;
		}

		/// <summary>
		/// Get category
		/// </summary>
		/// <param name="dataItem">Data item</param>
		/// <returns>Category</returns>
		protected string Category( object dataItem )
		{
			return Item( dataItem ).TaskListCategoriesRow.Description;
		}

		/// <summary>
		/// Get priority
		/// </summary>
		/// <param name="dataItem">Data item</param>
		/// <returns>Priority</returns>
		protected string Priority( object dataItem )
		{
			TaskListData.TaskListItemsRow item = Item( dataItem );
			return TaskList.Priority( item != null && !item.IsPriorityNull() ? (long?)item.Priority : null );
		}

		/// <summary>
		/// Get assigned
		/// </summary>
		/// <param name="dataItem">Data item</param>
		/// <returns>Assigned</returns>
		protected string Assigned( object dataItem )
		{
			TaskListData.TaskListItemsRow item = Item( dataItem );

			if ( item == null ) return null;

			TaskListData.TaskListUsersRow user = item.TaskListUsersRowByTaskListUsersTaskListItems1;

			return ( user != null ) ? user.UIName : null;
		}

		/// <summary>
		/// Criteria changed
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">Event arguments</param>
		protected void filter_CriteriaChanged( object sender, EventArgs e )
		{
			Cache.Remove( "editCriteria" );
			Cache.Remove( "summary" );

			if ( CriteriaChanged != null ) CriteriaChanged( this, e );
		}

		public long TaskListID
		{
			get { return filter.TaskList; }
		}

		/// <summary>
		/// Filter refreshed
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">Event arguments</param>
		protected void filter_Refreshed( object sender, EventArgs e )
		{
			Cache.Remove( "summary" );
			taskGrid.DataBind();
		}

		/// <summary>
		/// Download results as CSV
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">Event arguments</param>
		protected void downloadCSV_Click( object sender, EventArgs e )
		{
			DataView results = (DataView)taskData.Select();

			Response.ContentType = "text/csv"; // "application/zip";
			Response.AppendHeader(
				"content-disposition",
				"attachment; filename=BTR Task Manager Report.csv" );	// .zip
			Response.Flush();

			/*		using ( ZipOutputStream zip = new ZipOutputStream( Response.OutputStream ) )
					{
						zip.PutNextEntry( new ZipEntry( "Report.csv" ) );
			*/
			using ( StreamWriter writer = new StreamWriter( Response.OutputStream /*zip*/ ) )
			{
				writer.WriteLine( "ID,Subject,List,Status,Category,Priority,Assigned" );

				foreach ( DataRowView row in results )
				{
					if ( !Response.IsClientConnected ) break;

					writer.WriteLine( string.Format( "{0},{1},{2},{3},{4},{5},{6}",
						row[ "ID" ],
						row[ "Subject" ],
						TaskListName( row ),
						Status( row ),
						Category( row ),
						Priority( row ),
						Assigned( row ) ) );
				}
			}
			/*
						zip.CloseEntry();
					}*/

			Response.End();
		}
	}
}