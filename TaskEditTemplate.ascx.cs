using System;
using System.Data;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using BenefitTechnologyResources.GeneralTaskList;
using BenefitTechnologyResources.GeneralTaskList.WebService;

namespace BenefitTechnologyResources.GeneralTaskList
{
	public partial class TaskEditTemplate : System.Web.UI.UserControl
	{
		public event EventHandler Save;
		public event EventHandler Cancel;
		public event EventHandler Delete;

		private TaskListData criteria;

		protected void criteriaData_Selecting( object sender, ObjectDataSourceSelectingEventArgs e )
		{
			e.InputParameters[ "taskListID" ] = TaskListID;
			e.InputParameters[ "taskID" ] = TaskID;
			e.InputParameters[ "isAdd" ] = IsAdd;
		}

		protected override void OnLoad( EventArgs e )
		{
			base.OnLoad( e );

			if ( ViewState[ "Sites" ] != null )
			{
				var lookup = SiteAssignments.ToDictionary( sa => sa.Id );

				foreach ( var i in sites.Items.Cast<ListItem>() )
				{
					lookup[ long.Parse( i.Value ) ].IsAssigned = i.Selected;
				}
			}
		}

		/// <summary>
		/// Get criteria options
		/// </summary>
		public TaskListData Criteria
		{
			get
			{
				if ( criteria == null ) criteria = ( (TaskListData[])criteriaData.Select() )[ 0 ];
				return criteria;
			}
		}

		public long? TaskListID
		{
			get { return ( ViewState[ "TaskListID" ] is long ) ? (long?)ViewState[ "TaskListID" ] : null; }
			set { ViewState[ "TaskListID" ] = value; }
		}

		public long? TaskID
		{
			get { return ( ViewState[ "TaskID" ] is long ) ? (long?)ViewState[ "TaskID" ] : null; }
			set { ViewState[ "TaskID" ] = value; }
		}

		public string TaskListName
		{
			get { return lblTaskListName.InnerText; }
			set { lblTaskListName.InnerText = value; }
		}

		public string Subject
		{
			get { return Server.HtmlEncode( txtTaskSubject.Text ); }
			set { txtTaskSubject.Text = Server.HtmlDecode( value ); }
		}

		public long Category
		{
			get { long result; return long.TryParse( cboTaskCategory.SelectedValue, out result ) ? result : -1; }
			set { if ( value >= 0 ) cboTaskCategory.SelectedValue = value.ToString(); }
		}

		public long AssignedTo
		{
			get { long result; return long.TryParse( cboTaskAssignedTo.SelectedValue, out result ) ? result : -1; }
			set { cboTaskAssignedTo.SelectedValue = value.ToString(); }
		}

		public long Owner
		{
			get { long result; return long.TryParse( cboTaskOwner.SelectedValue, out result ) ? result : -1; }
			set { cboTaskOwner.SelectedValue = ( value < 0 ) ? CurrentUser.UserID.ToString() : value.ToString(); }
		}

		public long Priority
		{
			get { long result; return long.TryParse( cboTaskPriority.SelectedValue, out result ) ? result : -1; }
			set { if ( value >= 0 ) cboTaskPriority.SelectedValue = value.ToString(); }
		}

		public long Status
		{
			get { long result; return long.TryParse( cboTaskStatus.SelectedValue, out result ) ? result : -1; }
			set { cboTaskStatus.SelectedValue = value.ToString(); }
		}

		public long Workload
		{
			get { long result; return long.TryParse( workload.SelectedValue, out result ) ? result : -1; }
			set { if ( value >= 0 ) workload.SelectedValue = value.ToString(); }
		}

		public DateTime? DueDate
		{
			get { DateTime date; return DateTime.TryParse( dueDate.Text, out date ) ? (DateTime?)date.Date : null; }
			set { if ( value.HasValue ) dueDate.Text = value.Value.ToShortDateString(); }
		}

		public string Body
		{
			get { return Server.HtmlEncode( txtTaskBody.Text ); }
			set { if ( !string.IsNullOrEmpty( value ) ) txtTaskBody.Text = Server.HtmlDecode( value ); }
		}

		public bool ExcludeBody
		{
			get { return chkExcludeBody.Checked; }
			set { chkExcludeBody.Checked = value; }
		}

		public bool SendAltEmail
		{
			get { return this.chkSendAltEmail.Checked; }
			set { chkSendAltEmail.Checked = value; }
		}

		public decimal? HoursWorked
		{
			get
			{
				/*            if ( !string.IsNullOrEmpty( txtEditHoursWorked.Text ) )
							{
								try { return decimal.Parse( txtEditHoursWorked.Text ); }
								catch {}
							}
							*/
				return null;
			}

			set { CalculatedHoursWorked = value; }
		}

		public decimal? CalculatedHoursWorked
		{
			get { return (decimal?)ViewState[ "CalculatedHoursWorked" ]; }
			set { ViewState[ "CalculatedHoursWorked" ] = value; }
		}

		public decimal? TotalHoursWorked
		{
			get { return (decimal?)ViewState[ "TotalHoursWorked" ]; }
			set { ViewState[ "TotalHoursWorked" ] = value; }
		}

		public object Attachments
		{
			get { return attachments.Get( null ); }
			set { attachments.Set( (Attachments)value ); }
		}

		public bool? IsAdd
		{
			get { return ViewState[ "IsAdd" ] as bool?; }
			set { ViewState[ "IsAdd" ] = value; }
		}

