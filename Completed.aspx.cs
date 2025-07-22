using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Project_Survey
{

    public partial class Completed : System.Web.UI.Page
    {
        public string priceAmount;
        public string redirecturl;
        public int intPosition=0;
        public string strAmt;
        protected void Page_Load(object sender, EventArgs e)
        {

            string strPosition = Common.GetString(Session["Position"]);
            strAmt = Common.GetString(Session["Amt"]);

            if (strPosition == "")
            {
                //Display Invalid Panel
                // Show invalid action ....
                pnlCoupon.Visible = false;
                pnlMsg.Visible = false;
                pnlInvalid.Visible = true;
            }
            else
            {
                int.TryParse(strPosition, out intPosition);

                //Display wheel//
                priceAmount = " [ " +
               " { 'label': 'RM 0.5', 'value': 0, 'question': 'What CSS property is used for specifying the area between the content and its border?' }, " +
               " { 'label': 'RM 1', 'value': 1, 'question': 'What CSS property is used for specifying the area between the content and its border?' }, " +
               " { 'label': 'RM 2', 'value': 2, 'question': 'What CSS property is used for changing the font?' }," +
               " { 'label': 'RM 5', 'value': 3, 'question': 'What CSS property is used for changing the color of text?' }," +
               " { 'label': 'RM 8', 'value': 4, 'question': 'What CSS property is used for changing the boldness of text?' }," +
               " { 'label': 'RM 10', 'value': 5, 'question': 'What CSS property is used for changing the size of text?' }, " +
               " { 'label': 'RM 25', 'value': 6, 'question': 'What CSS property is used for changing the background color of a box?' }, " +
               " { 'label': 'RM 30', 'value': 7, 'question': 'Which word is used for specifying an HTML tag that is inside another tag?' }," +
               " { 'label': 'RM 50', 'value': 8, 'question': 'Which side of the box is the third number in: margin:1px 1px 1px 1px; ?' }, " +
               " { 'label': 'RM 70', 'value': 9, 'question': 'What are the fonts that don,t have serifs at the ends of letters called ? ' }, " +
               " { 'label': 'RM 100', 'value': 10, 'question': 'With CSS selectors, what character prefix should one use to specify a class?' }," +
               " { 'label': 'RM 150', 'value': 11, 'question': 'With CSS selectors, what character prefix should one use to specify a class?' }," +
               " { 'label': 'RM 200', 'value': 12, 'question': 'With CSS selectors, what character prefix should one use to specify a class?' }," +
               " { 'label': 'RM 250', 'value': 13, 'question': 'With CSS selectors, what character prefix should one use to specify a class?' }," +
                "]";
                pnlCoupon.Visible = true;

                if (Request.QueryString["cid"] != null  )// Spin Lock
                {
                    lblAmount.Text = strAmt;
                    pnlCoupon.Visible = false;
                    pnlMsg.Visible = true;
                    pnlInvalid.Visible = false;
                    Session.Clear();

                }
                

                }
            //Redirect to this url
            string strOutletID = Common.GetString(Session["ID"]) ;
            redirecturl = "Survey_SG?PROJECT_ID=3&ID=" + strOutletID;







        }


    }
}