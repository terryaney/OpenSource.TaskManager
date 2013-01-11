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
using BenefitTechnologyResources.GeneralTaskList.WebService;

namespace BenefitTechnologyResources.GeneralTaskList
{
	/// <summary>
	/// Summary description for Preferences.
	/// </summary>
	public partial class Preferences : System.Web.UI.Page
	{
//		protected System.Web.UI.WebControls.ListBox lstDisplayFrom;
//		protected System.Web.UI.WebControls.ListBox lstDisplayTo;
	
		private TaskList tl = new TaskList();
		protected System.Data.DataSet notificationsData;
		protected System.Web.UI.WebControls.Button btnSaveNotify;

        private UserInformation CurrentUser { get { return (UserInformation)Session[ "CurrentUser" ]; } }

		protected void Page_Load(object sender, System.EventArgs e)
		{
			if (!Page.IsPostBack)
			{
				chkShouldNotify.Checked = CurrentUser.ShouldNotify;
				chkNotifyMe.Checked = CurrentUser.NotifyMe;
				chkExcludeBody.Checked = CurrentUser.ExcludeBody;
//				txtNotifyPeriod.Text = CurrentUser.NotifyPeriod.ToString();
//				txtNotifyPeriod.Enabled = chkShouldNotify.Checked;
				txtEmail.Text = CurrentUser.Email;
				txtDisplayName.Text = CurrentUser.DisplayName;
				chkFullPageTaskView.Checked = CurrentUser.FullPageTaskView;

				LoadTaskListDropDown();
				LoadStatusTypes();
				LoadStartupViewOptionSection();
				LoadNumberOfItemsToDisplay();
				LoadNotifications();
			}

			if ( notificationsData.Tables.Count < 1 )
			{
				notificationsData.Merge( (DataSet)Session[ "NOTIFY" ] );
			}
		}

		#region Web Form Designer generated code
		override protected void OnInit(EventArgs e)
		{
			//
			// CODEGEN: This call is required by the ASP.NET Web Form Designer.
			//
			InitializeComponent();
			base.OnInit(e);
		}
		
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{    
			this.notificationsData = new System.Data.DataSet();
			((System.ComponentModel.ISupportInitialize)(this.notificationsData)).BeginInit();
			// 
			// notificationsData
			// 
			this.notificationsData.DataSetName = "NewDataSet";
			this.notificationsData.Locale = new System.Globalization.CultureInfo("en-US");
			((System.ComponentModel.ISupportInitialize)(this.notificationsData)).EndInit();

		}
		#endregion

