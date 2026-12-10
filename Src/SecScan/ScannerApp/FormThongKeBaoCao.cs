using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ScannerCore;

namespace ScannerApp
{
    public partial class FormThongKeBaoCao : AntdUI.Window
    {
        private readonly Dictionary<string, int> _counts = new()
        {
            ["Nghiêm trọng"] = 0,
            ["Cao"] = 0,
            ["Trung bình"] = 0,
            ["Thấp"] = 0
        };

        public FormThongKeBaoCao()
        {
            InitializeComponent();
        }

        private void FormThongKeBaoCao_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;
            LoadStatistics();
        }

        private void PnlChart_Resize(object? sender, EventArgs e) => pnlChart.Invalidate();

        private void LoadStatistics()
        {
            try
            {
                lblKpiPhien.Text = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(*) FROM ScanSessions") ?? 0).ToString();
                lblKpiLoi.Text = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(*) FROM Findings") ?? 0).ToString();
                lblKpiFixed.Text = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(*) FROM Findings WHERE Status = N'Đã khắc phục'") ?? 0).ToString();

                DataTable dt = DbHelper.ExecuteQuery("SELECT Severity, COUNT(*) AS SoLuong FROM Findings GROUP BY Severity");
                foreach (DataRow r in dt.Rows)
                {
                    string key = r["Severity"].ToString() ?? "";
                    if (_counts.ContainsKey(key)) _counts[key] = Convert.ToInt32(r["SoLuong"]);
                }
                pnlChart.Invalidate();
            }
            catch (Exception ex)
            {
                AntdUI.Message.error(this, "Lỗi tải thống kê: " + ex.Message, Font);
            }
        }

        private void PnlChart_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int left = 64, right = pnlChart.Width - 40, top = 40, bottom = pnlChart.Height - 54;
            int chartH = Math.Max(100, bottom - top);
            int chartW = Math.Max(200, right - left);

            using var gridPen = new Pen(Color.FromArgb(241, 245, 249), 1f);
            for (int step = 0; step <= 4; step++)
            {
                int yLine = bottom - (chartH * step / 4);
                g.DrawLine(gridPen, left, yLine, right, yLine);
            }

            using var axisPen = new Pen(Color.FromArgb(203, 213, 225), 1.2f);
            g.DrawLine(axisPen, left, bottom, right, bottom);

            string[] labels = { "Nghiêm trọng", "Cao", "Trung bình", "Thấp" };
            Color[] colors =
            {
                Color.FromArgb(239, 68, 68),
                Color.FromArgb(249, 115, 22),
                Color.FromArgb(234, 179, 8),
                Color.FromArgb(22, 119, 255)
            };

            int maxVal = 1;
            foreach (var v in _counts.Values) if (v > maxVal) maxVal = v;

            int slotW = chartW / labels.Length;
            int barW = Math.Min(84, slotW / 2);

            using var valFont = new Font("Segoe UI", 11F, FontStyle.Bold);
            using var lblFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            using var textBrush = new SolidBrush(Color.FromArgb(15, 23, 42));
            using var mutedBrush = new SolidBrush(Color.FromArgb(100, 116, 139));
            using var sf = new StringFormat { Alignment = StringAlignment.Center };

            for (int i = 0; i < labels.Length; i++)
            {
                int val = _counts[labels[i]];
                int barH = Math.Max(6, (int)((double)val / maxVal * (chartH - 42)));
                int x = left + i * slotW + (slotW - barW) / 2;
                int y = bottom - barH;

                using var brush = new SolidBrush(colors[i]);
                g.FillRectangle(brush, x, y, barW, barH);
                g.DrawString(val.ToString(), valFont, textBrush, x + barW / 2f, y - 28, sf);
                g.DrawString(labels[i], lblFont, mutedBrush, x + barW / 2f, bottom + 12, sf);
            }
        }
    }
}