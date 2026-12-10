using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ScannerCore;

namespace ScannerApp
{
    public partial class FormDangNhap : AntdUI.Window
    {
        public FormDangNhap()
        {
            InitializeComponent();
        }

        private void FormDangNhap_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;
            DbHelper.EnsureDemoAccountsHashed();
        }

        private void ChkHienMatKhau_CheckedChanged(object? sender, AntdUI.BoolEventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !e.Value;
        }

        private void TxtPassword_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BtnDangNhap_Click(this, EventArgs.Empty);
            }
        }

        private void BtnThoat_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnDangNhap_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                AntdUI.Message.warn(this, "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.", Font);
                return;
            }

            try
            {
                DataTable dt = DbHelper.ExecuteQuery(
                    "sp_DangNhap",
                    new[] { new SqlParameter("@Username", username) },
                    CommandType.StoredProcedure);

                if (dt.Rows.Count == 0 || !BCrypt.Net.BCrypt.Verify(password, dt.Rows[0]["PasswordHash"].ToString() ?? ""))
                {
                    AntdUI.Message.error(this, "Sai tên đăng nhập hoặc mật khẩu!", Font);
                    return;
                }

                DataRow row = dt.Rows[0];
                UserSession.UserID = Convert.ToInt32(row["UserID"]);
                UserSession.Username = row["Username"].ToString() ?? "";
                UserSession.FullName = row["FullName"].ToString() ?? "";
                UserSession.Role = row["Role"].ToString() ?? "User";

                Hide();
                using var mainForm = new FormMain();
                mainForm.ShowDialog();

                if (mainForm.IsLogoutRequested)
                {
                    UserSession.Clear();
                    txtPassword.Text = string.Empty;
                    Show();
                }
                else
                {
                    Close();
                }
            }
            catch (Exception ex)
            {
                AntdUI.Message.error(this, "Lỗi kết nối SQL Server: " + ex.Message, Font);
            }
        }
    }
}