# Thẩm định quá trình sử dụng AI (Lab 7 & Lab 8)

Tài liệu tóm tắt trung thực những công việc đã nhờ AI hỗ trợ, các lỗi thực tế bắt được khi thẩm định lại trên mã nguồn và web thật, cùng cách xử lý.

---

## 1. Những công việc đã nhờ AI hỗ trợ
1. **Lab 7 (SauceDemo):** Sinh bộ 18 ca kiểm thử cho Giỏ hàng & Thanh toán (`CartPage`, `CheckoutPage`), sinh khung POM và hỗ trợ phân tích stack trace khi debug (chi tiết nguyên văn prompt & bảng 18 ca giữ/bỏ/sửa xem tại [docs/lab7.md](../lab7.md)).
2. **Lab 8 (QuanLySanBai):** Khảo sát mã nguồn ASP.NET Core MVC, đề xuất Test Plan 49 ca (Positive / Negative / Boundary / Security), xây dựng framework `QuanLySanBai.Tests` (POM, SQLite, ClosedXML Excel 6 sheet, HTML/PDF report) và cập nhật `README.md`.

---

## 2. Những lỗi AI thực sự mắc & Cách phát hiện khi thẩm định

| STT | Ngữ cảnh | Lỗi AI đã mắc | Cách phát hiện & Xử lý |
|---:|---|---|---|
| 1 | **Lab 7 — Sinh test case SauceDemo** | AI đề xuất 4 ca không tồn tại trên SauceDemo (nhập mã giảm giá, đổi số lượng trong giỏ, kiểm tra chính sách mật khẩu mạnh ≥ 8 ký tự, tự khóa sau 5 lần sai) và giả định khoảng trắng đầu/cuối tự `.Trim()` nên trả `PASS`. | Kiểm tra trực tiếp trên `saucedemo.com` → **loại bỏ 4 ca bịa tính năng** và sửa kỳ vọng ca khoảng trắng thành `Is.False` (ghi tại [docs/lab6.md](../lab6.md) và [docs/lab7.md](../lab7.md)). |
| 2 | **Lab 8 — Khảo sát repo web (`nghien-cuu.md`)** | Ban đầu AI đọc working tree cục bộ `D:\QuanLysanBai` (đứng ở `41ddd47` kèm file chưa commit) thay vì `origin/master` (`b5645cf`), dẫn đến ghi nhầm `/Admin/Management/Orders` như action có trên GitHub và trích sai số dòng rate limit trong `Program.cs` (`L112-L121` thay vì `L79-L101`). | Đối chiếu lại bằng `git fetch origin` và `git show origin/master:...` → phát hiện chênh lệch thực tế giữa GitHub `b5645cf` và bản deploy, cập nhật chính xác từng số dòng trong [nghien-cuu.md](nghien-cuu.md). |
| 3 | **Lab 8 — Đếm số lượng ca trong `test-plan.md`** | AI tự ước lượng bằng tay bảng phân bổ (`21 Positive, 8 Security`) lệch so với danh sách 49 ca thực tế. | Chạy script PowerShell đếm trực tiếp từ bảng Test Plan → ra đúng **23 Positive · 12 Negative · 8 Boundary · 6 Security = 49 ca** và sửa lại bảng. |
| 4 | **Lab 8 — Code automation Giai đoạn 3–4** | AI viết 3 lỗi thực thi thực tế khi chạy trên Chrome thật: (a) `BookingDetailsPage.HuyDonChuaThuTien` bấm `summary` ở cuối trang gây `ElementClickInterceptedException`; (b) `CourtsPage.MoChiTietSanDauTien` và `RoleAccessPage.LayTieuDeChinh` đọc DOM trước khi chờ Explicit Wait làm `COURT_03`, `COURT_06`, `SEC_02` fail giả; (c) `PROFILE_03` gọi `LayThongBaoThanhCong()` trước khi kiểm tra lỗi validation gây chờ thừa 25 giây. | Phân tích ảnh lỗi + PageSource lưu tự động trong `reports/*/evidence/` → sửa đúng nguyên nhân trong Page Object (`MoKhungHuyDon`, `TimHienThi`), chạy lại đạt **PASS** cho toàn bộ các ca đúng nghiệp vụ và **giữ nguyên FAIL** cho 3 lỗi thật của website (`BUG_SEARCH_10`, `BUG_LOGIN_04`, `BUG_PROFILE_03`). |
| 5 | **Lab 8 — Thẩm định `README.md`** | Rà soát 3 điểm bắt buộc theo đề Lab 8: không bịa tính năng chưa cài, mọi lệnh `dotnet build` / `dotnet test` / `run-tests.ps1` đều khớp file thật và chạy được, giọng văn kỹ thuật ngắn gọn không phóng đại. | Tự đối chiếu từng lệnh và kiểm thử chạy sạch trên thư mục clone trống. |

---

## 3. Bài học rút ra
- **Không bao giờ tin đầu ra AI chưa kiểm chứng:** Mọi locator phải đếm `1 of 1` trên DOM thật, mọi số liệu báo cáo phải đếm bằng script/code, và mọi ca FAIL phải đọc ảnh + PageSource để phân biệt rõ **lỗi web** với **lỗi automation**.
