using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;
using BenefitTechnologyResources.GeneralTaskList.Linq;
using Legacy = BenefitTechnologyResources.GeneralTaskList.WebService;

namespace BenefitTechnologyResources.GeneralTaskList
{
	/// <summary>
	/// Summary description for Class1
	/// </summary>
	public class TaskProvider
	{
		protected static readonly int reminderMinutes = 30;
		protected static Legacy.TaskList service = new Legacy.TaskList();

		[DataContract]
		public class TaskTimeRecord
		{
			[DataMember]
			public Guid Id;
			[DataMember]
			public Guid TaskDetailId;
			[DataMember]
			public long TaskId;
			[DataMember]
			public DateTime StartTime;
			[DataMember]
			public DateTime? StopTime;
			[DataMember]
			public DateTime? ReminderTime;
		}

		[DataContract]
		public class TaskDetailItem
		{
			[DataMember]
			public Guid Id;
			[DataMember]
			public DateTime TimeCreated;
			[DataMember]
			public long TaskId;
			[DataMember]
			public string TaskList;
			[DataMember]
			public string Summary;
			[DataMember]
			public string Detail;
			[DataMember]
			public float Progress;
			[DataMember]
			public TaskTimeRecord[] TimeRecording;
		}

		[DataContract]
		public class Task
		{
			[DataMember]
			public long Id;
			[DataMember]
			public DateTime TimeCreated;
			[DataMember]
			public string TaskList;
			[DataMember]
			public string Subject;
			[DataMember]
			public TaskDetailItem[] Details;
		}

		[DataContract]
		public class TaskList
		{
			[DataMember]
			public string Name;
			[DataMember]
			public Task[] Tasks;
		}

		public TaskProvider()
		{
			//
			// TODO: Add constructor logic here
			//
		}

		/// <summary>
		/// Login the specified user.
		/// </summary>
		/// <param name="encodedUsername">The encoded username.</param>
		/// <param name="passwordHash">The password hash.</param>
		/// <returns></returns>
		public static Legacy.UserInformation Login( string encodedUsername, string passwordHash )
		{
			var userId = service.LogUserIn( encodedUsername, passwordHash );

			var user = new Legacy.UserInformation
			{
				Username = encodedUsername,
				PasswordHash = passwordHash,
				UserID = userId
			};

			return service.GetUserItem( user, userId );
		}

		/// <summary>
		/// Gets the task.
		/// </summary>
		/// <param name="taskId">The task id.</param>
		/// <returns></returns>
		public static Task GetTask( long taskId )
		{
			var dc = new LinqDataProviderDataContext();

			return ( from task in dc.TaskListItems
					 where task.ID == taskId
					 select new Task
					 {
						 Id = task.ID,
						 Subject = task.Subject,
						 Details = new[]
					 {
						 new TaskDetailItem
						 {
							 TaskId = task.ID,
							 TaskList = task.TaskListName.Name,
							 Summary = task.Subject,
							 Detail = task.Body,
							 TimeRecording = ( from r in task.TaskListTimeRecordings
											   select new TaskTimeRecord
											   {
												   Id = r.ID,
												   TaskId = task.ID,
												   StartTime = r.StartTime,
												   StopTime = r.StopTime,
												   ReminderTime = r.ReminderTime
											   } ).ToArray()
						 }
					 }
					 } ).First();
		}

		/// <summary>
		/// Gets the active tasks.
		/// </summary>
		/// <param name="userToken">The user token.</param>
		/// <param name="userId">The user id.</param>
		/// <returns></returns>
		public static IEnumerable<TaskList> GetActiveTasks( string userToken, long userId )
		{
			UpdateUserPing( userId );

			var dc = new LinqDataProviderDataContext();
			dc.ObjectTrackingEnabled = false;
			dc.DeferredLoadingEnabled = false;

			var results = dc.GetMonitorTaskLists( userToken );

			var lists = results.GetResult<TaskListName>().ToArray();
			var tasks = results.GetResult<TaskListItem>().ToLookup( t => t.TaskListID );
			var times = results.GetResult<TaskListTimeRecording>().ToLookup( r => r.TaskID );

			return from l in lists
				   select new TaskList
				   {
					   Name = l.Name,
					   Tasks = ( from t in tasks[ l.ID ]
								 select new Task
								 {
									 Id = t.ID,
									 TaskList = l.Name,
									 Subject = t.Subject,
									 Details = new[]
								 {
									 new TaskDetailItem
									 {
										 TaskId = t.ID,
										 TaskList = l.Name,
										 Summary = t.Subject,
										 Detail = t.Body,
										 TimeRecording = ( from r in times[ t.ID ]
														   select new TaskTimeRecord
														   {
															   Id = r.ID,
															   TaskId = t.ID,
															   StartTime = r.StartTime,
															   StopTime = r.StopTime,
															   ReminderTime = r.ReminderTime
														   } ).ToArray()
									 }
								 }
								 } ).ToArray()
				   };
		}

