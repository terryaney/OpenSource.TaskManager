using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using BenefitTechnologyResources.GeneralTaskList;
using BenefitTechnologyResources.GeneralTaskList.WebService;
using BenefitTechnologyResources.GeneralTaskList.Linq;

namespace BenefitTechnologyResources.GeneralTaskList
{
	/// <summary>
	/// Summary description for ManageTaskList.
	/// </summary>
	public partial class ManageTaskList : System.Web.UI.Page
	{
        private UserInformation CurrentUser { get { return (UserInformation)Session[ "CurrentUser" ]; } }

		private TaskList tl = new TaskList();

		protected void Page_Load(object sender, System.EventArgs e)
		{
			if (!Page.IsPostBack)
			{
				// Populate the task list drop down box
				//this.LoadTaskListDropDown();

				// Now load the task list properties part of the page
				this.lnkTaskListProperties_Click(this, new EventArgs()); 

				// Add a javascript confirm for the "Delete this Task List" link.  We want to warn them first!
				lnkTaskListPropertiesDeleteTaskList.Attributes.Add(
					"onclick",
					@"return confirm (""Are you sure you want to delete this Task List?  All items will be archived."");"
				);

				if ( Request.QueryString[ "tl" ] != null )
				{
					cboTaskList.SelectedValue = Request.QueryString[ "tl" ];
					views.SetActiveView( editProperties );
				}
			}
		}

		private void EnableTaskListDropDown(bool Enabled)
		{
			//lblTaskList.Enabled = Enabled;
			//cboTaskList.Enabled = Enabled;
		}

/*		private void LoadTaskListDropDown()
		{
			using ( SqlConnection cn = new SqlConnection(System.Configuration.ConfigurationSettings.AppSettings["ConnectionString"].ToString()) )
			{
				SqlDataReader dr = tl.GetTaskListList(cn, CurrentUser, null);

				cboTaskList.Items.Clear();

				while (dr.Read())
				{
					cboTaskList.Items.Add(new ListItem(dr["TaskListName"].ToString(), dr["TaskListID"].ToString()));
				}
				dr.Close();
			}
		}*/
		private void ShowUsersAssignedToTaskList(int TaskListID)
		{
/*			lstAssignedUsers.Items.Clear();
			lstUnassignedUsers.Items.Clear();

			using ( SqlConnection cn = new SqlConnection(System.Configuration.ConfigurationSettings.AppSettings["ConnectionString"].ToString()) )
			{
				SqlDataReader dr = tl.GetUsersAssignedToTaskList(cn, CurrentUser, TaskListID, false);
				while (dr.Read())
				{
					lstAssignedUsers.Items.Add(new ListItem(dr["Username"].ToString(), dr["UserID"].ToString()));
				}
				dr.Close();

				SqlDataReader drUsers = tl.GetUserList(cn, CurrentUser);
				while (drUsers.Read())
				{ 
					if ( lstAssignedUsers.Items.FindByValue( drUsers[ "UserID" ].ToString() ) == null )
					{
						lstUnassignedUsers.Items.Add( new ListItem( drUsers[ "Username" ].ToString(), drUsers[ "UserID" ].ToString() ) );
					}
				}
				drUsers.Close();
			}*/
		}
		private void ShowTaskListProperties(int TaskListID)
		{
			// First get the task list name
//			lblTaskListPropertiesName.Text = "Task List Properties - " + cboTaskList.SelectedItem.Text;

			using ( SqlConnection cn = new SqlConnection(System.Configuration.ConfigurationSettings.AppSettings["ConnectionString"].ToString()) )
			{
				// Second get the assigned users for this task list.
				SqlDataReader drUsers = tl.GetUsersAssignedToTaskList(cn, CurrentUser, TaskListID, false);
				string AssignedUsers = "";

				while (drUsers.Read())
				{
					AssignedUsers += drUsers["Username"] + ",";
				}
				drUsers.Close();
				if (AssignedUsers.Length > 0) AssignedUsers = AssignedUsers.Substring(0, AssignedUsers.Length - 1);
				//lblTaskListPropertiesAssignedUsers.Text = AssignedUsers;

				//Now get the rest of the data by calling a stored proc
/*				SqlDataReader drProperties = tl.GetTaskListProperties(cn, CurrentUser, TaskListID);

				DateTime LastModified = DateTime.Now;
				DateTime LastCreated = DateTime.Now;
			
				lblTaskListPropertiesTotalTasks.Text = "0";
				lblTaskListPropertiesLastTaskModified.Text = String.Empty;
				lblTaskListPropertiesLastTaskCreated.Text = String.Empty;
			
				while (drProperties.Read())
				{
					lblTaskListPropertiesTotalTasks.Text = drProperties["TaskListItems"].ToString();

					if (drProperties["LastModified"] != System.DBNull.Value) 
					{
						LastModified = (DateTime)drProperties["LastModified"];
						lblTaskListPropertiesLastTaskModified.Text = LastModified.ToString("MM/dd/yy HH:mm:ss");
					}
					if (drProperties["LastCreated"] != System.DBNull.Value) 
					{
						LastCreated = (DateTime)drProperties["LastCreated"];
						lblTaskListPropertiesLastTaskCreated.Text = LastCreated.ToString("MM/dd/yy HH:mm:ss");
					}
				}
				drProperties.Close();*/
			}
		}
		protected void cboTaskList_SelectedIndexChanged(object sender, System.EventArgs e)
		{
/*			if (pnlUserAssignments.Visible == true)
			{
				ShowUsersAssignedToTaskList(Convert.ToInt32(cboTaskList.SelectedItem.Value));
			}
			else if (pnlTaskListProperties.Visible == true)
			{
				ShowTaskListProperties(Convert.ToInt32(cboTaskList.SelectedItem.Value));
			}*/
			Master.OnTaskListChanged( long.Parse( cboTaskList.SelectedValue ) );
		}

