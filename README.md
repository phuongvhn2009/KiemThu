# KiemThu — Framework Kiểm thử Tự động (C#, Selenium, NUnit)

[![Tests](https://github.com/phuongvhn2009/KiemThu/actions/workflows/tests.yml/badge.svg)](https://github.com/phuongvhn2009/KiemThu/actions/workflows/tests.yml)

Framework kiểm thử tự động chuẩn Page Object Model (C#, .NET 10, Selenium WebDriver, NUnit, SQLite) cho hệ thống đặt sân thể thao **QuanLySanBai** (`https://quanlysanbai-nhatphuong.xyz/`, 49 ca kiểm thử — Lab 8) và bộ nền tảng **SauceDemo** (24 ca kiểm thử — Lab 1–7), tích hợp báo cáo tự động Excel/HTML/PDF/TRX và GitHub Actions CI.

## Công nghệ sử dụng

- **.NET 10 SDK** & **C#**
- **NUnit 4.3.2** + **NUnit3TestAdapter 5.0.0** (chạy song song theo Fixture, `[Category]`, `[TestCaseSource]`)
- **Selenium WebDriver 4.52.0** + **Selenium.Support 4.52.0** (Explicit Wait, đa trình duyệt Chrome / Firefox / Edge, **0 `Thread.Sleep`**)
- **SQLite** (`Microsoft.Data.Sqlite.Core` 10.0.12) cho Data-Driven Testing (tự khởi tạo từ `Data/seed.sql`, không lưu mật khẩu)
- **ClosedXML 0.104.2** (xuất báo cáo Excel 6 sheet có thumbnail ảnh & hyperlink tương đối) + báo cáo HTML, PDF tiếng Việt, TRX
- **GitHub Actions** (`.github/workflows/tests.yml` tự chạy khi `push` / `pull_request` vào `main`)

## Cấu trúc thư mục

```text
KiemThu/
├── QuanLySanBai.Tests/                  # Lab 8 (Capstone): 49 ca kiểm thử web đặt sân thật
│   ├── Config/                          # appsettings.json, appsettings.local.example.json, ConfigReader
│   ├── Core/                            # BaseTest, DriverFactory, AuthRateLimiter, SiteHealthCheck, SessionCookieCache, TestSuiteHooks
│   ├── Data/                            # seed.sql, DatabaseTestDataReader, TestDataModels (SQLite)
│   ├── Pages/                           # BasePage, CourtsPage, CourtDetailsPage, RegisterPage, LoginPage, BookingDetailsPage, BookingsPage, ProfilePage, WalletPage, RoleAccessPage
│   ├── Reporting/                       # TestReportCollector, ExcelReportWriter (6 sheet), HtmlReportWriter, PdfReportWriter
│   ├── Tests/                           # AssemblyInfo (LevelOfParallelism=2) + 7 fixture (49 ca)
│   └── Utilities/                       # Log, ScreenshotHelper, HttpProbe, TestMetadataAttribute, VietnamClock
├── SauceDemo.Tests/                     # Lab 1–7: 24 ca kiểm thử SauceDemo & The-Internet (SQLite)
├── docs/
│   ├── lab8.md                          # Báo cáo tổng kết Lab 8 (3 lần chạy, phân loại lỗi, BugReport)
│   ├── lab8/
│   │   ├── nghien-cuu.md                # Khảo sát mã nguồn, web thật & bảng locator 1 of 1
│   │   ├── test-plan.md                 # Test Plan 49 ca & bảng đối chiếu Đề Lab 8
│   │   └── tham-dinh-ai.md              # 1 trang thẩm định AI (đã nhờ gì, bắt sai chỗ nào)
│   └── lab4.md – lab7.md                # Tài liệu chi tiết Lab 4–7
├── screenshots/                         # Ảnh minh chứng theo từng lab (lab3/ – lab8/)
├── .github/workflows/tests.yml          # CI: SauceDemo.Tests + QuanLySanBai.Tests (Category=CI)
└── run-tests.ps1                        # Script 1 lệnh: health-check → build → test → báo cáo → mở HTML
```

## Yêu cầu môi trường

- **.NET 10 SDK**
- **Google Chrome** (hoặc Firefox / Microsoft Edge — Selenium Manager tự tải driver tương ứng)

## Hướng dẫn cài đặt và chạy kiểm thử

### 1. Clone dự án và khôi phục gói

```powershell
git clone https://github.com/phuongvhn2009/KiemThu.git
cd KiemThu
dotnet restore QuanLySanBai.Tests/QuanLySanBai.Tests.csproj
dotnet restore SauceDemo.Tests/SauceDemo.Tests.csproj
```

### 2. Cấu hình tài khoản cục bộ (cho các ca cần đăng nhập của `QuanLySanBai.Tests`)

Sao chép file mẫu và điền mật khẩu tài khoản kiểm thử (file `appsettings.local.json` đã được `.gitignore` chặn, không bao giờ commit lên Git):

```powershell
Copy-Item QuanLySanBai.Tests/Config/appsettings.local.example.json QuanLySanBai.Tests/Config/appsettings.local.json
```

> Nếu chưa tạo `appsettings.local.json` (hoặc chưa đặt biến môi trường `QLSB_CUSTOMER_PASSWORD`, `QLSB_OWNER_PASSWORD`, `QLSB_ADMIN_PASSWORD`), các ca chỉ đọc (`Category=CI`) vẫn chạy bình thường, còn các ca cần đăng nhập sẽ tự động báo trạng thái **`BLOCKED`**.

### 3. Chạy kiểm thử `QuanLySanBai.Tests` (Lab 8)

```powershell
# Chạy 1 lệnh đầy đủ (health-check → build → 49 ca → Excel/HTML/PDF/TRX/ZIP → mở HTML)
.\run-tests.ps1

# Chạy riêng bộ chỉ đọc không cần đăng nhập (16 ca giống CI)
.\run-tests.ps1 -Filter "Category=CI" -NoOpen

# Chạy trực tiếp bằng dotnet test theo module hoặc Category
dotnet build QuanLySanBai.Tests/QuanLySanBai.Tests.csproj -c Release
dotnet test QuanLySanBai.Tests/QuanLySanBai.Tests.csproj -c Release --no-build --filter "Category=CI"
dotnet test QuanLySanBai.Tests/QuanLySanBai.Tests.csproj -c Release --no-build --filter "Category=Smoke"
```

### 4. Chạy kiểm thử `SauceDemo.Tests` (Lab 1–7)

```powershell
dotnet build SauceDemo.Tests/SauceDemo.Tests.csproj -c Release
dotnet test SauceDemo.Tests/SauceDemo.Tests.csproj -c Release --no-build --logger "trx;LogFileName=ketqua.trx" --results-directory TestResults
```

## Minh họa kết quả & Báo cáo

- **Báo cáo Lab 8 (49 ca — Excel 6 sheet, HTML lọc trạng thái/module, PDF tiếng Việt, TRX & ảnh minh chứng):** xem chi tiết tại [docs/lab8.md](docs/lab8.md).
- **Thẩm định AI (1 trang):** [docs/lab8/tham-dinh-ai.md](docs/lab8/tham-dinh-ai.md).

![Báo cáo kiểm thử Lab 8](screenshots/lab8/bao-cao-html.png)
