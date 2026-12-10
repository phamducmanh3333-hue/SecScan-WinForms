using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ScannerCore
{
    /// <summary>
    /// Tầng truy cập SQL Server (ADO.NET) dùng 100% SqlParameter & Stored Procedure để chống SQL Injection.
    /// </summary>
    public static class DbHelper
    {
        // Khớp đúng localhost\SecScanDB trên SSMS máy bạn
        public static string ConnectionString { get; set; } =
            @"Server=localhost;Database=SecScanDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static DataTable ExecuteQuery(string sql, SqlParameter[]? parameters = null, CommandType cmdType = CommandType.Text)
        {
            var dt = new DataTable();
            using var conn = new SqlConnection(ConnectionString);
            using var cmd = new SqlCommand(sql, conn) { CommandType = cmdType };

            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(dt);
            return dt;
        }

        public static int ExecuteNonQuery(string sql, SqlParameter[]? parameters = null, CommandType cmdType = CommandType.Text)
        {
            using var conn = new SqlConnection(ConnectionString);
            using var cmd = new SqlCommand(sql, conn) { CommandType = cmdType };

            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            conn.Open();
            return cmd.ExecuteNonQuery();
        }

        public static object? ExecuteScalar(string sql, SqlParameter[]? parameters = null, CommandType cmdType = CommandType.Text)
        {
            using var conn = new SqlConnection(ConnectionString);
            using var cmd = new SqlCommand(sql, conn) { CommandType = cmdType };

            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            conn.Open();
            return cmd.ExecuteScalar();
        }

        /// <summary>
        /// Đồng bộ mã băm BCrypt thật cho 2 tài khoản mẫu (admin / user01, mật khẩu: 123456) ở lần chạy đầu.
        /// </summary>
        public static void EnsureDemoAccountsHashed()
        {
            try
            {
                const string seedAdminHash = "$2a$11$e0MYzXyjpJS7Pd0RVvHwHe.f2m1T9y1O6vL1p8mK3tZ2zG6N7hX2W";
                const string seedUserHash = "$2a$11$8Ltv4s/jZyrPCyhNyEhaxu03HhINoMmyF5unDN31eK9qP2rT7wV4C";

                string realAdminHash = BCrypt.Net.BCrypt.HashPassword("123456", workFactor: 11);
                string realUserHash = BCrypt.Net.BCrypt.HashPassword("123456", workFactor: 11);

                ExecuteNonQuery(
                    "UPDATE Users SET PasswordHash = @hash WHERE Username = 'admin' AND PasswordHash = @old",
                    new[] { new SqlParameter("@hash", realAdminHash), new SqlParameter("@old", seedAdminHash) });

                ExecuteNonQuery(
                    "UPDATE Users SET PasswordHash = @hash WHERE Username = 'user01' AND PasswordHash = @old",
                    new[] { new SqlParameter("@hash", realUserHash), new SqlParameter("@old", seedUserHash) });
            }
            catch
            {
                // Lỗi kết nối SQL sẽ được báo rõ khi người dùng bấm Đăng nhập
            }
        }
    }
}