		protected void btnAddUser_Click(object sender, System.EventArgs e)
		{
/*			if (lstUnassignedUsers.SelectedIndex == -1) return;
			
			int TaskListID = Convert.ToInt32(cboTaskList.SelectedItem.Value);

			tl.AddUserToTaskList(
				CurrentUser, 
				new UserInformation(Convert.ToInt32(lstUnassignedUsers.SelectedItem.Value),"",""), 
				TaskListID
			);

			ShowUsersAssignedToTaskList(TaskListID);*/
		}

		protected void btnRemoveUser_Click(object sender, System.EventArgs e)
		{
/*			if (lstAssignedUsers.SelectedIndex == -1) return;

			int TaskListID = Convert.ToInt32(cboTaskList.SelectedItem.Value);

			tl.RemoveUserFromTaskList(
				CurrentUser,
				new UserInformation(Convert.ToInt32(lstAssignedUsers.SelectedItem.Value), "",""),
				TaskListID
			);

			ShowUsersAssignedToTaskList(TaskListID);*/
		}

		#region Hide/Show Panel Routines

		protected void lnkCreateTaskList_Click(object sender, System.EventArgs e)
		{
			//EnableTaskListDropDown(false);

			//HideAllOtherPanels(pnlCreateTaskList);
		}

		protected void lnkRenameTaskList_Click(object sender, System.EventArgs e)
		{
			//EnableTaskListDropDown(true);

            views.SetActiveView( renameTaskList );
            renameTaskList.Focus();
        }

		protected void lnkManageUserAssignments_Click(object sender, System.EventArgs e)
		{
            views.SetActiveView( userAssignments );
            userAssignments.Focus();

			ShowUsersAssignedToTaskList(Convert.ToInt32(cboTaskList.SelectedItem.Value));
		}

		protected void lnkTaskListProperties_Click(object sender, System.EventArgs e)
		{
			if (cboTaskList.SelectedIndex == -1)
			{
				//EnableTaskListDropDown(false);
				//HideAllOtherPanels(null);
				return;
			}

			EnableTaskListDropDown(true);
			//HideAllOtherPanels(pnlTaskListProperties);
			ShowTaskListProperties(Convert.ToInt32(cboTaskList.SelectedItem.Value));
		}

		private void HideAllOtherPanels(Panel VisiblePanel)
		{
			if (VisiblePanel != null) VisiblePanel.Visible = true;

			//if (pnlCreateTaskList != VisiblePanel) pnlCreateTaskList.Visible = false;
			//if (pnlUserAssignments != VisiblePanel) pnlUserAssignments.Visible = false;
			//if (pnlTaskListProperties != VisiblePanel) pnlTaskListProperties.Visible = false;
		}

		#endregion

		protected void lnkLogOff_Click(object sender, System.EventArgs e)
		{
			Session.Abandon();
			System.Web.Security.FormsAuthentication.SignOut();
			Response.Redirect("login.aspx");
		}

