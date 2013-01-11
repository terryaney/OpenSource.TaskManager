using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Web;
using System.Web.SessionState;
using System.Web.Security;
using System.Security.Principal;
using BenefitTechnologyResources.GeneralTaskList.WebService;

namespace BenefitTechnologyResources.GeneralTaskList
{
	/// <summary>
	/// Summary description for Global.
	/// </summary>
	public class Global : System.Web.HttpApplication
	{
		public Global()
		{
			InitializeComponent();
		}

		protected void Application_Start( Object sender, EventArgs e )
		{

		}

		protected void Session_Start( Object sender, EventArgs e )
		{
			try
			{
				IPrincipal user = HttpContext.Current.User;

				if ( user != null && user.Identity.IsAuthenticated && Session[ "CurrentUser" ] == null )
				{
					TaskList tl = new TaskList();
					UserInformation CurrentUser = new UserInformation();
					CurrentUser.Username = user.Identity.Name;
					CurrentUser.UserID = tl.LogUserInFromCookie( CurrentUser.Username );
					CurrentUser = tl.GetUserItem( CurrentUser, CurrentUser.UserID );
					Session[ "CurrentUser" ] = CurrentUser;
					Session[ "UserToken" ] = CurrentUser.Username + "|" + CurrentUser.PasswordHash;
					Session[ "UserID" ] = CurrentUser.UserID;
				}
			}
			catch { }
		}

		protected void Application_BeginRequest( Object sender, EventArgs e )
		{
		}

		protected void Application_EndRequest( Object sender, EventArgs e )
		{

		}

		protected void Application_AuthenticateRequest( Object sender, EventArgs e )
		{
			/*            HttpCookie authCookie = Request.Cookies[ FormsAuthentication.FormsCookieName ];

									if ( authCookie != null )
									{
										try
										{
											FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt( authCookie.Value );

											Trace.WriteLine( string.Format( "Decrypted auth cookie: {0}, {1}, {2}, {3}, {4}",
												new FormsIdentity( ticket ).Name, ticket.Expiration, ticket.Expired, ticket.CookiePath, ticket.IsPersistent ) );
										}
										catch ( Exception ex )
										{
											string message = ex.Message;

											while ( ex.InnerException != null )
											{
												message += Environment.NewLine + ex.Message;
												ex = ex.InnerException;
											}

											Trace.WriteLine( "Failed to decrypt auth cookie: " + message );
										}
									}
									else
									{
										Trace.WriteLine( "Auth cookie was null :o(" );
									}*/
		}

		protected void Application_Error( Object sender, EventArgs e )
		{
			if ( !Debugger.IsAttached )
			{
				// VS.NET 2003 requests 'get_aspx_ver.aspx' (a deliberately non-existent file)
				// when you open the project...
				if ( Request.PhysicalPath.IndexOf( "get_aspx_ver.aspx" ) < 0 )
				{
					Exception objErr = Server.GetLastError().GetBaseException();
					UserInformation currentUser = Session[ "CurrentUser" ] as UserInformation;

					string body = string.Format( "<h4>Task Manager runtime error</h4>"
						+ "<style>td {{ font-size: 10pt; padding: 2px; }} th {{ font-size: 10pt; text-align: right; padding: 2px; }} .callStack {{ font-size: 8pt; }}</style>"
						+ "<table border='0'>"
						+ "<tr><th>URL:</th><td>{0}</td></tr>"
						+ "<tr><th>User:</th><td>{1}</td></tr>"
						+ "</table>"
						+ "<p><b>Error:</b><br/>{2}</p>"
						+ "<p><b>Call stack:</b><br/><div class='callStack'>{3}</div></p>",
						Request.Url.ToString(),
						currentUser.DisplayName,
						objErr.Message,
						objErr.StackTrace );

					//					Trace.WriteLine( body );

					BTR.Core.Utility.EmailHelper.SendEmail(
						BTR.Core.Utility.EmailHelper.SupportEmails,
						"\"BTR Task Manager\" <taskmanager@benefittech.com>",
						"Task Manager runtime error",
						body );

					Server.ClearError();
					FormsAuthentication.SignOut();
					//FormsAuthentication.RedirectToLoginPage();
				}
			}
		}

		protected void Session_End( Object sender, EventArgs e )
		{

		}

		protected void Application_End( Object sender, EventArgs e )
		{

		}

		#region Web Form Designer generated code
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

