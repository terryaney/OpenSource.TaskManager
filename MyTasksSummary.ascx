<%@ Control Language="c#" Inherits="BenefitTechnologyResources.GeneralTaskList.MyTasksSummary" Codebehind="MyTasksSummary.ascx.cs" AutoEventWireup="True" %>
<%@ Register Src="TaskFilter.ascx" TagName="TaskFilter" TagPrefix="uc1" %>
<%@ Import Namespace="BenefitTechnologyResources.GeneralTaskList.WebService" %>
<style>
	.siteLinkCell { width: 10%; }
	a.siteLink, a.siteLink:hover, a.siteLink:visited { color: Gray; white-space: nowrap; }
</style>
<asp:GridView ID="summaryGrid" runat="server" AutoGenerateColumns="False"
    CssClass="tasks" OnRowCommand="summaryGrid_RowCommand" DataKeyNames="id" AllowPaging="True" OnPreRender="summaryGrid_PreRender">
    <HeaderStyle Wrap="False" CssClass="taskHeader"></HeaderStyle>
    <RowStyle VerticalAlign="Top" />
    <AlternatingRowStyle CssClass="alternatingTask" />
    <PagerStyle CssClass="taskPager" />
    <Columns>
        <asp:TemplateField HeaderText="Task list">
            <ItemStyle CssClass="taskSummary" />
            <ItemTemplate>
                <asp:Label ID="Label1" runat="server" Text='<%# Eval( "Name" ) %>' Visible='<%# long.Parse( Eval( "ID" ) as string ) < 0 %>' />
                <asp:LinkButton runat="server" Text='<%# Eval( "Name" ) %>' Visible='<%# long.Parse( Eval( "ID" ) as string ) >= 0 %>'
                    CommandName="Select" CommandArgument='<%# Eval( "ID" ) %>' />
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Status">
            <ItemStyle CssClass="taskSummary" />
            <ItemTemplate>
                <asp:DataList ID="status" runat="server" DataSource='<%# Eval( "TaskList_Status" ) %>' OnItemCommand="status_ItemCommand">
                    <ItemTemplate>
						<asp:LinkButton runat="server" CommandName='<%# Eval( "TaskListID" ) %>' CommandArgument='<%# Eval( "StatusValue" ) %>'
							Visible='<%# long.Parse( Eval( "TaskListID" ) as string ) >= 0 %>'>
	                        <span runat="server" class='<%# "status_" + Eval( "StatusDescription" ).ToString().Replace( " ", "" ) %>'>
								<%# Eval( "StatusDescription" ) %>:
								<asp:Label Text='<%# Eval( "Count" ) %>' runat="server" />
							</span>
                        </asp:LinkButton>
                        <span runat="server" class='<%# "status_" + Eval( "StatusDescription" ).ToString().Replace( " ", "" ) %>'
							Visible='<%# long.Parse( Eval( "TaskListID" ) as string ) < 0 %>'>
							<%# Eval( "StatusDescription" ) %>:
							<asp:Label ID="Label2" Text='<%# Eval( "Count" ) %>' runat="server" />
						</span>
                    </ItemTemplate>
                </asp:DataList>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Workload">
            <ItemStyle CssClass="taskSummary" />
            <ItemTemplate>
                <asp:DataList ID="workload" runat="server" DataSource='<%# Eval( "TaskList_Workload" ) %>'>
                    <ItemTemplate>
                        <span runat="server" class='<%# "workload_" + TaskList.Workload( (int)Eval( "Workload" ) ).Replace( " ", "" ) %>'>
                            <%# TaskList.Workload( (int)Eval( "Workload" ) ) %>:
                            <asp:Label Text='<%# Eval( "Count" ) %>' runat="server" />
                        </span>
                    </ItemTemplate>
                </asp:DataList>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Priority">
            <ItemStyle CssClass="taskSummary" />
            <ItemTemplate>
                <asp:DataList ID="priority" runat="server" DataSource='<%# Eval( "TaskList_Priority" ) %>'>
                    <ItemTemplate>
                        <span runat="server" class='<%# "priority_" + TaskList.Priority( (int)Eval( "Priority" ) ).Replace( " ", "" ) %>'>
                            <%# TaskList.Priority( (int)Eval( "Priority" ) ) %>:
                            <asp:Label Text='<%# Eval( "Count" ) %>' runat="server" />
                         </span>
                    </ItemTemplate>
                </asp:DataList>
            </ItemTemplate>
        </asp:TemplateField>
		<asp:TemplateField HeaderText="Sites">
			<ItemStyle CssClass="taskSummary siteLinkCell" />
			<ItemTemplate>
				<asp:ListView runat="server" DataSource='<%# DataBinder.Eval( Container.DataItem, "TaskList_Sites" ) %>'>
					<ItemTemplate><div><a id="A1" runat="server" class="siteLink" href='<%# "https://" + Eval( "Url" ) %>' target="_blank"><%# Eval( "Name" ) %></a></div></ItemTemplate>
				</asp:ListView>
			</ItemTemplate>
		</asp:TemplateField>
    </Columns>
</asp:GridView>