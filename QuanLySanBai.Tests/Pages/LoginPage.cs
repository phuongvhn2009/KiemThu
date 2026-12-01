using OpenQA.Selenium;
using QuanLySanBai.Tests.Core;

namespace QuanLySanBai.Tests.Pages;

public sealed class LoginPage : BasePage
{
    private readonly By _loginInput = By.Id("Login");
    private readonly By _passwordInput = By.Id("Password");
    private readonly By _rememberMe = By.Id("RememberMe");
    private readonly By _submitBtn = By.CssSelector("main form[method='post'] button[type='submit']");
    private readonly By _validationSummary = By.CssSelector(".validation-summary-errors");

    public LoginPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 25)
        : base(driver, baseUrl, timeoutSeconds) { }

    public LoginPage MoTrang(string? returnUrl = null)
    {
        var path = string.IsNullOrWhiteSpace(returnUrl)
            ? "/Account/Login"
            : $"/Account/Login?ReturnUrl={Uri.EscapeDataString(returnUrl)}";
        MoDuongDan(path);
        Tim(_loginInput);
        return this;
    }

    public LoginPage DangNhap(string login, string password, bool rememberMe = false)
    {
        Nhap(_loginInput, login);
        Nhap(_passwordInput, password);
        if (rememberMe)
        {
            var cb = Tim(_rememberMe);
            if (!cb.Selected) cb.Click();
        }

        AuthRateLimiter.WaitTurn("POST /Account/Login");
        Tim(_submitBtn).Click();
        ChoTrangSanSang();
        Wait.Until(d =>
            !d.Url.Contains("/Account/Login", StringComparison.OrdinalIgnoreCase)
            || d.FindElements(_validationSummary).Any(e => e.Displayed && !string.IsNullOrWhiteSpace(e.Text)));
        return this;
    }

    public string LayThongBaoLoi() =>
        Driver.FindElements(_validationSummary).FirstOrDefault()?.Text.Trim() ?? "";
}