		protected void lnkDeleteTaskList_Click(object sender, System.EventArgs e)
		{
			tl.DeleteTaskList(CurrentUser, Convert.ToInt32(cboTaskList.SelectedItem.Value));
            cboTaskList.DataBind();
            Cache.Remove( "filterCriteria" );
//			LoadTaskListDropDown();
			this.lnkTaskListProperties_Click(this, new EventArgs());
		}

		protected void createTaskList_Click(object sender, EventArgs e)
		{
            views.SetActiveView( createTaskList );
            views.Focus();
		}

		protected void editProperties_Click( object sender, System.EventArgs e )
		{
			views.SetActiveView( editProperties );
			views.Focus();
		}

		protected void btnRenameTaskList_Click(object sender, System.EventArgs e)
		{
			if (txtRenameTaskList.Text.Trim() != "")
			{
				tl.RenameTaskList(CurrentUser, Convert.ToInt32(cboTaskList.SelectedItem.Value), txtRenameTaskList.Text);
//				LoadTaskListDropDown();
                cboTaskList.DataBind();
                Cache.Remove( "filterCriteria" );
                cboTaskList.SelectedIndex = -1;

				var list = cboTaskList.Items.FindByText( txtRenameTaskList.Text );

				if ( list != null ) list.Selected = true;

				lnkTaskListProperties_Click(this, new EventArgs());
			}
		}

		private void lnkCreateUser_Click(object sender, System.EventArgs e)
		{
		
		}

		protected void btnCreateTaskList_Click(object sender, System.EventArgs e)
		{
			if (txtCreateTaskList.Text.Trim() != "")
			{
				tl.CreateTaskList(CurrentUser, txtCreateTaskList.Text);
                cboTaskList.DataBind();
                Cache.Remove( "filterCriteria" );
//				LoadTaskListDropDown();

				var list = cboTaskList.Items.FindByText( txtCreateTaskList.Text );

				if ( list != null ) list.Selected = true;

				lnkTaskListProperties_Click(this, new EventArgs());
			}
		}

        protected void btnSaveAssignments_Click( object sender, System.EventArgs e )
        {
            assignmentsData.Update();
        }

        protected void assignmentsData_Updating( object sender, ObjectDataSourceMethodEventArgs e )
        {
            DataTable table = ( (DataTable[])assignmentsData.Select() )[ 0 ];
            ( (IncludeExclude)assignmentsForm.FindControl( "assignments" ) ).Update( table );

            e.InputParameters[ "assignments" ] = table;
        }

		protected void sitesData_Updating( object sender, ObjectDataSourceMethodEventArgs e )
		{
			var sites = new HashSet<long>();
			var sitesList = (SafeCheckBoxList)properties.FindControl( "sites" );

			foreach ( var i in sitesList.Items.Cast<ListItem>().Where( i => i.Selected ) )
			{
				var id = long.Parse( i.Value );

				sites.Add( id );
			}

			e.InputParameters[ "sites" ] = sites;
		}

        protected override void OnPreRender( EventArgs e )
        {
            base.OnPreRender( e );

            lnkAssignments.Visible = ( views.GetActiveView() != userAssignments );
            lnkRename.Visible = ( views.GetActiveView() != renameTaskList );
            lnkCreate.Visible = ( views.GetActiveView() != createTaskList );
			lnkProperties.Visible = ( views.GetActiveView() != editProperties );
        }

		protected void saveProperties_Click( object sender, System.EventArgs e )
		{
			properties.UpdateItem( false );
			sitesData.Update();
		}

		protected void taskListData_Updating( object sender, ObjectDataSourceMethodEventArgs e )
		{
			DataTable table = ConfigData.GetTaskListDetails( (string)e.InputParameters[ "userToken" ], (long)e.InputParameters[ "taskListID" ] );

			if ( table.Rows.Count > 0 )
			{
				IList<string> keys = new List<string>();

				foreach ( string key in e.InputParameters.Keys )
				{
					if ( table.Columns.Contains( key ) ) keys.Add( key );
				}

				foreach ( string key in keys )
				{
					if ( !table.Rows[ 0 ][ key ].Equals( e.InputParameters[ key ] ) )
					{
						var value = e.InputParameters[ key ];

						table.Rows[ 0 ][ key ] = ( value is string && string.IsNullOrEmpty( (string)value ) ) ? DBNull.Value : value;
					}

					e.InputParameters.Remove( key );
				}
				/*
				foreach ( string key in keys )
				{
				}*/
			}

			e.InputParameters[ "data" ] = table;
		}
	}
}