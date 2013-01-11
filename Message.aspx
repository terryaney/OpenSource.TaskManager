<%@ Page language="c#" Inherits="BronzeMonkey.GeneralTaskList.Message" Codebehind="Message.aspx.cs" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<html>
  <head>
    <title>Message - BTR Task Manager</title>
    <meta name="GENERATOR" Content="Microsoft Visual Studio 7.0">
    <meta name="CODE_LANGUAGE" Content="C#">
    <meta name=vs_defaultClientScript content="JavaScript">
    <meta name=vs_targetSchema content="http://schemas.microsoft.com/intellisense/ie5">
    <link rel=stylesheet href="layout.css" type=text/css>
  </head>
	<body>
		<form method="post" runat="server">
			<table width="100%" border="0" cellpadding="0" cellspacing="0">
				<tr>
					<td id=MenuContent>
						<b>Actions</b><br/>
						<br/>
						<table>
						<tr valign=center>
							<td nowrap align=right><img src="images/email.gif"></td>
							<td nowrap align=left><a href="Mailbox.aspx">Return to My Mailbox</a></td>
						</tr>
						</table>
					</td>
					<td width="4px"/>
					<td id=CenterContent>
						<b>View Message</b>
						<hr/>
						<br/>
						<div id=PanelContent>
							From:<asp:label ID=lblFrom Runat=server></asp:label><br/>
							Subject:<asp:label ID=lblSubject Runat=server></asp:label><br/>
							<hr/>
							<asp:literal id=Literal1 runat="server"></asp:literal>
						</div>
					</td>
				</tr>
			</table>
		</form>
	</body>
</html>
