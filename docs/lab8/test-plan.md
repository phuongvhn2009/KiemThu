# Giai đoạn 2 — Kế hoạch Kiểm thử (Test Plan) & Bảng đối chiếu Đề Lab 8

- **Dự án kiểm thử mới:** `QuanLySanBai.Tests/` (.NET 10, NUnit 4.3.2, Selenium WebDriver 4.52.0, SQLite, ClosedXML)
- **Dự án giữ nguyên:** `SauceDemo.Tests/` (Lab 1–7 vẫn build & chạy độc lập)
- **Đối tượng kiểm thử:** `https://quanlysanbai-nhatphuong.xyz/`
- **Tổng số ca kiểm thử thiết kế:** **49 ca** (vượt mức tối thiểu 40 ca; đã đếm tự động bằng script ở mục 4)

---

## 1. Bảng đối chiếu Yêu cầu Đề Lab 8 (PDF) → Đáp ứng → Minh chứng

| Phần & Tiêu chí trong Đề Lab 8 | Tỷ trọng | File / Ca test đáp ứng | Minh chứng nộp |
|---|---|---|---|
| **A. Framework hoàn chỉnh:** Đủ 6 thư mục `Pages/ Tests/ Core/ Config/ Data/ Utilities/` (+ `Reporting/`), namespace khớp thư mục; có `BasePage` + `BaseTest`; tách config (`appsettings.json`, `appsettings.local.example.json`) & data (SQLite, không hard-code); chạy song song; **0 `Thread.Sleep`**. | 25% | `QuanLySanBai.Tests/` (`Config/`, `Core/`, `Pages/`, `Tests/`, `Data/seed.sql`, `Utilities/`, `Reporting/`) + giữ nguyên `SauceDemo.Tests/`. Kiểm tra tĩnh: 0 `By.` trong `Tests/`, 0 `Assert` trong `Pages/`, 0 `Thread.Sleep`. | Mã nguồn trên GitHub + kết quả kiểm tra tĩnh trong `docs/lab8.md` |
| **B. Bộ ca kiểm thử & báo cáo:** 15–20+ ca chất lượng, chạy **3 lần liên tiếp** kiểm chứng ổn định, có logging + báo cáo (Excel 6 sheet, HTML, PDF tiếng Việt, TRX) + ảnh minh chứng mọi ca + phần dùng AI (prompt + bảng giữ/bỏ). | 20% | **49 ca** trên `QuanLySanBai.Tests` (7 fixture) + **24 ca** `SauceDemo.Tests`. Tự xuất `BaoCao_Lab8_{thoigian}.xlsx`, `.html`, `.pdf`, `.trx`, ảnh `{MaTC}_{buoc}_{PASS\|FAIL}_{ts}.png`, nén `.zip`. | `reports/{thoigian}/`, `screenshots/lab8/` (ảnh báo cáo HTML/Excel/PDF), `docs/lab8.md`, `docs/lab7.md` |
| **C. Quy trình Git:** ≥ 1 nhánh tính năng, commit chuẩn **Conventional Commits**, ≥ 1 **Pull Request thật đã merge**, `main` luôn xanh, chụp trang PR (diff + nút merge). | 20% | Nhánh `feat/lab8-quanlysanbai`, commit theo Conventional Commits, tạo và merge PR vào `main` sau khi bạn duyệt. Trước mỗi commit kiểm tra `git status` không có file mật khẩu. | Lịch sử commit/PR trên GitHub + `screenshots/lab8/pr-merge.png` |
| **D. CI với GitHub Actions:** `.github/workflows/tests.yml` chạy khi `push` & `pull_request` vào `main`; trạng thái mới nhất **XANH**; chứng minh CI hoạt động (**làm trên Pull Request, không đẩy commit lỗi vào `main`**, ghi rõ commit là lỗi cố ý để minh họa → chụp ĐỎ + log → sửa lại XANH); gắn **CI badge** lên đầu README. | 20% | `.github/workflows/tests.yml` gồm 2 job: `saucedemo` (`SauceDemo.Tests`) và `quanlysanbai-ci` (`QuanLySanBai.Tests --filter "Category=CI"`, chỉ đọc không đăng nhập; web chết → job đỏ & ghi `BLOCKED`). Thử sớm kết nối GitHub Actions qua tunnel. | Badge trên `README.md` + `screenshots/lab8/ci-red.png`, `ci-red-log.png`, `ci-green.png` |
| **E. README & GitHub profile:** README đủ 5 mục (mô tả 1 câu, công nghệ, cấu trúc thư mục, cách chạy kèm `appsettings.local.example.json` **đã test chạy thật trên thư mục trống**, ảnh minh họa + CI badge); ghim repo lên profile + chỉnh avatar/bio; rà soát **0 mật khẩu/token/API key**; 1 trang ngắn **thẩm định AI**. | 15% | Cập nhật `README.md`, thêm `QuanLySanBai.Tests/Config/appsettings.local.example.json` (thiếu file mật khẩu thì ca cần đăng nhập báo `BLOCKED`), tạo `docs/lab8/tham-dinh-ai.md`, rà soát secrets toàn repo. | `README.md`, `docs/lab8/tham-dinh-ai.md`, `screenshots/lab8/github-profile.png` |

