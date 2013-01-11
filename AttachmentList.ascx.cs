using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using BenefitTechnologyResources.GeneralTaskList.WebService;

namespace BenefitTechnologyResources.GeneralTaskList
{
	/// <summary>
	///		Summary description for AttachmentList.
	/// </summary>
	public partial class AttachmentList : System.Web.UI.UserControl
	{
		private bool uploaded = false;

		/// <summary>
		/// Get/set task ID
		/// </summary>
		public long TaskID
		{
			get { return ( ViewState[ "TaskID" ] is long ? (long)ViewState[ "TaskID" ] : -1 ); }
			set { ViewState[ "TaskID" ] = value; Session.Remove( "Attachments" ); }
		}

		/// <summary>
		/// Get attachments
		/// </summary>
		protected Attachments Attachments
		{
			get
			{
				Attachments result = (Attachments)Session[ "Attachments" ];

				if ( result == null )
				{
                    result = AttachmentsData.GetAttachments( UserToken, TaskID );
					result.TaskListItemAttachments.DefaultView.Sort = "[Time], Name";
					Session[ "Attachments" ] = result;
				}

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
			this.list.DeleteCommand += new System.Web.UI.WebControls.DataListCommandEventHandler(this.list_DeleteCommand);

		}
		#endregion

		private void list_ItemCommand(object source, System.Web.UI.WebControls.DataListCommandEventArgs e)
		{
			switch ( e.CommandName )
			{
				case "Download":
				{
					long id = (long)list.DataKeys[ e.Item.ItemIndex ];

					Attachments.TaskListItemAttachmentsRow item = Attachments.TaskListItemAttachments.FindByID( id );

					if ( item != null && !item.IsSizeNull() && item.Size > 0 )
					{
						Response.Clear();
						Response.ContentType = item.IsContentTypeNull() ? "application/octet-stream" : item.ContentType;
						Response.AppendHeader( "content-disposition", string.Format( "attachment; filename={0}", item.Name ) );
						Response.AppendHeader( "content-length", item.Size.ToString() );
						Response.Flush();

						if ( item.IsContentNull() )
						{
                            using ( Attachments attachmentData = AttachmentsData.GetAttachment( id ) )
                            {
                                if ( attachmentData.TaskListItemAttachments.Count > 0 )
                                {
                                    item = attachmentData.TaskListItemAttachments[ 0 ];
                                }
                            }
						}

						Response.OutputStream.Write( item.Content, 0, item.Content.Length );
						Response.End();
					}

					break;
				}
			}
		}

		protected void addAttachment_Click(object sender, System.EventArgs e)
		{
			if ( file.PostedFile != null && file.PostedFile.ContentLength > 0 && !uploaded )
			{
				Attachments.TaskListItemAttachments.AddTaskListItemAttachmentsRow(
					TaskID,
					Path.GetFileName( file.PostedFile.FileName ),
					file.PostedFile.ContentType,
					new BinaryReader( file.PostedFile.InputStream ).ReadBytes( file.PostedFile.ContentLength ),
					file.PostedFile.ContentLength,
                    DateTime.Now );

				uploaded = true;

				list.DataBind();
			}
		}

		private void list_DeleteCommand(object source, System.Web.UI.WebControls.DataListCommandEventArgs e)
		{
			Attachments.TaskListItemAttachments.FindByID( (long)list.DataKeys[ e.Item.ItemIndex ] ).Delete();
			list.DataBind();
		}

		protected string Time( DataListItem item )
		{
			DataRowView rowView = (DataRowView)item.DataItem;

			return rowView[ "Time" ] != DBNull.Value
				? ( (DateTime)rowView[ "Time" ] ).ToString("yyyy/MM/dd HH:mm" )
				: null;
		}

		protected string Size( DataListItem item )
		{
			DataRowView rowView = (DataRowView)item.DataItem;

			return TaskList.Size( rowView[ "Size" ] != DBNull.Value ? (long)rowView[ "Size" ] : 0 );
		}

        // Get
        public Attachments Get( long? taskID )
        {
            // Add any pending attachment
            addAttachment_Click( this, EventArgs.Empty );

            if ( taskID.HasValue && taskID > -1 || TaskID > -1 )
            {
                long id = taskID.HasValue ? (long)taskID : TaskID;

                TaskList.AssignAttachmentTaskID( Attachments, id );
            }

            Attachments attachments = new Attachments();
            attachments.Merge( Attachments, true );

            // Remove content from local dataset
            foreach ( Attachments.TaskListItemAttachmentsRow item in Attachments.TaskListItemAttachments.Rows )
            {
                if ( item.RowState != DataRowState.Deleted ) item[ "Content" ] = DBNull.Value;
            }

            Attachments.AcceptChanges();

            return attachments;
        }

        /// <summary>
        /// Set attachments
        /// </summary>
        /// <param name="attachments">Attachments</param>
        public void Set( Attachments attachments )
        {
            Session[ "Attachments" ] = attachments;
        }

		// Save
		public void Save( long? taskID )
		{
            AttachmentsData.UpdateAttachments( UserToken, taskID.Value, Get( taskID ) );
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