using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using BTR.Data.Provider;

namespace BenefitTechnologyResources.GeneralTaskList
{
	/// <summary>
	/// Summary description for DataProviderHelper
	/// </summary>
	[Serializable]
	public class DataProviderHelper
	{
		public DataProviderHelper()
		{
			//
			// TODO: Add constructor logic here
			//
		}

		#region Command and parameter helpers

		/// <summary>
		/// Create Command
		/// </summary>
		/// <param name="commandText">Command text</param>
		/// <param name="isStoredProcedure">Is stores procedure?</param>
		/// <returns>Command</returns>
		protected static Command CreateCommand( string commandText, bool isStoredProcedure )
		{
			Command command = new Command(
				commandText,
				isStoredProcedure ? CommandType.StoredProcedure : CommandType.Text );

			command.Timeout = 10000;

			return command;
		}

		/// <summary>
		/// Create Command, initialized with user token
		/// </summary>
		/// <param name="commandText">Command text</param>
		/// <param name="userToken">User token</param>
		/// <param name="isStoredProcedure">Is stored procedure?</param>
		/// <returns>Command</returns>
		protected static Command CreateCommand( string commandText, string userToken, bool isStoredProcedure )
		{
			string[] tokens = userToken.Split( '|' );
			return CreateCommand( commandText, tokens[ 0 ], tokens[ 1 ], isStoredProcedure );
		}

		/// <summary>
		/// Create Command, initialized with user name and password hash
		/// </summary>
		/// <param name="commandText">Command text</param>
		/// <param name="userName">User name</param>
		/// <param name="passwordHash">Password hash</param>
		/// <param name="isStoredProcedure">Is stored procedure?</param>
		/// <returns>Command</returns>
		protected static Command CreateCommand(
			string commandText,
			string userName,
			string passwordHash,
			bool isStoredProcedure )
		{
			Command command = CreateCommand( commandText, isStoredProcedure );

			command.Parameters.Add( "UserName", userName );
			command.Parameters.Add( "PasswordHash", passwordHash );

			return command;
		}

		/// <summary>
		/// Get a data provider
		/// </summary>
		/// <returns>A data provider</returns>
		protected static IDataProvider GetProvider()
		{
			return DataProviderFactory.Create( BTR.Core.Utility.DataSource.TaskManager );
		}

		#endregion
	}
}