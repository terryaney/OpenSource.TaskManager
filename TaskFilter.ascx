<%@ Control Language="C#" AutoEventWireup="True" Inherits="BenefitTechnologyResources.GeneralTaskList.TaskFilter" Codebehind="TaskFilter.ascx.cs" %>
<%@ Import Namespace="System.Data" %>
<%@ Import Namespace="BenefitTechnologyResources.GeneralTaskList.WebService" %>
<%@ Register TagPrefix="tm" Namespace="BenefitTechnologyResources.GeneralTaskList" Assembly="BTR.Legacy.TaskManager" %>
<asp:FormView ID="criteriaForm" runat="Server" DataSourceID="criteriaFilters" DefaultMode="Edit"
    Width="100%" OnDataBound="criteria_DataBound">
    <EditItemTemplate>
		<table border="0" cellpadding="0" cellspacing="0" width="100%">
			<tr>
				<td class="buttonPanel">
					<span id="printSpan" class="row printButton" runat="server" visible="<%# PrintUrl != null %>">
						<asp:HyperLink ID="printButton" runat="server" NavigateUrl="<%# PrintUrl %>" ToolTip="Printer friendly version" Target="_blank" CssClass="printButton" />
					</span>
					<span class="row refreshButton">
						<asp:LinkButton ID="LinkButton1" runat="server" ToolTip="Refresh" OnClick="refresh_Click" />
					</span>
				</td>
				<td width="90%" />
				<td class="criteriaPanel">
					<span class="row">
						<span class="label">Category:</span>
						<span class="input">
							<tm:SafeDropDownList ID="categoryList" AutoPostBack="True" DataValueField="ID" DataTextField="Description"
								DataSource='<%# CategoryListData %>' runat="server" OnSelectedIndexChanged="criteriaForm_Changed"
								SelectedValue='<%# Bind( "CategoryFilter" ) %>'>
							</tm:SafeDropDownList>
						</span>
					</span>
					<span class="row">
						<span class="label">Priority:</span>
						<span class="input">
							<tm:SafeDropDownList ID="priorityList" AutoPostBack="True"
								runat="server" OnSelectedIndexChanged="criteriaForm_Changed"
								SelectedValue='<%# Bind( "PriorityFilter" ) %>'>
								<asp:ListItem Value="-2">(All)</asp:ListItem>
								<asp:ListItem Value="0">Low</asp:ListItem>
								<asp:ListItem Value="1">Medium</asp:ListItem>
								<asp:ListItem Value="2">High</asp:ListItem>
							</tm:SafeDropDownList>
						</span>
					</span>
					<span class="row">
						<span class="label">Modified:</span>
						<span class="input">
				            <tm:SafeDropDownList runat="server" ID="lastModifiedList" AutoPostBack="true"
				                OnSelectedIndexChanged="criteriaForm_Changed"
				                SelectedValue='<%# Bind( "LastModifiedFilter" ) %>'>
				                <asp:ListItem Value="-1">(All)</asp:ListItem>
				                <asp:ListItem Value="today">Today</asp:ListItem>
				                <asp:ListItem Value="thisWeek">This week</asp:ListItem>
				                <asp:ListItem Value="thisMonth">This month</asp:ListItem>
				                <asp:ListItem Value="lastWeek">Last week</asp:ListItem>
				                <asp:ListItem Value="lastMonth">Last month</asp:ListItem>
				                <asp:ListItem Value="oneToThreeMonths">1-3 months</asp:ListItem>
				                <asp:ListItem Value="threeMonthsPlus" Selected="true">3+ months</asp:ListItem>
				            </tm:SafeDropDownList>
						</span>
					</span>
					<span class="row" runat="server" visible="<%# CurrentUser.CalculateHoursWorked %>">
						<span class="label">Workload:</span>
						<span class="input">
				            <tm:SafeDropDownList runat="server" ID="workloadList" AutoPostBack="true"
				                OnSelectedIndexChanged="criteriaForm_Changed"
				                SelectedValue='<%# Bind( "WorkloadFilter" ) %>'>
						        <asp:ListItem Selected="True" Value="-1" Text="(All)" />
						        <asp:ListItem Value="0" Text="Minor" />
						        <asp:ListItem Value="1" Text="Major" />
				            </tm:SafeDropDownList>
						</span>
					</span>
				</td>
				<td class="criteriaPanel" valign="top">
					<span class="row">
						<span class="label">Task list:</span>
						<span class="input">
							<tm:SafeDropDownList ID="taskListList" AutoPostBack="True" DataValueField="ID" DataTextField="Name"
								DataSource='<%# TaskListNames %>' runat="server" Enabled="<%# AllowSelectTaskList %>"
								OnSelectedIndexChanged="criteriaForm_Changed" SelectedValue='<%# Bind( "TaskListFilter" ) %>'>
							</tm:SafeDropDownList>
						</span>
					</span>
					<span class="row">
						<span class="label">Status:</span>
						<span class="input">
							<tm:SafeDropDownList ID="statusList" AutoPostBack="True" DataValueField="StatusValue"
								DataTextField="StatusDescription" DataSource='<%# StatusListData %>' runat="server"
								OnSelectedIndexChanged="criteriaForm_Changed" SelectedValue='<%# Bind( "StatusFilter" ) %>'>
							</tm:SafeDropDownList>
						</span>
					</span>
					<span class="row">
						<span class="label">Owner:</span>
						<span class="input">
							<tm:SafeDropDownList ID="ownerList" AutoPostBack="True" DataValueField="ID" DataTextField="UIName"
								DataSource='<%# AssignedToListData %>' runat="server" OnSelectedIndexChanged="criteriaForm_Changed"
								SelectedValue='<%# Bind( "OwnerFilter" ) %>'>
							</tm:SafeDropDownList>
						</span>
					</span>
					<span class="row">
						<span class="label">Assigned:</span>
						<span class="input">
							<tm:SafeDropDownList ID="assignedToList" AutoPostBack="True" DataValueField="ID" DataTextField="UIName"
								DataSource='<%# AssignedToListData %>' runat="server" OnSelectedIndexChanged="criteriaForm_Changed"
								SelectedValue='<%# Bind( "AssignedFilter" ) %>'>
							</tm:SafeDropDownList>
						</span>
					</span>
				</td>
			</tr>
		</table>
    </EditItemTemplate>
