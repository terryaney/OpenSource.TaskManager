<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="BenefitTechnologyResources.GeneralTaskList.PendingNotifications" Codebehind="PendingNotifications.ascx.cs" %>
<br />
<div>
    <b>Pending Notifications</b><br />
</div>
<br />
<div>
    <asp:Repeater ID="notifications" runat="server" DataSourceID="notificationData">
		<ItemTemplate>
			<div class="pendingList">
				<asp:Label runat="server" Text='<%# Eval( "Name" ) %>' CssClass="name" />
				<asp:GridView ID="items" runat="server" DataSource='<%# Eval( "TaskListNames_TaskListNotifyPending" ) %>' DataKeyNames="ID"
					AutoGenerateColumns="false" BorderWidth="0" ShowHeader="false" CellPadding="0" CellSpacing="0" Width="100%" CssClass="items">
					<Columns>
						<asp:TemplateField>
							<ItemStyle CssClass="item" />
							<ItemTemplate>
								<asp:CheckBox ID="checked" runat="Server" Checked='<%# Bind( "Selected" ) %>' />
								<asp:Label runat="server" Text='<%# Eval( "NotifySubject" ) %>' Visible='<%# DBNull.Value.Equals( Eval( "Subject" ) ) %>' />
								<asp:HyperLink runat="server" Text='<%# Eval( "Subject" ) %>' Visible='<%# !DBNull.Value.Equals( Eval( "Subject" ) ) %>'
									NavigateUrl='<%# string.Format( "~/Default.aspx?tl={0}&tid={1}", Eval( "TaskListID" ), Eval( "TaskID" ) ) %>'/>
							</ItemTemplate>
						</asp:TemplateField>
					</Columns>
				</asp:GridView>
			</div>
        </ItemTemplate>
    </asp:Repeater>
    <div style='display:<%= ( notifications.Items.Count > 0 ? "none;" : "block;" ) %>'>
		(None)
    </div>
    <div style='display:<%= ( notifications.Items.Count > 0 ? "block;" : "none;" ) %>'>
		<asp:Button ID="send" runat="server" Text="Send" OnClick="send_Click" />
		<asp:Button ID="delete" runat="server" Text="Delete" OnClick="delete_Click"
			OnClientClick="javascript:return confirm('Are you sure you want to delete these notifications?')" />
    </div>
<%--
    <asp:Button runat="server" OnClick="test_Click" Text="Test selected" />
    <asp:GridView runat="server" ID="testSelect" AutoGenerateColumns="false" BorderWidth="0" ShowHeader="false">
        <Columns>
            <asp:BoundField DataField="ID" />
            <asp:BoundField DataField="Subject" />
        </Columns>
    </asp:GridView> --%>
</div>
<asp:ObjectDataSource ID="notificationData" runat="server" SelectMethod="GetPendingNotifications"
    TypeName="BenefitTechnologyResources.GeneralTaskList.NotificationsData">
    <SelectParameters>
        <asp:SessionParameter Name="userToken" SessionField="UserToken" Type="String" />
        <asp:Parameter Name="taskListID" Type="Int64" />
        <asp:Parameter Name="taskID" Type="Int64" />
    </SelectParameters>
</asp:ObjectDataSource>
