using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using BenefitTechnologyResources.GeneralTaskList;
using BenefitTechnologyResources.GeneralTaskList.WebService;

namespace BenefitTechnologyResources.GeneralTaskList
{
	/// <summary>
	/// Summary description for WebForm1.
	/// </summary>
	public partial class ManageUsers : System.Web.UI.Page
	{
		private TaskList tl = new TaskList();
		protected System.Web.UI.WebControls.TextBox txtOldPassword;
		protected System.Web.UI.WebControls.RequiredFieldValidator OldPasswordValidator;

		private UserInformation CurrentUser
		{
			get { return (UserInformation)Session[ "CurrentUser" ]; }
		}

		protected void Page_Load( object sender, System.EventArgs e )
		{
			if ( !Page.IsPostBack )
			{
				// Populate the task list drop down box
				//this.LoadUserListDropDown();

				// Now load the task list properties part of the page
				//this.lnkUserProperties_Click( sender, new EventArgs() );

				// Add a javascript confirm for the "Delete this User" link.  We want to warn them first!
				lnkUserPropertiesDeleteUser.Attributes.Add(
					"onclick",
					@"return confirm (""Are you sure you want to delete this User?"");"
				);
			}
		}

		protected override void OnPreRender( EventArgs e )
		{
			base.OnPreRender( e );

			lnkUserName.Visible = ( views.GetActiveView() != userName );
			lnkPassword.Visible = ( views.GetActiveView() != password );
			lnkPermissions.Visible = ( views.GetActiveView() != permissions );
			lnkCreateUser.Visible = ( views.GetActiveView() != create );
			lnkUserProperties.Visible = ( views.GetActiveView() != properties );
		}

		protected void btnCreateUser_Click( object sender, System.EventArgs e )
		{
			// Set up the user's username and password
			UserInformation NewUser = new UserInformation(
				0,
				txtUserName.Text,
				FormsAuthentication.HashPasswordForStoringInConfigFile( txtPassword1.Text, "md5" ),
				chkIsManager.Checked,
				chkIsAdministrator.Checked,
				txtEmail.Text,
				txtUserName.Text,
				chkIsSystem.Checked
			);

			// Call the web service to add this user
			tl.AddUser( this.CurrentUser, NewUser );
			// and show the user's properties
			//        LoadUserListDropDown();
			cboUserList.DataBind();
			cboUserList.SelectedIndex = -1;
			cboUserList.Items.FindByText( NewUser.Username ).Selected = true;
			lnkUserProperties_Click( sender, e );
		}

		protected void lnkCreateUser_Click( object sender, System.EventArgs e )
		{
			views.SetActiveView( create );
		}
		/*
		/// <summary>
		/// Retrieves a list of users from the database
		/// </summary>
		private void LoadUserListDropDown()
		{
			using ( SqlConnection cn = new SqlConnection( System.Configuration.ConfigurationSettings.AppSettings[ "ConnectionString" ].ToString() ) )
			{
				SqlDataReader dr = tl.GetUserList( cn, CurrentUser );

				cboUserList.Items.Clear();
				while ( dr.Read() )
				{
					cboUserList.Items.Add( new ListItem( dr[ "Username" ].ToString(), dr[ "UserID" ].ToString() ) );
					if ( CurrentUser.UserID == (Int64)dr[ "UserID" ] ) cboUserList.SelectedIndex = cboUserList.Items.Count - 1;
				}
				dr.Close();
			}
		}*/
		protected void lnkUserProperties_Click( object sender, System.EventArgs e )
		{
			views.SetActiveView( properties );
			properties.Focus();
		}

		protected void cboUserList_SelectedIndexChanged( object sender, System.EventArgs e )
		{
			lnkUserProperties_Click( sender, e ); //view the user properties for the newly selected user
		}

		private void ShowUserProperties( int UserID )
		{
			// First get the task list name
			lblUserPropertiesName.Text = "User Properties - " + cboUserList.SelectedItem.Text;

			//        assignments.DataBind();
			//        groups.DataBind();

			/*        DataTable lists = TaskList.GetUserTaskLists( CurrentUser, UserID );

					using ( SqlConnection cn = new SqlConnection( System.Configuration.ConfigurationSettings.AppSettings[ "ConnectionString" ].ToString() ) )
					{
						/*				// Second get the task lists this user is assignedto
										SqlDataReader drTaskLists = tl.GetUserTaskLists(cn, CurrentUser, Convert.ToInt32(cboUserList.SelectedItem.Value));
										string AssignedTaskLists = "";

										while (drTaskLists.Read())
										{
											AssignedTaskLists += drTaskLists["TaskListName"] + ", ";
										}
										drTaskLists.Close();

										if (AssignedTaskLists.Length > 0) AssignedTaskLists = AssignedTaskLists.Substring(0, AssignedTaskLists.Length - 2);
										lblUserPropertiesAssignedTaskLists.Text = "<b>Assigned Task lists:</b> " + AssignedTaskLists;
						*/
			//Now get the rest of the data by calling a stored proc
			/*            SqlDataReader drProperties = tl.GetUserProperties( cn, CurrentUser, UserID );

						DateTime LastModified = DateTime.Now;
						DateTime LastCreated = DateTime.Now;

						lblUserPropertiesTotalTasks.Text = "0";
						lblUserPropertiesLastTaskModified.Text = String.Empty;
						lblUserPropertiesLastTaskCreated.Text = String.Empty;

						while ( drProperties.Read() )
						{
							lblUserPropertiesTotalTasks.Text = drProperties[ "TaskListItems" ].ToString();

							if ( drProperties[ "LastModified" ] != System.DBNull.Value )
							{
								LastModified = (DateTime)drProperties[ "LastModified" ];
								lblUserPropertiesLastTaskModified.Text = LastModified.ToString( "MM/dd/yy HH:mm:ss" );
							}
							if ( drProperties[ "LastCreated" ] != System.DBNull.Value )
							{
								LastCreated = (DateTime)drProperties[ "LastCreated" ];
								lblUserPropertiesLastTaskCreated.Text = LastCreated.ToString( "MM/dd/yy HH:mm:ss" );
							}
						}
						drProperties.Close();*/
			//       }
		}

