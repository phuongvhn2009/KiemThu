# Phần C — Nguyên văn Prompt sinh code (kèm file mẫu) & Đầu ra AI

## 1. Prompt đã gửi (đủ 4 thành phần + dán kèm 4 file mẫu)

> **[Vai trò]**
> Bạn là Senior C# QA Automation Engineer viết code kiểm thử cho project `SauceDemo.Tests` (.NET 10, NUnit 4, Selenium WebDriver 4).
>
> **[Ngữ cảnh framework & file mẫu]**
> Project tuân thủ chặt kiến trúc Page Object Model (POM) giống hệt 4 file mẫu dưới đây:
>
> `Pages/BasePage.cs`:
> ```csharp
> using OpenQA.Selenium;
> using OpenQA.Selenium.Support.UI;
>
> namespace SauceDemo.Tests.Pages;
>
> public abstract class BasePage(IWebDriver driver, int timeout)
> {
>     protected int Timeout { get; } = timeout;
>     protected WebDriverWait Wait { get; } = new(driver, TimeSpan.FromSeconds(timeout));
>     protected IWebDriver Driver { get; } = driver;
>     public string Url => Driver.Url;
>     protected IWebElement Tim(By locator) => Wait.Until(d =>
>     {
>         try
>         {
>             var element = d.FindElement(locator);
>             return element.Displayed && element.Enabled ? element : null;
>         }
>         catch (NoSuchElementException) { return null; }
>         catch (StaleElementReferenceException) { return null; }
>     })!;
> }
> ```
>
> `Pages/LoginPage.cs`:
> ```csharp
> using OpenQA.Selenium;
>
> namespace SauceDemo.Tests.Pages;
>
> public class LoginPage(IWebDriver driver, int timeout) : BasePage(driver, timeout)
> {
>     private readonly By username = By.Id("user-name");
>     private readonly By password = By.Id("password");
>     private readonly By submit = By.Id("login-button");
>     private readonly By error = By.CssSelector("[data-test='error']");
>     public string Title => Driver.Title;
>     public void Open(string url) { Driver.Navigate().GoToUrl(url); Tim(username); }
>     public InventoryPage DangNhap(string user, string secret)
>     {
>         Tim(username).SendKeys(user);
>         Tim(password).SendKeys(secret);
>         Tim(submit).Click();
>         return new InventoryPage(Driver, Timeout);
>     }
>     public string LayThongBaoLoi() => Tim(error).Text;
> }
> ```
>
> `Pages/CartPage.cs`:
> ```csharp
> using OpenQA.Selenium;
>
> namespace SauceDemo.Tests.Pages;
>
> public class CartPage(IWebDriver driver, int timeout) : BasePage(driver, timeout)
> {
>     private readonly By name = By.CssSelector("[data-test='cart-list'] [data-test='inventory-item-name']");
>     private readonly By quantity = By.CssSelector("[data-test='item-quantity']");
>     public string Product => Tim(name).Text;
>     public string Quantity => Tim(quantity).Text;
> }
> ```
>
> `Tests/CartTests.cs`:
> ```csharp
> using NUnit.Framework;
> using SauceDemo.Tests.Core;
>
> namespace SauceDemo.Tests.Tests;
>
> [TestFixture, Category("Cart")]
> public class CartTests : BaseTest
> {
>     [Test, Category("Smoke"), Description("Kich ban them Sauce Labs Backpack vao gio hang va kiem tra chi tiet gio")]
>     public void AddBackpack()
>     {
>         var inventory = Login.DangNhap("standard_user", "secret_sauce");
>         Assert.That(inventory.Title, Is.EqualTo("Products"));
>         inventory.AddBackpack();
>         var cart = inventory.OpenCart();
>         Assert.Multiple(() =>
>         {
>             Assert.That(cart.Url, Does.EndWith("/cart.html"));
>             Assert.That(cart.Product, Is.EqualTo("Sauce Labs Backpack"));
>             Assert.That(cart.Quantity, Is.EqualTo("1"));
>         });
>     }
> }
> ```
>
> **[Yêu cầu rõ]**
> Dựa theo đúng phong cách và quy ước của các file mẫu trên:
> 1. Bổ sung phương thức `Checkout()` vào `CartPage.cs` để chuyển sang trang checkout.
> 2. Tạo Page Object mới `Pages/CheckoutPage.cs` kế thừa `BasePage`:
>    - Locator phải để `private readonly By`, tuyệt đối không lộ `IWebElement` ra ngoài, không dùng `Assert`/`NUnit`.
>    - Phải dùng `Tim()` (và `Wait.Until(...)` khi cần chờ URL chuyển bước), tuyệt đối không dùng `Thread.Sleep` / `Task.Delay` / `ImplicitWait`.
>    - Hỗ trợ điền thông tin bước 1 (First Name, Last Name, Postal Code), bấm Continue, đọc thông báo lỗi, lấy Subtotal/Tax/Total ở bước 2, bấm Finish, đọc tiêu đề hoàn tất và quay về Inventory.
> 3. Tạo file test mới `Tests/CheckoutTests.cs` kế thừa `BaseTest` (`[TestFixture, Category("Checkout")]`):
>    - Tái dùng `Login`, `InventoryPage`, `CartPage`, `CheckoutPage`.
>    - Tuyệt đối KHÔNG tạo `IWebDriver`, KHÔNG dùng `By`, KHÔNG gọi `Log`, KHÔNG dùng `Thread.Sleep`.
>    - Dùng `Assert.That` của NUnit 4 cho các ca đã thẩm định:
>      + `CompleteOrderWithBackpack` (`[Category("Smoke")]`): mua Sauce Labs Backpack, kiểm tra URL `/checkout-step-one.html`, `/checkout-step-two.html` (Subtotal `$29.99`, Tax `$2.40`, Total `$32.39`), `/checkout-complete.html` (`"Thank you for your order!"`) và quay về `/inventory.html`.
>      + `CheckoutMissingRequiredField` (`[TestCase]`): thiếu First Name / thiếu Last Name / thiếu Postal Code và kiểm tra đúng thông báo lỗi.
>      + `CheckoutAcceptsAlphanumericPostalCode`: kiểm tra ca biên nhập Postal Code `"HCM-70000"` vẫn qua được bước Overview.
>
> **[Định dạng đầu ra]**
> Xuất 3 khối code C# hoàn chỉnh cho `Pages/CartPage.cs`, `Pages/CheckoutPage.cs`, và `Tests/CheckoutTests.cs`.

