using System;
using System.Collections;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

namespace BenefitTechnologyResources.GeneralTaskList
{
	/// <summary>
	///		Summary description for IncludeExclude.
	/// </summary>
	public partial class IncludeExclude : System.Web.UI.UserControl
	{
		private string valueField = "ID";
		private string textField = "Name";
		private string includeField = "Include";

		private DataTable dataSource;
		private DataView excludeData;
		private DataView includeData;

		protected void Page_Load(object sender, System.EventArgs e)
		{
			// Put user code to initialize the page here
		}

		public DataTable DataSource
		{
			get { return dataSource; }
			set { dataSource = value; }
		}

		public string ValueField { get { return valueField; } set { valueField = value; } }
		public string TextField { get { return textField; } set { textField = value; } }
		public string IncludeField { get { return includeField; } set { includeField = value; } }

		/// <summary>
		/// Get exclude data
		/// </summary>
		protected DataView ExcludeData
		{
			get
			{
				if ( excludeData == null )
				{
					excludeData = new DataView( DataSource, string.Format( "{0} IS NULL OR {0}=0", includeField ), textField, DataViewRowState.CurrentRows );
				}

				return excludeData;
			}
		}

		/// <summary>
		/// Get include data
		/// </summary>
		protected DataView IncludeData
		{
			get
			{
				if ( includeData == null )
				{
					includeData = new DataView( DataSource, includeField + "<>0", textField, DataViewRowState.CurrentRows );
				}

				return includeData;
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

		}
		#endregion

		/// <summary>
		/// Include
		/// </summary>
		protected void includeButton_Click(object sender, System.EventArgs e)
		{
			ArrayList items = new ArrayList();

			foreach ( ListItem item in excludeList.Items )
			{
				if ( item.Selected ) items.Add( item );
			}

			foreach ( ListItem item in items )
			{
				excludeList.Items.Remove( item );
				includeList.Items.Add( item );
				item.Selected = true;
			}
		}

		/// <summary>
		/// Exclude
		/// </summary>
		protected void excludeButton_Click(object sender, System.EventArgs e)
		{
			ArrayList items = new ArrayList();

			foreach ( ListItem item in includeList.Items )
			{
				if ( item.Selected ) items.Add( item );
			}

			foreach ( ListItem item in items )
			{
				includeList.Items.Remove( item );
				excludeList.Items.Add( item );
				item.Selected = true;
			}
		}

		/// <summary>
		/// Update DataTable with changes
		/// </summary>
		/// <param name="table"></param>
		public void Update( DataTable table )
		{
			foreach ( DataRow row in table.Rows )
			{
				bool include = ( includeList.Items.FindByValue( row[ valueField ].ToString() ) != null );

				if ( !include.Equals( row[ includeField ] ) ) row[ includeField ] = include;
			}
		}
	}
}