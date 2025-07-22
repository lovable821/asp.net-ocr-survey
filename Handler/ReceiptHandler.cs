using System;
using System.IO;
using System.Web;
using ClosedXML.Excel;
using Newtonsoft.Json.Linq;

namespace Project_Survey
{
    public class ReceiptHandler : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";

            try
            {
                string receiptNo = context.Request.Form["ReceiptNo"];
                string qtyDH = context.Request.Form["QtyDH"];
                string ocrDataJson = context.Request.Form["OcrData"];
                HttpPostedFile file = context.Request.Files["file"];

                if (string.IsNullOrEmpty(receiptNo) || string.IsNullOrEmpty(qtyDH))
                {
                    context.Response.Write("{\"success\": false, \"message\": \"All fields are required.\"}");
                    return;
                }

                JObject ocrData = null;
                if (!string.IsNullOrEmpty(ocrDataJson))
                {
                    try { ocrData = JObject.Parse(ocrDataJson); }
                    catch { ocrData = null; }
                }

                string uploadDir = context.Server.MapPath("~/Uploads/Receipts/");
                if (!Directory.Exists(uploadDir))
                {
                    Directory.CreateDirectory(uploadDir);
                }

                string datePart = DateTime.Now.ToString("yyyyMMdd");
                string fileName = $"Receipts_{datePart}.xlsx";
                string filePath = Path.Combine(uploadDir, fileName);

                bool fileExists = File.Exists(filePath);
                using (var workbook = fileExists ? new XLWorkbook(filePath) : new XLWorkbook())
                {
                    var worksheet = fileExists
                        ? workbook.Worksheet(1)
                        : workbook.Worksheets.Add("Receipts");

                    // Add headers if new file
                    if (!fileExists)
                    {
                        worksheet.Cell(1, 1).Value = "No";
                        worksheet.Cell(1, 2).Value = "ReceiptNo";
                        worksheet.Cell(1, 3).Value = "QtyDH";
                        worksheet.Cell(1, 4).Value = "Timestamp";
                        worksheet.Cell(1, 5).Value = "OCR_StoreCode";
                        worksheet.Cell(1, 6).Value = "OCR_InvoiceNo";
                        worksheet.Cell(1, 7).Value = "OCR_Date";
                        worksheet.Cell(1, 8).Value = "OCR_Time";
                        worksheet.Cell(1, 9).Value = "OCR_GrandTotal";
                        worksheet.Cell(1, 10).Value = "OCR_Items";
                    }

                    // Find the next empty row
                    int lastRow = worksheet.LastRowUsed()?.RowNumber() ?? 1;
                    if (lastRow == 1 && worksheet.Cell(1, 1).IsEmpty())
                        lastRow = 0; // No data yet

                    int newRow = lastRow + 1;

                    worksheet.Cell(newRow, 1).Value = newRow - 1; // Row number (No)
                    worksheet.Cell(newRow, 2).Value = receiptNo;
                    worksheet.Cell(newRow, 3).Value = qtyDH;
                    worksheet.Cell(newRow, 4).Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                    // Write OCR data if available
                    if (ocrData != null)
                    {
                        worksheet.Cell(newRow, 5).Value = ""; // StoreCode not available
                        worksheet.Cell(newRow, 6).Value = (string)ocrData["InvoiceNo"];
                        worksheet.Cell(newRow, 7).Value = (string)ocrData["Date"];
                        worksheet.Cell(newRow, 8).Value = (string)ocrData["Time"];
                        worksheet.Cell(newRow, 9).Value = ocrData["GrandTotal"] != null ? ocrData["GrandTotal"].ToString() : "";
                        worksheet.Cell(newRow, 10).Value = ocrData["Items"] != null ? ocrData["Items"].ToString(Newtonsoft.Json.Formatting.None) : "";
                    }

                    workbook.SaveAs(filePath);
                }

                // Save the uploaded image file
                if (file != null && file.ContentLength > 0)
                {
                    string uploadFilePath = context.Server.MapPath("~/Uploads/" + Path.GetFileName(file.FileName));
                    file.SaveAs(uploadFilePath);
                }

                string relativeExcelPath = "~/Uploads/Receipts/" + fileName;
                context.Response.Write("{\"success\": true, \"filePath\": \"" + relativeExcelPath + "\"}");
            }
            catch (Exception ex)
            {
                context.Response.Write("{\"success\": false, \"message\": \"" + ex.Message + "\"}");
            }
        }

        public bool IsReusable
        {
            get { return false; }
        }
    }
}