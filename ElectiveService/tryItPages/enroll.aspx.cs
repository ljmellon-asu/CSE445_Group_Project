using System;

namespace ElectiveService
{
    public partial class enroll : System.Web.UI.Page
    {
        protected void btnEnroll_Click(object sender, EventArgs e)
        {
            if (txtUser.Text.Trim() == "" || txtPass.Text == "")
            {
                lblEnroll.Text = "Enter a username and password.";
                return;
            }
            lblEnroll.Text = AccountStore.Enroll(txtUser.Text.Trim(), txtPass.Text)
                ? "Account created." : "That username is taken.";
        }

        protected void btnChange_Click(object sender, EventArgs e)
        {
            if (txtNew.Text == "")
            {
                lblChange.Text = "Enter a new password.";
                return;
            }
            lblChange.Text = AccountStore.ChangePassword(txtUser2.Text.Trim(), txtOld.Text, txtNew.Text)
                ? "Password changed." : "Username or old password is wrong.";
        }
    }
}