		protected void btnChangeUsername_Click( object sender, System.EventArgs e )
		{
			// First retrieve a user object from the database for the user we want to modify
			UserInformation OldUser = tl.GetUserItem( CurrentUser, Convert.ToInt32( cboUserList.SelectedItem.Value ) );

			// Then change it's user name
			UserInformation NewUser = new UserInformation(
				OldUser.UserID,
				txtNewUserName.Text,
				OldUser.PasswordHash,
				OldUser.IsManager,
				OldUser.IsAdministrator,
				OldUser.Email,
				( txtDisplayName.Text.Trim().Length > 0 ? txtDisplayName.Text : OldUser.DisplayName ),
				OldUser.IsSystem
			);

			// And let the web service change it
			tl.ModifyUser( CurrentUser, OldUser, NewUser );

			// Now refresh the screen by reloading the user drop down, and going to user properties
			//LoadUserListDropDown();
			cboUserList.DataBind();
			// And select the proper user out of the drop down list
			cboUserList.SelectedIndex = -1;
			ListItem userItem = cboUserList.Items.FindByText( NewUser.Username );
			if ( userItem == null ) userItem = cboUserList.Items.FindByText( NewUser.DisplayName );
			if ( userItem != null ) userItem.Selected = true;

			lnkUserProperties_Click( sender, e );
		}

		protected void btnChangePassword_Click( object sender, System.EventArgs e )
		{
			UserInformation OldUser = tl.GetUserItem( CurrentUser, Convert.ToInt32( cboUserList.SelectedItem.Value ) );
			/*
						// If they didn't enter the right password, bomb out
						if (FormsAuthentication.HashPasswordForStoringInConfigFile(txtOldPassword.Text, "md5") != OldUser.PasswordHash) 
						{
							OldPasswordValidator.IsValid = false;
							return;
						}
			*/
			// Then change it's password
			UserInformation NewUser = new UserInformation(
				OldUser.UserID,
				OldUser.Username,
				FormsAuthentication.HashPasswordForStoringInConfigFile( txtNewPassword1.Text, "md5" ),
				OldUser.IsManager,
				OldUser.IsAdministrator,
				OldUser.Email,
				OldUser.DisplayName,
				OldUser.IsSystem
			);

			// And let the web service change it
			tl.ModifyUser( CurrentUser, OldUser, NewUser );

			if ( NewUser.UserID == CurrentUser.UserID ) CurrentUser.PasswordHash = NewUser.PasswordHash;

			lnkUserProperties_Click( sender, e );
		}

		protected void lnkUserPropertiesChangeUsername_Click( object sender, System.EventArgs e )
		{
			views.SetActiveView( userName );

			UserInformation OldUser = tl.GetUserItem( CurrentUser, Convert.ToInt32( cboUserList.SelectedItem.Value ) );

			txtCurrentUserName.Text = cboUserList.SelectedItem.Text;
			txtDisplayName.Text = OldUser.DisplayName;
			txtNewUserName.Text = String.Empty;
		}

		private void lnkUsrePropertiesChangePassword_Click( object sender, System.EventArgs e )
		{
			views.SetActiveView( password );
			txtChangePasswordCurrentUserName.Text = cboUserList.SelectedItem.Text;
			txtOldPassword.Text = String.Empty;
			txtNewPassword1.Text = String.Empty;
			txtNewPassword2.Text = String.Empty;
		}

		protected void lnkUserPropertiesDeleteUser_Click( object sender, System.EventArgs e )
		{
			tl.DeleteUser( CurrentUser, tl.GetUserItem( CurrentUser, Convert.ToInt32( cboUserList.SelectedItem.Value ) ) );
			//LoadUserListDropDown();
			cboUserList.DataBind();
			lnkUserProperties_Click( sender, e );
		}

