using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data;                  
using System.Data.SqlClient;        
using System.Web.Configuration;

namespace BCNS30869cw.Admin
{
    public partial class SurrenderRequests : System.Web.UI.Page
    {
        private string _conString = WebConfigurationManager.ConnectionStrings["HappyPawsCS"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindRequestData();
            }
        }
        private void BindRequestData()
        {
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;

            cmd.CommandText = @"SELECT r.RequestID, r.PetName, r.PhotoPath, r.DateSubmitted, r.Status, r.DropOffStatus,
                    t.TypeName, u.FirstName + ' ' + u.LastName AS OwnerName,
                    CASE r.Status WHEN 'Pending'  THEN 'text-warning-emphasis bg-warning-subtle'
                                  WHEN 'Approved' THEN 'text-success-emphasis bg-success-subtle'
                                  WHEN 'Rejected' THEN 'text-danger-emphasis bg-danger-subtle'
                                  ELSE 'text-secondary-emphasis bg-secondary-subtle' END AS BadgeClass
                FROM SurrenderRequests r
                INNER JOIN PetTypes t ON r.PetTypeID = t.PetTypeID
                INNER JOIN Users u ON r.OwnerID = u.UserID
                WHERE (@status = '' OR r.Status = @status)
                  AND (r.PetName LIKE @search OR u.FirstName + ' ' + u.LastName LIKE @search)
                ORDER BY r.DateSubmitted DESC, r.RequestID DESC";

            cmd.Parameters.AddWithValue("@status", ddlStatusFilter.SelectedValue);
            cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            using (da)
            {
                da.Fill(dt);
            }
            gvs.DataSource = dt;
            gvs.DataBind();
        }

        private void ResetAll()
        {
            gvs.SelectedIndex = -1;         // -1 = no row selected
            pnlReview.Visible = false;
            hfRequestId.Value = "";
            txtDropOffDate.Text = "";
            txtDropOffTime.Text = "";
            txtDropOffPlace.Text = "HappyPaws Shelter, Port Louis";
            txtInstructions.Text = "";
            txtRejectReason.Text = "";
        }