		private void LoadTaskListDropDown()
		{
			DataTable table = notificationsData.Tables.Add( "TaskListAssignments" );
			table.PrimaryKey = new DataColumn[] { table.Columns.Add( "ID" ) };
			table.Columns.Add( "Name" );
			table.Columns.Add( "Notify", typeof( bool ) );

			using ( SqlConnection cn = new SqlConnection(System.Configuration.ConfigurationSettings.AppSettings["ConnectionString"].ToString()) )
			{
				SqlDataReader dr = tl.GetUserTaskLists(cn, CurrentUser, CurrentUser.UserID);

				cboTaskListToView.Items.Clear();
				while (dr.Read())
				{
					cboTaskListToView.Items.Add(new ListItem(dr["TaskListName"].ToString(), dr["TaskListID"].ToString()));
					table.Rows.Add( new object[] { dr[ "ID" ], dr[ "TaskListName" ], dr[ "Notify" ] } );
				}

				notificationsData.AcceptChanges();
				table.DefaultView.Sort = "Name";
				Session[ "NOTIFY" ] = notificationsData;

				dr.Close();
			}

			tl.GetUserStatusNotifyPreferences( notificationsData, CurrentUser );
		}
		private void LoadNotifications()
		{
			notifications.DataBind();
			displayTypes.DataBind();
			listDeferred.DataBind();
			listReminder.DataBind();
			listEnhanced.DataBind();
			internalTaskLists.DataBind();

			// Notifications
			DataTable table = ( (DataSet)Session[ "NOTIFY" ] ).Tables[ "TaskListAssignments" ];

			// Deferred notifications
			table = ( (DataSet)Session[ "NOTIFY" ] ).Tables[ "TaskListStatusNotifyPreferences" ];

			// Set selected items (unfortunately CheckBoxList doesn't have an item databound event or dataitem
			foreach ( ListItem item in listDeferred.Items )
			{
				DataRowView[] rows = table.DefaultView.FindRows( item.Value );

				if ( rows.Length > 0 && true.Equals( rows[ 0 ][ "Defer" ] ) ) item.Selected = true;
			}

			// Set reminder items (unfortunately CheckBoxList doesn't have an item databound event or dataitem
			foreach ( ListItem item in listReminder.Items )
			{
				DataRowView[] rows = table.DefaultView.FindRows( item.Value );

				if ( rows.Length > 0 && true.Equals( rows[ 0 ][ "Reminder" ] ) ) item.Selected = true;
			}

			// Set selected items (unfortunately CheckBoxList doesn't have an item databound event or dataitem
			foreach ( ListItem item in listEnhanced.Items )
			{
				DataRowView[] rows = table.DefaultView.FindRows( item.Value );

				if ( rows.Length > 0 && true.Equals( rows[ 0 ][ "EnhancedSummary" ] ) ) item.Selected = true;
			}
		}
		private void LoadStatusTypes()
		{
			using ( SqlConnection cn = new SqlConnection(System.Configuration.ConfigurationSettings.AppSettings["ConnectionString"].ToString()) )
			{
				SqlDataReader dr = tl.GetUserSortOrderPreferences(cn, CurrentUser);
//				lstDisplayFrom.Items.Clear();
//				lstTaskSortOrder.Items.Clear();
				while (dr.Read())
				{
//					lstDisplayFrom.Items.Add(new ListItem(dr["StatusDescription"].ToString(), dr["StatusID"].ToString()));
					lstTaskSortOrder.Items.Add(new ListItem(dr["StatusDescription"].ToString(), dr["StatusID"].ToString()));
				}
				dr.Close();
/*
				dr = tl.GetUserStatusShowPreferences(cn, CurrentUser);
				lstDisplayTo.Items.Clear();
				while (dr.Read())
				{
					lstDisplayTo.Items.Add(new ListItem(dr["StatusDescription"].ToString(), dr["StatusID"].ToString()));
				}
				dr.Close();*/
			}
		}
		private void LoadStartupViewOptionSection()
		{
			StartupViewOptionEnum vo = tl.GetStartupViewOption(CurrentUser);
			long StartupTaskListID = tl.GetStartupTaskListID(CurrentUser);
			// Select the correct radio button to correspond with our method
			if (vo == StartupViewOptionEnum.LastTaskList)
				TaskListToDisplayList.Items.FindByValue("LastTaskList").Selected = true;
			else
				TaskListToDisplayList.Items.FindByValue("SpecificTaskList").Selected = true;
			// Now select the proper task list
			cboTaskListToView.SelectedIndex = -1;
			if ( StartupTaskListID > -1 )
			{
				cboTaskListToView.Items.FindByValue(StartupTaskListID.ToString()).Selected = true;
			}
		}
		
		private void LoadNumberOfItemsToDisplay()
		{
			string NumberOfItems = tl.GetNumberOfItemsToDisplayPerPage(CurrentUser);
			cboItemsToShow.SelectedIndex = -1;
			cboItemsToShow.Items.FindByValue(NumberOfItems).Selected = true;
		}

		protected void lnkLogOff_Click(object sender, System.EventArgs e)
		{
			Session.Abandon();
			System.Web.Security.FormsAuthentication.SignOut();
			Response.Redirect("login.aspx");
		}

		protected void TaskListToDisplayList_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			if (TaskListToDisplayList.Items.FindByValue("SpecificTaskList").Selected == true)
			{
				cboTaskListToView.Enabled = true;
				tl.ChangeStartupViewOption(CurrentUser, StartupViewOptionEnum.SpecificTaskList);
				tl.ChangeStartupTaskListID(CurrentUser, Convert.ToInt32(cboTaskListToView.SelectedItem.Value));
			}
			else
			{
				tl.ChangeStartupViewOption(CurrentUser, StartupViewOptionEnum.LastTaskList);
				cboTaskListToView.Enabled = false;
			}
		}

