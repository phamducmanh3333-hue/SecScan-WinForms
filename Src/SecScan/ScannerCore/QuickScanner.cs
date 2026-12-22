using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace ScannerCore
{
    public class ScanFindingItem
    {
        public string RuleCode { get; set; } = string.Empty;
        public string Severity { get; set; } = "Trung bình";
        public string Title { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Evidence { get; set; } = string.Empty;
    }

    /// <summary>
    /// Lõi quét thực tế (Tuần 4): Quét thư mục mã nguồn & URL website theo các luật đang bật (IsActive = 1)
    /// trong bảng ScanRules, sau đó lưu phiên quét & chi tiết lỗ hổng vào SQL Server (SecScanDB).
    /// </summary>
    public static class QuickScanner
    {
        private static readonly HashSet<string> IgnoredDirs = new(StringComparer.OrdinalIgnoreCase)
        {
            "bin", "obj", ".git", ".vs", "node_modules", "packages"
        };

        public static async Task<int> ExecuteAndSaveAsync(
            string targetPath,
            string scanMode,
            int userId,
            IProgress<(int percent, string message)> progress,
            CancellationToken ct)
        {
            progress.Report((10, "Đang nạp danh sách luật đang bật (IsActive = 1) từ ScanRules..."));
            DataTable dtRules = DbHelper.ExecuteQuery("SELECT RuleID, RuleCode, Title, DefaultSeverity FROM ScanRules WHERE IsActive = 1");

            var ruleMap = new Dictionary<string, (int RuleID, string Severity, string Title)>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow r in dtRules.Rows)
            {
                string code = r["RuleCode"].ToString() ?? "";
                ruleMap[code] = (
                    Convert.ToInt32(r["RuleID"]),
                    r["DefaultSeverity"].ToString() ?? "Trung bình",
                    r["Title"].ToString() ?? code
                );
            }

            var findings = new List<ScanFindingItem>();
            bool isUrl = targetPath.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                      || targetPath.StartsWith("https://", StringComparison.OrdinalIgnoreCase);

            // 1. Quét Website (nếu là URL)
            if (isUrl)
            {
                progress.Report((35, "Đang gửi yêu cầu HTTP kiểm tra Headers & HTTPS..."));
                await ScanWebAsync(targetPath, ruleMap, findings, ct);
            }
            // 2. Quét Thư mục dự án (nếu là đường dẫn trên máy)
            else if (Directory.Exists(targetPath))
            {
                progress.Report((45, "Đang quét mã nguồn & tệp cấu hình (tự bỏ qua bin, obj, .git)..."));
                await Task.Run(() => ScanFolder(targetPath, ruleMap, findings, ct), ct);
            }
            else
            {
                throw new DirectoryNotFoundException("Đường dẫn thư mục hoặc URL không hợp lệ: " + targetPath);
            }

            progress.Report((80, $"Phát hiện {findings.Count} vấn đề — Đang lưu vào SQL Server..."));

            // 3. Tìm hoặc thêm mới mục tiêu vào bảng Targets (dùng SqlParameter)
            string targetType = isUrl ? "WebURL" : "LocalFolder";
            object? existingTargetId = DbHelper.ExecuteScalar(
                "SELECT TOP 1 TargetID FROM Targets WHERE TargetPath = @path",
                new[] { new SqlParameter("@path", targetPath) });

            int targetId;
            if (existingTargetId != null)
            {
                targetId = Convert.ToInt32(existingTargetId);
            }
            else
            {
                string shortName = isUrl ? targetPath : Path.GetFileName(targetPath.TrimEnd('\\', '/'));
                object? newId = DbHelper.ExecuteScalar(
                    @"INSERT INTO Targets (UserID, TargetName, TargetType, TargetPath, OwnerConfirmed)
                      VALUES (@uid, @name, @type, @path, 1);
                      SELECT SCOPE_IDENTITY();",
                    new[]
                    {
                        new SqlParameter("@uid", userId),
                        new SqlParameter("@name", string.IsNullOrWhiteSpace(shortName) ? targetPath : shortName),
                        new SqlParameter("@type", targetType),
                        new SqlParameter("@path", targetPath)
                    });
                targetId = Convert.ToInt32(newId);
            }

            // 4. Tạo bản ghi phiên quét mới trong ScanSessions
            object? sessionObj = DbHelper.ExecuteScalar(
                @"INSERT INTO ScanSessions (TargetID, UserID, ScanMode, StartTime, EndTime, TotalFindings, Status)
                  VALUES (@tid, @uid, @mode, GETDATE(), GETDATE(), @total, N'Hoàn tất');
                  SELECT SCOPE_IDENTITY();",
                new[]
                {
                    new SqlParameter("@tid", targetId),
                    new SqlParameter("@uid", userId),
                    new SqlParameter("@mode", scanMode),
                    new SqlParameter("@total", findings.Count)
                });
            int sessionId = Convert.ToInt32(sessionObj);

            // 5. Lưu từng lỗ hổng phát hiện được vào bảng Findings
            foreach (var f in findings)
            {
                if (!ruleMap.TryGetValue(f.RuleCode, out var ruleInfo)) continue;

                DbHelper.ExecuteNonQuery(
                    @"INSERT INTO Findings (SessionID, RuleID, Severity, Title, Location, Evidence, Status)
                      VALUES (@sid, @rid, @sev, @title, @loc, @ev, N'Mới')",
                    new[]
                    {
                        new SqlParameter("@sid", sessionId),
                        new SqlParameter("@rid", ruleInfo.RuleID),
                        new SqlParameter("@sev", f.Severity),
                        new SqlParameter("@title", f.Title),
                        new SqlParameter("@loc", f.Location),
                        new SqlParameter("@ev", f.Evidence)
                    });
            }

            progress.Report((100, $"Hoàn tất phiên #{sessionId}! Đã lưu {findings.Count} phát hiện vào SecScanDB."));
            return sessionId;
        }

        private static async Task ScanWebAsync(
            string url,
            Dictionary<string, (int RuleID, string Severity, string Title)> rules,
            List<ScanFindingItem> findings,
            CancellationToken ct)
        {
            if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && rules.ContainsKey("WEB_HTTPS"))
            {
                findings.Add(new ScanFindingItem
                {
                    RuleCode = "WEB_HTTPS",
                    Severity = rules["WEB_HTTPS"].Severity,
                    Title = "Website đang chạy qua giao thức HTTP không mã hóa",
                    Location = url,
                    Evidence = "URL bắt đầu bằng http:// (chưa bật TLS/SSL)"
                });
            }

            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(6) };
            try
            {
                using var resp = await http.GetAsync(url, ct);

                if (rules.ContainsKey("WEB_HEADERS") &&
                    (!resp.Headers.Contains("Content-Security-Policy") || !resp.Headers.Contains("X-Frame-Options")))
                {
                    findings.Add(new ScanFindingItem
                    {
                        RuleCode = "WEB_HEADERS",
                        Severity = rules["WEB_HEADERS"].Severity,
                        Title = "Thiếu HTTP Security Headers (CSP / X-Frame-Options)",
                        Location = url,
                        Evidence = "Response Headers thiếu Content-Security-Policy hoặc X-Frame-Options"
                    });
                }

                if (rules.ContainsKey("WEB_INFO_LEAK") && resp.Headers.TryGetValues("Server", out var serverVals))
                {
                    findings.Add(new ScanFindingItem
                    {
                        RuleCode = "WEB_INFO_LEAK",
                        Severity = rules["WEB_INFO_LEAK"].Severity,
                        Title = "Tiết lộ thông tin máy chủ qua Header Server",
                        Location = url,
                        Evidence = "Server: " + string.Join(", ", serverVals)
                    });
                }
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
            {
                // Nếu localhost chưa bật web server thì vẫn ghi nhận 1 thông báo kiểm tra HTTP ở trên
            }
        }

        private static void ScanFolder(
            string rootDir,
            Dictionary<string, (int RuleID, string Severity, string Title)> rules,
            List<ScanFindingItem> findings,
            CancellationToken ct)
        {
            var stack = new Stack<string>();
            stack.Push(rootDir);

            var secretRegex = new Regex(@"(Password|Pwd|ApiKey|SecretKey)\s*=\s*[""'][^""']{4,}[""']", RegexOptions.IgnoreCase);
            var weakCryptoRegex = new Regex(@"\b(MD5|SHA1|DES)\.Create\s*\(", RegexOptions.IgnoreCase);

            while (stack.Count > 0)
            {
                ct.ThrowIfCancellationRequested();
                string dir = stack.Pop();

                foreach (string subDir in Directory.GetDirectories(dir))
                {
                    string folderName = Path.GetFileName(subDir);
                    if (!IgnoredDirs.Contains(folderName))
                        stack.Push(subDir);
                }

                foreach (string file in Directory.GetFiles(dir))
                {
                    ct.ThrowIfCancellationRequested();
                    string ext = Path.GetExtension(file).ToLowerInvariant();
                    string fileName = Path.GetFileName(file);

                    // Kiểm tra tệp nhạy cảm (.env, .bak, .key, .pfx)
                    if (rules.ContainsKey("FILE_SENSITIVE_FILES") &&
                        (fileName.Equals(".env", StringComparison.OrdinalIgnoreCase) || ext == ".bak" || ext == ".key" || ext == ".pfx"))
                    {
                        findings.Add(new ScanFindingItem
                        {
                            RuleCode = "FILE_SENSITIVE_FILES",
                            Severity = rules["FILE_SENSITIVE_FILES"].Severity,
                            Title = $"Tệp nhạy cảm ({fileName}) nằm trong thư mục dự án",
                            Location = file,
                            Evidence = $"Phát hiện tệp cấu hình/sao lưu nhạy cảm: {fileName}"
                        });
                    }

                    // Chỉ đọc nội dung các file mã nguồn nhỏ hơn 1MB
                    var info = new FileInfo(file);
                    if (info.Length > 1024 * 1024) continue;
                    if (ext != ".cs" && ext != ".config" && ext != ".json" && ext != ".xml" && ext != ".csproj") continue;

                    string[] lines = File.ReadAllLines(file);
                    for (int i = 0; i < lines.Length; i++)
                    {
                        string line = lines[i];

                        if (rules.ContainsKey("CODE_SECRET") && secretRegex.IsMatch(line))
                        {
                            findings.Add(new ScanFindingItem
                            {
                                RuleCode = "CODE_SECRET",
                                Severity = rules["CODE_SECRET"].Severity,
                                Title = "Nhúng cứng mật khẩu / khóa bí mật trong mã nguồn",
                                Location = $"{file} (Dòng {i + 1})",
                                Evidence = line.Trim()
                            });
                        }

                        if (rules.ContainsKey("CODE_WEAK_CRYPTO") && weakCryptoRegex.IsMatch(line))
                        {
                            findings.Add(new ScanFindingItem
                            {
                                RuleCode = "CODE_WEAK_CRYPTO",
                                Severity = rules["CODE_WEAK_CRYPTO"].Severity,
                                Title = "Sử dụng thuật toán băm/mã hóa yếu (MD5 / SHA1 / DES)",
                                Location = $"{file} (Dòng {i + 1})",
                                Evidence = line.Trim()
                            });
                        }

                        if (rules.ContainsKey("FILE_CVE_NUGET") &&
                            (ext == ".csproj" || ext == ".config") &&
                            line.Contains("Newtonsoft.Json", StringComparison.OrdinalIgnoreCase) &&
                            line.Contains("9.0.1"))
                        {
                            findings.Add(new ScanFindingItem
                            {
                                RuleCode = "FILE_CVE_NUGET",
                                Severity = rules["FILE_CVE_NUGET"].Severity,
                                Title = "Thư viện Newtonsoft.Json 9.0.1 dính lỗ hổng CVE",
                                Location = $"{file} (Dòng {i + 1})",
                                Evidence = line.Trim()
                            });
                        }
                    }
                }
            }
        }
    }
}
