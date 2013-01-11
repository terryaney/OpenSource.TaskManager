using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using BenefitTechnologyResources.GeneralTaskList;
using System.Web.Caching;
using BenefitTechnologyResources.GeneralTaskList.WebService;

namespace BenefitTechnologyResources.GeneralTaskList
{
	public partial class TaskFilter : System.Web.UI.UserControl
	{
		public event EventHandler Refreshed;
		public event EventHandler CriteriaChanged;

		private string printUrl;
		private string filterGroup;
		private TaskListData criteria;

		protected override void OnInit( EventArgs e )
		{
			base.OnInit( e );
			if ( Cache.Get( "filterCriteria" ) == null ) Cache.Insert( "filterCriteria", true );
		}

		protected void Page_Load( object sender, EventArgs e )
		{
		}

		protected DropDownList StatusList { get { return (DropDownList)criteriaForm.FindControl( "statusList" ); } }
		protected DropDownList CategoryList { get { return (DropDownList)criteriaForm.FindControl( "categoryList" ); } }
		protected DropDownList AssignedToList { get { return (DropDownList)criteriaForm.FindControl( "assignedToList" ); } }
		protected DropDownList OwnerList { get { return (DropDownList)criteriaForm.FindControl( "ownerList" ); } }
		protected DropDownList PriorityList { get { return (DropDownList)criteriaForm.FindControl( "priorityList" ); } }
		protected DropDownList TaskListList { get { return (DropDownList)criteriaForm.FindControl( "taskListList" ); } }
		protected DropDownList LastModifiedList { get { return (DropDownList)criteriaForm.FindControl( "lastModifiedList" ); } }
		protected DropDownList WorkloadList { get { return (DropDownList)criteriaForm.FindControl( "workloadList" ); } }

		public string PrintUrl { get { return printUrl; } set { printUrl = value; } }
		public string FilterGroup { get { return !string.IsNullOrEmpty( filterGroup ) ? filterGroup : "Default"; } set { filterGroup = value; } }

		public long Status { get { return ( StatusList != null ) ? long.Parse( StatusList.SelectedValue ) : -1; } }
		public long Category { get { return ( CategoryList != null ) ? long.Parse( CategoryList.SelectedValue ) : -1; } }
		public long AssignedTo { get { return ( AssignedToList != null ) ? long.Parse( AssignedToList.SelectedValue ) : -1; } }
		public long Owner { get { return ( OwnerList != null ) ? long.Parse( OwnerList.SelectedValue ) : -1; } }
		public long Priority { get { return ( PriorityList != null ) ? long.Parse( PriorityList.SelectedValue ) : -1; } }
		public long TaskList { get { return ( TaskListList != null ) ? long.Parse( TaskListList.SelectedValue ) : -1; } }
		public long Workload { get { return ( WorkloadList != null ) ? long.Parse( WorkloadList.SelectedValue ) : -1; } }

		public DateTime? LastModified
		{
			get
			{
				switch ( LastModifiedList.SelectedValue )
				{
					case "today":
						return DateTime.Now.Date;

					case "thisWeek":
						return DateTime.Now.AddDays( -7 ).Date;

					case "thisMonth":
						return DateTime.Now.AddMonths( -1 ).Date;

					case "lastWeek":
						return DateTime.Now.AddDays( -14 ).Date;

					case "lastMonth":
						return DateTime.Now.AddMonths( -2 ).Date;

					case "oneToThreeMonths":
						return DateTime.Now.AddMonths( -4 ).Date;
				}

				return null;
			}
		}

		protected void criteriaFilters_Selecting( object sender, ObjectDataSourceSelectingEventArgs e )
		{
			e.InputParameters[ "filterGroup" ] = FilterGroup;
		}

		protected void criteriaFilters_Selected( object sender, ObjectDataSourceStatusEventArgs e )
		{
			DataTable filters = e.ReturnValue as DataTable;

			if ( filters != null && filters.Rows.Count > 0 )
			{
				DataRow filter = filters.Rows[ 0 ];

				long taskListID = (long)filter[ "TaskListFilter" ];

				List<long> assignments = new List<long>();

				foreach ( TaskListData.TaskListUsersRow user in GetUsers( taskListID ) ) assignments.Add( user.ID );

				assignments.Sort();

				if ( assignments.BinarySearch( (long)filter[ "OwnerFilter" ] ) < 0 ) filter[ "OwnerFilter" ] = -2;
				if ( assignments.BinarySearch( (long)filter[ "AssignedFilter" ] ) < 0 ) filter[ "AssignedFilter" ] = -2;
			}
		}

