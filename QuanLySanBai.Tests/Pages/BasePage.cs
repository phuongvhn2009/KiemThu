using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace QuanLySanBai.Tests.Pages;

public abstract class BasePage
{
    protected IWebDriver Driver { get; }
    protected WebDriverWait Wait { get; }
    protected int TimeoutSeconds { get; }
    protected string BaseUrl { get; }

    protected BasePage(IWebDriver driver, string baseUrl, int timeoutSeconds = 25)
    {
        Driver = driver;
        BaseUrl = baseUrl.TrimEnd('/');
        TimeoutSeconds = timeoutSeconds;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
    }

    public string Url => Driver.Url;
    public string TieuDeTrang => Driver.Title;

    public bool DaDangNhap()
    {
        var body = Driver.FindElements(By.CssSelector("body[data-signed-in]")).FirstOrDefault();
        return string.Equals(body?.GetAttribute("data-signed-in"), "true", StringComparison.OrdinalIgnoreCase);
    }

    public string LayNhanVaiTro()
    {
        var el = Driver.FindElements(By.CssSelector(".role-label")).FirstOrDefault();
        return el?.Text.Trim() ?? "";
    }

    public void DangXuat()
    {
        var toggle = Tim(By.CssSelector("header .dropdown-toggle"));
        toggle.Click();
        var logoutBtn = Tim(By.CssSelector("form[action='/Account/Logout'] button[type='submit']"));
        logoutBtn.Click();
        ChoTrangSanSang();
        Wait.Until(d => !DaDangNhap());
    }

    public string LayThongBaoThanhCong() => DocAlert(By.CssSelector(".alert-success"));
    public string LayThongBaoLoiChung() => DocAlert(By.CssSelector(".alert-danger"));
    public string LayThongBaoCanhBao() => DocAlert(By.CssSelector(".alert-warning"));

    protected string DocAlert(By locator)
    {
        try
        {
            var el = Wait.Until(d =>
            {
                var found = d.FindElements(locator).FirstOrDefault();
                return found is not null && found.Displayed && !string.IsNullOrWhiteSpace(found.Text) ? found : null;
            });
            return el?.Text.Trim() ?? "";
        }
        catch (WebDriverTimeoutException)
        {
            return "";
        }
    }

    protected IWebElement Tim(By locator) => Wait.Until(d =>
    {
        try
        {
            var element = d.FindElement(locator);
            return element.Displayed && element.Enabled ? element : null;
        }
        catch (NoSuchElementException) { return null; }
        catch (StaleElementReferenceException) { return null; }
    })!;

    protected IWebElement TimHienThi(By locator) => Wait.Until(d =>
    {
        try
        {
            var element = d.FindElement(locator);
            return element.Displayed ? element : null;
        }
        catch (NoSuchElementException) { return null; }
        catch (StaleElementReferenceException) { return null; }
    })!;

    protected void Nhap(By locator, string giaTri)
    {
        var input = Tim(locator);
        input.Clear();
        if (!string.IsNullOrEmpty(giaTri))
            input.SendKeys(giaTri);
    }

    protected void GanNgayBangJs(By locator, DateOnly ngay)
    {
        var input = Tim(locator);
        var js = (IJavaScriptExecutor)Driver;
        js.ExecuteScript(
            "arguments[0].value = arguments[1]; arguments[0].dispatchEvent(new Event('input', { bubbles: true })); arguments[0].dispatchEvent(new Event('change', { bubbles: true }));",
            input,
            ngay.ToString("yyyy-MM-dd"));
    }

    protected void ChoUrlChua(string phanUrl) =>
        Wait.Until(d => d.Url.Contains(phanUrl, StringComparison.OrdinalIgnoreCase));

    protected void ChoTrangSanSang() =>
        Wait.Until(d => string.Equals(
            ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState")?.ToString(),
            "complete",
            StringComparison.OrdinalIgnoreCase));

    protected void MoDuongDan(string duongDanTuongDoi)
    {
        var path = duongDanTuongDoi.StartsWith('/') ? duongDanTuongDoi : "/" + duongDanTuongDoi;
        Driver.Navigate().GoToUrl(BaseUrl + path);
        ChoTrangSanSang();
    }
}
