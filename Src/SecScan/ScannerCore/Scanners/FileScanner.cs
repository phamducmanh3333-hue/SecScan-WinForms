using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using ScannerCore.Interfaces;
using ScannerCore.Models;

namespace ScannerCore.Scanners
{
    /// <summary>
    /// Triển khai đủ 03 bài kiểm tra Thư mục & Mã nguồn:
    /// CODE_SECRET, CODE_WEAK_CRYPTO, FILE_SENSITIVE_FILES (lọc bỏ thư mục rác bin, obj, .git, node_modules).
    /// </summary>
    public class FileScanner : IScanner
    {
        public string Category => "SourceCode";

        private static readonly HashSet<string> IgnoredDirs = new(StringComparer.OrdinalIgnoreCase)
        {
            "bin", "obj", ".git", ".vs", "node_modules", "packages"
        };

        private static readonly HashSet<string> CodeExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".cs", ".config", ".json", ".xml", ".js", ".ts", ".env", ".txt"
        };

        private static readonly Regex SecretRegex = new(
            @"(Password|Pwd|ApiKey|SecretKey|ClientSecret)\s*=\s*[""'][^""']{4,}[""']",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex WeakCryptoRegex = new(
            @"\b(MD5|SHA1|DES)\.Create\s*\(|\b(MD5CryptoServiceProvider|SHA1Managed|DESCryptoServiceProvider)\b",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public Task<List<Finding>> ScanAsync(
            Target target,
            IReadOnlyDictionary<string, ScanRule> activeRules,
            IProgress<(int percent, string message)>? progress,
            CancellationToken ct)
        {
            return Task.Run(() =>
            {
                var findings = new List<Finding>();
                if (target.IsWebUrl() || !Directory.Exists(target.TargetPath)) return findings;

                progress?.Report((55, "FileScanner: Quét Secret, Mã hóa yếu & Tệp nhạy cảm..."));

                var stack = new Stack<string>();
                stack.Push(target.TargetPath);

                while (stack.Count > 0)
                {
                    ct.ThrowIfCancellationRequested();
                    string dir = stack.Pop();

                    try
                    {
                        foreach (string sub in Directory.GetDirectories(dir))
                        {
                            if (!IgnoredDirs.Contains(Path.GetFileName(sub)))
                                stack.Push(sub);
                        }

                        foreach (string file in Directory.GetFiles(dir))
                        {
                            ct.ThrowIfCancellationRequested();
                            string fileName = Path.GetFileName(file);
                            string ext = Path.GetExtension(file).ToLowerInvariant();

                            // 1. FILE_SENSITIVE_FILES
                            if (activeRules.TryGetValue("FILE_SENSITIVE_FILES", out var rFile) &&
                                (fileName.Equals(".env", StringComparison.OrdinalIgnoreCase) ||
                                 ext is ".bak" or ".key" or ".pfx" or ".pem"))
                            {
                                findings.Add(new Finding
                                {
                                    RuleID = rFile.RuleID,
                                    RuleCode = rFile.RuleCode,
                                    Severity = rFile.DefaultSeverity,
                                    Title = $"Tệp nhạy cảm ({fileName}) bị bỏ quên trong dự án",
                                    Location = file,
                                    Evidence = $"Phát hiện tệp nhạy cảm: {fileName}"
                                });
                            }

                            var info = new FileInfo(file);
                            if (info.Length > 2 * 1024 * 1024 || !CodeExtensions.Contains(ext)) continue;

                            // Bỏ qua chính các file định nghĩa Regex của SecScan để tránh báo động giả
                            if (fileName.Equals("FileScanner.cs", StringComparison.OrdinalIgnoreCase) ||
                                fileName.Equals("QuickScanner.cs", StringComparison.OrdinalIgnoreCase)) continue;

                            string[] lines = File.ReadAllLines(file);
                            for (int i = 0; i < lines.Length; i++)
                            {
                                string line = lines[i];

                                // 2. CODE_SECRET
                                if (activeRules.TryGetValue("CODE_SECRET", out var rSecret) && SecretRegex.IsMatch(line))
                                {
                                    findings.Add(new Finding
                                    {
                                        RuleID = rSecret.RuleID,
                                        RuleCode = rSecret.RuleCode,
                                        Severity = rSecret.DefaultSeverity,
                                        Title = "Nhúng cứng mật khẩu / khóa bí mật trong mã nguồn (CWE-798)",
                                        Location = $"{file} (Dòng {i + 1})",
                                        Evidence = line.Trim()
                                    });
                                }

                                // 3. CODE_WEAK_CRYPTO
                                if (activeRules.TryGetValue("CODE_WEAK_CRYPTO", out var rCrypto) && WeakCryptoRegex.IsMatch(line))
                                {
                                    findings.Add(new Finding
                                    {
                                        RuleID = rCrypto.RuleID,
                                        RuleCode = rCrypto.RuleCode,
                                        Severity = rCrypto.DefaultSeverity,
                                        Title = "Sử dụng thuật toán băm/mã hóa yếu (MD5 / SHA1 / DES)",
                                        Location = $"{file} (Dòng {i + 1})",
                                        Evidence = line.Trim()
                                    });
                                }
                            }
                        }
                    }
                    catch (UnauthorizedAccessException) { }
                }

                return findings;
            }, ct);
        }
    }
}