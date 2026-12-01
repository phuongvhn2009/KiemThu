# Lab 5 — Xây dựng framework: Cấu trúc, Cấu hình & Data-Driven Testing

## Phần A — Tầng Config (`SauceDemo.Tests/Config/`)
- `appsettings.json`: 7 tham số (`BaseUrl`, `LabBaseUrl`, `Browser`, `TimeoutSeconds`, `Headless`, `WindowWidth`, `WindowHeight`).
- `TestConfig.cs`: lớp POCO khớp khóa JSON.
- `ConfigReader.cs`: đọc từ `AppContext.BaseDirectory` bằng `Microsoft.Extensions.Configuration.Json` + `Binder`, hỗ trợ override tùy chọn qua biến môi trường `TEST_BROWSER` cho CI, kiểm tra hợp lệ URL HTTPS và thông số kích thước/timeout.

## Phần B — DriverFactory đa trình duyệt (`SauceDemo.Tests/Core/DriverFactory.cs`)
- `DriverFactory.Create(TestConfig)` trả về `IWebDriver`, hỗ trợ **Chrome**, **Firefox**, **Edge**; đọc `Headless` và kích thước cửa sổ từ cấu hình cho mọi trình duyệt; ném `ArgumentException` nêu rõ tên trình duyệt không hỗ trợ.
- Ảnh minh chứng đa trình duyệt:
  - Chrome: [lab5-chrome.png](../screenshots/lab5/lab5-chrome.png)
  - Firefox: [lab5-firefox.png](../screenshots/lab5/lab5-firefox.png)

## Phần C — BaseTest & ScreenshotHelper
- `Core/BaseTest.cs` (`abstract`) gom `[SetUp]` (đọc config → tạo driver → mở `BaseUrl`) và `[TearDown]` bọc `try/finally` (chụp ảnh lỗi qua `Utilities/ScreenshotHelper.cs`, ghi log & thu thập báo cáo, luôn gọi `Quit()` và `Dispose()`).
- Toàn bộ test fixture trong `Tests/` kế thừa `BaseTest`, không lặp `[SetUp]` / `[TearDown]` hay `new ChromeDriver()`.

## Phần D — Data-Driven Testing (`SauceDemo.Tests/Data/`)
- `Data/LoginCase.cs`: record mô tả 1 bộ dữ liệu đăng nhập (`Username`, `Password`, `ThanhCong`, `GhiChu`).
- `Data/UserDataReader.cs`: đọc danh sách tài khoản từ `Data/users.json`.
- `Data/users.json`: 9 bộ dữ liệu kiểm thử gồm `standard_user` (`Smoke`), `performance_glitch_user` (`Slow`), tài khoản bị khóa, sai mật khẩu và 5 ca biên (rỗng username, rỗng password, khoảng trắng thừa, `' OR 1=1 --`, mật khẩu 256 ký tự).
- `InventoryPage.DaHienThi()` dùng Explicit Wait kiểm tra song song 2 điều kiện kết thúc (chuyển sang `/inventory.html` + `"Products"` → `true`, hoặc hiện `[data-test='error']` → `false` ngay lập tức), nhờ đó ca lỗi không bị chờ dư và `performance_glitch_user` chạy ổn định không bị rớt giả.
- Ảnh dữ liệu trước/sau: [lab5-data-before.png](../screenshots/lab5/lab5-data-before.png), [lab5-data-after.png](../screenshots/lab5/lab5-data-after.png).
