<%@ Control Language="c#" Inherits="BenefitTechnologyResources.GeneralTaskList.TaskSummary" Codebehind="TaskSummary.ascx.cs" %>
<%@ Register TagPrefix="uc1" TagName="AttachmentSummary" Src="AttachmentSummary.ascx" %>
<table width="100%" cellpadding="0" cellspacing="0">
	<tr runat="server" class='<%# Compact ? "" : "detail" %>'>
		<td>
		    <div class="categoryImage">
		        <asp:image ID="Image1" Runat="server" ImageUrl='<%# IconUrl( BindingContainer) %>'/>
		    </div>
		    <div class="listName">
			    <asp:HyperLink ID="taskList" runat="server" Visible="<%# ShowTaskListName %>" NavigateUrl='<%# TaskListUrl( BindingContainer ) %>' ToolTip="See all tasks in this list">
				    <asp:literal Runat="server" text="<%# TaskListName( BindingContainer ) %>"/>
			    </asp:HyperLink><br />
				<div runat="server" visible="<%# TaskListSiteLinks( BindingContainer ).Length > 0 %>">
					<asp:ListView runat="server" DataSource="<%# TaskListSiteLinks( BindingContainer ) %>">
						<ItemTemplate><div><a runat="server" href='<%# "https://" + Eval( "Url" ) %>' target="_blank"><%# Eval( "Name" ) %></a></div></ItemTemplate>
					</asp:ListView>
				</div>
			    <asp:Literal runat="server" Text="<%# CategoryName( BindingContainer ) %>" />
		    </div>
		    <div>
			    <asp:Button ID="compactButton" runat="Server" Text='<%# Compact ? "+" : "-" %>'
			        CommandName="ToggleCompact" CommandArgument='<%# Eval( "ID" ) %>'/>
			    <asp:Hyperlink ID="shortcut" runat="server" NavigateUrl='<%# TaskUrl( BindingContainer ) %>' ToolTip="Right-click for direct shortcut to task">
					<asp:label id="lblSubject" CssClass="subject" Runat="server" Text='<%# Subject( BindingContainer ) %>'/></asp:Hyperlink>
			    <asp:Hyperlink ID="email" runat="server" NavigateUrl='<%# TaskEmail( BindingContainer ) %>' ToolTip="Send task as email"><img src="images/email.gif" border="0"></asp:Hyperlink>
			    <span class="assignedTo"><asp:Label id="lblAssignedTo" Runat="server" Text='<%# AssignedTo( BindingContainer ) %>'/></span>
			</div>
			<div runat="server" class='<%# Compact ? "" : "detail" %>'>
				<span class="summaryText">ID:&nbsp;<asp:Label ID="Label1" runat="server" CssClass="summaryID" Text='<%# TaskID( BindingContainer ) %>' /></span>
		        <span class="summaryText">Modified:&nbsp;<asp:label ID="lblLastModifiedOn" Runat="server" CssClass="summaryModified" Text='<%# TodayDate( DataBinder.Eval( BindingContainer, "DataItem.ModifiedDate" ) ) %>'/>
<%--		        by
		        <asp:label ID="lblLastModifiedBy" Runat="server" CssClass="summaryBy" Text='<%# UserName( BindingContainer ) %>' /><!--&nbsp; Created:-->--%>
		        <asp:label ID="lblCreatedOn" Runat="server" CssClass="summaryCreated" Visible="False" Text='<%# TodayDate( DataBinder.Eval( BindingContainer, "DataItem.CreatedDate" ) ) %>' /></span>
			    <span class="summaryText">Status:&nbsp;<asp:label ID="lblStatus" Runat="server" Text='<%# Status( BindingContainer ) %>'
		            CssClass='<%# "status_" + Status( BindingContainer ).Replace( " ", "" ) %>'></asp:label></span>
		        <span runat="server" Visible='<%# Priority( BindingContainer ) != null %>'>
			        <span class="summaryText">Priority:&nbsp;<asp:Label ID="lblPriority" Runat="server"
			            Text='<%# Priority( BindingContainer ) %>' CssClass='<%# "priority_" + Priority( BindingContainer ).Replace( " ", "" ) %>' /></span>
		        </span>
		        <span runat="server" Visible='<%# CurrentUser.CalculateHoursWorked %>'>
		            <span class="summaryText">Workload:&nbsp;<asp:Label ID="lblWorkload" runat="server"
		                Text='<%# Workload( BindingContainer ) %>' ToolTip='<%# WorkloadTooltip( BindingContainer ) %>'
		                CssClass='<%# "workload_" + Workload( BindingContainer ).Replace( " ", "" ) %>' /></span>
		        </span>
		        <span runat="server" visible='<%# ShowHoursWorked( BindingContainer ) %>'>
			        <span class="summaryText">Hours&nbsp;worked:&nbsp;<asp:Label ID="lblHoursWorked" runat="server"
			            CssClass="summaryHoursWorked" Text='<%# Eval( "TotalHoursWorked", "{0:0.0}" ) %>' /></span>
		        </span>
		        <span runat="server" visible='<%# (int)Eval( "AttachmentCount" ) > 0 %>'>
			        <span class="summaryText">Attachments:&nbsp;<asp:Label ID="lblAttach" runat="server"
			            CssClass="summaryHoursWorked" Text='<%# Eval( "AttachmentCount" ) %>' /></span>
		        </span>
		    </div>
		</td>
	</tr>
	<tr Runat="server" Visible="<%# ShowDescription( BindingContainer ) %>">
		<td><asp:Literal ID="lblDescription" Runat="server" Text='<%# Body( BindingContainer ) %>' /></td>
	</tr>
	<tr runat="server" visible='<%# !Compact && (int)Eval( "AttachmentCount" ) > 0 %>'>
		<td class="topPadding">
			<div class="attachmentSummary">
				Attachments:
				<uc1:AttachmentSummary runat="server" TaskID='<%# Eval( "ID" ) %>' />
			</div>
		</td>
	</tr>
</table>