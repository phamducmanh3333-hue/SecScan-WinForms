-- ============================================================================
-- DỰ ÁN: PHẦN MỀM QUÉT LỖ HỔNG BẢO MẬT (SECSCAN)
-- MÔN HỌC: Lập trình trên môi trường Windows — Lớp 24DATA1 — Nhóm 07
-- ============================================================================

USE master;
GO

-- Kiểm tra nếu CSDL SecScanDB đã tồn tại thì ngắt kết nối cũ và tạo lại sạch
IF DB_ID(N'SecScanDB') IS NOT NULL
BEGIN
    ALTER DATABASE SecScanDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE SecScanDB;
END
GO

CREATE DATABASE SecScanDB;
GO

USE SecScanDB;
GO

-- ============================================================================
-- PHẦN 1: TẠO CẤU TRÚC 05 BẢNG DỮ LIỆU 
-- ============================================================================

-- 1. Bảng Users: Lưu tài khoản đăng nhập và phân quyền (Admin / User)
CREATE TABLE Users (
    UserID       INT IDENTITY(1,1) PRIMARY KEY,
    Username     VARCHAR(50)   NOT NULL UNIQUE,
    PasswordHash VARCHAR(255)  NOT NULL, -- Lưu chuỗi băm BCrypt (60 ký tự)
    FullName     NVARCHAR(100) NOT NULL,
    Role         VARCHAR(20)   NOT NULL CONSTRAINT DF_Users_Role DEFAULT 'User',
    CreatedAt    DATETIME      NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT GETDATE(),
    CONSTRAINT CK_Users_Role CHECK (Role IN ('Admin', 'User'))
);
GO

-- 2. Bảng Targets: Lưu danh sách mục tiêu quét (Website URL / Thư mục dự án)
CREATE TABLE Targets (
    TargetID       INT IDENTITY(1,1) PRIMARY KEY,
    UserID         INT           NOT NULL,
    TargetName     NVARCHAR(150) NOT NULL,
    TargetType     VARCHAR(20)   NOT NULL,
    TargetPath     NVARCHAR(500) NOT NULL,
    OwnerConfirmed BIT           NOT NULL CONSTRAINT DF_Targets_OwnerConfirmed DEFAULT 0,
    CreatedAt      DATETIME      NOT NULL CONSTRAINT DF_Targets_CreatedAt DEFAULT GETDATE(),
    CONSTRAINT FK_Targets_Users FOREIGN KEY (UserID) REFERENCES Users(UserID),
    CONSTRAINT CK_Targets_Type CHECK (TargetType IN ('WebURL', 'LocalFolder'))
);
GO

-- 3. Bảng ScanRules: Danh mục 10+ luật quét & hướng dẫn khắc phục tiếng Việt (CRUD)
CREATE TABLE ScanRules (
    RuleID           INT IDENTITY(1,1) PRIMARY KEY,
    RuleCode         VARCHAR(50)   NOT NULL UNIQUE,
    Category         VARCHAR(30)   NOT NULL,
    Title            NVARCHAR(200) NOT NULL,
    DefaultSeverity  NVARCHAR(20)  NOT NULL,
    Description      NVARCHAR(MAX) NOT NULL,
    RemediationGuide NVARCHAR(MAX) NOT NULL,
    IsActive         BIT           NOT NULL CONSTRAINT DF_ScanRules_IsActive DEFAULT 1,
    CONSTRAINT CK_ScanRules_Category CHECK (Category IN ('Web', 'SourceCode', 'CVE')),
    CONSTRAINT CK_ScanRules_Severity CHECK (DefaultSeverity IN (N'Nghiêm trọng', N'Cao', N'Trung bình', N'Thấp'))
);
GO

