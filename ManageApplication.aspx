<%@ Page Language="c#" Inherits="BenefitTechnologyResources.GeneralTaskList.ManageApplication" MasterPageFile="~/Administration.master" Theme="Default" Codebehind="ManageApplication.aspx.cs" %>

<asp:Content ID="headingContent" ContentPlaceHolderID="heading" runat="Server">
    <table>
        <tr>
            <td>
                <img alt="Manage Application" src="images\security.gif">
            </td>
            <td class="LabelFont" nowrap>
                <asp:Label ID="lblUserPropertiesName" runat="server">Manage Application</asp:Label></td>
        </tr>
    </table>
</asp:Content>
<asp:Content ID="contextContent" ContentPlaceHolderID="context" runat="server"></asp:Content>
<asp:Content ID="pageHelpContent" ContentPlaceHolderID="pageHelp" runat="server">
    Use this page to manage status types and categories.
</asp:Content>
<asp:Content ID="statusContent" ContentPlaceHolderID="status" runat="server"></asp:Content>
<asp:Content ID="actionsContent" ContentPlaceHolderID="actions" runat="server">
    <table border="0">
        <tr valign="middle" id="lnkStatus" runat="server">
            <td nowrap align="right">
                <img src="images/change.gif"></td>
            <td nowrap>
                <asp:LinkButton ID="statusPage" runat="server" OnClick="statusPage_Click">Status types</asp:LinkButton></td>
        </tr>
        <tr valign="middle" id="lnkNewStatus" runat="server">
            <td nowrap align="right">
                <img src="images/change.gif"></td>
            <td nowrap>
                <asp:LinkButton ID="newStatusPage" runat="server" OnClick="newStatusPage_Click">Create a new status type</asp:LinkButton></td>
        </tr>
        <tr valign="middle" id="lnkCategories" runat="server">
            <td nowrap align="right">
                <img src="images/change.gif"></td>
            <td nowrap>
                <asp:LinkButton ID="categoriesPage" runat="server" OnClick="categoriesPage_Click">Categories</asp:LinkButton></td>
        </tr>
        <tr valign="middle" id="lnkNewCategory" runat="server">
            <td nowrap align="right">
                <img src="images/change.gif"></td>
            <td nowrap>
                <asp:LinkButton ID="newCategoryPage" runat="server" OnClick="newCategoryPage_Click">Create a new category</asp:LinkButton></td>
        </tr>
    </table>
