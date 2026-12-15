using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.Configuration;

namespace BCNS30869cw
{
    public partial class Catalogue : System.Web.UI.Page
    {
        private string _conString = WebConfigurationManager.ConnectionStrings["HappyPawsCS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                BindPets();
            }
        }

        private void BindPets()
        {
            // ----- 1. Read and check the search values from the address -----
            // Type: must be a whole number (0 = any type)
            int type = 0;
            int.TryParse(Request.QueryString["type"], out type);

            // Age: turn the choice into a minimum and maximum age
            string age = Request.QueryString["age"] ?? "";
            int minAge = 0, maxAge = 30;
            if (age == "0") { minAge = 0; maxAge = 0; }
            else if (age == "1-3") { minAge = 1; maxAge = 3; }
            else if (age == "4-7") { minAge = 4; maxAge = 7; }
            else if (age == "8+") { minAge = 8; maxAge = 30; }
            else { age = ""; }

            // Size: only the three allowed values
            string size = Request.QueryString["size"] ?? "";
            if (size != "Small" && size != "Medium" && size != "Large") size = "";

            // Breed: same rule as the form's validator (letters, spaces, hyphens)
            string breed = (Request.QueryString["breed"] ?? "").Trim();
            if (!Regex.IsMatch(breed, @"^[A-Za-z\s\-]{0,50}$")) breed = "";

            bool searching = (type > 0 || age != "" || size != "" || breed != "");

            // ----- 2. Parameterized query: an empty filter matches everything -----
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"SELECT p.PetID, p.PetName, p.Breed, p.Gender, t.TypeName,
                    (SELECT TOP 1 ph.PhotoURL FROM PetPhotos ph WHERE ph.PetID = p.PetID ORDER BY ph.PhotoID) AS PhotoURL,
                    CASE WHEN p.Age = 0 THEN 'Under 1 year'
                         WHEN p.Age = 1 THEN '1 year'
                         ELSE CAST(p.Age AS NVARCHAR(3)) + ' years' END AS AgeText,
                    CASE WHEN p.Gender = 'Female' THEN 'fa-venus' ELSE 'fa-mars' END AS GenderIcon
                FROM Pets p
                INNER JOIN PetTypes t ON p.PetTypeID = t.PetTypeID
                WHERE p.PetStatus = 'Available'
                  AND (@type = 0 OR p.PetTypeID = @type)
                  AND p.Age BETWEEN @minAge AND @maxAge
                  AND (@size = '' OR p.Size = @size)
                  AND (@breed = '' OR p.Breed LIKE '%' + @breed + '%')
                ORDER BY p.PetID";
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@minAge", minAge);
            cmd.Parameters.AddWithValue("@maxAge", maxAge);
            cmd.Parameters.AddWithValue("@size", size);
            cmd.Parameters.AddWithValue("@breed", breed);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            using (da)
            {
                da.Fill(dt);
            }

            // Bind the DataTable to the Repeater
            rptPets.DataSource = dt;
            rptPets.DataBind();

            // ----- 3. Message above the cards -----
            if (searching)
            {
                lblResultInfo.Text = (dt.Rows.Count == 0)
                    ? "No pets match your search."
                    : "Found " + dt.Rows.Count + " pets matching your search";
                hlShowAll.Visible = true;
            }
            else
            {
                lblResultInfo.Text = (dt.Rows.Count == 0)
                    ? "No pets are available for adoption right now."
                    : "Showing " + dt.Rows.Count + " pets available for adoption";
            }
        }
    }
}