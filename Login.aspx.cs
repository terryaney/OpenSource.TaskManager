using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using BenefitTechnologyResources.GeneralTaskList;
using BenefitTechnologyResources.GeneralTaskList.WebService;

namespace BenefitTechnologyResources.GeneralTaskList
{
	public partial class LoginPage : System.Web.UI.Page
	{
		private TaskList tl = new TaskList();
		private UserInformation CurrentUser = new UserInformation();

		protected override void OnLoad( EventArgs e )
		{
			base.OnLoad( e );
			login.Focus();
		}

		protected void login_Authenticate( object sender, AuthenticateEventArgs e )
		{
			CurrentUser.Username = Server.HtmlEncode( login.UserName );
			CurrentUser.PasswordHash = FormsAuthentication.HashPasswordForStoringInConfigFile( Server.HtmlEncode( login.Password ), "md5" );
			CurrentUser.UserID = tl.LogUserIn( CurrentUser.Username, CurrentUser.PasswordHash );
			CurrentUser = tl.GetUserItem( CurrentUser, CurrentUser.UserID );

			// Retrieve the count of the task lists this user is assigned to.
			// do not let them log in if they are not assigned to a task list
			int TaskListCount = 0;
			using ( SqlConnection cn = new SqlConnection( System.Configuration.ConfigurationSettings.AppSettings[ "ConnectionString" ].ToString() ) )
			{
				System.Data.SqlClient.SqlDataReader dr = tl.GetUserTaskLists( cn, CurrentUser, CurrentUser.UserID );
				while ( dr.Read() )
				{
					if ( dr[ "TaskListID" ] != null ) TaskListCount++;
				}
				dr.Close();
			}
			if ( CurrentUser.UserID == 0 )
			{
				login.FailureText = "Invalid Username or Password";
				/*            lblLoginInvalid.Visible = true;
							lblLoginInvalid.Text = "Invalid Username or Password";*/
			}
			else if ( TaskListCount == 0 )
			{
				login.FailureText = "User is not assigned to any Task Lists";
				/*            lblLoginInvalid.Visible = true;
							lblLoginInvalid.Text = "User is not assigned to any Task Lists";*/
			}
			else
			{
				e.Authenticated = true;
				// and log the user in
				//            lblLoginInvalid.Visible = false;
				Session[ "CurrentUser" ] = CurrentUser;
				Session[ "UserToken" ] = CurrentUser.Username + "|" + CurrentUser.PasswordHash;
				Session[ "UserID" ] = CurrentUser.UserID;

				//            FormsAuthentication.RedirectFromLoginPage( CurrentUser.Username, chkRememberMe.Checked, FormsAuthentication.FormsCookiePath );
			}
		}
	}
}