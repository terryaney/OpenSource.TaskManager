<%@ Reference Control="~/IncludeExclude.ascx" %>
<%@ Register TagPrefix="uc1" TagName="IncludeExclude" Src="IncludeExclude.ascx" %>

<%@ Page Language="c#" Inherits="BenefitTechnologyResources.GeneralTaskList.ManageUsers" Debug="True" MaintainScrollPositionOnPostback="true" MasterPageFile="~/Administration.master" Theme="Default"
    Title="Manage Users - BTR Task Manager" Codebehind="ManageUsers.aspx.cs" %>

<%@ Import Namespace="BenefitTechnologyResources.GeneralTaskList.WebService" %>
<asp:Content ID="headingContent" ContentPlaceHolderID="heading" runat="server">
    <table>
        <tr>
            <td>
                <img alt="Manage Users" src="images\userproperties.gif">
            </td>
            <td class="LabelFont" nowrap>
                <asp:Label ID="lblUserPropertiesName" runat="server">Manage Users</asp:Label></td>
        </tr>
    </table>
</asp:Content>
<asp:Content ID="contextContent" ContentPlaceHolderID="context" runat="server">
    <table width="0" border="0" cellpadding="0" cellspacing="0">
        <tr>
            <td width="100%" />
            <td>
                <b>User:</b><br />
                <asp:DropDownList ID="cboUserList" runat="server" Width="275px" AutoPostBack="True"
                    DataTextField="DisplayName" DataValueField="UserID" OnSelectedIndexChanged="cboUserList_SelectedIndexChanged"
                    DataSourceID="userData" />
            </td>
        </tr>
    </table>
    <asp:ObjectDataSource ID="userData" runat="server" TypeName="BenefitTechnologyResources.GeneralTaskList.CriteriaData" SelectMethod="GetUsers">
        <SelectParameters>
            <asp:SessionParameter Name="userToken" SessionField="UserToken" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
</asp:Content>
<asp:Content ID="pageHelpContent" ContentPlaceHolderID="pageHelp" runat="server">
    Use this page to manage users, change passwords and control access privileges. You
    can click "Return to Task List View" on the menu bar to return to your task list.
</asp:Content>
<asp:Content ID="actionsContent" ContentPlaceHolderID="actions" runat="server">
    <table border="0">
        <tr valign="middle" id="lnkUserName" runat="server">
            <td nowrap align="right">
                <img src="images/change.gif"></td>
            <td nowrap>
                <asp:LinkButton ID="lnkUserPropertiesChangeUsername" runat="server" OnClick="lnkUserPropertiesChangeUsername_Click">Change this User's Username</asp:LinkButton></td>
        </tr>
        <tr valign="middle" id="lnkPassword" runat="server">
            <td nowrap align="right">
                <img src="images/change.gif"></td>
            <td nowrap>
                <asp:LinkButton ID="lnkUserPropertiesChangePassword" runat="server" OnClick="lnkUserPropertiesChangePassword_Click">Change Password</asp:LinkButton></td>
        </tr>
        <tr valign="middle" id="lnkPermissions" runat="server">
            <td nowrap align="right">
                <img src="images/user16.gif"></td>
            <td nowrap>
                <asp:LinkButton ID="lnkUserPropertiesChangeUserPermissions" runat="server" OnClick="lnkUserPropertiesChangeUserPermissions_Click">Change Permissions</asp:LinkButton></td>
        </tr>
        <tr valign="middle" id="lnkDelete" runat="server">
            <td nowrap align="right">
                <img src="images/delete.gif"></td>
            <td nowrap>
                <asp:LinkButton ID="lnkUserPropertiesDeleteUser" runat="server" OnClick="lnkUserPropertiesDeleteUser_Click">Delete this User</asp:LinkButton></td>
        </tr>
        <tr valign="middle" id="lnkCreateUser" runat="server">
            <td nowrap align="right">
                <img src="images/user16.gif"></td>
            <td nowrap>
                <asp:LinkButton ID="createUser" runat="server" OnClick="createUser_Click">Create a new user</asp:LinkButton></td>
        </tr>
        <tr valign="middle" id="lnkUserProperties" runat="server">
            <td nowrap align="right">
                <img src="images/user16.gif"></td>
            <td nowrap>
                <asp:LinkButton ID="userProperties" runat="server" OnClick="userProperties_Click">User properties</asp:LinkButton></td>
        </tr>
    </table>
