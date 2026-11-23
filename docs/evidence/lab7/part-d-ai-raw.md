# Phần D — Debug có AI (Tự phán đoán → Hỏi AI → Sửa xanh)

## 1. Tự phán đoán nguyên nhân TRƯỚC khi hỏi AI

- **Dấu hiệu quan sát được từ log & stack trace (`debug-before.log`):**
  - Dòng log lỗi: `2026-11-23 19:21:51.283 [ERROR] [T15] ROT CompleteOrderWithBackpack (22999ms) | URL=https://www.saucedemo.com/checkout-step-two.html | Error=OpenQA.Selenium.WebDriverTimeoutException : Timed out after 20 seconds`
  - Stack trace dừng tại `BasePage.Tim(By locator)` → `CheckoutPage.HoanTat()` (dòng 70) → `CheckoutTests.CompleteOrderWithBackpack()` (dòng 38).
  - Ảnh trình duyệt tự chụp lúc fail (`screenshots/debug-before-browser.png`) cho thấy trang **Checkout: Overview** (`/checkout-step-two.html`) đã tải xong hoàn toàn, hiển thị sản phẩm, tổng tiền `$32.39` và nút màu xanh **Finish**.
- **Tự phán đoán:** Trang không bị treo hay thiếu điều hướng; nguyên nhân nằm ngay trong `CheckoutPage.HoanTat()` do locator `finishButton` (`By.Id("finish-order")`) không khớp với thuộc tính `id` thật của nút Finish trong DOM trên SauceDemo (`id="finish"`), làm `Tim(finishButton)` chờ hết 20 giây rồi ném `WebDriverTimeoutException`.

## 2. Prompt đã gửi AI (đã che dữ liệu nhạy cảm bằng `***MASKED***`)

> **[Vai trò]**
> Bạn là Senior QA Automation Engineer chuyên debug Selenium C# (.NET 10, NUnit 4, Page Object Model).
>
> **[Vấn đề & tự phán đoán ban đầu]**
> Test `CompleteOrderWithBackpack` bị FAIL sau 20 giây chờ tại bước hoàn tất đơn hàng trên trang `https://www.saucedemo.com/checkout-step-two.html`. Qua kiểm tra URL hiện tại và stack trace bên dưới, tôi phán đoán trang Overview đã tải xong nhưng locator `finishButton` trong `CheckoutPage.HoanTat()` không tìm thấy nút Finish thật trong DOM. Nhờ bạn chẩn đoán nguyên nhân chính xác và đưa ra hướng sửa.
>
> **[Log & Stack Trace thực tế]**
> ```text
> 2026-11-23 19:21:51.283 [ERROR] [T15] ROT CompleteOrderWithBackpack (22999ms) | URL=https://www.saucedemo.com/checkout-step-two.html | Error=OpenQA.Selenium.WebDriverTimeoutException : Timed out after 20 seconds
>
> OpenQA.Selenium.WebDriverTimeoutException : Timed out after 20 seconds
>    at OpenQA.Selenium.Support.UI.DefaultWait`1.ThrowTimeoutException(String exceptionMessage, Exception lastException)
>    at OpenQA.Selenium.Support.UI.DefaultWait`1.Until[TResult](Func`2 condition, CancellationToken token)
>    at OpenQA.Selenium.Support.UI.DefaultWait`1.Until[TResult](Func`2 condition)
>    at SauceDemo.Tests.Pages.BasePage.Tim(By locator) in D:\KiemThu\SauceDemo.Tests\Pages\BasePage.cs:line 12
>    at SauceDemo.Tests.Pages.CheckoutPage.HoanTat() in D:\KiemThu\SauceDemo.Tests\Pages\CheckoutPage.cs:line 70
>    at SauceDemo.Tests.Tests.CheckoutTests.CompleteOrderWithBackpack() in D:\KiemThu\SauceDemo.Tests\Tests\CheckoutTests.cs:line 38
> ```
>
> **[Đoạn code liên quan (đã che dữ liệu nhạy cảm)]**
> `CheckoutPage.cs`:
> ```csharp
> private readonly By finishButton = By.Id("finish-order");
> ...
> public CheckoutPage HoanTat()
> {
>     Tim(finishButton).Click(); // line 70
>     Wait.Until(d => d.Url.EndsWith("/checkout-complete.html", StringComparison.Ordinal));
>     return this;
> }
> ```
>
> `CheckoutTests.cs`:
> ```csharp
> var inventory = Login.DangNhap("standard_user", "***MASKED***");
> ...
> checkout.HoanTat(); // line 38
> ```
>
> **[Định dạng đầu ra]**
> Trình bày ngắn gọn gồm 3 mục: (1) Chẩn đoán nguyên nhân, (2) Vị trí sai, (3) Đoạn code đề xuất sửa.

## 3. Nguyên văn chẩn đoán AI trả về

### 1. Chẩn đoán nguyên nhân
Locator của nút **Finish** trong `CheckoutPage.cs` đang sử dụng `By.Id("finish-order")`, nhưng thực tế trên trang `checkout-step-two.html` của trang mẫu SauceDemo, nút Finish có ID thực tế là `finish` chứ không phải `finish-order`. Do đó, hàm `Tim(finishButton)` không tìm thấy phần tử trong DOM và gây ra lỗi `WebDriverTimeoutException` sau 20 giây chờ.

### 2. Vị trí sai
- **File:** `SauceDemo.Tests\Pages\CheckoutPage.cs` (dòng khai báo locator `finishButton`)

### 3. Đoạn code đề xuất sửa
Sửa lại giá trị `By.Id` từ `"finish-order"` thành `"finish"`:

```csharp
// Sửa từ:
// private readonly By finishButton = By.Id("finish-order");

// Thành:
private readonly By finishButton = By.Id("finish");
```
