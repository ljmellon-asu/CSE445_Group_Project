using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ElectiveService
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
                 lblCount.Text = Application["VisitorCount"].ToString();

                 if (string.IsNullOrEmpty(Application["UserId"].ToString()))
                 {
                     lblUser.Text = "None";
                 }
                 else
                     lblUser.Text = Application["UserID"].ToString();
        }

        protected void MemberButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Application["UserId"].ToString()))
            {
                Response.Redirect("~/SitePages/memberPage.aspx");
            }
            else
            {
                Response.Redirect("~/SitePages/LoginSignUpPage.aspx");
            }
        }

        protected void StaffButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Application["UserId"].ToString()))
            {
                if (Application["isStaff"].ToString() == "true")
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