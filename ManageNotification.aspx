<%@ Page language="c#" Inherits="BenefitTechnologyResources.GeneralTaskList.ManageNotification" Codebehind="ManageNotification.aspx.cs" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<html>
	<head>
		<title>Manage Notification - BTR Task Manager</title>
		<meta content="Microsoft Visual Studio 7.0" name="GENERATOR">
		<meta content="C#" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
		<link href="layout.css" type="text/css" rel="stylesheet">
	</head>
	<body>
		<form method="post" runat="server">
			<table width="100%" border="0" cellpadding="0" cellspacing="0">
				<tr>
					<td id="MenuContent"><b>Task Lists</b>
						<br/>
						<br/>
						<table>
							<tr>
								<td vAlign="center" noWrap align="right"><img alt="Return to Task List" src="images/task.gif"></td>
								<td vAlign="center" noWrap align="left"><a href="Default.aspx">Return to Task List 
										View</a></td>
							</tr>
						</table>
					</td>
					<td width="4px"/>
					<td id="CenterContent"><b>Configure Task Notification</b>
						<hr/>
						<br/>
						Notification Email Html:<br/>
						<asp:textbox id="txtEmail" TextMode="MultiLine" Runat="server" height="300px" width="100%"></asp:textbox><br/>
						<br/>
						Note: Include the key [Notification Text Block] to signify where the 
						notification text should go.
						<br/>
						<br/>
						<hr/>
						<table>
							<tr>
								<td width="100%"></td>
								<td vAlign="center" align="right"><asp:imagebutton id="imgSave" Runat="server" ImageUrl="~/images/save.gif"></asp:imagebutton></td>
								<td vAlign="center" noWrap align="left">
									<asp:linkbutton ID="lnkSave" Runat="server" onclick="lnkSave_Click">Save</asp:linkbutton></td>
							</tr>
						</table>
					</td>
				</tr>
			</table>
		</form>
	</body>
</html>
