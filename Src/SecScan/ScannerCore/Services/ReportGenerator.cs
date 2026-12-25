using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net;
using System.Text;
using System.Text.Json;

namespace ScannerCore.Services
{
    /// <summary>
    /// Xuất báo cáo HTML (mã hóa WebUtility.HtmlEncode chống XSS) và JSON (khớp ClassDiagram_SecScan).
    /// </summary>
    public static class ReportGenerator
    {
        public static void ExportHtml(string exportedBy, DataTable findings, string filePath, string? sessionInfo = null)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html><html lang='vi'><head><meta charset='utf-8'><title>Báo cáo SecScan</title>");
            sb.AppendLine("<style>body{font-family:'Segoe UI',Arial,sans-serif;padding:28px;color:#0f172a;}h2{color:#1e3a8a;margin-bottom:6px;}table{width:100%;border-collapse:collapse;margin-top:14px;font-size:13.5px;}th,td{border:1px solid #cbd5e1;padding:9px 10px;text-align:left;vertical-align:top;}th{background:#0f172a;color:#fff;}.sev-crit{color:#b91c1c;font-weight:700;}.sev-high{color:#c2410c;font-weight:700;}.sev-med{color:#a16207;font-weight:700;}.sev-low{color:#1d4ed8;font-weight:700;}</style></head><body>");
            sb.AppendLine("<h2>BÁO CÁO QUÉT LỖ HỔNG BẢO MẬT — SECSCAN</h2>");
            sb.AppendLine($"<p><strong>Người xuất:</strong> {WebUtility.HtmlEncode(exportedBy)} | <strong>Thời gian:</strong> {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>");

            if (!string.IsNullOrWhiteSpace(sessionInfo))
                sb.AppendLine($"<p><strong>Thông tin phiên:</strong> {WebUtility.HtmlEncode(sessionInfo)}</p>");

            sb.AppendLine("<table><thead><tr><th>Mã luật</th><th>Mức độ</th><th>Tiêu đề lỗ hổng</th><th>Vị trí</th><th>Bằng chứng</th><th>Trạng thái</th></tr></thead><tbody>");

            foreach (DataRow r in findings.Rows)
            {
                string sev = r["Mức độ"]?.ToString() ?? "";
                string cls = sev switch
                {
                    "Nghiêm trọng" => "sev-crit",
                    "Cao" => "sev-high",
                    "Trung bình" => "sev-med",
                    _ => "sev-low"
                };

                sb.Append("<tr>");
                sb.Append($"<td>{WebUtility.HtmlEncode(r["Mã luật"]?.ToString() ?? "")}</td>");
                sb.Append($"<td class='{cls}'>{WebUtility.HtmlEncode(sev)}</td>");
                sb.Append($"<td>{WebUtility.HtmlEncode(r["Tiêu đề lỗ hổng"]?.ToString() ?? "")}</td>");
                sb.Append($"<td>{WebUtility.HtmlEncode(r["Location"]?.ToString() ?? "")}</td>");
                sb.Append($"<td>{WebUtility.HtmlEncode(r["Evidence"]?.ToString() ?? "")}</td>");
                sb.Append($"<td>{WebUtility.HtmlEncode(r["Trạng thái"]?.ToString() ?? "")}</td>");
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</tbody></table></body></html>");
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public static void ExportJson(DataTable findings, string filePath)
        {
            var list = new List<object>();
            foreach (DataRow r in findings.Rows)
            {
                list.Add(new
                {
                    RuleCode = r["Mã luật"]?.ToString(),
                    Severity = r["Mức độ"]?.ToString(),
                    Title = r["Tiêu đề lỗ hổng"]?.ToString(),
                    Location = r["Location"]?.ToString(),
                    Evidence = r["Evidence"]?.ToString(),
                    Status = r["Trạng thái"]?.ToString()
                });
            }

            string json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json, Encoding.UTF8);
        }
    }
}
