using System.Globalization;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Tests.Pages;

public class InventoryPage : BasePage
{
    private readonly By title = By.CssSelector("[data-test='title']");
    private readonly By loginError = By.CssSelector("[data-test='error']");
    private readonly By sortDropdown = By.CssSelector("[data-test='product-sort-container']");
    private readonly By inventoryItems = By.CssSelector("[data-test='inventory-item']");
    private readonly By itemName = By.CssSelector("[data-test='inventory-item-name']");
    private readonly By itemPrice = By.CssSelector("[data-test='inventory-item-price']");
    private readonly By itemButton = By.TagName("button");
    private readonly By cartLink = By.CssSelector("[data-test='shopping-cart-link']");
    private readonly By cartBadge = By.CssSelector("[data-test='shopping-cart-badge']");

    public InventoryPage(IWebDriver driver, int timeoutSeconds = 30) : base(driver, timeoutSeconds)
    {
    }

    public bool DaHienThi()
    {
        try
        {
            var trangThai = Wait.Until(d =>
            {
                if (d.Url.EndsWith("/inventory.html", StringComparison.Ordinal) &&
                    d.FindElements(title).Any(e => e.Displayed && e.Text == "Products"))
                {
                    return "ok";
                }

                if (d.FindElements(loginError).Any(e => e.Displayed))
                    return "error";

                return null;
            });
            return trangThai == "ok";
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public string LayTieuDe() => Tim(title).Text;

    public IReadOnlyList<(string Ten, string Gia)> LayDanhSachSanPham()
    {
        Tim(title);
        return Driver.FindElements(inventoryItems)
            .Select(item => (
                item.FindElement(itemName).Text,
                item.FindElement(itemPrice).Text))
            .ToArray();
    }

    public InventoryPage SapXep(string value)
    {
        new SelectElement(Tim(sortDropdown)).SelectByValue(value);
        return this;
    }

    public IReadOnlyList<decimal> LayDanhSachGia() => LayDanhSachSanPham()
        .Select(p => decimal.Parse(p.Gia.TrimStart('$'), CultureInfo.InvariantCulture))
        .ToArray();

    public InventoryPage ThemVaoGio(string tenSanPham)
    {
        Tim(title);
        var card = TimTheSanPham(tenSanPham);
        card.FindElement(itemButton).Click();

        Wait.Until(_ =>
        {
            try
            {
                var updated = TimTheSanPham(tenSanPham);
                return string.Equals(updated.FindElement(itemButton).Text.Trim(), "Remove", StringComparison.OrdinalIgnoreCase);
            }
            catch (NoSuchElementException) { return false; }
            catch (StaleElementReferenceException) { return false; }
        });

        return this;
    }

    public int LaySoLuongBadge() => DocSoLuongBadge(cartLink, cartBadge);

    public CartPage MoGioHang()
    {
        Tim(cartLink).Click();
        ChoUrlKetThuc("/cart.html");
        return new CartPage(Driver, TimeoutSeconds);
    }

    private IWebElement TimTheSanPham(string tenSanPham) => Wait.Until(d =>
    {
        try
        {
            return d.FindElements(inventoryItems)
                .FirstOrDefault(e => e.FindElement(itemName).Text == tenSanPham);
        }
        catch (NoSuchElementException) { return null; }
        catch (StaleElementReferenceException) { return null; }
    })!;
}
