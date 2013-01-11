<%@ Reference Page="~/Task.aspx" %>
<%@ Reference Control="~/TaskEdit.ascx" %>
<%@ Import Namespace="BenefitTechnologyResources.GeneralTaskList.WebService" %>
<%@ Register TagPrefix="uc1" TagName="TaskEdit" Src="TaskEdit.ascx" %>
<%@ Register TagPrefix="uc1" TagName="TaskSummary" Src="TaskSummary.ascx" %>
<%@ Control Language="c#" Inherits="BenefitTechnologyResources.GeneralTaskList.Tasks"  Codebehind="Tasks.ascx.cs" %>
<div runat="server" id="billingInfoWarning" class="billingInfoRequired" visible="false">
	<asp:HyperLink runat="server" ID="billingInfoLink" Text="(Billing information required)" />
</div>
<asp:GridView ID="taskGrid" runat="server" AutoGenerateColumns="False"
    AllowSorting="True" DataKeyNames="ID" CssClass="tasks" OnRowCommand="taskGrid_RowCommand"
    OnRowDataBound="taskGrid_RowDataBound">
    <HeaderStyle Wrap="False" CssClass="taskHeader"></HeaderStyle>
    <PagerStyle CssClass="taskPager" />
    <Columns>
        <asp:TemplateField>
            <ItemStyle CssClass="taskSelect" />
            <ItemTemplate>
				<asp:Button runat="server" Width="50px" Text="Edit" CommandName="EditTask" CausesValidation="true"
					ToolTip="View or edit this task" CommandArgument='<%# Eval( "ID" ) %>' />
				<asp:Button runat="server" Width="50px" Text="Take" CommandName="TakeTask" CausesValidation="true"
					Visible='<%# CanTake( Container.DataItem ) %>' CommandArgument='<%# Eval( "ID" ) %>'
					ToolTip="Take assignment of this task and set status to In Progress"
					OnClientClick="javascript:return confirm('Are you sure you want to take ownership of this task?')" />
				<asp:Button runat="server" Width="50px" Text="Review" CommandName="ReviewTask" CausesValidation="true"
					Visible='<%# CanReview( Container.DataItem ) %>' CommandArgument='<%# Eval( "ID" ) %>'
					ToolTip="Relinquish assignment of this task and set status to Review"
					OnClientClick="javascript:return confirm('Are you sure you want to relinquish ownership of this task?')" />
				<asp:Button runat="server" Width="50px" Text="Publish" CommandName="PublishTask" CausesValidation="true"
					Visible='<%# CanPublish( Container.DataItem ) %>' CommandArgument='<%# Eval( "ID" ) %>'
					ToolTip="Publish changes Live"
					OnClientClick="javascript:return confirm('Are you sure you want to publish changes Live?')" />
				<asp:Button runat="server" Width="50px" Text="Close" CommandName="CloseTask" CausesValidation="true"
					Visible='<%# CanClose( Container.DataItem ) %>' CommandArgument='<%# Eval( "ID" ) %>'
					ToolTip="Close this task"
					OnClientClick="javascript:return confirm('Are you sure you want to close this task?')" />
				<asp:Button runat="server" Width="50px" Text="<%# ToggleWorkload( Container.DataItem ) %>" CommandName="ToggleTaskWorkload"
					Visible='<%# CanToggleWorkload( Container.DataItem ) %>' CommandArgument='<%# Eval( "ID" ) %>' CausesValidation="true"
					ToolTip="Change the workload of this task"
					OnClientClick="javascript:return confirm('Are you sure you want to change the workload of this task?')" />
            </ItemTemplate>
            <EditItemTemplate>
                <asp:Button runat="server" Width="50px" Text="Cancel" CommandName="Cancel" CausesValidation="True"
                    CommandArgument='<%# Eval( "ID" ) %>' />
<%--                <asp:Button runat="server" Width="50px" Text="Take" CommandName="TakeTask" CausesValidation="true"
                    Visible='<%# CanTake( Container.DataItem ) %>' CommandArgument='<%# Eval( "ID" ) %>'
                    ToolTip="Take assignment of this task and set status to In Progress"
                    OnClientClick="javascript:return confirm('Are you sure you want to take ownership of this task?')" />--%>
				<asp:Button runat="server" Width="50px" Text="Review" CommandName="ReviewTask" CausesValidation="true"
					Visible='<%# CanReview( Container.DataItem ) %>' CommandArgument='<%# Eval( "ID" ) %>'
					ToolTip="Relinquish assignment of this task and set status to Review"
					OnClientClick="javascript:return confirm('Are you sure you want to relinquish ownership of this task?')" />
				<asp:Button ID="Button1" runat="server" Width="50px" Text="Start" CommandName="StartWork" CausesValidation="true"
					Visible='<%# CanStart( Container.DataItem ) %>' CommandArgument='<%# Eval( "ID" ) %>'
					ToolTip="Start work on this task"
					OnClientClick="javascript:return confirm('Are you sure you want to start work on this task?')" />
				<asp:Button ID="Button2" runat="server" Width="50px" Text="Stop" CommandName="StopWork" CausesValidation="true"
					Visible='<%# CanStop( Container.DataItem ) %>' CommandArgument='<%# Eval( "ID" ) %>'
					ToolTip="Stop work on this task"
					OnClientClick="javascript:return confirm('Are you sure you want to stop work on this task?')" />
            </EditItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Task">
            <ItemStyle CssClass="taskSummary" />
            <ItemTemplate>
                <uc1:TaskSummary ID="taskSummary" runat="server" ShowTaskListName='true'
                    Compact='<%# ( Request.QueryString[ "tid" ] == null && !ShowDetail( (long)Eval( "ID" ) ) ) %>' />
            </ItemTemplate>
            <EditItemTemplate>
                <uc1:TaskEdit ID="taskEdit" runat="server" TaskListID='<%# Eval( "TaskListID" ) %>'
                    TaskID='<%# Eval( "ID" ) %>' TaskListName='<%# GetTaskListName( Container.DataItem ) %>'
                    ShowHoursWorked='<%# ShowHoursWorked %>' />
            </EditItemTemplate>
        </asp:TemplateField>
    </Columns>
    <PagerSettings Mode="NumericFirstLast" />
</asp:GridView>