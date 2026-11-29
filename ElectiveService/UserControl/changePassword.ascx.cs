using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ElectiveService.UserControl
{
    public partial class WebUserControl4 : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ErrorLabel.Visible = false;
        }

        protected void unameTxt_TextChanged(object sender, EventArgs e)
        {
         
        }

        protected void changePassButton_Click(object sender, EventArgs e)
        {
           
            bool changePwordVal = AccountStore.ChangePassword(HttpContext.Current.User.Identity.Name, oldpwordTxt.Text, newpwordTxt.Text);

            if (changePwordVal)
            {
                ErrorLabel.Text = "Password changed successfully.";
                ErrorLabel.ForeColor = System.Drawing.Color.Green;
                ErrorLabel.Visible = true;
            }

            else {
               ErrorLabel.Text = "Could not change password. Check that username and old password are correct. Note that only self enrolled members are permitted to change their password.";
                ErrorLabel.ForeColor = System.Drawing.Color.Red;
                ErrorLabel.Visible = true;
            }
        }

        protected void memPageNav_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/SitePages/memberPage.aspx");
        }
    }
}