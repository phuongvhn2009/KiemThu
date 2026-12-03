# Lab 8 — Báo cáo Tổng kết Kiểm thử Tự động `QuanLySanBai.Tests`

- **Đối tượng kiểm thử:** `https://quanlysanbai-nhatphuong.xyz/` (ASP.NET Core MVC)
- **Repo kiểm thử:** `https://github.com/phuongvhn2009/KiemThu` (nhánh `feat/lab8-quanlysanbai`)
- **Tài liệu liên quan:**
  - Khảo sát & bảng locator kiểm chứng 1 of 1: [docs/lab8/nghien-cuu.md](lab8/nghien-cuu.md)
  - Test Plan 49 ca & bảng đối chiếu Đề Lab 8: [docs/lab8/test-plan.md](lab8/test-plan.md)
  - Thẩm định AI (1 trang): [docs/lab8/tham-dinh-ai.md](lab8/tham-dinh-ai.md)

---

## 1. Hướng dẫn chạy kiểm thử

```powershell
# 1. Sao chép file cấu hình cục bộ (đã gitignore) và điền mật khẩu demo
Copy-Item QuanLySanBai.Tests/Config/appsettings.local.example.json QuanLySanBai.Tests/Config/appsettings.local.json

# 2. Chạy toàn bộ 49 ca + tự xuất Excel (6 sheet), HTML, PDF, TRX, ảnh & ZIP
.\run-tests.ps1

# 3. Chạy bộ chỉ đọc không cần đăng nhập (16 ca giống GitHub Actions CI)
.\run-tests.ps1 -Filter "Category=CI" -NoOpen

# 4. Kiểm chứng SauceDemo.Tests (Lab 1–7 không bị ảnh hưởng)
dotnet test SauceDemo.Tests/SauceDemo.Tests.csproj -c Release
```

> Thiếu `appsettings.local.json` (hoặc biến môi trường mật khẩu): các ca `Category=CI` vẫn chạy bình thường, các ca cần đăng nhập tự động báo trạng thái **`BLOCKED`**. Web không truy cập được: health-check đầu suite dừng sớm và báo **`BLOCKED`**.

---

## 2. Kết quả chạy kiểm chứng ổn định 3 lần liên tiếp (Giai đoạn 5)

### 2.1 Bộ đầy đủ 49 ca (`QuanLySanBai.Tests`)

| Lần chạy | Thư mục báo cáo | Tổng TC | PASS | FAIL | SKIP | BLOCKED | Thời gian | Ghi chú phân loại |
|---|---|---:|---:|---:|---:|---:|---:|---|
| **Lần 1/3** | `reports/20261201_213412/` | 49 | 46 | 3 | 0 | 0 | 3m 38s | 3 lỗi thật của web (`LOGIN_04`, `PROFILE_03`, `SEARCH_10`) |
| **Lần 2/3** | `reports/20261201_220018/` | 49 | 45 | 4 | 0 | 0 | 3m 04s | 3 lỗi web + phát hiện **1 ca flaky (`SEARCH_05`)** do race condition sau click submit |
| **Lần 3/3** | `reports/20261201_220333/` | 49 | 46 | 3 | 0 | 0 | 2m 44s | 3 lỗi thật của web (`LOGIN_04`, `PROFILE_03`, `SEARCH_10`) |

- **Xử lý flaky phát hiện ở Lần 2/3 (`SEARCH_05` — LỖI AUTOMATION):**
  - *Nguyên nhân:* `CourtsPage.LocSan` bấm nút submit form GET `/Courts` rồi gọi ngay `ChoTrangSanSang()` và `Tim(_filterSport)` khi DOM trang cũ vẫn ở trạng thái `complete`, nên đọc URL cũ `/Courts` trước khi trình duyệt kịp điều hướng sang `/Courts?date=...`.
  - *Cách sửa:* Chờ phần tử `#filterSport` cũ trở thành `StaleElementReferenceException` trước khi gọi `ChoTrangSanSang()` (thuần Explicit Wait, 0 `Thread.Sleep`).
  - *Kiểm chứng sau sửa:* Chạy lại bộ `Category=CI` (16 ca, gồm `SEARCH_05`) **3 lần liên tiếp** → **16/16 PASS cả 3 lần** (`41s`, `55s`, `52s`), hết hoàn toàn hiện tượng flaky.
- **Kiểm chứng `SauceDemo.Tests` (Lab 1–7):** **24/24 PASS** (`0 FAIL`, `0 SKIP`, `1m 10s`), build 0 warning, 0 error.

