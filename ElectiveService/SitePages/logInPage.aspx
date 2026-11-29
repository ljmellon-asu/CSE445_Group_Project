<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="logInPage.aspx.cs" Inherits="ElectiveService.SitePages.logInPage" %>

<%@ Register src="../UserControl/Login.ascx" tagname="Login" tagprefix="uc1" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">

    .auto-style2 {
        width: 202px;
        height: 34px;
    }
    .auto-style3 {
        height: 34px;
    }
    .auto-style1 {
        width: 202px;
    }
    .auto-style4 {
        width: 202px;
        height: 38px;
    }
    .auto-style5 {
        height: 38px;
    }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <br />
        <asp:Button ID="defaultButton" runat="server" OnClick="defaultButton_Click" Text="Go Back To Default Page" />
        <uc1:Login ID="Login1" runat="server" />
        </form>

</body>
</html>
