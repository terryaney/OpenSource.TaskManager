<%@ Page Language="C#" MasterPageFile="~/LoggedIn.master" AutoEventWireup="true" Inherits="BenefitTechnologyResources.GeneralTaskList.MyTasks" Title="My Tasks - BTR Task Manager"
    Theme="Default" MaintainScrollPositionOnPostback="true" Codebehind="MyTasks.aspx.cs" %>
<%@ MasterType VirtualPath="~/LoggedIn.master" %>
<%@ Register Src="MyTasksSummary.ascx" TagName="MyTasksSummary" TagPrefix="uc1" %>
<%@ Register Src="Tasks.ascx" TagName="Tasks" TagPrefix="uc1" %>
<asp:Content ID="mainContent" ContentPlaceHolderID="main" runat="Server">
    <table border="0" cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td class="buttonPanel">
                <span id="printSpan" class="row printButton" style='<%="display:" + ( PrintUrl == null ? "none" : "inline" ) %>'>
                    <a href='<%=PrintUrl %>' class="printButton" target="_blank" title="Printer friendly version" />
                </span><span class="row refreshButton">
                    <asp:linkbutton id="LinkButton1" runat="server" tooltip="Refresh" onclick="refresh_Click" />
                </span>
            </td>
            <td align="right">
				<div>
					<span runat="server" id="taskListSiteLink" />
					<span runat="server" id="taskListName" class="pageTitle" />
				</div>
                <span class="brace">(</span><b>Status:</b> Open / In Progress <b>Owner:</b> All
                <b>Assigned:</b>
                <asp:dropdownlist runat="server" id="assigned" visible='<%# CurrentUser.IsManager %>'
                    datasourceid="usersData" autopostback="True" datavaluefield="UserID" datatextfield="DisplayName"
                    selectedvalue='<%# CurrentUser.UserID %>' /><span id="assignedLabel" style='<%= "display:" + ( CurrentUser.IsManager ? "none" : "inline" ) %>'><%= assigned.SelectedItem.Text %></span><span class="brace">)</span><br />
                or <span class="brace">(</span><b>Owner:</b>
                <span id="ownerLabel"><%= assigned.SelectedItem.Text %></span>
                <b>Status:</b> Review<span class="brace">)</span>
            </td>
        </tr>
    </table>
    <asp:objectdatasource id="usersData" runat="server" selectmethod="GetUsers" typename="BenefitTechnologyResources.GeneralTaskList.CriteriaData">
        <SelectParameters>
            <asp:SessionParameter Name="userToken" SessionField="UserToken" Type="String" />
        </SelectParameters>
    </asp:objectdatasource>
    <asp:multiview id="view" runat="server" activeviewindex="0">
        <asp:View id="summaryView" runat="server">
            <uc1:MyTasksSummary ID="summary" runat="server" OnTaskListSelected="summary_TaskListSelected" DataSourceID="summaryData"/>
            <asp:ObjectDataSource ID="summaryData" runat="server" SelectMethod="GetMyTasks" TypeName="BenefitTechnologyResources.GeneralTaskList.TasksData">
                <SelectParameters>
                    <asp:SessionParameter Name="userToken" SessionField="UserToken" Type="String" />
                    <asp:ControlParameter Name="assignedUserID" ControlID="assigned" PropertyName="SelectedValue" Type="Int64" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </asp:View>
        <asp:View id="detailView" runat="server">
            <asp:LinkButton ID="showSummary" runat="Server" Text="Return to summary" OnClick="showSummary_Click" />
            <uc1:Tasks ID="tasks" runat="server" DataSourceID="tasksData" OnTasksChanged="tasks_TasksChanged"
                OnTaskView="tasks_TaskView"/>
            <asp:ObjectDataSource ID="tasksData" runat="server" SelectMethod="GetMyTasksDetail" TypeName="BenefitTechnologyResources.GeneralTaskList.TasksData">
                <SelectParameters>
                    <asp:SessionParameter Name="userToken" SessionField="UserToken" Type="String" />
                    <asp:ControlParameter Name="taskListID" ControlID="summary" PropertyName="SelectedValue" Type="Int64" />
                    <asp:ControlParameter Name="status" ControlID="summary" PropertyName="SelectedStatus" Type="Int64" />
                    <asp:ControlParameter Name="assignedUserID" ControlID="assigned" PropertyName="SelectedValue" Type="Int64" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </asp:View>
        <asp:View id="taskView" runat="server">
            <uc1:Tasks ID="task" runat="server" DataSourceID="taskData" OnTasksChanged="tasks_TasksChanged"
                OnTaskHide="task_TaskHide"/>
            <asp:ObjectDataSource ID="taskData" runat="server" SelectMethod="GetTasks" TypeName="BenefitTechnologyResources.GeneralTaskList.TasksData">
                <SelectParameters>
                    <asp:SessionParameter Name="userToken" SessionField="UserToken" Type="String" />
                    <asp:SessionParameter Name="taskID" SessionField="TaskID" Type="Int64" />
                    <asp:Parameter Name="taskListID" Type="Int64" />
                    <asp:Parameter Name="assignedUserID" Type="Int64" />
                    <asp:Parameter Name="status" Type="Int64" />
                    <asp:Parameter Name="category" Type="Int64" />
                    <asp:Parameter Name="ownerUserID" Type="Int64" />
                    <asp:Parameter Name="priority" Type="Int64" />
                    <asp:Parameter Name="workload" Type="Int64" />
                    <asp:Parameter Name="lastModified" Type="DateTime" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </asp:View>
    </asp:multiview>
</asp:Content>
