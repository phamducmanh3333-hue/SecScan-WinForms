namespace ScannerApp
{
    partial class FormLichSuQuet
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
            pnlWrap = new Panel();
            tblGrids = new TableLayoutPanel();
            cardSessions = new AntdUI.Panel();
            dgvPhien = new DataGridView();
            cardDetails = new AntdUI.Panel();
            dgvChiTiet = new DataGridView();
            cardTop = new AntdUI.Panel();
            txtTimKiem = new AntdUI.Input();
            btnTim = new AntdUI.Button();
            btnLamMoi = new AntdUI.Button();
            btnXoa = new AntdUI.Button();
            pnlWrap.SuspendLayout();
            tblGrids.SuspendLayout();
            cardSessions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhien).BeginInit();
            cardDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            cardTop.SuspendLayout();
            SuspendLayout();
            // 
            // pageHeader
            // 
            pageHeader.BackColor = Color.White;
            pageHeader.Dock = DockStyle.Top;
            pageHeader.Location = new Point(0, 0);
            pageHeader.Name = "pageHeader";
            pageHeader.ShowButton = true;
            pageHeader.Size = new Size(1020, 46);
            pageHeader.SubText = "Tìm kiếm an toàn qua Stored Procedure sp_TimKiemLichSuQuet";
            pageHeader.TabIndex = 0;
            pageHeader.Text = "Lịch sử phiên quét (ScanSessions)";
            // 
            // pnlWrap
            // 
            pnlWrap.BackColor = Color.FromArgb(245, 247, 250);
            pnlWrap.Controls.Add(tblGrids);
            pnlWrap.Controls.Add(cardTop);
            pnlWrap.Dock = DockStyle.Fill;
            pnlWrap.Location = new Point(0, 46);
            pnlWrap.Name = "pnlWrap";
            pnlWrap.Padding = new Padding(16);
            pnlWrap.Size = new Size(1020, 614);
            pnlWrap.TabIndex = 1;
            // 
            // tblGrids
            // 
            tblGrids.BackColor = Color.FromArgb(245, 247, 250);
            tblGrids.ColumnCount = 1;
            tblGrids.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblGrids.Controls.Add(cardSessions, 0, 0);
            tblGrids.Controls.Add(cardDetails, 0, 1);
            tblGrids.Dock = DockStyle.Fill;
            tblGrids.Location = new Point(16, 82);
            tblGrids.Name = "tblGrids";
            tblGrids.Padding = new Padding(0, 12, 0, 0);
            tblGrids.RowCount = 2;
            tblGrids.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
            tblGrids.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
            tblGrids.Size = new Size(988, 516);
            tblGrids.TabIndex = 1;
            // 
            // cardSessions
            // 
            cardSessions.Back = Color.White;
            cardSessions.BorderColor = Color.FromArgb(226, 232, 240);
            cardSessions.BorderWidth = 1F;
            cardSessions.Controls.Add(dgvPhien);
            cardSessions.Dock = DockStyle.Fill;
            cardSessions.Location = new Point(0, 12);
            cardSessions.Margin = new Padding(0, 0, 0, 8);
            cardSessions.Name = "cardSessions";
            cardSessions.Padding = new Padding(12);
            cardSessions.Radius = 10;
            cardSessions.Shadow = 4;
            cardSessions.Size = new Size(988, 233);
            cardSessions.TabIndex = 0;
            // 
            // dgvPhien
            // 
            dgvPhien.BackgroundColor = Color.White;
            dgvPhien.BorderStyle = BorderStyle.None;
            dgvPhien.ColumnHeadersHeight = 34;
            dgvPhien.Dock = DockStyle.Fill;
            dgvPhien.Location = new Point(20, 20);
            dgvPhien.Name = "dgvPhien";
            dgvPhien.RowHeadersVisible = false;
            dgvPhien.RowHeadersWidth = 62;
            dgvPhien.Size = new Size(948, 193);
            dgvPhien.TabIndex = 0;
            dgvPhien.SelectionChanged += DgvPhien_SelectionChanged;
            // 
            // cardDetails
            // 
            cardDetails.Back = Color.White;
            cardDetails.BorderColor = Color.FromArgb(226, 232, 240);
            cardDetails.BorderWidth = 1F;
            cardDetails.Controls.Add(dgvChiTiet);
            cardDetails.Dock = DockStyle.Fill;
            cardDetails.Location = new Point(0, 261);
            cardDetails.Margin = new Padding(0, 8, 0, 0);
            cardDetails.Name = "cardDetails";
            cardDetails.Padding = new Padding(12);
            cardDetails.Radius = 10;
            cardDetails.Shadow = 4;
            cardDetails.Size = new Size(988, 255);
            cardDetails.TabIndex = 1;
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.BackgroundColor = Color.White;
            dgvChiTiet.BorderStyle = BorderStyle.None;
            dgvChiTiet.ColumnHeadersHeight = 34;
            dgvChiTiet.Dock = DockStyle.Fill;
            dgvChiTiet.Location = new Point(20, 20);
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.RowHeadersWidth = 62;
            dgvChiTiet.Size = new Size(948, 215);
            dgvChiTiet.TabIndex = 0;
            // 
            // cardTop
            // 
            cardTop.Back = Color.White;
            cardTop.BorderColor = Color.FromArgb(226, 232, 240);
            cardTop.BorderWidth = 1F;
            cardTop.Controls.Add(txtTimKiem);
            cardTop.Controls.Add(btnTim);
            cardTop.Controls.Add(btnLamMoi);
            cardTop.Controls.Add(btnXoa);
            cardTop.Dock = DockStyle.Top;
            cardTop.Location = new Point(16, 16);
            cardTop.Name = "cardTop";
            cardTop.Padding = new Padding(12);
            cardTop.Radius = 10;
            cardTop.Shadow = 4;
            cardTop.Size = new Size(988, 66);
            cardTop.TabIndex = 0;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(16, 15);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Nhập tên mục tiêu hoặc đường dẫn để tìm kiếm...";
            txtTimKiem.Size = new Size(420, 36);
            txtTimKiem.TabIndex = 0;
            // 
            // btnTim
            // 
            btnTim.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTim.Location = new Point(446, 15);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(110, 36);
            btnTim.TabIndex = 1;
            btnTim.Text = "Tìm kiếm";
            btnTim.Type = AntdUI.TTypeMini.Primary;
            btnTim.Click += BtnTim_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(564, 15);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(96, 36);
            btnLamMoi.TabIndex = 2;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.Click += BtnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXoa.Location = new Point(654, 15);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(154, 36);
            btnXoa.TabIndex = 3;
            btnXoa.Text = "Xóa phiên chọn";
            btnXoa.Type = AntdUI.TTypeMini.Error;
            btnXoa.Click += BtnXoa_Click;
            // 
            // FormLichSuQuet
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1020, 660);
            Controls.Add(pnlWrap);
            Controls.Add(pageHeader);
            Font = new Font("Segoe UI", 9.5F);
            Name = "FormLichSuQuet";
            StartPosition = FormStartPosition.CenterParent;
            Text = "SecScan — Lịch sử Phiên quét";
            Load += FormLichSuQuet_Load;
            pnlWrap.ResumeLayout(false);
            tblGrids.ResumeLayout(false);
            cardSessions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPhien).EndInit();
            cardDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            cardTop.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.PageHeader pageHeader;
        private System.Windows.Forms.Panel pnlWrap;
        private AntdUI.Panel cardTop;
        private AntdUI.Input txtTimKiem;
        private AntdUI.Button btnTim;
        private AntdUI.Button btnLamMoi;
        private AntdUI.Button btnXoa;
        private System.Windows.Forms.TableLayoutPanel tblGrids;
        private AntdUI.Panel cardSessions;
        private System.Windows.Forms.DataGridView dgvPhien;
        private AntdUI.Panel cardDetails;
        private System.Windows.Forms.DataGridView dgvChiTiet;
    }
}