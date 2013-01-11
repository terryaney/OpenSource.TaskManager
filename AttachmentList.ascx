<%@ Control Language="c#" Inherits="BenefitTechnologyResources.GeneralTaskList.AttachmentList" Codebehind="AttachmentList.ascx.cs" %>
<div>
    <asp:DataList ID="list" runat="server" DataSource="<%# Attachments.TaskListItemAttachments.DefaultView %>"
        DataKeyField="ID" Width="100%">
        <ItemStyle CssClass="Attachment" />
        <ItemTemplate>
            <span class="right">
				<asp:Label ID="Label1" runat="server" Text='<%# Size( Container ) %>' CssClass="size"/><br />
                <asp:ImageButton ID="ImageButton1" runat="server" CommandName="Delete" ImageUrl="~/images/delete.gif"
                    ToolTip='<%# "Click to delete " + Eval( "Name" ).ToString() %>' />
            </span>
			<asp:Label ID="Label2" runat="server" Text='<%# Time( Container ) %>' CssClass="time"/><br />
            <asp:LinkButton runat="server" CommandName="Download" CausesValidation="false"
                ToolTip='<%# "Click to download " + Eval( "Name" ).ToString() %>'>
				<asp:Literal runat="server" Text='<%# Eval( "Name" ) %>'/>
            </asp:LinkButton>
        </ItemTemplate>
    </asp:DataList></div>
<br/>
<div style="text-align: center;">
    <input id="file" type="file" name="File1" runat="server" title="Please select file to attach"
        size="10"></div>
<br />
<div align="center">
    <asp:LinkButton ID="addAttachment" runat="server" Text="Add attachment" OnClick="addAttachment_Click" /></div>
<!-- Attachment data -->
<%--<asp:ObjectDataSource ID="attachmentData" runat="Server" TypeName="BenefitTechnologyResources.GeneralTaskList.AttachmentsData" SelectMethod="GetAttachments"
    UpdateMethod="UpdateAttachments" OnSelecting="attachmentData_Selecting" />--%>