namespace ScannerApp
{
    partial class FormDangNhap
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pageHeader = new AntdUI.PageHeader();
            pnlWrap = new System.Windows.Forms.Panel();
            cardLogin = new AntdUI.Panel();
            tblLogin = new System.Windows.Forms.TableLayoutPanel();
            lblTitle = new System.Windows.Forms.Label();
            lblSub = new System.Windows.Forms.Label();
            lblUser = new System.Windows.Forms.Label();
            txtUsername = new AntdUI.Input();
            lblPass = new System.Windows.Forms.Label();
            txtPassword = new AntdUI.Input();
            chkHienMatKhau = new AntdUI.Checkbox();
            tblButtons = new System.Windows.Forms.TableLayoutPanel();
            btnDangNhap = new AntdUI.Button();
            btnThoat = new AntdUI.Button();

            pnlWrap.SuspendLayout();
            cardLogin.SuspendLayout();
            tblLogin.SuspendLayout();
            tblButtons.SuspendLayout();
            SuspendLayout();

            // pageHeader
            pageHeader.BackColor = System.Drawing.Color.White;
            pageHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pageHeader.Height = 46;
            pageHeader.Location = new System.Drawing.Point(0, 0);
            pageHeader.MaximizeBox = false;
            pageHeader.Name = "pageHeader";
            pageHeader.ShowButton = true;
            pageHeader.ShowIcon = false;
            pageHeader.Size = new System.Drawing.Size(480, 46);
            pageHeader.SubText = "Security Audit Tool";
            pageHeader.TabIndex = 0;
            pageHeader.Text = "SecScan";

            // pnlWrap
            pnlWrap.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            pnlWrap.Controls.Add(cardLogin);
            pnlWrap.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlWrap.Location = new System.Drawing.Point(0, 46);
            pnlWrap.Name = "pnlWrap";
            pnlWrap.Padding = new System.Windows.Forms.Padding(24, 16, 24, 20);
            pnlWrap.Size = new System.Drawing.Size(480, 454);
            pnlWrap.TabIndex = 1;

            // cardLogin
            cardLogin.Back = System.Drawing.Color.White;
            cardLogin.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            cardLogin.BorderWidth = 1F;
            cardLogin.Controls.Add(tblLogin);
            cardLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            cardLogin.Location = new System.Drawing.Point(24, 16);
            cardLogin.Name = "cardLogin";
            cardLogin.Padding = new System.Windows.Forms.Padding(22, 18, 22, 18);
            cardLogin.Radius = 10;
            cardLogin.Shadow = 4;
            cardLogin.Size = new System.Drawing.Size(432, 418);
            cardLogin.TabIndex = 0;

            // tblLogin
            tblLogin.BackColor = System.Drawing.Color.White;
            tblLogin.ColumnCount = 1;
            tblLogin.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tblLogin.Controls.Add(lblTitle, 0, 0);
            tblLogin.Controls.Add(lblSub, 0, 1);
            tblLogin.Controls.Add(lblUser, 0, 2);
            tblLogin.Controls.Add(txtUsername, 0, 3);
            tblLogin.Controls.Add(lblPass, 0, 4);
            tblLogin.Controls.Add(txtPassword, 0, 5);
            tblLogin.Controls.Add(chkHienMatKhau, 0, 6);
            tblLogin.Controls.Add(tblButtons, 0, 7);
            tblLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            tblLogin.Location = new System.Drawing.Point(22, 18);
            tblLogin.Name = "tblLogin";
            tblLogin.RowCount = 8;
            tblLogin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            tblLogin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            tblLogin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            tblLogin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            tblLogin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            tblLogin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            tblLogin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            tblLogin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            tblLogin.Size = new System.Drawing.Size(388, 382);
            tblLogin.TabIndex = 0;

