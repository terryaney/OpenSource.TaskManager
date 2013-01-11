<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" Inherits="BenefitTechnologyResources.GeneralTaskList.LoginPage" Title="Login - BTR Task Manager" Theme="Default" Codebehind="Login.aspx.cs" %>
<asp:Content ID="leftContent" ContentPlaceHolderID="left" runat="server">
    Benefit Technology Resources, Inc:<br/>
    <p class="LabelFont">Task Manager</p>
</asp:Content>
<asp:Content ID="mainContent" ContentPlaceHolderID="main" Runat="Server">
    You must first log in to access your Task Lists
    <hr/>
    <br/>
    <table width="100%">
        <tr>
            <td align="center">
                <asp:Login ID="login" runat="server" OnAuthenticate="login_Authenticate" TitleText="" BackColor="#EFF3FB" BorderColor="#B5C7DE" BorderPadding="4" BorderStyle="Solid" BorderWidth="1px" Font-Names="Verdana" Font-Size="0.8em" ForeColor="#333333">
                    <TitleTextStyle BackColor="#507CD1" Font-Bold="True" Font-Size="0.9em" ForeColor="White" />
                    <InstructionTextStyle Font-Italic="True" ForeColor="Black" />
                    <TextBoxStyle Font-Size="0.8em" />
                    <LoginButtonStyle BackColor="White" BorderColor="#507CD1" BorderStyle="Solid" BorderWidth="1px"
                        Font-Names="Verdana" Font-Size="0.8em" ForeColor="#284E98" />
                </asp:Login>
            </td>
        </tr>
    </table>
</asp:Content>