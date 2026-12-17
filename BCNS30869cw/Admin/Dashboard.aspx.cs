using System;
using System.Data;                          // DataTable, CommandType
using System.Data.SqlClient;                // SqlConnection, SqlCommand, SqlDataReader
using System.Linq;                          // .Select(...) and .ToArray() used on the rows
using System.Web.Configuration;             // WebConfigurationManager
using System.Web.Script.Serialization;      // JavaScriptSerializer (C# object → JSON text)

namespace BCNS30869cw.Admin
{
    public partial class Dashboard : System.Web.UI.Page
    {
        private string _conString = WebConfigurationManager.ConnectionStrings["HappyPawsCS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                // Greeting with the admin's username from the session
                litAdminName.Text = Server.HtmlEncode(Session["username"].ToString());
                LoadCounts();
            }

            // Charts: build the JSON in C#, then call the JavaScript functions with it.
            // RegisterStartupScript puts <script>renderBarChart({...});</script> at the end of the page.
            string barChartData = GetBarChartData();
            ClientScript.RegisterStartupScript(this.GetType(), "barScript", "renderBarChart(" + barChartData + ");", true);

            string doughnutChartData = GetDoughnutChartData();
            ClientScript.RegisterStartupScript(this.GetType(), "doughnutScript", "renderDoughnutChart(" + doughnutChartData + ");", true);
        }

        // ---------- The 4 stat cards: one query, many COUNTs ----------
        private void LoadCounts()
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.Text;
                // Each (SELECT COUNT(*) ...) is a small query that returns one number.
                // Together they make ONE row with 8 columns.
                cmd.CommandText = @"SELECT
                    (SELECT COUNT(*) FROM Users u INNER JOIN Roles r ON u.RoleID = r.RoleID WHERE r.RoleName <> 'Admin') AS TotalUsers,
                    (SELECT COUNT(*) FROM Users u INNER JOIN Roles r ON u.RoleID = r.RoleID WHERE r.RoleName = 'Adopter') AS Adopters,
                    (SELECT COUNT(*) FROM Users u INNER JOIN Roles r ON u.RoleID = r.RoleID WHERE r.RoleName = 'Owner') AS Owners,
                    (SELECT COUNT(*) FROM Pets) AS TotalPets,
                    (SELECT COUNT(*) FROM Pets WHERE PetStatus = 'Available') AS AvailablePets,
                    (SELECT COUNT(*) FROM Pets WHERE PetStatus = 'Adopted') AS AdoptedPets,
                    (SELECT COUNT(*) FROM SurrenderRequests WHERE Status = 'Pending') AS PendingSurrenders,
                    (SELECT COUNT(*) FROM AdoptionApplications WHERE Status = 'In Process') AS PendingApplications";
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                // Read() moves to the single row of results
                if (dr.Read())
                {
                    lblTotalUsers.Text = dr["TotalUsers"].ToString();
                    lblAdopters.Text = dr["Adopters"].ToString();
                    lblOwners.Text = dr["Owners"].ToString();
                    lblTotalPets.Text = dr["TotalPets"].ToString();
                    lblAvailablePets.Text = dr["AvailablePets"].ToString();
                    lblAdoptedPets.Text = dr["AdoptedPets"].ToString();
                    lblPendingSurrenders.Text = dr["PendingSurrenders"].ToString();
                    lblPendingApplications.Text = dr["PendingApplications"].ToString();
                }
            }   // using: the connection closes here automatically
        }

        // ---------- Bar chart: how many pets of each type ----------
        private string GetBarChartData()
        {
            // LEFT JOIN keeps types that have 0 pets; GROUP BY makes one row per type
            string query = @"SELECT t.TypeName, COUNT(p.PetID) AS PetCount
                             FROM PetTypes t LEFT JOIN Pets p ON p.PetTypeID = t.PetTypeID
                             GROUP BY t.TypeName ORDER BY t.TypeName";
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(_conString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        // Populate DataTable: copies all rows from the reader into dt
                        dt.Load(reader);
                    }
                }
            }

            // Serialization: build a C# object shaped exactly like Chart.js expects.
            // 'new { ... }' is an anonymous object (like a JavaScript object literal).
            var chartData = new
            {
                // labels = the type names, e.g. ["Bird","Cat","Dog","Rabbit"]
                labels = dt.AsEnumerable().Select(row => row["TypeName"].ToString()).ToArray(),
                datasets = new[]
                {
                    new
                    {
                        label = "Number of pets",
                        // data = the counts, e.g. [1,2,2,1]
                        data = dt.AsEnumerable().Select(row => Convert.ToInt32(row["PetCount"])).ToArray(),
                        backgroundColor = new[] { "rgba(255, 99, 132, 0.2)", "rgba(54, 162, 235, 0.2)", "rgba(255, 206, 86, 0.2)", "rgba(75, 192, 192, 0.2)", "rgba(153, 102, 255, 0.2)" },
                        borderColor = new[] { "rgba(255, 99, 132, 1)", "rgba(54, 162, 235, 1)", "rgba(255, 206, 86, 1)", "rgba(75, 192, 192, 1)", "rgba(153, 102, 255, 1)" },
                        borderWidth = 1
                    }
                }
            };
            // Turn the C# object into JSON text: {"labels":[...],"datasets":[...]}
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            return serializer.Serialize(chartData);
        }

        // ---------- Doughnut chart: how many users of each role (not admins) ----------
        private string GetDoughnutChartData()
        {
            string query = @"SELECT r.RoleName, COUNT(u.UserID) AS UserCount
                             FROM Roles r LEFT JOIN Users u ON u.RoleID = r.RoleID
                             WHERE r.RoleName <> 'Admin'
                             GROUP BY r.RoleName ORDER BY r.RoleName";
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(_conString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }

            var chartData = new
            {
                // "Owner" is shown as "Pet Owner" in the chart
                labels = dt.AsEnumerable().Select(row => row["RoleName"].ToString() == "Owner" ? "Pet Owner" : row["RoleName"].ToString()).ToArray(),
                datasets = new[]
                {
                    new
                    {
                        label = "Users",
                        data = dt.AsEnumerable().Select(row => Convert.ToInt32(row["UserCount"])).ToArray(),
                        backgroundColor = new[] { "rgba(54, 162, 235, 0.7)", "rgba(255, 159, 64, 0.7)" },
                        borderColor = new[] { "rgba(54, 162, 235, 1)", "rgba(255, 159, 64, 1)" },
                        borderWidth = 1
                    }
                }
            };
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            return serializer.Serialize(chartData);
        }
    }
}