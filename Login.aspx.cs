using Project_Survey;
using System;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Services;

namespace Survey
{
    public partial class Login : System.Web.UI.Page
    {
        // Static login credentials
        //private const string USERNAME = "admin";
        //private const string strProject_ID = "4";
        //private const string PASSWORD = "123456";
        //private const string USER_ID = "2001";
        //private string strTAC = "123456";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                
                if (Request.Cookies["LoginCookie"] != null)
                {
                    //string username = Request.Cookies["LoginCookie"]["Username"];
                    //string password = Request.Cookies["LoginCookie"]["Password"];
                    //string userId = Request.Cookies["LoginCookie"]["UserId"]; 

                    //if (1==1)
                    //{
                    //    Session["UserId"] = userId;
                    //    Response.Redirect("Receipt.aspx");
                    //}
                }
                string strProject_ID = Request.QueryString["PROJECT_ID"];
                string strStore_CD = Request.QueryString["STORE_CD"];
                if (strStore_CD != null && strProject_ID != null)
                {
                    Session["STORE_CD"] = strStore_CD;
                    Session["PROJECT_ID"] = strProject_ID;
                    txtStoreCode.Text = Common.GetString(Session["STORE_CD"]);
                }
                    
                //txtMobileNo.Text = Common.GetString(Session["USER_ID"]);

            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string inputStore_Code = txtStoreCode.Text.Trim();
            string inputUserID = txtMobileNo.Text.Trim();

            // Set your desired values here
            string projectId = "4";
            string storeCd = "1334";

            // Set cookies and session as needed
            HttpCookie loginCookie = new HttpCookie("LoginCookie");
            loginCookie["UserId"] = inputUserID;
            loginCookie["StoreCD"] = storeCd;
            loginCookie["ProjectID"] = projectId;
            loginCookie.Expires = DateTime.Now.AddDays(3);
            Response.Cookies.Add(loginCookie);

            Session["USER_ID"] = inputUserID;
            Session["STORE_CD"] = storeCd;

            // Redirect with query parameters
            Response.Redirect($"/Receipt?PROJECT_ID={projectId}&STORE_CD={storeCd}");
        }
      
    }
}
