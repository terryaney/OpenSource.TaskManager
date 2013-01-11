<%@ Page Language="C#" MasterPageFile="~/LoggedIn.master" AutoEventWireup="True" Inherits="BenefitTechnologyResources.GeneralTaskList._Default" MaintainScrollPositionOnPostBack="true"
    Title="Task Manager" Theme="Default" Codebehind="Default.aspx.cs" %>
<%@ MasterType VirtualPath="~/LoggedIn.master" %>
<%@ Reference Control="~/Tasks.ascx" %>
<%@ Register Src="TaskFilter.ascx" TagName="TaskFilter" TagPrefix="uc1" %>
<%@ Register TagPrefix="uc1" TagName="Tasks" Src="Tasks.ascx" %>
<asp:Content ID="mainContent" ContentPlaceHolderID="main" runat="Server">
    <asp:MultiView runat="server" ID="view" ActiveViewIndex="0">
        <asp:View runat="server" ID="tasksView">
            <uc1:TaskFilter ID="filter" runat="server" OnCriteriaChanged="filter_CriteriaChanged"
                PrintUrl="~/Report.aspx" FilterGroup="Detail" OnRefreshed="filter_Refreshed" />
            <uc1:Tasks runat="server" ID="tasks" OnTasksChanged="tasks_TasksChanged" DataSourceID="tasksData"
                OnTaskView="tasks_TaskView" />
            <asp:ObjectDataSource ID="tasksData" runat="server" SelectMethod="GetTasks" TypeName="BenefitTechnologyResources.GeneralTaskList.TasksData">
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
                    <asp:ControlParameter ControlID="filter" Name="workload" PropertyName="Workload"
                        Type="Int64" />
                    <asp:ControlParameter ControlID="filter" Name="lastModified" PropertyName="LastModified"
                        Type="DateTime" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </asp:View>
        <asp:View runat="server" ID="taskView">
            <uc1:Tasks runat="server" ID="task" OnTasksChanged="tasks_TasksChanged" DataSourceID="taskData"
                OnTaskHide="task_TaskHide" />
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
    </asp:MultiView>
</asp:Content>