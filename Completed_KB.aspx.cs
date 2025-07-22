using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Project_Survey
{

    public partial class Completed_KB : System.Web.UI.Page
    {
        public string priceAmount;
        public string redirecturl;
        public int intPosition=0;
        public string strAmt;
        public string strMsg_Pre = "Tahniah! Anda Menang Voucher";
        public string strMsg_Post = "Anda akan menerima  Shopee Voucher Dalam masa 24-48jam!!";
        protected void Page_Load(object sender, EventArgs e)
        {

            string strPosition = Common.GetString(Session["Position"]);
            strAmt = Common.GetString(Session["Amt"]);

            if ( strAmt == "RM 0")
            {
                strMsg_Pre = "";
                strMsg_Post = "PLEASE TRY AGAIN!";
            }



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
               " { 'label': 'RM 0', 'value': 0, 'question': 'What CSS property is used for specifying the area between the content and its border?' }, " +
               " { 'label': 'RM 2', 'value': 1, 'question': 'What CSS property is used for specifying the area between the content and its border?' }, " +
               " { 'label': 'RM 3', 'value': 2, 'question': 'What CSS property is used for changing the font?' }," +
               " { 'label': 'RM 5', 'value': 3, 'question': 'What CSS property is used for changing the color of text?' }," +

               " { 'label': 'RM 10', 'value': 4, 'question': 'What CSS property is used for specifying the area between the content and its border?' }, " +
               " { 'label': 'RM 50', 'value': 5, 'question': 'What CSS property is used for specifying the area between the content and its border?' }, " +
               " { 'label': 'RM 120', 'value': 6, 'question': 'What CSS property is used for changing the font?' }," +

               " { 'label': 'RM 0', 'value': 7, 'question': 'What CSS property is used for specifying the area between the content and its border?' }, " +
               " { 'label': 'RM 2', 'value': 8, 'question': 'What CSS property is used for specifying the area between the content and its border?' }, " +
               " { 'label': 'RM 3', 'value': 9, 'question': 'What CSS property is used for changing the font?' }," +
               " { 'label': 'RM 5', 'value': 10, 'question': 'What CSS property is used for changing the color of text?' }," +

               " { 'label': 'RM 10', 'value': 11, 'question': 'What CSS property is used for specifying the area between the content and its border?' }, " +
               " { 'label': 'RM 50', 'value': 12, 'question': 'What CSS property is used for specifying the area between the content and its border?' }, " +
               " { 'label': 'RM 120', 'value': 13, 'question': 'What CSS property is used for changing the font?' }," +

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
            redirecturl = "Survey_KB?PROJECT_ID=4&ID=" + strOutletID;







        }


    }
}