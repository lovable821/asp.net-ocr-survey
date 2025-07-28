using System;
using System.Web;
using Google.Cloud.Vision.V1;
using System.Linq;
using Newtonsoft.Json;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace Project_Survey
{
    public class OCRHandler : IHttpHandler
    {
        private static readonly List<string> AllowedSkus = new List<string> { "Dunhill" };

        private bool IsKKReceipt(string text)
        {
            return text.IndexOf("KK SUPERMART", StringComparison.OrdinalIgnoreCase) >= 0
                || text.IndexOf("KK SUPERSTORE", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private bool IsCaltexReceipt(string text)
        {
            var normalized = Regex.Replace(text, "\\s+", " ").ToLowerInvariant();
            return Regex.IsMatch(normalized, @"yi[mh]? langat s[od]n bhd", RegexOptions.IgnoreCase)
                && Regex.IsMatch(normalized, @"xpresspoint", RegexOptions.IgnoreCase);
        }

        private bool IsCatlex2Receipt(string text)
        {
            return text.IndexOf("LEAN HUAT & CO", StringComparison.OrdinalIgnoreCase) >= 0
                && text.IndexOf("CALTEX", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private bool IsNewTypeReceipt(string text)
        {
            return text.IndexOf("MyNews", StringComparison.OrdinalIgnoreCase) >= 0
                || text.IndexOf("CU", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private bool IsBhpReceipt(string text)
        {
            var normalized = Regex.Replace(text, "\\s+", " ").ToLowerInvariant();
            bool hasBhp = normalized.Contains("bhp") || normalized.Contains("bhpetrol") || normalized.Contains("bhp petrol")
                || normalized.Contains("bhpro") // OCR error variant
                || Regex.IsMatch(normalized, @"b[8h][p]", RegexOptions.IgnoreCase)
                || Regex.IsMatch(normalized, @"bh[\\s-]*petrol", RegexOptions.IgnoreCase)
                || Regex.IsMatch(text, @"BHPETROL", RegexOptions.IgnoreCase)
                || Regex.IsMatch(text, @"BHPRO", RegexOptions.IgnoreCase);
            if (IsKKReceipt(text) || IsNewTypeReceipt(text))
                return false;
            return hasBhp;
        }

        private bool IsPetronasReceipt(string text)
        {
            // Match "PETRONAS" or Petronas station names
            return Regex.IsMatch(text, @"PETRONAS", RegexOptions.IgnoreCase)
                || Regex.IsMatch(text, @"PS\s+Damansara", RegexOptions.IgnoreCase)
                || Regex.IsMatch(text, @"TITIAN ENOLILS", RegexOptions.IgnoreCase);
        }

        private bool IsShellReceipt(string text)
        {
            // Match "SHELL" or Shell station patterns
            return Regex.IsMatch(text, @"\bSHELL\b", RegexOptions.IgnoreCase)
                || Regex.IsMatch(text, @"Download Shell App", RegexOptions.IgnoreCase)
                || Regex.IsMatch(text, @"Muat turun Aplikasi Shell", RegexOptions.IgnoreCase);
        }

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            try
            {
                HttpPostedFile file = context.Request.Files["file"];
                if (file == null || file.ContentLength == 0)
                {
                    context.Response.Write("{\"success\": false, \"message\": \"No file uploaded.\"}");
                    return;
                }

                Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", @"C:\keys\receipt-ocr-459704-c1d8332bac39.json");
                var client = ImageAnnotatorClient.Create();

                using (var stream = file.InputStream)
                {
                    var image = Google.Cloud.Vision.V1.Image.FromStream(stream);
                    var response = client.DetectText(image);
                    string extractedText = string.Join(" ", response.Select(annotation => annotation.Description));

                    object receiptData;
                    if (IsKKReceipt(extractedText))
                        receiptData = ParseKKReceiptText(extractedText);
                    else if (IsNewTypeReceipt(extractedText))
                        receiptData = ParseNewTypeReceiptText(extractedText);
                    else if (IsBhpReceipt(extractedText))
                        receiptData = ParseBhpReceiptText(extractedText);
                    else if (IsCatlex2Receipt(extractedText))
                        receiptData = ParseCatlex2ReceiptText(extractedText);
                    else if (IsCaltexReceipt(extractedText))
                        receiptData = ParseCaltexReceiptText(extractedText);
                    else if (IsPetronasReceipt(extractedText))
                        receiptData = ParsePetronasReceiptText(extractedText);
                    else if (IsShellReceipt(extractedText))
                        receiptData = ParseShellReceiptText(extractedText);
                    else
                        receiptData = ParseReceiptText(extractedText);

                    string jsonResponse = JsonConvert.SerializeObject(new
                    {
                        success = true,
                        data = receiptData,
                        text = extractedText
                    }, Formatting.Indented);
                    context.Response.Write(jsonResponse);
                }
            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message.Replace("\\", "\\\\").Replace("\"", "\\\"");
                context.Response.Write("{\"success\": false, \"message\": \"" + errorMessage + "\"}");
            }
        }

        // Helper to filter only Dunhill items
        private List<object> FilterDunhillItems(List<object> items)
        {
            return items.Where(i =>
                i.GetType().GetProperty("Item")?.GetValue(i)?.ToString().ToLower().Contains("dunhill") == true
            ).ToList();
        }

        private object ParseReceiptText(string text)
        {
            var invoiceNo = ExtractInvoiceOrReceiptNo(text);
            decimal? grandTotal = null;
            var grandTotalMatch = Regex.Match(text, @"Grand\s*Total\s*[:!]?[\s\r\n]*([0-9]+\.[0-9]{2})", RegexOptions.IgnoreCase);
            if (!grandTotalMatch.Success)
            {
                var fallbackMatch = Regex.Match(text, @"Grand\s*Total[^\d]*([\d]+\.[\d]{2})", RegexOptions.IgnoreCase);
                if (fallbackMatch.Success && decimal.TryParse(fallbackMatch.Groups[1].Value, out var fallbackTotal))
                    grandTotal = fallbackTotal;
            }
            else if (decimal.TryParse(grandTotalMatch.Groups[1].Value, out var total))
            {
                grandTotal = total;
            }
            var items = ExtractDunhillItems(text);
            items = FilterDunhillItems(items);
            return new
            {
                InvoiceNo = invoiceNo,
                Items = items.Count > 0 ? items : null,
                GrandTotal = grandTotal,
                type = "General"
            };
        }

        private object ParseKKReceiptText(string text)
        {
            var invoiceNoMatch = Regex.Match(text, @"Tax\s*Inv(?:oice)?\s*[:\-]?\s*([A-Za-z0-9]+)", RegexOptions.IgnoreCase);
            var invoiceNo = invoiceNoMatch.Success ? invoiceNoMatch.Groups[1].Value : ExtractInvoiceOrReceiptNo(text);

            var dateTimeMatch = Regex.Match(text, @"Date\s*[:\-]?\s*(\d{2}/\d{2}/\d{4})\s*(\d{2}:\d{2}:\d{2})", RegexOptions.IgnoreCase);
            string date = dateTimeMatch.Success ? dateTimeMatch.Groups[1].Value : null;
            string time = dateTimeMatch.Success ? dateTimeMatch.Groups[2].Value : null;

            decimal? grandTotal = null;
            var totalToPayMatch = Regex.Match(text, @"Total\s*to\s*Pay\s*[\r\n\s]*([\d]+\.[\d]{2})", RegexOptions.IgnoreCase);
            if (totalToPayMatch.Success && decimal.TryParse(totalToPayMatch.Groups[1].Value, out var totalToPay))
                grandTotal = totalToPay;
            else
            {
                var allTotals = Regex.Matches(text, @"([\d]+\.[\d]{2})");
                if (allTotals.Count > 0 && decimal.TryParse(allTotals[allTotals.Count - 1].Groups[1].Value, out var lastTotal))
                    grandTotal = lastTotal;
            }

            var items = new List<object>();
            var dunhillPattern = @"DUNHILL\s*EVO\s*\(RED\)\s*20[\s\r\n]+([\d]+\.[\d]{2})[\s\r\n]+([\d]+\.[\d]{2})[\s\r\n]+(\d+)[\s\r\n]+([\d]+\.[\d]{2})";
            var dunhillMatch = Regex.Match(text, dunhillPattern, RegexOptions.IgnoreCase);
            if (dunhillMatch.Success)
            {
                string itemName = "Dunhill EVO (RED) 20";
                decimal unitPrice = decimal.Parse(dunhillMatch.Groups[1].Value);
                int qty = int.Parse(dunhillMatch.Groups[3].Value);
                decimal totalPrice = decimal.Parse(dunhillMatch.Groups[4].Value);
                items.Add(new { Item = itemName, UnitPrice = unitPrice, Quantity = qty, TotalPrice = totalPrice });
            }
            else
            {
                var genericPattern = @"DUNHILL[^\r\n]*?(\d+)[^\r\n]*?([\d]+\.[\d]{2})";
                var genericMatches = Regex.Matches(text, genericPattern, RegexOptions.IgnoreCase);
                foreach (Match m in genericMatches)
                {
                    string itemName = "Dunhill";
                    int qty = int.Parse(m.Groups[1].Value);
                    decimal totalPrice = decimal.Parse(m.Groups[2].Value);
                    items.Add(new { Item = itemName, UnitPrice = (decimal?)null, Quantity = qty, TotalPrice = totalPrice });
                }
            }   

            items = FilterDunhillItems(items);
            return new
            {
                InvoiceNo = invoiceNo,
                Items = items.Count > 0 ? items : null,
                GrandTotal = grandTotal,
                Date = date,
                Time = time,
                type = "KK"
            };
        }

        private object ParseNewTypeReceiptText(string text)
        {
            var invoiceNoMatch = Regex.Match(text, @"Bill\s*No\s*#?\s*([A-Za-z0-9]+)", RegexOptions.IgnoreCase);
            var invoiceNo = invoiceNoMatch.Success ? invoiceNoMatch.Groups[1].Value : ExtractInvoiceOrReceiptNo(text);

            string date = null, time = null;
            var dateTimeMatch = Regex.Match(text, @"(\d{2}/\d{2}/\d{4})\s*(\d{2}:\d{2})", RegexOptions.IgnoreCase);
            if (dateTimeMatch.Success)
            {
                date = dateTimeMatch.Groups[1].Value;
                time = dateTimeMatch.Groups[2].Value;
            }
            else
            {
                var altDateTimeMatch = Regex.Match(text, @"(\d{2}-[A-Za-z]{3}-\d{4})\s*(\d{2}:\d{2}:\d{2})", RegexOptions.IgnoreCase);
                if (altDateTimeMatch.Success)
                {
                    date = altDateTimeMatch.Groups[1].Value;
                    time = altDateTimeMatch.Groups[2].Value;
                }
            }

            decimal? grandTotal = null;
            var grandTotalMatch = Regex.Match(text, @"GRAND\s*TOTAL[\s:]*([\d]+\.[\d]{2})", RegexOptions.IgnoreCase);
            if (grandTotalMatch.Success && decimal.TryParse(grandTotalMatch.Groups[1].Value, out var gt))
                grandTotal = gt;
            else
            {
                var amountMatch = Regex.Match(text, @"Amount\s*\(RM\)\s*:\s*([\d]+\.[\d]{2})", RegexOptions.IgnoreCase);
                if (amountMatch.Success && decimal.TryParse(amountMatch.Groups[1].Value, out var amt))
                    grandTotal = amt;
                else
                {
                    var allTotals = Regex.Matches(text, @"([\d]+\.[\d]{2})");
                    if (allTotals.Count > 0 && decimal.TryParse(allTotals[allTotals.Count - 1].Groups[1].Value, out var lastTotal))
                        grandTotal = lastTotal;
                }
            }

            var items = new List<object>();
            var itemPattern = @"(DUNHILL[^\r\n]*)(?:\s*20S|\s*20S \(NEW\)|\s*20)?\s*(\d+)?\s*([\d]+\.[\d]{2})";
            var itemMatches = Regex.Matches(text, itemPattern, RegexOptions.IgnoreCase);
            foreach (Match m in itemMatches)
            {
                string itemName = m.Groups[1].Value.Trim();
                int qty = 1;
                decimal price = decimal.Parse(m.Groups[3].Value);
                if (m.Groups[2].Success && int.TryParse(m.Groups[2].Value, out var q))
                    qty = q;
                items.Add(new { Item = itemName, UnitPrice = price / qty, Quantity = qty, TotalPrice = price });
            }

            if (items.Count == 0)
            {
                var tablePattern = @"(DUNHILL[^\r\n]*)\s*\n?(\d+)\s*\n?([\d]+\.[\d]{2})";
                var tableMatches = Regex.Matches(text, tablePattern, RegexOptions.IgnoreCase);
                foreach (Match m in tableMatches)
                {
                    string itemName = m.Groups[1].Value.Trim();
                    int qty = int.Parse(m.Groups[2].Value);
                    decimal price = decimal.Parse(m.Groups[3].Value);
                    items.Add(new { Item = itemName, UnitPrice = price / qty, Quantity = qty, TotalPrice = price });
                }
            }

            items = FilterDunhillItems(items);
            return new
            {
                InvoiceNo = invoiceNo,
                Items = items.Count > 0 ? items : null,
                GrandTotal = grandTotal,
                Date = date,
                Time = time,
                type = "MyNews && CC"
            };
        }

        private object ParseBhpReceiptText(string text)
        {
            var invoiceNo = ExtractInvoiceOrReceiptNo(text);
            decimal? grandTotal = null;
            var grandTotalMatch = Regex.Match(text, @"Grand\s*Total\s*[:\s-]*([\d]+\.[\d]{2})", RegexOptions.IgnoreCase);
            if (grandTotalMatch.Success)
                grandTotal = decimal.Parse(grandTotalMatch.Groups[1].Value);

            string date = null, time = null;
            var dateMatch = Regex.Match(text, @"Date\s*[:\s-]*([0-9]{1,2}\s*[A-Za-z]{3,}\s*[0-9]{4})", RegexOptions.IgnoreCase);
            if (dateMatch.Success)
                date = dateMatch.Groups[1].Value.Trim();

            // Updated time extraction: handles "Time : 20:51:19 Invoice No. ..." and "Time Invoice No. : 4EXDB5ZA : 21:01:53"
            var timeMatch = Regex.Match(text, @"Time(?:\s*Invoice No\.\s*:\s*[A-Za-z0-9]+)?\s*:\s*([0-9]{2}:[0-9]{2}:[0-9]{2})", RegexOptions.IgnoreCase);
            if (!timeMatch.Success)
            {
                // Fallback: match last time-like value after "Time"
                timeMatch = Regex.Match(text, @"Time[^\d]*([0-9]{2}:[0-9]{2}:[0-9]{2})", RegexOptions.IgnoreCase);
            }
            if (timeMatch.Success)
                time = timeMatch.Groups[1].Value.Trim();

            var items = new List<object>();
            var itemPattern = @"DUNHILL\s+([A-Z'0-9 ]+)\s*@([\d]+\.[\d]{2})\s*x(\d+)\s*([\d]+\.[\d]{2})";
            var itemMatches = Regex.Matches(text, itemPattern, RegexOptions.IgnoreCase);
            foreach (Match m in itemMatches)
            {
                string itemName = "Dunhill " + m.Groups[1].Value.Trim();
                decimal unitPrice = decimal.Parse(m.Groups[2].Value);
                int qty = int.Parse(m.Groups[3].Value);
                decimal totalPrice = decimal.Parse(m.Groups[4].Value);
                items.Add(new { Item = itemName, UnitPrice = unitPrice, Quantity = qty, TotalPrice = totalPrice });
            }
            if (items.Count == 0)
            {
                var singleItemPattern = @"DUNHILL\s+([A-Z'0-9 ]+)\s*@([\d]+\.[\d]{2})\s*x(\d+)";
                var singleItemMatch = Regex.Match(text, singleItemPattern, RegexOptions.IgnoreCase);
                if (singleItemMatch.Success)
                {
                    string itemName = "Dunhill " + singleItemMatch.Groups[1].Value.Trim();
                    decimal unitPrice = decimal.Parse(singleItemMatch.Groups[2].Value);
                    int qty = int.Parse(singleItemMatch.Groups[3].Value);
                    decimal totalPrice = unitPrice * qty;
                    items.Add(new { Item = itemName, UnitPrice = unitPrice, Quantity = qty, TotalPrice = totalPrice });
                }
            }

            items = FilterDunhillItems(items);
            return new
            {
                InvoiceNo = invoiceNo,
                Items = items.Count > 0 ? items : null,
                GrandTotal = grandTotal,
                Date = date,
                Time = time,
                type = "Bhp"
            };
        }

        private object ParseCaltexReceiptText(string text)
        {
            var invoiceNoMatch = Regex.Match(text, @"Receipt\s*No\s*:?[\s\r\n]*([A-Za-z0-9]+)", RegexOptions.IgnoreCase);
            var invoiceNo = invoiceNoMatch.Success ? invoiceNoMatch.Groups[1].Value : ExtractInvoiceOrReceiptNo(text);

            // Date and Time
            string date = null, time = null;
            var dateMatch = Regex.Match(text, @"Sales\s*Date\s*:?[\s\r\n]*([0-9]{2}/[0-9]{2}/[0-9]{4})", RegexOptions.IgnoreCase);
            if (dateMatch.Success)
                date = dateMatch.Groups[1].Value;
            var timeMatch = Regex.Match(text, @"Print\s*On\s*:?[\s\r\n]*([0-9]{2}/[0-9]{2}/[0-9]{4})\s*([0-9]{2}:[0-9]{2}:[0-9]{2})", RegexOptions.IgnoreCase);
            if (timeMatch.Success)
                time = timeMatch.Groups[2].Value;

            // Grand Total
            decimal? grandTotal = null;
            var grandTotalMatch = Regex.Match(text, @"Grand\s*Total\s*:?[\s\r\n]*([\d]+\.[\d]{2})", RegexOptions.IgnoreCase);
            if (grandTotalMatch.Success && decimal.TryParse(grandTotalMatch.Groups[1].Value, out var gt))
                grandTotal = gt;

            // Dunhill items
            var items = new List<object>();
            var itemPattern = @"DUNHILL\s+([A-Za-z0-9\(\) ]+)\s*\d{10,}\s*([0-9]+)\s*([\d]+\.[\d]{2})\s*([\d]+\.[\d]{2})";
            var itemMatches = Regex.Matches(text, itemPattern, RegexOptions.IgnoreCase);
            foreach (Match m in itemMatches)
            {
                string itemName = "Dunhill " + m.Groups[1].Value.Trim();
                int qty = int.Parse(m.Groups[2].Value);
                decimal unitPrice = decimal.Parse(m.Groups[3].Value);
                decimal totalPrice = decimal.Parse(m.Groups[4].Value);
                items.Add(new { Item = itemName, UnitPrice = unitPrice, Quantity = qty, TotalPrice = totalPrice });
            }
            // Fallback for single item line
            if (items.Count == 0)
            {
                var singlePattern = @"DUNHILL\s+([A-Za-z0-9\(\) ]+)\s*\d{10,}\s*([0-9]+)\s*([\d]+\.[\d]{2})";
                var singleMatch = Regex.Match(text, singlePattern, RegexOptions.IgnoreCase);
                if (singleMatch.Success)
                {
                    string itemName = "Dunhill " + singleMatch.Groups[1].Value.Trim();
                    int qty = int.Parse(singleMatch.Groups[2].Value);
                    decimal unitPrice = decimal.Parse(singleMatch.Groups[3].Value);
                    decimal totalPrice = unitPrice * qty;
                    items.Add(new { Item = itemName, UnitPrice = unitPrice, Quantity = qty, TotalPrice = totalPrice });
                }
            }
            // Fallback for table style
            if (items.Count == 0)
            {
                var tablePattern = @"DUNHILL\s+([A-Za-z0-9\(\) ]+)[^\d]*(\d+)[^\d]*([\d]+\.[\d]{2})[^\d]*([\d]+\.[\d]{2})";
                var tableMatches = Regex.Matches(text, tablePattern, RegexOptions.IgnoreCase);
                foreach (Match m in tableMatches)
                {
                    string itemName = "Dunhill " + m.Groups[1].Value.Trim();
                    int qty = int.Parse(m.Groups[2].Value);
                    decimal unitPrice = decimal.Parse(m.Groups[3].Value);
                    decimal totalPrice = decimal.Parse(m.Groups[4].Value);
                    items.Add(new { Item = itemName, UnitPrice = unitPrice, Quantity = qty, TotalPrice = totalPrice });
                }
            }
            items = FilterDunhillItems(items);
            return new
            {
                InvoiceNo = invoiceNo,
                Items = items.Count > 0 ? items : null,
                GrandTotal = grandTotal,
                Date = date,
                Time = time,
                type = "Catlex"
            };
        }

        private object ParsePetronasReceiptText(string text)
        {
            var invoiceNo = ExtractInvoiceOrReceiptNo(text);
            decimal? grandTotal = null;
            var totalMatch = Regex.Match(text, @"Grand\s*Total[^\d]*([\d]+\.[\d]{2})", RegexOptions.IgnoreCase);
            if (totalMatch.Success && decimal.TryParse(totalMatch.Groups[1].Value, out var gt))
                grandTotal = gt;
            // Extract date and time in all shown formats
            string date = null, time = null;
            // e.g. "DATE : 15 JUL 2025 TIME : 20 : 56 : 16"
            var dateTimeMatch = Regex.Match(text, @"DATE\s*[:\s]*([0-9]{1,2}\s*[A-Za-z]{3,}\s*[0-9]{4})\s*TIME\s*[:\s]*([0-9]{2}\s*:\s*[0-9]{2}\s*:\s*[0-9]{2})", RegexOptions.IgnoreCase);
            if (dateTimeMatch.Success)
            {
                date = dateTimeMatch.Groups[1].Value.Trim();
                time = dateTimeMatch.Groups[2].Value.Replace(" ", "");
            }
            else
            {
                // Try to match date and time separately
                var dateMatch = Regex.Match(text, @"DATE\s*[:\s]*([0-9]{1,2}\s*[A-Za-z]{3,}\s*[0-9]{4})", RegexOptions.IgnoreCase);
                if (dateMatch.Success)
                    date = dateMatch.Groups[1].Value.Trim();
                var timeMatch = Regex.Match(text, @"TIME\s*[:\s]*([0-9]{2}\s*:\s*[0-9]{2}\s*:\s*[0-9]{2})", RegexOptions.IgnoreCase);
                if (timeMatch.Success)
                    time = timeMatch.Groups[1].Value.Replace(" ", "");
            }
            var items = ExtractDunhillItems(text);
            items = FilterDunhillItems(items);
            return new
            {
                InvoiceNo = invoiceNo,
                Items = items.Count > 0 ? items : null,
                GrandTotal = grandTotal,
                Date = date,
                Time = time,
                type = "Petronas"
            };
        }

        private object ParseShellReceiptText(string text)
        {
            var invoiceNo = ExtractInvoiceOrReceiptNo(text);
            decimal? grandTotal = null;
            var grandTotalMatch = Regex.Match(text, @"Grand\s*Total\s*[:\s-]*([\d]+\.[\d]{2})", RegexOptions.IgnoreCase);
            if (grandTotalMatch.Success)
                grandTotal = decimal.Parse(grandTotalMatch.Groups[1].Value);

            string date = null, time = null;
            var dateTimeMatch = Regex.Match(text, @"Date\s*Time\s*:\s*([0-9]{1,2}\s*[A-Za-z]{3,}\s*[0-9]{4})\s*:\s*([0-9]{2}:[0-9]{2}:[0-9]{2})", RegexOptions.IgnoreCase);
            if (dateTimeMatch.Success)
            {
                date = dateTimeMatch.Groups[1].Value.Trim();
                time = dateTimeMatch.Groups[2].Value.Trim();
            }
            else
            {
                var dateMatch = Regex.Match(text, @"Date\s*[:\s-]*([0-9]{1,2}\s*[A-Za-z]{3,}\s*[0-9]{4})", RegexOptions.IgnoreCase);
                if (dateMatch.Success)
                    date = dateMatch.Groups[1].Value.Trim();
                var timeMatch = Regex.Match(text, @"Time\s*[:\s-]*([0-9]{2}:[0-9]{2}:[0-9]{2})", RegexOptions.IgnoreCase);
                if (timeMatch.Success)
                    time = timeMatch.Groups[1].Value.Trim();
            }

            var items = new List<object>();
            // Existing patterns
            var itemPattern = @"Dunhill\s+([A-Za-z0-9 ]+)\s*@([\d]+\.[\d]{2})\s*x(\d+)\s*([\d]+\.[\d]{2})";
            var itemMatches = Regex.Matches(text, itemPattern, RegexOptions.IgnoreCase);
            foreach (Match m in itemMatches)
            {
                string itemName = "Dunhill " + m.Groups[1].Value.Trim();
                decimal unitPrice = decimal.Parse(m.Groups[2].Value);
                int qty = int.Parse(m.Groups[3].Value);
                decimal totalPrice = decimal.Parse(m.Groups[4].Value);
                items.Add(new { Item = itemName, UnitPrice = unitPrice, Quantity = qty, TotalPrice = totalPrice });
            }
            if (items.Count == 0)
            {
                var singleItemPattern = @"Dunhill\s+([A-Za-z0-9 ]+)\s*@([\d]+\.[\d]{2})\s*x(\d+)";
                var singleItemMatch = Regex.Match(text, singleItemPattern, RegexOptions.IgnoreCase);
                if (singleItemMatch.Success)
                {
                    string itemName = "Dunhill " + singleItemMatch.Groups[1].Value.Trim();
                    decimal unitPrice = decimal.Parse(singleItemMatch.Groups[2].Value);
                    int qty = int.Parse(singleItemMatch.Groups[3].Value);
                    decimal totalPrice = unitPrice * qty;
                    items.Add(new { Item = itemName, UnitPrice = unitPrice, Quantity = qty, TotalPrice = totalPrice });
                }
            }
            // NEW: Handle pattern like "Dunhill Red 20s ... @17.70 x1 17.70"
            if (items.Count == 0)
            {
                var fallbackPattern = @"Dunhill\s+([A-Za-z0-9 ]+).*?@([\d]+\.[\d]{2})\s*x(\d+)\s*([\d]+\.[\d]{2})";
                var fallbackMatch = Regex.Match(text, fallbackPattern, RegexOptions.IgnoreCase);
                if (fallbackMatch.Success)
                {
                    string itemName = "Dunhill " + fallbackMatch.Groups[1].Value.Trim();
                    decimal unitPrice = decimal.Parse(fallbackMatch.Groups[2].Value);
                    int qty = int.Parse(fallbackMatch.Groups[3].Value);
                    decimal totalPrice = decimal.Parse(fallbackMatch.Groups[4].Value);
                    items.Add(new { Item = itemName, UnitPrice = unitPrice, Quantity = qty, TotalPrice = totalPrice });
                }
            }
            // NEW: Handle "Dunhill Red 20s" followed by "@17.70 x1" and "17.70" on separate lines
            if (items.Count == 0)
            {
                var namePattern = @"Dunhill\s+([A-Za-z0-9 ]+)";
                var nameMatch = Regex.Match(text, namePattern, RegexOptions.IgnoreCase);
                if (nameMatch.Success)
                {
                    string itemName = "Dunhill " + nameMatch.Groups[1].Value.Trim();
                    var priceQtyPattern = @"@([\d]+\.[\d]{2})\s*x(\d+)";
                    var priceQtyMatch = Regex.Match(text, priceQtyPattern, RegexOptions.IgnoreCase);
                    var totalPattern = @"\s([\d]+\.[\d]{2})";
                    var totalMatch = Regex.Match(text, totalPattern, RegexOptions.IgnoreCase);
                    if (priceQtyMatch.Success)
                    {
                        decimal unitPrice = decimal.Parse(priceQtyMatch.Groups[1].Value);
                        int qty = int.Parse(priceQtyMatch.Groups[2].Value);
                        decimal totalPrice = totalMatch.Success ? decimal.Parse(totalMatch.Groups[1].Value) : unitPrice * qty;
                        items.Add(new { Item = itemName, UnitPrice = unitPrice, Quantity = qty, TotalPrice = totalPrice });
                    }
                }
            }

            items = FilterDunhillItems(items);
            return new
            {
                InvoiceNo = invoiceNo,
                Items = items.Count > 0 ? items : null,
                GrandTotal = grandTotal,
                Date = date,
                Time = time,
                type = "Shell",
                IsInvoiceNo_Existed = true,
                Prev_Submission_Date = "2025-01-01"
            };
        }

        private object ParseCatlex2ReceiptText(string text)
        {
            var invoiceNo = ExtractInvoiceOrReceiptNo(text);

            // Extract date and time (e.g., 16/07/25 14:41)
            string date = null, time = null;
            var dateTimeMatch = Regex.Match(text, @"(\d{2}/\d{2}/\d{2})\s+(\d{2}:\d{2})", RegexOptions.IgnoreCase);
            if (dateTimeMatch.Success)
            {
                date = dateTimeMatch.Groups[1].Value;
                time = dateTimeMatch.Groups[2].Value;
            }

            // Improved: tolerant to line breaks and spacing
            var items = new List<object>();
            // Handles "2 x\nDunhill Red Classic\n...\nRM\n17.70\n...\nRM\n35.40"
            var multiLinePattern = @"(\d+)\s*x\s*[\r\n]+Dunhill\s+([A-Za-z ]+)[\s\S]*?RM\s*([\d]+\.[\d]{2})[\s\S]*?RM\s*([\d]+\.[\d]{2})";
            var multiLineMatches = Regex.Matches(text, multiLinePattern, RegexOptions.IgnoreCase);
            foreach (Match m in multiLineMatches)
            {
                int qty = int.Parse(m.Groups[1].Value);
                string itemName = "Dunhill " + m.Groups[2].Value.Trim();
                decimal unitPrice = decimal.Parse(m.Groups[3].Value);
                decimal totalPrice = decimal.Parse(m.Groups[4].Value);
                items.Add(new { Item = itemName, UnitPrice = unitPrice, Quantity = qty, TotalPrice = totalPrice });
            }

            // Fallback for single item: "Dunhill Red Classic ... RM 17.70"
            if (items.Count == 0)
            {
                var singleItemPattern = @"Dunhill\s+([A-Za-z ]+)[^\d]+RM\s*([\d]+\.[\d]{2})";
                var singleItemMatch = Regex.Match(text, singleItemPattern, RegexOptions.IgnoreCase);
                if (singleItemMatch.Success)
                {
                    string itemName = "Dunhill " + singleItemMatch.Groups[1].Value.Trim();
                    decimal price = decimal.Parse(singleItemMatch.Groups[2].Value);
                    items.Add(new { Item = itemName, UnitPrice = price, Quantity = 1, TotalPrice = price });
                }
            }

            // Extract grand total (prefer "Total net", fallback to last "RM <amount>")
            decimal? grandTotal = null;
            var totalNetMatch = Regex.Match(text, @"Total\s*net[^\d]*RM\s*([\d]+\.[\d]{2})", RegexOptions.IgnoreCase);
            if (totalNetMatch.Success)
                grandTotal = decimal.Parse(totalNetMatch.Groups[1].Value);
            else
            {
                // Fallback: last "RM <amount>" in the text
                var rmMatches = Regex.Matches(text, @"RM\s*([\d]+\.[\d]{2})", RegexOptions.IgnoreCase);
                if (rmMatches.Count > 0)
                    grandTotal = decimal.Parse(rmMatches[rmMatches.Count - 1].Groups[1].Value);
            }

            return new
            {
                InvoiceNo = invoiceNo,
                Items = items.Count > 0 ? items : null,
                GrandTotal = grandTotal,
                Date = date,
                Time = time,
                type = "Catlex2",
                IsInvoiceNo_Existed = false,
                Prev_Submission_Date = "2025-01-01"
            };
        }

        private string ExtractInvoiceOrReceiptNo(string text)
        {
            var patterns = new[]
            {
                @"Invoice\s*No\.?\s*[:\s-]*([A-Za-z0-9]+)",
                @"INV\s*NO\.?\s*[:\s-]*([A-Za-z0-9]+)",
                @"Receipt\s*No\.?\s*[:\s-]*([A-Za-z0-9]+)",
                @"Bill\s*No\.?\s*[:\s-#]*([A-Za-z0-9]+)",
                @"Transaction\s*number\s*[:\s-]*([A-Za-z0-9]+)"
            };
            foreach (var pattern in patterns)
            {
                var match = Regex.Match(text, pattern, RegexOptions.IgnoreCase);
                if (match.Success)
                    return match.Groups[1].Value;
            }
            return null;
        }

        public bool IsReusable => false;

        private List<object> ExtractDunhillItems(string text)
        {
            var items = new List<object>();

            // Pattern 1: DUNHILL <name> @<unitprice> x<qty> <totalprice>
            var pattern1 = @"DUNHILL\s+([A-Za-z0-9 ]+)\s*@([\d]+\.[\d]{2})\s*x(\d+)\s*([\d]+\.[\d]{2})";
            var matches1 = Regex.Matches(text, pattern1, RegexOptions.IgnoreCase);
            foreach (Match m in matches1)
            {
                string itemName = "Dunhill " + m.Groups[1].Value.Trim();
                decimal unitPrice = decimal.Parse(m.Groups[2].Value);
                int qty = int.Parse(m.Groups[3].Value);
                decimal totalPrice = decimal.Parse(m.Groups[4].Value);
                items.Add(new { Item = itemName, UnitPrice = unitPrice, Quantity = qty, TotalPrice = totalPrice });
            }

            // Pattern 2: DUNHILL <name> @<unitprice> x<qty> (no total price)
            if (items.Count == 0)
            {
                var pattern2 = @"DUNHILL\s+([A-Za-z0-9 ]+)\s*@([\d]+\.[\d]{2})\s*x(\d+)";
                var matches2 = Regex.Matches(text, pattern2, RegexOptions.IgnoreCase);
                foreach (Match m in matches2)
                {
                    string itemName = "Dunhill " + m.Groups[1].Value.Trim();
                    decimal unitPrice = decimal.Parse(m.Groups[2].Value);
                    int qty = int.Parse(m.Groups[3].Value);
                    decimal totalPrice = unitPrice * qty;
                    items.Add(new { Item = itemName, UnitPrice = unitPrice, Quantity = qty, TotalPrice = totalPrice });
                }
            }

            // Pattern 3: DUNHILL <name> <unitprice> x<qty> (sometimes no @)
            if (items.Count == 0)
            {
                var pattern3 = @"DUNHILL\s+([A-Za-z0-9 ]+)\s*([\d]+\.[\d]{2})\s*x(\d+)";
                var matches3 = Regex.Matches(text, pattern3, RegexOptions.IgnoreCase);
                foreach (Match m in matches3)
                {
                    string itemName = "Dunhill " + m.Groups[1].Value.Trim();
                    decimal unitPrice = decimal.Parse(m.Groups[2].Value);
                    int qty = int.Parse(m.Groups[3].Value);
                    decimal totalPrice = unitPrice * qty;
                    items.Add(new { Item = itemName, UnitPrice = unitPrice, Quantity = qty, TotalPrice = totalPrice });
                }
            }

            // Pattern 4: DUNHILL <name> @<unitprice> (qty and total price may be on separate lines)
            if (items.Count == 0)
            {
                var pattern4 = @"DUNHILL\s+([A-Za-z0-9 ]+)\s*@([\d]+\.[\d]{2})";
                var matches4 = Regex.Matches(text, pattern4, RegexOptions.IgnoreCase);
                foreach (Match m in matches4)
                {
                    string itemName = "Dunhill " + m.Groups[1].Value.Trim();
                    decimal unitPrice = decimal.Parse(m.Groups[2].Value);
                    // Try to find qty and total price nearby
                    var qtyMatch = Regex.Match(text, @"x(\d+)\s*([\d]+\.[\d]{2})", RegexOptions.IgnoreCase);
                    if (qtyMatch.Success)
                    {
                        int qty = int.Parse(qtyMatch.Groups[1].Value);
                        decimal totalPrice = decimal.Parse(qtyMatch.Groups[2].Value);
                        items.Add(new { Item = itemName, UnitPrice = unitPrice, Quantity = qty, TotalPrice = totalPrice });
                    }
                }
            }

            // Pattern 5: DUNHILL <name> (unit price and qty may be on separate lines)
            if (items.Count == 0)
            {
                var pattern5 = @"DUNHILL\s+([A-Za-z0-9 ]+)";
                var matches5 = Regex.Matches(text, pattern5, RegexOptions.IgnoreCase);
                foreach (Match m in matches5)
                {
                    string itemName = "Dunhill " + m.Groups[1].Value.Trim();
                    // Try to find unit price and qty nearby
                    var nearbyMatch = Regex.Match(text, @"@?([\d]+\.[\d]{2})\s*x?(\d+)?\s*([\d]+\.[\d]{2})?", RegexOptions.IgnoreCase);
                    if (nearbyMatch.Success)
                    {
                        decimal unitPrice = decimal.Parse(nearbyMatch.Groups[1].Value);
                        int qty = nearbyMatch.Groups[2].Success && !string.IsNullOrEmpty(nearbyMatch.Groups[2].Value) ? int.Parse(nearbyMatch.Groups[2].Value) : 1;
                        decimal totalPrice = nearbyMatch.Groups[3].Success && !string.IsNullOrEmpty(nearbyMatch.Groups[3].Value) ? decimal.Parse(nearbyMatch.Groups[3].Value) : unitPrice * qty;
                        items.Add(new { Item = itemName, UnitPrice = unitPrice, Quantity = qty, TotalPrice = totalPrice });
                    }
                }
            }

            items = FilterDunhillItems(items);
            return items;
        }
    }
}