        private void ShowMessage(string text, bool success)
        {
            lblMessage.Text = text;
            lblMessage.CssClass = "d-block mb-4 fw-semibold " + (success ? "text-success" : "text-danger");
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            ResetAll();
            gvs.PageIndex = 0;              // back to page 1 of the results
            BindRequestData();
        }
        protected void gvs_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            ResetAll();
            gvs.PageIndex = e.NewPageIndex;
            BindRequestData();
        }

        protected void gvs_SelectedIndexChanged(object sender, EventArgs e)
        {
            string id = gvs.DataKeys[gvs.SelectedIndex].Value.ToString();

            int row = gvs.SelectedIndex;
            ResetAll();
            gvs.SelectedIndex = row;

            LoadRequest(id);
        }

        private void LoadRequest(string id)
        {
            using(SqlConnection con = new SqlConnection(_conString))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"SELECT r.*, t.TypeName, u.FirstName, u.LastName, u.Email, u.Phone
                    FROM SurrenderRequests r
                    INNER JOIN PetTypes t ON r.PetTypeID = t.PetTypeID
                    INNER JOIN Users u ON r.OwnerID = u.UserID
                    WHERE r.RequestID = @id";
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    hfRequestId.Value = id;
                    string petName = dr["PetName"].ToString();
                    string status = dr["Status"].ToString();
                    int age = Convert.ToInt32(dr["Age"]);
                    string ageText = (age == 0) ? "Under 1 year" : (age == 1) ? "1 year" : age + " years";

                    litTitle.Text = "Request #" + id + ": " + petName;
                    imgReview.ImageUrl = "~/Assets/public/img/happypaws/" + dr["PhotoPath"].ToString();
                    imgReview.AlternateText = petName;
                    litPet.Text = petName + " · " + dr["TypeName"] + " · " + dr["Breed"] + " · " + ageText + " · "
                        + dr["Gender"] + " · " + dr["Size"] + " · Vaccinated: "
                        + (Convert.ToBoolean(dr["Vaccinated"]) ? "Yes" : "No") + " · " + dr["Temperament"];
                    litOther.Text = dr["OtherDetails"].ToString();
                    litReason.Text = dr["MainReason"].ToString() + ".";
                    litReasonDetails.Text = dr["ReasonDetails"].ToString();
                    litOwner.Text = dr["FirstName"] + " " + dr["LastName"] + " · " + dr["Email"] + " · " + dr["Phone"];

                    // Pending: show the two forms. Already decided: show the result only.
                    pnlDecision.Visible = (status == "Pending");
                    pnlDecided.Visible = (status != "Pending");

                    litDecision.Text = "This request is " + status + ".";
                    // A date column can be NULL, so check before converting it
                    if (status == "Approved" && dr["DropOffDate"] != DBNull.Value)
                    {
                        litDecision.Text += " Drop-off: " + Convert.ToDateTime(dr["DropOffDate"]).ToString("dd MMM yyyy")
                            + ", " + dr["DropOffPlace"] + " (" + dr["DropOffStatus"] + ").";
                    }
                    if (status == "Rejected")
                    {
                        litDecision.Text += " Reason: " + dr["AdminComments"];
                    }
                    pnlReview.Visible = true;
                }
            }
        }

        // Accept
        protected void btnAccept_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            // Turn the text into a real date and a real time
            DateTime date;
            TimeSpan time;
            if (!DateTime.TryParse(txtDropOffDate.Text, out date) || !TimeSpan.TryParse(txtDropOffTime.Text, out time))
            {
                lblDropOffError.Text = "Please enter a valid date and time.";
                return;
            }
            // date + time = the exact moment; it can't be in the past
            if (date.Date + time <= DateTime.Now)
            {
                lblDropOffError.Text = "The drop-off must be in the future.";
                return;
            }

            Boolean IsUpdated = false;
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;
            // AND Status = 'Pending' : a request can only be decided once
            cmd.CommandText = @"UPDATE SurrenderRequests
                SET Status = 'Approved', DropOffStatus = 'Scheduled',
                    DropOffDate = @date, DropOffTime = @time, DropOffPlace = @place, Remarks = @remarks,
                    ReviewedBy = @admin, ReviewDate = GETDATE()
                WHERE RequestID = @id AND Status = 'Pending'";
            cmd.Parameters.AddWithValue("@date", date.Date);
            cmd.Parameters.AddWithValue("@time", time);
            cmd.Parameters.AddWithValue("@place", txtDropOffPlace.Text.Trim());
            // Optional box: store NULL when it is empty
            if (txtInstructions.Text.Trim() == "")
                cmd.Parameters.AddWithValue("@remarks", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@remarks", txtInstructions.Text.Trim());
            cmd.Parameters.AddWithValue("@admin", Session["userid"]);
            cmd.Parameters.AddWithValue("@id", hfRequestId.Value);
            using (con)
            {
                con.Open();
                IsUpdated = cmd.ExecuteNonQuery() > 0;
            }

            if (IsUpdated)
                ShowMessage("Request #" + hfRequestId.Value + " accepted.", true);
            else
                ShowMessage("This request was already decided.", false);

            ResetAll();
            BindRequestData();
        }
        protected void btnReject_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            Boolean IsUpdated = false;
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;
            // AdminComments is what the owner reads in My Requests
            cmd.CommandText = @"UPDATE SurrenderRequests
                SET Status = 'Rejected', AdminComments = @reason,
                    ReviewedBy = @admin, ReviewDate = GETDATE()
                WHERE RequestID = @id AND Status = 'Pending'";
            cmd.Parameters.AddWithValue("@reason", txtRejectReason.Text.Trim());
            cmd.Parameters.AddWithValue("@admin", Session["userid"]);
            cmd.Parameters.AddWithValue("@id", hfRequestId.Value);
            using (con)
            {
                con.Open();
                IsUpdated = cmd.ExecuteNonQuery() > 0;
            }

            if (IsUpdated)
                ShowMessage("Request #" + hfRequestId.Value + " rejected.", true);
            else
                ShowMessage("This request was already decided.", false);

            ResetAll();
            BindRequestData();
        }
    }
}