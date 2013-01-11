<%@ Reference Control="~/IncludeExclude.ascx" %>
<%@ Register TagPrefix="uc1" TagName="IncludeExclude" Src="IncludeExclude.ascx" %>
<%@ Register TagPrefix="tm" Namespace="BenefitTechnologyResources.GeneralTaskList" Assembly="BTR.Legacy.TaskManager" %>
<%@ MasterType VirtualPath="~/Administration.master" %>
<%@ Page Language="c#" Inherits="BenefitTechnologyResources.GeneralTaskList.ManageTaskList"
    Debug="True" MasterPageFile="~/Administration.master"
    Theme="Default" Title="Manage Task Lists - BTR Task Manager" Codebehind="ManageTaskList.aspx.cs" AutoEventWireup="True" %>

<asp:Content ID="headingContent" ContentPlaceHolderID="heading" runat="server">
    <table>
        <tr>
            <td>
                <img alt="Manage Task Lists" src="images\tasklist.gif">
            </td>
            <td class="LabelFont" nowrap>
                <asp:Label ID="lblTaskListPropertiesName" runat="server">Manage Task Lists</asp:Label></td>
        </tr>
    </table>
</asp:Content>
<asp:Content ID="contextContent" ContentPlaceHolderID="context" runat="server">
    <table width="100%" cellpadding="0" cellspacing="0">
        <tr>
            <td width="100%" />
            <td>
                <b>Task list:</b><br />
                <asp:DropDownList ID="cboTaskList" runat="server" Width="375px" AutoPostBack="True"
                    DataTextField="TaskListName" DataValueField="TaskListID" OnSelectedIndexChanged="cboTaskList_SelectedIndexChanged"
                    DataSourceID="taskListNamesData" />
            </td>
        </tr>
    </table>
    <asp:ObjectDataSource ID="taskListNamesData" runat="server" TypeName="BenefitTechnologyResources.GeneralTaskList.CriteriaData" SelectMethod="GetTaskListNames">
        <SelectParameters>
            <asp:SessionParameter Name="userToken" SessionField="UserToken" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
</asp:Content>
<asp:Content ID="pageHelpContent" ContentPlaceHolderID="pageHelp" runat="server">
    Use this form to manage user accounts, apply users to task lists, and manage/create
    new task lists. Click on the Task List Dropdown box above to select a different
    Task List to manage.
</asp:Content>
<asp:Content ID="statusContent" ContentPlaceHolderID="status" runat="server">
	<asp:FormView runat="server" DataSourceID="propertiesData">
		<ItemTemplate>
			<table border="0">
				<tr>
					<td nowrap>
						<b>Total Tasks: </b>
					</td>
					<td nowrap>
						<asp:Label ID="lblTaskListPropertiesTotalTasks" runat="server" Text='<%# Eval( "TaskListItems" ) %>'/></td>
				</tr>
				<tr>
					<td nowrap>
						<b>Last Task Modified: </b>
					</td>
					<td nowrap>
						<asp:Label ID="lblTaskListPropertiesLastTaskModified" runat="server" Text='<%# Eval( "LastModified" ) %>'/></td>
				</tr>
				<tr>
					<td nowrap>
						<b>Last Task Created: </b>
					</td>
					<td nowrap>
						<asp:Label ID="lblTaskListPropertiesLastTaskCreated" runat="server" Text='<%# Eval( "LastCreated" ) %>'/></td>
				</tr>
			</table>
		</ItemTemplate>
	</asp:FormView>
    <asp:ObjectDataSource ID="propertiesData" TypeName="BenefitTechnologyResources.GeneralTaskList.ConfigData" SelectMethod="GetTaskListProperties" runat="server">
        <SelectParameters>
            <asp:SessionParameter Name="userToken" SessionField="UserToken" />
            <asp:ControlParameter Name="taskListID" ControlID="context:cboTaskList" PropertyName="SelectedValue"
                Type="int64" />
        </SelectParameters>
    </asp:ObjectDataSource>
