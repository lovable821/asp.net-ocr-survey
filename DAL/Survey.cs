using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Project_Survey.DAL
{

    public class Survey
    {
        public string SURVEY_ID  ;
        //public string SURVEY_ID_2;
        //public string SURVEY_ID_3;
        //public string SURVEY_ID_4;
        //public string SURVEY_ID_5;
        public string PROJECT_ID;
        public string DATE_ID;
        public string OUTLET_ID;
        //public string CASHIER;
        public string MOBILE_NO;
        //public string NAME;
        public string RECEIPT_NO;
        //public string CURR_BRAND;
        //public string UNIQUE_CODE;
        public double QTY_DH;
        public double QTY_PS;
        public double QTY_ROT;

        public string RECEIPT_NO_ACTUAL;
        public double QTY_DH_ACTUAL;
        public double QTY_PS_ACTUAL;
        public double QTY_ROT_ACTUAL;

        public string SURVEY_STATUS;
        public string REASON;
        public string REMARK;



        //public string YEAR_SMOKING="";
        //public string REWARD_ID;
        //public double AMT;
        //public string UNIQUE_CODE_2;
        //public string UNIQUE_CODE_3;
        //public string UNIQUE_CODE_4;
        //public string UNIQUE_CODE_5;
        public DateTime LAST_UPDATE;
        public byte[] IMG;
        public int Temp_IMG_ID=0;

        public bool Save_Survey()
        {
            string strSQL = string.Empty;
            ArrayList arrSQL = new ArrayList();
            DateTime currDate = DateTime.Now;
     
                try
                {
                    //HDR//
                        strSQL = "INSERT INTO SURVEY ([SURVEY_ID],[PROJECT_ID],[DATE_ID],[OUTLET_ID],[MOBILE_NO],[RECEIPT_NO],[QTY_DH],[QTY_PS],[QTY_ROT],[SURVEY_STATUS],[REASON]) ";
                        strSQL += " VALUES ('" + SURVEY_ID + "','" + PROJECT_ID + "'," + DATE_ID.ToString() + ",'" + OUTLET_ID.Replace("'", "''") + "','" + MOBILE_NO.Replace("'", "''") + "','" + RECEIPT_NO.Replace("'", "''") + "'," + QTY_DH + "," + QTY_PS + "," + QTY_ROT + ",'"+ SURVEY_STATUS + "','"+ REASON + "')";
                    arrSQL.Add(strSQL);

                //strSQL  = "UPDATE SURVEY_REWARD SET SURVEY_ID='" + SURVEY_ID + "' WHERE PROJECT_ID='" + PROJECT_ID + "' AND REWARD_ID='" + REWARD_ID + "'";
                //arrSQL.Add(strSQL);

                //Save Image
                if (Temp_IMG_ID != 0)
                {
                    strSQL = "INSERT INTO Survey_img(SURVEY_ID, IMG) ";
                    strSQL += "SELECT TOP 1 '" + SURVEY_ID + "' AS SURVEY_ID,IMG FROM TEMP_IMG WHERE TEMP_ID=" + Temp_IMG_ID;
                    arrSQL.Add(strSQL);
                }
                //Save Image


                bool result = SQLHelper.BatchExecuteNonQuery( arrSQL);
                    arrSQL = null;

                //Save Image
                 
                //if (IMG != null)
                //{
                //    using (SqlConnection con = new SqlConnection(SQLHelper.connectionString))
                //    {
                //        using (SqlCommand cmd = new SqlCommand("INSERT INTO Survey_img (SURVEY_ID, IMG) VALUES (@id, @image)"))
                //        {
                //            SQLHelper objHelp = new SQLHelper();
                //            cmd.Parameters.AddWithValue("@id", SURVEY_ID);
                //            cmd.Parameters.AddWithValue("@image", IMG);
                //            cmd.Connection = con;
                //            con.Open();
                //            cmd.ExecuteNonQuery();
                //            con.Close();
                //        }
                //    }

                //}

                //Save Image

                return result;
                     

                }
                catch (Exception ex)
                {
                    return false;
                throw ex;
                    
                }

             
        }


        public bool Update_Survey()
        {
            string strSQL = string.Empty;
            ArrayList arrSQL = new ArrayList();
            DateTime currDate = DateTime.Now;

            try
            {
                //HDR//
                strSQL = "UPDATE SURVEY " +
                    "SET [RECEIPT_NO_ACTUAL]='" + RECEIPT_NO_ACTUAL.Replace("'", "''") + "',QTY_DH_ACTUAL=" + QTY_DH_ACTUAL + ",[SURVEY_STATUS]='" + SURVEY_STATUS + "',REASON='" + REASON.Replace("'", "''") + "',REMARKS='" + REMARK + "' WHERE SURVEY_ID='" + SURVEY_ID + "'";
                arrSQL.Add(strSQL);
                 
                bool result = SQLHelper.BatchExecuteNonQuery(arrSQL);
                arrSQL = null;
                 
                return result;


            }
            catch (Exception ex)
            {
                return false;
                throw ex;

            }


        }


        //public bool Save_Survey(string strSurvey_ID,string UniqueCode)
        //{
        //    string strSQL = string.Empty;
        //    ArrayList arrSQL = new ArrayList();
        //    DateTime currDate = DateTime.Now;

        //    try
        //    {
        //        //HDR//
        //        strSQL = "INSERT INTO SURVEY ([SURVEY_ID],[PROJECT_ID],[DATE_ID],[OUTLET_ID],[MOBILE_NO],[NAME],[AGE],[CURR_BRAND],[UNIQUE_CODE],[CASHIER],AMT) ";
        //        strSQL += " VALUES ('" + strSurvey_ID + "','" + PROJECT_ID + "'," + DATE_ID.ToString() + ",'" + OUTLET_ID.Replace("'", "''") + "','" + MOBILE_NO.Replace("'", "''") + "','" + NAME.Replace("'", "''") + "','" + AGE.Replace("'", "''") + "','" + CURR_BRAND.Replace("'", "''") + "','" + UniqueCode.Replace("'", "''") + "','" + CASHIER.Replace("'", "''") + "'," + AMT + "')";
        //        arrSQL.Add(strSQL);
        //        bool result = SQLHelper.BatchExecuteNonQuery(arrSQL);
        //        arrSQL = null;

        //        //Save Image

        //        if (IMG != null)
        //        {
        //            using (SqlConnection con = new SqlConnection(SQLHelper.connectionString))
        //            {
        //                using (SqlCommand cmd = new SqlCommand("INSERT INTO Survey_img (SURVEY_ID, IMG) VALUES (@id, @image)"))
        //                {
        //                    SQLHelper objHelp = new SQLHelper();
        //                    cmd.Parameters.AddWithValue("@id", SURVEY_ID);
        //                    cmd.Parameters.AddWithValue("@image", IMG);
        //                    cmd.Connection = con;
        //                    con.Open();
        //                    cmd.ExecuteNonQuery();
        //                    con.Close();
        //                }
        //            }

        //        }

        //        //Save Image

        //        return result;


        //    }
        //    catch (Exception ex)
        //    {
        //        return false;
        //        throw ex;

        //    }


        //}


        public static bool Receipt_No_IsExist(string Project, string Store_CD, string Receipt_No)
        {

            string strSP = "[SP_Web_Survey_Receipt_No_Exist_GetList]";
            DataTable dt = default(DataTable);
            try
            {
                SqlParameter param_1 = new SqlParameter();
                param_1.SqlDbType = SqlDbType.VarChar;
                param_1.ParameterName = "@PROJECT";
                param_1.Value = Project;

                SqlParameter param_2 = new SqlParameter();
                param_2.SqlDbType = SqlDbType.VarChar;
                param_2.ParameterName = "@STORE_CD";
                param_2.Value = Store_CD;

                SqlParameter param_3 = new SqlParameter();
                param_3.SqlDbType = SqlDbType.VarChar;
                param_3.ParameterName = "@RECEIPT_NO";
                param_3.Value = Receipt_No;

                SqlParameter[] param = { param_1, param_2, param_3 };
                dt = SQLHelper.GetTableFromSP(strSP, param);
                if (dt != null && dt.Rows.Count > 0)
                {
                    //MobileNo = Common.GetString(dt.Rows[0]["Mobile_No"]);
                    //Last_Update = Common.GetString(dt.Rows[0]["Last_Update"]);
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static bool UniqueCode_IsExist(string Project, string Code,ref string MobileNo,ref string Last_Update)
        {

            string strSP = "[SP_Web_Survey_UniqueCode_Exist_GetList]";
            DataTable dt = default(DataTable);
            try
            {
                SqlParameter param_1 = new SqlParameter();
                param_1.SqlDbType = SqlDbType.VarChar;
                param_1.ParameterName = "@PROJECT";
                param_1.Value = Project;

                SqlParameter param_2 = new SqlParameter();
                param_2.SqlDbType = SqlDbType.VarChar;
                param_2.ParameterName = "@UNIQUE_CODE";
                param_2.Value = Code;

                SqlParameter[] param = { param_1, param_2 };
                dt = SQLHelper.GetTableFromSP(strSP, param);
                if (dt != null && dt.Rows.Count > 0)
                {
                    MobileNo = Common.GetString(dt.Rows[0]["Mobile_No"]);
                    Last_Update = Common.GetString(dt.Rows[0]["Last_Update"]);
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static bool IsExist_Temp_IMG(string Temp_ID)
        {

            string strSP = "[SP_Web_Survey_Get_Temp_IMG]";
            DataTable dt = default(DataTable);
            try
            {
                SqlParameter param_1 = new SqlParameter();
                param_1.SqlDbType = SqlDbType.VarChar;
                param_1.ParameterName = "@TEMP_ID";
                param_1.Value = Temp_ID;
                 
                SqlParameter[] param = { param_1 };
                dt = SQLHelper.GetTableFromSP(strSP, param);
                if (dt != null && dt.Rows.Count > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static bool UniqueCode_IsValid(string Project, string Code)
        {
             
            string strSP = "[SP_Web_Survey_UniqueCode_Valid_Getlist]";
            DataTable dt = default(DataTable);
            try
            {
                SqlParameter param_1 = new SqlParameter();
                param_1.SqlDbType = SqlDbType.VarChar;
                param_1.ParameterName = "@PROJECT";
                param_1.Value = Project;

                SqlParameter param_2 = new SqlParameter();
                param_2.SqlDbType = SqlDbType.VarChar;
                param_2.ParameterName = "@UNIQUE_CODE";
                param_2.Value = Code;

                SqlParameter[] param = { param_1, param_2 };
                dt = SQLHelper.GetTableFromSP(strSP, param);
                if (dt != null && dt.Rows.Count > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public static DataTable Get_Random(string Project)
        {
            double dblAmt;
            string strAmt;
            string strSP = "[SP_Web_Survey_Get_Random]";
            DataTable dt = default(DataTable);
            try
            {
                SqlParameter param_1 = new SqlParameter();
                param_1.SqlDbType = SqlDbType.VarChar;
                param_1.ParameterName = "@PROJECT";
                param_1.Value = Project;

                SqlParameter[] param = { param_1 };
                dt = SQLHelper.GetTableFromSP(strSP, param);
                if (dt != null && dt.Rows.Count > 0)
                {
                    //strAmt = dt.Rows[0][0].ToString();
                    //double.TryParse(strAmt, out dblAmt);

                    //return dblAmt;
                    return dt;
                }
                else
                {
                    return null;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //public static bool MobileNo_IsExist_ByDay(string Project, string Date_ID ,string Mobile_No)
        //{

        //    string strSP = "[SP_Web_Survey_Mobile_No_ByDay_GetList]";
        //    DataTable dt = default(DataTable);
        //    try
        //    {
        //        SqlParameter param_1 = new SqlParameter();
        //        param_1.SqlDbType = SqlDbType.VarChar;
        //        param_1.ParameterName = "@PROJECT";
        //        param_1.Value = Project;

        //        SqlParameter param_2 = new SqlParameter();
        //        param_2.SqlDbType = SqlDbType.Int;
        //        param_2.ParameterName = "@DATE_ID";
        //        param_2.Value = Date_ID;

        //        SqlParameter param_3 = new SqlParameter();
        //        param_3.SqlDbType = SqlDbType.VarChar;
        //        param_3.ParameterName = "@MOBILE_NO";
        //        param_3.Value = Mobile_No;

        //        SqlParameter[] param = { param_1, param_2, param_3 };
        //        dt = SQLHelper.GetTableFromSP(strSP, param);
        //        if (dt != null && dt.Rows.Count > 0)
        //        {
        //            return true;
        //        }
        //        else
        //        {
        //            return false;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        public static int Get_MobileNo_Count_ByDay(string Project, string Date_ID, string Mobile_No)
        {

            string strSP = "[SP_Web_Survey_Mobile_No_ByDay_GetList]";
            DataTable dt = default(DataTable);
            try
            {
                SqlParameter param_1 = new SqlParameter();
                param_1.SqlDbType = SqlDbType.VarChar;
                param_1.ParameterName = "@PROJECT";
                param_1.Value = Project;

                SqlParameter param_2 = new SqlParameter();
                param_2.SqlDbType = SqlDbType.Int;
                param_2.ParameterName = "@DATE_ID";
                param_2.Value = Date_ID;

                SqlParameter param_3 = new SqlParameter();
                param_3.SqlDbType = SqlDbType.VarChar;
                param_3.ParameterName = "@MOBILE_NO";
                param_3.Value = Mobile_No;

                SqlParameter[] param = { param_1, param_2, param_3 };
                dt = SQLHelper.GetTableFromSP(strSP, param);
                if (dt != null && dt.Rows.Count > 0)
                {
                    int intCount;
                    if(int.TryParse(dt.Rows[0]["RECORD_COUNT"].ToString(), out intCount))
                    {
                        return intCount;
                    }
                    else
                    {
                        return 0;
                    }
                    
                }
                else
                {
                    return 0;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static DataTable Get_List(string Project,string Store_Code  ,string Mobile_No)
        {

            string strSP = "[SP_Web_Survey_GetList]";
            DataTable dt = default(DataTable);
            try
            {
                SqlParameter param_1 = new SqlParameter();
                param_1.SqlDbType = SqlDbType.VarChar;
                param_1.ParameterName = "@PROJECT";
                param_1.Value = Project;

                SqlParameter param_2 = new SqlParameter();
                param_2.SqlDbType = SqlDbType.VarChar;
                param_2.ParameterName = "@STORE_CODE";
                param_2.Value = Store_Code;

                SqlParameter param_3 = new SqlParameter();
                param_3.SqlDbType = SqlDbType.VarChar;
                param_3.ParameterName = "@MOBILE_NO";
                param_3.Value = Mobile_No;

                SqlParameter[] param = { param_1, param_2 , param_3 };
                return SQLHelper.GetTableFromSP(strSP, param);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static DataTable Get_Outlet_Target(string Project, string Store_Code)
        {

            string strSP = "[SP_Web_Survey_Get_Target]";
            DataTable dt = default(DataTable);
            try
            {
                SqlParameter param_1 = new SqlParameter();
                param_1.SqlDbType = SqlDbType.VarChar;
                param_1.ParameterName = "@PROJECT";
                param_1.Value = Project;

                SqlParameter param_2 = new SqlParameter();
                param_2.SqlDbType = SqlDbType.VarChar;
                param_2.ParameterName = "@STORE_CD";
                param_2.Value = Store_Code;

                SqlParameter[] param = { param_1, param_2 };
                return SQLHelper.GetTableFromSP(strSP, param);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static DataTable Get_Outlet_Dtl(string Project, string Outlet_ID)
        {

            string strSP = "[SP_Web_Survey_Get_Outlet_Dtl]";
            DataTable dt = default(DataTable);
            try
            {
                SqlParameter param_1 = new SqlParameter();
                param_1.SqlDbType = SqlDbType.VarChar;
                param_1.ParameterName = "@PROJECT";
                param_1.Value = Project;

                SqlParameter param_2 = new SqlParameter();
                param_2.SqlDbType = SqlDbType.VarChar;
                param_2.ParameterName = "@OUTLET_ID";
                param_2.Value = Outlet_ID;
                 
                SqlParameter[] param = { param_1, param_2 };
                return SQLHelper.GetTableFromSP(strSP, param);
 
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        //public static DataTable Get_Outlet_Credit_Bal_Amt(string Project, string Outlet_ID)
        //{

        //    string strSP = "[SP_Web_Survey_Get_Outlet_Credit_Bal_Amt]";
        //    DataTable dt = default(DataTable);
        //    try
        //    {
        //        SqlParameter param_1 = new SqlParameter();
        //        param_1.SqlDbType = SqlDbType.VarChar;
        //        param_1.ParameterName = "@PROJECT";
        //        param_1.Value = Project;

        //        SqlParameter param_2 = new SqlParameter();
        //        param_2.SqlDbType = SqlDbType.VarChar;
        //        param_2.ParameterName = "@OUTLET_ID";
        //        param_2.Value = Outlet_ID;

        //        SqlParameter[] param = { param_1, param_2 };
        //        return SQLHelper.GetTableFromSP(strSP, param);

        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}


        public static DataTable Get_Survey_Dtl(string Project, string Survey_ID)
        {

            string strSP = "[SP_Web_Survey_GetDtl]";
            DataTable dt = default(DataTable);
            try
            {
                SqlParameter param_1 = new SqlParameter();
                param_1.SqlDbType = SqlDbType.VarChar;
                param_1.ParameterName = "@PROJECT";
                param_1.Value = Project;

                SqlParameter param_2 = new SqlParameter();
                param_2.SqlDbType = SqlDbType.VarChar;
                param_2.ParameterName = "@SURVEY_ID";
                param_2.Value = Survey_ID;

                SqlParameter[] param = { param_1, param_2 };
                return SQLHelper.GetTableFromSP(strSP, param);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static int Update_Survey_Status(string Survey_ID, string Survey_Status)
        {

            string strSP = "[SP_Web_Survey_Update_Status]";
            DataTable dt = default(DataTable);
            try
            {
                SqlParameter param_1 = new SqlParameter();
                param_1.SqlDbType = SqlDbType.VarChar;
                param_1.ParameterName = "@SURVEY_ID";
                param_1.Value = Survey_ID;

                SqlParameter param_2 = new SqlParameter();
                param_2.SqlDbType = SqlDbType.VarChar;
                param_2.ParameterName = "@SURVEY_STATUS";
                param_2.Value = Survey_Status;

                SqlParameter[] param = { param_1, param_2 };

                return SQLHelper.ExecuteNonQueryReturn(strSP, param);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


    }




}