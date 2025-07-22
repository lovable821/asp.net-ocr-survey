using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;

namespace Project_Survey
{
    public class Common
    {
        private static string SendSMSToURL(string getUri)
        {
            try
            {
                string SentResult = string.Empty;
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(getUri);
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                StreamReader responseReader = new StreamReader(response.GetResponseStream());
                string resultmsg = responseReader.ReadToEnd();
                responseReader.Close();
                int StartIndex = 0;
                int LastIndex = resultmsg.Length;
                if (LastIndex > 0)
                    SentResult = resultmsg.Substring(StartIndex, LastIndex);
                responseReader.Dispose();
                return SentResult;
            }
            catch (Exception ex)
            {
                return "";
            }
        }



        public static bool SendSMS(string Mobile_No, string Msg)
        {
            // Dim username As String = "chin111"
            // Dim password As String = "12345678"


            string strSMS;
            string SentResult;

            try
            {
                
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static string GetString(object str)
        {
            if (str == null)
            {
                return "";
            }
            else
            {
                return str.ToString();
            }
        }


         


    }




}