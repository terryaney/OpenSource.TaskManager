<%@ Page Language="c#" Inherits="BenefitTechnologyResources.GeneralTaskList.Report" Codebehind="Report.aspx.cs" %>

<%@ Register TagPrefix="uc1" TagName="TaskSummary" Src="TaskSummary.ascx" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<html>
<head runat="server">
    <title>Report - BTR Task Manager</title>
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
    <form id="Form1" method="post" runat="server">
        <asp:DataList ID="taskGrid" DataSourceID="taskData" runat="server" DataKeyField="ID"
            CssClass="tasks" RepeatLayout="Flow" EnableViewState="False" OnItemDataBound="taskGrid_ItemDataBound">
            <HeaderStyle Wrap="False" CssClass="taskHeader"></HeaderStyle>
            <ItemTemplate>
                <uc1:TaskSummary ID="taskSummary" runat="server" ShowTaskListName="true" Compact="false" />
            </ItemTemplate>
        </asp:DataList>
        <asp:ObjectDataSource ID="taskData" runat="server" SelectMethod="GetTasks" TypeName="BenefitTechnologyResources.GeneralTaskList.TasksData"
            OnSelecting="taskData_Selecting">
            <SelectParameters>
                <asp:SessionParameter Name="userToken" SessionField="UserToken" Type="String" />
                <asp:QueryStringParameter Name="taskID" QueryStringField="tid" Type="Int64" />
                <asp:SessionParameter Name="taskListID" SessionField="TaskListID" Type="Int64" />
                <asp:SessionParameter Name="assignedUserID" SessionField="AssignedFilter" Type="Int64" />
                <asp:SessionParameter Name="status" SessionField="StatusFilter" Type="Int64" />
                <asp:SessionParameter Name="category" SessionField="CategoryFilter" Type="Int64" />
                <asp:SessionParameter Name="ownerUserID" SessionField="OwnerFilter" Type="Int64" />
                <asp:SessionParameter Name="priority" SessionField="PriorityFilter" Type="Int64" />
				<asp:SessionParameter Name="workload" SessionField="WorkloadFilter" Type="Int64" />
				<asp:SessionParameter Name="lastModified" SessionField="LastModifiedFilter" Type="DateTime" />
            </SelectParameters>
        </asp:ObjectDataSource>
    </form>
</body>
</html>