using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Configuration;
using BenefitTechnologyResources.GeneralTaskList.WebService;

namespace BenefitTechnologyResources.GeneralTaskList
{
	/// <summary>
	/// Summary description for ManageNotification.
	/// </summary>
	public partial class ManageNotification : System.Web.UI.Page
	{

        private UserInformation CurrentUser { get { return (UserInformation)Session[ "CurrentUser" ]; } }
        private BenefitTechnologyResources.GeneralTaskList.WebService.TaskList tl = new BenefitTechnologyResources.GeneralTaskList.WebService.TaskList();
		private string ConnectionString = String.Empty;

		protected void Page_Load(object sender, System.EventArgs e)
		{
			this.ConnectionString = ConfigurationSettings.AppSettings["ConnectionString"].ToString();
      
			if (!Page.IsPostBack)
				LoadNotificationEmail();

		}

		private void LoadNotificationEmail()
		{
			using ( SqlConnection cn = new SqlConnection(System.Configuration.ConfigurationSettings.AppSettings["ConnectionString"].ToString()) )
			{
				SqlDataReader dr = tl.GetNotificationEmail( cn, CurrentUser );
				if( dr.Read() )
					txtEmail.Text = dr["NotificationEmail"].ToString();

				dr.Close();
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
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{    

		}
		#endregion

		protected void lnkSave_Click(object sender, System.EventArgs e)
		{
			tl.UpdateNotificationEmail(CurrentUser, txtEmail.Text);
		}
	}
}