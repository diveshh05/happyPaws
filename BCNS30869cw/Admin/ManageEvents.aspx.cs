using System;
using System.Data;                  
using System.Data.SqlClient;        
using System.IO;                    
using System.Web.Configuration;     
using System.Web.UI.WebControls;

namespace BCNS30869cw.Admin
{
    public partial class ManageEvents : System.Web.UI.Page
    {
        private string _conString = WebConfigurationManager.ConnectionStrings["HappyPawsCs"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindEventData();
            }
        }

        // fill the grid view with all events
        private void BindEventData()
        {
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"SELECT EventID, Title, Category, EventDate, Location, PhotoPath,
                    CONVERT(VARCHAR(5), StartTime, 108) + ' - ' + CONVERT(VARCHAR(5), EndTime, 108) AS TimeText
                FROM Events ORDER BY EventDate DESC";

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            using (da)
            {
                da.Fill(dt);
            }
            gvs.DataSource = dt;
            gvs.DataBind();
        }

        protected void gvs_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvs.PageIndex = e.NewPageIndex;
            BindEventData();
        }

        // select: load the chosen event into the form
        protected void gvs_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            txtEventId.Text = gvs.DataKeys[gvs.SelectedIndex].Value.ToString();

            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "SELECT * FROM Events WHERE EventID = @id";
            cmd.Parameters.AddWithValue("@id", txtEventId.Text);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                txtTitle.Text = dr["Title"].ToString();
                ddlCategory.SelectedValue = dr["Category"].ToString();
                txtDate.Text = Convert.ToDateTime(dr["EventDate"]).ToString("yyyy-MM-dd");
                txtStartTime.Text = ((TimeSpan)dr["StartTime"]).ToString(@"hh\:mm");
                txtEndTime.Text = ((TimeSpan)dr["EndTime"]).ToString(@"hh\:mm");
                txtLocation.Text = dr["Location"].ToString();
                txtDescription.Text = dr["Description"].ToString();
            }
            con.Close();

            btnInsert.Visible = false;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            ResetAll();
        }
        private void ResetAll()
        {
            btnInsert.Visible = true;
            gvs.SelectedIndex = -1;
            txtEventId.Text = "";
            txtTitle.Text = "";
            ddlCategory.SelectedIndex = 0;
            txtDate.Text = "";
            txtStartTime.Text = "";
            txtEndTime.Text = "";
            txtLocation.Text = "";
            txtDescription.Text = "";
        }

        //Check the file format before uploading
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

        // Save the upload photo
        private string SavePhoto()
        {
            if (!CheckFileType(fuPhoto.FileName))
            {
                lblMsg.Text = "Only JPG or PNG Images are allowed.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return null;
            }
            if(fuPhoto.PostedFile.ContentLength > 4 * 1024 * 1024)
            {
                lblMsg.Text = "The file size should be smaller than 4MB";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return null;
            }

            string filen = "event-" + Guid.NewGuid().ToString("N") + Path.GetExtension(fuPhoto.FileName).ToLower();
            fuPhoto.PostedFile.SaveAs(Server.MapPath("~/Assets/public/img/happypaws") + filen);
            return filen;
        }

        // Server checks shared by Insert and Update
        private bool ReadDateAndTimes(out DateTime date, out TimeSpan start, out TimeSpan end)
        {
            bool ok = DateTime.TryParse(txtDate.Text, out date) & TimeSpan.TryParse(txtStartTime.Text, out start)
                & TimeSpan.TryParse(txtEndTime.Text, out end);
            
            if(!ok || end <= start)
            {
                lblMsg.Text = "Please check the date and time (the end time must be after the start time).";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            return true;
        }
        

        // Insert a new event:

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            DateTime date; 
            TimeSpan start, end;
            if (!ReadDateAndTimes(out date, out start, out end)) return;

            if (!fuPhoto.HasFile)
            {
                lblMsg.Text = "Please select a photo for the event.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            string filen = SavePhoto();
            if(filen == null) return;

            Boolean IsAdded = false;
            String Title = txtTitle.Text.Trim();
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO Events (AdminID, Title, Category, EventDate, StartTime, EndTime, Location, Description, PhotoPath)
                                VALUES (@admin, @title, @cat, @date, @start, @end, @loc, @desc, @photo)";

            cmd.Parameters.AddWithValue("@admin", Session["userid"]);
            cmd.Parameters.AddWithValue("@title", Title);
            cmd.Parameters.AddWithValue("@cat", ddlCategory.SelectedValue);
            cmd.Parameters.AddWithValue("@date", date);
            cmd.Parameters.AddWithValue("@start", start);
            cmd.Parameters.AddWithValue("@end", end);
            cmd.Parameters.AddWithValue("@loc", txtLocation.Text.Trim());
            cmd.Parameters.AddWithValue("@desc", txtDescription.Text.Trim());
            cmd.Parameters.AddWithValue("@photo", filen);
            cmd.Connection = con;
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
                lblMsg.Text = Title + " posted successfully.";
                lblMsg.ForeColor = System.Drawing.Color.Green;
                BindEventData();
            }
            else
            {
                lblMsg.Text = "Error while posting " + Title + ".";
                lblMsg.ForeColor = System.Drawing.Color.Red;
            }
            ResetAll();
        }

        // Update the selected evvent

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEventId.Text))
            {
                lblMsg.Text = "Please select an event to update.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }
            if(!Page.IsValid) return;

            DateTime date; 
            TimeSpan start, end;
            if (!ReadDateAndTimes(out date, out start, out end)) return;

            object photo = DBNull.Value;
            if (fuPhoto.HasFile)
            {
                string filen = SavePhoto();
                if(filen == null) return;
                photo = filen;
            }

            Boolean IsUpdated = false;
            int EventID = Convert.ToInt32(txtEventId.Text);
            String Title = txtTitle.Text.Trim();
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"UPDATE Events SET Title = @title, Category = @cat, EventDate = @date,
                    StartTime = @start, EndTime = @end, Location = @loc, Description = @desc,
                    PhotoPath = COALESCE(@photo, PhotoPath)
                WHERE EventID = @id";
            cmd.Parameters.AddWithValue("@id", EventID);
            cmd.Parameters.AddWithValue("@title", Title);
            cmd.Parameters.AddWithValue("@cat", ddlCategory.SelectedValue);
            cmd.Parameters.AddWithValue("@date", date);
            cmd.Parameters.AddWithValue("@start", start);
            cmd.Parameters.AddWithValue("@end", end);
            cmd.Parameters.AddWithValue("@loc", txtLocation.Text.Trim());
            cmd.Parameters.AddWithValue("@desc", txtDescription.Text.Trim());
            cmd.Parameters.Add("@photo", SqlDbType.NVarChar, 255).Value = photo;
            cmd.Connection = con;

            try
            {
                con.Open();
                IsUpdated = cmd.ExecuteNonQuery() > 0;
            }
            catch (SqlException)
            {
                IsUpdated = false;
            }
            finally
            {
                con.Close();
            }

            if (IsUpdated)
            {
                lblMsg.Text = Title + " updated successfully.";
                lblMsg.ForeColor = System.Drawing.Color.Green;
                BindEventData();
            }
            else
            {
                lblMsg.Text = "Error while updating " + Title + ".";
                lblMsg.ForeColor = System.Drawing.Color.Red;
            }
            ResetAll();
        }

        // Delete the selected event

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEventId.Text))
            {
                lblMsg.Text = "Please select an event to delete.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            Boolean IsDeleted = false;
            int EventID = Convert.ToInt32(txtEventId.Text);
            String Title = txtTitle.Text.Trim();
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "DELETE FROM Events WHERE EventID = @id";
            cmd.Parameters.AddWithValue("@id", EventID);
            cmd.Connection = con;
            con.Open();
            IsDeleted = cmd.ExecuteNonQuery() > 0;
            con.Close();

            if (IsDeleted)
            {
                lblMsg.Text = Title + " deleted successfully!";
                lblMsg.ForeColor = System.Drawing.Color.Green;
                BindEventData();
            }
            else
            {
                lblMsg.Text = "Error while deleting " + Title + ".";
                lblMsg.ForeColor = System.Drawing.Color.Red;
            }
            ResetAll();
        }
    }
}