-- 4. Bảng ScanSessions: Lưu lịch sử các phiên quét đã thực hiện
CREATE TABLE ScanSessions (
    SessionID     INT IDENTITY(1,1) PRIMARY KEY,
    TargetID      INT          NOT NULL,
    UserID        INT          NOT NULL,
    ScanMode      VARCHAR(30)  NOT NULL,
    StartTime     DATETIME     NOT NULL CONSTRAINT DF_ScanSessions_StartTime DEFAULT GETDATE(),
    EndTime       DATETIME     NULL,
    TotalFindings INT          NOT NULL CONSTRAINT DF_ScanSessions_Total DEFAULT 0,
    Status        NVARCHAR(30) NOT NULL CONSTRAINT DF_ScanSessions_Status DEFAULT N'Hoàn tất',
    CONSTRAINT FK_ScanSessions_Targets FOREIGN KEY (TargetID) REFERENCES Targets(TargetID),
    CONSTRAINT FK_ScanSessions_Users   FOREIGN KEY (UserID)   REFERENCES Users(UserID),
    CONSTRAINT CK_ScanSessions_Mode    CHECK (ScanMode IN ('Web', 'Folder', 'Full')),
    CONSTRAINT CK_ScanSessions_Status  CHECK (Status IN (N'Đang quét', N'Hoàn tất', N'Đã dừng', N'Lỗi'))
);
GO

-- 5. Bảng Findings: Chi tiết lỗ hổng phát hiện & trạng thái khắc phục
--    Áp dụng ON DELETE CASCADE từ ScanSessions (xóa phiên quét -> xóa luôn chi tiết lỗi)
CREATE TABLE Findings (
    FindingID INT IDENTITY(1,1) PRIMARY KEY,
    SessionID INT           NOT NULL,
    RuleID    INT           NOT NULL,
    Severity  NVARCHAR(20)  NOT NULL,
    Title     NVARCHAR(200) NOT NULL,
    Location  NVARCHAR(500) NOT NULL,
    Evidence  NVARCHAR(MAX) NULL,
    Status    NVARCHAR(30)  NOT NULL CONSTRAINT DF_Findings_Status DEFAULT N'Mới',
    CONSTRAINT FK_Findings_Sessions FOREIGN KEY (SessionID) REFERENCES ScanSessions(SessionID) ON DELETE CASCADE,
    CONSTRAINT FK_Findings_Rules    FOREIGN KEY (RuleID)    REFERENCES ScanRules(RuleID),
    CONSTRAINT CK_Findings_Severity CHECK (Severity IN (N'Nghiêm trọng', N'Cao', N'Trung bình', N'Thấp')),
    CONSTRAINT CK_Findings_Status   CHECK (Status IN (N'Mới', N'Đang xử lý', N'Đã khắc phục', N'Bỏ qua'))
);
GO

-- ============================================================================
-- PHẦN 2: NHẬP DỮ LIỆU MẪU (SEED DATA) 
-- ============================================================================

-- 2.1. Dữ liệu mẫu bảng Users
-- Lưu ý: Cả 2 tài khoản mẫu dưới đây đều dùng mật khẩu gốc là "123456"
--        đã được băm bằng BCrypt (WorkFactor = 11) với 2 Salt ngẫu nhiên khác nhau.
INSERT INTO Users (Username, PasswordHash, FullName, Role)
VALUES
    ('admin',  '$2a$11$e0MYzXyjpJS7Pd0RVvHwHe.f2m1T9y1O6vL1p8mK3tZ2zG6N7hX2W', N'Phạm Đức Mạnh (Quản trị)', 'Admin'),
    ('user01', '$2a$11$8Ltv4s/jZyrPCyhNyEhaxu03HhINoMmyF5unDN31eK9qP2rT7wV4C', N'Hà Tuấn Minh (Nhân viên)',  'User');
GO

-- 2.2. Dữ liệu mẫu bảng Targets (Môi trường mẫu cục bộ DemoTarget an toàn, hợp pháp)
INSERT INTO Targets (UserID, TargetName, TargetType, TargetPath, OwnerConfirmed)
VALUES
    (1, N'DemoTarget — Localhost Web Mẫu',   'WebURL',      N'http://localhost:5050',                 1),
    (1, N'DemoTarget — Dự án WinForms Mẫu',  'LocalFolder', N'C:\DemoTarget\SampleVulnerableProject', 1);
GO

