using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;

namespace BCNS30869cw
{
    public partial class Register : System.Web.UI.Page
    {
        private string _conString = WebConfigurationManager.ConnectionStrings["happyPawsCS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtFirstName.Focus();
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                // Only Adopter or Owner can register
                string role = rblRole.SelectedValue;
                if (role != "Adopter" && role != "Owner")
                {
                    lblMessage.Text = "Please choose a valid account type.";
                    return;
                }
                SqlConnection con = new SqlConnection(_conString);
                
                SqlCommand scmd = new SqlCommand();
                scmd.CommandType = CommandType.Text;
                scmd.Connection = con;
                
                scmd.Parameters.AddWithValue("@un", txtUsername.Text.Trim());
                scmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                scmd.CommandText = "SELECT UserID FROM Users WHERE Username = @un OR Email = @email";

                SqlDataReader dr;
                con.Open();
                dr = scmd.ExecuteReader();

                if (dr.HasRows)
                {
                    lblMessage.Text = "This username or email is already registered. Please choose another.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    txtUsername.Focus();
                    dr.Close();
                    con.Close();
                }
                else
                {
                    dr.Close();

                    SqlCommand icmd = new SqlCommand();
                    icmd.Connection = con;
                    icmd.CommandType = CommandType.Text;
                    icmd.CommandText = @"INSERT INTO Users (RoleID, FirstName, LastName, Username, Email, Phone, Address, PasswordHash)
                        VALUES ((SELECT RoleID FROM Roles WHERE RoleName = @role), @fname, @lname, @un, @email, @phone, @address, @pwd)";

                    icmd.Parameters.AddWithValue("@role", role);
                    icmd.Parameters.AddWithValue("@fname", txtFirstName.Text.Trim());
                    icmd.Parameters.AddWithValue("@lname", txtLastName.Text.Trim());
                    icmd.Parameters.AddWithValue("@un", txtUsername.Text.Trim());
                    icmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    icmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                    icmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
                    icmd.Parameters.AddWithValue("@pwd", PasswordHelper.HashPassword(txtPassword.Text));

                    icmd.ExecuteNonQuery();
                    con.Close();
                    Response.Redirect("~/Login.aspx");
                }
            }
        }
    }
}