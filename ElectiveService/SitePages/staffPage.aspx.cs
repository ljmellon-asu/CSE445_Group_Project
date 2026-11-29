using System.Xml.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.Routing;
using System.IO;
using System.Web.UI.WebControls;

namespace ElectiveService.SitePages
{
    public partial class staffHome : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //sends user back to login if they are not authorized to view the page   
            if (!User.Identity.IsAuthenticated || (string)Session["Role"] != "Staff")
            {
                Response.Redirect("~/SitePages/logInPage.aspx");
                return;
            }
            // Display the visitor count
            if (Application["VisitorCount"] != null)
            {
                lblCount.Text = Application["VisitorCount"].ToString();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/SitePages/Default.aspx");
        }

        protected void clearButton_Click(object sender, EventArgs e)
        {

            Application.Lock();
            
            //locks the visit count file to prevent race conditions and set to 0
            try
            {
                int newCount = 0;
                string path = Server.MapPath("~/App_Data/visit-count.xml");

                new XDocument(new XElement("VisitCount", new XElement("TotalVisits", newCount))).Save(path);

                Application["VisitorCount"] = newCount;
            }
            finally
            {
                Application.UnLock();
            }

            //update label to show the new count
            lblCount.Text = Application["VisitorCount"].ToString();
        }

        protected void remUserButton_Click(object sender, EventArgs e)
        {
            //calls account store to remove user and displays result message
            string username = remUnameTxt.Text;
            bool result = AccountStore.RemoveMember(username);

            if (result)
            {
                userDelTxt.Text = $"User '{username}' has been removed successfully.";
                userDelTxt.ForeColor = System.Drawing.Color.Green;
            }
            else
            {
                userDelTxt.Text = $"User '{username}' could not be found or removed.";
                userDelTxt.ForeColor = System.Drawing.Color.Red;
            }

            userDelTxt.Visible = true;

        }
    }
}