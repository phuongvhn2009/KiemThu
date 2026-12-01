using OpenQA.Selenium;

namespace QuanLySanBai.Tests.Pages;

public sealed class WalletPage : BasePage
{
    private readonly By _heading = By.CssSelector("main h1");
    private readonly By _balanceText = By.CssSelector(".sb-soft-banner .display-6");
    private readonly By _depositInput = By.Id("walletDepositAmount");
    private readonly By _depositSubmitBtn = By.CssSelector("form[action*='/Wallet/NapTien'] button[type='submit']");
    private readonly By _withdrawSection = By.CssSelector("details.editor-section");
    private readonly By _withdrawNotice = By.CssSelector(".alert-secondary");
    private readonly By _depositHistoryRows = By.CssSelector("main .row.g-3 > .col-md-6:first-child tbody tr");

    public WalletPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 25)
        : base(driver, baseUrl, timeoutSeconds) { }

    public WalletPage MoTrang()
    {
        MoDuongDan("/Wallet");
        TimHienThi(_heading);
        return this;
    }

    public string LaySoDuKhaDung() => TimHienThi(_balanceText).Text.Trim();
    public bool CoKhungRutTien() => Driver.FindElements(_withdrawSection).Any(e => e.Displayed);
    public string LayThongBaoRutTien() => Driver.FindElements(_withdrawNotice).FirstOrDefault()?.Text.Trim() ?? "";
    public int DemSoGiaoDichNap() => Driver.FindElements(_depositHistoryRows).Count;

    public bool ThuNapSoTienKhongHopLe(string amount)
    {
        var input = Tim(_depositInput);
        input.Clear();
        input.SendKeys(amount);
        Tim(_depositSubmitBtn).Click();
        ChoTrangSanSang();

        var isValid = Convert.ToBoolean(((IJavaScriptExecutor)Driver).ExecuteScript(
            "return arguments[0].checkValidity();", input));
        return isValid;
    }
}
