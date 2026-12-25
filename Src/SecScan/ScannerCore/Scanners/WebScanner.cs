using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using ScannerCore.Interfaces;
using ScannerCore.Models;

namespace ScannerCore.Scanners
{
    /// <summary>
    /// Triển khai đủ 05 bài kiểm tra Website thụ động:
    /// WEB_HTTPS, WEB_HEADERS, WEB_COOKIE, WEB_INFO_LEAK, WEB_SENSITIVE_PATH.
    /// </summary>
    public class WebScanner : IScanner
    {
        public string Category => "Web";

        private static readonly string[] SensitivePaths = { "/.env", "/.git/config", "/backup.zip" };

        public async Task<List<Finding>> ScanAsync(
            Target target,
            IReadOnlyDictionary<string, ScanRule> activeRules,
            IProgress<(int percent, string message)>? progress,
            CancellationToken ct)
        {
            var findings = new List<Finding>();
            if (!target.IsWebUrl()) return findings;

            string baseUrl = target.TargetPath.TrimEnd('/');

            // 1. WEB_HTTPS
            if (activeRules.TryGetValue("WEB_HTTPS", out var rHttps) &&
                baseUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
            {
                findings.Add(new Finding
                {
                    RuleID = rHttps.RuleID,
                    RuleCode = rHttps.RuleCode,
                    Severity = rHttps.DefaultSeverity,
                    Title = "Website đang chạy qua giao thức HTTP không mã hóa",
                    Location = baseUrl,
                    Evidence = "URL sử dụng http:// (thiếu mã hóa TLS/SSL)."
                });
            }

            using var handler = new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false };
            using var http = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(6) };

            progress?.Report((25, "WebScanner: Kiểm tra Security Headers, Cookie & Server Info..."));

            try
            {
                using var resp = await http.GetAsync(baseUrl, ct);

                // 2. WEB_HEADERS
                if (activeRules.TryGetValue("WEB_HEADERS", out var rHeaders))
                {
                    var missing = new List<string>();
                    string[] required = { "Content-Security-Policy", "X-Frame-Options", "X-Content-Type-Options", "Strict-Transport-Security" };
                    foreach (string h in required)
                    {
                        if (!resp.Headers.Contains(h) && !resp.Content.Headers.Contains(h))
                            missing.Add(h);
                    }

                    if (missing.Count > 0)
                    {
                        findings.Add(new Finding
                        {
                            RuleID = rHeaders.RuleID,
                            RuleCode = rHeaders.RuleCode,
                            Severity = rHeaders.DefaultSeverity,
                            Title = $"Thiếu {missing.Count} HTTP Security Headers quan trọng",
                            Location = baseUrl + "/",
                            Evidence = "Thiếu các tiêu đề: " + string.Join(", ", missing)
                        });
                    }
                }

                // 3. WEB_COOKIE
                if (activeRules.TryGetValue("WEB_COOKIE", out var rCookie) &&
                    resp.Headers.TryGetValues("Set-Cookie", out var cookies))
                {
                    foreach (string c in cookies)
                    {
                        var missingFlags = new List<string>();
                        if (!c.Contains("httponly", StringComparison.OrdinalIgnoreCase)) missingFlags.Add("HttpOnly");
                        if (!c.Contains("secure", StringComparison.OrdinalIgnoreCase)) missingFlags.Add("Secure");
                        if (!c.Contains("samesite", StringComparison.OrdinalIgnoreCase)) missingFlags.Add("SameSite");

                        if (missingFlags.Count > 0)
                        {
                            string cookieName = c.Split('=')[0].Trim();
                            findings.Add(new Finding
                            {
                                RuleID = rCookie.RuleID,
                                RuleCode = rCookie.RuleCode,
                                Severity = rCookie.DefaultSeverity,
                                Title = $"Cookie '{cookieName}' thiếu cờ bảo mật ({string.Join(", ", missingFlags)})",
                                Location = baseUrl + "/",
                                Evidence = "Set-Cookie: " + c
                            });
                        }
                    }
                }

                // 4. WEB_INFO_LEAK
                if (activeRules.TryGetValue("WEB_INFO_LEAK", out var rLeak))
                {
                    var leaks = new List<string>();
                    if (resp.Headers.TryGetValues("Server", out var srv)) leaks.Add("Server: " + string.Join(", ", srv));
                    if (resp.Headers.TryGetValues("X-Powered-By", out var xpb)) leaks.Add("X-Powered-By: " + string.Join(", ", xpb));

                    if (leaks.Count > 0)
                    {
                        findings.Add(new Finding
                        {
                            RuleID = rLeak.RuleID,
                            RuleCode = rLeak.RuleCode,
                            Severity = rLeak.DefaultSeverity,
                            Title = "Tiết lộ thông tin máy chủ qua HTTP Header",
                            Location = baseUrl + "/",
                            Evidence = string.Join(" | ", leaks)
                        });
                    }
                }

                // 5. WEB_SENSITIVE_PATH
                if (activeRules.TryGetValue("WEB_SENSITIVE_PATH", out var rPath))
                {
                    progress?.Report((45, "WebScanner: Kiểm tra đường dẫn nhạy cảm (/.env, /.git, /backup)..."));
                    foreach (string path in SensitivePaths)
                    {
                        ct.ThrowIfCancellationRequested();
                        string probeUrl = baseUrl + path;
                        try
                        {
                            using var probeResp = await http.GetAsync(probeUrl, ct);
                            if (probeResp.StatusCode == HttpStatusCode.OK)
                            {
                                string body = await probeResp.Content.ReadAsStringAsync(ct);
                                if (!string.IsNullOrWhiteSpace(body) &&
                                    !body.TrimStart().StartsWith("<!DOCTYPE html", StringComparison.OrdinalIgnoreCase))
                                {
                                    string snippet = body.Length > 120 ? body[..120] + "..." : body;
                                    findings.Add(new Finding
                                    {
                                        RuleID = rPath.RuleID,
                                        RuleCode = rPath.RuleCode,
                                        Severity = rPath.DefaultSeverity,
                                        Title = $"Lộ tệp/đường dẫn nhạy cảm công khai: {path}",
                                        Location = probeUrl,
                                        Evidence = $"HTTP 200 OK — Nội dung mẫu: {snippet.Replace("\r", " ").Replace("\n", " ")}"
                                    });
                                }
                            }
                        }
                        catch
                        {
                            
                        }
                    }
                }
            }
            catch (HttpRequestException)
            {
                
            }

            return findings;
        }
    }
}
