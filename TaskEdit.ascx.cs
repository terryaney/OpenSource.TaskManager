using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using BenefitTechnologyResources.GeneralTaskList;
using BenefitTechnologyResources.GeneralTaskList.WebService;
using Legacy = BenefitTechnologyResources.GeneralTaskList.WebService;
using System.Collections.Generic;

namespace BenefitTechnologyResources.GeneralTaskList
{
	public partial class TaskEditor : System.Web.UI.UserControl
	{
		protected override void OnInit( EventArgs e )
		{
			base.OnInit( e );
			if ( Cache.Get( "editCriteria" ) == null ) Cache.Insert( "editCriteria", true );
		}

		protected void Page_Load( object sender, EventArgs e )
		{
		}

		public long? TaskListID
		{
			get { return (long?)ViewState[ "TaskListID" ]; }
			set { ViewState[ "TaskListID" ] = value; }
		}

		public long? TaskID
		{
			get { return (long?)ViewState[ "TaskID" ]; }
			set { ViewState[ "TaskID" ] = value; }
		}

		public string TaskListName
		{
			get { return (string)ViewState[ "TaskListName" ]; }
			set { ViewState[ "TaskListName" ] = value; }
		}

		public bool ShowHoursWorked
		{
			get { return (bool)ViewState[ "ShowHoursWorked" ]; }
			set { ViewState[ "ShowHoursWorked" ] = value; }
		}

		protected void task_Cancel( object sender, EventArgs e )
		{
			RaiseBubbleEvent( this, new CommandEventArgs( "CancelTask", Convert.ToString( TaskID ) ) );
		}

		protected void task_Delete( object sender, EventArgs e )
		{
			taskForm.DeleteItem();
			RaiseBubbleEvent( this, new CommandEventArgs( "DeleteTask", Convert.ToString( TaskID ) ) );
		}

		protected void task_Save( object sender, EventArgs e )
		{
			switch ( taskForm.CurrentMode )
			{
				case FormViewMode.Edit: taskForm.UpdateItem( true ); break;
				case FormViewMode.Insert: taskForm.InsertItem( true ); break;
			}

			RaiseBubbleEvent( this, new CommandEventArgs( "SaveTask", Convert.ToString( TaskID ) ) );
		}

		public void Save()
		{
			task_Save( this, EventArgs.Empty );
		}

		protected void tasks_Selecting( object sender, ObjectDataSourceSelectingEventArgs e )
		{
			e.InputParameters[ "taskListID" ] = TaskListID;
			e.InputParameters[ "taskID" ] = TaskID;
		}

		protected void tasks_Updating( object sender, ObjectDataSourceMethodEventArgs e )
		{
			IDictionary param = e.InputParameters;

			if ( !( param[ "subject" ] is string ) || string.IsNullOrEmpty( (string)param[ "subject" ] ) )
			{
				e.Cancel = true;
			}
			else
			{
				TaskList tl = new TaskList();

				var item = tl.GetTaskListItem( CurrentUser, (long)TaskID, (long)param[ "TaskListID" ] );
				item.TaskListID = (long)param[ "TaskListID" ];
				item.ID = (long)param[ "ID" ];
				item.Subject = (string)param[ "Subject" ];
				item.Body = (string)param[ "Body" ];
				item.ModifiedDate = DateTime.Now;
				item.StatusValue = (long)param[ "StatusValue" ];
				item.CategoryID = (long)param[ "CategoryID" ];
				item.AssignedUserID = (long)param[ "AssignedUserID" ];
				item.OwnerUserID = (long)param[ "OwnerUserID" ];
				item.Priority = (long)param[ "Priority" ];
				item.Attachments = (Attachments)param[ "Attachments" ];
				item.HoursWorked = (decimal?)param[ "HoursWorked" ];
				item.Workload = (long)param[ "Workload" ];
				item.DueDate = (DateTime?)param[ "DueDate" ];
				item.ExcludeBody = (bool)param[ "ExcludeBody" ];
				item.SendAltEmail = (bool)param[ "SendAltEmail" ];

				DataTable status = CriteriaData.GetStatus( (string)Session[ "UserToken" ] );
				DataRow[] statusRows = status.Select( "Value=" + item.StatusValue.ToString() );
				item.StatusName = ( statusRows.Length > 0 ) ? statusRows[ 0 ][ "Description" ].ToString() : null;
				/*
				// Debugging
				System.Diagnostics.Trace.WriteLine( string.Format( "BTRTM: Status changed to {0} ({1})",
					item.StatusValue, item.StatusName ) );
				*/
				if ( item.Attachments.HasChanges() && tl.ShouldLog( CurrentUser, null, item ) ) item.Body += TaskList.GetAttachmentSummary( item.Attachments );

				var userToken = (string)HttpContext.Current.Session[ "UserToken" ];
				var sites = new HashSet<long>( ( (SitesData[])param[ "Sites" ] ).Where( s => s.IsAssigned ).Select( s => s.Id ) );

				SitesData.UpdateTaskSiteAssignments( userToken, item.ID, sites );

				param.Clear();
				param.Add( "item", item );
			}
		}

		protected void tasks_Deleting( object sender, ObjectDataSourceMethodEventArgs e )
		{
			IDictionary param = e.InputParameters;

			var item = new Legacy.TaskListItem();
			item.TaskListID = TaskListID.HasValue ? TaskListID.Value : (long)param[ "taskListID" ];
			item.ID = (long)TaskID;
			item.Attachments = (Attachments)param[ "attachments" ];

			param.Clear();
			param.Add( "item", item );
		}

		private UserInformation CurrentUser
		{
			get { return (UserInformation)Session[ "CurrentUser" ]; }
		}
	}
}