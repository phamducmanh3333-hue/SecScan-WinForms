\# SecScan — Phần Mềm Quét Lỗ Hổng Bảo Mật (C# WinForms \& SQL Server)



Đồ án môn học \*\*Lập trình trên môi trường Windows\*\* — Trường Đại học Công nghệ TP.HCM (\*\*HUTECH\*\*).



\## 1. Thông tin Nhóm thực hiện

\* \*\*Lớp:\*\* `24DATA1` — \*\*Nhóm:\*\* `07`

\* \*\*Thành viên:\*\*

&#x20; 1. \*\*Phạm Đức Mạnh\*\* — `24807700027` \*(Nhóm trưởng)\*

&#x20; 2. \*\*Hà Tuấn Minh\*\* — `24807700028`

&#x20; 3. \*\*Lê Bá Tùng\*\* — `24807700050`

&#x20; 4. \*\*Trịnh Hoàng Minh Quân\*\* — `24807700041`



\## 2. Kiến trúc \& Công nghệ sử dụng

\* \*\*Kiến trúc 3 tầng:\*\* `ScannerApp` (WinForms UI) -> `ScannerCore` (Lõi xử lý \& ADO.NET) -> `SQL Server (SecScanDB)` \& `OSV.dev API`.

\* \*\*Giao diện hiện đại:\*\* C# WinForms (`.NET 10`) kết hợp thư viện mã nguồn mở \*\*`AntdUI`\*\* (hỗ trợ Visual Studio Designer `.Designer.cs`).

\* \*\*Cơ sở dữ liệu:\*\* SQL Server (`SecScanDB`) gồm \*\*05 bảng chuẩn hóa 3NF\*\*: `Users`, `Targets`, `ScanRules`, `ScanSessions`, `Findings`.

\* \*\*Bảo mật ứng dụng:\*\*

&#x20; \* Băm mật khẩu một chiều bằng \*\*`BCrypt.Net-Next`\*\* (Hash + Salt, WorkFactor = 11).

&#x20; \* Chống SQL Injection tuyệt đối bằng \*\*Stored Procedures\*\* (`sp\_DangNhap`, `sp\_DangKyTaiKhoan`, `sp\_TimKiemLichSuQuet`) và \*\*`SqlParameter`\*\*.

&#x20; \* Phân quyền theo vai trò (\*\*RBAC\*\*): `Admin` (toàn quyền, quản lý CRUD luật quét) và `User` (quét, xem lịch sử, thống kê).



\## 3. Cấu trúc thư mục Repository

\* `/Docs`: Tài liệu mô tả dự án, tài liệu Mô hình hóa yêu cầu (Use Case, ERD, Class Diagram, Activity Diagram) và ảnh Database Diagram.

\* `/Database`: Script `SecScanDB.sql` khởi tạo CSDL, 5 bảng, dữ liệu mẫu (10 luật quét + 2 phiên quét mẫu) và 3 Stored Procedures.

\* `/Src`: Solution Visual Studio (`SecScan.sln`) gồm `ScannerApp` (05 Form Active) và `ScannerCore`.



\## 4. Hướng dẫn cài đặt \& chạy thử

1\. \*\*Khởi tạo CSDL:\*\* Mở file `/Database/SecScanDB.sql` bằng \*\*SSMS\*\* và bấm \*\*Execute (`F5`)\*\*.

2\. \*\*Kiểm tra chuỗi kết nối:\*\* Mở file `/Src/ScannerCore/DbHelper.cs`, chỉnh `Server=localhost` (hoặc tên SQL Server trên máy bạn nếu dùng `SQLEXPRESS`).

3\. \*\*Chạy ứng dụng:\*\* Mở `/Src/SecScan.sln` bằng \*\*Visual Studio\*\*, chọn \*\*Build -> Rebuild Solution\*\* để tự động khôi phục các gói NuGet (`AntdUI`, `Microsoft.Data.SqlClient`, `BCrypt.Net-Next`), sau đó nhấn \*\*`F5`\*\*.

4\. \*\*Tài khoản demo có sẵn:\*\*

&#x20;  \* \*\*Quản trị viên (Admin):\*\* `admin` / `123456`

&#x20;  \* \*\*Người dùng thường (User):\*\* `user01` / `123456`



\## 5. Tiến độ thực hiện

\* \[x] \*\*Tuần 3:\*\* Hoàn thiện tài liệu mô hình hóa (Use Case, ERD, Class, Activity), khởi tạo CSDL `SecScanDB` + dữ liệu mẫu + Stored Procedures, xây dựng hoàn chỉnh 05 Form Active (`AntdUI`) kết nối SQL Server.

\* \[ ] \*\*Tuần 4+:\*\* Triển khai đầy đủ 10 bộ quét thực tế trong `ScannerCore` (`WebScanner`, `FileScanner`, `CveScanner` gọi API OSV.dev) và dựng môi trường kiểm thử cục bộ `DemoTarget`.



