using OpenQA.Selenium;

namespace QuanLySanBai.Tests.Pages;

public sealed class ProfilePage : BasePage
{
    private readonly By _hoVaTen = By.Id("HoVaTen");
    private readonly By _soDienThoai = By.Id("SoDienThoai");
    private readonly By _email = By.Id("Email");
    private readonly By _saveBtn = By.CssSelector("main form[method='post'] button");
    private readonly By _summaryErrors = By.CssSelector(".validation-summary-errors");

    public ProfilePage(IWebDriver driver, string baseUrl, int timeoutSeconds = 25)
        : base(driver, baseUrl, timeoutSeconds) { }

    public ProfilePage MoTrang()
    {
        MoDuongDan("/Account/Profile");
        Tim(_hoVaTen);
        return this;
    }

    public string LayHoVaTen() => Tim(_hoVaTen).GetAttribute("value") ?? "";
    public string LaySoDienThoai() => Tim(_soDienThoai).GetAttribute("value") ?? "";
    public string LayEmail() => Tim(_email).GetAttribute("value") ?? "";

    public ProfilePage NhapHoVaTen(string value)
    {
        Nhap(_hoVaTen, value);
        return this;
    }

    public ProfilePage BamLuuHoSo()
    {
        Tim(_saveBtn).Click();
        ChoTrangSanSang();
        return this;
    }

    public string LayLoiTruong(string tenTruong) =>
        Driver.FindElements(By.CssSelector($"[data-valmsg-for='{tenTruong}']")).FirstOrDefault()?.Text.Trim() ?? "";

    public string LayLoiTongHop() =>
        Driver.FindElements(_summaryErrors).FirstOrDefault()?.Text.Trim() ?? "";
}
