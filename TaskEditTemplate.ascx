<%@ Control Language="C#" AutoEventWireup="True"
    Inherits="BenefitTechnologyResources.GeneralTaskList.TaskEditTemplate" Codebehind="TaskEditTemplate.ascx.cs" %>
<%@ Register TagPrefix="uc1" TagName="AttachmentList" Src="AttachmentList.ascx" %>
<%@ Register TagPrefix="tm" Namespace="BenefitTechnologyResources.GeneralTaskList" Assembly="BTR.Legacy.TaskManager" %>
<script language="javascript" type="text/javascript">

    function ConfirmStatus( e )
    {
        if ( e.oldValue == e.value ) return confirm( "Are you sure you want to leave the status unchanged? (" + e.options[ e.selectedIndex ].text + ")" );
        return true;
    }

</script>
<table id="Table1" cellpadding="0" cellspacing="0" width="100%">
    <tr>
        <td class="criteriaPanel" colspan="5">
			<table border="0" cellpadding="0" cellspacing="0" width="100%">
				<tr>
					<td class="label alignTop" valign="top" style="padding-top: 4px;">Summary:<br /><asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtTaskSubject">Required</asp:RequiredFieldValidator></td>
					<td class="input" style="padding-left: 4px;" valign="top" nowrap="nowrap">
						<table border="0" cellpadding="0" cellspacing="0" width="100%">
							<tr>
								<td>
									<asp:TextBox ID="txtTaskSubject" runat="server" Width="100%"
										TextMode="MultiLine"></asp:TextBox>
								</td>
							</tr>
						</table>
					</td>
					<td width="10px"></td>
					<td valign="top" Width="1%" nowrap="nowrap">
						<table border="0" cellpadding="0" cellspacing="0" width="100%">
							<tr>
								<td id="lblTaskListName" runat="server" class="listNameColor" style="text-align:right;" nowrap="nowrap" colspan="2"></td>
							</tr>
							<tr runat="server">
								<td class="label alignTop" valign="top" style="padding-top: 4px;">Sites:</td>
								<td class="input" style="padding-left: 4px;" valign="top" nowrap="nowrap">
									<tm:SafeCheckBoxList ID="sites" runat="server"
										DataSource='<%# SiteAssignments %>'
										DataTextField="Link" DataValueField="Id" DataCheckedField="IsAssigned"
										Enabled="<%# Criteria.TaskListSiteAssignments.Count > 1 %>" CssClass="nowrap"/>
								</td>
							</tr>
						</table>
					</td>
				</tr>
			</table>
        </td>
    </tr>
    <tr height="2">
        <td />
    </tr>
    <tr>
		<td class="criteriaPanel">
			<span class="row">
				<span class="label">Category:</span>
				<span class="input">
					<tm:SafeDropDownList ID="cboTaskCategory" runat="server" DataSource='<%# Criteria.TaskListCategories %>'
						DataTextField="Description" DataValueField="ID" onchange="javascript:CategoryChanged( this );" />
				</span>
			</span>
			<span class="row">
				<span class="label">Priority:</span>
				<span class="input">
					<tm:SafeDropDownList ID="cboTaskPriority" runat="server">
						<asp:ListItem Value="0">Low</asp:ListItem>
						<asp:ListItem Value="1">Medium</asp:ListItem>
						<asp:ListItem Value="2">High</asp:ListItem>
					</tm:SafeDropDownList>
				</span>
			</span>
			<span class="row">
				<span class="label">Due date:</span>
				<span class="input">
					<asp:TextBox ID="dueDate" runat="server" Width="100" />
					<asp:RegularExpressionValidator ID="dateValidator" runat="Server" ControlToValidate="dueDate"
						ValidationExpression="(0?[1-9]|1[012])[-/.](0?[1-9]|[12][0-9]|3[01])[-/.](19|20)?\d\d">*</asp:RegularExpressionValidator>
				</span>
			</span>
		</td>
		<td width="50%" />
		<td class="criteriaPanel">
			<span class="row">
				<span class="label">Status:</span>
				<span class="input">
					<tm:SafeDropDownList ID="cboTaskStatus" runat="server" DataSource='<%# Criteria.TaskListStatus %>'
						DataTextField="StatusDescription" DataValueField="StatusValue" />
				</span>
			</span>
			<span class="row">
				<span class="label">Owner:</span>
				<span class="input">
					<tm:SafeDropDownList ID="cboTaskOwner" runat="server" DataSource='<%# Criteria.TaskListUsers %>'
						DataTextField="DisplayName" DataValueField="ID" />
				</span>
			</span>
			<span class="row">
				<span class="label">Assigned:</span>
				<span class="input">
					<tm:SafeDropDownList ID="cboTaskAssignedTo" runat="server" DataSource='<%# Criteria.TaskListUsers %>'
						DataTextField="DisplayName" DataValueField="ID" />
				</span>
			</span>
		</td>
		<td width="50%" />
		<td class="criteriaPanel">

			<span class="row" runat="server" visible="<%# ShowHoursWorked && ( !IsAdd.HasValue || !IsAdd.Value ) %>">
				<span class="label">Total hours:</span>
				<span class="input">
					<asp:Literal ID="Literal1" runat="server" Text='<%# string.Format( "{0:0.0}", TotalHoursWorked ) %>' visible="<%# TotalHoursWorked.HasValue %>"/>
				</span>
			</span>
			<span id="Span3" class="row" runat="server" visible="<%# ShowHoursWorked %>">
				<span class="label">Workload:</span>
				<span class="input">
					<tm:SafeDropDownList ID="workload" runat="server" Enabled="false">
						<asp:ListItem Value="-1" Text="" />
						<asp:ListItem Selected="True" Value="0" Text="Minor" />
						<asp:ListItem Value="1" Text="Major" />
					</tm:SafeDropDownList>
				</span>
			</span>
		</td>
    </tr>