</asp:Content>
<asp:Content ID="mainContent" ContentPlaceHolderID="main" runat="Server">
    <asp:MultiView ID="views" runat="server" ActiveViewIndex="0">
        <asp:View ID="status" runat="server">
            <b>Status Types</b>
            <br/>
            <asp:ListBox ID="lstStatusTypes" runat="server" Height="225px" Width="250px"></asp:ListBox><br/>
            <table>
                <tr align="center" valign="middle">
                    <td>
                        <asp:ImageButton ID="imgAddStatus" runat="server" ImageUrl="~/images/task.gif"></asp:ImageButton></td>
                    <td>
                        <asp:LinkButton ID="lnkAddStatus" runat="server" OnClick="lnkAddStatus_Click">New</asp:LinkButton></td>
                    <td>
                        <asp:ImageButton ID="imgEditStatus" runat="server" ImageUrl="~/images/save.gif"></asp:ImageButton></td>
                    <td>
                        <asp:LinkButton ID="lnkEditStatus" runat="server" OnClick="lnkEditStatus_Click">Edit</asp:LinkButton></td>
                    <td>
                        <asp:ImageButton ID="imgDeleteStatus" runat="server" ImageUrl="~/images/delete.gif"></asp:ImageButton></td>
                    <td>
                        <asp:LinkButton ID="lnkDeleteStatus" runat="server" OnClick="lnkDeleteStatus_Click">Delete</asp:LinkButton></td>
                </tr>
            </table>
        </asp:View>
        <asp:View ID="categories" runat="server">
            <b>Categories</b>
            <br/>
            <asp:ListBox ID="lstCategories" runat="server" Height="225px" Width="250px"></asp:ListBox><br/>
            <table id="Table1">
                <tr align="center" valign="middle">
                    <td>
                        <asp:ImageButton ID="imgAddCategory" runat="server" ImageUrl="~/images/task.gif"></asp:ImageButton></td>
                    <td>
                        <asp:LinkButton ID="lnkAddCategory" runat="server" OnClick="lnkAddCategory_Click">New</asp:LinkButton></td>
                    <td>
                        <asp:ImageButton ID="imgEditCategory" runat="server" ImageUrl="~/images/save.gif"></asp:ImageButton></td>
                    <td>
                        <asp:LinkButton ID="lnkEditCategory" runat="server" OnClick="lnkEditCategory_Click">Edit</asp:LinkButton></td>
                    <td>
                        <asp:ImageButton ID="imgDeleteCategory" runat="server" ImageUrl="~/images/delete.gif">
                        </asp:ImageButton></td>
                    <td>
                        <asp:LinkButton ID="lnkDeleteCategory" runat="server" OnClick="lnkDeleteCategory_Click">Delete</asp:LinkButton></td>
                </tr>
            </table>
        </asp:View>
        <asp:View ID="newStatus" runat="server">
            <strong>
                <asp:Label ID="lblStatusHeader" runat="server">Create a New Status Type</asp:Label></strong><br/>
            <br/>
            Description:<br/>
            <asp:TextBox ID="txtStatusDescription" Width="420px" runat="server"></asp:TextBox><br/>
            <asp:RequiredFieldValidator ID="StatusDescriptionValidator" runat="server" ErrorMessage="You must enter a Description"
                ControlToValidate="txtStatusDescription" EnableClientScript="False"></asp:RequiredFieldValidator><br/>
            Font Flags:<br/>
            <asp:TextBox ID="txtStatusFontFlags" Width="420px" runat="server"></asp:TextBox><br/>
            <table>
                <tr align="center" valign="middle">
                    <td>
                        <asp:ImageButton ID="imgAddStatusSave" runat="server" ImageUrl="~/images/save.gif"></asp:ImageButton></td>
                    <td>
                        <asp:LinkButton ID="lnkAddStatusSave" runat="server" OnClick="lnkAddStatusSave_Click">Save</asp:LinkButton></td>
                    <td>
                        <asp:ImageButton ID="imgAddStatusCancel" runat="server" ImageUrl="~/images/cancel.gif">
                        </asp:ImageButton></td>
                    <td>
                        <asp:LinkButton ID="lnkAddStatusCancel" runat="server" OnClick="lnkAddStatusCancel_Click">Cancel</asp:LinkButton></td>
                </tr>
            </table>
        </asp:View>
        <asp:View ID="newCategory" runat="server">
            <strong>
                <asp:Label ID="lblCategoryHeader" runat="server">Create a New Category</asp:Label></strong><br/>
            <br/>
            Category Name:<br/>
            <asp:TextBox ID="txtCategoryName" Width="420px" runat="server"></asp:TextBox><br/>
            <asp:RequiredFieldValidator ID="CategoryNameValidator" runat="server" ErrorMessage="You must enter a Category Name"
                ControlToValidate="txtCategoryName" EnableClientScript="False"></asp:RequiredFieldValidator><br/>
            Icon Url:<br/>
            <asp:TextBox ID="txtIconUrl" runat="server" Width="420px"></asp:TextBox>
            <p></p>
            <table>
                <tr align="center" valign="middle">
                    <td>
                        <asp:ImageButton ID="imgAddCategorySave" runat="server" ImageUrl="~/images/save.gif"></asp:ImageButton></td>
                    <td>
                        <asp:LinkButton ID="lnkAddCategorySave" runat="server" OnClick="lnkAddCategorySave_Click">Save</asp:LinkButton></td>
                    <td>
                        <asp:ImageButton ID="imgAddCategoryCancel" runat="server" ImageUrl="~/images/cancel.gif">
                        </asp:ImageButton></td>
                    <td>
                        <asp:LinkButton ID="lnkAddCategoryCancel" runat="server" OnClick="lnkAddCategoryCancel_Click">Cancel</asp:LinkButton></td>
                </tr>
            </table>
        </asp:View>
    </asp:MultiView>
</asp:Content>