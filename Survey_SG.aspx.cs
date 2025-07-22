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

    public partial class Survey_SG : System.Web.UI.Page
    {

        private string strProject_ID = "";
        private string strOutlet_ID = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            Session["Position"] = "";
            Session["Amt"] = "";

            if (Session["ErrorCount"] == null)
            {
                Session["ErrorCount"] = 0;
            }


            strProject_ID = Request.QueryString["PROJECT_ID"];
            strOutlet_ID = Request.QueryString["ID"];
            if (strOutlet_ID != null && strProject_ID != null)
            {
                Session["ID"] = strOutlet_ID;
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
            string strMobile_No = txtMobileNo.Text.Trim();
            string Date_ID = DateTime.Now.ToString("yyyyMMdd");

            string strExisted_Mobile_No = "";
            string strExisted_Last_Update = "";

            if (Session["Last_Attemps"] != null)
            {
                DateTime dLastAttemps = (DateTime)Session["Last_Attemps"];
                if ((DateTime.Now - dLastAttemps).TotalMinutes > 10)
                {
                    Session["ErrorCount"] = 0;//reset after 10 Minutes
                }
            }
            Session["Last_Attemps"] = DateTime.Now;

            //Age Validation//
            int ctn = (int)Session["ErrorCount"];
            int intAge;
            int.TryParse(txtAge.Text, out intAge);
            if (intAge < 18)
            {
                validatorAge_Empty.Visible = false;
                validatorAge_IsValid.ErrorMessage = "<span class='material-icons'>error_outline</span><span>Must at least 18 year old</span>";
                validatorAge_IsValid.IsValid = false;
                validatorAge_IsValid.Focus();
                return;
            }
            else
            {
                validatorAge_IsValid.IsValid = true;
            }
            //Age Validation//

            //Mobile Validation//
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
            else if (DAL.Survey.Get_MobileNo_Count_ByDay(strProject_ID, Date_ID, strMobile_No) >= 3)
            {

                validatorMobile_Empty.Visible = false;
                validatorMobile_IsValid.ErrorMessage = "<span class='material-icons'>error_outline</span><span>Mobile number already claim 3 time today, please try again tomorrow</span>";
                validatorMobile_IsValid.IsValid = false;
                txtMobileNo.Focus();
                return;
            }
            else
            {
                validatorMobile_IsValid.IsValid = true;
            }
            //Mobile Validation//


            //Unique Code Validation & Save//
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
            //else if (txtCode2.Text != "" && DAL.Survey.UniqueCode_IsValid(strProject_ID, txtCode2.Text.Trim()) == false)
            //{
            //    Session["ErrorCount"] = ctn + 1;
            //    btnSumit.Focus();
            //    validatorCode_IsValid2.ErrorMessage = "<span class='material-icons'>error_outline</span><span>The Invalid code !</span>";
            //    validatorCode_IsValid2.IsValid = false;
            //}
            //else if (txtCode3.Text != "" && DAL.Survey.UniqueCode_IsValid(strProject_ID, txtCode3.Text.Trim()) == false)
            //{
            //    Session["ErrorCount"] = ctn + 1;
            //    btnSumit.Focus();
            //    validatorCode_IsValid3.ErrorMessage = "<span class='material-icons'>error_outline</span><span>The Invalid code !</span>";
            //    validatorCode_IsValid3.IsValid = false;
            //}
            //else if (txtCode4.Text != "" && DAL.Survey.UniqueCode_IsValid(strProject_ID, txtCode4.Text.Trim()) == false)
            //{
            //    Session["ErrorCount"] = ctn + 1;
            //    btnSumit.Focus();
            //    validatorCode_IsValid4.ErrorMessage = "<span class='material-icons'>error_outline</span><span>The Invalid code !</span>";
            //    validatorCode_IsValid4.IsValid = false;
            //}
            //else if (txtCode5.Text != "" && DAL.Survey.UniqueCode_IsValid(strProject_ID, txtCode5.Text.Trim()) == false)
            //{
            //    Session["ErrorCount"] = ctn + 1;
            //    btnSumit.Focus();
            //    validatorCode_IsValid5.ErrorMessage = "<span class='material-icons'>error_outline</span><span>The Invalid code !</span>";
            //    validatorCode_IsValid5.IsValid = false;
            //}

            else
            {

                if (DAL.Survey.UniqueCode_IsExist(strProject_ID, txtCode.Text.Trim(), ref strExisted_Mobile_No, ref strExisted_Last_Update))
                {

                    Session["ErrorCount"] = ctn + 1;
                    validatorCode_Empty.Visible = false;
                    btnSumit.Focus();
                    validatorCode_IsValid.ErrorMessage = "<span class='material-icons'>error_outline</span><span>The code already claimed by " + strExisted_Mobile_No + " (" + strExisted_Last_Update + ")" + "</span>";
                    validatorCode_IsValid.IsValid = false;
                }
                //if (txtCode2.Text != "" && DAL.Survey.UniqueCode_IsExist(strProject_ID, txtCode2.Text.Trim(), ref strExisted_Mobile_No, ref strExisted_Last_Update))
                //{

                //    Session["ErrorCount"] = ctn + 1;
                //    btnSumit.Focus();
                //    validatorCode_IsValid2.ErrorMessage = "<span class='material-icons'>error_outline</span><span>The code already claimed by " + strExisted_Mobile_No + " (" + strExisted_Last_Update + ")" + "</span>";
                //    validatorCode_IsValid2.IsValid = false;
                //}
                //if (txtCode3.Text != "" && DAL.Survey.UniqueCode_IsExist(strProject_ID, txtCode3.Text.Trim(), ref strExisted_Mobile_No, ref strExisted_Last_Update))
                //{

                //    Session["ErrorCount"] = ctn + 1;
                //    btnSumit.Focus();
                //    validatorCode_IsValid3.ErrorMessage = "<span class='material-icons'>error_outline</span><span>The code already claimed by " + strExisted_Mobile_No + " (" + strExisted_Last_Update + ")" + "</span>";
                //    validatorCode_IsValid3.IsValid = false;
                //}
                //if (txtCode4.Text != "" && DAL.Survey.UniqueCode_IsExist(strProject_ID, txtCode4.Text.Trim(), ref strExisted_Mobile_No, ref strExisted_Last_Update))
                //{

                //    Session["ErrorCount"] = ctn + 1;
                //    btnSumit.Focus();
                //    validatorCode_IsValid4.ErrorMessage = "<span class='material-icons'>error_outline</span><span>The code already claimed by " + strExisted_Mobile_No + " (" + strExisted_Last_Update + ")" + "</span>";
                //    validatorCode_IsValid4.IsValid = false;
                //}
                //if (txtCode5.Text != "" && DAL.Survey.UniqueCode_IsExist(strProject_ID, txtCode5.Text.Trim(), ref strExisted_Mobile_No, ref strExisted_Last_Update))
                //{

                //    Session["ErrorCount"] = ctn + 1;
                //    btnSumit.Focus();
                //    validatorCode_IsValid5.ErrorMessage = "<span class='material-icons'>error_outline</span><span>The code already claimed by " + strExisted_Mobile_No + " (" + strExisted_Last_Update + ")" + "</span>";
                //    validatorCode_IsValid5.IsValid = false;
                //}


                //Repeat Code Checking
                //if  ( txtCode.Text.Trim()!="" && (txtCode.Text.Trim() == txtCode2.Text.Trim() || txtCode.Text.Trim() == txtCode3.Text.Trim() || txtCode.Text.Trim() == txtCode4.Text.Trim() || txtCode.Text.Trim() == txtCode5.Text.Trim()))
                //{

                //    validatorCode_Empty.Visible = false;
                //    btnSumit.Focus();
                //    validatorCode_IsValid.ErrorMessage = "<span class='material-icons'>error_outline</span><span>Duplicated Code</span>";
                //    validatorCode_IsValid.IsValid = false;
                //}

                //if (txtCode2.Text.Trim() != "" && (txtCode2.Text.Trim() == txtCode.Text.Trim() || txtCode2.Text.Trim() == txtCode3.Text.Trim() || txtCode2.Text.Trim() == txtCode4.Text.Trim() || txtCode2.Text.Trim() == txtCode5.Text.Trim()))
                //{

                //    btnSumit.Focus();
                //    validatorCode_IsValid2.ErrorMessage = "<span class='material-icons'>error_outline</span><span>Duplicated Code</span>";
                //    validatorCode_IsValid2.IsValid = false;
                //}

                //if (txtCode3.Text.Trim() != "" && (txtCode3.Text.Trim() == txtCode.Text.Trim() || txtCode3.Text.Trim() == txtCode2.Text.Trim() || txtCode3.Text.Trim() == txtCode4.Text.Trim() || txtCode3.Text.Trim() == txtCode5.Text.Trim()))
                //{

                //    btnSumit.Focus();
                //    validatorCode_IsValid3.ErrorMessage = "<span class='material-icons'>error_outline</span><span>Duplicated Code</span>";
                //    validatorCode_IsValid3.IsValid = false;
                //}

                //if (txtCode4.Text.Trim() != "" && (txtCode4.Text.Trim() == txtCode.Text.Trim() || txtCode4.Text.Trim() == txtCode2.Text.Trim() || txtCode4.Text.Trim() == txtCode3.Text.Trim() || txtCode4.Text.Trim() == txtCode5.Text.Trim()))
                //{

                //    btnSumit.Focus();
                //    validatorCode_IsValid4.ErrorMessage = "<span class='material-icons'>error_outline</span><span>Duplicated Code</span>";
                //    validatorCode_IsValid4.IsValid = false;
                //}

                //if (txtCode5.Text.Trim() != "" && (txtCode5.Text.Trim() == txtCode.Text.Trim() || txtCode5.Text.Trim() == txtCode2.Text.Trim() || txtCode5.Text.Trim() == txtCode3.Text.Trim() || txtCode5.Text.Trim() == txtCode4.Text.Trim()))
                //{

                //    btnSumit.Focus();
                //    validatorCode_IsValid5.ErrorMessage = "<span class='material-icons'>error_outline</span><span>Duplicated Code</span>";
                //    validatorCode_IsValid5.IsValid = false;
                //}
                //Duplicate Code Checking








                if (validatorCode_IsValid.IsValid==true  )
                {
                    //validatorCode_IsValid.IsValid = true;
                    //double dblAMT = 0;
                    //dblAMT = DAL.Survey.Get_Random(strProject_ID);
                    // Wheel position from DB
                    int intPosition;
                    string strReward_ID;
                    double dblAMT = 0;
                    string strAMT = "";
                    DataTable dt = DAL.Survey.Get_Random(strProject_ID);

                    if (dt != null && dt.Rows.Count >= 1)
                    {
                        // Wheel position from DB
                        strReward_ID = dt.Rows[0]["REWARD_ID"].ToString();
                        int.TryParse(dt.Rows[0]["WHEEL_POSITION"].ToString(), out intPosition);
                        strAMT = dt.Rows[0]["REWARD_AMT"].ToString();
                        double.TryParse(strAMT.Replace("RM","").Replace(" ",""), out dblAMT);
                        //intPosition = 11;

                        if (Save(strReward_ID, dblAMT))
                        {

                            //Display Scratch Card Here Value = dblAMT
                            Session["Position"] = intPosition;
                            Session["Amt"] = strAMT;


                            Session["ErrorCount"] = 0;
                            Response.Redirect("Completed.aspx");
                        }
                        //Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));
                        //Response.Cache.SetCacheability(HttpCacheability.NoCache);
                        //Response.Cache.SetNoStore();
                    }
                    else
                    {
                        // All Price claimed
                        Response.Redirect("MaxLimitPrize.aspx");
                        
                    }
                }



            }

            



        }


            private bool Save(string Reward_ID, double Amt)
            {
                //double dblAmt = 0;

                string Date_ID = DateTime.Now.ToString("yyyyMMdd");
                DAL.Survey objSurvey = new DAL.Survey();
                objSurvey.PROJECT_ID = strProject_ID;
                objSurvey.MOBILE_NO = txtMobileNo.Text.Trim();
                
                objSurvey.DATE_ID = Date_ID;
                objSurvey.OUTLET_ID = strOutlet_ID;
                objSurvey.NAME = txtName.Text.Trim();
                
                objSurvey.AGE = txtAge.Text;//rdAge.SelectedValue;
                objSurvey.CURR_BRAND = ""; //txtBrands.Text.Trim();
                objSurvey.UNIQUE_CODE = txtCode.Text.Trim();
                objSurvey.REWARD_ID = Reward_ID;
                objSurvey.AMT = Amt;
                //objSurvey.UNIQUE_CODE_2 = txtCode2.Text.Trim();
                //objSurvey.UNIQUE_CODE_3 = txtCode3.Text.Trim();
                //objSurvey.UNIQUE_CODE_4 = txtCode4.Text.Trim();
                //objSurvey.UNIQUE_CODE_5 = txtCode5.Text.Trim();
                objSurvey.CASHIER = "";


                objSurvey.SURVEY_ID = objSurvey.PROJECT_ID + "_" + objSurvey.MOBILE_NO + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
                return objSurvey.Save_Survey();

                //return objSurvey.Save_Survey();

            }

            //private bool Save(double Amt)
            //{
            //    //double dblAmt = 0;

            //    string Date_ID = DateTime.Now.ToString("yyyyMMdd");
            //    DAL.Survey objSurvey = new DAL.Survey();

            //    objSurvey.PROJECT_ID = strProject_ID;
            //    objSurvey.DATE_ID = Date_ID;
            //    objSurvey.OUTLET_ID = strOutlet_ID;
            //    objSurvey.NAME = txtName.Text.Trim();
            //    objSurvey.MOBILE_NO = txtMobileNo.Text.Trim();
            //    objSurvey.AGE = txtAge.Text;//rdAge.SelectedValue;
            //    objSurvey.CURR_BRAND = ""; //txtBrands.Text.Trim();
            //    objSurvey.UNIQUE_CODE = txtCode.Text.Trim();
            //    objSurvey.AMT = Amt;
            //    //objSurvey.UNIQUE_CODE_2 = txtCode2.Text.Trim();
            //    //objSurvey.UNIQUE_CODE_3 = txtCode3.Text.Trim();
            //    //objSurvey.UNIQUE_CODE_4 = txtCode4.Text.Trim();
            //    //objSurvey.UNIQUE_CODE_5 = txtCode5.Text.Trim();
            //    objSurvey.CASHIER = "";

            //    objSurvey.SURVEY_ID = objSurvey.PROJECT_ID + "_" + objSurvey.MOBILE_NO + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

            //    return objSurvey.Save_Survey();

            //    //return objSurvey.Save_Survey();

            //}

            private bool Save_Multiple()
        {

                    
            //        string Date_ID = DateTime.Now.ToString("yyyyMMdd");
            //        DAL.Survey objSurvey = new DAL.Survey();

            //        objSurvey.PROJECT_ID = strProject_ID;
            //        objSurvey.DATE_ID = Date_ID;
            //        objSurvey.OUTLET_ID = strOutlet_ID;
            //        objSurvey.NAME = txtName.Text.Trim();
            //        objSurvey.MOBILE_NO = txtMobileNo.Text.Trim();
            //        objSurvey.AGE = txtAge.Text;//rdAge.SelectedValue;
            //        objSurvey.CURR_BRAND = ""; //txtBrands.Text.Trim();
            //        objSurvey.UNIQUE_CODE = txtCode.Text.Trim();
            //        objSurvey.UNIQUE_CODE_2 = txtCode2.Text.Trim();
            //        objSurvey.UNIQUE_CODE_3 = txtCode3.Text.Trim();
            //        objSurvey.UNIQUE_CODE_4 = txtCode4.Text.Trim();
            //        objSurvey.UNIQUE_CODE_5 = txtCode5.Text.Trim();
            //        objSurvey.CASHIER = "";
                    
            //        objSurvey.SURVEY_ID = objSurvey.PROJECT_ID + "_" + objSurvey.MOBILE_NO + "_1_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
            //objSurvey.SURVEY_ID_2 = objSurvey.PROJECT_ID + "_" + objSurvey.MOBILE_NO + "_2_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
            //objSurvey.SURVEY_ID_3 = objSurvey.PROJECT_ID + "_" + objSurvey.MOBILE_NO + "_3_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
            //objSurvey.SURVEY_ID_4 = objSurvey.PROJECT_ID + "_" + objSurvey.MOBILE_NO + "_4_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
            //objSurvey.SURVEY_ID_5 = objSurvey.PROJECT_ID + "_" + objSurvey.MOBILE_NO + "_5_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

            //objSurvey.Save_Survey(objSurvey.SURVEY_ID,objSurvey.UNIQUE_CODE);

            //        if (objSurvey.UNIQUE_CODE_2 != "")
            //        {
            //            objSurvey.Save_Survey(objSurvey.SURVEY_ID_2,objSurvey.UNIQUE_CODE_2);
            //        }

            //        if (objSurvey.UNIQUE_CODE_3 != "")
            //        {
            //            objSurvey.Save_Survey(objSurvey.SURVEY_ID_3,objSurvey.UNIQUE_CODE_3);
            //        }

            //        if (objSurvey.UNIQUE_CODE_4 != "")
            //        {
            //            objSurvey.Save_Survey(objSurvey.SURVEY_ID_4,objSurvey.UNIQUE_CODE_4);
            //        }

            //        if (objSurvey.UNIQUE_CODE_5 != "")
            //        {
            //            objSurvey.Save_Survey(objSurvey.SURVEY_ID_5,objSurvey.UNIQUE_CODE_5);
            //        }

                    return true;
                    //return objSurvey.Save_Survey();

        }

         

         
    }
}