		/// <summary>
		/// Gets the time recording.
		/// </summary>
		/// <param name="taskId">The task id.</param>
		/// <returns></returns>
		public static IEnumerable<TaskTimeRecord> GetTimeRecording( long taskId )
		{
			var dc = new LinqDataProviderDataContext();

			return from r in dc.TaskListTimeRecordings
				   where r.TaskID == taskId
				   orderby r.StartTime descending
				   select new TaskTimeRecord
				   {
					   Id = r.ID,
					   TaskId = taskId,
					   StartTime = r.StartTime,
					   StopTime = r.StopTime,
					   ReminderTime = r.ReminderTime
				   };
		}

		/// <summary>
		/// Determines whether this instance [can start work] the specified user id.
		/// </summary>
		/// <param name="userId">The user id.</param>
		/// <param name="taskId">The task id.</param>
		/// <returns>
		/// 	<c>true</c> if this instance [can start work] the specified user id; otherwise, <c>false</c>.
		/// </returns>
		public static bool CanStopWork( long userId, long taskId )
		{
			var dc = new LinqDataProviderDataContext();

			return dc.TaskListTimeRecordings
				.Where( r => r.TaskID == taskId && r.UserID == userId )
				.Any( r => !r.StopTime.HasValue );
		}

		/// <summary>
		/// Starts the work.
		/// </summary>
		/// <param name="userId">The user id.</param>
		/// <param name="taskId">The task id.</param>
		/// <param name="reminderTime">The reminder time.</param>
		public static void StartWork( long userId, long taskId, TimeSpan? reminder )
		{
			var dc = new LinqDataProviderDataContext();

			var timeRecord = dc.TaskListTimeRecordings
				.Where( r => r.TaskID == taskId && r.UserID == userId && !r.StopTime.HasValue )
				.FirstOrDefault();

			if ( timeRecord == null )
			{
				timeRecord = new TaskListTimeRecording
				{
					ID = Guid.NewGuid(),
					TaskID = taskId,
					UserID = userId,
					StartTime = DateTime.Now
				};

				dc.TaskListTimeRecordings.InsertOnSubmit( timeRecord );
			}

			timeRecord.ReminderTime = reminder.HasValue ? DateTime.Now + reminder.Value : (DateTime?)null;

			dc.SubmitChanges();

			NotificationSink.Instance.RaiseTaskChanged( taskId, null );
		}

		/// <summary>
		/// Stops the work.
		/// </summary>
		/// <param name="userId">The user id.</param>
		/// <param name="taskId">The task id.</param>
		/// <param name="minutes">The minutes spent.</param>
		public static void StopWork( long userId, long taskId, TimeSpan? elapsedTime )
		{
			var dc = new LinqDataProviderDataContext();

			var timeRecord = dc.TaskListTimeRecordings
				.Where( r => r.TaskID == taskId && r.UserID == userId && !r.StopTime.HasValue )
				.FirstOrDefault();

			var startTime = ( timeRecord != null ) ? timeRecord.StartTime : DateTime.Now;
			var stopTime = elapsedTime.HasValue ? startTime + elapsedTime.Value : DateTime.Now;

			if ( timeRecord == null )
			{
				timeRecord = new TaskListTimeRecording
				{
					ID = Guid.NewGuid(),
					TaskID = taskId,
					UserID = userId,
					StartTime = startTime,
					ReminderTime = null
				};

				dc.TaskListTimeRecordings.InsertOnSubmit( timeRecord );
			}

			timeRecord.StopTime = stopTime;

			dc.SubmitChanges();

			NotificationSink.Instance.RaiseTaskChanged( taskId, null );
		}

		/// <summary>
		/// Updates the user ping.
		/// </summary>
		/// <param name="userId">The user id.</param>
		public static void UpdateUserPing( long userId )
		{
			var dc = new LinqDataProviderDataContext();
			var now = DateTime.Now;

			// Find all open time recordings 

			var dead = from r in dc.TaskListTimeRecordings
					   where !r.StopTime.HasValue
						&& r.ReminderTime.HasValue
						&& r.ReminderTime.Value < now
						&& ( !r.TaskListUser.LastPingTime.HasValue
							|| ( now - r.TaskListUser.LastPingTime.Value ).TotalMinutes > 5 )
					   select r;

			foreach ( var stop in dead )
			{
				stop.StopTime = ( stop.TaskListUser.LastPingTime.HasValue && stop.TaskListUser.LastPingTime.Value > stop.StartTime )
					? stop.TaskListUser.LastPingTime.Value
					: stop.ReminderTime ?? now;
			}

			dc.SubmitChanges();

			var user = dc.TaskListUsers.Where( u => u.ID == userId ).FirstOrDefault();

			if ( user != null )
			{
				user.LastPingTime = now;
				dc.SubmitChanges();
			}
		}
	}
}