## 2. Nguyên văn đầu ra AI trả về

Dưới đây là 3 khối code C# hoàn chỉnh theo đúng kiến trúc Page Object Model, NUnit 4, Selenium WebDriver 4 và các quy ước của project `SauceDemo.Tests`:

### 1. `Pages/CartPage.cs`
```csharp
using OpenQA.Selenium;

namespace SauceDemo.Tests.Pages;

public class CartPage(IWebDriver driver, int timeout) : BasePage(driver, timeout)
{
    private readonly By name = By.CssSelector("[data-test='cart-list'] [data-test='inventory-item-name']");
    private readonly By quantity = By.CssSelector("[data-test='item-quantity']");
    private readonly By checkoutButton = By.Id("checkout");

    public string Product => Tim(name).Text;
    public string Quantity => Tim(quantity).Text;

    public CheckoutPage Checkout()
    {
        Tim(checkoutButton).Click();
        Wait.Until(d => d.Url.EndsWith("/checkout-step-one.html"));
        return new CheckoutPage(Driver, Timeout);
    }
}
```

### 2. `Pages/CheckoutPage.cs`
```csharp
using OpenQA.Selenium;

namespace SauceDemo.Tests.Pages;

public class CheckoutPage(IWebDriver driver, int timeout) : BasePage(driver, timeout)
{
    private readonly By firstName = By.Id("first-name");
    private readonly By lastName = By.Id("last-name");
    private readonly By postalCode = By.Id("postal-code");
    private readonly By continueButton = By.Id("continue");
    private readonly By finishButton = By.Id("finish");
    private readonly By backHomeButton = By.Id("back-to-products");
    private readonly By errorMessage = By.CssSelector("[data-test='error']");
    
    private readonly By subtotalLabel = By.CssSelector("[data-test='subtotal-label']");
    private readonly By taxLabel = By.CssSelector("[data-test='tax-label']");
    private readonly By totalLabel = By.CssSelector("[data-test='total-label']");
    private readonly By completeHeader = By.CssSelector("[data-test='complete-header']");

    public CheckoutPage EnterFirstName(string value)
    {
        Tim(firstName).Clear();
        Tim(firstName).SendKeys(value);
        return this;
    }

    public CheckoutPage EnterLastName(string value)
    {
        Tim(lastName).Clear();
        Tim(lastName).SendKeys(value);
        return this;
    }

    public CheckoutPage EnterPostalCode(string value)
    {
        Tim(postalCode).Clear();
        Tim(postalCode).SendKeys(value);
        return this;
    }

    public CheckoutPage ClickContinue()
    {
        Tim(continueButton).Click();
        return this;
    }

    public CheckoutPage FillInformation(string fn, string ln, string pc)
    {
        EnterFirstName(fn);
        EnterLastName(ln);
        EnterPostalCode(pc);
        return ClickContinue();
    }

    public string GetErrorMessage() => Tim(errorMessage).Text;

    public string GetSubtotal()
    {
        Wait.Until(d => d.Url.EndsWith("/checkout-step-two.html"));
        return Tim(subtotalLabel).Text;
    }

    public string GetTax() => Tim(taxLabel).Text;

    public string GetTotal() => Tim(totalLabel).Text;

    public CheckoutPage ClickFinish()
    {
        Tim(finishButton).Click();
        Wait.Until(d => d.Url.EndsWith("/checkout-complete.html"));
        return this;
    }

    public string GetCompleteHeader() => Tim(completeHeader).Text;

    public InventoryPage ClickBackHome()
    {
        Tim(backHomeButton).Click();
        Wait.Until(d => d.Url.EndsWith("/inventory.html"));
        return new InventoryPage(Driver, Timeout);
    }
}
```

