using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Web.Caching;

namespace BenefitTechnologyResources.GeneralTaskList
{
	public partial class MasterPage : System.Web.UI.MasterPage
	{
		protected void Page_Load( object sender, EventArgs e )
		{
			if ( ViewState[ "REDIRECTED" ] == null
				&& Session[ "REDIRECTED" ] == null
				&& !Request.Url.OriginalString.ToLower().Contains( "localhost" )
				&& !Request.IsSecureConnection )
			{
				Session[ "REDIRECTED" ] = true;

				string url = string.Format( "https://{0}{1}", Request.Url.Host, Request.Url.PathAndQuery );

				//Response.Write( "Redirecting from " + Request.Url.ToString() + " to " + url );

				Response.Redirect( url, true );
			}

			ViewState[ "REDIRECTED" ] = true;
		}
	}
}