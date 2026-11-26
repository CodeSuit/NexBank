using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;

namespace NexBank.Common.Helpers
{
    /// <summary>
    /// Export helpers compatible with .NET Framework 4.8.1.
    /// CSV and SpreadsheetML (Excel XML) require no extra NuGet packages.
    /// Optional ClosedXML / PdfSharp paths are documented in README_REPORTS.md.
    /// </summary>
    public static class ReportExportHelper
    {
        /// <summary>
        /// Exports DataTable to CSV (UTF-8 with BOM for Excel).
        /// </summary>
        public static byte[] ToCsv(DataTable table, string delimiter = ",")
        {
            if (table == null) throw new ArgumentNullException("table");
            var sb = new StringBuilder();

            // Header
            for (int i = 0; i < table.Columns.Count; i++)
            {
                if (i > 0) sb.Append(delimiter);
                sb.Append(EscapeCsv(table.Columns[i].ColumnName, delimiter));
            }
            sb.AppendLine();

            // Rows
            foreach (DataRow row in table.Rows)
            {
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    if (i > 0) sb.Append(delimiter);
                    object val = row[i];
                    if (val == null || val == DBNull.Value)
                        sb.Append("");
                    else if (val is DateTime)
                        sb.Append(EscapeCsv(((DateTime)val).ToString("yyyy-MM-dd HH:mm:ss"), delimiter));
                    else if (val is decimal || val is double || val is float)
                        sb.Append(Convert.ToString(val, System.Globalization.CultureInfo.InvariantCulture));
                    else
                        sb.Append(EscapeCsv(val.ToString(), delimiter));
                }
                sb.AppendLine();
            }

            // UTF-8 BOM so Excel opens special characters correctly
            var preamble = Encoding.UTF8.GetPreamble();
            var body = Encoding.UTF8.GetBytes(sb.ToString());
            var result = new byte[preamble.Length + body.Length];
            Buffer.BlockCopy(preamble, 0, result, 0, preamble.Length);
            Buffer.BlockCopy(body, 0, result, preamble.Length, body.Length);
            return result;
        }

        /// <summary>
        /// Exports DataTable to Excel-compatible SpreadsheetML (XML).
        /// Opens directly in Microsoft Excel. No third-party library required.
        /// </summary>
        public static byte[] ToExcelXml(DataTable table, string sheetName = "Report")
        {
            if (table == null) throw new ArgumentNullException("table");
            sheetName = SanitizeSheetName(sheetName);

            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            sb.AppendLine("<?mso-application progid=\"Excel.Sheet\"?>");
            sb.AppendLine("<Workbook xmlns=\"urn:schemas-microsoft-com:office:spreadsheet\"");
            sb.AppendLine(" xmlns:ss=\"urn:schemas-microsoft-com:office:spreadsheet\">");
            sb.AppendLine("<Styles>");
            sb.AppendLine("<Style ss:ID=\"Header\"><Font ss:Bold=\"1\"/><Interior ss:Color=\"#0A2540\" ss:Pattern=\"Solid\"/><Font ss:Color=\"#FFFFFF\"/></Style>");
            sb.AppendLine("<Style ss:ID=\"Date\"><NumberFormat ss:Format=\"yyyy-mm-dd hh:mm\"/></Style>");
            sb.AppendLine("<Style ss:ID=\"Number\"><NumberFormat ss:Format=\"#,##0.00\"/></Style>");
            sb.AppendLine("</Styles>");
            sb.AppendLine("<Worksheet ss:Name=\"" + XmlEscape(sheetName) + "\">");
            sb.AppendLine("<Table>");

            // Header row
            sb.AppendLine("<Row>");
            foreach (DataColumn col in table.Columns)
            {
                sb.AppendLine("<Cell ss:StyleID=\"Header\"><Data ss:Type=\"String\">" + XmlEscape(col.ColumnName) + "</Data></Cell>");
            }
            sb.AppendLine("</Row>");

            // Data rows
            foreach (DataRow row in table.Rows)
            {
                sb.AppendLine("<Row>");
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    object val = row[i];
                    if (val == null || val == DBNull.Value)
                    {
                        sb.AppendLine("<Cell><Data ss:Type=\"String\"></Data></Cell>");
                    }
                    else if (val is DateTime)
                    {
                        // Excel XML date serial or string
                        sb.AppendLine("<Cell ss:StyleID=\"Date\"><Data ss:Type=\"String\">" +
                            ((DateTime)val).ToString("yyyy-MM-dd HH:mm:ss") + "</Data></Cell>");
                    }
                    else if (val is decimal || val is double || val is float || val is int || val is long || val is short || val is byte)
                    {
                        sb.AppendLine("<Cell ss:StyleID=\"Number\"><Data ss:Type=\"Number\">" +
                            Convert.ToString(val, System.Globalization.CultureInfo.InvariantCulture) + "</Data></Cell>");
                    }
                    else if (val is bool)
                    {
                        sb.AppendLine("<Cell><Data ss:Type=\"String\">" + ((bool)val ? "Yes" : "No") + "</Data></Cell>");
                    }
                    else
                    {
                        sb.AppendLine("<Cell><Data ss:Type=\"String\">" + XmlEscape(val.ToString()) + "</Data></Cell>");
                    }
                }
                sb.AppendLine("</Row>");
            }

