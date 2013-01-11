using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.Text;
using System.Web.Security;
using BenefitTechnologyResources.GeneralTaskList;
using BenefitTechnologyResources.GeneralTaskList.WebService;

namespace BenefitTechnologyResources.GeneralTaskList
{
	// NOTE: If you change the class name "TimeRecording" here, you must also update the reference to "TimeRecording" in Web.config.
	public class TimeRecording : ITimeRecording
	{
		private ServiceCache cache = null;

		protected long? UserId { get; private set; }
		protected string UserToken { get; private set; }
		protected UserInformation CurrentUser { get; private set; }

		public TimeRecording()
		{
		}

		public bool Login( string username, string password )
		{
			var passwordHash = FormsAuthentication.HashPasswordForStoringInConfigFile( password, "md5" );
			var user = TaskProvider.Login( username, passwordHash );

			if ( user.UserID == 0 ) return false;

			CurrentUser = user;
			UserId = user.UserID;
			UserToken = user.Username + "|" + user.PasswordHash;

			cache = new ServiceCache( UserId.Value );

			return true;
		}

		public TaskProvider.TaskList[] GetActiveTasks()
		{
			var taskLists = TaskProvider.GetActiveTasks( UserToken, UserId.Value ).ToArray();

			cache.SetTasks( taskLists.SelectMany( l => l.Tasks ) );

			return taskLists;
		}

		public TaskProvider.TaskTimeRecord[] StartWork( long taskId, Guid workId, TimeSpan? reminder )
		{
			TaskProvider.StartWork( UserId.Value, taskId, reminder );
			return TaskProvider.GetTimeRecording( taskId ).ToArray();
		}

		public TaskProvider.TaskTimeRecord[] StopWork( long taskId, Guid workId, TimeSpan? elapsed )
		{
			TaskProvider.StopWork( UserId.Value, taskId, elapsed );
			return TaskProvider.GetTimeRecording( taskId ).ToArray();
		}

		public TaskProvider.Task[] GetChanges()
		{
			return cache.GetChanges();
		}
	}
}