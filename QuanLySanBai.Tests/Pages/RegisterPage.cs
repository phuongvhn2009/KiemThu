using OpenQA.Selenium;
using QuanLySanBai.Tests.Core;

namespace QuanLySanBai.Tests.Pages;

public sealed class RegisterPage : BasePage
{
    private readonly By _form = By.Id("registerForm");
    private readonly By _hoVaTen = By.Id("HoVaTen");
    private readonly By _soDienThoai = By.Id("SoDienThoai");
    private readonly By _email = By.Id("Email");
    private readonly By _password = By.Id("Password");
    private readonly By _confirmPassword = By.Id("ConfirmPassword");
    private readonly By _submitBtn = By.CssSelector("#registerForm button[type='submit']");
    private readonly By _summaryErrors = By.CssSelector(".validation-summary-errors");

    public RegisterPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 25)
        : base(driver, baseUrl, timeoutSeconds) { }

    public RegisterPage MoTrang()
    {
        MoDuongDan("/Account/Register");
        Tim(_form);
        return this;
    }

    public RegisterPage DienForm(string hoVaTen, string soDienThoai, string email, string password, string confirmPassword)
    {
        Nhap(_hoVaTen, hoVaTen);
        Nhap(_soDienThoai, soDienThoai);
        Nhap(_email, email);
        Nhap(_password, password);
        Nhap(_confirmPassword, confirmPassword);
        return this;
    }

    public string LayThuocTinhMaxLengthMatKhau() =>
        Tim(_password).GetAttribute("maxlength") ?? "";

    public string LayGiaTriMatKhauHienTai() =>
        Tim(_password).GetAttribute("value") ?? "";

    public RegisterPage BoGioiHanMaxLengthMatKhau()
    {
        var input = Tim(_password);
        var confirm = Tim(_confirmPassword);
        ((IJavaScriptExecutor)Driver).ExecuteScript(
            "arguments[0].removeAttribute('maxlength'); arguments[0].removeAttribute('data-val-length-max'); arguments[1].removeAttribute('maxlength');",
            input, confirm);
        return this;
    }

    public RegisterPage BoValidationClientDeTestServer()
    {
        var form = Tim(_form);
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].setAttribute('novalidate', 'novalidate');", form);
        return this;
    }

    public RegisterPage BamDangKy(bool goiPostServer = true)
    {
        if (goiPostServer) AuthRateLimiter.WaitTurn("POST /Account/Register");
        var btn = Tim(_submitBtn);
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({behavior:'instant', block:'center'});", btn);
        btn.Click();
        ChoTrangSanSang();
        Wait.Until(d =>
            !d.Url.Contains("/Account/Register", StringComparison.OrdinalIgnoreCase)
            || d.FindElements(By.CssSelector(".field-validation-error, .validation-summary-errors")).Any(e => !string.IsNullOrWhiteSpace(e.Text)));
        return this;
    }

    public string LayLoiTruong(string tenTruong)
    {
        var el = Driver.FindElements(By.CssSelector($"[data-valmsg-for='{tenTruong}']")).FirstOrDefault();
        return el?.Text.Trim() ?? "";
    }

    public string LayLoiTongHop() =>
        Driver.FindElements(_summaryErrors).FirstOrDefault()?.Text.Trim() ?? "";
}
