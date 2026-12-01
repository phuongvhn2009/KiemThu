# Giai đoạn 1 — Nghiên cứu hệ thống QuanLySanBai & Đối chiếu Web thật

- **Thời điểm khảo sát:** 2026-12-01 (UTC+7)
- **Web mục tiêu (LIVE):** `https://quanlysanbai-nhatphuong.xyz/` (HTTP 200 OK)
- **Repo web GitHub (`origin/master`):** `https://github.com/phuongvhn2009/QuanLySanBai.git` — commit mới nhất **`b5645cf`** (*Merge PR #7 `fix/o02-o03-q01-collect-decimal-signalr`: sửa lỗi parse số thập phân thu tiền quầy và bổ sung SignalR realtime*).
- **Lưu ý bản cục bộ `D:\QuanLysanBai`:** Working tree cục bộ đang đứng ở `41ddd47` kèm nhiều file đã sửa chưa commit (trong đó có `Areas/Admin/Controllers/ManagementController.cs` bổ sung `Orders`/`UserDetails` và `Program.cs` khác số dòng so với `origin/master`). Toàn bộ số dòng trích dẫn bên dưới được đối chiếu chính xác theo **`origin/master` (`b5645cf`)**; mọi chênh lệch với web đang triển khai đều ghi rõ tại mục 4.3.
- **Repo kiểm thử:** `D:\KiemThu` (`https://github.com/phuongvhn2009/KiemThu.git`, nhánh làm việc `feat/lab8-quanlysanbai`)
- **Đề Lab 8:** `C:\Users\ADMIN-PC\Downloads\02_11_2026___f5f34b59-504f-4b73-b6d3-b0d277d00683.pdf`

---

## 1. Kiến trúc tái sử dụng từ `SauceDemo.Tests` (Lab 1–7)

Framework `D:\KiemThu\SauceDemo.Tests\` đang chạy trên **.NET 10**, **NUnit 4.3.2**, **Selenium WebDriver 4.52.0**, **SQLite** (`Microsoft.Data.Sqlite.Core` 10.0.12 + `SQLitePCLRaw.bundle_e_sqlite3` 2.1.12) với cấu trúc 6 thư mục chuẩn (`Config/`, `Core/`, `Data/`, `Pages/`, `Tests/`, `Utilities/`):

| Thành phần | File mẫu trong `SauceDemo.Tests` | Hướng tái sử dụng / mở rộng cho `QuanLySanBai.Tests` |
|---|---|---|
| Cấu hình | `Config/appsettings.json`, `ConfigReader.cs`, `TestConfig.cs` | Đọc `appsettings.json` + ghi đè từ `appsettings.local.json` (đã gitignore) và biến môi trường. Không lưu mật khẩu trên Git. |
| WebDriver & Vòng đời | `Core/DriverFactory.cs`, `Core/BaseTest.cs`, `Core/TestSuiteHooks.cs` | Giữ đa trình duyệt (Chrome/Firefox/Edge); bổ sung kiểm tra web sống đầu suite (chết → dừng với `BLOCKED`), bộ giãn nhịp auth (≤ 30 POST/phút/IP), dùng lại cookie theo vai trò, và tự động hủy đơn `TAI_QUAY` trong `TearDown`. |
| POM nền | `Pages/BasePage.cs` | Giữ `Tim()`, `Nhap()`, `ChoUrlKetThuc()`, bổ sung helper gán `<input type="date">` bằng JS + phát `change`, chờ modal Bootstrap và đọc toast `.alert-success` trước khi tự ẩn sau 5,5s. |
| Dữ liệu | `Data/DatabaseTestDataReader.cs`, `Data/seed.sql` | Dùng SQLite riêng (`Data/seed.sql`) cho dữ liệu tìm sân, validation đăng ký/đăng nhập, biên nạp ví — **không chứa mật khẩu thật**. |
| Log & Báo cáo | `Utilities/Log.cs`, `ScreenshotHelper.cs`, `TestReportCollector.cs`, `Reporting/` | Chụp ảnh **mọi ca PASS & FAIL** + từng bước chính; xuất Excel 6 sheet (`ClosedXML`) có thumbnail + hyperlink tương đối, HTML có lọc trạng thái/module, PDF hiển thị đúng tiếng Việt có dấu, TRX và đóng gói `.zip`. |

---

## 2. Sơ đồ trang, vai trò, tài khoản demo và phân quyền

### 2.1 Tài khoản demo đã kiểm chứng LIVE (mật khẩu lưu tại `QuanLySanBai.Tests/Config/appsettings.local.json`, đã gitignore)

| Vai trò | SĐT | Email | Trạng thái đăng nhập LIVE | Trang đích sau đăng nhập | Nhãn `.role-label` |
|---|---|---|---|---|---|
| Khách hàng | `0991111103` | `customer@qlsb.example.test` | **THÀNH CÔNG** (`data-signed-in="true"`) | `/Courts` | `Khách hàng` |
| Chủ cơ sở | `0991111102` | `owner@qlsb.example.test` | **THÀNH CÔNG** (`data-signed-in="true"`) | `/CoSo` | `Chủ cơ sở` |
| Quản trị viên | `0991111101` | `admin@qlsb.example.test` | **THÀNH CÔNG** (`data-signed-in="true"`) | `/Admin` | `Quản trị viên` |

### 2.2 Sơ đồ URL & HTTP status đã kiểm chứng LIVE

| URL | Chức năng | Quyền | HTTP Status LIVE (chưa đăng nhập) | Nguồn (`origin/master` `b5645cf`) |
|---|---|---|---|---|
| `/` | Trang chủ (redirect theo role) | Công khai | `302` → `/Courts` | `Controllers/HomeController.cs#L16-L22` |
| `/Courts` | Tìm sân (môn, khu vực, ngày, bảng chọn nhanh) | Công khai | `200` | `Controllers/CourtsController.cs#L8-L52` |
| `/Courts?page=0` / `page=10001` / `sportId=abc` | Biên & sai kiểu tham số lọc | Công khai | `400` | `Controllers/CourtsController.cs#L10` |
| `/Courts?area=' OR 1=1 --` & `<script>...` | Kiểm tra SQLi / XSS ô khu vực | Công khai | `200` (không lỗi 500, không chạy script) | `Controllers/CourtsController.cs#L17` |
| `/Courts/Details/{id}?date=yyyy-MM-dd` | Lịch khung giờ, thư viện ảnh, đặt sân | Công khai (đặt cần đăng nhập) | `200` (ID hợp lệ) / `404` (`999999999`) | `Controllers/CourtsController.cs#L53-L83` |
| `/Account/Register`, `/Account/Login` | Đăng ký, đăng nhập (rate limit 30 POST/phút/IP) | Công khai | `200` | `Controllers/AccountController.cs#L22-L56`, `Program.cs#L79-L101` |
| `/Account/Profile` | Hồ sơ cá nhân | Đăng nhập | `302` → `/Account/Login?ReturnUrl=%2FAccount%2FProfile` | `Controllers/AccountController.cs#L58-L76` |
| `/Account/Logout` | Đăng xuất (`POST` + Antiforgery) | Đăng nhập | `POST` only | `Controllers/AccountController.cs#L57` |
| `/Account/Denied` | Từ chối quyền (`403`) | Đăng nhập sai quyền | `403` khi Khách vào `/Admin` | `Controllers/AccountController.cs#L77` |
| `/Bookings`, `/Bookings/Details/{id}` | Đơn của tôi, hủy, đổi lịch | Khách đã đăng nhập (chỉ đơn của mình) | `302` → Login có `ReturnUrl` | `Controllers/BookingsController.cs#L11-L170` |
| `/Wallet` | Ví điện tử (nạp QR; rút tiền chỉ Chủ sân) | Đăng nhập | `302` → Login có `ReturnUrl` | `Controllers/WalletController.cs#L8-L37` |
| `/CoSo` | Quản lý cơ sở (chỉ đọc khi test) | Chủ cơ sở / Nhân viên | `302` → Login | `Areas/CoSo/Controllers/HomeController.cs` |
| `/Admin`, `/Admin/Management/Users`, `/Admin/Management/Facilities` | Quản trị hệ thống (chỉ đọc khi test) | `ADMIN` | `302` → Login (Khách vào → `/Account/Denied`) | `Areas/Admin/Controllers/ManagementController.cs` |
| `/Admin/Management/Orders` | Đơn đặt sân toàn hệ thống | `ADMIN` | **Chênh lệch:** có trên web LIVE (`200`), **không có** trong `origin/master` `b5645cf` | Xem mục 4.3 |

---

## 3. Bảng Locator đã kiểm chứng LIVE (`1 of 1` trên Chrome Headless)

### 3.1 Chung toàn trang (`Views/Shared/_Layout.cshtml`, `_AccountNav.cshtml`, `_Notifications.cshtml`)

| Mục đích | Locator | Số khớp LIVE | Nguồn (`origin/master`) |
|---|---|---|---|
| Trạng thái đăng nhập | `body[data-signed-in]` | `1` (`"false"` / `"true"`) | `_Layout.cshtml#L14` |
| Nhãn vai trò trên navbar | `.role-label` | `1` (khi đã đăng nhập) | `_AccountNav.cshtml#L28` |
| Modal xác nhận chung | `#sbConfirmModal` | `1` | `_Layout.cshtml#L27` |
| Nút Xác nhận modal | `#sbConfirmOk` | `1` | `_Layout.cshtml#L37` |
| Nút Hủy modal | `#sbConfirmModal [data-bs-dismiss="modal"].btn-outline-secondary` | `1` | `_Layout.cshtml#L36` |
| Thông báo thành công / cảnh báo / lỗi | `.alert-success` (tự ẩn 5,5s), `.alert-warning`, `.alert-danger` | `0` / `1` | `_Notifications.cshtml#L10,L22,L34`; `site.js#L79-L89` |
| Form đăng xuất | `form[action="/Account/Logout"] button[type="submit"]` | `1` (khi đã đăng nhập) | `_AccountNav.cshtml#L85-L88` |

### 3.2 Tìm sân (`/Courts` — `Views/Courts/Index.cshtml`)

| Mục đích | Locator | Số khớp LIVE | Ghi chú hành vi thật | Nguồn (`origin/master`) |
|---|---|---|---|---|
| Dropdown chọn môn | `#filterSport` | `1` | 7 option: Tất cả + 6 môn (`1: Bóng đá`, `2: Cầu lông`, `3: Tennis`, `4: Pickleball`, `5: Bóng rổ`, `6: MÔN DEMO`) | `Courts/Index.cshtml#L24` |
| Ô nhập khu vực | `#filterArea` | `1` | Giữ lại `@ViewBag.Area` sau khi lọc | `Courts/Index.cshtml#L34` |
| Ô chọn ngày | `#filterDate` | `1` | `type="date"`, gán JS + phát `change` | `Courts/Index.cshtml#L38` |
| Nút Tìm sân | `form[method="get"] button[type="submit"]` | `1` | Submit lọc GET `/Courts` | `Courts/Index.cshtml#L41` |
| Chip môn / Chip đang chọn | `.sb-sport-chip` / `.sb-sport-chip.is-active` | `7` / `1` | Chuyển lọc môn nhanh | `Courts/Index.cshtml#L48-L54` |
| Thẻ sân | `.sb-court-list-card` | `8` (mặc định), `3` (`Thủ Đức`), `0` (rỗng) | Tối đa 24 thẻ/trang | `Courts/Index.cshtml#L81` |
| Trạng thái rỗng | `.empty-state` | `1` (khi 0 kết quả) | `"Không có sân phù hợp..."` | `Courts/Index.cshtml#L59` |
| Bảng chọn nhanh | `#quickSlotPanel` | `1` | Chỉ hiển thị khung chọn được khi ngày còn khung `CanBook` | `Courts/Index.cshtml#L152` |
| Khung trống & nhãn bảng nhanh | `[data-quick-slot]`, `#qsTime`, `#qsPrice`, `#qsDeposit` | `1+` / `1` / `1` / `1` (với `?date=ngày mai`) | Buổi tối hôm nay = `0` vì hết khung | `Courts/Index.cshtml#L176,L208,L212,L216` |
| Form đặt nhanh (đã đăng nhập) | `#quickBookForm`, `#qsSlotId`, `#qsPaymentChoice`, `#qsNote` | `1` mỗi cái (LIVE với `?date=ngày mai`) | Đã kiểm chứng LIVE sau khi đăng nhập Khách | `Courts/Index.cshtml#L221-L238` |

### 3.3 Chi tiết sân (`/Courts/Details/{id}?date=yyyy-MM-dd` — `Views/Courts/Details.cshtml`)

| Mục đích | Locator | Số khớp LIVE | Ghi chú | Nguồn (`origin/master`) |
|---|---|---|---|---|
| Tên sân | `main h1` | `1` | VD: `"Sân demo 1"` | `Courts/Details.cshtml#L70` |
| Ô chọn ngày (tự submit) | `#datePicker` | `1` | `onchange="this.form.submit()"` | `Courts/Details.cshtml#L97` |
| Thanh chọn nhanh 5 ngày | `.date-pill` | `5` | Hôm nay → +4 ngày | `Courts/Details.cshtml#L85-L89` |
| Thẻ khung giờ | `.slot-card` / `.slot-card.is-open` | Danh sách | Phân trạng thái `.is-open`, `.is-mine`, `.is-disabled` | `Courts/Details.cshtml#L127` |
| Link đăng nhập trên khung trống (ẩn danh) | `.slot-card a[href*="/Account/Login"]` | `1`/khung | **Bắt buộc scope trong `.slot-card`** vì navbar cũng có link Login | `Courts/Details.cshtml#L182` |
| Ảnh sân & chính sách | `#courtGalleryZoomTrigger`, `details.config-section` | `1` mỗi cái | Mở lightbox / mở chính sách | `Courts/Details.cshtml#L49,L197` |
| Nút mở modal & Modal đặt sân (đã đăng nhập) | `[data-open-booking]`, `#bookingModal`, `#bookingModalForm`, `input[name="bmMethod"][value="TAI_QUAY"]`, `#bmNote`, `#bmSubmitBtn` | `1` mỗi cái (LIVE trên sân 1 ngày mai) | `#bookingModal` chỉ render khi đã đăng nhập | `Courts/Details.cshtml#L172,L210-L315` |

### 3.4 Tài khoản, Đơn đặt sân, Ví & Phân quyền

| Trang | Mục đích | Locator | Số khớp LIVE | Nguồn (`origin/master`) |
|---|---|---|---|---|
| `/Account/Login` | Form đăng nhập | `#Login`, `#Password`, `#RememberMe`, `main form[method="post"] button[type="submit"]`, `.validation-summary-errors` | `1` mỗi cái | `Account/Login.cshtml#L18-L33` |
| `/Account/Register` | Form đăng ký | `#registerForm`, `#HoVaTen`, `#SoDienThoai`, `#Email`, `#Password`, `#ConfirmPassword`, `[data-valmsg-for="..."]`, `#registerForm button[type="submit"]` | `1` mỗi cái | `Account/Register.cshtml#L16-L30`, `_ProfileFields.cshtml` |
| `/Account/Profile` | Hồ sơ cá nhân | `#HoVaTen`, `#SoDienThoai`, `#Email`, `main form[method="post"] button` | `1` mỗi cái (**phải scope `main`** vì navbar có form POST Logout) | `Account/Profile.cshtml#L4` |
| `/Account/Denied` | Từ chối quyền | `main h1` (`"Bạn chưa có quyền truy cập"`) | `1` (LIVE khi Khách vào `/Admin` hoặc `/Admin/Management/Users`) | `Account/Denied.cshtml#L4` |
| `/Bookings` | Danh sách đơn | `main h1`, `article.card` / `.empty-state`, `a[href*="/Bookings/Details/"]` | `1` / danh sách (LIVE) | `Bookings/Index.cshtml#L7-L78` |
| `/Bookings/Details/{id}` | Đếm ngược, QR, Hủy đơn | `#countdown`, `#checkin-qr-card`, `details.editor-section summary`, `details.editor-section input[name="Reason"]` | Xác nhận từ nguồn (sẽ kiểm chứng LIVE khi chạy ca `BOOK_01`/`BOOK_04`) | `Bookings/Details.cshtml#L40,L56,L209,L214` |
| `/Wallet` | Nạp tiền ví | `#walletDepositAmount`, `form[action*="/Wallet/NapTien"] button[type="submit"]` | `1` mỗi cái (LIVE); Khách không có `details.editor-section` (`[0]`) | `Wallet/Index.cshtml#L40-L46` |

---

## 4. Quy tắc Validation, Lỗi web xác nhận & Chênh lệch Code ↔ Web thật

### 4.1 Quy tắc Validation (trích nguồn `origin/master` `b5645cf`)
- **Đăng ký (`ViewModels/AccountModels.cs#L6-L17`, `Controllers/AccountController.cs#L79-L115`, `Views/Account/Register.cshtml#L39-L84`):**
  - `HoVaTen`: bắt buộc, ≤ 100 ký tự → `"Vui lòng nhập họ và tên."`
  - `SoDienThoai`: `^0[0-9]{9}$` → `"Số điện thoại gồm 10 chữ số, bắt đầu bằng 0."`
  - `Email`: `^[a-zA-Z0-9]+([._%+-][a-zA-Z0-9]+)*@gmail\.com$`, ≤ 255 ký tự (có JS chặn trước khi submit + server-side) → `"Vui lòng nhập địa chỉ Gmail hợp lệ (example@gmail.com)"`
  - `Password`: 8–128 ký tự → `"Mật khẩu phải từ 8 đến 128 ký tự."`
  - `ConfirmPassword`: khớp `Password` → `"Mật khẩu xác nhận không khớp."`
  - Trùng SĐT/Email: `"Số điện thoại đã được sử dụng."` / `"Email đã được sử dụng."`
  - Thành công: redirect `/Account/Login` kèm `"Đăng ký thành công. Bạn có thể đăng nhập."`
- **Đăng nhập (`ViewModels/AccountModels.cs#L18-L24`, `Controllers/AccountController.cs#L41-L56`):**
  - Sai thông tin / tài khoản khóa: `"Thông tin đăng nhập không hợp lệ hoặc tài khoản đã ngừng hoạt động."`
  - Chống Open Redirect: `Url.IsLocalUrl(model.ReturnUrl)` (`AccountController.cs#L55`).
- **Tìm sân (`Controllers/CourtsController.cs#L10`):** `page < 1`, `page > 10000`, hoặc `ModelState` lỗi (`sportId=abc`) → HTTP `400`.
- **Ví (`Controllers/WalletController.cs#L18-L25`, `ViewModels/PaymentModels.cs#L197-L201`):** `Amount` trong `[1000, 100000000]`; nhỏ hơn `1000` bị chặn cả HTML5 `min="1000"` và server `BusinessException("Số tiền nạp ví không hợp lệ (tối thiểu 1.000 đ).")`.

### 4.2 Lỗi web thật & Nghi vấn đã kiểm chứng
1. **LỖI WEB XÁC NHẬN (`LOGIN_04`):** Bỏ trống form `/Account/Login` và submit trên web thật trả về thông báo **tiếng Anh**:
   > `"The Số điện thoại hoặc email field is required. The Mật khẩu field is required."`
   - Nguyên nhân: `ViewModels/AccountModels.cs#L20-L21` dùng `[Required]` không khai báo `ErrorMessage` tiếng Việt.
   - Quy ước: giữ **FAIL** trong bộ đầy đủ, ghi `BugReport`, **không** đưa vào `Category("CI")`.
2. **NGHI VẤN `SEARCH_07` (`asp-route-area`):**
   - `Views/Courts/Index.cshtml#L48,L52,L115,L136,L140` dùng `asp-route-area="@ViewBag.Area"`.
   - Kiểm chứng LIVE với `area=Thủ Đức`: sinh đúng `/Courts?sportId=...&area=Th%E1%BB%A7%20%C4%90%E1%BB%A9c` (PASS vì `"Thủ Đức"` không trùng tên MVC Area đã đăng ký).
   - Biên rủi ro: nếu nhập đúng tên Area (`Admin` / `CoSo`), `asp-route-area` có thể khớp `{area:exists}` — sẽ kiểm chứng bằng ca biên `SEARCH_10`.

### 4.3 Chênh lệch giữa GitHub `origin/master` (`b5645cf`) và Web đang triển khai (`quanlysanbai-nhatphuong.xyz`)
1. **`/Admin/Management/Orders` & `/Admin/Management/UserDetails`:**
   - Trên GitHub `origin/master` (`b5645cf`): `Areas/Admin/Controllers/ManagementController.cs` **không có** action `Orders` hay `UserDetails` (chỉ có `Users`, `SetActive`, `Facilities`, `Review`).
   - Trên web thật `https://quanlysanbai-nhatphuong.xyz/`: `/Admin/Management/Orders` **tồn tại và trả `200 OK`** (`h1 = "Đơn đặt sân toàn hệ thống"`), cho thấy bản deploy đang chạy build mới hơn từ working tree cục bộ tại `D:\QuanLysanBai` (chưa push lên GitHub).
   - **Hệ quả cho test:** Các ca kiểm thử phân quyền/chỉ đọc của Admin chỉ dựa trên các route ổn định có trên cả `origin/master` và web thật (`/Admin`, `/Admin/Management/Users`, `/Admin/Management/Facilities`).
2. **Commit `b5645cf` trên `origin/master`:**
   - Đã cập nhật 5 file về thu tiền quầy & SignalR (`Areas/CoSo/Controllers/OrdersController.cs`, `Areas/CoSo/Views/Orders/Index.cshtml`, `Services/OperationService.cs`, `ViewModels/OperationModels.cs`, `wwwroot/js/realtime.js`). Không ảnh hưởng tới luồng khách hàng đặt `TAI_QUAY` và hủy đơn, nhưng cần lưu ý SignalR có thể tự reload lịch sân khi có cập nhật.

---

## 5. Rủi ro kỹ thuật & Quyết định CI/CD (đã thống nhất)

- **Rate limit 30 POST/phút/IP (`Program.cs#L79-L101`):** Đăng nhập 1 lần/vai trò rồi tái sử dụng cookie; fixture auth gắn `[NonParallelizable]` + bộ giãn nhịp tập trung; `LevelOfParallelism(2)`.
- **HealthCheck web sống:** Đầu suite kiểm tra `GET /Courts`; nếu tunnel tắt/lỗi mạng → dừng với trạng thái `BLOCKED` (trên CI job phải **đỏ** và ghi `BLOCKED`).
- **Quyết định CI (`.github/workflows/tests.yml`):**
  - Chạy khi `push` và `pull_request` vào `main`.
  - Giữ job `SauceDemo.Tests` (24 ca).
  - Thêm job `QuanLySanBai.Tests` lọc `--filter "Category=CI"` (chỉ gồm các ca **chỉ đọc, không đăng nhập**, không gồm `LOGIN_04`).
  - Minh chứng CI Đỏ → Xanh thực hiện đúng đề Lab 8, ghi rõ trong commit là lỗi cố ý để minh họa.
