using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BCNS30869cw.Adopter
{
    public partial class Profile : System.Web.UI.Page
    {
        private string _conString = WebConfigurationManager.ConnectionStrings["HappyPawsCS"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            else
            {
                if (!Page.IsPostBack)
                {
                    LoadProfile();
                }
            }
        }


        private void LoadProfile()
        {
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "SELECT FirstName, LastName, Email, Phone, Address, DateRegistered FROM Users WHERE UserID = @uid";
            cmd.Parameters.AddWithValue("@uid", Session["userid"]);
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                txtFirstName.Text = reader["FirstName"].ToString();
                txtLastName.Text = reader["LastName"].ToString();
                txtEmail.Text = reader["Email"].ToString();
                txtPhone.Text = reader["Phone"].ToString();
                txtAddress.Text = reader["Address"].ToString();

                litFullName.Text = txtFirstName.Text + " " + txtLastName.Text;
                litInitial.Text = txtFirstName.Text.Substring(0, 1).ToUpper();
                litMemberSince.Text = Convert.ToDateTime(reader["DateRegistered"]).ToString("MMMM yyyy");
            }
            reader.Close();
            con.Close();
        }


        protected void btnSaveDetails_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string updateSQL = "UPDATE Users SET FirstName = @fname, LastName = @lname, Phone = @phone, Address = @address WHERE UserID = @uid";

                SqlConnection con = new SqlConnection(_conString);
                SqlCommand ucmd = new SqlCommand();
                ucmd.CommandType = CommandType.Text;
                ucmd.CommandText = updateSQL;
                ucmd.Connection = con;
                ucmd.Parameters.AddWithValue("@uid", Session["userid"]);
                ucmd.Parameters.AddWithValue("@fname", txtFirstName.Text.Trim());
                ucmd.Parameters.AddWithValue("@lname", txtLastName.Text.Trim());
                ucmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                ucmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());

                int updated = 0;
                try
                {
                    con.Open();
                    updated = ucmd.ExecuteNonQuery();
                    lblDetailsMessage.CssClass = "hp-success";
                    lblDetailsMessage.Text = updated.ToString() + " record updated.";
                }
                catch (Exception)
                {
                    lblDetailsMessage.CssClass = "hp-error";
                    lblDetailsMessage.Text = "Error updating. Please try again.";
                }
                finally
                {
                    con.Close();
                }

                LoadProfile();
            }
        }
        

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    // 1. Read the stored hash of this user
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT PasswordHash FROM Users WHERE UserID = @uid";
                    cmd.Parameters.AddWithValue("@uid", Session["userid"]);
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    string storedHash = "";
                    if (dr.Read())
                    {
                        storedHash = dr["PasswordHash"].ToString();
                    }
                    dr.Close();

                    // 2. The current password must be correct
                    if (!PasswordHelper.VerifyPassword(txtCurrentPassword.Text, storedHash))
                    {
                        lblPasswordMessage.CssClass = "hp-error";
                        lblPasswordMessage.Text = "Your current password is incorrect.";
                        return;
                    }

                    // 3. Save the hash of the new password
                    SqlCommand ucmd = new SqlCommand();
                    ucmd.Connection = con;
                    ucmd.CommandType = CommandType.Text;
                    ucmd.CommandText = "UPDATE Users SET PasswordHash = @pwd WHERE UserID = @uid";
                    ucmd.Parameters.AddWithValue("@pwd", PasswordHelper.HashPassword(txtNewPassword.Text));
                    ucmd.Parameters.AddWithValue("@uid", Session["userid"]);
                    ucmd.ExecuteNonQuery();

                    lblPasswordMessage.CssClass = "hp-success";
                    lblPasswordMessage.Text = "Your password has been changed.";
                }
            }
        }
    }
}