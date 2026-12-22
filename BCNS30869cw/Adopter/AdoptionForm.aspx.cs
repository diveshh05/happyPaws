using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data;
using System.Data.SqlClient;        
using System.Web.Configuration;

namespace BCNS30869cw.Adopter
{
    public partial class AdoptionForm : System.Web.UI.Page
    {
        private string _conString = WebConfigurationManager.ConnectionStrings["HappyPawsCS"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int petId;
                if (!int.TryParse(Request.QueryString["id"], out petId))
                {
                    Response.Redirect("~/Catalogue.aspx");
                    return;
                }
                hfPetId.Value = petId.ToString();
                LoadPet(petId);
            }
        }

        // show the pet in the side panel
        private void LoadPet(int petId)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"SELECT p.PetName, p.Breed, p.Age, p.PetStatus, t.TypeName,
                        (SELECT TOP 1 PhotoURL FROM PetPhotos ph WHERE ph.PetID = p.PetID ORDER BY ph.PhotoID) AS PhotoURL
                    FROM Pets p INNER JOIN PetTypes t ON p.PetTypeID = t.PetTypeID
                    WHERE p.PetID = @id";

                cmd.Parameters.AddWithValue("@id", petId);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                //if there is no pet with this id then go back to the catalogue
                if (!dr.Read())
                {
                    Response.Redirect("~/Catalogue.aspx");
                    return;
                }

                string name = dr["PetName"].ToString();
                int age = Convert.ToInt32(dr["Age"]);
                string ageText = (age == 0) ? "Under 1 year" : (age == 1) ? "1 year" : age + " years";

                litPetName.Text = Server.HtmlEncode(name);
                litPetDetails.Text = dr["TypeName"] + " · " + dr["Breed"] + " · " + ageText;
                // imgPet is an <img runat="server">, so we set its Src
                imgPet.Src = "~/Assets/public/img/happypaws/" + dr["PhotoURL"].ToString();
                imgPet.Alt = name;

                if (dr["PetStatus"].ToString() != "Available")
                {
                    lblMessage.Text = name + " is no longer available for adoption.";
                    btnSubmit.Enabled = false;
                }
            }

            if (AlreadyApplied(petId))
            {
                lblMessage.Text = "You have already applied for this pet. Follow it in My Applications.";
                btnSubmit.Enabled = false;
            }
        }

        private bool AlreadyApplied(int petId)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT COUNT(*) FROM AdoptionApplications WHERE AdopterID = @uid AND PetID = @pid";
                cmd.Parameters.AddWithValue("@uid", Session["userid"]);
                cmd.Parameters.AddWithValue("@pid", petId);
                con.Open();

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        protected void cvAgree_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = chkAgree.Checked;
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int petId;
            if (!int.TryParse(hfPetId.Value, out petId))
            {
                Response.Redirect("~/Catalogue.aspx");
                return;
            }
            if (AlreadyApplied(petId))
            {
                lblMessage.Text = "You have already applied for this pet";
                return;
            }

            int hours, adults, children;
            if (!int.TryParse(txtHoursAlone.Text, out hours) || hours < 0 || hours > 24 ||
                !int.TryParse(txtAdults.Text, out adults) || adults < 1 || adults > 20 ||
                !int.TryParse(txtChildren.Text, out children) || children < 0 || children > 20)
            {
                lblMessage.Text = "Please check the numbers (hours 0–24, adults 1–20, children 0–20).";
                return;
            }

            Boolean IsAdded = false;
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO AdoptionApplications
                    (AdopterID, PetID, HomeType, HomeOwnership, HasSafeHome, HasSufficientSpace, HoursAlone,
                     NumAdults, NumChildren, HasOtherPets, OtherPetsDetails, Experience, AdditionalInformation,
                     ConfirmedInfo, AgreedHomeVisit)
                SELECT @uid, @pid, @home, @own, @safe, @space, @hours,
                     @adults, @children, @other, @otherDetails, @exp, @reason, 1, 1
                FROM Pets WHERE PetID = @pid AND PetStatus = 'Available'";

            cmd.Parameters.AddWithValue("@uid", Session["userid"]);
            cmd.Parameters.AddWithValue("@pid", petId);
            cmd.Parameters.AddWithValue("@home", ddlHomeType.SelectedValue);
            cmd.Parameters.AddWithValue("@own", rblOwnership.SelectedValue == "Own" ? "Owned" : "Rented");
            cmd.Parameters.AddWithValue("@safe", rblSafeHome.SelectedValue == "1");
            cmd.Parameters.AddWithValue("@space", rblSpace.SelectedValue == "1");
            cmd.Parameters.AddWithValue("@hours", hours);
            cmd.Parameters.AddWithValue("@adults", adults);
            cmd.Parameters.AddWithValue("@children", children);
            cmd.Parameters.AddWithValue("@other", rblOtherPets.SelectedValue == "Yes");
            if (txtOtherPetsDetails.Text.Trim() == "")
                cmd.Parameters.AddWithValue("@otherDetails", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@otherDetails", txtOtherPetsDetails.Text.Trim());
            cmd.Parameters.AddWithValue("@exp", txtExperience.Text.Trim());
            cmd.Parameters.AddWithValue("@reason", txtReason.Text.Trim());

            try
            {
                con.Open();
                IsAdded = cmd.ExecuteNonQuery() > 0;

            }
            catch (SqlException)
            {
                IsAdded = false;

            }

            finally
            {
                con.Close();
            }

            if (IsAdded)
            {
                Response.Redirect("~/Adopter/MyApplications.aspx");
            }
            else
            {
                lblMessage.Text = "Your application could not be saved. The pet may no longer be available, or you have already applied.";
            }
        }
    } 
}