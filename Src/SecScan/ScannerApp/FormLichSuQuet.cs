using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ScannerCore;

namespace ScannerApp
{
    public partial class FormLichSuQuet : AntdUI.Window
    {
        public FormLichSuQuet()
        {
            InitializeComponent();
        }

        private void FormLichSuQuet_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;
            UiTheme.StyleGrid(dgvPhien);
            UiTheme.StyleGrid(dgvChiTiet);
            LoadSessions("");
        }

        private void BtnTim_Click(object? sender, EventArgs e) => LoadSessions(txtTimKiem.Text.Trim());

        private void BtnLamMoi_Click(object? sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            LoadSessions("");
        }

        private void LoadSessions(string tuKhoa)
        {
            try
            {
                DataTable dt = DbHelper.ExecuteQuery(
                    "sp_TimKiemLichSuQuet",
                    new[] { new SqlParameter("@TuKhoa", tuKhoa) },
                    CommandType.StoredProcedure);
                dgvPhien.DataSource = dt;
            }
            catch (Exception ex)
            {
                AntdUI.Message.error(this, "Lỗi tải lịch sử: " + ex.Message, Font);
            }
        }

        private void DgvPhien_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvPhien.CurrentRow?.Cells["SessionID"].Value == null) return;
            int sid = Convert.ToInt32(dgvPhien.CurrentRow.Cells["SessionID"].Value);

            try
            {
                dgvChiTiet.DataSource = DbHelper.ExecuteQuery(
                    "SELECT FindingID, Severity AS [Mức độ], Title AS [Tiêu đề], Location AS [Vị trí], Status AS [Trạng thái] FROM Findings WHERE SessionID = @sid",
                    new[] { new SqlParameter("@sid", sid) });
            }
            catch { }
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (dgvPhien.CurrentRow?.Cells["SessionID"].Value == null) return;
            int sid = Convert.ToInt32(dgvPhien.CurrentRow.Cells["SessionID"].Value);

            if (MessageBox.Show($"Xóa phiên quét #{sid}? (Các lỗi thuộc phiên này cũng tự xóa theo ON DELETE CASCADE)",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM ScanSessions WHERE SessionID = @sid", new[] { new SqlParameter("@sid", sid) });
                LoadSessions(txtTimKiem.Text.Trim());
                dgvChiTiet.DataSource = null;
                AntdUI.Message.success(this, $"Đã xóa phiên quét #{sid}!", Font);
            }
            catch (Exception ex)
            {
                AntdUI.Message.error(this, "Lỗi xóa: " + ex.Message, Font);
            }
        }
    }
}
