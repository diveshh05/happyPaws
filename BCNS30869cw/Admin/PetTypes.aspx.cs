using System;
using System.Data;                    // CommandType, DataTable
using System.Data.SqlClient;          // SqlConnection, SqlCommand, SqlDataAdapter, SqlException
using System.Web.Configuration;       // WebConfigurationManager (reads Web.config)
using System.Web.UI.WebControls;      // Label, GridViewPageEventArgs

namespace BCNS30869cw.Admin
{
    public partial class PetTypes : System.Web.UI.Page
    {
        // The connection string from Web.config, used by every method below
        private string _conString = WebConfigurationManager.ConnectionStrings["HappyPawsCS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // First visit only: fill the GridView
            // (on button clicks the GridView keeps its rows by itself)
            if (!Page.IsPostBack)
            {
                BindPetTypeData();
            }
        }

        // ---------- Fill the GridView with all pet types (Week 10 Task 3) ----------
        private void BindPetTypeData()
        {
            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.Text;
            // Each type + how many pets use it (a sub-query that counts the pets of that type)
            cmd.CommandText = @"SELECT t.PetTypeID, t.TypeName, t.Description,
                                (SELECT COUNT(*) FROM Pets p WHERE p.PetTypeID = t.PetTypeID) AS PetCount
                                FROM PetTypes t ORDER BY t.TypeName";
            // The adapter opens the connection, runs the SELECT and closes it again
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            // Create a DataTable: a table in memory that will hold the rows
            DataTable dt = new DataTable();
            using (da)
            {
                // Populate the DataTable with the result of the SELECT
                da.Fill(dt);
            }
            // Set the DataTable as the DataSource, then DataBind() draws the rows
            gvs.DataSource = dt;
            gvs.DataBind();
        }

        // ---------- Paging: show page 2, 3… of the GridView ----------
        protected void gvs_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            // e.NewPageIndex = the page number the admin clicked
            gvs.PageIndex = e.NewPageIndex;
            BindPetTypeData();
        }

        // ---------- Select: read data from the GridView and fill the form ----------
        protected void gvs_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            // The primary key of the selected row (from DataKeyNames="PetTypeID")
            txtPetTypeId.Text = gvs.DataKeys[gvs.SelectedIndex].Value.ToString();
            // FindControl finds the Label in the selected row; (Label) tells C# its type
            txtTypeName.Text = ((Label)gvs.SelectedRow.FindControl("lblPetTypeName")).Text;
            // The description is a BoundField: column 2 of the row.
            // HtmlDecode turns codes like &amp; back into &, and &nbsp; (empty cell) into a space
            txtDescription.Text = Server.HtmlDecode(gvs.SelectedRow.Cells[2].Text).Trim();
            // Hide Insert during update/delete
            btnInsert.Visible = false;
        }

        // ---------- Cancel: clear the form ----------
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            ResetAll();
        }

        private void ResetAll()
        {
            btnInsert.Visible = true;     // Insert is shown again
            gvs.SelectedIndex = -1;       // -1 = no row selected in the GridView
            txtPetTypeId.Text = "";
            txtTypeName.Text = "";
            txtDescription.Text = "";
        }

        // ---------- Insert a new pet type (Week 10 Task 5) ----------
        protected void btnInsert_Click(object sender, EventArgs e)
        {
            // Run the validators again on the server
            if (!Page.IsValid) return;

            Boolean IsAdded = false;
            // Trim() removes spaces at the start and end of the name
            String TypeName = txtTypeName.Text.Trim();

            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;
            // INSERT with parameters (@name, @desc) to prevent SQL injection
            cmd.CommandText = "INSERT INTO PetTypes (TypeName, Description) VALUES (@name, @desc)";
            cmd.Parameters.AddWithValue("@name", TypeName);
            cmd.Parameters.AddWithValue("@desc", txtDescription.Text.Trim());
            cmd.Connection = con;
            try
            {
                con.Open();
                // ExecuteNonQuery returns how many rows were inserted; > 0 means success
                IsAdded = cmd.ExecuteNonQuery() > 0;
            }
            catch (SqlException)
            {
                // The database refused it, e.g. the name already exists (UNIQUE)
                IsAdded = false;
            }
            finally
            {
                // finally always runs, success or error: the connection is always closed
                con.Close();
            }

            if (IsAdded)
            {
                lblMsg.Text = TypeName + " added successfully!";
                lblMsg.ForeColor = System.Drawing.Color.Green;
                // Refresh the GridView to show the new row
                BindPetTypeData();
            }
            else
            {
                lblMsg.Text = "Error while adding " + TypeName + ". This name may already exist.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
            }
            ResetAll();
        }

        // ---------- Update the selected pet type (Week 10 Task 6) ----------
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            // Check whether a row was selected (the ID textbox is empty otherwise)
            if (string.IsNullOrWhiteSpace(txtPetTypeId.Text))
            {
                lblMsg.Text = "Please select a record to update";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }
            if (!Page.IsValid) return;

            Boolean IsUpdated = false;
            // Convert the ID text ("5") into a number (5)
            int TypeID = Convert.ToInt32(txtPetTypeId.Text);
            String TypeName = txtTypeName.Text.Trim();

            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;
            // UPDATE only the row with this ID
            cmd.CommandText = "UPDATE PetTypes SET TypeName = @name, Description = @desc WHERE PetTypeID = @id";
            cmd.Parameters.AddWithValue("@id", TypeID);
            cmd.Parameters.AddWithValue("@name", TypeName);
            cmd.Parameters.AddWithValue("@desc", txtDescription.Text.Trim());
            cmd.Connection = con;
            try
            {
                con.Open();
                IsUpdated = cmd.ExecuteNonQuery() > 0;
            }
            catch (SqlException)
            {
                // e.g. renamed to a name that already exists
                IsUpdated = false;
            }
            finally
            {
                con.Close();
            }

            if (IsUpdated)
            {
                lblMsg.Text = TypeName + " updated successfully!";
                lblMsg.ForeColor = System.Drawing.Color.Green;
                BindPetTypeData();
            }
            else
            {
                lblMsg.Text = "Error while updating " + TypeName + ". This name may already exist.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
            }
            ResetAll();
        }

        // ---------- Delete the selected pet type (Week 10 Task 7) ----------
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPetTypeId.Text))
            {
                lblMsg.Text = "Please select a record to delete";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            Boolean IsDeleted = false;
            int TypeID = Convert.ToInt32(txtPetTypeId.Text);
            String TypeName = txtTypeName.Text.Trim();

            SqlConnection con = new SqlConnection(_conString);
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "DELETE FROM PetTypes WHERE PetTypeID = @id";
            cmd.Parameters.AddWithValue("@id", TypeID);
            cmd.Connection = con;
            try
            {
                con.Open();
                IsDeleted = cmd.ExecuteNonQuery() > 0;
            }
            catch (SqlException)
            {
                // The FOREIGN KEYS refuse the delete when pets or requests still use this type
                IsDeleted = false;
            }
            finally
            {
                con.Close();
            }

            if (IsDeleted)
            {
                lblMsg.Text = TypeName + " deleted successfully!";
                lblMsg.ForeColor = System.Drawing.Color.Green;
                BindPetTypeData();
            }
            else
            {
                lblMsg.Text = TypeName + " cannot be deleted because pets or surrender requests use it.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
            }
            ResetAll();
        }
    }
}