-- 2.3. Dữ liệu mẫu bảng ScanRules 
INSERT INTO ScanRules (RuleCode, Category, Title, DefaultSeverity, Description, RemediationGuide, IsActive)
VALUES
    (
        'WEB_HEADERS', 'Web',
        N'Thiếu HTTP Security Headers quan trọng',
        N'Trung bình',
        N'Phản hồi HTTP từ website thiếu một hoặc nhiều tiêu đề bảo mật như Content-Security-Policy (CSP), X-Frame-Options, Strict-Transport-Security (HSTS) hoặc X-Content-Type-Options, làm tăng nguy cơ tấn công XSS và Clickjacking.',
        N'Bổ sung các HTTP Header bảo mật vào cấu hình máy chủ web (IIS web.config, Nginx hoặc Middleware ASP.NET Core): thêm X-Frame-Options: DENY, X-Content-Type-Options: nosniff và chính sách Content-Security-Policy phù hợp.',
        1
    ),
    (
        'WEB_HTTPS', 'Web',
        N'Website chạy HTTP không mã hóa hoặc chứng chỉ HTTPS yếu',
        N'Cao',
        N'Trang web đang truyền dữ liệu qua giao thức HTTP thuần (không mã hóa TLS/SSL) hoặc sử dụng chứng chỉ đã hết hạn, khiến dữ liệu đăng nhập dễ bị nghe lén trên mạng (Man-in-the-Middle).',
        N'Cài đặt chứng chỉ SSL/TLS hợp lệ (ví dụ Let''s Encrypt), bắt buộc chuyển hướng toàn bộ truy cập từ HTTP sang HTTPS và bật tiêu đề Strict-Transport-Security (HSTS).',
        1
    ),
    (
        'WEB_COOKIE', 'Web',
        N'Cookie phiên thiếu cờ bảo mật (HttpOnly / Secure / SameSite)',
        N'Trung bình',
        N'Cookie xác thực trả về từ máy chủ không gắn cờ HttpOnly, Secure hoặc SameSite, tạo điều kiện cho mã độc JavaScript đánh cắp phiên đăng nhập hoặc tấn công giả mạo yêu cầu CSRF.',
        N'Cấu hình thuộc tính Cookie trong ứng dụng web với đầy đủ 3 cờ: HttpOnly = true, Secure = true và SameSite = Lax/Strict.',
        1
    ),
    (
        'WEB_INFO_LEAK', 'Web',
        N'Tiết lộ phiên bản máy chủ qua Header Server / X-Powered-By',
        N'Thấp',
        N'Phản hồi HTTP chứa tiêu đề Server hoặc X-Powered-By hiển thị rõ công nghệ và số phiên bản (ví dụ IIS/10.0, ASP.NET), giúp kẻ tấn công dễ dàng tra cứu lỗ hổng tương ứng.',
        N'Tắt hoặc xóa bỏ các tiêu đề Server và X-Powered-By trong cấu hình máy chủ web (ví dụ thẻ <customHeaders><remove name="X-Powered-By" /></customHeaders> trong web.config).',
        1
    ),
    (
        'WEB_SENSITIVE_PATH', 'Web',
        N'Lộ đường dẫn hoặc tệp nhạy cảm công khai (/.git, /.env, /backup)',
        N'Nghiêm trọng',
        N'Máy chủ cho phép truy cập trực tiếp từ bên ngoài vào các thư mục cấu hình hoặc tệp sao lưu nhạy cảm như /.git/config, /.env, /backup.zip, có thể làm lộ toàn bộ mã nguồn và mật khẩu.',
        N'Chặn tuyệt đối quyền truy cập công khai tới các thư mục bắt đầu bằng dấu chấm (.git, .env) và xóa toàn bộ tệp sao lưu (.bak, .zip, .sql) khỏi thư mục gốc của website.',
        1
    ),
    (
        'FILE_CVE_NUGET', 'CVE',
        N'Thư viện .NET (NuGet) có lỗ hổng CVE đã công bố',
        N'Cao',
        N'Tệp cấu hình dự án (.csproj hoặc packages.config) đang khai báo sử dụng phiên bản thư viện .NET nằm trong danh sách lỗ hổng bảo mật công khai của cơ sở dữ liệu OSV.dev.',
        N'Cập nhật gói NuGet lên phiên bản mới nhất đã được nhà phát triển vá lỗi thông qua NuGet Package Manager hoặc lệnh dotnet add package.',
        1
    ),
    (
        'FILE_CVE_NPM', 'CVE',
        N'Gói thư viện JavaScript (npm) có lỗ hổng CVE đã công bố',
        N'Cao',
        N'Tệp package.json đang tham chiếu phiên bản gói JavaScript chứa lỗ hổng bảo mật đã được công bố trên OSV.dev.',
        N'Chạy lệnh npm audit fix hoặc nâng cấp thủ công phiên bản gói bị ảnh hưởng trong package.json lên bản an toàn.',
        1
    ),
    (
        'CODE_SECRET', 'SourceCode',
        N'Phát hiện mật khẩu, API Key hoặc chuỗi kết nối nhúng cứng trong mã nguồn',
        N'Nghiêm trọng',
        N'Mã nguồn chứa thông tin nhạy cảm viết trực tiếp (Hard-coded Credentials - CWE-798) như mật khẩu tài khoản sa, chuỗi kết nối SQL hoặc khóa API.',
        N'Xóa ngay thông tin bí mật khỏi mã nguồn; chuyển sang lưu trong biến môi trường hoặc tệp cấu hình App.config đã được mã hóa (DPAPI / aspnet_regiis) và đổi lại mật khẩu đã lộ.',
        1
    ),
    (
        'CODE_WEAK_CRYPTO', 'SourceCode',
        N'Sử dụng thuật toán băm hoặc mã hóa yếu (MD5 / SHA1 / DES)',
        N'Cao',
        N'Mã nguồn gọi các hàm băm/mã hóa đã lỗi thời như MD5, SHA1 hoặc DES. Các thuật toán này dễ bị bẻ khóa nhanh chóng bằng phần cứng hiện đại.',
        N'Thay thế MD5/SHA1 bằng BCrypt hoặc Argon2id khi lưu mật khẩu; sử dụng SHA-256 cho kiểm tra toàn vẹn tệp và AES-256 cho mã hóa hai chiều.',
        1
    ),
    (
        'FILE_SENSITIVE_FILES', 'SourceCode',
        N'Tệp nhạy cảm bị bỏ quên trong thư mục dự án (.env, .key, .bak)',
        N'Trung bình',
        N'Thư mục dự án chứa các tệp khóa riêng tư (.pfx, .key), tệp cấu hình môi trường (.env) hoặc bản sao lưu cơ sở dữ liệu (.bak) có nguy cơ bị đẩy nhầm lên GitHub.',
        N'Di chuyển các tệp nhạy cảm ra khỏi thư mục mã nguồn, bổ sung quy tắc loại trừ vào tệp .gitignore và kiểm tra lại lịch sử Git.',
        1
    );