            sb.AppendLine("</Table>");
            sb.AppendLine("</Worksheet>");
            sb.AppendLine("</Workbook>");

            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        /// <summary>
        /// Simple HTML report suitable for browser print-to-PDF or print preview.
        /// No third-party PDF library required.
        /// </summary>
        public static string ToHtmlReport(DataTable table, string title, string subtitle = null)
        {
            if (table == null) throw new ArgumentNullException("table");
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html><html><head><meta charset=\"utf-8\"/>");
            sb.AppendLine("<title>" + HtmlEscape(title) + "</title>");
            sb.AppendLine("<style>");
            sb.AppendLine("body{font-family:Segoe UI,Arial,sans-serif;font-size:12px;color:#222;margin:24px;}");
            sb.AppendLine("h1{color:#0a2540;font-size:20px;margin:0 0 4px;}");
            sb.AppendLine(".sub{color:#666;margin-bottom:16px;}");
            sb.AppendLine("table{border-collapse:collapse;width:100%;}");
            sb.AppendLine("th{background:#0a2540;color:#fff;padding:8px;text-align:left;font-size:11px;}");
            sb.AppendLine("td{border-bottom:1px solid #e5e9f0;padding:6px 8px;font-size:11px;}");
            sb.AppendLine("tr:nth-child(even){background:#f8f9fa;}");
            sb.AppendLine(".footer{margin-top:20px;font-size:10px;color:#888;}");
            sb.AppendLine("@media print{body{margin:12px;} .no-print{display:none;}}");
            sb.AppendLine("</style></head><body>");
            sb.AppendLine("<h1>" + HtmlEscape(title) + "</h1>");
            if (!string.IsNullOrEmpty(subtitle))
                sb.AppendLine("<div class=\"sub\">" + HtmlEscape(subtitle) + "</div>");
            sb.AppendLine("<div class=\"sub\">Generated: " + DateTime.Now.ToString("dd-MMM-yyyy HH:mm") + " · NexBank (Simulated)</div>");

            sb.AppendLine("<table><thead><tr>");
            foreach (DataColumn col in table.Columns)
                sb.AppendLine("<th>" + HtmlEscape(col.ColumnName) + "</th>");
            sb.AppendLine("</tr></thead><tbody>");

            foreach (DataRow row in table.Rows)
            {
                sb.AppendLine("<tr>");
                foreach (var item in row.ItemArray)
                {
                    string text = "";
                    if (item != null && item != DBNull.Value)
                    {
                        if (item is DateTime) text = ((DateTime)item).ToString("dd-MMM-yyyy HH:mm");
                        else if (item is decimal) text = ((decimal)item).ToString("N2");
                        else text = item.ToString();
                    }
                    sb.AppendLine("<td>" + HtmlEscape(text) + "</td>");
                }
                sb.AppendLine("</tr>");
            }
            sb.AppendLine("</tbody></table>");
            sb.AppendLine("<div class=\"footer\">NexBank – Simulated banking data for learning and demonstration only. Not for official use.</div>");
            sb.AppendLine("<p class=\"no-print\"><button onclick=\"window.print()\">Print / Save as PDF</button></p>");
            sb.AppendLine("</body></html>");
            return sb.ToString();
        }

        /// <summary>
        /// Writes file to HTTP response for download.
        /// </summary>
        public static void WriteDownload(HttpResponse response, byte[] content, string fileName, string contentType)
        {
            if (response == null) throw new ArgumentNullException("response");
            response.Clear();
            response.Buffer = true;
            response.ContentType = contentType;
            response.AddHeader("Content-Disposition", "attachment; filename=\"" + fileName + "\"");
            response.BinaryWrite(content);
            response.End();
        }

        public static void WriteHtmlDownload(HttpResponse response, string html, string fileName)
        {
            var bytes = Encoding.UTF8.GetBytes(html);
            WriteDownload(response, bytes, fileName, "text/html; charset=utf-8");
        }

        private static string EscapeCsv(string value, string delimiter)
        {
            if (value == null) return "";
            bool needQuotes = value.Contains(delimiter) || value.Contains("\"") || value.Contains("\n") || value.Contains("\r");
            if (value.Contains("\"")) value = value.Replace("\"", "\"\"");
            return needQuotes ? "\"" + value + "\"" : value;
        }

        private static string XmlEscape(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return value.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");
        }

        private static string HtmlEscape(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return HttpUtility.HtmlEncode(value);
        }

        private static string SanitizeSheetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "Report";
            var invalid = new[] { "\\", "/", "?", "*", "[", "]" };
            foreach (var c in invalid) name = name.Replace(c, "");
            if (name.Length > 31) name = name.Substring(0, 31);
            return name;
        }
    }
}
