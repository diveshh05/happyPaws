using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;

namespace BCNS30869cw
{
    public partial class Default : System.Web.UI.Page
    {
        private string _conString = WebConfigurationManager.ConnectionStrings["HappyPawsCS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                BindPetTypes();
                BindHomeEvents();
            }
        }

        // Fill the "Pet type" dropdown from the PetTypes table
        private void BindPetTypes()
        {
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "SELECT PetTypeID, TypeName FROM PetTypes ORDER BY TypeName";
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            // Create a DataTable
            DataTable dt = new DataTable();
            using (da)
            {
                // Populate the DataTable
                da.Fill(dt);
            }
            // Set the DataTable as the DataSource ("Any type" stays first: AppendDataBoundItems)
            ddlType.DataSource = dt;
            ddlType.DataTextField = "TypeName";
            ddlType.DataValueField = "PetTypeID";
            ddlType.DataBind();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                // Send the search choices to the catalogue in the address (QueryString)
                string url = "~/Catalogue.aspx?type=" + ddlType.SelectedValue
                           + "&age=" + Server.UrlEncode(ddlAge.SelectedValue)
                           + "&breed=" + Server.UrlEncode(txtBreed.Text.Trim())
                           + "&size=" + ddlSize.SelectedValue;
                Response.Redirect(url);
            }
        }

        private void BindHomeEvents()
        {
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;

            cmd.CommandText = @"SELECT TOP 3 Title, Category, EventDate, PhotoPath
                FROM Events
                WHERE EventDate >= CAST(GETDATE() AS DATE)
                ORDER BY EventDate, StartTime";


            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            using (da)
            {
                da.Fill(dt);
            }
            rptHomeEvents.DataSource = dt;
            rptHomeEvents.DataBind();
        }
    }
}