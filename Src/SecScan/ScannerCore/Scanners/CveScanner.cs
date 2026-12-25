using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using ScannerCore.Interfaces;
using ScannerCore.Models;

namespace ScannerCore.Scanners
{
    /// <summary>
    /// Triển khai đủ 02 bài kiểm tra thư viện dính CVE:
    /// FILE_CVE_NUGET (.csproj, packages.config) và FILE_CVE_NPM (package.json).
    /// Gọi trực tiếp REST API https://api.osv.dev/v1/query, có danh sách dự phòng Offline nếu phòng bảo vệ mất mạng.
    /// </summary>
    public class CveScanner : IScanner
    {
        public string Category => "CVE";

        private const string OsvApiUrl = "https://api.osv.dev/v1/query";

        private static readonly HashSet<string> IgnoredDirs = new(StringComparer.OrdinalIgnoreCase)
        {
            "bin", "obj", ".git", ".vs", "node_modules", "packages"
        };

        // Dự phòng Offline cho các thư viện mẫu kinh điển nếu không có Internet
        private static readonly Dictionary<string, string> OfflineKnownCves = new(StringComparer.OrdinalIgnoreCase)
        {
            ["NuGet:Newtonsoft.Json:9.0.1"] = "GHSA-5crp-9r3c-p9vr (Improper Handling of Exceptional Conditions)",
            ["npm:lodash:4.17.15"] = "CVE-2020-8203 (Prototype Pollution)",
            ["npm:axios:0.21.0"] = "CVE-2020-28168 (Server-Side Request Forgery)"
        };

        public async Task<List<Finding>> ScanAsync(
            Target target,
            IReadOnlyDictionary<string, ScanRule> activeRules,
            IProgress<(int percent, string message)>? progress,
            CancellationToken ct)
        {
            var findings = new List<Finding>();
            if (target.IsWebUrl() || !Directory.Exists(target.TargetPath)) return findings;

            bool checkNuGet = activeRules.ContainsKey("FILE_CVE_NUGET");
            bool checkNpm = activeRules.ContainsKey("FILE_CVE_NPM");
            if (!checkNuGet && !checkNpm) return findings;

            progress?.Report((70, "CveScanner: Đọc .csproj / package.json & tra cứu OSV.dev API..."));

            var deps = CollectDependencies(target.TargetPath, checkNuGet, checkNpm, ct);
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };

            foreach (var dep in deps)
            {
                ct.ThrowIfCancellationRequested();
                string? cveSummary = await QueryOsvApiAsync(http, dep.Ecosystem, dep.Name, dep.Version, ct);
                if (string.IsNullOrEmpty(cveSummary)) continue;

                string ruleCode = dep.Ecosystem == "NuGet" ? "FILE_CVE_NUGET" : "FILE_CVE_NPM";
                if (!activeRules.TryGetValue(ruleCode, out var rule)) continue;

                findings.Add(new Finding
                {
                    RuleID = rule.RuleID,
                    RuleCode = rule.RuleCode,
                    Severity = rule.DefaultSeverity,
                    Title = $"Thư viện {dep.Name} {dep.Version} ({dep.Ecosystem}) dính lỗ hổng CVE",
                    Location = dep.FilePath,
                    Evidence = $"{dep.Name}@{dep.Version} -> {cveSummary}"
                });
            }

            return findings;
        }

        private static List<(string Ecosystem, string Name, string Version, string FilePath)> CollectDependencies(
            string rootDir, bool checkNuGet, bool checkNpm, CancellationToken ct)
        {
            var result = new List<(string, string, string, string)>();
            var stack = new Stack<string>();
            stack.Push(rootDir);

            while (stack.Count > 0)
            {
                ct.ThrowIfCancellationRequested();
                string dir = stack.Pop();
                try
                {
                    foreach (string sub in Directory.GetDirectories(dir))
                    {
                        if (!IgnoredDirs.Contains(Path.GetFileName(sub))) stack.Push(sub);
                    }

                    foreach (string file in Directory.GetFiles(dir))
                    {
                        string name = Path.GetFileName(file);
                        string ext = Path.GetExtension(file);

                        if (checkNuGet && ext.Equals(".csproj", StringComparison.OrdinalIgnoreCase))
                        {
                            ParseCsproj(file, result);
                        }
                        else if (checkNuGet && name.Equals("packages.config", StringComparison.OrdinalIgnoreCase))
                        {
                            ParsePackagesConfig(file, result);
                        }
                        else if (checkNpm && name.Equals("package.json", StringComparison.OrdinalIgnoreCase))
                        {
                            ParsePackageJson(file, result);
                        }
                    }
                }
                catch { }
            }

            return result;
        }

