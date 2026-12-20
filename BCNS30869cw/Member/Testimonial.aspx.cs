using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BCNS30869cw.Member
{
    public partial class Testimonial : System.Web.UI.Page
    {
        private string _conString = WebConfigurationManager.ConnectionStrings["HappyPawsCS"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/Login.aspx?url=" + Server.UrlEncode(Request.RawUrl));
            }
        }

        protected void cvConsent_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = chkConsent.Checked;
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!Page.IsPostBack) return;

            string story = txtStory.Text.Trim();
            
            if(story.Length < 20 || story.Length > 500)
            {
                lblMessage.CssClass = "hp-error";
                lblMessage.Text = "Story must be between 20 and 500 characters.";
                return;
            }

            Boolean IsAdded = false;
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;

            cmd.CommandText = @"INSERT INTO Testimonials (UserID, PetName, Story, ConsentGiven)
                                VALUES (@uid, @pet, @story, 1)";

            cmd.Parameters.AddWithValue("@uid", Session["userid"]);
            if(txtPetName.Text.Trim() == "")
            {
                cmd.Parameters.AddWithValue("@pet", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@pet", txtPetName.Text.Trim());
            }
            cmd.Parameters.AddWithValue("@story", story);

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
                lblMessage.CssClass = "hp-success";
                lblMessage.Text = "Thank you! your story has been sent and will appear on the website once HappyPaws has reviewed it.";

                txtPetName.Text = "";
                txtStory.Text = "";
                chkConsent.Checked = false;
            }
            else
            {
                lblMessage.CssClass = "hp-error";
                lblMessage.Text = "Sorry, your story could not be saved. Please try again.";
            }

        }
    }
}