		protected void btnTaskSortOrderMoveUp_Click(object sender, System.EventArgs e)
		{
			ListItem PreviousItem;
			int PreviousIndex = lstTaskSortOrder.SelectedIndex - 1;
			int CurrentIndex = lstTaskSortOrder.SelectedIndex;

			if (lstTaskSortOrder.SelectedIndex == -1) return;
			if (lstTaskSortOrder.SelectedIndex != 0)
			{
				PreviousItem = lstTaskSortOrder.Items[PreviousIndex];
				lstTaskSortOrder.Items.RemoveAt(PreviousIndex);
				lstTaskSortOrder.Items.Insert(PreviousIndex + 1, PreviousItem);
				SaveSortOrderSettings();
			}
		}

		protected void btnTaskSortOrderMoveDown_Click(object sender, System.EventArgs e)
		{
			ListItem NextItem;
			int NextIndex = lstTaskSortOrder.SelectedIndex + 1;
			int CurrentIndex = lstTaskSortOrder.SelectedIndex;

			if (lstTaskSortOrder.SelectedIndex == -1) return;
			if (lstTaskSortOrder.Items.Count == 1) return;
			if (lstTaskSortOrder.SelectedIndex != lstTaskSortOrder.Items.Count - 1)
			{
				NextItem = lstTaskSortOrder.Items[NextIndex];
				lstTaskSortOrder.Items.RemoveAt(NextIndex);
				lstTaskSortOrder.Items.Insert(NextIndex - 1, NextItem);
				SaveSortOrderSettings();
			}
		}

/*		private void btnDisplayAdd_Click(object sender, System.EventArgs e)
		{
			if (lstDisplayFrom.SelectedItem == null) return;
			if (lstDisplayTo.Items.FindByValue(lstDisplayFrom.SelectedItem.Value) != null) return; 
			lstDisplayTo.SelectedIndex = -1;
			lstDisplayTo.Items.Add(lstDisplayFrom.SelectedItem);
			SaveShowSettings();
		}

		private void btnDisplayRemove_Click(object sender, System.EventArgs e)
		{
			if (lstDisplayTo.SelectedItem == null) return;
			lstDisplayTo.Items.RemoveAt(lstDisplayTo.SelectedIndex);
			SaveShowSettings();
		}
*/		
		/// <summary>
		/// Writes the current sort order settings to the database
		/// </summary>
		private void SaveSortOrderSettings()
		{
			for (int i = 0; i < lstTaskSortOrder.Items.Count; i++)
			{
				tl.UpdateSortOrderPreferences(CurrentUser, Convert.ToInt32(lstTaskSortOrder.Items[i].Value), i);
			}
		}

		/// <summary>
		/// Writes the current show settings to the database
		/// </summary>
		private void SaveShowSettings()
		{
			DataTable table = DisplayTypes;
			displayTypes.Update( table );

			DataTable showTypes = new DataTable();
			DataColumn idCol = showTypes.Columns.Add( "ID", typeof( int ) );
			tl.GenericSelect( showTypes, "[ID], UserID, StatusID", "TaskListStatusShowPreferences", "UserID=" + CurrentUser.UserID.ToString() );

			DataTable changes = table.GetChanges( DataRowState.Modified );

			if ( changes != null )
			{
				foreach ( DataRow row in changes.Rows )
				{
					// Make sure Assigned has changed from its original value (if an item is added and then removed
					// before saving, it'll still show up as a change)
					if ( !row[ "Assigned", DataRowVersion.Original ].Equals( row[ "Assigned", DataRowVersion.Current ] ) )
					{
						if ( (bool)row[ "Assigned" ] )
						{
							DataRow show = showTypes.NewRow();
							show[ "UserID" ] = CurrentUser.UserID;
							show[ "StatusID" ] = row[ "ID" ];
							showTypes.Rows.Add( show );
						}
						else
						{
							foreach ( DataRow delete in showTypes.Select( string.Format( "UserID={0} AND StatusID={1}", CurrentUser.UserID, row[ "ID" ] ) ) )
							{
								delete.Delete();
							}
						}
					}
				}
			}

			tl.GenericUpdate( showTypes, "[ID], UserID, StatusID", "TaskListStatusShowPreferences" );
		}