            // lblTitle
            lblTitle.BackColor = System.Drawing.Color.White;
            lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.5F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblTitle.Location = new System.Drawing.Point(3, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(382, 36);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ĐĂNG NHẬP HỆ THỐNG";
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblSub
            lblSub.BackColor = System.Drawing.Color.White;
            lblSub.Dock = System.Windows.Forms.DockStyle.Fill;
            lblSub.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            lblSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblSub.Location = new System.Drawing.Point(3, 36);
            lblSub.Name = "lblSub";
            lblSub.Size = new System.Drawing.Size(382, 28);
            lblSub.TabIndex = 1;
            lblSub.Text = "Xác thực BCrypt & Stored Procedure (SecScanDB)";
            lblSub.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            lblSub.UseMnemonic = false;

            // lblUser
            lblUser.BackColor = System.Drawing.Color.White;
            lblUser.Dock = System.Windows.Forms.DockStyle.Fill;
            lblUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblUser.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblUser.Location = new System.Drawing.Point(3, 64);
            lblUser.Name = "lblUser";
            lblUser.Size = new System.Drawing.Size(382, 28);
            lblUser.TabIndex = 2;
            lblUser.Text = "Tên đăng nhập";
            lblUser.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

            // txtUsername
            txtUsername.Dock = System.Windows.Forms.DockStyle.Fill;
            txtUsername.Location = new System.Drawing.Point(0, 96);
            txtUsername.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Nhập tài khoản (admin hoặc user01)...";
            txtUsername.Size = new System.Drawing.Size(388, 40);
            txtUsername.TabIndex = 3;
            txtUsername.Text = "admin";

            // lblPass
            lblPass.BackColor = System.Drawing.Color.White;
            lblPass.Dock = System.Windows.Forms.DockStyle.Fill;
            lblPass.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblPass.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblPass.Location = new System.Drawing.Point(3, 140);
            lblPass.Name = "lblPass";
            lblPass.Size = new System.Drawing.Size(382, 28);
            lblPass.TabIndex = 4;
            lblPass.Text = "Mật khẩu";
            lblPass.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

            // txtPassword
            txtPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            txtPassword.Location = new System.Drawing.Point(0, 172);
            txtPassword.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Nhập mật khẩu...";
            txtPassword.Size = new System.Drawing.Size(388, 40);
            txtPassword.TabIndex = 5;
            txtPassword.Text = "123456";
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.KeyDown += TxtPassword_KeyDown;

            // chkHienMatKhau
            chkHienMatKhau.BackColor = System.Drawing.Color.White;
            chkHienMatKhau.Dock = System.Windows.Forms.DockStyle.Fill;
            chkHienMatKhau.Location = new System.Drawing.Point(3, 219);
            chkHienMatKhau.Name = "chkHienMatKhau";
            chkHienMatKhau.Size = new System.Drawing.Size(382, 32);
            chkHienMatKhau.TabIndex = 6;
            chkHienMatKhau.Text = "Hiện mật khẩu";
            chkHienMatKhau.CheckedChanged += ChkHienMatKhau_CheckedChanged;

            // tblButtons
            tblButtons.BackColor = System.Drawing.Color.White;
            tblButtons.ColumnCount = 2;
            tblButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 64F));
            tblButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
            tblButtons.Controls.Add(btnDangNhap, 0, 0);
            tblButtons.Controls.Add(btnThoat, 1, 0);
            tblButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            tblButtons.Location = new System.Drawing.Point(0, 260);
            tblButtons.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            tblButtons.Name = "tblButtons";
            tblButtons.RowCount = 1;
            tblButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tblButtons.Size = new System.Drawing.Size(388, 50);
            tblButtons.TabIndex = 7;

            // btnDangNhap
            btnDangNhap.Dock = System.Windows.Forms.DockStyle.Fill;
            btnDangNhap.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnDangNhap.Location = new System.Drawing.Point(0, 3);
            btnDangNhap.Margin = new System.Windows.Forms.Padding(0, 3, 8, 3);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new System.Drawing.Size(240, 44);
            btnDangNhap.TabIndex = 0;
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.Type = AntdUI.TTypeMini.Primary;
            btnDangNhap.Click += BtnDangNhap_Click;

            // btnThoat
            btnThoat.Dock = System.Windows.Forms.DockStyle.Fill;
            btnThoat.Location = new System.Drawing.Point(248, 3);
            btnThoat.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new System.Drawing.Size(140, 44);
            btnThoat.TabIndex = 1;
            btnThoat.Text = "Thoát";
            btnThoat.Type = AntdUI.TTypeMini.Default;
            btnThoat.Click += BtnThoat_Click;

            // FormDangNhap
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            ClientSize = new System.Drawing.Size(480, 500);
            Controls.Add(pnlWrap);
            Controls.Add(pageHeader);
            Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            Name = "FormDangNhap";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "SecScan — Đăng nhập";
            Load += FormDangNhap_Load;

            pnlWrap.ResumeLayout(false);
            cardLogin.ResumeLayout(false);
            tblLogin.ResumeLayout(false);
            tblButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.PageHeader pageHeader;
        private System.Windows.Forms.Panel pnlWrap;
        private AntdUI.Panel cardLogin;
        private System.Windows.Forms.TableLayoutPanel tblLogin;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblUser;
        private AntdUI.Input txtUsername;
        private System.Windows.Forms.Label lblPass;
        private AntdUI.Input txtPassword;
        private AntdUI.Checkbox chkHienMatKhau;
        private System.Windows.Forms.TableLayoutPanel tblButtons;
        private AntdUI.Button btnDangNhap;
        private AntdUI.Button btnThoat;
    }
}
