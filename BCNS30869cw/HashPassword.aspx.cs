using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BCNS30869cw
{
    public partial class HashPassword : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnHash_Click(object sender, EventArgs e)
        {
            string password = txtPassword.Text;
            string hashed = PasswordHelper.HashPassword(password);
            lblResult.Text = "Hashed password: " + hashed;
        }
    }
}