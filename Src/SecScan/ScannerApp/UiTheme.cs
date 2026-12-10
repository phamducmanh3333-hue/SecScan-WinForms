using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace ScannerApp
{
    /// <summary>
    /// Gom toàn bộ bảng màu chuẩn Ant Design và hàm định dạng chung cho 05 Form.
    /// Giúp giữ giao diện đồng nhất và tách biệt phần trang trí khỏi logic nghiệp vụ.
    /// </summary>
    public static class UiTheme
    {
        public static readonly Color BgApp = Color.FromArgb(245, 247, 250); // Nền xám nhạt hiện đại
        public static readonly Color BgSidebar = Color.FromArgb(15, 23, 42);    // Thanh menu trái tối màu (Slate 900)
        public static readonly Color Primary = Color.FromArgb(22, 119, 255);  // Xanh Ant Design (#1677FF)
        public static readonly Color TextDark = Color.FromArgb(15, 23, 42);
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
        public static readonly Color BorderLight = Color.FromArgb(226, 232, 240);

        public static readonly Font FontBody = new("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font FontBold = new("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font FontTitle = new("Segoe UI", 13F, FontStyle.Bold);

        /// <summary>
        /// Định dạng DataGridView chuẩn phẳng hiện đại (Ant Design Table style)
        /// và bật DoubleBuffered để cuộn bảng mượt mà không bị nhấp nháy.
        /// </summary>
        public static void StyleGrid(DataGridView dgv)
        {
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Color.White;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(241, 245, 249);
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = Color.FromArgb(51, 65, 85),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Padding = new Padding(8, 0, 8, 0),
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };

            dgv.RowTemplate.Height = 36;
            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = TextDark,
                Font = FontBody,
                SelectionBackColor = Color.FromArgb(230, 244, 255),
                SelectionForeColor = Color.FromArgb(9, 88, 217),
                Padding = new Padding(8, 0, 8, 0)
            };

            // Bật DoubleBuffered bằng Reflection giúp cuộn bảng mượt như Web App
            typeof(DataGridView).InvokeMember(
                "DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null, dgv, new object[] { true });
        }

        /// <summary>
        /// Tạo thẻ Card bo góc đổ bóng nhẹ bằng AntdUI.Panel.
        /// </summary>
        public static AntdUI.Panel CreateCard(Padding padding)
        {
            return new AntdUI.Panel
            {
                Back = Color.White,
                Radius = 10,
                Shadow = 4,
                BorderWidth = 1f,
                BorderColor = BorderLight,
                Padding = padding
            };
        }
    }
}