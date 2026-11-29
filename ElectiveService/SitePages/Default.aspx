<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="ElectiveService.Default" %>

<%@ Register src="../UserControl/logOut.ascx" tagname="logOut" tagprefix="uc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
        .buttons {
            display: flex;
            justify-content: center;
            gap: 12px;
            margin: 16px 0;
        }

        .myTable {
            width: 100%;
            border-collapse: collapse;
        }

        .myTable th,
        .myTable td {
            border: 1px solid black;
            padding: 8px;
        }

        .auto-style1 {
            height: 149px;
        }

    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            
           <h1 style="text-align: center">Welcome to Group 31&#39;s Default page !</h1>
            <p style="text-align: center">This Application is a movie logging service, you enter the name and year the film you wish to log, and your score (not limited to just 1-5, so you have full control) and the application will store your review in a log.&nbsp; The application calls the OMDB API to get some of the movie information while other information is grabbed using a web downloader service and then processed using a stemming service.You can retreive this log or delete it completly.&nbsp; Staff members can reset the website visit counter and remover users from the service by username.</p> 
            <div class ="buttons">
                 <asp:Button ID="MemberButton" runat="server" Text="Members Page" OnClick="MemberButton_Click" />
                 <asp:Button ID="StaffButton" runat="server" Text="Staff Page" OnClick="StaffButton_Click" />
            &nbsp;Total Site Visits: <asp:Label ID="lblCount" runat="server" />
            &nbsp;Currently Logged in User: <asp:Label ID ="lblUser" runat="server" />

            &nbsp;<asp:Label ID="denyLabel" runat="server" ForeColor="Red" Text="&lt;- You do not have aceess to the staff page." Visible="False"></asp:Label>

            &nbsp;&nbsp;&nbsp;

                 <uc1:logOut ID="logOut1" runat="server" />

            </div>
        </div>
    </form>
    <div>
        <table class="myTable">
            <thead>
                <tr>
                    <th colspan="5">Application and Components Summary Table</th>
                </tr>
                
                <tr>
                    <td colspan="5">Deployment URL: <a href="https://webstrarportal.fulton.asu.edu/sites/website31/Page0/Default.aspx"> https://webstrarportal.fulton.asu.edu/sites/website31/Page0/Default.aspx
        </a>
    </td>
