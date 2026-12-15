using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.Configuration;

namespace BCNS30869cw.Adopter
{
    public partial class AdvancedSearch : System.Web.UI.Page
    {
        private string _conString = WebConfigurationManager.ConnectionStrings["HappyPawsCS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                // First visit: show all available pets
                BindPets();
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                BindPets();
            }
        }

        private void BindPets()
        {
            // ----- 1. Read and re-check each filter on the server -----
            string breed = txtBreed.Text.Trim();
            if (!Regex.IsMatch(breed, @"^[A-Za-z\s\-]{0,50}$")) breed = "";

            string gender = ddlGender.SelectedValue;
            if (gender != "Male" && gender != "Female") gender = "";

            // -1 means "any"; 1 = vaccinated; 0 = not vaccinated
            int vacc = -1;
            if (ddlVaccinated.SelectedValue == "1") vacc = 1;
            else if (ddlVaccinated.SelectedValue == "0") vacc = 0;

            string letter = ddlLetter.SelectedValue;
            if (!Regex.IsMatch(letter, @"^[A-Z]?$")) letter = "";

            bool filtering = (breed != "" || gender != "" || vacc != -1 || letter != "");

            // ----- 2. Parameterized query: an empty filter matches everything -----
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"SELECT p.PetID, p.PetName, p.Breed, p.Gender, p.Temperament, t.TypeName,
                    (SELECT TOP 1 ph.PhotoURL FROM PetPhotos ph WHERE ph.PetID = p.PetID ORDER BY ph.PhotoID) AS PhotoURL,
                    CASE WHEN p.Age = 0 THEN 'Under 1 year'
                         WHEN p.Age = 1 THEN '1 year'
                         ELSE CAST(p.Age AS NVARCHAR(3)) + ' years' END AS AgeText,
                    CASE WHEN p.Gender = 'Female' THEN 'fa-venus' ELSE 'fa-mars' END AS GenderIcon,
                    CASE WHEN p.Vaccinated = 1 THEN 'Vaccinated' ELSE 'Not yet vaccinated' END AS VaccText,
                    CASE WHEN p.Vaccinated = 1 THEN 'text-bg-success' ELSE 'text-bg-warning' END AS VaccClass,
                    ISNULL(NULLIF(p.SpecialNeeds, ''), 'none') AS Needs
                FROM Pets p
                INNER JOIN PetTypes t ON p.PetTypeID = t.PetTypeID
                WHERE p.PetStatus = 'Available'
                  AND (@breed = '' OR p.Breed LIKE '%' + @breed + '%')
                  AND (@gender = '' OR p.Gender = @gender)
                  AND (@vacc = -1 OR p.Vaccinated = @vacc)
                  AND (@letter = '' OR p.PetName LIKE @letter + '%')
                ORDER BY p.PetName";
            cmd.Parameters.AddWithValue("@breed", breed);
            cmd.Parameters.AddWithValue("@gender", gender);
            cmd.Parameters.AddWithValue("@vacc", vacc);
            cmd.Parameters.AddWithValue("@letter", letter);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            using (da)
            {
                da.Fill(dt);
            }

            // Bind the DataTable to the Repeater
            rptPets.DataSource = dt;
            rptPets.DataBind();

            // ----- 3. Message above the results -----
            if (dt.Rows.Count == 0)
                lblResultInfo.Text = "No pets match these filters. Try removing one.";
            else if (filtering)
                lblResultInfo.Text = "Found " + dt.Rows.Count + " pets matching your filters";
            else
                lblResultInfo.Text = "Showing all " + dt.Rows.Count + " pets available for adoption";
        }
    }
}