using OpenQA.Selenium;

namespace QuanLySanBai.Tests.Pages;

public sealed class RoleAccessPage : BasePage
{
    private readonly By _heading = By.CssSelector("main h1");
    private readonly By _mainContent = By.Id("main-content");

    public RoleAccessPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 25)
        : base(driver, baseUrl, timeoutSeconds) { }

    public RoleAccessPage MoDuongDanTrucTiep(string path)
    {
        MoDuongDan(path);
        return this;
    }

    public string LayTieuDeChinh() => TimHienThi(_heading).Text.Trim();
    public string LayNoiDungTrang() => TimHienThi(_mainContent).Text.Trim();
}
