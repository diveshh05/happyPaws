using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BCNS30869cw.Controls
{
    public partial class Logincrtl : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        public string UserName
        {
            get { return txtUsername.Text; }
            set { txtUsername.Text = value; }
        }
        public string Password
        {
            get { return txtPassword.Text; }
            set { txtPassword.Attributes["value"] = value; }
        }
        public bool chkRememberMe
        {
            get { return chkremem.Checked; }
            set { chkremem.Checked = value; }
        }
        public string ValidationGroup
        {
            set
            {
                rfvUsername.ValidationGroup = value;
                revUsername.ValidationGroup = value;
                rfvPassword.ValidationGroup = value;
            }
        }
    }
}