</asp:Content>
<asp:Content ContentPlaceHolderID="status" runat="server">
	<asp:FormView runat="server" DataSourceID="propertiesData">
		<ItemTemplate>
			<table border="0">
				<tr>
					<td>
						<b>Total Tasks (Assigned):</b></td>
					<td nowrap>
						<asp:Label ID="lblUserPropertiesTotalTasks" runat="server" Text='<%# Eval( "TaskListItems" ) %>'/></td>
					<td>
					</td>
				</tr>
				<tr>
					<td nowrap>
						<b>Last Task Modified:</b></td>
					<td nowrap>
						<asp:Label ID="lblUserPropertiesLastTaskModified" runat="server" Text='<%# Eval( "LastModified" ) %>'/></td>
					<td>
					</td>
				</tr>
				<tr>
					<td nowrap>
						<b>Last Task Created:</b></td>
					<td nowrap>
						<asp:Label ID="lblUserPropertiesLastTaskCreated" runat="server" Text='<%# Eval( "LastCreated" ) %>'/></td>
					<td>
					</td>
				</tr>
				<tr>
					<td class="DivContent pageHelp" nowrap colspan="2">
					</td>
					<td>
					</td>
				</tr>
			</table>
		</ItemTemplate>
	</asp:FormView>
    <asp:ObjectDataSource ID="propertiesData" TypeName="BenefitTechnologyResources.GeneralTaskList.ConfigData" SelectMethod="GetUserProperties" runat="server">
        <SelectParameters>
            <asp:SessionParameter Name="userToken" SessionField="UserToken" />
            <asp:ControlParameter Name="userID" ControlID="context:cboUserList" PropertyName="SelectedValue"
                Type="int64" />
        </SelectParameters>
    </asp:ObjectDataSource>
