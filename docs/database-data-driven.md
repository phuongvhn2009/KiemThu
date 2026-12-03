# Data-Driven Testing từ Database (SQLite)

Nhánh **`feat/database-data-driven`** thay thế nguồn dữ liệu tĩnh `users.json` bằng cơ sở dữ liệu quan hệ **SQLite** thông qua `Microsoft.Data.Sqlite.Core` + `SQLitePCLRaw.bundle_e_sqlite3`, chạy đa nền tảng (Windows / Linux / GitHub Actions CI) mà không cần cài thêm SQL Server cục bộ.

## 1. Cấu trúc dữ liệu

- **Cấu hình (`Config/appsettings.json`):** khóa `"DatabasePath": "Data/saucedemo_testdata.db"` (có thể override bằng biến môi trường `TEST_DB_PATH`).
- **Script khởi tạo & dữ liệu mẫu (`Data/seed.sql`):** tự động tạo bảng và nạp dữ liệu lần đầu khi file `.db` chưa có dữ liệu (idempotent — không ghi đè dữ liệu bạn tự thêm vào `.db`).
- **Lớp đọc CSDL (`Data/DatabaseTestDataReader.cs`):** thread-safe (khởi tạo trong `lock`, truy vấn ở chế độ `ReadOnly`), cung cấp:
  - `LoadLoginCases()` → đọc bảng `LoginCases` cho `LoginTests.DangNhap_TheoDuLieuDatabase`
  - `LoadCheckoutErrorCases()` → đọc bảng `CheckoutErrorCases` cho `CartAndCheckoutTests.BoTrongThongTin_HienThiLoi`

## 2. Lược đồ bảng

### Bảng `LoginCases`
| Cột | Kiểu | Ý nghĩa |
|---|---|---|
| `Id` | `INTEGER PRIMARY KEY AUTOINCREMENT` | Khóa chính |
| `Username` | `TEXT NOT NULL` | Tên đăng nhập |
| `Password` | `TEXT NOT NULL` | Mật khẩu |
| `ThanhCong` | `INTEGER (0/1)` | Kỳ vọng đăng nhập thành công (`1`) hay lỗi (`0`) |
| `GhiChu` | `TEXT NOT NULL` | Mô tả kịch bản hiển thị trong báo cáo |
| `IsActive` | `INTEGER (0/1)` | Bật (`1`) / tắt (`0`) ca test không cần xóa dòng |

### Bảng `CheckoutErrorCases`
| Cột | Kiểu | Ý nghĩa |
|---|---|---|
| `Id` | `INTEGER PRIMARY KEY AUTOINCREMENT` | Khóa chính |
| `FirstName` | `TEXT NOT NULL` | Tên |
| `LastName` | `TEXT NOT NULL` | Họ |
| `PostalCode` | `TEXT NOT NULL` | Mã bưu chính |
| `ExpectedError` | `TEXT NOT NULL` | Thông báo lỗi kỳ vọng |
| `GhiChu` | `TEXT NOT NULL` | Mô tả kịch bản |
| `IsActive` | `INTEGER (0/1)` | Bật (`1`) / tắt (`0`) ca test |

## 3. Cách chạy & mở rộng dữ liệu

```powershell
dotnet restore SauceDemo.Tests/SauceDemo.Tests.csproj
dotnet build SauceDemo.Tests/SauceDemo.Tests.csproj --no-restore
dotnet test SauceDemo.Tests/SauceDemo.Tests.csproj --no-build
```

Để thêm ca test mới mà **không sửa mã nguồn C#**, chỉ cần chèn thêm dòng vào `LoginCases` hoặc `CheckoutErrorCases` trong file SQLite (hoặc bổ sung `INSERT` trong `Data/seed.sql`) rồi chạy lại `dotnet test`.
