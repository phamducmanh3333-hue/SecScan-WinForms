namespace ScannerApp
{
    partial class FormMain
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
            pnlSidebar = new Panel();
            lblBrand = new Label();
            lblMenuTitle = new Label();
            btnNavQuet = new AntdUI.Button();
            btnNavLichSu = new AntdUI.Button();
            btnNavLuat = new AntdUI.Button();
            btnNavThongKe = new AntdUI.Button();
            btnDangXuat = new AntdUI.Button();
            pnlContent = new Panel();
            tblBody = new TableLayoutPanel();
            cardLeft = new AntdUI.Panel();
            dgvKetQua = new DataGridView();
            pnlFilter = new Panel();
            lblFilter = new Label();
            selLocMucDo = new AntdUI.Select();
            pnlExport = new Panel();
            btnXuatHtml = new AntdUI.Button();
            btnXuatJson = new AntdUI.Button();
            cardRight = new AntdUI.Panel();
            tblDetail = new TableLayoutPanel();
            lblDetailHeader = new Label();
            lblChiTietTieuDe = new Label();
            lblEv = new Label();
            txtBangChung = new AntdUI.Input();
            lblRem = new Label();
            txtHuongDan = new AntdUI.Input();
            tblStatusBar = new TableLayoutPanel();
            lblSt = new Label();
            selTrangThaiLoi = new AntdUI.Select();
            btnLuuTrangThai = new AntdUI.Button();
            txtViTri = new AntdUI.Input();
            lblLoc = new Label();
            cardTop = new AntdUI.Panel();
            tblTop = new TableLayoutPanel();
            lblTarget = new Label();
            tblInputRow = new TableLayoutPanel();
            txtMucTieu = new AntdUI.Input();
            btnChonThuMuc = new AntdUI.Button();
            selCheDo = new AntdUI.Select();
            btnQuet = new AntdUI.Button();
            btnDung = new AntdUI.Button();
            chkXacNhan = new AntdUI.Checkbox();
            tblProgRow = new TableLayoutPanel();
            prgTienTrinh = new AntdUI.Progress();
            lblTrangThai = new Label();
            pnlSidebar.SuspendLayout();
            pnlContent.SuspendLayout();
            tblBody.SuspendLayout();
            cardLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).BeginInit();
            pnlFilter.SuspendLayout();
            pnlExport.SuspendLayout();
            cardRight.SuspendLayout();
            tblDetail.SuspendLayout();
            tblStatusBar.SuspendLayout();
            cardTop.SuspendLayout();
            tblTop.SuspendLayout();
            tblInputRow.SuspendLayout();
            tblProgRow.SuspendLayout();
            SuspendLayout();
            // 
            // pageHeader
            // 
            pageHeader.BackColor = Color.White;
            pageHeader.Dock = DockStyle.Top;
            pageHeader.Location = new Point(0, 0);
            pageHeader.Name = "pageHeader";
            pageHeader.ShowButton = true;
            pageHeader.Size = new Size(1340, 48);
            pageHeader.SubText = "Hệ thống Quét Lỗ Hổng Bảo Mật";
            pageHeader.TabIndex = 0;
            pageHeader.Text = "SecScan";
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(15, 23, 42);
            pnlSidebar.Controls.Add(lblBrand);
            pnlSidebar.Controls.Add(lblMenuTitle);
            pnlSidebar.Controls.Add(btnNavQuet);
            pnlSidebar.Controls.Add(btnNavLichSu);
            pnlSidebar.Controls.Add(btnNavLuat);
            pnlSidebar.Controls.Add(btnNavThongKe);
            pnlSidebar.Controls.Add(btnDangXuat);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 48);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Padding = new Padding(14, 18, 14, 18);
            pnlSidebar.Size = new Size(297, 732);
            pnlSidebar.TabIndex = 1;
            // 
            // lblBrand
            // 
            lblBrand.BackColor = Color.FromArgb(15, 23, 42);
            lblBrand.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(14, 16);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(192, 30);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "🛡 SECSCAN PRO";
            // 
            // lblMenuTitle
            // 
            lblMenuTitle.AutoSize = true;
            lblMenuTitle.BackColor = Color.FromArgb(15, 23, 42);
            lblMenuTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblMenuTitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblMenuTitle.Location = new Point(14, 58);
            lblMenuTitle.Name = "lblMenuTitle";
            lblMenuTitle.Size = new Size(214, 21);
            lblMenuTitle.TabIndex = 1;
            lblMenuTitle.Text = "ĐIỀU HƯỚNG CHỨC NĂNG";
            // 
            // btnNavQuet
            // 
            btnNavQuet.DefaultBack = Color.FromArgb(22, 119, 255);
            btnNavQuet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNavQuet.ForeColor = Color.White;
            btnNavQuet.Location = new Point(14, 86);
            btnNavQuet.Name = "btnNavQuet";
            btnNavQuet.Size = new Size(277, 40);
            btnNavQuet.TabIndex = 2;
            btnNavQuet.Text = "🔍  Quét lỗ hổng chính";
            btnNavQuet.TextAlign = ContentAlignment.MiddleLeft;
            btnNavQuet.Type = AntdUI.TTypeMini.Primary;
            btnNavQuet.Click += BtnNavQuet_Click;
            // 
            // btnNavLichSu
            // 
            btnNavLichSu.DefaultBack = Color.FromArgb(30, 41, 59);
            btnNavLichSu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNavLichSu.ForeColor = Color.White;
            btnNavLichSu.Location = new Point(14, 136);
            btnNavLichSu.Name = "btnNavLichSu";
            btnNavLichSu.Size = new Size(277, 40);
            btnNavLichSu.TabIndex = 3;
            btnNavLichSu.Text = "🕒  Lịch sử phiên quét";
            btnNavLichSu.TextAlign = ContentAlignment.MiddleLeft;
            btnNavLichSu.Click += BtnNavLichSu_Click;
            // 
            // btnNavLuat
            // 
            btnNavLuat.DefaultBack = Color.FromArgb(30, 41, 59);
            btnNavLuat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNavLuat.ForeColor = Color.White;
            btnNavLuat.Location = new Point(14, 186);
            btnNavLuat.Name = "btnNavLuat";
            btnNavLuat.Size = new Size(277, 40);
            btnNavLuat.TabIndex = 4;
            btnNavLuat.Text = "⚙  Quản lý luật (Admin)";
            btnNavLuat.TextAlign = ContentAlignment.MiddleLeft;
            btnNavLuat.Click += BtnNavLuat_Click;
            // 
            // btnNavThongKe
            // 
            btnNavThongKe.DefaultBack = Color.FromArgb(30, 41, 59);
            btnNavThongKe.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNavThongKe.ForeColor = Color.White;
            btnNavThongKe.Location = new Point(14, 236);
            btnNavThongKe.Name = "btnNavThongKe";
            btnNavThongKe.Size = new Size(277, 40);
            btnNavThongKe.TabIndex = 5;
            btnNavThongKe.Text = "📊  Thống kê & Biểu đồ";
            btnNavThongKe.TextAlign = ContentAlignment.MiddleLeft;
            btnNavThongKe.Click += BtnNavThongKe_Click;
            // 
            // btnDangXuat
            // 
            btnDangXuat.Dock = DockStyle.Bottom;
            btnDangXuat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDangXuat.Ghost = true;
            btnDangXuat.Location = new Point(14, 676);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(269, 38);
            btnDangXuat.TabIndex = 6;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.Type = AntdUI.TTypeMini.Error;
            btnDangXuat.Click += BtnDangXuat_Click;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(245, 247, 250);
            pnlContent.Controls.Add(tblBody);
            pnlContent.Controls.Add(cardTop);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(297, 48);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(16);
            pnlContent.Size = new Size(1043, 732);
            pnlContent.TabIndex = 2;
            // 
            // tblBody
            // 
            tblBody.BackColor = Color.FromArgb(245, 247, 250);
            tblBody.ColumnCount = 2;
            tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblBody.Controls.Add(cardLeft, 0, 0);
            tblBody.Controls.Add(cardRight, 1, 0);
            tblBody.Dock = DockStyle.Fill;
            tblBody.Location = new Point(16, 180);
            tblBody.Name = "tblBody";
            tblBody.Padding = new Padding(0, 12, 0, 0);
            tblBody.RowCount = 1;
            tblBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblBody.Size = new Size(1011, 536);
            tblBody.TabIndex = 1;
            // 
            // cardLeft
            // 
            cardLeft.Back = Color.White;
            cardLeft.BorderColor = Color.FromArgb(226, 232, 240);
            cardLeft.BorderWidth = 1F;
            cardLeft.Controls.Add(dgvKetQua);
            cardLeft.Controls.Add(pnlFilter);
            cardLeft.Dock = DockStyle.Fill;
            cardLeft.Location = new Point(0, 12);
            cardLeft.Margin = new Padding(0, 0, 8, 0);
            cardLeft.Name = "cardLeft";
            cardLeft.Padding = new Padding(14);
            cardLeft.Radius = 10;
            cardLeft.Shadow = 4;
            cardLeft.Size = new Size(598, 524);
            cardLeft.TabIndex = 0;
            // 
            // dgvKetQua
            // 
            dgvKetQua.BackgroundColor = Color.White;
            dgvKetQua.BorderStyle = BorderStyle.None;
            dgvKetQua.ColumnHeadersHeight = 34;
            dgvKetQua.Dock = DockStyle.Fill;
            dgvKetQua.Location = new Point(22, 62);
            dgvKetQua.Name = "dgvKetQua";
            dgvKetQua.RowHeadersVisible = false;
            dgvKetQua.RowHeadersWidth = 62;
            dgvKetQua.Size = new Size(554, 440);
            dgvKetQua.TabIndex = 1;
            dgvKetQua.CellFormatting += DgvKetQua_CellFormatting;
            dgvKetQua.SelectionChanged += DgvKetQua_SelectionChanged;
            // 
            // pnlFilter
            // 
            pnlFilter.BackColor = Color.White;
            pnlFilter.Controls.Add(lblFilter);
            pnlFilter.Controls.Add(selLocMucDo);
            pnlFilter.Controls.Add(pnlExport);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Location = new Point(22, 22);
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Size = new Size(554, 40);
            pnlFilter.TabIndex = 0;
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.BackColor = Color.White;
            lblFilter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFilter.Location = new Point(2, 12);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(121, 25);
            lblFilter.TabIndex = 0;
            lblFilter.Text = "Lọc mức độ:";
            // 
            // selLocMucDo
            // 
            selLocMucDo.Location = new Point(120, 6);
            selLocMucDo.Name = "selLocMucDo";
            selLocMucDo.Size = new Size(155, 34);
            selLocMucDo.TabIndex = 1;
            selLocMucDo.SelectedIndexChanged += SelLocMucDo_SelectedIndexChanged;
            // 
            // pnlExport
            // 
            pnlExport.BackColor = Color.White;
            pnlExport.Controls.Add(btnXuatHtml);
            pnlExport.Controls.Add(btnXuatJson);
            pnlExport.Dock = DockStyle.Right;
            pnlExport.Location = new Point(342, 0);
            pnlExport.Name = "pnlExport";
            pnlExport.Size = new Size(212, 40);
            pnlExport.TabIndex = 2;
            // 
            // btnXuatHtml
            // 
            btnXuatHtml.Location = new Point(0, 5);
            btnXuatHtml.Name = "btnXuatHtml";
            btnXuatHtml.Size = new Size(118, 34);
            btnXuatHtml.TabIndex = 0;
            btnXuatHtml.Text = "Xuất HTML";
            btnXuatHtml.Type = AntdUI.TTypeMini.Success;
            btnXuatHtml.Click += BtnXuatHtml_Click;
            // 
            // btnXuatJson
            // 
            btnXuatJson.Location = new Point(112, 5);
            btnXuatJson.Name = "btnXuatJson";
            btnXuatJson.Size = new Size(96, 34);
            btnXuatJson.TabIndex = 1;
            btnXuatJson.Text = "Xuất JSON";
            btnXuatJson.Click += BtnXuatJson_Click;
            // 
            // cardRight
            // 
            cardRight.Back = Color.White;
            cardRight.BorderColor = Color.FromArgb(226, 232, 240);
            cardRight.BorderWidth = 1F;
            cardRight.Controls.Add(tblDetail);
            cardRight.Dock = DockStyle.Fill;
            cardRight.Location = new Point(614, 12);
            cardRight.Margin = new Padding(8, 0, 0, 0);
            cardRight.Name = "cardRight";
            cardRight.Padding = new Padding(16);
            cardRight.Radius = 10;
            cardRight.Shadow = 4;
            cardRight.Size = new Size(397, 524);
            cardRight.TabIndex = 1;
            // 
            // tblDetail
            // 
            tblDetail.BackColor = Color.White;
            tblDetail.ColumnCount = 1;
            tblDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblDetail.Controls.Add(lblDetailHeader, 0, 0);
            tblDetail.Controls.Add(lblChiTietTieuDe, 0, 1);
            tblDetail.Controls.Add(lblEv, 0, 4);
            tblDetail.Controls.Add(txtBangChung, 0, 5);
            tblDetail.Controls.Add(lblRem, 0, 6);
            tblDetail.Controls.Add(txtHuongDan, 0, 7);
            tblDetail.Controls.Add(tblStatusBar, 0, 8);
            tblDetail.Controls.Add(txtViTri, 0, 3);
            tblDetail.Controls.Add(lblLoc, 0, 2);
            tblDetail.Dock = DockStyle.Fill;
            tblDetail.Location = new Point(24, 24);
            tblDetail.Name = "tblDetail";
            tblDetail.RowCount = 9;
            tblDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tblDetail.RowStyles.Add(new RowStyle());
            tblDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tblDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 74F));
            tblDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tblDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tblDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tblDetail.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tblDetail.Size = new Size(349, 476);
            tblDetail.TabIndex = 0;
            // 
            // lblDetailHeader
            // 
            lblDetailHeader.BackColor = Color.White;
            lblDetailHeader.Dock = DockStyle.Fill;
            lblDetailHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetailHeader.ForeColor = Color.FromArgb(100, 116, 139);
            lblDetailHeader.Location = new Point(3, 0);
            lblDetailHeader.Name = "lblDetailHeader";
            lblDetailHeader.Size = new Size(343, 24);
            lblDetailHeader.TabIndex = 0;
            lblDetailHeader.Text = "CHI TIẾT LỖ HỔNG & HƯỚNG DẪN KHẮC PHỤC";
            lblDetailHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblDetailHeader.UseMnemonic = false;
            // 
            // lblChiTietTieuDe
            // 
            lblChiTietTieuDe.AutoSize = true;
            lblChiTietTieuDe.BackColor = Color.White;
            lblChiTietTieuDe.Dock = DockStyle.Fill;
            lblChiTietTieuDe.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblChiTietTieuDe.ForeColor = Color.FromArgb(185, 28, 28);
            lblChiTietTieuDe.Location = new Point(0, 28);
            lblChiTietTieuDe.Margin = new Padding(0, 4, 0, 8);
            lblChiTietTieuDe.Name = "lblChiTietTieuDe";
            lblChiTietTieuDe.Size = new Size(349, 60);
            lblChiTietTieuDe.TabIndex = 1;
            lblChiTietTieuDe.Text = "Chọn một dòng ở bảng bên trái để xem chi tiết...";
            lblChiTietTieuDe.UseMnemonic = false;
            // 
            // lblEv
            // 
            lblEv.BackColor = Color.White;
            lblEv.Dock = DockStyle.Fill;
            lblEv.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEv.ForeColor = Color.FromArgb(15, 23, 42);
            lblEv.Location = new Point(3, 194);
            lblEv.Name = "lblEv";
            lblEv.Size = new Size(343, 24);
            lblEv.TabIndex = 4;
            lblEv.Text = "Bằng chứng (Evidence):";
            lblEv.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtBangChung
            // 
            txtBangChung.Dock = DockStyle.Fill;
            txtBangChung.Location = new Point(0, 218);
            txtBangChung.Margin = new Padding(0, 0, 0, 6);
            txtBangChung.Multiline = true;
            txtBangChung.Name = "txtBangChung";
            txtBangChung.ReadOnly = true;
            txtBangChung.Size = new Size(349, 66);
            txtBangChung.TabIndex = 5;
            // 
            // lblRem
            // 
            lblRem.BackColor = Color.White;
            lblRem.Dock = DockStyle.Fill;
            lblRem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRem.ForeColor = Color.FromArgb(15, 23, 42);
            lblRem.Location = new Point(3, 290);
            lblRem.Name = "lblRem";
            lblRem.Size = new Size(343, 24);
            lblRem.TabIndex = 6;
            lblRem.Text = "Hướng dẫn khắc phục (Tiếng Việt từ ScanRules):";
            lblRem.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtHuongDan
            // 
            txtHuongDan.Dock = DockStyle.Fill;
            txtHuongDan.Location = new Point(0, 314);
            txtHuongDan.Margin = new Padding(0, 0, 0, 10);
            txtHuongDan.Multiline = true;
            txtHuongDan.Name = "txtHuongDan";
            txtHuongDan.ReadOnly = true;
            txtHuongDan.Size = new Size(349, 102);
            txtHuongDan.TabIndex = 7;
            // 
            // tblStatusBar
            // 
            tblStatusBar.BackColor = Color.White;
            tblStatusBar.ColumnCount = 3;
            tblStatusBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
            tblStatusBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblStatusBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 94F));
            tblStatusBar.Controls.Add(lblSt, 0, 0);
            tblStatusBar.Controls.Add(selTrangThaiLoi, 1, 0);
            tblStatusBar.Controls.Add(btnLuuTrangThai, 2, 0);
            tblStatusBar.Dock = DockStyle.Fill;
            tblStatusBar.Location = new Point(0, 426);
            tblStatusBar.Margin = new Padding(0);
            tblStatusBar.Name = "tblStatusBar";
            tblStatusBar.RowCount = 1;
            tblStatusBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblStatusBar.Size = new Size(349, 50);
            tblStatusBar.TabIndex = 8;
            // 
            // lblSt
            // 
            lblSt.BackColor = Color.White;
            lblSt.Dock = DockStyle.Fill;
            lblSt.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSt.ForeColor = Color.FromArgb(15, 23, 42);
            lblSt.Location = new Point(3, 0);
            lblSt.Name = "lblSt";
            lblSt.Size = new Size(112, 50);
            lblSt.TabIndex = 0;
            lblSt.Text = "Trạng thái xử lý:";
            lblSt.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // selTrangThaiLoi
            // 
            selTrangThaiLoi.Dock = DockStyle.Fill;
            selTrangThaiLoi.Location = new Point(122, 6);
            selTrangThaiLoi.Margin = new Padding(4, 6, 8, 6);
            selTrangThaiLoi.Name = "selTrangThaiLoi";
            selTrangThaiLoi.Size = new Size(125, 38);
            selTrangThaiLoi.TabIndex = 1;
            // 
            // btnLuuTrangThai
            // 
            btnLuuTrangThai.Dock = DockStyle.Fill;
            btnLuuTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLuuTrangThai.Location = new Point(255, 6);
            btnLuuTrangThai.Margin = new Padding(0, 6, 0, 6);
            btnLuuTrangThai.Name = "btnLuuTrangThai";
            btnLuuTrangThai.Size = new Size(94, 38);
            btnLuuTrangThai.TabIndex = 2;
            btnLuuTrangThai.Text = "Lưu";
            btnLuuTrangThai.Type = AntdUI.TTypeMini.Success;
            btnLuuTrangThai.Click += BtnLuuTrangThai_Click;
            // 
            // txtViTri
            // 
            txtViTri.Dock = DockStyle.Fill;
            txtViTri.Location = new Point(0, 120);
            txtViTri.Margin = new Padding(0, 0, 0, 6);
            txtViTri.Multiline = true;
            txtViTri.Name = "txtViTri";
            txtViTri.ReadOnly = true;
            txtViTri.Size = new Size(349, 68);
            txtViTri.TabIndex = 3;
            txtViTri.TextChanged += txtViTri_TextChanged;
            // 
            // lblLoc
            // 
            lblLoc.BackColor = Color.White;
            lblLoc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblLoc.ForeColor = Color.FromArgb(15, 23, 42);
            lblLoc.Location = new Point(3, 96);
            lblLoc.Name = "lblLoc";
            lblLoc.Size = new Size(343, 24);
            lblLoc.TabIndex = 2;
            lblLoc.Text = "Vị trí phát hiện:";
            lblLoc.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cardTop
            // 
            cardTop.Back = Color.White;
            cardTop.BorderColor = Color.FromArgb(226, 232, 240);
            cardTop.BorderWidth = 1F;
            cardTop.Controls.Add(tblTop);
            cardTop.Dock = DockStyle.Top;
            cardTop.Location = new Point(16, 16);
            cardTop.Name = "cardTop";
            cardTop.Padding = new Padding(16, 12, 16, 12);
            cardTop.Radius = 10;
            cardTop.Shadow = 4;
            cardTop.Size = new Size(1011, 164);
            cardTop.TabIndex = 0;
            // 
            // tblTop
            // 
            tblTop.BackColor = Color.White;
            tblTop.ColumnCount = 1;
            tblTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblTop.Controls.Add(lblTarget, 0, 0);
            tblTop.Controls.Add(tblInputRow, 0, 1);
            tblTop.Controls.Add(chkXacNhan, 0, 2);
            tblTop.Controls.Add(tblProgRow, 0, 3);
            tblTop.Dock = DockStyle.Fill;
            tblTop.Location = new Point(24, 20);
            tblTop.Name = "tblTop";
            tblTop.RowCount = 4;
            tblTop.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tblTop.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tblTop.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblTop.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tblTop.Size = new Size(963, 124);
            tblTop.TabIndex = 0;
            // 
            // lblTarget
            // 
            lblTarget.BackColor = Color.White;
            lblTarget.Dock = DockStyle.Fill;
            lblTarget.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTarget.ForeColor = Color.FromArgb(15, 23, 42);
            lblTarget.Location = new Point(3, 0);
            lblTarget.Name = "lblTarget";
            lblTarget.Size = new Size(957, 24);
            lblTarget.TabIndex = 0;
            lblTarget.Text = "Mục tiêu kiểm tra (URL / Thư mục):";
            lblTarget.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tblInputRow
            // 
            tblInputRow.BackColor = Color.White;
            tblInputRow.ColumnCount = 5;
            tblInputRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblInputRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128F));
            tblInputRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
            tblInputRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 144F));
            tblInputRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
            tblInputRow.Controls.Add(txtMucTieu, 0, 0);
            tblInputRow.Controls.Add(btnChonThuMuc, 1, 0);
            tblInputRow.Controls.Add(selCheDo, 2, 0);
            tblInputRow.Controls.Add(btnQuet, 3, 0);
            tblInputRow.Controls.Add(btnDung, 4, 0);
            tblInputRow.Dock = DockStyle.Fill;
            tblInputRow.Location = new Point(0, 24);
            tblInputRow.Margin = new Padding(0);
            tblInputRow.Name = "tblInputRow";
            tblInputRow.RowCount = 1;
            tblInputRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblInputRow.Size = new Size(963, 44);
            tblInputRow.TabIndex = 1;
            // 
            // txtMucTieu
            // 
            txtMucTieu.Dock = DockStyle.Fill;
            txtMucTieu.Location = new Point(0, 3);
            txtMucTieu.Margin = new Padding(0, 3, 8, 3);
            txtMucTieu.Name = "txtMucTieu";
            txtMucTieu.PlaceholderText = "Nhập http://localhost:5050 hoặc chọn thư mục mã nguồn...";
            txtMucTieu.Size = new Size(481, 38);
            txtMucTieu.TabIndex = 0;
            // 
            // btnChonThuMuc
            // 
            btnChonThuMuc.Dock = DockStyle.Fill;
            btnChonThuMuc.Location = new Point(489, 3);
            btnChonThuMuc.Margin = new Padding(0, 3, 8, 3);
            btnChonThuMuc.Name = "btnChonThuMuc";
            btnChonThuMuc.Size = new Size(120, 38);
            btnChonThuMuc.TabIndex = 1;
            btnChonThuMuc.Text = "Chọn thư mục";
            btnChonThuMuc.Click += BtnChonThuMuc_Click;
            // 
            // selCheDo
            // 
            selCheDo.Dock = DockStyle.Fill;
            selCheDo.Location = new Point(617, 3);
            selCheDo.Margin = new Padding(0, 3, 8, 3);
            selCheDo.Name = "selCheDo";
            selCheDo.Size = new Size(110, 38);
            selCheDo.TabIndex = 2;
            // 
            // btnQuet
            // 
            btnQuet.Dock = DockStyle.Fill;
            btnQuet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnQuet.Location = new Point(735, 3);
            btnQuet.Margin = new Padding(0, 3, 8, 3);
            btnQuet.Name = "btnQuet";
            btnQuet.Size = new Size(136, 38);
            btnQuet.TabIndex = 3;
            btnQuet.Text = "Bắt đầu quét";
            btnQuet.Type = AntdUI.TTypeMini.Primary;
            btnQuet.Click += BtnQuet_Click;
            // 
            // btnDung
            // 
            btnDung.Dock = DockStyle.Fill;
            btnDung.Enabled = false;
            btnDung.Location = new Point(879, 3);
            btnDung.Margin = new Padding(0, 3, 0, 3);
            btnDung.Name = "btnDung";
            btnDung.Size = new Size(84, 38);
            btnDung.TabIndex = 4;
            btnDung.Text = "Dừng";
            btnDung.Type = AntdUI.TTypeMini.Error;
            btnDung.Click += BtnDung_Click;
            // 
            // chkXacNhan
            // 
            chkXacNhan.BackColor = Color.White;
            chkXacNhan.Dock = DockStyle.Fill;
            chkXacNhan.ForeColor = Color.FromArgb(185, 28, 28);
            chkXacNhan.Location = new Point(3, 71);
            chkXacNhan.Name = "chkXacNhan";
            chkXacNhan.Size = new Size(957, 24);
            chkXacNhan.TabIndex = 2;
            chkXacNhan.Text = "Tôi xác nhận có quyền sở hữu / được phép kiểm tra an toàn mục tiêu này (bắt buộc).";
            // 
            // tblProgRow
            // 
            tblProgRow.BackColor = Color.White;
            tblProgRow.ColumnCount = 2;
            tblProgRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            tblProgRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tblProgRow.Controls.Add(prgTienTrinh, 0, 0);
            tblProgRow.Controls.Add(lblTrangThai, 1, 0);
            tblProgRow.Dock = DockStyle.Fill;
            tblProgRow.Location = new Point(0, 98);
            tblProgRow.Margin = new Padding(0);
            tblProgRow.Name = "tblProgRow";
            tblProgRow.RowCount = 1;
            tblProgRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblProgRow.Size = new Size(963, 28);
            tblProgRow.TabIndex = 3;
            // 
            // prgTienTrinh
            // 
            prgTienTrinh.Dock = DockStyle.Fill;
            prgTienTrinh.Location = new Point(0, 6);
            prgTienTrinh.Margin = new Padding(0, 6, 12, 6);
            prgTienTrinh.Name = "prgTienTrinh";
            prgTienTrinh.Size = new Size(585, 16);
            prgTienTrinh.TabIndex = 0;
            // 
            // lblTrangThai
            // 
            lblTrangThai.BackColor = Color.White;
            lblTrangThai.Dock = DockStyle.Fill;
            lblTrangThai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTrangThai.ForeColor = Color.FromArgb(22, 119, 255);
            lblTrangThai.Location = new Point(600, 0);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(360, 28);
            lblTrangThai.TabIndex = 1;
            lblTrangThai.Text = "Sẵn sàng — Đang tải dữ liệu mẫu từ SecScanDB";
            lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1340, 780);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Controls.Add(pageHeader);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(1080, 660);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SecScan — Hệ thống Quét Lỗ Hổng Bảo Mật";
            Load += FormMain_Load;
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlContent.ResumeLayout(false);
            tblBody.ResumeLayout(false);
            cardLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).EndInit();
            pnlFilter.ResumeLayout(false);
            pnlFilter.PerformLayout();
            pnlExport.ResumeLayout(false);
            cardRight.ResumeLayout(false);
            tblDetail.ResumeLayout(false);
            tblDetail.PerformLayout();
            tblStatusBar.ResumeLayout(false);
            cardTop.ResumeLayout(false);
            tblTop.ResumeLayout(false);
            tblInputRow.ResumeLayout(false);
            tblProgRow.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.PageHeader pageHeader;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblMenuTitle;
        private AntdUI.Button btnNavQuet;
        private AntdUI.Button btnNavLichSu;
        private AntdUI.Button btnNavLuat;
        private AntdUI.Button btnNavThongKe;
        private AntdUI.Button btnDangXuat;
        private System.Windows.Forms.Panel pnlContent;
        private AntdUI.Panel cardTop;
        private System.Windows.Forms.TableLayoutPanel tblTop;
        private System.Windows.Forms.Label lblTarget;
        private System.Windows.Forms.TableLayoutPanel tblInputRow;
        private AntdUI.Input txtMucTieu;
        private AntdUI.Button btnChonThuMuc;
        private AntdUI.Select selCheDo;
        private AntdUI.Button btnQuet;
        private AntdUI.Button btnDung;
        private AntdUI.Checkbox chkXacNhan;
        private System.Windows.Forms.TableLayoutPanel tblProgRow;
        private AntdUI.Progress prgTienTrinh;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.TableLayoutPanel tblBody;
        private AntdUI.Panel cardLeft;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblFilter;
        private AntdUI.Select selLocMucDo;
        private System.Windows.Forms.Panel pnlExport;
        private AntdUI.Button btnXuatHtml;
        private AntdUI.Button btnXuatJson;
        private System.Windows.Forms.DataGridView dgvKetQua;
        private AntdUI.Panel cardRight;
        private System.Windows.Forms.TableLayoutPanel tblDetail;
        private System.Windows.Forms.Label lblDetailHeader;
        private System.Windows.Forms.Label lblChiTietTieuDe;
        private System.Windows.Forms.Label lblLoc;
        private AntdUI.Input txtViTri;
        private System.Windows.Forms.Label lblEv;
        private AntdUI.Input txtBangChung;
        private System.Windows.Forms.Label lblRem;
        private AntdUI.Input txtHuongDan;
        private System.Windows.Forms.TableLayoutPanel tblStatusBar;
        private System.Windows.Forms.Label lblSt;
        private AntdUI.Select selTrangThaiLoi;
        private AntdUI.Button btnLuuTrangThai;
    }
}
