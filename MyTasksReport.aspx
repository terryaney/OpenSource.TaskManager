<%@ Page Language="C#" AutoEventWireup="true" Inherits="BenefitTechnologyResources.GeneralTaskList.MyTasksReport" Codebehind="MyTasksReport.aspx.cs" %>

<%@ Register TagPrefix="uc1" TagName="TaskSummary" Src="TaskSummary.ascx" %>
<%@ Import Namespace="BenefitTechnologyResources.GeneralTaskList.WebService" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>My Tasks Report - BTR Task Manager</title>
    <meta name="GENERATOR" content="Microsoft Visual Studio .NET 7.1">
    <meta name="CODE_LANGUAGE" content="C#">
    <meta name="vs_defaultClientScript" content="JavaScript">
    <meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
    <link href="App_Themes/Default/layout.css" type="text/css" rel="stylesheet">
    <style>
			BODY { BACKGROUND: white }
			FORM { BACKGROUND: white }
			.tasks { BORDER-RIGHT: white 0px; BORDER-TOP: white 0px; BORDER-LEFT: white 0px; BORDER-BOTTOM: white 0px }
			.tasks TABLE { BORDER-RIGHT: gainsboro 1px solid; BORDER-TOP: gainsboro 1px solid; BORDER-LEFT: gainsboro 1px solid; BORDER-BOTTOM: gainsboro 1px solid }
			.tasks TABLE TD { PADDING-RIGHT: 4px; PADDING-LEFT: 4px; PADDING-BOTTOM: 4px; PADDING-TOP: 4px }
		</style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Repeater DataSourceID="tasksData" runat="server">
                <SeparatorTemplate>
                    <br />
                    <hr />
                    <br />
                </SeparatorTemplate>
                <ItemTemplate>
                    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td align="right">
                                <asp:Label runat="server" ID="taskListName" class="pageTitle" Text='<%# Eval( "Name" ) %>' /><br />
                                <span class="brace">(</span><b>Status:</b> Open / In Progress <b>Owner:</b> All
                                <b>Assigned:</b>
                                <asp:Label runat="Server" Text="<%# UserName %>" /><span class="brace">)</span><br />
                                or <span class="brace">(</span><b>Owner:</b>
                                <asp:Label runat="Server" Text="<%# UserName %>" />
                                <b>Status:</b> Review<span class="brace">)</span>
                                <br /><br />
                            </td>
                        </tr>
                    </table>
                    <asp:DataList ID="taskGrid" DataSource='<%# Eval( "TaskListNamesTaskListItems" ) %>'
                        runat="server" DataKeyField="ID" CssClass="tasks" RepeatLayout="Flow" EnableViewState="False"
                        OnItemDataBound="taskGrid_ItemDataBound">
                        <HeaderStyle Wrap="False" CssClass="taskHeader"></HeaderStyle>
                        <ItemTemplate>
                            <uc1:TaskSummary ID="taskSummary" runat="server" ShowTaskListName="true" Compact="false" />
                        </ItemTemplate>
                    </asp:DataList>
                    <br />
                </ItemTemplate>
            </asp:Repeater>
            <asp:ObjectDataSource ID="tasksData" runat="server" SelectMethod="GetMyTasksReport"
                TypeName="BenefitTechnologyResources.GeneralTaskList.TasksData">
                <SelectParameters>
                    <asp:SessionParameter Name="userToken" SessionField="UserToken" Type="String" />
                    <asp:QueryStringParameter Name="assignedUserID" QueryStringField="uid" Type="Int64" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </div>
    </form>
</body>
</html>
