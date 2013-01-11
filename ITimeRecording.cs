using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace BenefitTechnologyResources.GeneralTaskList
{
	// NOTE: If you change the interface name "ITimeRecording" here, you must also update the reference to "ITimeRecording" in Web.config.
	[ServiceContract( SessionMode = SessionMode.Required, Namespace = "https://secure.benefittech.com/Tasks/" )]
	public interface ITimeRecording
	{
		[OperationContract]
		bool Login( string username, string password );

		[OperationContract]
		TaskProvider.TaskList[] GetActiveTasks();

		[OperationContract]
		TaskProvider.TaskTimeRecord[] StartWork( long taskId, Guid workId, TimeSpan? reminder );

		[OperationContract]
		TaskProvider.TaskTimeRecord[] StopWork( long taskId, Guid workId, TimeSpan? adjust );

		[OperationContract]
		TaskProvider.Task[] GetChanges();
	}
}