</table>
<hr/>
<table width="100%" cellpadding="0" cellspacing="0">
    <tr height="4px">
        <td colspan="3" />
    </tr>
    <tr>
        <td valign="top" width="70%">
            <div><b>Detail:</b><asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtTaskBody">&nbsp;<b>Required</b></asp:RequiredFieldValidator></div>
            <asp:TextBox ID="txtTaskBody" runat="server" Width="100%" TextMode="MultiLine" Height="250"
                Style="width: 100%; height: 250px;"></asp:TextBox></td>
        <td width="4px">
            &nbsp;</td>
        <td valign="top">
            <div><b>Attachments:</b></div>
            <uc1:AttachmentList ID="attachments" runat="server"></uc1:AttachmentList>
        </td>
    </tr>
    <tr height="4px">
        <td colspan="3" />
    </tr>
    <tr>
        <td colspan="3">
            <table border="0" cellpadding="0" cellspacing="0">
                <tr>
                    <td id="Td1" valign="middle" runat="server" visible='<%# CanCancel %>'>
                        <asp:ImageButton ID="imgCancelTask" runat="server" OnClick="lnkCancelTask_Click" CausesValidation="false"
                            ImageUrl="~/images/cancel.gif" />&nbsp;</td>
                    <td id="Td2" valign="middle" runat="server" visible='<%# CanCancel %>'>
                        <asp:LinkButton ID="lnkCancelTask" runat="server" OnClick="lnkCancelTask_Click" Text="Cancel" CausesValidation="false" /></td>
                    <td id="Td3" runat="server" visible='<%# CanCancel %>'>
                        &nbsp;|&nbsp;</td>
                    <td id="Td4" valign="middle" runat="server" visible='<%# CanDelete %>'>
                        <asp:ImageButton ID="imgDeleteTask" runat="server" OnClick="lnkDeleteTask_Click"
                            ImageUrl="~/images/delete.gif" OnClientClick="javascript:return confirm('Are you sure you want to delete this task?')" />&nbsp;</td>
                    <td id="Td5" valign="middle" runat="Server" visible='<%# CanDelete %>'>
                        <asp:LinkButton ID="lnkDeleteTask" runat="server" OnClick="lnkDeleteTask_Click" Text="Delete"
                            OnClientClick="javascript:return confirm('Are you sure you want to delete this task?')" /></td>
                    <td id="Td6" runat="server" visible='<%# CanDelete %>'>
                        &nbsp;|&nbsp;</td>
                    <td valign="middle">
                        <asp:ImageButton ID="imgSaveTask" runat="server" OnClick="lnkSaveTask_Click" ImageUrl="~/images/save.gif"
                            OnClientClick="<%# ConfirmStatusScript %>" />&nbsp;</td>
                    <td valign="middle">
                        <asp:LinkButton ID="lnkSaveTask" runat="server" OnClick="lnkSaveTask_Click" Text="Save"
                            OnClientClick="<%# ConfirmStatusScript %>" /></td>
                    <td id="Td7">
                        &nbsp;|&nbsp;</td>
                    <td align="left" valign="middle">
                        <asp:CheckBox runat="server" ID="chkExcludeBody" Text="Exclude detail in notification" />
                    </td>
                    <td id="Td8" align="center">
                        &nbsp;|&nbsp;</td>
                    <td align="left" valign="middle">
						<asp:CheckBox runat="server" ID="chkSendAltEmail" Enabled="false" Text="Send to ACS" />
                    </td>
                </tr>
            </table>
        </td>
    </tr>
</table>
<!--     EnableCaching="true" CacheDuration="Infinite" CacheKeyDependency="editCriteria" -->
<asp:ObjectDataSource ID="criteriaData" runat="server" TypeName="BenefitTechnologyResources.GeneralTaskList.CriteriaData" SelectMethod="GetTaskEditCriteria"
    OnSelecting="criteriaData_Selecting">
    <SelectParameters>
        <asp:SessionParameter Name="userToken" SessionField="UserToken" />
        <asp:Parameter Name="taskListID" Type="Int64" />
        <asp:Parameter Name="taskID" Type="Int64" />
        <asp:Parameter Name="isAdd" Type="boolean" />
    </SelectParameters>
</asp:ObjectDataSource>