---

## 2. Quy ước Phân nhóm `[Category]`, Giãn nhịp Auth & An toàn Dữ liệu

- **`CI`**: Chỉ gồm các ca **chỉ đọc, không đăng nhập** (trên `/Courts`, `/Courts/Details`, HTTP status, bảo mật ẩn danh) — chạy trong GitHub Actions job `quanlysanbai-ci`. Không gồm `LOGIN_04` (lỗi web đã biết) và không ghi DB thật.
- **`Smoke`**: Các ca cốt lõi (tìm sân, chi tiết sân, đăng nhập hợp lệ, đặt & hủy `TAI_QUAY`).
- **Song song & Giãn nhịp tập trung:**
  - `[assembly: Parallelizable(ParallelScope.Fixtures)]`, `[assembly: LevelOfParallelism(2)]`.
  - **Mọi POST đăng nhập / đăng ký ở bất kỳ fixture nào** (gồm `LoginTests`, `RegisterTests`, `COURT_06`, `SEC_04`, `SessionCookieCache`) đều đi qua **`AuthRateLimiter`** dùng chung (đảm bảo luôn dưới 30 POST/phút/IP).
  - `RegisterTests` và `LoginTests` gắn `[NonParallelizable]`.
  - Thiếu `appsettings.local.json` / biến môi trường mật khẩu → các ca cần đăng nhập báo trạng thái **`BLOCKED`** (không crash, không đếm thành lỗi chức năng).

---

## 3. Danh sách 49 Ca Kiểm Thử Chi Tiết

### Module 1: Tìm sân — `SearchCourtsTests` (10 ca)

| Mã TC | Tên kịch bản | Loại | Ưu tiên | Category | Nguồn dữ liệu | Kết quả mong đợi |
|---|---|---|---|---|---|---|
| `SEARCH_01` | Mở `/Courts` hiển thị danh sách sân công khai | Positive | P0 | `Search`, `Smoke`, `CI` | Config | Có ≥ 1 `.sb-court-list-card`, mỗi thẻ có tên sân, địa chỉ và link `"Xem lịch và đặt sân"` trỏ `/Courts/Details/{id}` |
| `SEARCH_02` | Lọc theo từng môn thể thao (data-driven) | Positive | P1 | `Search`, `CI` | SQLite (`SearchSportCases`) | URL chứa `sportId=...`, chip môn tương ứng `.is-active`, mọi thẻ sân đúng môn (hoặc `.empty-state`) |
| `SEARCH_03` | Lọc theo khu vực `"Thủ Đức"` | Positive | P1 | `Search`, `CI` | SQLite (`SearchAreaCases`) | URL chứa `area=`, `#filterArea` giữ `"Thủ Đức"`, có ≥ 1 sân và mọi địa chỉ chứa `"Thủ Đức"` |
| `SEARCH_04` | Lọc khu vực không tồn tại | Negative | P1 | `Search`, `CI` | SQLite (`SearchAreaCases`) | 0 thẻ sân, hiển thị `.empty-state` chứa `"Không có sân phù hợp"` và nút `"Xem tất cả sân"` |
| `SEARCH_05` | Lọc theo ngày mai (UTC+7) | Positive | P1 | `Search`, `CI` | Runtime (`Today+1`) | URL chứa `date=yyyy-MM-dd`, `#filterDate` giữ ngày mai, sân trả về còn khung đặt được |
| `SEARCH_06` | Kết hợp đồng thời Môn + Khu vực + Ngày mai | Positive | P1 | `Search`, `CI` | SQLite + Runtime | Kết quả thỏa cả 3 tiêu chí; `#filterSport`, `#filterArea`, `#filterDate` giữ đúng giá trị |
| `SEARCH_07` | Đã lọc khu vực `"Thủ Đức"` rồi bấm chip môn và `"Xem khung giờ"` | Positive | P1 | `Search`, `CI` | SQLite | Vẫn ở `/Courts`, giữ `area=Thủ Đức` trên URL và `#filterArea` |
| `SEARCH_08` | Tham số biên/sai kiểu: `page=0`, `page=10001`, `sportId=abc` (data-driven) | Boundary | P1 | `Search`, `CI` | SQLite (`InvalidQueryCases`) | `HttpClient` nhận đúng HTTP `400 BadRequest` |
| `SEARCH_09` | Nhập SQLi `' OR 1=1 --` và XSS `<script>alert(1)</script>` vào ô khu vực | Security | P1 | `Search`, `CI` | SQLite (`SecurityInputCases`) | HTTP `200` (không `500`), không thực thi script, hiển thị `.empty-state` an toàn |
| `SEARCH_10` | Biên nghi vấn `asp-route-area`: lọc `area=Admin` rồi kiểm tra link chip môn | Boundary | P2 | `Search` | SQLite | Link chip môn phải giữ ở `/Courts?area=Admin`, không trỏ sang route MVC Area `/Admin/...` |

