using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ScannerCore;

namespace ScannerApp
{
    public partial class FormQuanLyLuatQuet : AntdUI.Window
    {
        private int _selectedRuleId = -1;

        public FormQuanLyLuatQuet()
        {
            InitializeComponent();
        }

        private void FormQuanLyLuatQuet_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;

            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("Chức năng này chỉ dành cho Quản trị viên (Admin)!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            UiTheme.StyleGrid(dgvLuat);

            selCategory.Items.Clear();
            selCategory.Items.Add("Web");
            selCategory.Items.Add("SourceCode");
            selCategory.Items.Add("CVE");
            selCategory.SelectedIndex = 0;

            selSeverity.Items.Clear();
            selSeverity.Items.Add("Nghiêm trọng");
            selSeverity.Items.Add("Cao");
            selSeverity.Items.Add("Trung bình");
            selSeverity.Items.Add("Thấp");
            selSeverity.SelectedIndex = 1;

            LoadRules();
        }

        private void LoadRules()
        {
            dgvLuat.DataSource = DbHelper.ExecuteQuery(
                "SELECT RuleID, RuleCode AS [Mã luật], Category AS [Nhóm], Title AS [Tiêu đề], DefaultSeverity AS [Mức độ], IsActive AS [Bật], Description, RemediationGuide FROM ScanRules ORDER BY RuleID");
            if (dgvLuat.Columns.Contains("Description")) dgvLuat.Columns["Description"].Visible = false;
            if (dgvLuat.Columns.Contains("RemediationGuide")) dgvLuat.Columns["RemediationGuide"].Visible = false;
        }

        private void DgvLuat_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvLuat.CurrentRow?.Cells["RuleID"].Value == null) return;
            var r = dgvLuat.CurrentRow;
            _selectedRuleId = Convert.ToInt32(r.Cells["RuleID"].Value);
            txtRuleCode.Text = r.Cells["Mã luật"].Value?.ToString() ?? "";
            txtTitle.Text = r.Cells["Tiêu đề"].Value?.ToString() ?? "";
            chkIsActive.Checked = Convert.ToBoolean(r.Cells["Bật"].Value);
            txtDesc.Text = r.Cells["Description"].Value?.ToString() ?? "";
            txtGuide.Text = r.Cells["RemediationGuide"].Value?.ToString() ?? "";

            SelectByText(selCategory, r.Cells["Nhóm"].Value?.ToString() ?? "Web");
            SelectByText(selSeverity, r.Cells["Mức độ"].Value?.ToString() ?? "Cao");
        }

        private static void SelectByText(AntdUI.Select sel, string text)
        {
            for (int i = 0; i < sel.Items.Count; i++)
            {
                if (string.Equals(sel.Items[i]?.ToString(), text, StringComparison.OrdinalIgnoreCase))
                {
                    sel.SelectedIndex = i;
                    return;
                }
            }
        }

        private void BtnLamMoi_Click(object? sender, EventArgs e) => ClearInputs();

        private void ClearInputs()
        {
            _selectedRuleId = -1;
            txtRuleCode.Text = "";
            txtTitle.Text = "";
            txtDesc.Text = "";
            txtGuide.Text = "";
            chkIsActive.Checked = true;
        }

        private void BtnThem_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRuleCode.Text) || string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                AntdUI.Message.warn(this, "Vui lòng nhập Mã luật và Tiêu đề.", Font);
                return;
            }
            try
            {
                DbHelper.ExecuteNonQuery(
                    @"INSERT INTO ScanRules (RuleCode, Category, Title, DefaultSeverity, Description, RemediationGuide, IsActive)
                      VALUES (@code, @cat, @title, @sev, @desc, @rem, @act)",
                    new[]
                    {
                        new SqlParameter("@code", txtRuleCode.Text.Trim()),
                        new SqlParameter("@cat", selCategory.SelectedValue?.ToString() ?? "Web"),
                        new SqlParameter("@title", txtTitle.Text.Trim()),
                        new SqlParameter("@sev", selSeverity.SelectedValue?.ToString() ?? "Trung bình"),
                        new SqlParameter("@desc", txtDesc.Text.Trim()),
                        new SqlParameter("@rem", txtGuide.Text.Trim()),
                        new SqlParameter("@act", chkIsActive.Checked)
                    });
                LoadRules();
                ClearInputs();
                AntdUI.Message.success(this, "Đã thêm luật quét mới!", Font);
            }
            catch (Exception ex)
            {
                AntdUI.Message.error(this, "Lỗi thêm luật: " + ex.Message, Font);
            }
        }

        private void BtnSua_Click(object? sender, EventArgs e)
        {
            if (_selectedRuleId <= 0) return;
            try
            {
                DbHelper.ExecuteNonQuery(
                    @"UPDATE ScanRules SET RuleCode=@code, Category=@cat, Title=@title,
                      DefaultSeverity=@sev, Description=@desc, RemediationGuide=@rem, IsActive=@act
                      WHERE RuleID=@id",
                    new[]
                    {
                        new SqlParameter("@code", txtRuleCode.Text.Trim()),
                        new SqlParameter("@cat", selCategory.SelectedValue?.ToString() ?? "Web"),
                        new SqlParameter("@title", txtTitle.Text.Trim()),
                        new SqlParameter("@sev", selSeverity.SelectedValue?.ToString() ?? "Trung bình"),
                        new SqlParameter("@desc", txtDesc.Text.Trim()),
                        new SqlParameter("@rem", txtGuide.Text.Trim()),
                        new SqlParameter("@act", chkIsActive.Checked),
                        new SqlParameter("@id", _selectedRuleId)
                    });
                LoadRules();
                AntdUI.Message.success(this, "Đã cập nhật luật quét!", Font);
            }
            catch (Exception ex)
            {
                AntdUI.Message.error(this, "Lỗi cập nhật: " + ex.Message, Font);
            }
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (_selectedRuleId <= 0) return;
            if (MessageBox.Show("Bạn chắc chắn muốn xóa luật này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM ScanRules WHERE RuleID=@id", new[] { new SqlParameter("@id", _selectedRuleId) });
                LoadRules();
                ClearInputs();
                AntdUI.Message.success(this, "Đã xóa luật quét!", Font);
            }
            catch
            {
                AntdUI.Message.warn(this, "Luật đang có dữ liệu tham chiếu ở Findings — hãy bỏ tích IsActive để tắt luật.", Font);
            }
        }
    }
}