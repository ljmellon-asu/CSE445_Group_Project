<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="enroll.aspx.cs" Inherits="ElectiveService.enroll" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Enroll</title>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Sign up</h2>
        Username:
        <asp:TextBox ID="txtUser" runat="server"></asp:TextBox>
        Password:
        <asp:TextBox ID="txtPass" runat="server" TextMode="Password"></asp:TextBox>
        <asp:Button ID="btnEnroll" runat="server" Text="Sign up" OnClick="btnEnroll_Click" />
        <asp:Label ID="lblEnroll" runat="server"></asp:Label>

        <h2>Change password</h2>
        Username:
        <asp:TextBox ID="txtUser2" runat="server"></asp:TextBox>
        Old password:
        <asp:TextBox ID="txtOld" runat="server" TextMode="Password"></asp:TextBox>
        New password:
        <asp:TextBox ID="txtNew" runat="server" TextMode="Password"></asp:TextBox>
        <asp:Button ID="btnChange" runat="server" Text="Change" OnClick="btnChange_Click" />
        <asp:Label ID="lblChange" runat="server"></asp:Label>
    </form>
</body>
</html>