### Module 2: Chi tiết sân & Bảng chọn nhanh — `CourtDetailsTests` (7 ca)

| Mã TC | Tên kịch bản | Loại | Ưu tiên | Category | Nguồn dữ liệu | Kết quả mong đợi |
|---|---|---|---|---|---|---|
| `COURT_01` | Mở chi tiết sân từ danh sách `/Courts` | Positive | P0 | `CourtDetails`, `Smoke`, `CI` | Runtime (sân đầu) | URL `/Courts/Details/{id}`, đúng tên sân (`main h1`), địa chỉ và danh sách `.slot-card` |
| `COURT_02` | Đổi ngày bằng `#datePicker` sang ngày kia (`Today+2`) | Positive | P1 | `CourtDetails`, `CI` | Runtime (`Today+2`) | Form tự submit, URL cập nhật `?date=yyyy-MM-dd` và `#datePicker` giữ ngày mới |
| `COURT_03` | Xem lịch ngày quá khứ (`Today-1`) | Boundary | P1 | `CourtDetails`, `CI` | Runtime (`Today-1`) | 0 khung `.slot-card.is-open`, hiển thị banner không còn khung trống |
| `COURT_04` | Truy cập `/Courts/Details/999999999` (ID không tồn tại) | Negative | P1 | `CourtDetails`, `CI` | SQLite | `HttpClient` trả HTTP `404 NotFound` |
| `COURT_05` | Chọn khung giờ khác nhau trên `#quickSlotPanel` ở `/Courts?date=ngày mai` | Positive | P1 | `CourtDetails`, `CI` | Runtime (sân ≥ 2 khung trống) | `#qsTime`, `#qsPrice`, `#qsDeposit` cập nhật khớp `data-time`, `data-price`, `data-deposit` |
| `COURT_06` | Chưa đăng nhập bấm `"Đăng nhập để đặt sân"` trên khung trống rồi đăng nhập (qua `AuthRateLimiter`) | Positive | P1 | `CourtDetails` | `appsettings.local.json` | Hiện nút `"Đăng nhập để đặt sân"` có `returnUrl`; đăng nhập xong quay lại đúng `/Courts/Details/{id}?date=...` |
| `COURT_07` | Mở thư viện ảnh Lightbox (`#courtGalleryZoomTrigger`) và mở rộng chính sách hủy/đổi | Positive | P2 | `CourtDetails`, `CI` | Runtime | `#courtLightboxModal` mở & đóng được; `details.config-section` hiển thị nội dung chính sách |

### Module 3: Đăng ký tài khoản — `RegisterTests` (8 ca, `[NonParallelizable]`, mọi POST qua `AuthRateLimiter`)

