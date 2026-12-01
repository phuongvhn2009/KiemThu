# SauceDemo.Tests — Kiểm thử tự động (C#, Selenium, NUnit)

Dự án kiểm thử tự động hoàn chỉnh từ Lab 1 đến Lab 7 cho hệ thống mẫu `https://www.saucedemo.com/` và `https://the-internet.herokuapp.com/`, xây dựng trên **.NET 10**, **NUnit 4.3.2** và **Selenium WebDriver 4.52.0**.

## Cấu trúc dự án

```text
KiemThu/
├── SauceDemo.Tests/
│   ├── Config/
│   │   ├── appsettings.json          # Cấu hình URL, Browser, Timeout, Headless, WindowSize
│   │   ├── ConfigReader.cs           # Đọc & kiểm tra hợp lệ cấu hình JSON (+ override TEST_BROWSER)
│   │   └── TestConfig.cs
│   ├── Core/
│   │   ├── BaseTest.cs               # SetUp/TearDown dùng chung, log vòng đời, chụp ảnh khi Failed
│   │   ├── DriverFactory.cs          # Khởi tạo WebDriver đa trình duyệt (Chrome, Firefox, Edge)
│   │   └── TestSuiteHooks.cs         # [SetUpFixture] xuất báo cáo HTML, Excel, PDF sau mỗi lần chạy
│   ├── Data/
│   │   ├── LoginCase.cs              # Record dữ liệu đăng nhập
│   │   ├── CheckoutErrorCase.cs      # Record dữ liệu kiểm tra lỗi Checkout
│   │   ├── DatabaseTestDataReader.cs # Đọc dữ liệu kiểm thử từ SQLite (thread-safe)
│   │   └── seed.sql                  # Script tạo bảng & dữ liệu mẫu SQLite (LoginCases, CheckoutErrorCases)
│   ├── Pages/
│   │   ├── BasePage.cs               # Lớp nền POM: Driver, Wait, Tim(), Nhap(), ChoUrlKetThuc()
│   │   ├── LoginPage.cs
│   │   ├── InventoryPage.cs
│   │   ├── CartPage.cs
│   │   ├── CheckoutPage.cs
│   │   └── TheInternetPage.cs
│   ├── Tests/
│   │   ├── AssemblyInfo.cs           # Cấu hình chạy song song theo Fixture (LevelOfParallelism = 4)
│   │   ├── LoginTests.cs             # [Category("Login")], Smoke & Slow (performance_glitch_user)
│   │   ├── InventoryTests.cs         # [Category("Inventory")]
│   │   ├── CartAndCheckoutTests.cs   # [Category("Checkout")]
│   │   ├── DynamicLoadingTests.cs    # [Category("Lab")], [Category("Slow")]
│   │   └── AlertAndIframeTests.cs    # [Category("Lab")]
│   ├── Utilities/
│   │   ├── Log.cs                    # Ghi log có timestamp & thread id
│   │   ├── ScreenshotHelper.cs       # Chụp ảnh màn hình và đính kèm vào kết quả NUnit
│   │   ├── TestReportCollector.cs    # Thu thập kết quả thread-safe (ConcurrentBag)
│   │   ├── HtmlReportWriter.cs       # Xuất báo cáo HTML có bộ lọc PASS/FAIL
│   │   ├── ExcelReportWriter.cs      # Xuất báo cáo Excel (.xlsx) thuần BCL
│   │   └── PdfReportWriter.cs        # Xuất báo cáo PDF (.pdf) thuần BCL
│   └── SauceDemo.Tests.csproj
├── docs/                             # Báo cáo chi tiết các Lab (lab4.md – lab7.md)
├── screenshots/                      # Ảnh minh chứng phân nhóm theo lab3/ – lab7/
├── DOCUMENT/                         # Đề bài gốc & tài liệu Word Lab 1–3
└── .github/workflows/tests.yml       # GitHub Actions CI
```

## Yêu cầu môi trường
- .NET 10 SDK
- Google Chrome (hoặc Firefox / Microsoft Edge — Selenium Manager tự quản lý driver)

