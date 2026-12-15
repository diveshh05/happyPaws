using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.Configuration;

namespace BCNS30869cw.Owner
{
    public partial class SurrenderRequest : System.Web.UI.Page
    {
        private string _conString = WebConfigurationManager.ConnectionStrings["HappyPawsCS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // If the session is null redirect to the login page
            if (Session["userid"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            else if (!Page.IsPostBack)
            {
                BindPetTypes();
            }
        }

        // Fill the "Type of pet" dropdown from the PetTypes table
        private void BindPetTypes()
        {
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "SELECT PetTypeID, TypeName FROM PetTypes ORDER BY TypeName";
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            using (da)
            {
                da.Fill(dt);
            }
            ddlPetType.DataSource = dt;
            ddlPetType.DataTextField = "TypeName";
            ddlPetType.DataValueField = "PetTypeID";
            ddlPetType.DataBind();
        }

        // Check the file format before uploading (same idea as the lecturer's CheckFileType)
        bool CheckFileType(string fileName)
        {
            string ext = Path.GetExtension(fileName);
            switch (ext.ToLower())
            {
                case ".png":
                    return true;
                case ".jpg":
                    return true;
                case ".jpeg":
                    return true;
                default:
                    return false;
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                // ----- 1. Check the photo on the server -----
                if (!fuPhoto.HasFile)
                {
                    lblMessage.Text = "Please choose a photo of your pet.";
                    return;
                }
                if (!CheckFileType(fuPhoto.FileName))
                {
                    lblMessage.Text = "Only JPG or PNG images are allowed.";
                    return;
                }
                if (fuPhoto.PostedFile.ContentLength > 4 * 1024 * 1024)
                {
                    lblMessage.Text = "The photo must be smaller than 4 MB.";
                    return;
                }

                // ----- 2. Check the numbers on the server -----
                int petTypeId, age;
                if (!int.TryParse(ddlPetType.SelectedValue, out petTypeId) ||
                    !int.TryParse(txtAge.Text, out age) || age < 0 || age > 30)
                {
                    lblMessage.Text = "Please check the pet type and age.";
                    return;
                }

                // ----- 3. Save the photo under a new unique name -----
                string filen = "request-" + Guid.NewGuid().ToString("N") + Path.GetExtension(fuPhoto.FileName).ToLower();
                fuPhoto.PostedFile.SaveAs(Server.MapPath("~/Assets/public/img/happypaws/") + filen);

                // ----- 4. INSERT the request (Status is 'Pending' by the DEFAULT) -----
                Boolean IsAdded = false;
                SqlConnection con = new SqlConnection(_conString);
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"INSERT INTO SurrenderRequests
                        (OwnerID, PetTypeID, PetName, Breed, Age, Gender, Size, Vaccinated, Temperament,
                         OtherDetails, PhotoPath, MainReason, ReasonDetails)
                    VALUES (@owner, @type, @name, @breed, @age, @gender, @size, @vacc, @temp,
                         @other, @photo, @reason, @details)";

                // The owner is the logged-in user (from the session)
                cmd.Parameters.AddWithValue("@owner", Session["userid"]);
                cmd.Parameters.AddWithValue("@type", petTypeId);
                cmd.Parameters.AddWithValue("@name", txtPetName.Text.Trim());
                // Breed is optional on the form: store "Unknown" if empty
                cmd.Parameters.AddWithValue("@breed", txtBreed.Text.Trim() == "" ? "Unknown" : txtBreed.Text.Trim());
                cmd.Parameters.AddWithValue("@age", age);
                cmd.Parameters.AddWithValue("@gender", rblGender.SelectedValue);
                cmd.Parameters.AddWithValue("@size", ddlSize.SelectedValue);
                cmd.Parameters.AddWithValue("@vacc", rblVaccinated.SelectedValue == "1");
                cmd.Parameters.AddWithValue("@temp", ddlTemperament.SelectedValue);
                // Optional text: NULL when empty
                if (txtOtherDetails.Text.Trim() == "")
                    cmd.Parameters.AddWithValue("@other", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@other", txtOtherDetails.Text.Trim());
                cmd.Parameters.AddWithValue("@photo", filen);
                cmd.Parameters.AddWithValue("@reason", ddlReason.SelectedValue);
                cmd.Parameters.AddWithValue("@details", txtReasonDetails.Text.Trim());

                try
                {
                    con.Open();
                    IsAdded = cmd.ExecuteNonQuery() > 0;
                }
                catch (SqlException)
                {
                    // e.g. a value refused by a CHECK constraint
                    IsAdded = false;
                }
                finally
                {
                    con.Close();
                }

                if (IsAdded)
                {
                    // Go to My Requests, where the new request shows as Pending
                    Response.Redirect("~/Owner/MyRequests.aspx");
                }
                else
                {
                    lblMessage.Text = "Sorry, your request could not be saved. Please check the form and try again.";
                }
            }
        }
    }
}