| Mã TC | Tên kịch bản | Loại | Ưu tiên | Category | Nguồn dữ liệu | Kết quả mong đợi |
|---|---|---|---|---|---|---|
| `REG_01` | Đăng ký hợp lệ (`AUTOTEST ...`, Gmail & SĐT 10 số ngẫu nhiên) | Positive | P0 | `Register` | Runtime (ghi nhận trong báo cáo) | Redirect `/Account/Login`, `.alert-success` chứa `"Đăng ký thành công. Bạn có thể đăng nhập."` |
| `REG_02` | Bỏ trống từng trường bắt buộc (Họ tên / SĐT / Email / Mật khẩu) — data-driven | Negative | P1 | `Register` | SQLite (dùng SĐT đã tồn tại khi trường SĐT không trống để tránh tạo rác) | Ở lại `/Account/Register`, hiện lỗi đúng `[data-valmsg-for="..."]` |
| `REG_03` | SĐT sai định dạng: 9 số, 11 số, không bắt đầu bằng 0, có chữ — data-driven | Boundary | P1 | `Register` | SQLite (`RegisterPhoneCases`) | Ở lại `/Account/Register`, `[data-valmsg-for="SoDienThoai"]` = `"Số điện thoại gồm 10 chữ số, bắt đầu bằng 0."` |
| `REG_04` | Email không phải Gmail (`yahoo.com`, `outlook.com`, thiếu `@`, **khoảng trắng ở giữa** `test user@gmail.com`) — data-driven, dùng SĐT đã tồn tại `0991111103` | Negative | P1 | `Register` | SQLite (`RegisterEmailCases`) | Bị chặn, `[data-valmsg-for="Email"]` = `"Vui lòng nhập địa chỉ Gmail hợp lệ (example@gmail.com)"` (không tạo tài khoản kể cả nếu lọt validation) |
| `REG_05` | Biên mật khẩu 7 ký tự (từ chối) và 129 ký tự: kiểm tra `maxlength="128"` trên DOM (không submit tạo tài khoản); thử validation server 129 ký tự bằng cách bỏ `maxlength` qua JS + dùng SĐT đã tồn tại `0991111103` | Boundary | P1 | `Register` | SQLite (`RegisterPasswordBoundaryCases`) | 7 ký tự → `"Mật khẩu phải từ 8 đến 128 ký tự."`; DOM `maxlength="128"` chặn ở 128 ký tự; khi bỏ `maxlength` bằng JS và gửi 129 ký tự → server từ chối `"Mật khẩu phải từ 8 đến 128 ký tự."` |
| `REG_06` | Biên mật khẩu hợp lệ 8 ký tự và 128 ký tự (dùng SĐT đã tồn tại `0991111103` để không tạo rác) | Boundary | P2 | `Register` | SQLite | Không phát sinh lỗi validation tại `[data-valmsg-for="Password"]` |
| `REG_07` | Xác nhận mật khẩu không khớp (dùng SĐT đã tồn tại `0991111103`) | Negative | P1 | `Register` | SQLite | Ở lại `/Account/Register`, `[data-valmsg-for="ConfirmPassword"]` = `"Mật khẩu xác nhận không khớp."` |
| `REG_08` | Trùng SĐT (`0991111103`) và trùng Gmail đã đăng ký (dùng Gmail `AUTOTEST` do helper lazy tạo/dùng lại, không phụ thuộc thứ tự chạy, không dùng `@qlsb.example.test`) | Negative | P1 | `Register` | Runtime + Config | Ở lại `/Account/Register`, hiện `"Số điện thoại đã được sử dụng."` (khi trùng SĐT) và `"Email đã được sử dụng."` (khi trùng Gmail) |

### Module 4: Đăng nhập & Đăng xuất — `LoginTests` (6 ca, `[NonParallelizable]`, mọi POST qua `AuthRateLimiter`)

| Mã TC | Tên kịch bản | Loại | Ưu tiên | Category | Nguồn dữ liệu | Kết quả mong đợi |
|---|---|---|---|---|---|---|
| `LOGIN_01` | Đăng nhập hợp lệ bằng Số điện thoại (`0991111103`) | Positive | P0 | `Login`, `Smoke` | `appsettings.local.json` | Chuyển về `/Courts`, `body[data-signed-in="true"]`, `.role-label` = `"Khách hàng"` |
| `LOGIN_02` | Đăng nhập hợp lệ bằng Email (`customer@qlsb.example.test`) | Positive | P1 | `Login` | `appsettings.local.json` | Chuyển về `/Courts`, `body[data-signed-in="true"]` |
| `LOGIN_03` | Sai mật khẩu / tài khoản không tồn tại / chuỗi SQLi `' OR 1=1 --` — data-driven | Negative | P1 | `Login` | SQLite (`LoginInvalidCases`) | Ở lại `/Account/Login`, `.validation-summary-errors` = `"Thông tin đăng nhập không hợp lệ hoặc tài khoản đã ngừng hoạt động."` |
| `LOGIN_04` | Bỏ trống SĐT/Email và Mật khẩu rồi bấm Đăng nhập | Negative | P1 | `Login` | SQLite | Ở lại `/Account/Login`, thông báo lỗi phải **bằng tiếng Việt** *(Lỗi web đã xác nhận: trả tiếng Anh → giữ **FAIL**, lập BugReport, không nằm trong `CI`)* |
| `LOGIN_05` | Đăng xuất qua `POST /Account/Logout` | Positive | P0 | `Login`, `Smoke` | `appsettings.local.json` | `body[data-signed-in="false"]`, mở `/Bookings` bị chuyển về `/Account/Login?ReturnUrl=%2FBookings` |
| `LOGIN_06` | Đăng nhập SĐT có khoảng trắng đầu/cuối (`" 0991111103 "`) | Boundary | P2 | `Login` | `appsettings.local.json` | Server `.Trim()` thành công → đăng nhập được (`data-signed-in="true"`) |

