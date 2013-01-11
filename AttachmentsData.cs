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
	/// Summary description for AttachmentData
	/// </summary>
	public class AttachmentsData : DataProviderHelper
	{
		public AttachmentsData()
		{
			//
			// TODO: Add constructor logic here
			//
		}

		/// <summary>
		/// Get attachment
		/// </summary>
		/// <param name="id">Attachment ID</param>
		/// <returns>Attachments</returns>
		public static Attachments GetAttachment( long id )
		{
			using ( Command command = CreateCommand(
				"SELECT * FROM TaskListItemAttachments WHERE [ID]=@id", false ) )
			{
				command.Parameters.Add( "id", id );

				Attachments data = new Attachments();

				using ( IDataProvider provider = GetProvider() ) provider.Fill( data.TaskListItemAttachments, command );

				return data;
			}
		}

		/// <summary>
		/// Get attachments
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <param name="taskID">Task ID</param>
		/// <returns>Attachments</returns>
		public static Attachments GetAttachments( string userToken, long taskID )
		{
			using ( Command command = CreateCommand(
				"SELECT [ID], TaskID, Name, ContentType, DATALENGTH(Content) AS Size, [Time] FROM TaskListItemAttachments a WHERE (TaskID = @TaskID)",
				false ) )
			{
				command.Parameters.Add( "taskID", taskID );

				Attachments data = new Attachments();

				using ( IDataProvider provider = GetProvider() ) provider.Fill( data.TaskListItemAttachments, command );

				return data;
			}
		}

		/// <summary>
		/// Get attachments
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <param name="taskID">Task ID</param>
		/// <returns>Attachments</returns>
		public static int UpdateAttachments( string userToken, long taskID, Attachments attachments )
		{
			using ( Command command = CreateCommand(
				"SELECT [ID], TaskID, Name, ContentType, Content, [Time] FROM TaskListItemAttachments", false ) )
			{
				using ( IDataProvider provider = GetProvider() ) return provider.Update( attachments.TaskListItemAttachments, command );
			}
		}
	}
}