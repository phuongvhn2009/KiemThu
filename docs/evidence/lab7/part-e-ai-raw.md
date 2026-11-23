# Phần E — Đối chứng lỗi AI (khi chưa dán file mẫu & kiểm chứng lỗi đầu ra Phần A/C)

## 1. Prompt đối chứng (chưa dán file mẫu — minh họa Hướng dẫn #2)

> Hãy viết cho tôi code Selenium C# NUnit hoàn chỉnh (gồm Page Object và Test method) để kiểm thử chức năng Checkout (điền First Name, Last Name, Postal Code, nhấn Continue rồi Finish và kiểm tra thông báo thành công) trên trang web https://www.saucedemo.com/.

## 2. Nguyên văn đầu ra AI trả về (chứa nhiều lỗi khung & API lỗi thời)

```csharp
using OpenQA.Selenium;

namespace SauceDemoAutomation.Pages
{
    public class CartPage
    {
        private readonly IWebDriver _driver;
        private readonly By _checkoutButton = By.Id("checkout");

        public CartPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public void ClickCheckout()
        {
            _driver.FindElement(_checkoutButton).Click();
        }
    }
}
```

```csharp
using OpenQA.Selenium;

namespace SauceDemoAutomation.Pages
{
    public class CheckoutStepOnePage
    {
        private readonly IWebDriver _driver;
        private readonly By _firstNameField = By.Id("first-name");
        private readonly By _lastNameField = By.Id("last-name");
        private readonly By _postalCodeField = By.Id("postal-code");
        private readonly By _continueButton = By.Id("continue");

        public CheckoutStepOnePage(IWebDriver driver)
        {
            _driver = driver;
        }

        public void EnterCheckoutInformation(string firstName, string lastName, string postalCode)
        {
            _driver.FindElement(_firstNameField).SendKeys(firstName);
            _driver.FindElement(_lastNameField).SendKeys(lastName);
            _driver.FindElement(_postalCodeField).SendKeys(postalCode);
        }

        public void ClickContinue()
        {
            _driver.FindElement(_continueButton).Click();
        }
    }
}
```

```csharp
using OpenQA.Selenium;

namespace SauceDemoAutomation.Pages
{
    public class CheckoutStepTwoPage
    {
        private readonly IWebDriver _driver;
        private readonly By _finishButton = By.Id("finish");

        public CheckoutStepTwoPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public void ClickFinish()
        {
            _driver.FindElement(_finishButton).Click();
        }
    }
}
```

```csharp
using OpenQA.Selenium;

namespace SauceDemoAutomation.Pages
{
    public class CheckoutCompletePage
    {
        private readonly IWebDriver _driver;
        private readonly By _completeHeader = By.CssSelector(".complete-header");

        public CheckoutCompletePage(IWebDriver driver)
        {
            _driver = driver;
        }

        public string GetSuccessMessage()
        {
            return _driver.FindElement(_completeHeader).Text;
        }
    }
}
```

```csharp
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemoAutomation.Pages;

namespace SauceDemoAutomation.Tests
{
    [TestFixture]
    public class CheckoutTests
    {
        private IWebDriver _driver;

        [SetUp]
        public void SetUp()
        {
            _driver = new ChromeDriver();
            _driver.Manage().Window.Maximize();
            _driver.Navigate().GoToUrl("https://www.saucedemo.com/");

            // Đăng nhập nhanh để vào trang sản phẩm
            _driver.FindElement(By.Id("user-name")).SendKeys("standard_user");
            _driver.FindElement(By.Id("password")).SendKeys("secret_sauce");
            _driver.FindElement(By.Id("login-button")).Click();

            // Thêm 1 sản phẩm vào giỏ hàng và đi tới Cart
            _driver.FindElement(By.Id("add-to-cart-sauce-labs-backpack")).Click();
            _driver.FindElement(By.ClassName("shopping_cart_link")).Click();
        }

        [Test]
        public void TestSuccessfulCheckout()
        {
            CartPage cartPage = new CartPage(_driver);
            CheckoutStepOnePage stepOnePage = new CheckoutStepOnePage(_driver);
            CheckoutStepTwoPage stepTwoPage = new CheckoutStepTwoPage(_driver);
            CheckoutCompletePage completePage = new CheckoutCompletePage(_driver);

            cartPage.ClickCheckout();
            stepOnePage.EnterCheckoutInformation("Nguyen", "An", "70000");
            stepOnePage.ClickContinue();
            stepTwoPage.ClickFinish();

            string successMessage = completePage.GetSuccessMessage();
            Assert.AreEqual("Thank you for your order!", successMessage, "Thông báo thành công không khớp!");
        }

        [TearDown]
        public void TearDown()
        {
            _driver.Quit();
            _driver.Dispose();
        }
    }
}
```

## 3. Các lỗi bắt được khi thẩm định

1. **API NUnit 3 lỗi thời (`Assert.AreEqual`):** Project sử dụng **NUnit 4.3.2**; `Assert.AreEqual` đã bị gỡ bỏ khỏi `Assert` ở NUnit 4 và gây lỗi biên dịch `CS0117` (`'Assert' does not contain a definition for 'AreEqual'`). Cần sửa thành `Assert.That(..., Is.EqualTo(...))`.
2. **Phá vỡ kiến trúc framework (`BaseTest` / `BasePage`):** AI tự khởi tạo `new ChromeDriver()` và tự viết `[SetUp]`/`[TearDown]` trong `CheckoutTests`, bỏ qua cấu hình JSON/đa trình duyệt (`DriverFactory`), logging (`Log.cs`), chụp ảnh lỗi (`ScreenshotHelper`) và báo cáo (`TestReportCollector`) của `BaseTest`.
3. **Thiếu Explicit Wait (`Tim()`):** Mọi Page Object đều gọi thẳng `_driver.FindElement(...)` không có `WebDriverWait`, dễ lỗi `NoSuchElementException`/`StaleElementReferenceException` khi chuyển trang.
4. **Rò rỉ locator `By` vào lớp Test:** Trong `SetUp()` của `CheckoutTests`, AI gọi trực tiếp `By.Id(...)` và `By.ClassName(...)` thay vì tái dùng `LoginPage` & `InventoryPage`, vi phạm quy tắc kiểm tra tĩnh `!src.Contains("By")` trong `Checks/Program.cs`.
5. **Lỗi tinh vi còn sót ngay cả khi đã dán file mẫu (Phần C):** Trong đầu ra Phần C (`part-c-ai-raw.md`), phương thức `ClickContinue()` không chờ URL chuyển sang `/checkout-step-two.html` mà lại đặt `Wait.Until(...)` bên trong `GetSubtotal()`, dẫn tới nguy cơ race condition tại dòng `Assert.That(checkout.Url, Does.EndWith("/checkout-step-two.html"))` chạy trước khi trình duyệt kịp điều hướng.
