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

    public partial class SurveyDtl_KB : System.Web.UI.Page
    {
        private string strProject_ID = "";
        private string strSurvey_ID = "";
        
        protected void Page_Load(object sender, EventArgs e)
        {
            
            strProject_ID = "4";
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
                        this.txtYearSmoking.Text = Common.GetString(dt.Rows[0]["YEAR_SMOKING"]);
                        if (!DBNull.Value.Equals(dt.Rows[0]["IMG"]))
                        {
                            previewImg.ImageUrl = "data:image;base64," + Convert.ToBase64String((byte[])dt.Rows[0]["IMG"]);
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



         
          

        
    }
}