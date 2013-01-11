<%@ Control Language="c#" Inherits="BenefitTechnologyResources.GeneralTaskList.Notifications" Codebehind="Notifications.ascx.cs" %>
<br />
<div>
    <b>Notification Recipients</b><br />
</div>
<br />
<div>
    <asp:GridView ID="notificationList" runat="server" DataSourceID="data" DataKeyNames="UserID"
        BorderWidth="0" AutoGenerateColumns="false" ShowHeader="false">
        <Columns>
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:Label ID="Label1" runat="server" Text='<%# UserName( Container.DataItem ) %>'
                        ToolTip='<%# Eval( "NotifyEmail" ) %>' />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <EmptyDataTemplate>
            (None)
        </EmptyDataTemplate>
    </asp:GridView>
</div>
<asp:ObjectDataSource ID="data" runat="server" SelectMethod="GetNotifications" TypeName="BenefitTechnologyResources.GeneralTaskList.NotificationsData">
    <SelectParameters>
        <asp:SessionParameter Name="userToken" SessionField="UserToken" Type="String" />
        <asp:SessionParameter Name="taskListID" SessionField="TaskListID" Type="Int64" />
    </SelectParameters>
</asp:ObjectDataSource>
