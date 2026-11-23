# Lab 7 — Hồ sơ thực thi & minh chứng AI (23/11/2026)

Thu thập trực tiếp trên nhánh `feat/lab7-ai-testing` của project [SauceDemo.Tests](../../../SauceDemo.Tests/SauceDemo.Tests.csproj) bằng **Headless Chrome 158.0.8127.36** và **.NET SDK 10.0.403**. Bảo toàn nguyên vẹn toàn bộ minh chứng Lab 4–6.

## 1. Danh mục file bằng chứng

| File | Phần | Nội dung |
|---|---|---|
| [part-a-ai-raw.md](part-a-ai-raw.md) | **A** | Nguyên văn Prompt 4 thành phần & bảng 18 test case đầu ra thô từ AI |
| [dom-verify.txt](dom-verify.txt) | **B, C** | Kết quả đo DOM, thuộc tính input/button, thông báo lỗi & luồng URL thực tế trên `https://www.saucedemo.com/` |
| [part-c-ai-raw.md](part-c-ai-raw.md) | **C** | Nguyên văn Prompt sinh code (đính kèm 4 file mẫu) & 3 file C# đầu ra AI |
| [debug-before.log](debug-before.log), [debug-before.trx](debug-before.trx) | **D** | Log `[ERROR] ROT` và stack trace thật khi lỗi locator `By.Id("finish-order")` (1 FAIL / 23s) |
| [screenshots/debug-before-browser.png](screenshots/debug-before-browser.png) | **D** | Ảnh trình duyệt thực tế do `BaseTest` tự chụp khi `CompleteOrderWithBackpack` FAIL tại `/checkout-step-two.html` |
| [part-d-ai-raw.md](part-d-ai-raw.md) | **D** | Tự phán đoán trước khi hỏi, Prompt (đã che `***MASKED***`) & chẩn đoán AI |
| [debug-after.log](debug-after.log), [debug-after.trx](debug-after.trx) | **D** | Log `[INFO] OK` sau khi sửa về `By.Id("finish")` (1 PASS / 2801ms) |
| [part-e-ai-raw.md](part-e-ai-raw.md) | **E** | Đối chứng prompt chưa dán mẫu & các lỗi AI bắt được (`Assert.AreEqual`, `new ChromeDriver()`, thiếu wait, rò rỉ `By`) |
| [build.log](build.log) | **C** | Kết quả `dotnet build SauceDemo.Tests` (`0 Warning(s), 0 Error(s)`) |
| [lab7-full.log](lab7-full.log), [lab7-full.trx](lab7-full.trx) | **C** | Kết quả chạy toàn bộ suite: **25 / 25 PASS, 0 Failed** (5 ca Checkout mới + 20 ca Lab 1–6) |
| [ketqua-baocao.html](ketqua-baocao.html), [ketqua-baocao.xlsx](ketqua-baocao.xlsx), [ketqua-baocao.pdf](ketqua-baocao.pdf) | **C** | Bộ báo cáo tự động xuất từ `TestReportCollector` cho lượt chạy 25 ca |

## 2. Ảnh minh chứng tại `screenshots/`

- [lab7-ai-part-a-prompt.png](../../../screenshots/lab7-ai-part-a-prompt.png): Transcript nguyên văn Prompt 4 thành phần & bảng 18 ca đầu ra AI (Phần A).
- [lab7-part-c-tests.png](../../../screenshots/lab7-part-c-tests.png): Kết quả `dotnet build` (`0 warning/0 error`), `dotnet test` (`25/25 PASS`) và `Lab5Checks` (Phần C).
- [lab7-debug-before.png](../../../screenshots/lab7-debug-before.png): Log `[ERROR]`, stack trace & ảnh trình duyệt thật trước khi sửa lỗi (Phần D).
- [lab7-debug-after.png](../../../screenshots/lab7-debug-after.png): Log `[INFO] OK` và kết quả xanh `1/1 PASS` sau khi sửa lỗi (Phần D).
- [lab7-ai-part-d-debug.png](../../../screenshots/lab7-ai-part-d-debug.png): Transcript hội thoại Debug cùng AI đã che `***MASKED***` (Phần D).
- [lab7-ai-part-e-error.png](../../../screenshots/lab7-ai-part-e-error.png): Transcript đánh dấu các lỗi AI bắt được khi thẩm định (Phần E).
