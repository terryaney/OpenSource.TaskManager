using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BenefitTechnologyResources.GeneralTaskList.Linq;
using System.Data;
using BTR.Data.Provider;

namespace BenefitTechnologyResources.GeneralTaskList
{
	[Serializable]
	public class SitesData : DataProviderHelper
	{
		public long Id { get; set; }
		public string Name { get; set; }
		public string Url { get; set; }
		public bool IsAssigned { get; set; }

		public string Link
		{
			get
			{
				return !string.IsNullOrEmpty( Url )
					? string.Format( "<a href=\"https://{0}\" onclick=\"window.open('https://{0}','_blank'); return false;\">{1}</a>", Url, Name )
					: Name;
			}
		}

		public override string ToString()
		{
			return string.Format( "{{ Name = {0}, IsAssigned = {1}, Url = {2} }}", Name, IsAssigned, Url );
		}

		public static IEnumerable<SitesData> GetTaskListSiteAssignments( string userToken, long taskListID )
		{
			var dc = new LinqDataProviderDataContext();

			return from tls in dc.TaskListSites
				   orderby tls.Name
				   select new SitesData
				   {
					   Id = tls.ID,
					   Name = tls.Name,
					   Url = tls.Url,
					   IsAssigned = tls.TaskListSiteAssignments.Any( sa => sa.TaskListID == taskListID )
				   };
		}

		/// <summary>
		/// Update filters
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <param name="filterGroup">Filter group</param>
		/// <param name="filters">Filters</param>
		public static void UpdateTaskListSiteAssignments( string userToken, long taskListID, HashSet<long> sites )
		{
			var dc = new LinqDataProviderDataContext();

			var current = dc.TaskListSiteAssignments.Where( sa => sa.TaskListID == taskListID ).ToDictionary( sa => sa.SiteID );
			var deletes = current.Where( sa => !sites.Contains( sa.Key ) ).Select( sa => sa.Value );

			dc.TaskListSiteAssignments.DeleteAllOnSubmit( deletes );

			var inserts = from s in sites
						  where !current.ContainsKey( s )
						  select new TaskListSiteAssignment
						  {
							  TaskListID = taskListID,
							  SiteID = s
						  };

			dc.TaskListSiteAssignments.InsertAllOnSubmit( inserts );

			var taskList = dc.TaskListNames.FirstOrDefault( n => n.ID == taskListID );

			taskList.Site = sites.Select( s => (long?)s ).OrderBy( s => s ).FirstOrDefault();

			dc.SubmitChanges();
		}

		public static IEnumerable<SitesData> GetTaskSiteAssignments( string userToken, long taskID )
		{
			var dc = new LinqDataProviderDataContext();

			return from tla in dc.TaskListSiteAssignments
				   let tli = dc.TaskListItems.FirstOrDefault( i => i.ID == taskID )
				   where tla.TaskListID == tli.TaskListID
				   orderby tla.TaskListSite.Name
				   select new SitesData
				   {
					   Id = tla.SiteID,
					   Name = tla.TaskListSite.Name,
					   Url = tla.TaskListSite.Url,
					   IsAssigned = tli.TaskListItemSites.Any( tis => tis.SiteID == tla.SiteID )
				   };
		}

		/// <summary>
		/// Update filters
		/// </summary>
		/// <param name="userToken">User token</param>
		/// <param name="filterGroup">Filter group</param>
		/// <param name="filters">Filters</param>
		public static void UpdateTaskSiteAssignments( string userToken, long taskID, HashSet<long> sites )
		{
			var dc = new LinqDataProviderDataContext();

			var current = dc.TaskListItemSites.Where( sa => sa.TaskID == taskID ).ToDictionary( sa => sa.SiteID );
			var deletes = current.Where( sa => !sites.Contains( sa.Key ) ).Select( sa => sa.Value );

			dc.TaskListItemSites.DeleteAllOnSubmit( deletes );

			var inserts = from s in sites
						  where !current.ContainsKey( s )
						  select new TaskListItemSite
						  {
							  TaskID = taskID,
							  SiteID = s
						  };

			dc.TaskListItemSites.InsertAllOnSubmit( inserts );

			dc.SubmitChanges();
		}
	}
}