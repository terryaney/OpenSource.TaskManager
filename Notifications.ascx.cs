using System;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

namespace BenefitTechnologyResources.GeneralTaskList
{
	/// <summary>
	///		Summary description for Notifications.
	/// </summary>
	public partial class Notifications : System.Web.UI.UserControl
	{
		protected System.Data.DataSet notificationData;

		protected void Page_Load( object sender, System.EventArgs e )
		{
		}

		protected string UserName( object item )
		{
			DataRowView rowView = (DataRowView)item;

			return ( rowView[ "DisplayName" ] == DBNull.Value )
				? (string)rowView[ "Username" ]
				: (string)rowView[ "DisplayName" ];
		}
	}
}