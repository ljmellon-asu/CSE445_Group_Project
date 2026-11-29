<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="changePassword.ascx.cs" Inherits="ElectiveService.UserControl.WebUserControl4" %>
<style type="text/css">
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
    Change Password Below if needed.&nbsp;
    <asp:Button ID="memPageNav" runat="server" OnClick="memPageNav_Click" Text="Return to the Member Page" />
</p>

<table style="width: 100%;">
    <tr>
        <td class="auto-style2">Old Password</td>
        <td class="auto-style3">
            <asp:TextBox ID="oldpwordTxt" runat="server" ValidationGroup="changePassVal"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="oldpwordTxt" ErrorMessage="Old Password is a required field" ForeColor="#FF0066" ValidationGroup="changePassVal"></asp:RequiredFieldValidator>
            .</td>
        <td class="auto-style3"></td>
    </tr>
    <tr>
        <td class="auto-style2">New Password</td>
        <td class="auto-style3">
            <asp:TextBox ID="newpwordTxt" runat="server" ValidationGroup="changePassVal"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="newpwordTxt" ErrorMessage="New Password is a required field" ForeColor="#FF0066" ValidationGroup="changePassVal"></asp:RequiredFieldValidator>
            </td>
        <td class="auto-style3">&nbsp;</td>
    </tr>
    <tr>
        <td class="auto-style4">
            &nbsp;</td>
        <td class="auto-style5">
            <asp:Button ID="changePassButton" runat="server" Text="Change Password" ValidationGroup="changePassVal" OnClick="changePassButton_Click" />
            &nbsp;&nbsp;
            <asp:Label ID="ErrorLabel" runat="server" Visible="False" ForeColor="Red"></asp:Label>
        </td>
        <td class="auto-style5"></td>
    </tr>
</table>

