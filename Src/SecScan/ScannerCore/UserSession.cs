using System;

namespace ScannerCore
{
    /// <summary>
    /// Lưu phiên đăng nhập hiện tại (UserID, Username, FullName, Role) để phân quyền RBAC trên các Form.
    /// </summary>
    public static class UserSession
    {
        public static int UserID { get; set; }
        public static string Username { get; set; } = string.Empty;
        public static string FullName { get; set; } = string.Empty;
        public static string Role { get; set; } = string.Empty;

        public static bool IsAdmin => string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase);

        public static void Clear()
        {
            UserID = 0;
            Username = string.Empty;
            FullName = string.Empty;
            Role = string.Empty;
        }
    }
}
