using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text.RegularExpressions;
using System.Security.Policy;

namespace ElectiveService.UserControl
{
    public partial class MoviePreferences : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ShowProfile();
            }
        }
      

        //this save button utilzises CookieHelper to save and store a user profile
        protected void btnSave_Click(object sender, EventArgs e)
        {
            // Make sure the user is logged in
            if (!Context.User.Identity.IsAuthenticated)
            {
                lblProfile.Text = "Please log in to save preferences.";
                return;
            }

            //save username from current authenticated username
            string username = Context.User.Identity.Name;

            CookieHelper.SaveProfile(Response,username,ddlGenre.SelectedValue);
            lblProfile.Text = "Preferences saved successfully.";
        }

        //Read button to retreive information from a prev saved cookie
        protected void btnRead_Click(object sender, EventArgs e)
        {
            ShowProfile();
        }

        //the bloew label will display the stored user profile from a saved cookie
        private void ShowProfile()
        {
            // confirms a user is signed in before displaying cookei info
            if (!Context.User.Identity.IsAuthenticated)
            {
                lblProfile.Text = "Please log in to view saved preferences.";
                return;
            }
            HttpCookie cookie = CookieHelper.GetProfile(Request);

            // Compares username in cookie to the currently loggined in user, only shows info if both match
            if (cookie != null && string.Equals(cookie["Username"], Context.User.Identity.Name, StringComparison.OrdinalIgnoreCase))
            {
                lblProfile.Text = "Username: " + Server.HtmlEncode(cookie["Username"]) + "<br/>Favorite Genre: " + Server.HtmlEncode(cookie["Genre"]) + "<br/>Saved At: " + Server.HtmlEncode(cookie["SavedAt"]);
            }
            else
            {
                lblProfile.Text = "No saved preferences for this account.";
            }
        }
    }
}