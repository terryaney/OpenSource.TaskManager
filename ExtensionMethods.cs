using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace BenefitTechnologyResources.GeneralTaskList
{
	public static class ExtensionMethods
	{
		public static long? GetCommandId( this EventArgs e )
		{
			long taskListId;

			return ( e is CommandEventArgs && long.TryParse( Convert.ToString( ( (CommandEventArgs)e ).CommandArgument ), out taskListId ) )
				? (long?)taskListId
				: null;
		}
	}
}