		protected void cboTaskListToView_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			if (TaskListToDisplayList.Items.FindByValue("SpecificTaskList").Selected == true)
				tl.ChangeStartupTaskListID(CurrentUser, Convert.ToInt32(cboTaskListToView.SelectedItem.Value));
		}

		protected void cboItemsToShow_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			tl.SetNumberOfItemsToDisplayPerPage(CurrentUser, cboItemsToShow.SelectedItem.Value);
		}

		protected void chkShouldNotify_CheckedChanged(object sender, System.EventArgs e)
		{
//			txtNotifyPeriod.Enabled = chkShouldNotify.Checked;
			LoadNotifications();
		}

		private void txtNotifyPeriod_TextChanged(object sender, System.EventArgs e)
		{
    
		}

		private void txtNotifyPeriod_Unload(object sender, System.EventArgs e)
		{

		}

		protected void btnSaveNotification_Click(object sender, System.EventArgs e)
		{
			// Update the notify period if it is enabled
//			CurrentUser.NotifyPeriod = Convert.ToInt32(txtNotifyPeriod.Text);
			CurrentUser.ShouldNotify = chkShouldNotify.Checked;
			CurrentUser.NotifyMe = chkNotifyMe.Checked;
			CurrentUser.ExcludeBody = chkExcludeBody.Checked;
			CurrentUser.Email = txtEmail.Text;
			tl.UpdateUserNotification(CurrentUser, CurrentUser.ShouldNotify, CurrentUser.NotifyMe, CurrentUser.ExcludeBody, CurrentUser.NotifyPeriod, CurrentUser.Email);
			Session["CurrentUser"] = CurrentUser;

			DataSet notify = (DataSet)Session[ "NOTIFY" ];

			// Task list assignments / notify flag
			DataTable table = notify.Tables[ "TaskListAssignments" ];
			notifications.Update( table );
			tl.GenericUpdate( table, "ID, Notify", table.TableName );

			// Deferred notification
			table = notify.Tables[ "TaskListStatusNotifyPreferences" ];
			DataTable status = notify.Tables[ "TaskListStatus" ];

			foreach ( ListItem item in listDeferred.Items )
			{
				DataRowView[] rows = table.DefaultView.FindRows( item.Value );

				DataRowView row = ( rows.Length > 0 )
					? rows[ 0 ]
					: table.DefaultView.AddNew();

				row[ "UserID" ] = CurrentUser.UserID;
				row[ "StatusID" ] = item.Value;
				row[ "Defer" ] = item.Selected;
				if ( row[ "EnhancedSummary" ] == DBNull.Value ) row[ "EnhancedSummary" ] = false;
				if ( row[ "Reminder" ] == DBNull.Value ) row[ "Reminder" ] = false;
				row.EndEdit();
			}

			foreach ( ListItem item in listReminder.Items )
			{
				DataRowView[] rows = table.DefaultView.FindRows( item.Value );

				DataRowView row = ( rows.Length > 0 )
					? rows[ 0 ]
					: table.DefaultView.AddNew();

				row[ "UserID" ] = CurrentUser.UserID;
				row[ "StatusID" ] = item.Value;
				row[ "Reminder" ] = item.Selected;
				if ( row[ "Defer" ] == DBNull.Value ) row[ "Defer" ] = false;
				if ( row[ "EnhancedSummary" ] == DBNull.Value ) row[ "EnhancedSummary" ] = false;
				row.EndEdit();
			}

			tl.GenericUpdate( table, "ID, UserID, StatusID, Defer, Reminder", table.TableName );
		}

		protected void btnSaveEnhanced_Click(object sender, System.EventArgs e)
		{
			SaveShowSettings();

			// Enhanced summary
			DataSet notify = (DataSet)Session[ "NOTIFY" ];
			DataTable table = notify.Tables[ "TaskListStatusNotifyPreferences" ];

			foreach ( ListItem item in listEnhanced.Items )
			{
				DataRowView[] rows = table.DefaultView.FindRows( item.Value );

				DataRowView row = ( rows.Length > 0 )
					? rows[ 0 ]
					: table.DefaultView.AddNew();

				row[ "UserID" ] = CurrentUser.UserID;
				row[ "StatusID" ] = item.Value;
				row[ "EnhancedSummary" ] = item.Selected;
				if ( row[ "Defer" ] == DBNull.Value ) row[ "Defer" ] = false;
				if ( row[ "Reminder" ] == DBNull.Value ) row[ "Reminder" ] = false;
				row.EndEdit();
			}

			tl.GenericUpdate( table, "ID, UserID, StatusID, EnhancedSummary", table.TableName );
		}

		protected void btnSaveInternal_Click(object sender, System.EventArgs e)
		{
			DataTable table = InternalTaskLists;
			internalTaskLists.Update( table );

			tl.GenericUpdate( table, "[ID], Internal", "TaskListAssignments" );
		}

		protected void btnSavePassword_Click(object sender, EventArgs e)
		{
			OldPasswordValidator.Visible = true;
			OldPasswordValidator.Validate();

			if ( !OldPasswordValidator.IsValid ) return;

			UserInformation OldUser = CurrentUser;

			// If they didn't enter the right password, bomb out
			if (FormsAuthentication.HashPasswordForStoringInConfigFile(txtOldPassword.Text, "md5") != OldUser.PasswordHash) 
			{
				OldPasswordValidator.IsValid = false;
				return;
			}

			// Then change it's password
			UserInformation NewUser = new UserInformation(
				OldUser.UserID, 
				OldUser.Username, 
				FormsAuthentication.HashPasswordForStoringInConfigFile(txtNewPassword1.Text, "md5"),
				OldUser.IsManager,
				OldUser.IsAdministrator,
				OldUser.Email,
				OldUser.DisplayName,
				OldUser.IsSystem
				);

			// And let the web service change it
			tl.ModifyUser(CurrentUser, OldUser, NewUser);

			CurrentUser.PasswordHash = NewUser.PasswordHash;
		}

		protected void btnSavePersonal_Click(object sender, EventArgs e)
		{
			UserInformation OldUser = CurrentUser;

			UserInformation NewUser = new UserInformation(
				OldUser.UserID, 
				OldUser.Username, 
				OldUser.PasswordHash,
				OldUser.IsManager,
				OldUser.IsAdministrator,
				OldUser.Email,
				txtDisplayName.Text,
				OldUser.IsSystem
				);

			// And let the web service change it
			tl.ModifyUser(CurrentUser, OldUser, NewUser);

			CurrentUser.DisplayName = NewUser.DisplayName;
		}

		protected void btnSaveTaskItems_Click( object sender, EventArgs e )
		{
			cboTaskListToView_SelectedIndexChanged( sender, e );
			cboItemsToShow_SelectedIndexChanged( sender, e );

			DataTable data = new DataTable();
			tl.GenericSelect( data, "[ID], FullPageTaskView", "TaskListUsers", "[ID]=" + CurrentUser.UserID.ToString() );

			data.Rows[ 0 ][ "FullPageTaskView" ] = chkFullPageTaskView.Checked;
			CurrentUser.FullPageTaskView = chkFullPageTaskView.Checked;

			tl.GenericUpdate( data, "[ID], FullPageTaskView", "TaskListUsers" );
		}

		protected DataTable DisplayTypes
		{
			get
			{
				DataTable status = new DataTable();
				DataColumn assignCol = status.Columns.Add( "Assigned", typeof( bool ) );

				tl.GenericCommand( status,
					"SELECT tls.*, CASE WHEN sp.ID IS NULL THEN 0 ELSE 1 END AS Assigned" +
					" FROM TaskListStatus tls" +
					" LEFT OUTER JOIN TaskListStatusShowPreferences sp ON sp.StatusID=tls.[ID]" +
					"  AND sp.UserID=" + CurrentUser.UserID.ToString() );

				assignCol.ReadOnly = false;
				return status;
			}
		}

		protected DataTable InternalTaskLists
		{
			get
			{
				DataTable lists = new DataTable();

				tl.GenericCommand( lists,
					"SELECT tla.[ID], tln.[Name], tla.Internal" +
					" FROM TaskListAssignments tla" +
					" JOIN TaskListNames tln ON tln.[ID] = tla.[TaskListID]" +
					" WHERE UserID=" + CurrentUser.UserID.ToString() +
					" ORDER BY tln.Name" );

				return lists;
			}
		}

        protected void OnCrash( object sender, EventArgs e )
        {
            throw new ApplicationException( "Test application error; please ignore" );
        }
	}
}