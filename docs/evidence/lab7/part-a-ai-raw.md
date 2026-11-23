# Phần A — Nguyên văn Prompt & Đầu ra AI

## 1. Prompt đã gửi (đủ 4 thành phần)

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

## 2. Nguyên văn đầu ra AI trả về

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
