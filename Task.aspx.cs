//===========================================================================
// This file was modified as part of an ASP.NET 2.0 Web project conversion.
// The class name was changed and the class modified to inherit from the abstract base class 
// in file 'App_Code\Migrated\Stub_Task_aspx_cs.cs'.
// During runtime, this allows other classes in your web application to bind and access 
// the code-behind page using the abstract base class.
// The associated content page 'Task.aspx' was also modified to refer to the new class name.
// For more information on this code pattern, please refer to http://go.microsoft.com/fwlink/?LinkId=46995 
//===========================================================================
using System;
using System.Text;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.Mail;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using BenefitTechnologyResources.GeneralTaskList;
using BenefitTechnologyResources.GeneralTaskList.WebService;

namespace BenefitTechnologyResources.GeneralTaskList
{
	/// <summary>
	/// Summary description for Task.
	/// </summary>
	public partial class Task : Page
	{
        protected override void OnPreRender( EventArgs e )
        {
            base.OnPreRender( e );

            if ( !Page.IsPostBack )
            {
                long? taskListID = ( Request.QueryString[ "tl" ] != null )
					? long.Parse( Request.QueryString[ "tl" ] )
					: (long?)Session[ "TaskListID" ];

                taskLists.SelectedValue = ( taskListID.HasValue && taskListID >= 0 )
					? taskListID.ToString()
					: ( taskLists.Items.Count > 0 ? taskLists.Items[ 0 ].Value : null );

                Session.Remove( "Attachments" );
            }
        }

        protected void taskLists_SelectedIndexChanged( object sender, EventArgs e )
        {
            Session[ "TaskListID" ] = long.Parse( taskLists.SelectedValue );
            Response.Redirect( "Task.aspx" );
        }

        protected void task_Save( object sender, EventArgs e )
        {
            switch ( taskForm.CurrentMode )
            {
                case FormViewMode.Edit: taskForm.UpdateItem( true ); break;
                case FormViewMode.Insert: taskForm.InsertItem( true ); break;
            }

            Cache.Remove( "tasks" );
            Response.Redirect( "Default.aspx?tl=" + taskLists.SelectedValue );
        }

		protected void task_Cancel( object sender, EventArgs e )
		{
			Response.Redirect( "Default.aspx" );
		}

		protected void tasks_Updating( object sender, ObjectDataSourceMethodEventArgs e )
        {
            IDictionary param = e.InputParameters;

            TaskListItem item = new TaskListItem();
            item.TaskListID = (long)param[ "TaskListID" ];
            item.OwnerUserID = CurrentUser.UserID;
            item.Subject = (string)param[ "Subject" ];
            item.Body = (string)param[ "Body" ];
            item.CreatedDate = DateTime.Now;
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

			TaskList tl = new TaskList();
			if ( item.Attachments.HasChanges() && tl.ShouldLog( CurrentUser, null, item ) ) item.Body += TaskList.GetAttachmentSummary( item.Attachments );

            param.Clear();
            param.Add( "item", item );
        }

        private UserInformation CurrentUser
        {
            get { return (UserInformation)Session[ "CurrentUser" ]; }
        }

		/// <summary>
		/// Show hours worked?
		/// </summary>
		protected bool ShowHoursWorked
		{
			get { return CurrentUser.CalculateHoursWorked; }
		}
	}
}