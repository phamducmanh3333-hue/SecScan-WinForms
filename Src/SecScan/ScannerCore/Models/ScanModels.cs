using System;
using System.IO;

namespace ScannerCore.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool VerifyPassword(string plainPassword) =>
            !string.IsNullOrEmpty(PasswordHash) && BCrypt.Net.BCrypt.Verify(plainPassword, PasswordHash);

        public bool IsAdmin() => string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase);
    }

    public class Target
    {
        public int TargetID { get; set; }
        public int UserID { get; set; }
        public string TargetName { get; set; } = string.Empty;
        public string TargetType { get; set; } = "WebURL";
        public string TargetPath { get; set; } = string.Empty;
        public bool OwnerConfirmed { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsWebUrl() =>
            TargetPath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            TargetPath.StartsWith("https://", StringComparison.OrdinalIgnoreCase);

        public bool ValidateTarget() =>
            !string.IsNullOrWhiteSpace(TargetPath) && (IsWebUrl() || Directory.Exists(TargetPath));
    }

    public class ScanRule
    {
        public int RuleID { get; set; }
        public string RuleCode { get; set; } = string.Empty;
        public string Category { get; set; } = "Web";
        public string Title { get; set; } = string.Empty;
        public string DefaultSeverity { get; set; } = "Trung bình";
        public string Description { get; set; } = string.Empty;
        public string RemediationGuide { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public void ToggleActive() => IsActive = !IsActive;
        public string GetGuideText() => string.IsNullOrWhiteSpace(RemediationGuide) ? Description : RemediationGuide;
    }

    public class ScanSession
    {
        public int SessionID { get; set; }
        public int TargetID { get; set; }
        public int UserID { get; set; }
        public string ScanMode { get; set; } = "Web";
        public DateTime StartTime { get; set; } = DateTime.Now;
        public DateTime? EndTime { get; set; }
        public int TotalFindings { get; set; }
        public string Status { get; set; } = "Đang quét";

        public TimeSpan GetDuration() => (EndTime ?? DateTime.Now) - StartTime;
        public void MarkCompleted(int total)
        {
            TotalFindings = total;
            EndTime = DateTime.Now;
            Status = "Hoàn tất";
        }
    }

    public class Finding
    {
        public int FindingID { get; set; }
        public int SessionID { get; set; }
        public int RuleID { get; set; }
        public string RuleCode { get; set; } = string.Empty;
        public string Severity { get; set; } = "Trung bình";
        public string Title { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Evidence { get; set; } = string.Empty;
        public string Status { get; set; } = "Mới";

        public void UpdateStatus(string status) => Status = status;

        public string GetColorCode() => Severity switch
        {
            "Nghiêm trọng" => "#DC2626",
            "Cao" => "#EA580C",
            "Trung bình" => "#CA8A04",
            _ => "#2563EB"
        };
    }
}