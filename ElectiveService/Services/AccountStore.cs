using System;
using System.Web;
using System.Xml.Linq;
using HashLib;

namespace ElectiveService
{
    // reads and writes the account XML files (Member.xml and Staff.xml) in App_Data
    public static class AccountStore
    {
        private static readonly object fileLock = new object();

        // Checks user and PW against Staff.xml, then Member.xml and then returns "Staff", "Member", or null if login is wrong
        public static string Validate(string username, string password)
        {
            lock (fileLock)
            {
                XDocument staffDoc = XDocument.Load(HttpContext.Current.Server.MapPath("~/App_Data/Staff.xml"));
                foreach (XElement account in staffDoc.Root.Elements())
                {
                    if (string.Equals((string)account.Element("Username"), username, StringComparison.OrdinalIgnoreCase)
                        && PasswordHasher.Verify(password, (string)account.Element("Password")))
                        return "Staff";
                }

                XDocument memberDoc = XDocument.Load(HttpContext.Current.Server.MapPath("~/App_Data/Member.xml"));
                foreach (XElement account in memberDoc.Root.Elements())
                {
                    if (string.Equals((string)account.Element("Username"), username, StringComparison.OrdinalIgnoreCase)
                        && PasswordHasher.Verify(password, (string)account.Element("Password")))
                        return "Member";
                }
            }
            return null;
        }

        // Adds a new member with a hashed PW
        // then false if user is already used by a member or staff
        public static bool Enroll(string username, string password)
        {
            lock (fileLock)
            {
                XDocument staffDoc = XDocument.Load(HttpContext.Current.Server.MapPath("~/App_Data/Staff.xml"));
                foreach (XElement account in staffDoc.Root.Elements())
                {
                    if (string.Equals((string)account.Element("Username"), username, StringComparison.OrdinalIgnoreCase))
                        return false;
                }

                string memberPath = HttpContext.Current.Server.MapPath("~/App_Data/Member.xml");
                XDocument memberDoc = XDocument.Load(memberPath);
                foreach (XElement account in memberDoc.Root.Elements())
                {
                    if (string.Equals((string)account.Element("Username"), username, StringComparison.OrdinalIgnoreCase))
                        return false;
                }

                memberDoc.Root.Add(new XElement("Member",
                    new XElement("Username", username),
                    new XElement("Password", PasswordHasher.Hash(password))));
                memberDoc.Save(memberPath);
                return true;
            }
        }
        // removes a member from the Member.xml file
        public static bool RemoveMember(string username)
        {
            lock (fileLock)
            {
                string memberPath = HttpContext.Current.Server.MapPath("~/App_Data/Member.xml");
                XDocument memberDoc = XDocument.Load(memberPath);
                foreach (XElement account in memberDoc.Root.Elements())
                {
                    if (string.Equals((string)account.Element("Username"), username, StringComparison.OrdinalIgnoreCase))
                    {
                        account.Remove();
                        memberDoc.Save(memberPath);
                        return true;
                    }
                }
            }
            return false;
        }

        // Changes a member's PW if the old one is correct
        public static bool ChangePassword(string username, string oldPassword, string newPassword)
        {
            lock (fileLock)
            {
                string memberPath = HttpContext.Current.Server.MapPath("~/App_Data/Member.xml");
                XDocument memberDoc = XDocument.Load(memberPath);
                foreach (XElement account in memberDoc.Root.Elements())
                {
                    if (string.Equals((string)account.Element("Username"), username, StringComparison.OrdinalIgnoreCase)
                        && PasswordHasher.Verify(oldPassword, (string)account.Element("Password")))
                    {
                        account.Element("Password").Value = PasswordHasher.Hash(newPassword);
                        memberDoc.Save(memberPath);
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
