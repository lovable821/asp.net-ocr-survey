using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.UI.HtmlControls;
using Project_Survey;

namespace Survey
{
    public partial class History : System.Web.UI.Page
    {
        public decimal grandTotal;
        protected void Page_Load(object sender, EventArgs e)
        {
            grandTotal = 0;
            if (Session["USER_ID"] == null)
            {
                CheckUserIdInCookie(); //if no info then goto login page
            }
            BindData(); 
        }

        private void BindData()
        {
            if (Session["PROJECT_ID"]!=null && Session["STORE_CD"]!=null)
            {
                string strProject_ID = Constant.cProject_ID;
                string strStore_CD=Session["STORE_CD"].ToString();
                string strMobile_No= Session["USER_ID"].ToString();
                DataTable dt = Project_Survey.DAL.Survey.Get_List(strProject_ID, strStore_CD,strMobile_No);
                gvData.DataSource = dt;
                gvData.DataBind();
            }
            
            
            

             
            //dt.Columns.Add("Date");
            //dt.Columns.Add("ReceiptNo");
            //dt.Columns.Add("TotalQuantity");
            //dt.Columns.Add("Status");

            //// Sample data
            //dt.Rows.Add("2025-03-01", "REC-1001", "12", "Completed");
            //dt.Rows.Add("2025-03-02", "REC-1002", "5", "Pending");
            //dt.Rows.Add("2025-03-03", "REC-1003", "8", "Failed");
            //dt.Rows.Add("2025-03-04", "REC-1004", "15", "Completed");
            //dt.Rows.Add("2025-03-05", "REC-1005", "20", "Processing");
            //dt.Rows.Add("2025-03-06", "REC-1006", "10", "Pending");
            //dt.Rows.Add("2025-03-07", "REC-1007", "7", "Completed");
            //dt.Rows.Add("2025-03-08", "REC-1008", "18", "Failed");
            //dt.Rows.Add("2025-03-09", "REC-1009", "9", "Processing");
            //dt.Rows.Add("2025-03-10", "REC-1010", "6", "Pending");
            //dt.Rows.Add("2025-03-11", "REC-1011", "11", "Completed");
            //dt.Rows.Add("2025-03-12", "REC-1012", "14", "Failed");
            //dt.Rows.Add("2025-03-13", "REC-1013", "16", "Processing");
            //dt.Rows.Add("2025-03-14", "REC-1014", "13", "Completed");
            //dt.Rows.Add("2025-03-15", "REC-1015", "4", "Pending");
            //dt.Rows.Add("2025-03-16", "REC-1016", "22", "Completed");
            //dt.Rows.Add("2025-03-17", "REC-1017", "19", "Failed");
            //dt.Rows.Add("2025-03-18", "REC-1018", "21", "Processing");
            //dt.Rows.Add("2025-03-19", "REC-1019", "8", "Pending");
            //dt.Rows.Add("2025-03-20", "REC-1020", "17", "Completed");
            
        }


        protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string status = DataBinder.Eval(e.Row.DataItem, "SURVEY_STATUS").ToString();
                var statusBadge = (System.Web.UI.WebControls.Label)e.Row.FindControl("statusBadge");


                object qtyObj = DataBinder.Eval(e.Row.DataItem, "QTY_ACTUAL_TOTAL");
                if (qtyObj != DBNull.Value && qtyObj != null)
                {
                    grandTotal += Convert.ToDecimal(qtyObj);
                }
                lblGrandTotal.Text = "Grand Total (Approved): " + grandTotal.ToString();

                if (statusBadge != null)
                {
                    // Set badge color based on status
                    switch (status)
                    {
                        case "Approved":
                            statusBadge.CssClass = "badge bg-success";
                            break;
                        case "Pending":
                            statusBadge.CssClass = "badge bg-warning text-dark";
                            break;
                        case "Rejected":
                            statusBadge.CssClass = "badge bg-danger";
                            break;
                        //case "Processing":
                        //    statusBadge.CssClass = "badge bg-info text-dark";
                        //    break;
                    }
                }
            }
        }

        protected void gvData_DataBound(object sender, EventArgs e)
        {

        }
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            if (Request.Cookies != null)
            {
                ClearCookies();
            }

            Response.Redirect("Login.aspx?PROJECT_ID=" + Common.GetString(Session["PROJECT_ID"]) + "&STORE_CD=" + Common.GetString(Session["STORE_CD"]));
            //Response.Redirect("Login.aspx");
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            if (Session["USER_ID"] == null)
            {
                CheckUserIdInCookie(); //if no info then goto login page
            }
            Response.Redirect("Receipt.aspx?PROJECT_ID=" + Common.GetString(Session["PROJECT_ID"]) + "&STORE_CD=" + Common.GetString(Session["STORE_CD"]));
            //Response.Redirect("Login.aspx");
        }

        private void CheckUserIdInCookie()
        {
            if (Request.Cookies["LoginCookie"] != null)
            {
                string userId = Request.Cookies["LoginCookie"]["UserId"];
                string StoreCD = Request.Cookies["LoginCookie"]["StoreCD"];
                string ProjectID = Request.Cookies["LoginCookie"]["ProjectID"];
                if (!string.IsNullOrEmpty(userId))
                {
                    Session["USER_ID"] = userId;
                    Session["STORE_CD"] = StoreCD;
                    Session["PROJECT_ID"] = ProjectID;
                    lblUserLoginId.Text = "User ID: " + userId;
                }
                else
                {
                    ClearCookies();
                    Response.Redirect("Login.aspx");
                }
            }
            else
            {
                Response.Redirect("Login.aspx?PROJECT_ID=" + Common.GetString(Session["PROJECT_ID"]) + "&STORE_CD=" + Common.GetString(Session["STORE_CD"]));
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

    }
}