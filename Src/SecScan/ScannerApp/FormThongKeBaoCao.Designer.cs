namespace ScannerApp
{
    partial class FormThongKeBaoCao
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
            tblKpi = new System.Windows.Forms.TableLayoutPanel();
            cardKpi1 = new AntdUI.Panel();
            lblTitlePhien = new System.Windows.Forms.Label();
            lblKpiPhien = new System.Windows.Forms.Label();
            cardKpi2 = new AntdUI.Panel();
            lblTitleLoi = new System.Windows.Forms.Label();
            lblKpiLoi = new System.Windows.Forms.Label();
            cardKpi3 = new AntdUI.Panel();
            lblTitleFixed = new System.Windows.Forms.Label();
            lblKpiFixed = new System.Windows.Forms.Label();
            pnlSpacer = new System.Windows.Forms.Panel();
            cardChart = new AntdUI.Panel();
            lblChartTitle = new System.Windows.Forms.Label();
            pnlChart = new System.Windows.Forms.Panel();

            pnlWrap.SuspendLayout();
            tblKpi.SuspendLayout();
            cardKpi1.SuspendLayout();
            cardKpi2.SuspendLayout();
            cardKpi3.SuspendLayout();
            cardChart.SuspendLayout();
            SuspendLayout();

            // pageHeader
            pageHeader.BackColor = System.Drawing.Color.White;
            pageHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pageHeader.Height = 46;
            pageHeader.Location = new System.Drawing.Point(0, 0);
            pageHeader.Name = "pageHeader";
            pageHeader.ShowButton = true;
            pageHeader.ShowIcon = false;
            pageHeader.Size = new System.Drawing.Size(880, 46);
            pageHeader.SubText = "Tổng hợp trực tiếp từ SecScanDB (SQL Server)";
            pageHeader.TabIndex = 0;
            pageHeader.Text = "Thống kê & Biểu đồ Lỗ hổng";

            // pnlWrap
            pnlWrap.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            pnlWrap.Controls.Add(cardChart);
            pnlWrap.Controls.Add(pnlSpacer);
            pnlWrap.Controls.Add(tblKpi);
            pnlWrap.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlWrap.Location = new System.Drawing.Point(0, 46);
            pnlWrap.Name = "pnlWrap";
            pnlWrap.Padding = new System.Windows.Forms.Padding(16);
            pnlWrap.Size = new System.Drawing.Size(880, 534);
            pnlWrap.TabIndex = 1;

            // tblKpi
            tblKpi.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            tblKpi.ColumnCount = 3;
            tblKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            tblKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            tblKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            tblKpi.Controls.Add(cardKpi1, 0, 0);
            tblKpi.Controls.Add(cardKpi2, 1, 0);
            tblKpi.Controls.Add(cardKpi3, 2, 0);
            tblKpi.Dock = System.Windows.Forms.DockStyle.Top;
            tblKpi.Location = new System.Drawing.Point(16, 16);
            tblKpi.Name = "tblKpi";
            tblKpi.RowCount = 1;
            tblKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tblKpi.Size = new System.Drawing.Size(848, 108);
            tblKpi.TabIndex = 0;

            // cardKpi1
            cardKpi1.Back = System.Drawing.Color.White;
            cardKpi1.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            cardKpi1.BorderWidth = 1F;
            cardKpi1.Controls.Add(lblTitlePhien);
            cardKpi1.Controls.Add(lblKpiPhien);
            cardKpi1.Dock = System.Windows.Forms.DockStyle.Fill;
            cardKpi1.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            cardKpi1.Name = "cardKpi1";
            cardKpi1.Padding = new System.Windows.Forms.Padding(14);
            cardKpi1.Radius = 10;
            cardKpi1.Shadow = 4;

            // lblTitlePhien
            lblTitlePhien.AutoSize = true;
            lblTitlePhien.BackColor = System.Drawing.Color.White;
            lblTitlePhien.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            lblTitlePhien.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblTitlePhien.Location = new System.Drawing.Point(18, 16);
            lblTitlePhien.Name = "lblTitlePhien";
            lblTitlePhien.Text = "TỔNG PHIÊN QUÉT";

            // lblKpiPhien
            lblKpiPhien.AutoSize = true;
            lblKpiPhien.BackColor = System.Drawing.Color.White;
            lblKpiPhien.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            lblKpiPhien.ForeColor = System.Drawing.Color.FromArgb(22, 119, 255);
            lblKpiPhien.Location = new System.Drawing.Point(16, 40);
            lblKpiPhien.Name = "lblKpiPhien";
            lblKpiPhien.Text = "0";

            // cardKpi2
            cardKpi2.Back = System.Drawing.Color.White;
            cardKpi2.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            cardKpi2.BorderWidth = 1F;
            cardKpi2.Controls.Add(lblTitleLoi);
            cardKpi2.Controls.Add(lblKpiLoi);
            cardKpi2.Dock = System.Windows.Forms.DockStyle.Fill;
            cardKpi2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            cardKpi2.Name = "cardKpi2";
            cardKpi2.Padding = new System.Windows.Forms.Padding(14);
            cardKpi2.Radius = 10;
            cardKpi2.Shadow = 4;

            // lblTitleLoi
            lblTitleLoi.AutoSize = true;
            lblTitleLoi.BackColor = System.Drawing.Color.White;
            lblTitleLoi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            lblTitleLoi.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblTitleLoi.Location = new System.Drawing.Point(18, 16);
            lblTitleLoi.Name = "lblTitleLoi";
            lblTitleLoi.Text = "TỔNG LỖ HỔNG PHÁT HIỆN";

            // lblKpiLoi
            lblKpiLoi.AutoSize = true;
            lblKpiLoi.BackColor = System.Drawing.Color.White;
            lblKpiLoi.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            lblKpiLoi.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            lblKpiLoi.Location = new System.Drawing.Point(16, 40);
            lblKpiLoi.Name = "lblKpiLoi";
            lblKpiLoi.Text = "0";

            // cardKpi3
            cardKpi3.Back = System.Drawing.Color.White;
            cardKpi3.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            cardKpi3.BorderWidth = 1F;
            cardKpi3.Controls.Add(lblTitleFixed);
            cardKpi3.Controls.Add(lblKpiFixed);
            cardKpi3.Dock = System.Windows.Forms.DockStyle.Fill;
            cardKpi3.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            cardKpi3.Name = "cardKpi3";
            cardKpi3.Padding = new System.Windows.Forms.Padding(14);
            cardKpi3.Radius = 10;
            cardKpi3.Shadow = 4;

            // lblTitleFixed
            lblTitleFixed.AutoSize = true;
            lblTitleFixed.BackColor = System.Drawing.Color.White;
            lblTitleFixed.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            lblTitleFixed.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblTitleFixed.Location = new System.Drawing.Point(18, 16);
            lblTitleFixed.Name = "lblTitleFixed";
            lblTitleFixed.Text = "ĐÃ KHẮC PHỤC";

            // lblKpiFixed
            lblKpiFixed.AutoSize = true;
            lblKpiFixed.BackColor = System.Drawing.Color.White;
            lblKpiFixed.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            lblKpiFixed.ForeColor = System.Drawing.Color.FromArgb(5, 150, 105);
            lblKpiFixed.Location = new System.Drawing.Point(16, 40);
            lblKpiFixed.Name = "lblKpiFixed";
            lblKpiFixed.Text = "0";

            // pnlSpacer
            pnlSpacer.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            pnlSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            pnlSpacer.Height = 14;
            pnlSpacer.Name = "pnlSpacer";

            // cardChart
            cardChart.Back = System.Drawing.Color.White;
            cardChart.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            cardChart.BorderWidth = 1F;
            cardChart.Controls.Add(pnlChart);
            cardChart.Controls.Add(lblChartTitle);
            cardChart.Dock = System.Windows.Forms.DockStyle.Fill;
            cardChart.Name = "cardChart";
            cardChart.Padding = new System.Windows.Forms.Padding(18);
            cardChart.Radius = 10;
            cardChart.Shadow = 4;

            // lblChartTitle
            lblChartTitle.BackColor = System.Drawing.Color.White;
            lblChartTitle.Dock = System.Windows.Forms.DockStyle.Top;
            lblChartTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblChartTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblChartTitle.Height = 36;
            lblChartTitle.Name = "lblChartTitle";
            lblChartTitle.Text = "Phân bố lỗ hổng theo 4 mức độ nghiêm trọng";
            lblChartTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // pnlChart
            pnlChart.BackColor = System.Drawing.Color.White;
            pnlChart.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlChart.Name = "pnlChart";
            pnlChart.Paint += PnlChart_Paint;
            pnlChart.Resize += PnlChart_Resize;

            // FormThongKeBaoCao
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            ClientSize = new System.Drawing.Size(880, 580);
            Controls.Add(pnlWrap);
            Controls.Add(pageHeader);
            Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            Name = "FormThongKeBaoCao";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "SecScan — Thống kê & Biểu đồ";
            Load += FormThongKeBaoCao_Load;

            pnlWrap.ResumeLayout(false);
            tblKpi.ResumeLayout(false);
            cardKpi1.ResumeLayout(false);
            cardKpi1.PerformLayout();
            cardKpi2.ResumeLayout(false);
            cardKpi2.PerformLayout();
            cardKpi3.ResumeLayout(false);
            cardKpi3.PerformLayout();
            cardChart.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.PageHeader pageHeader;
        private System.Windows.Forms.Panel pnlWrap;
        private System.Windows.Forms.TableLayoutPanel tblKpi;
        private AntdUI.Panel cardKpi1;
        private System.Windows.Forms.Label lblTitlePhien;
        private System.Windows.Forms.Label lblKpiPhien;
        private AntdUI.Panel cardKpi2;
        private System.Windows.Forms.Label lblTitleLoi;
        private System.Windows.Forms.Label lblKpiLoi;
        private AntdUI.Panel cardKpi3;
        private System.Windows.Forms.Label lblTitleFixed;
        private System.Windows.Forms.Label lblKpiFixed;
        private System.Windows.Forms.Panel pnlSpacer;
        private AntdUI.Panel cardChart;
        private System.Windows.Forms.Label lblChartTitle;
        private System.Windows.Forms.Panel pnlChart;
    }
}
