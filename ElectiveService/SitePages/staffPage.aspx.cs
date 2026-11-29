using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ElectiveService.SitePages
{
    public partial class staffHome : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // only staff can see this page
            if ((string)Session["Role"] != "Staff")
            {
                Response.Redirect("~/SitePages/logInPage.aspx");
            }

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/SitePages/Default.aspx");
        }
    }
}