using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ElectiveService
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
                 lblCount.Text = Application["VisitorCount"].ToString();

                 if (!User.Identity.IsAuthenticated)
                 {
                     lblUser.Text = "None";
                 }
                 else
                     lblUser.Text = User.Identity.Name;


            if (User.Identity.IsAuthenticated && Session["Role"] == null)
            {
                FormsAuthentication.SignOut();
                Session.Clear();
                Session.Abandon();
                Response.Redirect("~/SitePages/Default.aspx");
                return;
            }
        }

        protected void MemberButton_Click(object sender, EventArgs e)
        {
            if (User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/SitePages/memberPage.aspx");
            }
            else
            {
                Response.Redirect("~/SitePages/LoginSignUpPage.aspx?destination=member");
            }
        }

        protected void StaffButton_Click(object sender, EventArgs e)
        {

            if(User.Identity.IsAuthenticated) {
               
                if (string.Equals(Session["Role"] as string, "Staff", StringComparison.Ordinal))
                {
                    Response.Redirect("~/SitePages/staffPage.aspx");
                }
                else
                {
                    denyLabel.Visible = true;
                }
            }
            else
            {
                Response.Redirect("~/SitePages/logInPage.aspx");
            }
        }
    }
}