### Module 5: Đặt sân & Hủy đơn (`TAI_QUAY`) — `BookingTests` (6 ca)

| Mã TC | Tên kịch bản | Loại | Ưu tiên | Category | Nguồn dữ liệu | Kết quả mong đợi |
|---|---|---|---|---|---|---|
| `BOOK_01` | Đặt khung giờ trống (ngày mai+), chọn `TAI_QUAY` qua `#bookingModal` | Positive | P0 | `Booking`, `Smoke` | Runtime (tự tìm sân & khung `Trống`) | Redirect `/Bookings/Details/{id}`, `.alert-success` chứa `"Đặt giữ chỗ thành công"`, trạng thái `"Chờ thanh toán"`, có `#countdown`, giá & cọc khớp lịch. *(TearDown hủy đơn)* |
| `BOOK_02` | Đơn vừa tạo xuất hiện trong `/Bookings` ("Đơn của tôi") | Positive | P1 | `Booking` | Runtime | Mở `/Bookings` thấy đúng `MaDatSan`, trạng thái `"Chờ thanh toán"`, tên sân & khung giờ. *(TearDown hủy đơn)* |
| `BOOK_03` | Khung giờ vừa đặt không thể đặt lại được | Negative | P1 | `Booking` | Runtime | Mở lại `/Courts/Details/{id}?date=...`, khung chuyển sang `.is-mine`, không còn `[data-open-booking]`. *(TearDown hủy đơn)* |
| `BOOK_04` | Hủy đơn chưa thu tiền (`details.editor-section`, nhập lý do, xác nhận `#sbConfirmOk`) | Positive | P0 | `Booking`, `Smoke` | Runtime | Đơn chuyển sang `"Đã hủy"`, quay lại lịch sân khung mở lại thành `"Trống"` (`.is-open`) |
| `BOOK_05` | Bấm `"Hủy"` ở modal xác nhận `#sbConfirmModal` khi hủy đơn | Negative | P1 | `Booking` | Runtime | Modal đóng, đơn **vẫn giữ nguyên** `"Chờ thanh toán"`. *(TearDown hủy đơn)* |
| `BOOK_06` | Đặt sân nhanh từ `#quickBookForm` trên `/Courts?date=ngày mai` với `TAI_QUAY` | Positive | P2 | `Booking` | Runtime | Redirect `/Bookings/Details/{id}`, trạng thái `"Chờ thanh toán"`. *(TearDown hủy đơn)* |

### Module 6: Phân quyền & Bảo mật — `SecurityAndRoleTests` (7 ca)