</asp:Content>
<asp:Content ID="actionsContent" ContentPlaceHolderID="actions" runat="server">
    <table>
        <tr id="lnkAssignments" runat="server">
            <td valign="middle" nowrap align="right">
                <img src="images/user16.gif"></td>
            <td valign="middle" nowrap align="left">
                <asp:LinkButton ID="lnkTaskListPropertiesManageUserAssignments" runat="server" OnClick="lnkManageUserAssignments_Click">Manage user assignments</asp:LinkButton></td>
        </tr>
        <tr id="lnkRename" runat="server">
            <td valign="middle" nowrap align="right">
                <img src="images/change.gif"></td>
            <td valign="middle" nowrap align="left">
                <asp:LinkButton ID="lnkTaskListPropertiesRenameTaskList" runat="server" OnClick="lnkRenameTaskList_Click">Rename this task list</asp:LinkButton></td>
        </tr>
        <tr id="lnkDelete" runat="server">
            <td valign="middle" nowrap align="right">
                <img src="images/delete.gif"></td>
            <td valign="middle" nowrap align="left">
                <asp:LinkButton ID="lnkTaskListPropertiesDeleteTaskList" runat="server" OnClick="lnkDeleteTaskList_Click">Delete this task list</asp:LinkButton></td>
        </tr>
        <tr id="lnkCreate" runat="server">
            <td valign="middle" nowrap align="right">
                <img src="images/change.gif"></td>
            <td valign="middle" nowrap align="left">
                <asp:LinkButton ID="lnkTaskListPropertiesCreateTaskList" runat="server" OnClick="createTaskList_Click">Create a new task list</asp:LinkButton></td>
        </tr>
        <tr id="lnkProperties" runat="server">
            <td valign="middle" nowrap align="right">
                <img src="images/preferences.gif"></td>
            <td valign="middle" nowrap align="left">
                <asp:LinkButton ID="lnkTaskListPropertiesProperties" runat="server" OnClick="editProperties_Click">Task list properties</asp:LinkButton></td>
        </tr>
    </table>
