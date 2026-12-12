using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;

namespace BCNS30869cw
{
    public partial class TestConnection : System.Web.UI.Page
    {
        private string _conString = WebConfigurationManager.ConnectionStrings["HappyPawsCS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                SqlConnection con = new SqlConnection(_conString);
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT PetID, PetName, Breed, Age, Gender, PetStatus, IsFeatured FROM Pets";
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                using (da)
                {
                    da.Fill(dt);
                }
                gvs.DataSource = dt;
                gvs.DataBind();
            }
        }
    }
}