<%@ Page Language="C#" MasterPageFile="~/LoggedIn.master" AutoEventWireup="True" Inherits="BenefitTechnologyResources.GeneralTaskList.Summary" Title="Summary - BTR Task Manager"
    Theme="Default" MaintainScrollPositionOnPostback="true" Codebehind="Summary.aspx.cs" %>
<%@ MasterType VirtualPath="~/LoggedIn.Master" %>
<%@ Register Src="TaskFilter.ascx" TagName="TaskFilter" TagPrefix="uc1" %>
<%@ Register Src="TaskListSummary.ascx" TagName="TaskListSummary" TagPrefix="uc1" %>
<asp:Content ID="mainContent" ContentPlaceHolderID="main" runat="Server">
    <uc1:TaskFilter ID="filter" runat="server" OnCriteriaChanged="filter_CriteriaChanged"
        FilterGroup="Summary" OnRefreshed="filter_Refreshed" />
    <uc1:TaskListSummary ID="summary" runat="server"
        DataSourceID="summaryData" OnTaskListSelected="summary_TaskListSelected" />
    <asp:ObjectDataSource ID="summaryData" runat="server" SelectMethod="GetSummary" TypeName="BenefitTechnologyResources.GeneralTaskList.TasksData">
        <SelectParameters>
            <asp:SessionParameter Name="userToken" SessionField="UserToken" Type="String" />
            <asp:ControlParameter ControlID="filter" Name="taskListID" PropertyName="TaskList"
                Type="Int64" />
            <asp:ControlParameter ControlID="filter" Name="assignedUserID" PropertyName="AssignedTo"
                Type="Int64" />
            <asp:ControlParameter ControlID="filter" Name="status" PropertyName="Status" Type="Int64" />
            <asp:ControlParameter ControlID="filter" Name="category" PropertyName="Category"
                Type="Int64" />
            <asp:ControlParameter ControlID="filter" Name="ownerUserID" PropertyName="Owner"
                Type="Int64" />
            <asp:ControlParameter ControlID="filter" Name="workload" PropertyName="Workload"
                Type="Int64" />
            <asp:ControlParameter ControlID="filter" Name="priority" PropertyName="Priority"
                Type="Int64" />
        </SelectParameters>
    </asp:ObjectDataSource>
</asp:Content>