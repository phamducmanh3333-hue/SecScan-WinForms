using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using ScannerCore.Interfaces;
using ScannerCore.Models;
using ScannerCore.Scanners;

namespace ScannerCore.Services
{
    /// <summary>
    /// Lớp điều phối trung tâm (khớp 100% ClassDiagram_SecScan):
    /// Quản lý danh sách IScanner, chạy bất đồng bộ với CancellationToken và lưu SQL Server qua SqlParameter.
    /// </summary>
    public class ScanEngine
    {
        private readonly List<IScanner> _scanners;

        public ScanEngine()
        {
            _scanners = new List<IScanner>
            {
                new WebScanner(),
                new FileScanner(),
                new CveScanner()
            };
        }

        public async Task<(int SessionId, int FindingsCount)> RunScanAndSaveAsync(
            string targetPath,
            string scanMode,
            int userId,
            IProgress<(int percent, string message)>? progress,
            CancellationToken ct)
        {
            var target = new Target
            {
                UserID = userId,
                TargetPath = targetPath.Trim(),
                OwnerConfirmed = true
            };
            target.TargetType = target.IsWebUrl() ? "WebURL" : "LocalFolder";

            if (!target.ValidateTarget())
                throw new DirectoryNotFoundException("URL hoặc thư mục kiểm tra không tồn tại: " + targetPath);

            progress?.Report((10, "ScanEngine: Nạp danh sách luật đang bật (IsActive = 1)..."));
            var activeRules = LoadActiveRules();

            int targetId = EnsureTargetInDb(target);
            int sessionId = CreateSessionInDb(targetId, userId, scanMode);

            var allFindings = new List<Finding>();

            try
            {
                foreach (var scanner in _scanners)
                {
                    ct.ThrowIfCancellationRequested();

                    bool shouldRun =
                        (scanMode == "Full") ||
                        (scanMode == "Web" && scanner.Category == "Web") ||
                        (scanMode == "Folder" && scanner.Category != "Web");

                    if (!shouldRun) continue;

                    var part = await scanner.ScanAsync(target, activeRules, progress, ct);
                    allFindings.AddRange(part);
                }

                progress?.Report((88, $"Đang lưu {allFindings.Count} phát hiện vào SecScanDB..."));
                SaveFindingsAndFinishSession(sessionId, allFindings, "Hoàn tất");
                progress?.Report((100, $"Hoàn tất phiên #{sessionId}! Đã lưu {allFindings.Count} phát hiện."));
                return (sessionId, allFindings.Count);
            }
            catch (OperationCanceledException)
            {
                SaveFindingsAndFinishSession(sessionId, allFindings, "Đã dừng");
                throw;
            }
            catch
            {
                SaveFindingsAndFinishSession(sessionId, allFindings, "Lỗi");
                throw;
            }
        }

        private static Dictionary<string, ScanRule> LoadActiveRules()
        {
            var map = new Dictionary<string, ScanRule>(StringComparer.OrdinalIgnoreCase);
            DataTable dt = DbHelper.ExecuteQuery(
                "SELECT RuleID, RuleCode, Category, Title, DefaultSeverity, Description, RemediationGuide, IsActive FROM ScanRules WHERE IsActive = 1");

            foreach (DataRow r in dt.Rows)
            {
                var rule = new ScanRule
                {
                    RuleID = Convert.ToInt32(r["RuleID"]),
                    RuleCode = r["RuleCode"].ToString() ?? "",
                    Category = r["Category"].ToString() ?? "",
                    Title = r["Title"].ToString() ?? "",
                    DefaultSeverity = r["DefaultSeverity"].ToString() ?? "Trung bình",
                    Description = r["Description"].ToString() ?? "",
                    RemediationGuide = r["RemediationGuide"].ToString() ?? "",
                    IsActive = Convert.ToBoolean(r["IsActive"])
                };
                map[rule.RuleCode] = rule;
            }
            return map;
        }

        private static int EnsureTargetInDb(Target target)
        {
            object? existing = DbHelper.ExecuteScalar(
                "SELECT TOP 1 TargetID FROM Targets WHERE TargetPath = @path",
                new[] { new SqlParameter("@path", target.TargetPath) });

            if (existing != null) return Convert.ToInt32(existing);

            string shortName = target.IsWebUrl()
                ? target.TargetPath
                : Path.GetFileName(target.TargetPath.TrimEnd('\\', '/'));

            object? newId = DbHelper.ExecuteScalar(
                @"INSERT INTO Targets (UserID, TargetName, TargetType, TargetPath, OwnerConfirmed)
                  VALUES (@uid, @name, @type, @path, 1);
                  SELECT SCOPE_IDENTITY();",
                new[]
                {
                    new SqlParameter("@uid", target.UserID),
                    new SqlParameter("@name", string.IsNullOrWhiteSpace(shortName) ? target.TargetPath : shortName),
                    new SqlParameter("@type", target.TargetType),
                    new SqlParameter("@path", target.TargetPath)
                });
            return Convert.ToInt32(newId);
        }

        private static int CreateSessionInDb(int targetId, int userId, string scanMode)
        {
            object? sid = DbHelper.ExecuteScalar(
                @"INSERT INTO ScanSessions (TargetID, UserID, ScanMode, StartTime, TotalFindings, Status)
                  VALUES (@tid, @uid, @mode, GETDATE(), 0, N'Đang quét');
                  SELECT SCOPE_IDENTITY();",
                new[]
                {
                    new SqlParameter("@tid", targetId),
                    new SqlParameter("@uid", userId),
                    new SqlParameter("@mode", scanMode)
                });
            return Convert.ToInt32(sid);
        }

        private static void SaveFindingsAndFinishSession(int sessionId, List<Finding> findings, string finalStatus)
        {
            foreach (var f in findings)
            {
                DbHelper.ExecuteNonQuery(
                    @"INSERT INTO Findings (SessionID, RuleID, Severity, Title, Location, Evidence, Status)
                      VALUES (@sid, @rid, @sev, @title, @loc, @ev, N'Mới')",
                    new[]
                    {
                        new SqlParameter("@sid", sessionId),
                        new SqlParameter("@rid", f.RuleID),
                        new SqlParameter("@sev", f.Severity),
                        new SqlParameter("@title", f.Title),
                        new SqlParameter("@loc", f.Location),
                        new SqlParameter("@ev", f.Evidence)
                    });
            }

            DbHelper.ExecuteNonQuery(
                "UPDATE ScanSessions SET EndTime = GETDATE(), TotalFindings = @total, Status = @status WHERE SessionID = @sid",
                new[]
                {
                    new SqlParameter("@total", findings.Count),
                    new SqlParameter("@status", finalStatus),
                    new SqlParameter("@sid", sessionId)
                });
        }
    }
}
