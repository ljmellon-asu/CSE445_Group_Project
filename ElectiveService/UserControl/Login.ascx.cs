using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ElectiveService.UserControl
{
    public partial class WebUserControl1 : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
    
            loginErrorLabel.Visible = false;
       
        }


        protected void loginButton_Click(object sender, EventArgs e)
        {

            string loginAuth = AccountStore.Validate(unameTxt.Text, pwordTxt.Text);

            if (loginAuth != null) {

                Session["Role"] = loginAuth;
                FormsAuthentication.SetAuthCookie(unameTxt.Text, false);

                //if a staff member signs into the memeber page this sends them to member page instead of staff page
                if (string.Equals(Request.QueryString["destination"], "member", StringComparison.OrdinalIgnoreCase))
                {
                    Response.Redirect("~/SitePages/memberPage.aspx");
                }

                // otherwise if they are a staff member, send them to the staff page and if they are a member send to member page even if they signed into the staff page button
                else
                {
                    if (loginAuth == "Staff")
                    {
                        Application["isStaff"] = "true";
                        Response.Redirect("~/SitePages/staffPage.aspx");
                    }
                    if (loginAuth == "Member")
                    {
                        Response.Redirect("~/SitePages/memberPage.aspx");
                    }
                }
            }

            else
            {
                loginErrorLabel.Text = "Invalid Login. Please Try Again.";
                loginErrorLabel.Visible = true;
                unameTxt.Text = "";
                pwordTxt.Text = "";
            }
        }

        
    }
}