using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Survey
{
    public partial class Submitted : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            CheckUserIdInCookie();
            
        }
        private void CheckUserIdInCookie()
        {
            if (Request.Cookies["LoginCookie"] != null)
            {
                string userId = Request.Cookies["LoginCookie"]["UserId"];
                if (!string.IsNullOrEmpty(userId))
                {
                    //lblUserLoginId.Text = "User Login ID: " + userId;
                }
                else
                {
                    ClearCookies();
                   // Response.Redirect("Login.aspx");
                }
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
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

        protected void btnSubmitNew_Click(object sender, EventArgs e)
        {
            if (Session["PROJECT_ID"] != null && Session["STORE_CD"] != null)
            {
                string strProject_ID = Session["PROJECT_ID"].ToString();
                string strStore_CD = Session["STORE_CD"].ToString();
                string strMobile_No = Session["USER_ID"].ToString();
                Response.Redirect("Receipt.aspx?PROJECT_ID=" + strProject_ID + "&STORE_CD=" + strStore_CD );
            }
            
        }

        protected void btnViewHistory_Click(object sender, EventArgs e)
        {
            Response.Redirect("History.aspx");
        }
    }
}