using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Linq.Mapping;
using System.Data.Linq;
using System.Reflection;

namespace BenefitTechnologyResources.GeneralTaskList.Linq
{
	/// <summary>
	/// Summary description for LinqDataProvider
	/// </summary>
	public partial class LinqDataProviderDataContext
	{
		[Function( Name = "dbo.GetMonitorTasks" )]
		[ResultType( typeof( TaskListName ) )]
		[ResultType( typeof( TaskListItem ) )]
		[ResultType( typeof( TaskListTimeRecording ) )]
		public IMultipleResults GetMonitorTaskLists( string userToken )
		{
			var result = ExecuteMethodCall( this, ( (MethodInfo)( MethodInfo.GetCurrentMethod() ) ), userToken );

			return (IMultipleResults)( result.ReturnValue );
		}
	}
}