using Project_Survey.DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Project_Survey
{

    public partial class ReceiptDltView : System.Web.UI.Page
    {
        
        private string strProject_ID = "";
        private string strSurvey_ID = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            
 
            strProject_ID = Request.QueryString["PROJECT_ID"];
            strSurvey_ID = Request.QueryString["SURVEY_ID"];
           

            if (!IsPostBack)
            {
                DataTable dt = DAL.Survey.Get_Survey_Dtl(strProject_ID, strSurvey_ID);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0]; // Read the first row

                    txtReceipt_No.Text = Common.GetString(row["RECEIPT_NO"]);
                    txtDHQtyPack.Text = Common.GetString(row["QTY_DH"]);

                    txtReceipt_No_Actual.Text=Common.GetString(row["RECEIPT_NO_ACTUAL"]);
                    txtQty_DH_Actual.Text = Common.GetString(row["QTY_DH_ACTUAL"]);

                    if (Common.GetString(row["SURVEY_STATUS"]) == "Approved") { rdoAccept.Checked = true; }
                    if (Common.GetString(row["SURVEY_STATUS"]) == "Rejected") { rdoReject.Checked = true; }

                    ddlRejectReason.SelectedValue = Common.GetString(row["REASON"]);
                    txtOtherReason.Text = Common.GetString(row["REMARKS"]);


                    byte[] image = (byte[])row["IMG"];

                    string base64String = Convert.ToBase64String(image);
                    previewImg.ImageUrl = "data:image/jpeg;base64," + base64String;

                }

            }
                //Get From Session//
                if ( Session["STORE_CD"] != null && Session["PROJECT_ID"] != null)
            {
                txtStore_Code.Text = Session["STORE_CD"].ToString();
            }
            else
            {
                //Response.Redirect("AdminLogin.aspx");
                //Response.Redirect("Invalid.aspx");
            }
 
            //CheckAdminSession(); //if no info then goto login page

             
            


        }



         

         
         
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            if (Request.Cookies != null)
            {
                ClearCookies();
            }

            Response.Redirect("Login.aspx?PROJECT_ID=" + Common.GetString(Session["PROJECT_ID"]) + "&STORE_CD=" + Common.GetString(Session["STORE_CD"]));
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {

            Response.Redirect("Receipt.aspx?PROJECT_ID=" + Common.GetString(Session["PROJECT_ID"]) + "&STORE_CD=" + Common.GetString(Session["STORE_CD"]));
            //Response.Redirect("Login.aspx");
        }
        private void ClearCookies()
        {
            if (Request.Cookies != null)
            {
                foreach (string cookieName in Request.Cookies.AllKeys)
                {
                    HttpCookie cookie = new HttpCookie(cookieName);
                    cookie.Expires = DateTime.Now.AddDays(-1);
                    Response.Cookies.Add(cookie);
                }
            }
        }
        //private void CheckAdminSession()
        //{
        //    if (Session["AdminUser"] != null)
        //    {
        //        string userId = Session["AdminUser"].ToString();
        //        if (!string.IsNullOrEmpty(userId))
        //        {
        //            lblUserLoginId.Text = "Admin Login ID: " + userId;
        //        }
        //        else
        //        {
        //            Session["AdminUser"] = "";
        //            Response.Redirect("AdminLogin.aspx");
        //        }
        //    }
        //    else
        //    {
        //        Response.Redirect("AdminLogin.aspx");
        //        //Response.Redirect("Login.aspx"); 
        //    }
        //}


    }

}