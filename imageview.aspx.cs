using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Web.UI.WebControls;
namespace Survey
{

    public partial class imageview : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string constr = ConfigurationManager.ConnectionStrings["MyPatchContext"].ConnectionString;
            SqlConnection connection = new SqlConnection(constr);
            SqlCommand command = new SqlCommand("Select *from survey_img order by survey_id desc", connection);
            connection.Open();

            SqlDataReader reader = command.ExecuteReader();

            if (reader.HasRows)
            {
                if (reader.Read())
                {

                    img.ImageUrl = "data:image/png;base64," + Convert.ToBase64String((byte[])reader["Img"]);
                }
            }
            else
            {
                Console.WriteLine("No rows found.");
            }
            reader.Close();





            // Bitmap newBitmap = GetImageFromByteArray(File.ReadAllBytes(""));
        }
        private static readonly ImageConverter _imageConverter = new ImageConverter();


        //Converts image into Byte array
        // <returns>byte array image of a PNG file containing the image</returns>
        public static byte[] CopyImageToByteArray(System.Drawing.Image theImage)
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                theImage.Save(memoryStream, ImageFormat.Png);
                return memoryStream.ToArray();
            }
        }

        //Converts Byte Array ino image
        public static Bitmap GetImageFromByteArray(byte[] byteArray)
        {
            Bitmap bm = (Bitmap)_imageConverter.ConvertFrom(byteArray);

            if (bm != null && (bm.HorizontalResolution != (int)bm.HorizontalResolution ||
                               bm.VerticalResolution != (int)bm.VerticalResolution))
            {
                // Correct a strange glitch that has been observed in the test program when converting 
                //  from a PNG file image created by CopyImageToByteArray() - the dpi value "drifts" 
                //  slightly away from the nominal integer value
                bm.SetResolution((int)(bm.HorizontalResolution + 0.5f),
                                 (int)(bm.VerticalResolution + 0.5f));
            }

            return bm;
        }
    }
}