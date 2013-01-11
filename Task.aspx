<%@ Page Language="C#" MasterPageFile="~/LoggedIn.master" AutoEventWireup="true"
	Inherits="BenefitTechnologyResources.GeneralTaskList.Task"
	Title="Create a new Task - BTR Task Manager" Theme="Default" Codebehind="Task.aspx.cs" %>

<%@ Reference Control="~/AttachmentList.ascx" %>
<%@ Register Src="TaskEditTemplate.ascx" TagName="TaskEditTemplate" TagPrefix="uc1" %>
<asp:Content ID="mainContent" ContentPlaceHolderID="main" runat="Server">
	<asp:panel runat="server" cssclass="PanelContent" id="pnlCreateNewTask">
        <div>
            <span style="float: right;">Task list:
                <asp:DropDownList ID="taskLists" runat="server" DataSourceID="criteriaData" DataTextField="TaskListName"
                    DataValueField="TaskListID" OnSelectedIndexChanged="taskLists_SelectedIndexChanged"
                    AutoPostBack="true" />
            </span><span class="LabelFont">Create a new Task</span>
            <div style="float: none; clear: both;" />
        </div>
        <hr/>
        <asp:FormView ID="taskForm" runat="server" DefaultMode="Insert" Width="100%" CellPadding="0"
            CellSpacing="0" DataSourceID="tasks">
            <InsertItemTemplate>
                <uc1:TaskEditTemplate ID="task" runat="server" TaskListID='<%# long.Parse( taskLists.SelectedValue ) %>' TaskListName='<%# taskLists.SelectedItem.Text %>'
                    Subject='<%# Bind( "Subject" ) %>' Category='<%# Bind( "CategoryID" ) %>' AssignedTo='<%# Bind( "AssignedUserID" ) %>'
                    Priority='<%# Bind( "Priority" ) %>' Status='<%# Bind( "StatusValue" ) %>' Body='<%# Bind( "Body" ) %>'
                    Attachments='<%# Bind( "Attachments" ) %>' Workload='<%# Bind( "Workload" ) %>' Owner='<%# Bind( "OwnerUserID" ) %>'
                    DueDate='<%# Bind( "DueDate" ) %>' ExcludeBody='<%# Bind( "ExcludeBody" ) %>' SendAltEmail='<%# Bind( "SendAltEmail" ) %>'
                    OnSave="task_Save" OnCancel="task_Cancel" IsAdd="True" ShowHoursWorked='<%# ShowHoursWorked %>' SiteAssignments='<%# Bind( "Sites" ) %>' />
            </InsertItemTemplate>
        </asp:FormView>
    </asp:panel>
	<!-- Criteria data -->
	<asp:objectdatasource id="criteriaData" runat="server" selectmethod="GetTaskListNames"
		typename="BenefitTechnologyResources.GeneralTaskList.CriteriaData" filterexpression="Assigned=1">
        <SelectParameters>
            <asp:SessionParameter Name="userToken" SessionField="UserToken" Type="String" />
            <asp:SessionParameter Name="userID" SessionField="UserID" Type="Int64" />
        </SelectParameters>
    </asp:objectdatasource>
	<!-- Tasks -->
	<asp:objectdatasource id="tasks" runat="server" typename="BenefitTechnologyResources.GeneralTaskList.TasksData" insertmethod="InsertTask"
		oninserting="tasks_Updating" SelectMethod="NewTask">
        <InsertParameters>
            <asp:SessionParameter Name="userToken" SessionField="UserToken" Type="String" />
            <asp:ControlParameter Name="TaskListID" ControlID="taskLists" PropertyName="SelectedValue" Type="Int64" />
            <asp:Parameter Name="Subject" />
            <asp:Parameter Name="Body" />
            <asp:Parameter Name="CreateDate" Type="datetime" />
            <asp:Parameter Name="ModifiedDate" Type="dateTime" />
            <asp:Parameter Name="StatusValue" Type="Int64" />
            <asp:Parameter Name="CategoryID" Type="Int64" />
            <asp:Parameter Name="AssignedUserID" Type="Int64" />
            <asp:Parameter Name="Priority" Type="Int64" />
            <asp:Parameter Name="Attachments" Type="object" />
            <asp:Parameter Name="HoursWorked" Type="Decimal" />
            <asp:Parameter Name="Workload" Type="Int64" />
            <asp:Parameter Name="OwnerUserID" Type="Int64" />
            <asp:Parameter Name="ExcludeBody" Type="boolean" />
			<asp:Parameter Name="Sites" Type="object" />
        </InsertParameters>
    </asp:objectdatasource>
</asp:Content>
