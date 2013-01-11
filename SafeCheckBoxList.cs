using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for SafeDropDownList
/// </summary>
namespace BenefitTechnologyResources.GeneralTaskList
{
	public class SafeCheckBoxList : CheckBoxList

	{
		public SafeCheckBoxList()
		{
			//
			// TODO: Add constructor logic here
			//
		}

		public string DataCheckedField { get; set; }

		protected override void PerformDataBinding( System.Collections.IEnumerable dataSource )
		{
			try
			{
				base.PerformDataBinding( dataSource );

				if ( DataCheckedField != null )
				{
					foreach ( var oi in dataSource.Cast<object>().Zip( Items.Cast<ListItem>(), ( o, i ) => new { Data = o, Item = i } ) )
					{
						oi.Item.Selected = (bool?)DataBinder.Eval( oi.Data, DataCheckedField ) ?? false;
					}
				}
			}
			catch
			{
			}
		}
	}
}