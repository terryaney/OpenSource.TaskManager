using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

[Serializable]
public class TaskChangedEventArgs : EventArgs
{
	public long TaskId { get; private set; }
	public long? AssignedUserId { get; private set; }

	public TaskChangedEventArgs( long taskId, long? assignedUserId )
	{
		this.TaskId = taskId;
		this.AssignedUserId = assignedUserId;
	}
}

[Serializable]
public class TaskCreatedEventArgs : TaskChangedEventArgs
{
	public TaskCreatedEventArgs( long taskId, long? assignedUserId ) : base( taskId, assignedUserId )
	{
	}
}

[Serializable]
public class TaskDeletedEventArgs : TaskChangedEventArgs
{
	public TaskDeletedEventArgs( long taskId )
		: base( taskId, null )
	{
	}
}

/// <summary>
/// Summary description for NotificationSink
/// </summary>
public class NotificationSink
{
	private static NotificationSink instance = new NotificationSink();
	private const int maxHistory = 1000;

	private LinkedList<KeyValuePair<Guid, TaskChangedEventArgs>> changes = new LinkedList<KeyValuePair<Guid, TaskChangedEventArgs>>();
	private Dictionary<Guid, LinkedListNode<KeyValuePair<Guid, TaskChangedEventArgs>>> changeIds = new Dictionary<Guid, LinkedListNode<KeyValuePair<Guid, TaskChangedEventArgs>>>();

	public NotificationSink()
	{
	}

	public event EventHandler<TaskChangedEventArgs> TaskChanged;

	public static NotificationSink Instance { get { return instance; } }

	public void RaiseTaskChanged( TaskChangedEventArgs e )
	{
		lock ( changes )
		{
			var key = Guid.NewGuid();
			var node = changes.AddLast( new KeyValuePair<Guid, TaskChangedEventArgs>( key, e ) );
			changeIds[ key ] = node;

			while ( changes.Count > maxHistory )
			{
				var first = changes.First;
				changeIds.Remove( first.Value.Key );
				changes.Remove( first );
			}
		}
	}

	public void RaiseTaskChanged( long taskId, long? assignedUserId )
	{
		RaiseTaskChanged( new TaskChangedEventArgs( taskId, assignedUserId ) );
	}

	public Guid? LastChange
	{
		get
		{
			lock ( changes )
			{
				return ( changes.Count > 0 ) ? changes.Last.Value.Key : (Guid?)null;
			}
		}
	}

	public KeyValuePair<Guid, TaskChangedEventArgs>[] GetChanges( Guid? lastChange )
	{
		lock ( changes )
		{
			var first = ( lastChange.HasValue && changeIds.ContainsKey( lastChange.Value ) )
				? changeIds[ lastChange.Value ].Next
				: changes.First;

			return GetChanges( first ).ToArray();
		}
	}

	private IEnumerable<KeyValuePair<Guid, TaskChangedEventArgs>> GetChanges( LinkedListNode<KeyValuePair<Guid, TaskChangedEventArgs>> node )
	{
		for ( ; node != null; node = node.Next ) yield return node.Value;
	}
}