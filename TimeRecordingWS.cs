using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using BenefitTechnologyResources.GeneralTaskList;
using System.Web.Security;
using BenefitTechnologyResources.GeneralTaskList.WebService;

/// <summary>
/// Summary description for TimeRecordingWS
/// </summary>
[WebService( Namespace = "http://secure.benefittech.com/Tasks/" )]
[WebServiceBinding( ConformsTo = WsiProfiles.BasicProfile1_1 )]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class TimeRecordingWS : System.Web.Services.WebService
{
	public TimeRecordingWS()
	{
		//Uncomment the following line if using designed components 
		//InitializeComponent(); 
	}

	private ServiceCache Cache
	{
		get
		{
			return Session[ "ServiceCache" ] as ServiceCache
				?? (ServiceCache)( Session[ "ServiceCache" ] = new ServiceCache( UserId.Value ) );
		}
	}

	private string UserToken { get { return (string)Session[ "UserToken" ]; } set { Session[ "UserToken" ] = value; } }
	private long? UserId { get { return (long?)Session[ "UserId" ]; } set { Session[ "UserId" ] = value; } }
	private UserInformation CurrentUser { get { return (UserInformation)Session[ "UserInformation" ]; } set { Session[ "UserInformation" ] = value; } }

	[WebMethod( EnableSession = true )]
	public bool Login( string username, string password )
	{
		var passwordHash = FormsAuthentication.HashPasswordForStoringInConfigFile( password, "md5" );
		var user = TaskProvider.Login( username, passwordHash );

		if ( user.UserID == 0 ) return false;

		CurrentUser = user;
		UserId = user.UserID;
		UserToken = user.Username + "|" + user.PasswordHash;

		return true;
	}

	private bool EnsureLoggedIn()
	{
		return UserId.HasValue;
	}

	[WebMethod( EnableSession = true )]
	public TaskProvider.TaskList[] GetActiveTasks()
	{
		if ( !EnsureLoggedIn() ) return null;

		var taskLists = TaskProvider.GetActiveTasks( UserToken, UserId.Value ).ToArray();

		Cache.SetTasks( taskLists.SelectMany( l => l.Tasks ) );

		return taskLists;
	}

	[WebMethod( EnableSession = true )]
	public TaskProvider.TaskTimeRecord[] StartWork( long taskId, Guid workId, double? reminderMinutes )
	{
		if ( !EnsureLoggedIn() ) return null;

		TaskProvider.StartWork(
			UserId.Value,
			taskId,
			reminderMinutes.HasValue ? TimeSpan.FromMinutes( reminderMinutes.Value ) : (TimeSpan?)null );

		return TaskProvider.GetTimeRecording( taskId ).ToArray();
	}

	[WebMethod( EnableSession = true )]
	public TaskProvider.TaskTimeRecord[] StopWork( long taskId, Guid workId, double? elapsedMinutes )
	{
		if ( !EnsureLoggedIn() ) return null;

		TaskProvider.StopWork(
			UserId.Value,
			taskId,
			elapsedMinutes.HasValue ? TimeSpan.FromMinutes( elapsedMinutes.Value ) : (TimeSpan?)null );

		return TaskProvider.GetTimeRecording( taskId ).ToArray();
	}

	[WebMethod( EnableSession = true )]
	public TaskProvider.Task[] GetChanges()
	{
		if ( !EnsureLoggedIn() ) return null;

		TaskProvider.UpdateUserPing( UserId.Value );
		return Cache.GetChanges();
	}
}