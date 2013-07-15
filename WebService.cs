using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mail;
using System.Web.Services;
using System.Reflection;
using System.Xml;
using System.Xml.Xsl;
using System.Xml.Serialization;
using System.Xml.XPath;
using System.Web.Compilation;

namespace BenefitTechnologyResources.GeneralTaskList.WebService
{
	/// <summary>
	/// Defines what task list we show when first logging in
	/// </summary>
	public enum StartupViewOptionEnum { LastTaskList = 0, SpecificTaskList = 1 }

	/// <summary>
	/// Contains information about the current user
	/// </summary>
	public class UserInformation
	{
		public string Username;
		public string PasswordHash;
		public long UserID;
		public bool IsManager;
		public bool IsAdministrator;
		public bool ShouldNotify;
		public bool NotifyMe;
		public bool ExcludeBody;
		public bool SendAltEmail;
		public int NotifyPeriod;
		public string Email;
		public string DisplayName;
		//public long StatusFilter;
		//public long CategoryFilter;
		//public long AssignedFilter;
		//public long OwnerFilter;
		public bool IsSystem;
		public bool CalculateHoursWorked;
		public bool FullPageTaskView;

		public UserInformation()
		{
			this.UserID = 0;
			this.Username = "";
			this.PasswordHash = "";
			this.IsManager = false;
			this.IsAdministrator = false;
			this.ShouldNotify = false;
			this.NotifyMe = false;
			this.ExcludeBody = false;
			this.SendAltEmail = false;
			this.NotifyPeriod = 24;
			this.DisplayName = "";
			//this.StatusFilter = -1;
			//this.CategoryFilter = -1;
			//this.AssignedFilter = -1;
			//this.OwnerFilter = -1;
			this.IsSystem = false;
			this.CalculateHoursWorked = false;
		}

		public UserInformation( int UserID, string Username, string PasswordHash )
		{
			this.UserID = UserID;
			this.Username = Username.ToLower();
			this.PasswordHash = PasswordHash;
			this.IsManager = false;
			this.IsAdministrator = false;
			this.ShouldNotify = false;
			this.NotifyMe = false;
			this.ExcludeBody = false;
			this.SendAltEmail = false;
			this.NotifyPeriod = 24;
			//this.StatusFilter = -1;
			//this.CategoryFilter = -1;
			//this.AssignedFilter = -1;
			//this.OwnerFilter = -1;
			this.IsSystem = false;
			this.CalculateHoursWorked = false;
		}

		public UserInformation( long UserID, string Username, string PasswordHash, bool IsManager, bool IsAdministrator, string Email, string DisplayName, bool IsSystem )
		{
			this.UserID = UserID;
			this.Username = Username.ToLower();
			this.PasswordHash = PasswordHash;
			this.IsManager = IsManager;
			this.IsAdministrator = IsAdministrator;
			this.ShouldNotify = false;
			this.NotifyMe = false;
			this.ExcludeBody = false;
			this.NotifyPeriod = 24;
			this.Email = Email;
			this.DisplayName = DisplayName;
			//this.StatusFilter = -1;
			//this.CategoryFilter = -1;
			//this.AssignedFilter = -1;
			//this.OwnerFilter = -1;
			this.IsSystem = IsSystem;
			this.CalculateHoursWorked = false;
		}

		public override string ToString()
		{
			return this.Username;
		}
	}

	/// <summary>
	/// The definition of a task list item, including subject, body, etc..
	/// </summary>
	public class TaskListItem
	{
		private string subject;
		private string body;
		private string createdBy;
		private string statusName;
		private long ownerUserID;
		private long taskListID;
		private DateTime createdDate;
		private DateTime modifiedDate;
		private long id;
		private long statusValue;
		private long categoryID;
		private long assignedUserID;
		private long priority;
		private Attachments attachments;
		private decimal? hoursWorked;
		private decimal? totalHoursWorked;
		private long workload;
		private DateTime? dueDate;
		private bool excludeBody;
		private bool sendAltEmail;

		public string Subject { get { return subject; } set { subject = value; } }
		public string Body { get { return body; } set { body = value; } }
		public string CreatedBy { get { return createdBy; } set { createdBy = value; } }
		public string StatusName { get { return statusName; } set { statusName = value; } }
		public long OwnerUserID { get { return ownerUserID; } set { ownerUserID = value; } }
		public long TaskListID { get { return taskListID; } set { taskListID = value; } }
		public DateTime CreatedDate { get { return createdDate; } set { createdDate = value; } }
		public DateTime ModifiedDate { get { return modifiedDate; } set { modifiedDate = value; } }
		public long ID { get { return id; } set { id = value; } }
		public long StatusValue { get { return statusValue; } set { statusValue = value; } }
		public long CategoryID { get { return categoryID; } set { categoryID = value; } }
		public long AssignedUserID { get { return assignedUserID; } set { assignedUserID = value; } }
		public long Priority { get { return priority; } set { priority = value; } }
		public Attachments Attachments { get { return attachments; } set { attachments = value; } }
		public decimal? HoursWorked { get { return hoursWorked; } set { hoursWorked = value; } }
		public decimal? TotalHoursWorked { get { return totalHoursWorked; } set { totalHoursWorked = value; } }
		public long Workload { get { return workload; } set { workload = value; } }
		public DateTime? DueDate { get { return dueDate; } set { dueDate = value; } }
		public bool ExcludeBody { get { return excludeBody; } set { excludeBody = value; } }
		public bool SendAltEmail { get { return sendAltEmail; } set { sendAltEmail = value; } }
		public SitesData[] Sites { get; set; }

		public TaskListItem()
		{
			CreatedDate = DateTime.Now;
			ModifiedDate = DateTime.Now;
			this.StatusValue = 0; // 0 = Open
		}

		public TaskListItem( long ID )
		{
			this.ID = ID;
			CreatedDate = DateTime.Now;
			ModifiedDate = DateTime.Now;
			this.StatusValue = 0; // 0 = Open
		}
	}


	/// <summary>
	/// Summary description for TaskList
	/// </summary>
	public class TaskList
	{
		private readonly string ConnectionString;
		private static Regex timeStamp;
		private static Regex oldTimeStamp;
		private static Regex changeStamp;
		private static Regex oldAttachment;
		private static Regex attachment;
		private static Regex btrInstructions;

		static TaskList()
		{
			timeStamp = new Regex( @"^----- \[(?<time>\d+/\d+/\d+ \d+:\d+)(?::\d+)?\] by (?<name>.*)$",
				RegexOptions.Compiled );
			oldTimeStamp = new Regex( @"^=== (?<action>\w*) by (?<name>.*) @ (?<time>\d+/\d+/\d+ \d+:\d+):\d+ .* ===$",
				RegexOptions.Compiled );
			changeStamp = new Regex( @"^\[(?<time>\d+/\d+/\d+ \d+:\d+)(?::\d+) (?<change>.*)\]$",
				RegexOptions.Compiled );
			oldAttachment = new Regex( @"^(Added|Deleted) attachment: .*(.*)$",
				RegexOptions.Compiled );
			btrInstructions = new Regex( @"^{(?<name>BTR.*Instructions)}$",
				RegexOptions.Compiled );
		}

		public TaskList()
		{
			this.ConnectionString = System.Configuration.ConfigurationSettings.AppSettings[ "ConnectionString" ]; // ;
		}

		/// <summary>
		/// Returns a password hash code
		/// </summary>
		public string GetPasswordHash( string Password )
		{
			System.Security.Cryptography.MD5CryptoServiceProvider Provider = new MD5CryptoServiceProvider();

			//Convert the string into an array of bytes.
			byte[] HashBytes = System.Text.Encoding.UTF8.GetBytes( Password );

			// Hash the password
			byte[] Result = Provider.ComputeHash( HashBytes );

			// Convert the byte array to a hex string, so that our result matches that provided by
			// FormsAuthentication.HashPasswordForStoringInConfigFile(...);
			string ResultString = String.Empty;
			for ( int i = 0; i < Result.Length; i++ )
			{
				ResultString += String.Format( "{0,2:X2}", Result[ i ] );
			}

			return ResultString;
		}

		/// <summary>
		/// Returns a userid or zero if not valid
		/// </summary>
		public int LogUserIn( string Username, string PasswordHash )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_LogUserIn", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = PasswordHash;

