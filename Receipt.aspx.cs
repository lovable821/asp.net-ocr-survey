using System;
using System.IO;
using System.Web.UI;

namespace Project_Survey
{
    public partial class Receipt : Page
    {
        protected void Button1_Click(object sender, EventArgs e)
        {
            // Save uploaded image
            if (fuUpload.HasFile)
            {
                string uploadFolder = Server.MapPath("~/upload/");
                if (!Directory.Exists(uploadFolder))
                    Directory.CreateDirectory(uploadFolder);

                string imageFileName = Path.GetFileName(fuUpload.FileName);
                string imagePath = Path.Combine(uploadFolder, imageFileName);
                fuUpload.SaveAs(imagePath);
            }

            // Save Excel file in upload folder (generate a blank file)
            string excelFileName = "Receipt_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";
            string excelPath = Server.MapPath("~/upload/" + excelFileName);
            using (FileStream fs = File.Create(excelPath))
            {
                // Optionally, write some default content or leave blank
            }

            // You can add further logic to handle form data here
        }
    }
}