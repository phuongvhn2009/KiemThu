using OpenQA.Selenium;

namespace SauceDemo.Tests.Pages;

public class CheckoutPage(IWebDriver driver, int timeout) : BasePage(driver, timeout)
{
    private readonly By title = By.CssSelector("[data-test='title']");
    private readonly By firstName = By.Id("first-name");
    private readonly By lastName = By.Id("last-name");
    private readonly By postalCode = By.Id("postal-code");
    private readonly By continueButton = By.Id("continue");
    private readonly By cancelButton = By.Id("cancel");
    private readonly By error = By.CssSelector("[data-test='error']");
    private readonly By subtotal = By.CssSelector("[data-test='subtotal-label']");
    private readonly By tax = By.CssSelector("[data-test='tax-label']");
    private readonly By total = By.CssSelector("[data-test='total-label']");
    private readonly By finishButton = By.Id("finish");
    private readonly By completeHeader = By.CssSelector("[data-test='complete-header']");
    private readonly By completeText = By.CssSelector("[data-test='complete-text']");
    private readonly By backHomeButton = By.Id("back-to-products");

    public string Title => Tim(title).Text;
    public string Subtotal => Tim(subtotal).Text;
    public string Tax => Tim(tax).Text;
    public string Total => Tim(total).Text;
    public string TieuDeHoanTat => Tim(completeHeader).Text;
    public string NoiDungHoanTat => Tim(completeText).Text;

    public CheckoutPage NhapThongTin(string first, string last, string postal)
    {
        var firstInput = Tim(firstName);
        firstInput.Clear();
        if (first.Length > 0) firstInput.SendKeys(first);

        var lastInput = Tim(lastName);
        lastInput.Clear();
        if (last.Length > 0) lastInput.SendKeys(last);

        var postalInput = Tim(postalCode);
        postalInput.Clear();
        if (postal.Length > 0) postalInput.SendKeys(postal);

        return this;
    }

    public CheckoutPage TiepTuc()
    {
        Tim(continueButton).Click();
        return this;
    }

    public CheckoutPage TiepTucDenTongQuan()
    {
        Tim(continueButton).Click();
        Wait.Until(d => d.Url.EndsWith("/checkout-step-two.html", StringComparison.Ordinal));
        return this;
    }

    public string LayThongBaoLoi() => Tim(error).Text;

    public CartPage HuyTuThongTin()
    {
        Tim(cancelButton).Click();
        Wait.Until(d => d.Url.EndsWith("/cart.html", StringComparison.Ordinal));
        return new CartPage(Driver, Timeout);
    }

    public CheckoutPage HoanTat()
    {
        Tim(finishButton).Click();
        Wait.Until(d => d.Url.EndsWith("/checkout-complete.html", StringComparison.Ordinal));
        return this;
    }

    public InventoryPage QuayVeTrangChu()
    {
        Tim(backHomeButton).Click();
        Wait.Until(d => d.Url.EndsWith("/inventory.html", StringComparison.Ordinal));
        return new InventoryPage(Driver, Timeout);
    }
}
