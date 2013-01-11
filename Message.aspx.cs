using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Web.Mail;

namespace BronzeMonkey.GeneralTaskList
{
	/// <summary>
	/// Summary description for Message.
	/// </summary>
	public partial class Message : System.Web.UI.Page
	{
	
		private const string CRLF = "\r\n";

		
		protected void Page_Load(object sender, System.EventArgs e)
		{
			// Put user code to initialize the page here
		
			if (!Page.IsPostBack)
			{
				Pop3 Pop3Server = new Pop3(Session["Pop3ServerUrl"].ToString(),
					Convert.ToInt32(Session["Pop3PortNumber"]),
					Session["Pop3UserName"].ToString(),
					Session["Pop3Password"].ToString()
					);

				Pop3Server.Connect();
				
				int MessageID = Convert.ToInt32(Request.QueryString["MessageID"]);
				MailMessage msg = Pop3Server.GetMessage(MessageID);
				lblFrom.Text = msg.From;
				lblSubject.Text = msg.Subject;
				Literal1.Text = msg.Body.Replace(CRLF, "<br/>");

				Pop3Server.Disconnect();
			}		
		}

		#region Web Form Designer generated code
		protected override void OnInit(EventArgs e)
		{
			//
			// CODEGEN: This call is required by the ASP.NET Web Form Designer.
			//
			InitializeComponent();
			base.OnInit(e);
		}
		
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{    

		}
		#endregion
	}
}
