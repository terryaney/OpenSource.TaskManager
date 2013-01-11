<%@ Control Language="C#" AutoEventWireup="true" Inherits="BenefitTechnologyResources.GeneralTaskList.TaskEditor" Codebehind="TaskEdit.ascx.cs" %>
<%@ Register Src="TaskEditTemplate.ascx" TagName="TaskEditTemplate" TagPrefix="uc1" %>
<asp:FormView ID="taskForm" runat="server" DefaultMode="Edit" Width="100%" CellPadding="0"
    CellSpacing="0" DataSourceID="tasks">
    <EditItemTemplate>
        <uc1:TaskEditTemplate ID="task" runat="server" TaskListID='<%# Bind( "TaskListID" ) %>'
            TaskID='<%# Bind( "ID" ) %>' TaskListName='<%# TaskListName %>' Subject='<%# Bind( "Subject" ) %>'
            Category='<%# Bind( "CategoryID" ) %>' AssignedTo='<%# Bind( "AssignedUserID" ) %>'
            Priority='<%# Bind( "Priority" ) %>' Status='<%# Bind( "StatusValue" ) %>' Body='<%# Bind( "Body" ) %>'
            HoursWorked='<%# Bind( "HoursWorked" ) %>' Attachments='<%# Bind( "Attachments" ) %>'
            TotalHoursWorked='<%# Eval( "TotalHoursWorked" ) %>' Workload='<%# Bind( "Workload" ) %>'
            Owner='<%# Bind( "OwnerUserID" ) %>' DueDate='<%# Bind( "DueDate" ) %>' SendAltEmail='<%# Bind( "SendAltEmail" ) %>'
            ExcludeBody='<%# Bind( "ExcludeBody" ) %>' ShowHoursWorked='<%# ShowHoursWorked %>' SiteAssignments='<%# Bind( "Sites" ) %>'
            OnSave="task_Save" OnDelete="task_Delete" OnCancel="task_Cancel" />
    </EditItemTemplate>
</asp:FormView>
<!-- Tasks -->
<asp:ObjectDataSource ID="tasks" runat="server" SelectMethod="GetTask" TypeName="BenefitTechnologyResources.GeneralTaskList.TasksData"
    InsertMethod="InsertTask" UpdateMethod="UpdateTask" DeleteMethod="DeleteTask"
    OnSelecting="tasks_Selecting" OnInserting="tasks_Updating" OnUpdating="tasks_Updating"
    OnDeleting="tasks_Deleting">
    <SelectParameters>
        <asp:SessionParameter Name="userToken" SessionField="UserToken" Type="String" />
        <asp:Parameter Name="taskListID" Type="Int64" />
        <asp:Parameter Name="taskID" Type="Int64" />
    </SelectParameters>
    <UpdateParameters>
        <asp:Parameter Name="TaskListID" Type="Int64" />
        <asp:Parameter Name="ID" Type="Int64" />
        <asp:Parameter Name="Subject" />
        <asp:Parameter Name="Body" />
        <asp:Parameter Name="StatusValue" Type="Int64" />
        <asp:Parameter Name="CategoryID" Type="Int64" />
        <asp:Parameter Name="AssignedUserID" Type="Int64" />
        <asp:Parameter Name="Priority" Type="Int64" />
        <asp:Parameter Name="Attachments" Type="object" />
        <asp:Parameter Name="HoursWorked" Type="Decimal" />
        <asp:Parameter Name="Workload" Type="Int64" />
        <asp:Parameter Name="ExcludeBody" Type="boolean" />
    </UpdateParameters>
    <DeleteParameters>
        <asp:SessionParameter Name="userToken" SessionField="UserToken" Type="String" />
        <asp:SessionParameter Name="taskListID" SessionField="TaskListID" Type="Int64" />
        <asp:SessionParameter Name="taskID" SessionField="TaskID" Type="Int64" />
        <asp:Parameter Name="Attachments" Type="object" />
    </DeleteParameters>
</asp:ObjectDataSource>
