<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SignUp.ascx.cs" Inherits="ElectiveService.UserControl.WebUserControl2" %>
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
        height: 38px;
    }
    .auto-style5 {
        height: 38px;
    }
</style>

<p>
    First time user? Sign up below.</p>

<table style="width: 100%;">
    <tr>
        <td class="auto-style2">UserName</td>
        <td class="auto-style3">
            <asp:TextBox ID="unameTxt" runat="server" OnTextChanged="unameTxt_TextChanged" ValidationGroup="loginVal"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="unameTxt" ErrorMessage="UserName is a required field." ForeColor="#FF0066" ValidationGroup="signUpVal"></asp:RequiredFieldValidator>
        </td>
        <td class="auto-style3"></td>
    </tr>
    <tr>
        <td class="auto-style1">Password</td>
        <td>
            <asp:TextBox ID="pwordTxt" runat="server" ValidationGroup="loginVal"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="pwordTxt" ErrorMessage="Password is a required field" ForeColor="#FF0066" ValidationGroup="signUpVal"></asp:RequiredFieldValidator>
            .</td>
        <td>&nbsp;</td>
    </tr>
    <tr>
        <td class="auto-style4">
        <uc2:Captcha ID="Captcha1" runat="server" ValidateRequestMode="Enabled" />
        </td>
        <td class="auto-style5">
            <asp:Button ID="signUpButton" runat="server" Text="Sign Up" ValidationGroup="signUpVal" OnClick="signUpButton_Click" />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Label ID="invUserErrorLabel" runat="server" Text="    Username unavailable. Please select A different Username." Visible="False" ForeColor="Red"></asp:Label>
        </td>
        <td class="auto-style5"></td>
    </tr>
</table>

