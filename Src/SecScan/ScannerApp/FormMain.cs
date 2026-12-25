using Microsoft.Data.SqlClient;
using ScannerCore;
using ScannerCore.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScannerApp
{
    public partial class FormMain : AntdUI.Window
    {
        public bool IsLogoutRequested { get; private set; }

        private DataTable _currentFindings = new();
        private int _selectedFindingId = -1;
        private CancellationTokenSource? _cts;

        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;

            pageHeader.SubText = $"Xin chào: {UserSession.FullName}  •  Quyền: {UserSession.Role}";
            UiTheme.StyleGrid(dgvKetQua);

            selCheDo.Items.Clear();
            selCheDo.Items.Add("Web");
            selCheDo.Items.Add("Folder");
            selCheDo.Items.Add("Full");
            selCheDo.SelectedIndex = 0;

            selLocMucDo.Items.Clear();
            selLocMucDo.Items.Add("Tất cả");
            selLocMucDo.Items.Add("Nghiêm trọng");
            selLocMucDo.Items.Add("Cao");
            selLocMucDo.Items.Add("Trung bình");
            selLocMucDo.Items.Add("Thấp");
            selLocMucDo.SelectedIndex = 0;

            selTrangThaiLoi.Items.Clear();
            selTrangThaiLoi.Items.Add("Mới");
            selTrangThaiLoi.Items.Add("Đang xử lý");
            selTrangThaiLoi.Items.Add("Đã khắc phục");
            selTrangThaiLoi.Items.Add("Bỏ qua");

            btnNavLuat.Visible = UserSession.IsAdmin;

            LoadDefaultTarget();
            LoadLatestFindings();
        }

        private void BtnNavQuet_Click(object? sender, EventArgs e) => LoadLatestFindings();

        private void BtnNavLichSu_Click(object? sender, EventArgs e)
        {
            using var f = new FormLichSuQuet();
            f.ShowDialog(this);
            LoadLatestFindings();
        }

        private void BtnNavLuat_Click(object? sender, EventArgs e)
        {
            using var f = new FormQuanLyLuatQuet();
            f.ShowDialog(this);
            LoadLatestFindings();
        }

        private void BtnNavThongKe_Click(object? sender, EventArgs e)
        {
            using var f = new FormThongKeBaoCao();
            f.ShowDialog(this);
        }

        private void BtnDangXuat_Click(object? sender, EventArgs e)
        {
            IsLogoutRequested = true;
            Close();
        }

        private void BtnChonThuMuc_Click(object? sender, EventArgs e)
        {
            using var dlg = new FolderBrowserDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                txtMucTieu.Text = dlg.SelectedPath;
                selCheDo.SelectedIndex = 1;
            }
        }

        private void BtnDung_Click(object? sender, EventArgs e) => _cts?.Cancel();

        private void SelLocMucDo_SelectedIndexChanged(object? sender, AntdUI.IntEventArgs e) => ApplySeverityFilter();

        private void LoadDefaultTarget()
        {
            try
            {
                object? path = DbHelper.ExecuteScalar("SELECT TOP 1 TargetPath FROM Targets ORDER BY TargetID");
                if (path != null) txtMucTieu.Text = path.ToString() ?? "";
            }
            catch { }
        }

        private void LoadLatestFindings()
        {
            try
            {
                string sql = @"
                    SELECT f.FindingID, r.RuleCode AS [Mã luật], f.Severity AS [Mức độ],
                           f.Title AS [Tiêu đề lỗ hổng], f.Status AS [Trạng thái],
                           f.Location, f.Evidence, r.RemediationGuide
                    FROM Findings f
                    INNER JOIN ScanRules r ON f.RuleID = r.RuleID
                    ORDER BY f.FindingID DESC";

                _currentFindings = DbHelper.ExecuteQuery(sql);
                ApplySeverityFilter();
                lblTrangThai.Text = $"Đã nạp {_currentFindings.Rows.Count} bản ghi từ SecScanDB";
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi tải dữ liệu: " + ex.Message;
            }
        }

        private void ApplySeverityFilter()
        {
            if (_currentFindings.Columns.Count == 0) return;
            string selected = selLocMucDo.SelectedValue?.ToString() ?? "Tất cả";
            DataView dv = _currentFindings.DefaultView;
            dv.RowFilter = selected == "Tất cả" ? "" : $"[Mức độ] = '{selected.Replace("'", "''")}'";
            dgvKetQua.DataSource = dv;

            foreach (string col in new[] { "FindingID", "Location", "Evidence", "RemediationGuide" })
            {
                if (dgvKetQua.Columns.Contains(col)) dgvKetQua.Columns[col].Visible = false;
            }

            if (dgvKetQua.Columns.Contains("Mã luật")) dgvKetQua.Columns["Mã luật"].FillWeight = 26;
            if (dgvKetQua.Columns.Contains("Mức độ")) dgvKetQua.Columns["Mức độ"].FillWeight = 16;
            if (dgvKetQua.Columns.Contains("Tiêu đề lỗ hổng")) dgvKetQua.Columns["Tiêu đề lỗ hổng"].FillWeight = 40;
            if (dgvKetQua.Columns.Contains("Trạng thái")) dgvKetQua.Columns["Trạng thái"].FillWeight = 18;
        }

        private void DgvKetQua_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvKetQua.CurrentRow?.Cells["FindingID"].Value == null) return;
            var r = dgvKetQua.CurrentRow;

            _selectedFindingId = Convert.ToInt32(r.Cells["FindingID"].Value);
            lblChiTietTieuDe.Text = r.Cells["Tiêu đề lỗ hổng"].Value?.ToString() ?? "";
            txtViTri.Text = r.Cells["Location"].Value?.ToString() ?? "";
            txtBangChung.Text = r.Cells["Evidence"].Value?.ToString() ?? "";
            txtHuongDan.Text = r.Cells["RemediationGuide"].Value?.ToString() ?? "";

            string status = r.Cells["Trạng thái"].Value?.ToString() ?? "Mới";
            for (int i = 0; i < selTrangThaiLoi.Items.Count; i++)
            {
                if (string.Equals(selTrangThaiLoi.Items[i]?.ToString(), status, StringComparison.OrdinalIgnoreCase))
                {
                    selTrangThaiLoi.SelectedIndex = i;
                    break;
                }
            }
        }

        private void DgvKetQua_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.CellStyle == null || e.ColumnIndex < 0) return;
            if (dgvKetQua.Columns[e.ColumnIndex].Name == "Mức độ" && e.Value != null)
            {
                string val = e.Value.ToString() ?? "";
                if (val == "Nghiêm trọng") { e.CellStyle.BackColor = Color.FromArgb(254, 226, 226); e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28); }
                else if (val == "Cao") { e.CellStyle.BackColor = Color.FromArgb(255, 237, 213); e.CellStyle.ForeColor = Color.FromArgb(194, 65, 12); }
                else if (val == "Trung bình") { e.CellStyle.BackColor = Color.FromArgb(254, 249, 195); e.CellStyle.ForeColor = Color.FromArgb(161, 98, 7); }
                else if (val == "Thấp") { e.CellStyle.BackColor = Color.FromArgb(219, 234, 254); e.CellStyle.ForeColor = Color.FromArgb(29, 78, 216); }
            }
        }

        private async void BtnQuet_Click(object? sender, EventArgs e)
        {
            string target = txtMucTieu.Text.Trim();
            if (string.IsNullOrWhiteSpace(target))
            {
                AntdUI.Message.warn(this, "Vui lòng nhập URL hoặc chọn thư mục dự án cần quét.", Font);
                return;
            }
            if (!chkXacNhan.Checked)
            {
                AntdUI.Message.error(this, "Bắt buộc tích xác nhận quyền sở hữu mục tiêu trước khi quét!", Font);
                return;
            }

            btnQuet.Loading = true;
            btnDung.Enabled = true;
            prgTienTrinh.Value = 0f;
            _cts = new CancellationTokenSource();

            var progress = new Progress<(int percent, string message)>(p =>
            {
                prgTienTrinh.Value = p.percent / 100f;
                lblTrangThai.Text = p.message;
            });

            try
            {
                string mode = selCheDo.SelectedValue?.ToString() ?? "Web";
                var engine = new ScanEngine();
                var result = await engine.RunScanAndSaveAsync(target, mode, UserSession.UserID, progress, _cts.Token);

                LoadLatestFindings();
                AntdUI.Message.success(this, $"Quét hoàn tất! Phiên #{result.SessionId} đã lưu {result.FindingsCount} phát hiện.", Font);
            }
            catch (OperationCanceledException)
            {
                lblTrangThai.Text = "Đã dừng tiến trình quét (trạng thái phiên: Đã dừng).";
                AntdUI.Message.warn(this, "Đã dừng quá trình quét theo yêu cầu.", Font);
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi khi quét: " + ex.Message;
                AntdUI.Message.error(this, ex.Message, Font);
            }
            finally
            {
                btnQuet.Loading = false;
                btnDung.Enabled = false;
                _cts?.Dispose();
                _cts = null;
            }
        }

        private void BtnXuatHtml_Click(object? sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog { Filter = "HTML Report (*.html)|*.html", FileName = "BaoCao_SecScan.html" };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            ReportGenerator.ExportHtml(UserSession.FullName, _currentFindings, dlg.FileName);
            AntdUI.Message.success(this, "Đã xuất báo cáo HTML an toàn (chống XSS)!", Font);
        }

        private void BtnXuatJson_Click(object? sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog { Filter = "JSON Report (*.json)|*.json", FileName = "BaoCao_SecScan.json" };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            ReportGenerator.ExportJson(_currentFindings, dlg.FileName);
            AntdUI.Message.success(this, "Đã xuất báo cáo JSON thành công!", Font);
        }

        private void BtnLuuTrangThai_Click(object? sender, EventArgs e)
        {
            if (_selectedFindingId <= 0) return;
            string newStatus = selTrangThaiLoi.SelectedValue?.ToString() ?? "Mới";

            try
            {
                DbHelper.ExecuteNonQuery(
                    "UPDATE Findings SET Status = @status WHERE FindingID = @id",
                    new[] { new SqlParameter("@status", newStatus), new SqlParameter("@id", _selectedFindingId) });

                LoadLatestFindings();
                AntdUI.Message.success(this, "Đã lưu trạng thái xử lý vào SQL Server!", Font);
            }
            catch (Exception ex)
            {
                AntdUI.Message.error(this, "Lỗi cập nhật: " + ex.Message, Font);
            }
        }

     

       

        private void txtViTri_TextChanged(object sender, EventArgs e)
        {

        }
    }
}