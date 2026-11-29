using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ElectiveService.UserControl
{
    public partial class WebUserControl2 : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            invUserErrorLabel.Visible = false;
        }

        protected void unameTxt_TextChanged(object sender, EventArgs e)
        {
            invUserErrorLabel.Visible = false;
        }

        protected void signUpButton_Click(object sender, EventArgs e)
        {

            if (!Captcha1.Verify())
            {
                invUserErrorLabel.Text = "Please enter the CAPTCHA shown.";
                invUserErrorLabel.Visible = true;
                return;
            }

            bool signUpVal = AccountStore.Enroll(unameTxt.Text, pwordTxt.Text);

            if (signUpVal)
            {
                Application["UserId"] = unameTxt.Text;
                Session["Role"] = "Member";
                FormsAuthentication.SetAuthCookie(unameTxt.Text, false);
                Response.Redirect("~/SitePages/memberPage.aspx");
            }

            else {
                invUserErrorLabel.Text = "Username unavailable. Please select A different Username.";
                invUserErrorLabel.Visible = true;
            }
        }
    }
}