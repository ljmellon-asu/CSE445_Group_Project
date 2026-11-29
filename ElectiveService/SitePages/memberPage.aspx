<%@ Page Language="C#" AutoEventWireup="true"  Async="true" CodeBehind="memberPage.aspx.cs" Inherits="ElectiveService.SitePages.memberPage" %>

<%@ Register Src="~/UserControl/MoviePreferences.ascx" TagPrefix="uc" TagName="MoviePreferences" %>


<%@ Register src="../UserControl/logOut.ascx" tagname="logOut" tagprefix="uc1" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h3>This is the member page !
                <asp:Button ID="defaultButton" runat="server" OnClick="defaultButton_Click" Text="Return to the Default Page" />
            &nbsp;&nbsp;
                <asp:Button ID="changePwordNav" runat="server" OnClick="changePwordNav_Click" Text="Change Password" />
&nbsp;
                <uc1:logOut ID="logOut1" runat="server" />
&nbsp;
            </h3>
            <hr />
            <div>
                The function of the member page is a movie logging service. The service calls the OMDB API to get movie information and allows the user to log their favorite movies with a customizable rating system. The Director is found using a web downloading service and the top 10 stemmed words from the description are found using a stemming service. Movies are stored in a per user in xml files and can be viewed in a list format. The user can also clear their log if they wish to do so. 
                Users can also set their movie preference via a cookie and click read cookie to display their name, prefrence and date it was saved. <hr />
        </div>

            
            <hr />

            <uc:MoviePreferences ID="MoviePreferences1" runat="server" />

            <hr />
        <p>
    Movie Title:<asp:TextBox ID="TitleTbox" runat="server"></asp:TextBox>
    Release Year:
    <asp:TextBox ID="YearTbox" runat="server"></asp:TextBox>&nbsp;User Rating:
    <asp:TextBox ID="RatingTbox" runat="server"></asp:TextBox>&nbsp;<asp:Button ID="logButton" runat="server" OnClick="logButton_Click" Text="Log Movie!" />
</p>
<p>
    &nbsp;</p>
<hr />
<div>
</div>
<asp:Button ID="showLogButton" runat="server" OnClick="showLogButton_Click" Text="Show My Log" />

<asp:Label ID="EmptyLogMessage" runat="server" Text="Your log is empty." Visible="false" />
<asp:Label ID="StatusLabel" runat="server" Text="no current status." Visible="false" />

<asp:Button ID="ClearButton" runat="server" OnClick="ClearButton_Click" Text="Clear Log" />

<asp:Repeater ID="LogRepeater" runat="server">
    <ItemTemplate>
        <div>
            <h3><%#: Eval("Title") %></h3>
            <p>
                Release date: <%#: Eval("ReleaseDate") %><br />
                Runtime: <%#: Eval("Runtime") %><br />
                Director: <%#: Eval("Director") %><br />
                Top 10 Stemmed Words From Description: <%#: Eval("Description") %><br />
                Your rating: <%#: Eval("UserRating") %>
            </p>
            <asp:Image runat="server"
                ImageUrl='<%# Eval("PosterUrl") %>'
                AlternateText='<%# Eval("Title") %>'
                Visible='<%# !String.IsNullOrWhiteSpace(Convert.ToString(Eval("PosterUrl"))) %>'
                Height="200" />
        </div>
    </ItemTemplate>
</asp:Repeater>
    </form>
</body>
</html>
