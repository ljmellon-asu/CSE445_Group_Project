using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.IO;
using System.Xml.Linq;

namespace ElectiveService
{

    public class WebApiApplication : System.Web.HttpApplication
    {

        protected void Application_Start()
        {
            // reads the saved visit count from the XML file
            string path = Server.MapPath("~/App_Data/visit-count.xml");
            XDocument doc = XDocument.Load(path);

            Application["VisitorCount"] = (int)doc.Root.Element("TotalVisits");


            Application["UserId"] = "";
            Application["isStaff"] = "false";


            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }


        protected void Application_Error(object sender, EventArgs e)
        {
            Response.Redirect("~/SitePages/error.aspx");
        }

        protected void Session_Start(object sender, EventArgs e)
        {
            Application.Lock();
            try
            {
                int newCount = Convert.ToInt32(Application["VisitorCount"] ?? 0) + 1;
                string path = Server.MapPath("~/App_Data/visit-count.xml");

                new XDocument(new XElement("VisitCount", new XElement("TotalVisits", newCount))).Save(path);

                Application["VisitorCount"] = newCount;
            }
            finally
            {
                Application.UnLock();
            }
        }

    }
}
