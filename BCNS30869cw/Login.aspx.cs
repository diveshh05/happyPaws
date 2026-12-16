using BCNS30869cw.Admin;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BCNS30869cw
{
    public partial class Login : System.Web.UI.Page
    {
        private string _conString = WebConfigurationManager.ConnectionStrings["HappyPawsCS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.Cookies["username"] != null)
                {
                    ucuserlogin.UserName = Request.Cookies["username"].Value;
                    ucuserlogin.chkRememberMe = true;
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {

            if (Page.IsValid)
            {
                string username = ucuserlogin.UserName.Trim();
                string password = ucuserlogin.Password;
                bool chk = ucuserlogin.chkRememberMe;


                using(SqlConnection con = new SqlConnection(_conString))
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.Text;

                    cmd.CommandText = @"SELECT u.UserID, u.PasswordHash, u.AccountStatus, r.RoleName
                                        FROM Users u INNER JOIN Roles r ON u.RoleID = r.RoleID
                                        WHERE u.Username = @un";

                    cmd.Parameters.AddWithValue("@un", username);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        String storedHash = dr["PasswordHash"].ToString();
                        string status = dr["AccountStatus"].ToString();
                        string role = dr["RoleName"].ToString();
                        int userId = Convert.ToInt32(dr["UserID"]);

                        if(PasswordHelper.VerifyPassword(password, storedHash))
                        {
                            if (status != "Active")
                            {
                                lblMessage.Text = "Your account has been frozen. Please contact HappyPaws.";
                                return;
                            }
                            if (chk)
                            {
                                
                                Response.Cookies["username"].Value = username;
                                Response.Cookies["username"].Expires = DateTime.Now.AddDays(100);
                            }
                            else
                            {
                                Response.Cookies["username"].Expires = DateTime.Now.AddDays(-100);
                            }

                            Session["username"] = username;
                            Session["userid"] = userId;
                            Session["role"] = role;

                            string ReturnUrl = Convert.ToString(Request.QueryString["url"]); // Get the return URL from the query string

                            bool isLocal = ReturnUrl.StartsWith("/")
                                && !ReturnUrl.StartsWith("//")
                                && !ReturnUrl.StartsWith("/\\");

                            if(!string.IsNullOrEmpty(ReturnUrl) && isLocal) // 
                            {
                                Response.Redirect(ReturnUrl);
                            }
                            else
                            {
                                if(role == "Admin")
                                {
                                    Response.Redirect("~/Admin/Dashboard.aspx");
                                }
                                else if(role == "Owner")
                                {
                                    Response.Redirect("~/Owner/MyRequests.aspx");
                                }
                                else {
                                    Response.Redirect("~/Catalogue.aspx");
                                }
                            }
                        }
                        else
                        {
                            lblMessage.Text = "Invalid username or password.";
                        }
                    }
                    else
                    {
                        lblMessage.Text = "Invalid username or password.";
                    }
                }
                
            }

        }
    }
}