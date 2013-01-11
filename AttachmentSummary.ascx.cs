using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using BenefitTechnologyResources.GeneralTaskList.WebService;

namespace BenefitTechnologyResources.GeneralTaskList
{
	/// <summary>
	///		Summary description for AttachmentList.
	/// </summary>
	public partial class AttachmentSummary : System.Web.UI.UserControl
	{
		/// <summary>
		/// Get/set task ID
		/// </summary>
		public long TaskID
		{
			get { return ( ViewState[ "TaskID" ] is long ? (long)ViewState[ "TaskID" ] : -1 ); }
			set { ViewState[ "TaskID" ] = value; }
		}

		/// <summary>
		/// Get attachments
		/// </summary>
		protected Attachments Attachments
		{
			get
			{
				Attachments result = AttachmentsData.GetAttachments( UserToken, TaskID );
				result.TaskListItemAttachments.DefaultView.Sort = "[Time], Name";

				return result;
			}
		}

		#region Web Form Designer generated code
		override protected void OnInit(EventArgs e)
		{
			//
			// CODEGEN: This call is required by the ASP.NET Web Form Designer.
			//
			InitializeComponent();
			base.OnInit(e);
		}
		
		/// <summary>
		///		Required method for Designer support - do not modify
		///		the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.list.ItemCommand += new System.Web.UI.WebControls.DataListCommandEventHandler(this.list_ItemCommand);

		}
		#endregion

		private void list_ItemCommand(object source, System.Web.UI.WebControls.DataListCommandEventArgs e)
		{
			switch ( e.CommandName )
			{
				case "Download":
				{
					long id = (long)list.DataKeys[ e.Item.ItemIndex ];

					using ( Attachments attachmentData = AttachmentsData.GetAttachment( id ) )
					{
						if ( attachmentData.TaskListItemAttachments.Count > 0 )
						{
							Attachments.TaskListItemAttachmentsRow item = attachmentData.TaskListItemAttachments[ 0 ];

							if ( item != null )
							{
								Response.Clear();
								Response.ContentType = item.IsContentTypeNull() ? "application/octet-stream" : item.ContentType;
								Response.AppendHeader( "content-disposition", string.Format( "attachment; filename={0}", item.Name ) );
								Response.AppendHeader( "content-length", item.Content.Length.ToString() );
								Response.Flush();

								Response.OutputStream.Write( item.Content, 0, item.Content.Length );
								Response.End();
							}
						}
					}

					break;
				}
			}
		}

		protected string Time( DataListItem item )
		{
			DataRowView rowView = (DataRowView)item.DataItem;

			return rowView[ "Time" ] != DBNull.Value
				? ( (DateTime)rowView[ "Time" ] ).ToString( "yyyy/MM/dd HH:mm" )
				: null;
		}

		protected string Size( DataListItem item )
		{
			DataRowView rowView = (DataRowView)item.DataItem;

			return TaskList.Size( rowView[ "Size" ] != DBNull.Value ? (long)rowView[ "Size" ] : 0 );
		}

        /// <summary>
        /// Get user token
        /// </summary>
        protected static string UserToken
        {
            get { return (string)HttpContext.Current.Session[ "UserToken" ]; }
        }
    }
}