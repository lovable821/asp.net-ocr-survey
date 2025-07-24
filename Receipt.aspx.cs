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
using System.Web.Optimization;


namespace Project_Survey
{

    public partial class Receipt : System.Web.UI.Page
    {

        private string strProject_ID = "";
        protected void Page_Load(object sender, EventArgs e)
        {


            strProject_ID = Request.QueryString["PROJECT_ID"];
            Session["PROJECT_ID"] = strProject_ID;


            //Get From Session//
            if (Session["USER_ID"] == null)
            {
                CheckUserIdInCookie(); //if no info then goto login page
            }
        }


        private bool Save()
        {
            int Temp_IMG_ID = 0;
            if (Session["random_temp_id"] != null)
            {
                int.TryParse(Session["random_temp_id"].ToString(), out Temp_IMG_ID);
            }
            string strMobile_No = Session["USER_ID"].ToString();

            int intQty_DH = 0;
            int intQty_PS = 0;
            int intQty_ROT = 0;
            Int32.TryParse(txtQty_DH.Text, out intQty_DH);

            string Date_ID = DateTime.Now.ToString("yyyyMMdd");
            DAL.Survey objSurvey = new DAL.Survey();

            objSurvey.PROJECT_ID = strProject_ID;
            objSurvey.DATE_ID = Date_ID;
            objSurvey.MOBILE_NO = strMobile_No;
            objSurvey.RECEIPT_NO = txtReceipt_No.Text;

            objSurvey.QTY_DH = intQty_DH;
            objSurvey.QTY_PS = intQty_PS;
            objSurvey.QTY_ROT = intQty_ROT;
            objSurvey.SURVEY_STATUS = "Pending";
            objSurvey.Temp_IMG_ID = Temp_IMG_ID;


            objSurvey.SURVEY_ID = objSurvey.PROJECT_ID + "_" + objSurvey.MOBILE_NO + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

            if (objSurvey.Save_Survey())
            {
                if (Session["random_temp_id"] != null)
                {
                    DeleteTemp_id(Session["random_temp_id"].ToString());
                    Session["random_temp_id"] = "";
                }

                if (Common.GetString(Session["USER_ID"]) != "")
                {
                    HttpCookie loginCookie = new HttpCookie("LoginCookie");
                    loginCookie["UserId"] = Common.GetString(Session["USER_ID"]);
                    loginCookie["StoreCD"] = Common.GetString(Session["STORE_CD"]);
                    loginCookie["ProjectID"] = Common.GetString(Session["PROJECT_ID"]);
                    loginCookie.Expires = DateTime.Now.AddDays(3);
                    Response.Cookies.Add(loginCookie);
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

            int Temp_ID = 0;

            if (checkImage() == 1)
            {
                string strExtension = System.IO.Path.GetExtension(fuUpload.FileName);

                if ((strExtension.ToUpper() == ".JPG") | (strExtension.ToUpper() == ".PNG") | (strExtension.ToUpper() == ".JPEG"))
                {

                    string random_id = (RandomNumber(999, 200000)).ToString();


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