		protected void lnkUserPropertiesChangeUserPermissions_Click( object sender, System.EventArgs e )
		{
			views.SetActiveView( permissions );
			UserInformation ThisUser = tl.GetUserItem( CurrentUser, Convert.ToInt32( cboUserList.SelectedItem.Value ) );
			chkUserPermissions.Items.FindByValue( "Administrator" ).Selected = ThisUser.IsAdministrator;
			chkUserPermissions.Items.FindByValue( "Manager" ).Selected = ThisUser.IsManager;
			chkUserPermissions.Items.FindByValue( "Group" ).Selected = ThisUser.IsSystem;
		}

		protected void btnChangePermissions_Click( object sender, System.EventArgs e )
		{
			UserInformation OldUser = tl.GetUserItem( CurrentUser, Convert.ToInt32( cboUserList.SelectedItem.Value ) );
			UserInformation NewUser = new UserInformation(
				OldUser.UserID,
				OldUser.Username,
				OldUser.PasswordHash,
				chkUserPermissions.Items.FindByValue( "Manager" ).Selected,
				chkUserPermissions.Items.FindByValue( "Administrator" ).Selected,
				OldUser.Email,
				OldUser.DisplayName,
				chkUserPermissions.Items.FindByValue( "Group" ).Selected
			);

			tl.ModifyUser( CurrentUser, OldUser, NewUser );
			lnkUserProperties_Click( sender, e );
		}

		protected void lnkManageTaskLists_Click( object sender, System.EventArgs e )
		{
			Response.Redirect( "ManageTaskList.aspx", false );
		}

		protected void lnkUserPropertiesChangePassword_Click( object sender, System.EventArgs e )
		{
			views.SetActiveView( password );
			UserInformation ThisUser = tl.GetUserItem( CurrentUser, Convert.ToInt32( cboUserList.SelectedItem.Value ) );
			txtChangePasswordCurrentUserName.Text = ThisUser.Username;
		}

		protected void chkUserPermissions_SelectedIndexChanged( object sender, System.EventArgs e )
		{

		}

		protected void createUser_Click( object sender, EventArgs e )
		{
			views.SetActiveView( create );
			create.Focus();
		}

		protected void userProperties_Click( object sender, EventArgs e )
		{
			views.SetActiveView( properties );
			properties.Focus();
		}

		/*    protected DataTable Assignments
			{
				get
				{
					return TaskList.GetUserTaskLists( CurrentUser, long.Parse( cboUserList.SelectedItem.Value ) );
				}
			}
		*/
		/// <summary>
		/// User token
		/// </summary>
		private string UserToken
		{
			get { return CurrentUser.Username + "|" + CurrentUser.PasswordHash; }
		}

		/*    protected TaskListData Groups
			{
				get
				{
					TaskListData data = new TaskListData();

					if ( !string.IsNullOrEmpty( cboUserList.SelectedValue ) )
					{
						using ( Data dataCmd = new Data() )
						{
							dataCmd.GetUserGroups( data, UserToken, long.Parse( cboUserList.SelectedValue ) );
						}
					}

					return data;
				}
			}
		*/
		protected void btnSaveAssignments_Click( object sender, System.EventArgs e )
		{
			SaveAssignments();
			SaveGroups();
		}

		private void SaveAssignments()
		{
			assignmentsData.Update();
		}

		protected void assignmentsData_Updating( object sender, ObjectDataSourceMethodEventArgs e )
		{
			DataTable table = ( (DataTable[])assignmentsData.Select() )[ 0 ];
			( (IncludeExclude)assignmentsForm.FindControl( "assignments" ) ).Update( table );

			e.InputParameters[ "assignments" ] = table;
		}

		private void SaveGroups()
		{
			groupsData.Update();
		}

		protected void groupsData_Updating( object sender, ObjectDataSourceMethodEventArgs e )
		{
			DataTable table = ( (DataTable[])groupsData.Select() )[ 0 ];
			( (IncludeExclude)groupsForm.FindControl( "groups" ) ).Update( table );

			e.InputParameters[ "data" ] = (TaskListData)table.DataSet;
		}
		/*
				using ( TaskListData data = Groups )
				{
					( (IncludeExclude)FindControl( "groups" ) ).Update( data.TaskListUsers );

					long userID = long.Parse( cboUserList.SelectedItem.Value );

					foreach ( TaskListData.TaskListUsersRow user in data.TaskListUsers.Rows )
					{
						// Make sure Assigned has changed from its original value (if an item is added and then removed
						// before saving, it'll still show up as a change)
						if ( user.RowState != DataRowState.Unchanged
							&& !user[ "Include", DataRowVersion.Original ].Equals( user[ "Include", DataRowVersion.Current ] ) )
						{
							if ( user.Include )
							{
								data.TaskListUserGroup.AddTaskListUserGroupRow( userID, user );
							}
							else
							{
								foreach ( TaskListData.TaskListUserGroupRow group in data.TaskListUserGroup.Select( string.Format( "UserID={0} AND SystemUserID={1}", userID, user.ID ) ) )
								{
									group.Delete();
								}
							}
						}
					}

					tl.GenericUpdate( data.TaskListUserGroup, "[ID], UserID, SystemUserID", "TaskListUserGroup" );
				}
			}*/
	}
}