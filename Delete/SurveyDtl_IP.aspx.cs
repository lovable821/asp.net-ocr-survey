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

    public partial class SurveyDtl_IP : System.Web.UI.Page
    {
        private string strProject_ID = "";
        private string strSurvey_ID = "";
        
        protected void Page_Load(object sender, EventArgs e)
        {
            
            strProject_ID = "2";
            strSurvey_ID = Request.QueryString["ID"];

            if (!IsPostBack)
            {
                
                if (strSurvey_ID != "" && strProject_ID != "")
                {
                    //Check outlet Cap & TE Phone no (for SMS)


                    DataTable dt = DAL.Survey.Get_Survey_Dtl(strProject_ID, strSurvey_ID);
                    if (dt != null && dt.Rows.Count > 0)
                    {

                        this.txtName.Text = Common.GetString(dt.Rows[0]["NAME"]);
                        this.txtAge.Text = Common.GetString(dt.Rows[0]["AGE"]);
                        this.txtMobileNo.Text = Common.GetString(dt.Rows[0]["MOBILE_NO"]);
                        this.txtCashier.Text = Common.GetString(dt.Rows[0]["CASHIER"]);
                        txtBrand.Text = Common.GetString(dt.Rows[0]["CURR_BRAND"]);
                        if (!DBNull.Value.Equals(dt.Rows[0]["IMG"]))
                        {
                            previewImg.ImageUrl = "data:image;base64," + Convert.ToBase64String((byte[])dt.Rows[0]["IMG"]);
                        }
                        cboStatus.SelectedValue = Common.GetString(dt.Rows[0]["SURVEY_STATUS"]);
                        if (cboStatus.SelectedValue.ToString() == "Pending")
                        {
                            cboStatus.Enabled = true;
                            btnSumit.Enabled = true;
                        }
                        else
                        {
                            cboStatus.Enabled = false;
                            btnSumit.Enabled = false;
                        }

                    }
                    else
                    {
                        //Response.Redirect("Invalid.aspx");
                    }




                }
                else
                {
                    //Response.Redirect("Invalid.aspx");
                }
            }
            
        }



        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string strStatus = cboStatus.SelectedValue.ToString();
            DAL.Survey.Update_Survey_Status(strSurvey_ID, strStatus);
            cboStatus.Enabled = false;
            btnSumit.Enabled = false;
            Response.Redirect("Completed.aspx");
        }

          

        
    }
}