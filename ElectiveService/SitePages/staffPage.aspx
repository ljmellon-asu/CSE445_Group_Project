<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="staffPage.aspx.cs" Inherits="ElectiveService.SitePages.staffHome" %>

<%@ Register src="../UserControl/logOut.ascx" tagname="logOut" tagprefix="uc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 445px;
        }
        .auto-style2 {
            width: 124px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <H3>This is the staff page!&nbsp;&nbsp;&nbsp;&nbsp; <asp:Button ID="defaultButton" runat="server" OnClick="Button1_Click" Text="Return to the Default Page" />
            &nbsp;&nbsp; Total Site Visits: <asp:Label ID ="lblCount" runat="server" />&nbsp;&nbsp;
                <uc1:logOut ID="logOut1" runat="server" />
            </H3>
            <hr />
            <div>
            </div>
            <table style="width:100%;">
                <tr>
                    <td class="auto-style1">Clear total site visit count. This action can not be undone.</td>
                    <td class="auto-style2">&nbsp;</td>
                    <td>Remove a user from the system. This action can not be undone.<br />
                        <br />
                        There is a member in the system named &quot;deleteMe&quot; for testing purposes.<br />
                        There is no user named &quot;DNE&quot;, which can be used as a failure test value. </td>
                </tr>
                <tr>
                    <td class="auto-style1">
                        <asp:Button ID="clearButton" runat="server" OnClick="clearButton_Click" Text="Clear!" />
&nbsp;&nbsp;&nbsp; </td>
                    <td class="auto-style2">&nbsp;</td>
                    <td>Target UserName: 
                        <asp:TextBox ID="remUnameTxt" runat="server"></asp:TextBox>
                        &nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="remUserButton" runat="server" Text="Remove User" OnClick="remUserButton_Click" />
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">&nbsp;</td>
                    <td class="auto-style2">&nbsp;</td>
                    <td>
                        <asp:Label ID="userDelTxt" runat="server" ForeColor="#006600" Visible="False"></asp:Label>
                    </td>
                </tr>
            </table>
            <p>&nbsp;</p>
        </div>
    </form>
</body>
</html>