## Cài đặt và chạy kiểm thử

```powershell
# Khôi phục gói & build
dotnet restore SauceDemo.Tests/SauceDemo.Tests.csproj
dotnet build SauceDemo.Tests/SauceDemo.Tests.csproj

# Chạy toàn bộ test suite (song song 4 luồng theo Fixture)
dotnet test SauceDemo.Tests/SauceDemo.Tests.csproj

# Chạy chọn lọc theo Category
dotnet test SauceDemo.Tests/SauceDemo.Tests.csproj --filter "Category=Smoke"
dotnet test SauceDemo.Tests/SauceDemo.Tests.csproj --filter "Category!=Slow"
dotnet test SauceDemo.Tests/SauceDemo.Tests.csproj --filter "Category=Checkout"

# Xuất log chi tiết + file TRX
dotnet test SauceDemo.Tests/SauceDemo.Tests.csproj -l "console;verbosity=detailed" --logger "trx;LogFileName=ketqua.trx" --results-directory TestResults
```

## Tóm tắt nội dung Lab 1 – Lab 7

- **Lab 1:** Khởi tạo project NUnit + Selenium `SauceDemo.Tests`, mở `https://www.saucedemo.com/`, kiểm tra tiêu đề `"Swag Labs"` và đóng trình duyệt sạch (`Quit` + `Dispose`).
- **Lab 2:** Kiểm thử đăng nhập thuận/nghịch và kiểm tra danh sách 6 sản phẩm trên trang Inventory.
- **Lab 3:** Xử lý Explicit Wait trên `dynamic_loading/2`, sắp xếp giá bằng `SelectElement`, xử lý JS Alert/Confirm/Prompt, chuyển ngữ cảnh `iframe` → `DefaultContent()`, và chụp ảnh tự động khi test `Failed`.
- **Lab 4 ([docs/lab4.md](docs/lab4.md)):** Refactor sang chuẩn Page Object Model (`BasePage`, `LoginPage`, `InventoryPage`, `TheInternetPage`), đảm bảo không rò rỉ `By` trong `Tests/`, không `Assert` trong `Pages/`, không trả `IWebElement`, áp dụng chaining `DangNhap(...).SapXep("lohi").LayDanhSachGia()`.
- **Lab 5 ([docs/lab5.md](docs/lab5.md)):** Tách tầng `Config/`, `DriverFactory` đa trình duyệt (`Chrome`, `Firefox`, `Edge`), `BaseTest`, `ScreenshotHelper` và Data-Driven Testing với `Data/users.json` + `[TestCaseSource]` (giữ cả `performance_glitch_user` gắn `[Category("Slow")]`).
- **Lab 6 ([docs/lab6.md](docs/lab6.md)):** Phân nhóm `[Category]` (`Smoke`, `Login`, `Inventory`, `Checkout`, `Lab`, `Slow`), ghi log vòng đời tập trung ở `BaseTest` qua `Utilities/Log.cs`, tự động xuất báo cáo HTML / Excel / PDF qua `TestSuiteHooks`, và chạy song song an toàn đa luồng (`ParallelScope.Fixtures`, `LevelOfParallelism(4)`).
- **Lab 7 ([docs/lab7.md](docs/lab7.md)):** Khai thác AI thiết kế & thẩm định bộ test case cho Giỏ hàng & Thanh toán (`CartPage`, `CheckoutPage`, `CartAndCheckoutTests`), debug stack trace và kiểm chứng lỗi AI.

## Nhánh mở rộng — Data-Driven từ Database (`feat/database-data-driven`)
- Đang sử dụng cơ sở dữ liệu **SQLite** (`Microsoft.Data.Sqlite.Core` + `SQLitePCLRaw.bundle_e_sqlite3`, tự khởi tạo từ `Data/seed.sql`) để cung cấp dữ liệu cho cả `LoginTests` (bảng `LoginCases`) và `CartAndCheckoutTests` (bảng `CheckoutErrorCases`). Xem chi tiết tại [docs/database-data-driven.md](docs/database-data-driven.md).
