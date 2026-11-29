<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LoginSignUpPage.aspx.cs" Inherits="ElectiveService.Login" %>

<%@ Register Src="../UserControl/Login.ascx" TagName="Login" TagPrefix="uc1" %>
<%@ Register Src="../UserControl/SignUp.ascx" TagName="SignUp" TagPrefix="uc2" %>

<%@ Register src="../UserControl/changePassword.ascx" tagname="changePassword" tagprefix="uc3" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <br />
        <br />
        <asp:Button ID="defaultButton" runat="server" OnClick="defaultButton_Click" Text="Return to the Default Page" />
        <uc1:Login ID="Login1" runat="server" />
        <uc2:SignUp ID="SignUp1" runat="server" />
    </form>
</body>
</html>
