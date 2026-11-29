<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Login.ascx.cs" Inherits="ElectiveService.UserControl.WebUserControl1" %>
<%@ Register src="CaptchaControl.ascx" tagname="Captcha" tagprefix="uc2" %>
<style type="text/css">
    .auto-style1 {
        width: 202px;
    }
    .auto-style2 {
        width: 202px;
        height: 34px;
    }
    .auto-style3 {
        height: 34px;
    }
    .auto-style4 {
        width: 202px;
        height: 33px;
    }
    .auto-style5 {
        height: 33px;
    }
</style>

<p>
    Returning user? Login below.</p>

<table style="width: 100%;">
    <tr>
        <td class="auto-style2">UserName</td>
        <td class="auto-style3">
            <asp:TextBox ID="unameTxt" runat="server" OnTextChanged="unameTxt_TextChanged" ValidationGroup="loginVal" AutoPostBack="true" ></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="unameTxt" ErrorMessage="UserName is a required field." ForeColor="#FF0066" ValidationGroup="loginVal"></asp:RequiredFieldValidator>
        </td>
        <td class="auto-style3">
            </td>
        <td class="auto-style3"></td>
    </tr>
    <tr>
        <td class="auto-style1">Password</td>
        <td>
            <asp:TextBox ID="pwordTxt" runat="server" ValidationGroup="loginVal" OnTextChanged="pwordTxt_TextChanged" AutoPostBack="true"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="pwordTxt" ErrorMessage="Password is a required field" ForeColor="#FF0066" ValidationGroup="loginVal"></asp:RequiredFieldValidator>
            .</td>
        <td>
            &nbsp;</td>
        <td>&nbsp;</td>
    </tr>
    <tr>
        <td class="auto-style4">
        <uc2:Captcha ID="Captcha1" runat="server" ValidateRequestMode="Enabled" />
        </td>
        <td class="auto-style5">
            <asp:Button ID="loginButton" runat="server" Text="Login" ValidationGroup="loginVal" OnClick="loginButton_Click" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Label ID="loginErrorLabel" runat="server" Text="Invalid Login. Please Try Again." Visible="False" ForeColor="Red"></asp:Label>
        </td>
        <td class="auto-style5">
        </td>
        <td class="auto-style5"></td>
    </tr>
</table>