### 3. `Tests/CheckoutTests.cs`
```csharp
using NUnit.Framework;
using SauceDemo.Tests.Core;

namespace SauceDemo.Tests.Tests;

[TestFixture, Category("Checkout")]
public class CheckoutTests : BaseTest
{
    [Test, Category("Smoke"), Description("Kiem tra dat hang thanh cong voi Sauce Labs Backpack")]
    public void CompleteOrderWithBackpack()
    {
        var inventory = Login.DangNhap("standard_user", "secret_sauce");
        Assert.That(inventory.Title, Is.EqualTo("Products"));
        
        inventory.AddBackpack();
        var cart = inventory.OpenCart();
        Assert.That(cart.Url, Does.EndWith("/cart.html"));

        var checkout = cart.Checkout();
        Assert.That(checkout.Url, Does.EndWith("/checkout-step-one.html"));

        checkout.FillInformation("John", "Doe", "12345");
        Assert.That(checkout.Url, Does.EndWith("/checkout-step-two.html"));

        Assert.Multiple(() =>
        {
            Assert.That(checkout.GetSubtotal(), Does.Contain("Item total: $29.99"));
            Assert.That(checkout.GetTax(), Does.Contain("Tax: $2.40"));
            Assert.That(checkout.GetTotal(), Does.Contain("Total: $32.39"));
        });

        checkout.ClickFinish();
        Assert.That(checkout.Url, Does.EndWith("/checkout-complete.html"));
        Assert.That(checkout.GetCompleteHeader(), Is.EqualTo("Thank you for your order!"));

        var inventoryPage = checkout.ClickBackHome();
        Assert.That(inventoryPage.Url, Does.EndWith("/inventory.html"));
    }

    [TestCase("", "Doe", "12345", "Error: First Name is required")]
    [TestCase("John", "", "12345", "Error: Last Name is required")]
    [TestCase("John", "Doe", "", "Error: Postal Code is required")]
    public void CheckoutMissingRequiredField(string firstName, string lastName, string postalCode, string expectedError)
    {
        var inventory = Login.DangNhap("standard_user", "secret_sauce");
        inventory.AddBackpack();
        var cart = inventory.OpenCart();
        var checkout = cart.Checkout();

        checkout.FillInformation(firstName, lastName, postalCode);

        Assert.That(checkout.GetErrorMessage(), Is.EqualTo(expectedError));
    }

    [Test, Description("Kiem tra ca bien nhap Postal Code chua ky tu alpha-numeric van qua duoc buoc Overview")]
    public void CheckoutAcceptsAlphanumericPostalCode()
    {
        var inventory = Login.DangNhap("standard_user", "secret_sauce");
        inventory.AddBackpack();
        var cart = inventory.OpenCart();
        var checkout = cart.Checkout();

        checkout.FillInformation("Alice", "Smith", "HCM-70000");

        Assert.That(checkout.Url, Does.EndWith("/checkout-step-two.html"));
        Assert.That(checkout.GetSubtotal(), Does.Contain("Item total: $29.99"));
    }
}
```
