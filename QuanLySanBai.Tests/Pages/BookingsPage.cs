using OpenQA.Selenium;

namespace QuanLySanBai.Tests.Pages;

public sealed class BookingsPage : BasePage
{
    private readonly By _heading = By.CssSelector("main h1");
    private readonly By _orderCards = By.CssSelector("main article.card");
    private readonly By _emptyState = By.CssSelector("main .empty-state");

    public BookingsPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 25)
        : base(driver, baseUrl, timeoutSeconds) { }

    public BookingsPage MoTrang()
    {
        MoDuongDan("/Bookings");
        TimHienThi(_heading);
        return this;
    }

    public bool CoDonVoiMa(string maDatSan) =>
        Driver.FindElements(_orderCards).Any(c => c.Text.Contains(maDatSan, StringComparison.OrdinalIgnoreCase));

    public bool KhongCoDonNao() => Driver.FindElements(_emptyState).Any(e => e.Displayed);
}
