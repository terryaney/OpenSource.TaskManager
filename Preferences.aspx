<%@ Reference Control="~/IncludeExclude.ascx" %>
<%@ Register TagPrefix="uc1" TagName="IncludeExclude" Src="IncludeExclude.ascx" %>

<%@ Page Language="c#" Inherits="BenefitTechnologyResources.GeneralTaskList.Preferences" Theme="Default"
    Debug="True" MaintainScrollPositionOnPostback="true" MasterPageFile="~/LoggedIn.master"
    Title="Preferences - BTR Task Manager" Codebehind="Preferences.aspx.cs" %>

<asp:Content ID="mainContent" ContentPlaceHolderID="main" runat="Server">
    <table>
        <tr align="left" valign="middle">
            <td>
                <b>Personal:</b><br/>
                Display name:
                <asp:TextBox ID="txtDisplayName" runat="server" Width="400"></asp:TextBox>
                <br/>
                <asp:Button ID="btnSavePersonal" runat="server" Text="Save" OnClick="btnSavePersonal_Click">
                </asp:Button>
            </td>
        </tr>
    </table>
    <br/>
    <hr/>
    <br/>
    <table width="300">
        <tr align="left" valign="middle">
            <td colspan="3">
                <b>Change password:</b><br/>
            </td>
        </tr>
        <tr>
            <td>
                Current password:<br/>
                <asp:TextBox ID="txtOldPassword" runat="server" TextMode="Password"></asp:TextBox>
            </td>
            <td colspan="2" nowrap>
                <asp:RequiredFieldValidator ID="OldPasswordValidator" runat="server" ControlToValidate="txtOldPassword"
                    ErrorMessage="You must enter your current password" Visible="False" /></td>
        </tr>
        <tr>
            <td>
                New password:<br/>
                <asp:TextBox ID="txtNewPassword1" runat="server" TextMode="Password"></asp:TextBox>
            </td>
            <td>
                Confirm new password:<br/>
                <asp:TextBox ID="txtNewPassword2" runat="server" TextMode="Password"></asp:TextBox>
            </td>
            <td nowrap>
                <asp:CompareValidator ID="PasswordMatchValidator" runat="server" ControlToValidate="txtNewPassword2"
                    ErrorMessage="Passwords must match" ValueToCompare="Text" ControlToCompare="txtNewPassword1" /></td>
        </tr>
        <tr>
            <td colspan="3">
                <br/>
                <asp:Button ID="btnSavePassword" runat="server" Text="Save" OnClick="btnSavePassword_Click">
                </asp:Button>
            </td>
        </tr>
    </table>
    <br/>
    <hr/>
    <br/>
    <table>
        <tr align="left" valign="middle">
            <td>
                <b>Notification:</b><br/>
                Email
                <asp:TextBox ID="txtEmail" runat="server" Width="400"></asp:TextBox><br/>
                <asp:CheckBox ID="chkShouldNotify" runat="server" Text="Notify me when a task changes"
                    AutoPostBack="True" OnCheckedChanged="chkShouldNotify_CheckedChanged" /><br/>
                <asp:CheckBox ID="chkNotifyMe" runat="server" Text="Notify me when I change a task" /><br/>
                <asp:CheckBox ID="chkExcludeBody" runat="server" Text="Never include task detail in emails to me" />
                <%--Notify every
									<asp:textbox ID="txtNotifyPeriod" Runat="server" width="28px" enabled="False">24</asp:textbox>hours.<br/> --%>
                <br/>
                <uc1:IncludeExclude runat="server" ID="notifications" IncludeField="Notify" DataSource='<%# notificationsData.Tables[ "TaskListAssignments" ] %>'
                    Visible="<%# chkShouldNotify.Checked %>" />
                <br/>
                <b>Deferred notification:</b><br/>
                <asp:CheckBoxList ID="listDeferred" runat="server" DataSource='<%# notificationsData.Tables[ "TaskListStatus" ].DefaultView %>'
                    DataTextField="StatusDescription" DataValueField="StatusValue" RepeatColumns="5"
                    RepeatDirection="Horizontal" />
                <br/>
                <b>Send daily reminders:</b><br/>
                <asp:CheckBoxList ID="listReminder" runat="server" DataSource='<%# notificationsData.Tables[ "TaskListStatus" ].DefaultView %>'
                    DataTextField="StatusDescription" DataValueField="StatusValue" RepeatColumns="5"
                    RepeatDirection="Horizontal" />
                <br/>
                <asp:Button ID="btnSaveNotification" runat="server" Text="Save" OnClick="btnSaveNotification_Click">
                </asp:Button>
            </td>
        </tr>
    </table>
    <br/>
    <hr/>
    <br/>
    <table style="width: 646px; height: 107px" cellspacing="3" cellpadding="3" width="646">
        <tr>
            <td valign="top" nowrap align="left">
                <b>When logging in, display:</b><br/>
                <br/>
                <asp:RadioButtonList ID="TaskListToDisplayList" runat="server" CellPadding="0" CellSpacing="0"
                    AutoPostBack="True" OnSelectedIndexChanged="TaskListToDisplayList_SelectedIndexChanged">
                    <asp:ListItem Value="LastTaskList" Selected="True">Last Task List Viewed</asp:ListItem>
                    <asp:ListItem Value="SpecificTaskList">Specific Task List:</asp:ListItem>
                </asp:RadioButtonList><br/>
                <asp:DropDownList ID="cboTaskListToView" runat="server" AutoPostBack="True" Width="309px">
                </asp:DropDownList><br/>
            </td>
            <td valign="top" nowrap align="left">
                <b>Task List Items:</b><br/>
                <br/>
                Items to show per page:<br/>
                <asp:DropDownList ID="cboItemsToShow" runat="server" AutoPostBack="True" Width="86px">
                    <asp:ListItem Value="All" Selected="True">All</asp:ListItem>
                    <asp:ListItem Value="5">5</asp:ListItem>
                    <asp:ListItem Value="10">10</asp:ListItem>
                    <asp:ListItem Value="15">15</asp:ListItem>
                    <asp:ListItem Value="20">20</asp:ListItem>
                    <asp:ListItem Value="25">25</asp:ListItem>
                </asp:DropDownList>
                <br /><br />
                <asp:CheckBox ID="chkFullPageTaskView" runat="server" Text="Full page task view" />
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:Button ID="btnSaveTaskItems" runat="server" Text="Save" OnClick="btnSaveTaskItems_Click">
                </asp:Button>
            </td>
        </tr>
    </table>
    <hr/>
    <br/>
    <strong>Task Sort Order</strong><br/>
    <table cellspacing="3" cellpadding="3">
        <tr>
            <td valign="top" nowrap align="right">
                <asp:ListBox ID="lstTaskSortOrder" runat="server" Height="182px" Width="225px"></asp:ListBox></td>
            <td valign="middle" nowrap align="center">
                <asp:Button ID="btnTaskSortOrderMoveUp" runat="server" Width="90px" Text="Move Up"
                    OnClick="btnTaskSortOrderMoveUp_Click"></asp:Button><br/>
                <br/>
                <asp:Button ID="btnTaskSortOrderMoveDown" runat="server" Width="90px" Text="Move Down"
                    OnClick="btnTaskSortOrderMoveDown_Click"></asp:Button><br/>
            </td>
        </tr>
    </table>
    <br/>
    <hr/>
    <br/>
    <b>Task Types to Display</b><br/>
    <table cellspacing="3" cellpadding="3">
        <tr>
            <td>
                <uc1:IncludeExclude runat="server" ID="displayTypes" ValueField="StatusValue" TextField="StatusDescription"
                    IncludeField="Assigned" DataSource='<%# DisplayTypes %>' />
            </td>
            <%--								<td valign="top" align="left">Available Status Types:</td>
								<td style="WIDTH: 88px" valign="middle" align="center"></td>
								<td valign="top" align="left">Status Types to Show:</td>
							</tr>
							<tr>
								<td vAlign="top" align="left"><asp:listbox id="lstDisplayFrom" Runat="server" height="182px" width="225px"></asp:listbox></td>
								<td style="WIDTH: 88px" vAlign="middle" align="center"><asp:button id="btnDisplayAdd" Runat="server" width="85%" Text=">>"></asp:button><br/>
									<br/>
									<asp:button id="btnDisplayRemove" runat="server" width="85%" text="<<"></asp:button></td>
								<td vAlign="top" align="right"><asp:listbox ID="lstDisplayTo" Runat="server" height="182px" width="225px"></asp:listbox></td>--%>
        </tr>
        <tr>
            <td>
                <b>Enhanced summary:</b><br/>
                <asp:CheckBoxList ID="listEnhanced" runat="server" DataSource='<%# notificationsData.Tables[ "TaskListStatus" ].DefaultView %>'
                    DataTextField="StatusDescription" DataValueField="StatusValue" RepeatColumns="5"
                    RepeatDirection="Horizontal" />
                <br/>
                <asp:Button ID="btnSaveEnhanced" runat="server" Text="Save" OnClick="btnSaveEnhanced_Click">
                </asp:Button>
            </td>
        </tr>
    </table>
    <br/>
    <hr/>
    <br/>
    <b>Internal Task Lists</b><br/>
    <table cellspacing="3" cellpadding="3">
        <tr>
            <td>
                <uc1:IncludeExclude runat="server" ID="internalTaskLists" ValueField="ID" TextField="Name"
                    IncludeField="Internal" DataSource='<%# InternalTaskLists %>' />
            </td>
        </tr>
        <tr>
            <td>
                <asp:Button ID="btnSaveInternal" runat="server" Text="Save" OnClick="btnSaveInternal_Click">
                </asp:Button>
            </td>
        </tr>
    </table>
</asp:Content>