# Lab 7 — Khai thác AI chuyên sâu trong quy trình kiểm thử

Mở rộng trực tiếp project chung [SauceDemo.Tests](../SauceDemo.Tests/SauceDemo.Tests.csproj) trên nền tảng Lab 1–6 (bảo toàn nguyên vẹn cấu trúc `BaseTest` / `BasePage`, `DriverFactory`, `Log`, `TestReportCollector`, 20 ca test Lab 1–6 và toàn bộ bộ kiểm tra tĩnh [Checks/Program.cs](../Checks/Program.cs)). Tính năng lựa chọn cho Lab 7 là **thêm sản phẩm vào giỏ hàng và thanh toán (Checkout)** trên `https://www.saucedemo.com/`.

---

## Phần A — Prompt & sinh bộ test case (20%)

### 1. Nguyên văn Prompt (đủ 4 thành phần)

> **[Vai trò]**
> Bạn là Senior QA Automation Engineer chuyên kiểm thử ứng dụng web thương mại điện tử (E-commerce) bằng C#, Selenium WebDriver và NUnit.
>
> **[Ngữ cảnh framework]**
> Tôi đang phát triển bộ kiểm thử tự động `SauceDemo.Tests` (C# / .NET 10, NUnit 4 với `Assert.That`, Selenium 4, kiến trúc Page Object Model gồm `BasePage`, `LoginPage`, `InventoryPage`, `CartPage`, kế thừa `BaseTest`) cho luồng mua hàng & thanh toán trên hệ thống web bán hàng mẫu (`saucedemo.com`, đăng nhập bằng `standard_user`).
>
> **[Yêu cầu rõ]**
> Hãy thiết kế một bộ gồm 18 test case (đầy đủ 3 nhóm: Ca thường / Happy Path, Ca biên / Boundary, và Ca lỗi / Negative) cho quy trình "Thêm sản phẩm vào giỏ hàng và Thanh toán (Cart & Checkout)". Bộ test case cần bao phủ các tình huống kiểm thử quan trọng mà một hệ thống checkout thương mại điện tử cần kiểm tra như: thêm/cập nhật số lượng trong giỏ, giỏ hàng trống, mã giảm giá/khuyến mãi, thông tin giao hàng & định dạng mã bưu chính (Postal Code), phương thức thanh toán, tính tổng tiền/thuế và hủy hoặc hoàn tất đơn hàng.
>
> **[Định dạng đầu ra]**
> Trình bày duy nhất bằng một bảng Markdown gồm 5 cột:
> `Mã TC | Nhóm | Tên kịch bản | Dữ liệu đầu vào | Kết quả mong đợi`

### 2. Nguyên văn bộ 18 test case AI trả về

*(Lưu bản gốc tại [part-a-ai-raw.md](evidence/lab7/part-a-ai-raw.md) — ảnh render transcript hội thoại tại [lab7-ai-part-a-prompt.png](../screenshots/lab7-ai-part-a-prompt.png)).*

| Mã TC | Nhóm | Tên kịch bản | Dữ liệu đầu vào | Kết quả mong đợi |
| :--- | :--- | :--- | :--- | :--- |
| TC_CART_01 | Happy Path | Thêm sản phẩm đơn lẻ vào giỏ hàng từ trang Inventory | Đăng nhập bằng `standard_user`, click "Add to cart" sản phẩm "Sauce Labs Backpack" | Nút chuyển thành "Remove", badge giỏ hàng hiển thị số lượng "1", sản phẩm xuất hiện trong giỏ hàng chính xác. |
| TC_CART_02 | Happy Path | Thêm nhiều sản phẩm khác nhau vào giỏ hàng | Thêm 3 sản phẩm: Backpack, Bike Light, Bolt T-Shirt | Badge giỏ hàng hiển thị "3", tất cả 3 sản phẩm có mặt ở `CartPage` với đầy đủ tên, giá và mô tả. |
| TC_CART_03 | Happy Path | Xóa sản phẩm khỏi giỏ hàng từ trang Cart | Vào `CartPage`, click "Remove" sản phẩm "Sauce Labs Backpack" | Sản phẩm biến mất khỏi danh sách giỏ hàng, badge giỏ hàng giảm xuống còn 2. |
| TC_CART_04 | Boundary | Thêm toàn bộ các sản phẩm có sẵn trên trang Inventory vào giỏ | Click "Add to cart" cho tất cả 6 sản phẩm hiển thị | Badge hiển thị "6", `CartPage` liệt kê chính xác 6 sản phẩm, không bị tràn layout hoặc lỗi hệ thống. |
| TC_CART_05 | Negative | Truy cập trực tiếp trang Giỏ hàng khi chưa đăng nhập | Điều hướng trực tiếp tới URL `/cart.html` khi chưa xác thực | Hệ thống chặn quyền truy cập, chuyển hướng người dùng về trang đăng nhập (`/index.html`). |
| TC_CHK_01 | Happy Path | Hoàn tất quy trình thanh toán thành công (End-to-End) | Thông tin hợp lệ: First Name: "John", Last Name: "Doe", Postal Code: "12345" | Chuyển đến `CheckoutCompletePage`, hiển thị thông báo "Thank you for your order!" và nút "Back Home". |
| TC_CHK_02 | Happy Path | Kiểm tra tính toán tổng tiền đơn hàng (Subtotal, Tax, Total) | Giỏ hàng gồm Backpack ($29.99) và Bike Light ($9.99) | Tổng Subtotal = $39.98, hệ thống tính thuế (Tax) đúng tỷ lệ quy định, Total = Subtotal + Tax chính xác tuyệt đối. |
| TC_CHK_03 | Happy Path | Hủy quá trình thanh toán từ bước nhập thông tin | Click nút "Cancel" tại trang `CheckoutStepOnePage` | Quay trở lại trang `CartPage`, giữ nguyên trạng thái giỏ hàng trước đó, không làm mất sản phẩm. |
| TC_CHK_04 | Happy Path | Hủy quá trình thanh toán từ bước tổng kết đơn hàng | Click nút "Cancel" tại trang `CheckoutStepTwoPage` | Hủy bỏ giao dịch, chuyển hướng người dùng trở lại trang `InventoryPage`. |
| TC_CHK_05 | Boundary | Nhập mã bưu chính (Postal Code) có độ dài tối thiểu / tối đa hợp lệ | First Name: "Test", Last Name: "User", Postal Code: "1" (hoặc chuỗi ký tự dài hợp lệ) | Hệ thống chấp nhận giá trị biên, cho phép chuyển sang bước tiếp theo `CheckoutStepTwoPage`. |
| TC_CHK_06 | Boundary | Nhập tên khách hàng với ký tự đặc biệt hoặc tiếng Việt có dấu | First Name: "Nguyễn", Last Name: "Văn-A", Postal Code: "70000" | Hệ thống xử lý thành công, hiển thị chính xác thông tin ở các bước tổng kết mà không bị lỗi mã hóa (encoding). |
| TC_CHK_07 | Boundary | Thanh toán với giỏ hàng chứa sản phẩm có giá trị lớn hoặc số lượng nhiều | Thêm sản phẩm có giá trị cao, kiểm tra hiển thị định dạng tiền tệ | Giá tiền được hiển thị đúng định dạng (có dấu `$`, phân tách hàng nghìn nếu có), không bị tràn số học (overflow). |
| TC_CHK_08 | Negative | Bỏ trống toàn bộ các trường thông tin giao hàng | Để trống First Name, Last Name, Postal Code và click "Continue" | Hiển thị thông báo lỗi tường minh: "Error: First Name is required" (hoặc trường tương ứng), chặn không cho qua bước sau. |
| TC_CHK_09 | Negative | Bỏ trống trường First Name khi các trường khác đã điền | First Name: `[để trống]`, Last Name: "Smith", Postal Code: "10001" | Hiển thị thông báo lỗi bắt buộc nhập First Name, giữ nguyên dữ liệu đã nhập ở các ô khác. |
| TC_CHK_10 | Negative | Bỏ trống trường Last Name khi các trường khác đã điền | First Name: "Jane", Last Name: `[để trống]`, Postal Code: "10001" | Hiển thị thông báo lỗi bắt buộc nhập Last Name, ngăn chặn tiến trình thanh toán. |
| TC_CHK_11 | Negative | Bỏ trống trường Postal Code khi các trường khác đã điền | First Name: "Jane", Last Name: "Smith", Postal Code: `[để trống]` | Hiển thị thông báo lỗi yêu cầu nhập mã bưu chính, giữ nguyên trạng thái trang. |
| TC_CHK_12 | Negative | Tiến hành Checkout khi giỏ hàng đang trống | Truy cập trang Checkout (`checkout-step-one.html`) với giỏ hàng 0 sản phẩm | Hệ thống ngăn chặn hoặc hiển thị cảnh báo không thể thanh toán vì giỏ hàng trống. |
| TC_CHK_13 | Negative | Thao tác click đúp (Double click) liên tục vào nút "Finish" ở bước cuối | Click nhanh 2-3 lần vào nút "Finish" tại trang xác nhận đơn hàng | Hệ thống xử lý an toàn (Idempotency), không tạo ra nhiều đơn hàng trùng lặp hoặc gây crash ứng dụng. |

---

## Phần B — Chọn lọc & thẩm định test case (15%)

Toàn bộ 18 đề xuất đã được đối chiếu trực tiếp bằng Selenium chạy thật trên `https://www.saucedemo.com/` (log đối chiếu DOM tại [dom-verify.txt](evidence/lab7/dom-verify.txt)).

### 1. Bảng phân loại GIỮ / BỎ / SỬA (18/18 ca)

| Mã TC | Phân loại | Hành vi thật trên `saucedemo.com` (đã đo tại `dom-verify.txt`) | Ghi chú triển khai |
|---|---|---|---|
| `TC_CART_01` | **GIỮ** | Thêm Backpack đổi nút thành `Remove`, badge = `1`, hiện trong `/cart.html` | Đã phủ ở `CartTests.AddBackpack` |
| `TC_CART_02` | **GIỮ** | Thêm 3 sản phẩm hiện badge `3`, đủ tên/mô tả/giá ở `/cart.html` | Hợp lệ trên SauceDemo |
| `TC_CART_03` | **GIỮ** | Xóa 1 sản phẩm trên Cart làm giảm badge & mất dòng khỏi giỏ | Hợp lệ trên SauceDemo |
| `TC_CART_04` | **GIỮ** | Thêm cả 6 sản phẩm hiện badge `6`, `/cart.html` liệt kê đủ 6 | Hợp lệ trên SauceDemo |
| `TC_CART_05` | **SỬA** | Chuyển về `https://www.saucedemo.com/` (không phải `/index.html`) kèm lỗi `Epic sadface: You can only access '/cart.html' when you are logged in.` | Sửa URL đích & bổ sung Assert thông báo lỗi |
| `TC_CHK_01` | **GIỮ** | Bước 1 → Bước 2 (`$29.99`/`$2.40`/`$32.39`) → Complete (`Thank you for your order!`) → `#back-to-products` về `/inventory.html` | Tự động hóa trong `CheckoutTests.CompleteOrderWithBackpack` |
| `TC_CHK_02` | **GIỮ** | SauceDemo tính thuế 8% làm tròn 2 chữ số và cộng thành `Total` | Tự động hóa kiểm tra `$29.99 + $2.40 = $32.39` |
| `TC_CHK_03` | **GIỮ** | Bấm `#cancel` ở Step 1 quay về `/cart.html`, giữ nguyên giỏ | Hỗ trợ qua `CheckoutPage.HuyTuThongTin()` |
| `TC_CHK_04` | **GIỮ** | Bấm `#cancel` ở Step 2 quay về `/inventory.html` | Đã xác nhận `STEP2_CANCEL_URL` |
| `TC_CHK_05` | **GIỮ** | Postal Code `"1"` hoặc `"HCM-70000"` đều được chấp nhận sang Step 2 | Tự động hóa ở `CheckoutAcceptsAlphanumericPostalCode` |
| `TC_CHK_06` | **BỎ** | `STEP2_CONTAINS_NAME_OR_ZIP: hasNguyen=False, hasAn=False, has70000=False` | Không áp dụng — xem giải thích bên dưới |
| `TC_CHK_07` | **BỎ** | `qtyTag=div` (không chỉnh được số lượng), max 6 món chỉ `$129.94` (`$140.34` gồm thuế) | Không áp dụng — xem giải thích bên dưới |
| `TC_CHK_08` | **GIỮ** | Bỏ trống 3 ô trả lỗi `"Error: First Name is required"` tại Step 1 | Đã xác minh ở `STEP1_CASE[ALL_EMPTY]` |
| `TC_CHK_09` | **GIỮ** | Thiếu First Name báo `"Error: First Name is required"` và giữ lại Last/Postal đã nhập | Tự động hóa trong `CheckoutMissingRequiredField` |
| `TC_CHK_10` | **GIỮ** | Thiếu Last Name báo `"Error: Last Name is required"` | Tự động hóa trong `CheckoutMissingRequiredField` |
| `TC_CHK_11` | **GIỮ** | Thiếu Postal Code báo `"Error: Postal Code is required"` | Tự động hóa trong `CheckoutMissingRequiredField` |
| `TC_CHK_12` | **BỎ** | `#checkout` vẫn `enabled=True` khi giỏ trống, bấm xong đặt được đơn `$0.00` thành công | Không áp dụng — xem giải thích bên dưới |
| `TC_CHK_13` | **BỎ** | App React front-end thuần không có API/DB tạo đơn, click 1 đã unmount nút `#finish` | Không áp dụng — xem giải thích bên dưới |

*(Thống kê: **13 GIỮ · 1 SỬA · 4 BỎ**)*

### 2. Giải thích chi tiết lý do BỎ (4 ca — vượt mức tối thiểu ≥ 3 ca)

1. **`TC_CHK_06` (Hiển thị lại tên tiếng Việt / ký tự đặc biệt ở bước tổng kết):**
   - **Vì sao không áp dụng cho SauceDemo:** Trang `Checkout: Overview` (`/checkout-step-two.html`) chỉ hiển thị sản phẩm, `SauceCard #31337`, `Free Pony Express Delivery!` và tổng tiền; hoàn toàn **không lưu hay hiển thị lại** First Name, Last Name, Postal Code đã nhập ở bước 1 (`STEP2_CONTAINS_NAME_OR_ZIP: hasNguyen=False, hasAn=False, has70000=False`). Không thể Assert việc hiển thị không bị lỗi encoding ở các bước tổng kết khi trường đó không tồn tại trên giao diện đích.
2. **`TC_CHK_07` (Chỉnh số lượng nhiều & kiểm tra định dạng phân tách hàng nghìn):**
   - **Vì sao không áp dụng cho SauceDemo:** Trên `CartPage`, số lượng là thẻ `<div class="cart_quantity">1</div>` cố định (`CART_INPUTS` rỗng), người dùng **không thể tăng số lượng** một sản phẩm lên > 1. Khi thêm toàn bộ 6 sản phẩm hiện có, `Item total` tối đa chỉ đạt `$129.94` (`Total: $140.34`), không có kịch bản giá trị hàng nghìn để kiểm tra dấu phẩy phân tách hay tràn số học.
3. **`TC_CHK_12` (Chặn thanh toán khi giỏ hàng trống):**
   - **Vì sao không áp dụng cho SauceDemo:** Kiểm tra thực tế cho thấy ở giỏ hàng trống, nút `#checkout` vẫn `enabled=True`; nhấn vào sẽ điều hướng bình thường tới `/checkout-step-one.html`, và sau khi nhập tên vẫn hoàn tất tới `/checkout-complete.html` với `Item total: $0`, `Total: $0.00`, `Thank you for your order!`. SauceDemo không có rule chặn hay cảnh báo giỏ trống như AI suy đoán từ web e-commerce thật.
4. **`TC_CHK_13` (Double-click nút Finish kiểm tra Idempotency không tạo trùng đơn hàng):**
   - **Vì sao không áp dụng cho SauceDemo:** SauceDemo là ứng dụng front-end tĩnh lưu trạng thái tạm trên trình duyệt, **không có backend server hay cơ sở dữ liệu đơn hàng**. Ngay lần click đầu tiên, React chuyển route lập tức sang `/checkout-complete.html` và gỡ nút `#finish` khỏi DOM, nên không tồn tại khái niệm "gửi request trùng lặp tạo nhiều đơn hàng" để Assert.

- **Lý do SỬA (`TC_CART_05`):** SauceDemo điều hướng SPA về URL gốc `https://www.saucedemo.com/` (không có đường dẫn `/index.html`) và hiện thông báo `"Epic sadface: You can only access '/cart.html' when you are logged in."`.

---

## Phần C — Sinh code đúng chuẩn framework (25%)

### 1. Prompt sinh code (có đính kèm 4 file mẫu) & Đầu ra AI

- Prompt yêu cầu sinh `CheckoutPage.cs`, mở rộng `CartPage.cs` và viết `CheckoutTests.cs` tuân thủ chặt kiến trúc hiện tại, **dán kèm nguyên văn** `BasePage.cs`, `LoginPage.cs`, `CartPage.cs` và `CartTests.cs`.
- Toàn bộ prompt và bản nháp AI trả về được lưu tại [part-c-ai-raw.md](evidence/lab7/part-c-ai-raw.md).
- **Chỉnh sửa sau thẩm định bản nháp AI:** Bản nháp AI đặt `Wait.Until(d => d.Url.EndsWith("/checkout-step-two.html"))` bên trong `GetSubtotal()` thay vì ngay sau khi click Continue ở bước 1 (dễ gây race condition cho Assert URL ở test). Khi đưa vào code chính thức, đã tách rõ `TiepTuc()` (cho ca lỗi ở lại Step 1) và `TiepTucDenTongQuan()` (chờ chuyển hẳn sang `/checkout-step-two.html`), bổ sung thuộc tính `Title`, `NoiDungHoanTat`, `HuyTuThongTin()` và gắn `[Description]` cho mọi ca test.

### 2. Các file đã tạo / cập nhật

- Mở rộng [Pages/CartPage.cs](../SauceDemo.Tests/Pages/CartPage.cs): thêm `private readonly By checkout = By.Id("checkout");` và phương thức `Checkout()` trả về `CheckoutPage`.
- Tạo mới Page Object [Pages/CheckoutPage.cs](../SauceDemo.Tests/Pages/CheckoutPage.cs): kế thừa `BasePage`, toàn bộ 14 locator đều `private readonly By`, dùng `Tim()` và `Wait.Until(...)`, không dùng `Assert`/`NUnit` hay trả về `IWebElement`.
- Tạo mới Test Fixture [Tests/CheckoutTests.cs](../SauceDemo.Tests/Tests/CheckoutTests.cs): kế thừa `BaseTest`, gắn `[TestFixture, Category("Checkout")]`, gồm 5 ca test chạy được song song và độc lập.

### 3. Checklist thẩm định 6 điểm

- [x] **1. Locator thật:** Toàn bộ locator trong `CartPage.cs` và `CheckoutPage.cs` (`#checkout`, `#first-name`, `#last-name`, `#postal-code`, `#continue`, `#cancel`, `[data-test='error']`, `[data-test='subtotal-label']`, `[data-test='tax-label']`, `[data-test='total-label']`, `#finish`, `[data-test='complete-header']`, `#back-to-products`) đều đã đối chiếu trực tiếp từ DOM thật (`dom-verify.txt`).
- [x] **2. Assert đúng nghiệp vụ:** Assert đủ URL từng chặng (`/cart.html` → `/checkout-step-one.html` → `/checkout-step-two.html` → `/checkout-complete.html` → `/inventory.html`), tiêu đề từng trang, giá `$29.99` / thuế `$2.40` / tổng `$32.39`, thông báo lỗi chính xác từng ký tự có tiền tố `"Error: "`, và ca biên `HCM-70000` được chấp nhận.
- [x] **3. Dùng wait:** Mọi thao tác tìm phần tử dùng `Tim(...)` (`WebDriverWait` 20s) và chuyển trang dùng `Wait.Until(...)`; **0** `Thread.Sleep`, `Task.Delay` hay `ImplicitWait`.
- [x] **4. Đúng chuẩn khung:** Kế thừa `BasePage`/`BaseTest`, locator `private`, không tự `new ChromeDriver()`, không dùng `By` hay gọi `Log` trong `CheckoutTests.cs`, không chứa `Assert`/`NUnit` trong Page Object, thread-safe khi chạy song song (`LevelOfParallelism(4)`).
- [x] **5. Không thừa:** Không có phương thức dư thừa, không biến/using dư; biên dịch sạch **0 Warning, 0 Error**.
- [x] **6. Hiểu từng dòng:** Đã rà và giải thích tường minh từng phần code giữ lại trong bảng dưới đây.

### 4. Giải thích ngắn từng khối code giữ lại

| Thành phần | Mục đích & cách hoạt động |
|---|---|
| `CartPage.Checkout()` | Nhấn nút `#checkout` qua `Tim(checkout)`, chờ URL đổi sang `/checkout-step-one.html` rồi trả về `new CheckoutPage(Driver, Timeout)` theo fluent POM. |
| `CheckoutPage(IWebDriver, int) : BasePage` | Kế thừa `Driver`, `Timeout`, `Wait`, `Url` và `Tim()` từ `BasePage`; mọi locator giữ `private readonly By`. |
| `CheckoutPage.NhapThongTin(...)` | Tìm từng ô nhập bằng `Tim()`, gọi `.Clear()`, chỉ gọi `.SendKeys(...)` khi chuỗi không rỗng để hỗ trợ test bỏ trống từng trường, trả về `this` để chain hàm. |
| `TiepTuc()` vs `TiepTucDenTongQuan()` | Tách 2 hành động sau khi bấm `#continue`: `TiepTuc()` giữ nguyên trang Step 1 cho ca âm đọc `[data-test='error']`; `TiepTucDenTongQuan()` chờ URL `/checkout-step-two.html` trước khi Assert tổng tiền. |
| `HoanTat()` & `QuayVeTrangChu()` | Nhấn `#finish`, chờ `/checkout-complete.html` để đọc `TieuDeHoanTat`; nhấn `#back-to-products`, chờ quay về `/inventory.html` trả về `new InventoryPage(...)`. |
| `CheckoutTests.CompleteOrderWithBackpack` | Gắn `[Category("Smoke")]`, thực hiện luồng E2E từ `Login.DangNhap` → thêm Backpack → Cart → điền thông tin → kiểm Subtotal/Tax/Total → Finish → Back Home. |
| `CheckoutTests.CheckoutMissingRequiredField` | Dùng `[TestCase]` tham số hóa 3 ca lỗi thiếu First Name / Last Name / Postal Code, Assert giữ nguyên URL Step 1 và khớp chính xác thông báo lỗi. |
| `CheckoutTests.CheckoutAcceptsAlphanumericPostalCode` | Ca biên thực tế chứng minh SauceDemo chấp nhận Postal Code dạng chữ+số (`"HCM-70000"`) chuyển sang Overview. |

### 5. Kết quả chạy thực tế `dotnet build` & `dotnet test`

- `dotnet build SauceDemo.Tests/SauceDemo.Tests.csproj --no-restore`: **0 Warning(s), 0 Error(s)** ([build.log](evidence/lab7/build.log)).
- `dotnet test SauceDemo.Tests/SauceDemo.Tests.csproj --no-build`: **25 / 25 PASS, 0 Failed** (5 ca mới `CheckoutTests` + 20 ca Lab 1–6; [lab7-full.log](evidence/lab7/lab7-full.log), [lab7-full.trx](evidence/lab7/lab7-full.trx)).
- `dotnet run --project Checks/Lab5Checks.csproj -- --require-evidence`: **PASS** (xác nhận giữ nguyên toàn bộ chuẩn Lab 5/6).
- Ảnh minh chứng chạy toàn bộ suite: ![Kết quả Phần C](../screenshots/lab7-part-c-tests.png)

---

## Phần D — Debug có AI (25%)

### 1. Lỗi thật đã tạo & Log / Stack Trace trước khi sửa

Trên [Pages/CheckoutPage.cs](../SauceDemo.Tests/Pages/CheckoutPage.cs), tạo lỗi sai locator nút Finish từ `By.Id("finish")` thành `By.Id("finish-order")`. Khi chạy `CompleteOrderWithBackpack`:

```text
2026-11-23 19:21:51.283 [ERROR] [T15] ROT CompleteOrderWithBackpack (22999ms) | URL=https://www.saucedemo.com/checkout-step-two.html | Error=OpenQA.Selenium.WebDriverTimeoutException : Timed out after 20 seconds | Screenshot=D:\KiemThu\TestResults\lab7\debug-before\c6cc858fa1784d54a35488406a781eb7\CompleteOrderWithBackpack.png
  Failed CompleteOrderWithBackpack [23 s]
  Error Message:
   OpenQA.Selenium.WebDriverTimeoutException : Timed out after 20 seconds
  Stack Trace:
     at OpenQA.Selenium.Support.UI.DefaultWait`1.ThrowTimeoutException(...)
     at SauceDemo.Tests.Pages.BasePage.Tim(By locator) in D:\KiemThu\SauceDemo.Tests\Pages\BasePage.cs:line 12
     at SauceDemo.Tests.Pages.CheckoutPage.HoanTat() in D:\KiemThu\SauceDemo.Tests\Pages\CheckoutPage.cs:line 70
     at SauceDemo.Tests.Tests.CheckoutTests.CompleteOrderWithBackpack() in D:\KiemThu\SauceDemo.Tests\Tests\CheckoutTests.cs:line 38
```

### 2. Tự phán đoán nguyên nhân TRƯỚC khi hỏi AI

- Từ log `[ERROR]`, URL tại thời điểm lỗi đã là `https://www.saucedemo.com/checkout-step-two.html`, và ảnh trình duyệt tự chụp lúc fail ([debug-before-browser.png](evidence/lab7/screenshots/debug-before-browser.png)) cho thấy trang **Checkout: Overview** đã tải xong hoàn toàn kèm nút **Finish** màu xanh hiển thị rõ.
- Stack trace dừng ở `CheckoutPage.HoanTat()` → `BasePage.Tim(By locator)`.
- **Kết luận tự phán đoán:** Trang không treo hay thiếu wait chuyển trang; lỗi nằm ở locator `finishButton` (`By.Id("finish-order")`) không khớp với `id` thật của nút Finish trong DOM trên SauceDemo (`id="finish"`), nên `WebDriverWait` chờ đủ 20 giây rồi timeout.

### 3. Prompt (đã che mật khẩu) & Chẩn đoán từ AI

- Theo Hướng dẫn #7, mật khẩu đăng nhập trong đoạn code gửi AI đã được che thành `"***MASKED***"` (`Login.DangNhap("standard_user", "***MASKED***")`).
- AI chẩn đoán chính xác nguyên nhân do `By.Id("finish-order")` sai so với `id="finish"` thực tế trên `/checkout-step-two.html` và đề xuất đổi về `By.Id("finish")` (nguyên văn tại [part-d-ai-raw.md](evidence/lab7/part-d-ai-raw.md)).

### 4. Áp bản sửa & Ảnh trước / sau khi sửa

- Sửa `finishButton = By.Id("finish");` trong `CheckoutPage.cs`, build và chạy lại → **1 / 1 PASS (2801ms)** (`URL=https://www.saucedemo.com/inventory.html`, [debug-after.log](evidence/lab7/debug-after.log)).
- **Ảnh TRƯỚC khi sửa (FAIL + stack trace + ảnh trình duyệt lỗi):** [lab7-debug-before.png](../screenshots/lab7-debug-before.png)
- **Ảnh SAU khi sửa (PASS):** [lab7-debug-after.png](../screenshots/lab7-debug-after.png)
- **Ảnh hội thoại Debug cùng AI (đã che `***MASKED***`):** [lab7-ai-part-d-debug.png](../screenshots/lab7-ai-part-d-debug.png)

---

## Phần E — Thẩm định & bắt AI trả lời sai (15%)

Trong quá trình thực hiện Lab 7, đã chủ động bắt và ghi nhận **nhiều lỗi thật từ đầu ra AI** (lưu nguyên văn tại [part-e-ai-raw.md](evidence/lab7/part-e-ai-raw.md) & ảnh minh họa tại [lab7-ai-part-e-error.png](../screenshots/lab7-ai-part-e-error.png)):

| Nguồn phát sinh | Lỗi AI mắc phải | Vì sao sai & cách phát hiện |
|---|---|---|
| **1. Đối chứng sinh code khi chưa dán file mẫu** ([part-e-ai-raw.md](evidence/lab7/part-e-ai-raw.md)) | Dùng **`Assert.AreEqual("Thank you for your order!", successMessage, ...)`** | API NUnit 3 lỗi thời. Project dùng **NUnit 4.3.2** ([SauceDemo.Tests.csproj](../SauceDemo.Tests/SauceDemo.Tests.csproj)) đã **xóa** `Assert.AreEqual`; dán vào sẽ gặp lỗi biên dịch `CS0117` (phải đổi sang `Assert.That(..., Is.EqualTo(...))`). |
| **2. Đối chứng sinh code khi chưa dán file mẫu** | Tự tạo **`new ChromeDriver()`** và viết `[SetUp]`/`[TearDown]` riêng trong `CheckoutTests` | Phá kiến trúc `BaseTest`, bỏ qua `DriverFactory` (đa trình duyệt/headless JSON), mất logging `Log.cs`, mất chụp ảnh lỗi `ScreenshotHelper` và mất thu thập báo cáo song song `TestReportCollector`. Phát hiện khi đối chiếu `BaseTest.cs`. |
| **3. Đối chứng sinh code khi chưa dán file mẫu** | Gọi thẳng **`_driver.FindElement(...)`** không có Explicit Wait & **rò rỉ `By.Id(...)` vào file Test** | Dễ lỗi `NoSuchElementException` và vi phạm trực tiếp static check `!src.Contains("By")` trong [Checks/Program.cs](../Checks/Program.cs). |
| **4. Bản nháp Phần C (dù đã dán 4 file mẫu)** ([part-c-ai-raw.md](evidence/lab7/part-c-ai-raw.md)) | Đặt `Wait.Until(d => d.Url.EndsWith("/checkout-step-two.html"))` trong `GetSubtotal()` thay vì ngay sau `ClickContinue()` | Gây **race condition** khi test gọi `checkout.FillInformation(...)` rồi `Assert.That(checkout.Url, Does.EndWith("/checkout-step-two.html"))` ngay lập tức trước khi đọc Subtotal. Phát hiện khi đọc từng dòng code trước khi đưa vào repo. |
| **5. Bản nháp Phần A** ([part-a-ai-raw.md](evidence/lab7/part-a-ai-raw.md)) | Bịa / suy đoán 4 kịch bản không tồn tại trên SauceDemo (`TC_CHK_06/07/12/13`) và sai URL đăng nhập (`TC_CART_05` ghi `/index.html`) | Phát hiện khi kiểm tra thực tế bằng Selenium & DOM thật trên `https://www.saucedemo.com/` ([dom-verify.txt](evidence/lab7/dom-verify.txt)). |
