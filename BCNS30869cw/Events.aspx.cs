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
    public partial class Events : System.Web.UI.Page
    {
        private string _constring = WebConfigurationManager.ConnectionStrings["HappyPawsCS"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindEvents();
            }
        }
        private void BindEvents()
        {
            SqlConnection con = new SqlConnection(_constring);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"SELECT Title, Category, EventDate, Location, Description, PhotoPath,
                    CONVERT(VARCHAR(5), StartTime, 108) + ' - ' + CONVERT(VARCHAR(5), EndTime, 108) AS TimeText
                FROM Events
                WHERE EventDate >= CAST(GETDATE() AS DATE)
                ORDER BY EventDate, StartTime";

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            using (da)
            {
                da.Fill(dt);
            }
            rptEvents.DataSource = dt;
            rptEvents.DataBind();

            //show no events:

            lblNoEvents.Visible = (dt.Rows.Count == 0);
        }
    }
}