		protected void criteriaFilters_Updating( object sender, ObjectDataSourceMethodEventArgs e )
		{
			e.InputParameters[ "filterGroup" ] = FilterGroup;

			DataTable filters = ( (DataView)criteriaFilters.Select() ).Table;
			DataRow row = filters.Rows[ 0 ];

			foreach ( DictionaryEntry item in new ArrayList( e.InputParameters ) )
			{
				if ( filters.Columns.Contains( (string)item.Key ) )
				{
					row[ (string)item.Key ] = ( item.Value != null ) ? item.Value : -2;
					e.InputParameters.Remove( item.Key );
				}
			}

			e.InputParameters[ "filters" ] = filters;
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

		protected void criteria_DataBound( object sender, EventArgs e )
		{
			TaskList tl = new TaskList();

			if ( Request.QueryString[ "tl" ] != null && !IsPostBack )
			{
				TaskListList.SelectedValue = Request.QueryString[ "tl" ];
			}
			else if ( Session[ "criteriaInitialized" ] == null )
			{
				if ( tl.GetStartupViewOption( CurrentUser ) == StartupViewOptionEnum.SpecificTaskList )
				{
					TaskListList.SelectedValue = tl.GetStartupTaskListID( CurrentUser ).ToString();
				}

				Session[ "criteriaInitialized" ] = true;
			}
		}

		/// <summary>
		/// Current user
		/// </summary>
		protected UserInformation CurrentUser
		{
			get { return (UserInformation)Session[ "CurrentUser" ]; }
		}

		/// <summary>
		/// Criteria changed
		/// </summary>
		protected void OnCriteriaChanged()
		{
			criteriaForm.UpdateItem( false );

			if ( CriteriaChanged != null )
			{
				CriteriaChanged( this, new CommandEventArgs( "TaskList", TaskListList.SelectedValue ) );
			}
		}

		/// <summary>
		/// Refresh
		/// </summary>
		protected void OnRefreshed()
		{
			if ( Refreshed != null ) Refreshed( this, EventArgs.Empty );
		}

		/// <summary>
		/// Get task list names
		/// </summary>
		protected DataView StatusListData
		{
			get { return DropDownData( Criteria.TaskListStatus, -2 ); }
		}

		/// <summary>
		/// Get task list names
		/// </summary>
		protected DataView CategoryListData
		{
			get { return DropDownData( Criteria.TaskListCategories, -2 ); }
		}

		/// <summary>
		/// Get task list names
		/// </summary>
		protected DataView AssignedToListData
		{
			get
			{
				TaskListData.TaskListUsersDataTable users = Criteria.TaskListUsers.Clone() as TaskListData.TaskListUsersDataTable;
				long taskListID = TaskList;

				foreach ( TaskListData.TaskListUsersRow user in GetUsers( taskListID ) )
				{
					if ( users.FindByID( user.ID ) == null ) users.ImportRow( user );
				}

				users.DefaultView.Sort = "IsSystem DESC, UIName";

				return users.DefaultView;
				//			return DropDownData( Criteria.TaskListUsers, -2, "", null );
			}
		}

		/// <summary>
		/// Get users
		/// </summary>
		protected IEnumerable<TaskListData.TaskListUsersRow> GetUsers( long taskListID )
		{
			foreach ( TaskListData.TaskListUsersRow user in Criteria.TaskListUsers.Select( "[ID] = -2 OR IsSystem = 1" ) )
			{
				yield return user;
			}

			if ( taskListID < 0 )
			{
				foreach ( TaskListData.TaskListNamesRow taskList in GetGroupedTaskLists( taskListID ) )
				{
					foreach ( TaskListData.TaskListUsersRow user in GetUsers( taskList.ID ) )
					{
						yield return user;
					}
				}
			}
			else
			{
				TaskListData.TaskListNamesRow name = Criteria.TaskListNames.FindByID( taskListID );

				if ( name != null )
				{
					foreach ( TaskListData.TaskListAssignmentsRow assignment in Criteria.TaskListNames.FindByID( taskListID ).GetTaskListAssignmentsRows() )
					{
						yield return assignment.TaskListUsersRow;
					}
				}
			}
		}

		/// <summary>
		/// Get grouped task lists
		/// </summary>
		protected IEnumerable<TaskListData.TaskListNamesRow> GetGroupedTaskLists( long groupedTaskListID )
		{
			foreach ( TaskListData.TaskListAssignmentsRow assignment in Criteria.TaskListAssignments.Select( "UserID = " + CurrentUser.UserID.ToString() ) )
			{
				if ( ( groupedTaskListID >= -2 && groupedTaskListID < 0 )
					|| ( groupedTaskListID == -4 && ( assignment.IsInternalNull() || !assignment.Internal ) )
					|| ( groupedTaskListID == -3 && !assignment.IsInternalNull() && assignment.Internal ) )
				{
					yield return assignment.TaskListNamesRow;
				}
			}
		}

		/// <summary>
		/// Get task list names
		/// </summary>
		protected DataView TaskListNames
		{
			get { return DropDownData( Criteria.TaskListNames, new object[] { -2, -3, -4 } ); }
		}

		/// <summary>
		/// Allow task list selection
		/// </summary>
		protected bool AllowSelectTaskList
		{
			get { return CriteriaChanged != null; }
		}

		/// <summary>
		/// Pre-render
		/// </summary>
		/// <param name="e">Event arguments</param>
		protected override void OnPreRender( EventArgs e )
		{
			base.OnPreRender( e );

			// These are just used by the printer-friendly reports; maybe move them to the user profile later
			Session[ "StatusFilter" ] = Status;
			Session[ "CategoryFilter" ] = Category;
			Session[ "AssignedFilter" ] = AssignedTo;
			Session[ "OwnerFilter" ] = Owner;
			Session[ "PriorityFilter" ] = Priority;
			Session[ "TaskListID" ] = TaskList;
			Session[ "LastModified" ] = LastModified;
			Session[ "Workload" ] = Workload;
		}

		/// <summary>
		/// Criteria changed
		/// </summary>
		protected void criteriaForm_Changed( object sender, System.EventArgs e )
		{
			OnCriteriaChanged();
		}

		/// <summary>
		/// Refreshed
		/// </summary>
		protected void refresh_Click( object sender, EventArgs e )
		{
			OnRefreshed();
		}

		/// <summary>
		/// Get filtered criteria table for DropDownList
		/// </summary>
		/// <param name="table">Criteria table</param>
		/// <param name="idFilter">Negative ID to include (-1='None', -2='All')</param>
		/// <returns>DataView</returns>
		public static DataView DropDownData( DataTable table, object idFilter )
		{
			return DropDownData( table, idFilter, null, null );
		}

		/// <summary>
		/// Get filtered criteria table for DropDownList
		/// </summary>
		/// <param name="table">Criteria table</param>
		/// <param name="idFilter">Negative ID to include (-1='None', -2='All')</param>
		/// <param name="sort">Sort</param>
		/// <param name="rowFilter">Row filter</param>
		/// <returns>DataView</returns>
		public static DataView DropDownData( DataTable table, object idFilter, string sort, string rowFilter )
		{
			return DropDownData( table, new object[] { idFilter }, sort, rowFilter );
		}

		/// <summary>
		/// Get filtered criteria table for DropDownList
		/// </summary>
		/// <param name="table">Criteria table</param>
		/// <param name="idFilters">Array of negative IDs to include (-1='None', -2='All')</param>
		/// <param name="rowFilter">Row filter</param>
		/// <returns>DataView</returns>
		public static DataView DropDownData( DataTable table, object[] idFilters )
		{
			return DropDownData( table, idFilters, null, null );
		}

		/// <summary>
		/// Get filtered criteria table for DropDownList
		/// </summary>
		/// <param name="table">Criteria table</param>
		/// <param name="idFilters">Array of negative IDs to include (-1='None', -2='All')</param>
		/// <param name="sort">Sort</param>
		/// <param name="rowFilter">Row filter</param>
		/// <returns>DataView</returns>
		public static DataView DropDownData( DataTable table, object[] idFilters, string sort, string rowFilter )
		{
			if ( table.DataSet == null ) return table.DefaultView;

			string filter = "ID>=0";

			foreach ( object idFilter in idFilters )
			{
				filter += " OR ID=" + idFilter.ToString();
			}

			if ( rowFilter != null )
			{
				filter += " OR " + rowFilter;
			}

			DataView view = table.DataSet.DefaultViewManager.CreateDataView( table );
			view.RowFilter = filter;

			if ( sort != null ) view.Sort = sort;

			return view;
		}
	}
}