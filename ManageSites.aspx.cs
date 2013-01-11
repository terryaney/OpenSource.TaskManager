using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using BenefitTechnologyResources.GeneralTaskList.WebService;

namespace BenefitTechnologyResources.GeneralTaskList
{
	/// <summary>
	/// Summary description for ManageApplication.
	/// </summary>
	public partial class ManageSites : System.Web.UI.Page
	{
/*		private enum PanelToDisplay { StatusPanel = 0, CategoryPanel = 1 }
		private enum EditMode { AddNew = 0, Edit = 1 }


        private UserInformation CurrentUser { get { return (UserInformation)Session[ "CurrentUser" ]; } }
        private TaskList tl = new TaskList();
		private string ConnectionString = String.Empty;
		private EditMode CategoryEditMode = EditMode.AddNew;
		private EditMode StatusEditMode = EditMode.AddNew;

		protected void Page_Load(object sender, System.EventArgs e)
		{
			this.ConnectionString = System.Configuration.ConfigurationSettings.AppSettings["ConnectionString"].ToString();
			
			if (ViewState["CategoryEditMode"] != null)
				this.CategoryEditMode = (EditMode)ViewState["CategoryEditMode"];
			
			if (ViewState["StatusEditMode"] != null)
				this.StatusEditMode = (EditMode)ViewState["StatusEditMode"];

			if (!Page.IsPostBack)
			{
				this.imgDeleteSite.Attributes.Add(
					"onclick",
					@"return confirm (""Are you sure you want to delete this site?"");"
				);
			}
		}

        protected override void OnPreRender( EventArgs e )
        {
            base.OnPreRender( e );

            lnkNewSite.Visible = ( views.GetActiveView() != newSite );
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
			this.imgAddSite.Click += new System.Web.UI.ImageClickEventHandler(this.imgAddSite_Click);
			this.imgEditSite.Click += new System.Web.UI.ImageClickEventHandler(this.imgEditSite_Click);
			this.imgDeleteSite.Click += new System.Web.UI.ImageClickEventHandler(this.imgDeleteSite_Click);
			this.imgAddSiteSave.Click += new System.Web.UI.ImageClickEventHandler(this.imgAddSiteSave_Click);
			this.imgAddSiteCancel.Click += new System.Web.UI.ImageClickEventHandler(this.imgAddSiteCancel_Click);

		}
		#endregion

		private void LoadStatusTypes()
		{
			using ( SqlConnection cn = new SqlConnection(System.Configuration.ConfigurationSettings.AppSettings["ConnectionString"].ToString()) )
			{
				SqlDataReader dr = tl.GetStatusList(cn, this.CurrentUser);

				lstSites.Items.Clear();

				while( dr.Read() )
				{
					lstSites.Items.Add(new ListItem(dr["Description"].ToString(), dr["StatusID"].ToString()));
				}

				dr.Close();
			}
		}

		private void EnablePanel(PanelToDisplay ThePanel)
		{
			//pnlStatus.Visible = false;
			//pnlCategory.Visible = false;

			switch (ThePanel) 
			{
				case PanelToDisplay.CategoryPanel:
					//pnlCategory.Visible = true;
					break;
				case PanelToDisplay.StatusPanel:
					//pnlStatus.Visible = true;
					break;
			}
		}
*/
		protected void lnkAddSite_Click(object sender, System.EventArgs e)
		{
/*			ViewState["SiteEditMode"] = EditMode.AddNew;
			txtSiteName.Text = String.Empty;
			txtIconUrl.Text = String.Empty;
			EnablePanel(PanelToDisplay.SitePanel);*/
		}
/*
		protected void lnkEditSite_Click(object sender, System.EventArgs e)
		{
			if (lstCategories.SelectedItem == null) return;

			ViewState["SiteEditMode"] = EditMode.Edit;
			SiteItem ThisSite = SiteItem.GetSiteItem(Convert.ToInt32(lstCategories.SelectedItem.Value), this.ConnectionString);
			this.txtSiteName.Text = ThisSite.Description;
			this.txtIconUrl.Text = ThisSite.IconUrl;
			EnablePanel(PanelToDisplay.SitePanel);
		}

		protected void lnkDeleteSite_Click(object sender, System.EventArgs e)
		{
			if (lstCategories.SelectedItem == null) return;

			SiteItem.DeleteSiteItem(Convert.ToInt32(lstCategories.SelectedItem.Value), this.ConnectionString);
			lstCategories.Items.Remove(lstCategories.SelectedItem);
		}
*/
		protected void lnkAddSiteSave_Click(object sender, System.EventArgs e)
		{
/*			if( this.SiteEditMode == EditMode.AddNew)
			{
				int NewSiteID = SiteItem.AddSiteItem(txtSiteName.Text, txtIconUrl.Text, this.ConnectionString);
				lstCategories.Items.Add(new ListItem(txtSiteName.Text, NewSiteID.ToString()));
			}
			else if( this.SiteEditMode == EditMode.Edit)
			{
				SiteItem ThisSite = SiteItem.GetSiteItem(
					Convert.ToInt32(lstCategories.SelectedItem.Value), this.ConnectionString);
			
				ThisSite.Description = this.txtSiteName.Text;
				ThisSite.IconUrl = this.txtIconUrl.Text;
				ThisSite.Update(this.ConnectionString);
				lstCategories.SelectedItem.Text = txtSiteName.Text;
			}

			//pnlSite.Visible = false;*/
		}

		protected void lnkAddSiteCancel_Click(object sender, System.EventArgs e)
		{
			//pnlSite.Visible = false;
		}
/*
		private void imgAddSiteCancel_Click(object sender, System.Web.UI.ImageClickEventArgs e)
		{
			//pnlSite.Visible = false;
		}

		private void imgAddSiteSave_Click(object sender, System.Web.UI.ImageClickEventArgs e)
		{
			lnkAddSiteSave_Click(this.lnkAddSite, new EventArgs());
		}

		private void imgAddSite_Click(object sender, System.Web.UI.ImageClickEventArgs e)
		{
			lnkAddSite_Click(lnkAddSite, new EventArgs());
		}

		private void imgEditSite_Click(object sender, System.Web.UI.ImageClickEventArgs e)
		{
			lnkEditSite_Click(lnkEditSite, new EventArgs());
		}

		private void imgDeleteSite_Click(object sender, System.Web.UI.ImageClickEventArgs e)
		{
			lnkDeleteSite_Click(lnkDeleteSite, new EventArgs());
		}

        protected void sitesPage_Click( object sender, EventArgs e )
        {
            views.SetActiveView( categories );
            categories.Focus();
        }
*/
        protected void newSitePage_Click( object sender, EventArgs e )
        {
/*            views.SetActiveView( newSite );
            newSite.Focus();*/
        }

    }
}