</asp:Content>
<asp:Content ID="mainContent" ContentPlaceHolderID="main" runat="Server">
    <asp:MultiView ID="views" runat="server" ActiveViewIndex="0">
        <asp:View ID="properties" runat="server">
            <asp:FormView ID="assignmentsForm" runat="server" DataSourceID="assignmentsData">
                <ItemTemplate>
                    <asp:Label ID="lblUserPropertiesAssignedTaskLists" runat="server" Font-Bold="True">Assigned Task Lists:</asp:Label><br/>
                    <uc1:IncludeExclude ID="assignments" runat="server" DataSource="<%# Container.DataItem %>"
                        ValueField="TaskListID" TextField="TaskListName" IncludeField="Assigned"></uc1:IncludeExclude>
                </ItemTemplate>
            </asp:FormView>
            <asp:ObjectDataSource ID="assignmentsData" TypeName="BenefitTechnologyResources.GeneralTaskList.ConfigData" SelectMethod="GetUserAssignments"
                OnUpdating="assignmentsData_Updating" UpdateMethod="UpdateAssignments" runat="server">
                <SelectParameters>
                    <asp:SessionParameter Name="userToken" SessionField="UserToken" />
                    <asp:ControlParameter Name="userID" ControlID="context:cboUserList" PropertyName="SelectedValue"
                        Type="int64" />
                </SelectParameters>
                <UpdateParameters>
                    <asp:SessionParameter Name="userToken" SessionField="UserToken" />
                    <asp:ControlParameter Name="userID" ControlID="context:cboUserList" PropertyName="SelectedValue"
                        Type="int64" />
                    <asp:Parameter Name="taskListID" Type="int64" />
                    <asp:Parameter Name="assignments" Type="object" />
                </UpdateParameters>
            </asp:ObjectDataSource>
            <asp:FormView runat="server" ID="groupsForm" DataSourceID="groupsData">
                <ItemTemplate>
                    <asp:Label ID="Label1" runat="server" Font-Bold="True">Assigned Groups:</asp:Label><br/>
                    <uc1:IncludeExclude ID="groups" runat="server" DataSource="<%# Container.DataItem %>"
                        IncludeField="Include" TextField="UIName" ValueField="ID"></uc1:IncludeExclude>
                </ItemTemplate>
            </asp:FormView>
            <asp:ObjectDataSource ID="groupsData" TypeName="BenefitTechnologyResources.GeneralTaskList.ConfigData" SelectMethod="GetUserGroups"
                UpdateMethod="UpdateUserGroups" runat="server" OnUpdating="groupsData_Updating">
                <SelectParameters>
                    <asp:SessionParameter Name="userToken" SessionField="UserToken" />
                    <asp:ControlParameter Name="userID" ControlID="context:cboUserList" PropertyName="SelectedValue"
                        Type="int64" />
                </SelectParameters>
                <UpdateParameters>
                    <asp:SessionParameter Name="userToken" SessionField="UserToken" />
                    <asp:ControlParameter Name="userID" ControlID="context:cboUserList" PropertyName="SelectedValue"
                        Type="int64" />
                    <asp:Parameter Name="data" Type="object" />
                </UpdateParameters>
            </asp:ObjectDataSource>
            <asp:Button ID="btnSaveAssignments" runat="server" Text="Save" OnClick="btnSaveAssignments_Click">
            </asp:Button>
        </asp:View>
        <asp:View ID="permissions" runat="server">
            <b>Change Permissions</b><br/>
            <br/>
            <asp:CheckBoxList ID="chkUserPermissions" runat="server" OnSelectedIndexChanged="chkUserPermissions_SelectedIndexChanged">
                <asp:ListItem Value="Manager">Manager</asp:ListItem>
                <asp:ListItem Value="Administrator">Administrator</asp:ListItem>
                <asp:ListItem Value="Group">Group</asp:ListItem>
            </asp:CheckBoxList><br/>
            <asp:Button ID="btnChangePermissions" runat="server" Text="Change Permissions" OnClick="btnChangePermissions_Click">
            </asp:Button>
        </asp:View>
        <asp:View ID="userName" runat="server">
            <b>Change User Name</b><br/>
            <br/>
            Current User Name:<br/>
            <asp:TextBox ID="txtCurrentUserName" runat="server" Width="275px" ReadOnly="true"
                BorderStyle="Solid" BorderWidth="1px" BackColor="WhiteSmoke"></asp:TextBox><br/>
            New User Name:<br/>
            <asp:TextBox ID="txtNewUserName" runat="server" Width="275px"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtNewUserName"
                ValidationGroup="userName" ErrorMessage="A User Name must be entered"></asp:RequiredFieldValidator><br/>
            Display Name:<br/>
            <asp:TextBox ID="txtDisplayName" runat="server" Width="275px"></asp:TextBox><br/>
            <br/>
            <asp:Button ID="btnChangeUsername" runat="server" Text="Change Username" OnClick="btnChangeUsername_Click"
                ValidationGroup="userName"></asp:Button>
        </asp:View>
        <asp:View ID="password" runat="server">
            <b>Change Password</b><br/>
            <br/>
            Current User Name:<br/>
            <asp:TextBox ID="txtChangePasswordCurrentUserName" runat="server" Width="275px" BorderStyle="Solid"
                BorderWidth="1px" BackColor="WhiteSmoke"></asp:TextBox><br/>
            <%--						Old Password:<br/>
		    <asp:textbox id="txtOldPassword" runat="server" Width="275px" TextMode="Password"></asp:textbox>
		    <asp:requiredfieldvalidator id="OldPasswordValidator" runat="server" ControlToValidate="txtOldPassword" ErrorMessage="You must enter this user's current password"></asp:requiredfieldvalidator><br/> --%>
            New Password:<br/>
            <asp:TextBox ID="txtNewPassword1" runat="server" Width="275px" TextMode="Password"></asp:TextBox><br/>
            New Password (Again):<br/>
            <asp:TextBox ID="txtNewPassword2" runat="server" Width="275px" TextMode="Password"></asp:TextBox>
            <asp:CompareValidator ID="PasswordMatchValidator" runat="server" ControlToValidate="txtNewPassword2"
                ValidationGroup="password" ErrorMessage="Passwords must match" ValueToCompare="Text"
                ControlToCompare="txtNewPassword1"></asp:CompareValidator><br/>
            <br/>
            <asp:Button ID="btnChangePassword" runat="server" Text="Change Password" OnClick="btnChangePassword_Click"
                ValidationGroup="password"></asp:Button>
        </asp:View>
        <asp:View ID="create" runat="server">
            <b>Create a new User</b><br/>
            <br/>
            User Name:<br/>
            <asp:TextBox ID="txtUserName" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rf1" runat="server" ControlToValidate="txtUserName"
                ValidationGroup="create" ErrorMessage="You must enter a User Name"></asp:RequiredFieldValidator><br/>
            Password:<br/>
            <asp:TextBox ID="txtPassword1" runat="server" TextMode="Password"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtPassword1"
                ValidationGroup="create" ErrorMessage="You must enter a Password"></asp:RequiredFieldValidator><br/>
            Password (again):<br/>
            <asp:TextBox ID="txtPassword2" runat="server" TextMode="Password"></asp:TextBox>
            <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="txtPassword2"
                ValidationGroup="create" ErrorMessage="Passwords must match" ValueToCompare="Text"
                ControlToCompare="txtPassword1"></asp:CompareValidator><br/>
            Email:<br/>
            <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox><br/>
            Permissions:<br/>
            <asp:CheckBox ID="chkIsAdministrator" runat="server" Text="Administrator"></asp:CheckBox><br/>
            <asp:CheckBox ID="chkIsManager" runat="server" Text="Manager"></asp:CheckBox><br/>
            <asp:CheckBox ID="chkIsSystem" runat="server" Text="Does this user represent a group?">
            </asp:CheckBox><br/>
            <br/>
            <asp:Button ID="btnCreateUser" runat="server" Text="Create User" OnClick="btnCreateUser_Click"
                ValidationGroup="create"></asp:Button>
        </asp:View>
    </asp:MultiView>
</asp:Content>
