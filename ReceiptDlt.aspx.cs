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

    public partial class ReceiptDlt : System.Web.UI.Page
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
                Response.Redirect("AdminLogin.aspx");
                //Response.Redirect("Invalid.aspx");
            }
 
            CheckAdminSession(); //if no info then goto login page

             
            


        }



        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //string strMobile_No = txtMobileNo.Text.Trim();
            //string Date_ID = DateTime.Now.ToString("yyyyMMdd");

            
            //Receipt Validation// 
            string strReceipt_No;
            strReceipt_No=txtReceipt_No_Actual.Text;
            if (strReceipt_No =="")
            {
                validatorReceipt_No_Empty.Visible = false;
                validatorReceipt_No_IsValid.ErrorMessage = "Please key in Receipt No";
                validatorReceipt_No_IsValid.IsValid = false;
                validatorReceipt_No_IsValid.Focus();
                return;
            }
            else
            {
                validatorReceipt_No_IsValid.IsValid = true;
            }

            //if (DAL.Survey.Receipt_No_IsExist(Session["PROJECT_ID"].ToString(), Session["STORE_CD"].ToString(),txtReceipt_No_Actual.Text))
            //{
            //    validatorReceipt_No_Empty.Visible = false;
            //    validatorReceipt_No_IsValid.ErrorMessage = "Receipt No Existed";
            //    validatorReceipt_No_IsValid.IsValid = false;
            //    validatorReceipt_No_IsValid.Focus();
            //    return;
            //}
            //else
            //{
            //    validatorReceipt_No_IsValid.IsValid = true;
            //}

            //Receipt Validation//

            //Mobile Validation//
            //if (txtMobileNo.Text.Trim().Length < 8)
            //{
            //    validatorMobile_Empty.Visible = false;
            //    validatorMobile_IsValid.ErrorMessage = "Invalid Mobile number";
            //    validatorMobile_IsValid.IsValid = false;
            //    txtMobileNo.Focus();
            //    return;
            //}
            //else if (txtMobileNo.Text.Substring(0, 2) != "01")
            //{
            //    validatorMobile_Empty.Visible = false;
            //    validatorMobile_IsValid.ErrorMessage = "<Mobile number must start with 01. (eg 0123456789)";
            //    validatorMobile_IsValid.IsValid = false;
            //    txtMobileNo.Focus();
            //    return;
            //}
            //Mobile Validation//




             

            //validatorCode_IsValid.IsValid = true;



            //Double Check outlet Cap
            //DataTable dtBal = DAL.Survey.Get_Outlet_Credit_Bal_Amt(strProject_ID, strStore_CD);
            //if (dtBal != null && dtBal.Rows.Count > 0)
            //{

            //    double Bal = 0;
            //    double.TryParse(dtBal.Rows[0]["CREDIT_BAL_AMT"].ToString(), out Bal);

            //    if (Bal > 0)
            //    { }
            //    else
            //    {
            //        Response.Redirect("MaxLimit.aspx");
            //    }


            //}
            //else
            //{
            //    Response.Redirect("Invalid.aspx");
            //}
            //Double Check outlet Cap



             
                if (Save( ))
                {
                    //Clear File Upload Control
                    //fuUpload.Attributes.Clear();
                     
                    //Session["ErrorCount"] = 0;

                    Response.Redirect("ReceiptListing.aspx");
                }
                //Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));
                //Response.Cache.SetCacheability(HttpCacheability.NoCache);
                //Response.Cache.SetNoStore();
             




        }

        private bool Save( )
        {

            int intQty_DH_Actual = 0;
            int intQty_PS_Actual = 0;
            int intQty_ROT_Actual = 0;
            string strReceipt_No_Actual;
            Int32.TryParse(txtQty_DH_Actual.Text, out intQty_DH_Actual);
            //Int32.TryParse(txtQty_PS.Text, out intQty_PS);
            //Int32.TryParse(txtQty_ROT.Text, out intQty_ROT);
            strReceipt_No_Actual = txtReceipt_No_Actual.Text;

            string Date_ID = DateTime.Now.ToString("yyyyMMdd");
            DAL.Survey objSurvey = new DAL.Survey();

            objSurvey.PROJECT_ID = strProject_ID;
            objSurvey.SURVEY_ID = strSurvey_ID;
            objSurvey.RECEIPT_NO_ACTUAL = strReceipt_No_Actual;

            objSurvey.QTY_DH_ACTUAL = intQty_DH_Actual;
            objSurvey.QTY_PS_ACTUAL = intQty_PS_Actual;
            objSurvey.QTY_ROT_ACTUAL = intQty_ROT_Actual;
            if (rdoAccept.Checked)
            {
                objSurvey.SURVEY_STATUS = "Approved";
            }
            else if  (rdoReject.Checked)
                {
                objSurvey.SURVEY_STATUS = "Rejected";
                }
            if (objSurvey.SURVEY_STATUS == "Approved")
            {
                objSurvey.REASON = "";
                objSurvey.REMARK = "";
            }
            else
            {
                objSurvey.REASON = ddlRejectReason.SelectedValue;
                objSurvey.REMARK = txtOtherReason.Text.ToString().Trim();
            }
            
 
            if (objSurvey.Update_Survey())
                {
                 
                return true;
                }
                else
                {
                    return false;
                }

             

        }

        public static byte[] Compress(byte[] data)
        {
            MemoryStream output = new MemoryStream();
            using (DeflateStream dstream = new DeflateStream(output, CompressionLevel.Optimal))
            {
                dstream.Write(data, 0, data.Length);
            }
            return output.ToArray();
        }


         
        //private int checkImage()
        //{

        //    if (fuUpload.HasFile)
        //    {
        //        if (fuUpload.PostedFile.ContentLength > 10000000)
        //        {
        //            ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('Image size should be less than 10 MB.')", true);
        //            return -1;
        //        }

        //        string ext = Path.GetExtension(fuUpload.PostedFile.FileName).ToLower();
        //        if (!(ext == ".jpg" | ext == ".png" | ext == ".jpeg"))
        //        {
        //            ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('Invalid image format.')", true);
        //            return -2;
        //        }
        //    }
        //    else
        //    {
        //        ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('Select Image error code 01.')", true);
        //        return -1;
        //    }
        //    return 1;
        //}
        
        //public void Save_Temp_Img()
        //{

        //    int Temp_ID=0;
            
        //    if (checkImage() == 1)
        //    {
        //        string strExtension = System.IO.Path.GetExtension(fuUpload.FileName);

        //        if ((strExtension.ToUpper() == ".JPG") | (strExtension.ToUpper() == ".PNG") | (strExtension.ToUpper() == ".JPEG"))
        //        {

        //            string random_id = (RandomNumber(999, 200000)).ToString();
        //            //if (Session["random_temp_id"] == null)
        //            //{
        //            //    Session["random_temp_id"] = random_id;
        //            //}
        //            //else
        //            //{
        //            //    DeleteTemp_id(Session["random_temp_id"].ToString());
        //            //    Session["random_temp_id"] = random_id;
        //            //}


        //            // Resize Image Before Uploading to DataBase
        //            System.IO.Stream MyStream;
        //            MyStream = fuUpload.PostedFile.InputStream;
        //            System.Drawing.Image imageToBeResized = System.Drawing.Image.FromStream(MyStream);

        //            int imageHeight = imageToBeResized.Height;

        //            int imageWidth = imageToBeResized.Width;

        //            int maxHeight = 480;

        //            int maxWidth = 640;

        //            imageHeight = (imageHeight * maxWidth) / imageWidth;

        //            imageWidth = maxWidth;



        //            if (imageHeight > maxHeight)
        //            {

        //                imageWidth = (imageWidth * maxHeight) / imageHeight;

        //                imageHeight = maxHeight;

        //            }
        //            Bitmap bitmap = new Bitmap(imageToBeResized, imageWidth, imageHeight);

        //            System.IO.MemoryStream stream = new MemoryStream();

        //            bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);

        //            stream.Position = 0;

        //            byte[] image = new byte[stream.Length + 1];

        //            stream.Read(image, 0, image.Length);

        //            string constr = ConfigurationManager.ConnectionStrings["MyPatchContext"].ConnectionString;

        //            using (SqlConnection con = new SqlConnection(constr))
        //            {
        //                using (SqlCommand cmd = new SqlCommand("INSERT INTO TEMP_IMG (TEMP_ID, IMG) VALUES (@id, @image)"))
        //                {
        //                    SQLHelper objHelp = new SQLHelper();
        //                    cmd.Parameters.AddWithValue("@id", random_id);
        //                    cmd.Parameters.AddWithValue("@image", image);
        //                    cmd.Connection = con;
        //                    con.Open();
        //                    cmd.ExecuteNonQuery();
        //                    con.Close();
        //                }
        //            }

        //            Session["random_temp_id"] = random_id;

        //        }
        //        else
        //        {
        //            ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('Invalid Image error code 03.')", true);

        //        }
        //    }
        //    else
        //    {
        //        ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('Select Image error code 02.')", true);

        //    }


        //}
        public int RandomNumber(int min, int max)
        {
            Random _random = new Random();
            return _random.Next(min, max);
        }

        //public void DeleteTemp_id(string id)
        //{
        //    string constr = ConfigurationManager.ConnectionStrings["MyPatchContext"].ConnectionString;
        //    SqlConnection connection = new SqlConnection(constr);
        //    connection.Open();
        //    SqlCommand objcmd = new SqlCommand("Delete from TEMP_IMG Where TEMP_ID='" + id + "'", connection);
        //    objcmd.ExecuteNonQuery();
        //}

        //public byte[] GetTemp_IMG(string id)
        //{
        //    byte[] image = null;
        //    string constr = ConfigurationManager.ConnectionStrings["MyPatchContext"].ConnectionString;

        //    using (SqlConnection connection = new SqlConnection(constr))
        //    using (SqlCommand command = new SqlCommand("SELECT IMG FROM TEMP_IMG WHERE TEMP_ID = @id", connection))
        //    {
        //        command.Parameters.AddWithValue("@id", id.Trim());
        //        connection.Open();

        //        using (SqlDataReader reader = command.ExecuteReader())
        //        {
        //            if (reader.Read())
        //            {
        //                image = (byte[])reader["IMG"];

                        
        //                string base64String = Convert.ToBase64String(image);
        //                previewImg.ImageUrl = "data:image/jpeg;base64," + base64String;
        //            }
        //        }
        //    }

        //    return image;
        //}



        protected void sss_ServerValidate(object source, ServerValidateEventArgs args)
        {
            //if (args.Value!="XXX")
            //{
            //    args.IsValid = false;
            //}
            //else
            //{
            //    args.IsValid = true;
            //}
        }
        //public DataTable GetSurveyData(string projectId, string storeCd)
        //{
        //    string constr = ConfigurationManager.ConnectionStrings["MyPatchContext"].ConnectionString;
        //    DataTable dt = new DataTable();

        //    using (SqlConnection con = new SqlConnection(constr))
        //    {
        //        string query = @"
        //    SELECT 
        //        s.SURVEY_ID, s.PROJECT_ID, s.SURVEY_DATE, s.DATE_ID, s.OUTLET_ID,
        //        s.MOBILE_NO, s.SURVEY_STATUS, s.RECEIPT_NO, s.QTY_DH, s.QTY_PS, s.QTY_ROT,
        //        s.QTY_DH_ACTUAL, s.QTY_PS_ACTUAL, s.QTY_ROT_ACTUAL, s.CREATED_DATE,
        //        si.IMG
        //    FROM [Manifesto].[dbo].[SURVEY] s
        //    LEFT JOIN [Manifesto].[dbo].[SURVEY_IMG] si ON s.SURVEY_ID = si.SURVEY_ID
        //    WHERE s.PROJECT_ID = @projectId AND s.OUTLET_ID = @storeCd order by s.CREATED_DATE DESC";

        //        using (SqlCommand cmd = new SqlCommand(query, con))
        //        {
        //            cmd.Parameters.AddWithValue("@projectId", projectId);
        //            cmd.Parameters.AddWithValue("@storeCd", storeCd);

        //            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        //            {
        //                da.Fill(dt);
        //            }
        //        }
        //    }

        //    return dt;
        //}

        protected void btnLogout_Click(object sender, EventArgs e)
        {
           

            Response.Redirect("AdminLogin.aspx"); //Response.Redirect("Login.aspx");
        }

        
   
        private void CheckAdminSession()
        {
            if (Session["AdminUser"] != null)
            {
                string userId = Session["AdminUser"].ToString();
                if (!string.IsNullOrEmpty(userId))
                {
                    lblUserLoginId.Text = "Admin Login ID: " + userId;
                }
                else
                {
                    Session["AdminUser"] = "";
                    Response.Redirect("AdminLogin.aspx");
                }
            }
            else
            {
                Response.Redirect("AdminLogin.aspx");
                //Response.Redirect("Login.aspx"); 
            }
        }


    }

}