using System;
using System.Data;                  // CommandType, DataTable
using System.Data.SqlClient;        // SqlConnection, SqlCommand, SqlDataAdapter
using System.Web.Configuration;     // WebConfigurationManager

namespace BCNS30869cw.Admin
{
    public partial class Users : System.Web.UI.Page
    {
        private string _conString = WebConfigurationManager.ConnectionStrings["HappyPawsCS"].ConnectionString;

        // The same columns are needed by both DataLists, so the SELECT part is written once.
        // FullName and Initial are built by SQL; StatusClass picks the badge colour.
        private const string UserColumns = @"SELECT u.UserID, u.Username, u.Email, u.Phone, u.Address,
                    u.AccountStatus, u.DateRegistered, r.RoleName,
                    u.FirstName + ' ' + u.LastName AS FullName,
                    LEFT(u.FirstName, 1) AS Initial,
                    CASE WHEN u.AccountStatus = 'Active' THEN 'text-bg-success' ELSE 'text-bg-danger' END AS StatusClass
                FROM Users u INNER JOIN Roles r ON u.RoleID = r.RoleID";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                // First DataList: all users
                BindUsers();
                // Second DataList: the user chosen with ?ID= (if any)
                BindUserDetails();
            }
        }

        // ---------- First DataList: list of all users ----------
        private void BindUsers()
        {
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;
            // Admins first, then by name
            cmd.CommandText = UserColumns + " ORDER BY r.RoleName, u.FirstName";
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            using (da)
            {
                // Fill DataTable
                da.Fill(dt);
            }
            dlstuser.DataSource = dt;
            dlstuser.DataBind();
        }

        // ---------- Second DataList: details of the user in ?ID= ----------
        private void BindUserDetails()
        {
            int qs;
            // To retrieve the ID token from the URL and convert it to an integer.
            // TryParse returns false if ID is missing or not a whole number (e.g. ?ID=abc)
            if (!int.TryParse(Request.QueryString["ID"], out qs))
            {
                dlstuserdetails.Visible = false;
                btnToggleStatus.Visible = false;
                return;   // stop here: nothing to show
            }

            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;
            // SELECT statement to search user details using the QueryString (as a parameter)
            cmd.CommandText = UserColumns + " WHERE u.UserID = @id";
            cmd.Parameters.AddWithValue("@id", qs);
            // Another DataAdapter, bound to the second DataList
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            using (da)
            {
                da.Fill(dt);
            }

            // No user with this ID: hide the details
            if (dt.Rows.Count == 0)
            {
                dlstuserdetails.Visible = false;
                btnToggleStatus.Visible = false;
                return;
            }

            dlstuserdetails.DataSource = dt;
            dlstuserdetails.DataBind();
            dlstuserdetails.Visible = true;

            // Read the role and status of this user from the first (only) row
            string role = dt.Rows[0]["RoleName"].ToString();
            string status = dt.Rows[0]["AccountStatus"].ToString();

            // Admins cannot be frozen: hide the button for them
            btnToggleStatus.Visible = (role != "Admin");
            // The button text depends on the current status
            btnToggleStatus.Text = (status == "Active") ? "Freeze account" : "Unfreeze account";
        }

        // ---------- F23: Freeze / Unfreeze ----------
        protected void btnToggleStatus_Click(object sender, EventArgs e)
        {
            int qs;
            if (!int.TryParse(Request.QueryString["ID"], out qs))
            {
                return;
            }

            Boolean IsUpdated = false;
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;
            // CASE switches the status: Active → Frozen, Frozen → Active.
            // The extra condition refuses admin rows, even if someone fakes the click.
            cmd.CommandText = @"UPDATE Users
                SET AccountStatus = CASE WHEN AccountStatus = 'Active' THEN 'Frozen' ELSE 'Active' END
                WHERE UserID = @id
                  AND RoleID <> (SELECT RoleID FROM Roles WHERE RoleName = 'Admin')";
            cmd.Parameters.AddWithValue("@id", qs);

            con.Open();
            // True if one row was changed
            IsUpdated = cmd.ExecuteNonQuery() > 0;
            con.Close();

            // Reload both DataLists so the new status shows straight away
            BindUsers();
            BindUserDetails();

            if (IsUpdated)
            {
                // Read the new status from the details DataList's data
                lblMessage.Text = "The account is now " + (btnToggleStatus.Text == "Freeze account" ? "Active" : "Frozen") + ".";
                lblMessage.ForeColor = System.Drawing.Color.Green;
            }
            else
            {
                lblMessage.Text = "This account cannot be frozen.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}