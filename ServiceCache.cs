using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BenefitTechnologyResources.GeneralTaskList
{
	/// <summary>
	/// Summary description for ServiceCache
	/// </summary>
	public class ServiceCache
	{
		private object lockObj = new object();
		private long userId;
		private Dictionary<long, TaskProvider.Task> tasks;
		private Guid? lastNotification;

		public ServiceCache( long userId )
		{
			this.userId = userId;
			lastNotification = NotificationSink.Instance.LastChange;
		}

		public void SetTasks( IEnumerable<TaskProvider.Task> tasks )
		{
			lock ( lockObj )
			{
				this.tasks = tasks.ToDictionary( t => t.Id );
			}
		}

		public TaskProvider.Task[] GetChanges()
		{
			lock ( lockObj )
			{
				var changes = NotificationSink.Instance.GetChanges( lastNotification )
					.Where( c => IsRelevantTask( c.Value ) )
					.ToArray();

				if ( changes.Length > 0 ) lastNotification = changes.Last().Key;

				return changes.Select( c => GetTask( c.Value.TaskId ) ).ToArray();
			}
		}

		private bool IsRelevantTask( TaskChangedEventArgs e )
		{
			return tasks.ContainsKey( e.TaskId )
				|| e.AssignedUserId == userId;
		}

		private TaskProvider.Task GetTask( long taskId )
		{
			return tasks.ContainsKey( taskId )
				? tasks[ taskId ]
				: tasks[ taskId ] = TaskProvider.GetTask( taskId );
		}
	}
}