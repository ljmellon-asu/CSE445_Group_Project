<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="changePass.aspx.cs" Inherits="ElectiveService.SitePages.changePass" %>

<%@ Register src="../UserControl/changePassword.ascx" tagname="changePassword" tagprefix="uc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <uc1:changePassword ID="changePassword1" runat="server" />
        </div>
    </form>
</body>
</html>
