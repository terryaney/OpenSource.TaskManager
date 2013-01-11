<%@ Control Language="c#" Inherits="BenefitTechnologyResources.GeneralTaskList.TaskListSummary" Codebehind="TaskListSummary.ascx.cs" AutoEventWireup="True" %>
<%@ Import Namespace="BenefitTechnologyResources.GeneralTaskList.WebService" %>
<asp:GridView ID="summaryGrid" runat="server" AutoGenerateColumns="False"
    CssClass="tasks" OnRowCommand="summaryGrid_RowCommand" DataKeyNames="id" AllowPaging="True">
    <HeaderStyle Wrap="False" CssClass="taskHeader"></HeaderStyle>
    <RowStyle VerticalAlign="Top" />
    <AlternatingRowStyle CssClass="alternatingTask" />
    <PagerStyle CssClass="taskPager" />
    <Columns>
        <asp:TemplateField HeaderText="Task list">
            <ItemStyle CssClass="taskSummary" />
            <ItemTemplate>
                <asp:Label runat="server" Text='<%# Eval( "Name" ) %>' Visible='<%# long.Parse( Eval( "ID" ) as string ) < 0 %>' />
                <asp:LinkButton runat="server" Text='<%# Eval( "Name" ) %>' Visible='<%# long.Parse( Eval( "ID" ) as string ) >= 0 %>'
                    CommandName="OpenTaskList" CommandArgument='<%# Eval( "ID" ) %>' />
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Totals">
            <ItemStyle CssClass="taskSummary" />
            <ItemTemplate>
                <asp:DataList ID="totals" runat="server" DataSource='<%# Eval( "TaskList_Status" ) %>'>
                    <ItemTemplate>
                        <span runat="server" class='<%# "status_" + Eval( "StatusDescription" ).ToString().Replace( " ", "" ) %>'>
                            <%# Eval( "StatusDescription" ) %>:
                            <%# Eval( "Count" ) %>
                        </span>
                    </ItemTemplate>
                </asp:DataList>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Priorities">
            <ItemStyle CssClass="taskSummary" />
            <ItemTemplate>
                <asp:DataList ID="priorities" runat="server" DataSource='<%# Eval( "TaskList_Priority" ) %>'>
                    <ItemTemplate>
                        <span runat="server" class='<%# "priority_" + TaskList.Priority( (int)Eval( "Priority" ) ).Replace( " ", "" ) %>'>
                            <%# TaskList.Priority( (int)Eval( "Priority" ) ) %>:
                            <%# Eval( "Count" ) %>
                        </span>
                    </ItemTemplate>
                </asp:DataList>
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>