GO

-- 2.4. Dữ liệu mẫu bảng ScanSessions 
INSERT INTO ScanSessions (TargetID, UserID, ScanMode, StartTime, EndTime, TotalFindings, Status)
VALUES
    (1, 1, 'Web',    DATEADD(HOUR, -3, GETDATE()), DATEADD(MINUTE, -178, GETDATE()), 4, N'Hoàn tất'),
    (2, 2, 'Folder', DATEADD(HOUR, -1, GETDATE()), DATEADD(MINUTE, -59,  GETDATE()), 5, N'Hoàn tất');
GO

-- 2.5. Dữ liệu mẫu bảng Findings 
INSERT INTO Findings (SessionID, RuleID, Severity, Title, Location, Evidence, Status)
VALUES
    -- Kết quả Phiên 1: Quét Website Localhost mẫu 
    (1, 5, N'Nghiêm trọng', N'Lộ tệp cấu hình /.env công khai',
     N'http://localhost:5050/.env', N'HTTP 200 OK — Trả về nội dung DB_PASSWORD=123456', N'Mới'),
    (1, 2, N'Cao', N'Website đang chạy qua giao thức HTTP không mã hóa',
     N'http://localhost:5050', N'Scheme = http (không có chứng chỉ TLS/SSL)', N'Đang xử lý'),
    (1, 1, N'Trung bình', N'Thiếu Header Content-Security-Policy & X-Frame-Options',
     N'http://localhost:5050/', N'Response Headers không chứa CSP và X-Frame-Options', N'Mới'),
    (1, 4, N'Thấp', N'Lộ thông tin phiên bản máy chủ qua Header X-Powered-By',
     N'http://localhost:5050/', N'X-Powered-By: ASP.NET', N'Bỏ qua'),

    -- Kết quả Phiên 2: Quét Thư mục dự án mẫu 
    (2, 8, N'Nghiêm trọng', N'Nhúng cứng mật khẩu SQL sa trong mã nguồn C#',
     N'C:\DemoTarget\SampleVulnerableProject\DbConfig.cs (Dòng 14)',
     N'string conn = "Server=.;Database=Demo;User Id=sa;Password=123456;";', N'Mới'),
    (2, 6, N'Cao', N'Thư viện Newtonsoft.Json 9.0.1 dính lỗ hổng CVE',
     N'C:\DemoTarget\SampleVulnerableProject\App.csproj',
     N'PackageReference Include="Newtonsoft.Json" Version="9.0.1" (GHSA-5crp-9r3c-p9vr)', N'Đang xử lý'),
    (2, 9, N'Cao', N'Sử dụng hàm băm yếu MD5.Create() cho mật khẩu',
     N'C:\DemoTarget\SampleVulnerableProject\AuthHelper.cs (Dòng 29)',
     N'using (var md5 = MD5.Create()) { ... }', N'Đã khắc phục'),
    (2, 7, N'Cao', N'Gói lodash 4.17.15 trong package.json dính lỗ hổng CVE',
     N'C:\DemoTarget\SampleVulnerableProject\wwwroot\package.json',
     N'"lodash": "4.17.15" (CVE-2020-8203 Prototype Pollution)', N'Mới'),
    (2, 10, N'Trung bình', N'Tệp sao lưu database_backup.bak lẫn trong thư mục dự án',
     N'C:\DemoTarget\SampleVulnerableProject\backup\database_backup.bak',
     N'Phát hiện tệp đuôi .bak nằm trong cây thư mục dự án', N'Đã khắc phục');
