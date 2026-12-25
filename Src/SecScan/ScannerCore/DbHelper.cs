using System;
using System.Data;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Data.SqlClient;

namespace ScannerCore
{
    /// <summary>
    /// Tầng truy cập SQL Server (ADO.NET) dùng 100% SqlParameter & Stored Procedure.
    /// Đọc chuỗi kết nối động từ appsettings.json để triển khai bản Release trên máy khác không cần build lại.
    /// </summary>
    public static class DbHelper
    {
        private const string DefaultConnectionString =
            @"Server=localhost;Database=SecScanDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static string ConfigFilePath => Path.Combine(AppContext.BaseDirectory, "appsettings.json");

        public static string ConnectionString { get; set; }

        static DbHelper()
        {
            ConnectionString = LoadConnectionStringFromFile();
        }

        public static string LoadConnectionStringFromFile()
        {
            try
            {
                if (!File.Exists(ConfigFilePath)) return DefaultConnectionString;
                string json = File.ReadAllText(ConfigFilePath, Encoding.UTF8);
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("ConnectionStrings", out var csNode) &&
                    csNode.TryGetProperty("SecScanDB", out var dbNode))
                {
                    string? val = dbNode.GetString();
                    if (!string.IsNullOrWhiteSpace(val)) return val;
                }
            }
            catch
            {
                // Nếu file cấu hình hỏng định dạng, quay về chuỗi kết nối mặc định localhost
            }
            return DefaultConnectionString;
        }

        public static void SaveConnectionString(string newConnectionString)
        {
            if (string.IsNullOrWhiteSpace(newConnectionString))
                throw new ArgumentException("Chuỗi kết nối không được để trống.");

            JsonObject root;
            if (File.Exists(ConfigFilePath))
            {
                root = JsonNode.Parse(File.ReadAllText(ConfigFilePath, Encoding.UTF8))?.AsObject() ?? new JsonObject();
            }
            else
            {
                root = new JsonObject();
            }

            if (root["ConnectionStrings"] is not JsonObject csObj)
            {
                csObj = new JsonObject();
                root["ConnectionStrings"] = csObj;
            }

            csObj["SecScanDB"] = newConnectionString.Trim();
            string updatedJson = root.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(ConfigFilePath, updatedJson, Encoding.UTF8);
            ConnectionString = newConnectionString.Trim();
        }

        public static bool TestConnection(string connStr, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                var builder = new SqlConnectionStringBuilder(connStr) { ConnectTimeout = 5 };
                using var conn = new SqlConnection(builder.ConnectionString);
                conn.Open();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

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
                // Bỏ qua lúc khởi động; FormDangNhap sẽ hiển thị thông báo rõ ràng khi bấm đăng nhập
            }
        }
    }
}
