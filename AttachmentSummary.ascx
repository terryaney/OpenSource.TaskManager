<%@ Control Language="c#" Inherits="BenefitTechnologyResources.GeneralTaskList.AttachmentSummary" Codebehind="AttachmentSummary.ascx.cs" %>
<asp:DataList ID="list" runat="server" DataSource="<%# Attachments.TaskListItemAttachments.DefaultView %>"
    DataKeyField="ID" Width="99%">
    <ItemStyle CssClass="Attachment" />
    <ItemTemplate>
        <span class="right">
			<asp:Label ID="Label1" runat="server" Text='<%# Size( Container ) %>' CssClass="size"/>
        </span>
        <asp:Label ID="Label2" runat="server" Text='<%# Time( Container ) %>' CssClass="time" />
        <asp:LinkButton runat="server" CommandName="Download" CausesValidation="false"
            ToolTip='<%# "Click to download " + Eval( "Name" ).ToString() %>'>
			<asp:Literal runat="server" Text='<%# Eval( "Name" ) %>'/>
        </asp:LinkButton>
    </ItemTemplate>
</asp:DataList>