GO

-- ============================================================================
-- PHẦN 3: TRUY VẤN KIỂM CHỨNG NHANH SAU KHI CHẠY SCRIPT
-- ============================================================================
SELECT N'Users'        AS TenBang, COUNT(*) AS SoBanGhi FROM Users
UNION ALL
SELECT N'Targets',      COUNT(*) FROM Targets
UNION ALL
SELECT N'ScanRules',    COUNT(*) FROM ScanRules
UNION ALL
SELECT N'ScanSessions', COUNT(*) FROM ScanSessions
UNION ALL
SELECT N'Findings',     COUNT(*) FROM Findings;

-- Kiểm tra thống kê số lỗ hổng theo 4 mức độ 
SELECT Severity AS MucDo, COUNT(*) AS SoLuong
FROM Findings
GROUP BY Severity;
GO

USE SecScanDB;
GO

-- ============================================================================
-- PHẦN 4: STORED PROCEDURES THAM SỐ HÓA (CHỐNG SQL INJECTION TỪ TẦNG CSDL)
-- ============================================================================

-- 4.1. Thủ tục Đăng nhập an toàn
CREATE OR ALTER PROCEDURE sp_DangNhap
    @Username VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT UserID, Username, PasswordHash, FullName, Role
    FROM Users
    WHERE Username = @Username;
END
GO

-- 4.2. Thủ tục Đăng ký tài khoản mới an toàn
CREATE OR ALTER PROCEDURE sp_DangKyTaiKhoan
    @Username     VARCHAR(50),
    @PasswordHash VARCHAR(255),
    @FullName     NVARCHAR(100),
    @Role         VARCHAR(20) = 'User'
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Users WHERE Username = @Username)
    BEGIN
        RAISERROR(N'Tên đăng nhập đã tồn tại trong hệ thống.', 16, 1);
        RETURN;
    END

    INSERT INTO Users (Username, PasswordHash, FullName, Role)
    VALUES (@Username, @PasswordHash, @FullName, @Role);
END
GO

-- 4.3. Thủ tục Tìm kiếm lịch sử quét an toàn
CREATE OR ALTER PROCEDURE sp_TimKiemLichSuQuet
    @TuKhoa NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        s.SessionID,
        t.TargetName,
        t.TargetPath,
        u.Username,
        s.ScanMode,
        s.StartTime,
        s.TotalFindings,
        s.Status
    FROM ScanSessions s
    INNER JOIN Targets t ON s.TargetID = t.TargetID
    INNER JOIN Users   u ON s.UserID   = u.UserID
    WHERE t.TargetName LIKE N'%' + @TuKhoa + N'%'
       OR t.TargetPath LIKE N'%' + @TuKhoa + N'%'
    ORDER BY s.StartTime DESC;
END
GO