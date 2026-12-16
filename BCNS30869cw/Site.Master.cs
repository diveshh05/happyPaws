using System;
using System.Web;

namespace BCNS30869cw
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            string path = Request.AppRelativeCurrentExecutionFilePath.ToLower();

            bool adopterPage = path.StartsWith("~/adopter/");
            bool ownerPage = path.StartsWith("~/owner/");
            bool memberPage = path.StartsWith("~/member/");

            if (adopterPage || ownerPage || memberPage)
            {
                if (Session["userid"] == null)
                {
                    Response.Redirect("~/Login.aspx?url=" + Server.UrlEncode(Request.RawUrl)); // Redirect to login page with the current URL as a query parameter
                }
                string role = Session["role"].ToString();
                if ((adopterPage && role != "Adopter") || (ownerPage && role != "Owner"))
                {
                    Response.Redirect("~/Default.aspx");
                }
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            // Verify if the session username is not null (user is logged in)
            if (Session["username"] != null)
            {
                // Hide guest buttons, show greeting + sign out
                phGuestButtons.Visible = false;
                phGuestMobile.Visible = false;
                phMemberButtons.Visible = true;
                phMemberMobile.Visible = true;

                // Greet the user with  session name
                lblGreeting.Text = "Welcome, " + Session["username"].ToString();

                // Show the menu for the user's role
                string role = Session["role"].ToString();
                if (role == "Adopter")
                {
                    phAdopterMenu.Visible = true;
                    phAdopterMobile.Visible = true;
                }
                else if (role == "Owner")
                {
                    phOwnerMenu.Visible = true;
                    phOwnerMobile.Visible = true;
                }
            }
        }

        protected void btnSignOut_Click(object sender, EventArgs e)
        {
            lgout();
        }

        void lgout()
        {
            if (Session["username"] != null)
            {
                // Remove all session values
                Session.Clear();
                // Destroy the session
                Session.Abandon();
            }
            // Redirect to the home page
            Response.Redirect("~/Default.aspx");
        }
    }
}