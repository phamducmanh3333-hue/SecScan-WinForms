namespace ScannerApp
{
    partial class FormQuanLyLuatQuet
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
            tblMain = new System.Windows.Forms.TableLayoutPanel();
            cardLeft = new AntdUI.Panel();
            dgvLuat = new System.Windows.Forms.DataGridView();
            cardRight = new AntdUI.Panel();
            tblForm = new System.Windows.Forms.TableLayoutPanel();
            lblCode = new System.Windows.Forms.Label();
            lblCat = new System.Windows.Forms.Label();
            txtRuleCode = new AntdUI.Input();
            selCategory = new AntdUI.Select();
            lblTitle = new System.Windows.Forms.Label();
            txtTitle = new AntdUI.Input();
            lblSev = new System.Windows.Forms.Label();
            lblStatus = new System.Windows.Forms.Label();
            selSeverity = new AntdUI.Select();
            chkIsActive = new AntdUI.Checkbox();
            lblDesc = new System.Windows.Forms.Label();
            txtDesc = new AntdUI.Input();
            pnlBottom = new System.Windows.Forms.Panel();
            lblGuide = new System.Windows.Forms.Label();
            txtGuide = new AntdUI.Input();
            tblBtns = new System.Windows.Forms.TableLayoutPanel();
            btnThem = new AntdUI.Button();
            btnSua = new AntdUI.Button();
            btnXoa = new AntdUI.Button();
            btnLamMoi = new AntdUI.Button();

            tblMain.SuspendLayout();
            cardLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLuat).BeginInit();
            cardRight.SuspendLayout();
            tblForm.SuspendLayout();
            pnlBottom.SuspendLayout();
            tblBtns.SuspendLayout();
            SuspendLayout();

            // pageHeader
            pageHeader.BackColor = System.Drawing.Color.White;
            pageHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pageHeader.Height = 46;
            pageHeader.Location = new System.Drawing.Point(0, 0);
            pageHeader.Name = "pageHeader";
            pageHeader.ShowButton = true;
            pageHeader.ShowIcon = false;
            pageHeader.Size = new System.Drawing.Size(1160, 46);
            pageHeader.SubText = "Phân quyền RBAC: Chỉ dành cho tài khoản Admin";
            pageHeader.TabIndex = 0;
            pageHeader.Text = "Quản lý Danh mục Luật quét (ScanRules)";

            // tblMain
            tblMain.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            tblMain.ColumnCount = 2;
            tblMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 54F));
            tblMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46F));
            tblMain.Controls.Add(cardLeft, 0, 0);
            tblMain.Controls.Add(cardRight, 1, 0);
            tblMain.Dock = System.Windows.Forms.DockStyle.Fill;
            tblMain.Location = new System.Drawing.Point(0, 46);
            tblMain.Name = "tblMain";
            tblMain.Padding = new System.Windows.Forms.Padding(16);
            tblMain.RowCount = 1;
            tblMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tblMain.Size = new System.Drawing.Size(1160, 654);
            tblMain.TabIndex = 1;

            // cardLeft
            cardLeft.Back = System.Drawing.Color.White;
            cardLeft.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            cardLeft.BorderWidth = 1F;
            cardLeft.Controls.Add(dgvLuat);
            cardLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            cardLeft.Location = new System.Drawing.Point(16, 16);
            cardLeft.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            cardLeft.Name = "cardLeft";
            cardLeft.Padding = new System.Windows.Forms.Padding(12);
            cardLeft.Radius = 10;
            cardLeft.Shadow = 4;
            cardLeft.Size = new System.Drawing.Size(601, 622);
            cardLeft.TabIndex = 0;

            // dgvLuat
            dgvLuat.BackgroundColor = System.Drawing.Color.White;
            dgvLuat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvLuat.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvLuat.Location = new System.Drawing.Point(12, 12);
            dgvLuat.Name = "dgvLuat";
            dgvLuat.RowHeadersVisible = false;
            dgvLuat.Size = new System.Drawing.Size(577, 598);
            dgvLuat.TabIndex = 0;
            dgvLuat.SelectionChanged += DgvLuat_SelectionChanged;

            // cardRight
            cardRight.Back = System.Drawing.Color.White;
            cardRight.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            cardRight.BorderWidth = 1F;
            cardRight.Controls.Add(tblForm);
            cardRight.Dock = System.Windows.Forms.DockStyle.Fill;
            cardRight.Location = new System.Drawing.Point(633, 16);
            cardRight.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            cardRight.Name = "cardRight";
            cardRight.Padding = new System.Windows.Forms.Padding(16);
            cardRight.Radius = 10;
            cardRight.Shadow = 4;
            cardRight.Size = new System.Drawing.Size(511, 622);
            cardRight.TabIndex = 1;

            // tblForm
            tblForm.BackColor = System.Drawing.Color.White;
            tblForm.ColumnCount = 2;
            tblForm.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tblForm.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tblForm.Controls.Add(lblCode, 0, 0);
            tblForm.Controls.Add(lblCat, 1, 0);
            tblForm.Controls.Add(txtRuleCode, 0, 1);
            tblForm.Controls.Add(selCategory, 1, 1);
            tblForm.Controls.Add(lblTitle, 0, 2);
            tblForm.Controls.Add(txtTitle, 0, 3);
            tblForm.Controls.Add(lblSev, 0, 4);
            tblForm.Controls.Add(lblStatus, 1, 4);
            tblForm.Controls.Add(selSeverity, 0, 5);
            tblForm.Controls.Add(chkIsActive, 1, 5);
            tblForm.Controls.Add(lblDesc, 0, 6);
            tblForm.Controls.Add(txtDesc, 0, 7);
            tblForm.Controls.Add(pnlBottom, 0, 8);
            tblForm.Dock = System.Windows.Forms.DockStyle.Fill;
            tblForm.Location = new System.Drawing.Point(16, 16);
            tblForm.Name = "tblForm";
            tblForm.RowCount = 9;
            tblForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            tblForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            tblForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            tblForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            tblForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            tblForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            tblForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            tblForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            tblForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
            tblForm.Size = new System.Drawing.Size(479, 590);
            tblForm.TabIndex = 0;

            // lblCode
            lblCode.BackColor = System.Drawing.Color.White;
            lblCode.Dock = System.Windows.Forms.DockStyle.Fill;
            lblCode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblCode.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblCode.Name = "lblCode";
            lblCode.Text = "Mã luật (RuleCode):";
            lblCode.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

            // lblCat
            lblCat.BackColor = System.Drawing.Color.White;
            lblCat.Dock = System.Windows.Forms.DockStyle.Fill;
            lblCat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblCat.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblCat.Name = "lblCat";
            lblCat.Text = "Nhóm (Category):";
            lblCat.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

            // txtRuleCode
            txtRuleCode.Dock = System.Windows.Forms.DockStyle.Fill;
            txtRuleCode.Margin = new System.Windows.Forms.Padding(0, 3, 8, 3);
            txtRuleCode.Name = "txtRuleCode";

            // selCategory
            selCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            selCategory.Margin = new System.Windows.Forms.Padding(4, 3, 0, 3);
            selCategory.Name = "selCategory";

            // lblTitle
            lblTitle.BackColor = System.Drawing.Color.White;
            tblForm.SetColumnSpan(lblTitle, 2);
            lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Tiêu đề luật:";
            lblTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

            // txtTitle
            tblForm.SetColumnSpan(txtTitle, 2);
            txtTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            txtTitle.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            txtTitle.Name = "txtTitle";

            // lblSev
            lblSev.BackColor = System.Drawing.Color.White;
            lblSev.Dock = System.Windows.Forms.DockStyle.Fill;
            lblSev.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblSev.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblSev.Name = "lblSev";
            lblSev.Text = "Mức độ mặc định:";
            lblSev.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

            // lblStatus
            lblStatus.BackColor = System.Drawing.Color.White;
            lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Trạng thái:";
            lblStatus.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

            // selSeverity
            selSeverity.Dock = System.Windows.Forms.DockStyle.Fill;
            selSeverity.Margin = new System.Windows.Forms.Padding(0, 3, 8, 3);
            selSeverity.Name = "selSeverity";

            // chkIsActive
            chkIsActive.BackColor = System.Drawing.Color.White;
            chkIsActive.Checked = true;
            chkIsActive.Dock = System.Windows.Forms.DockStyle.Fill;
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Text = "Đang kích hoạt (IsActive)";

            // lblDesc
            lblDesc.BackColor = System.Drawing.Color.White;
            tblForm.SetColumnSpan(lblDesc, 2);
            lblDesc.Dock = System.Windows.Forms.DockStyle.Fill;
            lblDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblDesc.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblDesc.Name = "lblDesc";
            lblDesc.Text = "Mô tả lỗ hổng:";
            lblDesc.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

            // txtDesc
            tblForm.SetColumnSpan(txtDesc, 2);
            txtDesc.Dock = System.Windows.Forms.DockStyle.Fill;
            txtDesc.Margin = new System.Windows.Forms.Padding(0, 3, 0, 6);
            txtDesc.Multiline = true;
            txtDesc.Name = "txtDesc";

            // pnlBottom
            pnlBottom.BackColor = System.Drawing.Color.White;
            tblForm.SetColumnSpan(pnlBottom, 2);
            pnlBottom.Controls.Add(txtGuide);
            pnlBottom.Controls.Add(lblGuide);
            pnlBottom.Controls.Add(tblBtns);
            pnlBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlBottom.Name = "pnlBottom";

            // lblGuide
            lblGuide.BackColor = System.Drawing.Color.White;
            lblGuide.Dock = System.Windows.Forms.DockStyle.Top;
            lblGuide.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblGuide.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblGuide.Height = 24;
            lblGuide.Name = "lblGuide";
            lblGuide.Text = "Hướng dẫn khắc phục tiếng Việt:";
            lblGuide.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

            // txtGuide
            txtGuide.Dock = System.Windows.Forms.DockStyle.Fill;
            txtGuide.Multiline = true;
            txtGuide.Name = "txtGuide";

            // tblBtns
            tblBtns.BackColor = System.Drawing.Color.White;
            tblBtns.ColumnCount = 4;
            tblBtns.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tblBtns.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tblBtns.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tblBtns.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tblBtns.Controls.Add(btnThem, 0, 0);
            tblBtns.Controls.Add(btnSua, 1, 0);
            tblBtns.Controls.Add(btnXoa, 2, 0);
            tblBtns.Controls.Add(btnLamMoi, 3, 0);
            tblBtns.Dock = System.Windows.Forms.DockStyle.Bottom;
            tblBtns.Height = 48;
            tblBtns.Name = "tblBtns";
            tblBtns.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            tblBtns.RowCount = 1;
            tblBtns.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            // btnThem
            btnThem.Dock = System.Windows.Forms.DockStyle.Fill;
            btnThem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnThem.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            btnThem.Name = "btnThem";
            btnThem.Text = "Thêm mới";
            btnThem.Type = AntdUI.TTypeMini.Primary;
            btnThem.Click += BtnThem_Click;

            // btnSua
            btnSua.Dock = System.Windows.Forms.DockStyle.Fill;
            btnSua.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnSua.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            btnSua.Name = "btnSua";
            btnSua.Text = "Cập nhật";
            btnSua.Type = AntdUI.TTypeMini.Success;
            btnSua.Click += BtnSua_Click;

            // btnXoa
            btnXoa.Dock = System.Windows.Forms.DockStyle.Fill;
            btnXoa.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnXoa.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            btnXoa.Name = "btnXoa";
            btnXoa.Text = "Xóa luật";
            btnXoa.Type = AntdUI.TTypeMini.Error;
            btnXoa.Click += BtnXoa_Click;

            // btnLamMoi
            btnLamMoi.Dock = System.Windows.Forms.DockStyle.Fill;
            btnLamMoi.Margin = new System.Windows.Forms.Padding(0);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.Click += BtnLamMoi_Click;

            // FormQuanLyLuatQuet
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            ClientSize = new System.Drawing.Size(1160, 700);
            Controls.Add(tblMain);
            Controls.Add(pageHeader);
            Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            MinimumSize = new System.Drawing.Size(980, 620);
            Name = "FormQuanLyLuatQuet";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "SecScan — Quản lý Luật quét (CRUD)";
            Load += FormQuanLyLuatQuet_Load;

            tblMain.ResumeLayout(false);
            cardLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLuat).EndInit();
            cardRight.ResumeLayout(false);
            tblForm.ResumeLayout(false);
            pnlBottom.ResumeLayout(false);
            tblBtns.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.PageHeader pageHeader;
        private System.Windows.Forms.TableLayoutPanel tblMain;
        private AntdUI.Panel cardLeft;
        private System.Windows.Forms.DataGridView dgvLuat;
        private AntdUI.Panel cardRight;
        private System.Windows.Forms.TableLayoutPanel tblForm;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.Label lblCat;
        private AntdUI.Input txtRuleCode;
        private AntdUI.Select selCategory;
        private System.Windows.Forms.Label lblTitle;
        private AntdUI.Input txtTitle;
        private System.Windows.Forms.Label lblSev;
        private System.Windows.Forms.Label lblStatus;
        private AntdUI.Select selSeverity;
        private AntdUI.Checkbox chkIsActive;
        private System.Windows.Forms.Label lblDesc;
        private AntdUI.Input txtDesc;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblGuide;
        private AntdUI.Input txtGuide;
        private System.Windows.Forms.TableLayoutPanel tblBtns;
        private AntdUI.Button btnThem;
        private AntdUI.Button btnSua;
        private AntdUI.Button btnXoa;
        private AntdUI.Button btnLamMoi;
    }
}