### 2.2 Đối chiếu toàn vẹn báo cáo (Lần 1/3 & Lần 3/3)

- **TRX ↔ Excel 6 sheet (`TongQuan`, `TestCases`, `Passed`, `Failed`, `BugReport`, `TruyVet`) ↔ HTML ↔ PDF:** khớp tuyệt đối `49 = 46 PASS + 3 FAIL + 0 SKIP + 0 BLOCKED`.
- **Ảnh minh chứng:** `Referenced = 49, Missing = 0, TotalPNGs = 56` (mọi ca PASS & FAIL đều có ảnh kết thúc; các ca nhiều bước như `BOOK_01`, `LOGIN_01` có thêm ảnh từng bước; 3 ca FAIL có thêm ảnh bug + PageSource HTML).
- **An toàn dữ liệu:** Mọi đơn `TAI_QUAY` (`BOOK_01`–`06`, `SEC_07`) đều được hủy sạch về `"Đã hủy"`; không giao dịch tiền thật; không lộ mật khẩu.

---

## 3. Phân loại lỗi & Danh sách BugReport (3 lỗi thật của website)

Theo nguyên tắc trung thực, 3 ca FAIL dưới đây đều là **lỗi thật của website** — **giữ nguyên FAIL** trong bộ đầy đủ, không nới Assert, và được tự động ghi vào sheet `BugReport` của file Excel:

| Bug ID | Mã TC | Tiêu đề lỗi | Mức độ / Ưu tiên | Bước tái hiện | Mong đợi | Thực tế |
|---|---|---|---|---|---|---|
| `BUG_SEARCH_10` | `SEARCH_10` | `asp-route-area` xung đột với MVC Area khi lọc khu vực `"Admin"` | Medium / P2 | 1. Mở `/Courts?area=Admin`<br>2. Kiểm tra `href` các chip `.sb-sport-chip` | `href` giữ ở `/Courts?sportId=...&area=Admin` | Toàn bộ 7 chip bị sinh sai thành `/Admin/Courts`, `/Admin/Courts?sportId=1..6` |
| `BUG_LOGIN_04` | `LOGIN_04` | Form Đăng nhập hiển thị thông báo validation tiếng Anh khi bỏ trống | Medium / P1 | 1. Mở `/Account/Login`<br>2. Bỏ trống `#Login`, `#Password`<br>3. Bấm Đăng nhập | Thông báo lỗi bằng tiếng Việt | Hiển thị `"The Số điện thoại hoặc email field is required. The Mật khẩu field is required."` |
| `BUG_PROFILE_03` | `PROFILE_03` | Tài khoản demo không thể lưu hồ sơ hiện có do email `@qlsb.example.test` bị chặn bởi luật Gmail | Medium / P2 | 1. Đăng nhập khách demo `0991111103`<br>2. Mở `/Account/Profile`<br>3. Không đổi gì, bấm `"Lưu hồ sơ"` | Lưu thành công (`"Đã cập nhật hồ sơ."`) | Bị chặn validation: `"Vui lòng nhập địa chỉ Gmail hợp lệ (example@gmail.com)"` |

---

## 4. Chính sách CI GitHub Actions (`.github/workflows/tests.yml`)

- Chạy tự động khi `push` và `pull_request` vào `main` (có `workflow_dispatch`).
- **Job 1 (`saucedemo`):** Chạy trọn bộ 24 ca `SauceDemo.Tests`.
- **Job 2 (`quanlysanbai-ci`):**
  - Kiểm tra web sống `https://quanlysanbai-nhatphuong.xyz/Courts` (web chết → fail ĐỎ & ghi `BLOCKED`).
  - Chạy `QuanLySanBai.Tests --filter "Category=CI"` gồm **16 ca chỉ đọc, không đăng nhập** (`SEARCH_01`–`09`, `COURT_01`–`05`, `COURT_07`, `SEC_01`).
  - 3 ca lỗi web đã biết (`LOGIN_04`, `SEARCH_10`, `PROFILE_03`) **không** gắn `Category=CI` để CI phản ánh hồi quy mới mà vẫn giữ nguyên FAIL trong bộ đầy đủ 49 ca.
- Minh chứng **CI Đỏ → Xanh** thực hiện trên Pull Request (không đẩy commit lỗi vào `main`), ghi rõ trong commit là lỗi cố ý để minh họa.
