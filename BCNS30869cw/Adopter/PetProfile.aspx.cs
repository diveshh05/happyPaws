using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;

namespace BCNS30869cw.Adopter
{
    public partial class PetProfile : System.Web.UI.Page
    {
        private string _conString = WebConfigurationManager.ConnectionStrings["HappyPawsCS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                LoadPet();
            }
        }

        private void LoadPet()
        {
            // Read the pet ID from the address (?id=...) and check it is a whole number
            int qs;
            if (!int.TryParse(Request.QueryString["id"], out qs))
            {
                // No valid ?id= in the URL: back to the catalogue
                Response.Redirect("~/Catalogue.aspx");
                return;
            }
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand scmd = new SqlCommand();
            scmd.CommandText = @"SELECT p.*, t.TypeName,
                    (SELECT TOP 1 ph.PhotoURL FROM PetPhotos ph WHERE ph.PetID = p.PetID ORDER BY ph.PhotoID) AS PhotoURL
                FROM Pets p INNER JOIN PetTypes t ON p.PetTypeID = t.PetTypeID
                WHERE p.PetID = @id";
            scmd.Parameters.AddWithValue("@id", qs);
            scmd.Connection = con;
            SqlDataAdapter dad = new SqlDataAdapter(scmd);
            DataTable dtpet = new DataTable();
            using (dad)
            {
                dad.Fill(dtpet);
            }

            if (dtpet.Rows.Count == 0)
            {
                Response.Redirect("~/Catalogue.aspx");
                return;
            }

            // The one row for this pet
            DataRow row = dtpet.Rows[0];

            string name = row["PetName"].ToString();
            int age = Convert.ToInt32(row["Age"]);
            string ageText = (age == 0) ? "Under 1 year" : (age == 1) ? "1 year" : age + " years";
            string vaccinated = Convert.ToBoolean(row["Vaccinated"]) ? "Yes" : "No";
            string status = row["PetStatus"].ToString();

            // Fill the page
            Page.Title = name + " | HappyPaws";
            litBannerName.Text = name;
            litName.Text = name;
            imgPet.ImageUrl = "~/Assets/public/img/happypaws/" + row["PhotoURL"].ToString();
            imgPet.AlternateText = name;

            litBreed.Text = row["Breed"].ToString();
            litBreed2.Text = row["Breed"].ToString();
            litAge.Text = ageText;
            litAge2.Text = ageText;
            litGender.Text = row["Gender"].ToString();
            litGender2.Text = row["Gender"].ToString();
            litType.Text = row["TypeName"].ToString();
            litSize.Text = row["Size"].ToString();
            litVaccinated.Text = vaccinated;
            litVaccinated2.Text = vaccinated;
            litTemperament.Text = row["Temperament"].ToString();

            litWeight.Text = (row["Weight"] == DBNull.Value) ? "Not recorded" : Convert.ToDecimal(row["Weight"]).ToString("0.##") + " kg";
            litSpecialNeeds.Text = (row["SpecialNeeds"] == DBNull.Value || row["SpecialNeeds"].ToString() == "") ? "None" : row["SpecialNeeds"].ToString();
            litHistory.Text = (row["History"] == DBNull.Value || row["History"].ToString() == "") ? "No history recorded yet." : row["History"].ToString();

            litStatus.Text = status;
            hlApply.Visible = (status == "Available");
            hlApply.NavigateUrl = "~/Adopter/AdoptionForm.aspx?id=" + qs;

            BindRelated(qs);
        }

        private void BindRelated(int petId)
        {
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"SELECT TOP 3 p.PetID, p.PetName, t.TypeName,
                    (SELECT TOP 1 ph.PhotoURL FROM PetPhotos ph WHERE ph.PetID = p.PetID ORDER BY ph.PhotoID) AS PhotoURL
                FROM Pets p INNER JOIN PetTypes t ON p.PetTypeID = t.PetTypeID
                WHERE p.PetStatus = 'Available' AND p.PetID <> @id
                ORDER BY NEWID()";
            cmd.Parameters.AddWithValue("@id", petId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            using (da)
            {
                da.Fill(dt);
            }
            rptRelated.DataSource = dt;
            rptRelated.DataBind();
        }
    }
}