using System.Globalization;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Tests.Pages;

public abstract class BasePage
{
    protected IWebDriver Driver { get; }
    protected WebDriverWait Wait { get; }
    protected int TimeoutSeconds { get; }

    protected BasePage(IWebDriver driver, int timeoutSeconds = 30)
    {
        Driver = driver;
        TimeoutSeconds = timeoutSeconds;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
    }

    public string Url => Driver.Url;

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

    protected void Nhap(By locator, string giaTri)
    {
        var input = Tim(locator);
        input.Clear();
        if (!string.IsNullOrEmpty(giaTri))
            input.SendKeys(giaTri);
    }

    protected void ChoUrlKetThuc(string duoiUrl) =>
        Wait.Until(d => d.Url.EndsWith(duoiUrl, StringComparison.Ordinal));

    protected int DocSoLuongBadge(By anchorLocator, By badgeLocator)
    {
        Tim(anchorLocator);
        var badges = Driver.FindElements(badgeLocator);
        return badges.Count == 0 ? 0 : int.Parse(badges[0].Text, CultureInfo.InvariantCulture);
    }
}
