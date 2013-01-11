<%@ Page Language="C#" MasterPageFile="~/LoggedIn.master" AutoEventWireup="true"
	Theme="Default" Inherits="BenefitTechnologyResources.GeneralTaskList.AdminReport" Codebehind="AdminReport.aspx.cs" %>
<%@ MasterType VirtualPath="~/LoggedIn.Master" %>

<%@ Register Src="TaskReport.ascx" TagName="TaskReport" TagPrefix="uc1" %>

<asp:Content ID="actionsContent" ContentPlaceHolderID="actions" runat="Server">
</asp:Content>
<asp:Content ID="mainContent" ContentPlaceHolderID="main" runat="Server">
	<uc1:TaskReport ID="report" runat="server" OnCriteriaChanged="report_CriteriaChanged" />
</asp:Content>