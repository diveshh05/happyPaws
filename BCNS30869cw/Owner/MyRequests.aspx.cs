using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;

namespace BCNS30869cw.Owner
{
    public partial class MyRequests : System.Web.UI.Page
    {
        private string _conString = WebConfigurationManager.ConnectionStrings["HappyPawsCS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // If the session is null redirect to the login page, else load the requests
            if (Session["userid"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            else
            {
                if (!Page.IsPostBack)
                {
                    BindRequests();
                }
            }
        }

        private void BindRequests()
        {
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;
            // Only THIS owner's requests (OwnerID from the session), newest first
            cmd.CommandText = @"SELECT r.RequestID, r.PetName, r.PhotoPath, r.Status, r.DropOffStatus,
                    r.DateSubmitted, r.AdminComments, t.TypeName,
                    CASE r.Status WHEN 'Pending'  THEN 'text-bg-warning'
                                  WHEN 'Approved' THEN 'text-bg-success'
                                  WHEN 'Rejected' THEN 'text-bg-danger'
                                  ELSE 'text-bg-secondary' END AS BadgeClass
                FROM SurrenderRequests r
                INNER JOIN PetTypes t ON r.PetTypeID = t.PetTypeID
                WHERE r.OwnerID = @uid
                ORDER BY r.DateSubmitted DESC, r.RequestID DESC";
            cmd.Parameters.AddWithValue("@uid", Session["userid"]);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            // Create and populate a DataTable
            DataTable dt = new DataTable();
            using (da)
            {
                da.Fill(dt);
            }

            // Bind the DataTable to the Repeater
            rptRequests.DataSource = dt;
            rptRequests.DataBind();

            // Message when the owner has no requests
            lblNoRequests.Visible = (dt.Rows.Count == 0);
        }
    }
}