				SqlDataReader dr = Command.ExecuteReader();
				try
				{
					while ( dr.Read() )
					{
						return Convert.ToInt32( dr[ 0 ].ToString() );
					}
					return 0;
				}
				catch
				{
					return 0;
				}
				finally
				{
					if ( !dr.IsClosed ) dr.Close();
				}
			}
		}

		public int LogUserInFromCookie( string Username )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_LogUserInFromCookie", cn );
				Command.CommandType = CommandType.StoredProcedure;

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = Username;
				if ( cn.State == ConnectionState.Closed ) cn.Open();

				SqlDataReader dr = Command.ExecuteReader();
				try
				{
					while ( dr.Read() )
					{
						return Convert.ToInt32( dr[ 0 ].ToString() );
					}

					return 0;
				}
				catch
				{
					return 0;
				}
			}
		}

		/// <summary>
		/// Creates a new task list
		/// </summary>
		public void CreateTaskList( UserInformation ui, string Name )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_CreateTaskList", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = ui.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = ui.PasswordHash;
				Command.Parameters.Add( "@TaskListName", SqlDbType.VarChar, 255 ).Value = Name;

				Command.ExecuteNonQuery();
			}
		}


		public void RenameTaskList( UserInformation CurrentUser, int TaskListID, string NewName )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_RenameTaskList", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;
				Command.Parameters.Add( "@TaskListID", SqlDbType.BigInt ).Value = TaskListID;
				Command.Parameters.Add( "@NewName", SqlDbType.VarChar, 255 ).Value = NewName;

				Command.ExecuteNonQuery();
			}
		}

		/// <summary>
		/// Removes a task list
		/// </summary>
		public void DeleteTaskList( UserInformation ui, int TaskListID )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_DeleteTaskList", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = ui.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = ui.PasswordHash;
				Command.Parameters.Add( "@TaskListID", SqlDbType.BigInt ).Value = TaskListID;

				Command.ExecuteNonQuery();
			}
		}

		/// <summary>
		/// Retrieves the task lists that this user is assigned to.
		/// </summary>
		public SqlDataReader GetUserTaskLists( SqlConnection cn, UserInformation ui, long UserToLookUpID )
		{
			SqlCommand Command = new SqlCommand( "TaskList_GetUserTaskLists", cn );
			Command.CommandType = CommandType.StoredProcedure;

			if ( cn.State == ConnectionState.Closed ) cn.Open();

			Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = ui.Username;
			Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = ui.PasswordHash;
			Command.Parameters.Add( "@UserToLookUpID", SqlDbType.BigInt ).Value = UserToLookUpID;

			SqlDataReader dr = Command.ExecuteReader( CommandBehavior.CloseConnection );
			return dr;
		}

		/// <summary>
		/// Adds a new user to the Task List application
		/// </summary>
		public void AddUser( UserInformation CurrentUser, UserInformation NewUser )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_AddUser", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;
				Command.Parameters.Add( "@NewUserName", SqlDbType.VarChar, 50 ).Value = NewUser.Username;
				Command.Parameters.Add( "@NewPasswordHash", SqlDbType.VarChar, 50 ).Value = NewUser.PasswordHash;
				Command.Parameters.Add( "@IsManager", SqlDbType.Bit ).Value = NewUser.IsManager;
				Command.Parameters.Add( "@IsAdministrator", SqlDbType.Bit ).Value = NewUser.IsAdministrator;
				Command.Parameters.Add( "@NotifyEmail", SqlDbType.VarChar ).Value = ( NewUser.Email != null && NewUser.Email.Trim().Length > 0 ? (object)NewUser.Email.Trim() : DBNull.Value );
				Command.Parameters.Add( "@IsSystem", SqlDbType.Bit ).Value = NewUser.IsSystem;

				Command.ExecuteNonQuery();
			}
		}

		/// <summary>
		/// Modifies a Task List user
		/// </summary>
		public void ModifyUser( UserInformation CurrentUser, UserInformation OldUser, UserInformation NewUser )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_ModifyUser", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;
				Command.Parameters.Add( "@OldUserName", SqlDbType.VarChar, 50 ).Value = OldUser.Username;
				Command.Parameters.Add( "@NewUserName", SqlDbType.VarChar, 50 ).Value = NewUser.Username;
				Command.Parameters.Add( "@OldPasswordHash", SqlDbType.VarChar, 50 ).Value = OldUser.PasswordHash;
				Command.Parameters.Add( "@NewPasswordHash", SqlDbType.VarChar, 50 ).Value = NewUser.PasswordHash;
				Command.Parameters.Add( "@IsManager", SqlDbType.Bit ).Value = NewUser.IsManager;
				Command.Parameters.Add( "@IsAdministrator", SqlDbType.Bit ).Value = NewUser.IsAdministrator;
				Command.Parameters.Add( "@NotifyEmail", SqlDbType.VarChar ).Value = ( NewUser.Email != null && NewUser.Email.Trim().Length > 0 ? (object)NewUser.Email.Trim() : DBNull.Value );
				Command.Parameters.Add( "@DisplayName", SqlDbType.VarChar ).Value = ( NewUser.DisplayName != null && NewUser.DisplayName.Trim().Length > 0 ? (object)NewUser.DisplayName.Trim() : DBNull.Value );
				Command.Parameters.Add( "@IsSystem", SqlDbType.Bit ).Value = NewUser.IsSystem;

				Command.ExecuteNonQuery();
			}
		}

		/// <summary>
		/// Deletes a Task List user
		/// </summary>
		public void DeleteUser( UserInformation CurrentUser, UserInformation UserToDelete )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_DeleteUser", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;
				Command.Parameters.Add( "@UserIDToDelete", SqlDbType.BigInt ).Value = UserToDelete.UserID;

				Command.ExecuteNonQuery();
			}
		}

		/// <summary>
		/// Retrieves a user object from the database that describes the user specified by the UserID argument
		/// </summary>
		public UserInformation GetUserItem( UserInformation CurrentUser, long UserID )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_GetUserInformation", cn );
				UserInformation ui = new UserInformation();

				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
				Command.Parameters.Add( "@UserID", SqlDbType.BigInt ).Value = UserID;

				SqlDataReader dr = Command.ExecuteReader( CommandBehavior.CloseConnection );

				while ( dr.Read() )
				{
					ui.Username = dr[ "Username" ].ToString();
					ui.PasswordHash = dr[ "PasswordHash" ].ToString();
					ui.UserID = Convert.ToInt32( dr[ "UserID" ] );
					ui.IsManager = Convert.ToBoolean( dr[ "IsManager" ] );
					ui.IsAdministrator = Convert.ToBoolean( dr[ "IsAdministrator" ] );
					ui.ShouldNotify = Convert.ToBoolean( dr[ "ShouldNotify" ] );
					ui.NotifyMe = dr[ "NotifyMe" ] == DBNull.Value ? false : Convert.ToBoolean( dr[ "NotifyMe" ] );
					ui.ExcludeBody = dr[ "ExcludeBody" ] == DBNull.Value ? false : Convert.ToBoolean( dr[ "ExcludeBody" ] );
					ui.NotifyPeriod = Convert.ToInt32( dr[ "NotifyPeriod" ] );
					ui.Email = dr[ "NotifyEmail" ] == DBNull.Value ? null : dr[ "NotifyEmail" ].ToString();
					ui.DisplayName = dr[ "DisplayName" ] == DBNull.Value ? null : dr[ "DisplayName" ].ToString();
					//ui.StatusFilter = dr[ "StatusFilter" ] == DBNull.Value ? -1 : Convert.ToInt32( dr[ "StatusFilter" ] );
					//ui.CategoryFilter = dr[ "CategoryFilter" ] == DBNull.Value ? -1 : Convert.ToInt32( dr[ "CategoryFilter" ] );
					//ui.AssignedFilter = dr[ "AssignedFilter" ] == DBNull.Value ? -1 : Convert.ToInt32( dr[ "AssignedFilter" ] );
					//ui.OwnerFilter = dr[ "OwnerFilter" ] == DBNull.Value ? -1 : Convert.ToInt32( dr[ "OwnerFilter" ] );
					ui.IsSystem = Convert.ToBoolean( dr[ "IsSystem" ] );
					ui.CalculateHoursWorked = Convert.ToBoolean( dr[ "CalculateHoursWorked" ] );
					ui.FullPageTaskView = Convert.ToBoolean( dr[ "FullPageTaskView" ] );
				}

				return ui;
			}
		}
		/// <summary>
		/// Adds a user to a task list
		/// </summary>
		public void AddUserToTaskList( UserInformation CurrentUser, UserInformation UserToModify, int TaskListID )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_AddUserToTaskList", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;
				Command.Parameters.Add( "@UserID", SqlDbType.VarChar, 50 ).Value = UserToModify.UserID;
				Command.Parameters.Add( "@TaskListID", SqlDbType.BigInt ).Value = TaskListID;
				Command.Parameters.Add( "@Notify", SqlDbType.Bit ).Value = true;

				Command.ExecuteNonQuery();
			}
		}

		/// <summary>
		/// Removes a user from a task list
		/// </summary>
		public void RemoveUserFromTaskList( UserInformation CurrentUser, UserInformation UserToModify, int TaskListID )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_RemoveUserFromTaskList", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;
				Command.Parameters.Add( "@UserID", SqlDbType.VarChar, 50 ).Value = UserToModify.UserID;
				Command.Parameters.Add( "@TaskListID", SqlDbType.BigInt ).Value = TaskListID;

				Command.ExecuteNonQuery();
			}
		}

		/// <summary>
		/// The Add method adds a task list item to this user's task list
		/// </summary>
		public long Add( UserInformation ui, TaskListItem ti )
		{
			return this.Add( ui, ti, DateTime.Now );
		}

		/// <summary>
		/// The Add method adds a task list to this user's task list.
		/// </summary>
		private long _Add( UserInformation ui, TaskListItem ti, DateTime CreatedDate )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_Add", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = ui.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = ui.PasswordHash;
				Command.Parameters.Add( "@TaskListID", SqlDbType.VarChar, 50 ).Value = ti.TaskListID;
				Command.Parameters.Add( "@Subject", SqlDbType.VarChar, 255 ).Value = string.IsNullOrEmpty( ti.Subject ) ? "(None)" : ti.Subject;
				Command.Parameters.Add( "@Body", ti.Body );
				Command.Parameters.Add( "@CreatedDate", SqlDbType.DateTime ).Value = CreatedDate;
				Command.Parameters.Add( "@ModifiedDate", SqlDbType.DateTime ).Value = DateTime.Now;
				Command.Parameters.Add( "@Status", SqlDbType.Int ).Value = ti.StatusValue;
				Command.Parameters.Add( "@CategoryID", SqlDbType.BigInt ).Value = ti.CategoryID;
				Command.Parameters.Add( "@AssignedUserID", SqlDbType.BigInt ).Value = ( ti.AssignedUserID < 0 ? DBNull.Value : (object)ti.AssignedUserID );
				Command.Parameters.Add( "@OwnerUserID", SqlDbType.BigInt ).Value = ( ti.OwnerUserID < 0 ? DBNull.Value : (object)ti.OwnerUserID );
				Command.Parameters.Add( "@Priority", SqlDbType.Int ).Value = ti.Priority;
				Command.Parameters.Add( "@Workload", SqlDbType.Int ).Value = ti.Workload;
				Command.Parameters.Add( "@DueDate", SqlDbType.DateTime ).Value = ( ti.DueDate.HasValue ? (object)ti.DueDate.Value : DBNull.Value );
				Command.Parameters.Add( "@ExcludeBody", SqlDbType.Bit ).Value = ti.ExcludeBody;

				object result = Command.ExecuteScalar();

				if ( result != null && result != DBNull.Value )
				{
					ti.ID = (int)Convert.ChangeType( result, typeof( int ) );
				}

				if ( ti.Attachments != null )
				{
					AssignAttachmentTaskID( ti.Attachments, ti.ID );
					AttachmentsData.UpdateAttachments( UserToken, ti.ID, ti.Attachments );
				}

				NotificationSink.Instance.RaiseTaskChanged( new TaskCreatedEventArgs( ti.ID, ti.AssignedUserID ) );

				return ti.ID;
			}
		}

		/// <summary>
		/// The Add method adds a task list to this user's task list.
		/// </summary>
		private void _Modify( UserInformation ui, TaskListItem ti )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_Modify", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = ui.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = ui.PasswordHash;
				Command.Parameters.Add( "@TaskListID", SqlDbType.VarChar, 50 ).Value = ti.TaskListID;
				Command.Parameters.Add( "@TaskID", SqlDbType.VarChar, 50 ).Value = ti.ID;
				Command.Parameters.Add( "@Subject", SqlDbType.VarChar, 255 ).Value = string.IsNullOrEmpty( ti.Subject ) ? "(None)" : ti.Subject;
				Command.Parameters.Add( "@Body", ti.Body );
				Command.Parameters.Add( "@ModifiedDate", SqlDbType.DateTime ).Value = DateTime.Now;
				Command.Parameters.Add( "@Status", SqlDbType.Int ).Value = ti.StatusValue;
				Command.Parameters.Add( "@CategoryID", SqlDbType.BigInt ).Value = ti.CategoryID;
				Command.Parameters.Add( "@AssignedUserID", SqlDbType.BigInt ).Value = ( ti.AssignedUserID < 0 ? DBNull.Value : (object)ti.AssignedUserID );
				Command.Parameters.Add( "@Priority", SqlDbType.Int ).Value = ti.Priority;
				Command.Parameters.Add( "@HoursWorked", SqlDbType.Decimal ).Value = ti.HoursWorked.HasValue ? (object)ti.HoursWorked.Value : DBNull.Value;
				Command.Parameters.Add( "@Workload", SqlDbType.Int ).Value = ti.Workload;
				Command.Parameters.Add( "@DueDate", SqlDbType.DateTime ).Value = ti.DueDate;
				Command.Parameters.Add( "@OwnerUserID", SqlDbType.BigInt ).Value = ( ti.OwnerUserID < 0 ? DBNull.Value : (object)ti.OwnerUserID );
				Command.Parameters.Add( "@ExcludeBody", SqlDbType.Bit ).Value = ti.ExcludeBody;

				Command.ExecuteNonQuery();

				if ( ti.Attachments != null && ti.Attachments.HasChanges() )
				{
					AssignAttachmentTaskID( ti.Attachments, ti.ID );
					AttachmentsData.UpdateAttachments( UserToken, ti.ID, ti.Attachments );
				}

				NotificationSink.Instance.RaiseTaskChanged( new TaskChangedEventArgs( ti.ID, ti.AssignedUserID ) );
			}
		}

		/// <summary>
		/// The Add method adds a task list to this user's task list.
		/// </summary>
		private long Add( UserInformation ui, TaskListItem ti, DateTime CreatedDate )
		{
			long id = _Add( ui, ti, CreatedDate );

			SendNotification( ui, null, ti, "NEW", true );

			if ( ti.SendAltEmail ) this.SendAltNotification( ui, null, ti, "NEW", true );

			return id;
		}

		/// <summary>
		/// The GetTaskList method retrieves a user's task list, in DataSet format
		/// </summary>
		public DataSet GetTaskList( UserInformation ui, int TaskListID )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_GetTaskList", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = ui.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = ui.PasswordHash;
				Command.Parameters.Add( "@TaskListID", SqlDbType.BigInt ).Value = TaskListID;

				SqlDataAdapter da = new SqlDataAdapter( Command );
				DataSet ds = new DataSet( "TaskList" );
				da.Fill( ds );
				return ds;
			}
		}

		/// <summary>
		/// The Delete method removes a task list item
		/// </summary>
		public void _Delete( UserInformation ui, long TaskListID, long TaskListItemID )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_Delete", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = ui.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = ui.PasswordHash;
				Command.Parameters.Add( "@TaskListID", SqlDbType.VarChar, 50 ).Value = TaskListID;
				Command.Parameters.Add( "@ID", SqlDbType.BigInt ).Value = TaskListItemID;

				Command.ExecuteNonQuery();

				NotificationSink.Instance.RaiseTaskChanged( new TaskDeletedEventArgs( TaskListItemID ) );
			}
		}

		/// <summary>
		/// The Delete method removes a task list item
		/// </summary>
		public void Delete( UserInformation ui, long TaskListID, long TaskListItemID )
		{
			TaskListItem OldItem = GetTaskListItem( ui, TaskListItemID, TaskListID );

			_Delete( ui, TaskListID, TaskListItemID );

			SendNotification( ui, OldItem, OldItem, "DELETED", false );
		}

		/// <summary>
		/// Modify method takes a task list item and updates it
		/// </summary>
		public long Modify( UserInformation ui, TaskListItem ti, long TaskListID, bool logChange )
		{
			TaskListItem OldItem = GetTaskListItem( ui, ti.ID, ti.TaskListID );
			bool closed = false;

			logChange &= ShouldLog( ui, OldItem, ti );

			if ( logChange )
			{
				if ( OldItem.CategoryID != ti.CategoryID )
					ti = AppendCategoryChangedText( ui, ti, OldItem );

				if ( OldItem.StatusValue != ti.StatusValue )
				{
					if ( ti.StatusName == "Closed" ) closed = true;
					ti = AppendStatusChangedText( ui, ti, OldItem );
				}

				if ( OldItem.TaskListID != ti.TaskListID )
					ti = AppendStatusChangedText( ui, ti, OldItem );

				if ( OldItem.AssignedUserID != ti.AssignedUserID )
					ti = AppendAssignedToChangedText( ui, ti, OldItem );

				if ( OldItem.Priority != ti.Priority )
					ti = AppendPriorityChangedText( ui, ti, OldItem );

				/*				if ( OldItem.Workload != ti.Workload )
									ti = AppendWorkloadChangedText( ui, ti, OldItem );*/

				if ( OldItem.DueDate != ti.DueDate )
					ti = AppendDueDateChangedText( ui, ti, OldItem );

				if ( OldItem.OwnerUserID != ti.OwnerUserID )
					ti = AppendOwnerChangedText( ui, ti, OldItem );
			}
/*
			// Debugging
			Trace.WriteLine( string.Format( "BTRTM: TaskList.Modify - Changing status from {0} to {1} ({2})",
				OldItem.StatusValue,
				ti.StatusValue,
				GetStatusChangedText( ui, ti, OldItem ) ) );
*/
			_Modify( ui, ti );

			if ( logChange )
			{
				SendNotification( ui, OldItem, ti, closed ? "CLOSED" : "MODIFIED", !closed );
			}

			if ( ti.SendAltEmail ) this.SendAltNotification( ui, OldItem, ti, closed ? "CLOSED" : "MODIFIED", !closed );

			return ti.ID;
		}

		/// <summary>
		/// Should log change notes?
		/// </summary>
		/// <param name="oldItem">Old item</param>
		/// <param name="newItem">New item</param>
		/// <returns>Should log?</returns>
		public bool ShouldLog( UserInformation ui, TaskListItem oldItem, TaskListItem newItem )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlDataReader dr = GetCategoryList( cn, ui );

				while ( dr.Read() )
				{
					if ( Convert.ToInt32( dr[ "CategoryID" ] ) == newItem.CategoryID )
					{
						int colIndex = dr.GetOrdinal( "SuppressChangeNotes" );
						return dr.IsDBNull( colIndex ) || !Convert.ToBoolean( dr[ "SuppressChangeNotes" ] );
					}
				}

				return true;
			}
		}

		/// <summary>
		/// Retrieves a list of users from the database
		/// </summary>
		public SqlDataReader GetUserList( SqlConnection cn, UserInformation CurrentUser )
		{
			SqlCommand Command = new SqlCommand( "TaskList_GetUserList", cn );
			Command.CommandType = CommandType.StoredProcedure;

			Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
			Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;

			if ( cn.State == ConnectionState.Closed ) cn.Open();

			SqlDataReader dr = Command.ExecuteReader( CommandBehavior.CloseConnection );

			return dr;
		}

		/// <summary>
		/// Retrieves a list of task lists from the database
		/// </summary>
		public SqlDataReader GetTaskListList( SqlConnection cn, UserInformation CurrentUser, object UserID )
		{
			SqlCommand Command = new SqlCommand( "TaskList_GetTaskListList", cn );
			Command.CommandType = CommandType.StoredProcedure;

			Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
			Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;
			Command.Parameters.Add( "@UserID", SqlDbType.BigInt ).Value = ( UserID is long ) ? UserID : DBNull.Value;

			if ( cn.State == ConnectionState.Closed ) cn.Open();

			SqlDataReader dr = Command.ExecuteReader( CommandBehavior.CloseConnection );

			return dr;
		}

		/// <summary>
		/// Retrieves a list of task lists from the database
		/// </summary>
		public void GetTaskListList( DataSet data, UserInformation CurrentUser, object TaskListID )
		{
			using ( SqlConnection cn = new SqlConnection( ConnectionString ) )
			{
				using ( SqlDataAdapter adapter = new SqlDataAdapter( "TaskList_GetTaskListList", cn ) )
				{
					adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
					adapter.SelectCommand.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
					adapter.SelectCommand.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;
					adapter.SelectCommand.Parameters.Add( "@TaskListID", SqlDbType.BigInt ).Value = TaskListID;

					adapter.TableMappings.Add( "Table", "TaskListList" );
					adapter.MissingMappingAction = MissingMappingAction.Passthrough;
					adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;

					adapter.Fill( data );
				}
			}
		}

		/// <summary>
		/// Retrieves a list of users assigned to a particular task list
		/// </summary>
		public SqlDataReader GetUsersAssignedToTaskList( SqlConnection cn, UserInformation CurrentUser, int TaskListID, bool systemUsers )
		{
			SqlCommand Command = new SqlCommand( "TaskList_GetUsersAssignedToTaskList", cn );
			Command.CommandType = CommandType.StoredProcedure;

			if ( cn.State == ConnectionState.Closed ) cn.Open();

			Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
			Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;
			Command.Parameters.Add( "@TaskListID", SqlDbType.BigInt ).Value = TaskListID;
			Command.Parameters.Add( "@SystemUsers", SqlDbType.Bit ).Value = systemUsers;

			SqlDataReader dr = Command.ExecuteReader( CommandBehavior.CloseConnection );

			return dr;
		}

		/// <summary>
		/// Retrieves properties & statistics about a given task list
		/// </summary>
		public SqlDataReader GetTaskListProperties( SqlConnection cn, UserInformation CurrentUser, int TaskListID )
		{
			SqlCommand Command = new SqlCommand( "TaskList_GetTaskListProperties", cn );
			Command.CommandType = CommandType.StoredProcedure;

			if ( cn.State == ConnectionState.Closed ) cn.Open();

			Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
			Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;
			Command.Parameters.Add( "@TaskListID", SqlDbType.BigInt ).Value = TaskListID;

			SqlDataReader dr = Command.ExecuteReader( CommandBehavior.CloseConnection );

			return dr;
		}

		/// <summary>
		/// Retrieves properties & statistics about a given user
		/// </summary>
		public SqlDataReader GetUserProperties( SqlConnection cn, UserInformation CurrentUser, int UserID )
		{
			SqlCommand Command = new SqlCommand( "TaskList_GetUserProperties", cn );
			Command.CommandType = CommandType.StoredProcedure;

			if ( cn.State == ConnectionState.Closed ) cn.Open();

			Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
			Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;
			Command.Parameters.Add( "@UserID", SqlDbType.BigInt ).Value = UserID;

			SqlDataReader dr = Command.ExecuteReader( CommandBehavior.CloseConnection );

			return dr;
		}

		/// <summary>
		/// Retrieves a single task list item
		/// </summary>
		public TaskListItem GetTaskListItem( UserInformation CurrentUser, long TaskID, long TaskListID )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_GetTaskListItem", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;
				Command.Parameters.Add( "@TaskID", SqlDbType.BigInt ).Value = TaskID;
				Command.Parameters.Add( "@TaskListID", SqlDbType.BigInt ).Value = TaskListID;

				SqlDataReader dr = Command.ExecuteReader( CommandBehavior.CloseConnection );
				TaskListItem ti = new TaskListItem();

				while ( dr.Read() )
				{
					ti.ID = Convert.ToInt32( dr[ "TaskID" ] );
					ti.Body = dr[ "TaskBody" ].ToString();
					ti.Subject = dr[ "TaskSubject" ].ToString();
					ti.ModifiedDate = (DateTime)dr[ "ModifiedOn" ];
					ti.CreatedDate = (DateTime)dr[ "CreatedOn" ];
					ti.CreatedBy = dr[ "Username" ].ToString();
					ti.StatusValue = Convert.ToInt32( dr[ "TaskStatusValue" ] );
					ti.StatusName = dr[ "TaskStatusName" ].ToString();
					ti.TaskListID = Convert.ToInt32( dr[ "TaskListID" ] );
					ti.CategoryID = Convert.ToInt32( dr[ "CategoryID" ] );
					ti.AssignedUserID = ( dr[ "AssignedUserID" ] != DBNull.Value ) ? Convert.ToInt32( dr[ "AssignedUserID" ] ) : -1;
					ti.OwnerUserID = ( dr[ "UserID" ] != DBNull.Value ) ? Convert.ToInt32( dr[ "UserID" ] ) : -1;
					ti.Priority = ( dr[ "Priority" ] != DBNull.Value ) ? Convert.ToInt32( dr[ "Priority" ] ) : -1;
					ti.HoursWorked = ( dr[ "HoursWorked" ] != DBNull.Value ) ? (decimal?)Convert.ToDecimal( dr[ "HoursWorked" ] ) : null;
					ti.TotalHoursWorked = ( dr[ "TotalHoursWorked" ] != DBNull.Value ) ? (decimal?)Convert.ToDecimal( dr[ "TotalHoursWorked" ] ) : null;
					ti.Workload = ( dr[ "Workload" ] != DBNull.Value ) ? Convert.ToInt32( dr[ "Workload" ] ) : -1;
					ti.DueDate = ( dr[ "DueDate" ] != DBNull.Value ) ? (DateTime?)dr[ "DueDate" ] : null;
					ti.ExcludeBody = ( dr[ "ExcludeBody" ] != DBNull.Value ) ? (bool)dr[ "ExcludeBody" ] : false;
				}

				Debug.WriteLine( DateTime.Now.ToString() + " >> Retrieved StatusName of " + ti.StatusName );

				Attachments attachments = AttachmentsData.GetAttachments( UserToken, TaskID );
				attachments.TaskListItemAttachments.DefaultView.Sort = "Name";
				ti.Attachments = attachments;

				ti.Sites = SitesData.GetTaskSiteAssignments( UserToken, TaskID ).ToArray();

				return ti;
			}
		}

		/// <summary>
		/// Retrieves a list of task status codes
		/// </summary>
		public SqlDataReader GetStatusList( SqlConnection cn, UserInformation CurrentUser )
		{
			SqlCommand Command = new SqlCommand( "TaskList_GetStatusList", cn );
			Command.CommandType = CommandType.StoredProcedure;

			if ( cn.State == ConnectionState.Closed ) cn.Open();

			Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
			Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;

			SqlDataReader dr = Command.ExecuteReader( CommandBehavior.CloseConnection );

			return dr;
		}

		/// <summary>
		/// Retrieves a list of task list categories
		/// </summary>
		public SqlDataReader GetCategoryList( SqlConnection cn, UserInformation CurrentUser )
		{
			SqlCommand Command = new SqlCommand( "TaskList_GetCategoryList", cn );
			Command.CommandType = CommandType.StoredProcedure;

			if ( cn.State == ConnectionState.Closed ) cn.Open();
			Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
			Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;

			SqlDataReader dr = Command.ExecuteReader( CommandBehavior.CloseConnection );

			return dr;
		}

		/// <summary>
		/// Removes all show items from the database, effectively filtering all tasks from this
		/// user's task list.  Add tasks back with AddStatusShowPreference()
		/// </summary>
		public void ClearStatusShowPreferences( UserInformation CurrentUser )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_ClearStatusShowPreferences", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;

				Command.ExecuteNonQuery();
			}
		}

		/// <summary>
		/// Adds a StatusID to the list of status types to show for this user.
		/// </summary>
		public void AddStatusShowPreference( UserInformation CurrentUser, int StatusID )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_AddStatusShowPreference", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;
				Command.Parameters.Add( "@StatusID", SqlDbType.BigInt ).Value = StatusID;

				Command.ExecuteNonQuery();

				Command.Connection.Close();
				Command.Dispose();
				cn.Dispose();
			}
		}

		/// <summary>
		/// Changes the order in which we sort the given StatusID, 0 = first, n = last.
		/// </summary>
		public void UpdateSortOrderPreferences( UserInformation CurrentUser, int StatusID, int SortOrder )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_UpdateSortOrderPreferences", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;
				Command.Parameters.Add( "@StatusID", SqlDbType.BigInt ).Value = StatusID;
				Command.Parameters.Add( "@SortOrder", SqlDbType.Int ).Value = SortOrder;

				Command.ExecuteNonQuery();
			}
		}
		/// <summary>
		/// Retrieves the status id's to show for this user
		/// </summary>
		public SqlDataReader GetUserStatusShowPreferences( SqlConnection cn, UserInformation CurrentUser )
		{
			SqlCommand Command = new SqlCommand( "TaskList_GetUserStatusShowPreferences", cn );
			Command.CommandType = CommandType.StoredProcedure;

			if ( cn.State == ConnectionState.Closed ) cn.Open();

			Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
			Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;

			SqlDataReader dr = Command.ExecuteReader( CommandBehavior.CloseConnection );

			return dr;
		}
		/// <summary>
		/// Retrieves the current task sort order for this user
		/// </summary>
		public SqlDataReader GetUserSortOrderPreferences( SqlConnection cn, UserInformation CurrentUser )
		{
			SqlCommand Command = new SqlCommand( "TaskList_GetUserSortOrderPreferences", cn );
			Command.CommandType = CommandType.StoredProcedure;

			if ( cn.State == ConnectionState.Closed ) cn.Open();

			Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
			Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;

			SqlDataReader dr = Command.ExecuteReader( CommandBehavior.CloseConnection );

			return dr;
		}
		/// <summary>
		/// Sets what method we use to determine which task list to show when the user first logs in
		/// </summary>
		public void ChangeStartupViewOption( UserInformation CurrentUser, StartupViewOptionEnum ViewOption )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_ChangeStartupViewOption", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;
				Command.Parameters.Add( "@StartupViewOption", SqlDbType.VarChar, 20 ).Value = ViewOption.ToString();

				Command.ExecuteNonQuery();
			}
		}

		/// <summary>
		/// Sets the Task List ID to show when the user first logs in
		/// </summary>
		public void ChangeStartupTaskListID( UserInformation CurrentUser, int TaskListID )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_ChangeStartupTaskListID", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;
				Command.Parameters.Add( "@TaskListID", SqlDbType.BigInt ).Value = TaskListID;

				Command.ExecuteNonQuery();
			}
		}

		/// <summary>
		/// Retrieves the task list that this user should see when they first log in.
		/// </summary>
		public long GetStartupTaskListID( UserInformation CurrentUser )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_GetStartupTaskListID", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;

				SqlDataReader dr = Command.ExecuteReader( CommandBehavior.CloseConnection );

				try
				{
					while ( dr.Read() )
					{
						return ( dr[ "TaskListID" ] == DBNull.Value ) ? -1 : Convert.ToInt64( dr[ "TaskListID" ] );
					}
				}
				catch { }
				finally
				{
					dr.Close();
				}

				return -1;
			}
		}

		/// <summary>
		/// Retreives the way that this user wants the first task list shown to be determined
		/// </summary>
		public StartupViewOptionEnum GetStartupViewOption( UserInformation CurrentUser )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_GetStartupViewOption", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;

				SqlDataReader dr = Command.ExecuteReader( CommandBehavior.CloseConnection );

				while ( dr.Read() )
				{
					if ( dr[ "StartupViewOption" ].ToString() == "LastTaskList" )
						return StartupViewOptionEnum.LastTaskList;
					else
						return StartupViewOptionEnum.SpecificTaskList;
				}
				return StartupViewOptionEnum.LastTaskList;
			}
		}
		/// <summary>
		/// Retrieves the number of items that each task list page should display.  Can
		/// be "All" or any integer.
		public string GetNumberOfItemsToDisplayPerPage( UserInformation CurrentUser )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_GetNumberOfItemsToDisplayPerPage", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;

				SqlDataReader dr = Command.ExecuteReader( CommandBehavior.CloseConnection );

				while ( dr.Read() )
				{
					return dr[ "NumberOfItems" ].ToString();
				}
				return "25"; // Default to 25
			}
		}
		/// <summary>
		/// Sets the number of items that should be displayed on each task list page.  Can be
		/// the string "All" or any number.
		/// </summary>
		public void SetNumberOfItemsToDisplayPerPage( UserInformation CurrentUser, string NumberOfItems )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_SetNumberOfItemsToDisplayPerPage", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;
				Command.Parameters.Add( "@NumberOfItems", SqlDbType.VarChar, 20 ).Value = NumberOfItems;

				Command.ExecuteNonQuery();
			}
		}

		public SqlDataReader GetNotificationEmail( SqlConnection cn, UserInformation CurrentUser )
		{
			SqlCommand Command = new SqlCommand( "TaskList_GetNotificationEmail", cn );
			Command.CommandType = CommandType.StoredProcedure;

			if ( cn.State == ConnectionState.Closed ) cn.Open();
			return Command.ExecuteReader( CommandBehavior.CloseConnection );
		}

		public void UpdateNotificationEmail( UserInformation CurrentUser, string NotificationEmail )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_UpdateNotificationEmail", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;
				Command.Parameters.Add( "@NotificationEmail", SqlDbType.VarChar, 5000 ).Value = NotificationEmail;

				Command.ExecuteNonQuery();
			}
		}

		public void UpdateUserNotification( UserInformation CurrentUser, bool ShouldNotify, bool NotifyMe, bool ExcludeBody, int NotifyPeriod, string Email )
		{
			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlCommand Command = new SqlCommand( "TaskList_UpdateUserNotification", cn );
				Command.CommandType = CommandType.StoredProcedure;

				if ( cn.State == ConnectionState.Closed ) cn.Open();

				Command.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
				Command.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;
				Command.Parameters.Add( "@ShouldNotify", SqlDbType.Bit ).Value = ShouldNotify;
				Command.Parameters.Add( "@NotifyMe", SqlDbType.Bit ).Value = NotifyMe;
				Command.Parameters.Add( "@ExcludeBody", SqlDbType.Bit ).Value = ExcludeBody;
				Command.Parameters.Add( "@NotifyPeriod", SqlDbType.BigInt ).Value = NotifyPeriod;
				Command.Parameters.Add( "@NotifyEmail", SqlDbType.VarChar ).Value = ( Email != null && Email.Trim().Length > 0 ? (object)Email.Trim() : DBNull.Value );

				Command.ExecuteNonQuery();
				Command.Connection.Close();
			}
		}

		private string GetCategoryChangedText( UserInformation CurrentUser, TaskListItem NewItem, TaskListItem OldItem )
		{
			string OldCategoryDescription = String.Empty;
			string NewCategoryDescription = String.Empty;

			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlDataReader dr = GetCategoryList( cn, CurrentUser );
				while ( dr.Read() )
				{
					if ( Convert.ToInt32( dr[ "CategoryID" ] ) == OldItem.CategoryID )
						OldCategoryDescription = Convert.ToString( dr[ "Description" ] );

					if ( Convert.ToInt32( dr[ "CategoryID" ] ) == NewItem.CategoryID )
						NewCategoryDescription = Convert.ToString( dr[ "Description" ] );
				}

				return ( "\n[" + DateTime.Now.ToString( "MM/dd/yy HH:mm:ss" ) + " Category changed from " + OldCategoryDescription + " to " + NewCategoryDescription + "]" );
			}
		}
		private TaskListItem AppendCategoryChangedText( UserInformation CurrentUser, TaskListItem NewItem, TaskListItem OldItem )
		{
			NewItem.Body += GetCategoryChangedText( CurrentUser, NewItem, OldItem );

			return NewItem;
		}

		private string GetStatusChangedText( UserInformation CurrentUser, TaskListItem NewItem, TaskListItem OldItem )
		{
			return ( "\n[" + DateTime.Now.ToString( "MM/dd/yy HH:mm:ss" ) + " Status changed from " + OldItem.StatusName + " to " + NewItem.StatusName + "]" );
		}
		private TaskListItem AppendStatusChangedText( UserInformation CurrentUser, TaskListItem NewItem, TaskListItem OldItem )
		{
			NewItem.Body += GetStatusChangedText( CurrentUser, NewItem, OldItem );

			return NewItem;
		}

		private string GetAssignedToChangedText( UserInformation CurrentUser, TaskListItem NewItem, TaskListItem OldItem )
		{
			string message = "";

			if ( OldItem.AssignedUserID >= 0 )
			{
				DataRow oldUser = FindUser( OldItem.AssignedUserID, OldItem.TaskListID );
				if ( oldUser != null ) message += " from " + oldUser[ "Name" ].ToString();
			}

			DataRow newUser = FindUser( NewItem.AssignedUserID, NewItem.TaskListID );
			if ( newUser != null ) message += " to " + newUser[ "Name" ].ToString();

			return ( "\n[" + DateTime.Now.ToString( "MM/dd/yy HH:mm:ss" ) + " Assigned" + message + "]" );
		}
		private TaskListItem AppendAssignedToChangedText( UserInformation CurrentUser, TaskListItem NewItem, TaskListItem OldItem )
		{
			NewItem.Body += GetAssignedToChangedText( CurrentUser, NewItem, OldItem );

			return NewItem;
		}

		private TaskListItem AppendTaskListChangedText( UserInformation CurrentUser, TaskListItem NewItem, TaskListItem OldItem )
		{
			string OldTaskListName = String.Empty;
			string NewTaskListName = String.Empty;

			using ( SqlConnection cn = new SqlConnection( this.ConnectionString ) )
			{
				SqlDataReader dr = this.GetTaskListList( cn, CurrentUser, null );
				while ( dr.Read() )
				{
					if ( Convert.ToInt32( dr[ "TaskListID" ] ) == OldItem.TaskListID )
						OldTaskListName = Convert.ToString( dr[ "TaskListName" ] );

					if ( Convert.ToInt32( dr[ "TaskListID" ] ) == NewItem.TaskListID )
						NewTaskListName = Convert.ToString( dr[ "TaskListName" ] );
				}

				NewItem.Body += ( "\n[" + DateTime.Now.ToString( "MM/dd/yy HH:mm:ss" ) + " Task List changed from " + OldTaskListName + " to " + NewTaskListName + "]" );

				return NewItem;
			}
		}

		private string GetPriorityChangedText( UserInformation CurrentUser, TaskListItem NewItem, TaskListItem OldItem )
		{
			return string.Format( "\n[{0} Priority changed from {1} to {2}]",
				DateTime.Now.ToString( "MM/dd/yy HH:mm:ss" ),
				Priority( OldItem.Priority ),
				Priority( NewItem.Priority ) );
		}
		private TaskListItem AppendPriorityChangedText( UserInformation CurrentUser, TaskListItem NewItem, TaskListItem OldItem )
		{
			NewItem.Body += GetPriorityChangedText( CurrentUser, NewItem, OldItem );

			return NewItem;
		}

		private string GetWorkloadChangedText( UserInformation CurrentUser, TaskListItem NewItem, TaskListItem OldItem )
		{
			return string.Format( "\n[{0} Workload changed from {1} to {2}]",
				DateTime.Now.ToString( "MM/dd/yy HH:mm:ss" ),
				Workload( OldItem.Workload ),
				Workload( NewItem.Workload ) );
		}
		private TaskListItem AppendWorkloadChangedText( UserInformation CurrentUser, TaskListItem NewItem, TaskListItem OldItem )
		{
			NewItem.Body += GetWorkloadChangedText( CurrentUser, NewItem, OldItem );

			return NewItem;
		}

		private string GetDueDateChangedText( UserInformation CurrentUser, TaskListItem NewItem, TaskListItem OldItem )
		{
			string message = "";

			if ( OldItem.DueDate.HasValue ) message += " from " + OldItem.DueDate.Value.ToShortDateString();

			message += " to " + ( NewItem.DueDate.HasValue ? NewItem.DueDate.Value.ToShortDateString() : "[none]" );

			return string.Format( "\n[{0} Due date changed{1}]",
				DateTime.Now.ToString( "MM/dd/yy HH:mm:ss" ),
				message );
		}
		private TaskListItem AppendDueDateChangedText( UserInformation CurrentUser, TaskListItem NewItem, TaskListItem OldItem )
		{
			NewItem.Body += GetDueDateChangedText( CurrentUser, NewItem, OldItem );

			return NewItem;
		}

		private string GetOwnerChangedText( UserInformation CurrentUser, TaskListItem NewItem, TaskListItem OldItem )
		{
			string message = "";

			if ( OldItem.OwnerUserID >= 0 )
			{
				DataRow oldUser = FindUser( OldItem.OwnerUserID, OldItem.TaskListID );
				if ( oldUser != null ) message += " from " + oldUser[ "Name" ].ToString();
			}

			DataRow newUser = FindUser( NewItem.OwnerUserID, NewItem.TaskListID );
			if ( newUser != null ) message += " to " + newUser[ "Name" ].ToString();

			return ( "\n[" + DateTime.Now.ToString( "MM/dd/yy HH:mm:ss" ) + " Owner changed" + message + "]" );
		}
		private TaskListItem AppendOwnerChangedText( UserInformation CurrentUser, TaskListItem NewItem, TaskListItem OldItem )
		{
			NewItem.Body += GetOwnerChangedText( CurrentUser, NewItem, OldItem );

			return NewItem;
		}

		/// <summary>
		/// Send mail
		/// </summary>
		/// <param name="subject">Subject</param>
		/// <param name="body">Body</param>
		public static void SendMail( string from, string to, string subject, string body )
		{
			string server = ConfigurationSettings.AppSettings[ "smtpServer" ];
			string userName = ConfigurationSettings.AppSettings[ "smtpUser" ];
			string password = ConfigurationSettings.AppSettings[ "smtpPassword" ];

			MailMessage message = new MailMessage();
			message.From = from;
			message.To = to;
			message.BodyFormat = ( body.Length > 0 && body[ 0 ] == '<' ) ? MailFormat.Html : MailFormat.Text;
			message.Subject = subject;
			message.Body = body;

			message.Fields.Add( "http://schemas.microsoft.com/cdo/configuration/smtpauthenticate", "1" );
			message.Fields.Add( "http://schemas.microsoft.com/cdo/configuration/sendusername", userName );
			message.Fields.Add( "http://schemas.microsoft.com/cdo/configuration/sendpassword", password );

			SmtpMail.SmtpServer = server;

			try
			{
				SmtpMail.Send( message );
			}
			catch ( Exception ex )
			{
				Trace.WriteLine( "TaskManager SmtpMail failure: " + ex.Message );
			}
		}

		/// <summary>
		/// Get notification settings for task list
		/// </summary>
		public void GetNotifications( DataSet data, UserInformation CurrentUser, long TaskListID )
		{
			using ( SqlConnection cn = new SqlConnection( ConnectionString ) )
			{
				using ( SqlDataAdapter adapter = new SqlDataAdapter( "TaskList_GetNotificationDetails", cn ) )
				{
					adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
					adapter.SelectCommand.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
					adapter.SelectCommand.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;
					adapter.SelectCommand.Parameters.Add( "@TaskListID", SqlDbType.BigInt ).Value = TaskListID;

					adapter.TableMappings.Add( "Table", "TaskListAssignments" );
					adapter.MissingMappingAction = MissingMappingAction.Passthrough;
					adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;

					adapter.Fill( data );
				}
			}
		}

		/// <summary>
		/// Get notification settings for task list
		/// </summary>
		public void GetUserStatusNotifyPreferences( DataSet data, UserInformation CurrentUser )
		{
			using ( SqlConnection cn = new SqlConnection( ConnectionString ) )
			{
				using ( SqlDataAdapter adapter = new SqlDataAdapter( "TaskList_GetUserStatusNotifyPreferences", cn ) )
				{
					adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
					adapter.SelectCommand.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
					adapter.SelectCommand.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;

					adapter.TableMappings.Add( "Table", "TaskListStatus" );
					adapter.TableMappings.Add( "Table1", "TaskListStatusNotifyPreferences" );
					adapter.MissingMappingAction = MissingMappingAction.Passthrough;
					adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;

					adapter.Fill( data );

					data.Tables[ "TaskListStatusNotifyPreferences" ].DefaultView.Sort = "StatusID";
				}
			}
		}

		/// <summary>
		/// Get notification settings for task list
		/// </summary>
		public void GetNotifyPending( DataSet data, UserInformation CurrentUser, long TaskListID, long? TaskID, long? PendingID )
		{
			using ( SqlConnection cn = new SqlConnection( ConnectionString ) )
			{
				using ( SqlDataAdapter adapter = new SqlDataAdapter( "TaskList_GetNotifyPending", cn ) )
				{
					adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
					adapter.SelectCommand.Parameters.Add( "@Username", SqlDbType.VarChar, 50 ).Value = CurrentUser.Username;
					adapter.SelectCommand.Parameters.Add( "@PasswordHash", SqlDbType.VarChar, 50 ).Value = CurrentUser.PasswordHash;
					adapter.SelectCommand.Parameters.Add( "@TaskListID", SqlDbType.BigInt ).Value = TaskListID;
					adapter.SelectCommand.Parameters.Add( "@TaskID", TaskID.HasValue ? (object)TaskID.Value : DBNull.Value );
					adapter.SelectCommand.Parameters.Add( "@pendingID", PendingID.HasValue ? (object)PendingID.Value : DBNull.Value );

					adapter.TableMappings.Add( "Table", "TaskListNotifyPending" );
					adapter.TableMappings.Add( "Table1", "TaskListStatusNotifyPreferences" );
					adapter.MissingMappingAction = MissingMappingAction.Passthrough;
					adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;

					adapter.Fill( data );
				}
			}
		}

		public int GenericCommand( DataTable data, string commandText )
		{
			using ( SqlConnection cn = new SqlConnection( ConnectionString ) )
			{
				SqlDataAdapter adapter = new SqlDataAdapter( commandText, cn );
				adapter.MissingMappingAction = MissingMappingAction.Passthrough;
				adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;

				return adapter.Fill( data );
			}
		}

		public int GenericSelect( DataTable data, string columns, string tableName, string where )
		{
			return GenericCommand( data, string.Format( "SELECT {0} FROM {1}{2}",
				columns,
				tableName,
				( where != null ? " WHERE " + where : "" ) ) );
		}

		public int GenericUpdate( DataTable data, string columns, string tableName )
		{
			using ( SqlConnection cn = new SqlConnection( ConnectionString ) )
			{
				SqlDataAdapter adapter = new SqlDataAdapter( "SELECT " + columns + " FROM " + tableName, cn );
				new SqlCommandBuilder( adapter );

				data.TableName = tableName;
				int result = adapter.Update( data );
				data.AcceptChanges();

				return result;
			}
		}

		private string EscapeSquiggle( string text )
		{
			return ( text != null ) ? text.Replace( "{", "{{" ).Replace( "}", "}}" ) : null;
		}

		/// <summary>
		/// Mail change notification to interested users
		/// </summary>
		private void SendNotification( UserInformation CurrentUser, TaskListItem oldItem, TaskListItem ti, string action, bool detailsInSubject )
		{
			using ( DataSet data = new DataSet() )
			{
				GetTaskListList( data, CurrentUser, ti.TaskListID );

				string listName = ( data.Tables.Contains( "TaskListList" ) && data.Tables[ "TaskListList" ].Rows.Count > 0 )
					? data.Tables[ "TaskListList" ].Rows[ 0 ][ "TaskListName" ].ToString()
					: "(unknown)";

				string subject = "";

				if ( ti.AssignedUserID != -1 )
				{
					DataRow user = FindUser( ti.AssignedUserID, ti.TaskListID );
					if ( user != null ) subject += user[ "Name" ].ToString() + " | ";
				}

				subject += listName + " | " + action + " | " + EscapeSquiggle( ti.Subject );

				if ( detailsInSubject )
				{
					string details = "";

					if ( ti.Priority >= 0 )
					{
						details += " | Priority: " + TaskList.Priority( ti.Priority );
					}

					if ( ti.StatusValue >= 0 && ti.StatusName != null )
					{
						details += " | Status: " + ti.StatusName;
					}

					if ( details.Length > 0 ) subject += details;
				}

				if ( HttpContext.Current != null ) subject = HttpContext.Current.Server.HtmlDecode( subject );

				XslTransform transform = new XslTransform();
				transform.Load( HttpContext.Current.Server.MapPath( "TaskNotification.xsl" ) );

				string body;

				using ( StringWriter writer = new StringWriter() )
				{
					transform.Transform( TaskDetail( CurrentUser, oldItem, ti, listName, action ), null, writer );
					body = writer.ToString();
				}

				/*                string body = "<html>"
									+ "<style>\n"
									+ "  body, html { font-family: Arial, Sans-serif; font-size: 10pt; }\n"
									+ "  table { border-collapse: collapse; }\n"
									+ "  table.dataview1 { border: solid 1px #bbbbbb; }\n"
									+ "  table.dataview1 th, table.dataview1 td { border: solid 1px #bbbbbb; font-size: 10pt; padding: 4px; }\n"
									+ "  table.dataview1 th { background-color: #dddddd; }\n"
									+ "  table.dataview1 textarea { width: 100%; }\n"
									+ "  .timestamp { color: Navy; }\n"
									+ "  .changestamp { color: #777777; font-style: italic; }\n"
									+ "  .ellipsis { color: #888888; }\n"
									+ "</style>\n"
									+ "<head></head>\n"
									+ "<body>\n"
									+ "<p>[This is an automated email. Do not respond to this email]</p>\n"
									+ string.Format( "<p><a id='firstEntry' href='#lastEntry'>Scroll down</a>&nbsp;|&nbsp;<a target='_new' href='{0}'/>Open this task</a>&nbsp;|&nbsp;<a target='_new' href='{1}'>Open <b>{2}</b> task list</a></p>\n", TaskUrl( ti, false ), TaskUrl( ti, true ), listName )
									/*+ string.Format( EscapeSquiggle( AddLineBreaks( FormatTaskText( ti.Body, 1000, 5 ) ) ), listName ) + "\n"*/
				/*                    + "<p><a id='lastEntry' href='#firstEntry'>Scroll up</a></p>\n"
									+ "</body>\n"
									+ "</html>";
				*/
				GetNotifyPending( data, CurrentUser, ti.TaskListID, ti.ID, null );
				GetUserStatusNotifyPreferences( data, CurrentUser );

				DataRowView[] prefs = data.Tables[ "TaskListStatusNotifyPreferences" ].DefaultView.FindRows( ti.StatusValue );

				string bodyHTML = string.Format( EscapeSquiggle( AddLineBreaks( FormatTaskText( ti.Body, 1000, 5 ) ) ), listName );

				if ( data.Tables.Contains( "TaskListNotifyPending" )
					&& ( ( prefs.Length > 0 && true.Equals( prefs[ 0 ][ "Defer" ] ) )
					|| data.Tables[ "TaskListNotifyPending" ].Rows.Count > 0 ) )
				{
					DataRowView row = data.Tables[ "TaskListNotifyPending" ].DefaultView.AddNew();
					row[ "UserID" ] = CurrentUser.UserID;
					row[ "TaskListID" ] = ti.TaskListID;
					row[ "TaskID" ] = ti.ID;
					row[ "NotifySubject" ] = subject;
					row[ "NotifyBody" ] = body;
					row[ "NotifyDetail" ] = bodyHTML;
					row[ "Time" ] = DateTime.Now;
					row.EndEdit();

					GenericUpdate( data.Tables[ "TaskListNotifyPending" ], "*", row.Row.Table.TableName );
				}
				else
				{
					MailNotification( CurrentUser, ti.TaskListID, subject, body, bodyHTML );
				}
			}
		}

		/// <summary>
		/// Mail alternate change notification
		/// </summary>
		private void SendAltNotification( UserInformation CurrentUser, TaskListItem oldItem, TaskListItem ti, string action, bool detailsInSubject )
		{
			using ( DataSet data = new DataSet() )
			{
				GetTaskListList( data, CurrentUser, ti.TaskListID );

				string listName = ( data.Tables.Contains( "TaskListList" ) && data.Tables[ "TaskListList" ].Rows.Count > 0 )
					? data.Tables[ "TaskListList" ].Rows[ 0 ][ "TaskListName" ].ToString()
					: "(unknown)";

				// CJC 10/21/2008 - Added in case StatusName null but not pub'd yet (doesn't seem to need it, but leaving here anyway)
				string subject = ( ti.StatusName != null ? ti.StatusName : "Open" )
					+ " Ticket in Mantis under SPO BTR Solutions";

				if ( HttpContext.Current != null ) subject = HttpContext.Current.Server.HtmlDecode( subject );

				XslTransform transform = new XslTransform();
				transform.Load( HttpContext.Current.Server.MapPath( "AltTaskNotification.xsl" ) );

				string body;

				using ( StringWriter writer = new StringWriter() )
				{
					transform.Transform( TaskDetail( CurrentUser, oldItem, ti, listName, action ), null, writer );
					body = writer.ToString();
				}

//				string bodyHTML = string.Format( EscapeSquiggle( AddLineBreaks( FormatTaskText( ti.Body, 1000, 5 ) ) ), listName );

				SendMail(
					string.Format( "\"{0}\" <{1}>", CurrentUser.DisplayName, CurrentUser.Email ),
					ConfigurationSettings.AppSettings[ "altEmail" ] ?? "cjcavanagh@benefittech.com; philip.parker@buckconsultants.com",
					subject,
					body );
			}
		}

		/// <summary>
		/// Get task detail
		/// </summary>
		/// <param name="ti">Task</param>
		/// <returns>Task detail</returns>
		private XmlDocument TaskDetail( UserInformation currentUser, TaskListItem oldItem, TaskListItem ti, string listName, string action )
		{
			XmlDocument taskInfo = new XmlDocument();
			XmlElement rootElement = AddElement( taskInfo, "Task" );

			try
			{
				bool hasOld = ( oldItem != null );

				rootElement.SetAttribute( "summaryUrl", "https://secure.benefittech.com/Tasks/Summary.aspx" );
				rootElement.SetAttribute( "id", ti.ID.ToString() );
				rootElement.SetAttribute( "taskListUrl", TaskUrl( ti, true ) );
				rootElement.SetAttribute( "taskListName", listName );
				rootElement.SetAttribute( "taskUrl", TaskUrl( ti, false ) );
				rootElement.SetAttribute( "action", action );
				rootElement.SetAttribute( "user", currentUser.DisplayName );
				rootElement.SetAttribute( "userEmail", currentUser.Email );
				rootElement.SetAttribute( "excludeBody", ( currentUser.ExcludeBody || ti.ExcludeBody ).ToString() );

				AddTaskValueElement( rootElement, "Status", hasOld ? oldItem.StatusName : null, ti.StatusName );

				AddTaskValueElement( rootElement, "DueDate",
					( hasOld && oldItem.DueDate.HasValue ) ? oldItem.DueDate.Value.ToShortDateString() : null,
					ti.DueDate.HasValue ? ti.DueDate.Value.ToShortDateString() : null );

				DataRow oldOwner = hasOld ? FindUser( oldItem.OwnerUserID, oldItem.TaskListID ) : null;
				DataRow newOwner = FindUser( ti.OwnerUserID, ti.TaskListID );
				AddTaskValueElement( rootElement, "Owner", ( oldOwner != null ) ? oldOwner[ "Name" ] : null, newOwner[ "Name" ] );

				DataRow oldAssigned = hasOld ? FindUser( oldItem.AssignedUserID, oldItem.TaskListID ) : null;
				DataRow newAssigned = FindUser( ti.AssignedUserID, ti.TaskListID );
				if ( newAssigned != null ) AddTaskValueElement( rootElement, "Assigned", ( oldAssigned != null ) ? oldAssigned[ "Name" ] : null, newAssigned[ "Name" ] );

				DataTable categories = CriteriaData.GetCategories( UserToken );
				AddTaskValueElement( rootElement, "Category",
					hasOld ? categories.Rows.Find( oldItem.CategoryID )[ "Description" ] : null,
					categories.Rows.Find( ti.CategoryID )[ "Description" ] );

				AddTaskValueElement( rootElement, "Priority", hasOld ? Priority( oldItem.Priority ) : null, Priority( ti.Priority ) );

				AddTaskValueElement( rootElement, "Summary", hasOld ? oldItem.Subject : null, ti.Subject );

				AddTaskValueElement( rootElement, "Body",
					hasOld ? string.Format( EscapeSquiggle( AddLineBreaks( FormatTaskText( oldItem.Body, 1000, 5 ) ) ), listName ) : null,
					string.Format( EscapeSquiggle( AddLineBreaks( FormatTaskText( ti.Body, 1000, 5 ) ) ), listName ) );

				TaskListData.TaskListUsersDataTable groups = ConfigData.GetUserGroupsDetail( UserToken, ti.AssignedUserID );

				foreach ( TaskListData.TaskListUsersRow group in groups.Rows )
				{
					if ( !group.IsIncludeNull() && group.Include )
					{
						XmlElement groupElement = rootElement.AppendChild( taskInfo.CreateElement( "UserGroup" ) ) as XmlElement;
						groupElement.SetAttribute( "name", group.UIName );
					}
				}

				foreach ( Attachments.TaskListItemAttachmentsRow attachment in ti.Attachments.TaskListItemAttachments.Rows )
				{
					XmlElement attachElement = rootElement.AppendChild( taskInfo.CreateElement( "Attachment" ) ) as XmlElement;
					attachElement.SetAttribute( "name", attachment.Name );
					attachElement.SetAttribute( "size", Size( attachment.Size ) );
					attachElement.SetAttribute( "url", AttachmentUrl( ti, attachment.ID ) );
				}
			}
			catch ( Exception ex )
			{
				rootElement.AppendChild( taskInfo.CreateElement( "Error" ) ).InnerText = ex.Message + ex.StackTrace;
			}

			return taskInfo;
		}

		/// <summary>
		/// Add XML element
		/// </summary>
		/// <param name="parent">Parent node</param>
		/// <param name="name">Element name</param>
		/// <returns>Element</returns>
		private XmlElement AddElement( XmlNode parent, string name )
		{
			XmlDocument doc = ( parent is XmlDocument ? parent as XmlDocument : parent.OwnerDocument );
			return parent.AppendChild( doc.CreateElement( name ) ) as XmlElement;
		}

		/// <summary>
		/// Add XML element based on old and new values
		/// </summary>
		/// <param name="parent">Parent node</param>
		/// <param name="name">Element name</param>
		/// <param name="oldValue">Old value</param>
		/// <param name="newValue">New value</param>
		/// <param name="propertyName">Property name</param>
		/// <returns>Element</returns>
		private XmlElement AddTaskValueElement( XmlNode parent, string name, object oldValue, object newValue )
		{
			XmlElement element = AddElement( parent, name );
			if ( oldValue != null ) element.SetAttribute( "old", oldValue.ToString() );
			if ( newValue != null ) element.SetAttribute( "new", newValue.ToString() );

			return element;
		}

		/// <summary>
		/// Get URL to task (or list only)
		/// </summary>
		/// <param name="ti">Task</param>
		/// <param name="listOnly">List only?</param>
		/// <returns>URL</returns>
		private string TaskUrl( TaskListItem ti, bool listOnly )
		{
			return string.Format(
				"https://secure.benefittech.com/Tasks/Default.aspx?tl={0}{1}",
				ti.TaskListID,
				!listOnly ? "&tid=" + ti.ID.ToString() : "" );
		}

		/// <summary>
		/// Get attachment URL
		/// </summary>
		/// <param name="ti">Task</param>
		/// <param name="attachmentID">Attachment ID</param>
		/// <returns>Attachment URL</returns>
		private string AttachmentUrl( TaskListItem ti, long attachmentID )
		{
			return TaskUrl( ti, false ) + "&a=" + attachmentID.ToString();
		}

		/// <summary>
		/// Mail change notification to interested users
		/// </summary>
		private void MailNotification( UserInformation CurrentUser, long TaskListID, string subject, string body, string detail )
		{
			using ( DataSet data = new DataSet() )
			{
				GetNotifications( data, CurrentUser, TaskListID );

				if ( data.Tables.Contains( "TaskListAssignments" ) )
				{
					string recipients = "";

					foreach ( DataRow row in data.Tables[ "TaskListAssignments" ].Rows )
					{
						if ( row[ "Notify" ] is bool && (bool)row[ "Notify" ]
							&& !row.IsNull( "NotifyEmail" ) && row[ "NotifyEmail" ].ToString().Length > 0 )
						{
							string name = row.IsNull( "DisplayName" )
								? (string)row[ "Username" ]
								: (string)row[ "DisplayName" ];

							string recipient = string.Format( "\"{0}\" <{1}>",
								name,
								row[ "NotifyEmail" ] );

							string detailHTML = ( !row.IsNull( "ExcludeBody" ) && (bool)row[ "ExcludeBody" ] )
								? ""
								: "<hr/><h3>Task Detail</h3><p>" + detail + "</p>";

							SendMail(
								"\"BTR Task Manager\" <taskmanager@benefittech.com>",
								recipient,
								subject,
								Regex.Replace( body, "<detail>.*</detail>", detailHTML, RegexOptions.Singleline ) );
						}
					}
				}
			}
		}

		/// <summary>
		/// Mail change notification to interested users
		/// </summary>
		public void FlushNotifications( UserInformation CurrentUser, long TaskListID, long? taskID, long? pendingID )
		{
			using ( DataSet data = new DataSet() )
			{
				GetNotifyPending( data, CurrentUser, TaskListID, taskID, pendingID );

				DataTable table = data.Tables[ "TaskListNotifyPending" ];

				for ( int index = 0; index < table.Rows.Count; ++index )
				{
					DataRow row = table.Rows[ index ];

					MailNotification(
						CurrentUser,
						TaskListID,
						!row.IsNull( "NotifySubject" ) ? row[ "NotifySubject" ].ToString() : null,
						!row.IsNull( "NotifyBody" ) ? row[ "NotifyBody" ].ToString() : null,
						!row.IsNull( "NotifyDetail" ) ? row[ "NotifyDetail" ].ToString() : null );

					row.Delete();
				}

				GenericUpdate( table, "*", table.TableName );
			}
		}

		/// <summary>
		/// Get users associated with task list
		/// </summary>
		/// <param name="CurrentUser">Current user</param>
		/// <param name="TaskListID">Task list ID</param>
		/// <returns>Users</returns>
		public static DataTable GetUsers( UserInformation CurrentUser, int TaskListID )
		{
			string cacheKey = "USERS_" + TaskListID.ToString();
			DataTable users = (DataTable)HttpContext.Current.Items[ cacheKey ];

			if ( users == null )
			{
				users = new DataTable( "Users" );
				users.PrimaryKey = new DataColumn[] { users.Columns.Add( "ID" ) };
				users.Columns.Add( "Name" );

				users.Rows.Add( new object[] { -1, "" } );

				using ( SqlConnection cn = new SqlConnection( System.Configuration.ConfigurationSettings.AppSettings[ "ConnectionString" ].ToString() ) )
				{
					SqlDataReader dr = new TaskList().GetUsersAssignedToTaskList( cn, CurrentUser, TaskListID, true );
					while ( dr.Read() )
					{
						if ( users.Rows.Find( dr[ "UserID" ] ) == null )
						{
							string name = dr[ "DisplayName" ] != DBNull.Value ? dr[ "DisplayName" ].ToString() : dr[ "Username" ].ToString();

							users.Rows.Add( new object[] { dr[ "UserID" ], name } );
						}
					}
					dr.Close();
				}

				users.AcceptChanges();
				HttpContext.Current.Items[ cacheKey ] = users;
			}

			return users;
		}

		/// <summary>
		/// Get user notification preferences
		/// </summary>
		/// <param name="CurrentUser">User</param>
		/// <returns>Preferences</returns>
		public static DataSet GetUserPreferences( UserInformation CurrentUser )
		{
			DataSet preferences = (DataSet)HttpContext.Current.Items[ "USERPREFERENCES" ];

			if ( preferences == null )
			{
				preferences = new DataSet();
				preferences.DataSetName = "Preferences";
				new TaskList().GetUserStatusNotifyPreferences( preferences, CurrentUser );

				HttpContext.Current.Items[ "USERPREFERENCES" ] = preferences;
			}

			return preferences;
		}

		/// <summary>
		/// Get task lists for user
		/// </summary>
		/// <param name="CurrentUser">Current user</param>
		/// <returns>Task lists</returns>
		public static DataTable GetUserTaskLists( UserInformation CurrentUser, long UserID )
		{
			DataTable lists = (DataTable)HttpContext.Current.Items[ "TASKLISTS" ];

			if ( lists == null )
			{
				lists = new DataTable( "Task lists" );
				lists.PrimaryKey = new DataColumn[] { lists.Columns.Add( "ID" ) };
				lists.Columns.Add( "Name" );
				lists.Columns.Add( "Assigned", typeof( bool ) );

				using ( SqlConnection cn = new SqlConnection( System.Configuration.ConfigurationSettings.AppSettings[ "ConnectionString" ].ToString() ) )
				{
					SqlDataReader dr = new TaskList().GetTaskListList( cn, CurrentUser, UserID );

					while ( dr.Read() )
					{
						lists.Rows.Add( new object[] { dr[ "TaskListID" ], dr[ "TaskListName" ], dr[ "Assigned" ] } );
					}
					dr.Close();
				}

				lists.AcceptChanges();
				HttpContext.Current.Items[ "TASKLISTS" ] = lists;
			}

			return lists;
		}

		/// <summary>
		/// Get user name
		/// </summary>
		/// <param name="userID">User ID</param>
		/// <returns>User name</returns>
		public static DataRow FindUser( long userID, long taskListID )
		{
			if ( userID == -1 ) return null;

			return TaskList.GetUsers(
				(UserInformation)HttpContext.Current.Session[ "CurrentUser" ],
				(int)taskListID ).Rows.Find( userID );
		}

		/// <summary>
		/// Get user DisplayName from username
		/// </summary>
		/// <param name="username">Username</param>
		/// <returns>Display name</returns>
		public static string UserDisplayName( string username )
		{
			Hashtable users = (Hashtable)HttpContext.Current.Items[ "_ALLUSERS" ];

			if ( users == null )
			{
				DataTable table = new DataTable();
				new TaskList().GenericSelect( table, "Username, DisplayName, NotifyEmail", "TaskListUsers", null );

				users = new Hashtable();

				foreach ( DataRow user in table.Rows )
				{
					string displayName = user.IsNull( "DisplayName" ) ? (string)user[ "Username" ] : (string)user[ "DisplayName" ];
					users[ user[ "Username" ] ] = displayName;
					users[ user[ "NotifyEmail" ] ] = displayName;
				}

				HttpContext.Current.Items[ "_ALLUSERS" ] = users;
			}

			return users.Contains( username ) ? (string)users[ username ] : username;
		}

		/// <summary>
		/// Format task text
		/// </summary>
		/// <param name="text">HTML text</param>
		public static string FormatTaskText( string text, int headLines, int footLines )
		{
			string[] paragraphs = text.Replace( "\r\n", "\n" ).Replace( "\r", "\n" ).Replace( "\t", " " ).Split( '\n' );
			ArrayList formatted = new ArrayList();

			int index = 0;
			int maxChars = headLines * 80;
			bool? lastBlank = ( headLines > 10 ) ? false : (bool?)null;

			// Add first few lines
			for ( ; index < paragraphs.Length && formatted.Count < headLines && maxChars > 0; ++index )
			{
				AddLine( formatted, paragraphs[ index ], ref maxChars, false, ref lastBlank );
			}

			int footIndex = Math.Max( index, paragraphs.Length - footLines );

			ArrayList reverse = new ArrayList();
			maxChars = ( paragraphs.Length - footIndex ) * 80;

			// Add last few lines
			for ( index = paragraphs.Length - 1; index >= footIndex && maxChars > 0; --index )
			{
				AddLine( reverse, paragraphs[ index ], ref maxChars, true, ref lastBlank );
			}

			for ( int reverseIndex = reverse.Count - 1; reverseIndex >= 0; --reverseIndex )
			{
				formatted.Add( reverse[ reverseIndex ] );
			}

			string result = "";

			// Create result text
			foreach ( string line in formatted )
			{
				result += ( result.Length > 0 ? "<br/>" : "" ) + line;
			}

			return result;
		}

		/// <summary>
		/// Add line to formatted list
		/// </summary>
		/// <param name="formatted">Formatted list</param>
		/// <param name="text">Text</param>
		/// <param name="maxChars">Maximum number of characters</param>
		/// <param name="isReverse">Measure characters in reverse?</param>
		/// <param name="lastBlank">Was the last line blank?</param>
		private static void AddLine( ArrayList formatted, string text, ref int maxChars, bool isReverse, ref bool? lastBlank )
		{
			string trimmed = text.Trim();

			if ( trimmed.Length > 0 || ( lastBlank.HasValue && !lastBlank.Value ) )
			{
				if ( lastBlank.HasValue ) lastBlank = ( trimmed.Length < 1 );

				int indent = text.Length - text.TrimStart( null ).Length;
				if ( indent > 0 ) text = text.Substring( 0, indent ).Replace( " ", "&nbsp;" ) + trimmed;

				text = FormatLine( formatted, text, ref maxChars, isReverse, ref lastBlank );
				formatted.Add( text );

				maxChars = Math.Max( 0, maxChars - text.Length );
			}
		}

		/// <summary>
		/// Format line
		/// </summary>
		/// <param name="formatted">Formatted list</param>
		/// <param name="text">Text</param>
		/// <param name="maxChars">Maximum number of characters</param>
		/// <param name="isReverse">Measure characters in reverse?</param>
		/// <param name="lastBlank">Was the last line blank?</param>
		/// <returns>Formatted line</returns>
		private static string FormatLine( ArrayList formatted, string text, ref int maxChars, bool isReverse, ref bool? lastBlank )
		{
			Match match = timeStamp.Match( text );

			if ( match.Length > 0 && match.Groups.Count > 2 )
			{
				if ( lastBlank.HasValue ) lastBlank = true;   // Force skip of blank lines after this timestamp

				return string.Format( "<span class='timestamp'>- {0} by {1}</span>",
					match.Groups[ "time" ].Value, UserDisplayName( match.Groups[ "name" ].Value ) );
			}

			match = oldTimeStamp.Match( text );

			if ( match.Length > 0 && match.Groups.Count > 3 )
			{
				if ( lastBlank.HasValue ) lastBlank = true;   // Force skip of blank lines after this timestamp

				return string.Format( "<span class='timestamp'>- {0} by {1}</span>",
					match.Groups[ "time" ].Value, UserDisplayName( match.Groups[ "name" ].Value ) );
			}

			match = changeStamp.Match( text );

			if ( match.Length > 0 && match.Groups.Count > 2 )
			{
				return string.Format( "<span class='changestamp'>- {0}</span>",
					match.Groups[ "change" ].Value );
			}

			match = oldAttachment.Match( text );

			if ( match.Length > 0 )
			{
				return string.Format( "<span class='changestamp'>- {0}</span>",
					match.Value );
			}

			match = btrInstructions.Match( text );

			if ( match.Length > 0 )
			{
				try
				{
					var content = HttpContext.GetGlobalResourceObject( "Resource", match.Groups[ "name" ].Value ) as string;

					if ( content.Length <= maxChars ) return content;
					else text = "";
				}
				catch { }
			}

			string ellipses = ( text.Length > maxChars ? "<span class='ellipsis'>...</span>" : "" );

			return isReverse
				? ellipses + text.Substring( Math.Max( 0, text.Length - maxChars ) )
				: text.Substring( 0, Math.Min( text.Length, maxChars ) ) + ellipses;
		}

		/// <summary>
		/// Add line breaks (\r\n) to string to avoid email truncation
		/// (apparently done by CDO)
		/// </summary>
		/// <param name="text"></param>
		/// <returns></returns>
		public static string AddLineBreaks( string text )
		{
			string result = "";
			int last = 0;
			int pos = -1;
			int length = 0;
			int maxLength = 120;

			while ( ( pos = text.IndexOfAny( new char[] { ' ', '\t' }, pos + 1 ) ) >= 0 )
			{
				if ( length + pos - last > maxLength )
				{
					result += Environment.NewLine;
					length = 0;
				}

				result += text.Substring( last, pos - last );
				length += pos - last;
				last = pos;
			}

			if ( length + text.Length - last > maxLength ) result += Environment.NewLine;
			result += text.Substring( last );

			return result;
		}

		/// <summary>
		/// Get priority
		/// </summary>
		/// <param name="container">Container</param>
		/// <returns>Priority</returns>
		public static string Priority( long? priority )
		{
			if ( priority >= 100 ) return ( 120 - priority ).ToString();

			switch ( priority )
			{
				case 0: return "Low";
				case 1: return "Medium";
				case 2: return "High";
			}

			return null;
		}

		/// <summary>
		/// Get workload
		/// </summary>
		/// <param name="container">Container</param>
		/// <returns>Workload</returns>
		public static string Workload( long? workload )
		{
			switch ( workload )
			{
				case 0: return "Minor";
				case 1: return "Major";
			}

			return "(None)";
		}

		public static string GetTimeStamp()
		{
			return string.Format( "----- [{0}] by {1}",
				DateTime.Now.ToString( "MM/dd/yy HH:mm:ss" ),
				HttpContext.Current.User.Identity.Name );
		}

		public static void AssignAttachmentTaskID( Attachments attachments, long taskID )
		{
			if ( attachments != null )
			{
				// Make sure correct task ID is assigned
				// (should only kick in when adding new task)
				foreach ( Attachments.TaskListItemAttachmentsRow item in attachments.TaskListItemAttachments.Rows )
				{
					// Make sure correct task ID is assigned
					// (should only kick in when adding new task)
					if ( item.RowState != DataRowState.Deleted && item.TaskID != taskID )
					{
						item.TaskID = taskID;
					}
				}
			}
		}

		/// <summary>
		/// Get changes summary
		/// </summary>
		/// <returns>Summary text</returns>
		public static string GetAttachmentSummary( Attachments attachments )
		{
			StringBuilder result = new StringBuilder();

			foreach ( Attachments.TaskListItemAttachmentsRow item in attachments.TaskListItemAttachments.Rows )
			{
				string time = DateTime.Now.ToString( "MM/dd/yy HH:mm:ss" );

				switch ( item.RowState )
				{
					case DataRowState.Added: result.AppendFormat( "\n[{0} Added attachment: {1}]", time, item.Name, Size( item.Size ) ); break;
					case DataRowState.Deleted: result.AppendFormat( "\n[{0} Deleted attachment: {1}]", time, item[ "Name", DataRowVersion.Original ] ); break;
				}
			}

			return result.ToString();
		}

		/// <summary>
		/// Return item size string
		/// </summary>
		/// <param name="size">Size (bytes)</param>
		/// <returns>Size string</returns>
		public static string Size( long size )
		{
			return string.Format( "({0})",
				( size < 1024 )
					? size.ToString() + " bytes"
					: ( size < 1048576 )
						? Math.Round( (float)size / 1024, 1 ).ToString() + "k"
						: Math.Round( (float)size / 1048576, 1 ).ToString() + "Mb" );
		}

		// Delete attachments
		public static void DeleteAttachments( Attachments attachments )
		{
			if ( attachments != null )
			{
				for ( int index = 0; index < attachments.TaskListItemAttachments.Count; ++index )
				{
					attachments.TaskListItemAttachments[ index ].Delete();
				}

				AttachmentsData.UpdateAttachments( UserToken, -1, attachments );

				attachments.AcceptChanges();
			}
		}

		/// <summary>
		/// Get user token
		/// </summary>
		protected static string UserToken
		{
			get { return (string)HttpContext.Current.Session[ "UserToken" ]; }
		}
	}
}