using Project_Survey;
using System;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;

namespace Survey
{
    /// <summary>
    /// OTP Web Service
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Uncomment the following line to enable AJAX calls
    [ScriptService]
    public class otp : WebService
    {
        [WebMethod(EnableSession = true)]
        [ScriptMethod(UseHttpGet = false)]  // Ensures only POST requests
        public ResponseData SendOTP(string mobileNo)
        {
            ResponseData response = new ResponseData();
            var strOTP = RandomNumber(100001, 999999);
            HttpContext.Current.Session["OTP"] = strOTP;
            string strMobile_No = mobileNo;
            Common.SendSMS(strMobile_No, "your OTP = " + strOTP);
            try
            {
                response.Status = 1;
                response.Message = "Success";
                response.Data = mobileNo;
            }
            catch (Exception ex)
            {
                response.Status = -1;
                response.Message = ex.Message;
                response.Data = null;
            }
            return response; // No need for redundant return null;
        }
        private int RandomNumber(int min, int max)
        {
            Random random = new Random();
            return random.Next(min, max);
        }
    }

    /// <summary>
    /// ResponseData Class for API Responses
    /// </summary>
    public class ResponseData
    {
        public int Status { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
    }
}