| Mã TC | Tên kịch bản | Loại | Ưu tiên | Category | Nguồn dữ liệu | Kết quả mong đợi |
|---|---|---|---|---|---|---|
| `SEC_01` | Chưa đăng nhập truy cập `/Bookings`, `/Wallet`, `/Account/Profile`, `/Admin` (data-driven) | Security | P0 | `Security`, `CI` | SQLite (`ProtectedRouteCases`) | HTTP `302` chuyển hướng `/Account/Login?ReturnUrl=...` |
| `SEC_02` | Khách (`0991111103`) truy cập `/Admin` và `/Admin/Management/Users` | Security | P0 | `Security` | `appsettings.local.json` | Chuyển `/Account/Denied`, hiển thị `"Bạn chưa có quyền truy cập"` (HTTP `403`) |
| `SEC_03` | Khách mở `/Bookings/Details/999999999` (ID không tồn tại) | Security | P1 | `Security` | `appsettings.local.json` | Trả HTTP `404 NotFound` |
| `SEC_04` | Open Redirect: đăng nhập với `ReturnUrl=https://evil.example.com` và `//evil.example.com` (qua `AuthRateLimiter`) | Security | P0 | `Security` | SQLite + Config | Đăng nhập xong chuyển hướng nội bộ về `quanlysanbai-nhatphuong.xyz`, không chuyển ra domain ngoài |
| `SEC_05` | Chủ cơ sở (`0991111102`) truy cập `/CoSo` (chỉ đọc) | Positive | P1 | `Security` | `appsettings.local.json` | Vào được `/CoSo`, `.role-label` = `"Chủ cơ sở"`, không sửa dữ liệu |
| `SEC_06` | Admin (`0991111101`) truy cập `/Admin` và `/Admin/Management/Users` (chỉ đọc) | Positive | P1 | `Security` | `appsettings.local.json` | Vào được `/Admin` và `/Admin/Management/Users`, `.role-label` = `"Quản trị viên"`, không sửa dữ liệu |
| `SEC_07` | IDOR chéo tài khoản: Khách tạo đơn `TAI_QUAY`, Chủ sân (`0991111102`) mở `/Bookings/Details/{id}` của đơn đó | Security | P0 | `Security` | Runtime + Config | Chủ sân nhận HTTP `404 NotFound` (không xem được đơn của khách qua endpoint khách hàng); sau đó Khách tự động hủy đơn trong `TearDown` |

### Module 7: Hồ sơ & Ví điện tử — `ProfileAndWalletTests` (5 ca)

| Mã TC | Tên kịch bản | Loại | Ưu tiên | Category | Nguồn dữ liệu | Kết quả mong đợi |
|---|---|---|---|---|---|---|
| `PROFILE_01` | Mở `/Account/Profile` hiển thị đúng thông tin tài khoản đang đăng nhập | Positive | P1 | `ProfileWallet` | `appsettings.local.json` | `#HoVaTen` không rỗng, `#SoDienThoai` = `0991111103`, `#Email` = `customer@qlsb.example.test` |
| `PROFILE_02` | Bỏ trống Họ tên trên `/Account/Profile` và bấm Lưu | Negative | P2 | `ProfileWallet` | SQLite | Bị chặn validation (không ghi đè hồ sơ thật), hiển thị lỗi yêu cầu nhập Họ và tên |
| `PROFILE_03` | Nghi vấn lưu hồ sơ không đổi gì với tài khoản demo (`customer@qlsb.example.test`) | Negative | P1 | `ProfileWallet` | `appsettings.local.json` | Theo nghiệp vụ, lưu hồ sơ hiện có không đổi gì phải thành công (`"Đã cập nhật hồ sơ."`). *(Nghi vấn theo code `ProfileModel`: `@qlsb.example.test` không qua luật Gmail — chạy thật để kết luận; nếu web chặn tài khoản demo của chính mình → giữ FAIL & ghi BugReport)* |
| `WALLET_01` | Nạp ví dưới 1.000 đ (`0`, `500`, `-1000`) bị chặn, không tạo giao dịch | Boundary | P1 | `ProfileWallet` | SQLite (`WalletInvalidCases`) | Bị chặn submit, vẫn ở `/Wallet`, danh sách nạp tiền không tăng |
| `WALLET_02` | Khách mở `/Wallet` thấy số dư khả dụng và **không** thấy khung rút tiền dành cho Chủ sân | Positive | P2 | `ProfileWallet` | `appsettings.local.json` | Hiển thị số dư khả dụng (`đ`), 0 `details.editor-section`, có thông báo rút tiền chỉ dành cho Chủ sân |

---

## 4. Tổng hợp phân bổ ca kiểm thử (đếm bằng script từ bảng mục 3)

| Phân loại | Số lượng |
|---|---|
| **Tổng số ca kiểm thử** | **49 ca** |
| Positive | **23 ca** |
| Negative | **12 ca** |
| Boundary | **8 ca** |
| Security | **6 ca** |
| Ca gắn `Category("CI")` (chỉ đọc, không đăng nhập) | **16 ca** (`SEARCH_01–09`, `COURT_01–05`, `COURT_07`, `SEC_01`) |
| Ca lỗi web đã biết / nghi vấn cần chạy thật | `LOGIN_04` (đã xác nhận), `SEARCH_10` (nghi vấn), `PROFILE_03` (nghi vấn) |