</asp:FormView>
<!-- Criteria data -->
<asp:ObjectDataSource ID="criteriaData" runat="server" SelectMethod="GetTaskCriteria"
    TypeName="BenefitTechnologyResources.GeneralTaskList.CriteriaData">
    <SelectParameters>
        <asp:SessionParameter Name="userToken" SessionField="UserToken" Type="String" />
    </SelectParameters>
</asp:ObjectDataSource>
<!-- Selected filters -->
<asp:ObjectDataSource ID="criteriaFilters" runat="server" TypeName="BenefitTechnologyResources.GeneralTaskList.CriteriaData" SelectMethod="GetFilters" OnSelected="criteriaFilters_Selected"
    UpdateMethod="UpdateFilters" OnSelecting="criteriaFilters_Selecting" OnUpdating="criteriaFilters_Updating" >
    <SelectParameters>
        <asp:SessionParameter Name="userToken" SessionField="UserToken" Type="String" />
        <asp:Parameter Name="filterGroup" Type="string" />
    </SelectParameters>
    <UpdateParameters>
        <asp:SessionParameter Name="userToken" SessionField="UserToken" Type="String" />
        <asp:Parameter Name="filterGroup" Type="string" />
        <asp:Parameter Name="StatusFilter" Type="Int64" />
        <asp:Parameter Name="OwnerFilter" Type="Int64" />
        <asp:Parameter Name="CategoryFilter" Type="Int64" />
        <asp:Parameter Name="AssignedFilter" Type="Int64" />
        <asp:Parameter Name="PriorityFilter" Type="Int64" />
        <asp:Parameter Name="TaskListFilter" Type="Int64" />
        <asp:Parameter Name="LastModifiedFilter" Type="string" />
        <asp:Parameter Name="WorkloadFilter" Type="Int64" />
    </UpdateParameters>
</asp:ObjectDataSource>