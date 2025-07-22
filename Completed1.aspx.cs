using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Project_Survey
{
    public partial class Completed1 : System.Web.UI.Page
    {
        
        protected void Page_Load(object sender, EventArgs e)
        {
            pnlCoupon.Visible = true;
            lblCoupon.Text = "AXSK123";
            if (Request.QueryString["cid"]!=null)
            {
                lblAmount.Text = "100$";
                pnlCoupon.Visible = false;
                pnlMsg.Visible = true;
                   
            }
            Session.Clear();
        }

         
    }
}