using System;
using System.Web;

namespace BCNS30869cw.Admin
{
    public partial class AdminMaster : System.Web.UI.MasterPage
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/Login.aspx?url=" + Server.UrlEncode(Request.RawUrl)); // Redirect to login page with the current URL as a query parameter
            }
            else if (Session["role"].ToString() != "Admin")
            {
                Response.Redirect("~/Default.aspx?"); 
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            if (Session["username"] != null)
            {
                string name = Session["username"].ToString();
                lblAdminGreeting.Text = "Hi, " + name;
                litAdminInitial.Text = name.Substring(0, 1).ToUpper();
            }
        }

        protected void btnSignOut_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Default.aspx");
        }
    }
}