		public bool ShowHoursWorked
		{
			get { return ( ViewState[ "ShowHoursWorked" ] is bool ) ? (bool)ViewState[ "ShowHoursWorked" ] : false; }
			set { ViewState[ "ShowHoursWorked" ] = value; }
		}

		protected string TotalHours
		{
			get
			{
				return TotalHoursWorked.HasValue
					? string.Format( "<b>Total hours:</b>&nbsp;{0}&nbsp;", TotalHoursWorked.Value )
					: "";
			}
		}

		public SitesData[] SiteAssignments
		{
			get
			{
				if ( ViewState[ "Sites" ] == null )
				{
					ViewState[ "Sites" ] = Criteria.TaskListSiteAssignments.Select(
						sa => new SitesData
						{
							Id = sa.SiteID,
							Name = sa.TaskListSitesRow.Name,
							Url = sa.TaskListSitesRow.Url,
							IsAssigned = true
						} ).ToArray();
				}

				return (SitesData[])ViewState[ "Sites" ];
			}

			set { ViewState[ "Sites" ] = value; }
		}

		protected string CurrentHours
		{
			get
			{
				return CalculatedHoursWorked.HasValue
					? string.Format( "&nbsp;{0}&nbsp;", CalculatedHoursWorked.Value )
					: "&nbsp;";
			}
		}

		protected bool CanCancel { get { return Cancel != null; } }
		protected bool CanDelete { get { return Delete != null && CurrentUser.IsAdministrator; } }
		protected bool CanSave { get { return Save != null; } }

		private UserInformation CurrentUser
		{
			get { return (UserInformation)Session[ "CurrentUser" ]; }
		}

		protected override void OnPreRender( EventArgs e )
		{
			bool first = ( ViewState[ "_INIT" ] == null );
			TaskListData.TaskListCategoriesRow selectedCategory = Criteria.TaskListCategories.FindByID( Category );

			if ( first )
			{
				ViewState[ "_INIT" ] = true;
				if ( Owner < 0 ) Owner = -1;		// Force owner to be set (calls 'set' property)
				if ( IsAdd.HasValue && IsAdd.Value ) Category = 1;

				if ( ( IsAdd.HasValue && IsAdd.Value )
					|| selectedCategory == null || selectedCategory.IsSuppressChangeNotesNull() || !selectedCategory.SuppressChangeNotes )
				{
					txtTaskBody.Text += ( Body.Length > 0 ? "\n\n" : "" )
						+ TaskList.GetTimeStamp() + "\n";
				}

				cboTaskStatus.Attributes[ "oldValue" ] = Status.ToString();
			}

			if ( ( !IsAdd.HasValue || !IsAdd.Value ) && selectedCategory != null && !selectedCategory.IsIsLockedNull() && selectedCategory.IsLocked )
			{
				if ( first ) cboTaskCategory.Enabled = false;
			}
			else if ( !IsAdd.HasValue || !IsAdd.Value )
			{
				// HACK - If in edit mode, remove locked categories if none selected

				List<ListItem> locked = new List<ListItem>();

				foreach ( ListItem categoryItem in cboTaskCategory.Items )
				{
					TaskListData.TaskListCategoriesRow category = Criteria.TaskListCategories.FindByID( long.Parse( categoryItem.Value ) );
					if ( !category.IsIsLockedNull() && category.IsLocked ) locked.Add( categoryItem );
				}

				foreach ( ListItem categoryItem in locked ) cboTaskCategory.Items.Remove( categoryItem );
			}

//			string specSheetText = this.GetGlobalResourceObject( "Resource", "specSheetBody" ) as string;
			ListItem checkedInItem = cboTaskAssignedTo.Items.FindByText( "Checked In" );
			int specSheetUser = ( checkedInItem != null ) ? int.Parse( checkedInItem.Value ) : -1;

			Page.RegisterClientScriptBlock( "categoryChanged", string.Format( "<script language='javascript'>"
				+ "function CategoryChanged( e ) {{ "
				+ "if ( e.value == 9 ) {{ if ( confirm( '**** WARNING ****\\n\\nAre you sure you want a File Management task?  Only use this task type when attaching files that are to be periodically updated and are needed to implement functionality of the project.' ) ) {{ "
				+ "document.getElementById( '{0}' ).value = '{1}'; document.getElementById( '{2}' ).value = 2; "
				+ "document.getElementById( '{3}' ).value = {4}; "
				+ "}} else e.value = 4; }}"
				+ "}}</script>",
				txtTaskBody.ClientID,
				"{BTRFileManagementInstructions}", //  specSheetText.Replace( "'", "\\'" ).Replace( "\n", "\\n" ).Replace( "\r", "" ),
				cboTaskPriority.ClientID,
				cboTaskAssignedTo.ClientID,
				specSheetUser ) );

			txtTaskSubject.Focus();
			base.OnPreRender( e );
		}

		protected void lnkCancelTask_Click( object sender, EventArgs e )
		{
			if ( Cancel != null ) Cancel( this, e );
		}

		protected void lnkDeleteTask_Click( object sender, EventArgs e )
		{
			if ( Delete != null ) Delete( this, e );
		}

		protected void lnkSaveTask_Click( object sender, EventArgs e )
		{
			if ( Save != null ) Save( this, e );
		}

		protected string ConfirmStatusScript
		{
			get
			{
				return ( !IsAdd.HasValue || !IsAdd.Value )
					? string.Format( "javascript:return ConfirmStatus( document.getElementById( '{0}' ) );", cboTaskStatus.ClientID )
					: null;
			}
		}
	}
}