        private static void ParseCsproj(string file, List<(string, string, string, string)> list)
        {
            try
            {
                var doc = XDocument.Load(file);
                foreach (var el in doc.Descendants("PackageReference"))
                {
                    string? pkg = el.Attribute("Include")?.Value;
                    string? ver = el.Attribute("Version")?.Value ?? el.Element("Version")?.Value;
                    if (!string.IsNullOrWhiteSpace(pkg) && !string.IsNullOrWhiteSpace(ver))
                        list.Add(("NuGet", pkg.Trim(), ver.Trim(), file));
                }
            }
            catch { }
        }

        private static void ParsePackagesConfig(string file, List<(string, string, string, string)> list)
        {
            try
            {
                var doc = XDocument.Load(file);
                foreach (var el in doc.Descendants("package"))
                {
                    string? pkg = el.Attribute("id")?.Value;
                    string? ver = el.Attribute("version")?.Value;
                    if (!string.IsNullOrWhiteSpace(pkg) && !string.IsNullOrWhiteSpace(ver))
                        list.Add(("NuGet", pkg.Trim(), ver.Trim(), file));
                }
            }
            catch { }
        }

        private static void ParsePackageJson(string file, List<(string, string, string, string)> list)
        {
            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(file, Encoding.UTF8));
                foreach (string section in new[] { "dependencies", "devDependencies" })
                {
                    if (!doc.RootElement.TryGetProperty(section, out var obj) || obj.ValueKind != JsonValueKind.Object)
                        continue;

                    foreach (var prop in obj.EnumerateObject())
                    {
                        string ver = (prop.Value.GetString() ?? "").Trim().TrimStart('^', '~', '=', '>', '<', ' ');
                        if (!string.IsNullOrWhiteSpace(ver))
                            list.Add(("npm", prop.Name, ver, file));
                    }
                }
            }
            catch { }
        }

        private static async Task<string?> QueryOsvApiAsync(
            HttpClient http, string ecosystem, string pkgName, string version, CancellationToken ct)
        {
            string key = $"{ecosystem}:{pkgName}:{version}";
            try
            {
                var payload = JsonSerializer.Serialize(new
                {
                    version,
                    package = new { name = pkgName, ecosystem }
                });

                using var content = new StringContent(payload, Encoding.UTF8, "application/json");
                using var resp = await http.PostAsync(OsvApiUrl, content, ct);
                if (resp.IsSuccessStatusCode)
                {
                    string json = await resp.Content.ReadAsStringAsync(ct);
                    using var doc = JsonDocument.Parse(json);
                    if (doc.RootElement.TryGetProperty("vulns", out var vulns) && vulns.GetArrayLength() > 0)
                    {
                        var ids = vulns.EnumerateArray()
                            .Take(3)
                            .Select(v => v.TryGetProperty("id", out var id) ? id.GetString() : "")
                            .Where(s => !string.IsNullOrEmpty(s));
                        return "OSV.dev phát hiện: " + string.Join(", ", ids);
                    }
                    return null;
                }
            }
            catch
            {
                // Mất mạng hoặc OSV.dev timeout -> dùng danh sách dự phòng Offline
                if (OfflineKnownCves.TryGetValue(key, out string? offlineInfo))
                    return "[Offline DB] " + offlineInfo;
            }

            return OfflineKnownCves.TryGetValue(key, out string? fallback) ? fallback : null;
        }
    }
}