</tr>

                <tr>
                    <th colspan="5">Percentage of Overall Contribution : Lauren Mellon: 33% Sushant Vissa: 33% Kyle Kim: 34%</th>
                </tr>
                <tr>
                    <th scope="col">Provider Name</th>
                    <th scope="col">Page and component type</th>
                    <th scope="col" class>Component Description</th>
                    <th scope="col">Resources used and where component is used</th>
                    <th scope="col">TryIt</th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <td>Lauren Mellon</td>
                    <td>default aspx page</td>
                    <td class>The public Default Page that describes the application, links to other pages, and hosts the component summary table.</td>
                    <td>GUI design and C#/ HTML code behind GUI</td>
                    <td><a href="<%= ResolveUrl("~/SitePages/Default.aspx") %>">TryIt</a></td>
                </tr>
                <tr>
                    <td>Lauren Mellon</td>
                    <td>Global.asax</td>
                    <td>Global event handler, handles application startup events, session
                        <br />
                        start events, and application error events. Reroutes user to an error page when an error occurs, and also tracks the total visits to the site which is displayed on the landing page. </td>
                    <td>C# code as script in Global.asax file, Uses XML to store visitor state.</td>
                    <td><a href="<%= ResolveUrl("~/tryItPages/Global_asax_tryit.aspx") %>">TryIt</a></td>
                </tr>
                <tr>
                    <td>Lauren Mellon</td>
                    <td>Rest Service</td>
                    <td class>
                        <p>This service will take user input about what movie they watched, and the users rating and store it in XML format.</p>
                        <p>Parameter Types: String (title) String(year) decimal (Rating)</p>
                        <p>Return Type: Task</p>
                    </td>
                    <td>
                        Uses the <a href="https://www.omdbapi.com/">OMDB api</a>, This component will be used on the member page.
                    </td>
                    <td><a href="<%= ResolveUrl("~/tryItPages/logTryIt.aspx") %>">TryIt</a></td>
                </tr>
                <tr>
                    <td>Lauren Mellon</td>
                    <td>User Control</td>
                    <td class>
                        A login component that can be reused in different pages of the application 
                        - validates that the user entered a username and password.</td>
                    <td>
                        This component will be used on the member and staff page, uses required field validator from the visual studio toolbox.
                    </td>
                    <td><a href="<%= ResolveUrl("~/tryItPages/loginUserControlTryIt.aspx") %>">TryIt</a></td>
                </tr>
                <tr>
                    <td class="auto-style1">Lauren Mellon</td>
                    <td class="auto-style1">Member Page</td>
                    <td class="auto-style1">
                        The page that users are directed to on sucessful login.</td>
                    <td class="auto-style1">
                        GUI design and C#/ HTML code behind GUI.
                    </td>
                    <td class="auto-style1">click member page button</td>
                </tr>
                <tr>
                    <td class="auto-style1">Lauren Mellon</td>
                    <td class="auto-style1">Staff Page</td>
                    <td class="auto-style1">
                        The page that staff members are directed to upon a successful staff login. has 2 main functions, resetting the site visit count and removing users. </td>
                    <td class="auto-style1">
                        GUI design and C#/ HTML code behind GUI</td>
                    <td class="auto-style1">click staff page button</td>
                </tr>
                <tr>
                    <td>Kyle Kim</td>
                    <td>HashLib.dll (class library)</td>
                    <td class>
                        <p>Hashes a password with SHA-256 and checks a typed password against a stored hash.</p>
                        <p>Inputs: password string + a stored hash for the check.</p>
                        <p>Output: a lowercase hex hash string, or true/false for the check.</p>
                    </td>
                    <td>PasswordHasher.Hash(string) and PasswordHasher.Verify(string, string) using System.Security.Cryptography.SHA256. Used on kyleTryIt.aspx, and will be used for member/staff login.</td>
                    <td><a href="<%= ResolveUrl("~/tryItPages/kyleTryIt.aspx#hash") %>">TryIt</a></td>
                </tr>
                <tr>
                    <td>Kyle Kim</td>
                    <td>CaptchaControl.ascx and CaptchaImage.ashx (user control and handler)</td>
                    <td class>
                        <p>Shows a 5-character CAPTCHA image and checks what the user types.</p>
                        <p>Input: the typed text.</p>
                        <p>Output: true/false, shown as Correct or Incorrect.</p>
                    </td>
                    <td>The .ashx draws a 150x50 PNG with System.Drawing and stores the code in Session[&quot;captcha&quot;]. Verify() compares the typed text to the session value. Used on kyleTryIt.aspx, and will be used on the login page.</td>
                    <td><a href="<%= ResolveUrl("~/tryItPages/kyleTryIt.aspx#captcha") %>">TryIt</a></td>
                </tr>
                <tr>
                    <td>Kyle Kim</td>
                    <td>WCF service (WebDownloadService.svc)</td>
                    <td class>
                        <p>Returns the content of a web page.</p>
                        <p>Input: String (url)</p>
                        <p>Output: String (the page text, or an ERROR message)</p>
                    </td>
                    <td>WebClient with a User-Agent header, only http and https addresses are accepted. Deployed on WebStrar and called with ChannelFactory (BasicHttpBinding) from kyleTryIt.aspx.</td>
                    <td><a href="<%= ResolveUrl("~/tryItPages/kyleTryIt.aspx#download") %>">TryIt</a></td>
                </tr>
                <tr>
                    <td>Kyle Kim</td>
                    <td>RESTful service (Top10Service.svc)</td>
                    <td class>
                        <p>Returns the 10 most frequent stemmed content words of a web page or from a string of pre-stemmed text</p>
                        <p>Input: String (url) or String(text)</p>
                        <p>Output: String[] in JSON</p>
                    </td>
                    <td>WebClient, regex markup stripping, a stop word list and a simple suffix stemmer. Called with WebClient from kyleTryIt.aspx.</td>
                    <td><a href="<%= ResolveUrl("~/tryItPages/kyleTryIt.aspx#top10") %>">TryIt</a></td>
                </tr>
                <tr>
                    <td>Kyle Kim</td>
                    <td>AccountStore (class) with Member.xml and Staff.xml</td>
                    <td class>
                        <p>Stores member and staff accounts in XML files and checks a login against them.</p>
                        <p>Inputs: username and password.</p>
                        <p>Output: the role (Member or Staff), or nothing if the login is wrong.</p>
                    </td>
                    <td>AccountStore.Validate, Enroll and ChangePassword using System.Xml.Linq and HashLib. Passwords are stored as hashes. Used on enroll.aspx, and Validate will be used by the login page.</td>
                    <td><a href="<%= ResolveUrl("~/tryItPages/enroll.aspx") %>">TryIt</a></td>
                </tr>
                <tr>
                    <td>Kyle Kim</td>
                    <td>enroll.aspx (self-enrollment page)</td>
                    <td class>
                        <p>Lets a new user sign up, and lets a member change a password.</p>
                        <p>Inputs: username and password (sign up), username, old password and new password (change).</p>
                        <p>Output: a message saying whether it worked.</p>
                    </td>
                    <td>Calls AccountStore.Enroll and AccountStore.ChangePassword, which hash the password with HashLib before saving it to Member.xml.</td>
                    <td><a href="<%= ResolveUrl("~/tryItPages/enroll.aspx") %>">TryIt</a></td>
                </tr>
                <tr>
                    <td>Sushant Vissa</td>
                    <td>Cookie module (CookieHelper.cs class)</td>
                    <td class>
                        <p>A browser cookie to save the authenticated username and a inputted favorite movie genre, the time and date they stored it  This information can be retrieved whenever the user returns to the application</p>
                        <p>Inputs: String(favoritegenre) Outputs: username, favorite genre and data/time saved</p>
                    </td>
                        <td>Uses CookieHelper.SaveProfile and CookieHelper.GetProfile Alongside System.Web.HttpCookie, Response.Cookies, Request.Cookies. Used in Member page and Tryit Page</td>
                        <td><a href="<%= ResolveUrl("~/tryItPages/cookieStemTryIt.aspx#preferences") %>">TryIt</a></td>
                </tr>
                <tr>
                    <td>Sushant Vissa</td>
                    <td>MoviePreferences.ascx (user control)</td>
                    <td class>
                        <p>An interface where users will enter their favorite movie genre and save their selections and will also display when it was saved</p>
                        <p>Inputs: String (selected genre) Outputs: Displays the  username, genre, and date</p>
                    </td>
                        <td>ASP.NET TextBox and DropDownList, Button, Label controls with C# code. btnSave_Click() allows for saving user information using cookies, and btnRead_Click() retrieves information. Used on cookieStemTryIt.aspx</td>
                        <td><a href="<%= ResolveUrl("~/tryItPages/cookieStemTryIt.aspx#preferences") %>">TryIt</a></td>
                    </tr>
                <tr>
                    <td>Sushant Vissa</td>
                    <td>RESTful Service (stemming)</td>
                    <td class>
                        <p>This service will take a inputted text and converts infected or derived words into their root words</p>
                        <p>Input: string text Output: string</p>
                    </td>
                        <td>C# string manipulation, stemming algorithm and WCF rest service, used in LoginService.cs to process movie descriptions</td>
                        <td><a href="<%= ResolveUrl("~/tryItPages/cookieStemTryIt.aspx#preferences") %>">TryIt</a></td>
                </tr>
                 <tr>
                    <td>Sushant Vissa</td>
                    <td>Movie Description Word Analysis (Service Integration)</td>
                    <td class>
                        <p>Combines both the Stemming and Top10Word services. It takes a movie description and stems the text from it and then resturns the top 10 words from that stemmed text and each words count</p>
                        
                    </td>
                        <td>Used in LogService.cs, calls the Stemming(string text) and feeds it to Kyles Top10FromText(string text). Results are dispalyed on the movie log on the Member Page</td>
                        <td>Log in on member page and log a movie</td>
                </tr>
            </tbody>
        </table>
    </div>
</body>
</html>
