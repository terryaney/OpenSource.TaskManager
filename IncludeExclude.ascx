<%@ Control Language="c#" Inherits="BenefitTechnologyResources.GeneralTaskList.IncludeExclude" Codebehind="IncludeExclude.ascx.cs" %>
<table border="0">
	<tr>
		<td valign="top">
			<div>Exclude</div>
			<asp:ListBox id="excludeList" runat="server" CssClass="excludeList" Width="300px" Height="100px"
			 DataSource="<%# ExcludeData %>" SelectionMode="Multiple"
			 DataValueField="<%# ValueField %>" DataTextField="<%# TextField %>"/>
		</td>
		<td valign="middle" align="center">
			<div><asp:Button ID="excludeButton" Runat="server" Text="<<" onclick="excludeButton_Click" /></div>
			<br/>
			<div><asp:Button ID="includeButton" Runat="server" Text=">>" onclick="includeButton_Click" /></div>
		</td>
		<td valign="top">
			<div>Include</div>
			<asp:ListBox id="includeList" runat="server" CssClass="includeList" Width="300px" Height="100px"
			 DataSource="<%# IncludeData %>" SelectionMode="Multiple" BorderStyle="None" BorderWidth="0"
			 DataValueField="<%# ValueField %>" DataTextField="<%# TextField %>"/>
		</td>
	</tr>
</table>