</asp:Content>
<asp:Content ID="mainContent" ContentPlaceHolderID="main" runat="server">
    <asp:MultiView ID="views" runat="Server" ActiveViewIndex="0">
        <asp:View ID="userAssignments" runat="server">
            <p><b>Add users to this Task List</b> </p>
            <asp:FormView ID="assignmentsForm" runat="server" DataSourceID="assignmentsData">
                <ItemTemplate>
                    <asp:Label ID="lblAssignedUsers" runat="server" Font-Bold="True">Assigned Users:</asp:Label><br/>
                    <uc1:IncludeExclude ID="assignments" runat="server" DataSource='<%# Container.DataItem %>'
                        ValueField="UserID" TextField="DisplayName" IncludeField="Assigned"></uc1:IncludeExclude>
                </ItemTemplate>
            </asp:FormView>
            <asp:ObjectDataSource ID="assignmentsData" TypeName="BenefitTechnologyResources.GeneralTaskList.ConfigData" SelectMethod="GetTaskListAssignments"
                UpdateMethod="UpdateAssignments" runat="server" OnUpdating="assignmentsData_Updating">
                <SelectParameters>
                    <asp:SessionParameter Name="userToken" SessionField="UserToken" />
                    <asp:ControlParameter Name="taskListID" ControlID="context:cboTaskList" PropertyName="SelectedValue"
                        Type="int64" />
                    <asp:Parameter Name="systemUsers" Type="boolean" DefaultValue="false" />
                </SelectParameters>
                <UpdateParameters>
                    <asp:SessionParameter Name="userToken" SessionField="UserToken" />
                    <asp:ControlParameter Name="taskListID" ControlID="context:cboTaskList" PropertyName="SelectedValue"
                        Type="int64" />
                    <asp:Parameter Name="userID" Type="int64" />
                    <asp:Parameter Name="assignments" Type="object" />
                </UpdateParameters>
            </asp:ObjectDataSource>
            <asp:Button ID="btnSaveAssignments" runat="server" Text="Save" OnClick="btnSaveAssignments_Click" />
            <%--
            <table width="100%">
                <tr>
                    <td align="left">
                        Available Users:<br/>
                        <asp:ListBox ID="lstUnassignedUsers" runat="server" Width="100%" Height="281px"></asp:ListBox></td>
                    <td align="middle">
                        <asp:Button ID="btnAddUser" runat="server" Width="85%" Text=">>" OnClick="btnAddUser_Click">
                        </asp:Button><br/>
                        <br/>
                        <asp:Button ID="btnRemoveUser" runat="server" Width="85%" Text="<<" OnClick="btnRemoveUser_Click">
                        </asp:Button></td>
                    <td align="left">
                        Assigned Users:<br/>
                        <asp:ListBox ID="lstAssignedUsers" runat="server" Width="100%" Height="281px"></asp:ListBox></td>
                </tr>
            </table>--%>
        </asp:View>
        <asp:View ID="createTaskList" runat="Server">
            <b>Create a Task List</b><br/>
            <br/>
            Task List Name:
            <br/>
            <asp:TextBox ID="txtCreateTaskList" runat="server" Width="467px"></asp:TextBox>
            <asp:Button ID="btnCreateTaskList" runat="server" Text="OK" CommandArgument="CreateTaskList"
                CommandName="CreateTaskList" OnClick="btnCreateTaskList_Click"></asp:Button>
        </asp:View>
        <asp:View ID="renameTaskList" runat="server">
            <b>Rename this Task List</b><br/>
            <br/>
            New Name:&nbsp;<br/>
            <asp:TextBox ID="txtRenameTaskList" runat="server" Width="467px"></asp:TextBox>
            <asp:Button ID="btnRenameTaskList" runat="server" Text="OK" CommandArgument="RenameTaskList"
                CommandName="RenameTaskList" OnClick="btnRenameTaskList_Click"></asp:Button>
        </asp:View>
        <asp:View ID="editProperties" runat="server">
            <b>Task List Properties</b><br/>
            <br/>
            <asp:FormView id="properties" runat="server" DataSourceID="taskListData" DefaultMode="Edit" Width="100%">
				<EditItemTemplate>
					<table width="100%">
						<tr><td nowrap="nowrap">Closed?</td><td><asp:CheckBox runat="server" id="chkClosed" Checked='<%# Bind( "Closed" ) %>'/></td></tr>
						<tr><td nowrap="nowrap">Client name:</td><td><asp:TextBox runat="server" id="txtClientName" Text='<%# Bind( "ClientName" ) %>' Width="400" /></td></tr>
						<tr><td nowrap="nowrap">Account exec:</td><td><asp:TextBox runat="server" id="txtAccountExec" Text='<%# Bind( "AccountExec" ) %>' Width="400" /></td></tr>
						<tr><td nowrap="nowrap">AE code:</td><td><asp:TextBox runat="server" id="txtAECode" Text='<%# Bind( "AECode" ) %>' Width="400" /></td></tr>
						<tr><td nowrap="nowrap">Project code:</td><td><asp:TextBox runat="server" id="txtProjectCode" Text='<%# Bind( "ProjectCode" ) %>' Width="400" /></td></tr>
						<tr><td nowrap="nowrap">Svc Deliverable:</td><td><asp:TextBox runat="server" id="txtSvcDeliverable" Text='<%# Bind( "SvcDeliverable" ) %>' Width="400" /></td></tr>
						<tr><td nowrap="nowrap" valign="top">Sites:</td><td width="99%"><div style="height:398px; overflow:scroll;"><tm:SafeCheckBoxList runat="server" id="sites" DataSourceID="sitesData" DataTextField="Link" DataValueField="ID" DataCheckedField="IsAssigned"/></div></td></tr>
					</table>

				</EditItemTemplate>
            </asp:FormView>
            <asp:Button runat="server" id="saveProperties" OnClick="saveProperties_Click" Text="Save" />
            <asp:ObjectDataSource runat="Server" id="taskListData" TypeName="BenefitTechnologyResources.GeneralTaskList.ConfigData" SelectMethod="GetTaskListDetails"
				UpdateMethod="UpdateTaskListDetails" OnUpdating="taskListData_Updating">
                <SelectParameters>
                    <asp:SessionParameter Name="userToken" SessionField="UserToken" />
                    <asp:ControlParameter Name="taskListID" ControlID="context:cboTaskList" PropertyName="SelectedValue"
                        Type="int64" />
                </SelectParameters>
                <UpdateParameters>
                    <asp:SessionParameter Name="userToken" SessionField="UserToken" />
                    <asp:ControlParameter Name="taskListID" ControlID="context:cboTaskList" PropertyName="SelectedValue"
                        Type="int64" />
                    <asp:Parameter Name="data" Type="object" />
                </UpdateParameters>
            </asp:ObjectDataSource>
			<asp:ObjectDataSource ID="sitesData" runat="server" TypeName="BenefitTechnologyResources.GeneralTaskList.SitesData"
				SelectMethod="GetTaskListSiteAssignments" OnUpdating="sitesData_Updating" UpdateMethod="UpdateTaskListSiteAssignments">
				<SelectParameters>
					<asp:SessionParameter Name="userToken" SessionField="UserToken" Type="String" />
					<asp:ControlParameter Name="TaskListID" ControlID="context:cboTaskList" PropertyName="SelectedValue" />
				</SelectParameters>
				<UpdateParameters>
					<asp:SessionParameter Name="userToken" SessionField="UserToken" />
					<asp:ControlParameter Name="taskListID" ControlID="context:cboTaskList" PropertyName="SelectedValue"
						Type="int64" />
					<asp:Parameter Name="sites" Type="object" />
				</UpdateParameters>
			</asp:ObjectDataSource>
        </asp:View>
    </asp:MultiView>
</asp:Content>
