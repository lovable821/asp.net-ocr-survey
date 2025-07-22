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

    public partial class Survey_KB : System.Web.UI.Page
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
                if(strProject_ID != "4")
                {
                    Response.Redirect("Invalid.aspx");
                }
                //Check outlet Cap


                DataTable dt = DAL.Survey.Get_Outlet_Credit_Bal_Amt(strProject_ID, strOutlet_ID);
                if (dt != null && dt.Rows.Count > 0)
                {

                    double Bal = 0;
                    double.TryParse(dt.Rows[0]["CREDIT_BAL_AMT"].ToString(), out Bal);
                     
                    if (Bal > 0)
                    {

                    }
                    else
                    {
                        Response.Redirect("MaxLimit.aspx");
                    }


                }
                else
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

            if (fuUpload.HasFile)
            {
                Save_Temp_Img();
            }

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
            //Mobile Validation//



            else if (DAL.Survey.Get_MobileNo_Count_ByDay(strProject_ID, Date_ID, strMobile_No)>=2)
            {

                validatorMobile_Empty.Visible = false;
                validatorMobile_IsValid.ErrorMessage = "<span class='material-icons'>error_outline</span><span>Mobile number already claim 2 time today, please try again tomorrow</span>";
                validatorMobile_IsValid.IsValid = false;
                txtMobileNo.Focus();
                return;
            }
            else
            {
                validatorMobile_IsValid.IsValid = true;
            }



            //Year Smoking Validation//
            int intYearSmoking = 0;
             
            if (int.TryParse(txtYear_Smoking.Text, out intYearSmoking)== false)
                    {
                validatorYearSmoking_Empty.Visible = false;
                validatorYearSmoking_IsValid.ErrorMessage = "<span class='material-icons'>error_outline</span><span>Invalid Number</span>";
                validatorYearSmoking_IsValid.IsValid = false;
                validatorYearSmoking_IsValid.Focus();
                return;
            }
            else
            {
                validatorYearSmoking_IsValid.IsValid = true;
            }
            //Year Smoking//



            if (Session["random_temp_id"] == null)
            {
                validatorMobile_Img.ErrorMessage = "<span class='material-icons'>error_outline</span><span>Please select Receipt Photo</span>";
                validatorMobile_Img.IsValid = false;
                btnSumit.Focus();
                return;
            }
            else
            {
                string strID = Common.GetString(Session["random_temp_id"]);

                //Double check IMG//
                if (DAL.Survey.IsExist_Temp_IMG(strID) ==false)
                {
                    validatorMobile_Img.ErrorMessage = "<span class='material-icons'>error_outline</span><span>Please select Receipt Photo</span>";
                    validatorMobile_Img.IsValid = false;
                    btnSumit.Focus();
                    return;
                }
                else
                {
                    validatorMobile_Img.IsValid = true;
                }
                //Double check IMG//

            }

            //validatorCode_IsValid.IsValid = true;



            //Double Check outlet Cap
            DataTable dtBal = DAL.Survey.Get_Outlet_Credit_Bal_Amt(strProject_ID, strOutlet_ID);
            if (dtBal != null && dtBal.Rows.Count > 0)
            {

                double Bal = 0;
                double.TryParse(dtBal.Rows[0]["CREDIT_BAL_AMT"].ToString(), out Bal);

                if (Bal > 0)
                { }
                else
                {
                    Response.Redirect("MaxLimit.aspx");
                }


            }
            else
            {
                Response.Redirect("Invalid.aspx");
            }
            //Double Check outlet Cap

            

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
                double.TryParse(strAMT.Replace("RM", "").Replace(" ", ""), out dblAMT);
                //intPosition = 11;

                if (Save(strReward_ID, dblAMT))
                {
                    //Clear File Upload Control
                    //fuUpload.Attributes.Clear();


                    //Display Scratch Card Here Value = dblAMT
                    Session["Position"] = intPosition;
                    Session["Amt"] = strAMT;


                    Session["ErrorCount"] = 0;
                    
                    Response.Redirect("Completed_KB.aspx");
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

        private bool Save(string Reward_ID, double Amt)
        {




            //byte[] image=null;

            //if (Session["random_temp_id"] != null)
            //{
            //    image = GetTemp_IMG(Session["random_temp_id"].ToString().Trim());
            //}
            int Temp_IMG_ID = 0;
            if (Session["random_temp_id"] != null)
            {
                int.TryParse(Session["random_temp_id"].ToString(), out Temp_IMG_ID);
            }



            string Date_ID = DateTime.Now.ToString("yyyyMMdd");
            DAL.Survey objSurvey = new DAL.Survey();

            objSurvey.PROJECT_ID = strProject_ID;
            objSurvey.DATE_ID = Date_ID;
            objSurvey.OUTLET_ID = strOutlet_ID;
            objSurvey.NAME = txtName.Text.Trim();
            objSurvey.MOBILE_NO = txtMobileNo.Text.Trim();
            objSurvey.AGE = txtAge.Text;//rdAge.SelectedValue;
            objSurvey.CURR_BRAND = "";// cboBrands.Text.Trim();
            objSurvey.UNIQUE_CODE = "";
            objSurvey.REWARD_ID = Reward_ID;
            objSurvey.AMT = Amt;
            objSurvey.YEAR_SMOKING = txtYear_Smoking.Text.Trim();
            objSurvey.CASHIER = "";
            //objSurvey.IMG = image;
            objSurvey.Temp_IMG_ID = Temp_IMG_ID;


            objSurvey.SURVEY_ID = objSurvey.PROJECT_ID + "_" + objSurvey.MOBILE_NO + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

            if (objSurvey.Save_Survey())
                {
                if (Session["random_temp_id"] != null)
                {
                    DeleteTemp_id(Session["random_temp_id"].ToString());
                    Session["random_temp_id"] = "";
                }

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


         
        private int checkImage()
        {

            if (fuUpload.HasFile)
            {
                if (fuUpload.PostedFile.ContentLength > 10000000)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('Image size should be less than 10 MB.')", true);
                    return -1;
                }

                string ext = Path.GetExtension(fuUpload.PostedFile.FileName).ToLower();
                if (!(ext == ".jpg" | ext == ".png" | ext == ".jpeg"))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('Invalid image format.')", true);
                    return -2;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('Select Image error code 01.')", true);
                return -1;
            }
            return 1;
        }
        
        public void Save_Temp_Img()
        {

            int Temp_ID=0;
            
            if (checkImage() == 1)
            {
                string strExtension = System.IO.Path.GetExtension(fuUpload.FileName);

                if ((strExtension.ToUpper() == ".JPG") | (strExtension.ToUpper() == ".PNG") | (strExtension.ToUpper() == ".JPEG"))
                {

                    string random_id = (RandomNumber(999, 200000)).ToString();
                    //if (Session["random_temp_id"] == null)
                    //{
                    //    Session["random_temp_id"] = random_id;
                    //}
                    //else
                    //{
                    //    DeleteTemp_id(Session["random_temp_id"].ToString());
                    //    Session["random_temp_id"] = random_id;
                    //}


                    // Resize Image Before Uploading to DataBase
                    System.IO.Stream MyStream;
                    MyStream = fuUpload.PostedFile.InputStream;
                    System.Drawing.Image imageToBeResized = System.Drawing.Image.FromStream(MyStream);

                    int imageHeight = imageToBeResized.Height;

                    int imageWidth = imageToBeResized.Width;

                    int maxHeight = 480;

                    int maxWidth = 640;

                    imageHeight = (imageHeight * maxWidth) / imageWidth;

                    imageWidth = maxWidth;



                    if (imageHeight > maxHeight)
                    {

                        imageWidth = (imageWidth * maxHeight) / imageHeight;

                        imageHeight = maxHeight;

                    }
                    Bitmap bitmap = new Bitmap(imageToBeResized, imageWidth, imageHeight);

                    System.IO.MemoryStream stream = new MemoryStream();

                    bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);

                    stream.Position = 0;

                    byte[] image = new byte[stream.Length + 1];

                    stream.Read(image, 0, image.Length);

                    string constr = ConfigurationManager.ConnectionStrings["MyPatchContext"].ConnectionString;

                    using (SqlConnection con = new SqlConnection(constr))
                    {
                        using (SqlCommand cmd = new SqlCommand("INSERT INTO TEMP_IMG (TEMP_ID, IMG) VALUES (@id, @image)"))
                        {
                            SQLHelper objHelp = new SQLHelper();
                            cmd.Parameters.AddWithValue("@id", random_id);
                            cmd.Parameters.AddWithValue("@image", image);
                            cmd.Connection = con;
                            con.Open();
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }

                    Session["random_temp_id"] = random_id;

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('Invalid Image error code 03.')", true);

                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('Select Image error code 02.')", true);

            }


        }
        public int RandomNumber(int min, int max)
        {
            Random _random = new Random();
            return _random.Next(min, max);
        }

        public void DeleteTemp_id(string id)
        {
            string constr = ConfigurationManager.ConnectionStrings["MyPatchContext"].ConnectionString;
            SqlConnection connection = new SqlConnection(constr);
            connection.Open();
            SqlCommand objcmd = new SqlCommand("Delete from TEMP_IMG Where TEMP_ID='" + id + "'", connection);
            objcmd.ExecuteNonQuery();
        }
        
        public byte[] GetTemp_IMG(string id)
        {
            byte[] image = null;
            string constr = ConfigurationManager.ConnectionStrings["MyPatchContext"].ConnectionString;
            SqlConnection connection = new SqlConnection(constr);
            SqlCommand command = new SqlCommand("Select * from TEMP_IMG where TEMP_ID='" + id.Trim() + "'", connection);
            connection.Open();

            SqlDataReader reader = command.ExecuteReader();


            if (reader.Read())
            {
                image = (byte[])reader["IMG"];
            }

            reader.Close();
            return image;
        }

         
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
    }
}