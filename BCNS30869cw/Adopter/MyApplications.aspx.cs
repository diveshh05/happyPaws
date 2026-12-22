using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;                  
using System.Data.SqlClient;

namespace BCNS30869cw.Adopter
{
    public partial class MyApplications : System.Web.UI.Page
    {
        private string _conString = WebConfigurationManager.ConnectionStrings["HappyPawsCS"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            //if not logg in then user go back to login page
            if (Session["userid"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }
            //load the list only the first time when the page open

            if (!IsPostBack)
            {
                BindApplication();
            }
        }

        private void BindApplication()
        {
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"SELECT a.PetID, a.Status, a.DateSubmitted, a.HomeVisitDate,
                    p.PetName, p.Breed, t.TypeName,
                    (SELECT TOP 1 ph.PhotoURL FROM PetPhotos ph WHERE ph.PetID = p.PetID ORDER BY ph.PhotoID) AS PhotoURL,
                    CASE a.Status WHEN 'Approved' THEN 'text-bg-success'
                                  WHEN 'Rejected' THEN 'text-bg-danger'
                                  ELSE 'text-bg-warning' END AS BadgeClass,
                    COALESCE(NULLIF(a.AdminComments, ''),
                             CASE a.Status WHEN 'Approved' THEN 'Congratulations! We will contact you soon.'
                                           WHEN 'Rejected' THEN 'This pet was not the right match this time.'
                                           ELSE 'We have received your application.' END) AS Note
                FROM AdoptionApplications a
                INNER JOIN Pets p ON a.PetID = p.PetID
                INNER JOIN PetTypes t ON p.PetTypeID = t.PetTypeID
                WHERE a.AdopterID = @uid
                ORDER BY a.DateSubmitted DESC, a.ApplicationID DESC";

            cmd.Parameters.AddWithValue("@uid", Session["userid"]);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            using (da)
            {
                da.Fill(dt);
            }

            rptApplications.DataSource = dt;
            rptApplications.DataBind();

            lblNoApplications.Visible = (dt.Rows.Count == 0);
            divTable.Visible = (dt.Rows.Count > 0);
        }
    }
}