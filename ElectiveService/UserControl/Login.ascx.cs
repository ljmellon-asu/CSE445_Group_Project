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

        protected void unameTxt_TextChanged(object sender, EventArgs e)
        {
            loginErrorLabel.Visible = false;
        }

        protected void pwordTxt_TextChanged(object sender, EventArgs e)
        {
            loginErrorLabel.Visible = false;
        }


        protected void loginButton_Click(object sender, EventArgs e)
        {
            if (!Captcha1.Verify())
            {
                loginErrorLabel.Text = "Please enter the CAPTCHA shown.";
                loginErrorLabel.Visible = true;
                return;
            }

            string loginAuth = AccountStore.Validate(unameTxt.Text, pwordTxt.Text);

            if (loginAuth != null) {


                Application["UserId"] = unameTxt.Text;
                Session["Role"] = loginAuth;
                FormsAuthentication.SetAuthCookie(unameTxt.Text, false);

                if (loginAuth == "Staff") {
                    Application["isStaff"] = "true";
                    Response.Redirect("~/SitePages/staffPage.aspx");
                }
                if (loginAuth == "Member")
                {
                    Response.Redirect("~/SitePages/memberPage.aspx");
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