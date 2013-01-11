<%@ Control Language="C#" AutoEventWireup="true" Inherits="BenefitTechnologyResources.GeneralTaskList.TaskReport" Codebehind="TaskReport.ascx.cs" %>
<%@ Register TagPrefix="uc1" TagName="TaskSummary" Src="TaskSummary.ascx" %>
<%@ Register Src="TaskFilter.ascx" TagName="TaskFilter" TagPrefix="uc1" %>
<uc1:TaskFilter ID="filter" runat="server" OnCriteriaChanged="filter_CriteriaChanged"
	PrintUrl="~/Report.aspx" FilterGroup="Detail" OnRefreshed="filter_Refreshed" />
<asp:GridView ID="taskGrid" DataSourceID="taskData" runat="server" DataKeyNames="ID"
	CssClass="tasks adminReport" EnableViewState="False" OnRowDataBound="taskGrid_RowDataBound"
	AutoGenerateColumns="false">
	<HeaderStyle Wrap="False" CssClass="taskHeader" HorizontalAlign="Left" VerticalAlign="Bottom" />
	<RowStyle VerticalAlign="top" CssClass="test" />
	<PagerStyle CssClass="taskPager" />
	<Columns>
		<asp:BoundField HeaderText="#" DataField="ID" />
		<asp:TemplateField HeaderText="Subject">
			<ItemTemplate>
				<asp:HyperLink runat="server" Text='<%# Subject( Container.DataItem ) %>' CssClass="reportSubject"
					NavigateUrl='<%# Url( Container.DataItem ) %>' />
			</ItemTemplate>
		</asp:TemplateField>
		<asp:TemplateField HeaderText="List" ItemStyle-Wrap="false">
			<ItemTemplate>
				<asp:Label runat="server" Text='<%# TaskListName( Container.DataItem ) %>' /></ItemTemplate>
		</asp:TemplateField>
		<asp:TemplateField HeaderText="Status" ItemStyle-Wrap="false">
			<ItemTemplate>
				<asp:Label runat="server" Text='<%# Status( Container.DataItem ) %>' /></ItemTemplate>
		</asp:TemplateField>
		<asp:TemplateField HeaderText="Category" ItemStyle-Wrap="false">
			<ItemTemplate>
				<asp:Label runat="server" Text='<%# Category( Container.DataItem ) %>' /></ItemTemplate>
		</asp:TemplateField>
		<asp:TemplateField HeaderText="Priority" ItemStyle-Wrap="false">
			<ItemTemplate>
				<asp:Label runat="server" Text='<%# Priority( Container.DataItem ) %>' /></ItemTemplate>
		</asp:TemplateField>
		<asp:TemplateField HeaderText="Assigned" ItemStyle-Wrap="false">
			<ItemTemplate>
				<asp:Label runat="server" Text='<%# Assigned( Container.DataItem ) %>' /></ItemTemplate>
		</asp:TemplateField>
	</Columns>
</asp:GridView>
<asp:LinkButton ID="downloadCSV" runat="server" OnClick="downloadCSV_Click">Download as CSV</asp:LinkButton>
<asp:ObjectDataSource ID="taskData" runat="server" SelectMethod="GetTasks" TypeName="BenefitTechnologyResources.GeneralTaskList.TasksData">
	<SelectParameters>
		<asp:SessionParameter Name="userToken" SessionField="UserToken" Type="String" />
		<asp:QueryStringParameter Name="taskID" QueryStringField="tid" Type="Int64" />
        <asp:ControlParameter ControlID="filter" Name="taskListID" PropertyName="TaskList"
            Type="Int64" />
        <asp:ControlParameter ControlID="filter" Name="assignedUserID" PropertyName="AssignedTo"
            Type="Int64" />
        <asp:ControlParameter ControlID="filter" Name="status" PropertyName="Status" Type="Int64" />
        <asp:ControlParameter ControlID="filter" Name="category" PropertyName="Category"
            Type="Int64" />
        <asp:ControlParameter ControlID="filter" Name="ownerUserID" PropertyName="Owner"
            Type="Int64" />
        <asp:ControlParameter ControlID="filter" Name="priority" PropertyName="Priority"
            Type="Int64" />
        <asp:Parameter Name="workload" />
        <asp:ControlParameter ControlID="filter" Name="lastModified" PropertyName="LastModified"
            Type="DateTime" />
	</SelectParameters>
</asp:ObjectDataSource>
