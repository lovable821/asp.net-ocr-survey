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

    public partial class Survey : System.Web.UI.Page
    {

        private string strProject_ID = "";
        private string strOutlet_ID = "";
        protected void Page_Load(object sender, EventArgs e)
        {


            if (Session["ErrorCount"] == null)
            {
                Session["ErrorCount"] = 0;
            }


            strProject_ID = Request.QueryString["PROJECT_ID"];
            strOutlet_ID = Request.QueryString["ID"];
            if (strOutlet_ID != null && strProject_ID != null)
            {
                //Session["ID"] = strOutlet_ID;
                //lblOutlet.Text = strOutlet_ID;
                if(strProject_ID != "3")
                {
                    Response.Redirect("Invalid.aspx");
                }
            }
            else
            {
                Response.Redirect("Invalid.aspx");
            }
        }



        protected void btnSubmit_Click(object sender, EventArgs e)
        {
             
            if (Session["Last_Attemps"] != null)
            {
                DateTime dLastAttemps = (DateTime)Session["Last_Attemps"];
                if ((DateTime.Now - dLastAttemps).TotalMinutes > 10)
                {
                    Session["ErrorCount"] = 0;//reset after 10 Minutes
                }
            }
            Session["Last_Attemps"] = DateTime.Now;

            int ctn = (int)Session["ErrorCount"];


            if (txtMobileNo.Text.Trim().Length < 8)
            {
                validatorMobile_Empty.Visible = false;
                validatorMobile_IsValid.ErrorMessage = "<span class='material-icons'>error_outline</span><span>Invalid Mobile number</span>";
                validatorMobile_IsValid.IsValid = false;
                txtMobileNo.Focus();
                return;
            }
            else if (txtMobileNo.Text.Substring(0, 2) != "01")
            {
                validatorMobile_Empty.Visible = false;
                validatorMobile_IsValid.ErrorMessage = "<span class='material-icons'>error_outline</span><span>Mobile number must start with 01. (eg 0123456789)</span>";
                validatorMobile_IsValid.IsValid = false;
                txtMobileNo.Focus();
                return;
            }
            else
            {
                validatorMobile_IsValid.IsValid = true;
            }




            if (txtCode.Text == "")
            {
                btnSumit.Focus();
                validatorCode_IsValid.ErrorMessage = "<span class='material-icons'>error_outline</span><span>This is required field</span>";
                validatorCode_IsValid.IsValid = false;
            }
            else if (ctn > 10)
            {
                Session["ErrorCount"] = ctn + 1;
                validatorCode_Empty.Visible = false;
                btnSumit.Focus();
                validatorCode_IsValid.ErrorMessage = "<span class='material-icons'>error_outline</span><span>too many attempts,Please try again later !</span>";
                validatorCode_IsValid.IsValid = false;
            }
            else if (DAL.Survey.UniqueCode_IsValid(strProject_ID, txtCode.Text.Trim()) == false)
            {

                Session["ErrorCount"] = ctn + 1;
                validatorCode_Empty.Visible = false;
                btnSumit.Focus();
                validatorCode_IsValid.ErrorMessage = "<span class='material-icons'>error_outline</span><span>The Invalid code !</span>";
                validatorCode_IsValid.IsValid = false;
            }
            else if (DAL.Survey.UniqueCode_IsExist(strProject_ID, txtCode.Text.Trim()))
            {
                Session["ErrorCount"] = ctn + 1;
                validatorCode_Empty.Visible = false;
                btnSumit.Focus();
                validatorCode_IsValid.ErrorMessage = "<span class='material-icons'>error_outline</span><span>The code already claimed</span>";
                validatorCode_IsValid.IsValid = false;
            }
            else
            {
                validatorCode_IsValid.IsValid = true;
                if (Save())
                {
                    Session["ErrorCount"] = 0;
                    Response.Redirect("Completed.aspx");
                }
                //Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));
                //Response.Cache.SetCacheability(HttpCacheability.NoCache);
                //Response.Cache.SetNoStore();

            }



        }

        private bool Save()
        {

                    string Date_ID = DateTime.Now.ToString("yyyyMMdd");
                    DAL.Survey objSurvey = new DAL.Survey();

                    objSurvey.PROJECT_ID = strProject_ID;
                    objSurvey.DATE_ID = Date_ID;
                    objSurvey.OUTLET_ID = strOutlet_ID;
                    objSurvey.NAME = txtName.Text.Trim();
                    objSurvey.MOBILE_NO = txtMobileNo.Text.Trim();
                    objSurvey.AGE = rdAge.SelectedValue;
                    objSurvey.CURR_BRAND = txtBrands.Text.Trim();
                    objSurvey.UNIQUE_CODE = txtCode.Text.Trim();
                    objSurvey.CASHIER = "";
                    objSurvey.SURVEY_ID = objSurvey.PROJECT_ID + "_" + objSurvey.MOBILE_NO + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

             
                    return objSurvey.Save_Survey();
                
            

        }

         

         
    }
}